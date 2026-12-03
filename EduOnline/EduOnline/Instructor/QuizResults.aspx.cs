// File: Instructor/QuizResults.aspx.cs
using System;
using System.Collections.Generic;
using EduOnline.BLL;
using EduOnline.Helpers;
using EduOnline.Models;

namespace EduOnline.Instructor
{
    /// <summary>Giảng viên xem kết quả làm bài của học viên (?quizId=...).</summary>
    public partial class QuizResults : InstructorPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;

            int quizId;
            if (!int.TryParse(Request.QueryString["quizId"], out quizId)) quizId = 0;

            QuizBLL bll = new QuizBLL();
            Course course;
            string error;
            Quiz quiz = bll.GetQuizForManage(quizId, out course, out error);
            if (quiz == null)
            {
                Response.Redirect("~/Instructor/MyCourses.aspx");
                return;
            }

            hlBack.NavigateUrl = "~/Instructor/ManageQuizzes.aspx?courseId=" + quiz.CourseID;
            lblQuizName.Text = Server.HtmlEncode(quiz.QuizName);

            List<QuizAttempt> attempts = bll.GetAttemptsForManage(quizId);
            rptAttempts.DataSource = attempts;
            rptAttempts.DataBind();
            pnlEmpty.Visible = attempts.Count == 0;

            // Thống kê nhanh: số lượt đã nộp và điểm trung bình
            decimal sum = 0;
            int submitted = 0;
            foreach (QuizAttempt a in attempts)
            {
                if (a.Status == "Submitted") { submitted++; sum += a.Percent; }
            }
            lblSummary.Text = attempts.Count + " lượt làm" +
                              (submitted > 0 ? " · điểm trung bình " + (sum / submitted).ToString("0.#") + "%" : "");
        }
    }
}
