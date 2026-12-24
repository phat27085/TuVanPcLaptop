using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using TuVanPcLaptop.Data;
using TuVanPcLaptop.Helpers;
using TuVanPcLaptop.Models;
using TuVanPcLaptop.Models.ViewModels;

namespace TuVanPcLaptop.Services
{
    public class LaptopAdvisorService : ILaptopAdvisorService
    {
        private readonly ApplicationDbContext _context;

        public LaptopAdvisorService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<LaptopAdvisorResponse> RecommendAsync(LaptopAdvisorRequest request)
        {
            var minBudget = Math.Min(request.MinBudget, request.MaxBudget);
            var maxBudget = Math.Max(request.MinBudget, request.MaxBudget);
            if (maxBudget <= 0) maxBudget = 25_000_000m;
            if (minBudget < 0) minBudget = 0;

            var major = await _context.Majors
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.Id == request.MajorId && m.IsActive)
                ?? await _context.Majors.AsNoTracking().FirstAsync(m => m.IsActive);

            var weights = CalculateNormalizedWeights(major, request.Priority);

            var selectedSoftwares = request.SoftwareIds.Count > 0
                ? await _context.Softwares.AsNoTracking().Where(s => request.SoftwareIds.Contains(s.Id)).ToListAsync()
                : new List<Software>();

            var favoriteIds = !string.IsNullOrEmpty(request.UserId)
                ? await _context.FavoriteLaptops.AsNoTracking()
                    .Where(f => f.UserId == request.UserId)
                    .Select(f => f.LaptopId)
                    .ToHashSetAsync()
                : new HashSet<int>();

            var allLaptops = await _context.Laptops.AsNoTracking().Where(l => l.IsActive).ToListAsync();
            var softMin = minBudget * 0.90m;
            var softMax = maxBudget * 1.10m;

            var midBudget = (minBudget + maxBudget) / 2m;
            var candidates = allLaptops.Where(l => l.PriceVnd >= softMin && l.PriceVnd <= softMax).ToList();
            if (candidates.Count < 3 && allLaptops.Count > 0)
            {
                candidates = allLaptops.OrderBy(l => Math.Abs(l.PriceVnd - midBudget)).Take(Math.Min(8, allLaptops.Count)).ToList();
            }

