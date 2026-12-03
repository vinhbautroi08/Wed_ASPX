// File: BLL/QuizBLL.cs
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using EduOnline.DAL;
using EduOnline.Helpers;
using EduOnline.Models;

namespace EduOnline.BLL
{
    /// <summary>
    /// Nghiệp vụ bài kiểm tra trắc nghiệm.
    ///  - Giảng viên: tạo bài, câu hỏi, đáp án, xem kết quả (chỉ khóa học của mình).
    ///  - Học viên: làm bài, nộp bài, xem kết quả (chỉ khóa học đã đăng ký).
    /// Không bao giờ gửi đáp án đúng cho học viên trước khi bài được chấm.
    /// </summary>
    public class QuizBLL
    {
        private readonly QuizDAL _dal = new QuizDAL();
        private readonly CourseDAL _courseDal = new CourseDAL();
        private readonly EnrollmentDAL _enrollDal = new EnrollmentDAL();

        private const string SystemError = "Hệ thống đang gặp sự cố, vui lòng thử lại sau.";
        private const string StudentOnly = "Chỉ tài khoản học viên mới thực hiện được thao tác này.";
        private const string LockedMessage =
            "Bài kiểm tra đã có học viên làm nên không thể thay đổi câu hỏi và đáp án.";

        private static bool IsInstructor
        {
            get { return AuthHelper.IsAuthenticated && AuthHelper.CurrentRole == RoleNames.Instructor; }
        }

        private static bool IsStudent
        {
            get { return AuthHelper.IsAuthenticated && AuthHelper.CurrentRole == RoleNames.Student; }
        }

        // =====================================================================
        //  GIẢNG VIÊN: KIỂM TRA QUYỀN SỞ HỮU
        // =====================================================================

        public Course GetCourseForManage(int courseId, out string error)
        {
            error = null;
            Course c = IsInstructor ? _courseDal.GetById(courseId) : null;
            if (c == null || c.InstructorID != AuthHelper.CurrentUserId)
            {
                error = "Không tìm thấy khóa học của bạn.";
                return null;
            }
            return c;
        }

        /// <summary>Bài kiểm tra thuộc khóa học của giảng viên đang đăng nhập.</summary>
        public Quiz GetQuizForManage(int quizId, out Course course, out string error)
        {
            course = null;
            error = null;
            Quiz q = IsInstructor ? _dal.GetById(quizId) : null;
            if (q == null)
            {
                error = "Không tìm thấy bài kiểm tra.";
                return null;
            }
            course = GetCourseForManage(q.CourseID, out error);
            return course == null ? null : q;
        }

        // =====================================================================
        //  GIẢNG VIÊN: BÀI KIỂM TRA
        // =====================================================================

        public List<Quiz> GetQuizzes(int courseId)
        {
            string error;
            if (GetCourseForManage(courseId, out error) == null) return new List<Quiz>();
            return _dal.GetByCourse(courseId);
        }

        public bool AddQuiz(int courseId, string name, string description, string duration,
                            string passing, string maxAttempts, out string error)
        {
            if (GetCourseForManage(courseId, out error) == null) return false;
            Quiz q = BuildQuiz(name, description, duration, passing, maxAttempts, out error);
            if (q == null) return false;
            q.CourseID = courseId;
            try
            {
                _dal.Insert(q);
                return true;
            }
            catch (SqlException ex) { return Fail(ex, out error); }
        }

        public bool UpdateQuiz(int quizId, string name, string description, string duration,
                               string passing, string maxAttempts, out string error)
        {
            Course c;
            if (GetQuizForManage(quizId, out c, out error) == null) return false;
            Quiz q = BuildQuiz(name, description, duration, passing, maxAttempts, out error);
            if (q == null) return false;
            q.QuizID = quizId;
            try
            {
                _dal.Update(q);
                return true;
            }
            catch (SqlException ex) { return Fail(ex, out error); }
        }

        /// <summary>Xuất bản / ẩn. Chỉ xuất bản khi có ít nhất 1 câu hỏi và mọi câu đều hợp lệ.</summary>
        public bool SetPublished(int quizId, bool publish, out string error)
        {
            Course c;
            Quiz q = GetQuizForManage(quizId, out c, out error);
            if (q == null) return false;
            try
            {
                if (publish)
                {
                    if (q.QuestionCount == 0)
                    {
                        error = "Bài kiểm tra cần có ít nhất 1 câu hỏi trước khi xuất bản.";
                        return false;
                    }
                    if (_dal.CountInvalidQuestions(quizId) > 0)
                    {
                        error = "Có câu hỏi chưa hợp lệ (cần ít nhất 2 đáp án và 1 đáp án đúng).";
                        return false;
                    }
                }
                _dal.SetPublished(quizId, publish);
                return true;
            }
            catch (SqlException ex) { return Fail(ex, out error); }
        }

