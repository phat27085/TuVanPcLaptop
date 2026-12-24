using System.ComponentModel.DataAnnotations;

namespace TuVanPcLaptop.Models.ViewModels
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Vui lòng nhập Email.")]
        [EmailAddress(ErrorMessage = "Email không đúng định dạng.")]
        [Display(Name = "Email")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập mật khẩu.")]
        [DataType(DataType.Password)]
        [Display(Name = "Mật khẩu")]
        public string Password { get; set; } = string.Empty;

        [Display(Name = "Ghi nhớ đăng nhập")]
        public bool RememberMe { get; set; }

        public string? ReturnUrl { get; set; }
    }

    public class RegisterViewModel
    {
        [Required(ErrorMessage = "Vui lòng nhập Họ và tên.")]
        [StringLength(150)]
        [Display(Name = "Họ và tên")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập Email.")]
        [EmailAddress(ErrorMessage = "Email không đúng định dạng.")]
        [Display(Name = "Email")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập mật khẩu.")]
        [StringLength(100, MinimumLength = 8, ErrorMessage = "Mật khẩu phải từ 8 ký tự trở lên (gồm chữ hoa, chữ thường, số và ký tự đặc biệt).")]
        [DataType(DataType.Password)]
        [Display(Name = "Mật khẩu")]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng xác nhận mật khẩu.")]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Mật khẩu xác nhận không khớp.")]
        [Display(Name = "Xác nhận mật khẩu")]
        public string ConfirmPassword { get; set; } = string.Empty;

        public string? ReturnUrl { get; set; }
    }

    public class ConsultationResultSnapshot
    {
        public int LaptopId { get; set; }
        public string Brand { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public decimal PriceVnd { get; set; }
        public int MatchPercent { get; set; }
        public string ImageUrl { get; set; } = "/images/laptops/ultrabook.svg";
    }

    public class SavedBuildProfileItem
    {
        public SavedBuild Build { get; set; } = null!;
        public string ValidationStatus { get; set; } = "ok";
        public string ValidationBadgeClass { get; set; } = "bg-success";
        public string ValidationLabel { get; set; } = "Tương thích 100%";
    }

    public class UpdateProfileInput
    {
        [Required(ErrorMessage = "Vui lòng nhập Họ và tên.")]
        [StringLength(150, ErrorMessage = "Họ và tên tối đa 150 ký tự.")]
        [Display(Name = "Họ và tên")]
        public string FullName { get; set; } = string.Empty;
    }

    public class ChangePasswordInput
    {
        [Required(ErrorMessage = "Vui lòng nhập mật khẩu hiện tại.")]
        [DataType(DataType.Password)]
        [Display(Name = "Mật khẩu hiện tại")]
        public string CurrentPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập mật khẩu mới.")]
        [StringLength(100, MinimumLength = 8, ErrorMessage = "Mật khẩu mới phải từ 8 ký tự trở lên (gồm chữ hoa, chữ thường, số và ký tự đặc biệt).")]
        [DataType(DataType.Password)]
        [Display(Name = "Mật khẩu mới")]
        public string NewPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng xác nhận mật khẩu mới.")]
        [DataType(DataType.Password)]
        [Compare(nameof(NewPassword), ErrorMessage = "Mật khẩu xác nhận không khớp.")]
        [Display(Name = "Xác nhận mật khẩu mới")]
        public string ConfirmNewPassword { get; set; } = string.Empty;
    }

    public class UserProfileViewModel
    {
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public List<FavoriteLaptop> Favorites { get; set; } = new();
        public List<SavedBuildProfileItem> SavedBuilds { get; set; } = new();
        public List<ConsultationHistoryItem> ConsultationHistory { get; set; } = new();
    }

    public class ConsultationHistoryItem
    {
        public int Id { get; set; }
        public DateTime CreatedAt { get; set; }
        public string Type { get; set; } = string.Empty;
        public string MajorName { get; set; } = string.Empty;
        public decimal BudgetVnd { get; set; }
        public string? Priority { get; set; }
        public List<string> SoftwareNames { get; set; } = new();
        public List<ConsultationResultSnapshot> RecommendedSnapshots { get; set; } = new();
        public bool HasResults => RecommendedSnapshots.Count > 0;
    }

    public class ConsultationDetailItem
    {
        public ConsultationResultSnapshot Snapshot { get; set; } = null!;
        public Laptop? CurrentLaptop { get; set; }
        public bool IsFavorite { get; set; }
    }

    public class ConsultationDetailViewModel
    {
        public int LogId { get; set; }
        public DateTime CreatedAt { get; set; }
        public string Type { get; set; } = string.Empty;
        public string MajorName { get; set; } = string.Empty;
        public decimal BudgetVnd { get; set; }
        public string? Priority { get; set; }
        public List<string> SoftwareNames { get; set; } = new();
        public List<ConsultationDetailItem> Items { get; set; } = new();
    }
}
