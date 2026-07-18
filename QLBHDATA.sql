CREATE DATABASE QLBH
GO
USE QLBH
GO

CREATE TABLE Users (
    MaUser INT IDENTITY(1,1) PRIMARY KEY,
    TenND NVARCHAR(100),
    SDT VARCHAR(15),
    DiaChi NVARCHAR(200),
    Avatar NVARCHAR(255)
);


CREATE TABLE LoaiSP (
    MaLoai INT IDENTITY(1,1) PRIMARY KEY,
    TenLoai NVARCHAR(100)
);
CREATE TABLE DonViTinh (
    MaDVT INT IDENTITY(1,1) PRIMARY KEY,
    TenDVT NVARCHAR(50)
);
CREATE TABLE XuatXu (
    MaXuatXu INT IDENTITY(1,1) PRIMARY KEY,
    NoiXuatXu NVARCHAR(100)
);
CREATE TABLE GioHang (
    MaGioHang INT IDENTITY(1,1) PRIMARY KEY,
    MaUser INT,
    GiaTriGioHang DECIMAL(18,2),
    FOREIGN KEY (MaUser) REFERENCES Users(MaUser)
);
CREATE TABLE SanPham (
    MaSP INT IDENTITY(1,1) PRIMARY KEY,
    TenSP NVARCHAR(200),
    GiaSP DECIMAL(18,2),
    MaXuatXu INT,
    MaLoai INT,
    MaDVT INT,
    ImageSP NVARCHAR(255),

    FOREIGN KEY (MaXuatXu) REFERENCES XuatXu(MaXuatXu),
    FOREIGN KEY (MaLoai) REFERENCES LoaiSP(MaLoai),
    FOREIGN KEY (MaDVT) REFERENCES DonViTinh(MaDVT)
);
CREATE TABLE CTGH (
    MaGioHang INT,
    MaSP INT,
    SoLuong INT,

    PRIMARY KEY (MaGioHang, MaSP),
    FOREIGN KEY (MaGioHang) REFERENCES GioHang(MaGioHang),
    FOREIGN KEY (MaSP) REFERENCES SanPham(MaSP)
);
CREATE TABLE Gmail (
    TenGmail NVARCHAR(150) PRIMARY KEY,
    MaUser INT,
    Image NVARCHAR(255),
    Password NVARCHAR(100),

    FOREIGN KEY (MaUser) REFERENCES Users(MaUser)
);

CREATE TABLE DonHang (
    MaDonHang INT IDENTITY(1,1) PRIMARY KEY,
    MaUser INT,
    TrangThai NVARCHAR(50),
    TongGiaTriDonHang DECIMAL(18,2),

    FOREIGN KEY (MaUser) REFERENCES Users(MaUser)
);

CREATE TABLE HoaDon (
    MaHD INT IDENTITY(1,1) PRIMARY KEY,
    MaUser INT,
    FOREIGN KEY (MaUser) REFERENCES Users(MaUser)
);
GO

CREATE TABLE CTHD (
    MaHD INT,
    MaSP INT,
    SoLuong INT,
    NgayDat DATE,
    ThanhTien DECIMAL(18,2),

    PRIMARY KEY (MaHD, MaSP),
    FOREIGN KEY (MaHD) REFERENCES HoaDon(MaHD),
    FOREIGN KEY (MaSP) REFERENCES SanPham(MaSP)
);

CREATE TABLE ThanhTien (
    MaUser INT,
    MaHD INT,
    SDTNhan VARCHAR(15),
    DiaChiNhan NVARCHAR(200),
    PhuongThucThanhToan NVARCHAR(50),
    TongThanhTien DECIMAL(18,2),

    PRIMARY KEY (MaUser, MaHD),
    FOREIGN KEY (MaUser) REFERENCES Users(MaUser),
    FOREIGN KEY (MaHD) REFERENCES HoaDon(MaHD)
);

--BANG MOI
CREATE TABLE MonAn (
    MaMonAn INT IDENTITY(1,1) PRIMARY KEY,
    TenMonAn NVARCHAR(200),
    HinhAnh NVARCHAR(255),
    ThoiGianNau NVARCHAR(50),
    SoNguoi INT,
    CongThuc NVARCHAR(MAX),
    Tag NVARCHAR(50),
	LoaiMonAn NVARCHAR(50),
	Calo INT
);

CREATE TABLE NguyenLieuMonAn (
    MaMonAn INT,
    MaSP INT,
    PRIMARY KEY (MaMonAn, MaSP),
    FOREIGN KEY (MaMonAn) REFERENCES MonAn(MaMonAn),
    FOREIGN KEY (MaSP) REFERENCES SanPham(MaSP)
); 

CREATE TABLE MonAnYeuThich (
    MaUser INT,
    MaMonAn INT,
    NgayThem DATETIME DEFAULT GETDATE(),
    PRIMARY KEY(MaUser, MaMonAn),
    FOREIGN KEY(MaUser) REFERENCES Users(MaUser),
    FOREIGN KEY(MaMonAn) REFERENCES MonAn(MaMonAn)
);

