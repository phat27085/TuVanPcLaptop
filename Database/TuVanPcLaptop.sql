/* ============================================================================
   TuVanPcLaptop - Script Khởi Tạo Cơ Sở Dữ Liệu SQL Server (SSMS)
   Hệ thống Tư vấn Laptop & Xây dựng Cấu hình PC cho Sinh viên
   ============================================================================ */

IF DB_ID(N'TuVanPcLaptopDB') IS NULL
BEGIN
    CREATE DATABASE [TuVanPcLaptopDB];
END
GO

USE [TuVanPcLaptopDB];
GO

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
SET NOCOUNT ON;
GO

/* ============================================================================
   1. XÓA BẢNG CŨ THEO THỨ TỰ KHÓA NGOẠI (CHO PHÉP CHẠY LẠI SCRIPT AN TOÀN)
   ============================================================================ */
IF OBJECT_ID(N'dbo.SavedBuildItems', N'U') IS NOT NULL DROP TABLE dbo.SavedBuildItems;
IF OBJECT_ID(N'dbo.SavedBuilds', N'U') IS NOT NULL DROP TABLE dbo.SavedBuilds;
IF OBJECT_ID(N'dbo.FavoriteLaptops', N'U') IS NOT NULL DROP TABLE dbo.FavoriteLaptops;
IF OBJECT_ID(N'dbo.ConsultationLogs', N'U') IS NOT NULL DROP TABLE dbo.ConsultationLogs;
IF OBJECT_ID(N'dbo.MajorSoftwares', N'U') IS NOT NULL DROP TABLE dbo.MajorSoftwares;
IF OBJECT_ID(N'dbo.Laptops', N'U') IS NOT NULL DROP TABLE dbo.Laptops;
IF OBJECT_ID(N'dbo.PcComponents', N'U') IS NOT NULL DROP TABLE dbo.PcComponents;
IF OBJECT_ID(N'dbo.Softwares', N'U') IS NOT NULL DROP TABLE dbo.Softwares;
IF OBJECT_ID(N'dbo.Majors', N'U') IS NOT NULL DROP TABLE dbo.Majors;

IF OBJECT_ID(N'dbo.AspNetUserTokens', N'U') IS NOT NULL DROP TABLE dbo.AspNetUserTokens;
IF OBJECT_ID(N'dbo.AspNetUserRoles', N'U') IS NOT NULL DROP TABLE dbo.AspNetUserRoles;
IF OBJECT_ID(N'dbo.AspNetUserLogins', N'U') IS NOT NULL DROP TABLE dbo.AspNetUserLogins;
IF OBJECT_ID(N'dbo.AspNetUserClaims', N'U') IS NOT NULL DROP TABLE dbo.AspNetUserClaims;
IF OBJECT_ID(N'dbo.AspNetRoleClaims', N'U') IS NOT NULL DROP TABLE dbo.AspNetRoleClaims;
IF OBJECT_ID(N'dbo.AspNetUsers', N'U') IS NOT NULL DROP TABLE dbo.AspNetUsers;
IF OBJECT_ID(N'dbo.AspNetRoles', N'U') IS NOT NULL DROP TABLE dbo.AspNetRoles;
GO

/* ============================================================================
   2. TẠO 7 BẢNG ASP.NET CORE IDENTITY (KHỚP IdentitySchemaVersions.Version1)
   ============================================================================ */
CREATE TABLE dbo.AspNetRoles (
    Id NVARCHAR(450) NOT NULL,
    Name NVARCHAR(256) NULL,
    NormalizedName NVARCHAR(256) NULL,
    ConcurrencyStamp NVARCHAR(MAX) NULL,
    CONSTRAINT PK_AspNetRoles PRIMARY KEY (Id)
);
GO

CREATE UNIQUE INDEX RoleNameIndex ON dbo.AspNetRoles (NormalizedName) WHERE NormalizedName IS NOT NULL;
GO

CREATE TABLE dbo.AspNetUsers (
    Id NVARCHAR(450) NOT NULL,
    FullName NVARCHAR(150) NULL,
    CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_AspNetUsers_CreatedAt DEFAULT GETUTCDATE(),
    UserName NVARCHAR(256) NULL,
    NormalizedUserName NVARCHAR(256) NULL,
    Email NVARCHAR(256) NULL,
    NormalizedEmail NVARCHAR(256) NULL,
    EmailConfirmed BIT NOT NULL,
    PasswordHash NVARCHAR(MAX) NULL,
    SecurityStamp NVARCHAR(MAX) NULL,
    ConcurrencyStamp NVARCHAR(MAX) NULL,
    PhoneNumber NVARCHAR(MAX) NULL,
    PhoneNumberConfirmed BIT NOT NULL,
    TwoFactorEnabled BIT NOT NULL,
    LockoutEnd DATETIMEOFFSET NULL,
    LockoutEnabled BIT NOT NULL,
    AccessFailedCount INT NOT NULL,
    CONSTRAINT PK_AspNetUsers PRIMARY KEY (Id)
);
GO

CREATE INDEX EmailIndex ON dbo.AspNetUsers (NormalizedEmail);
CREATE UNIQUE INDEX UserNameIndex ON dbo.AspNetUsers (NormalizedUserName) WHERE NormalizedUserName IS NOT NULL;
GO

CREATE TABLE dbo.AspNetRoleClaims (
    Id INT IDENTITY(1,1) NOT NULL,
    RoleId NVARCHAR(450) NOT NULL,
    ClaimType NVARCHAR(MAX) NULL,
    ClaimValue NVARCHAR(MAX) NULL,
    CONSTRAINT PK_AspNetRoleClaims PRIMARY KEY (Id),
    CONSTRAINT FK_AspNetRoleClaims_AspNetRoles_RoleId FOREIGN KEY (RoleId) REFERENCES dbo.AspNetRoles (Id) ON DELETE CASCADE
);
GO

CREATE INDEX IX_AspNetRoleClaims_RoleId ON dbo.AspNetRoleClaims (RoleId);
GO

CREATE TABLE dbo.AspNetUserClaims (
    Id INT IDENTITY(1,1) NOT NULL,
    UserId NVARCHAR(450) NOT NULL,
    ClaimType NVARCHAR(MAX) NULL,
    ClaimValue NVARCHAR(MAX) NULL,
    CONSTRAINT PK_AspNetUserClaims PRIMARY KEY (Id),
    CONSTRAINT FK_AspNetUserClaims_AspNetUsers_UserId FOREIGN KEY (UserId) REFERENCES dbo.AspNetUsers (Id) ON DELETE CASCADE
);
GO

CREATE INDEX IX_AspNetUserClaims_UserId ON dbo.AspNetUserClaims (UserId);
GO

CREATE TABLE dbo.AspNetUserLogins (
    LoginProvider NVARCHAR(450) NOT NULL,
    ProviderKey NVARCHAR(450) NOT NULL,
    ProviderDisplayName NVARCHAR(MAX) NULL,
    UserId NVARCHAR(450) NOT NULL,
    CONSTRAINT PK_AspNetUserLogins PRIMARY KEY (LoginProvider, ProviderKey),
    CONSTRAINT FK_AspNetUserLogins_AspNetUsers_UserId FOREIGN KEY (UserId) REFERENCES dbo.AspNetUsers (Id) ON DELETE CASCADE
);
GO

CREATE INDEX IX_AspNetUserLogins_UserId ON dbo.AspNetUserLogins (UserId);
GO

CREATE TABLE dbo.AspNetUserRoles (
    UserId NVARCHAR(450) NOT NULL,
    RoleId NVARCHAR(450) NOT NULL,
    CONSTRAINT PK_AspNetUserRoles PRIMARY KEY (UserId, RoleId),
    CONSTRAINT FK_AspNetUserRoles_AspNetRoles_RoleId FOREIGN KEY (RoleId) REFERENCES dbo.AspNetRoles (Id) ON DELETE CASCADE,
    CONSTRAINT FK_AspNetUserRoles_AspNetUsers_UserId FOREIGN KEY (UserId) REFERENCES dbo.AspNetUsers (Id) ON DELETE CASCADE
);
GO

CREATE INDEX IX_AspNetUserRoles_RoleId ON dbo.AspNetUserRoles (RoleId);
GO

CREATE TABLE dbo.AspNetUserTokens (
    UserId NVARCHAR(450) NOT NULL,
    LoginProvider NVARCHAR(450) NOT NULL,
    Name NVARCHAR(450) NOT NULL,
    Value NVARCHAR(MAX) NULL,
    CONSTRAINT PK_AspNetUserTokens PRIMARY KEY (UserId, LoginProvider, Name),
    CONSTRAINT FK_AspNetUserTokens_AspNetUsers_UserId FOREIGN KEY (UserId) REFERENCES dbo.AspNetUsers (Id) ON DELETE CASCADE
);
GO

/* ============================================================================
   3. TẠO 9 BẢNG NGHIỆP VỤ CHUẨN HÓA (ĐẦY ĐỦ PK, FK, UNIQUE, CHECK)
   ============================================================================ */

