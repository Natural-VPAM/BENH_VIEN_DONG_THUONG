IF DB_ID('QuanLyBenhVienDongThuong') IS NOT NULL
BEGIN
    DROP DATABASE QuanLyBenhVienDongThuong
END
GO

CREATE DATABASE QuanLyBenhVienDongThuong
GO

USE QuanLyBenhVienDongThuong
GO

CREATE TABLE Khoa
(
    MaKhoa VARCHAR(10) PRIMARY KEY,
    TenKhoa NVARCHAR(100) NOT NULL UNIQUE,
    MoTa NVARCHAR(300)
)
GO

CREATE TABLE Phong
(
    MaPhong VARCHAR(10) PRIMARY KEY,
    TenPhong NVARCHAR(100) NOT NULL,
    Tang INT NOT NULL CHECK(Tang > 0),

    MaKhoa VARCHAR(10) NOT NULL,

    CONSTRAINT FK_Phong_Khoa
    FOREIGN KEY(MaKhoa)
    REFERENCES Khoa(MaKhoa)
)
GO

CREATE TABLE BacSi
(
    MaBS VARCHAR(10) PRIMARY KEY,

    HoTen NVARCHAR(100) NOT NULL,

    GioiTinh NVARCHAR(10)
    CHECK (GioiTinh IN (N'Nam',N'Nữ')),

    NgaySinh DATE NOT NULL
    CHECK (NgaySinh <= GETDATE()),

    DienThoai VARCHAR(15) NOT NULL,

    DiaChi NVARCHAR(200),

    HocVi NVARCHAR(50),

    ChuyenMon NVARCHAR(100),

    MaKhoa VARCHAR(10) NOT NULL,

    CONSTRAINT FK_BacSi_Khoa
    FOREIGN KEY(MaKhoa)
    REFERENCES Khoa(MaKhoa)
)
GO

CREATE TABLE NhanVien
(
    MaNV VARCHAR(10) PRIMARY KEY,

    HoTen NVARCHAR(100) NOT NULL,

    GioiTinh NVARCHAR(10)
    CHECK (GioiTinh IN (N'Nam',N'Nữ')),

    NgaySinh DATE
    CHECK (NgaySinh <= GETDATE()),

    DienThoai VARCHAR(15),

    DiaChi NVARCHAR(200),

    ChucVu NVARCHAR(100) NOT NULL
)
GO

CREATE TABLE BenhNhan
(
    MaBN VARCHAR(10) PRIMARY KEY,

    HoTen NVARCHAR(100) NOT NULL,

    GioiTinh NVARCHAR(10)
    CHECK (GioiTinh IN (N'Nam',N'Nữ')),

    NgaySinh DATE NOT NULL
    CHECK (NgaySinh <= GETDATE()),

    CCCD VARCHAR(12) NOT NULL UNIQUE,

    DiaChi NVARCHAR(200),

    DienThoai VARCHAR(15) NOT NULL,

    SoBHYT VARCHAR(30),

    NgayDangKy DATETIME
    DEFAULT GETDATE()
)
GO

CREATE TABLE GiuongBenh
(
    MaGiuong VARCHAR(10) PRIMARY KEY,

    MaPhong VARCHAR(10) NOT NULL,

    TrangThai NVARCHAR(50) NOT NULL
    CHECK
    (
         TrangThai IN
         (
            N'Trống',
            N'Đang sử dụng',
            N'Bảo trì'
         )
    ),

    FOREIGN KEY(MaPhong)
    REFERENCES Phong(MaPhong)
)
GO

CREATE TABLE HoSoKhamBenh
(
    MaHS VARCHAR(10) PRIMARY KEY,

    MaBN VARCHAR(10) NOT NULL,

    NgayTao DATETIME
    DEFAULT GETDATE(),

    FOREIGN KEY(MaBN)
    REFERENCES BenhNhan(MaBN)
)
GO

CREATE TABLE LichKham
(
    MaLich VARCHAR(10) PRIMARY KEY,

    MaBN VARCHAR(10) NOT NULL,

    MaBS VARCHAR(10) NOT NULL,

    NgayKham DATE NOT NULL,

    GioKham TIME NOT NULL,

    TrangThai NVARCHAR(50) NOT NULL
    DEFAULT N'Chờ khám',

    FOREIGN KEY(MaBN)
    REFERENCES BenhNhan(MaBN),

    FOREIGN KEY(MaBS)
    REFERENCES BacSi(MaBS)
)
GO

CREATE UNIQUE INDEX UX_LichKham_BacSi
ON LichKham
(
    MaBS,
    NgayKham,
    GioKham
)
GO

