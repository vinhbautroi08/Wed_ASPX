// File: DAL/UserAdminDAL.cs
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using EduOnline.Models;

namespace EduOnline.DAL
{
    /// <summary>Truy cập bảng Users dành cho Admin: tìm kiếm, khóa/mở khóa, đổi vai trò.</summary>
    public class UserAdminDAL
    {
        public List<AdminUserRow> Search(string role, string status, string keyword,
                                         int page, int pageSize, out int total)
        {
            List<AdminUserRow> list = new List<AdminUserRow>();
            pageSize = Math.Max(1, Math.Min(pageSize, 100));
            page = Math.Max(1, page);

            const string from =
                "FROM Users u INNER JOIN Roles r ON r.RoleID = u.RoleID ";

            using (SqlConnection conn = DBConnection.GetConnection())
            {
                conn.Open();

                using (SqlCommand countCmd = new SqlCommand())
                {
                    countCmd.Connection = conn;
                    countCmd.CommandText = "SELECT COUNT(*) " + from + BuildWhere(role, status, keyword, countCmd);
                    total = Convert.ToInt32(countCmd.ExecuteScalar());
                }

                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = conn;
                    cmd.CommandText =
                        "SELECT u.UserID, u.FullName, u.Email, u.Phone, r.RoleName, u.Status, u.CreatedAt, " +
                        "  (SELECT COUNT(*) FROM Courses c WHERE c.InstructorID = u.UserID) AS CourseCount, " +
                        "  (SELECT COUNT(*) FROM Enrollments e WHERE e.StudentID = u.UserID AND e.Status <> 'Cancelled') AS EnrollCount " +
                        from + BuildWhere(role, status, keyword, cmd) +
                        "ORDER BY u.CreatedAt DESC, u.UserID DESC OFFSET @Offset ROWS FETCH NEXT @Size ROWS ONLY";
                    cmd.Parameters.Add("@Offset", SqlDbType.Int).Value = (page - 1) * pageSize;
                    cmd.Parameters.Add("@Size", SqlDbType.Int).Value = pageSize;
                    using (SqlDataReader rd = cmd.ExecuteReader())
                    {
                        while (rd.Read())
                        {
                            list.Add(new AdminUserRow
                            {
                                UserID = rd.GetInt32(0),
                                FullName = rd.GetString(1),
                                Email = rd.GetString(2),
                                Phone = rd.IsDBNull(3) ? null : rd.GetString(3),
                                RoleName = rd.GetString(4),
                                Status = rd.GetBoolean(5),
                                CreatedAt = rd.GetDateTime(6),
                                CourseCount = rd.GetInt32(7),
                                EnrollCount = rd.GetInt32(8)
                            });
                        }
                    }
                }
            }
            return list;
        }

        private static string BuildWhere(string role, string status, string keyword, SqlCommand cmd)
        {
            string where = "WHERE 1 = 1 ";
            if (!string.IsNullOrEmpty(role))
            {
                where += "AND r.RoleName = @Role ";
                cmd.Parameters.Add("@Role", SqlDbType.NVarChar, 30).Value = role;
            }
            if (status == "active") where += "AND u.Status = 1 ";
            else if (status == "locked") where += "AND u.Status = 0 ";

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                string kw = keyword.Trim()
                    .Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_").Replace("[", "\\[");
                where += "AND (u.FullName LIKE @Kw ESCAPE '\\' OR u.Email LIKE @Kw ESCAPE '\\') ";
                cmd.Parameters.Add("@Kw", SqlDbType.NVarChar, 220).Value = "%" + kw + "%";
            }
            return where;
        }

        /// <summary>Khóa / mở khóa. Câu lệnh tự loại trừ tài khoản Admin.</summary>
        public int SetStatus(int userId, bool status)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(
                "UPDATE Users SET Status = @S WHERE UserID = @Id " +
                "AND RoleID <> (SELECT RoleID FROM Roles WHERE RoleName = 'Admin')", conn))
            {
                cmd.Parameters.Add("@S", SqlDbType.Bit).Value = status;
                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = userId;
                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        /// <summary>
        /// Đổi vai trò giữa Student và Instructor. Tài khoản Admin không bị đụng tới.
        /// Hạ Instructor xuống Student chỉ được khi người đó chưa tạo khóa học nào.
        /// Trả về số dòng được cập nhật.
        /// </summary>
        public int SetRole(int userId, string newRole)
        {
            string sql =
                "UPDATE Users SET RoleID = (SELECT RoleID FROM Roles WHERE RoleName = @New) " +
                "WHERE UserID = @Id " +
                "AND RoleID IN (SELECT RoleID FROM Roles WHERE RoleName IN ('Student', 'Instructor')) " +
                (newRole == "Student" ? "AND NOT EXISTS (SELECT 1 FROM Courses WHERE InstructorID = @Id)" : "");

            using (SqlConnection conn = DBConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@New", SqlDbType.NVarChar, 30).Value = newRole;
                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = userId;
                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }
    }
}
