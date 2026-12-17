using TuVanPcLaptop.Models;
using TuVanPcLaptop.Services;

namespace TuVanPcLaptop.Helpers
{
    public static class BuildMappingHelper
    {
        public static readonly string[] AllSlots =
        {
            "CPU", "Mainboard", "RAM", "VGA", "SSD", "PSU", "Case", "Monitor"
        };

        public static CurrentBuildDto ToCurrentBuildDto(IEnumerable<SavedBuildItem> items)
        {
            var dto = new CurrentBuildDto();
            foreach (var item in items)
            {
                switch (item.SlotCategory)
                {
                    case "CPU": dto.CpuId = item.PcComponentId; break;
                    case "Mainboard": dto.MainboardId = item.PcComponentId; break;
                    case "RAM": dto.RamId = item.PcComponentId; break;
                    case "VGA": dto.VgaId = item.PcComponentId; break;
                    case "SSD": dto.SsdId = item.PcComponentId; break;
                    case "PSU": dto.PsuId = item.PcComponentId; break;
                    case "Case": dto.CaseId = item.PcComponentId; break;
                    case "Monitor": dto.MonitorId = item.PcComponentId; break;
                }
            }
            return dto;
        }

        public static Dictionary<string, PcComponent?> ToComponentMap(IEnumerable<SavedBuildItem> items)
        {
            var map = AllSlots.ToDictionary(s => s, _ => (PcComponent?)null);
            foreach (var item in items)
            {
                if (map.ContainsKey(item.SlotCategory) && item.PcComponent != null)
                {
                    map[item.SlotCategory] = item.PcComponent;
                }
            }
            return map;
        }
    }
}
