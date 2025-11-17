-- =============================================
-- FIX LỖI: Subscriber data modifications are disallowed
-- =============================================
-- Script này disable tạm thời các merge triggers để có thể INSERT/UPDATE/DELETE
-- Chạy script này trên SUBSCRIBER (172.20.10.4, 172.20.10.7, v.v.)
-- =============================================

USE NCKH_P2; -- Hoặc NCKH_P1 tùy vào database của bạn
GO

-- Bước 1: Kiểm tra các merge triggers hiện có
SELECT 
    t.name AS TriggerName,
    OBJECT_NAME(t.parent_id) AS TableName,
    t.is_disabled AS IsDisabled
FROM sys.triggers t
WHERE t.name LIKE 'MSmerge%'
ORDER BY OBJECT_NAME(t.parent_id);
GO

-- Bước 2: Disable tất cả merge triggers
DECLARE @sql NVARCHAR(MAX) = '';

SELECT @sql = @sql + 
    'DISABLE TRIGGER [' + t.name + '] ON [dbo].[' + OBJECT_NAME(t.parent_id) + '];' + CHAR(13)
FROM sys.triggers t
WHERE t.name LIKE 'MSmerge%'
    AND t.is_disabled = 0;

PRINT @sql;
EXEC sp_executesql @sql;
GO

-- Bước 3: Kiểm tra lại (tất cả triggers phải IsDisabled = 1)
SELECT 
    t.name AS TriggerName,
    OBJECT_NAME(t.parent_id) AS TableName,
    t.is_disabled AS IsDisabled,
    CASE 
        WHEN t.is_disabled = 1 THEN 'OK - Đã disable'
        ELSE 'CHƯA DISABLE'
    END AS Status
FROM sys.triggers t
WHERE t.name LIKE 'MSmerge%'
ORDER BY OBJECT_NAME(t.parent_id);
GO

PRINT '==============================================';
PRINT 'HOÀN TẤT! Bây giờ có thể INSERT/UPDATE/DELETE';
PRINT '==============================================';
PRINT 'LƯU Ý: Sau khi xong, cần ENABLE lại triggers';
PRINT 'Chạy script: ENABLE_REPLICATION.sql';
GO
