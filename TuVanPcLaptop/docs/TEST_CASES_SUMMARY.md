# Bảng Tổng hợp Kiểm thử Đơn vị (xUnit Unit Tests — `TuVanPcLaptop.Tests`)

Tài liệu này tổng hợp **73 ca kiểm thử (Test Cases)** sử dụng **xUnit** và **EntityFrameworkCore.InMemory** trên các dịch vụ nghiệp vụ cốt lõi, phân hệ Cẩm nang, so sánh PC chống IDOR, tài khoản cá nhân, quản trị, Việt hóa lỗi Identity, phản hồi JSON API 404 và các bảng tương tác của hệ thống **TuVanPcLaptop**, phục vụ trình bày trong **Chương 4 – Kiểm thử & Đánh giá** của Báo cáo Đồ án 2.

---

## 1. Phân hệ Build PC (`PcBuilderServiceTests` — 27 Test Runs)

| Mã TC | Tên Test Method | Kịch bản kiểm thử | Kết quả mong đợi | Trạng thái |
|---|---|---|---|---|
| TC-PC-01 | `ValidateBuildFromMap_EmptyBuild_ReturnsEmptyStatus` | Chưa chọn linh kiện nào | `OverallStatus == "empty"`, `TotalPrice == 0` | Passed |
| TC-PC-02 | `ValidateBuildFromMap_IncompleteBuildWithoutErrors_ReturnsIncompleteStatus` | Chọn 2/6 linh kiện thiết yếu, không xung đột | `OverallStatus == "incomplete"`, 0 lỗi | Passed |
| TC-PC-03 | `ValidateBuildFromMap_SocketMismatch_ReturnsError` | CPU `LGA1700` + Mainboard `AM5` | `OverallStatus == "error"`, báo lỗi Socket | Passed |
| TC-PC-04 | `ValidateBuildFromMap_RamTypeMismatch_ReturnsError` | Mainboard `DDR4` + RAM `DDR5` | `OverallStatus == "error"`, báo lỗi chuẩn RAM | Passed |
| TC-PC-05 | `ValidateBuildFromMap_CaseMatxWithMainAtx_ReturnsError` | Case `mATX` + Mainboard `ATX` | `OverallStatus == "error"`, báo lỗi kích thước | Passed |
| TC-PC-06 | `ValidateBuildFromMap_CaseAtxWithMainMatx_IsCompatible` | Case `ATX` + Mainboard `mATX` (đủ 6 món) | `OverallStatus == "ok"`, 0 lỗi | Passed |
| TC-PC-07 | `CalculateRecommendedPsu_EnforcesSafetyFactorAndGpuMinimums` | Kiểm tra hệ số `1.45×`, tối thiểu `550W` (có GPU) & `650W` (CPU ≥ 105W + GPU) | Tính đúng `240W` / `550W` / `650W` | Passed |
| TC-PC-08 | `ValidateBuildFromMap_PsuLoadOver75Percent_TriggersWarningNotOk` | Chọn PSU `550W` cho cấu hình cần `650W` | `OverallStatus == "error"`, cảnh báo nguồn yếu | Passed |
| TC-PC-09 | `GetCompatibleComponentsAsync_PsuMatchesValidateLogic` | Danh sách chọn PSU trong Modal vs hàm Validate | `550W` bị đánh dấu không tương thích, `650W` hợp lệ | Passed |
| TC-PC-10 | `ValidateBuildFromMap_BottleneckOver30Points_TriggersWarning` | CPU `91đ` đi cùng GPU `45đ` (chênh `46đ`) | `OverallStatus == "warning"`, có cảnh báo Bottleneck | Passed |
| TC-PC-11 | `IsCpuWithoutIntegratedGraphics_RegexMatchesCorrectly` | Kiểm tra Regex `\b\d{4,5}K?F\b` (`12400F`, `7500F`, `13700KF` vs `5600`, `13700K`) | Khớp chính xác CPU không có iGPU | Passed |
| TC-PC-12 | `ValidateBuildFromMap_CpuWithoutIgpuAndNoVga_TriggersWarning` | CPU `i5-12400F` chưa chọn VGA | `OverallStatus == "warning"`, nhắc chọn thêm VGA | Passed |
| TC-PC-13 | `ValidateBuildFromMap_IntelLga1700WithAmdExpoRam_TriggersNotice` | CPU Intel `LGA1700` + RAM ghi `AMD EXPO` | `OverallStatus == "warning"`, lưu ý ưu tiên Intel XMP | Passed |
| TC-PC-14 | `AutoBuildPcAsync_30MillionItBuild_StaysUnderBudgetAndPicksSafePsu` | Auto-Build `30 triệu` ngành CNTT | Tổng tiền `<= 30tr`, PSU `>= 650W`, `OverallStatus == "ok"` | Passed |
| TC-PC-15 | `ValidateBuildFromMap_FullBalancedBuild_ReturnsOk` | Cấu hình đủ 7 linh kiện cân đối | `OverallStatus == "ok"`, 0 lỗi, 0 cảnh báo | Passed |
| TC-PC-16 | `AutoBuildPcAsync_LowGpuBudgetMajor_SkipsDedicatedGpuAndPicksIgpuCpu` | Ngành `BudgetGpuPct <= 5`, ngân sách `<= 15tr`, `logConsultation: false` | Không chọn VGA rời, chọn CPU có iGPU, không ghi log trùng | Passed |
| TC-PC-17 | `SaveBuildAsync_LongBuildNameAndNotes_TruncatesSafely` | Tên Build 220 ký tự, Ghi chú 650 ký tự | Cắt an toàn về `150` & `500` ký tự trước khi lưu | Passed |
| TC-PC-18 | `AutoBuildPcAsync_IntelLga1700_PrefersNonExpoRam` | Auto-Build có CPU Intel `LGA1700` cùng RAM DDR5 thường & RAM AMD EXPO | Tự động tránh RAM EXPO, đạt `OverallStatus == "ok"` (0 cảnh báo) | Passed |
| TC-PC-19 | `AutoBuildPcAsync_LowGpuPctAt20M_AvoidsBottleneckWarning` | Auto-Build ngành Kinh tế `20tr` (có CPU 78đ & VGA 45đ) | Tự cân đối CPU/VGA, `OverallStatus == "ok"`, `BottleneckMessage == null` | Passed |
| TC-PC-20..24 | `ExtractRamGb_ParsesKitAndSingleCapacityWithSafeFallback` (5 Cases) | Trích xuất dung lượng RAM dạng kit (`2x8GB`, `2x16GB`, `2 x 32GB`) & fallback | Trả về đúng `16 / 32 / 64` GB và fallback `16` GB an toàn | Passed |
| TC-PC-25 | `EvaluatePcSoftwareCompatibility_MissingCpuOrRam_ReturnsEmpty` | Bộ PC thiếu `RAM` hoặc thiếu `CPU` | Trả về danh sách rỗng, không lỗi null | Passed |
| TC-PC-26 | `EvaluatePcSoftwareCompatibility_OfficeIgpuBuild_SmoothOfficeNotRecommendedBlender` | Bộ PC Văn phòng dùng `Ryzen 5 5600G (iGPU)` + `16GB RAM` | `MS Office` = `Smooth`, `Blender` = `NotRecommended` (thiếu GPU rời) | Passed |
| TC-PC-27 | `EvaluatePcSoftwareCompatibility_CreatorRtx4060Build_SmoothBlenderAndPremiere` | Bộ PC Đồ họa `Ryzen 5 7500F + RTX 4060 + 32GB DDR5` | `Blender` & `Adobe Premiere Pro` đều đạt `Smooth` | Passed |

