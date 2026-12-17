using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TuVanPcLaptop.Data;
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

    public class AdminUserCreateViewModel
    {
        [Required(ErrorMessage = "Vui lòng nhập họ tên.")]
        [StringLength(120)]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập Email.")]
        [EmailAddress(ErrorMessage = "Email không hợp lệ.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng chọn quyền.")]
        public string Role { get; set; } = "User";

        [Required(ErrorMessage = "Vui lòng nhập mật khẩu.")]
        [StringLength(100, MinimumLength = 8, ErrorMessage = "Mật khẩu phải có ít nhất 8 ký tự.")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;
    }

    public class AdminUserEditViewModel
    {
        public string Id { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập họ tên.")]
        [StringLength(120)]
        public string FullName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng chọn quyền.")]
        public string Role { get; set; } = "User";

        [DataType(DataType.Password)]
        public string? NewPassword { get; set; }

        public bool IsCurrentAdmin { get; set; }
    }

    public class UsersController : AdminBaseController
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ApplicationDbContext _context;

        public UsersController(UserManager<ApplicationUser> userManager, ApplicationDbContext context)
        {
            _userManager = userManager;
            _context = context;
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

        public IActionResult Create()
        {
            return View(new AdminUserCreateViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(AdminUserCreateViewModel model)
        {
            var role = model.Role == "Admin" ? "Admin" : "User";
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = new ApplicationUser
            {
                UserName = model.Email.Trim(),
                Email = model.Email.Trim(),
                FullName = model.FullName.Trim(),
                EmailConfirmed = true,
                CreatedAt = DateTime.UtcNow
            };

            var createRes = await _userManager.CreateAsync(user, model.Password);
            if (!createRes.Succeeded)
            {
                foreach (var err in createRes.Errors)
                {
                    ModelState.AddModelError(string.Empty, err.Description);
                }
                return View(model);
            }

            await _userManager.AddToRoleAsync(user, role);
            TempData["SuccessMessage"] = $"Đã tạo tài khoản '{user.Email}' với quyền {role}.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(string id)
        {
            if (string.IsNullOrEmpty(id)) return NotFound();
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();

            var roles = await _userManager.GetRolesAsync(user);
            var currentId = _userManager.GetUserId(User);

            return View(new AdminUserEditViewModel
            {
                Id = user.Id,
                FullName = user.FullName ?? "",
                Email = user.Email ?? user.UserName ?? "",
                Role = roles.FirstOrDefault() ?? "User",
                IsCurrentAdmin = user.Id == currentId
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(AdminUserEditViewModel model)
        {
            var user = await _userManager.FindByIdAsync(model.Id);
            if (user == null) return NotFound();

            var currentId = _userManager.GetUserId(User);
            model.IsCurrentAdmin = user.Id == currentId;
            model.Email = user.Email ?? user.UserName ?? "";

            var targetRole = model.Role == "Admin" ? "Admin" : "User";
            if (model.IsCurrentAdmin && targetRole != "Admin")
            {
                ModelState.AddModelError(nameof(model.Role), "Không thể tự hạ quyền Quản trị viên đang đăng nhập.");
            }

            // Kiểm tra mật khẩu mới qua PasswordValidators TRƯỚC khi lưu để chống lưu dở dang (Partial Save)
            if (!string.IsNullOrWhiteSpace(model.NewPassword))
            {
                foreach (var validator in _userManager.PasswordValidators)
                {
                    var passCheck = await validator.ValidateAsync(_userManager, user, model.NewPassword);
                    if (!passCheck.Succeeded)
                    {
                        foreach (var err in passCheck.Errors)
                        {
                            ModelState.AddModelError(nameof(model.NewPassword), err.Description);
                        }
                    }
                }
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            user.FullName = model.FullName.Trim();
            var updateRes = await _userManager.UpdateAsync(user);
            if (!updateRes.Succeeded)
            {
                foreach (var err in updateRes.Errors)
                {
                    ModelState.AddModelError(string.Empty, err.Description);
                }
                return View(model);
            }

            if (!model.IsCurrentAdmin)
            {
                var currentRoles = await _userManager.GetRolesAsync(user);
                if (!currentRoles.Contains(targetRole))
                {
                    if (currentRoles.Count > 0)
                        await _userManager.RemoveFromRolesAsync(user, currentRoles);
                    await _userManager.AddToRoleAsync(user, targetRole);
                }
            }

            if (!string.IsNullOrWhiteSpace(model.NewPassword))
            {
                var resetToken = await _userManager.GeneratePasswordResetTokenAsync(user);
                var resetRes = await _userManager.ResetPasswordAsync(user, resetToken, model.NewPassword);
                if (!resetRes.Succeeded)
                {
                    foreach (var err in resetRes.Errors)
                    {
                        ModelState.AddModelError(nameof(model.NewPassword), err.Description);
                    }
                    return View(model);
                }
            }

            TempData["SuccessMessage"] = $"Đã cập nhật tài khoản '{user.Email}'.";
            return RedirectToAction(nameof(Index));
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

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(string id)
        {
            var currentId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(id) || id == currentId)
            {
                TempData["ErrorMessage"] = "Không thể tự xóa tài khoản Quản trị viên đang đăng nhập.";
                return RedirectToAction(nameof(Index));
            }

            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();

            // Gỡ liên kết UserId trước khi xóa user để giữ lại số liệu thống kê an toàn
            var feedbacks = await _context.RecommendationFeedbacks.Where(f => f.UserId == id).ToListAsync();
            foreach (var f in feedbacks) f.UserId = null;

            var builds = await _context.SavedBuilds.Where(b => b.UserId == id).ToListAsync();
            foreach (var b in builds) b.UserId = null;

            var logs = await _context.ConsultationLogs.Where(l => l.UserId == id).ToListAsync();
            foreach (var l in logs) l.UserId = null;

            if (feedbacks.Count > 0 || builds.Count > 0 || logs.Count > 0)
            {
                await _context.SaveChangesAsync();
            }

            var delRes = await _userManager.DeleteAsync(user);
            if (!delRes.Succeeded)
            {
                TempData["ErrorMessage"] = "Không thể xóa tài khoản lúc này.";
                return RedirectToAction(nameof(Index));
            }

            TempData["SuccessMessage"] = $"Đã xóa tài khoản '{user.Email}'.";
            return RedirectToAction(nameof(Index));
        }
    }
}
