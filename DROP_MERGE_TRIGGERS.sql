-- ============================================================
-- XÓA TRIGGER MERGE REPLICATION
-- ============================================================
-- Chạy trên SERVER 192.168.1.151
-- ============================================================

USE NCKH_P1;
GO

-- Xem tất cả triggers của merge replication
SELECT 
    OBJECT_NAME(parent_id) AS [Table],
    name AS [Trigger Name],
    is_disabled AS [Is Disabled]
FROM sys.triggers
WHERE name LIKE 'MSmerge%'
ORDER BY OBJECT_NAME(parent_id), name;
GO

-- DROP các triggers merge replication
DECLARE @sql NVARCHAR(MAX) = '';

SELECT @sql = @sql + 
    'DROP TRIGGER [' + OBJECT_SCHEMA_NAME(parent_id) + '].[' + name + ']; ' + CHAR(13)
FROM sys.triggers
WHERE name LIKE 'MSmerge%';

PRINT 'Đang xóa triggers:';
PRINT @sql;

EXEC sp_executesql @sql;

PRINT '';
PRINT '✓ Đã xóa tất cả triggers merge replication!';
PRINT '';
PRINT '⚠ LƯU Ý: Replication sẽ KHÔNG hoạt động nữa!';
PRINT 'Chỉ dùng cho mục đích DEMO phân mảnh.';
GO
