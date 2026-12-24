using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TuVanPcLaptop.Data;
using TuVanPcLaptop.Helpers;
using TuVanPcLaptop.Models;

namespace TuVanPcLaptop.Areas.Admin.Controllers
{
    public class GuidesController : AdminBaseController
    {
        private readonly ApplicationDbContext _context;

        public GuidesController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string? q, string? category, bool? published)
        {
            var query = _context.Guides.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(q))
            {
                var kw = q.Trim();
                query = query.Where(g => g.Title.Contains(kw) || g.Summary.Contains(kw) || g.Slug.Contains(kw));
            }
            if (!string.IsNullOrWhiteSpace(category))
            {
                query = query.Where(g => g.Category == category);
            }
            if (published.HasValue)
            {
                query = query.Where(g => g.IsPublished == published.Value);
            }

            ViewBag.Query = q;
            ViewBag.SelectedCategory = category;
            ViewBag.Published = published;

            var list = await query
                .OrderByDescending(g => g.UpdatedAt)
                .ThenByDescending(g => g.Id)
                .ToListAsync();
            return View(list);
        }

        [HttpGet]
        public IActionResult Create() => View(new Guide());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Guide model)
        {
            NormalizeAndValidate(model);

            if (!string.IsNullOrWhiteSpace(model.Slug) &&
                await _context.Guides.AnyAsync(g => g.Slug == model.Slug))
            {
                ModelState.AddModelError(nameof(Guide.Slug), "Slug này đã tồn tại, vui lòng chọn đường dẫn khác.");
            }

            if (!ModelState.IsValid) return View(model);

            model.CreatedAt = DateTime.UtcNow;
            model.UpdatedAt = DateTime.UtcNow;
            model.ViewCount = 0;

            _context.Guides.Add(model);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"Đã thêm bài cẩm nang '{model.Title}'.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var guide = await _context.Guides.FindAsync(id);
            if (guide == null) return NotFound();
            return View(guide);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Guide model)
        {
            if (id != model.Id) return BadRequest();

            NormalizeAndValidate(model);

            if (!string.IsNullOrWhiteSpace(model.Slug) &&
                await _context.Guides.AnyAsync(g => g.Slug == model.Slug && g.Id != id))
            {
                ModelState.AddModelError(nameof(Guide.Slug), "Slug này đã thuộc về bài viết khác.");
            }

            if (!ModelState.IsValid) return View(model);

            var existing = await _context.Guides.FindAsync(id);
            if (existing == null) return NotFound();

            existing.Title = model.Title.Trim();
            existing.Slug = model.Slug;
            existing.Category = model.Category;
            existing.Summary = model.Summary.Trim();
            existing.Content = model.Content.Trim();
            existing.IconName = string.IsNullOrWhiteSpace(model.IconName) ? "bi-book" : model.IconName.Trim();
            existing.ReadingMinutes = model.ReadingMinutes;
            existing.IsPublished = model.IsPublished;
            existing.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"Đã cập nhật bài cẩm nang '{existing.Title}'.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var guide = await _context.Guides.FindAsync(id);
            if (guide != null)
            {
                _context.Guides.Remove(guide);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Đã xóa bài cẩm nang '{guide.Title}'.";
            }
            return RedirectToAction(nameof(Index));
        }

        private void NormalizeAndValidate(Guide model)
        {
            model.Title = (model.Title ?? string.Empty).Trim();
            model.Summary = (model.Summary ?? string.Empty).Trim();
            model.Content = (model.Content ?? string.Empty).Trim();
            model.IconName = string.IsNullOrWhiteSpace(model.IconName) ? "bi-book" : model.IconName.Trim();

            if (!Guide.ValidCategories.Contains(model.Category))
            {
                ModelState.AddModelError(nameof(Guide.Category), "Danh mục không hợp lệ.");
            }

            if (string.IsNullOrWhiteSpace(model.Slug))
            {
                model.Slug = GuideContentHelper.ToSlug(model.Title);
                ModelState.Remove(nameof(Guide.Slug));
            }
            else
            {
                model.Slug = GuideContentHelper.ToSlug(model.Slug);
                ModelState.Remove(nameof(Guide.Slug));
            }

            if (string.IsNullOrWhiteSpace(model.Slug))
            {
                ModelState.AddModelError(nameof(Guide.Slug), "Không thể tạo Slug từ tiêu đề. Vui lòng nhập Slug hợp lệ.");
            }
        }
    }
}
