using Microsoft.Data.SqlClient;
using System.Data;

namespace NhomNghienCuuManager.Forms
{
    public partial class LoginForm : Form
    {
        private TextBox txtServer = null!;
        private TextBox txtUsername = null!;
        private TextBox txtPassword = null!;
        private CheckBox chkWindowsAuth = null!;
        private Button btnLogin = null!;
        private Button btnCancel = null!;
        private Label lblServer = null!;
        private Label lblDatabase = null!;
        private Label lblUsername = null!;
        private Label lblPassword = null!;
        private ComboBox cmbDatabase = null!;
        private Button btnLoadDatabases = null!;

        private string _connectionString = "";
        private bool _loginSuccessful = false;

        public string ConnectionString => _connectionString;
        public bool LoginSuccessful => _loginSuccessful;

        public LoginForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Đăng Nhập Hệ Thống";
            this.Size = new Size(450, 400);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            // Title
            Label lblTitle = new Label
            {
                Text = "QUẢN LÝ NHÓM NGHIÊN CỨU",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Location = new Point(80, 20),
                Size = new Size(300, 30),
                TextAlign = ContentAlignment.MiddleCenter
            };

            // Server
            lblServer = new Label { Text = "Server:", Location = new Point(30, 70), Size = new Size(100, 25) };
            txtServer = new TextBox { Location = new Point(140, 70), Size = new Size(250, 25), Text = "CHENSOCIU" };

            // Windows Authentication
            chkWindowsAuth = new CheckBox
            {
                Text = "Windows Authentication",
                Location = new Point(140, 105),
                Size = new Size(200, 25),
                Checked = true
            };
            chkWindowsAuth.CheckedChanged += chkWindowsAuth_CheckedChanged;

            // Username
            lblUsername = new Label { Text = "Username:", Location = new Point(30, 140), Size = new Size(100, 25), Enabled = false };
            txtUsername = new TextBox { Location = new Point(140, 140), Size = new Size(250, 25), Enabled = false };

            // Password
            lblPassword = new Label { Text = "Password:", Location = new Point(30, 175), Size = new Size(100, 25), Enabled = false };
            txtPassword = new TextBox { Location = new Point(140, 175), Size = new Size(250, 25), UseSystemPasswordChar = true, Enabled = false };

            // Database
            lblDatabase = new Label { Text = "Database:", Location = new Point(30, 210), Size = new Size(100, 25) };
            cmbDatabase = new ComboBox
            {
                Location = new Point(140, 210),
                Size = new Size(190, 25),
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            btnLoadDatabases = new Button
            {
                Text = "↻",
                Location = new Point(335, 210),
                Size = new Size(55, 25),
                Font = new Font("Segoe UI", 12, FontStyle.Bold)
            };
            btnLoadDatabases.Click += btnLoadDatabases_Click;

            // Buttons
            btnLogin = new Button
            {
                Text = "Đăng Nhập",
                Location = new Point(140, 280),
                Size = new Size(120, 35),
                BackColor = Color.FromArgb(0, 120, 215),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnLogin.Click += btnLogin_Click;

            btnCancel = new Button
            {
                Text = "Thoát",
                Location = new Point(270, 280),
                Size = new Size(120, 35)
            };
            btnCancel.Click += (s, e) => { this.DialogResult = DialogResult.Cancel; this.Close(); };

            // Add controls
            this.Controls.AddRange(new Control[] {
                lblTitle,
                lblServer, txtServer,
                chkWindowsAuth,
                lblUsername, txtUsername,
                lblPassword, txtPassword,
                lblDatabase, cmbDatabase, btnLoadDatabases,
                btnLogin, btnCancel
            });

            // Load databases on form load
            this.Load += (s, e) => LoadDatabases();
        }

        private void chkWindowsAuth_CheckedChanged(object? sender, EventArgs e)
        {
            bool useWindowsAuth = chkWindowsAuth.Checked;
            lblUsername.Enabled = !useWindowsAuth;
            txtUsername.Enabled = !useWindowsAuth;
            lblPassword.Enabled = !useWindowsAuth;
            txtPassword.Enabled = !useWindowsAuth;
        }

        private void btnLoadDatabases_Click(object? sender, EventArgs e)
        {
            LoadDatabases();
        }

        private void LoadDatabases()
        {
            try
            {
                string tempConnString = BuildConnectionString("master");
                cmbDatabase.Items.Clear();

                using (SqlConnection conn = new SqlConnection(tempConnString))
                {
                    conn.Open();
                    string query = "SELECT name FROM sys.databases WHERE name NOT IN ('master', 'tempdb', 'model', 'msdb') ORDER BY name";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                var dbName = reader["name"].ToString();
                                if (!string.IsNullOrEmpty(dbName))
                                {
                                    cmbDatabase.Items.Add(dbName);
                                }
                            }
                        }
                    }
                }

