using Microsoft.EntityFrameworkCore;
using TuVanPcLaptop.Data;
using TuVanPcLaptop.Models;
using TuVanPcLaptop.Services;
using Xunit;

namespace TuVanPcLaptop.Tests
{
    public class LaptopAdvisorServiceTests
    {
        private static ApplicationDbContext CreateInMemoryDb()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
            return new ApplicationDbContext(options);
        }

        private static Major MakeItMajor() => new()
        {
            Id = 1, Code = "IT", Name = "Công nghệ Thông tin", IsActive = true,
            WeightCpu = 30, WeightGpu = 10, WeightRam = 25, WeightPortability = 15, WeightDisplay = 10, WeightPrice = 10,
            BudgetCpuPct = 28, BudgetGpuPct = 18, BudgetMainPct = 15, BudgetRamPct = 15, BudgetSsdPct = 10, BudgetPsuPct = 8, BudgetCasePct = 6
        };

        private static Laptop MakeLaptop(
            int id, string model, decimal price, int cpuScore = 75, int gpuScore = 50, bool hasGpu = false,
            int ram = 16, int ssd = 512, int gamut = 100, decimal weight = 1.5m, decimal battery = 9.0m,
            int portScore = 82, int dispScore = 85, bool ramUpgradeable = true) => new()
        {
            Id = id, Brand = "TestBrand", Model = model, PriceVnd = price,
            CpuName = "Test CPU", CpuScore = cpuScore,
            GpuName = hasGpu ? "RTX 4060 8GB" : "Iris Xe", GpuScore = gpuScore, HasDedicatedGpu = hasGpu,
            RamGb = ram, SsdGb = ssd, ScreenSizeInch = 14.0m, ColorGamutPercent = gamut,
            WeightKg = weight, BatteryHours = battery, PortabilityScore = portScore, DisplayScore = dispScore,
            IsRamUpgradeable = ramUpgradeable, IsActive = true, Description = "Test laptop"
        };

        [Theory]
        [InlineData(AdvisorPriority.Balanced)]
        [InlineData(AdvisorPriority.Performance)]
        [InlineData(AdvisorPriority.Portability)]
        [InlineData(AdvisorPriority.Display)]
        [InlineData(AdvisorPriority.Budget)]
        public async Task RecommendAsync_AllPriorities_NormalizeWeightsTo100(AdvisorPriority priority)
        {
            using var db = CreateInMemoryDb();
            db.Majors.Add(MakeItMajor());
            db.Laptops.Add(MakeLaptop(1, "Laptop A", 18_000_000m));
            await db.SaveChangesAsync();

            var svc = new LaptopAdvisorService(db);
            var res = await svc.RecommendAsync(new LaptopAdvisorRequest
            {
                MajorId = 1, MinBudget = 12_000_000m, MaxBudget = 24_000_000m, Priority = priority
            });

            var w = res.NormalizedWeights;
            var sum = w.Cpu + w.Gpu + w.Ram + w.Portability + w.Display + w.Price;
            Assert.InRange(sum, 99.5, 100.5);
        }

        [Fact]
        public async Task RecommendAsync_PriceScore_DecreasesLinearlyTowardMaxBudget()
        {
            using var db = CreateInMemoryDb();
            db.Majors.Add(MakeItMajor());
            db.Laptops.AddRange(
                MakeLaptop(1, "Cheap 13M", 13_000_000m),
                MakeLaptop(2, "Mid 18M", 18_000_000m),
                MakeLaptop(3, "Max 23.5M", 23_500_000m)
            );
            await db.SaveChangesAsync();

            var svc = new LaptopAdvisorService(db);
            var res = await svc.RecommendAsync(new LaptopAdvisorRequest
            {
                MajorId = 1, MinBudget = 12_000_000m, MaxBudget = 24_000_000m, Priority = AdvisorPriority.Budget
            });

            var pCheap = res.Recommendations.First(r => r.Laptop.Id == 1).PriceScore;
            var pMid = res.Recommendations.First(r => r.Laptop.Id == 2).PriceScore;
            var pMax = res.Recommendations.First(r => r.Laptop.Id == 3).PriceScore;

            Assert.True(pCheap > pMid);
            Assert.True(pMid > pMax);
            Assert.True(pCheap >= 90);
            Assert.True(pMax <= 35);
        }

