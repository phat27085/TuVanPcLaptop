using TuVanPcLaptop.Services;

namespace TuVanPcLaptop.Models.ViewModels
{
    public class LaptopAdvisorViewModel
    {
        public int SelectedMajorId { get; set; }
        public decimal MinBudget { get; set; } = 12_000_000m;
        public decimal MaxBudget { get; set; } = 24_000_000m;
        public List<int> SelectedSoftwareIds { get; set; } = new();
        public AdvisorPriority Priority { get; set; } = AdvisorPriority.Balanced;

        public List<Major> Majors { get; set; } = new();
        public List<Software> Softwares { get; set; } = new();
        public Dictionary<int, List<int>> MajorSoftwareMap { get; set; } = new();

        public bool HasSubmitted { get; set; }
        public LaptopAdvisorResponse? Result { get; set; }
        public string? DatabaseWarning { get; set; }
    }

    public class LaptopDetailsViewModel
    {
        public Laptop Laptop { get; set; } = null!;
        public List<SoftwareCompatibilityItem> SoftwareCompatibilities { get; set; } = new();
        public List<Laptop> SimilarLaptops { get; set; } = new();
        public bool IsFavorite { get; set; }
        public int RamStorageScore { get; set; }
    }

    public class LaptopCompareViewModel
    {
        public List<Laptop> AllLaptops { get; set; } = new();
        public List<LaptopCompareItem> SelectedLaptops { get; set; } = new();
        public List<int> SelectedIds { get; set; } = new();
        public string? DatabaseWarning { get; set; }

        public decimal LowestPrice { get; set; }
        public int BestCpuScore { get; set; }
        public int BestGpuScore { get; set; }
        public int BestRamGb { get; set; }
        public int BestSsdGb { get; set; }
        public int BestColorGamut { get; set; }
        public decimal LightestWeightKg { get; set; }
        public decimal BestBatteryHours { get; set; }
    }

    public class LaptopCompareItem
    {
        public Laptop Laptop { get; set; } = null!;
        public int RamStorageScore { get; set; }
    }
}
