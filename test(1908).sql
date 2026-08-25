USE QlStudent;


GO
EXECUTE sp_help Student;

EXECUTE sp_help Classes;

EXECUTE sp_help Subject;

SELECT lh.id,
       bm.id
FROM   Classes AS lh, Subject AS bm;

SELECT *
FROM   Student;

SELECT *
FROM   Classes;

SELECT *
FROM   Subject;

ALTER TABLE Student DROP CONSTRAINT FK__Student__ClassCode__6477ECF3;

ALTER TABLE Student DROP COLUMN ClassCode;

DROP INDEX Student.IX_Student_MSV_Name_ClassCode;

ALTER TABLE Classes DROP CONSTRAINT FK__Classes__maBM__6754599E;

ALTER TABLE Classes DROP COLUMN maBM;

ALTER TABLE Student
    ADD ClassesId INT FOREIGN KEY (ClassesId) REFERENCES Classes (id);

ALTER TABLE Classes
    ADD SubjectId INT FOREIGN KEY (SubjectId) REFERENCES Subject (id);

-- alter table Student 
-- SET IDENTITY_INSERT Classes OFF;
UPDATE sv
SET    sv.ClassesId = lh.id
FROM   Student AS sv
       INNER JOIN
       Classes AS lh
       ON sv.ClassCode = lh.ClassCode;

UPDATE lh
SET    lh.SubjectId = bm.id
FROM   Classes AS lh
       INNER JOIN
       Subject AS bm
       ON lh.maBM = bm.maBM;

-- tao ma sinh vien tu dong dua tren id sinh vien
UPDATE Student
SET    msv = 'MSV' + CASE WHEN Id < 1000 THEN RIGHT('000' + CAST (id AS VARCHAR (10)), 3) ELSE CAST (id AS VARCHAR (10)) END;

--tao ma lop tu dong du trne id cua ma lop
UPDATE Classes
SET    ClassCode = 'L' + CASE WHEN id < 1000 THEN RIGHT('000' + CAST (id AS VARCHAR (10)), 3) ELSE CAST (id AS VARCHAR (10)) END;

--tao ma lop tu dong du trne id cua ma lop
UPDATE Subject
SET    maBM = 'BM' + CASE WHEN id < 1000 THEN RIGHT('000' + CAST (id AS VARCHAR (10)), 3) ELSE CAST (id AS VARCHAR (10)) END;

ALTER TABLE Classes DROP UQ__Classes__261ECAE2D78C5969;

EXECUTE sp_helpconstraint 'Classes';

ALTER TABLE Classes DROP COLUMN ClassCode;

ALTER TABLE Classes
    ADD ClassCode AS ('L' + CASE WHEN Id < 1000 THEN RIGHT('000' + CAST (Id AS VARCHAR (10)), 3) ELSE CAST (Id AS VARCHAR (10)) END);

ALTER TABLE Student DROP UQ__Student__DF50EFBBC8EC12FE;


GO
ALTER TABLE Student DROP COLUMN msv;


GO
ALTER TABLE Student
    ADD msv AS ('MSV' + CASE WHEN Id < 1000 THEN RIGHT('000' + CAST (id AS VARCHAR (10)), 3) ELSE CAST (id AS VARCHAR (10)) END);


GO
ALTER TABLE Subject DROP UQ_Subject_maBM;

-- go
-- alter table Subject
-- DROP INDEX IX_Subject_MaBM ON Subject;
ALTER TABLE Subject DROP COLUMN maBM;


GO
ALTER TABLE Subject
    ADD maBM AS ('BM' + CASE WHEN id < 1000 THEN RIGHT('000' + CAST (id AS VARCHAR (10)), 3) ELSE CAST (id AS VARCHAR (10)) END);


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
-- Index trên Khóa Ngoại (Tối ưu JOIN giữa các bảng)
CREATE NONCLUSTERED INDEX IX_Classes_SubjectId
    ON dbo.Classes(SubjectId);


GO
CREATE NONCLUSTERED INDEX IX_Student_ClassesId
    ON dbo.Student(ClassesId);

DECLARE @Total AS INT;

EXECUTE sp_Student_GetPagedAdvanced @PageIndex = 1, @PageSize = 10, @Keyword = NULL, @ClassesId = NULL, @SubjectId = NULL, @MinDiem = NULL, @MaxDiem = NULL, @TotalRecords = @Total OUTPUT;

SELECT @Total AS TotalRecords;


-- Thog ke lop hoc voi lenh sql tuong ung
-- SELECT lh.Id, lh.ClassName,
--        COUNT(*) AS SoLuongStudent,
--        AVG(sv.DiemTb) AS DiemTrungBinh,
--        MAX(sv.DiemTb) AS DiemCaoNhat,
--        MIN(sv.DiemTb) AS DiemThapNhat
-- FROM Student sv
-- JOIN Classes lh ON sv.ClassesId = lh.Id
-- GROUP BY lh.Id, lh.ClassName