CREATE TABLE Roles (
    RoleID INT IDENTITY(1,1) PRIMARY KEY,
    RoleName NVARCHAR(50) UNIQUE
);

CREATE TABLE UserRoles (
    MaUser INT,
    RoleID INT,
    PRIMARY KEY (MaUser, RoleID),
    FOREIGN KEY (MaUser) REFERENCES Users(MaUser),
    FOREIGN KEY (RoleID) REFERENCES Roles(RoleID)
);

-- Tạo bảng chi tiết cho Đơn Hàng
CREATE TABLE ChiTietDonHang (
    MaDonHang INT,
    MaSP INT,
    SoLuong INT,
    DonGia DECIMAL(18,2), -- Lưu giá tại thời điểm mua
    PRIMARY KEY (MaDonHang, MaSP),
    FOREIGN KEY (MaDonHang) REFERENCES DonHang(MaDonHang),
    FOREIGN KEY (MaSP) REFERENCES SanPham(MaSP)
);
GO




INSERT INTO Users (TenND, SDT, DiaChi, Avatar) VALUES
(N'Nguyễn Văn A', '0912345678', N'Hà Nội', 'avatar1.jpg'),
(N'Trần Thị B', '0987654321', N'Hồ Chí Minh', 'avatar2.jpg'),
(N'Lê Văn C', '0909123456', N'Đà Nẵng', 'avatar3.jpg'),
(N'Phạm D', '0933112233', N'Hải Phòng', 'avatar4.jpg'),
(N'Hoàng E', '0977886655', N'Cần Thơ', 'avatar5.jpg');

INSERT INTO LoaiSP (TenLoai) VALUES
(N'Rau củ'),
(N'Trái cây'),
(N'Thịt'),
(N'Hải sản'),
(N'Gia vị');

INSERT INTO DonViTinh (TenDVT) VALUES
(N'Kg'),
(N'Gram'),
(N'Bó'),
(N'Thùng'),
(N'Lon');

INSERT INTO XuatXu (NoiXuatXu) VALUES
(N'Việt Nam'),
(N'Thái Lan'),
(N'Mỹ'),
(N'Nhật Bản'),
(N'Hàn Quốc');

INSERT INTO GioHang (MaUser, GiaTriGioHang) VALUES
(1, 150000),
(2, 230000),
(3, 78000),
(4, 99000),
(5, 450000);

INSERT INTO SanPham (TenSP, GiaSP, MaXuatXu, MaLoai, MaDVT, ImageSP) VALUES
(N'Cà chua', 25000, 1, 1, 1, 'cachua.jpg'),
(N'Khoai tây', 30000, 1, 1, 1, 'khoaitay.jpg'),
(N'Táo Mỹ', 90000, 3, 2, 1, 'taomy.jpg'),
(N'Thịt bò Mỹ', 250000, 3, 3, 1, 'bo.jpg'),
(N'Tôm Sú', 220000, 1, 4, 1, 'tom.jpg');

INSERT INTO CTGH (MaGioHang, MaSP, SoLuong) VALUES
(1, 1, 2),
(2, 3, 1),
(3, 2, 4),
(4, 4, 1),
(5, 5, 2);

INSERT INTO Gmail (TenGmail, MaUser, Image, Password) VALUES
('usera@gmail.com', 1, 'gmail1.jpg', 'pass123'),
('userb@gmail.com', 2, 'gmail2.jpg', 'pass456'),
('userc@gmail.com', 3, 'gmail3.jpg', 'pass789'),
('userd@gmail.com', 4, 'gmail4.jpg', 'p4444'),
('usere@gmail.com', 5, 'gmail5.jpg', 'p5555');

INSERT INTO DonHang (MaUser, TrangThai, TongGiaTriDonHang) VALUES
(1, N'Chờ xác nhận', 150000),
(2, N'Đang giao', 230000),
(3, N'Hoàn thành', 78000),
(4, N'Huỷ', 99000),
(5, N'Chờ xác nhận', 450000);

INSERT INTO HoaDon (MaUser) VALUES
(1),
(2),
(3),
(4),
(5);

INSERT INTO CTHD (MaHD, MaSP, SoLuong, NgayDat, ThanhTien) VALUES
(1, 1, 2, '2024-01-10', 50000),
(2, 3, 1, '2024-01-11', 90000),
(3, 2, 3, '2024-01-12', 90000),
(4, 4, 1, '2024-01-15', 250000),
(5, 5, 2, '2024-01-16', 440000);

INSERT INTO ThanhTien (MaUser, MaHD, SDTNhan, DiaChiNhan, PhuongThucThanhToan, TongThanhTien) VALUES
(1, 1, '0912345678', N'Hà Nội', N'Tiền mặt', 50000),
(2, 2, '0987654321', N'Hồ Chí Minh', N'Chuyển khoản', 90000),
(3, 3, '0909123456', N'Đà Nẵng', N'Momo', 90000),
(4, 4, '0933112233', N'Hải Phòng', N'Tiền mặt', 250000),
(5, 5, '0977886655', N'Cần Thơ', N'Momo', 440000);

