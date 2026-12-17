using System.ComponentModel.DataAnnotations;

namespace TuVanPcLaptop.Models
{
    public class Major
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập mã ngành."), StringLength(30)]
        public string Code { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập tên ngành."), StringLength(120)]
        public string Name { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }

        [Required, StringLength(100)]
        public string IconName { get; set; } = "pixel-it.svg";

        // Trọng số chấm điểm Laptop (Tổng = 100)
        [Range(0, 100)] public int WeightCpu { get; set; }
        [Range(0, 100)] public int WeightGpu { get; set; }
        [Range(0, 100)] public int WeightRam { get; set; }
        [Range(0, 100)] public int WeightPortability { get; set; }
        [Range(0, 100)] public int WeightDisplay { get; set; }
        [Range(0, 100)] public int WeightPrice { get; set; }

        // Tỷ lệ phân bổ ngân sách Auto-Build PC (Tổng = 100)
        [Range(0, 100)] public int BudgetCpuPct { get; set; }
        [Range(0, 100)] public int BudgetGpuPct { get; set; }
        [Range(0, 100)] public int BudgetMainPct { get; set; }
        [Range(0, 100)] public int BudgetRamPct { get; set; }
        [Range(0, 100)] public int BudgetSsdPct { get; set; }
        [Range(0, 100)] public int BudgetPsuPct { get; set; }
        [Range(0, 100)] public int BudgetCasePct { get; set; }

        public bool IsActive { get; set; } = true;

        public ICollection<MajorSoftware> MajorSoftwares { get; set; } = new List<MajorSoftware>();
        public ICollection<SavedBuild> SavedBuilds { get; set; } = new List<SavedBuild>();
        public ICollection<ConsultationLog> ConsultationLogs { get; set; } = new List<ConsultationLog>();
    }
}