        [Fact]
        public void EvaluateSoftwareCompatibility_Smooth_ReturnsGreenStatus()
        {
            using var db = CreateInMemoryDb();
            var svc = new LaptopAdvisorService(db);
            var laptop = MakeLaptop(1, "RTX 4060 Laptop", 24_000_000m, cpuScore: 82, gpuScore: 88, hasGpu: true, ram: 16);
            var blender = new Software { Id = 1, Name = "Blender", MinRamGb = 16, RecRamGb = 16, MinCpuScore = 60, RecCpuScore = 75, MinGpuScore = 60, RecGpuScore = 70, NeedDedicatedGpu = true };

            var results = svc.EvaluateSoftwareCompatibility(laptop, new List<Software> { blender });

            Assert.Single(results);
            Assert.Equal(SoftwareCompatibilityStatus.Smooth, results[0].Status);
            Assert.Equal("Chạy mượt", results[0].StatusLabel);
        }

        [Fact]
        public void EvaluateSoftwareCompatibility_Basic_ReturnsYellowStatus()
        {
            using var db = CreateInMemoryDb();
            var svc = new LaptopAdvisorService(db);
            var laptop = MakeLaptop(1, "Ultrabook 8GB", 13_000_000m, cpuScore: 62, gpuScore: 34, hasGpu: false, ram: 8);
            var ps = new Software { Id = 1, Name = "Adobe Photoshop", MinRamGb = 8, RecRamGb = 16, MinCpuScore = 45, RecCpuScore = 68, MinGpuScore = 30, RecGpuScore = 50, NeedDedicatedGpu = false };

            var results = svc.EvaluateSoftwareCompatibility(laptop, new List<Software> { ps });

            Assert.Single(results);
            Assert.Equal(SoftwareCompatibilityStatus.Basic, results[0].Status);
            Assert.Equal("Chạy cơ bản", results[0].StatusLabel);
        }

        [Fact]
        public void EvaluateSoftwareCompatibility_InsufficientRam_ReturnsNotRecommended()
        {
            using var db = CreateInMemoryDb();
            var svc = new LaptopAdvisorService(db);
            var laptop = MakeLaptop(1, "Laptop 8GB", 13_000_000m, cpuScore: 70, gpuScore: 40, hasGpu: false, ram: 8);
            var docker = new Software { Id = 1, Name = "Docker", MinRamGb = 16, RecRamGb = 16, MinCpuScore = 55, RecCpuScore = 72, MinGpuScore = 20, RecGpuScore = 30, NeedDedicatedGpu = false };

            var results = svc.EvaluateSoftwareCompatibility(laptop, new List<Software> { docker });

            Assert.Equal(SoftwareCompatibilityStatus.NotRecommended, results[0].Status);
            Assert.Equal("Không khuyến nghị", results[0].StatusLabel);
        }

        [Fact]
        public void EvaluateSoftwareCompatibility_MissingDedicatedGpu_ReturnsNotRecommended()
        {
            using var db = CreateInMemoryDb();
            var svc = new LaptopAdvisorService(db);
            var laptop = MakeLaptop(1, "No dGPU Laptop", 20_000_000m, cpuScore: 85, gpuScore: 60, hasGpu: false, ram: 16);
            var revit = new Software { Id = 1, Name = "Revit", MinRamGb = 16, RecRamGb = 16, MinCpuScore = 65, RecCpuScore = 75, MinGpuScore = 55, RecGpuScore = 70, NeedDedicatedGpu = true };

            var results = svc.EvaluateSoftwareCompatibility(laptop, new List<Software> { revit });

            Assert.Equal(SoftwareCompatibilityStatus.NotRecommended, results[0].Status);
            Assert.Contains("GPU rời", results[0].Reason);
        }

