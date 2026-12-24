using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using TuVanPcLaptop.Data;
using TuVanPcLaptop.Helpers;
using TuVanPcLaptop.Models;

namespace TuVanPcLaptop.Services
{
    /// <summary>
    /// Dịch vụ Xây dựng cấu hình PC: kiểm tra tương thích Socket/RAM/FormFactor/Wattage/Bottleneck,
    /// Auto-Build theo Ngành + Ngân sách và lưu/chia sẻ cấu hình.
    /// </summary>
    public partial class PcBuilderService : IPcBuilderService
    {
        [GeneratedRegex(@"\b\d{4,5}K?F\b", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
        private static partial Regex NoIgpuCpuRegex();

        [GeneratedRegex(@"\bRyzen\s+[3579]\s+5\d{3}(?!G)[A-Za-z0-9]*\b", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
        private static partial Regex Ryzen5000NoIgpuRegex();

        [GeneratedRegex(@"(\d+)\s*[x×]\s*(\d+)\s*GB\b", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
        private static partial Regex RamKitCapacityRegex();

        [GeneratedRegex(@"\b(\d+)\s*GB\b", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
        private static partial Regex RamSingleCapacityRegex();

        private readonly ApplicationDbContext _context;

        public PcBuilderService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Dictionary<string, PcComponent?>> ResolveComponentsMapAsync(CurrentBuildDto build)
        {
            var ids = new[]
            {
                build.CpuId, build.MainboardId, build.RamId, build.VgaId,
                build.SsdId, build.PsuId, build.CaseId, build.MonitorId
            }.Where(id => id.HasValue).Select(id => id!.Value).Distinct().ToList();

            var items = ids.Count > 0
                ? await _context.PcComponents.AsNoTracking().Where(c => ids.Contains(c.Id)).ToDictionaryAsync(c => c.Id)
                : new Dictionary<int, PcComponent>();

            return new Dictionary<string, PcComponent?>
            {
                ["CPU"] = build.CpuId.HasValue && items.TryGetValue(build.CpuId.Value, out var cpu) ? cpu : null,
                ["Mainboard"] = build.MainboardId.HasValue && items.TryGetValue(build.MainboardId.Value, out var mb) ? mb : null,
                ["RAM"] = build.RamId.HasValue && items.TryGetValue(build.RamId.Value, out var ram) ? ram : null,
                ["VGA"] = build.VgaId.HasValue && items.TryGetValue(build.VgaId.Value, out var vga) ? vga : null,
                ["SSD"] = build.SsdId.HasValue && items.TryGetValue(build.SsdId.Value, out var ssd) ? ssd : null,
                ["PSU"] = build.PsuId.HasValue && items.TryGetValue(build.PsuId.Value, out var psu) ? psu : null,
                ["Case"] = build.CaseId.HasValue && items.TryGetValue(build.CaseId.Value, out var pcCase) ? pcCase : null,
                ["Monitor"] = build.MonitorId.HasValue && items.TryGetValue(build.MonitorId.Value, out var mon) ? mon : null
            };
        }

        public async Task<List<ComponentOptionDto>> GetCompatibleComponentsAsync(string category, CurrentBuildDto currentBuild)
        {
            var selected = await ResolveComponentsMapAsync(currentBuild);
            var list = await _context.PcComponents
                .AsNoTracking()
                .Where(c => c.IsActive && c.Category == category)
                .OrderBy(c => c.PriceVnd)
                .ToListAsync();

            var result = new List<ComponentOptionDto>();
            foreach (var item in list)
            {
                var (isCompatible, reason) = CheckCandidateCompatibility(category, item, selected);
                result.Add(ToOptionDto(item, isCompatible, reason));
            }
            return result;
        }

        public async Task<BuildValidationResult> ValidateBuildAsync(CurrentBuildDto build)
        {
            var map = await ResolveComponentsMapAsync(build);
            var softwares = await _context.Softwares
                .AsNoTracking()
                .OrderBy(s => s.Category)
                .ThenBy(s => s.Name)
                .ToListAsync();
            return ValidateBuildFromMap(map, softwares);
        }

        public BuildValidationResult ValidateBuildFromMap(Dictionary<string, PcComponent?> map, List<Software>? softwares = null)
        {
            map.TryGetValue("CPU", out var cpu);
            map.TryGetValue("Mainboard", out var mb);
            map.TryGetValue("RAM", out var ram);
            map.TryGetValue("VGA", out var vga);
            map.TryGetValue("SSD", out var ssd);
            map.TryGetValue("PSU", out var psu);
            map.TryGetValue("Case", out var pcCase);
            map.TryGetValue("Monitor", out _);

            var res = new BuildValidationResult();
            res.TotalPrice = map.Values.Where(x => x != null).Sum(x => x!.PriceVnd);

            // 1. Socket CPU - Mainboard
            if (cpu != null && mb != null && !string.Equals(cpu.Socket, mb.Socket, StringComparison.OrdinalIgnoreCase))
            {
                res.Errors.Add($"Lỗi Socket: CPU ({cpu.Socket}) không khớp Mainboard ({mb.Socket}).");
                AddConflict(res.ConflictingSlots, "CPU");
                AddConflict(res.ConflictingSlots, "Mainboard");
            }

            // 2. RAM Type (Mainboard - RAM, CPU - RAM, CPU - Mainboard)
            if (mb != null && ram != null && !IsRamTypeCompatible(mb.RamType, ram.RamType))
            {
                res.Errors.Add($"Lỗi chuẩn RAM: Mainboard hỗ trợ {mb.RamType} nhưng RAM là {ram.RamType}.");
                AddConflict(res.ConflictingSlots, "Mainboard");
                AddConflict(res.ConflictingSlots, "RAM");
            }
            if (cpu != null && ram != null && !IsRamTypeCompatible(cpu.RamType, ram.RamType))
            {
                res.Errors.Add($"Lỗi chuẩn RAM: CPU ({cpu.RamType}) không hỗ trợ RAM {ram.RamType}.");
                AddConflict(res.ConflictingSlots, "CPU");
                AddConflict(res.ConflictingSlots, "RAM");
            }
            if (cpu != null && mb != null && !IsRamTypeCompatible(cpu.RamType, mb.RamType))
            {
                res.Errors.Add($"Lỗi nền tảng: CPU ({cpu.RamType}) không tương thích Mainboard {mb.RamType}.");
                AddConflict(res.ConflictingSlots, "CPU");
                AddConflict(res.ConflictingSlots, "Mainboard");
            }

            // 3. Form Factor (Case - Mainboard)
            if (pcCase != null && mb != null && !IsFormFactorCompatible(pcCase.FormFactor, mb.FormFactor))
            {
                res.Errors.Add($"Lỗi kích thước: Vỏ Case {pcCase.FormFactor} không lắp vừa Mainboard {mb.FormFactor}.");
                AddConflict(res.ConflictingSlots, "Case");
                AddConflict(res.ConflictingSlots, "Mainboard");
            }

            // 4. Tính công suất tiêu thụ (Wattage) với hệ số an toàn 1.45x
            bool hasTowerPart = cpu != null || mb != null || ram != null || vga != null || ssd != null;
            res.EstimatedWattage = (cpu?.TdpWatt ?? 0) + (vga?.TdpWatt ?? 0) + (hasTowerPart ? 100 : 0);
            res.RecommendedPsuWattage = CalculateRecommendedPsu(res.EstimatedWattage, cpu, vga);
            res.SelectedPsuWattage = psu?.PsuWattage ?? 0;

            if (psu != null && res.EstimatedWattage > 0)
            {
                res.WattageUsagePercent = Math.Clamp((int)Math.Round(res.EstimatedWattage * 100.0 / Math.Max(1, psu.PsuWattage)), 0, 120);
                if (psu.PsuWattage < res.RecommendedPsuWattage)
                {
                    res.Errors.Add($"Nguồn PSU yếu: Hệ thống cần tối thiểu {res.RecommendedPsuWattage}W (ước tính {res.EstimatedWattage}W × 1.45), nguồn hiện tại chỉ {psu.PsuWattage}W.");
                    AddConflict(res.ConflictingSlots, "PSU");
                }
                else if ((double)res.EstimatedWattage / psu.PsuWattage > 0.75)
                {
                    res.Warnings.Add($"Nguồn đang sát ngưỡng tải ({res.WattageUsagePercent}% công suất {psu.PsuWattage}W), nên chọn nguồn công suất lớn hơn để bền máy.");
                }
            }

            // 5. Cảnh báo CPU không có iGPU nếu chưa chọn VGA (Intel/AMD F/KF, Ryzen 5000 không G, hoặc SpecsSummary ghi không iGPU)
            if (cpu != null && vga == null && IsNonIgpuCpu(cpu))
            {
                res.Warnings.Add($"Lưu ý: CPU {cpu.Name} không tích hợp đồ họa (iGPU), bạn cần chọn thêm Card màn hình (VGA) để xuất hình.");
            }

            // 5b. Lưu ý nếu CPU Intel LGA1700 đi cùng RAM tối ưu AMD EXPO
            if (cpu != null && ram != null &&
                string.Equals(cpu.Socket, "LGA1700", StringComparison.OrdinalIgnoreCase) &&
                ((ram.Name?.Contains("EXPO", StringComparison.OrdinalIgnoreCase) == true) ||
                 (ram.SpecsSummary?.Contains("EXPO", StringComparison.OrdinalIgnoreCase) == true)))
            {
                res.Warnings.Add("RAM hỗ trợ AMD EXPO vẫn chạy được trên Intel, nhưng nên ưu tiên RAM hỗ trợ Intel XMP để đạt bus tối ưu.");
            }

            // 6. Kiểm tra Nghẽn cổ chai (Bottleneck)
            if (cpu != null && vga != null)
            {
                int diff = cpu.PerformanceScore - vga.PerformanceScore;
                if (Math.Abs(diff) >= 30)
                {
                    string msg = diff > 0
                        ? $"Cảnh báo Bottleneck (chênh {Math.Abs(diff)}đ): GPU ({vga.PerformanceScore}đ) yếu hơn đáng kể so với CPU ({cpu.PerformanceScore}đ), dễ nghẽn khi render hoặc chơi game."
                        : $"Cảnh báo Bottleneck (chênh {Math.Abs(diff)}đ): CPU ({cpu.PerformanceScore}đ) yếu hơn đáng kể so với GPU ({vga.PerformanceScore}đ), khó phát huy hết sức mạnh card đồ họa.";
                    res.BottleneckMessage = msg;
                    res.Warnings.Add(msg);
                }
            }

            var essentialSlots = new[] { "CPU", "Mainboard", "RAM", "SSD", "PSU", "Case" };
            res.SelectedComponentCount = map.Values.Count(x => x != null);
            res.MissingEssentials = essentialSlots.Where(s => map[s] == null).ToList();
            res.EssentialSelectedCount = essentialSlots.Length - res.MissingEssentials.Count;

            if (res.SelectedComponentCount == 0)
            {
                res.OverallStatus = "empty";
            }
            else if (res.Errors.Count > 0)
            {
                res.OverallStatus = "error";
            }
            else if (res.Warnings.Count > 0)
            {
                res.OverallStatus = "warning";
            }
            else if (res.EssentialSelectedCount < res.EssentialTotalCount)
            {
                res.OverallStatus = "incomplete";
            }
            else
            {
                res.OverallStatus = "ok";
            }

            if (softwares != null && softwares.Count > 0)
            {
                res.SoftwareResults = EvaluatePcSoftwareCompatibility(map, softwares);
            }

            return res;
        }

        public List<PcSoftwareCompatibilityDto> EvaluatePcSoftwareCompatibility(Dictionary<string, PcComponent?> map, List<Software> softwares)
        {
            var results = new List<PcSoftwareCompatibilityDto>();
            if (softwares == null || softwares.Count == 0) return results;

            map.TryGetValue("CPU", out var cpu);
            map.TryGetValue("RAM", out var ram);
            map.TryGetValue("VGA", out var vga);

            if (cpu == null || ram == null) return results;

            int ramGb = ExtractRamGb(ram);
            int cpuScore = cpu.PerformanceScore;
            bool hasDedicatedGpu = vga != null;
            int gpuScore = vga != null
                ? vga.PerformanceScore
                : (IsNonIgpuCpu(cpu) ? 0 : 35);

            foreach (var sw in softwares)
            {
                bool missingDedicatedGpu = sw.NeedDedicatedGpu && !hasDedicatedGpu;
                bool belowMinRam = ramGb < sw.MinRamGb;
                bool belowMinCpu = cpuScore < sw.MinCpuScore;
                bool belowMinGpu = gpuScore < sw.MinGpuScore;

                if (missingDedicatedGpu || belowMinRam || belowMinCpu || belowMinGpu)
                {
                    var reasons = new List<string>();
                    if (missingDedicatedGpu) reasons.Add("thiếu GPU rời");
                    if (belowMinRam) reasons.Add($"RAM {ramGb}GB < tối thiểu {sw.MinRamGb}GB");
                    if (belowMinCpu) reasons.Add($"CPU ({cpuScore}đ) < tối thiểu {sw.MinCpuScore}đ");
                    if (belowMinGpu) reasons.Add($"GPU ({gpuScore}đ) < tối thiểu {sw.MinGpuScore}đ");

                    results.Add(new PcSoftwareCompatibilityDto
                    {
                        SoftwareId = sw.Id,
                        SoftwareName = sw.Name,
                        Category = sw.Category,
                        Status = "NotRecommended",
                        StatusLabel = "Không khuyến nghị",
                        BadgeClass = "bg-danger",
                        Reason = "Chưa đạt cấu hình tối thiểu: " + string.Join(", ", reasons) + "."
                    });
                    continue;
                }

                bool meetsRecRam = ramGb >= sw.RecRamGb;
                bool meetsRecCpu = cpuScore >= sw.RecCpuScore;
                bool meetsRecGpu = gpuScore >= sw.RecGpuScore;

                if (meetsRecRam && meetsRecCpu && meetsRecGpu)
                {
                    results.Add(new PcSoftwareCompatibilityDto
                    {
                        SoftwareId = sw.Id,
                        SoftwareName = sw.Name,
                        Category = sw.Category,
                        Status = "Smooth",
                        StatusLabel = "Chạy mượt",
                        BadgeClass = "bg-success",
                        Reason = $"Đạt chuẩn khuyến nghị (RAM {ramGb}GB, CPU {cpuScore}đ, GPU {gpuScore}đ)."
                    });
                }
                else
                {
                    var notes = new List<string>();
                    if (!meetsRecRam) notes.Add($"khuyến nghị RAM {sw.RecRamGb}GB");
                    if (!meetsRecCpu) notes.Add($"khuyến nghị CPU {sw.RecCpuScore}đ");
                    if (!meetsRecGpu) notes.Add($"khuyến nghị GPU {sw.RecGpuScore}đ");

                    results.Add(new PcSoftwareCompatibilityDto
                    {
                        SoftwareId = sw.Id,
                        SoftwareName = sw.Name,
                        Category = sw.Category,
                        Status = "Basic",
                        StatusLabel = "Chạy cơ bản",
                        BadgeClass = "bg-warning text-dark",
                        Reason = "Đạt mức tối thiểu, chạy tác vụ vừa phải (" + string.Join(", ", notes) + ")."
                    });
                }
            }

            return results;
        }

        internal static int ExtractRamGb(PcComponent? ram)
        {
            if (ram == null) return 16;
            string combined = $"{ram.Name} {ram.SpecsSummary}";
            int best = 0;

            foreach (Match m in RamKitCapacityRegex().Matches(combined))
            {
                if (int.TryParse(m.Groups[1].Value, out int count) &&
                    int.TryParse(m.Groups[2].Value, out int perStick))
                {
                    int total = count * perStick;
                    if (total is >= 4 and <= 512 && total > best) best = total;
                }
            }

            foreach (Match m in RamSingleCapacityRegex().Matches(combined))
            {
                if (int.TryParse(m.Groups[1].Value, out int cap) && cap is >= 4 and <= 512 && cap > best)
                {
                    best = cap;
                }
            }

            return best > 0 ? best : 16;
        }

        public async Task<AutoBuildResultDto> AutoBuildPcAsync(int majorId, decimal budgetVnd, string? userId, bool logConsultation = true)
        {
            if (budgetVnd < 9_000_000m) budgetVnd = 12_000_000m;

            var major = await _context.Majors.AsNoTracking().FirstOrDefaultAsync(m => m.Id == majorId && m.IsActive)
                ?? await _context.Majors.AsNoTracking().FirstAsync(m => m.IsActive);

            var all = await _context.PcComponents.AsNoTracking().Where(c => c.IsActive).ToListAsync();
            var cpus = all.Where(c => c.Category == "CPU").OrderBy(c => c.PriceVnd).ToList();
            var mbs = all.Where(c => c.Category == "Mainboard").OrderBy(c => c.PriceVnd).ToList();
            var rams = all.Where(c => c.Category == "RAM").OrderBy(c => c.PriceVnd).ToList();
            var vgas = all.Where(c => c.Category == "VGA").OrderBy(c => c.PriceVnd).ToList();
            var ssds = all.Where(c => c.Category == "SSD").OrderBy(c => c.PriceVnd).ToList();
            var psus = all.Where(c => c.Category == "PSU").OrderBy(c => c.PriceVnd).ToList();
            var cases = all.Where(c => c.Category == "Case").OrderBy(c => c.PriceVnd).ToList();

            // Ngân sách phân bổ theo tỷ lệ ngành học trong bảng Majors
            decimal cpuTarget = budgetVnd * major.BudgetCpuPct / 100m;
            decimal vgaTarget = budgetVnd * major.BudgetGpuPct / 100m;
            decimal mbTarget = budgetVnd * major.BudgetMainPct / 100m;
            decimal ramTarget = budgetVnd * major.BudgetRamPct / 100m;
            decimal ssdTarget = budgetVnd * major.BudgetSsdPct / 100m;
            decimal psuTarget = budgetVnd * major.BudgetPsuPct / 100m;
            decimal caseTarget = budgetVnd * major.BudgetCasePct / 100m;

            bool skipDiscreteVga = major.BudgetGpuPct <= 10
                && budgetVnd <= 14_000_000m
                && cpus.Any(c => !IsNonIgpuCpu(c) && c.PriceVnd <= budgetVnd * 0.35m && mbs.Any(m => m.Socket == c.Socket));

            // Chọn CPU khởi đầu gần ngân sách phân bổ; nếu không dùng VGA rời thì ưu tiên CPU có iGPU
            var cpuPool = skipDiscreteVga
                ? cpus.Where(c => !IsNonIgpuCpu(c) && mbs.Any(m => m.Socket == c.Socket)).ToList()
                : cpus;
            if (cpuPool.Count == 0) cpuPool = cpus;

            var cpu = cpuPool.Where(c => c.PriceVnd <= (skipDiscreteVga ? cpuTarget * 1.35m : cpuTarget * 1.15m))
                             .OrderByDescending(c => c.PerformanceScore).FirstOrDefault()
                      ?? cpuPool.First();

            PcComponent PickPreferredRam(PcComponent curCpu, PcComponent curMb, decimal target, bool cheapestOnly = false)
            {
                var compatRams = rams.Where(r => IsRamTypeCompatible(curMb.RamType, r.RamType)).ToList();
                bool isIntelLga1700 = string.Equals(curCpu.Socket, "LGA1700", StringComparison.OrdinalIgnoreCase);
                var preferred = isIntelLga1700
                    ? compatRams.Where(r => !IsAmdExpoRam(r)).ToList()
                    : compatRams;
                var pool = preferred.Count > 0 ? preferred : compatRams;
                return cheapestOnly
                    ? pool.OrderBy(r => r.PriceVnd).First()
                    : (PickClosestUnder(pool, target) ?? pool.First());
            }

            // Khóa nền tảng tương thích từ CPU
            var mb = PickClosestUnder(mbs.Where(m => m.Socket == cpu.Socket && IsRamTypeCompatible(cpu.RamType, m.RamType)), mbTarget)
                     ?? mbs.Where(m => m.Socket == cpu.Socket).First();

            var ram = PickPreferredRam(cpu, mb, ramTarget);

            var pcCase = PickClosestUnder(cases.Where(cs => IsFormFactorCompatible(cs.FormFactor, mb.FormFactor)), caseTarget)
                         ?? cases.First(cs => IsFormFactorCompatible(cs.FormFactor, mb.FormFactor));

            var ssd = PickClosestUnder(ssds, ssdTarget) ?? ssds.First();

            PcComponent? vga = skipDiscreteVga
                ? null
                : (PickClosestUnder(vgas.Where(v => Math.Abs(v.PerformanceScore - cpu.PerformanceScore) < 28), vgaTarget)
                   ?? PickClosestUnder(vgas, vgaTarget)
                   ?? vgas.FirstOrDefault());

            PcComponent PickSafePsu(int estWatt, PcComponent curCpu, PcComponent? curVga, decimal targetPsuBudget, decimal remainingBudget)
            {
                int minPsu = CalculateRecommendedPsu(estWatt, curCpu, curVga);
                int comfortableMin = Math.Max(minPsu + 100, budgetVnd >= 24_000_000m ? 650 : minPsu + 100);
                decimal maxPsuSpend = Math.Max(targetPsuBudget * 1.5m, remainingBudget);

                return psus.Where(p => p.PsuWattage >= comfortableMin && (double)estWatt / p.PsuWattage <= 0.75 && p.PriceVnd <= maxPsuSpend)
                           .OrderBy(p => p.PsuWattage).ThenBy(p => p.PriceVnd).FirstOrDefault()
                       ?? psus.Where(p => p.PsuWattage >= minPsu && (double)estWatt / p.PsuWattage <= 0.75)
                              .OrderBy(p => p.PriceVnd).FirstOrDefault()
                       ?? psus.Where(p => p.PsuWattage >= minPsu).OrderBy(p => p.PriceVnd).FirstOrDefault()
                       ?? psus.Last();
            }

            int estWatt = cpu.TdpWatt + (vga?.TdpWatt ?? 0) + 100;
            var psu = PickSafePsu(estWatt, cpu, vga, psuTarget, psuTarget * 1.5m);

            // Vòng cân đối ngân sách: hạ bậc nếu tổng vượt budgetVnd nhưng luôn giữ tương thích 100%
            decimal Total() => cpu.PriceVnd + mb.PriceVnd + ram.PriceVnd + (vga?.PriceVnd ?? 0m) + ssd.PriceVnd + psu.PriceVnd + pcCase.PriceVnd;

            int guard = 0;
            while (Total() > budgetVnd && guard++ < 15)
            {
                bool reduced = false;
                var cheaperVga = vga != null
                    ? vgas.Where(v => v.PriceVnd < vga.PriceVnd).OrderByDescending(v => v.PriceVnd).FirstOrDefault()
                    : null;
                if (cheaperVga != null && vga != null && (vga.PriceVnd - cheaperVga.PriceVnd) > 0 && Total() > budgetVnd)
                {
                    vga = cheaperVga; reduced = true;
                }
                else
                {
                    var cheaperCpu = cpuPool.Where(c => c.PriceVnd < cpu.PriceVnd && mbs.Any(m => m.Socket == c.Socket)).OrderByDescending(c => c.PriceVnd).FirstOrDefault();
                    if (cheaperCpu != null)
                    {
                        cpu = cheaperCpu;
                        mb = mbs.Where(m => m.Socket == cpu.Socket && IsRamTypeCompatible(cpu.RamType, m.RamType)).OrderBy(m => m.PriceVnd).First();
                        ram = PickPreferredRam(cpu, mb, ramTarget, cheapestOnly: true);
                        pcCase = cases.Where(cs => IsFormFactorCompatible(cs.FormFactor, mb.FormFactor)).OrderBy(cs => cs.PriceVnd).First();
                        reduced = true;
                    }
                }
                if (!reduced)
                {
                    var cheaperSsd = ssds.Where(s => s.PriceVnd < ssd.PriceVnd).OrderByDescending(s => s.PriceVnd).FirstOrDefault();
                    if (cheaperSsd != null) { ssd = cheaperSsd; reduced = true; }
                    var cheaperRam = rams
                        .Where(r => r.PriceVnd < ram.PriceVnd && IsRamTypeCompatible(mb.RamType, r.RamType)
                            && (!string.Equals(cpu.Socket, "LGA1700", StringComparison.OrdinalIgnoreCase) || !IsAmdExpoRam(r)))
                        .OrderByDescending(r => r.PriceVnd).FirstOrDefault();
                    if (!reduced && cheaperRam != null) { ram = cheaperRam; reduced = true; }
                }
                if (!reduced) break;

                estWatt = cpu.TdpWatt + (vga?.TdpWatt ?? 0) + 100;
                psu = PickSafePsu(estWatt, cpu, vga, psuTarget, budgetVnd - (Total() - psu.PriceVnd));
            }

            // Nếu còn dư ngân sách nhiều (và ngành dùng VGA rời), ưu tiên nâng cấp VGA hoặc PSU dư dả công suất
            decimal spare = budgetVnd - Total();
            if (!skipDiscreteVga && vga != null && spare > 1_000_000m)
            {
                var betterVga = vgas.Where(v => v.PriceVnd > vga.PriceVnd && v.PriceVnd - vga.PriceVnd <= spare
                    && Math.Abs(v.PerformanceScore - cpu.PerformanceScore) < 28)
                    .OrderByDescending(v => v.PerformanceScore).FirstOrDefault();
                if (betterVga != null)
                {
                    int newEst = cpu.TdpWatt + betterVga.TdpWatt + 100;
                    var upgradedPsu = PickSafePsu(newEst, cpu, betterVga, psuTarget, spare - (betterVga.PriceVnd - vga.PriceVnd) + psu.PriceVnd);
                    if ((Total() - vga.PriceVnd + betterVga.PriceVnd - psu.PriceVnd + upgradedPsu.PriceVnd) <= budgetVnd)
                    {
                        vga = betterVga;
                        psu = upgradedPsu;
                    }
                }
            }

            // Khử cảnh báo Bottleneck (>= 30đ) nếu sau vòng hạ giá CPU và VGA bị lệch nhau quá nhiều
            if (!skipDiscreteVga && vga != null && Math.Abs(cpu.PerformanceScore - vga.PerformanceScore) >= 30)
            {
                decimal curSpare = budgetVnd - Total();
                // Ưu tiên 1: nâng nhẹ VGA nếu đủ tiền để vừa cân đối vừa mạnh hơn
                var balancedVga = vgas
                    .Where(v => v.PriceVnd > vga.PriceVnd
                        && (v.PriceVnd - vga.PriceVnd) <= curSpare
                        && Math.Abs(v.PerformanceScore - cpu.PerformanceScore) < 30)
                    .OrderByDescending(v => v.PerformanceScore)
                    .FirstOrDefault();

                if (balancedVga != null)
                {
                    int newEst = cpu.TdpWatt + balancedVga.TdpWatt + 100;
                    var upgradedPsu = PickSafePsu(newEst, cpu, balancedVga, psuTarget, curSpare - (balancedVga.PriceVnd - vga.PriceVnd) + psu.PriceVnd);
                    if ((Total() - vga.PriceVnd + balancedVga.PriceVnd - psu.PriceVnd + upgradedPsu.PriceVnd) <= budgetVnd)
                    {
                        vga = balancedVga;
                        psu = upgradedPsu;
                    }
                }
                else if (cpu.PerformanceScore - vga.PerformanceScore >= 30)
                {
                    // Ưu tiên 2: hạ nhẹ CPU cho cân xứng với VGA hiện tại (giữ tổng tiền <= budgetVnd và 0 lỗi tương thích)
                    var balancedCpu = cpuPool
                        .Where(c => Math.Abs(c.PerformanceScore - vga.PerformanceScore) < 30
                            && mbs.Any(m => m.Socket == c.Socket && IsRamTypeCompatible(c.RamType, m.RamType)))
                        .OrderByDescending(c => c.PerformanceScore)
                        .FirstOrDefault();
                    if (balancedCpu != null)
                    {
                        var newMb = PickClosestUnder(mbs.Where(m => m.Socket == balancedCpu.Socket && IsRamTypeCompatible(balancedCpu.RamType, m.RamType)), mbTarget)
                                    ?? mbs.First(m => m.Socket == balancedCpu.Socket && IsRamTypeCompatible(balancedCpu.RamType, m.RamType));
                        var newRam = PickPreferredRam(balancedCpu, newMb, ramTarget);
                        var newCase = PickClosestUnder(cases.Where(cs => IsFormFactorCompatible(cs.FormFactor, newMb.FormFactor)), caseTarget)
                                      ?? cases.First(cs => IsFormFactorCompatible(cs.FormFactor, newMb.FormFactor));
                        int newEst = balancedCpu.TdpWatt + vga.TdpWatt + 100;
                        var newPsu = PickSafePsu(newEst, balancedCpu, vga, psuTarget, psuTarget * 1.5m);
                        decimal newTotal = balancedCpu.PriceVnd + newMb.PriceVnd + newRam.PriceVnd + vga.PriceVnd + ssd.PriceVnd + newPsu.PriceVnd + newCase.PriceVnd;
                        if (newTotal <= budgetVnd)
                        {
                            cpu = balancedCpu;
                            mb = newMb;
                            ram = newRam;
                            pcCase = newCase;
                            psu = newPsu;
                        }
                    }
                }
            }

            // Đảm bảo PSU cuối cùng luôn đạt mức dư dả nếu ngân sách vẫn còn
            estWatt = cpu.TdpWatt + (vga?.TdpWatt ?? 0) + 100;
            decimal remainingForPsu = Math.Max(psu.PriceVnd, budgetVnd - (Total() - psu.PriceVnd));
            var safeFinalPsu = PickSafePsu(estWatt, cpu, vga, psuTarget, remainingForPsu);
            if (safeFinalPsu.PsuWattage >= psu.PsuWattage && (Total() - psu.PriceVnd + safeFinalPsu.PriceVnd) <= budgetVnd)
            {
                psu = safeFinalPsu;
            }

            var buildDto = new CurrentBuildDto
            {
                CpuId = cpu.Id,
                MainboardId = mb.Id,
                RamId = ram.Id,
                VgaId = vga?.Id,
                SsdId = ssd.Id,
                PsuId = psu.Id,
                CaseId = pcCase.Id
            };

            var validation = await ValidateBuildAsync(buildDto);
            var map = await ResolveComponentsMapAsync(buildDto);

            // Ghi log AutoBuildPC (chỉ ghi khi người dùng thao tác trực tiếp, tránh trùng từ AiChat)
            if (logConsultation)
            {
                _context.ConsultationLogs.Add(new ConsultationLog
                {
                    UserId = userId,
                    MajorId = major.Id,
                    BudgetVnd = budgetVnd,
                    Type = "AutoBuildPC",
                    CreatedAt = DateTime.UtcNow
                });
                await _context.SaveChangesAsync();
            }

            return new AutoBuildResultDto
            {
                Success = true,
                Message = validation.TotalPrice <= budgetVnd
                    ? $"Đã ráp bộ PC tối ưu cho ngành {major.Name} ({validation.TotalPrice.ToVnd()} / ngân sách {budgetVnd.ToVnd()})."
                    : $"Ngân sách {budgetVnd.ToVnd()} thấp hơn mức cấu hình tối thiểu ({validation.TotalPrice.ToVnd()}), hệ thống đã chọn bộ tiết kiệm nhất.",
                Build = buildDto,
                Components = map.ToDictionary(k => k.Key, v => v.Value != null ? ToOptionDto(v.Value, true, null) : null),
                Validation = validation
            };
        }

        public async Task<SaveBuildResultDto> SaveBuildAsync(SaveBuildRequestDto request, string? userId)
        {
            var map = await ResolveComponentsMapAsync(request.Build);
            var selectedItems = map.Where(kv => kv.Value != null).ToList();
            if (selectedItems.Count == 0)
            {
                return new SaveBuildResultDto { Success = false, Message = "Vui lòng chọn ít nhất 1 linh kiện trước khi lưu cấu hình." };
            }

            var validation = await ValidateBuildAsync(request.Build);
            string shareCode = await GenerateUniqueShareCodeAsync();

            string buildName = string.IsNullOrWhiteSpace(request.BuildName)
                ? $"Cấu hình PC {DateTime.Now:dd/MM HH:mm}"
                : request.BuildName.Trim();
            if (buildName.Length > 150) buildName = buildName[..150];

            string? notes = string.IsNullOrWhiteSpace(request.Notes) ? null : request.Notes.Trim();
            if (notes != null && notes.Length > 500) notes = notes[..500];

            var saved = new SavedBuild
            {
                UserId = userId,
                MajorId = request.MajorId,
                BuildName = buildName,
                ShareCode = shareCode,
                TotalPrice = validation.TotalPrice,
                TotalWattage = validation.EstimatedWattage,
                Notes = notes,
                IsPublic = request.IsPublic,
                LikesCount = 0,
                CreatedAt = DateTime.UtcNow
            };

            foreach (var kv in selectedItems)
            {
                saved.Items.Add(new SavedBuildItem
                {
                    PcComponentId = kv.Value!.Id,
                    SlotCategory = kv.Key,
                    Quantity = 1,
                    UnitPriceVnd = kv.Value.PriceVnd
                });
            }

            _context.SavedBuilds.Add(saved);

            if (request.MajorId.HasValue && request.MajorId.Value > 0)
            {
                _context.ConsultationLogs.Add(new ConsultationLog
                {
                    UserId = userId,
                    MajorId = request.MajorId.Value,
                    BudgetVnd = validation.TotalPrice > 0 ? validation.TotalPrice : 15_000_000m,
                    Type = "ManualBuildPC",
                    CreatedAt = DateTime.UtcNow
                });
            }

            await _context.SaveChangesAsync();

            return new SaveBuildResultDto
            {
                Success = true,
                Message = "Đã lưu cấu hình PC thành công!",
                ShareCode = shareCode,
                ShareUrl = $"/PcBuilder/Share/{shareCode}"
            };
        }

        public async Task<SavedBuild?> GetBuildByShareCodeAsync(string shareCode)
        {
            return await _context.SavedBuilds
                .AsNoTracking()
                .Include(b => b.Major)
                .Include(b => b.Items)
                    .ThenInclude(i => i.PcComponent)
                .FirstOrDefaultAsync(b => b.ShareCode == shareCode);
        }

        private async Task<string> GenerateUniqueShareCodeAsync()
        {
            const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
            var rng = Random.Shared;
            for (int attempt = 0; attempt < 10; attempt++)
            {
                var code = new string(Enumerable.Range(0, 8).Select(_ => chars[rng.Next(chars.Length)]).ToArray());
                if (!await _context.SavedBuilds.AnyAsync(b => b.ShareCode == code))
                    return code;
            }
            return Guid.NewGuid().ToString("N")[..8].ToUpperInvariant();
        }

        private static PcComponent? PickClosestUnder(IEnumerable<PcComponent> pool, decimal target)
        {
            var list = pool.ToList();
            if (list.Count == 0) return null;
            return list.Where(c => c.PriceVnd <= target * 1.1m).OrderByDescending(c => c.PerformanceScore).FirstOrDefault()
                   ?? list.OrderBy(c => c.PriceVnd).First();
        }

        private static (bool IsCompatible, string? Reason) CheckCandidateCompatibility(
            string category, PcComponent candidate, Dictionary<string, PcComponent?> selected)
        {
            var cpu = selected["CPU"];
            var mb = selected["Mainboard"];
            var ram = selected["RAM"];
            var pcCase = selected["Case"];

            switch (category)
            {
                case "CPU":
                    if (mb != null && !string.Equals(candidate.Socket, mb.Socket, StringComparison.OrdinalIgnoreCase))
                        return (false, $"Khác Socket với Mainboard ({mb.Socket})");
                    if (mb != null && !IsRamTypeCompatible(candidate.RamType, mb.RamType))
                        return (false, $"Không hỗ trợ chuẩn RAM của Mainboard ({mb.RamType})");
                    if (ram != null && !IsRamTypeCompatible(candidate.RamType, ram.RamType))
                        return (false, $"Không hỗ trợ RAM đã chọn ({ram.RamType})");
                    break;

                case "Mainboard":
                    if (cpu != null && !string.Equals(candidate.Socket, cpu.Socket, StringComparison.OrdinalIgnoreCase))
                        return (false, $"Không khớp Socket CPU ({cpu.Socket})");
                    if (cpu != null && !IsRamTypeCompatible(cpu.RamType, candidate.RamType))
                        return (false, $"Không khớp chuẩn RAM CPU ({cpu.RamType})");
                    if (ram != null && !IsRamTypeCompatible(candidate.RamType, ram.RamType))
                        return (false, $"Không khớp RAM đã chọn ({ram.RamType})");
                    if (pcCase != null && !IsFormFactorCompatible(pcCase.FormFactor, candidate.FormFactor))
                        return (false, $"Quá khổ so với vỏ Case ({pcCase.FormFactor})");
                    break;

                case "RAM":
                    if (mb != null && !IsRamTypeCompatible(mb.RamType, candidate.RamType))
                        return (false, $"Mainboard chỉ nhận {mb.RamType}");
                    if (cpu != null && !IsRamTypeCompatible(cpu.RamType, candidate.RamType))
                        return (false, $"CPU chỉ hỗ trợ {cpu.RamType}");
                    break;

                case "Case":
                    if (mb != null && !IsFormFactorCompatible(candidate.FormFactor, mb.FormFactor))
                        return (false, $"Không lắp vừa Mainboard {mb.FormFactor}");
                    break;

                case "PSU":
                    var vgaSel = selected["VGA"];
                    var est = (cpu?.TdpWatt ?? 0) + (vgaSel?.TdpWatt ?? 0) + 100;
                    var rec = CalculateRecommendedPsu(est, cpu, vgaSel);
                    if (est > 100 && candidate.PsuWattage < rec)
                        return (false, $"Công suất {candidate.PsuWattage}W < mức khuyến nghị {rec}W");
                    break;
            }
            return (true, null);
        }

        private static bool IsRamTypeCompatible(string? supported, string? target)
        {
            if (string.IsNullOrWhiteSpace(supported) || string.IsNullOrWhiteSpace(target)) return true;
            var sTokens = supported.Split('/', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            var tTokens = target.Split('/', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            return sTokens.Any(s => tTokens.Any(t => string.Equals(s, t, StringComparison.OrdinalIgnoreCase)));
        }

        private static bool IsFormFactorCompatible(string? caseFormFactor, string? mbFormFactor)
        {
            if (string.IsNullOrWhiteSpace(caseFormFactor) || string.IsNullOrWhiteSpace(mbFormFactor)) return true;
            return caseFormFactor.ToUpperInvariant() switch
            {
                "ATX" => mbFormFactor.Equals("ATX", StringComparison.OrdinalIgnoreCase)
                      || mbFormFactor.Equals("mATX", StringComparison.OrdinalIgnoreCase)
                      || mbFormFactor.Equals("ITX", StringComparison.OrdinalIgnoreCase),
                "MATX" => mbFormFactor.Equals("mATX", StringComparison.OrdinalIgnoreCase)
                       || mbFormFactor.Equals("ITX", StringComparison.OrdinalIgnoreCase),
                "ITX" => mbFormFactor.Equals("ITX", StringComparison.OrdinalIgnoreCase),
                _ => true
            };
        }

        internal static bool IsCpuWithoutIntegratedGraphics(string? cpuName)
        {
            if (string.IsNullOrWhiteSpace(cpuName)) return false;
            return NoIgpuCpuRegex().IsMatch(cpuName) || Ryzen5000NoIgpuRegex().IsMatch(cpuName);
        }

        internal static bool IsAmdExpoRam(PcComponent ram)
        {
            if (ram == null) return false;
            return (ram.Name?.Contains("EXPO", StringComparison.OrdinalIgnoreCase) == true)
                || (ram.SpecsSummary?.Contains("EXPO", StringComparison.OrdinalIgnoreCase) == true);
        }

        internal static bool IsNonIgpuCpu(PcComponent cpu)
        {
            if (cpu == null) return false;
            if (!string.IsNullOrWhiteSpace(cpu.SpecsSummary))
            {
                if (cpu.SpecsSummary.Contains("có iGPU", StringComparison.OrdinalIgnoreCase))
                    return false;
                if (cpu.SpecsSummary.Contains("không iGPU", StringComparison.OrdinalIgnoreCase))
                    return true;
            }
            return IsCpuWithoutIntegratedGraphics(cpu.Name);
        }

        internal static int CalculateRecommendedPsu(int estimatedWattage, PcComponent? cpu, PcComponent? vga)
        {
            if (estimatedWattage <= 0) return 0;
            int rec = (int)Math.Ceiling(estimatedWattage * 1.45);
            if (vga != null) rec = Math.Max(rec, 550);
            if (vga != null && cpu != null && cpu.TdpWatt >= 105) rec = Math.Max(rec, 650);
            return rec;
        }

        private static void AddConflict(List<string> slots, string slot)
        {
            if (!slots.Contains(slot)) slots.Add(slot);
        }

        private static ComponentOptionDto ToOptionDto(PcComponent c, bool isCompatible, string? reason) => new()
        {
            Id = c.Id,
            Name = c.Name,
            Brand = c.Brand,
            Category = c.Category,
            PriceVnd = c.PriceVnd,
            Socket = c.Socket,
            RamType = c.RamType,
            FormFactor = c.FormFactor,
            TdpWatt = c.TdpWatt,
            PsuWattage = c.PsuWattage,
            PerformanceScore = c.PerformanceScore,
            SpecsSummary = c.SpecsSummary,
            ImageUrl = c.ImageUrl,
            IsCompatible = isCompatible,
            IncompatibilityReason = reason
        };
    }
}