-- 3.1. Bảng Ngành học & Ma trận Trọng số / Tỷ lệ ngân sách Auto-Build PC
CREATE TABLE dbo.Majors (
    Id INT IDENTITY(1,1) NOT NULL,
    Code NVARCHAR(30) NOT NULL,
    Name NVARCHAR(120) NOT NULL,
    Description NVARCHAR(500) NULL,
    IconName NVARCHAR(100) NOT NULL CONSTRAINT DF_Majors_IconName DEFAULT N'pixel-it.svg',
    WeightCpu INT NOT NULL,
    WeightGpu INT NOT NULL,
    WeightRam INT NOT NULL,
    WeightPortability INT NOT NULL,
    WeightDisplay INT NOT NULL,
    WeightPrice INT NOT NULL,
    BudgetCpuPct INT NOT NULL,
    BudgetGpuPct INT NOT NULL,
    BudgetMainPct INT NOT NULL,
    BudgetRamPct INT NOT NULL,
    BudgetSsdPct INT NOT NULL,
    BudgetPsuPct INT NOT NULL,
    BudgetCasePct INT NOT NULL,
    IsActive BIT NOT NULL CONSTRAINT DF_Majors_IsActive DEFAULT 1,
    CONSTRAINT PK_Majors PRIMARY KEY (Id),
    CONSTRAINT UQ_Majors_Code UNIQUE (Code),
    CONSTRAINT CK_Majors_WeightsSum CHECK (WeightCpu + WeightGpu + WeightRam + WeightPortability + WeightDisplay + WeightPrice = 100),
    CONSTRAINT CK_Majors_BudgetSum CHECK (BudgetCpuPct + BudgetGpuPct + BudgetMainPct + BudgetRamPct + BudgetSsdPct + BudgetPsuPct + BudgetCasePct = 100)
);
GO

-- 3.2. Bảng Phần mềm học tập & Ngưỡng cấu hình
CREATE TABLE dbo.Softwares (
    Id INT IDENTITY(1,1) NOT NULL,
    Name NVARCHAR(100) NOT NULL,
    Category NVARCHAR(60) NOT NULL,
    MinRamGb INT NOT NULL,
    RecRamGb INT NOT NULL,
    MinCpuScore INT NOT NULL,
    RecCpuScore INT NOT NULL,
    MinGpuScore INT NOT NULL,
    RecGpuScore INT NOT NULL,
    NeedDedicatedGpu BIT NOT NULL CONSTRAINT DF_Softwares_NeedDedicatedGpu DEFAULT 0,
    Description NVARCHAR(400) NULL,
    CONSTRAINT PK_Softwares PRIMARY KEY (Id),
    CONSTRAINT UQ_Softwares_Name UNIQUE (Name),
    CONSTRAINT CK_Softwares_Ram CHECK (MinRamGb > 0 AND RecRamGb >= MinRamGb),
    CONSTRAINT CK_Softwares_Cpu CHECK (MinCpuScore BETWEEN 1 AND 100 AND RecCpuScore BETWEEN 1 AND 100 AND RecCpuScore >= MinCpuScore),
    CONSTRAINT CK_Softwares_Gpu CHECK (MinGpuScore BETWEEN 1 AND 100 AND RecGpuScore BETWEEN 1 AND 100 AND RecGpuScore >= MinGpuScore)
);
GO

-- 3.3. Bảng trung gian Ngành học - Phần mềm
CREATE TABLE dbo.MajorSoftwares (
    MajorId INT NOT NULL,
    SoftwareId INT NOT NULL,
    IsCore BIT NOT NULL CONSTRAINT DF_MajorSoftwares_IsCore DEFAULT 1,
    CONSTRAINT PK_MajorSoftwares PRIMARY KEY (MajorId, SoftwareId),
    CONSTRAINT FK_MajorSoftwares_Majors FOREIGN KEY (MajorId) REFERENCES dbo.Majors (Id) ON DELETE CASCADE,
    CONSTRAINT FK_MajorSoftwares_Softwares FOREIGN KEY (SoftwareId) REFERENCES dbo.Softwares (Id) ON DELETE CASCADE
);
GO

-- 3.4. Bảng Laptop
CREATE TABLE dbo.Laptops (
    Id INT IDENTITY(1,1) NOT NULL,
    Brand NVARCHAR(50) NOT NULL,
    Model NVARCHAR(150) NOT NULL,
    PriceVnd DECIMAL(18,0) NOT NULL,
    CpuName NVARCHAR(120) NOT NULL,
    CpuScore INT NOT NULL,
    GpuName NVARCHAR(120) NOT NULL,
    GpuScore INT NOT NULL,
    HasDedicatedGpu BIT NOT NULL CONSTRAINT DF_Laptops_HasDedicatedGpu DEFAULT 0,
    RamGb INT NOT NULL,
    IsRamUpgradeable BIT NOT NULL CONSTRAINT DF_Laptops_IsRamUpgradeable DEFAULT 1,
    SsdGb INT NOT NULL,
    ScreenSizeInch DECIMAL(4,1) NOT NULL,
    ColorGamutPercent INT NOT NULL,
    WeightKg DECIMAL(4,2) NOT NULL,
    BatteryHours DECIMAL(4,1) NOT NULL,
    PortabilityScore INT NOT NULL,
    DisplayScore INT NOT NULL,
    ImageUrl NVARCHAR(300) NOT NULL CONSTRAINT DF_Laptops_ImageUrl DEFAULT N'/images/laptops/zenbook-14-oled-ux3405ma.png',
    Description NVARCHAR(600) NULL,
    IsActive BIT NOT NULL CONSTRAINT DF_Laptops_IsActive DEFAULT 1,
    PriceUpdatedAt DATETIME2 NOT NULL CONSTRAINT DF_Laptops_PriceUpdatedAt DEFAULT GETUTCDATE(),
    PriceSource NVARCHAR(100) NULL CONSTRAINT DF_Laptops_PriceSource DEFAULT N'Giá tham khảo thị trường VN',
    CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_Laptops_CreatedAt DEFAULT GETUTCDATE(),
    CONSTRAINT PK_Laptops PRIMARY KEY (Id),
    CONSTRAINT CK_Laptops_Price CHECK (PriceVnd > 0),
    CONSTRAINT CK_Laptops_Scores CHECK (
        CpuScore BETWEEN 1 AND 100 AND
        GpuScore BETWEEN 1 AND 100 AND
        PortabilityScore BETWEEN 1 AND 100 AND
        DisplayScore BETWEEN 1 AND 100
    ),
    CONSTRAINT CK_Laptops_Specs CHECK (RamGb >= 4 AND SsdGb >= 128 AND WeightKg > 0 AND ColorGamutPercent BETWEEN 40 AND 100)
);
GO

CREATE INDEX IX_Laptops_PriceVnd ON dbo.Laptops (PriceVnd);
GO

-- 3.5. Bảng Linh kiện PC
CREATE TABLE dbo.PcComponents (
    Id INT IDENTITY(1,1) NOT NULL,
    Name NVARCHAR(180) NOT NULL,
    Brand NVARCHAR(60) NOT NULL,
    Category NVARCHAR(30) NOT NULL,
    PriceVnd DECIMAL(18,0) NOT NULL,
    Socket NVARCHAR(30) NULL,
    RamType NVARCHAR(20) NULL,
    FormFactor NVARCHAR(20) NULL,
    TdpWatt INT NOT NULL CONSTRAINT DF_PcComponents_TdpWatt DEFAULT 0,
    PsuWattage INT NOT NULL CONSTRAINT DF_PcComponents_PsuWattage DEFAULT 0,
    PerformanceScore INT NOT NULL,
    SpecsSummary NVARCHAR(400) NULL,
    ImageUrl NVARCHAR(300) NOT NULL CONSTRAINT DF_PcComponents_ImageUrl DEFAULT N'/images/pixel-mascot.svg',
    IsActive BIT NOT NULL CONSTRAINT DF_PcComponents_IsActive DEFAULT 1,
    PriceUpdatedAt DATETIME2 NOT NULL CONSTRAINT DF_PcComponents_PriceUpdatedAt DEFAULT GETUTCDATE(),
    PriceSource NVARCHAR(100) NULL CONSTRAINT DF_PcComponents_PriceSource DEFAULT N'Giá tham khảo thị trường VN',
    CONSTRAINT PK_PcComponents PRIMARY KEY (Id),
    CONSTRAINT CK_PcComponents_Category CHECK (Category IN (N'CPU', N'Mainboard', N'RAM', N'VGA', N'SSD', N'PSU', N'Case', N'Monitor')),
    CONSTRAINT CK_PcComponents_Price CHECK (PriceVnd > 0),
    CONSTRAINT CK_PcComponents_Score CHECK (PerformanceScore BETWEEN 1 AND 100)
);
GO

CREATE INDEX IX_PcComponents_Category_Socket ON dbo.PcComponents (Category, Socket, RamType);
GO

