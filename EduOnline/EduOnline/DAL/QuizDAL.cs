// File: DAL/QuizDAL.cs
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using EduOnline.Models;

namespace EduOnline.DAL
{
    public enum SubmitOutcome
    {
        Submitted,
        TimedOut,
        NotInProgress
    }

    /// <summary>Truy cập Quizzes, Questions, Answers, QuizAttempts, AttemptDetails.</summary>
    public class QuizDAL
    {
        private const int GraceSeconds = 30; // dung sai mạng khi nộp bài sát giờ

        // =====================================================================
        //  BÀI KIỂM TRA (giảng viên)
        // =====================================================================

        private const string QuizColumns =
            "q.QuizID, q.CourseID, q.QuizName, q.Description, q.DurationMinutes, q.PassingScore, q.MaxAttempts, " +
            "q.IsPublished, q.CreatedAt, c.CourseName, " +
            "(SELECT COUNT(*) FROM Questions x WHERE x.QuizID = q.QuizID) AS QuestionCount, " +
            "(SELECT ISNULL(SUM(x.Points), 0) FROM Questions x WHERE x.QuizID = q.QuizID) AS TotalPoints, ";

        private const string SelectQuiz =
            "SELECT " + QuizColumns +
            "(SELECT COUNT(*) FROM QuizAttempts a WHERE a.QuizID = q.QuizID) AS AttemptCount, " +
            "0 AS InProgressAttemptId, 0 AS LastAttemptId, CAST(NULL AS DECIMAL(9,2)) AS BestPercent " +
            "FROM Quizzes q INNER JOIN Courses c ON c.CourseID = q.CourseID ";

        private static Quiz MapQuiz(SqlDataReader rd)
        {
            return new Quiz
            {
                QuizID = rd.GetInt32(rd.GetOrdinal("QuizID")),
                CourseID = rd.GetInt32(rd.GetOrdinal("CourseID")),
                QuizName = rd.GetString(rd.GetOrdinal("QuizName")),
                Description = rd.IsDBNull(rd.GetOrdinal("Description")) ? null : rd.GetString(rd.GetOrdinal("Description")),
                DurationMinutes = rd.GetInt32(rd.GetOrdinal("DurationMinutes")),
                PassingScore = rd.GetDecimal(rd.GetOrdinal("PassingScore")),
                MaxAttempts = rd.GetInt32(rd.GetOrdinal("MaxAttempts")),
                IsPublished = rd.GetBoolean(rd.GetOrdinal("IsPublished")),
                CreatedAt = rd.GetDateTime(rd.GetOrdinal("CreatedAt")),
                CourseName = rd.GetString(rd.GetOrdinal("CourseName")),
                QuestionCount = rd.GetInt32(rd.GetOrdinal("QuestionCount")),
                TotalPoints = rd.GetDecimal(rd.GetOrdinal("TotalPoints")),
                AttemptCount = rd.GetInt32(rd.GetOrdinal("AttemptCount")),
                InProgressAttemptId = rd.GetInt32(rd.GetOrdinal("InProgressAttemptId")),
                LastAttemptId = rd.GetInt32(rd.GetOrdinal("LastAttemptId")),
                BestPercent = rd.IsDBNull(rd.GetOrdinal("BestPercent")) ? (decimal?)null : rd.GetDecimal(rd.GetOrdinal("BestPercent"))
            };
        }

        public List<Quiz> GetByCourse(int courseId)
        {
            List<Quiz> list = new List<Quiz>();
            using (SqlConnection conn = DBConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(
                SelectQuiz + "WHERE q.CourseID = @CourseId ORDER BY q.CreatedAt DESC, q.QuizID DESC", conn))
            {
                cmd.Parameters.Add("@CourseId", SqlDbType.Int).Value = courseId;
                conn.Open();
                using (SqlDataReader rd = cmd.ExecuteReader())
                {
                    while (rd.Read()) list.Add(MapQuiz(rd));
                }
            }
            return list;
        }

