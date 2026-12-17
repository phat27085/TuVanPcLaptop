using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TuVanPcLaptop.Data;
using TuVanPcLaptop.Helpers;
using TuVanPcLaptop.Models;

namespace TuVanPcLaptop.Areas.Admin.Controllers
{
    public class LaptopsController : AdminBaseController
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;

        public LaptopsController(ApplicationDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        public async Task<IActionResult> Index(string? q, string? brand, bool? hasGpu)
        {
            var query = _context.Laptops.AsNoTracking().AsQueryable();
            if (!string.IsNullOrWhiteSpace(q))
                query = query.Where(l => l.Model.Contains(q) || l.CpuName.Contains(q) || l.GpuName.Contains(q));
            if (!string.IsNullOrWhiteSpace(brand))
                query = query.Where(l => l.Brand == brand);
            if (hasGpu.HasValue)
                query = query.Where(l => l.HasDedicatedGpu == hasGpu.Value);

            ViewBag.Brands = await _context.Laptops.AsNoTracking().Select(l => l.Brand).Distinct().OrderBy(b => b).ToListAsync();
            ViewBag.Query = q;
            ViewBag.SelectedBrand = brand;
            ViewBag.HasGpu = hasGpu;

            var list = await query.OrderByDescending(l => l.IsActive).ThenBy(l => l.PriceVnd).ToListAsync();
            return View(list);
        }

        [HttpGet]
        public IActionResult Create() => View(new Laptop
        {
            RamGb = 16, SsdGb = 512, ScreenSizeInch = 14.0m, ColorGamutPercent = 100, WeightKg = 1.50m, BatteryHours = 8.0m,
            CpuScore = 70, GpuScore = 45, PortabilityScore = 80, DisplayScore = 80, ImageUrl = "/images/laptops/ultrabook.svg", IsActive = true
        });

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Laptop input, IFormFile? imageFile)
        {
            if (imageFile != null && imageFile.Length > 0)
            {
                var (relUrl, err) = await ImageUploadHelper.SaveProductImageAsync(imageFile, _env.WebRootPath, "laptops", $"{input.Brand}-{input.Model}");
                if (!string.IsNullOrEmpty(err)) ModelState.AddModelError("ImageUrl", err);
                else if (!string.IsNullOrEmpty(relUrl)) input.ImageUrl = relUrl;
            }
            if (!ModelState.IsValid) return View(input);
            input.CreatedAt = DateTime.UtcNow;
            input.PriceUpdatedAt = DateTime.UtcNow;
            input.PriceSource ??= "Giá tham khảo thị trường VN";
            _context.Laptops.Add(input);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"Đã thêm Laptop '{input.Brand} {input.Model}'.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var laptop = await _context.Laptops.FindAsync(id);
            if (laptop == null) return NotFound();
            return View(laptop);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Laptop input, IFormFile? imageFile)
        {
            if (id != input.Id) return BadRequest();
            if (imageFile != null && imageFile.Length > 0)
            {
                var (relUrl, err) = await ImageUploadHelper.SaveProductImageAsync(imageFile, _env.WebRootPath, "laptops", $"{input.Brand}-{input.Model}");
                if (!string.IsNullOrEmpty(err)) ModelState.AddModelError("ImageUrl", err);
                else if (!string.IsNullOrEmpty(relUrl)) input.ImageUrl = relUrl;
            }
            if (!ModelState.IsValid) return View(input);

            input.PriceUpdatedAt = DateTime.UtcNow;
            input.PriceSource ??= "Giá tham khảo thị trường VN";
            _context.Laptops.Update(input);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"Đã cập nhật Laptop '{input.Brand} {input.Model}'.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var laptop = await _context.Laptops.FindAsync(id);
            if (laptop != null)
            {
                _context.Laptops.Remove(laptop);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Đã xóa Laptop '{laptop.Brand} {laptop.Model}'.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
