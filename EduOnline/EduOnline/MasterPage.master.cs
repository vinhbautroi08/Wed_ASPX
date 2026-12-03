// File: MasterPage.master.cs
using System;
using EduOnline.Helpers;

namespace EduOnline
{
    public partial class MasterPage : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            bool loggedIn = AuthHelper.IsAuthenticated;
            pnlGuest.Visible = !loggedIn;
            pnlUser.Visible = loggedIn;

            if (loggedIn)
            {
                lblUserName.Text = Server.HtmlEncode(AuthHelper.CurrentFullName);
                lblRole.Text = Server.HtmlEncode(AuthHelper.GetRoleDisplayName(AuthHelper.CurrentRole));
                hlDashboard.NavigateUrl = AuthHelper.GetHomeUrl(AuthHelper.CurrentRole);
            }
        }
    }
}
