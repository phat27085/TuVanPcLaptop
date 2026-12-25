using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TuVanPcLaptop.Data;
using TuVanPcLaptop.Helpers;
using TuVanPcLaptop.Models;
using TuVanPcLaptop.Models.ViewModels;

namespace TuVanPcLaptop.Controllers
{
    public class GuideController : Controller
    {
        private readonly ApplicationDbContext _context;

        public GuideController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string? q, string? category)
        {
            var vm = new GuideIndexViewModel
            {
                Query = q?.Trim(),
                SelectedCategory = string.IsNullOrWhiteSpace(category) ? null : category.Trim()
            };

            try
            {
                var published = await _context.Guides
                    .AsNoTracking()
                    .Where(g => g.IsPublished)
                    .OrderByDescending(g => g.UpdatedAt)
                    .ThenBy(g => g.Id)
                    .ToListAsync();

                vm.TotalPublishedCount = published.Count;
                vm.CategoryCounts = Guide.ValidCategories.ToDictionary(
                    c => c,
                    c => published.Count(g => string.Equals(g.Category, c, StringComparison.OrdinalIgnoreCase)));

                IEnumerable<Guide> filtered = published;
                if (!string.IsNullOrWhiteSpace(vm.SelectedCategory))
                {
                    filtered = filtered.Where(g => string.Equals(g.Category, vm.SelectedCategory, StringComparison.OrdinalIgnoreCase));
                }

                if (!string.IsNullOrWhiteSpace(vm.Query))
                {
                    var normKw = GuideContentHelper.NormalizeSearchText(vm.Query);
                    if (!string.IsNullOrEmpty(normKw))
                    {
                        filtered = filtered.Where(g =>
                            GuideContentHelper.NormalizeSearchText(g.Title).Contains(normKw, StringComparison.Ordinal) ||
                            GuideContentHelper.NormalizeSearchText(g.Summary).Contains(normKw, StringComparison.Ordinal) ||
                            GuideContentHelper.NormalizeSearchText(g.Content).Contains(normKw, StringComparison.Ordinal) ||
                            g.Slug.Contains(normKw, StringComparison.OrdinalIgnoreCase));
                    }
                }

                var filteredList = filtered.ToList();
                vm.DictionaryItems = filteredList
                    .Where(g => string.Equals(g.Category, Guide.DictionaryCategory, StringComparison.OrdinalIgnoreCase))
                    .OrderBy(g => g.Id)
                    .ToList();
                vm.ArticleItems = filteredList
                    .Where(g => !string.Equals(g.Category, Guide.DictionaryCategory, StringComparison.OrdinalIgnoreCase))
                    .OrderBy(g => g.Id)
                    .ToList();
            }
            catch
            {
                vm.DatabaseWarning = "Chưa kết nối được cơ sở dữ liệu TuVanPcLaptopDB hoặc chưa tạo bảng Guides. Vui lòng chạy Database/Archive/Update_Guides.sql (hoặc Database/TuVanPcLaptop.sql) trên SSMS.";
            }

            return View(vm);
        }

        [HttpGet("/Guide/Details/{slug}")]
        public async Task<IActionResult> Details(string slug)
        {
            if (string.IsNullOrWhiteSpace(slug)) return NotFound();

            var guide = await _context.Guides
                .FirstOrDefaultAsync(g => g.Slug == slug && g.IsPublished);
            if (guide == null) return NotFound();

            guide.ViewCount += 1;
            await _context.SaveChangesAsync();

            var related = await _context.Guides
                .AsNoTracking()
                .Where(g => g.IsPublished && g.Id != guide.Id)
                .OrderByDescending(g => g.Category == guide.Category)
                .ThenByDescending(g => g.ViewCount)
                .ThenBy(g => g.Id)
                .Take(3)
                .ToListAsync();

            return View(new GuideDetailsViewModel
            {
                Guide = guide,
                RelatedGuides = related
            });
        }
    }
}