INSERT INTO MonAn (TenMonAn, HinhAnh, ThoiGianNau, SoNguoi, CongThuc, Tag, LoaiMonAn, Calo) VALUES
(N'Canh chua cá lóc', 'canhchua.jpg', N'30 phút', 4, N'Nấu cá với me...', N'Healthy', N'Món nước', 250),
(N'Gà kho gừng', 'gakhogung.jpg', N'45 phút', 3, N'Kho gà với gừng...', N'Protein', N'Món mặn', 350),
(N'Salad trộn', 'salad.jpg', N'15 phút', 2, N'Trộn rau củ...', N'Giảm cân', N'Món nguội', 120),
(N'Bò xào hành tây', 'boxao.jpg', N'20 phút', 3, N'Xào bò...', N'Nhanh', N'Món mặn', 310),
(N'Tôm hấp', 'tomhap.jpg', N'25 phút', 2, N'Hấp tôm...', N'Healthy', N'Hải sản', 180);
INSERT INTO NguyenLieuMonAn (MaMonAn, MaSP) VALUES
(1, 1),
(1, 5),
(2, 4),
(3, 1),
(4, 4),
(5, 5);

INSERT INTO MonAnYeuThich (MaUser, MaMonAn) VALUES
(1, 1),
(2, 3),
(3, 2),
(4, 5),
(5, 4);

SELECT * FROM GioHang g
JOIN CTGH ct ON g.MaGioHang = ct.MaGioHang
WHERE g.MaUser = 1;
SELECT * FROM MonAnYeuThich
SELECT * FROM NguyenLieuMonAn

INSERT INTO MonAn (TenMonAn, HinhAnh, ThoiGianNau, SoNguoi, CongThuc, Tag, LoaiMonAn, Calo) VALUES
(N'Canh chua cá bbc', 'canhchua.jpg', N'30 phút', 4, N'Nấu cá với me...', N'Healthy', N'Món nước', 250)
INSERT INTO MonAn (TenMonAn, HinhAnh, ThoiGianNau, SoNguoi, CongThuc, Tag, LoaiMonAn, Calo) VALUES
(N'Cá lóc chiên', 'canhchua.jpg', N'30 phút', 4, N'Nấu cá với me...', N'Healthy', N'Món nước', 250)
INSERT INTO MonAn (TenMonAn, HinhAnh, ThoiGianNau, SoNguoi, CongThuc, Tag, LoaiMonAn, Calo) VALUES
(N'Canh chua rong biển', 'canhchua.jpg', N'30 phút', 4, N'Nấu cá với me...', N'Healthy', N'Món nước', 250)
INSERT INTO MonAn (TenMonAn, HinhAnh, ThoiGianNau, SoNguoi, CongThuc, Tag, LoaiMonAn, Calo) VALUES
(N'Canh chua cá lóc cay', 'canhchua.jpg', N'30 phút', 4, N'Nấu cá với me...', N'Healthy', N'Món nước', 250)
INSERT INTO MonAnYeuThich (MaUser, MaMonAn) VALUES
(1,6)
INSERT INTO MonAnYeuThich (MaUser, MaMonAn) VALUES
(1,7)
INSERT INTO MonAnYeuThich (MaUser, MaMonAn) VALUES
(1,8)
INSERT INTO MonAnYeuThich (MaUser, MaMonAn) VALUES
(1,9)


INSERT INTO RoleS (RoleName)
VALUES ('ADMIN'), ('USER');
INSERT INTO RoleS (RoleName)
VALUES ('BLOCK')

INSERT INTO Users (TenND, SDT, DiaChi)
VALUES (N'ADMIN SYSTEM', '0000000000', N'Hệ thống');

INSERT INTO Gmail (TenGmail, Password, MaUser)
VALUES ('admin@system.com', 'admin123', SCOPE_IDENTITY());

IF NOT EXISTS (SELECT 1 FROM Roles WHERE RoleName = 'ADMIN')
    INSERT INTO Roles (RoleName) VALUES ('ADMIN');

INSERT INTO UserRoles (MaUser, RoleID)
SELECT u.MaUser, r.RoleID
FROM Users u, Roles r
WHERE u.TenND = N'ADMIN SYSTEM'
AND r.RoleName = 'ADMIN';
GO
INSERT INTO ChiTietDonHang (MaDonHang, MaSP, SoLuong, DonGia) VALUES 
(1, 1, 6, 25000),
(2, 3, 2, 90000),
(2, 1, 2, 25000),
(3, 1, 3, 26000),
(4, 2, 3, 33000),
(5, 3, 5, 90000);




SELECT * FROM HoaDon
SELECT * FROM ChiTietDonHang
Select * from SanPham
Select * from Gmail
Select * from Users
Select * from ThanhTien
Select * from MonAn
Select * from MonAnYeuThich