// File: DAL/CourseDAL.cs
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using EduOnline.Models;

namespace EduOnline.DAL
{
    /// <summary>Truy cập bảng Courses (kèm Sections/Lessons để hiển thị đề cương).</summary>
    public class CourseDAL
    {
        private const string FromJoin =
            "FROM Courses c " +
            "INNER JOIN Categories cat ON cat.CategoryID = c.CategoryID " +
            "INNER JOIN Users u ON u.UserID = c.InstructorID ";

        private const string SelectCourse =
            "SELECT c.CourseID, c.CourseName, c.Description, c.Thumbnail, c.CategoryID, c.InstructorID, " +
            "       c.[Level], c.IsFree, c.Status, c.CreatedAt, c.UpdatedAt, " +
            "       cat.CategoryName, u.FullName AS InstructorName, " +
            "  (SELECT COUNT(*) FROM Sections s INNER JOIN Lessons l ON l.SectionID = s.SectionID " +
            "     WHERE s.CourseID = c.CourseID) AS LessonCount, " +
            "  (SELECT ISNULL(SUM(l.DurationSeconds), 0) FROM Sections s INNER JOIN Lessons l ON l.SectionID = s.SectionID " +
            "     WHERE s.CourseID = c.CourseID) AS TotalSeconds, " +
            "  (SELECT COUNT(*) FROM Enrollments e WHERE e.CourseID = c.CourseID AND e.Status <> 'Cancelled') AS StudentCount, " +
            "  (SELECT AVG(CAST(r.Rating AS FLOAT)) FROM Reviews r WHERE r.CourseID = c.CourseID) AS AvgRating, " +
            "  (SELECT COUNT(*) FROM Reviews r WHERE r.CourseID = c.CourseID) AS ReviewCount " +
            FromJoin;

        private static Course Map(SqlDataReader rd)
        {
            return new Course
            {
                CourseID = rd.GetInt32(rd.GetOrdinal("CourseID")),
                CourseName = rd.GetString(rd.GetOrdinal("CourseName")),
                Description = rd.IsDBNull(rd.GetOrdinal("Description")) ? null : rd.GetString(rd.GetOrdinal("Description")),
                Thumbnail = rd.IsDBNull(rd.GetOrdinal("Thumbnail")) ? null : rd.GetString(rd.GetOrdinal("Thumbnail")),
                CategoryID = rd.GetInt32(rd.GetOrdinal("CategoryID")),
                InstructorID = rd.GetInt32(rd.GetOrdinal("InstructorID")),
                Level = rd.GetString(rd.GetOrdinal("Level")),
                IsFree = rd.GetBoolean(rd.GetOrdinal("IsFree")),
                Status = rd.GetString(rd.GetOrdinal("Status")),
                CreatedAt = rd.GetDateTime(rd.GetOrdinal("CreatedAt")),
                UpdatedAt = rd.IsDBNull(rd.GetOrdinal("UpdatedAt")) ? (DateTime?)null : rd.GetDateTime(rd.GetOrdinal("UpdatedAt")),
                CategoryName = rd.GetString(rd.GetOrdinal("CategoryName")),
                InstructorName = rd.GetString(rd.GetOrdinal("InstructorName")),
                LessonCount = rd.GetInt32(rd.GetOrdinal("LessonCount")),
                TotalSeconds = rd.GetInt32(rd.GetOrdinal("TotalSeconds")),
                StudentCount = rd.GetInt32(rd.GetOrdinal("StudentCount")),
                AvgRating = rd.IsDBNull(rd.GetOrdinal("AvgRating")) ? (double?)null : rd.GetDouble(rd.GetOrdinal("AvgRating")),
                ReviewCount = rd.GetInt32(rd.GetOrdinal("ReviewCount"))
            };
        }

