# Báo cáo Tổng Kiểm thử Toàn diện (Full-Project QA & Security Audit) — `TuVanPcLaptop`

**Ngày kiểm thử:** 18/12/2026  
**Phạm vi:** Backend (.NET 10), Database (`TuVanPcLaptopDB` & `Database/TuVanPcLaptop.sql`), Frontend (Light Mode, Dark Mode, Mobile 375px), Bảo mật OWASP & Vệ sinh Git.  
**Trạng thái:** Chỉ kiểm thử & báo cáo lỗi (chưa chỉnh sửa mã nguồn).

---

## 1. Tóm tắt Kết quả theo 4 Nhóm

### ✅ Các hạng mục đã Đạt 100%
- **Biên dịch & Unit Test:** `dotnet build TuVanPcLaptop.sln --no-restore` đạt **0 Errors, 0 Warnings**; `dotnet test TuVanPcLaptop.sln --no-build` đạt **43/43 Passed** (0 Failed, 0 Skipped), khớp 100% với `README.md` (43/43) và `docs/TEST_CASES_SUMMARY.md` (43 ca kiểm thử).
- **Tài nguyên Offline 100%:** Quét toàn bộ `.cshtml` trong `Views/` và `Areas/` có **0** link CDN ngoài (`cdn.jsdelivr.net`, `fonts.googleapis.com`, `unpkg.com`...). Toàn bộ font, Bootstrap 5, Bootstrap Icons, Chart.js đều nạp cục bộ từ `wwwroot/lib/`.
- **Toàn vẹn ảnh trên DB đang chạy (`TuVanPcLaptopDB`):** Kiểm tra 94/94 đường dẫn `ImageUrl` (28 Laptop + 66 Linh kiện PC) — 100% file tồn tại trong `wwwroot/`, dung lượng > 2KB (với ảnh raster), đúng magic bytes & JPEG EOI (`FFD9`), không có PSU nào trỏ nhầm sang ảnh Mainboard trong DB đang chạy. Kiểm tra `document.images` trên trình duyệt ở các trang chính đạt **0 ảnh vỡ**.
- **Trang chủ (`/`):** Mini-Quiz 30 giây hoạt động đúng cả 2 nhánh (ra Laptop & ra PC), 4 Laptop nổi bật đều thuộc phân khúc sinh viên (`14.990.000 – 21.990.000 đ`), hiển thị đúng ngày cập nhật giá (`18/12/2026`) và trạng thái DB thật (`CSDL sẵn sàng`); menu & thẻ Quản trị ẩn hoàn toàn với Khách và User thường.
- **Tư vấn Laptop (`/Laptop/Advisor`), Chi tiết (`/Laptop/Details/1`) & So sánh (`/Laptop/Compare`):**
  - Form 3 bước gọn gàng, khối 12 phần mềm thu gọn mặc định đóng và tự động cập nhật số lượng khi đổi ngành (`CNTT: 4`, `Đồ họa: 4`, `Văn phòng: 1`).
  - Cả 5 Tiêu chí ưu tiên (CNTT `12–24tr`) trả về Top 1 khác nhau và hợp lý:
    1. *Cân bằng chuẩn ngành:* `Acer Swift Go 14 AI SFG14-73` (`18.990.000 đ`, **Rất phù hợp • 83%**)
    2. *Hiệu năng tối đa:* `Lenovo LOQ 15ARP9` (`24.990.000 đ`, **Rất phù hợp • 91%**)
    3. *Mỏng nhẹ & Pin trâu:* `HP Pavilion Aero 13-be2098AU` (`17.990.000 đ`, **Rất phù hợp • 91%**)
    4. *Màn hình chuẩn màu:* `Asus Zenbook 14 OLED UX3405MA` (`22.490.000 đ`, **Rất phù hợp • 94%**)
    5. *Tiết kiệm chi phí:* `Asus Vivobook 15 OLED A1505VA` (`14.990.000 đ`, **Rất phù hợp • 81%**)
  - Trường hợp xung đột (*Đồ họa + Mỏng nhẹ & Pin trâu*) hiển thị đúng `TradeOffNote`.
  - Đầy đủ nhãn phân hạng (`Rất phù hợp / Phù hợp / Tạm được`), 6 thanh điểm, Modal `Xem cách tính điểm`, 2 khung tách biệt `Vì sao hợp với bạn` / `Cần lưu ý để tránh mua nhầm`, nút `Lưu máy`, nút 👍/👎 Feedback (`HTTP 200`), 12 badge phần mềm trên `Details/1`, Radar Chart.js & quy tắc không tô xanh ô hòa 3 bên trên `Compare`.
