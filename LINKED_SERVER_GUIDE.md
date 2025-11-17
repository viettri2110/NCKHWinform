# Hướng Dẫn Sử Dụng Linked Server

## Tổng Quan
Ứng dụng đã được cập nhật để tự động sử dụng **Linked Server** khi kết nối đến server `192.168.1.151`.

## Cách Hoạt Động

### 1. Phát Hiện Tự Động
- Khi bạn nhập server `192.168.1.151` trong form đăng nhập, hệ thống sẽ tự động:
  - Kết nối đến **local server** (máy của bạn)
  - Sử dụng **Linked Server** có tên `WINDOWS_PUB` để truy cập dữ liệu từ server `192.168.1.151`

### 2. Cấu Hình Linked Server

#### Tên Linked Server
- **Tên**: `WINDOWS_PUB`
- **Server đích**: `192.168.1.151`

#### Tạo Linked Server Tự Động
Ứng dụng sẽ tự động tạo Linked Server nếu chưa có với cấu hình sau:
```sql
EXEC sp_addlinkedserver 
    @server = N'WINDOWS_PUB',
    @srvproduct = N'',
    @provider = N'SQLNCLI',
    @datasrc = N'192.168.1.151';

EXEC sp_addlinkedsrvlogin 
    @rmtsrvname = N'WINDOWS_PUB',
    @useself = N'True',
    @locallogin = NULL,
    @rmtuser = NULL,
    @rmtpassword = NULL;
```

#### Tạo Linked Server Thủ Công (nếu cần)
Nếu ứng dụng không thể tự động tạo, bạn có thể tạo thủ công bằng cách:

1. Mở **SQL Server Management Studio** (SSMS)
2. Kết nối đến **local server** của bạn
3. Chạy script trên
4. Hoặc tạo qua GUI:
   - Expand **Server Objects** > **Linked Servers**
   - Right-click > **New Linked Server...**
   - Nhập:
     - **Linked server**: `WINDOWS_PUB`
     - **Server type**: SQL Server
     - **Data source**: `192.168.1.151`
   - Trong tab **Security**, chọn **"Be made using the login's current security context"**

### 3. Chuyển Đổi Query Tự Động

Ứng dụng sẽ tự động chuyển đổi các câu query từ:
```sql
SELECT * FROM dbo.nhanvien
```

Thành:
```sql
SELECT * FROM [WINDOWS_PUB].[NhomNghienCuuDB].dbo.[nhanvien]
```

### 4. Các Bảng Được Hỗ Trợ

Linked Server hoạt động với tất cả các bảng trong hệ thống:
- `nhanvien`
- `dean`
- `nhomnc`
- `thamgia`

### 5. Hiển Thị Thông Tin

Khi sử dụng Linked Server, thanh trạng thái sẽ hiển thị:
```
🖥️ Server: 192.168.1.151 | 💾 Database: NhomNghienCuuDB | 👤 User: ... | 🔗 Linked Server: WINDOWS_PUB -> 192.168.1.151
```

## Các Trường Hợp Sử Dụng

### Kết Nối Trực Tiếp (Không dùng Linked Server)
- Nhập server: `CHENSOCIU`, `.`, `localhost`, hoặc bất kỳ server nào **KHÁC** `192.168.1.151`
- Ứng dụng kết nối trực tiếp đến server đó

### Kết Nối Qua Linked Server
- Nhập server: `192.168.1.151`
- Ứng dụng kết nối đến local server và sử dụng Linked Server để truy cập `192.168.1.151`

## Lợi Ích

1. **Bảo mật**: Không cần mở cổng trực tiếp từ client đến server `192.168.1.151`
2. **Tập trung**: Quản lý kết nối tập trung qua local server
3. **Linh hoạt**: Dễ dàng chuyển đổi giữa kết nối trực tiếp và Linked Server
4. **Tự động**: Không cần thay đổi code hoặc cấu hình thủ công

## Xử Lý Lỗi

### Lỗi: "Không thể tạo Linked Server"
**Nguyên nhân**: 
- Không có quyền tạo Linked Server trên local server
- Local server không kết nối được đến `192.168.1.151`

**Giải pháp**:
1. Đăng nhập với tài khoản có quyền sysadmin
2. Tạo Linked Server thủ công (xem hướng dẫn trên)
3. Kiểm tra firewall và network connectivity đến `192.168.1.151`

### Lỗi: "OLE DB provider ... for linked server ... returned message ..."
**Nguyên nhân**: 
- Linked Server không thể kết nối đến server đích
- Vấn đề về authentication

**Giải pháp**:
1. Kiểm tra server `192.168.1.151` có đang chạy không
2. Kiểm tra firewall
3. Kiểm tra cấu hình security của Linked Server trong SSMS

## Cấu Hình Nâng Cao

### Thay Đổi Tên Linked Server
Nếu bạn muốn đổi tên Linked Server, sửa trong file `DatabaseHelper.cs`:
```csharp
private static string linkedServerName = "TEN_MOI_CUA_BAN";
```

### Thay Đổi Server Đích
Nếu địa chỉ IP thay đổi, sửa trong file `DatabaseHelper.cs`:
```csharp
private static string remoteServerAddress = "IP_MOI";
```

## Kiểm Tra Linked Server

Sau khi tạo Linked Server, kiểm tra bằng query sau trong SSMS:
```sql
-- Kiểm tra Linked Server tồn tại
SELECT * FROM sys.servers WHERE name = 'WINDOWS_PUB';

-- Test kết nối
EXEC sp_testlinkedserver 'WINDOWS_PUB';

-- Test query
SELECT * FROM [WINDOWS_PUB].[NhomNghienCuuDB].dbo.nhanvien;
```

## Lưu Ý Quan Trọng

1. **Performance**: Truy vấn qua Linked Server có thể chậm hơn kết nối trực tiếp
2. **Transaction**: Distributed transaction cần cấu hình MSDTC
3. **Security**: Đảm bảo cấu hình authentication đúng
4. **Network**: Cần kết nối ổn định giữa local server và remote server

## Hỗ Trợ

Nếu gặp vấn đề, kiểm tra:
1. SQL Server Error Log
2. Windows Event Viewer
3. Network connectivity: `ping 192.168.1.151`
4. SQL Server service đang chạy trên cả 2 servers
