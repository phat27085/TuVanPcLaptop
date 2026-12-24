USE TuVanPcLaptopDB;
GO

-- 1. Bổ sung cột IsPublic và LikesCount cho SavedBuilds (an toàn, không mất dữ liệu)
IF COL_LENGTH('dbo.SavedBuilds', 'IsPublic') IS NULL
BEGIN
    ALTER TABLE dbo.SavedBuilds
    ADD IsPublic BIT NOT NULL CONSTRAINT DF_SavedBuilds_IsPublic DEFAULT 0;
END
GO

IF COL_LENGTH('dbo.SavedBuilds', 'LikesCount') IS NULL
BEGIN
    ALTER TABLE dbo.SavedBuilds
    ADD LikesCount INT NOT NULL CONSTRAINT DF_SavedBuilds_LikesCount DEFAULT 0;
END
GO

-- 2. Seed 5 bộ cấu hình PC cộng đồng chuẩn cho 5 ngành học (tương thích 100%, nguồn dư dả)
DECLARE @AdminId NVARCHAR(450) = (SELECT TOP 1 Id FROM dbo.AspNetUsers WHERE Email = N'admin@studytech.vn');

DECLARE @Seeds TABLE (
    ShareCode NVARCHAR(16),
    MajorCode NVARCHAR(30),
    BuildName NVARCHAR(150),
    Notes NVARCHAR(500),
    LikesCount INT,
    CpuName NVARCHAR(180),
    MbName NVARCHAR(180),
    RamName NVARCHAR(180),
    VgaName NVARCHAR(180),
    SsdName NVARCHAR(180),
    PsuName NVARCHAR(180),
    CaseName NVARCHAR(180)
);

INSERT INTO @Seeds VALUES
(N'COMM-IT01', N'IT', N'PC CNTT Quốc dân 15tr (i5-12400F + RTX 3050)', N'Cân mượt VS Code, Docker, Android Studio với 16GB RAM và SSD 1TB rộng rãi.', 24,
 N'Intel Core i5-12400F', N'MSI PRO B760M-E DDR4', N'Kingston Fury Beast 16GB (2x8GB) DDR4 3200', N'Gigabyte GeForce RTX 3050 Windforce OC 6GB', N'Kingston NV2 1TB PCIe 4.0 NVMe', N'DeepCool PK650D 650W 80 Plus Bronze', N'Montech AIR 100 LITE (mATX)'),
(N'COMM-GR01', N'GRAPHIC', N'PC Đồ họa 25tr (i5-13400F + RTX 4060)', N'32GB DDR5 + RTX 4060 8GB xử lý mượt Blender, Premiere Pro 4K và Photoshop.', 31,
 N'Intel Core i5-13400F', N'MSI B760M GAMING PLUS WIFI DDR5', N'Corsair Vengeance 32GB (2x16GB) DDR5 5600', N'ASUS Dual GeForce RTX 4060 OC 8GB', N'WD Black SN770 1TB PCIe 4.0 NVMe', N'DeepCool PK650D 650W 80 Plus Bronze', N'DeepCool CH370 (mATX)'),
(N'COMM-AR01', N'ARCH_ENG', N'PC Kiến trúc Render 38tr (i7-13700K + RTX 4070)', N'16 nhân 24 luồng + RTX 4070 12GB + nguồn 750W dư tải cho Revit, Lumion, Blender.', 19,
 N'Intel Core i7-13700K', N'ASUS TUF GAMING B760-PLUS WIFI D5', N'Corsair Vengeance 32GB (2x16GB) DDR5 5600', N'Gigabyte GeForce RTX 4070 Windforce OC 12GB', N'Samsung 980 PRO 1TB PCIe 4.0 NVMe', N'MSI MAG A750BN PCIE5 750W', N'Corsair 4000D Airflow (ATX)'),
(N'COMM-EC01', N'ECONOMICS', N'PC Kinh tế / Phân tích dữ liệu 13tr (Ryzen 5 5600)', N'Ổn định, tiết kiệm cho SPSS, Excel lớn, Power BI và thuyết trình đa màn hình.', 14,
 N'AMD Ryzen 5 5600', N'GIGABYTE B550M DS3H', N'Kingston Fury Beast 16GB (2x8GB) DDR4 3200', N'ASUS Phoenix GTX 1650 4GB GDDR6', N'Kingston NV2 500GB PCIe 4.0 NVMe', N'MSI MAG A550BN 550W 80 Plus Bronze', N'Xigmatek NYX 3F (mATX)'),
