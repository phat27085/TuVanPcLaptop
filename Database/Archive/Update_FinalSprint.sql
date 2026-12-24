USE TuVanPcLaptopDB;
GO

-- 1. Thêm PriceUpdatedAt và PriceSource cho Laptops
IF COL_LENGTH('dbo.Laptops', 'PriceUpdatedAt') IS NULL
BEGIN
    ALTER TABLE dbo.Laptops
    ADD PriceUpdatedAt DATETIME2 NOT NULL CONSTRAINT DF_Laptops_PriceUpdatedAt DEFAULT GETUTCDATE();
END
GO

IF COL_LENGTH('dbo.Laptops', 'PriceSource') IS NULL
BEGIN
    ALTER TABLE dbo.Laptops
    ADD PriceSource NVARCHAR(100) NULL;
END
GO

UPDATE dbo.Laptops
SET PriceSource = N'Giá tham khảo thị trường VN'
WHERE PriceSource IS NULL;
GO

-- 2. Thêm PriceUpdatedAt và PriceSource cho PcComponents
IF COL_LENGTH('dbo.PcComponents', 'PriceUpdatedAt') IS NULL
BEGIN
    ALTER TABLE dbo.PcComponents
    ADD PriceUpdatedAt DATETIME2 NOT NULL CONSTRAINT DF_PcComponents_PriceUpdatedAt DEFAULT GETUTCDATE();
END
GO

IF COL_LENGTH('dbo.PcComponents', 'PriceSource') IS NULL
BEGIN
    ALTER TABLE dbo.PcComponents
    ADD PriceSource NVARCHAR(100) NULL;
END
GO

UPDATE dbo.PcComponents
SET PriceSource = N'Giá tham khảo thị trường VN'
WHERE PriceSource IS NULL;
GO

-- 3. Tạo bảng SavedBuildLikes (lượt thích theo từng tài khoản)
IF OBJECT_ID('dbo.SavedBuildLikes', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.SavedBuildLikes (
        UserId NVARCHAR(450) NOT NULL,
        SavedBuildId INT NOT NULL,
        CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_SavedBuildLikes_CreatedAt DEFAULT GETUTCDATE(),
        CONSTRAINT PK_SavedBuildLikes PRIMARY KEY (UserId, SavedBuildId),
        CONSTRAINT FK_SavedBuildLikes_AspNetUsers FOREIGN KEY (UserId) REFERENCES dbo.AspNetUsers (Id) ON DELETE CASCADE,
        CONSTRAINT FK_SavedBuildLikes_SavedBuilds FOREIGN KEY (SavedBuildId) REFERENCES dbo.SavedBuilds (Id) ON DELETE CASCADE
    );
END
GO

-- 4. Tạo bảng RecommendationFeedbacks (đánh giá 👍 / 👎 cho Báo cáo Chương 4)
IF OBJECT_ID('dbo.RecommendationFeedbacks', 'U') IS NULL
BEGIN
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
END
GO
