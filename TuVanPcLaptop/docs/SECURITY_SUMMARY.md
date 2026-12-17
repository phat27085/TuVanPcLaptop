# Tóm tắt Cơ chế Bảo mật Hệ thống TuVanPcLaptop (Chuẩn OWASP)

Tài liệu này tổng hợp các biện pháp bảo mật đã được cài đặt và kiểm thử trên ứng dụng **TuVanPcLaptop** (ASP.NET Core MVC .NET 10 + EF Core + ASP.NET Core Identity + SQL Server), phục vụ trình bày trong **Chương 3 – Thiết kế & Cài đặt Bảo mật** của Báo cáo Đồ án 2.

---

## 1. Xác thực & Phòng chống Tấn công Dò mật khẩu (Authentication & Brute-Force)
- **Chính sách mật khẩu mạnh (`Program.cs` & `AccountViewModels.cs`):** Bắt buộc độ dài tối thiểu **8 ký tự** (đồng bộ cả Server Identity lẫn DataAnnotations `MinimumLength = 8` trên `RegisterViewModel`), bao gồm chữ hoa (`A–Z`), chữ thường (`a–z`), chữ số (`0–9`) và ký tự đặc biệt (`!@#$%...`).
- **Account Lockout & Quản lý Seed Demo:** Bật `lockoutOnFailure: true` tại `AccountController.Login`. Nếu nhập sai mật khẩu quá **5 lần liên tiếp**, tài khoản tự động bị khóa trong **5 phút** (`AllowedForNewUsers = true`). Hai tài khoản Demo (`admin@studytech.vn`, `sinhvien@studytech.vn`) chỉ được seed tự động trong môi trường `Development` hoặc khi bật cờ `SeedDemoAccounts = true`.
- **Bảo vệ Session Cookie:** Cấu hình `HttpOnly = true` (chống đọc cookie qua JavaScript/XSS), `SameSite = SameSiteMode.Lax` (giảm thiểu CSRF liên trang) và `SecurePolicy = CookieSecurePolicy.Always` kết hợp `app.UseHttpsRedirection()` (chỉ truyền cookie qua kênh mã hóa HTTPS).

## 2. Phân quyền & Chống Leo thang Đặc quyền / IDOR (Authorization & Anti-IDOR)
- **Phân quyền theo Role (RBAC):** Sử dụng 2 vai trò `Admin` và `User` qua ASP.NET Core Identity. Toàn bộ các Controller trong khu vực quản trị (`Areas/Admin`) đều kế thừa `AdminBaseController` gắn `[Authorize(Roles = "Admin")]`.
- **Chống IDOR (Insecure Direct Object Reference):** Mọi thao tác xem chi tiết lịch sử tư vấn, sửa ghi chú cá nhân (`UpdateFavoriteNote`), xóa cấu hình đã lưu (`DeleteSavedBuild`) hay xóa lịch sử (`DeleteConsultationLog`) đều kiểm tra điều kiện sở hữu `x.UserId == currentUserId` trước khi thao tác trên CSDL.
- **Quản lý Tài khoản Admin (`Areas/Admin/Users`):** Hỗ trợ khóa/mở khóa tài khoản người dùng với cơ chế chặn Admin tự khóa chính mình (`id == currentUserId`).

## 3. Chống Tấn công CSRF & XSS (Cross-Site Request Forgery & Cross-Site Scripting)
- **Global CSRF Protection:** Inject `IAntiforgery` trong `_Layout.cshtml` để sinh thẻ `<meta name="csrf-token" ... />` trên mọi trang. Toàn bộ các action thay đổi dữ liệu (`POST/PUT/DELETE`, bao gồm tất cả AJAX endpoints: `/AiChat/Ask`, `/PcBuilder/GetComponents`, `/PcBuilder/Validate`, `/PcBuilder/AutoBuild`, `/PcBuilder/ResolveBuild`, `/PcBuilder/SaveBuild`, `/PcBuilder/ToggleLike`, `/Laptop/ToggleFavorite`, `/Account/UpdateFavoriteNote`, Admin CRUD) đều gắn `[ValidateAntiForgeryToken]` và xác thực header `RequestVerificationToken` từ JavaScript.
- **Chống Stored/Reflected XSS:** Razor View tự động HTML-encode biểu thức `@(...)`; toàn bộ hàm render động trong JavaScript (`ai-chat.js`, `pc-builder.js`, `site.js`) đều sử dụng `escapeHtml()` hoặc `.textContent` trước khi chèn dữ liệu người dùng nhập (`PersonalNote`, `BuildName`, tin nhắn Chat AI) vào DOM.

## 4. Giới hạn Tần suất & Security Headers (Rate Limiting & HTTP Hardening)
- **Rate Limiting (.NET 10 Built-in):**
  - `POST /AiChat/Ask`: tối đa **15 requests/phút/IP** (`AiChatLimit`), kết hợp giới hạn độ dài tin nhắn tối đa **500 ký tự** ở cả Client & Server.
  - `POST /Account/Login`: tối đa **10 requests/phút/IP** (`LoginLimit`).
  - `POST /PcBuilder/AutoBuild`: tối đa **20 requests/phút/IP** (`AutoBuildLimit`).
  - Vượt ngưỡng trả về mã **HTTP 429 (Too Many Requests)** kèm thông báo tiếng Việt.
- **Security Headers Middleware:** Gắn tự động cho mọi phản hồi HTTP:
  - `X-Content-Type-Options: nosniff` (chống MIME-type sniffing)
  - `X-Frame-Options: DENY` (chống Clickjacking nhúng iframe)
  - `Referrer-Policy: strict-origin-when-cross-origin` (bảo vệ thông tin URL khi điều hướng ngoài)

## 5. Tải lên Tệp An toàn & Bảo vệ Bí mật (Safe File Upload & Secret Management)
- **Upload ảnh Admin (`Helpers/ImageUploadHelper.cs`):** Kiểm tra chặt chẽ phần mở rộng (`.jpg`, `.jpeg`, `.png`, `.webp`), giới hạn dung lượng `<= 2MB`, và kiểm tra **Magic Bytes** thực tế của tệp (chống giả mạo file thực thi `.exe`/`.aspx` đổi đuôi), đồng thời đổi tên file theo slug + GUID ngẫu nhiên.
- **Bảo vệ API Key & SQL Injection:** `appsettings.json` không lưu khóa API thật (`"ApiKey": ""`), ưu tiên đọc từ **Environment Variables / User Secrets**; toàn bộ truy vấn CSDL sử dụng **Entity Framework Core LINQ (Parameterized Queries)** loại bỏ nguy cơ SQL Injection.
- **Bảo vệ Khóa mã hóa DataProtection:** Thư mục `**/App_Data/` và `**/DataProtectionKeys/` được loại trừ tuyệt đối trong `.gitignore` ở mọi cấp thư mục để khóa XML mã hóa Cookie / Anti-Forgery Token không bao giờ bị đẩy lên Git công khai.
