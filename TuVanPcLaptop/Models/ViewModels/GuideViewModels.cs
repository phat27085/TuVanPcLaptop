namespace TuVanPcLaptop.Models.ViewModels
{
    public class GuideIndexViewModel
    {
        public string? Query { get; set; }
        public string? SelectedCategory { get; set; }
        public List<Guide> DictionaryItems { get; set; } = new();
        public List<Guide> ArticleItems { get; set; } = new();
        public Dictionary<string, int> CategoryCounts { get; set; } = new();
        public int TotalPublishedCount { get; set; }
        public string? DatabaseWarning { get; set; }
    }

    public class GuideDetailsViewModel
    {
        public Guide Guide { get; set; } = new();
        public List<Guide> RelatedGuides { get; set; } = new();
    }
}
