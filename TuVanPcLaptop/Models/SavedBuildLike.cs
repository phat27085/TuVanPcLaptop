using System.ComponentModel.DataAnnotations;

namespace TuVanPcLaptop.Models
{
    public class SavedBuildLike
    {
        [Required, StringLength(450)]
        public string UserId { get; set; } = string.Empty;
        public ApplicationUser User { get; set; } = null!;

        public int SavedBuildId { get; set; }
        public SavedBuild SavedBuild { get; set; } = null!;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
