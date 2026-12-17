using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TuVanPcLaptop.Data;
using TuVanPcLaptop.Helpers;
using TuVanPcLaptop.Services;

namespace TuVanPcLaptop.Areas.Admin.Controllers
{
    public class CommunityBuildsController : AdminBaseController
    {
        private readonly ApplicationDbContext _context;
        private readonly IPcBuilderService _pcBuilderService;

        public CommunityBuildsController(ApplicationDbContext context, IPcBuilderService pcBuilderService)
        {
            _context = context;
            _pcBuilderService = pcBuilderService;
        }

        public async Task<IActionResult> Index()
        {
            var builds = await _context.SavedBuilds
                .AsNoTracking()
                .Include(b => b.Major)
                .Include(b => b.User)
                .Include(b => b.Items).ThenInclude(i => i.PcComponent)
                .Where(b => b.IsPublic)
                .OrderByDescending(b => b.LikesCount)
                .ThenByDescending(b => b.CreatedAt)
                .ToListAsync();

            var validations = new Dictionary<int, BuildValidationResult>();
            foreach (var b in builds)
            {
                validations[b.Id] = _pcBuilderService.ValidateBuildFromMap(BuildMappingHelper.ToComponentMap(b.Items));
            }
            ViewBag.Validations = validations;
            return View(builds);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Unpublish(int id)
        {
            var build = await _context.SavedBuilds.FindAsync(id);
            if (build == null) return NotFound();

            build.IsPublic = false;
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"Đã gỡ cấu hình '{build.BuildName}' khỏi Thư viện Cộng đồng.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var build = await _context.SavedBuilds.FindAsync(id);
            if (build == null) return NotFound();

            _context.SavedBuilds.Remove(build);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"Đã xóa cấu hình '{build.BuildName}'.";
            return RedirectToAction(nameof(Index));
        }
    }
}