            var scoredItems = new List<LaptopRecommendationItem>();
            foreach (var laptop in candidates)
            {
                var priceScore = CalculatePriceScore(laptop.PriceVnd, minBudget, maxBudget, out var isOverBudget, out var overPct);
                var ramScore = CalculateRamScore(laptop.RamGb);

                double baseScore =
                    (laptop.CpuScore * weights.Cpu +
                     laptop.GpuScore * weights.Gpu +
                     ramScore * weights.Ram +
                     laptop.PortabilityScore * weights.Portability +
                     laptop.DisplayScore * weights.Display +
                     priceScore * weights.Price) / 100.0;

                var swResults = EvaluateSoftwareCompatibility(laptop, selectedSoftwares);

                double swAdjustment = 0;
                int smoothBonusCount = 0;
                foreach (var sw in swResults)
                {
                    if (sw.Status == SoftwareCompatibilityStatus.NotRecommended)
                    {
                        swAdjustment -= 15;
                        if (sw.Software.NeedDedicatedGpu && !laptop.HasDedicatedGpu) swAdjustment -= 8;
                    }
                    else if (sw.Status == SoftwareCompatibilityStatus.Basic)
                    {
                        swAdjustment -= 3;
                    }
                    else
                    {
                        smoothBonusCount++;
                    }
                }
                swAdjustment += Math.Min(6, smoothBonusCount * 2);

                // Điều chỉnh thực tế theo chuẩn màu ngành, Tiêu chí ưu tiên và dung lượng SSD
                double priorityAdjustment = 0;
                if (major.WeightDisplay >= 20)
                {
                    if (laptop.ColorGamutPercent < 90) priorityAdjustment -= 6;
                    else if (laptop.ColorGamutPercent >= 98 && laptop.DisplayScore >= 84) priorityAdjustment += 3;
                }

                if (request.Priority == AdvisorPriority.Performance)
                {
                    if (laptop.HasDedicatedGpu && major.WeightGpu >= 10) priorityAdjustment += 3;
                    if (laptop.CpuScore >= 80) priorityAdjustment += 2;
                    if (laptop.SsdGb >= 512) priorityAdjustment += 2;
                    if (laptop.IsRamUpgradeable) priorityAdjustment += 1;
                }
                else if (request.Priority == AdvisorPriority.Portability)
                {
                    if (laptop.WeightKg <= 1.35m && laptop.BatteryHours >= 10.0m) priorityAdjustment += 3;
                    else if (laptop.WeightKg >= 2.10m) priorityAdjustment -= 4;
                }
                else if (request.Priority == AdvisorPriority.Display)
                {
                    if (IsHighEndDisplay(laptop)) priorityAdjustment += 4;
                    if (laptop.DisplayScore >= 94) priorityAdjustment += 3;
                }
                else if (request.Priority == AdvisorPriority.Budget)
                {
                    if (laptop.PriceVnd <= midBudget) priorityAdjustment += 3;
                }

                if (laptop.SsdGb <= 256 && (request.Priority == AdvisorPriority.Performance || selectedSoftwares.Count >= 2))
                {
                    priorityAdjustment -= 5;
                }

                double budgetPenalty = isOverBudget ? Math.Min(12.0, overPct * 1.2) : 0.0;
                var finalScore = Math.Clamp((int)Math.Round(baseScore + swAdjustment + priorityAdjustment - budgetPenalty), 0, 100);
                var (pros, cons) = GenerateProsAndCons(laptop, swResults, isOverBudget, overPct, maxBudget);

                scoredItems.Add(new LaptopRecommendationItem
                {
                    Laptop = laptop,
                    MatchPercent = finalScore,
                    BaseScore = Math.Round(baseScore, 1),
                    PriceScore = Math.Round(priceScore, 1),
                    RamScore = ramScore,
                    SoftwareAdjustment = swAdjustment,
                    IsOverBudget = isOverBudget,
                    OverBudgetPercent = Math.Round(overPct, 1),
                    Pros = pros,
                    Cons = cons,
                    SoftwareResults = swResults,
                    IsFavorite = favoriteIds.Contains(laptop.Id)
                });
            }

            var top5 = scoredItems
                .OrderByDescending(x => x.MatchPercent)
                .ThenBy(x => x.IsOverBudget)
                .ThenBy(x => x.Laptop.PriceVnd)
                .Take(5)
                .ToList();

            string? tradeOffNote = null;
            if (request.Priority == AdvisorPriority.Portability && top5.Count > 0)
            {
                bool needsGpuSoftware = selectedSoftwares.Any(s => s.NeedDedicatedGpu);
                bool isGpuMajor = major.WeightGpu >= 25
                    || major.Name.Contains("Đồ họa", StringComparison.OrdinalIgnoreCase)
                    || major.Name.Contains("Kiến trúc", StringComparison.OrdinalIgnoreCase);
                var top1 = top5[0].Laptop;
                if ((needsGpuSoftware || isGpuMajor) && (top1.WeightKg >= 1.8m || top1.BatteryHours <= 5.5m))
                {
                    tradeOffNote = "Lưu ý thực tế: Các phần mềm chuyên ngành bạn chọn yêu cầu GPU rời nên trong ngân sách này chưa có máy vừa siêu nhẹ (<1.5kg) vừa pin trên 10 tiếng. Hệ thống đã ưu tiên những mẫu máy có GPU rời cân bằng nhất cho bạn.";
                }
            }

            var snapshots = top5.Select(x => new ConsultationResultSnapshot
            {
                LaptopId = x.Laptop.Id,
                Brand = x.Laptop.Brand,
                Model = x.Laptop.Model,
                PriceVnd = x.Laptop.PriceVnd,
                MatchPercent = x.MatchPercent,
                ImageUrl = x.Laptop.ImageUrl
            }).ToList();

