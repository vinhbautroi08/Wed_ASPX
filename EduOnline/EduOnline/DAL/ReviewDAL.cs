// File: DAL/ReviewDAL.cs
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using EduOnline.Models;

namespace EduOnline.DAL
{
    /// <summary>Truy cập bảng Reviews (đánh giá khóa học).</summary>
    public class ReviewDAL
    {
        private const string SelectReview =
            "SELECT r.ReviewID, r.CourseID, r.StudentID, r.Rating, r.Comment, r.CreatedAt, " +
            "       u.FullName AS StudentName, c.CourseName " +
            "FROM Reviews r " +
            "INNER JOIN Users u ON u.UserID = r.StudentID " +
            "INNER JOIN Courses c ON c.CourseID = r.CourseID ";

        private static Review Map(SqlDataReader rd)
        {
            return new Review
            {
                ReviewID = rd.GetInt32(rd.GetOrdinal("ReviewID")),
                CourseID = rd.GetInt32(rd.GetOrdinal("CourseID")),
                StudentID = rd.GetInt32(rd.GetOrdinal("StudentID")),
                Rating = rd.GetInt32(rd.GetOrdinal("Rating")),
                Comment = rd.IsDBNull(rd.GetOrdinal("Comment")) ? null : rd.GetString(rd.GetOrdinal("Comment")),
                CreatedAt = rd.GetDateTime(rd.GetOrdinal("CreatedAt")),
                StudentName = rd.GetString(rd.GetOrdinal("StudentName")),
                CourseName = rd.GetString(rd.GetOrdinal("CourseName"))
            };
        }

        public List<Review> GetByCourse(int courseId)
        {
            List<Review> list = new List<Review>();
            using (SqlConnection conn = DBConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(
                SelectReview + "WHERE r.CourseID = @C ORDER BY r.CreatedAt DESC, r.ReviewID DESC", conn))
            {
                cmd.Parameters.Add("@C", SqlDbType.Int).Value = courseId;
                conn.Open();
                using (SqlDataReader rd = cmd.ExecuteReader())
                {
                    while (rd.Read()) list.Add(Map(rd));
                }
            }
            return list;
        }

        public Review GetMine(int courseId, int studentId)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(
                SelectReview + "WHERE r.CourseID = @C AND r.StudentID = @S", conn))
            {
                cmd.Parameters.Add("@C", SqlDbType.Int).Value = courseId;
                cmd.Parameters.Add("@S", SqlDbType.Int).Value = studentId;
                conn.Open();
                using (SqlDataReader rd = cmd.ExecuteReader())
                {
                    return rd.Read() ? Map(rd) : null;
                }
            }
        }

        /// <summary>
        /// Thêm đánh giá mới hoặc cập nhật đánh giá cũ của chính học viên (UNIQUE CourseID + StudentID).
        /// Vi phạm UNIQUE khi hai yêu cầu cùng lúc sẽ báo lỗi 2627 (xử lý ở BLL).
        /// </summary>
        public void Save(int courseId, int studentId, int rating, string comment)
        {
            const string sql =
                "UPDATE Reviews SET Rating = @R, Comment = @Cm WHERE CourseID = @C AND StudentID = @S; " +
                "IF @@ROWCOUNT = 0 " +
                "  INSERT INTO Reviews (CourseID, StudentID, Rating, Comment) VALUES (@C, @S, @R, @Cm);";
            using (SqlConnection conn = DBConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@C", SqlDbType.Int).Value = courseId;
                cmd.Parameters.Add("@S", SqlDbType.Int).Value = studentId;
                cmd.Parameters.Add("@R", SqlDbType.Int).Value = rating;
                cmd.Parameters.Add("@Cm", SqlDbType.NVarChar, 1000).Value =
                    string.IsNullOrEmpty(comment) ? (object)DBNull.Value : comment;
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public bool Delete(int reviewId)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand("DELETE FROM Reviews WHERE ReviewID = @Id", conn))
            {
                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = reviewId;
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        /// <summary>Tìm kiếm đánh giá cho Admin (theo từ khóa và số sao), có phân trang.</summary>
        public List<Review> Search(string keyword, int rating, int page, int pageSize, out int total)
        {
            List<Review> list = new List<Review>();
            pageSize = Math.Max(1, Math.Min(pageSize, 100));
            page = Math.Max(1, page);

            using (SqlConnection conn = DBConnection.GetConnection())
            {
                conn.Open();

                using (SqlCommand countCmd = new SqlCommand())
                {
                    countCmd.Connection = conn;
                    string where = BuildWhere(keyword, rating, countCmd);
                    countCmd.CommandText =
                        "SELECT COUNT(*) FROM Reviews r INNER JOIN Users u ON u.UserID = r.StudentID " +
                        "INNER JOIN Courses c ON c.CourseID = r.CourseID " + where;
                    total = Convert.ToInt32(countCmd.ExecuteScalar());
                }

                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = conn;
                    string where = BuildWhere(keyword, rating, cmd);
                    cmd.CommandText = SelectReview + where +
                        "ORDER BY r.CreatedAt DESC, r.ReviewID DESC OFFSET @Offset ROWS FETCH NEXT @Size ROWS ONLY";
                    cmd.Parameters.Add("@Offset", SqlDbType.Int).Value = (page - 1) * pageSize;
                    cmd.Parameters.Add("@Size", SqlDbType.Int).Value = pageSize;
                    using (SqlDataReader rd = cmd.ExecuteReader())
                    {
                        while (rd.Read()) list.Add(Map(rd));
                    }
                }
            }
            return list;
        }

        private static string BuildWhere(string keyword, int rating, SqlCommand cmd)
        {
            string where = "WHERE 1 = 1 ";
            if (rating >= 1 && rating <= 5)
            {
                where += "AND r.Rating = @Rating ";
                cmd.Parameters.Add("@Rating", SqlDbType.Int).Value = rating;
            }
            if (!string.IsNullOrWhiteSpace(keyword))
            {
                string kw = keyword.Trim()
                    .Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_").Replace("[", "\\[");
                where += "AND (c.CourseName LIKE @Kw ESCAPE '\\' OR u.FullName LIKE @Kw ESCAPE '\\' " +
                         "OR r.Comment LIKE @Kw ESCAPE '\\') ";
                cmd.Parameters.Add("@Kw", SqlDbType.NVarChar, 220).Value = "%" + kw + "%";
            }
            return where;
        }
    }
}
