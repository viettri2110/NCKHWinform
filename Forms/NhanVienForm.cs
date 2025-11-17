using Microsoft.Data.SqlClient;
using NhomNghienCuuManager.Models;
using System.Data;

namespace NhomNghienCuuManager.Forms
{
    public partial class NhanVienForm : Form
    {
        private DataGridView dgvNhanVien;
        private TextBox txtMaNV, txtHoTen, txtMaNhom;
        private Button btnThem, btnSua, btnXoa, btnLamMoi;
        private Label lblMaNV, lblHoTen, lblMaNhom;

        public NhanVienForm()
        {
            InitializeComponent();
            LoadData();
        }

        private void InitializeComponent()
        {
            this.Text = "Quản Lý Nhân Viên";
            this.Size = new Size(900, 600);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Labels
            lblMaNV = new Label { Text = "Mã NV:", Location = new Point(20, 20), Width = 100 };
            lblHoTen = new Label { Text = "Họ Tên:", Location = new Point(20, 60), Width = 100 };
            lblMaNhom = new Label { Text = "Mã Nhóm:", Location = new Point(20, 100), Width = 100 };

            // TextBoxes
            txtMaNV = new TextBox { Location = new Point(130, 20), Width = 200, MaxLength = 5 };
            txtHoTen = new TextBox { Location = new Point(130, 60), Width = 200, MaxLength = 100 };
            txtMaNhom = new TextBox { Location = new Point(130, 100), Width = 200, MaxLength = 5 };

            // Buttons
            btnThem = new Button { Text = "Thêm", Location = new Point(20, 150), Width = 80 };
            btnSua = new Button { Text = "Sửa", Location = new Point(110, 150), Width = 80 };
            btnXoa = new Button { Text = "Xóa", Location = new Point(200, 150), Width = 80 };
            btnLamMoi = new Button { Text = "Làm Mới", Location = new Point(290, 150), Width = 80 };

            btnThem.Click += btnThem_Click;
            btnSua.Click += btnSua_Click;
            btnXoa.Click += btnXoa_Click;
            btnLamMoi.Click += btnLamMoi_Click;

            // DataGridView
            dgvNhanVien = new DataGridView
            {
                Location = new Point(20, 200),
                Size = new Size(840, 340),
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            dgvNhanVien.SelectionChanged += dgvNhanVien_SelectionChanged;

            // Add controls
            this.Controls.AddRange(new Control[] {
                lblMaNV, lblHoTen, lblMaNhom,
                txtMaNV, txtHoTen, txtMaNhom,
                btnThem, btnSua, btnXoa, btnLamMoi,
                dgvNhanVien
            });
        }

        private void LoadData()
        {
            try
            {
                string query = "SELECT manv AS [Mã NV], hoten AS [Họ Tên], manhom AS [Mã Nhóm] FROM dbo.nhanvien";
                dgvNhanVien.DataSource = DatabaseHelper.ExecuteQuery(query);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải dữ liệu: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvNhanVien_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvNhanVien.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dgvNhanVien.SelectedRows[0];
                txtMaNV.Text = row.Cells["Mã NV"].Value?.ToString() ?? "";
                txtHoTen.Text = row.Cells["Họ Tên"].Value?.ToString() ?? "";
                txtMaNhom.Text = row.Cells["Mã Nhóm"].Value?.ToString() ?? "";
            }
        }

        private void btnThem_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaNV.Text) || string.IsNullOrWhiteSpace(txtHoTen.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Mã NV và Họ Tên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string query = "INSERT INTO dbo.nhanvien (manv, hoten, manhom) VALUES (@manv, @hoten, @manhom)";
                SqlParameter[] parameters = {
                    new SqlParameter("@manv", txtMaNV.Text.Trim()),
                    new SqlParameter("@hoten", txtHoTen.Text.Trim()),
                    new SqlParameter("@manhom", string.IsNullOrWhiteSpace(txtMaNhom.Text) ? DBNull.Value : txtMaNhom.Text.Trim())
                };

                DatabaseHelper.ExecuteNonQuery(query, parameters);
                MessageBox.Show("Thêm nhân viên thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadData();
                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi thêm nhân viên: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSua_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaNV.Text))
            {
                MessageBox.Show("Vui lòng chọn nhân viên cần sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string query = "UPDATE dbo.nhanvien SET hoten = @hoten, manhom = @manhom WHERE manv = @manv";
                SqlParameter[] parameters = {
                    new SqlParameter("@manv", txtMaNV.Text.Trim()),
                    new SqlParameter("@hoten", txtHoTen.Text.Trim()),
                    new SqlParameter("@manhom", string.IsNullOrWhiteSpace(txtMaNhom.Text) ? DBNull.Value : txtMaNhom.Text.Trim())
                };

                DatabaseHelper.ExecuteNonQuery(query, parameters);
                MessageBox.Show("Cập nhật nhân viên thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi cập nhật nhân viên: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoa_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaNV.Text))
            {
                MessageBox.Show("Vui lòng chọn nhân viên cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show(
                $"Bạn có chắc muốn xóa nhân viên {txtMaNV.Text}?\n\n" +
                "Lưu ý: Tất cả thông tin tham gia đề án của nhân viên này cũng sẽ bị xóa!",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);
                
            if (result == DialogResult.Yes)
            {
                try
                {
                    // Bước 1: Xóa các bản ghi trong bảng thamgia (bảng con) trước
                    string deleteThamGiaQuery = "DELETE FROM dbo.thamgia WHERE manv = @manv";
                    SqlParameter[] thamgiaParams = { new SqlParameter("@manv", txtMaNV.Text.Trim()) };
                    DatabaseHelper.ExecuteNonQuery(deleteThamGiaQuery, thamgiaParams);
                    
                    // Bước 2: Xóa nhân viên (bảng cha)
                    string deleteNhanVienQuery = "DELETE FROM dbo.nhanvien WHERE manv = @manv";
                    SqlParameter[] nhanvienParams = { new SqlParameter("@manv", txtMaNV.Text.Trim()) };
                    DatabaseHelper.ExecuteNonQuery(deleteNhanVienQuery, nhanvienParams);
                    
                    MessageBox.Show("Xóa nhân viên thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadData();
                    ClearInputs();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi xóa nhân viên: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnLamMoi_Click(object? sender, EventArgs e)
        {
            ClearInputs();
            LoadData();
        }

        private void ClearInputs()
        {
            txtMaNV.Clear();
            txtHoTen.Clear();
            txtMaNhom.Clear();
            txtMaNV.Focus();
        }
    }
}
