# TuVanPcLaptop — Hệ thống Tư vấn Laptop & Build PC Trực quan cho Sinh viên

Ứng dụng web **ASP.NET Core MVC (.NET 10)** kết hợp **Entity Framework Core**, **ASP.NET Core Identity**, **Microsoft SQL Server**, **Chart.js** và **khung mô phỏng lắp ráp PC trực quan (SVG)** giúp người dùng chọn đúng Laptop theo ngành học, kiểm tra tương thích 12 phần mềm cho cả Laptop & PC, xây dựng và so sánh 2 cấu hình PC chuẩn PCPartPicker, tra cứu Cẩm nang phần cứng, tra giá thị trường trung lập và hỏi đáp với Trợ lý Pixel AI.

---

## 1. Yêu cầu môi trường
- **.NET 10 SDK** (**Visual Studio 2026** hoặc `dotnet` CLI — target `.NET 10` yêu cầu Visual Studio 2026)
- **Microsoft SQL Server** (`localhost` hoặc `.\SQLEXPRESS`) + **SSMS**

---

## 2. Hướng dẫn Cài đặt Cơ sở dữ liệu (SSMS)
Mở **SQL Server Management Studio (SSMS)** và chạy script trong thư mục `Database/`:
1. **Cài mới từ đầu (Khuyên dùng):** Chỉ cần chạy duy nhất file `Database/TuVanPcLaptop.sql` (chuẩn mã hóa **UTF-8 with BOM** để mở trên SSMS không lỗi font tiếng Việt) — Tạo DB `TuVanPcLaptopDB`, toàn bộ **12 bảng chuẩn hóa** (`Majors`, `Softwares`, `MajorSoftwares`, `Laptops`, `PcComponents`, `SavedBuilds`, `SavedBuildItems`, `SavedBuildLikes`, `FavoriteLaptops`, `ConsultationLogs`, `RecommendationFeedbacks`, `Guides` + 7 bảng ASP.NET Identity), dữ liệu 5 ngành học, 12 phần mềm, *28 mẫu Laptop & 66 linh kiện PC (100% ảnh sản phẩm thực tế lưu cục bộ, kèm ảnh dự phòng nội bộ)*, 5 bộ PC cộng đồng mẫu và 12 nội dung Cẩm nang & Từ điển phần cứng.
2. **Nâng cấp từ DB cũ (tùy chọn):** Các file patch lịch sử đã được gom gọn trong `Database/Archive/`, chạy bổ sung theo thứ tự:
   - `Database/Archive/Update_UserHistory.sql`
   - `Database/Archive/Update_RealImages.sql`
   - `Database/Archive/Fix_SoftwareThresholds.sql`
   - `Database/Archive/Update_CommunityBuilds.sql`
   - `Database/Archive/Update_FinalSprint.sql`
   - `Database/Archive/Fix_BrokenImages.sql`
   - `Database/Archive/Fix_FinalEdgeCases.sql`
   - `Database/Archive/Update_Guides.sql`
   - `Database/Archive/Fix_RealComponentImages.sql`

> **Đổi chuỗi kết nối:** Mở `TuVanPcLaptop/appsettings.json` và chỉnh `ConnectionStrings:DefaultConnection` (mặc định `Server=localhost;Database=TuVanPcLaptopDB;Trusted_Connection=True;TrustServerCertificate=True;...`). Nếu máy bạn dùng SQL Express theo tên instance, đổi `Server=localhost` thành `Server=.\SQLEXPRESS`.

---

## 3. Cấu hình Trợ lý Pixel AI (User Secrets — Tùy chọn)
Mặc định khi chưa cấu hình `ApiKey`, Trợ lý Pixel tự động tra cứu trực tiếp trên SQL Server (hoạt động ổn định kể cả khi demo offline không có mạng). Để bật kết nối Gemini AI trực tuyến mà **không lưu khóa bí mật vào Git**:

```powershell
cd TuVanPcLaptop
dotnet user-secrets init
dotnet user-secrets set "GeminiAi:ApiKey" "YOUR_GEMINI_API_KEY"
```

Hoặc đặt biến môi trường `GeminiAi__ApiKey`.

---

## 4. Tài khoản Demo phục vụ Kiểm thử & Chấm Đồ án
Trong môi trường `Development` (`SeedDemoAccounts = true` tại `appsettings.Development.json`), hệ thống tự động tạo sẵn 2 tài khoản Demo:
- **Admin Demo:** `admin@studytech.vn` / `Admin@123`
- **Người dùng Demo:** `sinhvien@studytech.vn` / `User@123`

*(Ở môi trường `Production` / bản `Publish`, `SeedDemoAccounts` mặc định là `false` trong `appsettings.json` để đảm bảo an toàn; nếu cần tạo sẵn 2 tài khoản Demo hãy đặt `SeedDemoAccounts = true` hoặc tạo tài khoản mới qua trang **Đăng ký**.)*

---

## 5. Chạy Ứng dụng & Bộ Unit Test (xUnit)
```powershell
# Build toàn bộ Solution
dotnet build TuVanPcLaptop.sln

# Chạy toàn bộ 73/73 Unit Tests (PcBuilderService, PC Compare Anti-IDOR, LaptopAdvisorService, AiChatService, Guide, Identity/StatusCode, Account & Admin Users)
dotnet test TuVanPcLaptop.sln

# Chạy ứng dụng web (bắt buộc HTTPS vì Cookie cấu hình SecurePolicy.Always)
dotnet run --project TuVanPcLaptop/TuVanPcLaptop.csproj --launch-profile https
```

Sau khi chạy, mở trình duyệt tại **`https://localhost:7180`** (bắt buộc dùng HTTPS để Cookie đăng nhập & CSRF token hoạt động ổn định).

---

## 6. Tài liệu đính kèm Báo cáo Đồ án 2
- **Chương 3 (Bảo mật OWASP):** `TuVanPcLaptop/docs/SECURITY_SUMMARY.md`
- **Chương 4 (Kiểm thử Unit Test):** `TuVanPcLaptop/docs/TEST_CASES_SUMMARY.md`

---

## 7. Tác giả
Nguyễn Trần Tấn Phát — [@phat27085](https://github.com/phat27085)
