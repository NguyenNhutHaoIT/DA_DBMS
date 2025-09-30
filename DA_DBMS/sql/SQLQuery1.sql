-- Kiểm tra giáo viên tồn tại bằng Email, CMND, hoặc SoDinhDanhCaNhan
CREATE or alter FUNCTION fn_KiemTraGiaoVien_TonTai
(
    @Email NVARCHAR(100) = NULL,
    @CMND_CCCD NVARCHAR(20) = NULL,
    @SoDinhDanhCaNhan NVARCHAR(20) = NULL
)
RETURNS BIT
AS
BEGIN
    DECLARE @result BIT = 0;

    IF EXISTS (
        SELECT 1 FROM GiaoVien
        WHERE (@Email IS NOT NULL AND Email = @Email)
           OR (@CMND_CCCD IS NOT NULL AND CMND_CCCD = @CMND_CCCD)
           OR (@SoDinhDanhCaNhan IS NOT NULL AND SoDinhDanhCaNhan = @SoDinhDanhCaNhan)
    )
        SET @result = 1;

    RETURN @result;
END;
GO


-- Kiểm tra GV có phân công không
CREATE FUNCTION fn_KiemTraGiaoVien_CoPhanCong(@GiaoVienID INT)
RETURNS BIT
AS
BEGIN
    DECLARE @result BIT = 0;
    IF EXISTS (SELECT 1 FROM PhanCong WHERE GiaoVienID = @GiaoVienID)
        SET @result = 1;
    RETURN @result;
END;
GO

-- Kiểm tra GV có đang làm GVCN không
CREATE FUNCTION fn_KiemTraGiaoVien_ChuNhiem(@GiaoVienID INT)
RETURNS BIT
AS
BEGIN
    DECLARE @result BIT = 0;
    IF EXISTS (SELECT 1 FROM LopHoc WHERE GiaoVienChuNhiemID = @GiaoVienID)
        SET @result = 1;
    RETURN @result;
END;
GO

-- Thêm giáo viên (phải nhập các trường bắt buộc)
CREATE PROCEDURE sp_GiaoVien_Them
    @HoTen NVARCHAR(100),
    @NgaySinh DATE,
    @GioiTinh TINYINT,
    @TrangThai TINYINT,
    @LoaiNV NVARCHAR(50),
    @LaTuyenMoi BIT = NULL,
    @CMND_CCCD NVARCHAR(20) = NULL,
    @SoDinhDanhCaNhan NVARCHAR(20) = NULL,
    @Email NVARCHAR(100) = NULL,
    @DienThoai NVARCHAR(20) = NULL,
    @DanToc NVARCHAR(50) = NULL,
    @TonGiao NVARCHAR(50) = NULL,
    @LaDoanVien BIT = NULL,
    @LaDangVien BIT = NULL,
    @SoSoBHXH NVARCHAR(50) = NULL,
    @NoiThuongTru NVARCHAR(200) = NULL,
    @QueQuan NVARCHAR(200) = NULL
AS
BEGIN
    -- Kiểm tra trùng dữ liệu
    IF dbo.fn_KiemTraGiaoVien_TonTai(@Email, @CMND_CCCD, @SoDinhDanhCaNhan) = 1
    BEGIN
        RAISERROR(N'Giáo viên đã tồn tại với Email/CMND/Số định danh.', 16, 1);
        RETURN;
    END;

    -- Thêm mới
    INSERT INTO GiaoVien (HoTen, NgaySinh, GioiTinh, TrangThai, LoaiNV, LaTuyenMoi,
        CMND_CCCD, SoDinhDanhCaNhan, Email, DienThoai, DanToc, TonGiao, LaDoanVien,
        LaDangVien, SoSoBHXH, NoiThuongTru, QueQuan)
    VALUES (@HoTen, @NgaySinh, @GioiTinh, @TrangThai, @LoaiNV, @LaTuyenMoi,
        @CMND_CCCD, @SoDinhDanhCaNhan, @Email, @DienThoai, @DanToc, @TonGiao,
        @LaDoanVien, @LaDangVien, @SoSoBHXH, @NoiThuongTru, @QueQuan);
END;
GO


-- Sửa thông tin giáo viên
CREATE PROCEDURE sp_GiaoVien_Sua
    @GiaoVienID INT,
    @HoTen NVARCHAR(100),
    @NgaySinh DATE,
    @GioiTinh TINYINT,
    @TrangThai TINYINT,
    @LoaiNV NVARCHAR(50),
    @LaTuyenMoi BIT = NULL,
    @CMND_CCCD NVARCHAR(20) = NULL,
    @SoDinhDanhCaNhan NVARCHAR(20) = NULL,
    @Email NVARCHAR(100) = NULL,
    @DienThoai NVARCHAR(20) = NULL,
    @DanToc NVARCHAR(50) = NULL,
    @TonGiao NVARCHAR(50) = NULL,
    @LaDoanVien BIT = NULL,
    @LaDangVien BIT = NULL,
    @SoSoBHXH NVARCHAR(50) = NULL,
    @NoiThuongTru NVARCHAR(200) = NULL,
    @QueQuan NVARCHAR(200) = NULL
