# Ứng Dụng Quản Lý Nhóm Nghiên Cứu

## Mô tả
Ứng dụng Windows Forms để quản lý hệ thống nhóm nghiên cứu với các chức năng CRUD (Thêm, Sửa, Xóa) cho:
- **Nhân Viên** (dbo.nhanvien)
- **Đề Án** (dbo.dean)
- **Nhóm Nghiên Cứu** (dbo.nhomnc)
- **Tham Gia** (dbo.thamgia)

## Cấu trúc Database

### Bảng dbo.nhanvien
- `manv` (PK, varchar(5)) - Mã nhân viên
- `hoten` (nvarchar(100)) - Họ tên
- `manhom` (FK, varchar(5)) - Mã nhóm
- `rowguid` (uniqueidentifier) - ID duy nhất

### Bảng dbo.dean
- `mada` (PK, varchar(5)) - Mã đề án
- `tenda` (nvarchar(100)) - Tên đề án
- `manhom` (FK, varchar(5)) - Mã nhóm
- `rowguid` (uniqueidentifier) - ID duy nhất

### Bảng dbo.nhomnc
- `manhom` (PK, varchar(5)) - Mã nhóm
- `tennhom` (nvarchar(50)) - Tên nhóm
- `tenphong` (varchar(10)) - Tên phòng
- `rowguid` (uniqueidentifier) - ID duy nhất

### Bảng dbo.thamgia
- `manv` (PK, FK, varchar(5)) - Mã nhân viên
- `mada` (PK, FK, varchar(5)) - Mã đề án
- `rowguid` (uniqueidentifier) - ID duy nhất

## Cài đặt

### Yêu cầu
- .NET 9.0 SDK
- SQL Server
- Database: NhomNghienCuuDB

### Cấu hình Connection String
Mở file `DatabaseHelper.cs` và cập nhật connection string:
```csharp
private static string connectionString = "Server=.;Database=NhomNghienCuuDB;Integrated Security=true;TrustServerCertificate=True";
```

**Các tham số cần thay đổi:**
- `Server=.` - Thay bằng tên SQL Server của bạn (. = localhost)
- `Database=NhomNghienCuuDB` - Tên database
- `Integrated Security=true` - Dùng Windows Authentication
- Nếu dùng SQL Authentication, thay bằng: `User Id=sa;Password=yourpassword`

### Chạy ứng dụng
```powershell
cd d:\csdlpt\NCKHproject\NhomNghienCuuManager
dotnet restore
dotnet build
dotnet run
```

Hoặc mở project bằng Visual Studio và nhấn F5.

## Chức năng

### Form Chính
- Giao diện menu chính với 4 nút:
  - Quản Lý Nhân Viên
  - Quản Lý Đề Án
  - Quản Lý Nhóm Nghiên Cứu
  - Quản Lý Tham Gia

### Các Form quản lý
Mỗi form có các chức năng:
- **Thêm**: Thêm bản ghi mới
- **Sửa**: Cập nhật bản ghi đã chọn (không áp dụng cho Tham Gia vì có composite key)
- **Xóa**: Xóa bản ghi đã chọn
- **Làm Mới**: Tải lại dữ liệu và xóa các trường nhập

### Validation
- Kiểm tra trường bắt buộc trước khi thêm/sửa
- Xác nhận trước khi xóa
- Xử lý lỗi và hiển thị thông báo phù hợp

## Cấu trúc Project
```
NhomNghienCuuManager/
├── DatabaseHelper.cs          # Lớp kết nối database
├── Models/                     # Các class model
│   ├── NhanVien.cs
│   ├── DeAn.cs
│   ├── NhomNC.cs
│   └── ThamGia.cs
├── Forms/                      # Các form quản lý
│   ├── NhanVienForm.cs
│   ├── DeAnForm.cs
│   ├── NhomNCForm.cs
│   └── ThamGiaForm.cs
├── Form1.cs                    # MainForm (form chính)
├── Form1.Designer.cs
└── Program.cs                  # Entry point
```

## Lưu ý
1. Đảm bảo SQL Server đang chạy
2. Database NhomNghienCuuDB phải tồn tại với đầy đủ bảng
3. User có quyền truy cập database
4. Khi xóa Nhóm NC hoặc Nhân viên/Đề án, cần xóa các bản ghi liên quan trong bảng Tham Gia trước
