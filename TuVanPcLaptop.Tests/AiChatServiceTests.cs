using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using TuVanPcLaptop.Data;
using TuVanPcLaptop.Models;
using TuVanPcLaptop.Services;
using Xunit;

namespace TuVanPcLaptop.Tests
{
    public class AiChatServiceTests
    {
        private sealed class DummyHttpClientFactory : IHttpClientFactory
        {
            public HttpClient CreateClient(string name) => new();
        }

        private static ApplicationDbContext CreateSeededDb()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
            var db = new ApplicationDbContext(options);

            db.Majors.Add(new Major
            {
                Id = 1, Code = "IT", Name = "Công nghệ Thông tin", IsActive = true,
                WeightCpu = 30, WeightGpu = 10, WeightRam = 25, WeightPortability = 15, WeightDisplay = 10, WeightPrice = 10,
                BudgetCpuPct = 28, BudgetGpuPct = 18, BudgetMainPct = 15, BudgetRamPct = 15, BudgetSsdPct = 10, BudgetPsuPct = 8, BudgetCasePct = 6
            });
            db.Softwares.Add(new Software
            {
                Id = 2, Name = "Docker", Category = "DevOps",
                MinRamGb = 16, RecRamGb = 16, MinCpuScore = 55, RecCpuScore = 72, MinGpuScore = 20, RecGpuScore = 30, NeedDedicatedGpu = false
            });
            db.MajorSoftwares.Add(new MajorSoftware { MajorId = 1, SoftwareId = 2 });
            db.Laptops.AddRange(
                new Laptop { Id = 1, Brand = "Asus", Model = "Vivobook 15 OLED", PriceVnd = 16_000_000m, CpuName = "Core i5-13500H", CpuScore = 76, GpuName = "Iris Xe", GpuScore = 36, RamGb = 16, SsdGb = 512, ScreenSizeInch = 15.6m, ColorGamutPercent = 100, WeightKg = 1.7m, BatteryHours = 7m, PortabilityScore = 73, DisplayScore = 94, IsActive = true },
                new Laptop { Id = 2, Brand = "Lenovo", Model = "LOQ 15ARP9", PriceVnd = 22_000_000m, CpuName = "Ryzen 7", CpuScore = 82, GpuName = "RTX 4060", GpuScore = 88, HasDedicatedGpu = true, RamGb = 24, SsdGb = 512, ScreenSizeInch = 15.6m, ColorGamutPercent = 100, WeightKg = 2.38m, BatteryHours = 4m, PortabilityScore = 44, DisplayScore = 86, IsActive = true }
            );
            db.PcComponents.AddRange(
                new PcComponent { Id = 1, Name = "Intel Core i5-12400F", Brand = "Intel", Category = "CPU", Socket = "LGA1700", RamType = "DDR4/DDR5", TdpWatt = 65, PerformanceScore = 68, PriceVnd = 3_190_000m, IsActive = true },
                new PcComponent { Id = 2, Name = "MSI PRO B760M-E DDR4", Brand = "MSI", Category = "Mainboard", Socket = "LGA1700", RamType = "DDR4", FormFactor = "mATX", TdpWatt = 40, PerformanceScore = 65, PriceVnd = 2_590_000m, IsActive = true },
                new PcComponent { Id = 3, Name = "Kingston 16GB DDR4", Brand = "Kingston", Category = "RAM", RamType = "DDR4", TdpWatt = 5, PerformanceScore = 62, PriceVnd = 990_000m, IsActive = true },
                new PcComponent { Id = 4, Name = "Gigabyte RTX 3050 6GB", Brand = "GIGABYTE", Category = "VGA", TdpWatt = 70, PerformanceScore = 56, PriceVnd = 4_790_000m, IsActive = true },
                new PcComponent { Id = 5, Name = "Kingston NV2 500GB", Brand = "Kingston", Category = "SSD", TdpWatt = 5, PerformanceScore = 62, PriceVnd = 950_000m, IsActive = true },
                new PcComponent { Id = 6, Name = "DeepCool PK650D 650W", Brand = "DeepCool", Category = "PSU", PsuWattage = 650, PerformanceScore = 74, PriceVnd = 1_350_000m, IsActive = true },
                new PcComponent { Id = 7, Name = "Montech AIR 100", Brand = "Montech", Category = "Case", FormFactor = "mATX", PerformanceScore = 74, PriceVnd = 990_000m, IsActive = true }
            );
            db.SaveChanges();
            return db;
        }

        private static AiChatService CreateService(ApplicationDbContext db)
        {
            var config = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?> { ["GeminiAi:ApiKey"] = "" })
                .Build();
            return new AiChatService(
                db,
                new LaptopAdvisorService(db),
                new PcBuilderService(db),
                new DummyHttpClientFactory(),
                config,
                NullLogger<AiChatService>.Instance);
        }

        [Fact]
        public async Task AskAsync_FallbackBranches_DoNotWriteConsultationLogs()
        {
            using var db = CreateSeededDb();
            var svc = CreateService(db);

            var r1 = await svc.AskAsync(new AiChatRequest { Message = "Học CNTT 15 triệu nên mua laptop nào?" });
            var r2 = await svc.AskAsync(new AiChatRequest { Message = "Ráp PC CNTT 18 triệu" });
            var r3 = await svc.AskAsync(new AiChatRequest { Message = "18 triệu học CNTT nên mua Laptop hay Build PC?" });

            Assert.Equal("local", r1.Mode);
            Assert.Equal("local", r2.Mode);
            Assert.Equal("local", r3.Mode);
            Assert.Equal(0, await db.ConsultationLogs.CountAsync());
        }

        [Fact]
        public async Task AskAsync_OverBudgetNote_OnlyShownWhenBudgetSpecifiedOrExceeded()
        {
            using var db = CreateSeededDb();
            var svc = CreateService(db);

            var noBudgetRes = await svc.AskAsync(new AiChatRequest { Message = "Máy 8GB RAM có chạy nổi Docker không?" });
            Assert.DoesNotContain("nhỉnh hơn ngân sách", noBudgetRes.Reply);

            var tightBudgetRes = await svc.AskAsync(new AiChatRequest { Message = "Học CNTT 15 triệu nên mua laptop nào?" });
            Assert.Contains("nhỉnh hơn ngân sách", tightBudgetRes.Reply);
        }
    }
}
