using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace TuVanPcLaptop.Models
{
    public class ApplicationUser : IdentityUser
    {
        [StringLength(150)]
        public string? FullName { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<SavedBuild> SavedBuilds { get; set; } = new List<SavedBuild>();
        public ICollection<FavoriteLaptop> FavoriteLaptops { get; set; } = new List<FavoriteLaptop>();
        public ICollection<ConsultationLog> ConsultationLogs { get; set; } = new List<ConsultationLog>();
    }
}
