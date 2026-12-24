-- ============================================================================
-- UPDATE SCRIPT: Bổ sung bảng Guides (Cẩm nang & Từ điển Phần cứng) + 12 bài seed
-- An toàn chạy lại nhiều lần (Idempotent) trên SSMS — Chuẩn UTF-8 with BOM
-- ============================================================================
USE [TuVanPcLaptopDB];
GO

IF OBJECT_ID(N'dbo.Guides', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Guides (
        Id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        Title NVARCHAR(180) NOT NULL,
        Slug NVARCHAR(180) NOT NULL,
        Category NVARCHAR(50) NOT NULL,
        Summary NVARCHAR(350) NOT NULL,
        Content NVARCHAR(MAX) NOT NULL,
        IconName NVARCHAR(50) NOT NULL CONSTRAINT DF_Guides_IconName DEFAULT (N'bi-book'),
        ReadingMinutes INT NOT NULL CONSTRAINT DF_Guides_ReadingMinutes DEFAULT (3),
        IsPublished BIT NOT NULL CONSTRAINT DF_Guides_IsPublished DEFAULT (1),
        ViewCount INT NOT NULL CONSTRAINT DF_Guides_ViewCount DEFAULT (0),
        CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_Guides_CreatedAt DEFAULT (GETUTCDATE()),
        UpdatedAt DATETIME2 NOT NULL CONSTRAINT DF_Guides_UpdatedAt DEFAULT (GETUTCDATE()),
        CONSTRAINT UQ_Guides_Slug UNIQUE (Slug)
    );
    CREATE INDEX IX_Guides_Category_IsPublished ON dbo.Guides (Category, IsPublished);
END
GO

-- Seed 6 Bài Cẩm nang chọn máy + 6 Mục Từ điển thuật ngữ nhanh (12 bản ghi)
DECLARE @SeedGuides TABLE (
    Title NVARCHAR(180),
    Slug NVARCHAR(180),
    Category NVARCHAR(50),
    Summary NVARCHAR(350),
    Content NVARCHAR(MAX),
    IconName NVARCHAR(50),
    ReadingMinutes INT
);

INSERT INTO @SeedGuides (Title, Slug, Category, Summary, Content, IconName, ReadingMinutes)
VALUES
-- ==================== 6 BÀI CẨM NANG CHỌN MÁY ====================
(
    N'Cách đọc mã CPU Intel (U / P / H / HX / F / K) và AMD Ryzen dễ hiểu nhất',
    N'cach-doc-ma-cpu-intel-va-amd-ryzen',
    N'Chọn Laptop',
    N'Nhìn tên CPU dài ngoằng như i5-13500H, i5-12400F hay Ryzen 5 7500F nhưng thực ra chỉ mất 2 phút để đọc vanh vách sức mạnh, độ tiết kiệm pin và biết chip nào có đồ họa tích hợp.',
    N'## 1. Cấu trúc tên CPU đơn giản trong 10 giây
Ví dụ với **Intel Core i5-13500H**: **i5** là phân khúc tầm trung, **13** là thế hệ (đời 13), **500** là cấp hiệu năng trong cùng đời, còn chữ **H** ở cuối cho biết mục đích thiết kế của con chip.

## 2. Ý nghĩa các chữ cái đuôi phổ biến trên Laptop
- **Đuôi U** (VD: i5-1335U, Ryzen 5 7530U): ưu tiên tiết kiệm điện, máy mát và pin lâu — rất hợp văn phòng, kinh tế và mang đi học cả ngày.
- **Đuôi P** (VD: i5-1340P): nằm giữa U và H, vừa mỏng nhẹ vừa khỏe hơn dòng U khoảng 15–25%.
- **Đuôi H / HS** (VD: i5-13500H, Ryzen 7 7735HS): chip hiệu năng cao, nhiều nhân khỏe — chạy mượt lập trình Docker, Android Studio, AutoCAD và dựng phim.
- **Đuôi HX** (VD: i7-13650HX): dòng hiệu năng tối đa gần ngang máy bàn, chuyên render 3D nặng nhưng máy thường dày và pin ngắn hơn.

## 3. Ý nghĩa chữ cái đuôi trên PC để bàn (tránh mua nhầm!)
- **Đuôi F / KF** (VD: i5-12400F, Ryzen 5 7500F): **không có đồ họa tích hợp (iGPU)**, bắt buộc phải lắp thêm Card màn hình rời (VGA) mới xuất hình ra màn hình được.
- **Đuôi G trên AMD** (VD: Ryzen 5 5600G) hoặc **Intel không có chữ F** (VD: Core i3-12100): có sẵn iGPU, ráp PC văn phòng dưới 14 triệu dùng ngay không cần mua thêm VGA rời.
- **Đuôi K / X**: xung nhịp cao, hỗ trợ ép xung, tỏa nhiệt lớn hơn nên cần bo mạch chủ và tản nhiệt tốt.

## 4. Mẹo chọn nhanh cho người mới
- Đừng chỉ nhìn "Core i7" mà bỏ qua thế hệ: một con **Core i5 đời 13 dòng H** thường mạnh vượt trội so với **Core i7 đời 10 dòng U**.
- Học tập cơ bản & di chuyển nhiều chọn dòng **U / Core Ultra / Apple M**; học kỹ thuật, đồ họa hoặc chạy nhiều máy ảo ưu tiên dòng **H / HS**.',
    N'bi-cpu',
    4
),
(
    N'8GB, 16GB hay 32GB RAM? Cảnh báo "RAM hàn chết" cần tránh khi mua Laptop',
    N'chon-dung-luong-ram-va-canh-bao-ram-han-chet',
    N'Tránh mua nhầm',
    N'Mua nhầm Laptop 8GB RAM hàn chết trên bo mạch là sai lầm tốn kém nhất của người mới. Xem ngay mức RAM nên chọn theo nhu cầu và cách kiểm tra khả năng nâng cấp.',
    N'## 1. RAM làm nhiệm vụ gì?
Hãy tưởng tượng **RAM giống như mặt bàn làm việc**: mặt bàn càng rộng, bạn càng mở được nhiều tab trình duyệt, file Word/Excel, công cụ code hoặc phần mềm đồ họa cùng lúc mà máy không bị đứng hay giật lag.

## 2. Nên chọn 8GB, 16GB hay 32GB RAM?
- **8GB RAM:** Chỉ vừa đủ gõ văn bản, lướt web nhẹ và học trực tuyến. Khi mở trên 15 tab Chrome kèm Zoom/Excel rất dễ đầy RAM.
- **16GB RAM (Khuyến nghị tiêu chuẩn):** Điểm ngọt tốt nhất hiện nay — dùng thoải mái 4–5 năm cho lập trình VS Code, Docker, Android Studio, Photoshop, AutoCAD và đa nhiệm nặng.
- **32GB RAM:** Lý tưởng cho bạn chạy nhiều máy ảo Docker/Kubernetes, làm đồ họa 3D Blender, dựng phim 4K hoặc mở dữ liệu cực lớn.

## 3. "RAM hàn chết" (Onboard RAM) là gì và vì sao cần cảnh báo?
Trên nhiều mẫu Ultrabook siêu mỏng (như MacBook Air, Zenbook, Swift mỏng nhẹ), nhà sản xuất hàn trực tiếp chip RAM lên bo mạch chủ để giảm độ dày.
- **Hệ quả:** Bạn **không thể cắm thêm thanh RAM mới** sau khi mua.
- **Quy tắc sống còn:** Nếu mua máy RAM hàn chết, hãy chọn thẳng bản **16GB RAM trở lên**. Chỉ cân nhắc máy 8GB RAM khi máy **có khe nâng cấp trống** để sau này gắn thêm 1 thanh 8GB với chi phí khoảng 500–700 nghìn đồng.

## 4. Kiểm tra nhanh trên TuVanPcLaptop
Ở trang Tư vấn Laptop và Chi tiết máy, hệ thống luôn gắn nhãn **Có khe nâng cấp RAM** (xanh lá) hoặc **RAM không nâng cấp được** (vàng) kèm cảnh báo ngay để bạn không mua nhầm.',
    N'bi-memory',
    4
),
(
    N'Màn hình IPS vs OLED và ý nghĩa độ phủ màu 65% / 100% sRGB',
    N'man-hinh-ips-vs-oled-va-do-phu-mau-srgb',
    N'Chọn Laptop',
    N'Vì sao cùng độ phân giải Full HD nhưng máy này màu nhợt nhạt còn máy kia lại rực rỡ, sắc nét? Bài viết giải thích dễ hiểu tấm nền IPS, OLED và thông số % sRGB.',
    N'## 1. Tấm nền IPS vs OLED khác nhau thế nào?
- **IPS (In-Plane Switching):** Phổ biến nhất trên Laptop và màn hình rời; góc nhìn rộng, bền màu, không lo lưu ảnh (burn-in) khi hiển thị thanh công cụ cố định cả ngày — rất bền cho lập trình và văn phòng.
- **OLED:** Mỗi điểm ảnh tự phát sáng nên màu đen sâu tuyệt đối, độ tương phản cực cao và màu sắc sống động — trải nghiệm xem phim, chỉnh ảnh và thiết kế 2D cực kỳ đã mắt.

## 2. Độ phủ màu 65% sRGB và 100% sRGB có nghĩa là gì?
**sRGB** là bảng màu tiêu chuẩn dùng trên web, mạng xã hội và hầu hết ứng dụng hàng ngày.
- **45% NTSC (~65% sRGB):** Chỉ hiển thị được khoảng 2/3 dải màu chuẩn, màu đỏ/cam hay bị nhạt. Hoàn toàn ổn cho lập trình, gõ văn bản, học tập cơ bản hoặc kỹ thuật CAD không cần chỉnh màu.
- **100% sRGB hoặc 100% DCI-P3:** Hiển thị đầy đủ, chính xác màu sắc thật. **Bắt buộc nên ưu tiên** nếu bạn làm Photoshop, Illustrator, chỉnh màu Premiere hoặc muốn hình ảnh đẹp mắt lâu dài.

## 3. Tần số quét 60Hz, 120Hz và độ phân giải 2K
- **60Hz** là mức tiêu chuẩn; **120Hz / 144Hz** giúp cuộn trang web, kéo dòng code và chuyển động mượt mắt hơn rõ rệt.
- Màn **14 inch** dùng Full HD (1920×1080) đã rất nét; nếu ngân sách từ 19 triệu trở lên, màn **2.5K – 2.8K** giúp chữ cực mịn, ít mỏi mắt khi đọc tài liệu dài.',
    N'bi-display',
    3
),
(
    N'Card đồ họa rời (GPU rời) vs Đồ họa tích hợp (iGPU) — Khi nào bạn thực sự cần?',
    N'gpu-roi-vs-igpu-khi-nao-can',
    N'Tránh mua nhầm',
    N'Không phải ai cũng cần mua Laptop có card rời RTX nặng 2,3kg! Tìm hiểu khi nào đồ họa tích hợp đã đủ mượt và khi nào GPU rời là bắt buộc.',
    N'## 1. Phân biệt nhanh iGPU và GPU rời
- **Đồ họa tích hợp (iGPU):** Nằm chung bên trong CPU (như Intel Iris Xe, Intel Arc, AMD Radeon Vega, Apple GPU). Ưu điểm: máy mỏng nhẹ, mát, pin lâu (8–15 tiếng) và giá dễ chịu.
- **Card đồ họa rời (GPU rời):** Là một bộ xử lý đồ họa độc lập có bộ nhớ VRAM riêng (như NVIDIA RTX 3050, RTX 4050, RTX 4060 hoặc AMD RX 6600/7600). Ưu điểm: sức mạnh dựng hình 3D, render video và tăng tốc AI vượt trội.

## 2. Khi nào iGPU đã dư sức đáp ứng?
- Học **Công nghệ Thông tin / Lập trình web, backend, mobile** (VS Code, IntelliJ, Docker, Android Studio): ưu tiên CPU nhiều nhân và 16GB RAM hơn là GPU rời.
- Học **Kinh tế, Quản trị, Văn phòng, Marketing cơ bản**: dùng MS Office, SPSS, Canva, chỉnh ảnh Photoshop nhẹ — chọn máy iGPU sẽ nhẹ hơn gần 1kg và pin gấp đôi máy gaming.

## 3. Khi nào bạn BẮT BUỘC nên chọn GPU rời?
- Làm **3D, Kiến trúc, Xây dựng** (Blender, Revit, SketchUp/Lumion, AutoCAD 3D).
- **Dựng phim & hiệu ứng** (Adobe Premiere Pro, After Effects, DaVinci Resolve).
- Huấn luyện mô hình **AI / Deep Learning** cục bộ cần nhân CUDA (ưu tiên card NVIDIA RTX có VRAM từ 6GB–8GB trở lên).

## 4. Sự đánh đổi cần biết trước khi mua
Laptop có GPU rời mạnh trong tầm 16–25 triệu thường nặng **2,0 – 2,4kg** và pin thực tế chỉ khoảng **4 – 6 tiếng**. Nếu bạn vừa muốn mạnh vừa muốn mát/bền mà học cố định ở nhà, hãy cân nhắc **ráp PC để bàn**.',
    N'bi-gpu-card',
    4
),
(
    N'Hướng dẫn chọn nguồn PSU an toàn (80 Plus, hệ số ×1,45) và cách tránh nghẽn cổ chai (Bottleneck)',
    N'chon-nguon-psu-an-toan-va-tranh-bottleneck',
    N'Build PC',
    N'Nguồn máy tính là "trái tim" của bộ PC — tiết kiệm sai chỗ ở PSU dễ gây sập nguồn hoặc hỏng linh kiện. Xem công thức tính công suất chuẩn và cách ghép CPU – VGA cân bằng.',
    N'## 1. Vì sao không bao giờ được mua nguồn "noname" giá rẻ?
Nguồn (PSU) cấp điện ổn định cho toàn bộ linh kiện đắt tiền như CPU, Mainboard, VGA và ổ cứng chứa dữ liệu. Một bộ nguồn kém chất lượng khi chạy tải nặng có thể sụt áp, gây treo máy hoặc cháy nổ lan sang linh kiện khác.
- Hãy chọn nguồn từ các hãng uy tín (Cooler Master, MSI, DeepCool, Corsair, ASUS...) có chứng nhận tối thiểu **80 Plus Bronze** trở lên.

## 2. Công thức chọn công suất nguồn an toàn (Hệ số ×1,45)
Nguồn đạt hiệu suất cao nhất và bền nhất khi hoạt động ở mức **50% – 75% công suất định mức**.
- Ước tính công suất hệ thống: **TDP CPU + TDP VGA + 100W** (cho Mainboard, RAM, SSD, quạt).
- Nhân thêm hệ số an toàn **× 1,45** để chừa khoảng dư cho các đỉnh xung điện đột ngột (transient spikes).
- **Mức sàn thực tế:** Cấu hình văn phòng dùng iGPU chỉ cần **450W**; có VGA rời nên từ **550W – 650W**; cấu hình CPU TDP từ 105W trở lên kèm VGA rời nên dùng **650W – 750W**.

## 3. Nghẽn cổ chai (Bottleneck) là gì và cách tránh?
**Bottleneck** xảy ra khi CPU và Card đồ họa (VGA) chênh lệch sức mạnh quá lớn (ví dụ lắp CPU đầu bảng 10 triệu với card cũ 3 triệu, hoặc ngược lại), khiến linh kiện mạnh bị "kìm chân" và lãng phí tiền.
- **Mẹo thực tế:** Dành khoảng **25–35% ngân sách cho VGA** (với ngành đồ họa/kỹ thuật) và **24–28% cho CPU**, giữ chênh lệch điểm hiệu năng CPU – VGA dưới **30 điểm**. Công cụ **Build PC** của hệ thống sẽ tự động cảnh báo ngay khi bạn chọn lệch.',
    N'bi-plug',
    5
),
(
    N'Nên mua Laptop hay ráp PC để bàn? Cách phân bổ ngân sách hợp lý',
    N'nen-mua-laptop-hay-rap-pc-va-phan-bo-ngan-sach',
    N'Build PC',
    N'Cùng một số tiền 15–25 triệu, nên mua chiếc Laptop gọn nhẹ mang đi khắp nơi hay tự ráp bộ PC để bàn khỏe hơn 30–40%? Xem ngay 3 tiêu chí chốt nhanh.',
    N'## 1. So sánh thẳng thắn: Laptop vs PC để bàn
- **Về hiệu năng trên cùng tầm giá:** Một bộ **PC 20 triệu** thường cho sức mạnh CPU + GPU tương đương **Laptop 28–32 triệu**, tản nhiệt thoáng mát hơn và ít bị giảm xung khi render liên tục nhiều giờ.
- **Về khả năng nâng cấp:** PC dễ dàng nâng thêm RAM, ổ cứng, đổi VGA hoặc CPU mới sau 2–3 năm; Laptop bị giới hạn không gian và nhiều mẫu không nâng cấp được CPU/GPU.
- **Về tính cơ động:** Laptop thắng tuyệt đối khi bạn phải mang máy lên giảng đường, thư viện, quán cafe hoặc di chuyển nhiều.

## 2. Quy tắc 3 câu hỏi giúp bạn quyết định trong 1 phút
- **Chọn Laptop nếu:** Bạn mang máy ra ngoài trên 3 buổi/tuần, không gian phòng nhỏ hoặc hay đổi chỗ ở.
- **Chọn PC để bàn nếu:** Bạn có bàn cố định, chủ yếu làm việc/học ở nhà và thường xuyên render 3D, dựng phim hoặc mở màn hình lớn 24–27 inch.

## 3. Gợi ý chia ngân sách Build PC theo mục đích
- **Văn phòng / Học cơ bản (10–14 triệu):** Dùng CPU có sẵn iGPU (Core i3-12100 hoặc Ryzen 5 5600G), **không cần VGA rời**, dồn tiền cho RAM 16GB, SSD NVMe 500GB–1TB và màn hình IPS bảo vệ mắt.
- **Lập trình / CNTT (15–25 triệu):** Ưu tiên CPU đa nhân (28%), RAM 16–32GB (15%), SSD NVMe nhanh (10%), VGA tầm trung (18%).
- **Đồ họa 3D / Kiến trúc (20–35 triệu):** Dồn tỷ trọng lớn nhất cho **VGA (32–35%)** và **CPU (24–25%)**, kèm nguồn 650W–750W dư tải.',
    N'bi-pc-display',
    4
),

-- ==================== 6 MỤC TỪ ĐIỂN THUẬT NGỮ NHANH ====================
(
    N'Socket (LGA1700 / AM4 / AM5)',
    N'tu-dien-socket-lga1700-am4-am5',
    N'Từ điển nhanh',
    N'Chân cắm vật lý nối CPU vào bo mạch chủ (Mainboard) — quy tắc số 1 khi ráp PC: CPU và Mainboard bắt buộc phải trùng Socket.',
    N'## Giải thích bình dân
Hãy xem **Socket** giống như ổ cắm điện và phích cắm: chân cắm trên **CPU** và khay cắm trên **Mainboard** phải khớp nhau 100% thì mới đặt vừa và chạy được.

## 3 loại Socket phổ biến nhất hiện nay
- **LGA1700 (Intel):** Dùng cho Intel Core thế hệ 12, 13, 14 (VD: i3-12100, i5-12400F, i5-13400F, i7-13700K).
- **AM4 (AMD):** Nền tảng cực kỳ tiết kiệm, dùng RAM DDR4 (VD: Ryzen 5 5600, Ryzen 5 5600G, Ryzen 7 5700X).
- **AM5 (AMD):** Thế hệ mới dùng RAM DDR5, dễ nâng cấp CPU về sau (VD: Ryzen 5 7500F, Ryzen 7 7700, 7800X3D).

## Lưu ý tránh mua nhầm
Không thể cắm CPU Intel **LGA1700** vào Mainboard AMD **AM4/AM5** (và ngược lại). Khi chọn linh kiện ở trang **Build PC**, bật nút *"Chỉ hiện linh kiện tương thích"* để hệ thống tự lọc đúng Socket cho bạn.',
    N'bi-motherboard',
    2
),
(
    N'Form Factor (ATX / mATX / ITX)',
    N'tu-dien-form-factor-atx-matx-itx',
    N'Từ điển nhanh',
    N'Chuẩn kích thước vật lý của Mainboard và vỏ Case máy tính. Quy tắc vàng: vỏ lớn lắp vừa mạch nhỏ, nhưng vỏ nhỏ không nhét vừa mạch lớn.',
    N'## Giải thích bình dân
**Form Factor** là kích cỡ chuẩn quốc tế của bo mạch chủ và thùng máy (Case) để vị trí ốc vít khớp nhau hoàn toàn.

## 3 kích thước phổ biến từ lớn đến nhỏ
- **ATX (Lớn — 305 × 244 mm):** Nhiều khe cắm mở rộng, tản nhiệt thoáng, phù hợp máy cấu hình cao.
- **mATX / Micro-ATX (Vừa — 244 × 244 mm):** Phổ biến nhất cho sinh viên và văn phòng vì gọn gàng, giá mềm mà vẫn đủ khe nâng cấp.
- **ITX / Mini-ITX (Siêu nhỏ — 170 × 170 mm):** Siêu gọn cho bàn học hẹp nhưng giá linh kiện thường cao hơn.

## Quy tắc lắp vừa (tương thích ngược)
- **Case ATX** lắp được cả Mainboard **ATX, mATX và ITX**.
- **Case mATX** chỉ lắp được **mATX và ITX** (KHÔNG nhét vừa Mainboard ATX).
- **Case ITX** chỉ lắp được duy nhất Mainboard **ITX**.',
    N'bi-box',
    2
),
(
    N'TDP (Watt) — Mức tiêu thụ điện & tỏa nhiệt',
    N'tu-dien-tdp-watt',
    N'Từ điển nhanh',
    N'Thông số đo bằng Watt (W) cho biết mức tỏa nhiệt và công suất điện trung bình của CPU hoặc VGA — cơ sở quan trọng để chọn nguồn PSU và tản nhiệt.',
    N'## Giải thích bình dân
**TDP (Thermal Design Power)** tính bằng **Watt (W)** cho biết con chip hoặc card đồ họa tỏa ra bao nhiêu nhiệt và ăn khoảng bao nhiêu điện khi hoạt động ở mức tải cao.

## Ví dụ thực tế dễ hình dung
- **CPU tầm trung (i5-12400F, Ryzen 5 5600G, Ryzen 5 7500F):** TDP khoảng **60W – 65W**, chạy rất mát, chỉ cần tản khí phổ thông.
- **CPU hiệu năng cao (i7-13700K, Ryzen 7 7800X3D):** TDP **120W – 125W**, cần tản nhiệt tốt và nguồn khỏe hơn.
- **Card đồ họa rời (VGA):** GTX 1650/RTX 3050 chỉ **70W – 75W**, RTX 4060 khoảng **115W**, còn RTX 4070 / RX 7700 XT lên tới **200W – 245W**.

## Ứng dụng khi Build PC
Trên trang **Build PC**, hệ thống tự cộng tổng TDP của CPU + VGA + 100W phụ tải rồi nhân hệ số an toàn **× 1,45** để gợi ý mức nguồn PSU chuẩn cho bạn.',
    N'bi-lightning-charge',
    2
),
(
    N'Bottleneck (Nghẽn cổ chai)',
    N'tu-dien-bottleneck-nghen-co-chai',
    N'Từ điển nhanh',
    N'Hiện tượng CPU và VGA chênh lệch hiệu năng quá lớn khiến linh kiện mạnh phải "chờ" linh kiện yếu, gây lãng phí ngân sách đầu tư.',
    N'## Giải thích bình dân
Hãy tưởng tượng một chiếc chai cổ hẹp: dù thân chai rất to nhưng nước chảy ra vẫn bị chặn lại ở phần cổ nhỏ. Trong máy tính, **Bottleneck** xảy ra khi một linh kiện quá yếu kìm hãm toàn bộ hệ thống.

## 2 tình huống nghẽn cổ chai thường gặp
- **CPU quá mạnh, VGA quá yếu:** VD ghép Core i7-13700K (9,5 triệu) với GTX 1650 (3,6 triệu) để làm 3D — CPU ngồi rảnh trong khi VGA đã chạy 100% mà vẫn giật.
- **VGA quá mạnh, CPU quá yếu:** VD ghép Core i3 đời cũ với RTX 4070 — CPU xử lý không kịp dữ liệu để đẩy sang VGA, gây tụt khung hình.

## Làm sao tránh Bottleneck?
Chọn CPU và VGA cùng phân khúc sức mạnh (chênh lệch điểm hiệu năng dưới **30 điểm**). Khi dùng **Build PC** hoặc **Tự ráp 1 Click**, hệ thống tự động đo và cảnh báo ngay nếu cấu hình bị mất cân đối.',
    N'bi-speedometer2',
    2
),
(
    N'RAM DDR4 vs DDR5 & Chuẩn XMP / EXPO',
    N'tu-dien-ram-ddr4-vs-ddr5-xmp-expo',
    N'Từ điển nhanh',
    N'Hai thế hệ RAM có rãnh cắm vật lý khác nhau (không thể lắp lẫn). Hiểu nhanh khi nào chọn DDR4 tiết kiệm, khi nào lên DDR5 và sự khác nhau giữa XMP/EXPO.',
    N'## DDR4 và DDR5 khác nhau gì?
- **Khác chân cắm vật lý:** Mainboard DDR4 **chỉ cắm được RAM DDR4**, Mainboard DDR5 **chỉ cắm được RAM DDR5** — tuyệt đối không thể lắp lẫn nhau.
- **DDR4 (Bus 3200–3600MHz):** Giá rất mềm, hiệu năng vẫn cực tốt cho cấu hình tầm 10–18 triệu (Socket AM4 hoặc LGA1700 bản D4).
- **DDR5 (Bus 5600–6000MHz):** Băng thông cao hơn, phù hợp nền tảng đời mới (AMD AM5 hoặc Intel LGA1700 bản D5) ở phân khúc từ 19 triệu trở lên.

## Intel XMP và AMD EXPO là gì?
Đây là cấu hình ép xung tự động an toàn do nhà sản xuất cài sẵn để RAM chạy đúng tốc độ quảng cáo (VD: 6000MHz thay vì mặc định 4800MHz).
- **XMP** tối ưu cho nền tảng **Intel**, còn **EXPO** tối ưu cho **AMD AM5**. RAM EXPO vẫn cắm chạy được trên Intel nhưng nên ưu tiên RAM hỗ trợ XMP để đạt độ ổn định bus tốt nhất.',
    N'bi-memory',
    2
),
(
    N'Ổ cứng SSD NVMe PCIe 4.0',
    N'tu-dien-ssd-nvme-pcie-4',
    N'Từ điển nhanh',
    N'Ổ cứng thể rắn gắn trực tiếp lên khe M.2 với tốc độ đọc ghi 3.500 – 7.400 MB/s, nhanh gấp 6–12 lần SSD SATA cũ và gấp hàng chục lần HDD.',
    N'## Giải thích bình dân
**SSD NVMe** có hình dáng nhỏ gọn như thanh kẹo cao su, cắm trực tiếp vào khe **M.2** trên bo mạch chủ — giúp Windows khởi động chỉ trong 8–12 giây và mở project nặng nhanh tức thì.

## So sánh tốc độ thực tế
- **HDD truyền thống:** ~120 MB/s — chỉ nên dùng lưu trữ kho dữ liệu phụ, không nên cài Windows.
- **SSD SATA 2.5":** ~550 MB/s — đủ nhanh cho máy đời cũ.
- **SSD NVMe PCIe 4.0:** **3.500 – 7.400 MB/s** — tiêu chuẩn vàng hiện nay cho cả Laptop lẫn PC mới.

## Nên chọn dung lượng bao nhiêu?
- **256GB:** Rất dễ đầy sau 1 năm học khi cài Windows + IDE + bộ Adobe.
- **512GB:** Mức tối thiểu khuyên dùng cho Laptop và PC phổ thông.
- **1TB:** Rộng rãi thoải mái cho lập trình nhiều máy ảo, đồ họa 3D và lưu trữ dự án suốt 4 năm.',
    N'bi-nvme',
    2
);

INSERT INTO dbo.Guides (Title, Slug, Category, Summary, Content, IconName, ReadingMinutes, IsPublished, ViewCount, CreatedAt, UpdatedAt)
SELECT s.Title, s.Slug, s.Category, s.Summary, s.Content, s.IconName, s.ReadingMinutes, 1, 0, GETUTCDATE(), GETUTCDATE()
FROM @SeedGuides s
WHERE NOT EXISTS (SELECT 1 FROM dbo.Guides g WHERE g.Slug = s.Slug);
GO

PRINT N'=== Cập nhật bảng Guides (12 nội dung Cẩm nang & Từ điển) thành công! ===';
GO
