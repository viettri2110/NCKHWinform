-- ============================================================
-- SCRIPT TẮT MERGE REPLICATION CHO DATABASE NCKH_P1
-- ============================================================
-- Chạy script này trên SERVER 192.168.1.151
-- Để có thể thao tác qua Linked Server
-- ============================================================

USE NCKH_P1;
GO

-- Kiểm tra xem database có đang là publisher không
SELECT 
    name AS [Database Name],
    is_published AS [Is Published],
    is_merge_published AS [Is Merge Published],
    is_subscribed AS [Is Subscribed]
FROM sys.databases
WHERE name = 'NCKH_P1';
GO

-- Nếu có merge replication, hiển thị thông tin
SELECT 
    p.name AS [Publication Name],
    p.description,
    a.name AS [Article Name]
FROM dbo.sysmergepublications p
LEFT JOIN dbo.sysmergesubsetfilters s ON p.pubid = s.pubid
LEFT JOIN dbo.sysmergearticles a ON p.pubid = a.pubid
ORDER BY p.name, a.name;
GO

-- ============================================================
-- CÁCH 1: XÓA SUBSCRIPTION (nếu là subscriber)
-- ============================================================
/*
-- Xem các subscription hiện tại
SELECT * FROM dbo.sysmergesubscriptions;

-- Xóa subscription
EXEC sp_dropmergesubscription 
    @publication = N'TÊN_PUBLICATION',  -- Thay bằng tên thật
    @publisher = N'TÊN_PUBLISHER_SERVER',
    @publisher_db = N'TÊN_DATABASE_NGUỒN',
    @subscriber = N'ALL',
    @subscriber_db = N'ALL';
GO
*/

-- ============================================================
-- CÁCH 2: XÓA PUBLICATION (nếu là publisher)
-- ============================================================
/*
-- Lấy tên publication
DECLARE @publication NVARCHAR(255);
SELECT TOP 1 @publication = name FROM dbo.sysmergepublications;

IF @publication IS NOT NULL
BEGIN
    PRINT 'Đang xóa publication: ' + @publication;
    
    -- Xóa publication
    EXEC sp_dropmergepublication @publication = @publication;
    
    PRINT 'Đã xóa publication thành công!';
END
ELSE
BEGIN
    PRINT 'Không tìm thấy publication nào.';
END
GO
*/

-- ============================================================
-- CÁCH 3: DISABLE MERGE REPLICATION (tạm thời)
-- ============================================================
-- Tắt triggers của replication trên các bảng
ALTER TABLE dbo.nhanvien DISABLE TRIGGER ALL;
ALTER TABLE dbo.dean DISABLE TRIGGER ALL;
ALTER TABLE dbo.nhomnc DISABLE TRIGGER ALL;
ALTER TABLE dbo.thamgia DISABLE TRIGGER ALL;
GO

PRINT '============================================================';
PRINT 'Đã DISABLE tất cả triggers trên các bảng';
PRINT 'Bây giờ bạn có thể thao tác qua Linked Server';
PRINT '============================================================';
PRINT '';
PRINT 'Lưu ý: Để BẬT LẠI triggers sau khi test, chạy:';
PRINT 'ALTER TABLE dbo.nhanvien ENABLE TRIGGER ALL;';
PRINT 'ALTER TABLE dbo.dean ENABLE TRIGGER ALL;';
PRINT 'ALTER TABLE dbo.nhomnc ENABLE TRIGGER ALL;';
PRINT 'ALTER TABLE dbo.thamgia ENABLE TRIGGER ALL;';
GO

-- ============================================================
-- TEST: Thử xóa một record để kiểm tra
-- ============================================================
/*
BEGIN TRANSACTION;

DELETE FROM dbo.nhanvien WHERE manv = 'TEST001';

ROLLBACK; -- Rollback để không thật sự xóa
PRINT 'Test xóa thành công! (đã rollback)';
GO
*/
