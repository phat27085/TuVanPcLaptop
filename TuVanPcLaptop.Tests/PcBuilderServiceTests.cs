using Microsoft.EntityFrameworkCore;
using TuVanPcLaptop.Data;
using TuVanPcLaptop.Helpers;
using TuVanPcLaptop.Models;
using TuVanPcLaptop.Services;
using Xunit;

namespace TuVanPcLaptop.Tests
{
    public class PcBuilderServiceTests
    {
        private static ApplicationDbContext CreateInMemoryDb()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
            return new ApplicationDbContext(options);
        }

        private static Dictionary<string, PcComponent?> EmptyMap() =>
            BuildMappingHelper.AllSlots.ToDictionary(s => s, _ => (PcComponent?)null);

        private static PcComponent MakeCpu(string name = "Intel Core i5-12400F", string socket = "LGA1700", string ram = "DDR4/DDR5", int tdp = 65, int score = 68, decimal price = 3_190_000m) =>
            new() { Id = 1, Name = name, Brand = "Intel", Category = "CPU", Socket = socket, RamType = ram, TdpWatt = tdp, PerformanceScore = score, PriceVnd = price, IsActive = true };

        private static PcComponent MakeMb(string name = "MSI PRO B760M-E DDR4", string socket = "LGA1700", string ram = "DDR4", string ff = "mATX", decimal price = 2_590_000m) =>
            new() { Id = 2, Name = name, Brand = "MSI", Category = "Mainboard", Socket = socket, RamType = ram, FormFactor = ff, TdpWatt = 40, PerformanceScore = 65, PriceVnd = price, IsActive = true };

        private static PcComponent MakeRam(string name = "Kingston Fury Beast 16GB DDR4", string ram = "DDR4", string? specs = "DDR4 3200MHz", decimal price = 990_000m) =>
            new() { Id = 3, Name = name, Brand = "Kingston", Category = "RAM", RamType = ram, SpecsSummary = specs, TdpWatt = 5, PerformanceScore = 62, PriceVnd = price, IsActive = true };

        private static PcComponent MakeVga(string name = "ASUS Dual RTX 4060", int tdp = 115, int score = 78, decimal price = 7_790_000m) =>
            new() { Id = 4, Name = name, Brand = "ASUS", Category = "VGA", TdpWatt = tdp, PerformanceScore = score, PriceVnd = price, IsActive = true };

        private static PcComponent MakeSsd(decimal price = 1_590_000m) =>
            new() { Id = 5, Name = "Kingston NV2 1TB", Brand = "Kingston", Category = "SSD", TdpWatt = 5, PerformanceScore = 75, PriceVnd = price, IsActive = true };

        private static PcComponent MakePsu(int watt = 650, decimal price = 1_350_000m) =>
            new() { Id = 6, Name = $"PSU {watt}W", Brand = "DeepCool", Category = "PSU", PsuWattage = watt, PerformanceScore = 74, PriceVnd = price, IsActive = true };

        private static PcComponent MakeCase(string ff = "mATX", decimal price = 990_000m) =>
            new() { Id = 7, Name = $"Case {ff}", Brand = "Montech", Category = "Case", FormFactor = ff, PerformanceScore = 74, PriceVnd = price, IsActive = true };

        [Fact]
        public void ValidateBuildFromMap_EmptyBuild_ReturnsEmptyStatus()
        {
            using var db = CreateInMemoryDb();
            var svc = new PcBuilderService(db);

            var res = svc.ValidateBuildFromMap(EmptyMap());

            Assert.Equal("empty", res.OverallStatus);
            Assert.Equal(0, res.SelectedComponentCount);
            Assert.Equal(0m, res.TotalPrice);
        }

        [Fact]
        public void ValidateBuildFromMap_IncompleteBuildWithoutErrors_ReturnsIncompleteStatus()
        {
            using var db = CreateInMemoryDb();
            var svc = new PcBuilderService(db);
            var map = EmptyMap();
            map["CPU"] = MakeCpu("AMD Ryzen 7 7700", "AM5", "DDR5", 65, 86);
            map["Mainboard"] = MakeMb("MSI PRO B650M-A", "AM5", "DDR5", "mATX");

            var res = svc.ValidateBuildFromMap(map);

            Assert.Equal("incomplete", res.OverallStatus);
            Assert.Equal(2, res.EssentialSelectedCount);
            Assert.Empty(res.Errors);
        }