-- 3.6. Bảng Cấu hình PC đã lưu
CREATE TABLE dbo.SavedBuilds (
    Id INT IDENTITY(1,1) NOT NULL,
    UserId NVARCHAR(450) NULL,
    MajorId INT NULL,
    BuildName NVARCHAR(150) NOT NULL,
    ShareCode NVARCHAR(16) NOT NULL,
    TotalPrice DECIMAL(18,0) NOT NULL,
    TotalWattage INT NOT NULL,
    Notes NVARCHAR(500) NULL,
    IsPublic BIT NOT NULL CONSTRAINT DF_SavedBuilds_IsPublic DEFAULT 0,
    LikesCount INT NOT NULL CONSTRAINT DF_SavedBuilds_LikesCount DEFAULT 0,
    CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_SavedBuilds_CreatedAt DEFAULT GETUTCDATE(),
    CONSTRAINT PK_SavedBuilds PRIMARY KEY (Id),
    CONSTRAINT UQ_SavedBuilds_ShareCode UNIQUE (ShareCode),
    CONSTRAINT FK_SavedBuilds_AspNetUsers FOREIGN KEY (UserId) REFERENCES dbo.AspNetUsers (Id) ON DELETE SET NULL,
    CONSTRAINT FK_SavedBuilds_Majors FOREIGN KEY (MajorId) REFERENCES dbo.Majors (Id) ON DELETE SET NULL
);
GO

-- 3.7. Bảng Chi tiết linh kiện trong cấu hình PC đã lưu
CREATE TABLE dbo.SavedBuildItems (
    Id INT IDENTITY(1,1) NOT NULL,
    SavedBuildId INT NOT NULL,
    PcComponentId INT NOT NULL,
    SlotCategory NVARCHAR(30) NOT NULL,
    Quantity INT NOT NULL CONSTRAINT DF_SavedBuildItems_Quantity DEFAULT 1,
    UnitPriceVnd DECIMAL(18,0) NOT NULL,
    CONSTRAINT PK_SavedBuildItems PRIMARY KEY (Id),
    CONSTRAINT FK_SavedBuildItems_SavedBuilds FOREIGN KEY (SavedBuildId) REFERENCES dbo.SavedBuilds (Id) ON DELETE CASCADE,
    CONSTRAINT FK_SavedBuildItems_PcComponents FOREIGN KEY (PcComponentId) REFERENCES dbo.PcComponents (Id)
);
GO

-- 3.8. Bảng Laptop yêu thích của Sinh viên
CREATE TABLE dbo.FavoriteLaptops (
    Id INT IDENTITY(1,1) NOT NULL,
    UserId NVARCHAR(450) NOT NULL,
    LaptopId INT NOT NULL,
    PersonalNote NVARCHAR(300) NULL,
    CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_FavoriteLaptops_CreatedAt DEFAULT GETUTCDATE(),
    CONSTRAINT PK_FavoriteLaptops PRIMARY KEY (Id),
    CONSTRAINT UQ_FavoriteLaptops_User_Laptop UNIQUE (UserId, LaptopId),
    CONSTRAINT FK_FavoriteLaptops_AspNetUsers FOREIGN KEY (UserId) REFERENCES dbo.AspNetUsers (Id) ON DELETE CASCADE,
    CONSTRAINT FK_FavoriteLaptops_Laptops FOREIGN KEY (LaptopId) REFERENCES dbo.Laptops (Id) ON DELETE CASCADE
);
GO

-- 3.9. Bảng Nhật ký tư vấn (Thống kê Admin & Lịch sử sinh viên)
CREATE TABLE dbo.ConsultationLogs (
    Id INT IDENTITY(1,1) NOT NULL,
    UserId NVARCHAR(450) NULL,
    MajorId INT NOT NULL,
    BudgetVnd DECIMAL(18,0) NOT NULL,
    [Type] NVARCHAR(30) NOT NULL,
    SelectedSoftwareIds NVARCHAR(200) NULL,
    Priority NVARCHAR(50) NULL,
    RecommendedResultsJson NVARCHAR(MAX) NULL,
    CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_ConsultationLogs_CreatedAt DEFAULT GETUTCDATE(),
    CONSTRAINT PK_ConsultationLogs PRIMARY KEY (Id),
    CONSTRAINT CK_ConsultationLogs_Type CHECK ([Type] IN (N'LaptopAdvisor', N'AutoBuildPC', N'ManualBuildPC')),
    CONSTRAINT FK_ConsultationLogs_AspNetUsers FOREIGN KEY (UserId) REFERENCES dbo.AspNetUsers (Id) ON DELETE SET NULL,
    CONSTRAINT FK_ConsultationLogs_Majors FOREIGN KEY (MajorId) REFERENCES dbo.Majors (Id)
);
GO

-- 3.10. Bảng Lượt thích Cấu hình Cộng đồng (theo Tài khoản)
CREATE TABLE dbo.SavedBuildLikes (
    UserId NVARCHAR(450) NOT NULL,
    SavedBuildId INT NOT NULL,
    CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_SavedBuildLikes_CreatedAt DEFAULT GETUTCDATE(),
    CONSTRAINT PK_SavedBuildLikes PRIMARY KEY (UserId, SavedBuildId),
    CONSTRAINT FK_SavedBuildLikes_AspNetUsers FOREIGN KEY (UserId) REFERENCES dbo.AspNetUsers (Id) ON DELETE CASCADE,
    CONSTRAINT FK_SavedBuildLikes_SavedBuilds FOREIGN KEY (SavedBuildId) REFERENCES dbo.SavedBuilds (Id) ON DELETE CASCADE
);
GO

-- 3.11. Bảng Đánh giá độ hài lòng người dùng (👍 / 👎)
CREATE TABLE dbo.RecommendationFeedbacks (
    Id INT IDENTITY(1,1) NOT NULL,
    UserId NVARCHAR(450) NULL,
    FeatureType NVARCHAR(30) NOT NULL,
    TargetId INT NULL,
    MajorId INT NULL,
    IsHelpful BIT NOT NULL,
    Comment NVARCHAR(300) NULL,
    CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_RecommendationFeedbacks_CreatedAt DEFAULT GETUTCDATE(),
    CONSTRAINT PK_RecommendationFeedbacks PRIMARY KEY (Id),
    CONSTRAINT CK_RecommendationFeedbacks_FeatureType CHECK (FeatureType IN (N'LaptopAdvisor', N'PcBuilder', N'AiChat')),
    CONSTRAINT FK_RecommendationFeedbacks_AspNetUsers FOREIGN KEY (UserId) REFERENCES dbo.AspNetUsers (Id) ON DELETE SET NULL,
    CONSTRAINT FK_RecommendationFeedbacks_Majors FOREIGN KEY (MajorId) REFERENCES dbo.Majors (Id) ON DELETE SET NULL
);
GO

CREATE INDEX IX_ConsultationLogs_MajorId_CreatedAt ON dbo.ConsultationLogs (MajorId, CreatedAt);
GO

/* ============================================================================
   4. DỮ LIỆU MẪU THỰC TẾ TẠI VIỆT NAM (VNĐ)
   ============================================================================ */

-- 4.1. 5 Ngành học phổ biến
INSERT INTO dbo.Majors (Code, Name, Description, IconName,
    WeightCpu, WeightGpu, WeightRam, WeightPortability, WeightDisplay, WeightPrice,
    BudgetCpuPct, BudgetGpuPct, BudgetMainPct, BudgetRamPct, BudgetSsdPct, BudgetPsuPct, BudgetCasePct)
VALUES
(N'IT', N'Công nghệ Thông tin', N'Lập trình web, mobile, chạy Docker, máy ảo, IDE nặng như Android Studio và IntelliJ.', N'pixel-it.svg',
    30, 10, 25, 15, 10, 10,
    28, 18, 15, 15, 10, 8, 6),
(N'GRAPHIC', N'Thiết kế Đồ họa & Multimedia', N'Dựng phim Premiere, thiết kế 2D/3D Photoshop, Illustrator, Blender; ưu tiên màn hình chuẩn màu và GPU.', N'pixel-graphic.svg',
    20, 25, 20, 5, 25, 5,
    24, 32, 12, 13, 8, 6, 5),
(N'ARCH_ENG', N'Kiến trúc / Kỹ thuật', N'Vẽ kỹ thuật AutoCAD, mô hình BIM Revit, render 3D nặng; cần CPU đơn/đa nhân cao và GPU rời.', N'pixel-arch.svg',
    25, 30, 20, 5, 15, 5,
    25, 35, 11, 12, 7, 6, 4),
(N'ECONOMICS', N'Kinh tế / Quản trị', N'Phân tích dữ liệu SPSS, Excel lớn, thuyết trình, di chuyển nhiều giữa giảng đường và làm nhóm.', N'pixel-econ.svg',
    15, 5, 15, 30, 15, 20,
    28, 12, 18, 15, 12, 8, 7),
(N'OFFICE', N'Hành chính / Văn phòng', N'Soạn thảo văn bản, học trực tuyến, xử lý tài liệu Office, tối ưu chi phí và độ bền pin.', N'pixel-office.svg',
    15, 5, 15, 25, 15, 25,
    28, 10, 18, 15, 13, 9, 7);