            if (request.LogConsultation)
            {
                _context.ConsultationLogs.Add(new ConsultationLog
                {
                    UserId = request.UserId,
                    MajorId = major.Id,
                    BudgetVnd = maxBudget,
                    Type = "LaptopAdvisor",
                    SelectedSoftwareIds = selectedSoftwares.Count > 0 ? string.Join(",", selectedSoftwares.Select(s => s.Id)) : null,
                    Priority = request.Priority.ToString(),
                    RecommendedResultsJson = JsonSerializer.Serialize(snapshots),
                    CreatedAt = DateTime.UtcNow
                });
                await _context.SaveChangesAsync();
            }

            return new LaptopAdvisorResponse
            {
                Major = major,
                NormalizedWeights = weights,
                Recommendations = top5,
                TotalEvaluated = candidates.Count,
                TradeOffNote = tradeOffNote
            };
        }

        public List<SoftwareCompatibilityItem> EvaluateSoftwareCompatibility(Laptop laptop, List<Software> softwares)
        {
            var results = new List<SoftwareCompatibilityItem>();
            foreach (var sw in softwares)
            {
                bool missingDedicatedGpu = sw.NeedDedicatedGpu && !laptop.HasDedicatedGpu;
                bool belowMinRam = laptop.RamGb < sw.MinRamGb;
                bool belowMinCpu = laptop.CpuScore < sw.MinCpuScore;
                bool belowMinGpu = laptop.GpuScore < sw.MinGpuScore;

                if (missingDedicatedGpu || belowMinRam || belowMinCpu || belowMinGpu)
                {
                    var reasons = new List<string>();
                    if (missingDedicatedGpu) reasons.Add("thiếu GPU rời");
                    if (belowMinRam) reasons.Add($"RAM {laptop.RamGb}GB < tối thiểu {sw.MinRamGb}GB");
                    if (belowMinCpu) reasons.Add($"CPU ({laptop.CpuScore}đ) < tối thiểu {sw.MinCpuScore}đ");
                    if (belowMinGpu) reasons.Add($"GPU ({laptop.GpuScore}đ) < tối thiểu {sw.MinGpuScore}đ");

                    results.Add(new SoftwareCompatibilityItem
                    {
                        Software = sw,
                        Status = SoftwareCompatibilityStatus.NotRecommended,
                        StatusLabel = "Không khuyến nghị",
                        BadgeClass = "bg-danger",
                        Reason = "Chưa đạt cấu hình tối thiểu: " + string.Join(", ", reasons) + "."
                    });
                    continue;
                }

                bool meetsRecRam = laptop.RamGb >= sw.RecRamGb;
                bool meetsRecCpu = laptop.CpuScore >= sw.RecCpuScore;
                bool meetsRecGpu = laptop.GpuScore >= sw.RecGpuScore;

                if (meetsRecRam && meetsRecCpu && meetsRecGpu)
                {
                    results.Add(new SoftwareCompatibilityItem
                    {
                        Software = sw,
                        Status = SoftwareCompatibilityStatus.Smooth,
                        StatusLabel = "Chạy mượt",
                        BadgeClass = "bg-success",
                        Reason = $"Đạt chuẩn khuyến nghị (RAM {laptop.RamGb}GB, CPU {laptop.CpuScore}đ, GPU {laptop.GpuScore}đ)."
                    });
                }
                else
                {
                    var notes = new List<string>();
                    if (!meetsRecRam) notes.Add($"khuyến nghị RAM {sw.RecRamGb}GB");
                    if (!meetsRecCpu) notes.Add($"khuyến nghị CPU {sw.RecCpuScore}đ");
                    if (!meetsRecGpu) notes.Add($"khuyến nghị GPU {sw.RecGpuScore}đ");

                    results.Add(new SoftwareCompatibilityItem
                    {
                        Software = sw,
                        Status = SoftwareCompatibilityStatus.Basic,
                        StatusLabel = "Chạy cơ bản",
                        BadgeClass = "bg-warning text-dark",
                        Reason = "Đạt mức tối thiểu, thao tác dự án vừa phải (" + string.Join(", ", notes) + ")."
                    });
                }
            }
            return results;
        }