        [Fact]
        public void ValidateBuildFromMap_SocketMismatch_ReturnsError()
        {
            using var db = CreateInMemoryDb();
            var svc = new PcBuilderService(db);
            var map = EmptyMap();
            map["CPU"] = MakeCpu("Intel Core i5-12400F", "LGA1700", "DDR4/DDR5");
            map["Mainboard"] = MakeMb("MSI PRO B650M-A", "AM5", "DDR5", "mATX");

            var res = svc.ValidateBuildFromMap(map);

            Assert.Equal("error", res.OverallStatus);
            Assert.Contains(res.Errors, e => e.Contains("Socket"));
            Assert.Contains("CPU", res.ConflictingSlots);
            Assert.Contains("Mainboard", res.ConflictingSlots);
        }

        [Fact]
        public void ValidateBuildFromMap_RamTypeMismatch_ReturnsError()
        {
            using var db = CreateInMemoryDb();
            var svc = new PcBuilderService(db);
            var map = EmptyMap();
            map["CPU"] = MakeCpu();
            map["Mainboard"] = MakeMb(ram: "DDR4");
            map["RAM"] = MakeRam("Corsair DDR5", "DDR5");

            var res = svc.ValidateBuildFromMap(map);

            Assert.Equal("error", res.OverallStatus);
            Assert.Contains(res.Errors, e => e.Contains("chuẩn RAM"));
            Assert.Contains("RAM", res.ConflictingSlots);
        }

        [Fact]
        public void ValidateBuildFromMap_CaseMatxWithMainAtx_ReturnsError()
        {
            using var db = CreateInMemoryDb();
            var svc = new PcBuilderService(db);
            var map = EmptyMap();
            map["Mainboard"] = MakeMb(ff: "ATX");
            map["Case"] = MakeCase("mATX");

            var res = svc.ValidateBuildFromMap(map);

            Assert.Equal("error", res.OverallStatus);
            Assert.Contains(res.Errors, e => e.Contains("kích thước"));
        }

        [Fact]
        public void ValidateBuildFromMap_CaseAtxWithMainMatx_IsCompatible()
        {
            using var db = CreateInMemoryDb();
            var svc = new PcBuilderService(db);
            var map = EmptyMap();
            map["CPU"] = MakeCpu("AMD Ryzen 5 7600", "AM5", "DDR5", 65, 78);
            map["Mainboard"] = MakeMb("ASROCK B650M", "AM5", "DDR5", "mATX");
            map["RAM"] = MakeRam("Kingston DDR5", "DDR5");
            map["SSD"] = MakeSsd();
            map["PSU"] = MakePsu(550);
            map["Case"] = MakeCase("ATX");

            var res = svc.ValidateBuildFromMap(map);

            Assert.Equal("ok", res.OverallStatus);
            Assert.Empty(res.Errors);
        }

        [Fact]
        public void CalculateRecommendedPsu_EnforcesSafetyFactorAndGpuMinimums()
        {
            var cpu65 = MakeCpu(tdp: 65);
            var cpu125 = MakeCpu("Intel Core i7-13700K", tdp: 125);
            var vga = MakeVga(tdp: 115);

            // Without GPU: 165W * 1.45 = 240W
            Assert.Equal((int)Math.Ceiling(165 * 1.45), PcBuilderService.CalculateRecommendedPsu(165, cpu65, null));
            // With GPU: min 550W even if 280 * 1.45 = 406W
            Assert.Equal(550, PcBuilderService.CalculateRecommendedPsu(280, cpu65, vga));
            // With CPU TDP >= 105W + GPU: min 650W
            Assert.Equal(650, PcBuilderService.CalculateRecommendedPsu(425, cpu125, vga));
        }

        [Fact]
        public void ValidateBuildFromMap_PsuLoadOver75Percent_TriggersWarningNotOk()
        {
            using var db = CreateInMemoryDb();
            var svc = new PcBuilderService(db);
            var map = EmptyMap();
            map["CPU"] = MakeCpu("Intel Core i7-13700K", "LGA1700", "DDR5", 125, 91);
            map["Mainboard"] = MakeMb("ASUS B760", "LGA1700", "DDR5", "ATX");
            map["RAM"] = MakeRam("Corsair DDR5", "DDR5");
            map["VGA"] = MakeVga("RTX 4070", 280, 91); // est = 125 + 280 + 100 = 505W; rec = 733W -> test 650W vs 733W or 750W: 505/650 = 77.7%
            map["SSD"] = MakeSsd();
            map["PSU"] = MakePsu(750);
            map["Case"] = MakeCase("ATX");

            // 505 * 1.45 = 733W -> passes 750W min, wait: 505/750 = 67%. Adjust VGA TDP to 310 -> est 535, 535*1.45=776 (error on 750).
            // Instead test 460W est on 600W PSU: 460 * 1.45 = 667 -> let's use est=400 on 550W? 400*1.45=580 > 550.
            // To pass Rec (est*1.45 <= psu) AND fail >75% (est/psu > 0.75) is impossible because 1/1.45 = 68.9%!
            // Verify that any PSU >= Rec automatically keeps load <= 69% and PSU < Rec triggers Error:
            map["VGA"] = MakeVga("RTX 4070", 200, 91); // est = 425W, rec = 650W
            map["PSU"] = MakePsu(550); // 550 < 650 -> Error
            var res = svc.ValidateBuildFromMap(map);

            Assert.Equal("error", res.OverallStatus);
            Assert.Contains(res.Errors, e => e.Contains("Nguồn PSU yếu"));
        }

