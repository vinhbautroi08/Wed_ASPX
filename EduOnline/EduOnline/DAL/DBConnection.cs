// File: DAL/DBConnection.cs
using System;
using System.Configuration;
using System.Data.SqlClient;

namespace EduOnline.DAL
{
    /// <summary>
    /// Lớp tiện ích tạo kết nối tới SQL Server.
    /// Tất cả lớp DAL khác đều lấy kết nối từ đây, không tự viết chuỗi kết nối.
    /// </summary>
    public static class DBConnection
    {
        // Tên khớp với <connectionStrings> trong Web.config
        private const string ConnectionName = "EduOnlineDB";

        /// <summary>
        /// Đọc chuỗi kết nối từ Web.config. Nếu thiếu cấu hình thì báo lỗi rõ ràng.
        /// </summary>
        private static string GetConnectionString()
        {
            ConnectionStringSettings setting = ConfigurationManager.ConnectionStrings[ConnectionName];
            if (setting == null || string.IsNullOrWhiteSpace(setting.ConnectionString))
            {
                throw new InvalidOperationException(
                    "Không tìm thấy connection string '" + ConnectionName + "' trong Web.config.");
            }
            return setting.ConnectionString;
        }

        /// <summary>
        /// Tạo một SqlConnection MỚI (chưa mở). Nơi gọi chịu trách nhiệm
        /// mở và đóng bằng khối using.
        /// </summary>
        public static SqlConnection GetConnection()
        {
            return new SqlConnection(GetConnectionString());
        }

        /// <summary>
        /// Kiểm tra kết nối. Trả về true nếu thành công và điền thông tin vào message.
        /// Dùng cho trang TestConnection; không dùng cho nghiệp vụ.
        /// </summary>
        public static bool TestConnection(out string message)
        {
            try
            {
                using (SqlConnection conn = GetConnection())
                {
                    conn.Open();

                    // Số bảng người dùng trong database (mong đợi: 16)
                    int tableCount;
                    using (SqlCommand cmd = new SqlCommand(
                        "SELECT COUNT(*) FROM sys.tables", conn))
                    {
                        tableCount = Convert.ToInt32(cmd.ExecuteScalar());
                    }

                    // Số tài khoản trong bảng Users (mong đợi: 6 với dữ liệu mẫu)
                    int userCount;
                    using (SqlCommand cmd = new SqlCommand(
                        "SELECT COUNT(*) FROM Users", conn))
                    {
                        userCount = Convert.ToInt32(cmd.ExecuteScalar());
                    }

                    message = string.Format(
                        "Kết nối thành công. Máy chủ: {0} | Database: {1} | Số bảng: {2} | Số người dùng: {3}",
                        conn.DataSource, conn.Database, tableCount, userCount);
                    return true;
                }
            }
            catch (SqlException ex)
            {
                message = "Lỗi SQL Server (mã " + ex.Number + "): " + ex.Message;
                return false;
            }
            catch (Exception ex)
            {
                message = "Lỗi: " + ex.Message;
                return false;
            }
        }
    }
}