// File: Pages/Home.aspx.cs
using System;
using System.Collections.Generic;
using EduOnline.BLL;
using EduOnline.Models;

namespace EduOnline.Pages
{
    public partial class Home : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;

            CourseBLL courseBll = new CourseBLL();

            // Số liệu thống kê lấy từ database
            HomeStats stats = courseBll.GetHomeStats();
            lblCourses.Text = stats.CourseCount.ToString("N0");
            lblLessons.Text = stats.LessonCount.ToString("N0");
            lblInstructors.Text = stats.InstructorCount.ToString("N0");
            lblStudents.Text = stats.StudentCount.ToString("N0");

            // Danh mục đang hiển thị
            rptCategories.DataSource = new CategoryBLL().GetActive();
            rptCategories.DataBind();

            // Khóa học nổi bật (nhiều học viên nhất) và mới nhất: chỉ khóa học Published
            int total;
            List<Course> popular = courseBll.SearchPublished("", 0, "", "popular", 1, 6, out total);
            cgPopular.Courses = popular;

            List<Course> newest = courseBll.SearchPublished("", 0, "", "new", 1, 6, out total);
            cgNewest.Courses = newest;
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            string q = txtSearch.Text.Trim();
            if (q.Length > 100) q = q.Substring(0, 100);
            Response.Redirect("~/Pages/Courses.aspx" + (q.Length > 0 ? "?q=" + Server.UrlEncode(q) : ""));
        }
    }
}
