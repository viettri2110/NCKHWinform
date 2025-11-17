using Microsoft.Data.SqlClient;
using NhomNghienCuuManager.Models;
using System.Data;

namespace NhomNghienCuuManager.Forms
{
    public partial class ThamGiaForm : Form
    {
        private DataGridView dgvThamGia;
        private TextBox txtMaNV, txtMaDA;
        private Button btnThem, btnXoa, btnLamMoi;
        private Label lblMaNV, lblMaDA;

        public ThamGiaForm()
        {
            InitializeComponent();
            LoadData();
        }

        private void InitializeComponent()
        {
            this.Text = "Quản Lý Tham Gia";
            this.Size = new Size(900, 600);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Labels
            lblMaNV = new Label { Text = "Mã NV:", Location = new Point(20, 20), Width = 100 };
            lblMaDA = new Label { Text = "Mã Đề Án:", Location = new Point(20, 60), Width = 100 };

            // TextBoxes
            txtMaNV = new TextBox { Location = new Point(130, 20), Width = 200, MaxLength = 5 };
            txtMaDA = new TextBox { Location = new Point(130, 60), Width = 200, MaxLength = 5 };

            // Buttons (Không có Sửa vì đây là bảng trung gian với composite key)
            btnThem = new Button { Text = "Thêm", Location = new Point(20, 120), Width = 80 };
            btnXoa = new Button { Text = "Xóa", Location = new Point(110, 120), Width = 80 };
            btnLamMoi = new Button { Text = "Làm Mới", Location = new Point(200, 120), Width = 80 };

            btnThem.Click += btnThem_Click;
            btnXoa.Click += btnXoa_Click;
            btnLamMoi.Click += btnLamMoi_Click;

            // DataGridView
            dgvThamGia = new DataGridView
            {
                Location = new Point(20, 170),
                Size = new Size(840, 370),
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            dgvThamGia.SelectionChanged += dgvThamGia_SelectionChanged;

            // Add controls
            this.Controls.AddRange(new Control[] {
                lblMaNV, lblMaDA,
                txtMaNV, txtMaDA,
                btnThem, btnXoa, btnLamMoi,
                dgvThamGia
            });
        }

        private void LoadData()
        {
            try
            {
                string query = @"SELECT 
                                    tg.manv AS [Mã NV], 
                                    nv.hoten AS [Họ Tên],
                                    tg.mada AS [Mã Đề Án], 
                                    da.tenda AS [Tên Đề Án]
                                FROM dbo.thamgia tg
                                LEFT JOIN dbo.nhanvien nv ON tg.manv = nv.manv
                                LEFT JOIN dbo.dean da ON tg.mada = da.mada";
                dgvThamGia.DataSource = DatabaseHelper.ExecuteQuery(query);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải dữ liệu: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvThamGia_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvThamGia.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dgvThamGia.SelectedRows[0];
                txtMaNV.Text = row.Cells["Mã NV"].Value?.ToString() ?? "";
                txtMaDA.Text = row.Cells["Mã Đề Án"].Value?.ToString() ?? "";
            }
        }

        private void btnThem_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaNV.Text) || string.IsNullOrWhiteSpace(txtMaDA.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Mã NV và Mã Đề Án!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string query = "INSERT INTO dbo.thamgia (manv, mada) VALUES (@manv, @mada)";
                SqlParameter[] parameters = {
                    new SqlParameter("@manv", txtMaNV.Text.Trim()),
                    new SqlParameter("@mada", txtMaDA.Text.Trim())
                };

                DatabaseHelper.ExecuteNonQuery(query, parameters);
                MessageBox.Show("Thêm tham gia thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadData();
                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi thêm tham gia: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoa_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaNV.Text) || string.IsNullOrWhiteSpace(txtMaDA.Text))
            {
                MessageBox.Show("Vui lòng chọn bản ghi cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show($"Bạn có chắc muốn xóa bản ghi tham gia?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                try
                {
                    string query = "DELETE FROM dbo.thamgia WHERE manv = @manv AND mada = @mada";
                    SqlParameter[] parameters = { 
                        new SqlParameter("@manv", txtMaNV.Text.Trim()),
                        new SqlParameter("@mada", txtMaDA.Text.Trim())
                    };

                    DatabaseHelper.ExecuteNonQuery(query, parameters);
                    MessageBox.Show("Xóa tham gia thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadData();
                    ClearInputs();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi xóa tham gia: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
            txtMaDA.Clear();
            txtMaNV.Focus();
        }
    }
}
