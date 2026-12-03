// File: DAL/AssignmentDAL.cs
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using EduOnline.Models;

namespace EduOnline.DAL
{
    /// <summary>Truy cập bảng Assignments và Submissions.</summary>
    public class AssignmentDAL
    {
        // =====================================================================
        //  BÀI TẬP
        // =====================================================================

        private const string AssignmentColumns =
            "a.AssignmentID, a.CourseID, a.Title, a.Description, a.DueDate, a.MaxScore, a.CreatedAt, c.CourseName, " +
            "(SELECT COUNT(*) FROM Submissions s WHERE s.AssignmentID = a.AssignmentID) AS SubmissionCount, " +
            "(SELECT COUNT(*) FROM Submissions s WHERE s.AssignmentID = a.AssignmentID AND s.GradedAt IS NULL) AS UngradedCount, ";

        private const string SelectAssignment =
            "SELECT " + AssignmentColumns +
            "0 AS MySubmissionId, CAST(NULL AS DATETIME2) AS MySubmittedAt, CAST(NULL AS DECIMAL(6,2)) AS MyScore, " +
            "CAST(NULL AS DATETIME2) AS MyGradedAt " +
            "FROM Assignments a INNER JOIN Courses c ON c.CourseID = a.CourseID ";

        private static Assignment Map(SqlDataReader rd)
        {
            return new Assignment
            {
                AssignmentID = rd.GetInt32(rd.GetOrdinal("AssignmentID")),
                CourseID = rd.GetInt32(rd.GetOrdinal("CourseID")),
                Title = rd.GetString(rd.GetOrdinal("Title")),
                Description = rd.IsDBNull(rd.GetOrdinal("Description")) ? null : rd.GetString(rd.GetOrdinal("Description")),
                DueDate = rd.IsDBNull(rd.GetOrdinal("DueDate")) ? (DateTime?)null : rd.GetDateTime(rd.GetOrdinal("DueDate")),
                MaxScore = rd.GetDecimal(rd.GetOrdinal("MaxScore")),
                CreatedAt = rd.GetDateTime(rd.GetOrdinal("CreatedAt")),
                CourseName = rd.GetString(rd.GetOrdinal("CourseName")),
                SubmissionCount = rd.GetInt32(rd.GetOrdinal("SubmissionCount")),
                UngradedCount = rd.GetInt32(rd.GetOrdinal("UngradedCount")),
                MySubmissionId = rd.GetInt32(rd.GetOrdinal("MySubmissionId")),
                MySubmittedAt = rd.IsDBNull(rd.GetOrdinal("MySubmittedAt")) ? (DateTime?)null : rd.GetDateTime(rd.GetOrdinal("MySubmittedAt")),
                MyScore = rd.IsDBNull(rd.GetOrdinal("MyScore")) ? (decimal?)null : rd.GetDecimal(rd.GetOrdinal("MyScore")),
                MyGradedAt = rd.IsDBNull(rd.GetOrdinal("MyGradedAt")) ? (DateTime?)null : rd.GetDateTime(rd.GetOrdinal("MyGradedAt"))
            };
        }

        public List<Assignment> GetByCourse(int courseId)
        {
            List<Assignment> list = new List<Assignment>();
            using (SqlConnection conn = DBConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(
                SelectAssignment + "WHERE a.CourseID = @C ORDER BY a.CreatedAt DESC, a.AssignmentID DESC", conn))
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

        public Assignment GetById(int assignmentId)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(SelectAssignment + "WHERE a.AssignmentID = @Id", conn))
            {
                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = assignmentId;
                conn.Open();
                using (SqlDataReader rd = cmd.ExecuteReader())
                {
                    return rd.Read() ? Map(rd) : null;
                }
            }
        }

