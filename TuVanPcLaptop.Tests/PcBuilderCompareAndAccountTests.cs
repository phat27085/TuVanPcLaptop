using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using TuVanPcLaptop.Controllers;
using TuVanPcLaptop.Data;
using TuVanPcLaptop.Models;
using TuVanPcLaptop.Models.ViewModels;
using TuVanPcLaptop.Services;
using Xunit;

namespace TuVanPcLaptop.Tests
{
    public class PcBuilderCompareAndAccountTests
    {
        private sealed class EmptyTempDataProvider : ITempDataProvider
        {
            public IDictionary<string, object> LoadTempData(HttpContext context) => new Dictionary<string, object>();
            public void SaveTempData(HttpContext context, IDictionary<string, object> values) { }
        }

        private static ApplicationDbContext CreateDb()
        {
            var opts = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
            return new ApplicationDbContext(opts);
        }

        private static UserManager<ApplicationUser> CreateUserManager(ApplicationDbContext db)
        {
            var store = new UserStore<ApplicationUser>(db);
            var options = Options.Create(new IdentityOptions());
            return new UserManager<ApplicationUser>(
                store,
                options,
                new PasswordHasher<ApplicationUser>(),
                new IUserValidator<ApplicationUser>[] { new UserValidator<ApplicationUser>() },
                new IPasswordValidator<ApplicationUser>[] { new PasswordValidator<ApplicationUser>() },
                new UpperInvariantLookupNormalizer(),
                new IdentityErrorDescriber(),
                null!,
                NullLogger<UserManager<ApplicationUser>>.Instance);
        }

