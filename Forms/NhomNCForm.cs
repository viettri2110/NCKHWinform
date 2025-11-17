using Microsoft.Data.SqlClient;
using NhomNghienCuuManager.Models;
using System.Data;

namespace NhomNghienCuuManager.Forms
{
    public partial class NhomNCForm : Form
    {
        private DataGridView dgvNhomNC;
        private TextBox txtMaNhom, txtTenNhom, txtTenPhong;
        private Button btnThem, btnSua, btnXoa, btnLamMoi;
        private Label lblMaNhom, lblTenNhom, lblTenPhong;

        public NhomNCForm()
        {
            InitializeComponent();
            LoadData();
        }

        private void InitializeComponent()
        {
            this.Text = "Quản Lý Nhóm Nghiên Cứu";
            this.Size = new Size(900, 600);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Labels
            lblMaNhom = new Label { Text = "Mã Nhóm:", Location = new Point(20, 20), Width = 100 };
            lblTenNhom = new Label { Text = "Tên Nhóm:", Location = new Point(20, 60), Width = 100 };
            lblTenPhong = new Label { Text = "Tên Phòng:", Location = new Point(20, 100), Width = 100 };

            // TextBoxes
            txtMaNhom = new TextBox { Location = new Point(130, 20), Width = 200, MaxLength = 5 };
            txtTenNhom = new TextBox { Location = new Point(130, 60), Width = 200, MaxLength = 50 };
            txtTenPhong = new TextBox { Location = new Point(130, 100), Width = 200, MaxLength = 10 };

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
            dgvNhomNC = new DataGridView
            {
                Location = new Point(20, 200),
                Size = new Size(840, 340),
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            dgvNhomNC.SelectionChanged += dgvNhomNC_SelectionChanged;

            // Add controls
            this.Controls.AddRange(new Control[] {
                lblMaNhom, lblTenNhom, lblTenPhong,
                txtMaNhom, txtTenNhom, txtTenPhong,
                btnThem, btnSua, btnXoa, btnLamMoi,
                dgvNhomNC
            });
        }

        private void LoadData()
        {
            try
            {
                string query = "SELECT manhom AS [Mã Nhóm], tennhom AS [Tên Nhóm], tenphong AS [Tên Phòng] FROM dbo.nhomnc";
                dgvNhomNC.DataSource = DatabaseHelper.ExecuteQuery(query);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải dữ liệu: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvNhomNC_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvNhomNC.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dgvNhomNC.SelectedRows[0];
                txtMaNhom.Text = row.Cells["Mã Nhóm"].Value?.ToString() ?? "";
                txtTenNhom.Text = row.Cells["Tên Nhóm"].Value?.ToString() ?? "";
                txtTenPhong.Text = row.Cells["Tên Phòng"].Value?.ToString() ?? "";
            }
        }

        private void btnThem_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaNhom.Text) || string.IsNullOrWhiteSpace(txtTenNhom.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Mã Nhóm và Tên Nhóm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string query = "INSERT INTO dbo.nhomnc (manhom, tennhom, tenphong) VALUES (@manhom, @tennhom, @tenphong)";
                SqlParameter[] parameters = {
                    new SqlParameter("@manhom", txtMaNhom.Text.Trim()),
                    new SqlParameter("@tennhom", txtTenNhom.Text.Trim()),
                    new SqlParameter("@tenphong", string.IsNullOrWhiteSpace(txtTenPhong.Text) ? DBNull.Value : txtTenPhong.Text.Trim())
                };

                DatabaseHelper.ExecuteNonQuery(query, parameters);
                MessageBox.Show("Thêm nhóm nghiên cứu thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadData();
                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi thêm nhóm nghiên cứu: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSua_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaNhom.Text))
            {
                MessageBox.Show("Vui lòng chọn nhóm nghiên cứu cần sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string query = "UPDATE dbo.nhomnc SET tennhom = @tennhom, tenphong = @tenphong WHERE manhom = @manhom";
                SqlParameter[] parameters = {
                    new SqlParameter("@manhom", txtMaNhom.Text.Trim()),
                    new SqlParameter("@tennhom", txtTenNhom.Text.Trim()),
                    new SqlParameter("@tenphong", string.IsNullOrWhiteSpace(txtTenPhong.Text) ? DBNull.Value : txtTenPhong.Text.Trim())
                };

                DatabaseHelper.ExecuteNonQuery(query, parameters);
                MessageBox.Show("Cập nhật nhóm nghiên cứu thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi cập nhật nhóm nghiên cứu: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoa_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaNhom.Text))
            {
                MessageBox.Show("Vui lòng chọn nhóm nghiên cứu cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show(
                $"Bạn có chắc muốn xóa nhóm {txtMaNhom.Text}?\n\n" +
                "Lưu ý: Tất cả nhân viên, đề án và thông tin tham gia của nhóm này cũng sẽ bị xóa!",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);
                
            if (result == DialogResult.Yes)
            {
                try
                {
                    // Bước 1: Xóa các bản ghi trong bảng thamgia trước
                    string deleteThamGiaQuery = @"
                        DELETE FROM dbo.thamgia 
                        WHERE manv IN (SELECT manv FROM dbo.nhanvien WHERE manhom = @manhom)
                           OR mada IN (SELECT mada FROM dbo.dean WHERE manhom = @manhom)";
                    SqlParameter[] thamgiaParams = { new SqlParameter("@manhom", txtMaNhom.Text.Trim()) };
                    DatabaseHelper.ExecuteNonQuery(deleteThamGiaQuery, thamgiaParams);
                    
                    // Bước 2: Xóa nhân viên thuộc nhóm
                    string deleteNhanVienQuery = "DELETE FROM dbo.nhanvien WHERE manhom = @manhom";
                    SqlParameter[] nhanvienParams = { new SqlParameter("@manhom", txtMaNhom.Text.Trim()) };
                    DatabaseHelper.ExecuteNonQuery(deleteNhanVienQuery, nhanvienParams);
                    
                    // Bước 3: Xóa đề án thuộc nhóm
                    string deleteDeAnQuery = "DELETE FROM dbo.dean WHERE manhom = @manhom";
                    SqlParameter[] deanParams = { new SqlParameter("@manhom", txtMaNhom.Text.Trim()) };
                    DatabaseHelper.ExecuteNonQuery(deleteDeAnQuery, deanParams);
                    
                    // Bước 4: Xóa nhóm
                    string deleteNhomQuery = "DELETE FROM dbo.nhomnc WHERE manhom = @manhom";
                    SqlParameter[] nhomParams = { new SqlParameter("@manhom", txtMaNhom.Text.Trim()) };
                    DatabaseHelper.ExecuteNonQuery(deleteNhomQuery, nhomParams);
                    
                    MessageBox.Show("Xóa nhóm nghiên cứu thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadData();
                    ClearInputs();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi xóa nhóm nghiên cứu: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
            txtMaNhom.Clear();
            txtTenNhom.Clear();
            txtTenPhong.Clear();
            txtMaNhom.Focus();
        }
    }
}
