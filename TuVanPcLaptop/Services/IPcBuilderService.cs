using TuVanPcLaptop.Models;

namespace TuVanPcLaptop.Services
{
    public class CurrentBuildDto
    {
        public int? CpuId { get; set; }
        public int? MainboardId { get; set; }
        public int? RamId { get; set; }
        public int? VgaId { get; set; }
        public int? SsdId { get; set; }
        public int? PsuId { get; set; }
        public int? CaseId { get; set; }
        public int? MonitorId { get; set; }
    }

    public class ComponentOptionDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Brand { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public decimal PriceVnd { get; set; }
        public string? Socket { get; set; }
        public string? RamType { get; set; }
        public string? FormFactor { get; set; }
        public int TdpWatt { get; set; }
        public int PsuWattage { get; set; }
        public int PerformanceScore { get; set; }
        public string? SpecsSummary { get; set; }
        public string ImageUrl { get; set; } = "/images/pixel-mascot.svg";
        public bool IsCompatible { get; set; } = true;
        public string? IncompatibilityReason { get; set; }
    }

    public class PcSoftwareCompatibilityDto
    {
        public int SoftwareId { get; set; }
        public string SoftwareName { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string Status { get; set; } = "Smooth"; // Smooth | Basic | NotRecommended
        public string StatusLabel { get; set; } = string.Empty;
        public string BadgeClass { get; set; } = string.Empty;
        public string Reason { get; set; } = string.Empty;
    }

    public class BuildValidationResult
    {
        public string OverallStatus { get; set; } = "empty"; // empty | incomplete | ok | warning | error
        public int SelectedComponentCount { get; set; }
        public int EssentialSelectedCount { get; set; }
        public int EssentialTotalCount { get; set; } = 6;
        public List<string> MissingEssentials { get; set; } = new();
        public decimal TotalPrice { get; set; }
        public int EstimatedWattage { get; set; }
        public int RecommendedPsuWattage { get; set; }
        public int SelectedPsuWattage { get; set; }
        public int WattageUsagePercent { get; set; }
        public List<string> Errors { get; set; } = new();
        public List<string> Warnings { get; set; } = new();
        public string? BottleneckMessage { get; set; }
        public List<string> ConflictingSlots { get; set; } = new();
        public List<PcSoftwareCompatibilityDto> SoftwareResults { get; set; } = new();
    }

    public class AutoBuildResultDto
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public CurrentBuildDto Build { get; set; } = new();
        public Dictionary<string, ComponentOptionDto?> Components { get; set; } = new();
        public BuildValidationResult Validation { get; set; } = new();
    }

    public class SaveBuildRequestDto
    {
        public string BuildName { get; set; } = string.Empty;
        public int? MajorId { get; set; }
        public string? Notes { get; set; }
        public bool IsPublic { get; set; }
        public CurrentBuildDto Build { get; set; } = new();
    }

    public class SaveBuildResultDto
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public string ShareCode { get; set; } = string.Empty;
        public string ShareUrl { get; set; } = string.Empty;
    }

    public interface IPcBuilderService
    {
        Task<List<ComponentOptionDto>> GetCompatibleComponentsAsync(string category, CurrentBuildDto currentBuild);
        Task<BuildValidationResult> ValidateBuildAsync(CurrentBuildDto build);
        BuildValidationResult ValidateBuildFromMap(Dictionary<string, PcComponent?> map, List<Software>? softwares = null);
        List<PcSoftwareCompatibilityDto> EvaluatePcSoftwareCompatibility(Dictionary<string, PcComponent?> map, List<Software> softwares);
        Task<AutoBuildResultDto> AutoBuildPcAsync(int majorId, decimal budgetVnd, string? userId, bool logConsultation = true);
        Task<SaveBuildResultDto> SaveBuildAsync(SaveBuildRequestDto request, string? userId);
        Task<SavedBuild?> GetBuildByShareCodeAsync(string shareCode);
        Task<Dictionary<string, PcComponent?>> ResolveComponentsMapAsync(CurrentBuildDto build);
    }
}
