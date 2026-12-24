using System.Globalization;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Html;

namespace TuVanPcLaptop.Helpers
{
    public static partial class GuideContentHelper
    {
        [GeneratedRegex(@"[^a-z0-9]+", RegexOptions.CultureInvariant)]
        private static partial Regex NonSlugRegex();

        [GeneratedRegex(@"\*\*(.+?)\*\*", RegexOptions.CultureInvariant)]
        private static partial Regex BoldSyntaxRegex();

        /// <summary>
        /// Tạo slug URL không dấu, gọn gàng từ tiêu đề tiếng Việt.
        /// </summary>
        public static string ToSlug(string? input)
        {
            if (string.IsNullOrWhiteSpace(input)) return string.Empty;

            var replaced = input.Trim().Replace('đ', 'd').Replace('Đ', 'd');
            var normalized = replaced.Normalize(NormalizationForm.FormD);
            var sb = new StringBuilder(normalized.Length);
            foreach (var ch in normalized)
            {
                var cat = CharUnicodeInfo.GetUnicodeCategory(ch);
                if (cat != UnicodeCategory.NonSpacingMark)
                {
                    sb.Append(char.ToLowerInvariant(ch));
                }
            }

            var ascii = sb.ToString().Normalize(NormalizationForm.FormC);
            var slug = NonSlugRegex().Replace(ascii, "-").Trim('-');
            return slug.Length > 180 ? slug[..180].TrimEnd('-') : slug;
        }

        /// <summary>
        /// Định dạng nội dung bài viết an toàn chống XSS:
        /// Encode toàn bộ HTML trước, sau đó chuyển cú pháp đơn giản (## tiêu đề, - danh sách, **in đậm**, đoạn văn).
        /// </summary>
        public static IHtmlContent FormatSafeHtml(string? rawContent)
        {
            if (string.IsNullOrWhiteSpace(rawContent))
            {
                return HtmlString.Empty;
            }

            var lines = rawContent.Replace("\r\n", "\n").Replace("\r", "\n").Split('\n');
            var sb = new StringBuilder();
            bool inList = false;

            void CloseListIfOpen()
            {
                if (inList)
                {
                    sb.AppendLine("</ul>");
                    inList = false;
                }
            }

            static string EncodeInline(string text)
            {
                var encoded = WebUtility.HtmlEncode(text);
                return BoldSyntaxRegex().Replace(encoded, "<strong>$1</strong>");
            }

            foreach (var rawLine in lines)
            {
                var line = rawLine.Trim();
                if (string.IsNullOrEmpty(line))
                {
                    CloseListIfOpen();
                    continue;
                }

                if (line.StartsWith("## ", StringComparison.Ordinal))
                {
                    CloseListIfOpen();
                    var heading = EncodeInline(line[3..].Trim());
                    sb.AppendLine($"<h5 class=\"fw-bold mt-4 mb-2 text-body\">{heading}</h5>");
                }
                else if (line.StartsWith("- ", StringComparison.Ordinal))
                {
                    if (!inList)
                    {
                        sb.AppendLine("<ul class=\"guide-list mb-3\">");
                        inList = true;
                    }
                    var item = EncodeInline(line[2..].Trim());
                    sb.AppendLine($"<li>{item}</li>");
                }
                else
                {
                    CloseListIfOpen();
                    sb.AppendLine($"<p class=\"mb-3\">{EncodeInline(line)}</p>");
                }
            }

            CloseListIfOpen();
            return new HtmlString(sb.ToString());
        }
    }
}
