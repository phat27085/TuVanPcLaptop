using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace TuVanPcLaptop.Helpers
{
    public static class ImageUploadHelper
    {
        private const long MaxBytes = 2 * 1024 * 1024; // 2MB
        private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
        {
            ".jpg", ".jpeg", ".png", ".webp"
        };

        public static async Task<(string? RelativeUrl, string? Error)> SaveProductImageAsync(
            IFormFile? file,
            string webRootPath,
            string subFolder,
            string slugHint)
        {
            if (file == null || file.Length == 0)
            {
                return (null, null);
            }

            if (file.Length > MaxBytes)
            {
                return (null, "Dung lượng ảnh vượt quá giới hạn tối đa 2MB.");
            }

            var ext = Path.GetExtension(file.FileName);
            if (string.IsNullOrEmpty(ext) || !AllowedExtensions.Contains(ext))
            {
                return (null, "Chỉ chấp nhận file ảnh định dạng .jpg, .jpeg, .png hoặc .webp.");
            }

            await using var ms = new MemoryStream();
            await file.CopyToAsync(ms);
            var bytes = ms.ToArray();

            if (!IsValidImageMagicBytes(bytes))
            {
                return (null, "Nội dung file không phải ảnh hợp lệ (JPEG/PNG/WEBP).");
            }

            var targetDir = Path.Combine(webRootPath, "images", subFolder);
            Directory.CreateDirectory(targetDir);

            var safeSlug = ToSlug(slugHint);
            var shortId = Guid.NewGuid().ToString("N")[..6];
            var fileName = $"{safeSlug}-{shortId}{ext.ToLowerInvariant()}";
            var fullPath = Path.Combine(targetDir, fileName);

            await File.WriteAllBytesAsync(fullPath, bytes);
            return ($"/images/{subFolder}/{fileName}", null);
        }

        private static bool IsValidImageMagicBytes(byte[] bytes)
        {
            if (bytes.Length < 12) return false;
            // JPEG: FF D8 FF
            if (bytes[0] == 0xFF && bytes[1] == 0xD8 && bytes[2] == 0xFF) return true;
            // PNG: 89 50 4E 47
            if (bytes[0] == 0x89 && bytes[1] == 0x50 && bytes[2] == 0x4E && bytes[3] == 0x47) return true;
            // WEBP: RIFF....WEBP
            if (bytes[0] == 0x52 && bytes[1] == 0x49 && bytes[2] == 0x46 && bytes[3] == 0x46 &&
                bytes[8] == 0x57 && bytes[9] == 0x45 && bytes[10] == 0x42 && bytes[11] == 0x50) return true;
            return false;
        }

        private static string ToSlug(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return "product";
            var norm = text.Normalize(NormalizationForm.FormD);
            var sb = new StringBuilder();
            foreach (var ch in norm)
            {
                if (CharUnicodeInfo.GetUnicodeCategory(ch) != UnicodeCategory.NonSpacingMark)
                    sb.Append(ch);
            }
            var clean = sb.ToString().ToLowerInvariant().Replace('đ', 'd');
            clean = Regex.Replace(clean, @"[^a-z0-9]+", "-").Trim('-');
            if (string.IsNullOrEmpty(clean)) return "product";
            return clean.Length > 45 ? clean[..45].Trim('-') : clean;
        }
    }
}