        [Fact]
        public async Task Compare_PrivateBuildOfAnotherUser_IsNeverExposed_AntiIdor()
        {
            using var db = CreateDb();
            using var userManager = CreateUserManager(db);

            var userA = new ApplicationUser { Id = "user-a", UserName = "a@test.vn", Email = "a@test.vn", FullName = "User A" };
            var userB = new ApplicationUser { Id = "user-b", UserName = "b@test.vn", Email = "b@test.vn", FullName = "User B" };
            db.Users.AddRange(userA, userB);

            var cpu = new PcComponent { Id = 1, Name = "Ryzen 5 7500F", Brand = "AMD", Category = "CPU", Socket = "AM5", RamType = "DDR5", TdpWatt = 65, PerformanceScore = 78, PriceVnd = 3_990_000m, IsActive = true };
            var ram = new PcComponent { Id = 2, Name = "Corsair 32GB (2x16GB) DDR5", Brand = "Corsair", Category = "RAM", RamType = "DDR5", TdpWatt = 8, PerformanceScore = 88, PriceVnd = 2_690_000m, IsActive = true };
            db.PcComponents.AddRange(cpu, ram);

            db.SavedBuilds.AddRange(
                new SavedBuild
                {
                    Id = 1, UserId = "user-a", BuildName = "Public Build 1", ShareCode = "PUB00001",
                    IsPublic = true, TotalPrice = 15_000_000m,
                    Items = new List<SavedBuildItem>
                    {
                        new() { PcComponentId = 1, SlotCategory = "CPU", UnitPriceVnd = cpu.PriceVnd },
                        new() { PcComponentId = 2, SlotCategory = "RAM", UnitPriceVnd = ram.PriceVnd }
                    }
                },
                new SavedBuild
                {
                    Id = 2, UserId = "user-b", BuildName = "Secret Private Build of B", ShareCode = "PRIV000B",
                    IsPublic = false, TotalPrice = 25_000_000m,
                    Items = new List<SavedBuildItem>
                    {
                        new() { PcComponentId = 1, SlotCategory = "CPU", UnitPriceVnd = cpu.PriceVnd },
                        new() { PcComponentId = 2, SlotCategory = "RAM", UnitPriceVnd = ram.PriceVnd }
                    }
                },
                new SavedBuild
                {
                    Id = 3, UserId = "user-a", BuildName = "Own Private Build of A", ShareCode = "PRIV000A",
                    IsPublic = false, TotalPrice = 18_000_000m,
                    Items = new List<SavedBuildItem>
                    {
                        new() { PcComponentId = 1, SlotCategory = "CPU", UnitPriceVnd = cpu.PriceVnd },
                        new() { PcComponentId = 2, SlotCategory = "RAM", UnitPriceVnd = ram.PriceVnd }
                    }
                }
            );
            await db.SaveChangesAsync();

            var controller = new PcBuilderController(db, new PcBuilderService(db), userManager);
            var httpContext = new DefaultHttpContext
            {
                User = new ClaimsPrincipal(new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.NameIdentifier, "user-a"),
                    new Claim(ClaimTypes.Name, "a@test.vn")
                }, "TestAuth"))
            };
            controller.ControllerContext = new ControllerContext { HttpContext = httpContext };

            // User A cố tình truyền ShareCode bí mật PRIV000B của User B
            var result = Assert.IsType<ViewResult>(await controller.Compare("PUB00001,PRIV000B"));
            var vm = Assert.IsType<PcBuilderCompareViewModel>(result.Model);

            // PRIV000B tuyệt đối không xuất hiện trong AvailableBuilds hay BuildA/BuildB
            Assert.DoesNotContain(vm.AvailableBuilds, b => b.ShareCode == "PRIV000B");
            Assert.NotEqual("PRIV000B", vm.BuildA?.Build.ShareCode);
            Assert.NotEqual("PRIV000B", vm.BuildB?.Build.ShareCode);
            // User A vẫn thấy cấu hình riêng PRIV000A của chính mình
            Assert.Contains(vm.AvailableBuilds, b => b.ShareCode == "PRIV000A");
        }

        [Fact]
        public async Task Compare_SameBuildSelectedTwice_HandlesValueScoreSafelyWithoutDivideByZero()
        {
            using var db = CreateDb();
            using var userManager = CreateUserManager(db);

            var cpu = new PcComponent { Id = 1, Name = "Ryzen 5 5600G", Brand = "AMD", Category = "CPU", Socket = "AM4", RamType = "DDR4", TdpWatt = 65, PerformanceScore = 64, SpecsSummary = "có iGPU", PriceVnd = 3_290_000m, IsActive = true };
            var ram = new PcComponent { Id = 2, Name = "Kingston 16GB DDR4", Brand = "Kingston", Category = "RAM", RamType = "DDR4", TdpWatt = 5, PerformanceScore = 62, PriceVnd = 990_000m, IsActive = true };
            db.PcComponents.AddRange(cpu, ram);
            db.SavedBuilds.Add(new SavedBuild
            {
                Id = 1, BuildName = "Office PC", ShareCode = "SAME0001", IsPublic = true, TotalPrice = 10_000_000m,
                Items = new List<SavedBuildItem>
                {
                    new() { PcComponentId = 1, SlotCategory = "CPU", UnitPriceVnd = cpu.PriceVnd },
                    new() { PcComponentId = 2, SlotCategory = "RAM", UnitPriceVnd = ram.PriceVnd }
                }
            });
            await db.SaveChangesAsync();

            var controller = new PcBuilderController(db, new PcBuilderService(db), userManager);
            controller.ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext() };

            var result = Assert.IsType<ViewResult>(await controller.Compare("SAME0001,SAME0001"));
            var vm = Assert.IsType<PcBuilderCompareViewModel>(result.Model);

            Assert.True(vm.IsSameBuildSelected);
            Assert.NotNull(vm.BuildA);
            Assert.NotNull(vm.BuildB);
            Assert.Equal(80, vm.BuildA!.ValueScore);
            Assert.Equal(80, vm.BuildB!.ValueScore);
        }

        [Fact]
        public async Task AccountController_UpdateProfile_ValidAndEmptyFullName_WorksAndSetsSecurityTab()
        {
            using var db = CreateDb();
            using var userManager = CreateUserManager(db);

            var user = new ApplicationUser { Id = "u1", UserName = "u1@test.vn", Email = "u1@test.vn", FullName = "Tên Cũ" };
            await userManager.CreateAsync(user);

            var httpContext = new DefaultHttpContext
            {
                User = new ClaimsPrincipal(new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.NameIdentifier, "u1"),
                    new Claim(ClaimTypes.Name, "u1@test.vn")
                }, "TestAuth"))
            };

            var controller = new AccountController(userManager, null!, db, new PcBuilderService(db))
            {
                ControllerContext = new ControllerContext { HttpContext = httpContext },
                TempData = new TempDataDictionary(httpContext, new EmptyTempDataProvider())
            };

            // 1. Bỏ trống Họ tên -> báo lỗi & giữ Tab security
            var emptyRes = Assert.IsType<RedirectToActionResult>(await controller.UpdateProfile(new UpdateProfileInput { FullName = "   " }));
            Assert.Equal("Profile", emptyRes.ActionName);
            Assert.Equal("security", controller.TempData["ActiveTab"]);
            Assert.NotNull(controller.TempData["SecurityError"]);
            Assert.Equal("Tên Cũ", (await userManager.FindByIdAsync("u1"))!.FullName);

            // 2. Cập nhật hợp lệ -> lưu tên mới
            controller.TempData.Clear();
            var okRes = Assert.IsType<RedirectToActionResult>(await controller.UpdateProfile(new UpdateProfileInput { FullName = "Nguyễn Văn Mới" }));
            Assert.Equal("Profile", okRes.ActionName);
            Assert.Equal("security", controller.TempData["ActiveTab"]);
            Assert.Equal("Nguyễn Văn Mới", (await userManager.FindByIdAsync("u1"))!.FullName);
        }
    }
}
