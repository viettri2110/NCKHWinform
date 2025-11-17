-- ============================================================
-- SCRIPT TẠO LINKED SERVER CHO ỨNG DỤNG QUẢN LÝ NHÓM NGHIÊN CỨU
-- ============================================================
-- Chạy script này trên LOCAL SERVER (máy của bạn)
-- Để kết nối đến REMOTE SERVER: 192.168.1.151
-- ============================================================

USE master;
GO

-- Bước 1: Xóa Linked Server cũ (nếu có lỗi)
IF EXISTS (SELECT * FROM sys.servers WHERE name = 'WINDOWS_PUB')
BEGIN
    PRINT 'Đang xóa Linked Server cũ...';
    EXEC sp_dropserver 'WINDOWS_PUB', 'droplogins';
    PRINT 'Đã xóa Linked Server cũ.';
END
GO

-- Bước 2: Tạo Linked Server mới
PRINT 'Đang tạo Linked Server mới...';
EXEC sp_addlinkedserver 
    @server = N'WINDOWS_PUB',           -- Tên Linked Server
    @srvproduct = N'SQL Server',        -- Product name
    @provider = N'SQLNCLI',             -- Provider (SQL Server Native Client)
    @datasrc = N'192.168.1.151';        -- Địa chỉ Remote Server
GO

-- Bước 3: Cấu hình Security/Login Mapping
-- Option 1: Sử dụng Windows Authentication (Recommended)
PRINT 'Đang cấu hình Security với Windows Authentication...';
EXEC sp_addlinkedsrvlogin 
    @rmtsrvname = N'WINDOWS_PUB',
    @useself = N'True',                 -- Sử dụng credentials hiện tại
    @locallogin = NULL,                 -- Áp dụng cho tất cả local logins
    @rmtuser = NULL,
    @rmtpassword = NULL;
GO

-- Option 2: Sử dụng SQL Server Authentication (nếu cần)
-- Uncomment và sửa username/password nếu cần dùng SQL Auth
/*
EXEC sp_addlinkedsrvlogin 
    @rmtsrvname = N'WINDOWS_PUB',
    @useself = N'False',
    @locallogin = NULL,
    @rmtuser = N'sa',                   -- Thay bằng username của remote server
    @rmtpassword = N'your_password';    -- Thay bằng password
GO
*/

-- Bước 4: Cấu hình Server Options (Optional nhưng recommended)
PRINT 'Đang cấu hình Server Options...';
EXEC sp_serveroption 'WINDOWS_PUB', 'rpc', 'true';
EXEC sp_serveroption 'WINDOWS_PUB', 'rpc out', 'true';
EXEC sp_serveroption 'WINDOWS_PUB', 'data access', 'true';
EXEC sp_serveroption 'WINDOWS_PUB', 'collation compatible', 'true';
GO

-- Bước 5: Test kết nối
PRINT '==================================================';
PRINT 'Đang test kết nối Linked Server...';
PRINT '==================================================';

BEGIN TRY
    -- Test 1: Kiểm tra server có phản hồi không
    EXEC sp_testlinkedserver 'WINDOWS_PUB';
    PRINT '✓ Test 1: Linked Server phản hồi thành công!';
    
    -- Test 2: Kiểm tra có thể query database không
    DECLARE @result INT;
    SELECT @result = COUNT(*) 
    FROM [WINDOWS_PUB].[NhomNghienCuuDB].sys.tables 
    WHERE name IN ('nhanvien', 'dean', 'nhomnc', 'thamgia');
    
    IF @result = 4
    BEGIN
        PRINT '✓ Test 2: Tìm thấy đầy đủ 4 bảng trong database NhomNghienCuuDB!';
        PRINT '';
        PRINT '==================================================';
        PRINT '✓✓✓ THÀNH CÔNG! Linked Server đã sẵn sàng! ✓✓✓';
        PRINT '==================================================';
        PRINT 'Bây giờ bạn có thể chạy ứng dụng và đăng nhập với server: 192.168.1.151';
    END
    ELSE
    BEGIN
        PRINT '⚠ Warning: Không tìm thấy đầy đủ các bảng cần thiết!';
        PRINT 'Tìm thấy ' + CAST(@result AS VARCHAR(10)) + ' bảng, cần 4 bảng.';
    END
END TRY
BEGIN CATCH
    PRINT '';
    PRINT '==================================================';
    PRINT '✗✗✗ LỖI KHI TEST LINKED SERVER! ✗✗✗';
    PRINT '==================================================';
    PRINT 'Error: ' + ERROR_MESSAGE();
    PRINT '';
    PRINT 'Khắc phục:';
    PRINT '1. Kiểm tra server 192.168.1.151 có đang chạy không?';
    PRINT '2. Kiểm tra firewall có block kết nối không?';
    PRINT '3. Kiểm tra SQL Server trên 192.168.1.151 có cho phép remote connections không?';
    PRINT '4. Thử ping: ping 192.168.1.151';
    PRINT '5. Thử kết nối trực tiếp bằng SSMS đến 192.168.1.151';
    PRINT '';
    PRINT 'Nếu cần dùng SQL Authentication, uncomment phần Option 2 ở trên và điền username/password.';
END CATCH
GO

-- Bước 6: Hiển thị thông tin Linked Server
PRINT '';
PRINT '==================================================';
PRINT 'THÔNG TIN LINKED SERVER';
PRINT '==================================================';

SELECT 
    name AS [Linked Server Name],
    product AS [Product],
    provider AS [Provider],
    data_source AS [Data Source],
    is_linked AS [Is Linked],
    is_remote_login_enabled AS [Remote Login Enabled]
FROM sys.servers
WHERE name = 'WINDOWS_PUB';

PRINT '';
PRINT 'Security Settings:';
SELECT 
    srv.name AS [Linked Server],
    login.name AS [Local Login],
    CASE 
        WHEN lsl.uses_self_credential = 1 THEN 'Current User Context'
        WHEN lsl.remote_name IS NOT NULL THEN 'SQL Auth: ' + lsl.remote_name
        ELSE 'Not Mapped'
    END AS [Authentication]
FROM sys.servers srv
LEFT JOIN sys.linked_logins lsl ON srv.server_id = lsl.server_id
LEFT JOIN sys.server_principals login ON lsl.local_principal_id = login.principal_id
WHERE srv.name = 'WINDOWS_PUB';

PRINT '';
PRINT '==================================================';
PRINT 'Script hoàn tất!';
PRINT '==================================================';
GO
