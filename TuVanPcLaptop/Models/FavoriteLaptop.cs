using System.ComponentModel.DataAnnotations;

namespace TuVanPcLaptop.Models
{
    public class FavoriteLaptop
    {
        public int Id { get; set; }

        [Required, StringLength(450)]
        public string UserId { get; set; } = string.Empty;
        public ApplicationUser User { get; set; } = null!;

        public int LaptopId { get; set; }
        public Laptop Laptop { get; set; } = null!;

        [StringLength(300)]
        public string? PersonalNote { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