        public int Insert(Assignment a)
        {
            const string sql =
                "INSERT INTO Assignments (CourseID, Title, Description, DueDate, MaxScore) OUTPUT INSERTED.AssignmentID " +
                "VALUES (@C, @Title, @Desc, @Due, @Max)";
            using (SqlConnection conn = DBConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                AddParams(cmd, a);
                cmd.Parameters.Add("@C", SqlDbType.Int).Value = a.CourseID;
                conn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        public bool Update(Assignment a)
        {
            const string sql =
                "UPDATE Assignments SET Title = @Title, Description = @Desc, DueDate = @Due, MaxScore = @Max " +
                "WHERE AssignmentID = @Id";
            using (SqlConnection conn = DBConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                AddParams(cmd, a);
                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = a.AssignmentID;
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        private static void AddParams(SqlCommand cmd, Assignment a)
        {
            cmd.Parameters.Add("@Title", SqlDbType.NVarChar, 200).Value = a.Title;
            cmd.Parameters.Add("@Desc", SqlDbType.NVarChar, -1).Value =
                string.IsNullOrEmpty(a.Description) ? (object)DBNull.Value : a.Description;
            cmd.Parameters.Add("@Due", SqlDbType.DateTime2).Value =
                a.DueDate.HasValue ? (object)a.DueDate.Value : DBNull.Value;
            SqlParameter max = cmd.Parameters.Add("@Max", SqlDbType.Decimal);
            max.Precision = 6; max.Scale = 2; max.Value = a.MaxScore;
        }

        /// <summary>Xóa bài tập. Nếu đã có bài nộp, SQL báo lỗi 547 (xử lý ở BLL).</summary>
        public bool Delete(int assignmentId)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand("DELETE FROM Assignments WHERE AssignmentID = @Id", conn))
            {
                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = assignmentId;
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        /// <summary>Bài tập của các khóa học (Published) mà học viên đã đăng ký, kèm bài nộp của chính học viên.</summary>
        public List<Assignment> GetForStudent(int studentId, int courseId)
        {
            string sql =
                "SELECT " + AssignmentColumns +
                "ISNULL(sub.SubmissionID, 0) AS MySubmissionId, sub.SubmittedAt AS MySubmittedAt, " +
                "sub.Score AS MyScore, sub.GradedAt AS MyGradedAt " +
                "FROM Assignments a " +
                "INNER JOIN Courses c ON c.CourseID = a.CourseID " +
                "INNER JOIN Enrollments e ON e.CourseID = a.CourseID AND e.StudentID = @S AND e.Status <> 'Cancelled' " +
                "LEFT JOIN Submissions sub ON sub.AssignmentID = a.AssignmentID AND sub.StudentID = @S " +
                "WHERE c.Status = 'Published' " +
                (courseId > 0 ? "AND a.CourseID = @C " : "") +
                "ORDER BY CASE WHEN a.DueDate IS NULL THEN 1 ELSE 0 END, a.DueDate, a.AssignmentID";

            List<Assignment> list = new List<Assignment>();
            using (SqlConnection conn = DBConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@S", SqlDbType.Int).Value = studentId;
                if (courseId > 0) cmd.Parameters.Add("@C", SqlDbType.Int).Value = courseId;
                conn.Open();
                using (SqlDataReader rd = cmd.ExecuteReader())
                {
                    while (rd.Read()) list.Add(Map(rd));
                }
            }
            return list;
        }

        // =====================================================================
        //  BÀI NỘP
        // =====================================================================

        private const string SelectSubmission =
            "SELECT s.SubmissionID, s.AssignmentID, s.StudentID, s.Content, s.FileURL, s.SubmittedAt, s.Score, " +
            "       s.Feedback, s.GradedAt, s.GradedBy, u.FullName AS StudentName, u.Email AS StudentEmail, " +
            "       a.Title AS AssignmentTitle, a.MaxScore, a.DueDate, a.CourseID, c.InstructorID " +
            "FROM Submissions s " +
            "INNER JOIN Assignments a ON a.AssignmentID = s.AssignmentID " +
            "INNER JOIN Courses c ON c.CourseID = a.CourseID " +
            "INNER JOIN Users u ON u.UserID = s.StudentID ";

        private static Submission MapSubmission(SqlDataReader rd)
        {
            return new Submission
            {
                SubmissionID = rd.GetInt32(rd.GetOrdinal("SubmissionID")),
                AssignmentID = rd.GetInt32(rd.GetOrdinal("AssignmentID")),
                StudentID = rd.GetInt32(rd.GetOrdinal("StudentID")),
                Content = rd.IsDBNull(rd.GetOrdinal("Content")) ? null : rd.GetString(rd.GetOrdinal("Content")),
                FileURL = rd.IsDBNull(rd.GetOrdinal("FileURL")) ? null : rd.GetString(rd.GetOrdinal("FileURL")),
                SubmittedAt = rd.GetDateTime(rd.GetOrdinal("SubmittedAt")),
                Score = rd.IsDBNull(rd.GetOrdinal("Score")) ? (decimal?)null : rd.GetDecimal(rd.GetOrdinal("Score")),
                Feedback = rd.IsDBNull(rd.GetOrdinal("Feedback")) ? null : rd.GetString(rd.GetOrdinal("Feedback")),
                GradedAt = rd.IsDBNull(rd.GetOrdinal("GradedAt")) ? (DateTime?)null : rd.GetDateTime(rd.GetOrdinal("GradedAt")),
                GradedBy = rd.IsDBNull(rd.GetOrdinal("GradedBy")) ? (int?)null : rd.GetInt32(rd.GetOrdinal("GradedBy")),
                StudentName = rd.GetString(rd.GetOrdinal("StudentName")),
                StudentEmail = rd.GetString(rd.GetOrdinal("StudentEmail")),
                AssignmentTitle = rd.GetString(rd.GetOrdinal("AssignmentTitle")),
                MaxScore = rd.GetDecimal(rd.GetOrdinal("MaxScore")),
                DueDate = rd.IsDBNull(rd.GetOrdinal("DueDate")) ? (DateTime?)null : rd.GetDateTime(rd.GetOrdinal("DueDate")),
                CourseID = rd.GetInt32(rd.GetOrdinal("CourseID")),
                InstructorID = rd.GetInt32(rd.GetOrdinal("InstructorID"))
            };
        }

        public Submission GetSubmission(int assignmentId, int studentId)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(
                SelectSubmission + "WHERE s.AssignmentID = @A AND s.StudentID = @S", conn))
            {
                cmd.Parameters.Add("@A", SqlDbType.Int).Value = assignmentId;
                cmd.Parameters.Add("@S", SqlDbType.Int).Value = studentId;
                conn.Open();
                using (SqlDataReader rd = cmd.ExecuteReader())
                {
                    return rd.Read() ? MapSubmission(rd) : null;
                }
            }
        }

        public Submission GetSubmissionById(int submissionId)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(SelectSubmission + "WHERE s.SubmissionID = @Id", conn))
            {
                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = submissionId;
                conn.Open();
                using (SqlDataReader rd = cmd.ExecuteReader())
                {
                    return rd.Read() ? MapSubmission(rd) : null;
                }
            }
        }