CREATE TABLE PhieuKham
(
    MaPK VARCHAR(10) PRIMARY KEY,

    MaHS VARCHAR(10) NOT NULL,

    MaBS VARCHAR(10) NOT NULL,

    NgayKham DATETIME NOT NULL,

    TrieuChung NVARCHAR(500),

    ChanDoan NVARCHAR(500),

    KetLuan NVARCHAR(500),

    FOREIGN KEY(MaHS)
    REFERENCES HoSoKhamBenh(MaHS),

    FOREIGN KEY(MaBS)
    REFERENCES BacSi(MaBS)
)
GO

CREATE TABLE DichVu
(
    MaDV VARCHAR(10) PRIMARY KEY,

    TenDV NVARCHAR(200) NOT NULL,

    DonGia DECIMAL(18,0) NOT NULL
    CHECK (DonGia >= 0),

    MoTa NVARCHAR(500)
)
GO

CREATE TABLE ChiTietDichVu
(
    MaPK VARCHAR(10),

    MaDV VARCHAR(10),

    SoLuong INT NOT NULL
    DEFAULT 1
    CHECK (SoLuong > 0),

    DonGia DECIMAL(18,0) NOT NULL,

    ThanhTien DECIMAL(18,0) NOT NULL,

    PRIMARY KEY(MaPK, MaDV),

    FOREIGN KEY(MaPK)
    REFERENCES PhieuKham(MaPK),

    FOREIGN KEY(MaDV)
    REFERENCES DichVu(MaDV)
)
GO

CREATE TABLE Thuoc
(
    MaThuoc VARCHAR(10) PRIMARY KEY,

    TenThuoc NVARCHAR(200) NOT NULL,

    DonViTinh NVARCHAR(20) NOT NULL,

    DonGia DECIMAL(18,0) NOT NULL
    CHECK (DonGia >= 0),

    SoLuongTon INT NOT NULL
    CHECK (SoLuongTon >= 0)
)
GO

CREATE TABLE DonThuoc
(
    MaDon VARCHAR(10) PRIMARY KEY,

    MaPK VARCHAR(10) NOT NULL,

    NgayLap DATETIME
    DEFAULT GETDATE(),

    FOREIGN KEY(MaPK)
    REFERENCES PhieuKham(MaPK)
)
GO

CREATE TABLE ChiTietDonThuoc
(
    MaDon VARCHAR(10),

    MaThuoc VARCHAR(10),

    SoLuong INT NOT NULL
    CHECK (SoLuong > 0),

    CachDung NVARCHAR(300) NOT NULL,

    PRIMARY KEY(MaDon, MaThuoc),

    FOREIGN KEY(MaDon)
    REFERENCES DonThuoc(MaDon),

    FOREIGN KEY(MaThuoc)
    REFERENCES Thuoc(MaThuoc)
)
GO

CREATE TABLE ThanhToan
(
    MaTT VARCHAR(10) PRIMARY KEY,

    MaPK VARCHAR(10) UNIQUE NOT NULL,

    TongTien DECIMAL(18,0) NOT NULL
    CHECK (TongTien >= 0),

    TienBHYT DECIMAL(18,0) NOT NULL
    CHECK (TienBHYT >= 0),

    TienBenhNhanTra DECIMAL(18,0) NOT NULL
    CHECK (TienBenhNhanTra >= 0),

    NgayThanhToan DATETIME NOT NULL,

    HinhThucThanhToan NVARCHAR(50),

    FOREIGN KEY(MaPK)
    REFERENCES PhieuKham(MaPK)
)
GO

CREATE TABLE TaiKhoan
(
    TenDangNhap VARCHAR(50) PRIMARY KEY,

    MatKhau VARCHAR(255) NOT NULL,

    VaiTro NVARCHAR(50) NOT NULL
    CHECK
    (
        VaiTro IN
        (
            'Admin',
            'BacSi',
            'TiepNhan',
            'ThuNgan'
        )
    ),

    MaNV VARCHAR(10) NULL,

    MaBS VARCHAR(10) NULL,

    FOREIGN KEY(MaNV)
    REFERENCES NhanVien(MaNV),

    FOREIGN KEY(MaBS)
    REFERENCES BacSi(MaBS),

    CONSTRAINT CK_TaiKhoan_User
    CHECK
    (
        (MaNV IS NULL AND MaBS IS NOT NULL)
        OR
        (MaNV IS NOT NULL AND MaBS IS NULL)
        OR
        (VaiTro='Admin' AND MaNV IS NULL AND MaBS IS NULL)
    )
)
GO

CREATE VIEW v_LichKham
AS
SELECT
    lk.MaLich,
    bn.HoTen AS BenhNhan,
    bs.HoTen AS BacSi,
    lk.NgayKham,
    lk.GioKham,
    lk.TrangThai
FROM LichKham lk
INNER JOIN BenhNhan bn
ON lk.MaBN = bn.MaBN
INNER JOIN BacSi bs
ON lk.MaBS = bs.MaBS
GO

