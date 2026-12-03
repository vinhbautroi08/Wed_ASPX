// File: BLL/AssignmentBLL.cs
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Web;
using EduOnline.DAL;
using EduOnline.Helpers;
using EduOnline.Models;

namespace EduOnline.BLL
{
    /// <summary>
    /// Nghiệp vụ bài tập tự luận.
    ///  - Giảng viên: tạo bài tập, xem bài nộp, chấm điểm + nhận xét (chỉ khóa học của mình).
    ///  - Học viên: nộp bài (văn bản và/hoặc file) trước hạn, xem điểm và nhận xét.
    /// </summary>
    public class AssignmentBLL
    {
        private readonly AssignmentDAL _dal = new AssignmentDAL();
        private readonly CourseDAL _courseDal = new CourseDAL();
        private readonly EnrollmentDAL _enrollDal = new EnrollmentDAL();

        private const string SystemError = "Hệ thống đang gặp sự cố, vui lòng thử lại sau.";
        private const string StudentOnly = "Chỉ tài khoản học viên mới thực hiện được thao tác này.";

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

        public Assignment GetAssignmentForManage(int assignmentId, out Course course, out string error)
        {
            course = null;
            error = null;
            Assignment a = IsInstructor ? _dal.GetById(assignmentId) : null;
            if (a == null)
            {
                error = "Không tìm thấy bài tập.";
                return null;
            }
            course = GetCourseForManage(a.CourseID, out error);
            return course == null ? null : a;
        }

        // =====================================================================
        //  GIẢNG VIÊN: BÀI TẬP
        // =====================================================================

        public List<Assignment> GetAssignments(int courseId)
        {
            string error;
            if (GetCourseForManage(courseId, out error) == null) return new List<Assignment>();
            return _dal.GetByCourse(courseId);
        }

        public bool AddAssignment(int courseId, string title, string description, string dueLocal,
                                  string maxScore, out string error)
        {
            if (GetCourseForManage(courseId, out error) == null) return false;
            Assignment a = BuildAssignment(title, description, dueLocal, maxScore, out error);
            if (a == null) return false;
            a.CourseID = courseId;
            try
            {
                _dal.Insert(a);
                return true;
            }
            catch (SqlException ex) { return Fail(ex, out error); }
        }

        public bool UpdateAssignment(int assignmentId, string title, string description, string dueLocal,
                                     string maxScore, out string error)
        {
            Course c;
            Assignment old = GetAssignmentForManage(assignmentId, out c, out error);
            if (old == null) return false;

            Assignment a = BuildAssignment(title, description, dueLocal, maxScore, out error);
            if (a == null) return false;
            a.AssignmentID = assignmentId;

            // Không cho hạ điểm tối đa xuống thấp hơn điểm đã chấm
            if (a.MaxScore < old.MaxScore && old.SubmissionCount > 0)
            {
                error = "Bài tập đã có bài nộp nên không thể giảm điểm tối đa.";
                return false;
            }
            try
            {
                _dal.Update(a);
                return true;
            }
            catch (SqlException ex) { return Fail(ex, out error); }
        }

        public bool DeleteAssignment(int assignmentId, out string error)
        {
            Course c;
            if (GetAssignmentForManage(assignmentId, out c, out error) == null) return false;
            try
            {
                _dal.Delete(assignmentId);
                return true;
            }
            catch (SqlException ex)
            {
                if (ex.Number == 547)
                {
                    error = "Bài tập đã có bài nộp của học viên nên không thể xóa.";
                    return false;
                }
                return Fail(ex, out error);
            }
        }

        // =====================================================================
        //  GIẢNG VIÊN: CHẤM BÀI
        // =====================================================================

        public List<Submission> GetSubmissionsForManage(int assignmentId, bool onlyUngraded)
        {
            Course c;
            string error;
            if (GetAssignmentForManage(assignmentId, out c, out error) == null) return new List<Submission>();
            return _dal.GetSubmissions(assignmentId, onlyUngraded);
        }

