// File: DAL/UserDAL.cs
using System;
using System.Data;
using System.Data.SqlClient;
using EduOnline.Models;

namespace EduOnline.DAL
{
    /// <summary>Truy cập bảng Users. Mọi câu lệnh đều dùng SqlParameter.</summary>
    public class UserDAL
    {
        private const string SelectUser =
            "SELECT u.UserID, u.FullName, u.Email, u.PasswordHash, u.Phone, u.Avatar, " +
            "       u.RoleID, r.RoleName, u.Status, u.CreatedAt " +
            "FROM Users u INNER JOIN Roles r ON r.RoleID = u.RoleID ";

        private static User Map(SqlDataReader rd)
        {
            return new User
            {
                UserID = rd.GetInt32(rd.GetOrdinal("UserID")),
                FullName = rd.GetString(rd.GetOrdinal("FullName")),
                Email = rd.GetString(rd.GetOrdinal("Email")),
                PasswordHash = rd.GetString(rd.GetOrdinal("PasswordHash")),
                Phone = rd.IsDBNull(rd.GetOrdinal("Phone")) ? null : rd.GetString(rd.GetOrdinal("Phone")),
                Avatar = rd.IsDBNull(rd.GetOrdinal("Avatar")) ? null : rd.GetString(rd.GetOrdinal("Avatar")),
                RoleID = rd.GetInt32(rd.GetOrdinal("RoleID")),
                RoleName = rd.GetString(rd.GetOrdinal("RoleName")),
                Status = rd.GetBoolean(rd.GetOrdinal("Status")),
                CreatedAt = rd.GetDateTime(rd.GetOrdinal("CreatedAt"))
            };
        }

        public User GetByEmail(string email)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(SelectUser + "WHERE u.Email = @Email", conn))
            {
                cmd.Parameters.Add("@Email", SqlDbType.VarChar, 150).Value = email;
                conn.Open();
                using (SqlDataReader rd = cmd.ExecuteReader())
                {
                    return rd.Read() ? Map(rd) : null;
                }
            }
        }

        public User GetById(int userId)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(SelectUser + "WHERE u.UserID = @UserID", conn))
            {
                cmd.Parameters.Add("@UserID", SqlDbType.Int).Value = userId;
                conn.Open();
                using (SqlDataReader rd = cmd.ExecuteReader())
                {
                    return rd.Read() ? Map(rd) : null;
                }
            }
        }

        public bool EmailExists(string email)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(
                "SELECT COUNT(1) FROM Users WHERE Email = @Email", conn))
            {
                cmd.Parameters.Add("@Email", SqlDbType.VarChar, 150).Value = email;
                conn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        /// <summary>Thêm người dùng mới, RoleID lấy theo tên vai trò. Trả về UserID mới.</summary>
        public int Insert(User user, string roleName)
        {
            const string sql =
                "INSERT INTO Users (FullName, Email, PasswordHash, Phone, RoleID) " +
                "OUTPUT INSERTED.UserID " +
                "VALUES (@FullName, @Email, @PasswordHash, @Phone, " +
                "        (SELECT RoleID FROM Roles WHERE RoleName = @RoleName))";

            using (SqlConnection conn = DBConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@FullName", SqlDbType.NVarChar, 100).Value = user.FullName;
                cmd.Parameters.Add("@Email", SqlDbType.VarChar, 150).Value = user.Email;
                cmd.Parameters.Add("@PasswordHash", SqlDbType.NVarChar, 255).Value = user.PasswordHash;
                cmd.Parameters.Add("@Phone", SqlDbType.VarChar, 15).Value =
                    string.IsNullOrEmpty(user.Phone) ? (object)DBNull.Value : user.Phone;
                cmd.Parameters.Add("@RoleName", SqlDbType.NVarChar, 30).Value = roleName;
                conn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        public bool UpdateProfile(int userId, string fullName, string phone)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(
                "UPDATE Users SET FullName = @FullName, Phone = @Phone WHERE UserID = @UserID", conn))
            {
                cmd.Parameters.Add("@FullName", SqlDbType.NVarChar, 100).Value = fullName;
                cmd.Parameters.Add("@Phone", SqlDbType.VarChar, 15).Value =
                    string.IsNullOrEmpty(phone) ? (object)DBNull.Value : phone;
                cmd.Parameters.Add("@UserID", SqlDbType.Int).Value = userId;
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool UpdatePassword(int userId, string newHash)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(
                "UPDATE Users SET PasswordHash = @Hash WHERE UserID = @UserID", conn))
            {
                cmd.Parameters.Add("@Hash", SqlDbType.NVarChar, 255).Value = newHash;
                cmd.Parameters.Add("@UserID", SqlDbType.Int).Value = userId;
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        /// <summary>Tài khoản còn tồn tại và đang hoạt động (Status = 1)?</summary>
        public bool IsActive(int userId)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(
                "SELECT COUNT(1) FROM Users WHERE UserID = @UserID AND Status = 1", conn))
            {
                cmd.Parameters.Add("@UserID", SqlDbType.Int).Value = userId;
                conn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }
    }
}