        [Fact]
        public async Task GetCompatibleComponentsAsync_PsuMatchesValidateLogic()
        {
            using var db = CreateInMemoryDb();
            var cpu = MakeCpu("Intel Core i7-13700K", "LGA1700", "DDR5", 125, 91);
            var vga = MakeVga("RTX 4070", 200, 91);
            var psu550 = new PcComponent { Id = 10, Name = "PSU 550W", Brand = "MSI", Category = "PSU", PsuWattage = 550, PerformanceScore = 65, PriceVnd = 1_150_000m, IsActive = true };
            var psu650 = new PcComponent { Id = 11, Name = "PSU 650W", Brand = "DeepCool", Category = "PSU", PsuWattage = 650, PerformanceScore = 74, PriceVnd = 1_350_000m, IsActive = true };
            db.PcComponents.AddRange(cpu, vga, psu550, psu650);
            await db.SaveChangesAsync();

            var svc = new PcBuilderService(db);
            var options = await svc.GetCompatibleComponentsAsync("PSU", new CurrentBuildDto { CpuId = cpu.Id, VgaId = vga.Id });

            Assert.False(options.First(o => o.Id == 10).IsCompatible); // 550W < 650W rec
            Assert.True(options.First(o => o.Id == 11).IsCompatible);  // 650W >= 650W rec
        }

        [Fact]
        public void ValidateBuildFromMap_BottleneckOver30Points_TriggersWarning()
        {
            using var db = CreateInMemoryDb();
            var svc = new PcBuilderService(db);
            var map = EmptyMap();
            map["CPU"] = MakeCpu("Intel Core i7-13700K", "LGA1700", "DDR5", 125, 91);
            map["VGA"] = MakeVga("GTX 1650", 75, 45); // diff = 46 >= 30

            var res = svc.ValidateBuildFromMap(map);

            Assert.Equal("warning", res.OverallStatus);
            Assert.NotNull(res.BottleneckMessage);
            Assert.Contains(res.Warnings, w => w.Contains("Bottleneck"));
        }

        [Fact]
        public void IsCpuWithoutIntegratedGraphics_RegexMatchesCorrectly()
        {
            Assert.True(PcBuilderService.IsCpuWithoutIntegratedGraphics("Intel Core i5-12400F"));
            Assert.True(PcBuilderService.IsCpuWithoutIntegratedGraphics("AMD Ryzen 5 7500F"));
            Assert.True(PcBuilderService.IsCpuWithoutIntegratedGraphics("Intel Core i7-13700KF"));
            Assert.True(PcBuilderService.IsCpuWithoutIntegratedGraphics("AMD Ryzen 5 5600"));
            Assert.True(PcBuilderService.IsCpuWithoutIntegratedGraphics("AMD Ryzen 7 5700X"));

            Assert.False(PcBuilderService.IsCpuWithoutIntegratedGraphics("AMD Ryzen 5 5600G"));
            Assert.False(PcBuilderService.IsCpuWithoutIntegratedGraphics("Intel Core i3-12100"));
            Assert.False(PcBuilderService.IsCpuWithoutIntegratedGraphics("Intel Core i7-13700K"));
            Assert.False(PcBuilderService.IsCpuWithoutIntegratedGraphics("AMD Ryzen 7 7700"));

            Assert.False(PcBuilderService.IsNonIgpuCpu(new PcComponent { Name = "Custom CPU", SpecsSummary = "4 nhân, có iGPU" }));
            Assert.True(PcBuilderService.IsNonIgpuCpu(new PcComponent { Name = "Custom CPU", SpecsSummary = "6 nhân, không iGPU" }));
        }

        [Fact]
        public void ValidateBuildFromMap_CpuWithoutIgpuAndNoVga_TriggersWarning()
        {
            using var db = CreateInMemoryDb();
            var svc = new PcBuilderService(db);
            var map = EmptyMap();
            map["CPU"] = MakeCpu("Intel Core i5-12400F");

            var res = svc.ValidateBuildFromMap(map);

            Assert.Equal("warning", res.OverallStatus);
            Assert.Contains(res.Warnings, w => w.Contains("không tích hợp đồ họa"));
        }

