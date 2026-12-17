using System.ComponentModel.DataAnnotations;

namespace TuVanPcLaptop.Models
{
    public class RecommendationFeedback
    {
        public int Id { get; set; }

        [StringLength(450)]
        public string? UserId { get; set; }
        public ApplicationUser? User { get; set; }

        [Required, StringLength(30)]
        public string FeatureType { get; set; } = "LaptopAdvisor";

        public int? TargetId { get; set; }

        public int? MajorId { get; set; }
        public Major? Major { get; set; }

        public bool IsHelpful { get; set; }

        [StringLength(300)]
        public string? Comment { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
