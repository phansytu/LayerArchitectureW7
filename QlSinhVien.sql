IF EXISTS (SELECT *
           FROM   sys.databases
           WHERE  name = 'QlStudent')
    DROP DATABASE QlStudent;


GO
CREATE DATABASE QlStudent;


GO
USE QlStudent;


GO
CREATE TABLE Subject (
    id     INT           IDENTITY (1, 1) PRIMARY KEY,
    maBM   VARCHAR (10)  UNIQUE NOT NULL,
    tenMon NVARCHAR (50) NOT NULL
);


GO
CREATE TABLE Classes (
    id          INT           IDENTITY (1, 1) PRIMARY KEY,
    ClassCode   VARCHAR (10)  UNIQUE NOT NULL,
    ClassName   VARCHAR (10)  NOT NULL,
    chuyenNganh NVARCHAR (50),
    SubjectId   INT          ,
    CONSTRAINT FK_Classes_Subject FOREIGN KEY (SubjectId) REFERENCES Subject (id) ON DELETE SET NULL
);


GO
CREATE TABLE Student (
    id          INT           IDENTITY (1, 1) PRIMARY KEY,
    msv         VARCHAR (10)  UNIQUE NOT NULL,
    Name        NVARCHAR (50) NOT NULL,
    Gender      BIT          , -- 1: Nam, 0: Nữ
    DateOfBirth DATE         ,
    email       VARCHAR (100),
    diemTb      FLOAT        ,
    ClassesId   INT          ,
    CONSTRAINT FK_Student_Classes FOREIGN KEY (ClassesId) REFERENCES Classes (id) ON DELETE SET NULL
);


GO
INSERT  INTO dbo.Subject (
    maBM,
    tenMon
)
VALUES                  ('BM001', N'Toán giải tích'),
('BM002', N'Tin văn phòng'),
('BM003', N'Tin cơ sở'),
('BM004', N'Học máy');


GO
INSERT  INTO dbo.Classes (
    ClassCode,
    ClassName,
    chuyenNganh,
    SubjectId
)
VALUES                  ('L0001', 'P01', N'CNTT 1', (SELECT id
                                                     FROM   Subject
                                                     WHERE  maBM = 'BM001')),
('L0002', 'P02', N'CNTT 2', (SELECT id
                             FROM   Subject
                             WHERE  maBM = 'BM001')),
('L0003', 'P03', N'CNTT 3', (SELECT id
                             FROM   Subject
                             WHERE  maBM = 'BM002')),
('L0004', 'P04', N'CNTT 4', (SELECT id
                             FROM   Subject
                             WHERE  maBM = 'BM003')),
('L0005', 'P05', N'Khoa học dữ liệu', (SELECT id
                                       FROM   Subject
                                       WHERE  maBM = 'BM004'));


GO
INSERT  INTO dbo.Student (
    msv,
    Name,
    Gender,
    DateOfBirth,
    email,
    diemTb,
    ClassesId
)
VALUES                  ('MSV01', N'Phan Sỹ Tú', 1, '2005-08-24', 'phansytu02@gmail.com', 8.55, (SELECT id
                                                                                                 FROM   Classes
                                                                                                 WHERE  ClassCode = 'L0001')),
('MSV02', N'Nguyễn Văn A', 0, '2005-08-24', 'phansytu03@gmail.com', 8.65, (SELECT id
                                                                           FROM   Classes
                                                                           WHERE  ClassCode = 'L0002')),
('MSV03', N'Nguyễn Trang Lăng', 0, '2005-05-20', NULL, NULL, NULL),
('MSV04', N'Lê Văn C', 1, '2005-03-20', 'levanc@gmail.com', 6.95, (SELECT id
                                                                   FROM   Classes
                                                                   WHERE  ClassCode = 'L0004')),
('MSV05', N'Phạm Thị D', 0, '2005-07-12', 'phamthid@gmail.com', 9.10, (SELECT id
                                                                       FROM   Classes
                                                                       WHERE  ClassCode = 'L0005')),
('MSV06', N'Hoàng Văn E', 1, '2005-01-30', 'hoangvane@gmail.com', 7.45, (SELECT id
                                                                         FROM   Classes
                                                                         WHERE  ClassCode = 'L0001')),
('MSV07', N'Võ Thị F', 0, '2005-11-05', 'vothif@gmail.com', 8.25, (SELECT id
                                                                   FROM   Classes
                                                                   WHERE  ClassCode = 'L0002')),
