# 🔧 HƯỚNG DẪN KHẮC PHỤC LỖI LINKED SERVER

## ❌ Lỗi Hiện Tại
```
Không thể tạo Linked Server: Cannot open database 'NCKH_PJ' requested by the login. The login failed.
Login failed for user 'sa'.
```

## 🔍 Nguyên Nhân
Linked Server `WINDOWS_PUB` đã tồn tại nhưng:
1. **Cấu hình login/authentication sai**
2. **Database name không đúng** (đang tìm 'NCKH_PJ' thay vì 'NhomNghienCuuDB')
3. **Quyền truy cập không đủ**

## ✅ GIẢI PHÁP - Chạy Script Tạo Lại Linked Server

### Bước 1: Mở SQL Server Management Studio (SSMS)
1. Mở SSMS
2. Kết nối đến **LOCAL SERVER** (máy của bạn, không phải 192.168.1.151)
3. Đăng nhập với tài khoản có quyền sysadmin

### Bước 2: Chạy Script
1. Mở file `CREATE_LINKED_SERVER.sql` trong SSMS
2. Nhấn **F5** hoặc **Execute** để chạy script
3. Xem kết quả trong Messages

### Bước 3: Kiểm Tra Kết Quả

#### ✓ Nếu Thành Công
Bạn sẽ thấy:
```
✓✓✓ THÀNH CÔNG! Linked Server đã sẵn sàng! ✓✓✓
Bây giờ bạn có thể chạy ứng dụng và đăng nhập với server: 192.168.1.151
```

#### ✗ Nếu Vẫn Lỗi
Xem phần **Khắc Phục Chi Tiết** bên dưới

---

## 🛠️ KHẮC PHỤC CHI TIẾT

### A. Nếu Lỗi về Authentication

#### Vấn đề: Windows Authentication không hoạt động
**Giải pháp**: Sử dụng SQL Server Authentication

1. Mở file `CREATE_LINKED_SERVER.sql`
2. **Comment** phần Option 1:
```sql
-- Option 1: Sử dụng Windows Authentication (Recommended)
/*
PRINT 'Đang cấu hình Security với Windows Authentication...';
EXEC sp_addlinkedsrvlogin 
    @rmtsrvname = N'WINDOWS_PUB',
    @useself = N'True',
    @locallogin = NULL,
    @rmtuser = NULL,
    @rmtpassword = NULL;
GO
*/
```

3. **Uncomment và sửa** phần Option 2:
```sql
-- Option 2: Sử dụng SQL Server Authentication
EXEC sp_addlinkedsrvlogin 
    @rmtsrvname = N'WINDOWS_PUB',
    @useself = N'False',
    @locallogin = NULL,
    @rmtuser = N'sa',                      -- Username của server 192.168.1.151
    @rmtpassword = N'your_actual_password'; -- Password thật của sa
GO
```

4. Chạy lại script

### B. Nếu Lỗi về Database Name

#### Kiểm tra database name trên remote server
Chạy query này trên server **192.168.1.151**:
```sql
SELECT name FROM sys.databases;
```

Nếu database không phải là `NhomNghienCuuDB`, hãy sửa lại:

1. **Cách 1**: Đổi tên database trên remote server
```sql
-- Chạy trên 192.168.1.151
ALTER DATABASE NCKH_PJ MODIFY NAME = NhomNghienCuuDB;
```

2. **Cách 2**: Sửa code trong ứng dụng
- Mở file `DatabaseHelper.cs`
- Tìm dòng:
```csharp
public static string DatabaseName { get; private set; } = "NhomNghienCuuDB";
```
- Đổi thành tên database thật của bạn:
```csharp
public static string DatabaseName { get; private set; } = "NCKH_PJ";
```

### C. Nếu Không Kết Nối Được Đến Remote Server

#### Test 1: Ping Server
Mở Command Prompt và chạy:
```cmd
ping 192.168.1.151
```

- ✓ **Reply from 192.168.1.151**: Server có thể truy cập
- ✗ **Request timed out**: Kiểm tra network/firewall

