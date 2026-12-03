// File: DAL/DashboardDAL.cs
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using EduOnline.Models;

namespace EduOnline.DAL
{
    /// <summary>Các truy vấn thống kê cho dashboard của Admin và Giảng viên (toàn bộ từ database).</summary>
    public class DashboardDAL
    {
        // =====================================================================
        //  ADMIN
        // =====================================================================

        public AdminStats GetAdminStats()
        {
            AdminStats s = new AdminStats();
            DateTime from = new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 1).AddMonths(-5);

            using (SqlConnection conn = DBConnection.GetConnection())
            {
                conn.Open();

                const string kpiSql =
                    "SELECT " +
                    " (SELECT COUNT(*) FROM Users), " +
                    " (SELECT COUNT(*) FROM Users u INNER JOIN Roles r ON r.RoleID = u.RoleID WHERE r.RoleName = 'Student'), " +
                    " (SELECT COUNT(*) FROM Users u INNER JOIN Roles r ON r.RoleID = u.RoleID WHERE r.RoleName = 'Instructor'), " +
                    " (SELECT COUNT(*) FROM Courses), " +
                    " (SELECT COUNT(*) FROM Courses WHERE Status = 'Pending'), " +
                    " (SELECT COUNT(*) FROM Courses WHERE Status = 'Published'), " +
                    " (SELECT COUNT(*) FROM Enrollments WHERE Status <> 'Cancelled'), " +
                    " (SELECT COUNT(*) FROM Reviews)";
                using (SqlCommand cmd = new SqlCommand(kpiSql, conn))
                using (SqlDataReader rd = cmd.ExecuteReader())
                {
                    rd.Read();
                    s.TotalUsers = rd.GetInt32(0);
                    s.StudentCount = rd.GetInt32(1);
                    s.InstructorCount = rd.GetInt32(2);
                    s.TotalCourses = rd.GetInt32(3);
                    s.PendingCourses = rd.GetInt32(4);
                    s.PublishedCourses = rd.GetInt32(5);
                    s.EnrollmentCount = rd.GetInt32(6);
                    s.ReviewCount = rd.GetInt32(7);
                }

                s.EnrollmentsByMonth = MonthSeries(conn, from,
                    "SELECT YEAR(EnrollDate), MONTH(EnrollDate), COUNT(*) FROM Enrollments " +
                    "WHERE EnrollDate >= @From AND Status <> 'Cancelled' GROUP BY YEAR(EnrollDate), MONTH(EnrollDate)");

                s.NewUsersByMonth = MonthSeries(conn, from,
                    "SELECT YEAR(CreatedAt), MONTH(CreatedAt), COUNT(*) FROM Users " +
                    "WHERE CreatedAt >= @From GROUP BY YEAR(CreatedAt), MONTH(CreatedAt)");

                s.CoursesByStatus = ReadPairs(conn,
                    "SELECT Status, COUNT(*) FROM Courses GROUP BY Status ORDER BY Status", null, 0);

                s.TopCourses = ReadPairs(conn,
                    "SELECT TOP 5 c.CourseName, COUNT(e.EnrollmentID) AS Cnt FROM Courses c " +
                    "LEFT JOIN Enrollments e ON e.CourseID = c.CourseID AND e.Status <> 'Cancelled' " +
                    "WHERE c.Status = 'Published' GROUP BY c.CourseID, c.CourseName " +
                    "ORDER BY Cnt DESC, c.CourseName", null, 0);
            }
            return s;
        }

        /// <summary>Số liệu 6 tháng gần nhất; tháng không có dữ liệu được điền 0.</summary>
        private static List<NamedValue> MonthSeries(SqlConnection conn, DateTime from, string sql)
        {
            Dictionary<string, decimal> found = new Dictionary<string, decimal>();
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@From", SqlDbType.DateTime2).Value = from;
                using (SqlDataReader rd = cmd.ExecuteReader())
                {
                    while (rd.Read())
                        found[rd.GetInt32(0) + "-" + rd.GetInt32(1)] = rd.GetInt32(2);
                }
            }

