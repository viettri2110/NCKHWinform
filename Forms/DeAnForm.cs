using Microsoft.Data.SqlClient;
using NhomNghienCuuManager.Models;
using System.Data;

namespace NhomNghienCuuManager.Forms
{
    public partial class DeAnForm : Form
    {
        private DataGridView dgvDeAn;
        private TextBox txtMaDA, txtTenDA, txtMaNhom;
        private Button btnThem, btnSua, btnXoa, btnLamMoi;
        private Label lblMaDA, lblTenDA, lblMaNhom;

        public DeAnForm()
        {
            InitializeComponent();
            LoadData();
        }

        private void InitializeComponent()
        {
            this.Text = "Quản Lý Đề Án";
            this.Size = new Size(900, 600);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Labels
            lblMaDA = new Label { Text = "Mã Đề Án:", Location = new Point(20, 20), Width = 100 };
            lblTenDA = new Label { Text = "Tên Đề Án:", Location = new Point(20, 60), Width = 100 };
            lblMaNhom = new Label { Text = "Mã Nhóm:", Location = new Point(20, 100), Width = 100 };

            // TextBoxes
            txtMaDA = new TextBox { Location = new Point(130, 20), Width = 200, MaxLength = 5 };
            txtTenDA = new TextBox { Location = new Point(130, 60), Width = 200, MaxLength = 100 };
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
            dgvDeAn = new DataGridView
            {
                Location = new Point(20, 200),
                Size = new Size(840, 340),
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            dgvDeAn.SelectionChanged += dgvDeAn_SelectionChanged;

            // Add controls
            this.Controls.AddRange(new Control[] {
                lblMaDA, lblTenDA, lblMaNhom,
                txtMaDA, txtTenDA, txtMaNhom,
                btnThem, btnSua, btnXoa, btnLamMoi,
                dgvDeAn
            });
        }

        private void LoadData()
        {
            try
            {
                string query = "SELECT mada AS [Mã Đề Án], tenda AS [Tên Đề Án], manhom AS [Mã Nhóm] FROM dbo.dean";
                dgvDeAn.DataSource = DatabaseHelper.ExecuteQuery(query);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải dữ liệu: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvDeAn_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvDeAn.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dgvDeAn.SelectedRows[0];
                txtMaDA.Text = row.Cells["Mã Đề Án"].Value?.ToString() ?? "";
                txtTenDA.Text = row.Cells["Tên Đề Án"].Value?.ToString() ?? "";
                txtMaNhom.Text = row.Cells["Mã Nhóm"].Value?.ToString() ?? "";
            }
        }

        private void btnThem_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaDA.Text) || string.IsNullOrWhiteSpace(txtTenDA.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Mã Đề Án và Tên Đề Án!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string query = "INSERT INTO dbo.dean (mada, tenda, manhom) VALUES (@mada, @tenda, @manhom)";
                SqlParameter[] parameters = {
                    new SqlParameter("@mada", txtMaDA.Text.Trim()),
                    new SqlParameter("@tenda", txtTenDA.Text.Trim()),
                    new SqlParameter("@manhom", string.IsNullOrWhiteSpace(txtMaNhom.Text) ? DBNull.Value : txtMaNhom.Text.Trim())
                };

                DatabaseHelper.ExecuteNonQuery(query, parameters);
                MessageBox.Show("Thêm đề án thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadData();
                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi thêm đề án: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSua_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaDA.Text))
            {
                MessageBox.Show("Vui lòng chọn đề án cần sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string query = "UPDATE dbo.dean SET tenda = @tenda, manhom = @manhom WHERE mada = @mada";
                SqlParameter[] parameters = {
                    new SqlParameter("@mada", txtMaDA.Text.Trim()),
                    new SqlParameter("@tenda", txtTenDA.Text.Trim()),
                    new SqlParameter("@manhom", string.IsNullOrWhiteSpace(txtMaNhom.Text) ? DBNull.Value : txtMaNhom.Text.Trim())
                };

                DatabaseHelper.ExecuteNonQuery(query, parameters);
                MessageBox.Show("Cập nhật đề án thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi cập nhật đề án: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoa_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaDA.Text))
            {
                MessageBox.Show("Vui lòng chọn đề án cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show(
                $"Bạn có chắc muốn xóa đề án {txtMaDA.Text}?\n\n" +
                "Lưu ý: Tất cả thông tin tham gia của đề án này cũng sẽ bị xóa!",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);
                
            if (result == DialogResult.Yes)
            {
                try
                {
                    // Bước 1: Xóa các bản ghi trong bảng thamgia (bảng con) trước
                    string deleteThamGiaQuery = "DELETE FROM dbo.thamgia WHERE mada = @mada";
                    SqlParameter[] thamgiaParams = { new SqlParameter("@mada", txtMaDA.Text.Trim()) };
                    DatabaseHelper.ExecuteNonQuery(deleteThamGiaQuery, thamgiaParams);
                    
                    // Bước 2: Xóa đề án (bảng cha)
                    string deleteDeAnQuery = "DELETE FROM dbo.dean WHERE mada = @mada";
                    SqlParameter[] deanParams = { new SqlParameter("@mada", txtMaDA.Text.Trim()) };
                    DatabaseHelper.ExecuteNonQuery(deleteDeAnQuery, deanParams);
                    
                    MessageBox.Show("Xóa đề án thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadData();
                    ClearInputs();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi xóa đề án: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
            txtMaDA.Clear();
            txtTenDA.Clear();
            txtMaNhom.Clear();
            txtMaDA.Focus();
        }
    }
}
