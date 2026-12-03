// File: InstructorMaster.master.cs
using System;
using EduOnline.Helpers;

namespace EduOnline
{
    public partial class InstructorMaster : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            lblUser.Text = Server.HtmlEncode(AuthHelper.CurrentFullName);
        }
    }
}
