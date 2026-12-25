using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TuVanPcLaptop.Controllers;
using TuVanPcLaptop.Data;
using TuVanPcLaptop.Helpers;
using Xunit;

namespace TuVanPcLaptop.Tests
{
    public class IdentityAndStatusCodeTests
    {
        private class FakeStatusCodeReExecuteFeature : IStatusCodeReExecuteFeature
        {
            public string OriginalPathBase { get; set; } = string.Empty;
            public string OriginalPath { get; set; } = string.Empty;
            public string? OriginalQueryString { get; set; }
            public EndpointMetadataCollection? EndpointMetadata { get; set; }
        }

        private static ApplicationDbContext CreateDb()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
            return new ApplicationDbContext(options);
        }

        [Fact]
        public void VietnameseIdentityErrorDescriber_ReturnsVietnameseMessages()
        {
            var describer = new VietnameseIdentityErrorDescriber();

            Assert.Contains("Email này đã được đăng ký", describer.DuplicateEmail("a@b.com").Description);
            Assert.Contains("Email này đã được đăng ký", describer.DuplicateUserName("a@b.com").Description);
            Assert.Contains("8 ký tự", describer.PasswordTooShort(8).Description);
            Assert.Contains("ký tự đặc biệt", describer.PasswordRequiresNonAlphanumeric().Description);
        }

        [Fact]
        public void HomeController_StatusCodePage_ReturnsJsonForApiAndAjax_ReturnsViewForHtml()
        {
            using var db = CreateDb();
            var controller = new HomeController(db);

            // 1. API path (POST/GET ReExecute) -> JSON 404
            var apiCtx = new DefaultHttpContext();
            apiCtx.Features.Set<IStatusCodeReExecuteFeature>(new FakeStatusCodeReExecuteFeature
            {
                OriginalPath = "/PcBuilder/ToggleLike"
            });
            controller.ControllerContext = new ControllerContext { HttpContext = apiCtx };

            var apiResult = Assert.IsType<JsonResult>(controller.StatusCodePage(404));
            Assert.Equal(404, apiCtx.Response.StatusCode);
            Assert.NotNull(apiResult.Value);

            // 2. AJAX header -> JSON 404
            var ajaxCtx = new DefaultHttpContext();
            ajaxCtx.Request.Headers["X-Requested-With"] = "XMLHttpRequest";
            ajaxCtx.Features.Set<IStatusCodeReExecuteFeature>(new FakeStatusCodeReExecuteFeature
            {
                OriginalPath = "/something-else"
            });
            controller.ControllerContext = new ControllerContext { HttpContext = ajaxCtx };

            var ajaxResult = Assert.IsType<JsonResult>(controller.StatusCodePage(404));
            Assert.Equal(404, ajaxCtx.Response.StatusCode);
            Assert.NotNull(ajaxResult.Value);

            // 3. Normal HTML route -> Vietnamese NotFound view
            var htmlCtx = new DefaultHttpContext();
            htmlCtx.Request.Headers["Accept"] = "text/html,application/xhtml+xml";
            htmlCtx.Features.Set<IStatusCodeReExecuteFeature>(new FakeStatusCodeReExecuteFeature
            {
                OriginalPath = "/khong-ton-tai"
            });
            controller.ControllerContext = new ControllerContext { HttpContext = htmlCtx };

            var viewResult = Assert.IsType<ViewResult>(controller.StatusCodePage(404));
            Assert.Equal(404, htmlCtx.Response.StatusCode);
            Assert.Equal("~/Views/Shared/NotFound.cshtml", viewResult.ViewName);
        }
    }
}
