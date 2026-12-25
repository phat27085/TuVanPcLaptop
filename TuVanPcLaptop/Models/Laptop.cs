using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TuVanPcLaptop.Models
{
    public class Laptop
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập hãng."), StringLength(50)]
        public string Brand { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập tên mẫu máy."), StringLength(150)]
        public string Model { get; set; } = string.Empty;

        [Range(1000000, 200000000, ErrorMessage = "Giá phải lớn hơn 1.000.000 đ.")]
        [Column(TypeName = "decimal(18,0)")]
        public decimal PriceVnd { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên CPU."), StringLength(120)]
        public string CpuName { get; set; } = string.Empty;

        [Range(1, 100)] public int CpuScore { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên GPU."), StringLength(120)]
        public string GpuName { get; set; } = string.Empty;

        [Range(1, 100)] public int GpuScore { get; set; }
        public bool HasDedicatedGpu { get; set; }

        [Range(4, 128)] public int RamGb { get; set; }
        public bool IsRamUpgradeable { get; set; } = true;
        [Range(128, 8192)] public int SsdGb { get; set; }

        [Range(10, 20)]
        [Column(TypeName = "decimal(4,1)")]
        public decimal ScreenSizeInch { get; set; }

        [Range(40, 100)] public int ColorGamutPercent { get; set; }

        [Range(0.5, 5.0)]
        [Column(TypeName = "decimal(4,2)")]
        public decimal WeightKg { get; set; }

        [Range(1, 30)]
        [Column(TypeName = "decimal(4,1)")]
        public decimal BatteryHours { get; set; }

        [Range(1, 100)] public int PortabilityScore { get; set; }
        [Range(1, 100)] public int DisplayScore { get; set; }

        [Required, StringLength(300)]
        public string ImageUrl { get; set; } = "/images/laptops/ultrabook.svg";

        [StringLength(600)]
        public string? Description { get; set; }

        public bool IsActive { get; set; } = true;
        public DateTime PriceUpdatedAt { get; set; } = DateTime.UtcNow;
        [StringLength(100)] public string? PriceSource { get; set; } = "Giá tham khảo thị trường VN";
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<FavoriteLaptop> FavoriteLaptops { get; set; } = new List<FavoriteLaptop>();
    }
}