AS
BEGIN
    UPDATE GiaoVien
    SET HoTen=@HoTen, NgaySinh=@NgaySinh, GioiTinh=@GioiTinh,
        TrangThai=@TrangThai, LoaiNV=@LoaiNV, LaTuyenMoi=@LaTuyenMoi,
        CMND_CCCD=@CMND_CCCD, SoDinhDanhCaNhan=@SoDinhDanhCaNhan,
        Email=@Email, DienThoai=@DienThoai, DanToc=@DanToc,
        TonGiao=@TonGiao, LaDoanVien=@LaDoanVien, LaDangVien=@LaDangVien,
        SoSoBHXH=@SoSoBHXH, NoiThuongTru=@NoiThuongTru, QueQuan=@QueQuan
    WHERE GiaoVienID=@GiaoVienID;
END;
GO
CREATE PROCEDURE sp_GiaoVien_Xoa
    @GiaoVienID INT
AS
BEGIN
    SET NOCOUNT ON;

    -- Xóa các phân công liên quan
    DELETE FROM PhanCong WHERE GiaoVienID = @GiaoVienID;

    -- Nếu là GVCN thì set NULL
    UPDATE LopHoc
    SET GiaoVienChuNhiemID = NULL
    WHERE GiaoVienChuNhiemID = @GiaoVienID;

    -- Xóa giáo viên
    DELETE FROM GiaoVien WHERE GiaoVienID = @GiaoVienID;
END;
GO


-- Thêm môn học
CREATE PROCEDURE sp_MonHoc_Them
    @TenMon NVARCHAR(100)
AS
BEGIN
    INSERT INTO MonHoc (TenMon) VALUES (@TenMon);
END
GO

-- Sửa môn học
CREATE PROCEDURE sp_MonHoc_Sua
    @MonHocID INT,
    @TenMon NVARCHAR(100)
AS
BEGIN
    UPDATE MonHoc SET TenMon=@TenMon WHERE MonHocID=@MonHocID;
END
GO

-- Xóa môn học
CREATE PROCEDURE sp_MonHoc_Xoa
    @MonHocID INT
AS
BEGIN
    DELETE FROM MonHoc WHERE MonHocID=@MonHocID;
END
GO

-- Tìm kiếm môn học
CREATE PROCEDURE sp_MonHoc_TimKiem
    @TuKhoa NVARCHAR(100)
AS
BEGIN
    SELECT * FROM MonHoc WHERE TenMon LIKE '%' + @TuKhoa + '%';
END
GO

-- Thêm lớp học
CREATE PROCEDURE sp_LopHoc_Them
    @TenLop NVARCHAR(50),
    @Khoi TINYINT,
    @NamHoc NVARCHAR(20),
    @GiaoVienChuNhiemID INT = NULL
AS
BEGIN
    INSERT INTO LopHoc (TenLop, Khoi, NamHoc, GiaoVienChuNhiemID)
    VALUES (@TenLop, @Khoi, @NamHoc, @GiaoVienChuNhiemID);
END
GO

-- Sửa lớp học
CREATE PROCEDURE sp_LopHoc_Sua
    @LopHocID INT,
    @TenLop NVARCHAR(50),
    @Khoi TINYINT,
    @NamHoc NVARCHAR(20),
    @GiaoVienChuNhiemID INT = NULL
AS
BEGIN
    UPDATE LopHoc
    SET TenLop=@TenLop, Khoi=@Khoi, NamHoc=@NamHoc, GiaoVienChuNhiemID=@GiaoVienChuNhiemID
    WHERE LopHocID=@LopHocID;
END
GO

-- Xóa lớp học
CREATE PROCEDURE sp_LopHoc_Xoa
    @LopHocID INT
AS
BEGIN
    DELETE FROM LopHoc WHERE LopHocID=@LopHocID;
END
GO

-- Tìm kiếm lớp học
CREATE PROCEDURE sp_LopHoc_TimKiem
    @TuKhoa NVARCHAR(50)
AS
BEGIN
    SELECT * FROM LopHoc
    WHERE TenLop LIKE '%' + @TuKhoa + '%'
       OR NamHoc LIKE '%' + @TuKhoa + '%';
END
GO

-- Thêm phân công
CREATE PROCEDURE sp_PhanCong_Them
    @GiaoVienID INT,
    @MonHocID INT,
    @LopHocID INT,
    @NamHoc NVARCHAR(20)
AS
BEGIN
    INSERT INTO PhanCong (GiaoVienID, MonHocID, LopHocID, NamHoc)
    VALUES (@GiaoVienID, @MonHocID, @LopHocID, @NamHoc);
END
GO

-- Sửa phân công
CREATE PROCEDURE sp_PhanCong_Sua
    @PhanCongID INT,
    @GiaoVienID INT,
    @MonHocID INT,
    @LopHocID INT,
    @NamHoc NVARCHAR(20)