        [Fact]
        public async Task RecommendAsync_Ssd256GbUnderPerformance_ReceivesLowerScoreThan512Gb()
        {
            using var db = CreateInMemoryDb();
            db.Majors.Add(MakeItMajor());
            db.Laptops.AddRange(
                MakeLaptop(1, "SSD 256GB", 20_000_000m, cpuScore: 80, gpuScore: 52, ram: 16, ssd: 256),
                MakeLaptop(2, "SSD 512GB", 20_000_000m, cpuScore: 80, gpuScore: 52, ram: 16, ssd: 512)
            );
            await db.SaveChangesAsync();

            var svc = new LaptopAdvisorService(db);
            var res = await svc.RecommendAsync(new LaptopAdvisorRequest
            {
                MajorId = 1, MinBudget = 12_000_000m, MaxBudget = 24_000_000m, Priority = AdvisorPriority.Performance
            });

            var s256 = res.Recommendations.First(r => r.Laptop.Id == 1).MatchPercent;
            var s512 = res.Recommendations.First(r => r.Laptop.Id == 2).MatchPercent;
            Assert.True(s512 > s256);
        }

        [Fact]
        public async Task RecommendAsync_Soldered8GbRam_IncludesWarningInCons()
        {
            using var db = CreateInMemoryDb();
            db.Majors.Add(MakeItMajor());
            db.Laptops.Add(MakeLaptop(1, "Soldered 8GB", 14_000_000m, ram: 8, ramUpgradeable: false));
            await db.SaveChangesAsync();

            var svc = new LaptopAdvisorService(db);
            var res = await svc.RecommendAsync(new LaptopAdvisorRequest
            {
                MajorId = 1, MinBudget = 12_000_000m, MaxBudget = 20_000_000m, Priority = AdvisorPriority.Balanced
            });

            var item = res.Recommendations.Single();
            Assert.Contains(item.Cons, c => c.Contains("RAM 8GB hàn chết"));
        }

        [Fact]
        public void CalculateRamStorageScore_ReflectsTiersProperly()
        {
            using var db = CreateInMemoryDb();
            var svc = new LaptopAdvisorService(db);
            var low = svc.CalculateRamStorageScore(MakeLaptop(1, "Low", 12_000_000m, ram: 8, ssd: 256));
            var mid = svc.CalculateRamStorageScore(MakeLaptop(2, "Mid", 16_000_000m, ram: 16, ssd: 512));
            var high = svc.CalculateRamStorageScore(MakeLaptop(3, "High", 25_000_000m, ram: 32, ssd: 1024));

            Assert.True(high > mid);
            Assert.True(mid > low);
            Assert.Equal(100, high);
        }

        [Fact]
        public void IsHighEndDisplay_ChecksNumericScoresInsteadOfStringMatching()
        {
            var oled = MakeLaptop(1, "Normal Name", 20_000_000m, dispScore: 94, gamut: 100);
            var basic = MakeLaptop(2, "OLED Fake Name", 15_000_000m, dispScore: 65, gamut: 65);

            Assert.True(LaptopAdvisorService.IsHighEndDisplay(oled));
            Assert.False(LaptopAdvisorService.IsHighEndDisplay(basic));
        }

        [Fact]
        public async Task RecommendAsync_PerformanceVsBudget_ChangesTop1Winner()
        {
            using var db = CreateInMemoryDb();
            db.Majors.Add(MakeItMajor());
            db.Laptops.AddRange(
                MakeLaptop(1, "Budget 13M", 13_000_000m, cpuScore: 68, gpuScore: 34, hasGpu: false, ram: 16, ssd: 512, portScore: 76, dispScore: 64),
                MakeLaptop(2, "Power 23.5M", 23_500_000m, cpuScore: 86, gpuScore: 88, hasGpu: true, ram: 24, ssd: 1024, portScore: 48, dispScore: 86)
            );
            await db.SaveChangesAsync();

            var svc = new LaptopAdvisorService(db);
            var perfRes = await svc.RecommendAsync(new LaptopAdvisorRequest
            {
                MajorId = 1, MinBudget = 12_000_000m, MaxBudget = 24_000_000m, Priority = AdvisorPriority.Performance
            });
            var budgetRes = await svc.RecommendAsync(new LaptopAdvisorRequest
            {
                MajorId = 1, MinBudget = 12_000_000m, MaxBudget = 24_000_000m, Priority = AdvisorPriority.Budget
            });

            Assert.Equal(2, perfRes.Recommendations.First().Laptop.Id);
            Assert.Equal(1, budgetRes.Recommendations.First().Laptop.Id);
        }

