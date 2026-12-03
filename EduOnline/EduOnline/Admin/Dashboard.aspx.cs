// File: Admin/Dashboard.aspx.cs
using System;
using System.Collections.Generic;
using EduOnline.BLL;
using EduOnline.Helpers;
using EduOnline.Models;

namespace EduOnline.Admin
{
    // Chỉ Admin được vào (AdminPage kiểm tra ở server)
    public partial class Dashboard : AdminPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;

            lblName.Text = Server.HtmlEncode(AuthHelper.CurrentFullName);

            // Toàn bộ số liệu lấy từ database
            AdminStats s = new DashboardBLL().GetAdminStats();
            if (s == null) return;

            lblUsers.Text = s.TotalUsers.ToString("N0");
            lblStudents.Text = s.StudentCount.ToString("N0");
            lblInstructors.Text = s.InstructorCount.ToString("N0");
            lblCourses.Text = s.TotalCourses.ToString("N0");
            lblPending.Text = s.PendingCourses.ToString("N0");
            lblPublished.Text = s.PublishedCourses.ToString("N0");
            lblEnrollments.Text = s.EnrollmentCount.ToString("N0");
            lblReviews.Text = s.ReviewCount.ToString("N0");

            ChartConfig trend = ChartHelper.Single("chartTrend", "line", "Lượt đăng ký học", s.EnrollmentsByMonth, false, false);
            ChartHelper.AddSeries(trend, "Người dùng mới", s.NewUsersByMonth);

            List<ChartConfig> charts = new List<ChartConfig>
            {
                trend,
                ChartHelper.Single("chartStatus", "doughnut", "Khóa học", s.CoursesByStatus, false, false),
                ChartHelper.Single("chartTop", "bar", "Học viên", s.TopCourses, true, false)
            };
            litCharts.Text = ChartHelper.ToScript(charts);
        }
    }
}
