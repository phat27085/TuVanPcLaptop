using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TuVanPcLaptop.Models
{
    public class SavedBuild
    {
        public int Id { get; set; }

        [StringLength(450)]
        public string? UserId { get; set; }
        public ApplicationUser? User { get; set; }

        public int? MajorId { get; set; }
        public Major? Major { get; set; }

        [Required, StringLength(150)]
        public string BuildName { get; set; } = string.Empty;

        [Required, StringLength(16)]
        public string ShareCode { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,0)")]
        public decimal TotalPrice { get; set; }

        public int TotalWattage { get; set; }

        [StringLength(500)]
        public string? Notes { get; set; }

        public bool IsPublic { get; set; } = false;

        public int LikesCount { get; set; } = 0;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<SavedBuildItem> Items { get; set; } = new List<SavedBuildItem>();
        public ICollection<SavedBuildLike> Likes { get; set; } = new List<SavedBuildLike>();
    }
}