('MSV08', N'Đặng Văn G', 1, '2005-06-18', 'dangvang@gmail.com', 6.75, (SELECT id
                                                                       FROM   Classes
                                                                       WHERE  ClassCode = 'L0003')),
('MSV09', N'Bùi Thị H', 0, '2005-09-22', 'buithih@gmail.com', 9.35, (SELECT id
                                                                     FROM   Classes
                                                                     WHERE  ClassCode = 'L0004')),
('MSV10', N'Nguyễn Văn I', 1, '2005-04-10', 'nguyenvani@gmail.com', 7.90, (SELECT id
                                                                           FROM   Classes
                                                                           WHERE  ClassCode = 'L0005')),
('MSV11', N'Phạm Văn K', 1, '2005-02-14', 'phamvank@gmail.com', 8.05, (SELECT id
                                                                       FROM   Classes
                                                                       WHERE  ClassCode = 'L0001')),
('MSV12', N'Nguyễn Thị L', 0, '2005-12-01', 'nguyenthil@gmail.com', 8.75, (SELECT id
                                                                           FROM   Classes
                                                                           WHERE  ClassCode = 'L0002')),
('MSV13', N'Trần Văn M', 1, '2005-05-25', 'tranvanm@gmail.com', 7.25, (SELECT id
                                                                       FROM   Classes
                                                                       WHERE  ClassCode = 'L0003')),
('MSV14', N'Lê Thị N', 0, '2005-08-08', 'lethin@gmail.com', 9.00, (SELECT id
                                                                   FROM   Classes
                                                                   WHERE  ClassCode = 'L0004')),
('MSV15', N'Hoàng Thị O', 0, '2005-10-28', 'hoangthio@gmail.com', 8.45, (SELECT id
                                                                         FROM   Classes
                                                                         WHERE  ClassCode = 'L0005'));


GO
UPDATE dbo.Student
SET    email     = '123@gmail.com',
       diemTb    = 9.08,
       ClassesId = (SELECT id
                    FROM   Classes
                    WHERE  ClassCode = 'L0001')
WHERE  msv = 'MSV03';


GO
--  SP thêm mới
CREATE OR ALTER PROCEDURE sp_Student_Create
@msv VARCHAR (10), @Name NVARCHAR (50), @Gender BIT, @DateOfBirth DATE, @email VARCHAR (100)=NULL, @diemTb FLOAT=NULL, @ClassesId INT=NULL
AS
BEGIN
    --  để ngăn SQL Server gửi thông báo về số lượng dòng (hàng) bị ảnh hưởng bởi câu lệnh T-SQL (như INSERT, UPDATE, DELETE) về cho client.
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1
               FROM   dbo.Student
               WHERE  msv = @msv)
        BEGIN
            RAISERROR (N'Mã sinh viên này đã tồn tại!', 16, 1);
            RETURN;
        END
    IF @ClassesId IS NOT NULL
       AND NOT EXISTS (SELECT 1
                       FROM   dbo.Classes
                       WHERE  id = @ClassesId)
        BEGIN
            RAISERROR (N'ID Lớp học không tồn tại!', 16, 1);
            RETURN;
        END
    INSERT  INTO dbo.Student (
        msv,
        Name,
        Gender,
        DateOfBirth,
        email,
        diemTb,
        ClassesId
    )
    VALUES                  (@msv, @Name, @Gender, @DateOfBirth, @email, @diemTb, @ClassesId);
END


GO
--SP lấy chi tiết sinh viên theo id
CREATE OR ALTER PROCEDURE sp_Student_GetById
@id INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT sv.id,
           sv.msv,
           sv.Name,
           sv.Gender,
           sv.DateOfBirth,
           sv.email,
           sv.diemTb,
           sv.ClassesId,
           lh.ClassName,
           lh.chuyenNganh,
           bm.id AS SubjectId,
           bm.tenMon
    FROM   dbo.Student AS sv
           LEFT OUTER JOIN
           dbo.Classes AS lh
           ON sv.ClassesId = lh.id
           LEFT OUTER JOIN
           dbo.Subject AS bm
           ON lh.SubjectId = bm.id
    WHERE  sv.id = @id;
END