        public int CalculateRamStorageScore(Laptop laptop)
        {
            int ramPart = CalculateRamScore(laptop.RamGb);
            int ssdPart = laptop.SsdGb >= 1024 ? 100 : (laptop.SsdGb >= 512 ? 80 : 55);
            return (int)Math.Round(ramPart * 0.7 + ssdPart * 0.3);
        }

        private static NormalizedWeightProfile CalculateNormalizedWeights(Major major, AdvisorPriority priority)
        {
            double cpu = major.WeightCpu, gpu = major.WeightGpu, ram = major.WeightRam;
            double portability = major.WeightPortability, display = major.WeightDisplay, price = major.WeightPrice;

            switch (priority)
            {
                case AdvisorPriority.Performance:
                    if (gpu <= 5)
                    {
                        cpu *= 2.4;
                        gpu *= 1.0;
                        ram *= 1.5;
                        portability *= 0.35;
                        display *= 0.45;
                        price *= 0.35;
                    }
                    else
                    {
                        cpu *= 2.0;
                        gpu *= 2.5;
                        ram *= 1.3;
                        portability *= 0.25;
                        display *= 0.4;
                        price *= 0.4;
                    }
                    break;
                case AdvisorPriority.Portability:
                    gpu *= 0.6;
                    price *= 0.7;
                    portability = (cpu + gpu + ram + display + price) * 0.92;
                    break;
                case AdvisorPriority.Display:
                    portability *= 0.7;
                    price *= 0.7;
                    display = (cpu + gpu + ram + portability + price) * 0.92;
                    break;
                case AdvisorPriority.Budget:
                    gpu *= 0.7;
                    display *= 0.7;
                    price = (cpu + gpu + ram + portability + display) * 0.92;
                    break;
            }

            double total = Math.Max(1.0, cpu + gpu + ram + portability + display + price);
            return new NormalizedWeightProfile
            {
                Cpu = Math.Round(cpu * 100.0 / total, 1),
                Gpu = Math.Round(gpu * 100.0 / total, 1),
                Ram = Math.Round(ram * 100.0 / total, 1),
                Portability = Math.Round(portability * 100.0 / total, 1),
                Display = Math.Round(display * 100.0 / total, 1),
                Price = Math.Round(price * 100.0 / total, 1)
            };
        }

        private static int CalculateRamScore(int ramGb) => ramGb switch
        {
            >= 32 => 100,
            >= 24 => 90,
            >= 16 => 80,
            >= 12 => 62,
            _ => 45
        };

        private static double CalculatePriceScore(decimal priceVnd, decimal minBudget, decimal maxBudget, out bool isOverBudget, out double overPercent)
        {
            isOverBudget = priceVnd > maxBudget;
            overPercent = isOverBudget && maxBudget > 0 ? (double)((priceVnd - maxBudget) / maxBudget * 100m) : 0.0;

            if (priceVnd <= maxBudget && priceVnd >= minBudget)
            {
                var span = Math.Max(1m, maxBudget - minBudget);
                var ratio = (double)((priceVnd - minBudget) / span);
                return 100.0 - ratio * 75.0; // Sát MinBudget ~100đ, giữa ~62.5đ, sát MaxBudget ~25đ
            }
            if (priceVnd < minBudget) return 96.0;
            return Math.Max(5.0, 25.0 - overPercent * 2.0);
        }

