using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TuVanPcLaptop.Data;
using TuVanPcLaptop.Helpers;
using TuVanPcLaptop.Models;

namespace TuVanPcLaptop.Areas.Admin.Controllers
{
    public class ComponentsController : AdminBaseController
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;

        public ComponentsController(ApplicationDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        public async Task<IActionResult> Index(string? q, string? category, string? brand)
        {
            var query = _context.PcComponents.AsNoTracking().AsQueryable();
            if (!string.IsNullOrWhiteSpace(q))
                query = query.Where(c => c.Name.Contains(q) || (c.SpecsSummary != null && c.SpecsSummary.Contains(q)));
            if (!string.IsNullOrWhiteSpace(category))
                query = query.Where(c => c.Category == category);
            if (!string.IsNullOrWhiteSpace(brand))
                query = query.Where(c => c.Brand == brand);

            ViewBag.Categories = new[] { "CPU", "Mainboard", "RAM", "VGA", "SSD", "PSU", "Case", "Monitor" };
            ViewBag.Brands = await _context.PcComponents.AsNoTracking().Select(c => c.Brand).Distinct().OrderBy(b => b).ToListAsync();
            ViewBag.Query = q;
            ViewBag.SelectedCategory = category;
            ViewBag.SelectedBrand = brand;

            var list = await query.OrderBy(c => c.Category).ThenBy(c => c.PriceVnd).ToListAsync();
            return View(list);
        }

        [HttpGet]
        public IActionResult Create() => View(new PcComponent { PerformanceScore = 70, IsActive = true });

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PcComponent model, IFormFile? imageFile)
        {
            if (imageFile != null && imageFile.Length > 0)
            {
                var (relUrl, err) = await ImageUploadHelper.SaveProductImageAsync(imageFile, _env.WebRootPath, "components", $"{model.Category}-{model.Name}");
                if (!string.IsNullOrEmpty(err)) ModelState.AddModelError("ImageUrl", err);
                else if (!string.IsNullOrEmpty(relUrl)) model.ImageUrl = relUrl;
            }
            if (!ModelState.IsValid) return View(model);
            model.PriceUpdatedAt = DateTime.UtcNow;
            model.PriceSource ??= "Giá tham khảo thị trường VN";
            _context.PcComponents.Add(model);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"Đã thêm linh kiện '{model.Name}'.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var comp = await _context.PcComponents.FindAsync(id);
            if (comp == null) return NotFound();
            return View(comp);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, PcComponent model, IFormFile? imageFile)
        {
            if (id != model.Id) return BadRequest();
            if (imageFile != null && imageFile.Length > 0)
            {
                var (relUrl, err) = await ImageUploadHelper.SaveProductImageAsync(imageFile, _env.WebRootPath, "components", $"{model.Category}-{model.Name}");
                if (!string.IsNullOrEmpty(err)) ModelState.AddModelError("ImageUrl", err);
                else if (!string.IsNullOrEmpty(relUrl)) model.ImageUrl = relUrl;
            }
            if (!ModelState.IsValid) return View(model);

            model.PriceUpdatedAt = DateTime.UtcNow;
            model.PriceSource ??= "Giá tham khảo thị trường VN";
            _context.PcComponents.Update(model);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"Đã cập nhật linh kiện '{model.Name}'.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var comp = await _context.PcComponents.FindAsync(id);
            if (comp == null) return NotFound();

            bool usedInBuild = await _context.SavedBuildItems.AnyAsync(i => i.PcComponentId == id);
            if (usedInBuild)
            {
                comp.IsActive = false;
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Linh kiện '{comp.Name}' đang nằm trong cấu hình đã lưu nên được chuyển sang Ẩn.";
            }
            else
            {
                _context.PcComponents.Remove(comp);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Đã xóa linh kiện '{comp.Name}'.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
