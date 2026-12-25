using System.IO;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TuVanPcLaptop.Controllers;
using TuVanPcLaptop.Data;
using TuVanPcLaptop.Helpers;
using TuVanPcLaptop.Models;
using TuVanPcLaptop.Models.ViewModels;
using Xunit;

namespace TuVanPcLaptop.Tests
{
    public class GuideTests
    {
        private static ApplicationDbContext CreateDb()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
            return new ApplicationDbContext(options);
        }

        [Fact]
        public async Task GuideController_Index_ReturnsOnlyPublishedAndFiltersByCategoryAndQuery()
        {
            using var db = CreateDb();
            db.Guides.AddRange(
                new Guide
                {
                    Id = 1, Title = "Socket LGA1700 và AM5", Slug = "socket-lga1700-am5",
                    Category = "Từ điển nhanh", Summary = "Chân cắm CPU", Content = "Giải thích Socket LGA1700.",
                    IsPublished = true
                },
                new Guide
                {
                    Id = 2, Title = "Cách đọc mã CPU Intel H và U", Slug = "cach-doc-ma-cpu",
                    Category = "Chọn Laptop", Summary = "Phân biệt chip U và chip H", Content = "Chip H mạnh hơn chip U.",
                    IsPublished = true
                },
                new Guide
                {
                    Id = 3, Title = "Bài nháp chưa công khai về CPU", Slug = "bai-nhap-cpu",
                    Category = "Chọn Laptop", Summary = "Không được hiển thị công khai", Content = "Draft content",
                    IsPublished = false
                }
            );
            await db.SaveChangesAsync();

            var controller = new GuideController(db);

            // 1. Không lọc -> chỉ hiện 2 bài IsPublished == true
            var allRes = Assert.IsType<ViewResult>(await controller.Index(null, null));
            var allVm = Assert.IsType<GuideIndexViewModel>(allRes.Model);
            Assert.Equal(2, allVm.TotalPublishedCount);
            Assert.Single(allVm.DictionaryItems);
            Assert.Single(allVm.ArticleItems);
            Assert.DoesNotContain(allVm.ArticleItems, g => !g.IsPublished);

            // 2. Lọc theo danh mục + từ khóa
            var filteredRes = Assert.IsType<ViewResult>(await controller.Index("chip H", "Chọn Laptop"));
            var filteredVm = Assert.IsType<GuideIndexViewModel>(filteredRes.Model);
            Assert.Empty(filteredVm.DictionaryItems);
            Assert.Single(filteredVm.ArticleItems);
            Assert.Equal("cach-doc-ma-cpu", filteredVm.ArticleItems[0].Slug);
        }

        [Fact]
        public async Task GuideController_Details_UnpublishedGuideReturnsNotFoundAndPublishedIncrementsViews()
        {
            using var db = CreateDb();
            db.Guides.AddRange(
                new Guide
                {
                    Id = 1, Title = "Bài công khai", Slug = "bai-cong-khai",
                    Category = "Build PC", Summary = "Tóm tắt", Content = "Nội dung chuẩn.",
                    IsPublished = true, ViewCount = 5
                },
                new Guide
                {
                    Id = 2, Title = "Bài đang ẩn", Slug = "bai-dang-an",
                    Category = "Build PC", Summary = "Tóm tắt", Content = "Nội dung ẩn.",
                    IsPublished = false, ViewCount = 0
                }
            );
            await db.SaveChangesAsync();

            var controller = new GuideController(db);

            Assert.IsType<NotFoundResult>(await controller.Details("bai-dang-an"));
            Assert.IsType<NotFoundResult>(await controller.Details("khong-ton-tai"));

            var okRes = Assert.IsType<ViewResult>(await controller.Details("bai-cong-khai"));
            var vm = Assert.IsType<GuideDetailsViewModel>(okRes.Model);
            Assert.Equal(6, vm.Guide.ViewCount);
            Assert.Equal(6, (await db.Guides.FindAsync(1))!.ViewCount);
        }