        public bool DeleteQuiz(int quizId, out string error)
        {
            Course c;
            if (GetQuizForManage(quizId, out c, out error) == null) return false;
            try
            {
                if (_dal.HasAttempts(quizId))
                {
                    error = "Bài kiểm tra đã có học viên làm nên không thể xóa. Hãy chọn \"Ẩn\" để ngừng hiển thị.";
                    return false;
                }
                _dal.Delete(quizId);
                return true;
            }
            catch (SqlException ex)
            {
                if (ex.Number == 547)
                {
                    error = "Bài kiểm tra đã có dữ liệu liên quan nên không thể xóa.";
                    return false;
                }
                return Fail(ex, out error);
            }
        }

        // =====================================================================
        //  GIẢNG VIÊN: CÂU HỎI
        // =====================================================================

        /// <summary>Câu hỏi kèm đáp án đúng (dành cho giảng viên chủ bài).</summary>
        public List<Question> GetQuestionsForManage(int quizId)
        {
            Course c;
            string error;
            if (GetQuizForManage(quizId, out c, out error) == null) return new List<Question>();
            return _dal.GetQuestions(quizId, true);
        }

        /// <summary>Bài đã có lượt làm thì khóa chỉnh sửa câu hỏi/đáp án để không làm sai lệch điểm đã chấm.</summary>
        public bool IsLocked(int quizId)
        {
            return _dal.HasAttempts(quizId);
        }

        /// <summary>
        /// Thêm / sửa câu hỏi. answers: các đáp án nhập vào (ô trống bị bỏ qua);
        /// correctPosition: vị trí (từ 0) của đáp án đúng TRONG DANH SÁCH NHẬP (kể cả ô trống).
        /// </summary>
        public bool SaveQuestion(int quizId, int questionId, string content, string points,
                                 string[] answers, int correctPosition, out string error)
        {
            Course c;
            if (GetQuizForManage(quizId, out c, out error) == null) return false;

            content = (content ?? "").Trim();
            if (content.Length < 2 || content.Length > 2000)
            {
                error = "Nội dung câu hỏi phải từ 2 đến 2000 ký tự.";
                return false;
            }
            decimal pts;
            if (!InputHelper.TryDecimal(points, out pts) || pts <= 0 || pts > 100)
            {
                error = "Điểm của câu hỏi phải lớn hơn 0 và không quá 100.";
                return false;
            }

            // Bỏ ô trống, tính lại vị trí đáp án đúng
            List<string> clean = new List<string>();
            int correctIndex = -1;
            for (int i = 0; i < answers.Length; i++)
            {
                string a = (answers[i] ?? "").Trim();
                if (a.Length == 0)
                {
                    if (i == correctPosition)
                    {
                        error = "Đáp án được chọn là đúng đang bị để trống.";
                        return false;
                    }
                    continue;
                }
                if (a.Length > 1000)
                {
                    error = "Mỗi đáp án tối đa 1000 ký tự.";
                    return false;
                }
                if (i == correctPosition) correctIndex = clean.Count;
                clean.Add(a);
            }
            if (clean.Count < 2)
            {
                error = "Câu hỏi cần ít nhất 2 đáp án.";
                return false;
            }
            if (correctIndex < 0)
            {
                error = "Vui lòng chọn đáp án đúng.";
                return false;
            }

            try
            {
                if (_dal.HasAttempts(quizId)) { error = LockedMessage; return false; }

                if (questionId > 0 && _dal.GetQuestionQuizId(questionId) != quizId)
                {
                    error = "Không tìm thấy câu hỏi.";
                    return false;
                }
                if (_dal.SaveQuestion(quizId, questionId, content, pts, clean, correctIndex) == 0)
                {
                    error = "Không tìm thấy câu hỏi.";
                    return false;
                }
                return true;
            }
            catch (SqlException ex) { return Fail(ex, out error); }
        }

