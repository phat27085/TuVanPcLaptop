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
    }
}
