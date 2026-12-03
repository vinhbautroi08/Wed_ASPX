// File: DAL/LessonDAL.cs
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using EduOnline.Models;

namespace EduOnline.DAL
{
    /// <summary>Truy cập bảng Sections và Lessons (quản lý nội dung + đề cương học).</summary>
    public class LessonDAL
    {
        // =====================================================================
        //  CHƯƠNG (SECTIONS)
        // =====================================================================

        public List<Section> GetSectionsWithCounts(int courseId)
        {
            const string sql =
                "SELECT s.SectionID, s.CourseID, s.SectionName, s.SortOrder, " +
                "  (SELECT COUNT(*) FROM Lessons l WHERE l.SectionID = s.SectionID) AS LessonCount, " +
                "  (SELECT ISNULL(SUM(l.DurationSeconds), 0) FROM Lessons l WHERE l.SectionID = s.SectionID) AS TotalSeconds " +
                "FROM Sections s WHERE s.CourseID = @CourseId ORDER BY s.SortOrder, s.SectionID";

            List<Section> list = new List<Section>();
            using (SqlConnection conn = DBConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@CourseId", SqlDbType.Int).Value = courseId;
                conn.Open();
                using (SqlDataReader rd = cmd.ExecuteReader())
                {
                    while (rd.Read())
                    {
                        list.Add(new Section
                        {
                            SectionID = rd.GetInt32(rd.GetOrdinal("SectionID")),
                            CourseID = rd.GetInt32(rd.GetOrdinal("CourseID")),
                            SectionName = rd.GetString(rd.GetOrdinal("SectionName")),
                            SortOrder = rd.GetInt32(rd.GetOrdinal("SortOrder")),
                            LessonCount = rd.GetInt32(rd.GetOrdinal("LessonCount")),
                            TotalSeconds = rd.GetInt32(rd.GetOrdinal("TotalSeconds"))
                        });
                    }
                }
            }
            return list;
        }

