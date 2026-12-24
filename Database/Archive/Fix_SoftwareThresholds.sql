USE TuVanPcLaptopDB;
GO

-- Cập nhật ngưỡng khuyến nghị (Rec*) cho sát thực tế học tập & khớp mô tả máy RTX 4060 (16GB RAM)
UPDATE dbo.Softwares SET RecRamGb = 16, RecCpuScore = 72 WHERE Name = N'Docker';
UPDATE dbo.Softwares SET RecRamGb = 16, RecCpuScore = 74 WHERE Name = N'Android Studio';
UPDATE dbo.Softwares SET RecRamGb = 16, RecCpuScore = 75, RecGpuScore = 70 WHERE Name = N'Revit';
UPDATE dbo.Softwares SET RecRamGb = 16, RecCpuScore = 75, RecGpuScore = 70 WHERE Name = N'Blender';
UPDATE dbo.Softwares SET RecRamGb = 16, RecCpuScore = 75, RecGpuScore = 70 WHERE Name = N'Adobe Premiere Pro';
GO
