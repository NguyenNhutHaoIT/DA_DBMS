-- Tạo Database
IF DB_ID('GiaoVienNhanVien') IS NOT NULL
    DROP DATABASE GiaoVienNhanVien;
GO

CREATE DATABASE GiaoVienNhanVien;
GO

USE GiaoVienNhanVien;
GO

-- Xóa bảng nếu đã tồn tại
IF OBJECT_ID('PhanCong', 'U') IS NOT NULL DROP TABLE PhanCong;
IF OBJECT_ID('LopHoc', 'U') IS NOT NULL DROP TABLE LopHoc;
IF OBJECT_ID('MonHoc', 'U') IS NOT NULL DROP TABLE MonHoc;
IF OBJECT_ID('GiaoVien', 'U') IS NOT NULL DROP TABLE GiaoVien;
IF OBJECT_ID('UserLogin', 'U') IS NOT NULL DROP TABLE UserLogin;
GO

-- Bảng Giáo Viên / Nhân Viên
CREATE TABLE GiaoVien (
    GiaoVienID INT PRIMARY KEY IDENTITY,
    HoTen NVARCHAR(100) NOT NULL,
    NgaySinh DATE NOT NULL,
    GioiTinh TINYINT NOT NULL CHECK (GioiTinh IN (0,1)), -- 0=Nữ,1=Nam
    TrangThai TINYINT NOT NULL CHECK (TrangThai IN (0,1,2)), -- 0=Đang làm việc,1=Nghỉ hưu,2=Nghỉ việc
    LoaiNV NVARCHAR(50),
    LaTuyenMoi BIT NULL,
    CMND_CCCD NVARCHAR(20) UNIQUE NULL,
    SoDinhDanhCaNhan NVARCHAR(20) UNIQUE NULL,
    Email NVARCHAR(100) UNIQUE NULL,
    DienThoai NVARCHAR(20) UNIQUE NULL,
    DanToc NVARCHAR(50) NULL,
    TonGiao NVARCHAR(50) NULL,
    LaDoanVien BIT NULL,
    LaDangVien BIT NULL,
    SoSoBHXH NVARCHAR(50) NULL,
    NoiThuongTru NVARCHAR(200) NULL,
    QueQuan NVARCHAR(200) NULL
);
GO

-- Bảng Môn Học
CREATE TABLE MonHoc (
    MonHocID INT PRIMARY KEY IDENTITY,
    TenMon NVARCHAR(100) NOT NULL
);
GO

-- Bảng Lớp Học
CREATE TABLE LopHoc (
    LopHocID INT PRIMARY KEY IDENTITY,
    TenLop NVARCHAR(50) NOT NULL UNIQUE,
    Khoi TINYINT NOT NULL CHECK (Khoi BETWEEN 10 AND 12),
    NamHoc NVARCHAR(20) NOT NULL,
    GiaoVienChuNhiemID INT NULL,
    FOREIGN KEY (GiaoVienChuNhiemID) REFERENCES GiaoVien(GiaoVienID)
);
GO

-- Bảng Phân Công
CREATE TABLE PhanCong (
    PhanCongID INT PRIMARY KEY IDENTITY,
    GiaoVienID INT NOT NULL,
    MonHocID INT NOT NULL,
    LopHocID INT NOT NULL,
    NamHoc NVARCHAR(20) NOT NULL,
    FOREIGN KEY (GiaoVienID) REFERENCES GiaoVien(GiaoVienID),
    FOREIGN KEY (MonHocID) REFERENCES MonHoc(MonHocID),
    FOREIGN KEY (LopHocID) REFERENCES LopHoc(LopHocID)
);
GO

-- Bảng UserLogin
CREATE TABLE UserLogin (
   
    Username NVARCHAR(50) PRIMARY KEY,
    Password NVARCHAR(255) NOT NULL,
    Role NVARCHAR(20) NOT NULL CHECK (Role IN ('Admin','GiaoVien','NhanVien'))
);
GO