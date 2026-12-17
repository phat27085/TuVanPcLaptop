using System.Globalization;

namespace TuVanPcLaptop.Helpers
{
    public static class FormatHelper
    {
        private static readonly CultureInfo ViCulture = CultureInfo.GetCultureInfo("vi-VN");

        public static string ToVnd(this decimal amount)
        {
            return $"{amount.ToString("N0", ViCulture)} đ";
        }

        public static string ToStorageText(this int gb)
        {
            return gb >= 1000 ? $"{(int)Math.Round(gb / 1024.0)} TB" : $"{gb} GB";
        }

        public static string ToPriorityLabel(this string? priority) => priority switch
        {
            "Balanced" => "Cân bằng chuẩn ngành",
            "Performance" => "Hiệu năng tối đa",
            "Portability" => "Mỏng nhẹ & Pin trâu",
            "Display" => "Màn hình chuẩn màu",
            "Budget" => "Tiết kiệm chi phí",
            _ => priority ?? string.Empty
        };

        public static string ToConsultationTypeLabel(this string? type) => type switch
        {
            "LaptopAdvisor" => "Tư vấn Laptop",
            "AutoBuildPC" => "Auto-Build PC",
            "ManualBuildPC" => "Build PC thủ công",
            _ => type ?? string.Empty
        };
    }
}