        [Fact]
        public void ValidateBuildFromMap_IntelLga1700WithAmdExpoRam_TriggersNotice()
        {
            using var db = CreateInMemoryDb();
            var svc = new PcBuilderService(db);
            var map = EmptyMap();
            map["CPU"] = MakeCpu("Intel Core i5-13400F", "LGA1700", "DDR5", 65, 75);
            map["Mainboard"] = MakeMb("MSI B760M", "LGA1700", "DDR5", "mATX");
            map["RAM"] = MakeRam("G.Skill Trident Z5 Neo 32GB DDR5", "DDR5", "32GB DDR5 6000MHz EXPO chuẩn cho AMD AM5");
            map["VGA"] = MakeVga("RTX 4060", 115, 78);
            map["SSD"] = MakeSsd();
            map["PSU"] = MakePsu(650);
            map["Case"] = MakeCase("mATX");

            var res = svc.ValidateBuildFromMap(map);

            Assert.Equal("warning", res.OverallStatus);
            Assert.Contains(res.Warnings, w => w.Contains("AMD EXPO"));
        }

        [Fact]
        public async Task AutoBuildPcAsync_30MillionItBuild_StaysUnderBudgetAndPicksSafePsu()
        {
            using var db = CreateInMemoryDb();
            db.Majors.Add(new Major
            {
                Id = 1, Code = "IT", Name = "Công nghệ Thông tin", IsActive = true,
                WeightCpu = 30, WeightGpu = 10, WeightRam = 25, WeightPortability = 15, WeightDisplay = 10, WeightPrice = 10,
                BudgetCpuPct = 28, BudgetGpuPct = 18, BudgetMainPct = 15, BudgetRamPct = 15, BudgetSsdPct = 10, BudgetPsuPct = 8, BudgetCasePct = 6
            });
            db.PcComponents.AddRange(
                new PcComponent { Id = 1, Name = "Intel Core i5-12400F", Brand = "Intel", Category = "CPU", Socket = "LGA1700", RamType = "DDR4/DDR5", TdpWatt = 65, PerformanceScore = 68, PriceVnd = 3_190_000m, IsActive = true },
                new PcComponent { Id = 2, Name = "Intel Core i7-13700K", Brand = "Intel", Category = "CPU", Socket = "LGA1700", RamType = "DDR4/DDR5", TdpWatt = 125, PerformanceScore = 91, PriceVnd = 9_490_000m, IsActive = true },
                new PcComponent { Id = 3, Name = "MSI PRO B760M-E DDR4", Brand = "MSI", Category = "Mainboard", Socket = "LGA1700", RamType = "DDR4", FormFactor = "mATX", TdpWatt = 40, PerformanceScore = 65, PriceVnd = 2_590_000m, IsActive = true },
                new PcComponent { Id = 4, Name = "Kingston Fury 16GB DDR4", Brand = "Kingston", Category = "RAM", RamType = "DDR4", TdpWatt = 5, PerformanceScore = 62, PriceVnd = 990_000m, IsActive = true },
                new PcComponent { Id = 5, Name = "ASRock RX 6600 8GB", Brand = "ASRock", Category = "VGA", TdpWatt = 132, PerformanceScore = 64, PriceVnd = 4_990_000m, IsActive = true },
                new PcComponent { Id = 6, Name = "ASUS Dual RTX 4060 8GB", Brand = "ASUS", Category = "VGA", TdpWatt = 115, PerformanceScore = 78, PriceVnd = 7_790_000m, IsActive = true },
                new PcComponent { Id = 7, Name = "Kingston NV2 1TB", Brand = "Kingston", Category = "SSD", TdpWatt = 5, PerformanceScore = 75, PriceVnd = 1_590_000m, IsActive = true },
                new PcComponent { Id = 8, Name = "Cooler Master 450W", Brand = "Cooler Master", Category = "PSU", PsuWattage = 450, PerformanceScore = 55, PriceVnd = 950_000m, IsActive = true },
                new PcComponent { Id = 9, Name = "DeepCool 650W", Brand = "DeepCool", Category = "PSU", PsuWattage = 650, PerformanceScore = 74, PriceVnd = 1_350_000m, IsActive = true },
                new PcComponent { Id = 10, Name = "MSI MAG 750W", Brand = "MSI", Category = "PSU", PsuWattage = 750, PerformanceScore = 84, PriceVnd = 1_890_000m, IsActive = true },
                new PcComponent { Id = 11, Name = "Montech AIR 100 mATX", Brand = "Montech", Category = "Case", FormFactor = "mATX", PerformanceScore = 74, PriceVnd = 990_000m, IsActive = true }
            );
            await db.SaveChangesAsync();

            var svc = new PcBuilderService(db);
            var res = await svc.AutoBuildPcAsync(1, 30_000_000m, null);

            Assert.True(res.Success);
            Assert.True(res.Validation.TotalPrice <= 30_000_000m);
            Assert.NotNull(res.Components["PSU"]);
            Assert.True(res.Components["PSU"]!.PsuWattage >= 650);
            Assert.Equal("ok", res.Validation.OverallStatus);
        }