        /// <summary>Ghép điều kiện WHERE từ bộ lọc; mọi giá trị đều đi qua SqlParameter.</summary>
        private static string BuildWhere(CourseFilter f, SqlCommand cmd)
        {
            StringBuilder sb = new StringBuilder("WHERE 1 = 1 ");

            if (!string.IsNullOrEmpty(f.Status))
            {
                sb.Append("AND c.Status = @Status ");
                cmd.Parameters.Add("@Status", SqlDbType.NVarChar, 20).Value = f.Status;
            }
            if (f.CategoryId > 0)
            {
                sb.Append("AND c.CategoryID = @CategoryId ");
                cmd.Parameters.Add("@CategoryId", SqlDbType.Int).Value = f.CategoryId;
            }
            if (!string.IsNullOrEmpty(f.Level))
            {
                sb.Append("AND c.[Level] = @Level ");
                cmd.Parameters.Add("@Level", SqlDbType.NVarChar, 30).Value = f.Level;
            }
            if (f.InstructorId > 0)
            {
                sb.Append("AND c.InstructorID = @InstructorId ");
                cmd.Parameters.Add("@InstructorId", SqlDbType.Int).Value = f.InstructorId;
            }
            if (!string.IsNullOrWhiteSpace(f.Keyword))
            {
                // Escape các ký tự đặc biệt của LIKE để người dùng gõ % hoặc _ không làm sai kết quả
                string kw = f.Keyword.Trim()
                    .Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_").Replace("[", "\\[");
                sb.Append("AND (c.CourseName LIKE @Kw ESCAPE '\\' OR u.FullName LIKE @Kw ESCAPE '\\') ");
                cmd.Parameters.Add("@Kw", SqlDbType.NVarChar, 220).Value = "%" + kw + "%";
            }
            return sb.ToString();
        }

        /// <summary>Chỉ cho phép các giá trị sắp xếp có sẵn (không ghép chuỗi từ người dùng).</summary>
        private static string GetOrderBy(string sort)
        {
            switch (sort)
            {
                case "popular": return "ORDER BY StudentCount DESC, c.CourseID DESC ";
                case "rating": return "ORDER BY AvgRating DESC, ReviewCount DESC, c.CourseID DESC ";
                case "name": return "ORDER BY c.CourseName ASC, c.CourseID ASC ";
                default: return "ORDER BY c.CreatedAt DESC, c.CourseID DESC ";
            }
        }

        /// <summary>Tìm kiếm có lọc, sắp xếp, phân trang. total = tổng số dòng thỏa điều kiện.</summary>
        public List<Course> Search(CourseFilter f, out int total)
        {
            List<Course> list = new List<Course>();
            int pageSize = Math.Max(1, Math.Min(f.PageSize, 100));
            int page = Math.Max(1, f.Page);

            using (SqlConnection conn = DBConnection.GetConnection())
            {
                conn.Open();

                using (SqlCommand countCmd = new SqlCommand())
                {
                    countCmd.Connection = conn;
                    string where = BuildWhere(f, countCmd);
                    countCmd.CommandText = "SELECT COUNT(*) " + FromJoin + where;
                    total = Convert.ToInt32(countCmd.ExecuteScalar());
                }

                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = conn;
                    string where = BuildWhere(f, cmd);
                    cmd.CommandText = SelectCourse + where + GetOrderBy(f.Sort) +
                                      "OFFSET @Offset ROWS FETCH NEXT @Size ROWS ONLY";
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

        public Course GetById(int courseId)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(SelectCourse + "WHERE c.CourseID = @Id", conn))
            {
                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = courseId;
                conn.Open();
                using (SqlDataReader rd = cmd.ExecuteReader())
                {
                    return rd.Read() ? Map(rd) : null;
                }
            }
        }

        /// <summary>Đề cương công khai: chương + bài học (KHÔNG lấy VideoURL).</summary>
        public List<Section> GetOutline(int courseId)
        {
            const string sql =
                "SELECT s.SectionID, s.SectionName, s.SortOrder AS SectionOrder, " +
                "       l.LessonID, l.LessonTitle, l.DurationSeconds, l.SortOrder AS LessonOrder " +
                "FROM Sections s LEFT JOIN Lessons l ON l.SectionID = s.SectionID " +
                "WHERE s.CourseID = @Id " +
                "ORDER BY s.SortOrder, s.SectionID, l.SortOrder, l.LessonID";

            List<Section> result = new List<Section>();
            using (SqlConnection conn = DBConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = courseId;
                conn.Open();
                using (SqlDataReader rd = cmd.ExecuteReader())
                {
                    Section current = null;
                    while (rd.Read())
                    {
                        int sectionId = rd.GetInt32(rd.GetOrdinal("SectionID"));
                        if (current == null || current.SectionID != sectionId)
                        {
                            current = new Section
                            {
                                SectionID = sectionId,
                                CourseID = courseId,
                                SectionName = rd.GetString(rd.GetOrdinal("SectionName")),
                                SortOrder = rd.GetInt32(rd.GetOrdinal("SectionOrder"))
                            };
                            result.Add(current);
                        }
                        int lessonOrdinal = rd.GetOrdinal("LessonID");
                        if (!rd.IsDBNull(lessonOrdinal))
                        {
                            current.Lessons.Add(new Lesson
                            {
                                LessonID = rd.GetInt32(lessonOrdinal),
                                SectionID = sectionId,
                                LessonTitle = rd.GetString(rd.GetOrdinal("LessonTitle")),
                                DurationSeconds = rd.GetInt32(rd.GetOrdinal("DurationSeconds")),
                                SortOrder = rd.GetInt32(rd.GetOrdinal("LessonOrder"))
                            });
                        }
                    }
                }
            }
            return result;
        }

        public HomeStats GetHomeStats()
        {
            const string sql =
                "SELECT " +
                " (SELECT COUNT(*) FROM Users u INNER JOIN Roles r ON r.RoleID = u.RoleID " +
                "    WHERE r.RoleName = 'Student' AND u.Status = 1) AS StudentCount, " +
                " (SELECT COUNT(*) FROM Users u INNER JOIN Roles r ON r.RoleID = u.RoleID " +
                "    WHERE r.RoleName = 'Instructor' AND u.Status = 1) AS InstructorCount, " +
                " (SELECT COUNT(*) FROM Courses WHERE Status = 'Published') AS CourseCount, " +
                " (SELECT COUNT(*) FROM Lessons l INNER JOIN Sections s ON s.SectionID = l.SectionID " +
                "    INNER JOIN Courses c ON c.CourseID = s.CourseID WHERE c.Status = 'Published') AS LessonCount";

            using (SqlConnection conn = DBConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                conn.Open();
                using (SqlDataReader rd = cmd.ExecuteReader())
                {
                    rd.Read();
                    return new HomeStats
                    {
                        StudentCount = rd.GetInt32(0),
                        InstructorCount = rd.GetInt32(1),
                        CourseCount = rd.GetInt32(2),
                        LessonCount = rd.GetInt32(3)
                    };
                }
            }
        }

        /// <summary>Thêm khóa học mới ở trạng thái Draft. Trả về CourseID mới.</summary>
        public int Insert(Course c)
        {
            const string sql =
                "INSERT INTO Courses (CourseName, Description, Thumbnail, CategoryID, InstructorID, [Level], IsFree, Status, UpdatedAt) " +
                "OUTPUT INSERTED.CourseID " +
                "VALUES (@Name, @Desc, @Thumb, @CategoryId, @InstructorId, @Level, 1, 'Draft', SYSUTCDATETIME())";

            using (SqlConnection conn = DBConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@Name", SqlDbType.NVarChar, 200).Value = c.CourseName;
                cmd.Parameters.Add("@Desc", SqlDbType.NVarChar, -1).Value = c.Description;
                cmd.Parameters.Add("@Thumb", SqlDbType.NVarChar, 500).Value =
                    string.IsNullOrEmpty(c.Thumbnail) ? (object)DBNull.Value : c.Thumbnail;
                cmd.Parameters.Add("@CategoryId", SqlDbType.Int).Value = c.CategoryID;
                cmd.Parameters.Add("@InstructorId", SqlDbType.Int).Value = c.InstructorID;
                cmd.Parameters.Add("@Level", SqlDbType.NVarChar, 30).Value = c.Level;
                conn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        /// <summary>
        /// Sửa khóa học. Điều kiện nằm ngay trong câu UPDATE: đúng giảng viên sở hữu và
        /// khóa học đang ở Draft hoặc Rejected. Trả về số dòng được cập nhật (0 = bị từ chối).
        /// </summary>
        public int Update(Course c)
        {
            const string sql =
                "UPDATE Courses SET CourseName = @Name, Description = @Desc, Thumbnail = @Thumb, " +
                "       CategoryID = @CategoryId, [Level] = @Level, UpdatedAt = SYSUTCDATETIME() " +
                "WHERE CourseID = @Id AND InstructorID = @InstructorId AND Status IN ('Draft', 'Rejected')";

            using (SqlConnection conn = DBConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@Name", SqlDbType.NVarChar, 200).Value = c.CourseName;
                cmd.Parameters.Add("@Desc", SqlDbType.NVarChar, -1).Value = c.Description;
                cmd.Parameters.Add("@Thumb", SqlDbType.NVarChar, 500).Value =
                    string.IsNullOrEmpty(c.Thumbnail) ? (object)DBNull.Value : c.Thumbnail;
                cmd.Parameters.Add("@CategoryId", SqlDbType.Int).Value = c.CategoryID;
                cmd.Parameters.Add("@Level", SqlDbType.NVarChar, 30).Value = c.Level;
                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = c.CourseID;
                cmd.Parameters.Add("@InstructorId", SqlDbType.Int).Value = c.InstructorID;
                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        private static void AppendStatusIn(StringBuilder sb, SqlCommand cmd, string[] statuses)
        {
            if (statuses == null || statuses.Length == 0) return;
            sb.Append(" AND Status IN (");
            for (int i = 0; i < statuses.Length; i++)
            {
                if (i > 0) sb.Append(", ");
                sb.Append("@s").Append(i);
                cmd.Parameters.Add("@s" + i, SqlDbType.NVarChar, 20).Value = statuses[i];
            }
            sb.Append(")");
        }

        /// <summary>
        /// Đổi trạng thái khóa học một cách an toàn: chỉ đổi khi trạng thái hiện tại nằm trong fromStatuses
        /// và (nếu có) đúng giảng viên sở hữu. Trả về số dòng được cập nhật.
        /// </summary>
        public int ChangeStatus(int courseId, string newStatus, string[] fromStatuses, int? instructorId)
        {
            StringBuilder sb = new StringBuilder(
                "UPDATE Courses SET Status = @New, UpdatedAt = SYSUTCDATETIME() WHERE CourseID = @Id");

            using (SqlConnection conn = DBConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.Connection = conn;
                cmd.Parameters.Add("@New", SqlDbType.NVarChar, 20).Value = newStatus;
                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = courseId;
                if (instructorId.HasValue)
                {
                    sb.Append(" AND InstructorID = @Ins");
                    cmd.Parameters.Add("@Ins", SqlDbType.Int).Value = instructorId.Value;
                }
                AppendStatusIn(sb, cmd, fromStatuses);
                cmd.CommandText = sb.ToString();
                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        /// <summary>
        /// Xóa khóa học (kèm điều kiện sở hữu và trạng thái). Chương/bài học bị xóa theo (ON DELETE CASCADE).
        /// Nếu còn dữ liệu liên quan (đăng ký, bài kiểm tra...), SQL Server báo lỗi 547 (xử lý ở BLL).
        /// </summary>
        public int Delete(int courseId, int? instructorId, string[] allowedStatuses)
        {
            StringBuilder sb = new StringBuilder("DELETE FROM Courses WHERE CourseID = @Id");

            using (SqlConnection conn = DBConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.Connection = conn;
                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = courseId;
                if (instructorId.HasValue)
                {
                    sb.Append(" AND InstructorID = @Ins");
                    cmd.Parameters.Add("@Ins", SqlDbType.Int).Value = instructorId.Value;
                }
                AppendStatusIn(sb, cmd, allowedStatuses);
                cmd.CommandText = sb.ToString();
                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }
    }
}
