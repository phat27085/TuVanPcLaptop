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
}
