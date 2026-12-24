USE TuVanPcLaptopDB;
GO

-- 1. Cap nhat anh that cuc bo cho Laptops
UPDATE Laptops SET ImageUrl = N'/images/laptops/modern-14-c12mo-660vn.jpg' WHERE Model = N'Modern 14 C12MO-660VN';
UPDATE Laptops SET ImageUrl = N'/images/laptops/ideapad-slim-3-15iah8.jpg' WHERE Model = N'IdeaPad Slim 3 15IAH8';
UPDATE Laptops SET ImageUrl = N'/images/laptops/15s-fq5229tu.jpg' WHERE Model = N'15s-fq5229TU';
UPDATE Laptops SET ImageUrl = N'/images/laptops/aspire-5-a515-58p.jpg' WHERE Model = N'Aspire 5 A515-58P';
UPDATE Laptops SET ImageUrl = N'/images/laptops/vivobook-15-oled-a1505va.jpg' WHERE Model = N'Vivobook 15 OLED A1505VA';
UPDATE Laptops SET ImageUrl = N'/images/laptops/inspiron-15-3530.jpg' WHERE Model = N'Inspiron 15 3530';
UPDATE Laptops SET ImageUrl = N'/images/laptops/aspire-7-a715-76g-5806.jpg' WHERE Model = N'Aspire 7 A715-76G-5806';
UPDATE Laptops SET ImageUrl = N'/images/laptops/thinkpad-e14-gen-5.jpg' WHERE Model = N'ThinkPad E14 Gen 5';
UPDATE Laptops SET ImageUrl = N'/images/laptops/pavilion-aero-13-be2098au.jpg' WHERE Model = N'Pavilion Aero 13-be2098AU';
UPDATE Laptops SET ImageUrl = N'/images/laptops/swift-go-14-ai-sfg14-73.jpg' WHERE Model = N'Swift Go 14 AI SFG14-73';
UPDATE Laptops SET ImageUrl = N'/images/laptops/macbook-air-m2-13-inch-16gb-256gb.jpg' WHERE Model = N'MacBook Air M2 13 inch (16GB/256GB)';
UPDATE Laptops SET ImageUrl = N'/images/laptops/loq-15iax9-83gs001rvn.jpg' WHERE Model = N'LOQ 15IAX9 (83GS001RVN)';
UPDATE Laptops SET ImageUrl = N'/images/laptops/tuf-gaming-f15-fx507zc4.jpg' WHERE Model = N'TUF Gaming F15 FX507ZC4';
UPDATE Laptops SET ImageUrl = N'/images/laptops/victus-16-r0226tx.jpg' WHERE Model = N'Victus 16-r0226TX';
UPDATE Laptops SET ImageUrl = N'/images/laptops/inspiron-14-plus-7430.jpg' WHERE Model = N'Inspiron 14 Plus 7430';
UPDATE Laptops SET ImageUrl = N'/images/laptops/nitro-v-anv15-51-58an.jpg' WHERE Model = N'Nitro V ANV15-51-58AN';
UPDATE Laptops SET ImageUrl = N'/images/laptops/thinkpad-t14-gen-4.jpg' WHERE Model = N'ThinkPad T14 Gen 4';
UPDATE Laptops SET ImageUrl = N'/images/laptops/macbook-air-m3-13-inch-16gb-512gb.jpg' WHERE Model = N'MacBook Air M3 13 inch (16GB/512GB)';
UPDATE Laptops SET ImageUrl = N'/images/laptops/loq-15arp9-83jc003yvn.jpg' WHERE Model = N'LOQ 15ARP9 (83JC003YVN)';
UPDATE Laptops SET ImageUrl = N'/images/laptops/tuf-gaming-a15-fa507nv.jpg' WHERE Model = N'TUF Gaming A15 FA507NV';
UPDATE Laptops SET ImageUrl = N'/images/laptops/yoga-slim-7-14imh9.jpg' WHERE Model = N'Yoga Slim 7 14IMH9';
UPDATE Laptops SET ImageUrl = N'/images/laptops/g5-kf5-53vn353sh.jpg' WHERE Model = N'G5 KF5 (53VN353SH)';
UPDATE Laptops SET ImageUrl = N'/images/laptops/latitude-5440.jpg' WHERE Model = N'Latitude 5440';
UPDATE Laptops SET ImageUrl = N'/images/laptops/xps-13-9340.jpg' WHERE Model = N'XPS 13 9340';
UPDATE Laptops SET ImageUrl = N'/images/laptops/macbook-pro-14-m3-16gb-512gb.jpg' WHERE Model = N'MacBook Pro 14 M3 (16GB/512GB)';
UPDATE Laptops SET ImageUrl = N'/images/laptops/rog-zephyrus-g14-ga402nv.jpg' WHERE Model = N'ROG Zephyrus G14 GA402NV';
UPDATE Laptops SET ImageUrl = N'/images/laptops/legion-slim-5-16ahp9.jpg' WHERE Model = N'Legion Slim 5 16AHP9';
UPDATE Laptops SET ImageUrl = N'/images/laptops/vivobook-15-oled-a1505va.jpg' WHERE Model = N'Zenbook 14 OLED UX3405MA'; -- fallback

