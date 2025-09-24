USE master;
GO

IF EXISTS (SELECT name FROM sys.databases WHERE name = 'LinQinShopDb')
BEGIN
    ALTER DATABASE LinQinShopDb SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE LinQinShopDb;
END
GO

CREATE DATABASE LinQinShopDb;
GO

USE LinQinShopDb;
GO

CREATE TABLE NhanVien (
    MaNV INT IDENTITY(1,1) PRIMARY KEY,
    TenNV NVARCHAR(100) NOT NULL,
    SDT NVARCHAR(20),
    Luong DECIMAL(18,2)
);

CREATE TABLE KhachHang (
    MaKH INT IDENTITY(1,1) PRIMARY KEY,
    TenKH NVARCHAR(100) NOT NULL,
    SDT NVARCHAR(20),
    Email NVARCHAR(100),
    DiaChi NVARCHAR(200)
);

CREATE TABLE DanhMuc (
    MaDM INT IDENTITY(1,1) PRIMARY KEY,
    TenDM NVARCHAR(100) NOT NULL
);

CREATE TABLE SanPham (
    MaSP INT IDENTITY(1,1) PRIMARY KEY,
    TenSP NVARCHAR(200) NOT NULL,
    TonKho INT,
    KichThuoc NVARCHAR(10),
    MauSac NVARCHAR(20),
    Gia DECIMAL(18,0),
    MoTa NVARCHAR(MAX),
    HinhAnh NVARCHAR(200),
    MaDM INT NOT NULL FOREIGN KEY REFERENCES DanhMuc(MaDM)
);

CREATE TABLE HoaDon (
    MaHD INT IDENTITY(1,1) PRIMARY KEY,
    NgayLap DATETIME NOT NULL DEFAULT GETDATE(),
    TongTien DECIMAL(18,0),
    MaNV INT NULL FOREIGN KEY REFERENCES NhanVien(MaNV),
    MaKH INT NULL FOREIGN KEY REFERENCES KhachHang(MaKH)
);

CREATE TABLE ChiTietHD (
    MaHD INT NOT NULL FOREIGN KEY REFERENCES HoaDon(MaHD),
    MaSP INT NOT NULL FOREIGN KEY REFERENCES SanPham(MaSP),
    DonGia DECIMAL(18,0) NOT NULL,
    SoLuong INT NOT NULL,
    PRIMARY KEY (MaHD, MaSP)
);

CREATE TABLE TaiKhoan (
    MaTK INT IDENTITY(1,1) PRIMARY KEY,
    TenDangNhap NVARCHAR(50) NOT NULL UNIQUE,
    MatKhau NVARCHAR(200) NOT NULL,
    VaiTro NVARCHAR(20) DEFAULT 'User'
);
GO

INSERT INTO DanhMuc (TenDM) VALUES (N'Áo'), (N'Quần'), (N'Áo khoác'), (N'Đầm');

INSERT INTO TaiKhoan (TenDangNhap, MatKhau, VaiTro) VALUES 
('admin', 'admin123', 'Admin'),
('user1', 'user1123', 'User');
GO

DELETE FROM SanPham;
DBCC CHECKIDENT ('SanPham', RESEED, 0);

