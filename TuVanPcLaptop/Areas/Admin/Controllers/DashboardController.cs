using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TuVanPcLaptop.Areas.Admin.Models;
using TuVanPcLaptop.Data;

namespace TuVanPcLaptop.Areas.Admin.Controllers
{
    public class DashboardController : AdminBaseController
    {
        private readonly ApplicationDbContext _context;

        public DashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var logs = await _context.ConsultationLogs
                .AsNoTracking()
                .Include(l => l.Major)
                .ToListAsync();

            var builds = await _context.SavedBuilds
                .AsNoTracking()
                .ToListAsync();

            var majorStats = logs
                .GroupBy(l => l.Major.Name)
                .Select(g => new { Major = g.Key, Count = g.Count() })
                .OrderByDescending(x => x.Count)
                .ToList();

            var allBudgets = logs.Select(l => l.BudgetVnd).Concat(builds.Select(b => b.TotalPrice)).ToList();
            int bUnder15 = allBudgets.Count(b => b < 15_000_000m);
            int b15To20 = allBudgets.Count(b => b >= 15_000_000m && b < 20_000_000m);
            int b20To25 = allBudgets.Count(b => b >= 20_000_000m && b < 25_000_000m);
            int b25To30 = allBudgets.Count(b => b >= 25_000_000m && b <= 30_000_000m);
            int bOver30 = allBudgets.Count(b => b > 30_000_000m);

            var feedbacks = await _context.RecommendationFeedbacks.AsNoTracking().ToListAsync();
            int totalFb = feedbacks.Count;
            int helpfulFb = feedbacks.Count(f => f.IsHelpful);
            double? satPct = totalFb > 0 ? Math.Round(helpfulFb * 100.0 / totalFb, 1) : null;

            var vm = new AdminDashboardViewModel
            {
                TotalLaptops = await _context.Laptops.CountAsync(l => l.IsActive),
                TotalComponents = await _context.PcComponents.CountAsync(c => c.IsActive),
                TotalConsultations = logs.Count,
                TotalSavedBuilds = builds.Count,
                TotalFeedbacks = totalFb,
                HelpfulFeedbacks = helpfulFb,
                SatisfactionRatePercent = satPct,
                MajorLabels = majorStats.Select(x => x.Major).ToList(),
                MajorCounts = majorStats.Select(x => x.Count).ToList(),
                BudgetLabels = new List<string> { "< 15 triệu", "15–20 triệu", "20–25 triệu", "25–30 triệu", "> 30 triệu" },
                BudgetCounts = new List<int> { bUnder15, b15To20, b20To25, b25To30, bOver30 },
                RecentConsultations = logs.OrderByDescending(l => l.CreatedAt).Take(10).ToList()
            };

            return View(vm);
        }
    }
}
