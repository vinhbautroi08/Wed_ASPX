// File: BLL/CourseBLL.cs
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
    /// Nghiệp vụ khóa học. Quyền được kiểm tra tại đây (không chỉ ở giao diện):
    ///  - Instructor: chỉ thao tác trên khóa học của chính mình.
    ///  - Admin: duyệt, từ chối, xóa.
    /// Vòng đời: Draft -> Pending -> Published | Rejected.
    /// </summary>
    public class CourseBLL
    {
        private readonly CourseDAL _dal = new CourseDAL();
        private readonly CategoryDAL _categoryDal = new CategoryDAL();

        public static readonly string[] Levels = { "Cơ bản", "Trung bình", "Nâng cao" };

        private const string SystemError = "Hệ thống đang gặp sự cố, vui lòng thử lại sau.";
        private const string NoPermission = "Bạn không có quyền thực hiện thao tác này.";
        private const string NotAllowed =
            "Không thực hiện được: khóa học không tồn tại, không thuộc quyền của bạn hoặc không ở trạng thái phù hợp.";

        private static readonly string[] EditableStatuses = { "Draft", "Rejected" };

        private static bool IsAdmin
        {
            get { return AuthHelper.IsAuthenticated && AuthHelper.CurrentRole == RoleNames.Admin; }
        }

        private static bool IsInstructor
        {
            get { return AuthHelper.IsAuthenticated && AuthHelper.CurrentRole == RoleNames.Instructor; }
        }

        // =====================================================================
        //  ĐỌC DỮ LIỆU
        // =====================================================================

        /// <summary>Danh sách khóa học CÔNG KHAI: luôn chỉ lấy khóa học Published.</summary>
        public List<Course> SearchPublished(string keyword, int categoryId, string level,
                                            string sort, int page, int pageSize, out int total)
        {
            CourseFilter f = new CourseFilter
            {
                Status = "Published",
                Keyword = keyword,
                CategoryId = categoryId,
                Level = level,
                Sort = sort,
                Page = page,
                PageSize = pageSize
            };
            return _dal.Search(f, out total);
        }

        /// <summary>Danh sách cho Admin (mọi trạng thái, có lọc).</summary>
        public List<Course> SearchForAdmin(string status, string keyword, int categoryId,
                                           int page, int pageSize, out int total)
        {
            total = 0;
            if (!IsAdmin) return new List<Course>();

            CourseFilter f = new CourseFilter
            {
                Status = status,
                Keyword = keyword,
                CategoryId = categoryId,
                Page = page,
                PageSize = pageSize
            };
            return _dal.Search(f, out total);
        }

        /// <summary>Khóa học của chính giảng viên đang đăng nhập (InstructorID lấy từ Session).</summary>
        public List<Course> GetMyCourses(string status)
        {
            if (!IsInstructor) return new List<Course>();

            int total;
            CourseFilter f = new CourseFilter
            {
                InstructorId = AuthHelper.CurrentUserId,
                Status = status,
                PageSize = 100
            };
            return _dal.Search(f, out total);
        }

        /// <summary>
        /// Lấy khóa học để XEM. Khóa học Published ai cũng xem được;
        /// khóa học khác chỉ chủ sở hữu hoặc Admin xem được (xem trước).
        /// </summary>
        public Course GetForView(int courseId)
        {
            Course c = _dal.GetById(courseId);
            if (c == null) return null;
            if (c.Status == "Published") return c;
            if (AuthHelper.IsAuthenticated && (IsAdmin || c.InstructorID == AuthHelper.CurrentUserId)) return c;
            return null;
        }

        /// <summary>Lấy khóa học để SỬA: phải là của mình và đang ở Draft hoặc Rejected.</summary>
        public Course GetForEdit(int courseId, out string error)
        {
            error = null;
            Course c = IsInstructor ? _dal.GetById(courseId) : null;
            if (c == null || c.InstructorID != AuthHelper.CurrentUserId)
            {
                error = "Không tìm thấy khóa học của bạn.";
                return null;
            }
            if (Array.IndexOf(EditableStatuses, c.Status) < 0)
            {
                error = "Khóa học đang chờ duyệt hoặc đã xuất bản nên không thể chỉnh sửa.";
                return null;
            }
            return c;
        }

        public List<Section> GetOutline(int courseId)
        {
            return _dal.GetOutline(courseId);
        }

        public HomeStats GetHomeStats()
        {
            return _dal.GetHomeStats();
        }

        // =====================================================================
        //  GIẢNG VIÊN: TẠO / SỬA / GỬI DUYỆT / THU HỒI / XÓA
        // =====================================================================

        public bool Create(string name, string description, int categoryId, string level,
                           HttpPostedFile thumbnail, out int newCourseId, out string error)
        {
            newCourseId = 0;
            error = null;
            if (!IsInstructor) { error = NoPermission; return false; }

            name = Clean(name);
            description = Clean(description);
            if (!ValidateInput(name, description, level, out error)) return false;

            string savedThumb = null;
            try
            {
                Category cat = _categoryDal.GetById(categoryId);
                if (cat == null || !cat.Status)
                {
                    error = "Danh mục không hợp lệ.";
                    return false;
                }

                if (HasFile(thumbnail))
                {
                    savedThumb = FileHelper.SaveThumbnail(thumbnail, out error);
                    if (savedThumb == null) return false;
                }

                Course c = new Course
                {
                    CourseName = name,
                    Description = description,
                    Thumbnail = savedThumb,
                    CategoryID = categoryId,
                    InstructorID = AuthHelper.CurrentUserId,   // lấy từ Session, không nhận từ trình duyệt
                    Level = level
                };
                newCourseId = _dal.Insert(c);
                return true;
            }
            catch (SqlException ex)
            {
                FileHelper.DeleteThumbnail(savedThumb); // lưu DB lỗi thì bỏ file vừa tải lên
                System.Diagnostics.Trace.TraceError(ex.ToString());
                error = SystemError;
                return false;
            }
        }

        public bool Update(int courseId, string name, string description, int categoryId, string level,
                           HttpPostedFile thumbnail, out string error)
        {
            error = null;
            Course old = GetForEdit(courseId, out error);
            if (old == null) return false;

            name = Clean(name);
            description = Clean(description);
            if (!ValidateInput(name, description, level, out error)) return false;

            string savedThumb = null;
            try
            {
                // Cho phép giữ nguyên danh mục cũ dù đã bị ẩn; đổi sang danh mục khác thì phải đang hiển thị
                Category cat = _categoryDal.GetById(categoryId);
                if (cat == null || (!cat.Status && cat.CategoryID != old.CategoryID))
                {
                    error = "Danh mục không hợp lệ.";
                    return false;
                }

                string thumbPath = old.Thumbnail;
                if (HasFile(thumbnail))
                {
                    savedThumb = FileHelper.SaveThumbnail(thumbnail, out error);
                    if (savedThumb == null) return false;
                    thumbPath = savedThumb;
                }

                Course c = new Course
                {
                    CourseID = courseId,
                    CourseName = name,
                    Description = description,
                    Thumbnail = thumbPath,
                    CategoryID = categoryId,
                    InstructorID = AuthHelper.CurrentUserId,
                    Level = level
                };

                if (_dal.Update(c) == 0)
                {
                    FileHelper.DeleteThumbnail(savedThumb);
                    error = NotAllowed;
                    return false;
                }

                // Cập nhật thành công mới xóa ảnh cũ
                if (savedThumb != null) FileHelper.DeleteThumbnail(old.Thumbnail);
                return true;
            }
            catch (SqlException ex)
            {
                FileHelper.DeleteThumbnail(savedThumb);
                System.Diagnostics.Trace.TraceError(ex.ToString());
                error = SystemError;
                return false;
            }
        }

        /// <summary>
        /// Gửi duyệt: Draft/Rejected -> Pending (chỉ chủ khóa học).
        /// Khóa học phải có ít nhất 1 chương và 1 bài giảng.
        /// </summary>
        public bool Submit(int courseId, out string error)
        {
            error = null;
            if (!IsInstructor) { error = NoPermission; return false; }

            try
            {
                Course c = _dal.GetById(courseId);
                if (c == null || c.InstructorID != AuthHelper.CurrentUserId)
                {
                    error = NotAllowed;
                    return false;
                }
                if (c.LessonCount == 0)
                {
                    error = "Khóa học cần có ít nhất 1 chương và 1 bài giảng trước khi gửi duyệt. " +
                            "Hãy bấm \"Nội dung\" để thêm bài giảng.";
                    return false;
                }
            }
            catch (SqlException ex)
            {
                System.Diagnostics.Trace.TraceError(ex.ToString());
                error = SystemError;
                return false;
            }
            return Transition(courseId, "Pending", EditableStatuses, AuthHelper.CurrentUserId, out error);
        }

        /// <summary>Thu hồi yêu cầu duyệt: Pending -> Draft (chỉ chủ khóa học).</summary>
        public bool Withdraw(int courseId, out string error)
        {
            if (!IsInstructor) { error = NoPermission; return false; }
            return Transition(courseId, "Draft", new[] { "Pending" }, AuthHelper.CurrentUserId, out error);
        }

        // =====================================================================
        //  ADMIN: DUYỆT / TỪ CHỐI
        // =====================================================================

        /// <summary>Duyệt: Pending hoặc Rejected -> Published.</summary>
        public bool Approve(int courseId, out string error)
        {
            if (!IsAdmin) { error = NoPermission; return false; }
            return Transition(courseId, "Published", new[] { "Pending", "Rejected" }, null, out error);
        }

        /// <summary>Từ chối / gỡ xuất bản: Pending hoặc Published -> Rejected.</summary>
        public bool Reject(int courseId, out string error)
        {
            if (!IsAdmin) { error = NoPermission; return false; }
            return Transition(courseId, "Rejected", new[] { "Pending", "Published" }, null, out error);
        }

        // =====================================================================
        //  XÓA
        // =====================================================================

        /// <summary>
        /// Giảng viên: xóa khóa học của mình khi đang Draft/Rejected.
        /// Admin: xóa khóa học ở mọi trạng thái. Khóa học đã có học viên/bài kiểm tra/đánh giá thì không xóa được.
        /// </summary>
        public bool Delete(int courseId, out string error)
        {
            error = null;
            if (!IsAdmin && !IsInstructor) { error = NoPermission; return false; }

            try
            {
                Course c = _dal.GetById(courseId);
                if (c == null) { error = NotAllowed; return false; }

                int affected = IsAdmin
                    ? _dal.Delete(courseId, null, null)
                    : _dal.Delete(courseId, AuthHelper.CurrentUserId, EditableStatuses);

                if (affected == 0) { error = NotAllowed; return false; }

                FileHelper.DeleteThumbnail(c.Thumbnail);
                return true;
            }
            catch (SqlException ex)
            {
                // 547: còn dữ liệu liên quan (đăng ký học, bài kiểm tra, bài tập, đánh giá)
                if (ex.Number == 547)
                {
                    error = "Khóa học đã có dữ liệu liên quan (học viên, bài kiểm tra, bài tập hoặc đánh giá) " +
                            "nên không thể xóa. Hãy dùng \"Từ chối / Gỡ\" để ngừng hiển thị khóa học.";
                    return false;
                }
                System.Diagnostics.Trace.TraceError(ex.ToString());
                error = SystemError;
                return false;
            }
        }

        // =====================================================================
        //  HÀM DÙNG CHUNG
        // =====================================================================

        private bool Transition(int courseId, string newStatus, string[] from, int? ownerId, out string error)
        {
            error = null;
            try
            {
                if (_dal.ChangeStatus(courseId, newStatus, from, ownerId) == 0)
                {
                    error = NotAllowed;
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

        private static bool HasFile(HttpPostedFile f)
        {
            return f != null && f.ContentLength > 0;
        }

        private static string Clean(string s)
        {
            return (s ?? "").Trim();
        }

        private static bool ValidateInput(string name, string description, string level, out string error)
        {
            error = null;
            if (name.Length < 5 || name.Length > 200)
            {
                error = "Tên khóa học phải từ 5 đến 200 ký tự.";
                return false;
            }
            if (description.Length < 20 || description.Length > 5000)
            {
                error = "Mô tả khóa học phải từ 20 đến 5000 ký tự.";
                return false;
            }
            if (Array.IndexOf(Levels, level) < 0)
            {
                error = "Trình độ không hợp lệ.";
                return false;
            }
            return true;
        }
    }
}