-- Sản phẩm 
INSERT INTO SanPham (TenSP, TonKho, KichThuoc, MauSac, Gia, MoTa, HinhAnh, MaDM) VALUES
-- Áo (MaDM = 1)
(N'Áo thun nam basic trắng', 50, 'M', N'Trắng', 120000, N'Áo thun cotton thoáng mát, dễ phối đồ.', '/images/product1.jpg', 1),
(N'Áo polo nam xanh navy', 40, 'L', N'Xanh', 180000, N'Áo polo lịch sự, phù hợp đi làm và đi chơi.', '/images/product2.jpg', 1),
(N'Áo sơ mi trắng công sở', 35, 'M', N'Trắng', 220000, N'Sơ mi vải cotton cao cấp, chống nhăn.', '/images/product3.jpg', 1),
(N'Áo sơ mi caro đỏ', 30, 'L', N'Đỏ', 200000, N'Phong cách trẻ trung, vải mềm thoáng khí.', '/images/product4.jpg', 1),
(N'Áo thun nữ croptop đen', 25, 'S', N'Đen', 150000, N'Cá tính, form croptop năng động.', '/images/product5.jpg', 1),
(N'Áo blouse trắng nữ', 20, 'M', N'Trắng', 250000, N'Áo blouse phong cách Hàn Quốc.', '/images/product6.jpg', 1),
(N'Áo tanktop thể thao', 30, 'M', N'Xám', 130000, N'Thích hợp tập gym, chạy bộ.', '/images/product7.jpg', 1),
(N'Áo hoodie form rộng', 28, 'L', N'Đen', 350000, N'Áo hoodie unisex, nỉ dày, ấm áp.', '/images/product8.jpg', 1),
(N'Áo len cổ lọ nữ', 18, 'M', N'Nâu', 280000, N'Len giữ ấm, dáng ôm body.', '/images/product9.jpg', 1),
(N'Áo thun in hình hoạt hình', 40, 'XL', N'Vàng', 170000, N'Thiết kế trẻ trung, cá tính.', '/images/product10.jpg', 1),

-- Quần (MaDM = 2)
(N'Quần jean nam xanh', 45, '32', N'Xanh', 320000, N'Quần jean co giãn nhẹ, dáng slim.', '/images/product11.jpg', 2),
(N'Quần jean nữ rách gối', 30, '28', N'Xanh nhạt', 350000, N'Phong cách cá tính, bụi bặm.', '/images/product12.jpg', 2),
(N'Quần tây nam đen', 20, '32', N'Đen', 280000, N'Lịch sự, sang trọng, dùng đi làm.', '/images/product13.jpg', 2),
(N'Quần short kaki nam', 25, 'M', N'Be', 200000, N'Quần short thoáng mát, tiện lợi mùa hè.', '/images/product14.jpg', 2),
(N'Quần legging nữ tập gym', 35, 'S', N'Đen', 180000, N'Vải co giãn 4 chiều, ôm body.', '/images/product15.jpg', 2),
(N'Quần jogger unisex', 28, 'M', N'Xám', 250000, N'Jogger vải nỉ, năng động.', '/images/product16.jpg', 2),
(N'Quần jean loe nữ', 18, '29', N'Xanh đậm', 330000, N'Phong cách retro cá tính.', '/images/product17.jpg', 2),
(N'Quần short jean nữ', 22, 'S', N'Xanh nhạt', 220000, N'Năng động, thích hợp mùa hè.', '/images/product18.jpg', 2),
(N'Quần tây nữ công sở', 15, 'M', N'Đen', 300000, N'Đứng dáng, tôn chiều cao.', '/images/product19.jpg', 2),
(N'Quần baggy nam', 20, 'L', N'Nâu', 260000, N'Phong cách đường phố trẻ trung.', '/images/product20.jpg', 2),

-- Áo khoác (MaDM = 3)
(N'Áo khoác jean nam', 18, 'L', N'Xanh', 450000, N'Áo khoác jean cá tính, form chuẩn.', '/images/product21.jpg', 3),
(N'Áo khoác bomber đen', 15, 'M', N'Đen', 500000, N'Bomber unisex, dễ phối đồ.', '/images/product22.jpg', 3),
(N'Áo khoác da nam', 10, 'L', N'Đen', 750000, N'Áo da thật, sang trọng, cá tính.', '/images/product23.jpg', 3),
(N'Áo khoác gió nữ', 25, 'S', N'Hồng', 380000, N'Chống nắng, chống nước nhẹ.', '/images/product24.jpg', 3),
(N'Áo cardigan len nữ', 20, 'M', N'Be', 300000, N'Mềm mại, nữ tính, dễ phối váy.', '/images/product25.jpg', 3),
(N'Áo khoác hoodie zip', 18, 'L', N'Xám', 400000, N'Hoodie khóa kéo tiện lợi.', '/images/product26.jpg', 3),
(N'Áo khoác dạ nữ', 12, 'M', N'Đỏ đô', 850000, N'Phong cách Hàn Quốc, giữ ấm tốt.', '/images/product27.jpg', 3),
(N'Áo khoác varsity nam', 14, 'L', N'Xanh-đỏ', 520000, N'Phong cách Mỹ, trẻ trung.', '/images/product28.jpg', 3),
(N'Áo khoác dù unisex', 22, 'M', N'Xanh rêu', 360000, N'Áo dù nhẹ, thoáng khí.', '/images/product29.jpg', 3),
(N'Áo trench coat nữ', 10, 'M', N'Be', 950000, N'Dáng dài, sang trọng, thanh lịch.', '/images/product30.jpg', 3),