GO

-- 4.2. 12 Phần mềm học tập phổ biến
INSERT INTO dbo.Softwares (Name, Category, MinRamGb, RecRamGb, MinCpuScore, RecCpuScore, MinGpuScore, RecGpuScore, NeedDedicatedGpu, Description)
VALUES
(N'VS Code', N'Lập trình', 8, 16, 40, 60, 20, 30, 0, N'Trình soạn thảo mã nguồn nhẹ, chạy mượt trên hầu hết laptop hiện đại.'),
(N'Docker', N'Lập trình', 16, 16, 55, 72, 20, 30, 0, N'Chạy container và microservices; tiêu tốn nhiều RAM và nhân CPU.'),
(N'Android Studio', N'Lập trình', 16, 16, 60, 74, 25, 40, 0, N'IDE phát triển Android kèm máy ảo Emulator rất ngốn RAM và CPU.'),
(N'IntelliJ IDEA', N'Lập trình', 8, 16, 50, 70, 20, 30, 0, N'IDE Java/Spring Boot chuyên sâu, cần RAM >= 16GB cho dự án lớn.'),
(N'AutoCAD', N'Kỹ thuật 2D/3D', 8, 16, 55, 75, 35, 60, 0, N'Vẽ bản vẽ kỹ thuật 2D/3D, ưu tiên xung nhịp CPU và RAM ổn định.'),
(N'Revit', N'Kỹ thuật BIM', 16, 16, 65, 75, 55, 70, 1, N'Thiết kế kiến trúc BIM 3D nặng, bắt buộc GPU rời và RAM tối thiểu 16GB.'),
(N'Blender', N'Đồ họa 3D', 16, 16, 60, 75, 60, 70, 1, N'Dựng hình và render 3D Cycles/Eevee, đòi hỏi card đồ họa rời mạnh.'),
(N'Adobe Premiere Pro', N'Dựng phim', 16, 16, 62, 75, 55, 70, 1, N'Biên tập video Full HD/4K, cần GPU rời tăng tốc render và RAM 16GB+.'),
(N'Adobe Photoshop', N'Đồ họa 2D', 8, 16, 45, 68, 30, 50, 0, N'Chỉnh sửa ảnh nhiều layer, cần màn hình phủ màu sRGB cao.'),
(N'Adobe Illustrator', N'Đồ họa Vector', 8, 16, 45, 65, 25, 45, 0, N'Thiết kế đồ họa vector, logo, ấn phẩm in ấn.'),
(N'SPSS', N'Phân tích dữ liệu', 8, 16, 40, 60, 20, 25, 0, N'Thống kê và xử lý dữ liệu kinh tế - xã hội, không cần GPU rời.'),
(N'MS Office', N'Văn phòng', 8, 8, 30, 50, 15, 25, 0, N'Word, Excel, PowerPoint học tập và làm báo cáo hàng ngày.');
GO

-- 4.3. Ánh xạ Ngành học - Phần mềm thường dùng
INSERT INTO dbo.MajorSoftwares (MajorId, SoftwareId, IsCore)
SELECT m.Id, s.Id, 1
FROM dbo.Majors m
JOIN dbo.Softwares s ON
    (m.Code = N'IT' AND s.Name IN (N'VS Code', N'Docker', N'Android Studio', N'IntelliJ IDEA')) OR
    (m.Code = N'GRAPHIC' AND s.Name IN (N'Adobe Photoshop', N'Adobe Illustrator', N'Adobe Premiere Pro', N'Blender')) OR
    (m.Code = N'ARCH_ENG' AND s.Name IN (N'AutoCAD', N'Revit', N'Blender', N'Adobe Photoshop')) OR
    (m.Code = N'ECONOMICS' AND s.Name IN (N'MS Office', N'SPSS', N'VS Code')) OR
    (m.Code = N'OFFICE' AND s.Name IN (N'MS Office'));
GO

