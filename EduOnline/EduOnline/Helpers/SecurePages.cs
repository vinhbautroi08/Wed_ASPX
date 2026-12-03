// File: Helpers/SecurePages.cs
using System;
using System.Web;
using System.Web.UI;
using EduOnline.BLL;

namespace EduOnline.Helpers
{
    /// <summary>
    /// Lớp trang cơ sở: yêu cầu đã đăng nhập. Kiểm tra ở SERVER trước khi trang chạy.
    /// Trang nào cần bảo vệ thì kế thừa lớp này (hoặc lớp con theo vai trò).
    /// </summary>
    public class AuthenticatedPage : Page
    {
        /// <summary>null = mọi người dùng đã đăng nhập đều được vào.</summary>
        protected virtual string[] AllowedRoles
        {
            get { return null; }
        }

        protected override void OnInit(EventArgs e)
        {
            base.OnInit(e);

            // Không cho trình duyệt lưu cache trang đã đăng nhập (nút Back sau khi đăng xuất)
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.Cache.SetNoStore();

            // 1. Chưa đăng nhập -> chuyển sang trang đăng nhập, nhớ địa chỉ để quay lại
            if (!AuthHelper.IsAuthenticated)
            {
                Response.Redirect("~/Pages/Login.aspx?ReturnUrl=" + Server.UrlEncode(Request.RawUrl), true);
                return;
            }

            // 2. Tài khoản bị khóa sau khi đăng nhập -> hủy phiên ngay
            if (!new UserBLL().IsAccountActive(AuthHelper.CurrentUserId))
            {
                AuthHelper.SignOut();
                Response.Redirect("~/Pages/Login.aspx?msg=locked", true);
                return;
            }

            // 3. Sai vai trò -> trang từ chối truy cập
            string[] roles = AllowedRoles;
            if (roles != null && Array.IndexOf(roles, AuthHelper.CurrentRole) < 0)
            {
                Response.Redirect("~/Pages/AccessDenied.aspx", true);
            }
        }
    }

    /// <summary>Chỉ Admin được vào.</summary>
    public class AdminPage : AuthenticatedPage
    {
        protected override string[] AllowedRoles
        {
            get { return new[] { RoleNames.Admin }; }
        }
    }

    /// <summary>Chỉ Instructor được vào.</summary>
    public class InstructorPage : AuthenticatedPage
    {
        protected override string[] AllowedRoles
        {
            get { return new[] { RoleNames.Instructor }; }
        }
    }

    /// <summary>Chỉ Student được vào.</summary>
    public class StudentPage : AuthenticatedPage
    {
        protected override string[] AllowedRoles
        {
            get { return new[] { RoleNames.Student }; }
        }
    }
}