// File: BLL/ReviewBLL.cs
using System.Collections.Generic;
using System.Data.SqlClient;
using EduOnline.DAL;
using EduOnline.Helpers;
using EduOnline.Models;

namespace EduOnline.BLL
{
    /// <summary>
    /// Đánh giá khóa học: chỉ học viên ĐÃ ĐĂNG KÝ mới được đánh giá (1-5 sao), mỗi người một đánh giá
    /// cho mỗi khóa học (gửi lại sẽ cập nhật). Admin kiểm duyệt (xóa) đánh giá không phù hợp.
    /// </summary>
    public class ReviewBLL
    {
        private readonly ReviewDAL _dal = new ReviewDAL();
        private readonly CourseDAL _courseDal = new CourseDAL();
        private readonly EnrollmentDAL _enrollDal = new EnrollmentDAL();

        private const string SystemError = "Hệ thống đang gặp sự cố, vui lòng thử lại sau.";

        private static bool IsStudent
        {
            get { return AuthHelper.IsAuthenticated && AuthHelper.CurrentRole == RoleNames.Student; }
        }

        private static bool IsAdmin
        {
            get { return AuthHelper.IsAuthenticated && AuthHelper.CurrentRole == RoleNames.Admin; }
        }

        /// <summary>Danh sách đánh giá của một khóa học (trang gọi chỉ sau khi đã kiểm tra quyền xem khóa học).</summary>
        public List<Review> GetCourseReviews(int courseId)
        {
            return _dal.GetByCourse(courseId);
        }

        /// <summary>Học viên được đánh giá khi: khóa học Published và đã đăng ký.</summary>
        public bool CanReview(int courseId)
        {
            if (!IsStudent) return false;
            Course c = _courseDal.GetById(courseId);
            return c != null && c.Status == "Published" && _enrollDal.IsEnrolled(AuthHelper.CurrentUserId, courseId);
        }

        /// <summary>Đánh giá hiện có của chính học viên (để điền sẵn vào form), hoặc null.</summary>
        public Review GetMyReview(int courseId)
        {
            return IsStudent ? _dal.GetMine(courseId, AuthHelper.CurrentUserId) : null;
        }

        public bool SaveReview(int courseId, int rating, string comment, out string error)
        {
            error = null;
            if (!CanReview(courseId))
            {
                error = "Chỉ học viên đã đăng ký khóa học mới được đánh giá.";
                return false;
            }
            if (rating < 1 || rating > 5)
            {
                error = "Điểm đánh giá phải từ 1 đến 5 sao.";
                return false;
            }
            comment = (comment ?? "").Trim();
            if (comment.Length > 1000)
            {
                error = "Nhận xét tối đa 1000 ký tự.";
                return false;
            }

            int studentId = AuthHelper.CurrentUserId; // luôn lấy từ Session
            try
            {
                try
                {
                    _dal.Save(courseId, studentId, rating, comment);
                }
                catch (SqlException ex)
                {
                    // 2627: hai yêu cầu gửi cùng lúc -> thử lại một lần (lần này sẽ cập nhật)
                    if (ex.Number != 2627 && ex.Number != 2601) throw;
                    _dal.Save(courseId, studentId, rating, comment);
                }
                return true;
            }
            catch (SqlException ex)
            {
                System.Diagnostics.Trace.TraceError(ex.ToString());
                error = SystemError;
                return false;
            }
        }

        // ---------- Admin ----------
        public List<Review> SearchForAdmin(string keyword, int rating, int page, int pageSize, out int total)
        {
            total = 0;
            if (!IsAdmin) return new List<Review>();
            return _dal.Search(keyword, rating, page, pageSize, out total);
        }

        public bool Delete(int reviewId, out string error)
        {
            error = null;
            if (!IsAdmin)
            {
                error = "Bạn không có quyền thực hiện thao tác này.";
                return false;
            }
            try
            {
                if (!_dal.Delete(reviewId))
                {
                    error = "Không tìm thấy đánh giá.";
                    return false;
                }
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