-- 4.4. 28 Mẫu Laptop phổ biến tại Việt Nam (11.5 triệu - 38 triệu VNĐ)
INSERT INTO dbo.Laptops (Brand, Model, PriceVnd, CpuName, CpuScore, GpuName, GpuScore, HasDedicatedGpu, RamGb, SsdGb, ScreenSizeInch, ColorGamutPercent, WeightKg, BatteryHours, PortabilityScore, DisplayScore, ImageUrl, Description)
VALUES
(N'MSI', N'Modern 14 C12MO-660VN', 11490000, N'Intel Core i5-1235U', 62, N'Intel Iris Xe Graphics', 34, 0, 16, 512, 14.0, 65, 1.40, 7.5, 86, 62, N'/images/laptops/modern-14-c12mo-660vn.jpg', N'Ultrabook giá sinh viên có sẵn 16GB RAM, gọn nhẹ mang đi học hàng ngày.'),
(N'Lenovo', N'IdeaPad Slim 3 15IAH8', 12490000, N'Intel Core i5-12450H', 68, N'Intel UHD Graphics', 28, 0, 16, 512, 15.6, 65, 1.62, 7.0, 76, 62, N'/images/laptops/ideapad-slim-3-15iah8.jpg', N'Chip dòng H hiệu năng cao trong tầm giá rẻ, phù hợp sinh viên CNTT mới vào ngành.'),
(N'HP', N'15s-fq5229TU', 12890000, N'Intel Core i5-1235U', 62, N'Intel Iris Xe Graphics', 34, 0, 8, 512, 15.6, 65, 1.69, 7.5, 74, 60, N'/images/laptops/15s-fq5229tu.jpg', N'Laptop văn phòng màn hình lớn 15.6 inch, bàn phím số tiện nhập liệu.'),
(N'Acer', N'Aspire 5 A515-58P', 13290000, N'Intel Core i5-1335U', 66, N'Intel Iris Xe Graphics', 35, 0, 16, 512, 15.6, 65, 1.70, 8.0, 74, 62, N'/images/laptops/aspire-5-a515-58p.jpg', N'Hiệu năng ổn định thế hệ 13, 16GB RAM đa nhiệm văn phòng và code cơ bản.'),
(N'Asus', N'Vivobook 15 OLED A1505VA', 14990000, N'Intel Core i5-13500H', 76, N'Intel Iris Xe Graphics', 36, 0, 16, 512, 15.6, 100, 1.70, 7.0, 73, 94, N'/images/laptops/vivobook-15-oled-a1505va.jpg', N'Màn hình OLED 100% DCI-P3 rực rỡ kết hợp CPU i5 dòng H mạnh mẽ.'),
(N'Dell', N'Inspiron 15 3530', 14490000, N'Intel Core i5-1335U', 66, N'Intel Iris Xe Graphics', 35, 0, 16, 512, 15.6, 65, 1.65, 7.5, 75, 64, N'/images/laptops/inspiron-15-3530.jpg', N'Thiết kế bền bỉ chuẩn Dell, phù hợp sinh viên kinh tế và văn phòng.'),
(N'Acer', N'Aspire 7 A715-76G-5806', 15990000, N'Intel Core i5-12450H', 68, N'NVIDIA GeForce RTX 2050 4GB', 58, 1, 16, 512, 15.6, 65, 2.10, 5.5, 52, 65, N'/images/laptops/aspire-7-a715-76g-5806.jpg', N'Laptop có GPU rời RTX giá tiếp cận nhất cho sinh viên kỹ thuật, dựng hình nhẹ.'),
(N'Lenovo', N'ThinkPad E14 Gen 5', 17490000, N'Intel Core i5-1340P', 71, N'Intel Iris Xe Graphics', 36, 0, 16, 512, 14.0, 100, 1.41, 9.0, 88, 84, N'/images/laptops/thinkpad-e14-gen-5.jpg', N'Bàn phím ThinkPad gõ cực sướng, độ bền chuẩn quân đội cho dân lập trình.'),
(N'HP', N'Pavilion Aero 13-be2098AU', 17990000, N'AMD Ryzen 7 7735U', 74, N'AMD Radeon 680M', 44, 0, 16, 512, 13.3, 100, 0.99, 10.5, 97, 88, N'/images/laptops/pavilion-aero-13-be2098au.jpg', N'Siêu nhẹ dưới 1kg, màn 100% sRGB, pin trâu cho sinh viên di chuyển liên tục.'),
(N'Acer', N'Swift Go 14 AI SFG14-73', 18990000, N'Intel Core Ultra 5 125H', 79, N'Intel Arc Graphics', 48, 0, 16, 512, 14.0, 100, 1.32, 10.0, 90, 90, N'/images/laptops/swift-go-14-ai-sfg14-73.jpg', N'Màn hình 2.8K OLED sắc nét, chip Core Ultra tiết kiệm pin và xử lý AI tốt.'),
(N'Apple', N'MacBook Air M2 13 inch (16GB/256GB)', 21990000, N'Apple M2 8-Core', 80, N'Apple 8-Core GPU', 52, 0, 16, 256, 13.6, 100, 1.24, 15.0, 96, 94, N'/images/laptops/macbook-air-m2-13-inch-16gb-256gb.jpg', N'Pin 15 tiếng, màn Liquid Retina chuẩn màu, chạy mượt VS Code, Photoshop và thiết kế 2D.'),
(N'Lenovo', N'LOQ 15IAX9 (83GS001RVN)', 19490000, N'Intel Core i5-12450HX', 75, N'NVIDIA GeForce RTX 3050 6GB', 68, 1, 16, 512, 15.6, 100, 2.38, 4.5, 44, 84, N'/images/laptops/loq-15iax9-83gs001rvn.jpg', N'Màn hình 100% sRGB hiếm có ở phân khúc dưới 20tr, RTX 3050 6GB làm đồ họa & AutoCAD tốt.'),
(N'Asus', N'TUF Gaming F15 FX507ZC4', 19990000, N'Intel Core i5-12500H', 77, N'NVIDIA GeForce RTX 3050 4GB', 65, 1, 16, 512, 15.6, 65, 2.20, 5.0, 48, 70, N'/images/laptops/tuf-gaming-f15-fx507zc4.jpg', N'Tản nhiệt khỏe, CPU 12 nhân mạnh mẽ cho lập trình Docker và AutoCAD 2D/3D.'),
(N'HP', N'Victus 16-r0226TX', 21490000, N'Intel Core i5-13500H', 78, N'NVIDIA GeForce RTX 4050 6GB', 78, 1, 16, 512, 16.1, 65, 2.31, 5.5, 46, 72, N'/images/laptops/victus-16-r0226tx.jpg', N'RTX 4050 6GB mạnh mẽ cho Revit, Blender và render video trong tầm giá 21 triệu.'),
(N'Asus', N'Zenbook 14 OLED UX3405MA', 22490000, N'Intel Core Ultra 5 125H', 79, N'Intel Arc Graphics', 48, 0, 16, 512, 14.0, 100, 1.20, 11.5, 93, 95, N'/images/laptops/zenbook-14-oled-ux3405ma.png', N'Thiết kế kim loại sang trọng chỉ 1.2kg, màn OLED 120Hz chuẩn màu đồ họa 2D.'),
(N'Dell', N'Inspiron 14 Plus 7430', 20990000, N'Intel Core i7-13620H', 83, N'Intel UHD Graphics', 32, 0, 16, 1024, 14.0, 100, 1.66, 8.0, 78, 88, N'/images/laptops/inspiron-14-plus-7430.jpg', N'SSD 1TB rộng rãi, CPU i7 dòng H mạnh mẽ cho sinh viên IT cần lưu nhiều máy ảo.'),
(N'Acer', N'Nitro V ANV15-51-58AN', 21990000, N'Intel Core i5-13420H', 75, N'NVIDIA GeForce RTX 4050 6GB', 78, 1, 16, 512, 15.6, 65, 2.11, 5.0, 50, 70, N'/images/laptops/nitro-v-anv15-51-58an.jpg', N'Hiệu năng GPU RTX 4050 vượt trội trong tầm giá, thích hợp Kiến trúc và Render.'),
(N'Lenovo', N'ThinkPad T14 Gen 4', 25990000, N'Intel Core i5-1345U', 73, N'Intel Iris Xe Graphics', 36, 0, 16, 512, 14.0, 100, 1.32, 11.0, 91, 86, N'/images/laptops/thinkpad-t14-gen-4.jpg', N'Dòng doanh nhân cao cấp siêu bền, chạy Linux/Docker cực ổn định.'),
(N'Apple', N'MacBook Air M3 13 inch (16GB/512GB)', 27990000, N'Apple M3 8-Core', 86, N'Apple 10-Core GPU', 58, 0, 16, 512, 13.6, 100, 1.24, 15.5, 96, 95, N'/images/laptops/macbook-air-m3-13-inch-16gb-512gb.jpg', N'Chip M3 mạnh mẽ, không quạt êm ái, pin cả ngày cho lập trình và thiết kế 2D.'),
(N'Lenovo', N'LOQ 15ARP9 (83JC003YVN)', 24990000, N'AMD Ryzen 7 7435HS', 82, N'NVIDIA GeForce RTX 4060 8GB', 88, 1, 24, 512, 15.6, 100, 2.38, 4.0, 44, 86, N'/images/laptops/loq-15arp9-83jc003yvn.jpg', N'24GB RAM và RTX 4060 8GB cân mượt Blender, Revit, Premiere 4K và Android Studio.'),
(N'Asus', N'TUF Gaming A15 FA507NV', 25490000, N'AMD Ryzen 7 7735HS', 81, N'NVIDIA GeForce RTX 4060 8GB', 88, 1, 16, 512, 15.6, 100, 2.20, 6.5, 52, 85, N'/images/laptops/tuf-gaming-a15-fa507nv.jpg', N'Cấu hình RTX 4060 kèm màn 100% sRGB, cân bằng tốt giữa kỹ thuật 3D và pin khá.'),
(N'Lenovo', N'Yoga Slim 7 14IMH9', 26490000, N'Intel Core Ultra 7 155H', 88, N'Intel Arc Graphics', 52, 0, 32, 512, 14.0, 100, 1.39, 10.5, 89, 95, N'/images/laptops/yoga-slim-7-14imh9.jpg', N'Sẵn 32GB RAM + Core Ultra 7 trong thân máy 1.39kg, cực kỳ lý tưởng cho Docker/AI.'),
(N'Gigabyte', N'G5 KF5 (53VN353SH)', 23990000, N'Intel Core i5-13500H', 78, N'NVIDIA GeForce RTX 4060 8GB', 87, 1, 16, 512, 15.6, 65, 1.98, 4.0, 56, 70, N'/images/laptops/g5-kf5-53vn353sh.jpg', N'Laptop RTX 4060 nhẹ dưới 2kg, tối ưu p/p cho sinh viên render 3D.'),
(N'Dell', N'Latitude 5440', 24490000, N'Intel Core i7-1355U', 76, N'Intel Iris Xe Graphics', 36, 0, 16, 512, 14.0, 100, 1.39, 10.0, 88, 84, N'/images/laptops/latitude-5440.jpg', N'Độ ổn định cao, cổng kết nối đầy đủ cho môi trường doanh nghiệp và giảng đường.'),
(N'Dell', N'XPS 13 9340', 36990000, N'Intel Core Ultra 7 155H', 88, N'Intel Arc Graphics', 52, 0, 16, 512, 13.4, 100, 1.19, 12.0, 95, 96, N'/images/laptops/xps-13-9340.jpg', N'Ultrabook flagship gia công CNC nguyên khối, màn hình viền siêu mỏng chuẩn màu.'),
(N'Apple', N'MacBook Pro 14 M3 (16GB/512GB)', 37490000, N'Apple M3 8-Core', 87, N'Apple 10-Core GPU', 60, 0, 16, 512, 14.2, 100, 1.55, 17.0, 88, 99, N'/images/laptops/macbook-pro-14-m3-16gb-512gb.jpg', N'Màn hình Mini-LED XDR 120Hz đỉnh cao cho chỉnh sửa ảnh/video chuyên nghiệp.'),
(N'Asus', N'ROG Zephyrus G14 GA402NV', 34990000, N'AMD Ryzen 7 7735HS', 82, N'NVIDIA GeForce RTX 4060 8GB', 88, 1, 16, 1024, 14.0, 100, 1.65, 8.0, 79, 96, N'/images/laptops/rog-zephyrus-g14-ga402nv.jpg', N'Hiếm hoi vừa nhỏ gọn 1.65kg vừa có RTX 4060 và màn 2K+ 100% DCI-P3.'),
(N'Lenovo', N'Legion Slim 5 16AHP9', 35990000, N'AMD Ryzen 7 8845HS', 90, N'NVIDIA GeForce RTX 4060 8GB', 90, 1, 32, 1024, 16.0, 100, 2.30, 6.0, 49, 94, N'/images/laptops/legion-slim-5-16ahp9.jpg', N'Workstation di động 32GB RAM, 1TB SSD, màn 2K 165Hz cân mọi đồ án Kiến trúc/Đồ họa.');
GO

-- Đánh dấu các mẫu Ultrabook / MacBook dùng RAM hàn chết (không nâng cấp thêm được)
UPDATE dbo.Laptops
SET IsRamUpgradeable = 0
WHERE Model LIKE N'%MacBook%'
   OR Model LIKE N'%Zenbook 14 OLED%'
   OR Model LIKE N'%Swift Go 14 AI%'
   OR Model LIKE N'%Pavilion Aero 13%'
   OR Model LIKE N'%Yoga Slim 7%'
   OR Model LIKE N'%XPS 13 9340%';
GO

