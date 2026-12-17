using System.Diagnostics;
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
                ViewBag.LaptopCount = await _context.Laptops.CountAsync(l => l.IsActive);
                ViewBag.ComponentCount = await _context.PcComponents.CountAsync(c => c.IsActive);
                ViewBag.SoftwareCount = await _context.Softwares.CountAsync();
                ViewBag.MajorCount = await _context.Majors.CountAsync(m => m.IsActive);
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

                var maxLapDate = await _context.Laptops.AsNoTracking().MaxAsync(l => (DateTime?)l.PriceUpdatedAt);
                var maxCompDate = await _context.PcComponents.AsNoTracking().MaxAsync(c => (DateTime?)c.PriceUpdatedAt);
                ViewBag.MaxPriceUpdatedAt = (maxLapDate, maxCompDate) switch
                {
                    (DateTime a, DateTime b) => a > b ? a : b,
                    (DateTime a, null) => a,
                    (null, DateTime b) => b,
                    _ => (DateTime?)null
                };

                ViewBag.DbReady = true;
            }
            catch
            {
                ViewBag.LaptopCount = 28;
                ViewBag.ComponentCount = 64;
                ViewBag.SoftwareCount = 12;
                ViewBag.MajorCount = 5;
                ViewBag.FeaturedLaptops = new List<Laptop>();
                ViewBag.MaxPriceUpdatedAt = (DateTime?)null;
                ViewBag.DbReady = false;
            }

            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
