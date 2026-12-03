// File: DAL/CategoryDAL.cs
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using EduOnline.Models;

namespace EduOnline.DAL
{
    /// <summary>Truy cập bảng Categories (luôn dùng SqlParameter).</summary>
    public class CategoryDAL
    {
        private const string SelectSql =
            "SELECT c.CategoryID, c.CategoryName, c.Description, c.Status, " +
            "  (SELECT COUNT(*) FROM Courses x WHERE x.CategoryID = c.CategoryID) AS CourseCount, " +
            "  (SELECT COUNT(*) FROM Courses x WHERE x.CategoryID = c.CategoryID AND x.Status = 'Published') AS PublishedCount " +
            "FROM Categories c ";

        private static Category Map(SqlDataReader rd)
        {
            return new Category
            {
                CategoryID = rd.GetInt32(rd.GetOrdinal("CategoryID")),
                CategoryName = rd.GetString(rd.GetOrdinal("CategoryName")),
                Description = rd.IsDBNull(rd.GetOrdinal("Description")) ? null : rd.GetString(rd.GetOrdinal("Description")),
                Status = rd.GetBoolean(rd.GetOrdinal("Status")),
                CourseCount = rd.GetInt32(rd.GetOrdinal("CourseCount")),
                PublishedCount = rd.GetInt32(rd.GetOrdinal("PublishedCount"))
            };
        }

        public List<Category> GetAll(bool activeOnly)
        {
            List<Category> list = new List<Category>();
            string sql = SelectSql + (activeOnly ? "WHERE c.Status = 1 " : "") + "ORDER BY c.CategoryName";
            using (SqlConnection conn = DBConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                conn.Open();
                using (SqlDataReader rd = cmd.ExecuteReader())
                {
                    while (rd.Read()) list.Add(Map(rd));
                }
            }
            return list;
        }

        public Category GetById(int categoryId)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(SelectSql + "WHERE c.CategoryID = @Id", conn))
            {
                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = categoryId;
                conn.Open();
                using (SqlDataReader rd = cmd.ExecuteReader())
                {
                    return rd.Read() ? Map(rd) : null;
                }
            }
        }

        /// <summary>Tên danh mục đã tồn tại chưa (bỏ qua chính danh mục đang sửa).</summary>
        public bool NameExists(string name, int excludeId)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(
                "SELECT COUNT(1) FROM Categories WHERE CategoryName = @Name AND CategoryID <> @Id", conn))
            {
                cmd.Parameters.Add("@Name", SqlDbType.NVarChar, 100).Value = name;
                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = excludeId;
                conn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        public int Insert(string name, string description)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(
                "INSERT INTO Categories (CategoryName, Description) OUTPUT INSERTED.CategoryID VALUES (@Name, @Desc)", conn))
            {
                cmd.Parameters.Add("@Name", SqlDbType.NVarChar, 100).Value = name;
                cmd.Parameters.Add("@Desc", SqlDbType.NVarChar, 500).Value =
                    string.IsNullOrEmpty(description) ? (object)DBNull.Value : description;
                conn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        public bool Update(int id, string name, string description)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(
                "UPDATE Categories SET CategoryName = @Name, Description = @Desc WHERE CategoryID = @Id", conn))
            {
                cmd.Parameters.Add("@Name", SqlDbType.NVarChar, 100).Value = name;
                cmd.Parameters.Add("@Desc", SqlDbType.NVarChar, 500).Value =
                    string.IsNullOrEmpty(description) ? (object)DBNull.Value : description;
                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool SetStatus(int id, bool status)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(
                "UPDATE Categories SET Status = @Status WHERE CategoryID = @Id", conn))
            {
                cmd.Parameters.Add("@Status", SqlDbType.Bit).Value = status;
                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        /// <summary>Xóa danh mục. Nếu còn khóa học, SQL Server báo lỗi 547 (xử lý ở BLL).</summary>
        public bool Delete(int id)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand("DELETE FROM Categories WHERE CategoryID = @Id", conn))
            {
                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}
