using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using TuVanPcLaptop.Data;
using TuVanPcLaptop.Helpers;
using TuVanPcLaptop.Models;

namespace TuVanPcLaptop.Services
{
    public class AiChatService : IAiChatService
    {
        private readonly ApplicationDbContext _db;
        private readonly ILaptopAdvisorService _laptopAdvisor;
        private readonly IPcBuilderService _pcBuilder;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _config;
        private readonly ILogger<AiChatService> _logger;

        public AiChatService(
            ApplicationDbContext db,
            ILaptopAdvisorService laptopAdvisor,
            IPcBuilderService pcBuilder,
            IHttpClientFactory httpClientFactory,
            IConfiguration config,
            ILogger<AiChatService> logger)
        {
            _db = db;
            _laptopAdvisor = laptopAdvisor;
            _pcBuilder = pcBuilder;
            _httpClientFactory = httpClientFactory;
            _config = config;
            _logger = logger;
        }

        public async Task<AiChatResponse> AskAsync(AiChatRequest request)
        {
            var message = (request.Message ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(message))
            {
                return new AiChatResponse
                {
                    Reply = "Bạn hãy nhập câu hỏi về chọn Laptop, Build PC hoặc phần mềm học tập nhé!",
                    Mode = "local"
                };
            }

            var majors = await _db.Majors.AsNoTracking().OrderBy(m => m.Id).ToListAsync();
            var softwares = await _db.Softwares.AsNoTracking().OrderBy(s => s.Id).ToListAsync();
            var laptops = await _db.Laptops.AsNoTracking().OrderBy(l => l.PriceVnd).ToListAsync();

            var apiKey = _config["GeminiAi:ApiKey"]?.Trim();
            var model = _config["GeminiAi:Model"]?.Trim();
            if (string.IsNullOrWhiteSpace(model))
            {
                model = "gemini-3.5-flash-lite";
            }

            if (!string.IsNullOrWhiteSpace(apiKey))
            {
                try
                {
                    var geminiReply = await CallGeminiAsync(apiKey, model, message, request.History, majors, softwares, laptops);
                    if (!string.IsNullOrWhiteSpace(geminiReply))
                    {
                        var links = ExtractSuggestedLinks(message + "\n" + geminiReply, laptops, majors);
                        return new AiChatResponse
                        {
                            Reply = geminiReply.Trim(),
                            Mode = "gemini",
                            SuggestedLinks = links
                        };
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Gemini AI call failed, switching to local fallback.");
                }
            }

            return await BuildLocalFallbackAsync(message, majors, softwares, laptops);
        }

        private async Task<string?> CallGeminiAsync(
            string apiKey,
            string model,
            string userMessage,
            List<AiChatHistoryItem>? history,
            List<Major> majors,
            List<Software> softwares,
            List<Laptop> laptops)
        {
            var sb = new StringBuilder();
            sb.AppendLine("Bạn là Trợ lý Pixel AI thân thiện chuyên tư vấn Laptop & Build PC cho sinh viên năm 1 tại Việt Nam.");
            sb.AppendLine("Quy tắc bắt buộc:");
            sb.AppendLine("1. Trả lời ngắn gọn (tối đa 5-7 dòng), dễ hiểu, bình dân bằng tiếng Việt, dùng gạch đầu dòng rõ ràng.");
            sb.AppendLine("2. CHỈ được gợi ý các mẫu Laptop có thật trong danh sách dữ liệu bên dưới, ghi đúng tên Model và giá VNĐ.");
            sb.AppendLine("3. Nếu sinh viên hỏi về Build PC hoặc phân vân Laptop vs PC, hãy giải thích ngắn gọn ưu/nhược điểm và gợi ý dùng công cụ Auto-Build PC trên web.");
            sb.AppendLine();
            sb.AppendLine("DANH SÁCH NGÀNH HỌC:");
            foreach (var m in majors)
            {
                sb.AppendLine($"- {m.Name} (Code: {m.Code})");
            }
            sb.AppendLine();
            sb.AppendLine("YÊU CẦU PHẦN MỀM:");
            foreach (var s in softwares)
            {
                var gpuText = s.NeedDedicatedGpu ? "Cần GPU rời" : "GPU tích hợp OK";
                sb.AppendLine($"- {s.Name}: Min {s.MinRamGb}GB RAM (Khuyên {s.RecRamGb}GB), {gpuText}");
            }
            sb.AppendLine();
            sb.AppendLine("DANH SÁCH LAPTOP HIỆN CÓ TRONG CSDL:");
            foreach (var l in laptops)
            {
                var ramType = l.IsRamUpgradeable ? "nâng cấp được" : "hàn chết";
                sb.AppendLine($"- [ID:{l.Id}] {l.Model} | Giá: {l.PriceVnd.ToVnd()} | CPU: {l.CpuName} | GPU: {l.GpuName} | RAM: {l.RamGb}GB ({ramType}) | SSD: {l.SsdGb}GB | {l.WeightKg:0.0#}kg");
            }

            var contents = new List<object>();
            if (history != null && history.Count > 0)
            {
                foreach (var item in history.TakeLast(6))
                {
                    if (string.IsNullOrWhiteSpace(item.Text)) continue;
                    var role = string.Equals(item.Role, "assistant", StringComparison.OrdinalIgnoreCase) ? "model" : "user";
                    contents.Add(new
                    {
                        role,
                        parts = new[] { new { text = item.Text } }
                    });
                }
            }

            contents.Add(new
            {
                role = "user",
                parts = new[] { new { text = userMessage } }
            });

            var payload = new
            {
                systemInstruction = new
                {
                    parts = new[] { new { text = sb.ToString() } }
                },
                contents
            };

            var client = _httpClientFactory.CreateClient();
            client.Timeout = TimeSpan.FromSeconds(20);
            var url = $"https://generativelanguage.googleapis.com/v1beta/models/{Uri.EscapeDataString(model)}:generateContent";

            using var req = new HttpRequestMessage(HttpMethod.Post, url);
            req.Headers.Add("x-goog-api-key", apiKey);
            req.Content = JsonContent.Create(payload);

            using var resp = await client.SendAsync(req);
            if (!resp.IsSuccessStatusCode)
            {
                var errBody = await resp.Content.ReadAsStringAsync();
                _logger.LogWarning("Gemini HTTP {Status}: {Body}", (int)resp.StatusCode, errBody);
                return null;
            }

            using var doc = JsonDocument.Parse(await resp.Content.ReadAsStreamAsync());
            if (doc.RootElement.TryGetProperty("candidates", out var candidates) && candidates.GetArrayLength() > 0)
            {
                var first = candidates[0];
                if (first.TryGetProperty("content", out var content) &&
                    content.TryGetProperty("parts", out var parts) &&
                    parts.GetArrayLength() > 0 &&
                    parts[0].TryGetProperty("text", out var textElem))
                {
                    return textElem.GetString();
                }
            }

            return null;
        }

        private async Task<AiChatResponse> BuildLocalFallbackAsync(
            string message,
            List<Major> majors,
            List<Software> softwares,
            List<Laptop> laptops)
        {
            var lower = message.ToLowerInvariant();
            var explicitBudget = ExtractBudgetVnd(lower);
            var budget = explicitBudget ?? 18_000_000m;
            var major = DetectMajor(lower, majors);
            var matchedSoftwares = softwares
                .Where(s => lower.Contains(s.Name.ToLowerInvariant()) ||
                            (s.Name.Contains("Photoshop") && lower.Contains("photoshop")) ||
                            (s.Name.Contains("Premiere") && lower.Contains("premiere")) ||
                            (s.Name.Contains("Android") && lower.Contains("android")) ||
                            (s.Name.Contains("AutoCAD") && lower.Contains("autocad")))
                .ToList();

            bool asksPc = lower.Contains("pc") || lower.Contains("ráp") || lower.Contains("build") || lower.Contains("máy bàn");
            bool asksLaptop = lower.Contains("laptop") || lower.Contains("máy tính xách tay") || !asksPc;
            bool asksCompareBoth = (lower.Contains("laptop") && asksPc) || lower.Contains("hay build");

            var links = new List<AiChatSuggestedLink>();
            var sb = new StringBuilder();

            // 1. Trường hợp hỏi về khả năng chạy phần mềm (VD: 8GB RAM có chạy nổi Docker & Android Studio?)
            if (matchedSoftwares.Count > 0 && (lower.Contains("8gb") || lower.Contains("8 gb") || lower.Contains("nổi") || lower.Contains("chạy")))
            {
                var maxRecRam = matchedSoftwares.Max(s => s.RecRamGb);
                var needGpu = matchedSoftwares.Any(s => s.NeedDedicatedGpu);
                var swNames = string.Join(", ", matchedSoftwares.Select(s => s.Name));

                sb.AppendLine($"Với **{swNames}**, mức RAM khuyến nghị để học mượt là **{maxRecRam}GB**" + (needGpu ? " và **nên có GPU rời**." : "."));
                if (lower.Contains("8gb") || lower.Contains("8 gb"))
                {
                    sb.AppendLine("- Máy **8GB RAM** chỉ chạy được mức cơ bản, rất dễ giật lag/tràn RAM khi mở cùng lúc IDE + trình giả lập hoặc nhiều tab Chrome.");
                    sb.AppendLine("- Khuyên bạn chọn máy **16GB RAM sẵn** hoặc máy có khe nâng cấp RAM.");
                }

                var req = new LaptopAdvisorRequest
                {
                    MajorId = major.Id,
                    MinBudget = 12_000_000m,
                    MaxBudget = Math.Max(budget, 22_000_000m),
                    SoftwareIds = matchedSoftwares.Select(s => s.Id).ToList(),
                    Priority = AdvisorPriority.Performance,
                    LogConsultation = false
                };
                var rec = await _laptopAdvisor.RecommendAsync(req);
                var top2 = rec.Recommendations.Where(r => r.Laptop.RamGb >= 16).Take(2).ToList();
                if (top2.Count > 0)
                {
                    sb.AppendLine();
                    sb.AppendLine("Gợi ý máy 16GB RAM phù hợp trong CSDL:");
                    foreach (var item in top2)
                    {
                        sb.AppendLine($"• **{item.Laptop.Model}** ({FormatPriceWithBudgetNote(item.Laptop.PriceVnd, explicitBudget ?? 0m)}) — {item.Laptop.RamGb}GB RAM, {item.Laptop.CpuName}");
                        links.Add(new AiChatSuggestedLink
                        {
                            Title = $"Xem {item.Laptop.Model}",
                            Url = $"/Laptop/Details/{item.Laptop.Id}",
                            Badge = item.Laptop.PriceVnd.ToVnd()
                        });
                    }
                }

                links.Add(new AiChatSuggestedLink
                {
                    Title = "Mở Tư vấn Laptop chi tiết",
                    Url = "/Laptop/Advisor",
                    Badge = "Tư vấn"
                });

                return new AiChatResponse { Reply = sb.ToString().Trim(), Mode = "local", SuggestedLinks = links };
            }

            // 2. Trường hợp phân vân giữa Laptop hay Build PC
            if (asksCompareBoth)
            {
                sb.AppendLine($"Với ngân sách khoảng **{budget.ToVnd()}** cho ngành **{major.Name}**:");
                sb.AppendLine("• **Nên chọn Laptop** nếu bạn hay mang máy lên giảng đường, làm đồ án nhóm ở thư viện/quán cafe.");
                sb.AppendLine("• **Nên Build PC** nếu bạn học cố định ở phòng trọ/KTX và cần hiệu năng render/đồ họa mạnh tối đa, tản nhiệt mát và dễ nâng cấp.");

                var defaultMajorSwIds = matchedSoftwares.Count > 0
                    ? matchedSoftwares.Select(s => s.Id).ToList()
                    : await _db.MajorSoftwares.AsNoTracking().Where(ms => ms.MajorId == major.Id).Select(ms => ms.SoftwareId).ToListAsync();

                var lapReq = new LaptopAdvisorRequest
                {
                    MajorId = major.Id,
                    MinBudget = Math.Max(10_000_000m, budget - 6_000_000m),
                    MaxBudget = budget + 1_500_000m,
                    SoftwareIds = defaultMajorSwIds,
                    Priority = AdvisorPriority.Balanced,
                    LogConsultation = false
                };
                var lapRec = await _laptopAdvisor.RecommendAsync(lapReq);
                var bestLaptop = lapRec.Recommendations.FirstOrDefault();
                if (bestLaptop != null)
                {
                    sb.AppendLine($"👉 Gợi ý Laptop: **{bestLaptop.Laptop.Model}** ({FormatPriceWithBudgetNote(bestLaptop.Laptop.PriceVnd, budget)}) — Phù hợp {bestLaptop.MatchPercent}%.");
                    links.Add(new AiChatSuggestedLink
                    {
                        Title = $"Laptop: {bestLaptop.Laptop.Model}",
                        Url = $"/Laptop/Details/{bestLaptop.Laptop.Id}",
                        Badge = bestLaptop.Laptop.PriceVnd.ToVnd()
                    });
                }

                var pcAuto = await _pcBuilder.AutoBuildPcAsync(major.Id, budget, null, logConsultation: false);
                if (pcAuto.Success && pcAuto.Validation.TotalPrice > 0)
                {
                    sb.AppendLine($"👉 Gợi ý Build PC: Cấu hình tự động tổng **{pcAuto.Validation.TotalPrice.ToVnd()}** (tương thích 100%).");
                }

                links.Add(new AiChatSuggestedLink
                {
                    Title = $"Mở Auto-Build PC {budget.ToVnd()}",
                    Url = $"/PcBuilder/Index?openAutoBuild=1&majorId={major.Id}&budget={budget:0}",
                    Badge = "Auto-Build"
                });

                return new AiChatResponse { Reply = sb.ToString().Trim(), Mode = "local", SuggestedLinks = links };
            }

            // 3. Trường hợp hỏi chuyên về Build PC
            if (asksPc && !lower.Contains("laptop"))
            {
                var pcAuto = await _pcBuilder.AutoBuildPcAsync(major.Id, budget, null, logConsultation: false);
                sb.AppendLine($"Mình đã thử ráp nhanh 1 bộ PC cho ngành **{major.Name}** tầm **{budget.ToVnd()}**:");
                var pickedComps = pcAuto.Components.Values.Where(v => v != null).Cast<ComponentOptionDto>().ToList();
                if (pcAuto.Success && pickedComps.Count > 0)
                {
                    foreach (var comp in pickedComps.Take(5))
                    {
                        sb.AppendLine($"• **{comp.Category}**: {comp.Name} ({comp.PriceVnd.ToVnd()})");
                    }
                    sb.AppendLine($"**Tổng dự kiến:** {pcAuto.Validation.TotalPrice.ToVnd()} — Sẵn sàng kiểm tra tương thích 100%.");
                }
                else
                {
                    sb.AppendLine("Bạn có thể bấm nút bên dưới để mở Auto-Build PC chọn nhanh theo ngân sách thực tế.");
                }

                links.Add(new AiChatSuggestedLink
                {
                    Title = $"Mở Auto-Build PC {budget.ToVnd()}",
                    Url = $"/PcBuilder/Index?openAutoBuild=1&majorId={major.Id}&budget={budget:0}",
                    Badge = "Pixel PC"
                });

                return new AiChatResponse { Reply = sb.ToString().Trim(), Mode = "local", SuggestedLinks = links };
            }

            // 4. Mặc định: Tư vấn Laptop theo ngành & ngân sách (tự lấy phần mềm của ngành nếu người dùng không nêu tên cụ thể)
            var fallbackSwIds = matchedSoftwares.Count > 0
                ? matchedSoftwares.Select(s => s.Id).ToList()
                : await _db.MajorSoftwares.AsNoTracking().Where(ms => ms.MajorId == major.Id).Select(ms => ms.SoftwareId).ToListAsync();

            var defaultReq = new LaptopAdvisorRequest
            {
                MajorId = major.Id,
                MinBudget = Math.Max(10_000_000m, budget - 5_000_000m),
                MaxBudget = budget + 1_500_000m,
                SoftwareIds = fallbackSwIds,
                Priority = AdvisorPriority.Balanced,
                LogConsultation = false
            };
            var result = await _laptopAdvisor.RecommendAsync(defaultReq);
            var top3 = result.Recommendations.Take(3).ToList();

            sb.AppendLine($"Gợi ý Top Laptop cho ngành **{major.Name}** trong tầm **{budget.ToVnd()}**:");
            foreach (var item in top3)
            {
                sb.AppendLine($"• **{item.Laptop.Model}** — {FormatPriceWithBudgetNote(item.Laptop.PriceVnd, budget)} ({item.MatchPercent}% phù hợp) | {item.Laptop.CpuName}, {item.Laptop.RamGb}GB RAM");
                links.Add(new AiChatSuggestedLink
                {
                    Title = item.Laptop.Model,
                    Url = $"/Laptop/Details/{item.Laptop.Id}",
                    Badge = $"{item.MatchPercent}%"
                });
            }

            links.Add(new AiChatSuggestedLink
            {
                Title = "Khảo sát chi tiết hơn",
                Url = "/Laptop/Advisor",
                Badge = "Advisor"
            });

            return new AiChatResponse { Reply = sb.ToString().Trim(), Mode = "local", SuggestedLinks = links };
        }

        private static string FormatPriceWithBudgetNote(decimal price, decimal budget)
        {
            if (price > budget && budget > 0)
            {
                return $"{price.ToVnd()} (nhỉnh hơn ngân sách {(price - budget).ToVnd()})";
            }
            return price.ToVnd();
        }

        private List<AiChatSuggestedLink> ExtractSuggestedLinks(string text, List<Laptop> laptops, List<Major> majors)
        {
            var links = new List<AiChatSuggestedLink>();
            var lower = text.ToLowerInvariant();

            foreach (var lap in laptops)
            {
                if (lower.Contains(lap.Model.ToLowerInvariant()))
                {
                    links.Add(new AiChatSuggestedLink
                    {
                        Title = lap.Model,
                        Url = $"/Laptop/Details/{lap.Id}",
                        Badge = lap.PriceVnd.ToVnd()
                    });
                    if (links.Count >= 3) break;
                }
            }

            var budget = ExtractBudgetVnd(lower) ?? 18_000_000m;
            var major = DetectMajor(lower, majors);

            if (lower.Contains("pc") || lower.Contains("build") || lower.Contains("ráp"))
            {
                links.Add(new AiChatSuggestedLink
                {
                    Title = $"Mở Auto-Build PC {budget.ToVnd()}",
                    Url = $"/PcBuilder/Index?openAutoBuild=1&majorId={major.Id}&budget={budget:0}",
                    Badge = "Auto-Build"
                });
            }
            else if (links.Count == 0)
            {
                links.Add(new AiChatSuggestedLink
                {
                    Title = "Mở Tư vấn Laptop",
                    Url = "/Laptop/Advisor",
                    Badge = "Advisor"
                });
            }

            return links;
        }

        private static decimal? ExtractBudgetVnd(string lowerText)
        {
            var match = Regex.Match(lowerText, @"(\d{1,2}(?:[.,]\d{1,2})?)\s*(?:tr|triệu|trieu|m\b)");
            if (match.Success)
            {
                var raw = match.Groups[1].Value.Replace(',', '.');
                if (decimal.TryParse(raw, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out var num))
                {
                    if (num >= 5 && num <= 80) return num * 1_000_000m;
                }
            }

            var fullMatch = Regex.Match(lowerText, @"(\d{2})[.,]?000[.,]?000");
            if (fullMatch.Success && decimal.TryParse(fullMatch.Groups[1].Value, out var millions))
            {
                return millions * 1_000_000m;
            }

            return null;
        }

        private static Major DetectMajor(string lowerText, List<Major> majors)
        {
            string code = "IT";
            if (lowerText.Contains("đồ họa") || lowerText.Contains("do hoa") || lowerText.Contains("thiết kế") ||
                lowerText.Contains("photoshop") || lowerText.Contains("premiere") || lowerText.Contains("illustrator") ||
                lowerText.Contains("multimedia") || lowerText.Contains("dựng phim"))
            {
                code = "GRAPHIC";
            }
            else if (lowerText.Contains("kiến trúc") || lowerText.Contains("kien truc") || lowerText.Contains("autocad") ||
                     lowerText.Contains("revit") || lowerText.Contains("blender") || lowerText.Contains("xây dựng"))
            {
                code = "ARCH_ENG";
            }
            else if (lowerText.Contains("kinh tế") || lowerText.Contains("kinh te") || lowerText.Contains("quản trị") ||
                     lowerText.Contains("spss") || lowerText.Contains("marketing") || lowerText.Contains("kế toán"))
            {
                code = "ECONOMICS";
            }
            else if (lowerText.Contains("văn phòng") || lowerText.Contains("van phong") || lowerText.Contains("hành chính") ||
                     lowerText.Contains("office") || lowerText.Contains("word") || lowerText.Contains("excel"))
            {
                code = "OFFICE";
            }

            return majors.FirstOrDefault(m => string.Equals(m.Code, code, StringComparison.OrdinalIgnoreCase))
                   ?? majors.First();
        }
    }
}