-- Đầm (MaDM = 4)
(N'Đầm hoa nhí nữ tính', 20, 'M', N'Hồng', 420000, N'Đầm hoa phong cách vintage.', '/images/product31.jpg', 4),
(N'Đầm body dự tiệc', 15, 'S', N'Đỏ', 550000, N'Ôm body, gợi cảm, sang trọng.', '/images/product32.jpg', 4),
(N'Đầm maxi đi biển', 25, 'M', N'Xanh biển', 480000, N'Vải voan mềm, bay bổng.', '/images/product33.jpg', 4),
(N'Đầm công sở tay ngắn', 18, 'M', N'Đen', 460000, N'Thanh lịch, phù hợp môi trường văn phòng.', '/images/product34.jpg', 4),
(N'Đầm xòe dự tiệc', 12, 'M', N'Trắng', 600000, N'Phong cách công chúa, trẻ trung.', '/images/product35.jpg', 4),
(N'Đầm ren sang trọng', 10, 'S', N'Đỏ đô', 750000, N'Chất ren cao cấp, quyến rũ.', '/images/product36.jpg', 4),
(N'Đầm babydoll dễ thương', 22, 'S', N'Vàng', 380000, N'Dáng rộng thoải mái, đáng yêu.', '/images/product37.jpg', 4),
(N'Đầm suông đơn giản', 18, 'M', N'Xám', 350000, N'Thiết kế tối giản, dễ mặc.', '/images/product38.jpg', 4),
(N'Đầm hai dây mùa hè', 20, 'S', N'Xanh lá', 330000, N'Mát mẻ, thoáng mát cho mùa hè.', '/images/product39.jpg', 4),
(N'Đầm midi cổ V', 15, 'M', N'Tím', 500000, N'Thanh lịch, thời thượng.', '/images/product40.jpg', 4);

-- Nhân viên
INSERT INTO NhanVien (TenNV, SDT, Luong) VALUES
(N'Nguyễn Văn A', '0901111222', 8000000),
(N'Trần Thị B', '0903333444', 9000000),
(N'Lê Văn C', '0905555666', 7500000);

-- Khách hàng
INSERT INTO KhachHang (TenKH, SDT, Email, DiaChi) VALUES
(N'Phạm Minh Tuấn', '0912345678', 'tuanpham@example.com', N'123 Lê Lợi, Hà Nội'),
(N'Nguyễn Thị Lan', '0987654321', 'lannguyen@example.com', N'456 Trần Phú, TP.HCM'),
(N'Hoàng Văn Dũng', '0933333444', 'dunghoang@example.com', N'789 Nguyễn Huệ, Đà Nẵng');

-- Hóa đơn
INSERT INTO HoaDon (NgayLap, TongTien, MaNV, MaKH) VALUES
(GETDATE(), 770000, 1, 1),
(GETDATE(), 580000, 2, 2),
(GETDATE(), 1250000, 3, 3);

-- Chi tiết hóa đơn
INSERT INTO ChiTietHD (MaHD, MaSP, DonGia, SoLuong) VALUES
(1, 1, 120000, 2),  
(1, 11, 320000, 1), 
(2, 5, 150000, 1),  
(2, 18, 220000, 1), 
(2, 24, 380000, 1), 
(3, 32, 550000, 1), 
(3, 23, 750000, 1);