        /// <summary>Danh sách bài nộp của một bài tập (giảng viên chấm). onlyUngraded = chỉ bài chưa chấm.</summary>
        public List<Submission> GetSubmissions(int assignmentId, bool onlyUngraded)
        {
            List<Submission> list = new List<Submission>();
            using (SqlConnection conn = DBConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(
                SelectSubmission + "WHERE s.AssignmentID = @A " + (onlyUngraded ? "AND s.GradedAt IS NULL " : "") +
                "ORDER BY CASE WHEN s.GradedAt IS NULL THEN 0 ELSE 1 END, s.SubmittedAt", conn))
            {
                cmd.Parameters.Add("@A", SqlDbType.Int).Value = assignmentId;
                conn.Open();
                using (SqlDataReader rd = cmd.ExecuteReader())
                {
                    while (rd.Read()) list.Add(MapSubmission(rd));
                }
            }
            return list;
        }

        /// <summary>Nộp bài lần đầu. Vi phạm UNIQUE(AssignmentID, StudentID) sẽ báo lỗi 2627 (xử lý ở BLL).</summary>
        public int InsertSubmission(int assignmentId, int studentId, string content, string fileUrl)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(
                "INSERT INTO Submissions (AssignmentID, StudentID, Content, FileURL) OUTPUT INSERTED.SubmissionID " +
                "VALUES (@A, @S, @Content, @File)", conn))
            {
                AddSubmissionParams(cmd, content, fileUrl);
                cmd.Parameters.Add("@A", SqlDbType.Int).Value = assignmentId;
                cmd.Parameters.Add("@S", SqlDbType.Int).Value = studentId;
                conn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        /// <summary>Nộp lại: chỉ được sửa khi bài chưa được chấm (GradedAt IS NULL). Trả về số dòng cập nhật.</summary>
        public int UpdateSubmission(int assignmentId, int studentId, string content, string fileUrl)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(
                "UPDATE Submissions SET Content = @Content, FileURL = @File, SubmittedAt = SYSUTCDATETIME() " +
                "WHERE AssignmentID = @A AND StudentID = @S AND GradedAt IS NULL", conn))
            {
                AddSubmissionParams(cmd, content, fileUrl);
                cmd.Parameters.Add("@A", SqlDbType.Int).Value = assignmentId;
                cmd.Parameters.Add("@S", SqlDbType.Int).Value = studentId;
                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        private static void AddSubmissionParams(SqlCommand cmd, string content, string fileUrl)
        {
            cmd.Parameters.Add("@Content", SqlDbType.NVarChar, -1).Value =
                string.IsNullOrEmpty(content) ? (object)DBNull.Value : content;
            cmd.Parameters.Add("@File", SqlDbType.NVarChar, 1000).Value =
                string.IsNullOrEmpty(fileUrl) ? (object)DBNull.Value : fileUrl;
        }

        public bool Grade(int submissionId, decimal score, string feedback, int graderId)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(
                "UPDATE Submissions SET Score = @Score, Feedback = @Feedback, GradedAt = SYSUTCDATETIME(), GradedBy = @By " +
                "WHERE SubmissionID = @Id", conn))
            {
                SqlParameter sc = cmd.Parameters.Add("@Score", SqlDbType.Decimal);
                sc.Precision = 6; sc.Scale = 2; sc.Value = score;
                cmd.Parameters.Add("@Feedback", SqlDbType.NVarChar, -1).Value =
                    string.IsNullOrEmpty(feedback) ? (object)DBNull.Value : feedback;
                cmd.Parameters.Add("@By", SqlDbType.Int).Value = graderId;
                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = submissionId;
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}
