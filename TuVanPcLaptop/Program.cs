using System.Threading.RateLimiting;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using TuVanPcLaptop.Data;
using TuVanPcLaptop.Helpers;
using TuVanPcLaptop.Models;
using TuVanPcLaptop.Services;

var builder = WebApplication.CreateBuilder(args);

// Lưu DataProtection Keys trong thư mục App_Data của project để hoạt động ổn định trên mọi môi trường
var keysFolder = Path.Combine(builder.Environment.ContentRootPath, "App_Data", "DataProtectionKeys");
Directory.CreateDirectory(keysFolder);
builder.Services.AddDataProtection()
    .PersistKeysToFileSystem(new DirectoryInfo(keysFolder));

// 1. Cấu hình SQL Server DbContext
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Chưa cấu hình chuỗi kết nối 'DefaultConnection' trong appsettings.json.");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

// 2. Cấu hình ASP.NET Core Identity (2 role: Admin / User) khớp schema Version1 trong TuVanPcLaptop.sql
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.Stores.SchemaVersion = IdentitySchemaVersions.Version1;
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireNonAlphanumeric = true;
    options.Password.RequiredLength = 8;
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
    options.Lockout.AllowedForNewUsers = true;
    options.User.RequireUniqueEmail = true;
    options.SignIn.RequireConfirmedAccount = false;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddErrorDescriber<VietnameseIdentityErrorDescriber>()
.AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/AccessDenied";
    options.ExpireTimeSpan = TimeSpan.FromDays(7);
    options.Cookie.HttpOnly = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    options.Events.OnRedirectToLogin = ctx =>
    {
        if (string.Equals(ctx.Request.Headers["X-Requested-With"], "XMLHttpRequest", StringComparison.OrdinalIgnoreCase))
        {
            ctx.Response.StatusCode = StatusCodes.Status401Unauthorized;
            ctx.Response.ContentType = "application/json; charset=utf-8";
            var json = System.Text.Json.JsonSerializer.Serialize(new
            {
                success = false,
                requiresLogin = true,
                loginUrl = ctx.RedirectUri,
                message = "Vui lòng đăng nhập để thực hiện thao tác này."
            });
            return ctx.Response.WriteAsync(json);
        }
        ctx.Response.Redirect(ctx.RedirectUri);
        return Task.CompletedTask;
    };
});

builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.OnRejected = async (context, token) =>
    {
        var req = context.HttpContext.Request;
        bool isHtmlNav = req.Path.StartsWithSegments("/Account/Login", StringComparison.OrdinalIgnoreCase)
            || (req.Headers.Accept.ToString().Contains("text/html", StringComparison.OrdinalIgnoreCase)
                && !string.Equals(req.Headers["X-Requested-With"], "XMLHttpRequest", StringComparison.OrdinalIgnoreCase));

        if (isHtmlNav)
        {
            context.HttpContext.Response.ContentType = "text/html; charset=utf-8";
            await context.HttpContext.Response.WriteAsync("""
                <!DOCTYPE html>
                <html lang="vi"><head><meta charset="utf-8" /><meta name="viewport" content="width=device-width,initial-scale=1" />
                <title>Quá nhiều yêu cầu - TuVanPcLaptop</title></head>
                <body style="font-family:system-ui,-apple-system,sans-serif;background:#fafafa;color:#111111;display:flex;align-items:center;justify-content:center;min-height:100vh;margin:0;padding:16px;">
                <div style="background:#ffffff;border:1px solid #e5e7eb;border-radius:16px;padding:28px;max-width:440px;text-align:center;box-shadow:0 1px 2px rgba(0,0,0,.03);">
                <h2 style="margin:0 0 10px;color:#b91c1c;">Thao tác quá nhanh (HTTP 429)</h2>
                <p style="color:#6b7280;line-height:1.5;margin:0 0 20px;">Bạn đã gửi yêu cầu vượt giới hạn an toàn. Vui lòng đợi <strong>1 phút</strong> rồi thử lại.</p>
                <a href="/Account/Login" style="display:inline-block;background:#111111;color:#ffffff;text-decoration:none;padding:10px 20px;border-radius:999px;font-weight:600;">Quay lại Đăng nhập</a>
                </div></body></html>
                """, token);
            return;
        }

        context.HttpContext.Response.ContentType = "application/json; charset=utf-8";
        await context.HttpContext.Response.WriteAsync(
            "{\"error\":\"Bạn gửi yêu cầu quá nhanh. Vui lòng thử lại sau 1 phút.\"}", token);
    };

    options.AddPolicy("AiChatLimit", httpContext =>
        RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            factory: _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 15,
                Window = TimeSpan.FromMinutes(1),
                QueueLimit = 0
            }));

    options.AddPolicy("LoginLimit", httpContext =>
        RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            factory: _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 10,
                Window = TimeSpan.FromMinutes(1),
                QueueLimit = 0
            }));

    options.AddPolicy("AutoBuildLimit", httpContext =>
        RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            factory: _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 20,
                Window = TimeSpan.FromMinutes(1),
                QueueLimit = 0
            }));

    options.AddPolicy("FeedbackLimit", httpContext =>
        RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            factory: _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 20,
                Window = TimeSpan.FromMinutes(1),
                QueueLimit = 0
            }));
});

// 3. Đăng ký Services nghiệp vụ
builder.Services.AddHttpClient();
builder.Services.AddScoped<ILaptopAdvisorService, LaptopAdvisorService>();
builder.Services.AddScoped<IPcBuilderService, PcBuilderService>();
builder.Services.AddScoped<IAiChatService, AiChatService>();

builder.Services.AddControllersWithViews();

var app = builder.Build();

// 4. Seed Role & tài khoản Demo (chỉ seed tài khoản Demo ở Development hoặc khi bật SeedDemoAccounts = true)
bool seedDemoAccounts = app.Environment.IsDevelopment() || builder.Configuration.GetValue<bool>("SeedDemoAccounts");
await DbSeeder.SeedAsync(app.Services, app.Logger, seedDemoAccounts);

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

// Security Headers Middleware (OWASP)
app.Use(async (context, next) =>
{
    context.Response.Headers["X-Content-Type-Options"] = "nosniff";
    context.Response.Headers["X-Frame-Options"] = "DENY";
    context.Response.Headers["Referrer-Policy"] = "strict-origin-when-cross-origin";
    await next();
});

app.UseStaticFiles();

app.UseStatusCodePagesWithReExecute("/Home/StatusCodePage", "?code={0}");

app.UseRouting();

app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
