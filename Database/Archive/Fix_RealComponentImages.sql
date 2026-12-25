-- Cập nhật 2 ảnh SVG cuối cùng sang ảnh sản phẩm thực tế chính hãng lưu cục bộ (UTF-8 with BOM)
USE TuVanPcLaptopDB;
GO

UPDATE dbo.Laptops
SET ImageUrl = N'/images/laptops/zenbook-14-oled-ux3405ma.png'
WHERE Model = N'Zenbook 14 OLED UX3405MA';

UPDATE dbo.PcComponents
SET ImageUrl = N'/images/components/vga-asus-tuf-gaming-rtx-4070-super-12gb.png'
WHERE Name = N'ASUS TUF Gaming RTX 4070 SUPER 12GB';
GO

PRINT N'=== Đã cập nhật 100% ảnh sản phẩm thực tế (28 Laptop & 66 Linh kiện PC)! ===';
GO