// File: DAL/ProgressDAL.cs
using System;
using System.Data;
using System.Data.SqlClient;

namespace EduOnline.DAL
{
    /// <summary>Truy cập bảng LessonProgress (tiến độ học tập).</summary>
    public class ProgressDAL
    {
        /// <summary>Lưu vị trí đang xem. Tạo dòng mới nếu chưa có; không đụng tới trạng thái hoàn thành.</summary>
        public void SavePosition(int studentId, int lessonId, int positionSeconds)
        {
            const string sql =
                "MERGE LessonProgress WITH (HOLDLOCK) AS t " +
                "USING (SELECT @StudentId AS StudentID, @LessonId AS LessonID) AS s " +
                "   ON t.StudentID = s.StudentID AND t.LessonID = s.LessonID " +
                "WHEN MATCHED THEN UPDATE SET LastPositionSeconds = @Pos, UpdatedAt = SYSUTCDATETIME() " +
                "WHEN NOT MATCHED THEN INSERT (StudentID, LessonID, LastPositionSeconds) " +
                "   VALUES (@StudentId, @LessonId, @Pos);";

            using (SqlConnection conn = DBConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@StudentId", SqlDbType.Int).Value = studentId;
                cmd.Parameters.Add("@LessonId", SqlDbType.Int).Value = lessonId;
                cmd.Parameters.Add("@Pos", SqlDbType.Int).Value = positionSeconds;
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        /// <summary>
        /// Đánh dấu hoàn thành / bỏ đánh dấu, rồi cập nhật trạng thái đăng ký (Completed khi xong 100%).
        /// positionSeconds &lt; 0 nghĩa là giữ nguyên vị trí cũ. Trả về phần trăm tiến độ khóa học.
        /// Mọi thao tác nằm trong một transaction.
        /// </summary>
        public int SetCompleted(int studentId, int lessonId, int courseId, bool completed, int positionSeconds)
        {
            const string mergeSql =
                "MERGE LessonProgress WITH (HOLDLOCK) AS t " +
                "USING (SELECT @StudentId AS StudentID, @LessonId AS LessonID) AS s " +
                "   ON t.StudentID = s.StudentID AND t.LessonID = s.LessonID " +
                "WHEN MATCHED THEN UPDATE SET IsCompleted = @Done, " +
                "   CompletedAt = CASE WHEN @Done = 1 THEN ISNULL(t.CompletedAt, SYSUTCDATETIME()) ELSE NULL END, " +
                "   LastPositionSeconds = CASE WHEN @Pos < 0 THEN t.LastPositionSeconds ELSE @Pos END, " +
                "   UpdatedAt = SYSUTCDATETIME() " +
                "WHEN NOT MATCHED THEN INSERT (StudentID, LessonID, LastPositionSeconds, IsCompleted, CompletedAt) " +
                "   VALUES (@StudentId, @LessonId, CASE WHEN @Pos < 0 THEN 0 ELSE @Pos END, @Done, " +
                "           CASE WHEN @Done = 1 THEN SYSUTCDATETIME() ELSE NULL END);";

            const string statsSql =
                "DECLARE @TotalL INT = (SELECT COUNT(*) FROM Sections s INNER JOIN Lessons l ON l.SectionID = s.SectionID " +
                "                       WHERE s.CourseID = @CourseId); " +
                "DECLARE @DoneL INT = (SELECT COUNT(*) FROM Sections s INNER JOIN Lessons l ON l.SectionID = s.SectionID " +
                "                      INNER JOIN LessonProgress p ON p.LessonID = l.LessonID " +
                "                          AND p.StudentID = @StudentId AND p.IsCompleted = 1 " +
                "                      WHERE s.CourseID = @CourseId); " +
                "UPDATE Enrollments SET Status = CASE WHEN @TotalL > 0 AND @DoneL >= @TotalL THEN 'Completed' ELSE 'Active' END " +
                "WHERE StudentID = @StudentId AND CourseID = @CourseId AND Status <> 'Cancelled'; " +
                "SELECT @TotalL, @DoneL;";

            using (SqlConnection conn = DBConnection.GetConnection())
            {
                conn.Open();
                using (SqlTransaction tx = conn.BeginTransaction())
                {
                    using (SqlCommand cmd = new SqlCommand(mergeSql, conn, tx))
                    {
                        cmd.Parameters.Add("@StudentId", SqlDbType.Int).Value = studentId;
                        cmd.Parameters.Add("@LessonId", SqlDbType.Int).Value = lessonId;
                        cmd.Parameters.Add("@Done", SqlDbType.Bit).Value = completed;
                        cmd.Parameters.Add("@Pos", SqlDbType.Int).Value = positionSeconds;
                        cmd.ExecuteNonQuery();
                    }

                    int total, done;
                    using (SqlCommand cmd = new SqlCommand(statsSql, conn, tx))
                    {
                        cmd.Parameters.Add("@StudentId", SqlDbType.Int).Value = studentId;
                        cmd.Parameters.Add("@CourseId", SqlDbType.Int).Value = courseId;
                        using (SqlDataReader rd = cmd.ExecuteReader())
                        {
                            rd.Read();
                            total = rd.GetInt32(0);
                            done = rd.GetInt32(1);
                        }
                    }
                    tx.Commit();
                    return total == 0 ? 0 : done * 100 / total;
                }
            }
        }
    }
}