        [Fact]
        public async Task RecommendAsync_OverBudgetWithin10Percent_IncludedWithOverBudgetFlag()
        {
            using var db = CreateInMemoryDb();
            db.Majors.Add(MakeItMajor());
            db.Laptops.AddRange(
                MakeLaptop(1, "Within 19M", 19_000_000m),
                MakeLaptop(2, "Slightly Over 21.5M", 21_500_000m),
                MakeLaptop(3, "Way Over 30M", 30_000_000m),
                MakeLaptop(4, "Within 17M", 17_000_000m),
                MakeLaptop(5, "Within 18M", 18_000_000m),
                MakeLaptop(6, "Within 16M", 16_000_000m)
            );
            await db.SaveChangesAsync();

            var svc = new LaptopAdvisorService(db);
            var res = await svc.RecommendAsync(new LaptopAdvisorRequest
            {
                MajorId = 1, MinBudget = 12_000_000m, MaxBudget = 20_000_000m, Priority = AdvisorPriority.Balanced
            });

            var slightlyOver = res.Recommendations.FirstOrDefault(r => r.Laptop.Id == 2);
            Assert.NotNull(slightlyOver);
            Assert.True(slightlyOver!.IsOverBudget);
            Assert.DoesNotContain(res.Recommendations, r => r.Laptop.Id == 3);
        }

        [Fact]
        public async Task RecommendAsync_SavesConsultationLogRecord()
        {
            using var db = CreateInMemoryDb();
            db.Majors.Add(MakeItMajor());
            db.Laptops.Add(MakeLaptop(1, "Laptop A", 18_000_000m));
            await db.SaveChangesAsync();

            var svc = new LaptopAdvisorService(db);
            await svc.RecommendAsync(new LaptopAdvisorRequest
            {
                MajorId = 1, MinBudget = 12_000_000m, MaxBudget = 20_000_000m, Priority = AdvisorPriority.Balanced, UserId = "user-123"
            });

            var log = await db.ConsultationLogs.SingleAsync();
            Assert.Equal("LaptopAdvisor", log.Type);
            Assert.Equal("user-123", log.UserId);
            Assert.Equal(20_000_000m, log.BudgetVnd);
        }

        [Fact]
        public async Task RecommendAsync_WhenLogConsultationFalse_DoesNotWriteLog()
        {
            using var db = CreateInMemoryDb();
            db.Majors.Add(MakeItMajor());
            db.Laptops.Add(MakeLaptop(1, "Laptop A", 18_000_000m));
            await db.SaveChangesAsync();

            var svc = new LaptopAdvisorService(db);
            var res = await svc.RecommendAsync(new LaptopAdvisorRequest
            {
                MajorId = 1, MinBudget = 12_000_000m, MaxBudget = 20_000_000m, LogConsultation = false
            });

            Assert.Single(res.Recommendations);
            Assert.Equal(0, await db.ConsultationLogs.CountAsync());
        }