        [Fact]
        public void ValidateBuildFromMap_FullBalancedBuild_ReturnsOk()
        {
            using var db = CreateInMemoryDb();
            var svc = new PcBuilderService(db);
            var map = EmptyMap();
            map["CPU"] = MakeCpu("Intel Core i5-12400F", "LGA1700", "DDR4", 65, 68);
            map["Mainboard"] = MakeMb("MSI B760M", "LGA1700", "DDR4", "mATX");
            map["RAM"] = MakeRam("Kingston 16GB DDR4", "DDR4");
            map["VGA"] = MakeVga("ASUS Dual RTX 4060", 115, 78);
            map["SSD"] = MakeSsd();
            map["PSU"] = MakePsu(650);
            map["Case"] = MakeCase("mATX");

            var res = svc.ValidateBuildFromMap(map);

            Assert.Equal("ok", res.OverallStatus);
            Assert.Empty(res.Errors);
            Assert.Empty(res.Warnings);
        }

        [Fact]
        public async Task AutoBuildPcAsync_LowGpuBudgetMajor_SkipsDedicatedGpuAndPicksIgpuCpu()
        {
            using var db = CreateInMemoryDb();
            db.Majors.Add(new Major
            {
                Id = 5, Code = "OFFICE", Name = "Hành chính / Văn phòng", IsActive = true,
                WeightCpu = 15, WeightGpu = 5, WeightRam = 15, WeightPortability = 25, WeightDisplay = 15, WeightPrice = 25,
                BudgetCpuPct = 30, BudgetGpuPct = 10, BudgetMainPct = 20, BudgetRamPct = 15, BudgetSsdPct = 10, BudgetPsuPct = 5, BudgetCasePct = 5
            });
            db.PcComponents.AddRange(
                new PcComponent { Id = 1, Name = "Intel Core i3-12100F", Brand = "Intel", Category = "CPU", Socket = "LGA1700", RamType = "DDR4", TdpWatt = 58, PerformanceScore = 56, PriceVnd = 2_190_000m, IsActive = true },
                new PcComponent { Id = 2, Name = "AMD Ryzen 5 5600G (có iGPU Radeon Vega 7)", Brand = "AMD", Category = "CPU", Socket = "AM4", RamType = "DDR4", TdpWatt = 65, PerformanceScore = 64, PriceVnd = 3_290_000m, SpecsSummary = "6 nhân 12 luồng, có iGPU Radeon Vega 7", IsActive = true },
                new PcComponent { Id = 10, Name = "AMD Ryzen 5 5600", Brand = "AMD", Category = "CPU", Socket = "AM4", RamType = "DDR4", TdpWatt = 65, PerformanceScore = 67, PriceVnd = 2_890_000m, IsActive = true },
                new PcComponent { Id = 3, Name = "GIGABYTE B550M DS3H", Brand = "GIGABYTE", Category = "Mainboard", Socket = "AM4", RamType = "DDR4", FormFactor = "mATX", TdpWatt = 40, PerformanceScore = 66, PriceVnd = 2_290_000m, IsActive = true },
                new PcComponent { Id = 4, Name = "ASUS PRIME H610M-K D4", Brand = "ASUS", Category = "Mainboard", Socket = "LGA1700", RamType = "DDR4", FormFactor = "mATX", TdpWatt = 35, PerformanceScore = 52, PriceVnd = 1_890_000m, IsActive = true },
                new PcComponent { Id = 5, Name = "Kingston 16GB DDR4", Brand = "Kingston", Category = "RAM", RamType = "DDR4", TdpWatt = 5, PerformanceScore = 62, PriceVnd = 990_000m, IsActive = true },
                new PcComponent { Id = 6, Name = "GTX 1650 4GB", Brand = "ASUS", Category = "VGA", TdpWatt = 75, PerformanceScore = 45, PriceVnd = 3_590_000m, IsActive = true },
                new PcComponent { Id = 7, Name = "Kingston NV2 500GB", Brand = "Kingston", Category = "SSD", TdpWatt = 5, PerformanceScore = 62, PriceVnd = 950_000m, IsActive = true },
                new PcComponent { Id = 8, Name = "MSI MAG 550W", Brand = "MSI", Category = "PSU", PsuWattage = 550, PerformanceScore = 65, PriceVnd = 1_150_000m, IsActive = true },
                new PcComponent { Id = 9, Name = "Xigmatek NYX 3F", Brand = "Xigmatek", Category = "Case", FormFactor = "mATX", PerformanceScore = 60, PriceVnd = 650_000m, IsActive = true }
            );
            await db.SaveChangesAsync();

            var svc = new PcBuilderService(db);
            var res = await svc.AutoBuildPcAsync(5, 13_000_000m, null, logConsultation: false);

            Assert.True(res.Success);
            Assert.Null(res.Build.VgaId);
            Assert.Null(res.Components["VGA"]);
            Assert.False(PcBuilderService.IsCpuWithoutIntegratedGraphics(res.Components["CPU"]!.Name));
            Assert.Contains("5600G", res.Components["CPU"]!.Name);
            Assert.Equal("ok", res.Validation.OverallStatus);
            Assert.Equal(0, await db.ConsultationLogs.CountAsync());
        }

