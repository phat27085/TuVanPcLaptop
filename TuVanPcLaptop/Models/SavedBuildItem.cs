using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TuVanPcLaptop.Models
{
    public class SavedBuildItem
    {
        public int Id { get; set; }

        public int SavedBuildId { get; set; }
        public SavedBuild SavedBuild { get; set; } = null!;

        public int PcComponentId { get; set; }
        public PcComponent PcComponent { get; set; } = null!;

        [Required, StringLength(30)]
        public string SlotCategory { get; set; } = string.Empty;

        public int Quantity { get; set; } = 1;

        [Column(TypeName = "decimal(18,0)")]
        public decimal UnitPriceVnd { get; set; }
    }
}
