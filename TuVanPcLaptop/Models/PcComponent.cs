using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TuVanPcLaptop.Models
{
    public class PcComponent
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên linh kiện."), StringLength(180)]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập hãng."), StringLength(60)]
        public string Brand { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng chọn danh mục."), StringLength(30)]
        public string Category { get; set; } = string.Empty;

        [Range(100000, 200000000, ErrorMessage = "Giá phải lớn hơn 100.000 đ.")]
        [Column(TypeName = "decimal(18,0)")]
        public decimal PriceVnd { get; set; }

        [StringLength(30)] public string? Socket { get; set; }
        [StringLength(20)] public string? RamType { get; set; }
        [StringLength(20)] public string? FormFactor { get; set; }

        [Range(0, 1000)] public int TdpWatt { get; set; }
        [Range(0, 2000)] public int PsuWattage { get; set; }
        [Range(1, 100)] public int PerformanceScore { get; set; }

        [StringLength(400)] public string? SpecsSummary { get; set; }

        [Required, StringLength(300)]
        public string ImageUrl { get; set; } = "/images/pixel-mascot.svg";

        public bool IsActive { get; set; } = true;
        public DateTime PriceUpdatedAt { get; set; } = DateTime.UtcNow;
        [StringLength(100)] public string? PriceSource { get; set; } = "Giá tham khảo thị trường VN";

        public ICollection<SavedBuildItem> SavedBuildItems { get; set; } = new List<SavedBuildItem>();
    }
}
