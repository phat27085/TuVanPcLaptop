using System.Diagnostics;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TuVanPcLaptop.Data;
using TuVanPcLaptop.Models;

namespace TuVanPcLaptop.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var studentPool = await _context.Laptops
                    .AsNoTracking()
                    .Where(l => l.IsActive && l.PriceVnd >= 13_000_000m && l.PriceVnd <= 23_000_000m)
                    .ToListAsync();

                var featured = new List<Laptop>();
                void AddUnique(Laptop? candidate)
                {
                    if (candidate != null && featured.All(f => f.Id != candidate.Id))
                    {
                        featured.Add(candidate);
                    }
                }

                // 1. Đại diện CNTT (16–20tr, RAM >= 16GB, cân bằng hiệu năng & cơ động)
                AddUnique(studentPool
                    .Where(l => !l.HasDedicatedGpu && l.RamGb >= 16 && l.PriceVnd >= 16_000_000m && l.PriceVnd <= 20_000_000m)
                    .OrderByDescending(l => l.CpuScore + l.PortabilityScore)
                    .FirstOrDefault());

                // 2. Đại diện Đồ họa / Kỹ thuật (có GPU rời)
                AddUnique(studentPool
                    .Where(l => l.HasDedicatedGpu && featured.All(f => f.Id != l.Id))
                    .OrderByDescending(l => l.GpuScore + l.DisplayScore)
                    .FirstOrDefault());

                // 3. Đại diện Siêu nhẹ / Văn phòng
                AddUnique(studentPool
                    .Where(l => !l.HasDedicatedGpu && featured.All(f => f.Id != l.Id))
                    .OrderByDescending(l => l.PortabilityScore + l.DisplayScore)
                    .FirstOrDefault());

                // 4. Đại diện Tiết kiệm (<= 15.5 triệu)
                AddUnique(studentPool
                    .Where(l => l.PriceVnd <= 15_500_000m && featured.All(f => f.Id != l.Id))
                    .OrderByDescending(l => l.DisplayScore + l.CpuScore)
                    .FirstOrDefault());

                // Bù nếu còn thiếu đủ 4 máy
                foreach (var fallback in studentPool.OrderByDescending(l => l.CpuScore + l.DisplayScore))
                {
                    if (featured.Count >= 4) break;
                    AddUnique(fallback);
                }

                ViewBag.FeaturedLaptops = featured;
            }
            catch
            {
                ViewBag.FeaturedLaptops = new List<Laptop>();
            }

            return View();
        }

        private static readonly string[] ApiPathPrefixes =
        [
            "/AiChat/",
            "/Feedback/",
            "/Laptop/ToggleFavorite",
            "/Account/UpdateFavoriteNote",
            "/PcBuilder/GetComponents",
            "/PcBuilder/Validate",
            "/PcBuilder/AutoBuild",
            "/PcBuilder/ResolveBuild",
            "/PcBuilder/SaveBuild",
            "/PcBuilder/ToggleLike"
        ];

        internal static bool IsApiOrAjaxRequest(HttpRequest request, string? originalPath)
        {
            if (!string.IsNullOrEmpty(originalPath))
            {
                foreach (var prefix in ApiPathPrefixes)
                {
                    if (originalPath.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                    {
                        return true;
                    }
                }
            }

            if (string.Equals(request.Headers["X-Requested-With"], "XMLHttpRequest", StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            var accept = request.Headers.Accept.ToString();
            return accept.Contains("application/json", StringComparison.OrdinalIgnoreCase)
                && !accept.Contains("text/html", StringComparison.OrdinalIgnoreCase);
        }

        [Route("/Home/StatusCodePage")]
        public IActionResult StatusCodePage(int code)
        {
            Response.StatusCode = code;
            var originalPath = HttpContext.Features.Get<IStatusCodeReExecuteFeature>()?.OriginalPath;
            if (IsApiOrAjaxRequest(Request, originalPath))
            {
                return Json(new
                {
                    success = false,
                    error = code == 404
                        ? "Không tìm thấy tài nguyên hoặc đường dẫn API."
                        : $"Yêu cầu không hợp lệ (HTTP {code}).",
                    statusCode = code
                });
            }

            if (code == 404)
            {
                return View("~/Views/Shared/NotFound.cshtml");
            }
            return View("Error", new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
