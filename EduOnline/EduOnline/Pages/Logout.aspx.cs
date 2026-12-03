// File: Pages/Logout.aspx.cs
using System;
using EduOnline.Helpers;

namespace EduOnline.Pages
{
    public partial class Logout : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            AuthHelper.SignOut(); // xóa Session + cookie phiên
            Response.Redirect("~/Pages/Login.aspx?msg=loggedout");
        }
    }
}