        [Fact]
        public async Task RecommendAsync_PortabilityWithDedicatedGpuSoftware_ReturnsTradeOffNote()
        {
            using var db = CreateInMemoryDb();
            db.Majors.Add(MakeItMajor());
            db.Softwares.Add(new Software
            {
                Id = 1,
                Name = "Blender",
                Category = "3D",
                MinRamGb = 16,
                RecRamGb = 16,
                MinCpuScore = 60,
                RecCpuScore = 75,
                MinGpuScore = 50,
                RecGpuScore = 70,
                NeedDedicatedGpu = true
            });
            db.Laptops.Add(new Laptop
            {
                Id = 1,
                Brand = "Lenovo",
                Model = "LOQ 15",
                PriceVnd = 21_990_000m,
                CpuName = "Core i5-13450HX",
                CpuScore = 84,
                GpuName = "RTX 4050",
                GpuScore = 78,
                HasDedicatedGpu = true,
                RamGb = 16,
                SsdGb = 512,
                ScreenSizeInch = 15.6m,
                ColorGamutPercent = 100,
                WeightKg = 2.4m,
                BatteryHours = 4.5m,
                PortabilityScore = 50,
                DisplayScore = 82,
                IsActive = true
            });
            await db.SaveChangesAsync();

            var svc = new LaptopAdvisorService(db);

            var portabilityRes = await svc.RecommendAsync(new LaptopAdvisorRequest
            {
                MajorId = 1,
                MinBudget = 15_000_000m,
                MaxBudget = 25_000_000m,
                SoftwareIds = new List<int> { 1 },
                Priority = AdvisorPriority.Portability,
                LogConsultation = false
            });
            Assert.NotNull(portabilityRes.TradeOffNote);
            Assert.Contains("Lưu ý thực tế", portabilityRes.TradeOffNote);

            var balancedRes = await svc.RecommendAsync(new LaptopAdvisorRequest
            {
                MajorId = 1,
                MinBudget = 15_000_000m,
                MaxBudget = 25_000_000m,
                SoftwareIds = new List<int> { 1 },
                Priority = AdvisorPriority.Balanced,
                LogConsultation = false
            });
            Assert.Null(balancedRes.TradeOffNote);
        }

        [Theory]
        [InlineData("Balanced", "Cân bằng chuẩn ngành")]
        [InlineData("Performance", "Hiệu năng tối đa")]
        [InlineData("Portability", "Mỏng nhẹ & Pin trâu")]
        [InlineData("Display", "Màn hình chuẩn màu")]
        [InlineData("Budget", "Tiết kiệm chi phí")]
        public void FormatHelper_ToPriorityLabel_MapsAllPrioritiesToVietnamese(string raw, string expected)
        {
            Assert.Equal(expected, TuVanPcLaptop.Helpers.FormatHelper.ToPriorityLabel(raw));
        }

        [Theory]
        [InlineData("LaptopAdvisor", "Tư vấn Laptop")]
        [InlineData("AutoBuildPC", "Auto-Build PC")]
        [InlineData("ManualBuildPC", "Build PC thủ công")]
        public void FormatHelper_ToConsultationTypeLabel_MapsAllTypesToVietnamese(string raw, string expected)
        {
            Assert.Equal(expected, TuVanPcLaptop.Helpers.FormatHelper.ToConsultationTypeLabel(raw));
        }

