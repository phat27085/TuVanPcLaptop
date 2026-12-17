using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TuVanPcLaptop.Data;
using TuVanPcLaptop.Models;
using TuVanPcLaptop.Models.ViewModels;
using TuVanPcLaptop.Services;

namespace TuVanPcLaptop.Controllers
{
    public class LaptopController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILaptopAdvisorService _advisorService;
        private readonly UserManager<ApplicationUser> _userManager;

        public LaptopController(
            ApplicationDbContext context,
            ILaptopAdvisorService advisorService,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _advisorService = advisorService;
            _userManager = userManager;
        }

        [HttpGet]
        public async Task<IActionResult> Advisor()
        {
            var vm = await BuildAdvisorFormAsync();
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Advisor(LaptopAdvisorViewModel model)
        {
            var vm = await BuildAdvisorFormAsync();
            if (!string.IsNullOrEmpty(vm.DatabaseWarning)) return View(vm);

            vm.SelectedMajorId = model.SelectedMajorId > 0 ? model.SelectedMajorId : vm.SelectedMajorId;
            vm.MinBudget = model.MinBudget > 0 ? model.MinBudget : 12_000_000m;
            vm.MaxBudget = model.MaxBudget >= vm.MinBudget ? model.MaxBudget : vm.MinBudget;
            vm.SelectedSoftwareIds = model.SelectedSoftwareIds ?? new List<int>();
            vm.Priority = model.Priority;
            vm.HasSubmitted = true;

            vm.Result = await _advisorService.RecommendAsync(new LaptopAdvisorRequest
            {
                MajorId = vm.SelectedMajorId,
                MinBudget = vm.MinBudget,
                MaxBudget = vm.MaxBudget,
                SoftwareIds = vm.SelectedSoftwareIds,
                Priority = vm.Priority,
                UserId = _userManager.GetUserId(User)
            });

            return View(vm);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var laptop = await _context.Laptops.AsNoTracking().FirstOrDefaultAsync(l => l.Id == id && l.IsActive);
            if (laptop == null) return NotFound();

            var softwares = await _context.Softwares.AsNoTracking().OrderBy(s => s.Category).ThenBy(s => s.Name).ToListAsync();
            var compatibilities = _advisorService.EvaluateSoftwareCompatibility(laptop, softwares);

            var userId = _userManager.GetUserId(User);
            bool isFavorite = !string.IsNullOrEmpty(userId) &&
                await _context.FavoriteLaptops.AnyAsync(f => f.UserId == userId && f.LaptopId == id);

            var similar = await _context.Laptops.AsNoTracking()
                .Where(l => l.IsActive && l.Id != id)
                .OrderBy(l => Math.Abs(l.PriceVnd - laptop.PriceVnd))
                .Take(3)
                .ToListAsync();

            return View(new LaptopDetailsViewModel
            {
                Laptop = laptop,
                SoftwareCompatibilities = compatibilities,
                SimilarLaptops = similar,
                IsFavorite = isFavorite,
                RamStorageScore = _advisorService.CalculateRamStorageScore(laptop)
            });
        }

        [HttpGet]
        public async Task<IActionResult> Compare(string? ids)
        {
            var vm = new LaptopCompareViewModel();
            try
            {
                vm.AllLaptops = await _context.Laptops.AsNoTracking().Where(l => l.IsActive).OrderBy(l => l.PriceVnd).ToListAsync();
            }
            catch
            {
                vm.DatabaseWarning = "Chưa kết nối được cơ sở dữ liệu TuVanPcLaptopDB. Hãy chạy Database/TuVanPcLaptop.sql trên SSMS.";
                return View(vm);
            }

            var parsedIds = new List<int>();
            if (!string.IsNullOrWhiteSpace(ids))
            {
                parsedIds = ids.Split(',', StringSplitOptions.RemoveEmptyEntries)
                    .Select(s => int.TryParse(s.Trim(), out var v) ? v : 0)
                    .Where(v => v > 0).Distinct().Take(3).ToList();
            }

            if (parsedIds.Count == 0 && vm.AllLaptops.Count >= 2)
            {
                parsedIds = vm.AllLaptops.Where(l => l.PriceVnd >= 17_000_000m && l.PriceVnd <= 26_000_000m)
                    .Take(3).Select(l => l.Id).ToList();
                if (parsedIds.Count < 2)
                    parsedIds = vm.AllLaptops.Take(2).Select(l => l.Id).ToList();
            }

            vm.SelectedIds = parsedIds;
            var selected = vm.AllLaptops.Where(l => parsedIds.Contains(l.Id)).ToList();

            if (selected.Count > 0)
            {
                vm.SelectedLaptops = selected.Select(l => new LaptopCompareItem
                {
                    Laptop = l,
                    RamStorageScore = _advisorService.CalculateRamStorageScore(l)
                }).ToList();

                vm.LowestPrice = selected.Min(l => l.PriceVnd);
                vm.BestCpuScore = selected.Max(l => l.CpuScore);
                vm.BestGpuScore = selected.Max(l => l.GpuScore);
                vm.BestRamGb = selected.Max(l => l.RamGb);
                vm.BestSsdGb = selected.Max(l => l.SsdGb);
                vm.BestColorGamut = selected.Max(l => l.ColorGamutPercent);
                vm.LightestWeightKg = selected.Min(l => l.WeightKg);
                vm.BestBatteryHours = selected.Max(l => l.BatteryHours);
            }

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleFavorite(int laptopId)
        {
            var userId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userId))
                return Json(new { success = false, requiresLogin = true, message = "Vui lòng đăng nhập để lưu laptop yêu thích." });

            var existing = await _context.FavoriteLaptops.FirstOrDefaultAsync(f => f.UserId == userId && f.LaptopId == laptopId);
            bool isFavorite;
            if (existing != null)
            {
                _context.FavoriteLaptops.Remove(existing);
                isFavorite = false;
            }
            else
            {
                _context.FavoriteLaptops.Add(new FavoriteLaptop { UserId = userId, LaptopId = laptopId, CreatedAt = DateTime.UtcNow });
                isFavorite = true;
            }

            await _context.SaveChangesAsync();
            return Json(new { success = true, isFavorite });
        }

        private async Task<LaptopAdvisorViewModel> BuildAdvisorFormAsync()
        {
            var vm = new LaptopAdvisorViewModel();
            try
            {
                vm.Majors = await _context.Majors.AsNoTracking().Where(m => m.IsActive).OrderBy(m => m.Id).ToListAsync();
                vm.Softwares = await _context.Softwares.AsNoTracking().OrderBy(s => s.Category).ThenBy(s => s.Name).ToListAsync();
                var mappings = await _context.MajorSoftwares.AsNoTracking().ToListAsync();

                vm.MajorSoftwareMap = mappings.GroupBy(ms => ms.MajorId).ToDictionary(g => g.Key, g => g.Select(x => x.SoftwareId).ToList());
                if (vm.Majors.Count > 0)
                {
                    vm.SelectedMajorId = vm.Majors[0].Id;
                    if (vm.MajorSoftwareMap.TryGetValue(vm.SelectedMajorId, out var swIds))
                        vm.SelectedSoftwareIds = swIds;
                }
            }
            catch
            {
                vm.DatabaseWarning = "Chưa kết nối được cơ sở dữ liệu TuVanPcLaptopDB. Vui lòng mở SSMS và chạy script Database/TuVanPcLaptop.sql.";
            }
            return vm;
        }
    }
}