- **Build PC (`/PcBuilder/Index`, `/PcBuilder/Share`, `/PcBuilder/Community`):**
  - Trạng thái rỗng (`0 đ`, `Chưa có linh kiện`), nút đổi `"Chọn"` ↔ `"Đổi"`.
  - Auto-Build CNTT `20tr` (`19.690.000 đ`, PSU `650W`, tải `36.2%`), CNTT `30tr` (`29.230.000 đ`, PSU `750W`, tải `47.6% <= 75%`), Văn phòng `13tr` (`11.100.000 đ`, CPU `Ryzen 5 5600G` có iGPU, `VGA = null`).
  - Cảnh báo Đỏ/Vàng & viền `.conflict` trên Pixel Visualizer hoạt động chính xác cho lỗi Socket, RAM DDR4/DDR5, nguồn PSU yếu và Bottleneck (`>= 30đ`).
  - Community lọc tốt, bấm `"Thích"` khi chưa đăng nhập trả `401` & chuyển sang Đăng nhập, `"Nhân bản & Tùy chỉnh"` nạp đúng cấu hình.
- **AI Chat (`POST /AiChat/Ask`):** Cả 3 Quick Prompts trả `HTTP 200` (không lỗi CSRF 400), link sản phẩm thật, nhãn `Trợ lý Tư vấn (Chế độ Cục bộ)`, và kiểm chứng SQL Server `ConsultationLogs` trước/sau (`62 -> 68` đúng 6 lượt Advisor, **0 log trùng** từ 3 câu chat AI).
- **Phân quyền & Bảo mật & Git:**
  - User thường truy cập `/Admin/Dashboard` bị chặn về `/Account/AccessDenied`.
  - Admin không thể tự khóa chính mình trên `/Admin/Users`.
  - HTTP Security Headers đầy đủ: `X-Content-Type-Options: nosniff`, `X-Frame-Options: DENY`, `Referrer-Policy: strict-origin-when-cross-origin`, Cookie `httponly; samesite=strict`.
  - `appsettings.json` có `"ApiKey": ""` và `"SeedDemoAccounts": false`; `git ls-files` có **0** file rò rỉ (`App_Data`, `DataProtectionKeys`, `.agent`, `scripts/`, `bin/`, `obj/`).
- **Dark Mode (Desktop `1366x800`):** 0 mảng trắng lạc quẻ, khung ảnh `#e5e7eb` sạch sẽ, Chart.js trên `/Laptop/Compare` và `/Admin/Dashboard` đổi màu nhãn/lưới sáng dễ đọc, AI Chat tương phản tốt.

---

### 🔴 Lỗi Nghiêm trọng (Cần ưu tiên sửa ngay)

1. **`Database/TuVanPcLaptop.sql` (Dòng `476–546`, Batch 37) — Lỗi cú pháp SQL & Sai dữ liệu ảnh khi cài mới từ đĩa CD:**
   - Khi chạy kiểm tra cú pháp (`SET NOEXEC ON`) trên SQL Server, Batch 37 báo lỗi **`Msg 102, Level 15, State 1, Incorrect syntax near 'f'`**.
   - Nguyên nhân: Lệnh `INSERT INTO dbo.PcComponents` khai báo **12 cột** nhưng có **63 dòng** (`L476–L546`) bị nhân đôi cột `ImageUrl` thành **13 giá trị**; riêng dòng `478` (`Intel Core i5-13400F`) bị chèn đứt giữa chuỗi `SpecsSummary` (`N'10 nhân 16 luồng (6P+4E, N'/images/...), đa nhiệm mượt'`).
   - Ngoài ra, các dòng PSU (`L526–L532`) và SSD/VGA trong `TuVanPcLaptop.sql` vẫn còn chứa `/images/components/mainboard-asus-prime-h610m-k-d4.jpg` ở cột thứ 12 trước khi nhân đôi. *(Lưu ý: DB đang chạy đã được vá qua các script cập nhật, nhưng file cài mới `TuVanPcLaptop.sql` để nộp đĩa CD sẽ **không chạy được** nếu không sửa lại Batch 37.)*