        [Fact]
        public async Task RecommendAsync_DifferentMajors_ReturnDistinctTop1Categories()
        {
            using var db = CreateInMemoryDb();
            db.Majors.AddRange(
                new Major { Id = 2, Code = "DESIGN", Name = "Thiết kế Đồ họa & Multimedia", WeightCpu = 20, WeightGpu = 25, WeightRam = 20, WeightPortability = 5, WeightDisplay = 25, WeightPrice = 5, IsActive = true },
                new Major { Id = 4, Code = "ECON", Name = "Kinh tế / Quản trị", WeightCpu = 15, WeightGpu = 5, WeightRam = 15, WeightPortability = 30, WeightDisplay = 15, WeightPrice = 20, IsActive = true },
                new Major { Id = 5, Code = "OFFICE", Name = "Hành chính / Văn phòng", WeightCpu = 15, WeightGpu = 5, WeightRam = 15, WeightPortability = 25, WeightDisplay = 15, WeightPrice = 25, IsActive = true }
            );
            db.Softwares.Add(new Software { Id = 7, Name = "Blender", Category = "3D", MinRamGb = 16, RecRamGb = 16, MinCpuScore = 60, RecCpuScore = 75, MinGpuScore = 60, RecGpuScore = 70, NeedDedicatedGpu = true });
            db.Laptops.AddRange(
                new Laptop { Id = 1, Brand = "MSI", Model = "Modern 14", PriceVnd = 11_490_000m, CpuScore = 62, GpuScore = 34, HasDedicatedGpu = false, RamGb = 16, SsdGb = 512, WeightKg = 1.40m, BatteryHours = 7.5m, PortabilityScore = 86, DisplayScore = 62, ColorGamutPercent = 65, IsRamUpgradeable = true, IsActive = true },
                new Laptop { Id = 14, Brand = "HP", Model = "Victus 16", PriceVnd = 21_490_000m, CpuScore = 78, GpuScore = 78, HasDedicatedGpu = true, RamGb = 16, SsdGb = 512, WeightKg = 2.31m, BatteryHours = 5.5m, PortabilityScore = 46, DisplayScore = 72, ColorGamutPercent = 65, IsRamUpgradeable = true, IsActive = true },
                new Laptop { Id = 16, Brand = "Dell", Model = "Inspiron 14 Plus", PriceVnd = 20_990_000m, CpuScore = 83, GpuScore = 32, HasDedicatedGpu = false, RamGb = 16, SsdGb = 1024, WeightKg = 1.66m, BatteryHours = 8.0m, PortabilityScore = 78, DisplayScore = 88, ColorGamutPercent = 100, IsRamUpgradeable = true, IsActive = true },
                new Laptop { Id = 20, Brand = "Lenovo", Model = "LOQ 15ARP9", PriceVnd = 23_990_000m, CpuScore = 82, GpuScore = 88, HasDedicatedGpu = true, RamGb = 24, SsdGb = 512, WeightKg = 2.38m, BatteryHours = 4.0m, PortabilityScore = 44, DisplayScore = 86, ColorGamutPercent = 100, IsRamUpgradeable = true, IsActive = true }
            );
            await db.SaveChangesAsync();

            var svc = new LaptopAdvisorService(db);

            var designRes = await svc.RecommendAsync(new LaptopAdvisorRequest
            {
                MajorId = 2, MinBudget = 12_000_000m, MaxBudget = 24_000_000m, SoftwareIds = new List<int> { 7 }, Priority = AdvisorPriority.Balanced, LogConsultation = false
            });
            Assert.Equal("LOQ 15ARP9", designRes.Recommendations[0].Laptop.Model);

            var econPerfRes = await svc.RecommendAsync(new LaptopAdvisorRequest
            {
                MajorId = 4, MinBudget = 12_000_000m, MaxBudget = 24_000_000m, Priority = AdvisorPriority.Performance, LogConsultation = false
            });
            Assert.Equal("Inspiron 14 Plus", econPerfRes.Recommendations[0].Laptop.Model);

            var officeRes = await svc.RecommendAsync(new LaptopAdvisorRequest
            {
                MajorId = 5, MinBudget = 12_000_000m, MaxBudget = 24_000_000m, Priority = AdvisorPriority.Budget, LogConsultation = false
            });
            Assert.Equal("Modern 14", officeRes.Recommendations[0].Laptop.Model);
        }

