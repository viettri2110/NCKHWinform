-- ============================================================
-- CẬP NHẬT LINKED SERVER CHO ĐỊA CHỈ MỚI: 172.20.10.3
-- ============================================================
-- Chạy script này trên LOCAL SERVER (máy của bạn)
-- ============================================================

USE master;
GO

PRINT '============================================================';
PRINT 'Cập nhật Linked Server WINDOWS_PUB';
PRINT 'Server mới: 172.20.10.3';
PRINT '============================================================';

-- Bước 1: Xóa Linked Server cũ (nếu có)
IF EXISTS (SELECT * FROM sys.servers WHERE name = 'WINDOWS_PUB')
BEGIN
    PRINT 'Đang xóa Linked Server cũ...';
    EXEC sp_dropserver 'WINDOWS_PUB', 'droplogins';
    PRINT '✓ Đã xóa Linked Server cũ.';
END
GO

-- Bước 2: Tạo Linked Server mới với địa chỉ 172.20.10.3
PRINT 'Đang tạo Linked Server mới...';
EXEC sp_addlinkedserver 
    @server = N'WINDOWS_PUB',
    @srvproduct = N'',
    @provider = N'SQLNCLI',
    @datasrc = N'172.20.10.3';
GO

-- Bước 3: Cấu hình Security/Login Mapping với SQL Authentication
PRINT 'Đang cấu hình Security với SQL Authentication...';
EXEC sp_addlinkedsrvlogin 
    @rmtsrvname = N'WINDOWS_PUB',
    @useself = N'False',
    @locallogin = NULL,
    @rmtuser = N'sa',
    @rmtpassword = N'Tri21102005@';
GO

-- Bước 4: Cấu hình Server Options
PRINT 'Đang cấu hình Server Options...';
EXEC sp_serveroption 'WINDOWS_PUB', 'rpc', 'true';
EXEC sp_serveroption 'WINDOWS_PUB', 'rpc out', 'true';
EXEC sp_serveroption 'WINDOWS_PUB', 'data access', 'true';
EXEC sp_serveroption 'WINDOWS_PUB', 'collation compatible', 'true';
GO

-- Bước 5: Test kết nối
PRINT '';
PRINT '============================================================';
PRINT 'Test kết nối Linked Server...';
PRINT '============================================================';

BEGIN TRY
    -- Test query
    SELECT TOP 1 * FROM [WINDOWS_PUB].[NCKH_P1].dbo.nhanvien;
    
    PRINT '';
    PRINT '✓✓✓ THÀNH CÔNG! Linked Server hoạt động!';
    PRINT 'Server: 172.20.10.3';
    PRINT 'Database: NCKH_P1';
    PRINT '';
    PRINT 'Bây giờ có thể chạy ứng dụng và đăng nhập với server: 172.20.10.3';
END TRY
BEGIN CATCH
    PRINT '';
    PRINT '✗ LỖI: ' + ERROR_MESSAGE();
    PRINT '';
    PRINT 'Kiểm tra:';
    PRINT '1. Server 172.20.10.3 có đang chạy không?';
    PRINT '2. SQL Server cho phép remote connections không?';
    PRINT '3. Firewall có block port 1433 không?';
    PRINT '4. Username/password có đúng không? (sa/Tri21102005@)';
END CATCH
GO

PRINT '';
PRINT '============================================================';
PRINT 'Hoàn tất!';
PRINT '============================================================';
