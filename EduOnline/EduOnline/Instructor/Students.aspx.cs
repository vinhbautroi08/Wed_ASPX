// File: Instructor/Students.aspx.cs
using System;
using System.Collections.Generic;
using System.Web.UI.WebControls;
using EduOnline.BLL;
using EduOnline.Helpers;
using EduOnline.Models;

namespace EduOnline.Instructor
{
    /// <summary>Giảng viên xem học viên đã đăng ký khóa học của mình và tiến độ học tập.</summary>
    public partial class Students : InstructorPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;

            ddlCourse.Items.Add(new ListItem("Tất cả khóa học của tôi", "0"));
            foreach (Course c in new CourseBLL().GetMyCourses(""))
                ddlCourse.Items.Add(new ListItem(c.CourseName, c.CourseID.ToString()));
            LoadList();
        }

        protected void ddlCourse_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadList();
        }

        private void LoadList()
        {
            int courseId;
            int.TryParse(ddlCourse.SelectedValue, out courseId);

            // InstructorID lấy từ Session trong BLL; courseId chỉ để lọc, không mở rộng quyền xem
            List<StudentProgressRow> list = new DashboardBLL().GetMyStudents(courseId);
            rptStudents.DataSource = list;
            rptStudents.DataBind();
            pnlEmpty.Visible = list.Count == 0;

            int done = 0;
            foreach (StudentProgressRow r in list) if (r.EnrollStatus == "Completed") done++;
            lblSummary.Text = list.Count + " lượt đăng ký · " + done + " đã hoàn thành khóa học";
        }
    }
}