        [Fact]
        public void GuideContentHelper_FormatSafeHtml_EncodesScriptAndFormatsMarkdownSafely()
        {
            var raw = "## 1. Tiêu đề <script>alert('xss')</script>\n" +
                      "Đoạn có **in đậm** và <img src=x onerror=alert(1)>.\n" +
                      "- Mục **một**\n" +
                      "- Mục hai";

            var htmlContent = GuideContentHelper.FormatSafeHtml(raw);
            using var writer = new StringWriter();
            htmlContent.WriteTo(writer, HtmlEncoder.Default);
            var html = writer.ToString();

            Assert.DoesNotContain("<script>", html, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain("<img ", html, StringComparison.OrdinalIgnoreCase);
            Assert.Contains("&lt;script&gt;", html);
            Assert.Contains("&lt;img src=x onerror=alert(1)&gt;", html);
            Assert.Contains("<h5 ", html);
            Assert.Contains("<strong>in đậm</strong>", html);
            Assert.Contains("<ul class=\"guide-list mb-3\">", html);
            Assert.Contains("<li>Mục <strong>một</strong></li>", html);
        }

        [Fact]
        public async Task GuideController_Index_UnaccentedVietnameseQuery_MatchesAccentedGuides()
        {
            using var db = CreateDb();
            db.Guides.AddRange(
                new Guide
                {
                    Id = 1, Title = "Hướng dẫn chọn nguồn PSU an toàn", Slug = "chon-nguon-psu",
                    Category = "Build PC", Summary = "Tính hệ số nguồn", Content = "Chọn nguồn dư tải.",
                    IsPublished = true
                },
                new Guide
                {
                    Id = 2, Title = "Đọc mã CPU Intel", Slug = "doc-ma-cpu",
                    Category = "Chọn Laptop", Summary = "Ý nghĩa đuôi U, H, HX", Content = "Giải thích dễ hiểu.",
                    IsPublished = true
                }
            );
            await db.SaveChangesAsync();

            var controller = new GuideController(db);

            var resNguon = Assert.IsType<ViewResult>(await controller.Index("nguon", null));
            var vmNguon = Assert.IsType<GuideIndexViewModel>(resNguon.Model);
            Assert.Single(vmNguon.ArticleItems);
            Assert.Equal("chon-nguon-psu", vmNguon.ArticleItems[0].Slug);

            var resDocMa = Assert.IsType<ViewResult>(await controller.Index("doc ma", null));
            var vmDocMa = Assert.IsType<GuideIndexViewModel>(resDocMa.Model);
            Assert.Single(vmDocMa.ArticleItems);
            Assert.Equal("doc-ma-cpu", vmDocMa.ArticleItems[0].Slug);
        }

        [Fact]
        public void GuideContentHelper_FormatSafeHtml_ParsesBoldAndItalicWithoutBreakingMultiplicationOrXss()
        {
            var raw = "Công thức: **65W * 1.45** và *Chỉ hiện linh kiện tương thích* cùng 100 * 2 và <script>alert(1)</script>.";
            var htmlContent = GuideContentHelper.FormatSafeHtml(raw);
            using var writer = new StringWriter();
            htmlContent.WriteTo(writer, HtmlEncoder.Default);
            var html = writer.ToString();

            Assert.Contains("<strong>65W * 1.45</strong>", html);
            Assert.Contains($"<em>{System.Net.WebUtility.HtmlEncode("Chỉ hiện linh kiện tương thích")}</em>", html);
            Assert.Contains("100 * 2", html);
            Assert.DoesNotContain("<script>", html, StringComparison.OrdinalIgnoreCase);
            Assert.Contains("&lt;script&gt;alert(1)&lt;/script&gt;", html);
        }

        [Fact]
        public void GuideContentHelper_ToSlug_NormalizesVietnameseCorrectly()
        {
            var slug = GuideContentHelper.ToSlug("Đọc mã CPU Intel & AMD: Hướng dẫn chọn đúng!");
            Assert.Equal("doc-ma-cpu-intel-amd-huong-dan-chon-dung", slug);
        }
    }
}