        /// <summary>Bài nộp thuộc khóa học của giảng viên đang đăng nhập.</summary>
        public Submission GetSubmissionForGrading(int submissionId, out string error)
        {
            error = null;
            Submission s = IsInstructor ? _dal.GetSubmissionById(submissionId) : null;
            if (s == null || s.InstructorID != AuthHelper.CurrentUserId)
            {
                error = "Không tìm thấy bài nộp.";
                return null;
            }
            return s;
        }

        public bool Grade(int submissionId, string scoreText, string feedback, out string error)
        {
            Submission s = GetSubmissionForGrading(submissionId, out error);
            if (s == null) return false;

            decimal score;
            if (!InputHelper.TryDecimal(scoreText, out score) || score < 0 || score > s.MaxScore)
            {
                error = "Điểm phải là số từ 0 đến " + InputHelper.ScoreText(s.MaxScore) + ".";
                return false;
            }
            feedback = (feedback ?? "").Trim();
            if (feedback.Length > 5000)
            {
                error = "Nhận xét tối đa 5000 ký tự.";
                return false;
            }
            try
            {
                // GradedBy luôn là giảng viên đang đăng nhập (từ Session)
                _dal.Grade(submissionId, score, feedback, AuthHelper.CurrentUserId);
                return true;
            }
            catch (SqlException ex) { return Fail(ex, out error); }
        }

        // =====================================================================
        //  HỌC VIÊN
        // =====================================================================

        public List<Assignment> GetMyAssignments(int courseId)
        {
            if (!IsStudent) return new List<Assignment>();
            return _dal.GetForStudent(AuthHelper.CurrentUserId, courseId);
        }

        /// <summary>Bài tập mà học viên được xem: khóa học Published và học viên đã đăng ký.</summary>
        public Assignment GetAssignmentForStudent(int assignmentId, out string error)
        {
            error = null;
            if (!IsStudent) { error = StudentOnly; return null; }

            Assignment a = _dal.GetById(assignmentId);
            Course c = a == null ? null : _courseDal.GetById(a.CourseID);
            if (a == null || c == null || c.Status != "Published" ||
                !_enrollDal.IsEnrolled(AuthHelper.CurrentUserId, a.CourseID))
            {
                error = "Bài tập không tồn tại hoặc bạn chưa đăng ký khóa học này.";
                return null;
            }
            return a;
        }

        public Submission GetMySubmission(int assignmentId)
        {
            if (!IsStudent) return null;
            return _dal.GetSubmission(assignmentId, AuthHelper.CurrentUserId);
        }

