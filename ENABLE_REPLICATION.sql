-- ============================================================
-- SCRIPT BẬT LẠI TRIGGERS SAU KHI DEMO
-- ============================================================
-- Chạy script này trên SERVER 192.168.1.151
-- Sau khi demo xong để replication hoạt động lại
-- ============================================================

USE NCKH_P1;
GO

PRINT '============================================================';
PRINT 'Đang BẬT LẠI triggers cho replication...';
PRINT '============================================================';

-- Bật lại tất cả triggers
ALTER TABLE dbo.nhanvien ENABLE TRIGGER ALL;
ALTER TABLE dbo.dean ENABLE TRIGGER ALL;
ALTER TABLE dbo.nhomnc ENABLE TRIGGER ALL;
ALTER TABLE dbo.thamgia ENABLE TRIGGER ALL;
GO

PRINT '✓ Đã BẬT LẠI tất cả triggers!';
PRINT '';
PRINT '============================================================';
PRINT 'Replication đã hoạt động trở lại';
PRINT '============================================================';
PRINT 'Dữ liệu sẽ được đồng bộ từ Publisher.';
GO
