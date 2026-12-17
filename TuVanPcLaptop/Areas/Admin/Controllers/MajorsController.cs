using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TuVanPcLaptop.Data;
using TuVanPcLaptop.Models;

namespace TuVanPcLaptop.Areas.Admin.Controllers
{
    public class MajorsController : AdminBaseController
    {
        private readonly ApplicationDbContext _context;

        public MajorsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var majors = await _context.Majors
                .AsNoTracking()
                .Include(m => m.MajorSoftwares)
                .OrderBy(m => m.Id)
                .ToListAsync();
            return View(majors);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            ViewBag.Softwares = await _context.Softwares.AsNoTracking().OrderBy(s => s.Name).ToListAsync();
            return View(new Major
            {
                WeightCpu = 25, WeightGpu = 15, WeightRam = 20, WeightPortability = 15, WeightDisplay = 15, WeightPrice = 10,
                BudgetCpuPct = 26, BudgetGpuPct = 22, BudgetMainPct = 14, BudgetRamPct = 14, BudgetSsdPct = 10, BudgetPsuPct = 8, BudgetCasePct = 6,
                IsActive = true
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Major model, int[] selectedSoftwareIds)
        {
            ValidateMajorSums(model);
            if (await _context.Majors.AnyAsync(m => m.Code == model.Code))
                ModelState.AddModelError(nameof(model.Code), "Mã ngành đã tồn tại.");

            if (!ModelState.IsValid)
            {
                ViewBag.Softwares = await _context.Softwares.AsNoTracking().OrderBy(s => s.Name).ToListAsync();
                ViewBag.SelectedSoftwareIds = selectedSoftwareIds;
                return View(model);
            }

            _context.Majors.Add(model);
            await _context.SaveChangesAsync();

            foreach (var swId in selectedSoftwareIds.Distinct())
            {
                _context.MajorSoftwares.Add(new MajorSoftware { MajorId = model.Id, SoftwareId = swId, IsCore = true });
            }
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Đã thêm ngành học '{model.Name}'.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var major = await _context.Majors.Include(m => m.MajorSoftwares).FirstOrDefaultAsync(m => m.Id == id);
            if (major == null) return NotFound();

            ViewBag.Softwares = await _context.Softwares.AsNoTracking().OrderBy(s => s.Name).ToListAsync();
            ViewBag.SelectedSoftwareIds = major.MajorSoftwares.Select(ms => ms.SoftwareId).ToArray();
            return View(major);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Major model, int[] selectedSoftwareIds)
        {
            if (id != model.Id) return BadRequest();
            ValidateMajorSums(model);

            if (await _context.Majors.AnyAsync(m => m.Code == model.Code && m.Id != id))
                ModelState.AddModelError(nameof(model.Code), "Mã ngành đã tồn tại.");

            if (!ModelState.IsValid)
            {
                ViewBag.Softwares = await _context.Softwares.AsNoTracking().OrderBy(s => s.Name).ToListAsync();
                ViewBag.SelectedSoftwareIds = selectedSoftwareIds;
                return View(model);
            }

            var existing = await _context.Majors.Include(m => m.MajorSoftwares).FirstOrDefaultAsync(m => m.Id == id);
            if (existing == null) return NotFound();

            existing.Code = model.Code;
            existing.Name = model.Name;
            existing.Description = model.Description;
            existing.IconName = model.IconName;
            existing.WeightCpu = model.WeightCpu;
            existing.WeightGpu = model.WeightGpu;
            existing.WeightRam = model.WeightRam;
            existing.WeightPortability = model.WeightPortability;
            existing.WeightDisplay = model.WeightDisplay;
            existing.WeightPrice = model.WeightPrice;
            existing.BudgetCpuPct = model.BudgetCpuPct;
            existing.BudgetGpuPct = model.BudgetGpuPct;
            existing.BudgetMainPct = model.BudgetMainPct;
            existing.BudgetRamPct = model.BudgetRamPct;
            existing.BudgetSsdPct = model.BudgetSsdPct;
            existing.BudgetPsuPct = model.BudgetPsuPct;
            existing.BudgetCasePct = model.BudgetCasePct;
            existing.IsActive = model.IsActive;

            existing.MajorSoftwares.Clear();
            foreach (var swId in selectedSoftwareIds.Distinct())
            {
                existing.MajorSoftwares.Add(new MajorSoftware { MajorId = id, SoftwareId = swId, IsCore = true });
            }

            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"Đã cập nhật ma trận trọng số cho ngành '{existing.Name}'.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var major = await _context.Majors.FindAsync(id);
            if (major == null) return NotFound();

            bool hasLogs = await _context.ConsultationLogs.AnyAsync(l => l.MajorId == id);
            if (hasLogs)
            {
                major.IsActive = false;
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Ngành '{major.Name}' đã có dữ liệu lịch sử tư vấn nên được chuyển sang trạng thái Ẩn.";
            }
            else
            {
                _context.Majors.Remove(major);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Đã xóa ngành '{major.Name}'.";
            }

            return RedirectToAction(nameof(Index));
        }

        private void ValidateMajorSums(Major m)
        {
            int weightSum = m.WeightCpu + m.WeightGpu + m.WeightRam + m.WeightPortability + m.WeightDisplay + m.WeightPrice;
            if (weightSum != 100)
                ModelState.AddModelError(string.Empty, $"Tổng 6 trọng số chấm điểm Laptop phải bằng 100% (hiện tại: {weightSum}%).");

            int budgetSum = m.BudgetCpuPct + m.BudgetGpuPct + m.BudgetMainPct + m.BudgetRamPct + m.BudgetSsdPct + m.BudgetPsuPct + m.BudgetCasePct;
            if (budgetSum != 100)
                ModelState.AddModelError(string.Empty, $"Tổng 7 tỷ lệ ngân sách Auto-Build PC phải bằng 100% (hiện tại: {budgetSum}%).");
        }
    }
}