AS
BEGIN
    UPDATE PhanCong
    SET GiaoVienID=@GiaoVienID, MonHocID=@MonHocID, LopHocID=@LopHocID, NamHoc=@NamHoc
    WHERE PhanCongID=@PhanCongID;
END
GO

-- Xóa phân công
CREATE PROCEDURE sp_PhanCong_Xoa
    @PhanCongID INT
AS
BEGIN
    DELETE FROM PhanCong WHERE PhanCongID=@PhanCongID;
END
GO

-- Tìm kiếm phân công
CREATE PROCEDURE sp_PhanCong_TimKiem
    @TuKhoa NVARCHAR(100)
AS
BEGIN
    SELECT PC.*, GV.HoTen, MH.TenMon, LH.TenLop
    FROM PhanCong PC
    JOIN GiaoVien GV ON PC.GiaoVienID=GV.GiaoVienID
    JOIN MonHoc MH ON PC.MonHocID=MH.MonHocID
    JOIN LopHoc LH ON PC.LopHocID=LH.LopHocID
    WHERE GV.HoTen LIKE '%' + @TuKhoa + '%'
       OR MH.TenMon LIKE '%' + @TuKhoa + '%'
       OR LH.TenLop LIKE '%' + @TuKhoa + '%';
END
GO

CREATE VIEW vw_GiaoVien
AS
SELECT 
    GV.GiaoVienID,
    GV.HoTen,
    CONVERT(VARCHAR(10), GV.NgaySinh, 103) AS NgaySinh,  -- dd/MM/yyyy
    CASE GV.GioiTinh WHEN 0 THEN N'Nữ' WHEN 1 THEN N'Nam' END AS GioiTinh,
    CASE GV.TrangThai 
        WHEN 0 THEN N'Đang làm việc'
        WHEN 1 THEN N'Nghỉ hưu'
        WHEN 2 THEN N'Nghỉ việc'
    END AS TrangThai,
    GV.LoaiNV,
    CASE GV.LaTuyenMoi WHEN 1 THEN N'Có' ELSE N'Không' END AS LaTuyenMoi,
    GV.CMND_CCCD,
    GV.SoDinhDanhCaNhan,
    GV.Email,
    GV.DienThoai,
    GV.DanToc,
    GV.TonGiao,
    CASE GV.LaDoanVien WHEN 1 THEN N'Có' ELSE N'Không' END AS LaDoanVien,
    CASE GV.LaDangVien WHEN 1 THEN N'Có' ELSE N'Không' END AS LaDangVien,
    GV.SoSoBHXH,
    GV.NoiThuongTru,
    GV.QueQuan
FROM GiaoVien GV;
GO

CREATE VIEW vw_MonHoc
AS
SELECT 
    MH.MonHocID,
    MH.TenMon
FROM MonHoc MH;
GO

CREATE VIEW vw_LopHoc
AS
SELECT 
    LH.LopHocID,
    LH.TenLop,
    CASE LH.Khoi
        WHEN 10 THEN N'Khối 10'
        WHEN 11 THEN N'Khối 11'
        WHEN 12 THEN N'Khối 12'
    END AS Khoi,
    LH.NamHoc,
    GV.HoTen AS GiaoVienChuNhiem
FROM LopHoc LH
LEFT JOIN GiaoVien GV ON LH.GiaoVienChuNhiemID = GV.GiaoVienID;
GO

CREATE VIEW vw_PhanCong
AS
SELECT 
    PC.PhanCongID,
    GV.HoTen AS TenGiaoVien,
    MH.TenMon AS TenMonHoc,
    LH.TenLop,
    CASE LH.Khoi
        WHEN 10 THEN N'Khối 10'
        WHEN 11 THEN N'Khối 11'
        WHEN 12 THEN N'Khối 12'
    END AS Khoi,
    PC.NamHoc
FROM PhanCong PC
JOIN GiaoVien GV ON PC.GiaoVienID = GV.GiaoVienID
JOIN MonHoc MH ON PC.MonHocID = MH.MonHocID
JOIN LopHoc LH ON PC.LopHocID = LH.LopHocID;
GO

CREATE VIEW vw_UserLogin
AS
SELECT 
    U.Username,
    -- Không hiển thị password vì bảo mật
    CASE U.Role
        WHEN 'Admin' THEN N'Quản trị'
        WHEN 'GiaoVien' THEN N'Giáo viên'
        WHEN 'NhanVien' THEN N'Nhân viên'
    END AS VaiTro
FROM UserLogin U;
GO

CREATE FUNCTION fn_CheckLogin
(
    @UserName NVARCHAR(50),
    @Password NVARCHAR(100)
)
RETURNS NVARCHAR(20)
AS
BEGIN
    DECLARE @Role NVARCHAR(20);

    SELECT @Role = Role
    FROM UserLogin
    WHERE UserName = @UserName
      AND Password = @Password;

    RETURN ISNULL(@Role, 'Invalid');
END;
GO
