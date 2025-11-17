namespace NhomNghienCuuManager;

static class Program
{
    /// <summary>
    ///  The main entry point for the application.
    /// </summary>
    [STAThread]
    static void Main()
    {
        // To customize application configuration such as set high DPI settings or default font,
        // see https://aka.ms/applicationconfiguration.
        ApplicationConfiguration.Initialize();

        // Hiển thị form đăng nhập trước
        using (var loginForm = new Forms.LoginForm())
        {
            if (loginForm.ShowDialog() == DialogResult.OK && loginForm.LoginSuccessful)
            {
                // Set connection string cho DatabaseHelper
                DatabaseHelper.SetConnectionString(loginForm.ConnectionString);

                // Nếu dùng Linked Server, kiểm tra nhưng không bắt buộc
                // Linked Server CHỈ dùng cho INSERT/UPDATE/DELETE, SELECT vẫn dùng kết nối trực tiếp
                if (DatabaseHelper.IsUsingLinkedServer)
                {
                    // Kiểm tra trong background, không block UI
                    Task.Run(() => DatabaseHelper.EnsureLinkedServerExists());
                }

                // Chạy form chính
                Application.Run(new MainForm());
            }
        }
    }    
}