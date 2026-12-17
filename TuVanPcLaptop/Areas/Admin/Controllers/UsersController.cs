using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TuVanPcLaptop.Models;

namespace TuVanPcLaptop.Areas.Admin.Controllers
{
    public class AdminUserRowViewModel
    {
        public string Id { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = "User";
        public bool IsLocked { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsCurrentAdmin { get; set; }
    }

    public class UsersController : AdminBaseController
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public UsersController(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        public async Task<IActionResult> Index(string? q)
        {
            var currentId = _userManager.GetUserId(User);
            var query = _userManager.Users.AsNoTracking().AsQueryable();
            if (!string.IsNullOrWhiteSpace(q))
            {
                query = query.Where(u => (u.FullName != null && u.FullName.Contains(q)) || (u.Email != null && u.Email.Contains(q)));
            }

            var users = await query.OrderByDescending(u => u.CreatedAt).ToListAsync();
            var rows = new List<AdminUserRowViewModel>();

            foreach (var u in users)
            {
                var roles = await _userManager.GetRolesAsync(u);
                rows.Add(new AdminUserRowViewModel
                {
                    Id = u.Id,
                    FullName = u.FullName ?? "",
                    Email = u.Email ?? u.UserName ?? "",
                    Role = roles.FirstOrDefault() ?? "User",
                    IsLocked = u.LockoutEnd.HasValue && u.LockoutEnd.Value > DateTimeOffset.UtcNow,
                    CreatedAt = u.CreatedAt,
                    IsCurrentAdmin = u.Id == currentId
                });
            }

            ViewBag.Query = q;
            return View(rows);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleLock(string id)
        {
            var currentId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(id) || id == currentId)
            {
                TempData["ErrorMessage"] = "Không thể tự khóa tài khoản Quản trị viên đang đăng nhập.";
                return RedirectToAction(nameof(Index));
            }

            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();

            bool currentlyLocked = user.LockoutEnd.HasValue && user.LockoutEnd.Value > DateTimeOffset.UtcNow;
            if (currentlyLocked)
            {
                await _userManager.SetLockoutEndDateAsync(user, null);
                await _userManager.ResetAccessFailedCountAsync(user);
                TempData["SuccessMessage"] = $"Đã mở khóa tài khoản '{user.Email}'.";
            }
            else
            {
                await _userManager.SetLockoutEnabledAsync(user, true);
                await _userManager.SetLockoutEndDateAsync(user, DateTimeOffset.UtcNow.AddYears(100));
                TempData["SuccessMessage"] = $"Đã khóa tài khoản '{user.Email}'.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
