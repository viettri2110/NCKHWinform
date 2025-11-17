-- =============================================
-- ENABLE LẠI REPLICATION TRIGGERS
-- =============================================
-- Chạy script này sau khi đã hoàn tất INSERT/UPDATE/DELETE
-- để enable lại các merge triggers
-- =============================================

USE NCKH_P2; -- Hoặc NCKH_P1 tùy vào database của bạn
GO

-- Bước 1: Enable tất cả merge triggers
DECLARE @sql NVARCHAR(MAX) = '';

SELECT @sql = @sql + 
    'ENABLE TRIGGER [' + t.name + '] ON [dbo].[' + OBJECT_NAME(t.parent_id) + '];' + CHAR(13)
FROM sys.triggers t
WHERE t.name LIKE 'MSmerge%'
    AND t.is_disabled = 1;

PRINT @sql;
EXEC sp_executesql @sql;
GO

-- Bước 2: Kiểm tra lại
SELECT 
    t.name AS TriggerName,
    OBJECT_NAME(t.parent_id) AS TableName,
    t.is_disabled AS IsDisabled,
    CASE 
        WHEN t.is_disabled = 0 THEN 'OK - Đã enable'
        ELSE 'VẪN DISABLE'
    END AS Status
FROM sys.triggers t
WHERE t.name LIKE 'MSmerge%'
ORDER BY OBJECT_NAME(t.parent_id);
GO

PRINT '==============================================';
PRINT 'HOÀN TẤT! Replication triggers đã được enable';
PRINT 'Dữ liệu sẽ tự động sync về Publisher';
PRINT '==============================================';
GO