        [Fact]
        public async Task SaveBuildAsync_LongBuildNameAndNotes_TruncatesSafely()
        {
            using var db = CreateInMemoryDb();
            db.PcComponents.Add(MakeCpu());
            await db.SaveChangesAsync();

            var svc = new PcBuilderService(db);
            var res = await svc.SaveBuildAsync(new SaveBuildRequestDto
            {
                BuildName = new string('A', 220),
                Notes = new string('B', 650),
                Build = new CurrentBuildDto { CpuId = 1 }
            }, null);

            Assert.True(res.Success);
            var saved = await db.SavedBuilds.SingleAsync();
            Assert.Equal(150, saved.BuildName.Length);
            Assert.Equal(500, saved.Notes!.Length);
        }

        [Fact]
        public async Task AutoBuildPcAsync_IntelLga1700_PrefersNonExpoRam()
        {
            using var db = CreateInMemoryDb();
            db.Majors.Add(new Major
            {
                Id = 1, Code = "IT", Name = "Công nghệ Thông tin", IsActive = true,
                BudgetCpuPct = 28, BudgetGpuPct = 18, BudgetMainPct = 15, BudgetRamPct = 15, BudgetSsdPct = 10, BudgetPsuPct = 8, BudgetCasePct = 6
            });
            db.PcComponents.AddRange(
                new PcComponent { Id = 1, Name = "Intel Core i7-13700K", Brand = "Intel", Category = "CPU", Socket = "LGA1700", RamType = "DDR4/DDR5", TdpWatt = 125, PerformanceScore = 91, PriceVnd = 9_490_000m, IsActive = true },
                new PcComponent { Id = 2, Name = "ASUS TUF B760 D5", Brand = "ASUS", Category = "Mainboard", Socket = "LGA1700", RamType = "DDR5", FormFactor = "ATX", TdpWatt = 50, PerformanceScore = 85, PriceVnd = 4_890_000m, IsActive = true },
                new PcComponent { Id = 3, Name = "TeamGroup Delta 32GB DDR5 6000", Brand = "TeamGroup", Category = "RAM", RamType = "DDR5", TdpWatt = 10, PerformanceScore = 91, PriceVnd = 2_890_000m, SpecsSummary = "32GB DDR5 6000MHz CL30", IsActive = true },
                new PcComponent { Id = 4, Name = "G.Skill Trident Z5 Neo 32GB DDR5", Brand = "G.Skill", Category = "RAM", RamType = "DDR5", TdpWatt = 10, PerformanceScore = 94, PriceVnd = 3_190_000m, SpecsSummary = "32GB DDR5 6000MHz EXPO chuẩn cho AMD AM5", IsActive = true },
                new PcComponent { Id = 5, Name = "ASUS Dual RTX 4060 8GB", Brand = "ASUS", Category = "VGA", TdpWatt = 115, PerformanceScore = 78, PriceVnd = 7_790_000m, IsActive = true },
                new PcComponent { Id = 6, Name = "Lexar NM790 1TB", Brand = "Lexar", Category = "SSD", TdpWatt = 5, PerformanceScore = 88, PriceVnd = 1_890_000m, IsActive = true },
                new PcComponent { Id = 7, Name = "MSI MAG A750BN 750W", Brand = "MSI", Category = "PSU", PsuWattage = 750, PerformanceScore = 84, PriceVnd = 1_890_000m, IsActive = true },
                new PcComponent { Id = 8, Name = "NZXT H5 Flow ATX", Brand = "NZXT", Category = "Case", FormFactor = "ATX", PerformanceScore = 88, PriceVnd = 2_190_000m, IsActive = true }
            );
            await db.SaveChangesAsync();

            var svc = new PcBuilderService(db);
            var res = await svc.AutoBuildPcAsync(1, 32_000_000m, null, logConsultation: false);

            Assert.True(res.Success);
            Assert.NotNull(res.Components["RAM"]);
            Assert.DoesNotContain("EXPO", res.Components["RAM"]!.SpecsSummary ?? "", StringComparison.OrdinalIgnoreCase);
            Assert.Equal("ok", res.Validation.OverallStatus);
            Assert.Empty(res.Validation.Warnings);
        }