(N'COMM-OF01', N'OFFICE', N'PC Văn phòng Tối ưu 11.5tr (i3-12100F + GTX 1650)', N'Chi phí tối ưu nhất cho sinh viên năm 1 học trực tuyến, Word/Excel và xuất 2 màn hình.', 11,
 N'Intel Core i3-12100F', N'ASUS PRIME H610M-K D4', N'Kingston Fury Beast 16GB (2x8GB) DDR4 3200', N'ASUS Phoenix GTX 1650 4GB GDDR6', N'Kingston NV2 500GB PCIe 4.0 NVMe', N'MSI MAG A550BN 550W 80 Plus Bronze', N'Xigmatek NYX 3F (mATX)');

DECLARE @sc NVARCHAR(16), @mc NVARCHAR(30), @bn NVARCHAR(150), @nt NVARCHAR(500), @lk INT;
DECLARE @cN NVARCHAR(180), @mN NVARCHAR(180), @rN NVARCHAR(180), @vN NVARCHAR(180), @sN NVARCHAR(180), @pN NVARCHAR(180), @caN NVARCHAR(180);

DECLARE cur CURSOR FOR SELECT ShareCode, MajorCode, BuildName, Notes, LikesCount, CpuName, MbName, RamName, VgaName, SsdName, PsuName, CaseName FROM @Seeds;
OPEN cur;
FETCH NEXT FROM cur INTO @sc, @mc, @bn, @nt, @lk, @cN, @mN, @rN, @vN, @sN, @pN, @caN;

WHILE @@FETCH_STATUS = 0
BEGIN
    IF NOT EXISTS (SELECT 1 FROM dbo.SavedBuilds WHERE ShareCode = @sc)
    BEGIN
        DECLARE @majId INT = (SELECT TOP 1 Id FROM dbo.Majors WHERE Code = @mc);
        DECLARE @cpuId INT = (SELECT TOP 1 Id FROM dbo.PcComponents WHERE Name = @cN);
        DECLARE @mbId INT = (SELECT TOP 1 Id FROM dbo.PcComponents WHERE Name = @mN);
        DECLARE @ramId INT = (SELECT TOP 1 Id FROM dbo.PcComponents WHERE Name = @rN);
        DECLARE @vgaId INT = (SELECT TOP 1 Id FROM dbo.PcComponents WHERE Name = @vN);
        DECLARE @ssdId INT = (SELECT TOP 1 Id FROM dbo.PcComponents WHERE Name = @sN);
        DECLARE @psuId INT = (SELECT TOP 1 Id FROM dbo.PcComponents WHERE Name = @pN);
        DECLARE @caseId INT = (SELECT TOP 1 Id FROM dbo.PcComponents WHERE Name = @caN);

        IF @cpuId IS NOT NULL AND @mbId IS NOT NULL AND @ramId IS NOT NULL AND @vgaId IS NOT NULL AND @ssdId IS NOT NULL AND @psuId IS NOT NULL AND @caseId IS NOT NULL
        BEGIN
            DECLARE @totalPrice DECIMAL(18,0) = (SELECT SUM(PriceVnd) FROM dbo.PcComponents WHERE Id IN (@cpuId, @mbId, @ramId, @vgaId, @ssdId, @psuId, @caseId));
            DECLARE @totalWatt INT = (SELECT SUM(TdpWatt) FROM dbo.PcComponents WHERE Id IN (@cpuId, @vgaId)) + 100;

            INSERT INTO dbo.SavedBuilds (UserId, MajorId, BuildName, ShareCode, TotalPrice, TotalWattage, Notes, IsPublic, LikesCount)
            VALUES (@AdminId, @majId, @bn, @sc, @totalPrice, @totalWatt, @nt, 1, @lk);

            DECLARE @newBuildId INT = SCOPE_IDENTITY();
            INSERT INTO dbo.SavedBuildItems (SavedBuildId, PcComponentId, SlotCategory, Quantity, UnitPriceVnd)
            SELECT @newBuildId, Id, Category, 1, PriceVnd
            FROM dbo.PcComponents
            WHERE Id IN (@cpuId, @mbId, @ramId, @vgaId, @ssdId, @psuId, @caseId);
        END
    END
    FETCH NEXT FROM cur INTO @sc, @mc, @bn, @nt, @lk, @cN, @mN, @rN, @vN, @sN, @pN, @caN;
END

CLOSE cur;
DEALLOCATE cur;
GO
