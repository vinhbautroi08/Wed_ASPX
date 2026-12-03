// File: Pages/Register.aspx.cs
using System;
using EduOnline.BLL;
using EduOnline.Helpers;

namespace EduOnline.Pages
{
    public partial class Register : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Đã đăng nhập thì không cần đăng ký
            if (!IsPostBack && AuthHelper.IsAuthenticated)
            {
                Response.Redirect(AuthHelper.GetHomeUrl(AuthHelper.CurrentRole));
            }
        }

        protected void btnRegister_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            string error;
            // Không có tham số vai trò: BLL luôn tạo tài khoản Student
            bool ok = new UserBLL().Register(txtFullName.Text, txtEmail.Text, txtPhone.Text,
                                             txtPassword.Text, txtConfirm.Text, out error);
            if (!ok)
            {
                pnlMessage.Visible = true;
                lblMessage.Text = Server.HtmlEncode(error);
                return;
            }
            Response.Redirect("~/Pages/Login.aspx?registered=1");
        }
    }
}