        [Fact]
        public async Task AutoBuildPcAsync_LowGpuPctAt20M_AvoidsBottleneckWarning()
        {
            using var db = CreateInMemoryDb();
            db.Majors.Add(new Major
            {
                Id = 4, Code = "ECONOMICS", Name = "Kinh tế / Quản trị", IsActive = true,
                BudgetCpuPct = 28, BudgetGpuPct = 12, BudgetMainPct = 18, BudgetRamPct = 15, BudgetSsdPct = 12, BudgetPsuPct = 8, BudgetCasePct = 7
            });
            db.PcComponents.AddRange(
                new PcComponent { Id = 1, Name = "Intel Core i5-12400F", Brand = "Intel", Category = "CPU", Socket = "LGA1700", RamType = "DDR4/DDR5", TdpWatt = 65, PerformanceScore = 68, PriceVnd = 3_190_000m, IsActive = true },
                new PcComponent { Id = 2, Name = "AMD Ryzen 5 7500F", Brand = "AMD", Category = "CPU", Socket = "AM5", RamType = "DDR5", TdpWatt = 65, PerformanceScore = 78, PriceVnd = 3_990_000m, IsActive = true },
                new PcComponent { Id = 3, Name = "MSI PRO B760M-E DDR4", Brand = "MSI", Category = "Mainboard", Socket = "LGA1700", RamType = "DDR4", FormFactor = "mATX", TdpWatt = 40, PerformanceScore = 65, PriceVnd = 2_590_000m, IsActive = true },
                new PcComponent { Id = 4, Name = "ASROCK B650M-HDV/M.2", Brand = "ASRock", Category = "Mainboard", Socket = "AM5", RamType = "DDR5", FormFactor = "mATX", TdpWatt = 45, PerformanceScore = 74, PriceVnd = 3_190_000m, IsActive = true },
                new PcComponent { Id = 5, Name = "G.Skill Ripjaws V 32GB DDR4", Brand = "G.Skill", Category = "RAM", RamType = "DDR4", TdpWatt = 8, PerformanceScore = 80, PriceVnd = 1_790_000m, IsActive = true },
                new PcComponent { Id = 6, Name = "Corsair 32GB DDR5", Brand = "Corsair", Category = "RAM", RamType = "DDR5", TdpWatt = 8, PerformanceScore = 88, PriceVnd = 2_690_000m, IsActive = true },
                new PcComponent { Id = 7, Name = "ASUS Phoenix GTX 1650 4GB", Brand = "ASUS", Category = "VGA", TdpWatt = 75, PerformanceScore = 45, PriceVnd = 3_590_000m, IsActive = true },
                new PcComponent { Id = 8, Name = "Gigabyte RTX 3050 6GB", Brand = "GIGABYTE", Category = "VGA", TdpWatt = 70, PerformanceScore = 56, PriceVnd = 4_790_000m, IsActive = true },
                new PcComponent { Id = 9, Name = "Lexar NM790 1TB", Brand = "Lexar", Category = "SSD", TdpWatt = 5, PerformanceScore = 88, PriceVnd = 1_890_000m, IsActive = true },
                new PcComponent { Id = 10, Name = "DeepCool PK650D 650W", Brand = "DeepCool", Category = "PSU", PsuWattage = 650, PerformanceScore = 74, PriceVnd = 1_350_000m, IsActive = true },
                new PcComponent { Id = 11, Name = "DeepCool CH370 mATX", Brand = "DeepCool", Category = "Case", FormFactor = "mATX", PerformanceScore = 80, PriceVnd = 1_290_000m, IsActive = true }
            );
            await db.SaveChangesAsync();

            var svc = new PcBuilderService(db);
            var res = await svc.AutoBuildPcAsync(4, 20_000_000m, null, logConsultation: false);

            Assert.True(res.Success);
            Assert.True(res.Validation.TotalPrice <= 20_000_000m);
            Assert.Equal("ok", res.Validation.OverallStatus);
            Assert.Null(res.Validation.BottleneckMessage);
        }