#### Test 2: Test SQL Server Port
```cmd
telnet 192.168.1.151 1433
```

- ✓ **Màn hình đen**: Port mở, SQL Server listening
- ✗ **Could not open connection**: SQL Server không cho phép remote connections

#### Test 3: Kết Nối Trực Tiếp Bằng SSMS
1. Mở SSMS
2. Kết nối đến: `192.168.1.151`
3. Nhập username/password

- ✓ **Kết nối thành công**: Authentication works
- ✗ **Không kết nối được**: Xem phần D

### D. Cấu Hình SQL Server cho Remote Connections

Nếu không kết nối được đến 192.168.1.151, làm theo:

#### 1. Enable TCP/IP trên Remote Server (192.168.1.151)
1. Mở **SQL Server Configuration Manager** trên máy 192.168.1.151
2. Vào **SQL Server Network Configuration** > **Protocols for MSSQLSERVER**
3. Enable **TCP/IP**
4. Restart SQL Server service

#### 2. Cấu Hình Windows Firewall
Trên máy 192.168.1.151:
1. Mở **Windows Firewall**
2. **Inbound Rules** > **New Rule**
3. **Port** > **TCP** > Port **1433**
4. **Allow the connection**
5. Apply rule

#### 3. Enable SQL Server Authentication (nếu dùng SQL Auth)
1. Trong SSMS, right-click server > **Properties**
2. **Security** > **SQL Server and Windows Authentication mode**
3. Restart SQL Server

---

## 📝 SCRIPT KHÁC - TEST THỦ CÔNG

### Test Query sau khi tạo Linked Server
```sql
-- Test 1: Liệt kê databases trên remote server
SELECT * FROM [WINDOWS_PUB].master.sys.databases;

-- Test 2: Liệt kê tables trong database
SELECT * FROM [WINDOWS_PUB].[NhomNghienCuuDB].sys.tables;

-- Test 3: Query dữ liệu
SELECT * FROM [WINDOWS_PUB].[NhomNghienCuuDB].dbo.nhanvien;
```

### Xóa Linked Server (nếu cần làm lại)
```sql
EXEC sp_dropserver 'WINDOWS_PUB', 'droplogins';
```

---

## 🎯 CHECKLIST KHẮC PHỤC

- [ ] Chạy script `CREATE_LINKED_SERVER.sql` trên local server
- [ ] Kiểm tra Linked Server tồn tại: `SELECT * FROM sys.servers WHERE name = 'WINDOWS_PUB'`
- [ ] Test connection: `EXEC sp_testlinkedserver 'WINDOWS_PUB'`
- [ ] Ping được 192.168.1.151
- [ ] Kết nối trực tiếp được đến 192.168.1.151 bằng SSMS
- [ ] Database name đúng (NhomNghienCuuDB hoặc NCKH_PJ)
- [ ] Authentication đúng (Windows Auth hoặc SQL Auth)
- [ ] Test query: `SELECT * FROM [WINDOWS_PUB].[NhomNghienCuuDB].dbo.nhanvien`

---

## 💡 GỢI Ý NHANH

### Giải pháp nhanh nhất
1. Mở SSMS, kết nối local server
2. Chạy file `CREATE_LINKED_SERVER.sql`
3. Nếu lỗi authentication, sửa sang SQL Auth trong script
4. Chạy lại ứng dụng

### Nếu vẫn không được
1. Xóa Linked Server cũ hoàn toàn
2. Kiểm tra kết nối trực tiếp đến 192.168.1.151
3. Xác nhận database name
4. Tạo lại Linked Server theo hướng dẫn

---

## 📞 DEBUG INFORMATION

Khi báo lỗi, hãy cung cấp:
1. Kết quả của: `SELECT * FROM sys.servers WHERE name = 'WINDOWS_PUB'`
2. Kết quả của: `EXEC sp_testlinkedserver 'WINDOWS_PUB'`
3. Có kết nối trực tiếp được đến 192.168.1.151 không?
4. Database name thật là gì? (chạy `SELECT name FROM sys.databases` trên 192.168.1.151)
5. Error message đầy đủ