---

## 2. Phân hệ Tư vấn Laptop (`LaptopAdvisorServiceTests` — 30 Test Runs)

| Mã TC | Tên Test Method | Kịch bản kiểm thử | Kết quả mong đợi | Trạng thái |
|---|---|---|---|---|
| TC-LT-01..05 | `RecommendAsync_AllPriorities_NormalizeWeightsTo100` (5 Priorities) | Chuẩn hóa trọng số cho cả 5 chế độ ưu tiên | Tổng 6 trọng số `≈ 100%` (`99.5–100.5%`) | Passed |
| TC-LT-06 | `RecommendAsync_PriceScore_DecreasesLinearlyTowardMaxBudget` | Máy `13tr` vs `18tr` vs `23.5tr` trong khung `12–24tr` | `PriceScore` giảm tuyến tính (`>=90` → giữa → `<=35`) | Passed |
| TC-LT-07 | `EvaluateSoftwareCompatibility_Smooth_ReturnsGreenStatus` | Máy RTX 4060 + 16GB RAM chạy Blender | Trả về `Smooth` (`Chạy mượt`) | Passed |
| TC-LT-08 | `EvaluateSoftwareCompatibility_Basic_ReturnsYellowStatus` | Máy 8GB RAM chạy Photoshop | Trả về `Basic` (`Chạy cơ bản`) | Passed |
| TC-LT-09 | `EvaluateSoftwareCompatibility_InsufficientRam_ReturnsNotRecommended` | Máy 8GB RAM chạy Docker (Min 16GB) | Trả về `NotRecommended` (`Không khuyến nghị`) | Passed |
| TC-LT-10 | `EvaluateSoftwareCompatibility_MissingDedicatedGpu_ReturnsNotRecommended` | Máy không GPU rời chạy Revit | Trả về `NotRecommended` kèm lý do GPU rời | Passed |
| TC-LT-11 | `RecommendAsync_Ssd256GbUnderPerformance_ReceivesLowerScoreThan512Gb` | Cùng cấu hình nhưng SSD `256GB` vs `512GB` | Máy `256GB` bị trừ điểm thấp hơn `512GB` | Passed |
| TC-LT-12 | `RecommendAsync_Soldered8GbRam_IncludesWarningInCons` | Máy 8GB RAM hàn chết (`IsRamUpgradeable = false`) | Tự động xuất cảnh báo trong `Cons` | Passed |
| TC-LT-13 | `CalculateRamStorageScore_ReflectsTiersProperly` | Đánh giá `8GB/256GB` < `16GB/512GB` < `32GB/1TB` | Phân bậc chính xác, `32GB/1TB` đạt `100` | Passed |
| TC-LT-14 | `IsHighEndDisplay_ChecksNumericScoresInsteadOfStringMatching` | Kiểm tra theo `DisplayScore >= 88 && ColorGamutPercent >= 98` | Không bị đánh lừa bởi chữ `"OLED"` trong tên | Passed |
| TC-LT-15 | `RecommendAsync_PerformanceVsBudget_ChangesTop1Winner` | Đổi giữa `Performance` và `Budget` trên cùng dữ liệu | Top 1 đổi từ máy hiệu năng cao sang máy giá tối ưu | Passed |
| TC-LT-16 | `RecommendAsync_OverBudgetWithin10Percent_IncludedWithOverBudgetFlag` | Máy vượt trần `+7.5%` vs máy vượt `+50%` | Máy `+7.5%` được giữ (`IsOverBudget = true`), loại máy `+50%` | Passed |
| TC-LT-17 | `RecommendAsync_SavesConsultationLogRecord` | Gọi `RecommendAsync` có `UserId` | Ghi bản ghi `ConsultationLog` tương ứng vào DB | Passed |
| TC-LT-18 | `RecommendAsync_WhenLogConsultationFalse_DoesNotWriteLog` | Gọi `RecommendAsync` từ AI Chat (`LogConsultation = false`) | Trả về gợi ý nhưng không ghi trùng `ConsultationLog` | Passed |
| TC-LT-19 | `RecommendAsync_PortabilityWithDedicatedGpuSoftware_ReturnsTradeOffNote` | Chọn `Portability` + phần mềm cần GPU rời (Blender) | Sinh `TradeOffNote` giải thích đánh đổi thực tế (`Balanced` trả `null`) | Passed |
| TC-LT-20..24 | `FormatHelper_ToPriorityLabel_MapsAllPrioritiesToVietnamese` (5 Priorities) | Chuyển đổi 5 mã `Priority` sang tiếng Việt | Trả về đúng nhãn tiếng Việt chuẩn cho cả 5 tiêu chí | Passed |
| TC-LT-25..27 | `FormatHelper_ToConsultationTypeLabel_MapsAllTypesToVietnamese` (3 Types) | Chuyển đổi 3 mã `Type` sang tiếng Việt | Trả về `Tư vấn Laptop`, `Auto-Build PC`, `Build PC thủ công` | Passed |
| TC-LT-28 | `RecommendAsync_DifferentMajors_ReturnDistinctTop1Categories` | So sánh Top 1 giữa `Đồ họa`, `Kinh tế (Performance)`, `Văn phòng (Budget)` | Phân hóa rõ Creator 100% sRGB / Ultrabook CPU mạnh / Máy giá tốt | Passed |
| TC-LT-29 | `RecommendAsync_FivePrioritiesOnItMajor_ProduceAtLeastFourDistinctTop1` | 5 tiêu chí ưu tiên trên ngành `CNTT` (12–24tr) | Cho ra tối thiểu 4 mẫu Top 1 khác nhau | Passed |
| TC-LT-30 | `RecommendAsync_BalancedLaptopWithNoDrawbacks_ReturnsEmptyConsAndFormats1TbStorage` | Máy cân bằng 16GB / SSD 1024GB không có nhược điểm | `Cons` rỗng (không chèn fallback vào hộp vàng), `Pros` hiển thị `1 TB` | Passed |

