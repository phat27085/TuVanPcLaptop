using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using TuVanPcLaptop.Data;
using TuVanPcLaptop.Helpers;
using TuVanPcLaptop.Models;
using TuVanPcLaptop.Models.ViewModels;
using TuVanPcLaptop.Services;

namespace TuVanPcLaptop.Controllers
{
    public class PcBuilderController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IPcBuilderService _pcBuilderService;
        private readonly UserManager<ApplicationUser> _userManager;

        public PcBuilderController(
            ApplicationDbContext context,
            IPcBuilderService pcBuilderService,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _pcBuilderService = pcBuilderService;
            _userManager = userManager;
        }

        public class AutoBuildRequest
        {
            public int MajorId { get; set; }
            public decimal BudgetVnd { get; set; }
        }

        [HttpGet]
        public async Task<IActionResult> Index(string? loadShareCode = null)
        {
            var vm = new PcBuilderIndexViewModel();
            try
            {
                vm.Majors = await _context.Majors.AsNoTracking().Where(m => m.IsActive).OrderBy(m => m.Id).ToListAsync();

                if (!string.IsNullOrWhiteSpace(loadShareCode))
                {
                    var saved = await _pcBuilderService.GetBuildByShareCodeAsync(loadShareCode.Trim());
                    if (saved != null)
                    {
                        vm.LoadedBuildName = saved.BuildName;
                        vm.LoadedShareCode = saved.ShareCode;
                        vm.InitialBuild = BuildMappingHelper.ToCurrentBuildDto(saved.Items);
                    }
                }

                vm.InitialComponents = await _pcBuilderService.ResolveComponentsMapAsync(vm.InitialBuild);
                vm.InitialValidation = await _pcBuilderService.ValidateBuildAsync(vm.InitialBuild);
            }
            catch
            {
                vm.DatabaseWarning = "Chưa kết nối được cơ sở dữ liệu TuVanPcLaptopDB. Vui lòng chạy Database/TuVanPcLaptop.sql trên SSMS.";
            }

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> GetComponents([FromQuery] string category, [FromBody] CurrentBuildDto currentBuild)
        {
            var options = await _pcBuilderService.GetCompatibleComponentsAsync(category, currentBuild ?? new CurrentBuildDto());
            return Json(options);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Validate([FromBody] CurrentBuildDto build)
        {
            var validation = await _pcBuilderService.ValidateBuildAsync(build ?? new CurrentBuildDto());
            return Json(validation);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [EnableRateLimiting("AutoBuildLimit")]
        public async Task<IActionResult> AutoBuild([FromBody] AutoBuildRequest request)
        {
            var userId = _userManager.GetUserId(User);
            var result = await _pcBuilderService.AutoBuildPcAsync(request.MajorId, request.BudgetVnd, userId);
            return Json(result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResolveBuild([FromBody] CurrentBuildDto build)
        {
            var dto = build ?? new CurrentBuildDto();
            var map = await _pcBuilderService.ResolveComponentsMapAsync(dto);
            var validation = await _pcBuilderService.ValidateBuildAsync(dto);
            return Json(new
            {
                components = map.ToDictionary(k => k.Key, v => v.Value),
                validation
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveBuild([FromBody] SaveBuildRequestDto request)
        {
            var userId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userId))
            {
                return Json(new
                {
                    success = false,
                    requiresLogin = true,
                    loginUrl = "/Account/Login?returnUrl=" + Uri.EscapeDataString("/PcBuilder/Index"),
                    message = "Vui lòng đăng nhập để lưu cấu hình PC."
                });
            }

            var result = await _pcBuilderService.SaveBuildAsync(request, userId);
            return Json(result);
        }

        [HttpGet("/PcBuilder/Share/{shareCode}")]
        public async Task<IActionResult> Share(string shareCode, [FromQuery] int print = 0)
        {
            var build = await _pcBuilderService.GetBuildByShareCodeAsync(shareCode);
            if (build == null) return NotFound();

            var softwares = await _context.Softwares
                .AsNoTracking()
                .OrderBy(s => s.Category)
                .ThenBy(s => s.Name)
                .ToListAsync();
            var validation = _pcBuilderService.ValidateBuildFromMap(BuildMappingHelper.ToComponentMap(build.Items), softwares);
            return View(new PcBuilderShareViewModel
            {
                Build = build,
                Validation = validation,
                AutoPrint = print == 1
            });
        }

        [HttpGet]
        public async Task<IActionResult> Compare(string? codes = null)
        {
            var vm = new PcBuilderCompareViewModel();
            try
            {
                var currentUserId = _userManager.GetUserId(User);

                // Chống IDOR tuyệt đối: chỉ nạp cấu hình công khai (IsPublic) hoặc của chính tài khoản hiện tại
                var available = await _context.SavedBuilds
                    .AsNoTracking()
                    .Include(b => b.Major)
                    .Include(b => b.User)
                    .Include(b => b.Items)
                        .ThenInclude(i => i.PcComponent)
                    .Where(b => b.IsPublic || (currentUserId != null && b.UserId == currentUserId))
                    .OrderByDescending(b => currentUserId != null && b.UserId == currentUserId)
                    .ThenByDescending(b => b.LikesCount)
                    .ThenByDescending(b => b.CreatedAt)
                    .ToListAsync();

                vm.AvailableBuilds = available;
                if (available.Count == 0)
                {
                    return View(vm);
                }

                var parsedCodes = string.IsNullOrWhiteSpace(codes)
                    ? new List<string>()
                    : codes.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                        .Take(2)
                        .ToList();

                SavedBuild? pickedA = parsedCodes.Count >= 1
                    ? available.FirstOrDefault(b => string.Equals(b.ShareCode, parsedCodes[0], StringComparison.OrdinalIgnoreCase))
                    : null;
                SavedBuild? pickedB = parsedCodes.Count >= 2
                    ? available.FirstOrDefault(b => string.Equals(b.ShareCode, parsedCodes[1], StringComparison.OrdinalIgnoreCase))
                    : null;

                // Mặc định chọn 2 cấu hình cộng đồng tiêu biểu khác nhau nếu chưa chỉ định đủ
                if (pickedA == null)
                {
                    pickedA = available.FirstOrDefault(b => b.IsPublic) ?? available[0];
                }
                if (pickedB == null && available.Count >= 2)
                {
                    pickedB = available.FirstOrDefault(b => b.Id != pickedA.Id && b.MajorId != pickedA.MajorId)
                              ?? available.FirstOrDefault(b => b.Id != pickedA.Id);
                }

                vm.CodeA = pickedA?.ShareCode;
                vm.CodeB = pickedB?.ShareCode;
                vm.IsSameBuildSelected = pickedA != null && pickedB != null && pickedA.Id == pickedB.Id;

                var softwares = await _context.Softwares
                    .AsNoTracking()
                    .OrderBy(s => s.Category)
                    .ThenBy(s => s.Name)
                    .ToListAsync();

                PcBuildCompareItem BuildCompareItem(SavedBuild b)
                {
                    var map = BuildMappingHelper.ToComponentMap(b.Items);
                    var val = _pcBuilderService.ValidateBuildFromMap(map, softwares);
                    map.TryGetValue("CPU", out var cpu);
                    map.TryGetValue("VGA", out var vga);
                    int cpuScore = cpu?.PerformanceScore ?? 0;
                    int gpuScore = vga != null ? vga.PerformanceScore : (cpu != null && !PcBuilderService.IsNonIgpuCpu(cpu) ? 35 : 0);
                    int smoothCnt = val.SoftwareResults.Count(s => s.Status == "Smooth");
                    int totalSw = Math.Max(1, val.SoftwareResults.Count);
                    int swPct = val.SoftwareResults.Count > 0 ? (int)Math.Round(smoothCnt * 100.0 / totalSw) : 0;

                    return new PcBuildCompareItem
                    {
                        Build = b,
                        ComponentMap = map,
                        Validation = val,
                        CpuScore = cpuScore,
                        GpuScore = gpuScore,
                        SmoothSoftwareCount = smoothCnt,
                        TotalSoftwareCount = val.SoftwareResults.Count,
                        SoftwareScorePercent = swPct
                    };
                }

                if (pickedA != null) vm.BuildA = BuildCompareItem(pickedA);
                if (pickedB != null) vm.BuildB = BuildCompareItem(pickedB);

                // Tính điểm Hiệu quả chi phí (ValueScore 0–100) an toàn, không bao giờ chia cho 0
                if (vm.BuildA != null && vm.BuildB != null)
                {
                    double Ratio(PcBuildCompareItem item)
                    {
                        double perf = item.CpuScore * 0.45 + item.GpuScore * 0.40 + item.SoftwareScorePercent * 0.15;
                        double millions = Math.Max(1.0, (double)item.Validation.TotalPrice / 1_000_000.0);
                        return perf / millions;
                    }

                    double rA = Ratio(vm.BuildA);
                    double rB = Ratio(vm.BuildB);
                    double maxR = Math.Max(rA, rB);
                    if (maxR <= 0.0001 || Math.Abs(rA - rB) < 0.0001)
                    {
                        vm.BuildA.ValueScore = 80;
                        vm.BuildB.ValueScore = 80;
                    }
                    else
                    {
                        vm.BuildA.ValueScore = Math.Clamp((int)Math.Round(rA / maxR * 92.0), 25, 100);
                        vm.BuildB.ValueScore = Math.Clamp((int)Math.Round(rB / maxR * 92.0), 25, 100);
                    }
                }
            }
            catch
            {
                vm.DatabaseWarning = "Chưa kết nối được cơ sở dữ liệu TuVanPcLaptopDB. Vui lòng chạy Database/TuVanPcLaptop.sql trên SSMS.";
            }

            return View(vm);
        }

        [HttpGet]
        public async Task<IActionResult> Community(int? majorId, string? budgetRange)
        {
            var query = _context.SavedBuilds
                .AsNoTracking()
                .Include(b => b.Major)
                .Include(b => b.User)
                .Include(b => b.Items).ThenInclude(i => i.PcComponent)
                .Where(b => b.IsPublic);

            if (majorId.HasValue && majorId.Value > 0)
            {
                query = query.Where(b => b.MajorId == majorId.Value);
            }

            if (!string.IsNullOrEmpty(budgetRange))
            {
                query = budgetRange switch
                {
                    "under15" => query.Where(b => b.TotalPrice < 15_000_000m),
                    "15to25" => query.Where(b => b.TotalPrice >= 15_000_000m && b.TotalPrice <= 25_000_000m),
                    "over25" => query.Where(b => b.TotalPrice > 25_000_000m),
                    _ => query
                };
            }

            var builds = await query
                .OrderByDescending(b => b.LikesCount)
                .ThenByDescending(b => b.CreatedAt)
                .ToListAsync();

            var validations = new Dictionary<int, BuildValidationResult>();
            foreach (var b in builds)
            {
                validations[b.Id] = _pcBuilderService.ValidateBuildFromMap(BuildMappingHelper.ToComponentMap(b.Items));
            }

            var userId = _userManager.GetUserId(User);
            var likedSet = !string.IsNullOrEmpty(userId)
                ? await _context.SavedBuildLikes
                    .AsNoTracking()
                    .Where(l => l.UserId == userId)
                    .Select(l => l.SavedBuildId)
                    .ToHashSetAsync()
                : new HashSet<int>();

            ViewBag.Majors = await _context.Majors.AsNoTracking().Where(m => m.IsActive).OrderBy(m => m.Id).ToListAsync();
            ViewBag.SelectedMajorId = majorId;
            ViewBag.SelectedBudgetRange = budgetRange;
            ViewBag.Validations = validations;
            ViewBag.LikedIds = likedSet;

            return View(builds);
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleLike(int id)
        {
            var userId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized(new { success = false, requiresLogin = true, message = "Vui lòng đăng nhập để thích cấu hình." });
            }

            var build = await _context.SavedBuilds.FirstOrDefaultAsync(b => b.Id == id && b.IsPublic);
            if (build == null) return NotFound(new { success = false, message = "Không tìm thấy cấu hình." });

            var existingLike = await _context.SavedBuildLikes
                .FirstOrDefaultAsync(l => l.UserId == userId && l.SavedBuildId == id);

            bool liked;
            if (existingLike != null)
            {
                _context.SavedBuildLikes.Remove(existingLike);
                build.LikesCount = Math.Max(0, build.LikesCount - 1);
                liked = false;
            }
            else
            {
                _context.SavedBuildLikes.Add(new SavedBuildLike
                {
                    UserId = userId,
                    SavedBuildId = id,
                    CreatedAt = DateTime.UtcNow
                });
                build.LikesCount += 1;
                liked = true;
            }

            await _context.SaveChangesAsync();

            return Json(new { success = true, liked, likesCount = build.LikesCount });
        }
    }
}