        public Section GetSection(int sectionId)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(
                "SELECT SectionID, CourseID, SectionName, SortOrder FROM Sections WHERE SectionID = @Id", conn))
            {
                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = sectionId;
                conn.Open();
                using (SqlDataReader rd = cmd.ExecuteReader())
                {
                    if (!rd.Read()) return null;
                    return new Section
                    {
                        SectionID = rd.GetInt32(0),
                        CourseID = rd.GetInt32(1),
                        SectionName = rd.GetString(2),
                        SortOrder = rd.GetInt32(3)
                    };
                }
            }
        }

        public int InsertSection(int courseId, string name)
        {
            const string sql =
                "INSERT INTO Sections (CourseID, SectionName, SortOrder) OUTPUT INSERTED.SectionID " +
                "VALUES (@CourseId, @Name, ISNULL((SELECT MAX(SortOrder) FROM Sections WHERE CourseID = @CourseId), 0) + 1)";
            using (SqlConnection conn = DBConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@CourseId", SqlDbType.Int).Value = courseId;
                cmd.Parameters.Add("@Name", SqlDbType.NVarChar, 200).Value = name;
                conn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        public bool RenameSection(int sectionId, string name)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(
                "UPDATE Sections SET SectionName = @Name WHERE SectionID = @Id", conn))
            {
                cmd.Parameters.Add("@Name", SqlDbType.NVarChar, 200).Value = name;
                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = sectionId;
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        /// <summary>Xóa chương: bài học và tiến độ học của chương bị xóa theo (ON DELETE CASCADE).</summary>
        public bool DeleteSection(int sectionId)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand("DELETE FROM Sections WHERE SectionID = @Id", conn))
            {
                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = sectionId;
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool MoveSection(int courseId, int sectionId, bool up)
        {
            return Move(
                "SELECT SectionID FROM Sections WHERE CourseID = @P ORDER BY SortOrder, SectionID",
                "UPDATE Sections SET SortOrder = @Order WHERE SectionID = @Id",
                courseId, sectionId, up);
        }

        // =====================================================================
        //  BÀI HỌC (LESSONS)
        // =====================================================================

        private static Lesson MapLesson(SqlDataReader rd)
        {
            return new Lesson
            {
                LessonID = rd.GetInt32(rd.GetOrdinal("LessonID")),
                SectionID = rd.GetInt32(rd.GetOrdinal("SectionID")),
                LessonTitle = rd.GetString(rd.GetOrdinal("LessonTitle")),
                VideoURL = rd.IsDBNull(rd.GetOrdinal("VideoURL")) ? null : rd.GetString(rd.GetOrdinal("VideoURL")),
                Description = rd.IsDBNull(rd.GetOrdinal("Description")) ? null : rd.GetString(rd.GetOrdinal("Description")),
                DurationSeconds = rd.GetInt32(rd.GetOrdinal("DurationSeconds")),
                SortOrder = rd.GetInt32(rd.GetOrdinal("SortOrder")),
                CreatedAt = rd.GetDateTime(rd.GetOrdinal("CreatedAt"))
            };
        }

        private const string SelectLesson =
            "SELECT LessonID, SectionID, LessonTitle, VideoURL, Description, DurationSeconds, SortOrder, CreatedAt FROM Lessons ";

        public List<Lesson> GetLessons(int sectionId)
        {
            List<Lesson> list = new List<Lesson>();
            using (SqlConnection conn = DBConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(
                SelectLesson + "WHERE SectionID = @SectionId ORDER BY SortOrder, LessonID", conn))
            {
                cmd.Parameters.Add("@SectionId", SqlDbType.Int).Value = sectionId;
                conn.Open();
                using (SqlDataReader rd = cmd.ExecuteReader())
                {
                    while (rd.Read()) list.Add(MapLesson(rd));
                }
            }
            return list;
        }

        public Lesson GetLesson(int lessonId)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(SelectLesson + "WHERE LessonID = @Id", conn))
            {
                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = lessonId;
                conn.Open();
                using (SqlDataReader rd = cmd.ExecuteReader())
                {
                    return rd.Read() ? MapLesson(rd) : null;
                }
            }
        }

        /// <summary>CourseID của khóa học chứa bài học (0 nếu không tồn tại).</summary>
        public int GetLessonCourseId(int lessonId)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(
                "SELECT s.CourseID FROM Lessons l INNER JOIN Sections s ON s.SectionID = l.SectionID " +
                "WHERE l.LessonID = @Id", conn))
            {
                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = lessonId;
                conn.Open();
                object result = cmd.ExecuteScalar();
                return result == null ? 0 : Convert.ToInt32(result);
            }
        }

        public int InsertLesson(Lesson l)
        {
            const string sql =
                "INSERT INTO Lessons (SectionID, LessonTitle, VideoURL, Description, DurationSeconds, SortOrder) " +
                "OUTPUT INSERTED.LessonID " +
                "VALUES (@SectionId, @Title, @Url, @Desc, @Duration, " +
                "        ISNULL((SELECT MAX(SortOrder) FROM Lessons WHERE SectionID = @SectionId), 0) + 1)";
            using (SqlConnection conn = DBConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                AddLessonParams(cmd, l);
                cmd.Parameters.Add("@SectionId", SqlDbType.Int).Value = l.SectionID;
                conn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        public bool UpdateLesson(Lesson l)
        {
            const string sql =
                "UPDATE Lessons SET LessonTitle = @Title, VideoURL = @Url, Description = @Desc, " +
                "       DurationSeconds = @Duration WHERE LessonID = @Id";
            using (SqlConnection conn = DBConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                AddLessonParams(cmd, l);
                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = l.LessonID;
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        private static void AddLessonParams(SqlCommand cmd, Lesson l)
        {
            cmd.Parameters.Add("@Title", SqlDbType.NVarChar, 200).Value = l.LessonTitle;
            cmd.Parameters.Add("@Url", SqlDbType.NVarChar, 1000).Value = l.VideoURL;
            cmd.Parameters.Add("@Desc", SqlDbType.NVarChar, -1).Value =
                string.IsNullOrEmpty(l.Description) ? (object)DBNull.Value : l.Description;
            cmd.Parameters.Add("@Duration", SqlDbType.Int).Value = l.DurationSeconds;
        }

        public bool DeleteLesson(int lessonId)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand("DELETE FROM Lessons WHERE LessonID = @Id", conn))
            {
                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = lessonId;
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool MoveLesson(int sectionId, int lessonId, bool up)
        {
            return Move(
                "SELECT LessonID FROM Lessons WHERE SectionID = @P ORDER BY SortOrder, LessonID",
                "UPDATE Lessons SET SortOrder = @Order WHERE LessonID = @Id",
                sectionId, lessonId, up);
        }

        // =====================================================================
        //  ĐỀ CƯƠNG DÀNH CHO HỌC VIÊN (kèm tiến độ)
        // =====================================================================

        /// <summary>Chương + bài học của khóa học, kèm VideoURL và tiến độ của học viên.</summary>
        public List<Section> GetLearningOutline(int courseId, int studentId)
        {
            const string sql =
                "SELECT s.SectionID, s.SectionName, s.SortOrder AS SectionOrder, " +
                "       l.LessonID, l.LessonTitle, l.VideoURL, l.Description, l.DurationSeconds, l.SortOrder AS LessonOrder, " +
                "       CAST(ISNULL(p.IsCompleted, 0) AS BIT) AS IsCompleted, " +
                "       ISNULL(p.LastPositionSeconds, 0) AS LastPos " +
                "FROM Sections s " +
                "LEFT JOIN Lessons l ON l.SectionID = s.SectionID " +
                "LEFT JOIN LessonProgress p ON p.LessonID = l.LessonID AND p.StudentID = @StudentId " +
                "WHERE s.CourseID = @CourseId " +
                "ORDER BY s.SortOrder, s.SectionID, l.SortOrder, l.LessonID";

            List<Section> result = new List<Section>();
            using (SqlConnection conn = DBConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@CourseId", SqlDbType.Int).Value = courseId;
                cmd.Parameters.Add("@StudentId", SqlDbType.Int).Value = studentId;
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
                        if (rd.IsDBNull(lessonOrdinal)) continue; // chương chưa có bài học

                        current.Lessons.Add(new Lesson
                        {
                            LessonID = rd.GetInt32(lessonOrdinal),
                            SectionID = sectionId,
                            LessonTitle = rd.GetString(rd.GetOrdinal("LessonTitle")),
                            VideoURL = rd.IsDBNull(rd.GetOrdinal("VideoURL")) ? null : rd.GetString(rd.GetOrdinal("VideoURL")),
                            Description = rd.IsDBNull(rd.GetOrdinal("Description")) ? null : rd.GetString(rd.GetOrdinal("Description")),
                            DurationSeconds = rd.GetInt32(rd.GetOrdinal("DurationSeconds")),
                            SortOrder = rd.GetInt32(rd.GetOrdinal("LessonOrder")),
                            IsCompleted = rd.GetBoolean(rd.GetOrdinal("IsCompleted")),
                            LastPositionSeconds = rd.GetInt32(rd.GetOrdinal("LastPos"))
                        });
                    }
                }
            }
            return result;
        }

        // =====================================================================
        //  SẮP XẾP LÊN / XUỐNG
        // =====================================================================

        /// <summary>
        /// Đổi vị trí một phần tử với phần tử liền kề rồi đánh lại số thứ tự 1..n
        /// trong cùng một transaction. Tên bảng nằm trong câu SQL cố định, không nhận từ người dùng.
        /// </summary>
        private static bool Move(string selectIdsSql, string updateSql, int parentId, int id, bool up)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                conn.Open();
                using (SqlTransaction tx = conn.BeginTransaction())
                {
                    List<int> ids = new List<int>();
                    using (SqlCommand cmd = new SqlCommand(selectIdsSql, conn, tx))
                    {
                        cmd.Parameters.Add("@P", SqlDbType.Int).Value = parentId;
                        using (SqlDataReader rd = cmd.ExecuteReader())
                        {
                            while (rd.Read()) ids.Add(rd.GetInt32(0));
                        }
                    }

                    int index = ids.IndexOf(id);
                    if (index < 0) return false;

                    int target = up ? index - 1 : index + 1;
                    if (target >= 0 && target < ids.Count)
                    {
                        int temp = ids[index];
                        ids[index] = ids[target];
                        ids[target] = temp;
                    }

                    for (int i = 0; i < ids.Count; i++)
                    {
                        using (SqlCommand cmd = new SqlCommand(updateSql, conn, tx))
                        {
                            cmd.Parameters.Add("@Order", SqlDbType.Int).Value = i + 1;
                            cmd.Parameters.Add("@Id", SqlDbType.Int).Value = ids[i];
                            cmd.ExecuteNonQuery();
                        }
                    }
                    tx.Commit();
                    return true;
                }
            }
        }
    }
}
