// File: BLL/EnrollmentBLL.cs
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using EduOnline.DAL;
using EduOnline.Helpers;
using EduOnline.Models;

namespace EduOnline.BLL
{
    /// <summary>Đăng ký khóa học, danh sách khóa học của tôi, trang học và tiến độ.</summary>
    public class EnrollmentBLL
    {
        private readonly EnrollmentDAL _dal = new EnrollmentDAL();
        private readonly ProgressDAL _progressDal = new ProgressDAL();
        private readonly LessonDAL _lessonDal = new LessonDAL();
        private readonly CourseDAL _courseDal = new CourseDAL();

        /// <summary>Mã lỗi: học viên chưa đăng ký khóa học (trang học dùng để chuyển hướng).</summary>
        public const string NotEnrolled = "NOT_ENROLLED";

        private const string SystemError = "Hệ thống đang gặp sự cố, vui lòng thử lại sau.";
        private const string StudentOnly = "Chỉ tài khoản học viên mới thực hiện được thao tác này.";

        private static bool IsStudent
        {
            get { return AuthHelper.IsAuthenticated && AuthHelper.CurrentRole == RoleNames.Student; }
        }

        // =====================================================================
        //  ĐĂNG KÝ KHÓA HỌC
        // =====================================================================

        public bool IsEnrolled(int courseId)
        {
            return IsStudent && _dal.IsEnrolled(AuthHelper.CurrentUserId, courseId);
        }

        /// <summary>Đăng ký khóa học miễn phí. StudentID lấy từ Session; chỉ nhận khóa học Published.</summary>
        public bool Enroll(int courseId, out string error)
        {
            error = null;
            if (!IsStudent) { error = StudentOnly; return false; }

            try
            {
                switch (_dal.Enroll(AuthHelper.CurrentUserId, courseId))
                {
                    case EnrollResult.Success:
                        return true;
                    case EnrollResult.AlreadyEnrolled:
                        error = "Bạn đã đăng ký khóa học này rồi.";
                        return false;
                    default:
                        error = "Khóa học không tồn tại hoặc chưa được xuất bản.";
                        return false;
                }
            }
            catch (SqlException ex)
            {
                System.Diagnostics.Trace.TraceError(ex.ToString());
                error = SystemError;
                return false;
            }
        }

        public List<EnrolledCourse> GetMyCourses()
        {
            if (!IsStudent) return new List<EnrolledCourse>();
            return _dal.GetEnrolledCourses(AuthHelper.CurrentUserId);
        }

        // =====================================================================
        //  TRANG HỌC
        // =====================================================================

        /// <summary>
        /// Nạp dữ liệu trang học. Điều kiện: là học viên, đã đăng ký, khóa học đang Published.
        /// lessonId = 0 hoặc không thuộc khóa học thì mở bài chưa hoàn thành đầu tiên.
        /// </summary>
        public LearningData GetLearningData(int courseId, int lessonId, out string error)
        {
            error = null;
            if (!IsStudent) { error = StudentOnly; return null; }

            int studentId = AuthHelper.CurrentUserId;
            Course course = _courseDal.GetById(courseId);
            if (course == null || course.Status != "Published")
            {
                error = "Khóa học không tồn tại hoặc đã ngừng hiển thị.";
                return null;
            }
            if (!_dal.IsEnrolled(studentId, courseId))
            {
                error = NotEnrolled;
                return null;
            }

            List<Section> sections = _lessonDal.GetLearningOutline(courseId, studentId);

            // Trải phẳng danh sách bài học theo thứ tự học
            List<Lesson> flat = new List<Lesson>();
            foreach (Section s in sections) flat.AddRange(s.Lessons);

            LearningData data = new LearningData
            {
                Course = course,
                Sections = sections,
                TotalCount = flat.Count
            };
            foreach (Lesson l in flat) if (l.IsCompleted) data.CompletedCount++;

            if (flat.Count == 0) return data; // khóa học chưa có bài học

            int index = flat.FindIndex(l => l.LessonID == lessonId);
            if (index < 0) index = flat.FindIndex(l => !l.IsCompleted);
            if (index < 0) index = 0;

            data.Current = flat[index];
            data.Previous = index > 0 ? flat[index - 1] : null;
            data.Next = index < flat.Count - 1 ? flat[index + 1] : null;
            return data;
        }

        // =====================================================================
        //  TIẾN ĐỘ HỌC TẬP
        // =====================================================================

        /// <summary>
        /// Kiểm tra học viên (từ Session) được phép cập nhật tiến độ bài học này:
        /// bài học tồn tại, khóa học Published và học viên đã đăng ký.
        /// </summary>
        private bool CanUpdateProgress(int lessonId, out int courseId, out string error)
        {
            error = null;
            courseId = 0;
            if (!IsStudent) { error = StudentOnly; return false; }

            courseId = _lessonDal.GetLessonCourseId(lessonId);
            if (courseId == 0) { error = "Không tìm thấy bài học."; return false; }

            Course c = _courseDal.GetById(courseId);
            if (c == null || c.Status != "Published")
            {
                error = "Khóa học không khả dụng.";
                return false;
            }
            if (!_dal.IsEnrolled(AuthHelper.CurrentUserId, courseId))
            {
                error = "Bạn chưa đăng ký khóa học này.";
                return false;
            }
            return true;
        }

        /// <summary>Lưu vị trí đang xem (giây). Chỉ cập nhật tiến độ của chính học viên đang đăng nhập.</summary>
        public bool SavePosition(int lessonId, int positionSeconds, out string error)
        {
            int courseId;
            if (!CanUpdateProgress(lessonId, out courseId, out error)) return false;

            positionSeconds = Math.Max(0, Math.Min(positionSeconds, 86400));
            try
            {
                _progressDal.SavePosition(AuthHelper.CurrentUserId, lessonId, positionSeconds);
                return true;
            }
            catch (SqlException ex)
            {
                System.Diagnostics.Trace.TraceError(ex.ToString());
                error = SystemError;
                return false;
            }
        }

        /// <summary>
        /// Đánh dấu hoàn thành hoặc bỏ đánh dấu. positionSeconds &lt; 0 = giữ nguyên vị trí.
        /// percent: tiến độ mới của khóa học.
        /// </summary>
        public bool SetCompleted(int lessonId, bool completed, int positionSeconds,
                                 out int percent, out string error)
        {
            percent = 0;
            int courseId;
            if (!CanUpdateProgress(lessonId, out courseId, out error)) return false;

            if (positionSeconds > 86400) positionSeconds = 86400;
            try
            {
                percent = _progressDal.SetCompleted(AuthHelper.CurrentUserId, lessonId, courseId,
                                                    completed, positionSeconds);
                return true;
            }
            catch (SqlException ex)
            {
                System.Diagnostics.Trace.TraceError(ex.ToString());
                error = SystemError;
                return false;
            }
        }
    }
}
