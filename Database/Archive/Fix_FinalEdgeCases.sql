-- ============================================================================
-- Fix_FinalEdgeCases.sql
-- Bổ sung 2 CPU giá sinh viên có iGPU tích hợp cho ngành Hành chính / Văn phòng
-- Chạy an toàn (Idempotent) trên SSMS đối với TuVanPcLaptopDB
-- ============================================================================
USE TuVanPcLaptopDB;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.PcComponents WHERE Name = N'Intel Core i3-12100 (có iGPU)')
BEGIN
    INSERT INTO dbo.PcComponents
        (Name, Brand, Category, PriceVnd, Socket, RamType, FormFactor, TdpWatt, PsuWattage, PerformanceScore, SpecsSummary, ImageUrl, IsActive)
    VALUES
        (N'Intel Core i3-12100 (có iGPU)', N'Intel', N'CPU', 2890000, N'LGA1700', N'DDR4/DDR5', NULL, 60, 0, 58,
         N'4 nhân 8 luồng, Turbo 4.3GHz, có iGPU Intel UHD 730', N'/images/components/cpu-intel-core-i3-12100f.jpg', 1);
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.PcComponents WHERE Name = N'AMD Ryzen 5 5600G (có iGPU Radeon Vega 7)')
BEGIN
    INSERT INTO dbo.PcComponents
        (Name, Brand, Category, PriceVnd, Socket, RamType, FormFactor, TdpWatt, PsuWattage, PerformanceScore, SpecsSummary, ImageUrl, IsActive)
    VALUES
        (N'AMD Ryzen 5 5600G (có iGPU Radeon Vega 7)', N'AMD', N'CPU', 3290000, N'AM4', N'DDR4', NULL, 65, 0, 64,
         N'6 nhân 12 luồng, có iGPU Radeon Vega 7 chạy tốt văn phòng', N'/images/components/cpu-amd-ryzen-5-5600.jpg', 1);
END
GO
