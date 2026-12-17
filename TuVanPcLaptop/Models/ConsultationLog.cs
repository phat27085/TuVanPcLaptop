using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TuVanPcLaptop.Models
{
    public class ConsultationLog
    {
        public int Id { get; set; }

        [StringLength(450)]
        public string? UserId { get; set; }
        public ApplicationUser? User { get; set; }

        public int MajorId { get; set; }
        public Major Major { get; set; } = null!;

        [Column(TypeName = "decimal(18,0)")]
        public decimal BudgetVnd { get; set; }

        [Required, StringLength(30)]
        public string Type { get; set; } = "LaptopAdvisor";

        [StringLength(200)]
        public string? SelectedSoftwareIds { get; set; }

        [StringLength(50)]
        public string? Priority { get; set; }

        public string? RecommendedResultsJson { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
