// File: Student/MyCourses.aspx.cs
using System;
using System.Collections.Generic;
using EduOnline.BLL;
using EduOnline.Helpers;
using EduOnline.Models;

namespace EduOnline.Student
{
    // Chỉ Student được vào (StudentPage kiểm tra ở server)
    public partial class MyCourses : StudentPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;

            // StudentID lấy từ Session bên trong BLL
            List<EnrolledCourse> list = new EnrollmentBLL().GetMyCourses();
            rptCourses.DataSource = list;
            rptCourses.DataBind();
            pnlEmpty.Visible = list.Count == 0;
        }
    }
}