-- 4.5. 64 Linh kiện PC thật phổ biến tại Việt Nam (8 danh mục)
INSERT INTO dbo.PcComponents (Name, Brand, Category, PriceVnd, Socket, RamType, FormFactor, TdpWatt, PsuWattage, PerformanceScore, SpecsSummary, ImageUrl)
VALUES
(N'Intel Core i3-12100F', N'Intel', N'CPU', 2190000, N'LGA1700', N'DDR4/DDR5', NULL, 58, 0, 56, N'4 nhân 8 luồng, Turbo 4.3GHz, không iGPU', N'/images/components/cpu-intel-core-i3-12100f.jpg'),
(N'Intel Core i5-12400F', N'Intel', N'CPU', 3190000, N'LGA1700', N'DDR4/DDR5', NULL, 65, 0, 68, N'6 nhân 12 luồng, Turbo 4.4GHz, quốc dân tầm trung', N'/images/components/cpu-intel-core-i5-12400f.jpg'),
(N'Intel Core i5-13400F', N'Intel', N'CPU', 4490000, N'LGA1700', N'DDR4/DDR5', NULL, 65, 0, 75, N'10 nhân 16 luồng (6P+4E), đa nhiệm mượt', N'/images/components/cpu-intel-core-i5-13400f.jpg'),
(N'Intel Core i5-14400F', N'Intel', N'CPU', 4990000, N'LGA1700', N'DDR4/DDR5', NULL, 65, 0, 78, N'10 nhân 16 luồng, Turbo 4.7GHz', N'/images/components/cpu-intel-core-i5-14400f.jpg'),
(N'Intel Core i7-13700K', N'Intel', N'CPU', 9490000, N'LGA1700', N'DDR4/DDR5', NULL, 125, 0, 91, N'16 nhân 24 luồng, render & compile cực nhanh', N'/images/components/cpu-intel-core-i7-13700k.jpg'),
(N'AMD Ryzen 5 5600', N'AMD', N'CPU', 2890000, N'AM4', N'DDR4', NULL, 65, 0, 67, N'6 nhân 12 luồng, tiết kiệm điện, hiệu năng/giá tốt', N'/images/components/cpu-amd-ryzen-5-5600.jpg'),
(N'AMD Ryzen 7 5700X', N'AMD', N'CPU', 4190000, N'AM4', N'DDR4', NULL, 65, 0, 77, N'8 nhân 16 luồng, đa nhân khỏe cho render/VM', N'/images/components/cpu-amd-ryzen-7-5700x.jpg'),
(N'AMD Ryzen 5 7500F', N'AMD', N'CPU', 3990000, N'AM5', N'DDR5', NULL, 65, 0, 78, N'6 nhân 12 luồng Zen 4, hỗ trợ DDR5 & PCIe 5.0', N'/images/components/cpu-amd-ryzen-5-7500f.jpg'),
(N'AMD Ryzen 7 7700', N'AMD', N'CPU', 6890000, N'AM5', N'DDR5', NULL, 65, 0, 86, N'8 nhân 16 luồng Zen 4, mát mẻ, có iGPU', N'/images/components/cpu-amd-ryzen-7-7700.jpg'),
(N'AMD Ryzen 7 7800X3D', N'AMD', N'CPU', 10290000, N'AM5', N'DDR5', NULL, 120, 0, 95, N'8 nhân 16 luồng 3D V-Cache, đỉnh cao hiệu năng', N'/images/components/cpu-amd-ryzen-7-7800x3d.jpg'),

(N'ASUS PRIME H610M-K D4', N'ASUS', N'Mainboard', 1890000, N'LGA1700', N'DDR4', N'mATX', 35, 0, 52, N'LGA1700, 2 khe DDR4, 1 khe M.2 NVMe', N'/images/components/mainboard-asus-prime-h610m-k-d4.jpg'),
(N'MSI PRO B760M-E DDR4', N'MSI', N'Mainboard', 2590000, N'LGA1700', N'DDR4', N'mATX', 40, 0, 65, N'LGA1700, DDR4, tản VRM tốt cho i5', N'/images/components/mainboard-msi-pro-b760m-e-ddr4.jpg'),
(N'GIGABYTE B760M GAMING X DDR4', N'GIGABYTE', N'Mainboard', 3190000, N'LGA1700', N'DDR4', N'mATX', 45, 0, 72, N'LGA1700, 4 khe DDR4, 2 khe M.2, LAN 2.5Gb', N'/images/components/mainboard-gigabyte-b760m-gaming-x-ddr4.jpg'),
(N'MSI B760M GAMING PLUS WIFI DDR5', N'MSI', N'Mainboard', 3790000, N'LGA1700', N'DDR5', N'mATX', 45, 0, 78, N'LGA1700, DDR5, Wi-Fi 6E tích hợp', N'/images/components/mainboard-msi-b760m-gaming-plus-wifi-ddr5.jpg'),
(N'ASUS TUF GAMING B760-PLUS WIFI D5', N'ASUS', N'Mainboard', 4890000, N'LGA1700', N'DDR5', N'ATX', 50, 0, 85, N'LGA1700, ATX full size, VRM 12+1 phase cho i7', N'/images/components/mainboard-asus-tuf-gaming-b760-plus-wifi-d5.jpg'),
(N'GIGABYTE B550M DS3H', N'GIGABYTE', N'Mainboard', 2290000, N'AM4', N'DDR4', N'mATX', 40, 0, 66, N'AM4, 4 khe DDR4, PCIe 4.0, 2 khe M.2', N'/images/components/mainboard-gigabyte-b550m-ds3h.jpg'),
(N'MSI MPG B550 GAMING PLUS', N'MSI', N'Mainboard', 3390000, N'AM4', N'DDR4', N'ATX', 45, 0, 76, N'AM4, ATX, VRM khỏe cho Ryzen 7 5700X', N'/images/components/mainboard-msi-mpg-b550-gaming-plus.jpg'),
(N'ASROCK B650M-HDV/M.2', N'ASRock', N'Mainboard', 3190000, N'AM5', N'DDR5', N'mATX', 45, 0, 74, N'AM5, DDR5, VRM 8+2+1 phase giá tốt', N'/images/components/mainboard-asrock-b650m-hdv-m-2.jpg'),
(N'MSI PRO B650M-A WIFI', N'MSI', N'Mainboard', 4290000, N'AM5', N'DDR5', N'mATX', 45, 0, 82, N'AM5, 4 khe DDR5, Wi-Fi 6E, 2 M.2 tản nhiệt', N'/images/components/mainboard-msi-pro-b650m-a-wifi.jpg'),
(N'ASUS ROG STRIX B650E-I GAMING WIFI', N'ASUS', N'Mainboard', 6990000, N'AM5', N'DDR5', N'ITX', 45, 0, 90, N'AM5, Mini-ITX siêu gọn, PCIe 5.0', N'/images/components/mainboard-asus-rog-strix-b650e-i-gaming-wifi.jpg'),

(N'Kingston Fury Beast 16GB (2x8GB) DDR4 3200', N'Kingston', N'RAM', 990000, NULL, N'DDR4', NULL, 5, 0, 62, N'16GB Dual Channel DDR4 Bus 3200MHz CL16', N'/images/components/ram-kingston-fury-beast-16gb-2x8gb-ddr4-3200.jpg'),
(N'Corsair Vengeance LPX 16GB (2x8GB) DDR4 3200', N'Corsair', N'RAM', 1090000, NULL, N'DDR4', NULL, 5, 0, 64, N'16GB DDR4 Low Profile dễ lắp tản khí lớn', N'/images/components/ram-corsair-vengeance-lpx-16gb-2x8gb-ddr4-3200.jpg'),
(N'G.Skill Ripjaws V 32GB (2x16GB) DDR4 3200', N'G.Skill', N'RAM', 1790000, NULL, N'DDR4', NULL, 8, 0, 80, N'32GB DDR4 cho Docker, máy ảo và đồ họa', N'/images/components/ram-g-skill-ripjaws-v-32gb-2x16gb-ddr4-3200.jpg'),
(N'Kingston Fury Beast 32GB (2x16GB) DDR4 3600', N'Kingston', N'RAM', 1990000, NULL, N'DDR4', NULL, 8, 0, 83, N'32GB DDR4 Bus 3600MHz tối ưu Ryzen AM4', N'/images/components/ram-kingston-fury-beast-32gb-2x16gb-ddr4-3600.jpg'),
(N'Kingston Fury Beast 16GB (1x16GB) DDR5 5600', N'Kingston', N'RAM', 1390000, NULL, N'DDR5', NULL, 6, 0, 72, N'16GB DDR5 5600MHz dễ nâng cấp thêm 1 thanh', N'/images/components/ram-kingston-fury-beast-16gb-1x16gb-ddr5-5600.jpg'),
(N'Corsair Vengeance 32GB (2x16GB) DDR5 5600', N'Corsair', N'RAM', 2690000, NULL, N'DDR5', NULL, 8, 0, 88, N'32GB Dual Channel DDR5 tốc độ cao', N'/images/components/ram-corsair-vengeance-32gb-2x16gb-ddr5-5600.jpg'),
(N'G.Skill Trident Z5 Neo 32GB (2x16GB) DDR5 6000', N'G.Skill', N'RAM', 3190000, NULL, N'DDR5', NULL, 10, 0, 94, N'32GB DDR5 6000MHz EXPO chuẩn cho AMD AM5', N'/images/components/ram-g-skill-trident-z5-neo-32gb-2x16gb-ddr5-6000.jpg'),
(N'TeamGroup T-Force Delta RGB 32GB DDR5 6000', N'TeamGroup', N'RAM', 2890000, NULL, N'DDR5', NULL, 10, 0, 91, N'32GB DDR5 6000MHz CL30 có LED RGB', N'/images/components/ram-teamgroup-t-force-delta-rgb-32gb-ddr5-6000.jpg'),