GO
-- cập nhật thông tin sinh viên
CREATE OR ALTER PROCEDURE sp_Student_Update
@id INT, @Name NVARCHAR (50), @Gender BIT, @DateOfBirth DATE, @email VARCHAR (100), @diemTb FLOAT, @ClassesId INT
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1
                   FROM   dbo.Student
                   WHERE  id = @id)
        BEGIN
            RAISERROR (N'Không tìm thấy sinh viên cần cập nhật!', 16, 1);
            RETURN;
        END
    IF @ClassesId IS NOT NULL
       AND NOT EXISTS (SELECT 1
                       FROM   dbo.Classes
                       WHERE  id = @ClassesId)
        BEGIN
            RAISERROR (N'Lớp học không tồn tại!', 16, 1);
            RETURN;
        END
    UPDATE dbo.Student
    SET    Name        = @Name,
           Gender      = @Gender,
           DateOfBirth = @DateOfBirth,
           email       = @email,
           diemTb      = @diemTb,
           ClassesId   = @ClassesId
    WHERE  id = @id;
END


GO
-- Xóa sinh viên
CREATE OR ALTER PROCEDURE sp_Student_Delete
@id INT
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1
                   FROM   dbo.Student
                   WHERE  id = @id)
        BEGIN
            RAISERROR (N'Không tìm thấy sinh viên để xóa!', 16, 1);
            RETURN;
        END
    DELETE dbo.Student
    WHERE  id = @id;
END


GO
--Thêm bộ lọc theo Lớp, Bộ môn, Điểm số ngoài Từ khóa tìm kiếm
CREATE OR ALTER PROCEDURE sp_Student_GetPagedAdvanced
@PageIndex INT=1, @PageSize INT=10, @Keyword NVARCHAR (50)=NULL, @ClassesId INT=NULL, @SubjectId INT=NULL, @MinDiem FLOAT=NULL, @MaxDiem FLOAT=NULL, @TotalRecords INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    -- Đếm tổng bản ghi thỏa mãn bộ lọc
    SELECT @TotalRecords = COUNT(*)
    FROM   dbo.Student AS sv
           LEFT OUTER JOIN
           dbo.Classes AS lh
           ON sv.ClassesId = lh.id
    WHERE  (@Keyword IS NULL
            OR sv.Name LIKE N'%' + @Keyword + '%'
            OR sv.msv LIKE '%' + @Keyword + '%')
           AND (@ClassesId IS NULL
                OR sv.ClassesId = @ClassesId)
           AND (@SubjectId IS NULL
                OR lh.SubjectId = @SubjectId)
           AND (@MinDiem IS NULL
                OR sv.diemTb >= @MinDiem)
           AND (@MaxDiem IS NULL
                OR sv.diemTb <= @MaxDiem);
    -- Trả về dữ liệu trang hiện tại
    SELECT   sv.id,
             sv.msv,
             sv.Name,
             sv.Gender,
             sv.DateOfBirth,
             sv.email,
             sv.diemTb,
             ISNULL(lh.ClassName, N'Chưa xếp lớp') AS ClassName,
             ISNULL(bm.tenMon, N'N/A') AS tenMon
    FROM     dbo.Student AS sv
             LEFT OUTER JOIN
             dbo.Classes AS lh
             ON sv.ClassesId = lh.id
             LEFT OUTER JOIN
             dbo.Subject AS bm
             ON lh.SubjectId = bm.id
    WHERE    (@Keyword IS NULL
              OR sv.Name LIKE N'%' + @Keyword + '%'
              OR sv.msv LIKE '%' + @Keyword + '%')
             AND (@ClassesId IS NULL
                  OR sv.ClassesId = @ClassesId)
             AND (@SubjectId IS NULL
                  OR lh.SubjectId = @SubjectId)
             AND (@MinDiem IS NULL
                  OR sv.diemTb >= @MinDiem)
             AND (@MaxDiem IS NULL
                  OR sv.diemTb <= @MaxDiem)
    ORDER BY sv.id DESC
    OFFSET (@PageIndex - 1) * @PageSize ROWS FETCH NEXT @PageSize ROWS ONLY;
END


GO
--Lấy dữ liệu Tổng quan cho báo cáo
CREATE OR ALTER PROCEDURE sp_Dashboard_GetSummaryStats
AS
BEGIN
    SET NOCOUNT ON;
    SELECT (SELECT COUNT(*)
            FROM   dbo.Student) AS TongSoStudent,
           (SELECT COUNT(*)
            FROM   dbo.Classes) AS TongSoLop,
           (SELECT COUNT(*)
            FROM   dbo.Subject) AS TongSoSubject,
           (SELECT ISNULL(ROUND(AVG(diemTb), 2), 0)
            FROM   dbo.Student) AS DiemTrungBinhToanTruong,
           (SELECT COUNT(*)
            FROM   dbo.Student
            WHERE  diemTb >= 8.0) AS SoStudentGioi;