2. **Lỗi mã hóa chữ tiếng Việt (UTF-8 Mojibake) trong `TuVanPcLaptopDB` cho 2 CPU mới (`Intel Core i3-12100` & `AMD Ryzen 5 5600G`):**
   - Khi `sqlcmd` chạy `Database/Fix_FinalEdgeCases.sql` mà thiếu cờ `-f 65001`, dữ liệu lưu vào bảng `PcComponents` (`Id = 65, 66`) bị lỗi font UTF-8 hiển thị trực tiếp trên `/PcBuilder`: `AMD Ryzen 5 5600G (cÃ³ iGPU Radeon Vega 7)` và `6 nhÃ¢n 12 luá»“ng, cÃ³ iGPU Radeon Vega 7 cháº¡y tá»‘t vÄƒn phÃ²ng`.

---

### 🟠 Lỗi Trung bình (Hiển thị, Responsive 375px & Layout Admin)

1. **Tràn ngang Mobile `375px` trên `/Laptop/Advisor` (`TuVanPcLaptop/Views/Laptop/Advisor.cshtml` dòng `136`):**
   - Nút `#btnSubmitAdvisor` (`Phân tích & Gợi ý Top 5 Laptop`) có class `btn-lg px-5 text-nowrap` khiến độ rộng nút vươn tới `right = 412px > 375px`, gây tràn ngang và xuất hiện thanh cuộn ngang ở cả Light Mode lẫn Dark Mode trên màn hình `375x812`.
2. **Tràn ngang nhẹ trên `/Admin/Laptops` ở `1366x800` (`TuVanPcLaptop/Areas/Admin/Views/Laptops/Index.cshtml` dòng `6–24`, `27–61`):**
   - Bảng quản lý Laptop (và thanh lọc + nút `+ Thêm Laptop`) hơi tràn mép phải ở viewport `1366x800`, làm mép phải nút `+ Thêm Laptop` và nút `Xóa` bị cắt nhẹ.
3. **Chưa có chức năng `Users/Edit` (đổi mật khẩu/quyền) trong `Areas/Admin/Controllers/UsersController.cs`:**
   - `/Admin/Users` hiện chỉ có `Index` và `ToggleLock`; route `/Admin/Users/Edit/...` trả về `404` (không có action đổi mật khẩu Admin cho user). *(Ghi nhận trung thực theo kết quả kiểm thử hạng mục 4 — nếu đề tài không yêu cầu chức năng Sửa user thì chỉ cần giữ nguyên, còn nếu cần kiểm thử đổi mật khẩu yếu ở `Users/Edit` thì hiện chưa có action này.)*

---

### 🟡 Góp ý Nhỏ (Không ảnh hưởng nghiệp vụ)