        [Fact]
        public async Task RecommendAsync_FivePrioritiesOnItMajor_ProduceAtLeastFourDistinctTop1()
        {
            using var db = CreateInMemoryDb();
            db.Majors.Add(new Major { Id = 1, Code = "IT", Name = "Công nghệ Thông tin", WeightCpu = 30, WeightGpu = 10, WeightRam = 25, WeightPortability = 15, WeightDisplay = 10, WeightPrice = 10, IsActive = true });
            db.Laptops.AddRange(
                new Laptop { Id = 5, Brand = "Asus", Model = "Vivobook 15 OLED", PriceVnd = 14_990_000m, CpuScore = 76, GpuScore = 36, HasDedicatedGpu = false, RamGb = 16, SsdGb = 512, WeightKg = 1.70m, BatteryHours = 7.0m, PortabilityScore = 73, DisplayScore = 94, ColorGamutPercent = 100, IsRamUpgradeable = true, IsActive = true },
                new Laptop { Id = 9, Brand = "HP", Model = "Pavilion Aero 13", PriceVnd = 17_990_000m, CpuScore = 74, GpuScore = 44, HasDedicatedGpu = false, RamGb = 16, SsdGb = 512, WeightKg = 0.99m, BatteryHours = 10.5m, PortabilityScore = 97, DisplayScore = 88, ColorGamutPercent = 100, IsRamUpgradeable = false, IsActive = true },
                new Laptop { Id = 10, Brand = "Acer", Model = "Swift Go 14 AI", PriceVnd = 18_990_000m, CpuScore = 79, GpuScore = 48, HasDedicatedGpu = false, RamGb = 16, SsdGb = 512, WeightKg = 1.32m, BatteryHours = 10.0m, PortabilityScore = 90, DisplayScore = 90, ColorGamutPercent = 100, IsRamUpgradeable = false, IsActive = true },
                new Laptop { Id = 15, Brand = "Asus", Model = "Zenbook 14 OLED", PriceVnd = 22_490_000m, CpuScore = 79, GpuScore = 48, HasDedicatedGpu = false, RamGb = 16, SsdGb = 512, WeightKg = 1.20m, BatteryHours = 11.5m, PortabilityScore = 93, DisplayScore = 95, ColorGamutPercent = 100, IsRamUpgradeable = false, IsActive = true },
                new Laptop { Id = 20, Brand = "Lenovo", Model = "LOQ 15ARP9", PriceVnd = 24_990_000m, CpuScore = 82, GpuScore = 88, HasDedicatedGpu = true, RamGb = 24, SsdGb = 512, WeightKg = 2.38m, BatteryHours = 4.0m, PortabilityScore = 44, DisplayScore = 86, ColorGamutPercent = 100, IsRamUpgradeable = true, IsActive = true }
            );
            await db.SaveChangesAsync();

            var svc = new LaptopAdvisorService(db);
            var top1Ids = new HashSet<int>();
            foreach (var prio in new[] { AdvisorPriority.Balanced, AdvisorPriority.Performance, AdvisorPriority.Portability, AdvisorPriority.Display, AdvisorPriority.Budget })
            {
                var res = await svc.RecommendAsync(new LaptopAdvisorRequest
                {
                    MajorId = 1, MinBudget = 12_000_000m, MaxBudget = 24_000_000m, Priority = prio, LogConsultation = false
                });
                top1Ids.Add(res.Recommendations[0].Laptop.Id);
            }

            Assert.True(top1Ids.Count >= 4, $"Kỳ vọng ít nhất 4 Top 1 khác nhau, thực tế: {top1Ids.Count}");
        }

        [Fact]
        public async Task RecommendAsync_BalancedLaptopWithNoDrawbacks_ReturnsEmptyConsAndFormats1TbStorage()
        {
            using var db = CreateInMemoryDb();
            db.Majors.Add(new Major { Id = 1, Code = "IT", Name = "Công nghệ Thông tin", WeightCpu = 30, WeightGpu = 10, WeightRam = 25, WeightPortability = 15, WeightDisplay = 10, WeightPrice = 10, IsActive = true });
            db.Laptops.Add(new Laptop
            {
                Id = 100, Brand = "Dell", Model = "Inspiron 14 Plus", PriceVnd = 20_000_000m,
                CpuName = "Core i7-13620H", CpuScore = 83, GpuName = "Iris Xe", GpuScore = 40,
                HasDedicatedGpu = false, RamGb = 16, SsdGb = 1024, WeightKg = 1.66m,
                BatteryHours = 8.0m, PortabilityScore = 78, DisplayScore = 88, ColorGamutPercent = 100,
                IsRamUpgradeable = true, IsActive = true
            });
            await db.SaveChangesAsync();

            var svc = new LaptopAdvisorService(db);
            var res = await svc.RecommendAsync(new LaptopAdvisorRequest
            {
                MajorId = 1, MinBudget = 15_000_000m, MaxBudget = 25_000_000m, Priority = AdvisorPriority.Balanced, LogConsultation = false
            });

            var item = Assert.Single(res.Recommendations);
            Assert.Empty(item.Cons);
            Assert.Contains(item.Pros, p => p.Contains("1 TB"));
            Assert.DoesNotContain(item.Pros, p => p.Contains("1024GB"));
        }
    }
}