END


GO
--VIEW BÁO CÁO CHI TIẾT SINH VIÊN
CREATE OR ALTER VIEW dbo.vw_DashBoard_ChiTietStudent
AS
SELECT sv.id AS StudentId,
       sv.msv AS MaStudent,
       sv.Name AS Name,
       sv.Gender AS Gender,
       CASE WHEN sv.Gender = 1 THEN N'Nam' ELSE N'Nữ' END AS GenderText,
       sv.DateOfBirth AS DateOfBirth,
       DATEDIFF(YEAR, sv.DateOfBirth, GETDATE()) - CASE WHEN DATEADD(YEAR, DATEDIFF(YEAR, sv.DateOfBirth, GETDATE()), sv.DateOfBirth) > GETDATE() THEN 1 ELSE 0 END AS Age,
       ISNULL(sv.email, N'N/A') AS Email,
       ISNULL(sv.diemTb, 0) AS DiemTB,
       CASE WHEN sv.diemTb >= 9.0 THEN N'Xuất sắc' WHEN sv.diemTb >= 8.0 THEN N'Giỏi' WHEN sv.diemTb >= 6.5 THEN N'Khá' WHEN sv.diemTb >= 5.0 THEN N'Trung bình' WHEN sv.diemTb IS NOT NULL THEN N'Yếu' ELSE N'Chưa có điểm' END AS XepLoai,
       lh.id AS ClassesId,
       ISNULL(lh.ClassCode, N'N/A') AS ClassCode,
       ISNULL(lh.ClassName, N'Chưa xếp lớp') AS ClassName,
       ISNULL(lh.chuyenNganh, N'N/A') AS ChuyenNganh,
       bm.id AS SubjectId,
       ISNULL(bm.tenMon, N'N/A') AS TenSubject
FROM   dbo.Student AS sv
       LEFT OUTER JOIN
       dbo.Classes AS lh
       ON sv.ClassesId = lh.id
       LEFT OUTER JOIN
       dbo.Subject AS bm
       ON lh.SubjectId = bm.id;


GO
-- VIEW BÁO CÁO THỐNG KÊ THEO LỚP
CREATE OR ALTER VIEW dbo.vw_DashBoard_StatisticsByClass
AS
SELECT   lh.id AS ClassesId,
         lh.ClassCode AS ClassCode,
         lh.ClassName AS ClassName,
         ISNULL(lh.chuyenNganh, N'Chưa xác định') AS ChuyenNganh,
         ISNULL(bm.tenMon, N'Chưa phân môn') AS TenSubject,
         COUNT(sv.id) AS TongSoStudent,
         SUM(CASE WHEN sv.Gender = 1 THEN 1 ELSE 0 END) AS SoNam,
         SUM(CASE WHEN sv.Gender = 0 THEN 1 ELSE 0 END) AS SoNu,
         ISNULL(ROUND(AVG(sv.diemTb), 2), 0) AS DiemTrungBinhLop,
         ISNULL(MAX(sv.diemTb), 0) AS DiemCaoNhat,
         ISNULL(MIN(sv.diemTb), 0) AS DiemThapNhat
FROM     dbo.Classes AS lh
         LEFT OUTER JOIN
         dbo.Subject AS bm
         ON lh.SubjectId = bm.id
         LEFT OUTER JOIN
         dbo.Student AS sv
         ON lh.id = sv.ClassesId
GROUP BY lh.id, lh.ClassCode, lh.ClassName, lh.chuyenNganh, bm.tenMon;


GO
USE QlStudent;


GO
-- 1. Index trên Khóa Ngoại (Tối ưu JOIN giữa các bảng)
CREATE NONCLUSTERED INDEX IX_Classes_SubjectId
    ON dbo.Classes(SubjectId);


GO
CREATE NONCLUSTERED INDEX IX_Student_ClassesId
    ON dbo.Student(ClassesId);


GO
--Index cho chức năng Tìm kiếm tên & Lọc điểm (Tối ưu WHERE & ORDER BY)
CREATE NONCLUSTERED INDEX IX_Student_Name
    ON dbo.Student(Name);


GO
-- Index kèm INCLUDE giúp phủ truy vấn (Covering Index) cho báo cáo điểm số
CREATE NONCLUSTERED INDEX IX_Student_diemTb
    ON dbo.Student(diemTb DESC)
    INCLUDE(Name, msv, ClassesId);