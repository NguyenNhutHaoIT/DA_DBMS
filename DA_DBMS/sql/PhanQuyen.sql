USE GiaoVienNhanVien;
GO

/* ==========================================================
   1. Tạo ROLE
   ========================================================== */
IF NOT EXISTS (SELECT * FROM sys.database_principals WHERE name = N'Admin')
    CREATE ROLE [Admin];
IF NOT EXISTS (SELECT * FROM sys.database_principals WHERE name = N'GiaoVien')
    CREATE ROLE [GiaoVien];
IF NOT EXISTS (SELECT * FROM sys.database_principals WHERE name = N'NhanVien')
    CREATE ROLE [NhanVien];
GO

/* ==========================================================
   2. VIEW & PROC hỗ trợ phân quyền
   ========================================================== */

-- View cho GiaoVien: chỉ hiển thị bản ghi của user login hiện tại
CREATE OR ALTER VIEW vw_GiaoVien_CaNhan
AS
SELECT gv.*
FROM GiaoVien gv
JOIN UserLogin ul ON gv.Email = ul.Username   -- mapping qua email = username
WHERE ul.Username = SUSER_SNAME();            -- username SQL login hiện tại
GO

-- View hiển thị MonHoc, LopHoc, PhanCong
CREATE OR ALTER VIEW vw_MonHoc AS SELECT * FROM MonHoc;
GO
CREATE OR ALTER VIEW vw_LopHoc AS SELECT * FROM LopHoc;
GO
CREATE OR ALTER VIEW vw_PhanCong AS SELECT * FROM PhanCong;
GO

-- Proc cập nhật đầy đủ thông tin cá nhân giáo viên/nhân viên
CREATE OR ALTER PROCEDURE sp_CapNhat_GiaoVienCaNhan
    @HoTen NVARCHAR(100),
    @NgaySinh DATE,
    @GioiTinh TINYINT,
    @TrangThai TINYINT,
    @LoaiNV NVARCHAR(50),
    @LaTuyenMoi BIT,
    @CMND_CCCD NVARCHAR(20),
    @SoDinhDanhCaNhan NVARCHAR(20),
    @Email NVARCHAR(100),
    @DienThoai NVARCHAR(20),
    @DanToc NVARCHAR(50),
    @TonGiao NVARCHAR(50),
    @LaDoanVien BIT,
    @LaDangVien BIT,
    @SoSoBHXH NVARCHAR(50),
    @NoiThuongTru NVARCHAR(200),
    @QueQuan NVARCHAR(200)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @GiaoVienID INT;
    SELECT @GiaoVienID = gv.GiaoVienID
    FROM GiaoVien gv
    JOIN UserLogin ul ON gv.Email = ul.Username
    WHERE ul.Username = SUSER_SNAME();

    UPDATE GiaoVien
    SET HoTen = @HoTen,
        NgaySinh = @NgaySinh,
        GioiTinh = @GioiTinh,
        TrangThai = @TrangThai,
        LoaiNV = @LoaiNV,
        LaTuyenMoi = @LaTuyenMoi,
        CMND_CCCD = @CMND_CCCD,
        SoDinhDanhCaNhan = @SoDinhDanhCaNhan,
        Email = @Email,
        DienThoai = @DienThoai,
        DanToc = @DanToc,
        TonGiao = @TonGiao,
        LaDoanVien = @LaDoanVien,
        LaDangVien = @LaDangVien,
        SoSoBHXH = @SoSoBHXH,
        NoiThuongTru = @NoiThuongTru,
        QueQuan = @QueQuan
    WHERE GiaoVienID = @GiaoVienID;
END;
GO

/* ==========================================================
   3. Cấp quyền cho ROLE
   ========================================================== */

-- 🔹 Admin: toàn quyền
GRANT CONTROL ON DATABASE::GiaoVienNhanVien TO Admin;

-- 🔹 GiaoVien + NhanVien
-- Chỉ được xem hồ sơ cá nhân qua VIEW
GRANT SELECT ON dbo.vw_GiaoVien_CaNhan TO GiaoVien;
GRANT SELECT ON dbo.vw_GiaoVien_CaNhan TO NhanVien;

-- Được sửa hồ sơ cá nhân thông qua PROC
GRANT EXECUTE ON dbo.sp_CapNhat_GiaoVienCaNhan TO GiaoVien;
GRANT EXECUTE ON dbo.sp_CapNhat_GiaoVienCaNhan TO NhanVien;

-- Được xem MonHoc, LopHoc, PhanCong
GRANT SELECT ON dbo.vw_MonHoc TO GiaoVien;
GRANT SELECT ON dbo.vw_LopHoc TO GiaoVien;
GRANT SELECT ON dbo.vw_PhanCong TO GiaoVien;

GRANT SELECT ON dbo.vw_MonHoc TO NhanVien;
GRANT SELECT ON dbo.vw_LopHoc TO NhanVien;
GRANT SELECT ON dbo.vw_PhanCong TO NhanVien;

-- Không cho phép trực tiếp xem UserLogin
DENY SELECT, INSERT, UPDATE, DELETE ON dbo.UserLogin TO GiaoVien;
DENY SELECT, INSERT, UPDATE, DELETE ON dbo.UserLogin TO NhanVien;
GO