        public bool DeleteQuestion(int questionId, out string error)
        {
            error = null;
            try
            {
                int quizId = IsInstructor ? _dal.GetQuestionQuizId(questionId) : 0;
                Course c;
                Quiz q = quizId == 0 ? null : GetQuizForManage(quizId, out c, out error);
                if (q == null) { error = error ?? "Không tìm thấy câu hỏi."; return false; }
                if (_dal.HasAttempts(quizId)) { error = LockedMessage; return false; }

                _dal.DeleteQuestion(questionId);
                // Hết câu hỏi thì tự ẩn bài kiểm tra
                if (q.IsPublished && q.QuestionCount <= 1) _dal.SetPublished(quizId, false);
                return true;
            }
            catch (SqlException ex) { return Fail(ex, out error); }
        }

        public bool MoveQuestion(int questionId, bool up, out string error)
        {
            error = null;
            try
            {
                int quizId = IsInstructor ? _dal.GetQuestionQuizId(questionId) : 0;
                Course c;
                if (quizId == 0 || GetQuizForManage(quizId, out c, out error) == null)
                {
                    error = error ?? "Không tìm thấy câu hỏi.";
                    return false;
                }
                _dal.MoveQuestion(quizId, questionId, up);
                return true;
            }
            catch (SqlException ex) { return Fail(ex, out error); }
        }

        /// <summary>Kết quả làm bài của học viên (giảng viên chủ bài).</summary>
        public List<QuizAttempt> GetAttemptsForManage(int quizId)
        {
            Course c;
            string error;
            if (GetQuizForManage(quizId, out c, out error) == null) return new List<QuizAttempt>();
            return _dal.GetAttemptsForQuiz(quizId);
        }

        // =====================================================================
        //  HỌC VIÊN
        // =====================================================================

        public List<Quiz> GetMyQuizzes(int courseId)
        {
            if (!IsStudent) return new List<Quiz>();
            return _dal.GetForStudent(AuthHelper.CurrentUserId, courseId);
        }

        /// <summary>Học viên được làm bài khi: bài đã xuất bản, khóa học Published, đã đăng ký.</summary>
        private Quiz GetQuizForStudent(int quizId, out string error)
        {
            error = null;
            if (!IsStudent) { error = StudentOnly; return null; }

            Quiz q = _dal.GetById(quizId);
            Course c = q == null ? null : _courseDal.GetById(q.CourseID);
            if (q == null || !q.IsPublished || c == null || c.Status != "Published" ||
                !_enrollDal.IsEnrolled(AuthHelper.CurrentUserId, q.CourseID))
            {
                error = "Bài kiểm tra không tồn tại hoặc bạn chưa đăng ký khóa học này.";
                return null;
            }
            return q;
        }

        /// <summary>
        /// Bắt đầu làm bài hoặc tiếp tục lượt đang làm dở. Câu hỏi trả về KHÔNG có đáp án đúng.
        /// </summary>
        public TakeQuizData StartOrResume(int quizId, out string error)
        {
            Quiz quiz = GetQuizForStudent(quizId, out error);
            if (quiz == null) return null;

            int studentId = AuthHelper.CurrentUserId;
            try
            {
                if (quiz.QuestionCount == 0)
                {
                    error = "Bài kiểm tra chưa có câu hỏi.";
                    return null;
                }

                QuizAttempt attempt = _dal.GetInProgress(quizId, studentId);

                // Lượt đang làm dở nhưng đã hết giờ -> kết thúc, rồi xem còn lượt mới không
                if (attempt != null && attempt.RemainingSeconds <= 0)
                {
                    _dal.MarkTimedOut(attempt.AttemptID);
                    attempt = null;
                }

                if (attempt == null)
                {
                    int newId = _dal.StartAttempt(quizId, studentId, quiz.MaxAttempts);
                    if (newId == 0)
                    {
                        error = "Bạn đã dùng hết số lượt làm bài cho phép.";
                        return null;
                    }
                    attempt = _dal.GetAttempt(newId);
                }

                return new TakeQuizData
                {
                    Quiz = quiz,
                    Attempt = attempt,
                    Questions = _dal.GetQuestions(quizId, false),   // false = không đọc đáp án đúng
                    AttemptNumber = _dal.CountAttempts(quizId, studentId)
                };
            }
            catch (SqlException ex)
            {
                System.Diagnostics.Trace.TraceError(ex.ToString());
                error = SystemError;
                return null;
            }
        }

