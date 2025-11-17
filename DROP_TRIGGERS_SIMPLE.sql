-- ============================================================
-- XÓA TỪNG TRIGGER MERGE REPLICATION CỤ THỂ
-- ============================================================
-- Chạy trên SERVER 192.168.1.151
-- ============================================================

USE NCKH_P1;
GO

PRINT 'Đang xóa triggers merge replication...';
GO

-- Xóa triggers cho bảng dean
DROP TRIGGER IF EXISTS [dbo].[MSmerge_disabledml_B2242696EC2042B343A075F12FFC78A5];
GO

-- Xóa triggers cho bảng nhanvien  
DROP TRIGGER IF EXISTS [dbo].[MSmerge_disabledml_55C63FCE9C444134B47363B2E78289C5];
GO

-- Xóa triggers cho bảng nhomnc
DROP TRIGGER IF EXISTS [dbo].[MSmerge_disabledml_DB9A52C4F099403D906223C6251B1C];
GO

-- Xóa triggers cho bảng thamgia
DROP TRIGGER IF EXISTS [dbo].[MSmerge_disabledml_FC7860F68CCE4944A5C6BA5EF3EAA];
GO

-- Xóa các triggers khác
DROP TRIGGER IF EXISTS [dbo].[MSmerge_tr_alterschemaarticle];
DROP TRIGGER IF EXISTS [dbo].[MSmerge_tr_altertable];
DROP TRIGGER IF EXISTS [dbo].[MSmerge_tr_altertrigger];
DROP TRIGGER IF EXISTS [dbo].[MSmerge_tr_alterview];
GO

PRINT '';
PRINT '============================================================';
PRINT '✓✓✓ HOÀN TẤT! Đã xóa tất cả triggers merge replication!';
PRINT '============================================================';
PRINT '';
PRINT '⚠ LƯU Ý:';
PRINT '- Replication sẽ KHÔNG hoạt động nữa';
PRINT '- Database chỉ dùng để DEMO phân mảnh qua Linked Server';
PRINT '- Bây giờ có thể INSERT/UPDATE/DELETE qua Linked Server';
GO

PRINT '';
PRINT 'TEST ngay:';
PRINT 'Chạy trên máy LOCAL:';
PRINT 'sqlcmd -S "." -E -Q "INSERT INTO [WINDOWS_PUB].[NCKH_P1].dbo.nhanvien (manv, hoten, manhom, rowguid) VALUES (''LS01'', ''Test'', ''NC01'', NEWID())"';
GO