-- 2. Cap nhat anh that cuc bo cho PcComponents
UPDATE PcComponents SET ImageUrl = N'/images/components/cpu-intel-core-i3-12100f.jpg' WHERE Name = N'Intel Core i3-12100F';
UPDATE PcComponents SET ImageUrl = N'/images/components/cpu-intel-core-i5-12400f.jpg' WHERE Name = N'Intel Core i5-12400F';
UPDATE PcComponents SET ImageUrl = N'/images/components/cpu-intel-core-i5-13400f.jpg' WHERE Name = N'Intel Core i5-13400F';
UPDATE PcComponents SET ImageUrl = N'/images/components/cpu-intel-core-i5-14400f.jpg' WHERE Name = N'Intel Core i5-14400F';
UPDATE PcComponents SET ImageUrl = N'/images/components/cpu-intel-core-i7-13700k.jpg' WHERE Name = N'Intel Core i7-13700K';
UPDATE PcComponents SET ImageUrl = N'/images/components/cpu-amd-ryzen-5-5600.jpg' WHERE Name = N'AMD Ryzen 5 5600';
UPDATE PcComponents SET ImageUrl = N'/images/components/cpu-amd-ryzen-7-5700x.jpg' WHERE Name = N'AMD Ryzen 7 5700X';
UPDATE PcComponents SET ImageUrl = N'/images/components/cpu-amd-ryzen-5-7500f.jpg' WHERE Name = N'AMD Ryzen 5 7500F';
UPDATE PcComponents SET ImageUrl = N'/images/components/cpu-amd-ryzen-7-7700.jpg' WHERE Name = N'AMD Ryzen 7 7700';
UPDATE PcComponents SET ImageUrl = N'/images/components/cpu-amd-ryzen-7-7800x3d.jpg' WHERE Name = N'AMD Ryzen 7 7800X3D';
UPDATE PcComponents SET ImageUrl = N'/images/components/mainboard-asus-prime-h610m-k-d4.jpg' WHERE Name = N'ASUS PRIME H610M-K D4';
UPDATE PcComponents SET ImageUrl = N'/images/components/mainboard-msi-pro-b760m-e-ddr4.jpg' WHERE Name = N'MSI PRO B760M-E DDR4';
UPDATE PcComponents SET ImageUrl = N'/images/components/mainboard-gigabyte-b760m-gaming-x-ddr4.jpg' WHERE Name = N'GIGABYTE B760M GAMING X DDR4';
UPDATE PcComponents SET ImageUrl = N'/images/components/mainboard-msi-b760m-gaming-plus-wifi-ddr5.jpg' WHERE Name = N'MSI B760M GAMING PLUS WIFI DDR5';
UPDATE PcComponents SET ImageUrl = N'/images/components/mainboard-asus-tuf-gaming-b760-plus-wifi-d5.jpg' WHERE Name = N'ASUS TUF GAMING B760-PLUS WIFI D5';
UPDATE PcComponents SET ImageUrl = N'/images/components/mainboard-gigabyte-b550m-ds3h.jpg' WHERE Name = N'GIGABYTE B550M DS3H';
UPDATE PcComponents SET ImageUrl = N'/images/components/mainboard-msi-mpg-b550-gaming-plus.jpg' WHERE Name = N'MSI MPG B550 GAMING PLUS';
UPDATE PcComponents SET ImageUrl = N'/images/components/mainboard-asrock-b650m-hdv-m-2.jpg' WHERE Name = N'ASROCK B650M-HDV/M.2';
UPDATE PcComponents SET ImageUrl = N'/images/components/mainboard-msi-pro-b650m-a-wifi.jpg' WHERE Name = N'MSI PRO B650M-A WIFI';
UPDATE PcComponents SET ImageUrl = N'/images/components/mainboard-asus-rog-strix-b650e-i-gaming-wifi.jpg' WHERE Name = N'ASUS ROG STRIX B650E-I GAMING WIFI';
UPDATE PcComponents SET ImageUrl = N'/images/components/ram-kingston-fury-beast-16gb-2x8gb-ddr4-3200.jpg' WHERE Name = N'Kingston Fury Beast 16GB (2x8GB) DDR4 3200';
UPDATE PcComponents SET ImageUrl = N'/images/components/ram-corsair-vengeance-lpx-16gb-2x8gb-ddr4-3200.jpg' WHERE Name = N'Corsair Vengeance LPX 16GB (2x8GB) DDR4 3200';
UPDATE PcComponents SET ImageUrl = N'/images/components/ram-g-skill-ripjaws-v-32gb-2x16gb-ddr4-3200.jpg' WHERE Name = N'G.Skill Ripjaws V 32GB (2x16GB) DDR4 3200';
UPDATE PcComponents SET ImageUrl = N'/images/components/ram-kingston-fury-beast-32gb-2x16gb-ddr4-3600.jpg' WHERE Name = N'Kingston Fury Beast 32GB (2x16GB) DDR4 3600';
UPDATE PcComponents SET ImageUrl = N'/images/components/ram-kingston-fury-beast-16gb-1x16gb-ddr5-5600.jpg' WHERE Name = N'Kingston Fury Beast 16GB (1x16GB) DDR5 5600';
UPDATE PcComponents SET ImageUrl = N'/images/components/vga-asus-phoenix-gtx-1650-4gb-gddr6.jpg' WHERE Name = N'ASUS Phoenix GTX 1650 4GB GDDR6';
UPDATE PcComponents SET ImageUrl = N'/images/components/vga-asrock-radeon-rx-6600-challenger-d-8gb.jpg' WHERE Name = N'ASRock Radeon RX 6600 Challenger D 8GB';
UPDATE PcComponents SET ImageUrl = N'/images/components/vga-msi-geforce-rtx-3060-ventus-2x-12gb-oc.jpg' WHERE Name = N'MSI GeForce RTX 3060 Ventus 2X 12GB OC';
UPDATE PcComponents SET ImageUrl = N'/images/components/vga-asus-dual-geforce-rtx-4060-oc-8gb.jpg' WHERE Name = N'ASUS Dual GeForce RTX 4060 OC 8GB';
UPDATE PcComponents SET ImageUrl = N'/images/components/vga-gigabyte-radeon-rx-7600-gaming-oc-8gb.jpg' WHERE Name = N'Gigabyte Radeon RX 7600 Gaming OC 8GB';
UPDATE PcComponents SET ImageUrl = N'/images/components/vga-msi-geforce-rtx-4060-ti-ventus-2x-8gb.jpg' WHERE Name = N'MSI GeForce RTX 4060 Ti Ventus 2X 8GB';
UPDATE PcComponents SET ImageUrl = N'/images/components/case-deepcool-ch370-matx.jpg' WHERE Name = N'DeepCool CH370 (mATX)';
UPDATE PcComponents SET ImageUrl = N'/images/components/case-nzxt-h5-flow-atx.jpg' WHERE Name = N'NZXT H5 Flow (ATX)';
UPDATE PcComponents SET ImageUrl = N'/images/components/case-corsair-4000d-airflow-atx.jpg' WHERE Name = N'Corsair 4000D Airflow (ATX)';
UPDATE PcComponents SET ImageUrl = N'/images/components/case-cooler-master-nr200p-itx.jpg' WHERE Name = N'Cooler Master NR200P (ITX)';
UPDATE PcComponents SET ImageUrl = N'/images/components/monitor-lg-24mr400-b-24-inch-fhd-ips-100hz.jpg' WHERE Name = N'LG 24MR400-B 24 inch FHD IPS 100Hz';
UPDATE PcComponents SET ImageUrl = N'/images/components/monitor-asus-proart-pa248qv-24-1-inch-ips-100-srgb.jpg' WHERE Name = N'ASUS ProArt PA248QV 24.1 inch IPS 100% sRGB';
UPDATE PcComponents SET ImageUrl = N'/images/components/monitor-dell-ultrasharp-u2424h-24-inch-fhd-120hz.jpg' WHERE Name = N'Dell UltraSharp U2424H 24 inch FHD 120Hz';
UPDATE PcComponents SET ImageUrl = N'/images/components/monitor-lg-ultragear-27gs75q-27-inch-2k-ips-180hz.jpg' WHERE Name = N'LG UltraGear 27GS75Q 27 inch 2K IPS 180Hz';
UPDATE PcComponents SET ImageUrl = N'/images/components/monitor-dell-ultrasharp-u2724d-27-inch-2k-ips-120hz.jpg' WHERE Name = N'Dell UltraSharp U2724D 27 inch 2K IPS 120Hz';
UPDATE PcComponents SET ImageUrl = N'/images/components/monitor-asus-proart-pa278qv-27-inch-2k-ips-100-srgb.jpg' WHERE Name = N'ASUS ProArt PA278QV 27 inch 2K IPS 100% sRGB';
UPDATE PcComponents SET ImageUrl = N'/images/components/ram-kingston-fury-beast-16gb-2x8gb-ddr4-3200.jpg' WHERE Name = N'Corsair Vengeance 32GB (2x16GB) DDR5 5600'; -- fallback
UPDATE PcComponents SET ImageUrl = N'/images/components/ram-kingston-fury-beast-16gb-2x8gb-ddr4-3200.jpg' WHERE Name = N'G.Skill Trident Z5 Neo 32GB (2x16GB) DDR5 6000'; -- fallback
UPDATE PcComponents SET ImageUrl = N'/images/components/ram-kingston-fury-beast-16gb-2x8gb-ddr4-3200.jpg' WHERE Name = N'TeamGroup T-Force Delta RGB 32GB DDR5 6000'; -- fallback
UPDATE PcComponents SET ImageUrl = N'/images/components/vga-asus-phoenix-gtx-1650-4gb-gddr6.jpg' WHERE Name = N'Gigabyte GeForce RTX 3050 Windforce OC 6GB'; -- fallback
UPDATE PcComponents SET ImageUrl = N'/images/components/vga-asus-phoenix-gtx-1650-4gb-gddr6.jpg' WHERE Name = N'Gigabyte GeForce RTX 4070 Windforce OC 12GB'; -- fallback
UPDATE PcComponents SET ImageUrl = N'/images/components/vga-asus-phoenix-gtx-1650-4gb-gddr6.jpg' WHERE Name = N'ASUS TUF Gaming RTX 4070 SUPER 12GB'; -- fallback
UPDATE PcComponents SET ImageUrl = N'/images/components/vga-asus-phoenix-gtx-1650-4gb-gddr6.jpg' WHERE Name = N'Sapphire Pulse Radeon RX 7700 XT 12GB'; -- fallback
UPDATE PcComponents SET ImageUrl = N'/images/components/mainboard-asus-prime-h610m-k-d4.jpg' WHERE Name = N'Kingston NV2 500GB PCIe 4.0 NVMe'; -- fallback
UPDATE PcComponents SET ImageUrl = N'/images/components/mainboard-asus-prime-h610m-k-d4.jpg' WHERE Name = N'WD Blue SN580 500GB PCIe 4.0 NVMe'; -- fallback
UPDATE PcComponents SET ImageUrl = N'/images/components/mainboard-asus-prime-h610m-k-d4.jpg' WHERE Name = N'Kingston NV2 1TB PCIe 4.0 NVMe'; -- fallback
UPDATE PcComponents SET ImageUrl = N'/images/components/mainboard-asus-prime-h610m-k-d4.jpg' WHERE Name = N'WD Black SN770 1TB PCIe 4.0 NVMe'; -- fallback
UPDATE PcComponents SET ImageUrl = N'/images/components/mainboard-asus-prime-h610m-k-d4.jpg' WHERE Name = N'Samsung 980 PRO 1TB PCIe 4.0 NVMe'; -- fallback
UPDATE PcComponents SET ImageUrl = N'/images/components/mainboard-asus-prime-h610m-k-d4.jpg' WHERE Name = N'Lexar NM790 1TB PCIe 4.0 NVMe'; -- fallback
UPDATE PcComponents SET ImageUrl = N'/images/components/mainboard-asus-prime-h610m-k-d4.jpg' WHERE Name = N'Samsung 990 PRO 2TB PCIe 4.0 NVMe'; -- fallback
UPDATE PcComponents SET ImageUrl = N'/images/components/mainboard-asus-prime-h610m-k-d4.jpg' WHERE Name = N'Cooler Master MWE 450 Bronze V2 450W'; -- fallback
UPDATE PcComponents SET ImageUrl = N'/images/components/mainboard-asus-prime-h610m-k-d4.jpg' WHERE Name = N'MSI MAG A550BN 550W 80 Plus Bronze'; -- fallback
UPDATE PcComponents SET ImageUrl = N'/images/components/mainboard-asus-prime-h610m-k-d4.jpg' WHERE Name = N'DeepCool PK650D 650W 80 Plus Bronze'; -- fallback
UPDATE PcComponents SET ImageUrl = N'/images/components/mainboard-asus-prime-h610m-k-d4.jpg' WHERE Name = N'Corsair CX650 650W 80 Plus Bronze'; -- fallback
UPDATE PcComponents SET ImageUrl = N'/images/components/mainboard-asus-prime-h610m-k-d4.jpg' WHERE Name = N'MSI MAG A750BN PCIE5 750W'; -- fallback
UPDATE PcComponents SET ImageUrl = N'/images/components/mainboard-asus-prime-h610m-k-d4.jpg' WHERE Name = N'Corsair RM750e 750W 80 Plus Gold'; -- fallback
UPDATE PcComponents SET ImageUrl = N'/images/components/mainboard-asus-prime-h610m-k-d4.jpg' WHERE Name = N'ASUS TUF Gaming 850W Gold'; -- fallback
UPDATE PcComponents SET ImageUrl = N'/images/components/case-deepcool-ch370-matx.jpg' WHERE Name = N'Xigmatek NYX 3F (mATX)'; -- fallback
UPDATE PcComponents SET ImageUrl = N'/images/components/case-deepcool-ch370-matx.jpg' WHERE Name = N'Montech AIR 100 LITE (mATX)'; -- fallback

-- 3. Bo lien ket Adobe Photoshop khoi nganh Hanh chinh / Van phong
DELETE ms FROM MajorSoftwares ms INNER JOIN Majors m ON ms.MajorId = m.Id INNER JOIN Softwares s ON ms.SoftwareId = s.Id WHERE m.Code = N'OFFICE' AND s.Name = N'Adobe Photoshop';
GO
