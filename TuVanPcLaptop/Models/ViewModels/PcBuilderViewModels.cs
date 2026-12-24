using TuVanPcLaptop.Services;

namespace TuVanPcLaptop.Models.ViewModels
{
    public class PcBuilderIndexViewModel
    {
        public List<Major> Majors { get; set; } = new();
        public CurrentBuildDto InitialBuild { get; set; } = new();
        public Dictionary<string, PcComponent?> InitialComponents { get; set; } = new();
        public BuildValidationResult? InitialValidation { get; set; }
        public string? LoadedBuildName { get; set; }
        public string? LoadedShareCode { get; set; }
        public string? DatabaseWarning { get; set; }
    }

    public class PcBuilderShareViewModel
    {
        public SavedBuild Build { get; set; } = null!;
        public BuildValidationResult Validation { get; set; } = new();
        public bool AutoPrint { get; set; }
    }

    public class PcBuildCompareItem
    {
        public SavedBuild Build { get; set; } = null!;
        public Dictionary<string, PcComponent?> ComponentMap { get; set; } = new();
        public BuildValidationResult Validation { get; set; } = new();
        public int CpuScore { get; set; }
        public int GpuScore { get; set; }
        public int SmoothSoftwareCount { get; set; }
        public int TotalSoftwareCount { get; set; }
        public int SoftwareScorePercent { get; set; }
        public int ValueScore { get; set; }
    }

    public class PcBuilderCompareViewModel
    {
        public List<SavedBuild> AvailableBuilds { get; set; } = new();
        public string? CodeA { get; set; }
        public string? CodeB { get; set; }
        public PcBuildCompareItem? BuildA { get; set; }
        public PcBuildCompareItem? BuildB { get; set; }
        public bool IsSameBuildSelected { get; set; }
        public string? DatabaseWarning { get; set; }
    }
}
