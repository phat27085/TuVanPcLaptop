namespace TuVanPcLaptop.Models
{
    public class MajorSoftware
    {
        public int MajorId { get; set; }
        public Major Major { get; set; } = null!;

        public int SoftwareId { get; set; }
        public Software Software { get; set; } = null!;

        public bool IsCore { get; set; } = true;
    }
}
