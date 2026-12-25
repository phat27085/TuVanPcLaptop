using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using TuVanPcLaptop.Data;
using TuVanPcLaptop.Helpers;
using TuVanPcLaptop.Models;
using TuVanPcLaptop.Models.ViewModels;
using TuVanPcLaptop.Services;

namespace TuVanPcLaptop.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly ApplicationDbContext _context;
        private readonly IPcBuilderService _pcBuilderService;

        public AccountController(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            ApplicationDbContext context,
            IPcBuilderService pcBuilderService)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _context = context;
            _pcBuilderService = pcBuilderService;
        }

        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            if (User.Identity?.IsAuthenticated == true)
                return RedirectToAction("Index", "Home");

            return View(new LoginViewModel { ReturnUrl = returnUrl });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [EnableRateLimiting("LoginLimit")]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var result = await _signInManager.PasswordSignInAsync(
                model.Email, model.Password, model.RememberMe, lockoutOnFailure: true);

            if (result.Succeeded)
            {
                if (!string.IsNullOrEmpty(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
                    return Redirect(model.ReturnUrl);

                return RedirectToAction("Index", "Home");
            }

            if (result.IsLockedOut)
            {
                ModelState.AddModelError(string.Empty, "Tài khoản tạm khóa 5 phút do nhập sai mật khẩu quá 5 lần.");
                return View(model);
            }

            ModelState.AddModelError(string.Empty, "Email hoặc mật khẩu không chính xác.");
            return View(model);
        }

        [HttpGet]
        public IActionResult Register(string? returnUrl = null)
        {
            if (User.Identity?.IsAuthenticated == true)
                return RedirectToAction("Index", "Home");

            return View(new RegisterViewModel { ReturnUrl = returnUrl });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var user = new ApplicationUser
            {
                UserName = model.Email,
                Email = model.Email,
                FullName = model.FullName,
                EmailConfirmed = true,
                CreatedAt = DateTime.UtcNow
            };

            var result = await _userManager.CreateAsync(user, model.Password);
            if (result.Succeeded)
            {
                await _userManager.AddToRoleAsync(user, "User");
                await _signInManager.SignInAsync(user, isPersistent: false);

                if (!string.IsNullOrEmpty(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
                    return Redirect(model.ReturnUrl);

                return RedirectToAction("Index", "Home");
            }

            var addedMessages = new HashSet<string>(StringComparer.Ordinal);
            foreach (var error in result.Errors)
            {
                var message = (error.Code is "DuplicateEmail" or "DuplicateUserName")
                    ? "Email này đã được đăng ký. Vui lòng dùng email khác hoặc đăng nhập."
                    : error.Description;

                if (addedMessages.Add(message))
                {
                    ModelState.AddModelError(string.Empty, message);
                }
            }
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> Profile()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction(nameof(Login));

            var favorites = await _context.FavoriteLaptops
                .AsNoTracking()
                .Include(f => f.Laptop)
                .Where(f => f.UserId == user.Id)
                .OrderByDescending(f => f.CreatedAt)
                .ToListAsync();

            var rawBuilds = await _context.SavedBuilds
                .AsNoTracking()
                .Include(b => b.Major)
                .Include(b => b.Items)
                    .ThenInclude(i => i.PcComponent)
                .Where(b => b.UserId == user.Id)
                .OrderByDescending(b => b.CreatedAt)
                .ToListAsync();

            var buildItems = new List<SavedBuildProfileItem>();
            foreach (var b in rawBuilds)
            {
                var val = _pcBuilderService.ValidateBuildFromMap(BuildMappingHelper.ToComponentMap(b.Items));
                var (badgeCls, label) = val.OverallStatus switch
                {
                    "error" => ("bg-danger", "Có lỗi tương thích"),
                    "warning" => ("bg-warning text-dark", "Có cảnh báo"),
                    "incomplete" => ("bg-info text-dark", $"Đang hoàn thiện ({val.EssentialSelectedCount}/{val.EssentialTotalCount})"),
                    "empty" => ("bg-secondary", "Chưa có linh kiện"),
                    _ => ("bg-success", "Tương thích 100%")
                };
                buildItems.Add(new SavedBuildProfileItem
                {
                    Build = b,
                    ValidationStatus = val.OverallStatus,
                    ValidationBadgeClass = badgeCls,
                    ValidationLabel = label
                });
            }

            var logs = await _context.ConsultationLogs
                .AsNoTracking()
                .Include(l => l.Major)
                .Where(l => l.UserId == user.Id)
                .OrderByDescending(l => l.CreatedAt)
                .Take(20)
                .ToListAsync();

            var swDict = await _context.Softwares.AsNoTracking().ToDictionaryAsync(s => s.Id, s => s.Name);

            var historyItems = logs.Select(l => new ConsultationHistoryItem
            {
                Id = l.Id,
                CreatedAt = l.CreatedAt,
                Type = l.Type,
                MajorName = l.Major.Name,
                BudgetVnd = l.BudgetVnd,
                Priority = l.Priority,
                SoftwareNames = ParseSoftwareNames(l.SelectedSoftwareIds, swDict),
                RecommendedSnapshots = DeserializeSnapshots(l.RecommendedResultsJson)
            }).ToList();

            return View(new UserProfileViewModel
            {
                FullName = user.FullName ?? user.Email ?? "Sinh viên",
                Email = user.Email ?? string.Empty,
                Favorites = favorites,
                SavedBuilds = buildItems,
                ConsultationHistory = historyItems
            });
        }

        // AJAX cập nhật ghi chú cá nhân cho Laptop đang nhắm tới (Chống IDOR)
        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateFavoriteNote(int favoriteId, string? personalNote)
        {
            var userId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            var fav = await _context.FavoriteLaptops
                .FirstOrDefaultAsync(f => f.Id == favoriteId && f.UserId == userId);

            if (fav == null)
                return NotFound(new { success = false, message = "Không tìm thấy mục thuộc tài khoản của bạn." });

            var clean = string.IsNullOrWhiteSpace(personalNote) ? null : personalNote.Trim();
            if (clean != null && clean.Length > 300) clean = clean[..300];

            fav.PersonalNote = clean;
            await _context.SaveChangesAsync();

            return Json(new { success = true, note = fav.PersonalNote ?? string.Empty });
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemoveFavorite(int favoriteId)
        {
            var userId = _userManager.GetUserId(User);
            var fav = await _context.FavoriteLaptops
                .FirstOrDefaultAsync(f => f.Id == favoriteId && f.UserId == userId);

            if (fav == null) return NotFound();

            _context.FavoriteLaptops.Remove(fav);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Đã bỏ lưu laptop khỏi danh sách nhắm tới.";
            return RedirectToAction(nameof(Profile));
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteSavedBuild(int buildId)
        {
            var userId = _userManager.GetUserId(User);
            var build = await _context.SavedBuilds
                .FirstOrDefaultAsync(b => b.Id == buildId && b.UserId == userId);

            if (build == null) return NotFound();

            _context.SavedBuilds.Remove(build);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Đã xóa cấu hình PC đã lưu.";
            return RedirectToAction(nameof(Profile));
        }

        // Xem lại kết quả tư vấn cũ (Chống IDOR: bắt buộc UserId == currentUserId)
        [Authorize]
        [HttpGet]
        public async Task<IActionResult> ConsultationDetail(int id)
        {
            var userId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userId)) return RedirectToAction(nameof(Login));

            var log = await _context.ConsultationLogs
                .AsNoTracking()
                .Include(l => l.Major)
                .FirstOrDefaultAsync(l => l.Id == id && l.UserId == userId);

            if (log == null) return NotFound();

            var swDict = await _context.Softwares.AsNoTracking().ToDictionaryAsync(s => s.Id, s => s.Name);
            var snapshots = DeserializeSnapshots(log.RecommendedResultsJson);

            var laptopIds = snapshots.Select(s => s.LaptopId).Distinct().ToList();
            var currentLaptops = laptopIds.Count > 0
                ? await _context.Laptops.AsNoTracking().Where(l => laptopIds.Contains(l.Id)).ToDictionaryAsync(l => l.Id)
                : new Dictionary<int, Laptop>();

            var favoriteIds = await _context.FavoriteLaptops
                .AsNoTracking()
                .Where(f => f.UserId == userId)
                .Select(f => f.LaptopId)
                .ToHashSetAsync();

            var items = snapshots.Select(s => new ConsultationDetailItem
            {
                Snapshot = s,
                CurrentLaptop = currentLaptops.TryGetValue(s.LaptopId, out var lap) ? lap : null,
                IsFavorite = favoriteIds.Contains(s.LaptopId)
            }).ToList();

            return View(new ConsultationDetailViewModel
            {
                LogId = log.Id,
                CreatedAt = log.CreatedAt,
                Type = log.Type,
                MajorName = log.Major.Name,
                BudgetVnd = log.BudgetVnd,
                Priority = log.Priority,
                SoftwareNames = ParseSoftwareNames(log.SelectedSoftwareIds, swDict),
                Items = items
            });
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConsultationLog(int logId)
        {
            var userId = _userManager.GetUserId(User);
            var log = await _context.ConsultationLogs
                .FirstOrDefaultAsync(l => l.Id == logId && l.UserId == userId);

            if (log == null) return NotFound();

            _context.ConsultationLogs.Remove(log);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Đã xóa bản ghi lịch sử tư vấn.";
            return RedirectToAction(nameof(Profile));
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateProfile(UpdateProfileInput input)
        {
            TempData["ActiveTab"] = "security";
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction(nameof(Login));

            var fullName = (input?.FullName ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(fullName))
            {
                TempData["SecurityError"] = "Vui lòng nhập Họ và tên.";
                return RedirectToAction(nameof(Profile));
            }
            if (fullName.Length > 150)
            {
                TempData["SecurityError"] = "Họ và tên tối đa 150 ký tự.";
                return RedirectToAction(nameof(Profile));
            }

            user.FullName = fullName;
            var res = await _userManager.UpdateAsync(user);
            if (res.Succeeded)
            {
                TempData["SuccessMessage"] = "Đã cập nhật Họ và tên thành công!";
            }
            else
            {
                TempData["SecurityError"] = string.Join(" ", res.Errors.Select(e => e.Description));
            }
            return RedirectToAction(nameof(Profile));
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(ChangePasswordInput input)
        {
            TempData["ActiveTab"] = "security";
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction(nameof(Login));

            if (string.IsNullOrEmpty(input?.CurrentPassword) || string.IsNullOrEmpty(input.NewPassword))
            {
                TempData["SecurityError"] = "Vui lòng nhập đầy đủ mật khẩu hiện tại và mật khẩu mới.";
                return RedirectToAction(nameof(Profile));
            }

            if (input.NewPassword != input.ConfirmNewPassword)
            {
                TempData["SecurityError"] = "Mật khẩu xác nhận không khớp với mật khẩu mới.";
                return RedirectToAction(nameof(Profile));
            }

            var changeRes = await _userManager.ChangePasswordAsync(user, input.CurrentPassword, input.NewPassword);
            if (changeRes.Succeeded)
            {
                await _signInManager.RefreshSignInAsync(user);
                TempData["SuccessMessage"] = "Đã đổi mật khẩu thành công!";
            }
            else
            {
                var msgs = changeRes.Errors.Select(e => e.Code switch
                {
                    "PasswordMismatch" => "Mật khẩu hiện tại không chính xác.",
                    "PasswordTooShort" => "Mật khẩu mới phải dài tối thiểu 8 ký tự.",
                    "PasswordRequiresDigit" => "Mật khẩu mới cần ít nhất 1 chữ số.",
                    "PasswordRequiresUpper" => "Mật khẩu mới cần ít nhất 1 chữ in hoa.",
                    "PasswordRequiresLower" => "Mật khẩu mới cần ít nhất 1 chữ thường.",
                    "PasswordRequiresNonAlphanumeric" => "Mật khẩu mới cần ít nhất 1 ký tự đặc biệt (VD: @, #, !).",
                    _ => e.Description
                });
                TempData["SecurityError"] = string.Join(" ", msgs);
            }

            return RedirectToAction(nameof(Profile));
        }

        [HttpGet]
        public IActionResult AccessDenied() => View();

        private static List<string> ParseSoftwareNames(string? csvIds, Dictionary<int, string> swDict)
        {
            var list = new List<string>();
            if (string.IsNullOrWhiteSpace(csvIds)) return list;
            foreach (var tok in csvIds.Split(',', StringSplitOptions.RemoveEmptyEntries))
            {
                if (int.TryParse(tok, out var swId) && swDict.TryGetValue(swId, out var name))
                    list.Add(name);
            }
            return list;
        }

        private static List<ConsultationResultSnapshot> DeserializeSnapshots(string? json)
        {
            if (string.IsNullOrWhiteSpace(json)) return new();
            try
            {
                return JsonSerializer.Deserialize<List<ConsultationResultSnapshot>>(json) ?? new();
            }
            catch
            {
                return new();
            }
        }
    }
}
