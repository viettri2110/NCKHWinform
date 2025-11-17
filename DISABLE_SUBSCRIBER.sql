-- ============================================================
-- SCRIPT TẮT MERGE SUBSCRIPTION CHO DATABASE NCKH_P1
-- ============================================================
-- Chạy script này trên SERVER 192.168.1.151 (Subscriber)
-- Database NCKH_P1 đang là SUBSCRIBER
-- ============================================================

USE NCKH_P1;
GO

PRINT '============================================================';
PRINT 'BƯỚC 1: Xem thông tin Subscription hiện tại';
PRINT '============================================================';

-- Xem các subscription
SELECT 
    s.publisher AS [Publisher Server],
    s.publisher_db AS [Publisher Database],
    s.publication AS [Publication Name],
    s.subscriber_db AS [Subscriber Database],
    s.subscription_type AS [Type],
    CASE s.status
        WHEN 0 THEN 'Inactive'
        WHEN 1 THEN 'Subscribed'
        WHEN 2 THEN 'Active'
    END AS [Status]
FROM dbo.sysmergesubscriptions s;
GO

PRINT '';
PRINT '============================================================';
PRINT 'BƯỚC 2: DISABLE Triggers (Cách nhanh nhất)';
PRINT '============================================================';

-- Tắt tất cả triggers của replication
ALTER TABLE dbo.nhanvien DISABLE TRIGGER ALL;
ALTER TABLE dbo.dean DISABLE TRIGGER ALL;
ALTER TABLE dbo.nhomnc DISABLE TRIGGER ALL;
ALTER TABLE dbo.thamgia DISABLE TRIGGER ALL;
GO

PRINT '✓ Đã DISABLE tất cả triggers!';
PRINT '';
PRINT '============================================================';
PRINT 'HOÀN TẤT! Bây giờ có thể thao tác qua Linked Server';
PRINT '============================================================';
PRINT '';
PRINT 'Các thao tác INSERT/UPDATE/DELETE qua Linked Server sẽ hoạt động.';
PRINT '';
PRINT '⚠ LƯU Ý:';
PRINT '- Triggers đã bị tắt, replication sẽ KHÔNG đồng bộ dữ liệu';
PRINT '- Chỉ dùng để TEST/DEMO phân mảnh';
PRINT '- Sau khi demo xong, BẬT LẠI triggers bằng script ENABLE_REPLICATION.sql';
GO

-- ============================================================
-- BƯỚC 3: TEST qua Linked Server
-- ============================================================
PRINT '';
PRINT '============================================================';
PRINT 'TEST: Thử INSERT qua Linked Server từ máy local';
PRINT '============================================================';
PRINT 'Chạy lệnh sau trên LOCAL SERVER (máy của bạn):';
PRINT '';
PRINT 'sqlcmd -S "." -E -Q "INSERT INTO [WINDOWS_PUB].[NCKH_P1].dbo.nhanvien (manv, hoten, manhom, rowguid) VALUES (''TEST999'', ''Test User'', ''NC01'', NEWID())"';
PRINT '';
PRINT 'Nếu không lỗi => THÀNH CÔNG!';
GO
