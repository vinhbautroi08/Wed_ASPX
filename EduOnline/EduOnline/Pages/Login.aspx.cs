// File: Pages/Login.aspx.cs
using System;
using EduOnline.BLL;
using EduOnline.Helpers;
using AppUser = EduOnline.Models.User;

namespace EduOnline.Pages
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;

            // Đã đăng nhập rồi thì chuyển thẳng về trang của vai trò
            if (AuthHelper.IsAuthenticated)
            {
                Response.Redirect(AuthHelper.GetHomeUrl(AuthHelper.CurrentRole));
                return;
            }

            // Thông báo từ các trang khác chuyển sang
            switch (Request.QueryString["msg"])
            {
                case "locked":
                    ShowMessage("Tài khoản của bạn đã bị khóa hoặc không còn hiệu lực.", "alert-warning");
                    break;
                case "loggedout":
                    ShowMessage("Bạn đã đăng xuất.", "alert-info");
                    break;
            }
            if (Request.QueryString["registered"] == "1")
            {
                ShowMessage("Đăng ký thành công! Hãy đăng nhập để bắt đầu học.", "alert-success");
            }
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            string error;
            AppUser user = new UserBLL().Login(txtEmail.Text, txtPassword.Text, out error);
            if (user == null)
            {
                ShowMessage(error, "alert-danger");
                return;
            }

            AuthHelper.SignIn(user);

            // Quay lại trang đang xem dở nếu là địa chỉ nội bộ, ngược lại về trang theo vai trò
            string returnUrl = Request.QueryString["ReturnUrl"];
            if (AuthHelper.IsLocalUrl(returnUrl))
                Response.Redirect(returnUrl);
            else
                Response.Redirect(AuthHelper.GetHomeUrl(user.RoleName));
        }

        private void ShowMessage(string text, string cssClass)
        {
            pnlMessage.Visible = true;
            pnlMessage.CssClass = "alert " + cssClass;
            lblMessage.Text = Server.HtmlEncode(text); // luôn encode khi hiển thị
        }
    }
}