        /// <summary>
        /// Nộp bài. selected: QuestionID -> AnswerID do học viên chọn. Lượt làm được xác định
        /// từ Session (không nhận AttemptID từ trình duyệt). Trả về AttemptID để xem kết quả.
        /// </summary>
        public bool Submit(int quizId, Dictionary<int, int> selected, out int attemptId, out string error)
        {
            attemptId = 0;
            Quiz quiz = GetQuizForStudent(quizId, out error);
            if (quiz == null) return false;

            try
            {
                QuizAttempt attempt = _dal.GetInProgress(quizId, AuthHelper.CurrentUserId);
                if (attempt == null)
                {
                    error = "Không có lượt làm bài đang diễn ra. Bài có thể đã được nộp hoặc hết giờ.";
                    return false;
                }
                attemptId = attempt.AttemptID;

                SubmitOutcome outcome = _dal.SubmitAttempt(attempt.AttemptID, quizId,
                                                           AuthHelper.CurrentUserId, selected);
                if (outcome == SubmitOutcome.NotInProgress)
                {
                    error = "Bài làm đã được nộp trước đó.";
                    return false;
                }
                return true; // Submitted hoặc TimedOut: cả hai đều xem được ở trang kết quả
            }
            catch (SqlException ex)
            {
                System.Diagnostics.Trace.TraceError(ex.ToString());
                error = SystemError;
                return false;
            }
        }

        /// <summary>
        /// Kết quả một lượt làm (chỉ của chính học viên, và chỉ khi đã chấm xong).
        /// Đáp án đúng chỉ hiển thị khi học viên đã đạt hoặc đã hết lượt làm.
        /// </summary>
        public QuizResultData GetResult(int attemptId, out string error)
        {
            error = null;
            if (!IsStudent) { error = StudentOnly; return null; }

            try
            {
                QuizAttempt a = _dal.GetAttempt(attemptId);
                // Không tiết lộ lượt làm của người khác: coi như không tồn tại
                if (a == null || a.StudentID != AuthHelper.CurrentUserId)
                {
                    error = "Không tìm thấy kết quả bài làm.";
                    return null;
                }
                if (a.Status == "InProgress")
                {
                    error = "IN_PROGRESS";
                    return null;
                }

                Quiz quiz = _dal.GetById(a.QuizID);
                int used = _dal.CountAttempts(a.QuizID, a.StudentID);
                int left = Math.Max(0, quiz.MaxAttempts - used);
                bool passed = a.Status == "Submitted" && a.Percent >= quiz.PassingScore;
                bool showCorrect = passed || left == 0;

                return new QuizResultData
                {
                    Attempt = a,
                    Quiz = quiz,
                    Review = _dal.GetReview(attemptId, showCorrect),
                    Passed = passed,
                    ShowCorrect = showCorrect,
                    AttemptsLeft = left
                };
            }
            catch (SqlException ex)
            {
                System.Diagnostics.Trace.TraceError(ex.ToString());
                error = SystemError;
                return null;
            }
        }

        // =====================================================================
        //  HÀM DÙNG CHUNG
        // =====================================================================

        private static Quiz BuildQuiz(string name, string description, string duration,
                                      string passing, string maxAttempts, out string error)
        {
            error = null;
            name = (name ?? "").Trim();
            description = (description ?? "").Trim();

            if (name.Length < 2 || name.Length > 200)
            {
                error = "Tên bài kiểm tra phải từ 2 đến 200 ký tự.";
                return null;
            }
            if (description.Length > 1000)
            {
                error = "Mô tả tối đa 1000 ký tự.";
                return null;
            }
            int dur, max;
            decimal pass;
            if (!InputHelper.TryInt(duration, out dur) || dur < 1 || dur > 300)
            {
                error = "Thời gian làm bài phải từ 1 đến 300 phút.";
                return null;
            }
            if (!InputHelper.TryDecimal(passing, out pass) || pass < 0 || pass > 100)
            {
                error = "Điểm đạt phải từ 0 đến 100 (%).";
                return null;
            }
            if (!InputHelper.TryInt(maxAttempts, out max) || max < 1 || max > 20)
            {
                error = "Số lượt làm tối đa phải từ 1 đến 20.";
                return null;
            }
            return new Quiz
            {
                QuizName = name,
                Description = description,
                DurationMinutes = dur,
                PassingScore = pass,
                MaxAttempts = max
            };
        }

        private static bool Fail(SqlException ex, out string error)
        {
            System.Diagnostics.Trace.TraceError(ex.ToString());
            error = SystemError;
            return false;
        }
    }
}
