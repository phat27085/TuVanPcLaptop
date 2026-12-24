/* ============================================================================
   TuVanPcLaptop - Script Cập Nhật An Toàn Lịch Sử Tư Vấn & Ghi Chú Cá Nhân
   Chạy trực tiếp 1 click trên SSMS (Không làm mất dữ liệu hiện có)
   ============================================================================ */

USE [TuVanPcLaptopDB];
GO

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
SET NOCOUNT ON;
GO

-- 1. Kiểm tra & bổ sung các cột cho bảng ConsultationLogs
IF COL_LENGTH(N'dbo.ConsultationLogs', N'UserId') IS NULL
BEGIN
    ALTER TABLE dbo.ConsultationLogs ADD UserId NVARCHAR(450) NULL;
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_ConsultationLogs_AspNetUsers')
BEGIN
    ALTER TABLE dbo.ConsultationLogs
    ADD CONSTRAINT FK_ConsultationLogs_AspNetUsers
    FOREIGN KEY (UserId) REFERENCES dbo.AspNetUsers (Id) ON DELETE SET NULL;
END
GO

IF COL_LENGTH(N'dbo.ConsultationLogs', N'SelectedSoftwareIds') IS NULL
BEGIN
    ALTER TABLE dbo.ConsultationLogs ADD SelectedSoftwareIds NVARCHAR(200) NULL;
END
GO

IF COL_LENGTH(N'dbo.ConsultationLogs', N'Priority') IS NULL
BEGIN
    ALTER TABLE dbo.ConsultationLogs ADD Priority NVARCHAR(50) NULL;
END
GO

IF COL_LENGTH(N'dbo.ConsultationLogs', N'RecommendedResultsJson') IS NULL
BEGIN
    ALTER TABLE dbo.ConsultationLogs ADD RecommendedResultsJson NVARCHAR(MAX) NULL;
END
GO

-- 2. Kiểm tra & bổ sung cột PersonalNote cho bảng FavoriteLaptops
IF COL_LENGTH(N'dbo.FavoriteLaptops', N'PersonalNote') IS NULL
BEGIN
    ALTER TABLE dbo.FavoriteLaptops ADD PersonalNote NVARCHAR(300) NULL;
END
GO

PRINT N'=== Cập nhật bảng ConsultationLogs & FavoriteLaptops thành công (không mất dữ liệu)! ===';
GO
