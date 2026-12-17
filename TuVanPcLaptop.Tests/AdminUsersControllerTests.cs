using System.Security.Claims;
using Xunit;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using TuVanPcLaptop.Areas.Admin.Controllers;
using TuVanPcLaptop.Data;
using TuVanPcLaptop.Models;

namespace TuVanPcLaptop.Tests
{
    public class AdminUsersControllerTests
    {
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
            var options = Options.Create(new IdentityOptions
            {
                Password = new PasswordOptions
                {
                    RequireDigit = true,
                    RequireLowercase = true,
                    RequireUppercase = true,
                    RequireNonAlphanumeric = true,
                    RequiredLength = 8
                }
            });

            var pwdValidators = new IPasswordValidator<ApplicationUser>[] { new PasswordValidator<ApplicationUser>() };
            var userValidators = new IUserValidator<ApplicationUser>[] { new UserValidator<ApplicationUser>() };

            return new UserManager<ApplicationUser>(
                store,
                options,
                new PasswordHasher<ApplicationUser>(),
                userValidators,
                pwdValidators,
                new UpperInvariantLookupNormalizer(),
                new IdentityErrorDescriber(),
                null!,
                NullLogger<UserManager<ApplicationUser>>.Instance);
        }

        [Fact]
        public async Task Edit_WeakPassword_DoesNotSavePartialChanges()
        {
            using var db = CreateDb();
            using var userManager = CreateUserManager(db);

            var targetUser = new ApplicationUser
            {
                Id = "user-target",
                UserName = "student@studytech.vn",
                Email = "student@studytech.vn",
                FullName = "Tên Ban Đầu"
            };
            var res = await userManager.CreateAsync(targetUser, "User@123");
            Assert.True(res.Succeeded);

            var controller = new UsersController(userManager, db);
            controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext
                {
                    User = new ClaimsPrincipal(new ClaimsIdentity(new[]
                    {
                        new Claim(ClaimTypes.NameIdentifier, "admin-1"),
                        new Claim(ClaimTypes.Role, "Admin")
                    }, "TestAuth"))
                }
            };

            var actionResult = await controller.Edit(new AdminUserEditViewModel
            {
                Id = "user-target",
                FullName = "Tên Đã Bị Đổi Dở Dang",
                Role = "User",
                NewPassword = "123"
            });

            var viewResult = Assert.IsType<ViewResult>(actionResult);
            Assert.False(controller.ModelState.IsValid);
            Assert.True(controller.ModelState.ContainsKey(nameof(AdminUserEditViewModel.NewPassword)));

            var reloaded = await db.Users.AsNoTracking().FirstAsync(u => u.Id == "user-target");
            Assert.Equal("Tên Ban Đầu", reloaded.FullName);
        }
    }
}