            List<NamedValue> result = new List<NamedValue>();
            for (int i = 0; i < 6; i++)
            {
                DateTime m = from.AddMonths(i);
                decimal value;
                found.TryGetValue(m.Year + "-" + m.Month, out value);
                result.Add(new NamedValue { Name = m.ToString("MM/yyyy"), Value = value });
            }
            return result;
        }

        /// <summary>Đọc danh sách (chuỗi, số) từ truy vấn; instructorId &gt; 0 sẽ gán tham số @I.</summary>
        private static List<NamedValue> ReadPairs(SqlConnection conn, string sql, string paramName, int paramValue)
        {
            List<NamedValue> list = new List<NamedValue>();
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                if (paramName != null) cmd.Parameters.Add(paramName, SqlDbType.Int).Value = paramValue;
                using (SqlDataReader rd = cmd.ExecuteReader())
                {
                    while (rd.Read())
                    {
                        list.Add(new NamedValue
                        {
                            Name = rd.GetString(0),
                            Value = rd.IsDBNull(1) ? 0 : Convert.ToDecimal(rd.GetValue(1))
                        });
                    }
                }
            }
            return list;
        }

        // =====================================================================
        //  GIẢNG VIÊN
        // =====================================================================

        public InstructorStats GetInstructorStats(int instructorId)
        {
            InstructorStats s = new InstructorStats();
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                conn.Open();

                const string kpiSql =
                    "SELECT " +
                    " (SELECT COUNT(*) FROM Courses WHERE InstructorID = @I), " +
                    " (SELECT COUNT(*) FROM Courses WHERE InstructorID = @I AND Status = 'Published'), " +
                    " (SELECT COUNT(DISTINCT e.StudentID) FROM Enrollments e INNER JOIN Courses c ON c.CourseID = e.CourseID " +
                    "    WHERE c.InstructorID = @I AND e.Status <> 'Cancelled'), " +
                    " (SELECT COUNT(*) FROM Submissions sb INNER JOIN Assignments a ON a.AssignmentID = sb.AssignmentID " +
                    "    INNER JOIN Courses c ON c.CourseID = a.CourseID WHERE c.InstructorID = @I AND sb.GradedAt IS NULL), " +
                    " (SELECT AVG(CASE WHEN t.TotalPoints > 0 THEN t.Score * 100 / t.TotalPoints ELSE 0 END) " +
                    "    FROM QuizAttempts t INNER JOIN Quizzes q ON q.QuizID = t.QuizID " +
                    "    INNER JOIN Courses c ON c.CourseID = q.CourseID " +
                    "    WHERE c.InstructorID = @I AND t.Status = 'Submitted')";
                using (SqlCommand cmd = new SqlCommand(kpiSql, conn))
                {
                    cmd.Parameters.Add("@I", SqlDbType.Int).Value = instructorId;
                    using (SqlDataReader rd = cmd.ExecuteReader())
                    {
                        rd.Read();
                        s.TotalCourses = rd.GetInt32(0);
                        s.PublishedCourses = rd.GetInt32(1);
                        s.StudentCount = rd.GetInt32(2);
                        s.UngradedCount = rd.GetInt32(3);
                        s.AvgQuizPercent = rd.IsDBNull(4) ? (decimal?)null : Convert.ToDecimal(rd.GetValue(4));
                    }
                }

                s.StudentsPerCourse = ReadPairs(conn,
                    "SELECT c.CourseName, COUNT(e.EnrollmentID) FROM Courses c " +
                    "LEFT JOIN Enrollments e ON e.CourseID = c.CourseID AND e.Status <> 'Cancelled' " +
                    "WHERE c.InstructorID = @I GROUP BY c.CourseID, c.CourseName ORDER BY c.CourseName", "@I", instructorId);

                s.QuizAverages = ReadPairs(conn,
                    "SELECT q.QuizName, AVG(CASE WHEN t.TotalPoints > 0 THEN t.Score * 100 / t.TotalPoints ELSE 0 END) " +
                    "FROM Quizzes q INNER JOIN Courses c ON c.CourseID = q.CourseID " +
                    "INNER JOIN QuizAttempts t ON t.QuizID = q.QuizID AND t.Status = 'Submitted' " +
                    "WHERE c.InstructorID = @I GROUP BY q.QuizID, q.QuizName ORDER BY q.QuizName", "@I", instructorId);

                s.RecentUngraded = new List<Submission>();
                using (SqlCommand cmd = new SqlCommand(
                    "SELECT TOP 5 sb.SubmissionID, sb.AssignmentID, sb.SubmittedAt, u.FullName, a.Title " +
                    "FROM Submissions sb INNER JOIN Assignments a ON a.AssignmentID = sb.AssignmentID " +
                    "INNER JOIN Courses c ON c.CourseID = a.CourseID INNER JOIN Users u ON u.UserID = sb.StudentID " +
                    "WHERE c.InstructorID = @I AND sb.GradedAt IS NULL ORDER BY sb.SubmittedAt", conn))
                {
                    cmd.Parameters.Add("@I", SqlDbType.Int).Value = instructorId;
                    using (SqlDataReader rd = cmd.ExecuteReader())
                    {
                        while (rd.Read())
                        {
                            s.RecentUngraded.Add(new Submission
                            {
                                SubmissionID = rd.GetInt32(0),
                                AssignmentID = rd.GetInt32(1),
                                SubmittedAt = rd.GetDateTime(2),
                                StudentName = rd.GetString(3),
                                AssignmentTitle = rd.GetString(4)
                            });
                        }
                    }
                }
            }
            return s;
        }

        /// <summary>Học viên đăng ký các khóa học của giảng viên, kèm tiến độ. courseId = 0: tất cả khóa.</summary>
        public List<StudentProgressRow> GetInstructorStudents(int instructorId, int courseId)
        {
            string sql =
                "SELECT u.UserID, u.FullName, u.Email, c.CourseID, c.CourseName, e.EnrollDate, e.Status, " +
                "  (SELECT COUNT(*) FROM Sections s INNER JOIN Lessons l ON l.SectionID = s.SectionID " +
                "     WHERE s.CourseID = c.CourseID) AS TotalLessons, " +
                "  (SELECT COUNT(*) FROM Sections s INNER JOIN Lessons l ON l.SectionID = s.SectionID " +
                "     INNER JOIN LessonProgress p ON p.LessonID = l.LessonID AND p.StudentID = e.StudentID AND p.IsCompleted = 1 " +
                "     WHERE s.CourseID = c.CourseID) AS DoneLessons, " +
                "  (SELECT AVG(CASE WHEN t.TotalPoints > 0 THEN t.Score * 100 / t.TotalPoints ELSE 0 END) " +
                "     FROM QuizAttempts t INNER JOIN Quizzes q ON q.QuizID = t.QuizID " +
                "     WHERE q.CourseID = c.CourseID AND t.StudentID = e.StudentID AND t.Status = 'Submitted') AS AvgQuiz " +
                "FROM Enrollments e " +
                "INNER JOIN Courses c ON c.CourseID = e.CourseID " +
                "INNER JOIN Users u ON u.UserID = e.StudentID " +
                "WHERE c.InstructorID = @I AND e.Status <> 'Cancelled' " +
                (courseId > 0 ? "AND c.CourseID = @C " : "") +
                "ORDER BY c.CourseName, u.FullName";

            List<StudentProgressRow> list = new List<StudentProgressRow>();
            using (SqlConnection conn = DBConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@I", SqlDbType.Int).Value = instructorId;
                if (courseId > 0) cmd.Parameters.Add("@C", SqlDbType.Int).Value = courseId;
                conn.Open();
                using (SqlDataReader rd = cmd.ExecuteReader())
                {
                    while (rd.Read())
                    {
                        list.Add(new StudentProgressRow
                        {
                            StudentID = rd.GetInt32(0),
                            StudentName = rd.GetString(1),
                            StudentEmail = rd.GetString(2),
                            CourseID = rd.GetInt32(3),
                            CourseName = rd.GetString(4),
                            EnrollDate = rd.GetDateTime(5),
                            EnrollStatus = rd.GetString(6),
                            TotalLessons = rd.GetInt32(7),
                            CompletedLessons = rd.GetInt32(8),
                            AvgQuizPercent = rd.IsDBNull(9) ? (decimal?)null : Convert.ToDecimal(rd.GetValue(9))
                        });
                    }
                }
            }
            return list;
        }
    }
}