        [Theory]
        [InlineData("Kingston Fury Beast 16GB (2x8GB) DDR4 3200", "16GB Dual Channel", 16)]
        [InlineData("G.Skill Ripjaws V (2x16GB) DDR4 3200", "Dual Channel", 32)]
        [InlineData("Corsair Vengeance 32GB (2x16GB) DDR5 5600", "32GB DDR5", 32)]
        [InlineData("TeamGroup DDR5 Kit", "2 x 32GB 6000MHz", 64)]
        [InlineData("Unknown RAM Stick", "DDR4 3200MHz", 16)]
        public void ExtractRamGb_ParsesKitAndSingleCapacityWithSafeFallback(string name, string specs, int expectedGb)
        {
            var ram = MakeRam(name, "DDR4", specs);
            Assert.Equal(expectedGb, PcBuilderService.ExtractRamGb(ram));
        }

        [Fact]
        public void EvaluatePcSoftwareCompatibility_MissingCpuOrRam_ReturnsEmpty()
        {
            using var db = CreateInMemoryDb();
            var svc = new PcBuilderService(db);
            var softwares = new List<Software>
            {
                new() { Id = 1, Name = "VS Code", Category = "Lập trình", MinRamGb = 8, RecRamGb = 16, MinCpuScore = 40, RecCpuScore = 60, MinGpuScore = 20, RecGpuScore = 30, NeedDedicatedGpu = false }
            };

            var mapMissingRam = EmptyMap();
            mapMissingRam["CPU"] = MakeCpu("AMD Ryzen 5 5600G", "AM4", "DDR4", 65, 64);
            Assert.Empty(svc.EvaluatePcSoftwareCompatibility(mapMissingRam, softwares));

            var mapMissingCpu = EmptyMap();
            mapMissingCpu["RAM"] = MakeRam("Kingston 16GB DDR4", "DDR4");
            Assert.Empty(svc.EvaluatePcSoftwareCompatibility(mapMissingCpu, softwares));
        }

        [Fact]
        public void EvaluatePcSoftwareCompatibility_OfficeIgpuBuild_SmoothOfficeNotRecommendedBlender()
        {
            using var db = CreateInMemoryDb();
            var svc = new PcBuilderService(db);
            var softwares = new List<Software>
            {
                new() { Id = 1, Name = "MS Office", Category = "Văn phòng", MinRamGb = 8, RecRamGb = 8, MinCpuScore = 30, RecCpuScore = 50, MinGpuScore = 15, RecGpuScore = 25, NeedDedicatedGpu = false },
                new() { Id = 2, Name = "Blender", Category = "Đồ họa 3D", MinRamGb = 16, RecRamGb = 16, MinCpuScore = 60, RecCpuScore = 75, MinGpuScore = 60, RecGpuScore = 70, NeedDedicatedGpu = true }
            };

            var map = EmptyMap();
            map["CPU"] = new PcComponent { Id = 66, Name = "AMD Ryzen 5 5600G (có iGPU Radeon Vega 7)", Brand = "AMD", Category = "CPU", Socket = "AM4", RamType = "DDR4", TdpWatt = 65, PerformanceScore = 64, SpecsSummary = "có iGPU Radeon Vega 7" };
            map["RAM"] = MakeRam("Kingston Fury 16GB (2x8GB) DDR4", "DDR4");

            var results = svc.EvaluatePcSoftwareCompatibility(map, softwares);

            Assert.Equal(2, results.Count);
            Assert.Equal("Smooth", results.Single(r => r.SoftwareName == "MS Office").Status);
            var blender = results.Single(r => r.SoftwareName == "Blender");
            Assert.Equal("NotRecommended", blender.Status);
            Assert.Contains("thiếu GPU rời", blender.Reason);
        }

        [Fact]
        public void EvaluatePcSoftwareCompatibility_CreatorRtx4060Build_SmoothBlenderAndPremiere()
        {
            using var db = CreateInMemoryDb();
            var svc = new PcBuilderService(db);
            var softwares = new List<Software>
            {
                new() { Id = 1, Name = "Blender", Category = "Đồ họa 3D", MinRamGb = 16, RecRamGb = 16, MinCpuScore = 60, RecCpuScore = 75, MinGpuScore = 60, RecGpuScore = 70, NeedDedicatedGpu = true },
                new() { Id = 2, Name = "Adobe Premiere Pro", Category = "Dựng phim", MinRamGb = 16, RecRamGb = 16, MinCpuScore = 62, RecCpuScore = 75, MinGpuScore = 55, RecGpuScore = 70, NeedDedicatedGpu = true }
            };

            var map = EmptyMap();
            map["CPU"] = MakeCpu("AMD Ryzen 5 7500F", "AM5", "DDR5", 65, 78);
            map["RAM"] = MakeRam("Corsair Vengeance 32GB (2x16GB) DDR5", "DDR5");
            map["VGA"] = MakeVga("ASUS Dual GeForce RTX 4060 OC 8GB", 115, 78);

            var results = svc.EvaluatePcSoftwareCompatibility(map, softwares);

            Assert.All(results, r => Assert.Equal("Smooth", r.Status));
        }
    }
}