(N'ASUS Phoenix GTX 1650 4GB GDDR6', N'ASUS', N'VGA', 3590000, NULL, NULL, NULL, 75, 0, 45, N'4GB GDDR6, không cần nguồn phụ, xuất đa màn hình & CAD 2D', N'/images/components/vga-asus-phoenix-gtx-1650-4gb-gddr6.jpg'),
(N'Gigabyte GeForce RTX 3050 Windforce OC 6GB', N'GIGABYTE', N'VGA', 4790000, NULL, NULL, NULL, 70, 0, 56, N'6GB GDDR6, hỗ trợ CUDA & DLSS cho học đồ họa', N'/images/components/vga-gigabyte-geforce-rtx-3050-windforce-oc-6gb.jpg'),
(N'ASRock Radeon RX 6600 Challenger D 8GB', N'ASRock', N'VGA', 4990000, NULL, NULL, NULL, 132, 0, 64, N'8GB GDDR6 hiệu năng/giá xuất sắc tầm 5 triệu', N'/images/components/vga-asrock-radeon-rx-6600-challenger-d-8gb.jpg'),
(N'MSI GeForce RTX 3060 Ventus 2X 12GB OC', N'MSI', N'VGA', 6990000, NULL, NULL, NULL, 170, 0, 72, N'12GB VRAM cực hữu ích cho Blender, Revit và AI/ML', N'/images/components/vga-msi-geforce-rtx-3060-ventus-2x-12gb-oc.jpg'),
(N'ASUS Dual GeForce RTX 4060 OC 8GB', N'ASUS', N'VGA', 7790000, NULL, NULL, NULL, 115, 0, 78, N'Kiến trúc Ada Lovelace siêu tiết kiệm điện, AV1 encode', N'/images/components/vga-asus-dual-geforce-rtx-4060-oc-8gb.jpg'),
(N'Gigabyte Radeon RX 7600 Gaming OC 8GB', N'GIGABYTE', N'VGA', 6890000, NULL, NULL, NULL, 165, 0, 74, N'8GB GDDR6, 3 quạt mát mẻ', N'/images/components/vga-gigabyte-radeon-rx-7600-gaming-oc-8gb.jpg'),
(N'MSI GeForce RTX 4060 Ti Ventus 2X 8GB', N'MSI', N'VGA', 10290000, NULL, NULL, NULL, 160, 0, 84, N'Hiệu năng dựng hình 3D & Premiere 4K mạnh mẽ', N'/images/components/vga-msi-geforce-rtx-4060-ti-ventus-2x-8gb.jpg'),
(N'Gigabyte GeForce RTX 4070 Windforce OC 12GB', N'GIGABYTE', N'VGA', 14990000, NULL, NULL, NULL, 200, 0, 91, N'12GB GDDR6X, xử lý đồ án kiến trúc 3D & AI mượt', N'/images/components/vga-gigabyte-geforce-rtx-4070-windforce-oc-12gb.jpg'),
(N'ASUS TUF Gaming RTX 4070 SUPER 12GB', N'ASUS', N'VGA', 17490000, NULL, NULL, NULL, 220, 0, 96, N'3 quạt TUF cao cấp, render Blender siêu nhanh', N'/images/components/vga-asus-tuf-gaming-rtx-4070-super-12gb.png'),
(N'Sapphire Pulse Radeon RX 7700 XT 12GB', N'Sapphire', N'VGA', 11490000, NULL, NULL, NULL, 245, 0, 87, N'12GB VRAM 192-bit mạnh mẽ phân khúc cận cao cấp', N'/images/components/vga-sapphire-pulse-radeon-rx-7700-xt-12gb.jpg'),

(N'Kingston NV2 500GB PCIe 4.0 NVMe', N'Kingston', N'SSD', 950000, NULL, NULL, NULL, 5, 0, 62, N'M.2 2280 NVMe PCIe 4.0, đọc 3500MB/s', N'/images/components/ssd-kingston-nv2-500gb-pcie-4-0-nvme.jpg'),
(N'WD Blue SN580 500GB PCIe 4.0 NVMe', N'Western Digital', N'SSD', 1150000, NULL, NULL, NULL, 5, 0, 68, N'M.2 2280 NVMe PCIe 4.0, đọc 4000MB/s', N'/images/components/ssd-wd-blue-sn580-500gb-pcie-4-0-nvme.jpg'),
(N'Kingston NV2 1TB PCIe 4.0 NVMe', N'Kingston', N'SSD', 1590000, NULL, NULL, NULL, 5, 0, 75, N'1TB rộng rãi cho Windows + IDE + Source code', N'/images/components/ssd-kingston-nv2-1tb-pcie-4-0-nvme.jpg'),
(N'WD Black SN770 1TB PCIe 4.0 NVMe', N'Western Digital', N'SSD', 2090000, NULL, NULL, NULL, 6, 0, 86, N'Đọc 5150MB/s, bền bỉ cho load project nặng', N'/images/components/ssd-wd-black-sn770-1tb-pcie-4-0-nvme.jpg'),
(N'Samsung 980 PRO 1TB PCIe 4.0 NVMe', N'Samsung', N'SSD', 2590000, NULL, NULL, NULL, 7, 0, 92, N'Đọc 7000MB/s có DRAM cache, chuẩn dựng phim 4K', N'/images/components/ssd-samsung-980-pro-1tb-pcie-4-0-nvme.jpg'),
(N'Lexar NM790 1TB PCIe 4.0 NVMe', N'Lexar', N'SSD', 1890000, NULL, NULL, NULL, 5, 0, 88, N'Đọc 7400MB/s giá tốt, ít tỏa nhiệt', N'/images/components/ssd-lexar-nm790-1tb-pcie-4-0-nvme.jpg'),
(N'Samsung 990 PRO 2TB PCIe 4.0 NVMe', N'Samsung', N'SSD', 4490000, NULL, NULL, NULL, 8, 0, 98, N'2TB siêu tốc 7450MB/s cho kho video & 3D assets', N'/images/components/ssd-samsung-990-pro-2tb-pcie-4-0-nvme.jpg'),

(N'Cooler Master MWE 450 Bronze V2 450W', N'Cooler Master', N'PSU', 950000, NULL, NULL, NULL, 0, 450, 55, N'450W 80 Plus Bronze, phù hợp cấu hình văn phòng/GTX 1650', N'/images/components/psu-cooler-master-mwe-450-bronze-v2-450w.jpg'),
(N'MSI MAG A550BN 550W 80 Plus Bronze', N'MSI', N'PSU', 1150000, NULL, NULL, NULL, 0, 550, 65, N'550W 80 Plus Bronze, DC-to-DC ổn định cho RTX 3050/4060', N'/images/components/psu-msi-mag-a550bn-550w-80-plus-bronze.jpg'),
(N'DeepCool PK650D 650W 80 Plus Bronze', N'DeepCool', N'PSU', 1350000, NULL, NULL, NULL, 0, 650, 74, N'650W 80 Plus Bronze, dư tải cho RTX 3060/4060 Ti', N'/images/components/psu-deepcool-pk650d-650w-80-plus-bronze.jpg'),
(N'Corsair CX650 650W 80 Plus Bronze', N'Corsair', N'PSU', 1490000, NULL, NULL, NULL, 0, 650, 76, N'650W thương hiệu Corsair bền bỉ, dây đen dẹt', N'/images/components/psu-corsair-cx650-650w-80-plus-bronze.jpg'),
(N'MSI MAG A750BN PCIE5 750W', N'MSI', N'PSU', 1890000, NULL, NULL, NULL, 0, 750, 84, N'750W chuẩn ATX 3.0 có đầu 12VHPWR cho RTX 4070', N'/images/components/psu-msi-mag-a750bn-pcie5-750w.jpg'),
(N'Corsair RM750e 750W 80 Plus Gold', N'Corsair', N'PSU', 2690000, NULL, NULL, NULL, 0, 750, 90, N'750W Full Modular 80 Plus Gold, chạy cực êm', N'/images/components/psu-corsair-rm750e-750w-80-plus-gold.jpg'),
(N'ASUS TUF Gaming 850W Gold', N'ASUS', N'PSU', 3390000, NULL, NULL, NULL, 0, 850, 96, N'850W Full Modular 80 Plus Gold ATX 3.0 cho cấu hình cao cấp', N'/images/components/psu-asus-tuf-gaming-850w-gold.jpg'),