        /// <summary>
        /// Nộp hoặc nộp lại bài. Điều kiện: học viên đã đăng ký, còn hạn nộp, bài chưa được chấm,
        /// có nội dung văn bản hoặc file. File được kiểm tra loại, dung lượng và nội dung.
        /// </summary>
        public bool Submit(int assignmentId, string content, HttpPostedFile file, out string error)
        {
            Assignment a = GetAssignmentForStudent(assignmentId, out error);
            if (a == null) return false;

            // Kiểm tra hạn nộp ở server
            if (a.IsOverdue)
            {
                error = "Đã quá hạn nộp bài.";
                return false;
            }

            content = (content ?? "").Trim();
            if (content.Length > 10000)
            {
                error = "Nội dung văn bản tối đa 10000 ký tự.";
                return false;
            }
            bool hasFile = file != null && file.ContentLength > 0;

            string savedFile = null;
            try
            {
                int studentId = AuthHelper.CurrentUserId;
                Submission existing = _dal.GetSubmission(assignmentId, studentId);

                if (existing != null && existing.IsGraded)
                {
                    error = "Bài nộp đã được chấm điểm nên không thể chỉnh sửa.";
                    return false;
                }
                if (content.Length == 0 && !hasFile && (existing == null || string.IsNullOrEmpty(existing.FileURL)))
                {
                    error = "Vui lòng nhập nội dung hoặc đính kèm tệp.";
                    return false;
                }

                if (hasFile)
                {
                    savedFile = SubmissionFileHelper.Save(file, out error);
                    if (savedFile == null) return false;
                }
                // Không chọn file mới thì giữ file cũ (nếu có)
                string fileUrl = savedFile ?? (existing == null ? null : existing.FileURL);

                bool ok;
                if (existing == null)
                {
                    try
                    {
                        _dal.InsertSubmission(assignmentId, studentId, content, fileUrl);
                        ok = true;
                    }
                    catch (SqlException ex)
                    {
                        // 2627: hai yêu cầu nộp cùng lúc
                        if (ex.Number != 2627 && ex.Number != 2601) throw;
                        ok = false;
                    }
                }
                else
                {
                    ok = _dal.UpdateSubmission(assignmentId, studentId, content, fileUrl) > 0;
                }

                if (!ok)
                {
                    SubmissionFileHelper.Delete(savedFile);
                    error = "Không lưu được bài nộp (bài có thể đã được chấm). Vui lòng tải lại trang.";
                    return false;
                }

                // Lưu thành công mới xóa file cũ bị thay thế
                if (savedFile != null && existing != null) SubmissionFileHelper.Delete(existing.FileURL);
                return true;
            }
            catch (SqlException ex)
            {
                SubmissionFileHelper.Delete(savedFile);
                return Fail(ex, out error);
            }
        }

        // =====================================================================
        //  TẢI FILE BÀI NỘP
        // =====================================================================

        /// <summary>
        /// Bài nộp được phép tải file: chính học viên nộp bài, giảng viên chủ khóa học hoặc Admin.
        /// </summary>
        public Submission GetSubmissionForDownload(int submissionId, out string error)
        {
            error = null;
            Submission s = AuthHelper.IsAuthenticated ? _dal.GetSubmissionById(submissionId) : null;
            bool allowed = s != null && (
                (AuthHelper.CurrentRole == RoleNames.Student && s.StudentID == AuthHelper.CurrentUserId) ||
                (AuthHelper.CurrentRole == RoleNames.Instructor && s.InstructorID == AuthHelper.CurrentUserId) ||
                AuthHelper.CurrentRole == RoleNames.Admin);
            if (!allowed || string.IsNullOrEmpty(s.FileURL))
            {
                error = "Không tìm thấy tệp.";
                return null;
            }
            return s;
        }

        // =====================================================================
        //  HÀM DÙNG CHUNG
        // =====================================================================

        private static Assignment BuildAssignment(string title, string description, string dueLocal,
                                                  string maxScore, out string error)
        {
            error = null;
            title = (title ?? "").Trim();
            description = (description ?? "").Trim();

            if (title.Length < 2 || title.Length > 200)
            {
                error = "Tiêu đề bài tập phải từ 2 đến 200 ký tự.";
                return null;
            }
            if (description.Length < 5 || description.Length > 10000)
            {
                error = "Yêu cầu bài tập phải từ 5 đến 10000 ký tự.";
                return null;
            }
            decimal max;
            if (!InputHelper.TryDecimal(maxScore, out max) || max <= 0 || max > 1000)
            {
                error = "Điểm tối đa phải lớn hơn 0 và không quá 1000.";
                return null;
            }

            DateTime? due = null;
            if (!string.IsNullOrWhiteSpace(dueLocal))
            {
                DateTime utc;
                if (!InputHelper.TryLocalInputToUtc(dueLocal, out utc))
                {
                    error = "Hạn nộp không hợp lệ.";
                    return null;
                }
                due = utc;
            }
            return new Assignment { Title = title, Description = description, DueDate = due, MaxScore = max };
        }

        private static bool Fail(SqlException ex, out string error)
        {
            System.Diagnostics.Trace.TraceError(ex.ToString());
            error = SystemError;
            return false;
        }
    }
}
