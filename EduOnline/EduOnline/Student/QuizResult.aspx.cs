// File: Student/QuizResult.aspx.cs
using System;
using EduOnline.BLL;
using EduOnline.Helpers;
using EduOnline.Models;

namespace EduOnline.Student
{
    /// <summary>
    /// Kết quả một lượt làm bài (?attemptId=...). Chỉ chủ lượt làm được xem, và chỉ sau khi đã chấm xong.
    /// Đáp án đúng chỉ hiện khi học viên đã đạt hoặc đã hết lượt làm.
    /// </summary>
    public partial class QuizResult : StudentPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;

            int attemptId;
            if (!int.TryParse(Request.QueryString["attemptId"], out attemptId)) attemptId = 0;

            string error;
            QuizResultData data = new QuizBLL().GetResult(attemptId, out error);
            if (data == null)
            {
                if (error == "IN_PROGRESS")
                {
                    Response.Redirect("~/Student/MyQuizzes.aspx");
                    return;
                }
                pnlResult.Visible = false;
                pnlError.Visible = true;
                lblError.Text = Server.HtmlEncode(error);
                return;
            }

            QuizAttempt a = data.Attempt;
            lblQuizName.Text = Server.HtmlEncode(data.Quiz.QuizName);
            lblScore.Text = InputHelper.ScoreText(a.Score) + " / " + InputHelper.ScoreText(a.TotalPoints);
            lblPercent.Text = a.Percent.ToString("0.#") + "%";

            if (a.Status == "TimedOut")
            {
                lblStatus.Text = "Hết giờ - bài không được tính điểm";
                lblStatus.CssClass = "badge fs-6 bg-danger";
            }
            else if (data.Passed)
            {
                lblStatus.Text = "Đạt";
                lblStatus.CssClass = "badge fs-6 bg-success";
            }
            else
            {
                lblStatus.Text = "Chưa đạt (yêu cầu từ " + InputHelper.ScoreText(data.Quiz.PassingScore) + "%)";
                lblStatus.CssClass = "badge fs-6 bg-warning text-dark";
            }

            lblDetail.Text = "Nộp lúc " + InputHelper.DateTimeText(a.SubmittedAt) +
                             " · Còn " + data.AttemptsLeft + " lượt làm bài";

            hlRetry.Visible = data.AttemptsLeft > 0 && !data.Passed;
            hlRetry.NavigateUrl = "~/Student/TakeQuiz.aspx?quizId=" + a.QuizID;
            pnlNote.Visible = !data.ShowCorrect;

            rptReview.DataSource = data.Review;
            rptReview.DataBind();
            rptReview.Visible = a.Status == "Submitted"; // bài hết giờ không có chi tiết
        }
    }
}
