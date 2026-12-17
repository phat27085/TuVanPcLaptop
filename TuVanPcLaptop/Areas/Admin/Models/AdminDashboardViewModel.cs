using TuVanPcLaptop.Models;

namespace TuVanPcLaptop.Areas.Admin.Models
{
    public class AdminDashboardViewModel
    {
        public int TotalLaptops { get; set; }
        public int TotalComponents { get; set; }
        public int TotalConsultations { get; set; }
        public int TotalSavedBuilds { get; set; }
        public int TotalFeedbacks { get; set; }
        public int HelpfulFeedbacks { get; set; }
        public double? SatisfactionRatePercent { get; set; }

        public List<string> MajorLabels { get; set; } = new();
        public List<int> MajorCounts { get; set; } = new();

        public List<string> BudgetLabels { get; set; } = new();
        public List<int> BudgetCounts { get; set; } = new();

        public List<ConsultationLog> RecentConsultations { get; set; } = new();
    }
}
