using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TuVanPcLaptop.Data;
using TuVanPcLaptop.Models;

namespace TuVanPcLaptop.Areas.Admin.Controllers
{
    public class SoftwaresController : AdminBaseController
    {
        private readonly ApplicationDbContext _context;

        public SoftwaresController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var list = await _context.Softwares.AsNoTracking().OrderBy(s => s.Category).ThenBy(s => s.Name).ToListAsync();
            return View(list);
        }

        [HttpGet]
        public IActionResult Create() => View(new Software());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Software model)
        {
            ValidateSoftware(model);
            if (await _context.Softwares.AnyAsync(s => s.Name == model.Name))
                ModelState.AddModelError(nameof(model.Name), "Tên phần mềm đã tồn tại.");

            if (!ModelState.IsValid) return View(model);

            _context.Softwares.Add(model);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"Đã thêm phần mềm '{model.Name}'.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var sw = await _context.Softwares.FindAsync(id);
            if (sw == null) return NotFound();
            return View(sw);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Software model)
        {
            if (id != model.Id) return BadRequest();
            ValidateSoftware(model);
            if (await _context.Softwares.AnyAsync(s => s.Name == model.Name && s.Id != id))
                ModelState.AddModelError(nameof(model.Name), "Tên phần mềm đã tồn tại.");

            if (!ModelState.IsValid) return View(model);

            _context.Softwares.Update(model);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"Đã cập nhật phần mềm '{model.Name}'.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var sw = await _context.Softwares.FindAsync(id);
            if (sw != null)
            {
                _context.Softwares.Remove(sw);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Đã xóa phần mềm '{sw.Name}'.";
            }
            return RedirectToAction(nameof(Index));
        }

        private void ValidateSoftware(Software s)
        {
            if (s.RecRamGb < s.MinRamGb)
                ModelState.AddModelError(nameof(s.RecRamGb), "RAM khuyến nghị phải >= RAM tối thiểu.");
            if (s.RecCpuScore < s.MinCpuScore)
                ModelState.AddModelError(nameof(s.RecCpuScore), "Điểm CPU khuyến nghị phải >= tối thiểu.");
            if (s.RecGpuScore < s.MinGpuScore)
                ModelState.AddModelError(nameof(s.RecGpuScore), "Điểm GPU khuyến nghị phải >= tối thiểu.");
        }
    }
}
