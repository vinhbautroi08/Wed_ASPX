// File: Helpers/AuthHelper.cs
using System;
using System.Web;
using System.Web.SessionState;
using EduOnline.Models;

namespace EduOnline.Helpers
{
    /// <summary>Tên 3 vai trò, khớp với bảng Roles trong database.</summary>
    public static class RoleNames
    {
        public const string Admin = "Admin";
        public const string Instructor = "Instructor";
        public const string Student = "Student";
    }

    /// <summary>Quản lý phiên đăng nhập bằng Session.</summary>
    public static class AuthHelper
    {
        private const string KeyUserId = "UserID";
        private const string KeyFullName = "FullName";
        private const string KeyEmail = "Email";
        private const string KeyRole = "Role";

        private static HttpSessionState Sess
        {
            get { return HttpContext.Current.Session; }
        }

        public static bool IsAuthenticated
        {
            get { return Sess != null && Sess[KeyUserId] != null; }
        }

        public static int CurrentUserId
        {
            get { return IsAuthenticated ? (int)Sess[KeyUserId] : 0; }
        }

        public static string CurrentFullName
        {
            get { return IsAuthenticated ? (string)Sess[KeyFullName] : null; }
        }

        public static string CurrentRole
        {
            get { return IsAuthenticated ? (string)Sess[KeyRole] : null; }
        }

        /// <summary>Lưu thông tin tối thiểu vào Session sau khi đăng nhập thành công.</summary>
        public static void SignIn(User user)
        {
            Sess.Clear(); // xóa dữ liệu cũ của phiên trước đó
            Sess[KeyUserId] = user.UserID;
            Sess[KeyFullName] = user.FullName;
            Sess[KeyEmail] = user.Email;
            Sess[KeyRole] = user.RoleName;
        }

        public static void SetFullName(string fullName)
        {
            if (IsAuthenticated) Sess[KeyFullName] = fullName;
        }

        /// <summary>Đăng xuất: xóa Session và cookie phiên.</summary>
        public static void SignOut()
        {
            HttpContext ctx = HttpContext.Current;
            ctx.Session.Clear();
            ctx.Session.Abandon();
            HttpCookie cookie = new HttpCookie("ASP.NET_SessionId", "");
            cookie.Expires = DateTime.UtcNow.AddYears(-1);
            ctx.Response.Cookies.Add(cookie);
        }

        /// <summary>Trang chủ của từng vai trò sau khi đăng nhập.</summary>
        public static string GetHomeUrl(string role)
        {
            switch (role)
            {
                case RoleNames.Admin: return "~/Admin/Dashboard.aspx";
                case RoleNames.Instructor: return "~/Instructor/Dashboard.aspx";
                case RoleNames.Student: return "~/Student/Dashboard.aspx";
                default: return "~/Pages/Login.aspx";
            }
        }

        public static string GetRoleDisplayName(string role)
        {
            switch (role)
            {
                case RoleNames.Admin: return "Quản trị viên";
                case RoleNames.Instructor: return "Giảng viên";
                case RoleNames.Student: return "Học viên";
                default: return "";
            }
        }

        /// <summary>
        /// Chỉ chấp nhận đường dẫn nội bộ của website để tránh lỗi Open Redirect
        /// (ví dụ ReturnUrl=//evil.com hoặc http://evil.com bị từ chối).
        /// </summary>
        public static bool IsLocalUrl(string url)
        {
            if (string.IsNullOrEmpty(url)) return false;
            if (url[0] == '/')
            {
                return url.Length == 1 || (url[1] != '/' && url[1] != '\\');
            }
            return url.Length > 1 && url[0] == '~' && url[1] == '/';
        }
    }
}