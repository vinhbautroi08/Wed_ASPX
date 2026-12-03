// File: BLL/DashboardBLL.cs
using System.Collections.Generic;
using EduOnline.DAL;
using EduOnline.Helpers;
using EduOnline.Models;

namespace EduOnline.BLL
{
    /// <summary>Số liệu dashboard. Mỗi hàm kiểm tra vai trò; InstructorID luôn lấy từ Session.</summary>
    public class DashboardBLL
    {
        private readonly DashboardDAL _dal = new DashboardDAL();

        private static bool IsAdmin
        {
            get { return AuthHelper.IsAuthenticated && AuthHelper.CurrentRole == RoleNames.Admin; }
        }

        private static bool IsInstructor
        {
            get { return AuthHelper.IsAuthenticated && AuthHelper.CurrentRole == RoleNames.Instructor; }
        }

        public AdminStats GetAdminStats()
        {
            if (!IsAdmin) return null;
            AdminStats s = _dal.GetAdminStats();

            // Đổi mã trạng thái sang tiếng Việt để hiển thị trên biểu đồ
            foreach (NamedValue v in s.CoursesByStatus) v.Name = FormatHelper.StatusText(v.Name);
            return s;
        }

        public InstructorStats GetInstructorStats()
        {
            if (!IsInstructor) return null;
            return _dal.GetInstructorStats(AuthHelper.CurrentUserId);
        }

        /// <summary>Học viên của các khóa học do giảng viên đang đăng nhập tạo.</summary>
        public List<StudentProgressRow> GetMyStudents(int courseId)
        {
            if (!IsInstructor) return new List<StudentProgressRow>();
            return _dal.GetInstructorStudents(AuthHelper.CurrentUserId, courseId);
        }
    }
}