1. **1 thẻ `<img src="">` ẩn ở DOM Trang chủ (`/`):** Trình duyệt ghi nhận 1 thẻ `img` ẩn (`visible = false`, `src = ""`); cần kiểm tra xem từ markup hoặc thành phần UI nào nếu muốn loại bỏ hoàn toàn `img[src=""]`.
2. **Nhãn phân hệ tiếng Anh ở Tab 3 `/Account/Profile` (`Views/Account/Profile.cshtml` dòng `212`):** Cột thời gian vẫn hiện badge gốc `LaptopAdvisor` / `AutoBuildPC` / `ManualBuildPC` (trong khi `Priority` đã Việt hóa hoàn toàn).
3. **Thẻ `<select>` dài trên `/Laptop/Compare` ở `375px` (`Views/Laptop/Compare.cshtml` dòng `31`):** Tên máy + giá quá dài hơi chạm vào mũi tên phải của `<select>` ở `375px`.
4. **Huy hiệu ở `/Account/Profile` khi đăng nhập bằng Admin (`Views/Account/Profile.cshtml` dòng `12`):** Hiển thị chữ tĩnh `"Tài khoản Sinh viên"` dù đang xem bằng tài khoản `admin@studytech.vn`.
5. **Nút badge giá dài trong khung Chat AI (`wwwroot/css/site.css` `.ai-link-badge`):** Giá `21.490.000 đ` bên trong chip gợi ý bị xuống thành 2 dòng nhỏ, có thể thêm `white-space: nowrap` để gọn hơn.

---

## 2. Trạng thái sau khi sửa (Re-Audit Passed: 0 🔴, 0 🟠)

- **🔴 #1 (`Database/TuVanPcLaptop.sql`):** Đã sửa sạch toàn bộ 63 dòng `INSERT INTO dbo.PcComponents` (đúng 12 cột/giá trị, sửa dòng `i5-13400F`, xóa sạch ảnh `mainboard` trên PSU/SSD/VGA, bổ sung 2 CPU iGPU, lưu chuẩn **UTF-8 with BOM**). Đã kiểm chứng `SET NOEXEC ON` (**41 batches, 0 lỗi**) và chạy thực tế thành công trên DB tạm `TuVanPcLaptopDB_QaTmp` (`Majors=5, Softwares=12, Laptops=28, PcComponents=66, PsuWrongImg=0`).
- **🔴 #2 (`TuVanPcLaptopDB` UTF-8 Mojibake `Id = 65, 66`):** Đã chạy `UPDATE` bằng `sqlcmd -f 65001` (`UNICODE = 243` cho `'ó'`); kiểm chứng trên `/PcBuilder` Auto-Build Văn phòng `13tr` hiển thị chuẩn `AMD Ryzen 5 5600G (có iGPU Radeon Vega 7)`.
- **🟠 #1 (`/Laptop/Advisor` 375px):** Đã đổi `#btnSubmitAdvisor` sang `px-3 px-md-5 w-100 w-md-auto`; kiểm chứng ở `375x812` (Light & Dark) đạt **0 tràn ngang**.
- **🟠 #2 (`/Admin/Laptops` 1366x800):** Đã thêm `min-w-0` vào `_AdminLayout.cshtml` và gọn thanh lọc; kiểm chứng nút `+ Thêm Laptop` và `Xóa` nằm gọn trong khung `1366px`, không cắt mép.
- **🟠 #3 (`Areas/Admin/Controllers/UsersController.cs`):** Đã bổ sung `Create`, `Edit` (kiểm tra `PasswordValidators` **trước** khi cập nhật DB để chống lưu dở dang, chặn tự hạ quyền), `Delete` (chặn tự xóa, gỡ `UserId` ở `RecommendationFeedbacks`/`SavedBuilds`/`ConsultationLogs`). Đã kiểm chứng trên trình duyệt và unit test `Edit_WeakPassword_DoesNotSavePartialChanges`.
- **🟡 #1, #2, #3:** Trang chủ có 0 `<img src="">` trong markup; `Profile` & `Admin/Dashboard` Việt hóa hoàn toàn phân hệ (`Tư vấn Laptop`, `Auto-Build PC`, `Build PC thủ công`) và hiện `"Quản trị viên"` khi Admin đăng nhập; `.ai-link-badge` hiển thị 1 dòng, `.form-select` tăng `padding-right: 2.5rem`.
- **Build & Unit Test cuối:** `dotnet build TuVanPcLaptop.sln` đạt **0 errors, 0 warnings**; `dotnet test TuVanPcLaptop.sln` đạt **47/47 Passed** (đã đồng bộ vào `README.md` và `docs/TEST_CASES_SUMMARY.md`).
