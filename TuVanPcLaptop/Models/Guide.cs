using System.ComponentModel.DataAnnotations;

namespace TuVanPcLaptop.Models
{
    public class Guide
    {
        public static readonly string[] ValidCategories =
        {
            "Từ điển nhanh",
            "Chọn Laptop",
            "Build PC",
            "Tránh mua nhầm"
        };

        public const string DictionaryCategory = "Từ điển nhanh";

        public int Id { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tiêu đề.")]
        [StringLength(180, ErrorMessage = "Tiêu đề tối đa 180 ký tự.")]
        [Display(Name = "Tiêu đề")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập đường dẫn (Slug).")]
        [StringLength(180, ErrorMessage = "Slug tối đa 180 ký tự.")]
        [Display(Name = "Slug (URL)")]
        public string Slug { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng chọn danh mục.")]
        [StringLength(50)]
        [Display(Name = "Danh mục")]
        public string Category { get; set; } = "Chọn Laptop";

        [Required(ErrorMessage = "Vui lòng nhập mô tả tóm tắt.")]
        [StringLength(350, ErrorMessage = "Tóm tắt tối đa 350 ký tự.")]
        [Display(Name = "Tóm tắt")]
        public string Summary { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập nội dung bài viết.")]
        [Display(Name = "Nội dung")]
        public string Content { get; set; } = string.Empty;

        [StringLength(50)]
        [Display(Name = "Icon (Bootstrap Icons)")]
        public string IconName { get; set; } = "bi-book";

        [Range(1, 30, ErrorMessage = "Thời gian đọc phải từ 1 đến 30 phút.")]
        [Display(Name = "Thời gian đọc (phút)")]
        public int ReadingMinutes { get; set; } = 3;

        [Display(Name = "Hiển thị công khai")]
        public bool IsPublished { get; set; } = true;

        [Display(Name = "Lượt xem")]
        public int ViewCount { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}
