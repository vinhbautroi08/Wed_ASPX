// File: BLL/UserAdminBLL.cs
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using EduOnline.DAL;
using EduOnline.Helpers;
using EduOnline.Models;

namespace EduOnline.BLL
{
    /// <summary>Quản lý người dùng (chỉ Admin): tìm kiếm, khóa / mở khóa, cấp hoặc thu hồi quyền giảng viên.</summary>
    public class UserAdminBLL
    {
        private readonly UserAdminDAL _dal = new UserAdminDAL();

        private const string SystemError = "Hệ thống đang gặp sự cố, vui lòng thử lại sau.";
        private const string NoPermission = "Bạn không có quyền thực hiện thao tác này.";

        private static bool IsAdmin
        {
            get { return AuthHelper.IsAuthenticated && AuthHelper.CurrentRole == RoleNames.Admin; }
        }

        public List<AdminUserRow> Search(string role, string status, string keyword,
                                         int page, int pageSize, out int total)
        {
            total = 0;
            if (!IsAdmin) return new List<AdminUserRow>();
            return _dal.Search(role, status, keyword, page, pageSize, out total);
        }

        /// <summary>Khóa hoặc mở khóa. Không áp dụng cho tài khoản Admin (kể cả chính mình).</summary>
        public bool SetActive(int userId, bool active, out string error)
        {
            error = null;
            if (!IsAdmin) { error = NoPermission; return false; }
            if (userId == AuthHelper.CurrentUserId)
            {
                error = "Bạn không thể tự khóa tài khoản của mình.";
                return false;
            }
            try
            {
                if (_dal.SetStatus(userId, active) == 0)
                {
                    error = "Không thể thay đổi: tài khoản không tồn tại hoặc là tài khoản Admin.";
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

        /// <summary>Cấp quyền Giảng viên cho học viên (promote = true) hoặc đưa về Học viên (false).</summary>
        public bool SetInstructor(int userId, bool promote, out string error)
        {
            error = null;
            if (!IsAdmin) { error = NoPermission; return false; }
            if (userId == AuthHelper.CurrentUserId)
            {
                error = "Bạn không thể đổi vai trò của chính mình.";
                return false;
            }
            try
            {
                if (_dal.SetRole(userId, promote ? RoleNames.Instructor : RoleNames.Student) == 0)
                {
                    error = promote
                        ? "Không thể cấp quyền: tài khoản không tồn tại hoặc không phải học viên."
                        : "Không thể thu hồi: giảng viên này đã tạo khóa học (hãy khóa tài khoản thay vì thu hồi quyền).";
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
