using Microsoft.Data.SqlClient;
using System.Data;

namespace NhomNghienCuuManager
{
    public class DatabaseHelper
    {
        // Connection string sẽ được set từ LoginForm
        private static string connectionString = "Server=.;Database=NhomNghienCuuDB;Integrated Security=true;TrustServerCertificate=True";
        
        // Thông tin server và database
        public static string ServerName { get; private set; } = "CHENSOCIU";
        public static string DatabaseName { get; private set; } = "NhomNghienCuuDB";
        public static string UserName { get; private set; } = "Windows Authentication";
        
        // Linked Server configuration
        private static bool useLinkedServer = false;
        private static string linkedServerName = "WINDOWS_PUB";
        private static string remoteServerAddress = "172.20.10.7";
        private static string remoteDatabase = "NCKH_P1"; // Database name trên remote server
        private static string originalConnectionString = ""; // Lưu connection string gốc

        public static void SetConnectionString(string connString)
        {
            originalConnectionString = connString;
            connectionString = connString;
            
            // Parse connection string để lấy thông tin
            var builder = new SqlConnectionStringBuilder(connString);
            ServerName = builder.DataSource;
            DatabaseName = builder.InitialCatalog;
            UserName = string.IsNullOrEmpty(builder.UserID) ? "Windows Authentication" : builder.UserID;
            
            // CHỈ server 172.20.10.7 sử dụng Linked Server cho INSERT/UPDATE/DELETE
            // Các server khác (subscribers) vẫn dùng kết nối trực tiếp bình thường
            useLinkedServer = (ServerName == "172.20.10.7" || ServerName == remoteServerAddress);
        }

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }
        
        // Lấy connection đến local server để dùng Linked Server
        private static SqlConnection GetLocalConnection()
        {
            var builder = new SqlConnectionStringBuilder(originalConnectionString);
            builder.DataSource = "."; // Kết nối local server
            builder.InitialCatalog = "master"; // Database master
            return new SqlConnection(builder.ConnectionString);
        }

        // Phương thức chuyển đổi query để sử dụng Linked Server
        // CHỈ áp dụng cho INSERT, UPDATE, DELETE
        // SELECT vẫn dùng kết nối trực tiếp
        private static string ConvertQueryForLinkedServer(string query)
        {
            if (!useLinkedServer)
                return query;

            // Kiểm tra loại query - chỉ convert nếu là INSERT, UPDATE, DELETE
            string queryUpper = query.TrimStart().ToUpper();
            bool isModifyQuery = queryUpper.StartsWith("INSERT") || 
                                queryUpper.StartsWith("UPDATE") || 
                                queryUpper.StartsWith("DELETE");
            
            if (!isModifyQuery)
            {
                // Nếu là SELECT hoặc query khác, không convert
                return query;
            }

            // Thay thế tên bảng với linked server prefix cho INSERT/UPDATE/DELETE
            // Format: [LinkedServerName].[DatabaseName].[Schema].[TableName]
            string prefix = $"[{linkedServerName}].[{remoteDatabase}].dbo.";
            
            // Danh sách các bảng cần thay thế
            string[] tables = { "nhanvien", "dean", "nhomnc", "thamgia" };
            
            string modifiedQuery = query;
            foreach (string table in tables)
            {
                // Thay thế các pattern: dbo.table, [dbo].[table], table
                modifiedQuery = System.Text.RegularExpressions.Regex.Replace(
                    modifiedQuery,
                    @"\b(?:dbo\.|\[dbo\]\.\[|\[dbo\]\.)?(" + table + @")(?:\]|\b)",
                    prefix + "[$1]",
                    System.Text.RegularExpressions.RegexOptions.IgnoreCase
                );
            }
            
            return modifiedQuery;
        }

        public static DataTable ExecuteQuery(string query, SqlParameter[]? parameters = null)
        {
            // Chuyển đổi query nếu cần dùng Linked Server
            string finalQuery = ConvertQueryForLinkedServer(query);
            
            DataTable dataTable = new DataTable();
            using (SqlConnection connection = GetConnection())
            {
                using (SqlCommand command = new SqlCommand(finalQuery, connection))
                {
                    if (parameters != null)
                    {
                        command.Parameters.AddRange(parameters);
                    }
                    connection.Open();
                    SqlDataAdapter adapter = new SqlDataAdapter(command);
                    adapter.Fill(dataTable);
                }
            }
            return dataTable;
        }