---

## 3. Phân hệ Cẩm nang, So sánh PC, Tài khoản, Chat AI, Bảo mật & Quản trị (`GuideTests` + `IdentityAndStatusCodeTests` + `PcBuilderCompareAndAccountTests` + `AiChatServiceTests` + `FeedbackAndLikesTests` + `AdminUsersControllerTests` — 16 Tests)

| Mã TC | Tên Test Method | Kịch bản kiểm thử | Kết quả mong đợi | Trạng thái |
|---|---|---|---|---|
| TC-GD-01 | `GuideController_Index_ReturnsOnlyPublishedAndFiltersByCategoryAndQuery` | Danh sách `/Guide` gồm bài công khai + bài ẩn, lọc theo danh mục & từ khóa | Chỉ hiển thị `IsPublished == true`, tách đúng Từ điển & Bài viết, lọc chính xác | Passed |
| TC-GD-02 | `GuideController_Details_UnpublishedGuideReturnsNotFoundAndPublishedIncrementsViews` | Mở bài ẩn (`IsPublished == false`) vs bài công khai tại `/Guide/Details/{slug}` | Bài ẩn trả `NotFoundResult`; bài công khai tăng `ViewCount` (+1) | Passed |
| TC-GD-03 | `GuideContentHelper_FormatSafeHtml_EncodesScriptAndFormatsMarkdownSafely` | Nội dung chứa `<script>`, `<img onerror>`, `##`, `-`, `**` | Encode an toàn thẻ độc hại chống XSS, render đúng `<h5>`, `<ul>`, `<strong>` | Passed |
| TC-GD-04 | `GuideContentHelper_ToSlug_NormalizesVietnameseCorrectly` | Sinh slug từ tiêu đề tiếng Việt có dấu & chữ `Đ/đ` | Chuẩn hóa chính xác thành slug ASCII gọn gàng | Passed |
| TC-CP-01 | `Compare_PrivateBuildOfAnotherUser_IsNeverExposed_AntiIdor` | User A cố truyền `?codes=PUB00001,PRIV000B` (cấu hình riêng tư của User B) | Tuyệt đối không lộ `PRIV000B` ở cả danh sách chọn lẫn kết quả so sánh | Passed |
| TC-CP-02 | `Compare_SameBuildSelectedTwice_HandlesValueScoreSafelyWithoutDivideByZero` | Chọn trùng 2 mã cấu hình giống hệt nhau trên `/PcBuilder/Compare` | Gắn cờ `IsSameBuildSelected = true`, tính `ValueScore = 80` không chia cho 0 | Passed |
| TC-AC-01 | `AccountController_UpdateProfile_ValidAndEmptyFullName_WorksAndSetsSecurityTab` | Cập nhật Họ tên trống vs hợp lệ trên Tab `Tài khoản & Bảo mật` | Bỏ trống báo lỗi & giữ nguyên tên cũ; hợp lệ lưu tên mới và giữ Tab `security` | Passed |
| TC-AI-01 | `AskAsync_FallbackBranches_DoNotWriteConsultationLogs` | Gọi cả 3 nhánh Chat AI (Laptop, Build PC, So sánh Laptop vs PC) | Không ghi trùng bản ghi rác vào `ConsultationLogs` | Passed |
| TC-AI-02 | `AskAsync_OverBudgetNote_OnlyShownWhenBudgetSpecifiedOrExceeded` | Hỏi `8GB RAM chạy Docker` (không nêu ngân sách) vs hỏi `CNTT 15tr` | Không báo nhầm vượt trần khi không có ngân sách; ghi rõ số tiền chênh khi vượt `15tr` | Passed |
| TC-FB-01 | `SavedBuildLike_EnforcesSingleLikePerUserPerBuild` | Lưu lượt thích vào `SavedBuildLikes` theo khóa ghép `(UserId, SavedBuildId)` | Ghi nhận đúng 1 lượt thích duy nhất cho mỗi tài khoản | Passed |
| TC-FB-02 | `RecommendationFeedback_SavesHelpfulAndComment` | Lưu đánh giá 👍/👎 vào `RecommendationFeedbacks` | Lưu đầy đủ `FeatureType`, `IsHelpful`, `Comment` | Passed |
| TC-AD-01 | `Edit_WeakPassword_DoesNotSavePartialChanges` | Admin đổi Họ tên + nhập mật khẩu yếu `"123"` ở `Users/Edit` | Trả `ModelState` lỗi, Họ tên trong DB không bị lưu dở dang | Passed |
| TC-GD-05 | `GuideController_Index_UnaccentedVietnameseQuery_MatchesAccentedGuides` | Tìm kiếm không dấu `"nguon"` và `"doc ma"` trên `/Guide` | Khớp chính xác bài chứa `"nguồn"` và `"Đọc mã"` | Passed |
| TC-GD-06 | `GuideContentHelper_FormatSafeHtml_ParsesBoldAndItalicWithoutBreakingMultiplicationOrXss` | Nội dung chứa `**65W * 1.45**`, `*in nghiêng*`, `100 * 2`, `<script>` | Parse `<strong>` & `<em>` đúng, giữ nguyên phép nhân `*`, encode `<script>` | Passed |
| TC-AU-01 | `VietnameseIdentityErrorDescriber_ReturnsVietnameseMessages` | Kiểm tra `DuplicateEmail`, `DuplicateUserName`, `PasswordTooShort`, `PasswordRequiresNonAlphanumeric` | Trả về thông báo lỗi tiếng Việt tự nhiên, không còn tiếng Anh mặc định | Passed |
| TC-AU-02 | `HomeController_StatusCodePage_ReturnsJsonForApiAndAjax_ReturnsViewForHtml` | ReExecute 404 cho `/PcBuilder/ToggleLike`, request `XMLHttpRequest` và HTML `/khong-ton-tai` | API/AJAX trả `JsonResult` HTTP `404`; HTML trả View `NotFound.cshtml` | Passed |

---

**Kết quả thực thi lệnh `dotnet test TuVanPcLaptop.sln`:** **73/73 Passed (0 Failed, 0 Skipped, 0 Warnings)**.