        public Quiz GetById(int quizId)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(SelectQuiz + "WHERE q.QuizID = @Id", conn))
            {
                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = quizId;
                conn.Open();
                using (SqlDataReader rd = cmd.ExecuteReader())
                {
                    return rd.Read() ? MapQuiz(rd) : null;
                }
            }
        }

        public int Insert(Quiz q)
        {
            const string sql =
                "INSERT INTO Quizzes (CourseID, QuizName, Description, DurationMinutes, PassingScore, MaxAttempts, IsPublished) " +
                "OUTPUT INSERTED.QuizID VALUES (@CourseId, @Name, @Desc, @Duration, @Pass, @Max, 0)";
            using (SqlConnection conn = DBConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                AddQuizParams(cmd, q);
                cmd.Parameters.Add("@CourseId", SqlDbType.Int).Value = q.CourseID;
                conn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        public bool Update(Quiz q)
        {
            const string sql =
                "UPDATE Quizzes SET QuizName = @Name, Description = @Desc, DurationMinutes = @Duration, " +
                "PassingScore = @Pass, MaxAttempts = @Max WHERE QuizID = @Id";
            using (SqlConnection conn = DBConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                AddQuizParams(cmd, q);
                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = q.QuizID;
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        private static void AddQuizParams(SqlCommand cmd, Quiz q)
        {
            cmd.Parameters.Add("@Name", SqlDbType.NVarChar, 200).Value = q.QuizName;
            cmd.Parameters.Add("@Desc", SqlDbType.NVarChar, 1000).Value =
                string.IsNullOrEmpty(q.Description) ? (object)DBNull.Value : q.Description;
            cmd.Parameters.Add("@Duration", SqlDbType.Int).Value = q.DurationMinutes;
            SqlParameter pass = cmd.Parameters.Add("@Pass", SqlDbType.Decimal);
            pass.Precision = 5; pass.Scale = 2; pass.Value = q.PassingScore;
            cmd.Parameters.Add("@Max", SqlDbType.Int).Value = q.MaxAttempts;
        }

        public bool SetPublished(int quizId, bool published)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(
                "UPDATE Quizzes SET IsPublished = @P WHERE QuizID = @Id", conn))
            {
                cmd.Parameters.Add("@P", SqlDbType.Bit).Value = published;
                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = quizId;
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        /// <summary>Xóa bài kiểm tra (câu hỏi, đáp án xóa theo). Nếu đã có lượt làm, SQL báo lỗi 547.</summary>
        public bool Delete(int quizId)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand("DELETE FROM Quizzes WHERE QuizID = @Id", conn))
            {
                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = quizId;
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool HasAttempts(int quizId)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(
                "SELECT COUNT(1) FROM QuizAttempts WHERE QuizID = @Id", conn))
            {
                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = quizId;
                conn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        /// <summary>Số câu hỏi chưa hợp lệ: ít hơn 2 đáp án hoặc chưa có đáp án đúng.</summary>
        public int CountInvalidQuestions(int quizId)
        {
            const string sql =
                "SELECT COUNT(*) FROM Questions q WHERE q.QuizID = @Id AND (" +
                "  (SELECT COUNT(*) FROM Answers a WHERE a.QuestionID = q.QuestionID) < 2 OR " +
                "  NOT EXISTS (SELECT 1 FROM Answers a WHERE a.QuestionID = q.QuestionID AND a.IsCorrect = 1))";
            using (SqlConnection conn = DBConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = quizId;
                conn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        // =====================================================================
        //  CÂU HỎI VÀ ĐÁP ÁN
        // =====================================================================

        /// <summary>Câu hỏi kèm đáp án. includeCorrect = false thì KHÔNG đọc cột IsCorrect từ database.</summary>
        public List<Question> GetQuestions(int quizId, bool includeCorrect)
        {
            string sql =
                "SELECT q.QuestionID, q.QuizID, q.QuestionContent, q.Points, q.SortOrder, " +
                "       a.AnswerID, a.AnswerContent, " +
                (includeCorrect ? "a.IsCorrect " : "CAST(0 AS BIT) AS IsCorrect ") +
                "FROM Questions q LEFT JOIN Answers a ON a.QuestionID = q.QuestionID " +
                "WHERE q.QuizID = @QuizId ORDER BY q.SortOrder, q.QuestionID, a.AnswerID";

            List<Question> list = new List<Question>();
            using (SqlConnection conn = DBConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@QuizId", SqlDbType.Int).Value = quizId;
                conn.Open();
                using (SqlDataReader rd = cmd.ExecuteReader())
                {
                    Question current = null;
                    while (rd.Read())
                    {
                        int qid = rd.GetInt32(rd.GetOrdinal("QuestionID"));
                        if (current == null || current.QuestionID != qid)
                        {
                            current = new Question
                            {
                                QuestionID = qid,
                                QuizID = quizId,
                                QuestionContent = rd.GetString(rd.GetOrdinal("QuestionContent")),
                                Points = rd.GetDecimal(rd.GetOrdinal("Points")),
                                SortOrder = rd.GetInt32(rd.GetOrdinal("SortOrder"))
                            };
                            list.Add(current);
                        }
                        int aOrd = rd.GetOrdinal("AnswerID");
                        if (!rd.IsDBNull(aOrd))
                        {
                            current.Answers.Add(new Answer
                            {
                                AnswerID = rd.GetInt32(aOrd),
                                QuestionID = qid,
                                AnswerContent = rd.GetString(rd.GetOrdinal("AnswerContent")),
                                IsCorrect = rd.GetBoolean(rd.GetOrdinal("IsCorrect"))
                            });
                        }
                    }
                }
            }
            return list;
        }

        /// <summary>QuizID của câu hỏi (0 nếu không tồn tại).</summary>
        public int GetQuestionQuizId(int questionId)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(
                "SELECT QuizID FROM Questions WHERE QuestionID = @Id", conn))
            {
                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = questionId;
                conn.Open();
                object r = cmd.ExecuteScalar();
                return r == null ? 0 : Convert.ToInt32(r);
            }
        }

        /// <summary>
        /// Thêm (questionId = 0) hoặc sửa câu hỏi cùng toàn bộ đáp án trong một transaction.
        /// correctIndex là vị trí (từ 0) của đáp án đúng trong danh sách answers.
        /// </summary>
        public int SaveQuestion(int quizId, int questionId, string content, decimal points,
                                List<string> answers, int correctIndex)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                conn.Open();
                using (SqlTransaction tx = conn.BeginTransaction())
                {
                    if (questionId == 0)
                    {
                        using (SqlCommand cmd = new SqlCommand(
                            "INSERT INTO Questions (QuizID, QuestionContent, Points, SortOrder) OUTPUT INSERTED.QuestionID " +
                            "VALUES (@QuizId, @Content, @Points, " +
                            "ISNULL((SELECT MAX(SortOrder) FROM Questions WHERE QuizID = @QuizId), 0) + 1)", conn, tx))
                        {
                            cmd.Parameters.Add("@QuizId", SqlDbType.Int).Value = quizId;
                            cmd.Parameters.Add("@Content", SqlDbType.NVarChar, -1).Value = content;
                            AddPoints(cmd, points);
                            questionId = Convert.ToInt32(cmd.ExecuteScalar());
                        }
                    }
                    else
                    {
                        using (SqlCommand cmd = new SqlCommand(
                            "UPDATE Questions SET QuestionContent = @Content, Points = @Points " +
                            "WHERE QuestionID = @Id AND QuizID = @QuizId", conn, tx))
                        {
                            cmd.Parameters.Add("@Content", SqlDbType.NVarChar, -1).Value = content;
                            AddPoints(cmd, points);
                            cmd.Parameters.Add("@Id", SqlDbType.Int).Value = questionId;
                            cmd.Parameters.Add("@QuizId", SqlDbType.Int).Value = quizId;
                            if (cmd.ExecuteNonQuery() == 0) return 0;
                        }
                        // Xóa đáp án cũ rồi tạo lại (an toàn vì câu hỏi chỉ sửa được khi chưa có lượt làm)
                        using (SqlCommand cmd = new SqlCommand("DELETE FROM Answers WHERE QuestionID = @Id", conn, tx))
                        {
                            cmd.Parameters.Add("@Id", SqlDbType.Int).Value = questionId;
                            cmd.ExecuteNonQuery();
                        }
                    }

                    for (int i = 0; i < answers.Count; i++)
                    {
                        using (SqlCommand cmd = new SqlCommand(
                            "INSERT INTO Answers (QuestionID, AnswerContent, IsCorrect) VALUES (@QuestionId, @Text, @Correct)", conn, tx))
                        {
                            cmd.Parameters.Add("@QuestionId", SqlDbType.Int).Value = questionId;
                            cmd.Parameters.Add("@Text", SqlDbType.NVarChar, 1000).Value = answers[i];
                            cmd.Parameters.Add("@Correct", SqlDbType.Bit).Value = (i == correctIndex);
                            cmd.ExecuteNonQuery();
                        }
                    }
                    tx.Commit();
                    return questionId;
                }
            }
        }

        private static void AddPoints(SqlCommand cmd, decimal points)
        {
            SqlParameter p = cmd.Parameters.Add("@Points", SqlDbType.Decimal);
            p.Precision = 6; p.Scale = 2; p.Value = points;
        }

        public bool DeleteQuestion(int questionId)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand("DELETE FROM Questions WHERE QuestionID = @Id", conn))
            {
                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = questionId;
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool MoveQuestion(int quizId, int questionId, bool up)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                conn.Open();
                using (SqlTransaction tx = conn.BeginTransaction())
                {
                    List<int> ids = new List<int>();
                    using (SqlCommand cmd = new SqlCommand(
                        "SELECT QuestionID FROM Questions WHERE QuizID = @P ORDER BY SortOrder, QuestionID", conn, tx))
                    {
                        cmd.Parameters.Add("@P", SqlDbType.Int).Value = quizId;
                        using (SqlDataReader rd = cmd.ExecuteReader())
                        {
                            while (rd.Read()) ids.Add(rd.GetInt32(0));
                        }
                    }
                    int index = ids.IndexOf(questionId);
                    if (index < 0) return false;
                    int target = up ? index - 1 : index + 1;
                    if (target >= 0 && target < ids.Count)
                    {
                        int t = ids[index]; ids[index] = ids[target]; ids[target] = t;
                    }
                    for (int i = 0; i < ids.Count; i++)
                    {
                        using (SqlCommand cmd = new SqlCommand(
                            "UPDATE Questions SET SortOrder = @O WHERE QuestionID = @Id", conn, tx))
                        {
                            cmd.Parameters.Add("@O", SqlDbType.Int).Value = i + 1;
                            cmd.Parameters.Add("@Id", SqlDbType.Int).Value = ids[i];
                            cmd.ExecuteNonQuery();
                        }
                    }
                    tx.Commit();
                    return true;
                }
            }
        }

        // =====================================================================
        //  HỌC VIÊN: DANH SÁCH BÀI KIỂM TRA
        // =====================================================================

        /// <summary>Bài kiểm tra đã xuất bản của các khóa học (Published) mà học viên đã đăng ký.</summary>
        public List<Quiz> GetForStudent(int studentId, int courseId)
        {
            string sql =
                "SELECT " + QuizColumns +
                "  (SELECT COUNT(*) FROM QuizAttempts a WHERE a.QuizID = q.QuizID AND a.StudentID = @S) AS AttemptCount, " +
                "  ISNULL((SELECT TOP 1 a.AttemptID FROM QuizAttempts a WHERE a.QuizID = q.QuizID AND a.StudentID = @S " +
                "          AND a.Status = 'InProgress' ORDER BY a.StartedAt DESC), 0) AS InProgressAttemptId, " +
                "  ISNULL((SELECT TOP 1 a.AttemptID FROM QuizAttempts a WHERE a.QuizID = q.QuizID AND a.StudentID = @S " +
                "          AND a.Status <> 'InProgress' ORDER BY a.SubmittedAt DESC, a.AttemptID DESC), 0) AS LastAttemptId, " +
                "  (SELECT MAX(CASE WHEN a.TotalPoints > 0 THEN a.Score * 100 / a.TotalPoints ELSE 0 END) " +
                "     FROM QuizAttempts a WHERE a.QuizID = q.QuizID AND a.StudentID = @S AND a.Status = 'Submitted') AS BestPercent " +
                "FROM Quizzes q " +
                "INNER JOIN Courses c ON c.CourseID = q.CourseID " +
                "INNER JOIN Enrollments e ON e.CourseID = q.CourseID AND e.StudentID = @S AND e.Status <> 'Cancelled' " +
                "WHERE q.IsPublished = 1 AND c.Status = 'Published' " +
                (courseId > 0 ? "AND q.CourseID = @C " : "") +
                "ORDER BY c.CourseName, q.CreatedAt";

            List<Quiz> list = new List<Quiz>();
            using (SqlConnection conn = DBConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@S", SqlDbType.Int).Value = studentId;
                if (courseId > 0) cmd.Parameters.Add("@C", SqlDbType.Int).Value = courseId;
                conn.Open();
                using (SqlDataReader rd = cmd.ExecuteReader())
                {
                    while (rd.Read()) list.Add(MapQuiz(rd));
                }
            }
            return list;
        }

        // =====================================================================
        //  LƯỢT LÀM BÀI
        // =====================================================================

        private const string SelectAttempt =
            "SELECT a.AttemptID, a.QuizID, a.StudentID, a.StartedAt, a.SubmittedAt, a.Score, a.TotalPoints, a.Status, " +
            "       q.QuizName, q.CourseID, q.DurationMinutes, q.PassingScore, q.MaxAttempts, " +
            "       u.FullName AS StudentName, u.Email AS StudentEmail, SYSUTCDATETIME() AS NowUtc " +
            "FROM QuizAttempts a " +
            "INNER JOIN Quizzes q ON q.QuizID = a.QuizID " +
            "INNER JOIN Users u ON u.UserID = a.StudentID ";

        private static QuizAttempt MapAttempt(SqlDataReader rd)
        {
            return new QuizAttempt
            {
                AttemptID = rd.GetInt32(rd.GetOrdinal("AttemptID")),
                QuizID = rd.GetInt32(rd.GetOrdinal("QuizID")),
                StudentID = rd.GetInt32(rd.GetOrdinal("StudentID")),
                StartedAt = rd.GetDateTime(rd.GetOrdinal("StartedAt")),
                SubmittedAt = rd.IsDBNull(rd.GetOrdinal("SubmittedAt")) ? (DateTime?)null : rd.GetDateTime(rd.GetOrdinal("SubmittedAt")),
                Score = rd.IsDBNull(rd.GetOrdinal("Score")) ? (decimal?)null : rd.GetDecimal(rd.GetOrdinal("Score")),
                TotalPoints = rd.IsDBNull(rd.GetOrdinal("TotalPoints")) ? (decimal?)null : rd.GetDecimal(rd.GetOrdinal("TotalPoints")),
                Status = rd.GetString(rd.GetOrdinal("Status")),
                QuizName = rd.GetString(rd.GetOrdinal("QuizName")),
                CourseID = rd.GetInt32(rd.GetOrdinal("CourseID")),
                DurationMinutes = rd.GetInt32(rd.GetOrdinal("DurationMinutes")),
                PassingScore = rd.GetDecimal(rd.GetOrdinal("PassingScore")),
                MaxAttempts = rd.GetInt32(rd.GetOrdinal("MaxAttempts")),
                StudentName = rd.GetString(rd.GetOrdinal("StudentName")),
                StudentEmail = rd.GetString(rd.GetOrdinal("StudentEmail")),
                ServerNowUtc = rd.GetDateTime(rd.GetOrdinal("NowUtc"))
            };
        }

        public QuizAttempt GetAttempt(int attemptId)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(SelectAttempt + "WHERE a.AttemptID = @Id", conn))
            {
                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = attemptId;
                conn.Open();
                using (SqlDataReader rd = cmd.ExecuteReader())
                {
                    return rd.Read() ? MapAttempt(rd) : null;
                }
            }
        }

        public QuizAttempt GetInProgress(int quizId, int studentId)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(
                SelectAttempt + "WHERE a.QuizID = @Q AND a.StudentID = @S AND a.Status = 'InProgress' " +
                "ORDER BY a.StartedAt DESC", conn))
            {
                cmd.Parameters.Add("@Q", SqlDbType.Int).Value = quizId;
                cmd.Parameters.Add("@S", SqlDbType.Int).Value = studentId;
                conn.Open();
                using (SqlDataReader rd = cmd.ExecuteReader())
                {
                    return rd.Read() ? MapAttempt(rd) : null;
                }
            }
        }

        public int CountAttempts(int quizId, int studentId)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(
                "SELECT COUNT(*) FROM QuizAttempts WHERE QuizID = @Q AND StudentID = @S", conn))
            {
                cmd.Parameters.Add("@Q", SqlDbType.Int).Value = quizId;
                cmd.Parameters.Add("@S", SqlDbType.Int).Value = studentId;
                conn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        /// <summary>
        /// Tạo lượt làm mới nếu học viên còn lượt. Đếm và thêm trong cùng transaction (khóa UPDLOCK)
        /// để hai yêu cầu cùng lúc không vượt quá MaxAttempts. Trả về AttemptID, hoặc 0 nếu hết lượt.
        /// </summary>
        public int StartAttempt(int quizId, int studentId, int maxAttempts)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                conn.Open();
                using (SqlTransaction tx = conn.BeginTransaction())
                {
                    int used;
                    using (SqlCommand cmd = new SqlCommand(
                        "SELECT COUNT(*) FROM QuizAttempts WITH (UPDLOCK, HOLDLOCK) WHERE QuizID = @Q AND StudentID = @S", conn, tx))
                    {
                        cmd.Parameters.Add("@Q", SqlDbType.Int).Value = quizId;
                        cmd.Parameters.Add("@S", SqlDbType.Int).Value = studentId;
                        used = Convert.ToInt32(cmd.ExecuteScalar());
                    }
                    if (used >= maxAttempts) return 0;

                    int id;
                    using (SqlCommand cmd = new SqlCommand(
                        "INSERT INTO QuizAttempts (QuizID, StudentID, Status) OUTPUT INSERTED.AttemptID " +
                        "VALUES (@Q, @S, 'InProgress')", conn, tx))
                    {
                        cmd.Parameters.Add("@Q", SqlDbType.Int).Value = quizId;
                        cmd.Parameters.Add("@S", SqlDbType.Int).Value = studentId;
                        id = Convert.ToInt32(cmd.ExecuteScalar());
                    }
                    tx.Commit();
                    return id;
                }
            }
        }

        /// <summary>Kết thúc lượt làm đã quá giờ: trạng thái TimedOut, 0 điểm.</summary>
        public void MarkTimedOut(int attemptId)
        {
            const string sql =
                "UPDATE a SET Status = 'TimedOut', SubmittedAt = SYSUTCDATETIME(), Score = 0, " +
                "  TotalPoints = (SELECT ISNULL(SUM(Points), 0) FROM Questions WHERE QuizID = a.QuizID) " +
                "FROM QuizAttempts a WHERE a.AttemptID = @Id AND a.Status = 'InProgress'";
            using (SqlConnection conn = DBConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = attemptId;
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        /// <summary>
        /// NỘP BÀI VÀ CHẤM ĐIỂM, toàn bộ ở server và trong một transaction:
        ///  - khóa lượt làm, kiểm tra còn InProgress và đúng chủ,
        ///  - kiểm tra thời gian theo giờ máy chủ SQL (quá giờ + dung sai thì TimedOut),
        ///  - đáp án học viên chọn chỉ được tính khi AnswerID thuộc đúng QuestionID của bài,
        ///  - điểm tính từ dữ liệu trong database (IsCorrect, Points), không tin dữ liệu từ trình duyệt.
        /// selected: QuestionID -> AnswerID mà học viên chọn.
        /// </summary>
        public SubmitOutcome SubmitAttempt(int attemptId, int quizId, int studentId, Dictionary<int, int> selected)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                conn.Open();
                using (SqlTransaction tx = conn.BeginTransaction())
                {
                    DateTime started, now;
                    int duration;
                    string status;
                    using (SqlCommand cmd = new SqlCommand(
                        "SELECT a.StartedAt, q.DurationMinutes, a.Status, SYSUTCDATETIME() " +
                        "FROM QuizAttempts a WITH (UPDLOCK) INNER JOIN Quizzes q ON q.QuizID = a.QuizID " +
                        "WHERE a.AttemptID = @A AND a.StudentID = @S AND a.QuizID = @Q", conn, tx))
                    {
                        cmd.Parameters.Add("@A", SqlDbType.Int).Value = attemptId;
                        cmd.Parameters.Add("@S", SqlDbType.Int).Value = studentId;
                        cmd.Parameters.Add("@Q", SqlDbType.Int).Value = quizId;
                        using (SqlDataReader rd = cmd.ExecuteReader())
                        {
                            if (!rd.Read()) return SubmitOutcome.NotInProgress;
                            started = rd.GetDateTime(0);
                            duration = rd.GetInt32(1);
                            status = rd.GetString(2);
                            now = rd.GetDateTime(3);
                        }
                    }
                    if (status != "InProgress") return SubmitOutcome.NotInProgress;

                    // Dữ liệu đáng tin cậy: câu hỏi, điểm, đáp án và đáp án đúng
                    Dictionary<int, decimal> points = new Dictionary<int, decimal>();
                    Dictionary<int, HashSet<int>> answersOf = new Dictionary<int, HashSet<int>>();
                    Dictionary<int, int> correctOf = new Dictionary<int, int>();
                    List<int> order = new List<int>();
                    using (SqlCommand cmd = new SqlCommand(
                        "SELECT q.QuestionID, q.Points, a.AnswerID, a.IsCorrect " +
                        "FROM Questions q LEFT JOIN Answers a ON a.QuestionID = q.QuestionID " +
                        "WHERE q.QuizID = @Q ORDER BY q.SortOrder, q.QuestionID", conn, tx))
                    {
                        cmd.Parameters.Add("@Q", SqlDbType.Int).Value = quizId;
                        using (SqlDataReader rd = cmd.ExecuteReader())
                        {
                            while (rd.Read())
                            {
                                int qid = rd.GetInt32(0);
                                if (!points.ContainsKey(qid))
                                {
                                    points[qid] = rd.GetDecimal(1);
                                    answersOf[qid] = new HashSet<int>();
                                    order.Add(qid);
                                }
                                if (!rd.IsDBNull(2))
                                {
                                    int aid = rd.GetInt32(2);
                                    answersOf[qid].Add(aid);
                                    if (rd.GetBoolean(3)) correctOf[qid] = aid;
                                }
                            }
                        }
                    }

                    decimal total = 0;
                    foreach (int qid in order) total += points[qid];

                    bool late = now > started.AddMinutes(duration).AddSeconds(GraceSeconds);
                    if (late)
                    {
                        FinishAttempt(conn, tx, attemptId, "TimedOut", 0, total, now);
                        tx.Commit();
                        return SubmitOutcome.TimedOut;
                    }

                    decimal score = 0;
                    foreach (int qid in order)
                    {
                        int chosen;
                        bool hasChoice = selected != null && selected.TryGetValue(qid, out chosen) &&
                                         answersOf[qid].Contains(selected[qid]);
                        int chosenId = hasChoice ? selected[qid] : 0;
                        bool correct = hasChoice && correctOf.ContainsKey(qid) && correctOf[qid] == chosenId;
                        decimal earned = correct ? points[qid] : 0;
                        score += earned;

                        using (SqlCommand cmd = new SqlCommand(
                            "INSERT INTO AttemptDetails (AttemptID, QuestionID, AnswerID, IsCorrect, EarnedPoints) " +
                            "VALUES (@A, @Q, @Ans, @C, @E)", conn, tx))
                        {
                            cmd.Parameters.Add("@A", SqlDbType.Int).Value = attemptId;
                            cmd.Parameters.Add("@Q", SqlDbType.Int).Value = qid;
                            cmd.Parameters.Add("@Ans", SqlDbType.Int).Value = hasChoice ? (object)chosenId : DBNull.Value;
                            cmd.Parameters.Add("@C", SqlDbType.Bit).Value = correct;
                            SqlParameter ep = cmd.Parameters.Add("@E", SqlDbType.Decimal);
                            ep.Precision = 6; ep.Scale = 2; ep.Value = earned;
                            cmd.ExecuteNonQuery();
                        }
                    }

                    FinishAttempt(conn, tx, attemptId, "Submitted", score, total, now);
                    tx.Commit();
                    return SubmitOutcome.Submitted;
                }
            }
        }

        private static void FinishAttempt(SqlConnection conn, SqlTransaction tx, int attemptId,
                                          string status, decimal score, decimal total, DateTime now)
        {
            using (SqlCommand cmd = new SqlCommand(
                "UPDATE QuizAttempts SET Status = @St, SubmittedAt = @Now, Score = @Sc, TotalPoints = @Tp " +
                "WHERE AttemptID = @A", conn, tx))
            {
                cmd.Parameters.Add("@St", SqlDbType.NVarChar, 20).Value = status;
                cmd.Parameters.Add("@Now", SqlDbType.DateTime2).Value = now;
                SqlParameter sc = cmd.Parameters.Add("@Sc", SqlDbType.Decimal);
                sc.Precision = 7; sc.Scale = 2; sc.Value = score;
                SqlParameter tp = cmd.Parameters.Add("@Tp", SqlDbType.Decimal);
                tp.Precision = 7; tp.Scale = 2; tp.Value = total;
                cmd.Parameters.Add("@A", SqlDbType.Int).Value = attemptId;
                cmd.ExecuteNonQuery();
            }
        }

        /// <summary>Xem lại bài làm. includeCorrect = false thì không đọc nội dung đáp án đúng.</summary>
        public List<AttemptReviewItem> GetReview(int attemptId, bool includeCorrect)
        {
            string sql =
                "SELECT q.QuestionID, q.QuestionContent, q.Points, " +
                "       ISNULL(d.IsCorrect, 0) AS IsCorrect, ISNULL(d.EarnedPoints, 0) AS Earned, " +
                "       chosen.AnswerContent AS ChosenText, " +
                (includeCorrect ? "correct.AnswerContent AS CorrectText " : "CAST(NULL AS NVARCHAR(1000)) AS CorrectText ") +
                "FROM QuizAttempts a " +
                "INNER JOIN Questions q ON q.QuizID = a.QuizID " +
                "LEFT JOIN AttemptDetails d ON d.AttemptID = a.AttemptID AND d.QuestionID = q.QuestionID " +
                "LEFT JOIN Answers chosen ON chosen.AnswerID = d.AnswerID " +
                (includeCorrect ? "LEFT JOIN Answers correct ON correct.QuestionID = q.QuestionID AND correct.IsCorrect = 1 " : "") +
                "WHERE a.AttemptID = @A ORDER BY q.SortOrder, q.QuestionID";

            List<AttemptReviewItem> list = new List<AttemptReviewItem>();
            using (SqlConnection conn = DBConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@A", SqlDbType.Int).Value = attemptId;
                conn.Open();
                using (SqlDataReader rd = cmd.ExecuteReader())
                {
                    while (rd.Read())
                    {
                        list.Add(new AttemptReviewItem
                        {
                            QuestionID = rd.GetInt32(rd.GetOrdinal("QuestionID")),
                            QuestionContent = rd.GetString(rd.GetOrdinal("QuestionContent")),
                            Points = rd.GetDecimal(rd.GetOrdinal("Points")),
                            IsCorrect = rd.GetBoolean(rd.GetOrdinal("IsCorrect")),
                            EarnedPoints = rd.GetDecimal(rd.GetOrdinal("Earned")),
                            ChosenText = rd.IsDBNull(rd.GetOrdinal("ChosenText")) ? null : rd.GetString(rd.GetOrdinal("ChosenText")),
                            CorrectText = rd.IsDBNull(rd.GetOrdinal("CorrectText")) ? null : rd.GetString(rd.GetOrdinal("CorrectText"))
                        });
                    }
                }
            }
            return list;
        }

        /// <summary>Toàn bộ lượt làm của một bài kiểm tra (giảng viên xem kết quả).</summary>
        public List<QuizAttempt> GetAttemptsForQuiz(int quizId)
        {
            List<QuizAttempt> list = new List<QuizAttempt>();
            using (SqlConnection conn = DBConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(
                SelectAttempt + "WHERE a.QuizID = @Q ORDER BY a.StartedAt DESC", conn))
            {
                cmd.Parameters.Add("@Q", SqlDbType.Int).Value = quizId;
                conn.Open();
                using (SqlDataReader rd = cmd.ExecuteReader())
                {
                    while (rd.Read()) list.Add(MapAttempt(rd));
                }
            }
            return list;
        }
    }
}
