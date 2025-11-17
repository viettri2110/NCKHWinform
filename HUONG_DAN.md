# Hướng Dẫn Cấu Hình và Sử Dụng

## 1. Cấu hình Connection String

Mở file `DatabaseHelper.cs` và cập nhật connection string phù hợp với môi trường của bạn:

```csharp
private static string connectionString = "Server=.;Database=NhomNghienCuuDB;Integrated Security=true;TrustServerCertificate=True";
```

### Các tùy chọn connection string:

**Windows Authentication (khuyến nghị):**
```
Server=.;Database=NhomNghienCuuDB;Integrated Security=true;TrustServerCertificate=True
```

**SQL Server Authentication:**
```
Server=.;Database=NhomNghienCuuDB;User Id=sa;Password=your_password;TrustServerCertificate=True
```

**Kết nối remote server:**
```
Server=192.168.1.100;Database=NhomNghienCuuDB;User Id=sa;Password=your_password;TrustServerCertificate=True
```

## 2. Chạy Ứng Dụng

### Cách 1: Sử dụng Command Line
```powershell
cd d:\csdlpt\NCKHproject\NhomNghienCuuManager
dotnet run
```

### Cách 2: Sử dụng Visual Studio
1. Mở file `NhomNghienCuuManager.sln` (nếu có) hoặc file `.csproj`
2. Nhấn F5 hoặc Click "Start"

## 3. Cấu trúc Database Đã Được Phân Tích

Dựa trên diagram bạn cung cấp:

### dbo.nhanvien (Nhân Viên)
```sql
CREATE TABLE dbo.nhanvien (
    manv VARCHAR(5) PRIMARY KEY,
    hoten NVARCHAR(100) NULL,
    manhom VARCHAR(5) NULL,
    rowguid UNIQUEIDENTIFIER DEFAULT NEWID()
);
```

### dbo.dean (Đề Án)
```sql
CREATE TABLE dbo.dean (
    mada VARCHAR(5) PRIMARY KEY,
    tenda NVARCHAR(100) NULL,
    manhom VARCHAR(5) NULL,
    rowguid UNIQUEIDENTIFIER DEFAULT NEWID()
);
```

### dbo.nhomnc (Nhóm Nghiên Cứu)
```sql
CREATE TABLE dbo.nhomnc (
    manhom VARCHAR(5) PRIMARY KEY,
    tennhom NVARCHAR(50) NULL,
    tenphong VARCHAR(10) NULL,
    rowguid UNIQUEIDENTIFIER DEFAULT NEWID()
);
```

### dbo.thamgia (Tham Gia)
```sql
CREATE TABLE dbo.thamgia (
    manv VARCHAR(5) NOT NULL,
    mada VARCHAR(5) NOT NULL,
    rowguid UNIQUEIDENTIFIER DEFAULT NEWID(),
    PRIMARY KEY (manv, mada),
    FOREIGN KEY (manv) REFERENCES dbo.nhanvien(manv),
    FOREIGN KEY (mada) REFERENCES dbo.dean(mada)
);
```

## 4. Chức Năng Các Form

### Form Nhân Viên
- **Thêm**: Nhập Mã NV, Họ Tên, Mã Nhóm → Click "Thêm"
- **Sửa**: Click vào dòng trong bảng → Sửa thông tin → Click "Sửa"
- **Xóa**: Click vào dòng trong bảng → Click "Xóa" → Xác nhận
- **Làm Mới**: Tải lại dữ liệu và xóa form nhập

### Form Đề Án
- Tương tự Form Nhân Viên với các trường: Mã Đề Án, Tên Đề Án, Mã Nhóm

### Form Nhóm Nghiên Cứu
- Tương tự với các trường: Mã Nhóm, Tên Nhóm, Tên Phòng

### Form Tham Gia
- **Thêm**: Nhập Mã NV và Mã Đề Án → Click "Thêm"
- **Xóa**: Click vào dòng → Click "Xóa" → Xác nhận
- **Không có chức năng Sửa** vì đây là bảng quan hệ nhiều-nhiều với composite key

## 5. Lưu Ý Quan Trọng

### Foreign Key Constraints
- Trước khi thêm Nhân Viên hoặc Đề Án với Mã Nhóm, đảm bảo Nhóm đã tồn tại
- Trước khi thêm Tham Gia, đảm bảo Nhân Viên và Đề Án đã tồn tại
- Khi xóa Nhóm NC, cần xóa các Nhân Viên và Đề Án liên quan trước
- Khi xóa Nhân Viên hoặc Đề Án, cần xóa các bản ghi trong Tham Gia trước

### Giới Hạn Độ Dài
- Mã (manv, mada, manhom): Tối đa 5 ký tự
- Họ Tên, Tên Đề Án: Tối đa 100 ký tự
- Tên Nhóm: Tối đa 50 ký tự
- Tên Phòng: Tối đa 10 ký tự

### Xử Lý Lỗi
Ứng dụng có các thông báo lỗi:
- Lỗi kết nối database
- Lỗi duplicate key
- Lỗi foreign key constraint
- Lỗi validate dữ liệu

## 6. Troubleshooting

### Lỗi kết nối SQL Server
```
Cannot open database "NhomNghienCuuDB"
```
**Giải quyết:** Kiểm tra database đã được tạo và SQL Server đang chạy

### Lỗi Login failed
```
Login failed for user
```
**Giải quyết:** Kiểm tra username/password hoặc dùng Windows Authentication

### Lỗi Foreign Key
```
The INSERT statement conflicted with the FOREIGN KEY constraint
```
**Giải quyết:** Tạo bản ghi cha trước (VD: tạo Nhóm trước khi thêm Nhân Viên)

## 7. Demo Data (Tùy chọn)

Có thể chạy script SQL này để tạo dữ liệu mẫu:

```sql
-- Thêm Nhóm NC
INSERT INTO dbo.nhomnc (manhom, tennhom, tenphong) VALUES
('NC001', N'Nhóm AI', 'P101'),
('NC002', N'Nhóm IoT', 'P102');

-- Thêm Nhân Viên
INSERT INTO dbo.nhanvien (manv, hoten, manhom) VALUES
('NV001', N'Nguyễn Văn A', 'NC001'),
('NV002', N'Trần Thị B', 'NC002');

-- Thêm Đề Án
INSERT INTO dbo.dean (mada, tenda, manhom) VALUES
('DA001', N'Nghiên cứu Machine Learning', 'NC001'),
('DA002', N'Phát triển Smart Home', 'NC002');

-- Thêm Tham Gia
INSERT INTO dbo.thamgia (manv, mada) VALUES
('NV001', 'DA001'),
('NV002', 'DA002');
```
