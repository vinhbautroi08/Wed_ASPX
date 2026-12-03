// File: Pages/Profile.aspx.cs
using System;
using EduOnline.BLL;
using EduOnline.Helpers;

namespace EduOnline.Pages
{
    // Kế thừa AuthenticatedPage: bắt buộc đăng nhập, mọi vai trò đều được vào
    public partial class Profile : AuthenticatedPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            hlHome.NavigateUrl = AuthHelper.GetHomeUrl(AuthHelper.CurrentRole);
            if (!IsPostBack) LoadProfile();
        }

        private void LoadProfile()
        {
            // UserID lấy từ Session, KHÔNG nhận từ trình duyệt
            var user = new UserBLL().GetById(AuthHelper.CurrentUserId);
            if (user == null)
            {
                AuthHelper.SignOut();
                Response.Redirect("~/Pages/Login.aspx");
                return;
            }
            lblEmail.Text = Server.HtmlEncode(user.Email);
            lblRole.Text = Server.HtmlEncode(AuthHelper.GetRoleDisplayName(user.RoleName));
            txtFullName.Text = user.FullName;
            txtPhone.Text = user.Phone;
        }

        protected void btnSaveInfo_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            string error;
            if (new UserBLL().UpdateProfile(AuthHelper.CurrentUserId, txtFullName.Text, txtPhone.Text, out error))
            {
                LoadProfile();
                // Cập nhật tên hiển thị trong Session
                AuthHelper.SetFullName(txtFullName.Text.Trim());
                ShowMessage("Đã cập nhật thông tin cá nhân.", true);
            }
            else
            {
                ShowMessage(error, false);
            }
        }

        protected void btnChangePassword_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            string error;
            if (new UserBLL().ChangePassword(AuthHelper.CurrentUserId, txtOldPassword.Text,
                                             txtNewPassword.Text, txtConfirmPassword.Text, out error))
            {
                ShowMessage("Đổi mật khẩu thành công.", true);
            }
            else
            {
                ShowMessage(error, false);
            }
        }

        private void ShowMessage(string text, bool success)
        {
            pnlMessage.Visible = true;
            pnlMessage.CssClass = "alert " + (success ? "alert-success" : "alert-danger");
            lblMessage.Text = Server.HtmlEncode(text);
        }
    }
}