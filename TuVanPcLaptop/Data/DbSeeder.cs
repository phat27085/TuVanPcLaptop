using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TuVanPcLaptop.Models;

namespace TuVanPcLaptop.Data
{
    public static class DbSeeder
    {
        public static async Task SeedAsync(IServiceProvider services, ILogger logger, bool seedDemoAccounts = false)
        {
            using var scope = services.CreateScope();
            var sp = scope.ServiceProvider;

            var dbContext = sp.GetRequiredService<ApplicationDbContext>();
            try
            {
                if (!await dbContext.Database.CanConnectAsync())
                {
                    logger.LogWarning("Chua ket noi duoc SQL Server (TuVanPcLaptopDB). Hay chay file Database/TuVanPcLaptop.sql tren SSMS.");
                    return;
                }

                _ = await dbContext.Roles.CountAsync();
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "CSDL TuVanPcLaptopDB chua san sang. Vui long chay Database/TuVanPcLaptop.sql tren SSMS.");
                return;
            }

            var roleManager = sp.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = sp.GetRequiredService<UserManager<ApplicationUser>>();

            // 1. Tạo 2 Role mặc định: Admin và User
            string[] roles = { "Admin", "User" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            if (!seedDemoAccounts)
            {
                logger.LogInformation("Bo qua seed tai khoan Demo (SeedDemoAccounts = false / Production).");
                return;
            }

            // 2. Tài khoản Admin Demo phục vụ chấm Đồ án: admin@studytech.vn / Admin@123
            await EnsureUserAsync(userManager, logger,
                "admin@studytech.vn", "Admin@123", "Quản trị viên Hệ thống (Demo)", "Admin");

            // 3. Tài khoản Sinh viên Demo phục vụ chấm Đồ án: sinhvien@studytech.vn / User@123
            await EnsureUserAsync(userManager, logger,
                "sinhvien@studytech.vn", "User@123", "Nguyễn Minh Nhật (Sinh viên Demo)", "User");
        }

        private static async Task EnsureUserAsync(
            UserManager<ApplicationUser> userManager,
            ILogger logger,
            string email,
            string password,
            string fullName,
            string role)
        {
            var user = await userManager.FindByEmailAsync(email);
            if (user == null)
            {
                user = new ApplicationUser
                {
                    UserName = email,
                    Email = email,
                    FullName = fullName,
                    EmailConfirmed = true,
                    CreatedAt = DateTime.UtcNow
                };

                var result = await userManager.CreateAsync(user, password);
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(user, role);
                    logger.LogInformation("Da tao tai khoan {Role} mac dinh: {Email}", role, email);
                }
                else
                {
                    logger.LogWarning("Khong the tao tai khoan {Email}: {Errors}",
                        email, string.Join("; ", result.Errors.Select(e => e.Description)));
                }
            }
            else if (!await userManager.IsInRoleAsync(user, role))
            {
                await userManager.AddToRoleAsync(user, role);
            }
        }
    }
}
