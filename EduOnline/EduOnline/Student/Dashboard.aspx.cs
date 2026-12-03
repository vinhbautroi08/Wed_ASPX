// File: Student/Dashboard.aspx.cs
using System;
using System.Collections.Generic;
using EduOnline.BLL;
using EduOnline.Helpers;
using EduOnline.Models;

namespace EduOnline.Student
{
    // Chỉ Student được vào (StudentPage kiểm tra ở server)
    public partial class Dashboard : StudentPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;

            lblName.Text = Server.HtmlEncode(AuthHelper.CurrentFullName);

            // Mọi dữ liệu lấy theo học viên đang đăng nhập (StudentID từ Session trong BLL)
            List<EnrolledCourse> courses = new EnrollmentBLL().GetMyCourses();
            List<Quiz> allQuizzes = new QuizBLL().GetMyQuizzes(0);
            List<Assignment> allAssignments = new AssignmentBLL().GetMyAssignments(0);

            // Bài kiểm tra cần làm: còn lượt và chưa đạt
            List<Quiz> quizTodo = new List<Quiz>();
            foreach (Quiz q in allQuizzes)
            {
                bool passed = q.BestPercent.HasValue && q.BestPercent.Value >= q.PassingScore;
                if (!passed && q.AttemptCount < q.MaxAttempts) quizTodo.Add(q);
            }

            // Bài tập chưa nộp và còn hạn
            List<Assignment> assignTodo = new List<Assignment>();
            foreach (Assignment a in allAssignments)
            {
                if (a.MySubmissionId == 0 && !a.IsOverdue) assignTodo.Add(a);
            }

            int lessonsDone = 0;
            foreach (EnrolledCourse c in courses) lessonsDone += c.CompletedLessons;

            lblEnrolled.Text = courses.Count.ToString();
            lblLessonsDone.Text = lessonsDone.ToString();
            lblQuizTodo.Text = quizTodo.Count.ToString();
            lblAssignTodo.Text = assignTodo.Count.ToString();

            pnlEmpty.Visible = courses.Count == 0;
            pnlData.Visible = courses.Count > 0;
            if (courses.Count == 0) return;

            // Danh sách "Tiếp tục học": khóa Published chưa xong và có bài học, tối đa 3
            List<EnrolledCourse> unfinished = new List<EnrolledCourse>();
            foreach (EnrolledCourse c in courses)
            {
                if (c.CourseStatus == "Published" && c.TotalLessons > 0 && c.ProgressPercent < 100)
                    unfinished.Add(c);
            }
            if (unfinished.Count > 3) unfinished = unfinished.GetRange(0, 3);
            pnlNoContinue.Visible = unfinished.Count == 0;
            rptContinue.DataSource = unfinished;
            rptContinue.DataBind();

            if (quizTodo.Count > 5) quizTodo = quizTodo.GetRange(0, 5);
            pnlNoQuiz.Visible = quizTodo.Count == 0;
            rptQuizzes.DataSource = quizTodo;
            rptQuizzes.DataBind();

            if (assignTodo.Count > 5) assignTodo = assignTodo.GetRange(0, 5);
            pnlNoAssign.Visible = assignTodo.Count == 0;
            rptAssignments.DataSource = assignTodo;
            rptAssignments.DataBind();

            // Biểu đồ tiến độ từng khóa học
            List<NamedValue> progress = new List<NamedValue>();
            foreach (EnrolledCourse c in courses)
                progress.Add(new NamedValue { Name = c.CourseName, Value = c.ProgressPercent });

            litCharts.Text = ChartHelper.ToScript(new List<ChartConfig>
            {
                ChartHelper.Single("chartProgress", "bar", "Tiến độ (%)", progress, true, true)
            });
        }
    }
}
