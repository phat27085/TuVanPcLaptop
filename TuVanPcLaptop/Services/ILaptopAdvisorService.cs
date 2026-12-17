using TuVanPcLaptop.Models;

namespace TuVanPcLaptop.Services
{
    public enum AdvisorPriority
    {
        Balanced = 0,
        Performance = 1,
        Portability = 2,
        Display = 3,
        Budget = 4
    }

    public enum SoftwareCompatibilityStatus
    {
        Smooth = 0,
        Basic = 1,
        NotRecommended = 2
    }

    public class LaptopAdvisorRequest
    {
        public int MajorId { get; set; }
        public decimal MinBudget { get; set; }
        public decimal MaxBudget { get; set; }
        public List<int> SoftwareIds { get; set; } = new();
        public AdvisorPriority Priority { get; set; } = AdvisorPriority.Balanced;
        public string? UserId { get; set; }
        public bool LogConsultation { get; set; } = true;
    }

    public class NormalizedWeightProfile
    {
        public double Cpu { get; set; }
        public double Gpu { get; set; }
        public double Ram { get; set; }
        public double Portability { get; set; }
        public double Display { get; set; }
        public double Price { get; set; }
    }

    public class SoftwareCompatibilityItem
    {
        public Software Software { get; set; } = null!;
        public SoftwareCompatibilityStatus Status { get; set; }
        public string StatusLabel { get; set; } = string.Empty;
        public string BadgeClass { get; set; } = string.Empty;
        public string Reason { get; set; } = string.Empty;
    }

    public class LaptopRecommendationItem
    {
        public Laptop Laptop { get; set; } = null!;
        public int MatchPercent { get; set; }
        public double BaseScore { get; set; }
        public double PriceScore { get; set; }
        public int RamScore { get; set; }
        public double SoftwareAdjustment { get; set; }
        public bool IsOverBudget { get; set; }
        public double OverBudgetPercent { get; set; }
        public List<string> Pros { get; set; } = new();
        public List<string> Cons { get; set; } = new();
        public List<SoftwareCompatibilityItem> SoftwareResults { get; set; } = new();
        public bool IsFavorite { get; set; }
    }

    public class LaptopAdvisorResponse
    {
        public Major Major { get; set; } = null!;
        public NormalizedWeightProfile NormalizedWeights { get; set; } = new();
        public List<LaptopRecommendationItem> Recommendations { get; set; } = new();
        public int TotalEvaluated { get; set; }
        public string? TradeOffNote { get; set; }
    }

    public interface ILaptopAdvisorService
    {
        Task<LaptopAdvisorResponse> RecommendAsync(LaptopAdvisorRequest request);
        List<SoftwareCompatibilityItem> EvaluateSoftwareCompatibility(Laptop laptop, List<Software> softwares);
        int CalculateRamStorageScore(Laptop laptop);
    }
}
