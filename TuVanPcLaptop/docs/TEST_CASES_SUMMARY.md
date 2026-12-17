# Bảng Tổng hợp Kiểm thử Đơn vị (xUnit Unit Tests — `TuVanPcLaptop.Tests`)

Tài liệu này tổng hợp **47 ca kiểm thử (Test Cases)** sử dụng **xUnit** và **EntityFrameworkCore.InMemory** trên 2 dịch vụ nghiệp vụ cốt lõi, quản trị tài khoản và các bảng tương tác của hệ thống **TuVanPcLaptop**, phục vụ trình bày trong **Chương 4 – Kiểm thử & Đánh giá** của Báo cáo Đồ án 2.

---

## 1. Phân hệ Build PC (`PcBuilderServiceTests` — 17 Tests)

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

---

## 2. Phân hệ Tư vấn Laptop (`LaptopAdvisorServiceTests` — 27 Test Runs)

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

---

## 3. Phân hệ Tương tác & Quản trị (`FeedbackAndLikesTests` + `AdminUsersControllerTests` — 3 Tests)

| Mã TC | Tên Test Method | Kịch bản kiểm thử | Kết quả mong đợi | Trạng thái |
|---|---|---|---|---|
| TC-FB-01 | `SavedBuildLike_EnforcesSingleLikePerUserPerBuild` | Lưu lượt thích vào `SavedBuildLikes` theo khóa ghép `(UserId, SavedBuildId)` | Ghi nhận đúng 1 lượt thích duy nhất cho mỗi tài khoản | Passed |
| TC-FB-02 | `RecommendationFeedback_SavesHelpfulAndComment` | Lưu đánh giá 👍/👎 vào `RecommendationFeedbacks` | Lưu đầy đủ `FeatureType`, `IsHelpful`, `Comment` | Passed |
| TC-AD-01 | `Edit_WeakPassword_DoesNotSavePartialChanges` | Admin đổi Họ tên + nhập mật khẩu yếu `"123"` ở `Users/Edit` | Trả `ModelState` lỗi, Họ tên trong DB không bị lưu dở dang | Passed |

---

**Kết quả thực thi lệnh `dotnet test TuVanPcLaptop.sln`:** **47/47 Passed (0 Failed, 0 Skipped, 0 Warnings)**.
