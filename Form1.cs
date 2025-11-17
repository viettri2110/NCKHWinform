namespace NhomNghienCuuManager;

public partial class MainForm : Form
{
    private Form? currentChildForm;

    public MainForm()
    {
        InitializeComponent();
        this.Text = "Quản Lý Nhóm Nghiên Cứu";
        this.Size = new Size(1200, 700);
        this.StartPosition = FormStartPosition.CenterScreen;
        
        // Hiển thị thông tin server
        UpdateServerInfo();
    }

    private void UpdateServerInfo()
    {
        string linkedServerInfo = DatabaseHelper.IsUsingLinkedServer 
            ? $" | 🔗 {DatabaseHelper.LinkedServerInfo}" 
            : "";
        lblServerInfo.Text = $"🖥️ Server: {DatabaseHelper.ServerName} | 💾 Database: {DatabaseHelper.DatabaseName} | 👤 User: {DatabaseHelper.UserName}{linkedServerInfo}";
    }

    private void OpenChildForm(Form childForm)
    {
        if (currentChildForm != null)
        {
            currentChildForm.Close();
            currentChildForm.Dispose();
        }

        currentChildForm = childForm;
        childForm.TopLevel = false;
        childForm.FormBorderStyle = FormBorderStyle.None;
        childForm.Dock = DockStyle.Fill;
        panelContent.Controls.Add(childForm);
        panelContent.Tag = childForm;
        childForm.BringToFront();
        childForm.Show();
    }

    private void btnNhanVien_Click(object sender, EventArgs e)
    {
        OpenChildForm(new Forms.NhanVienForm());
        lblCurrentPage.Text = "Quản Lý Nhân Viên";
    }

    private void btnDeAn_Click(object sender, EventArgs e)
    {
        OpenChildForm(new Forms.DeAnForm());
        lblCurrentPage.Text = "Quản Lý Đề Án";
    }

    private void btnNhomNC_Click(object sender, EventArgs e)
    {
        OpenChildForm(new Forms.NhomNCForm());
        lblCurrentPage.Text = "Quản Lý Nhóm Nghiên Cứu";
    }

    private void btnThamGia_Click(object sender, EventArgs e)
    {
        OpenChildForm(new Forms.ThamGiaForm());
        lblCurrentPage.Text = "Quản Lý Tham Gia";
    }

    private void btnDangXuat_Click(object sender, EventArgs e)
    {
        DialogResult result = MessageBox.Show("Bạn có chắc muốn đăng xuất?\nỨng dụng sẽ build lại và khởi động lại để cập nhật dữ liệu.", "Xác nhận", 
            MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        
        if (result == DialogResult.Yes)
        {
            try
            {
                // Tạo script để build và restart
                string scriptPath = Path.Combine(Path.GetTempPath(), "restart_build.bat");
                string exePath = Application.ExecutablePath;
                string? projectDir = Path.GetDirectoryName(exePath);
                
                // Tìm thư mục project root (chứa .csproj)
                while (projectDir != null && !Directory.GetFiles(projectDir, "*.csproj").Any())
                {
                    projectDir = Directory.GetParent(projectDir)?.FullName;
                }

                if (projectDir != null)
                {
                    string scriptContent = $@"@echo off
echo Building project...
cd /d ""{projectDir}""
dotnet build --configuration Release
timeout /t 2 /nobreak >nul
start """" ""{exePath}""
del ""%~f0""
";
                    File.WriteAllText(scriptPath, scriptContent);
                    
                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                    {
                        FileName = scriptPath,
                        CreateNoWindow = true,
                        UseShellExecute = false
                    });
                    
                    Application.Exit();
                }
                else
                {
                    MessageBox.Show("Không tìm thấy thư mục project!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi build lại: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
