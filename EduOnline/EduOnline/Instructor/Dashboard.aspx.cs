// File: Instructor/Dashboard.aspx.cs
using System;
using System.Collections.Generic;
using EduOnline.BLL;
using EduOnline.Helpers;
using EduOnline.Models;

namespace EduOnline.Instructor
{
    // Chỉ Instructor được vào (InstructorPage kiểm tra ở server)
    public partial class Dashboard : InstructorPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;

            lblName.Text = Server.HtmlEncode(AuthHelper.CurrentFullName);

            // InstructorID lấy từ Session bên trong BLL; chỉ thống kê khóa học của chính giảng viên
            InstructorStats s = new DashboardBLL().GetInstructorStats();
            if (s == null) return;

            lblCourses.Text = s.TotalCourses.ToString("N0");
            lblPublished.Text = s.PublishedCourses.ToString("N0");
            lblStudents.Text = s.StudentCount.ToString("N0");
            lblUngraded.Text = s.UngradedCount.ToString("N0");
            lblAvgQuiz.Text = s.AvgQuizPercent.HasValue ? s.AvgQuizPercent.Value.ToString("0.#") + "%" : "—";

            pnlNoQuiz.Visible = s.QuizAverages.Count == 0;
            pnlNoRecent.Visible = s.RecentUngraded.Count == 0;
            rptRecent.DataSource = s.RecentUngraded;
            rptRecent.DataBind();

            List<ChartConfig> charts = new List<ChartConfig>
            {
                ChartHelper.Single("chartStudents", "bar", "Học viên", s.StudentsPerCourse, false, false),
                ChartHelper.Single("chartQuiz", "bar", "Điểm trung bình (%)", s.QuizAverages, false, true)
            };
            litCharts.Text = ChartHelper.ToScript(charts);
        }
    }
}
