using System.ComponentModel.DataAnnotations;

namespace TuVanPcLaptop.Models
{
    public class Software
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên phần mềm."), StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập nhóm phần mềm."), StringLength(60)]
        public string Category { get; set; } = string.Empty;

        [Range(4, 128)] public int MinRamGb { get; set; } = 8;
        [Range(4, 128)] public int RecRamGb { get; set; } = 16;
        [Range(1, 100)] public int MinCpuScore { get; set; } = 40;
        [Range(1, 100)] public int RecCpuScore { get; set; } = 60;
        [Range(1, 100)] public int MinGpuScore { get; set; } = 20;
        [Range(1, 100)] public int RecGpuScore { get; set; } = 35;
        public bool NeedDedicatedGpu { get; set; }

        [StringLength(400)]
        public string? Description { get; set; }

        public ICollection<MajorSoftware> MajorSoftwares { get; set; } = new List<MajorSoftware>();
    }
}