                if (cmbDatabase.Items.Count > 0)
                {
                    // Tìm và chọn NhomNghienCuuDB nếu có
                    int index = cmbDatabase.FindStringExact("NhomNghienCuuDB");
                    cmbDatabase.SelectedIndex = index >= 0 ? index : 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Không thể kết nối server: {ex.Message}\n\nVui lòng kiểm tra thông tin server và quyền truy cập.",
                    "Lỗi kết nối", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string BuildConnectionString(string database)
        {
            string server = txtServer.Text.Trim();
            if (string.IsNullOrWhiteSpace(server))
                server = ".";

            if (chkWindowsAuth.Checked)
            {
                return $"Server={server};Database={database};Integrated Security=true;TrustServerCertificate=True;Connection Timeout=5";
            }
            else
            {
                string username = txtUsername.Text.Trim();
                string password = txtPassword.Text;
                return $"Server={server};Database={database};User Id={username};Password={password};TrustServerCertificate=True;Connection Timeout=5";
            }
        }

        private void btnLogin_Click(object? sender, EventArgs e)
        {
            if (cmbDatabase.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn database!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string selectedDb = cmbDatabase.SelectedItem.ToString()!;
            string connString = BuildConnectionString(selectedDb);

            // Kiểm tra kết nối
            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    conn.Open();

                    // Kiểm tra cấu trúc database
                    if (!ValidateDatabaseStructure(conn))
                    {
                        MessageBox.Show(
                            "Database không đúng cấu trúc!\n\n" +
                            "Database phải có các bảng:\n" +
                            "- dbo.nhanvien (manv, hoten, manhom, rowguid)\n" +
                            "- dbo.dean (mada, tenda, manhom, rowguid)\n" +
                            "- dbo.nhomnc (manhom, tennhom, tenphong, rowguid)\n" +
                            "- dbo.thamgia (manv, mada, rowguid)",
                            "Sai cấu trúc Database",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                        return;
                    }
                }

                // Kết nối thành công và cấu trúc đúng
                _connectionString = connString;
                _loginSuccessful = true;
                MessageBox.Show($"Đăng nhập thành công!\nDatabase: {selectedDb}", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi kết nối: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidateDatabaseStructure(SqlConnection conn)
        {
            try
            {
                // Danh sách bảng bắt buộc
                string[] requiredTables = { "nhanvien", "dean", "nhomnc", "thamgia" };

                foreach (string tableName in requiredTables)
                {
                    string query = @"
                        SELECT COUNT(*) 
                        FROM INFORMATION_SCHEMA.TABLES 
                        WHERE TABLE_SCHEMA = 'dbo' 
                        AND TABLE_NAME = @tableName";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@tableName", tableName);
                        int count = Convert.ToInt32(cmd.ExecuteScalar());
                        if (count == 0)
                        {
                            return false;
                        }
                    }
                }

                // Kiểm tra các cột trong từng bảng
                if (!ValidateTableColumns(conn, "nhanvien", new[] { "manv", "hoten", "manhom", "rowguid" }))
                    return false;

                if (!ValidateTableColumns(conn, "dean", new[] { "mada", "tenda", "manhom", "rowguid" }))
                    return false;

                if (!ValidateTableColumns(conn, "nhomnc", new[] { "manhom", "tennhom", "tenphong", "rowguid" }))
                    return false;

                if (!ValidateTableColumns(conn, "thamgia", new[] { "manv", "mada", "rowguid" }))
                    return false;

                return true;
            }
            catch
            {
                return false;
            }
        }

        private bool ValidateTableColumns(SqlConnection conn, string tableName, string[] requiredColumns)
        {
            try
            {
                string query = @"
                    SELECT COLUMN_NAME 
                    FROM INFORMATION_SCHEMA.COLUMNS 
                    WHERE TABLE_SCHEMA = 'dbo' 
                    AND TABLE_NAME = @tableName";

                List<string> existingColumns = new List<string>();
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@tableName", tableName);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            existingColumns.Add(reader["COLUMN_NAME"].ToString()!.ToLower());
                        }
                    }
                }

                // Kiểm tra tất cả các cột bắt buộc có tồn tại không
                foreach (string col in requiredColumns)
                {
                    if (!existingColumns.Contains(col.ToLower()))
                    {
                        return false;
                    }
                }

                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
