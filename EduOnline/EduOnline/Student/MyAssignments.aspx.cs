// File: Student/MyAssignments.aspx.cs
using System;
using System.Collections.Generic;
using EduOnline.BLL;
using EduOnline.Helpers;
using EduOnline.Models;

namespace EduOnline.Student
{
    // Chỉ Student được vào. Có thể lọc theo khóa học: ?courseId=...
    public partial class MyAssignments : StudentPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;

            int courseId;
            if (!int.TryParse(Request.QueryString["courseId"], out courseId)) courseId = 0;

            List<Assignment> list = new AssignmentBLL().GetMyAssignments(courseId);
            rptAssignments.DataSource = list;
            rptAssignments.DataBind();
            pnlEmpty.Visible = list.Count == 0;
        }
    }
}