        public static int ExecuteNonQuery(string query, SqlParameter[]? parameters = null)
        {
            // Chuyển đổi query nếu cần dùng Linked Server
            string finalQuery = ConvertQueryForLinkedServer(query);
            
            // Kiểm tra nếu query đã được convert sang Linked Server format
            bool isUsingLinkedServerQuery = useLinkedServer && finalQuery.Contains(linkedServerName);
            
            // Nếu dùng Linked Server, kết nối đến local server
            using (SqlConnection connection = isUsingLinkedServerQuery ? GetLocalConnection() : GetConnection())
            {
                connection.Open();
                
                // Tự động disable merge triggers trước khi thực hiện INSERT/UPDATE/DELETE
                bool triggersDisabled = false;
                try
                {
                    triggersDisabled = DisableMergeTriggers(connection);
                }
                catch
                {
                    // Nếu không disable được triggers, vẫn tiếp tục (có thể không có replication)
                }
                
                try
                {
                    using (SqlCommand command = new SqlCommand(finalQuery, connection))
                    {
                        if (parameters != null)
                        {
                            command.Parameters.AddRange(parameters);
                        }
                        command.CommandTimeout = 30;
                        
                        int result = command.ExecuteNonQuery();
                        
                        // Enable lại triggers sau khi thành công
                        if (triggersDisabled)
                        {
                            try
                            {
                                EnableMergeTriggers(connection);
                            }
                            catch
                            {
                                // Log nhưng không throw - dữ liệu đã insert thành công
                            }
                        }
                        
                        return result;
                    }
                }
                catch (SqlException ex)
                {
                    // Enable lại triggers nếu có lỗi
                    if (triggersDisabled)
                    {
                        try
                        {
                            EnableMergeTriggers(connection);
                        }
                        catch { }
                    }
                    
                    // Nếu gặp lỗi replication (backup handler)
                    if (ex.Message.Contains("merge replication") || ex.Message.Contains("subscriber data modifications"))
                    {
                        System.Windows.Forms.MessageBox.Show(
                            "Không thể thực hiện thao tác do cấu hình replication.\n" +
                            "Vui lòng liên hệ quản trị viên để kiểm tra.",
                            "Lỗi Replication",
                            System.Windows.Forms.MessageBoxButtons.OK,
                            System.Windows.Forms.MessageBoxIcon.Error
                        );
                    }
                    
                    throw; // Throw lại lỗi
                }
            }
        }
        
        // Disable tất cả merge triggers trong database
        private static bool DisableMergeTriggers(SqlConnection connection)
        {
            try
            {
                string disableSql = @"
                    DECLARE @sql NVARCHAR(MAX) = '';
                    SELECT @sql = @sql + 
                        'DISABLE TRIGGER [' + t.name + '] ON [' + SCHEMA_NAME(o.schema_id) + '].[' + o.name + '];'
                    FROM sys.triggers t
                    INNER JOIN sys.objects o ON t.parent_id = o.object_id
                    WHERE t.name LIKE 'MSmerge%'
                        AND t.is_disabled = 0;
                    EXEC sp_executesql @sql;";
                
                using (SqlCommand cmd = new SqlCommand(disableSql, connection))
                {
                    cmd.CommandTimeout = 10;
                    cmd.ExecuteNonQuery();
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }
        
        // Enable lại tất cả merge triggers
        private static void EnableMergeTriggers(SqlConnection connection)
        {
            try
            {
                string enableSql = @"
                    DECLARE @sql NVARCHAR(MAX) = '';
                    SELECT @sql = @sql + 
                        'ENABLE TRIGGER [' + t.name + '] ON [' + SCHEMA_NAME(o.schema_id) + '].[' + o.name + '];'
                    FROM sys.triggers t
                    INNER JOIN sys.objects o ON t.parent_id = o.object_id
                    WHERE t.name LIKE 'MSmerge%'
                        AND t.is_disabled = 1;
                    EXEC sp_executesql @sql;";
                
                using (SqlCommand cmd = new SqlCommand(enableSql, connection))
                {
                    cmd.CommandTimeout = 10;
                    cmd.ExecuteNonQuery();
                }
            }
            catch
            {
                // Bỏ qua lỗi khi enable
            }
        }

        public static object? ExecuteScalar(string query, SqlParameter[]? parameters = null)
        {
            // Chuyển đổi query nếu cần dùng Linked Server
            string finalQuery = ConvertQueryForLinkedServer(query);
            
            using (SqlConnection connection = GetConnection())
            {
                using (SqlCommand command = new SqlCommand(finalQuery, connection))
                {
                    if (parameters != null)
                    {
                        command.Parameters.AddRange(parameters);
                    }
                    connection.Open();
                    return command.ExecuteScalar();
                }
            }
        }
        
        // Phương thức để kiểm tra Linked Server (chạy background, không bắt buộc)
        public static bool EnsureLinkedServerExists()
        {
            if (!useLinkedServer)
                return true;

            try
            {
                using (SqlConnection connection = new SqlConnection("Server=.;Database=master;Integrated Security=true;TrustServerCertificate=True;Connection Timeout=3"))
                {
                    connection.Open();
                    
                    // Kiểm tra Linked Server đã tồn tại chưa
                    string checkQuery = "SELECT COUNT(*) FROM sys.servers WHERE name = @serverName";
                    using (SqlCommand cmd = new SqlCommand(checkQuery, connection))
                    {
                        cmd.Parameters.AddWithValue("@serverName", linkedServerName);
                        int count = Convert.ToInt32(cmd.ExecuteScalar());
                        
                        if (count > 0)
                        {
                            // Linked Server đã tồn tại, test kết nối
                            try
                            {
                                string testQuery = $"SELECT TOP 1 1 FROM [{linkedServerName}].[{remoteDatabase}].dbo.nhanvien";
                                using (SqlCommand testCmd = new SqlCommand(testQuery, connection))
                                {
                                    testCmd.CommandTimeout = 5;
                                    testCmd.ExecuteScalar();
                                }
                                // OK - Linked Server hoạt động
                                return true;
                            }
                            catch
                            {
                                // Linked Server có nhưng không kết nối được
                                // Không hiển thị lỗi, chỉ return false
                                return false;
                            }
                        }
                    }
                }
            }
            catch
            {
                // Không kết nối được local server hoặc lỗi khác
                // Bỏ qua, không hiển thị lỗi
            }
            
            return false;
        }
        
        // Thông tin về Linked Server (để hiển thị)
        public static bool IsUsingLinkedServer => useLinkedServer;
        public static string LinkedServerInfo => useLinkedServer 
            ? $"Linked Server: {linkedServerName} (CHỈ dùng cho INSERT/UPDATE/DELETE)" 
            : "Direct Connection";
    }
}