        private static (List<string> Pros, List<string> Cons) GenerateProsAndCons(
            Laptop laptop, List<SoftwareCompatibilityItem> swResults, bool isOverBudget, double overPct, decimal maxBudget)
        {
            var pros = new List<string>();
            var cons = new List<string>();

            var smoothSw = swResults.Where(s => s.Status == SoftwareCompatibilityStatus.Smooth).Select(s => s.Software.Name).ToList();
            var badSw = swResults.Where(s => s.Status == SoftwareCompatibilityStatus.NotRecommended).ToList();

            if (smoothSw.Count > 0)
                pros.Add($"✅ RAM {laptop.RamGb}GB & cấu hình chạy mượt {string.Join(", ", smoothSw.Take(3))}.");
            else if (laptop.RamGb >= 16)
                pros.Add($"✅ Sẵn {laptop.RamGb}GB RAM & SSD {laptop.SsdGb}GB đa nhiệm thoải mái.");

            if (laptop.HasDedicatedGpu && laptop.GpuScore >= 65)
                pros.Add($"✅ Có GPU rời {laptop.GpuName} xử lý tốt đồ họa 3D/render.");
            if (laptop.ColorGamutPercent >= 95)
                pros.Add($"✅ Màn hình {laptop.ColorGamutPercent}% sRGB/DCI-P3 chuẩn màu làm thiết kế.");
            if (laptop.WeightKg <= 1.45m && laptop.BatteryHours >= 9.0m)
                pros.Add($"✅ Siêu gọn nhẹ {laptop.WeightKg:0.##}kg, pin tới {laptop.BatteryHours:0.#} tiếng tiện mang lên giảng đường.");
            else if (laptop.WeightKg <= 1.45m)
                pros.Add($"✅ Trọng lượng nhẹ {laptop.WeightKg:0.##}kg, dễ bỏ balo di chuyển.");

            if (pros.Count == 0)
                pros.Add($"✅ Giá {laptop.PriceVnd.ToVnd()} hợp lý với CPU {laptop.CpuName}.");

            if (badSw.Count > 0)
                cons.Add($"⚠️ Chưa tối ưu cho {badSw.First().Software.Name}: {badSw.First().Reason}");
            if (isOverBudget)
                cons.Add($"⚠️ Vượt ngân sách {(laptop.PriceVnd - maxBudget).ToVnd()} (+{overPct:0.#}%) nhưng hiệu năng đáng cân nhắc.");
            if (!laptop.IsRamUpgradeable && laptop.RamGb <= 8)
                cons.Add("⚠️ RAM 8GB hàn chết không thể nâng cấp — rất dễ thiếu bộ nhớ ở năm 2–3.");
            else if (!laptop.IsRamUpgradeable && laptop.RamGb <= 16)
                cons.Add($"⚠️ RAM {laptop.RamGb}GB hàn chết trên bo mạch, không nâng cấp thêm được về sau.");
            else if (laptop.IsRamUpgradeable && laptop.RamGb <= 8)
                cons.Add("⚠️ RAM 8GB hơi hạn chế nhưng máy còn khe nâng cấp lên 16GB cho năm 2–3.");

            if (laptop.SsdGb <= 256)
                cons.Add($"⚠️ Ổ cứng SSD {laptop.SsdGb}GB khá chật, dễ đầy nhanh khi cài IDE/phần mềm năm 2–3.");

            if (laptop.WeightKg >= 2.10m)
                cons.Add($"⚠️ Trọng lượng {laptop.WeightKg:0.##}kg (kèm sạc khá nặng) khi di chuyển nhiều.");
            if (laptop.BatteryHours <= 5.5m)
                cons.Add($"⚠️ Pin khoảng {laptop.BatteryHours:0.#} tiếng, nên mang theo sạc khi học cả ngày.");
            if (laptop.ColorGamutPercent < 70)
                cons.Add($"⚠️ Độ phủ màu màn hình {laptop.ColorGamutPercent}% sRGB chỉ phù hợp học tập/kỹ thuật cơ bản.");

            if (cons.Count == 0)
                cons.Add("💡 Cấu hình cân bằng tốt, chưa ghi nhận điểm trừ đáng kể trong tầm giá.");

            return (pros.Take(4).ToList(), cons.Take(4).ToList());
        }

        internal static bool IsHighEndDisplay(Laptop laptop)
        {
            return laptop.DisplayScore >= 88 && laptop.ColorGamutPercent >= 98;
        }
    }
}