CREATE PROC sp_ThemBenhNhan
(
    @MaBN VARCHAR(10),
    @HoTen NVARCHAR(100),
    @GioiTinh NVARCHAR(10),
    @NgaySinh DATE,
    @CCCD VARCHAR(12),
    @DiaChi NVARCHAR(200),
    @DienThoai VARCHAR(15),
    @SoBHYT VARCHAR(30)
)
AS
BEGIN

    INSERT INTO BenhNhan
    (
        MaBN,
        HoTen,
        GioiTinh,
        NgaySinh,
        CCCD,
        DiaChi,
        DienThoai,
        SoBHYT
    )
    VALUES
    (
        @MaBN,
        @HoTen,
        @GioiTinh,
        @NgaySinh,
        @CCCD,
        @DiaChi,
        @DienThoai,
        @SoBHYT
    )

END
GO

CREATE PROC sp_DatLichKham
(
    @MaLich VARCHAR(10),
    @MaBN VARCHAR(10),
    @MaBS VARCHAR(10),
    @NgayKham DATE,
    @GioKham TIME
)
AS
BEGIN

SET XACT_ABORT ON

BEGIN TRAN

IF EXISTS
(
    SELECT *
    FROM LichKham
    WHERE MaBS = @MaBS
    AND NgayKham = @NgayKham
    AND GioKham = @GioKham
)
BEGIN

    ROLLBACK TRAN

    RAISERROR
    (
        N'Bác sĩ đã có lịch khám',
        16,
        1
    )

    RETURN

END

INSERT INTO LichKham
(
    MaLich,
    MaBN,
    MaBS,
    NgayKham,
    GioKham,
    TrangThai
)
VALUES
(
    @MaLich,
    @MaBN,
    @MaBS,
    @NgayKham,
    @GioKham,
    N'Chờ khám'
)

COMMIT TRAN

END
GO

INSERT INTO Khoa VALUES
('KHCC',N'Hồi sức cấp cứu',N'Cấp cứu'),
('KSAN',N'Sản',N'Sản phụ khoa'),
('KDL',N'Da liễu',N'Da liễu'),
('KTMH',N'Tai Mũi Họng',N'TMH'),
('KRHM',N'Răng Hàm Mặt',N'RHM'),
('KNHI',N'Nhi',N'Nhi khoa'),
('KNOI',N'Nội',N'Nội khoa'),
('KPHCN',N'PHCN',N'Phục hồi chức năng');
GO

INSERT INTO Phong VALUES
('P001',N'Phòng Nội 1',1,'KNOI'),
('P002',N'Phòng Nội 2',1,'KNOI'),
('P003',N'Phòng Nhi',2,'KNHI');
GO

INSERT INTO BacSi VALUES
('BS001',N'Nguyễn Văn An',N'Nam',
'1980-05-10','0901111111',
N'Hà Nội',
N'Tiến sĩ',
N'Nội khoa',
'KNOI'),

('BS002',N'Trần Thị Bình',N'Nữ',
'1985-03-15','0902222222',
N'Hà Nội',
N'Thạc sĩ',
N'Nhi khoa',
'KNHI');
GO

INSERT INTO NhanVien VALUES
('NV001',N'Lê Văn Nam',N'Nam',
'1990-01-01','0903333333',
N'Hà Nội',N'Tiếp nhận'),

('NV002',N'Phạm Thị Lan',N'Nữ',
'1992-02-02','0904444444',
N'Hà Nội',N'Thu ngân');
GO

INSERT INTO BenhNhan VALUES
('BN001',N'Nguyễn Văn Cường',
N'Nam',
'1998-02-15',
'001998123456',
N'Hà Nội',
'0911111111',
'BHYT001',
GETDATE());
GO

INSERT INTO Thuoc VALUES
('T001',N'Paracetamol',N'Viên',1000,500),
('T002',N'Amoxicillin',N'Viên',3000,300),
('T003',N'Vitamin C',N'Viên',500,1000);
GO

INSERT INTO DichVu VALUES
('DV01',N'Khám chuyên gia trong giờ',300000,N''),
('DV02',N'Khám chuyên gia ngoài giờ',350000,N''),
('DV03',N'Cấy chỉ trong giờ',400000,N''),
('DV04',N'Cấy chỉ ngoài giờ',500000,N''),
('DV05',N'Tổng phân tích nước tiểu',45000,N''),
('DV06',N'HBsAg Test Nhanh',80000,N''),
('DV07',N'Định lượng Cholesterol',35000,N''),
('DV08',N'MRI Cột Sống',180000,N''),
('DV09',N'X-Quang Ngực',80000,N''),
('DV10',N'Siêu Âm Ổ Bụng',150000,N'');
GO

INSERT INTO TaiKhoan
VALUES
(
'admin',
'8D969EEF6ECAD3C29A3A629280E686CF0C3F5D5A86AFF3CA12020C923ADC6C92',
'Admin',
NULL,
NULL
);
GO