(N'Xigmatek NYX 3F (mATX)', N'Xigmatek', N'Case', 650000, NULL, NULL, N'mATX', 0, 0, 60, N'Case mATX kèm sẵn 3 quạt RGB, mặt lưới thoáng khí', N'/images/components/case-xigmatek-nyx-3f-matx.jpg'),
(N'Montech AIR 100 LITE (mATX)', N'Montech', N'Case', 990000, NULL, NULL, N'mATX', 0, 0, 74, N'mATX kính cường lực bản lề, hỗ trợ VGA dài 330mm', N'/images/components/case-montech-air-100-lite-matx.jpg'),
(N'DeepCool CH370 (mATX)', N'DeepCool', N'Case', 1290000, NULL, NULL, N'mATX', 0, 0, 80, N'mATX tối giản hiện đại, có giá đỡ tai nghe & chống xệ VGA', N'/images/components/case-deepcool-ch370-matx.jpg'),
(N'NZXT H5 Flow (ATX)', N'NZXT', N'Case', 2190000, NULL, NULL, N'ATX', 0, 0, 88, N'Case ATX (hỗ trợ cả ATX/mATX) thiết kế luồng gió tối ưu', N'/images/components/case-nzxt-h5-flow-atx.jpg'),
(N'Corsair 4000D Airflow (ATX)', N'Corsair', N'Case', 2290000, NULL, NULL, N'ATX', 0, 0, 90, N'Case ATX rộng rãi, lắp vừa tản nhiệt nước 360mm & VGA lớn', N'/images/components/case-corsair-4000d-airflow-atx.jpg'),
(N'Cooler Master NR200P (ITX)', N'Cooler Master', N'Case', 2190000, NULL, NULL, N'ITX', 0, 0, 86, N'Case Mini-ITX nhỏ gọn để bàn ký túc xá, hỗ trợ VGA 3 slot', N'/images/components/case-cooler-master-nr200p-itx.jpg'),

(N'LG 24MR400-B 24 inch FHD IPS 100Hz', N'LG', N'Monitor', 2390000, NULL, NULL, NULL, 22, 0, 62, N'24" Full HD IPS 100Hz, chống mỏi mắt cho code & văn phòng', N'/images/components/monitor-lg-24mr400-b-24-inch-fhd-ips-100hz.jpg'),
(N'ASUS ProArt PA248QV 24.1 inch IPS 100% sRGB', N'ASUS', N'Monitor', 4890000, NULL, NULL, NULL, 25, 0, 82, N'24.1" 16:10 chuẩn màu Delta E < 2 chuyên đồ họa 2D', N'/images/components/monitor-asus-proart-pa248qv-24-1-inch-ips-100-srgb.jpg'),
(N'Dell UltraSharp U2424H 24 inch FHD 120Hz', N'Dell', N'Monitor', 5990000, NULL, NULL, NULL, 25, 0, 86, N'24" IPS 120Hz 100% sRGB, chân đế xoay dọc đọc code', N'/images/components/monitor-dell-ultrasharp-u2424h-24-inch-fhd-120hz.jpg'),
(N'LG UltraGear 27GS75Q 27 inch 2K IPS 180Hz', N'LG', N'Monitor', 6490000, NULL, NULL, NULL, 35, 0, 88, N'27" QHD 2560x1440 sắc nét, không gian làm việc rộng', N'/images/components/monitor-lg-ultragear-27gs75q-27-inch-2k-ips-180hz.jpg'),
(N'Dell UltraSharp U2724D 27 inch 2K IPS 120Hz', N'Dell', N'Monitor', 9490000, NULL, NULL, NULL, 35, 0, 95, N'27" QHD IPS Black 98% DCI-P3 cao cấp cho kiến trúc & dựng phim', N'/images/components/monitor-dell-ultrasharp-u2724d-27-inch-2k-ips-120hz.jpg'),
(N'ASUS ProArt PA278QV 27 inch 2K IPS 100% sRGB', N'ASUS', N'Monitor', 7690000, NULL, NULL, NULL, 35, 0, 91, N'27" 2K đạt chuẩn Calman Verified cho thiết kế & chỉnh màu', N'/images/components/monitor-asus-proart-pa278qv-27-inch-2k-ips-100-srgb.jpg');
GO

-- Bổ sung 2 CPU giá sinh viên có iGPU cho ngành Hành chính / Văn phòng
IF NOT EXISTS (SELECT 1 FROM dbo.PcComponents WHERE Name = N'Intel Core i3-12100 (có iGPU)')
BEGIN
    INSERT INTO dbo.PcComponents (Name, Brand, Category, PriceVnd, Socket, RamType, FormFactor, TdpWatt, PsuWattage, PerformanceScore, SpecsSummary, ImageUrl, IsActive)
    VALUES (N'Intel Core i3-12100 (có iGPU)', N'Intel', N'CPU', 2890000, N'LGA1700', N'DDR4/DDR5', NULL, 60, 0, 58, N'4 nhân 8 luồng, Turbo 4.3GHz, có iGPU Intel UHD 730', N'/images/components/cpu-intel-core-i3-12100f.jpg', 1);
END
IF NOT EXISTS (SELECT 1 FROM dbo.PcComponents WHERE Name = N'AMD Ryzen 5 5600G (có iGPU Radeon Vega 7)')
BEGIN
    INSERT INTO dbo.PcComponents (Name, Brand, Category, PriceVnd, Socket, RamType, FormFactor, TdpWatt, PsuWattage, PerformanceScore, SpecsSummary, ImageUrl, IsActive)
    VALUES (N'AMD Ryzen 5 5600G (có iGPU Radeon Vega 7)', N'AMD', N'CPU', 3290000, N'AM4', N'DDR4', NULL, 65, 0, 64, N'6 nhân 12 luồng, có iGPU Radeon Vega 7 chạy tốt văn phòng', N'/images/components/cpu-amd-ryzen-5-5600.jpg', 1);
END
GO

-- 4.6. 18 Bản ghi ConsultationLogs mẫu (phục vụ thống kê Dashboard Admin)
INSERT INTO dbo.ConsultationLogs (UserId, MajorId, BudgetVnd, [Type], SelectedSoftwareIds, CreatedAt)
SELECT NULL, m.Id, v.BudgetVnd, v.LogType, v.SwIds, DATEADD(DAY, -v.DaysAgo, GETUTCDATE())
FROM (VALUES
    (N'IT',        18000000, N'LaptopAdvisor', N'1,2,3',   1),
    (N'IT',        22000000, N'LaptopAdvisor', N'1,2,4',   2),
    (N'IT',        25000000, N'AutoBuildPC',   N'1,2,3',   3),
    (N'IT',        15000000, N'LaptopAdvisor', N'1,4',     4),
    (N'IT',        28000000, N'ManualBuildPC', N'2,3',     5),
    (N'GRAPHIC',   24000000, N'LaptopAdvisor', N'8,9,10',  2),
    (N'GRAPHIC',   32000000, N'AutoBuildPC',   N'7,8,9',   4),
    (N'GRAPHIC',   20000000, N'LaptopAdvisor', N'9,10',    6),
    (N'GRAPHIC',   35000000, N'LaptopAdvisor', N'7,8',     8),
    (N'ARCH_ENG',  26000000, N'LaptopAdvisor', N'5,6,7',   3),
    (N'ARCH_ENG',  30000000, N'AutoBuildPC',   N'5,6',     7),
    (N'ARCH_ENG',  22000000, N'LaptopAdvisor', N'5,6',     10),
    (N'ECONOMICS', 16000000, N'LaptopAdvisor', N'11,12',   1),
    (N'ECONOMICS', 19000000, N'LaptopAdvisor', N'11,12',   5),
    (N'ECONOMICS', 14000000, N'AutoBuildPC',   N'12',      9),
    (N'OFFICE',    13000000, N'LaptopAdvisor', N'12',      2),
    (N'OFFICE',    12000000, N'LaptopAdvisor', N'12',      11),
    (N'IT',        20000000, N'LaptopAdvisor', N'1,2',     12)
) AS v(MajorCode, BudgetVnd, LogType, SwIds, DaysAgo)
JOIN dbo.Majors m ON m.Code = v.MajorCode;
GO

-- 4.7. Bảng Guides (Cẩm nang & Từ điển Phần cứng — 12 bài viết & thuật ngữ mẫu)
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

-- 4.8. Seed 5 bộ cấu hình PC cộng đồng chuẩn cho 5 ngành học (tương thích 100%, nguồn dư dả)
DECLARE @AdminId NVARCHAR(450) = (SELECT TOP 1 Id FROM dbo.AspNetUsers WHERE Email = N'admin@studytech.vn');

DECLARE @SeedBuilds TABLE (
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

INSERT INTO @SeedBuilds VALUES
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

DECLARE cur CURSOR FOR SELECT ShareCode, MajorCode, BuildName, Notes, LikesCount, CpuName, MbName, RamName, VgaName, SsdName, PsuName, CaseName FROM @SeedBuilds;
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
PRINT N'=== Khởi tạo CSDL TuVanPcLaptopDB thành công! ===';
GO
