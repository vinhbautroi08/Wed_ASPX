// File: Student/TakeQuiz.aspx.cs
using System;
using System.Collections.Generic;
using System.Web.UI.WebControls;
using EduOnline.BLL;
using EduOnline.Helpers;
using EduOnline.Models;

namespace EduOnline.Student
{
    /// <summary>
    /// Làm bài trắc nghiệm (?quizId=...). Câu hỏi gửi xuống trình duyệt KHÔNG chứa đáp án đúng.
    /// Thời gian được tính ở server; trình duyệt chỉ hiển thị đồng hồ đếm ngược.
    /// </summary>
    public partial class TakeQuiz : StudentPage
    {
        /// <summary>Số giây còn lại theo giờ máy chủ (dùng cho đồng hồ đếm ngược).</summary>
        protected int RemainingSeconds { get; private set; }

        private int QuizId
        {
            get
            {
                int id;
                return int.TryParse(Request.QueryString["quizId"], out id) && id > 0 ? id : 0;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;

            string error;
            TakeQuizData data = new QuizBLL().StartOrResume(QuizId, out error);
            if (data == null)
            {
                ShowError(error);
                return;
            }

            RemainingSeconds = data.Attempt.RemainingSeconds;
            lblQuizName.Text = Server.HtmlEncode(data.Quiz.QuizName);
            lblInfo.Text = Server.HtmlEncode(data.Quiz.Description ?? "") +
                           " (Lượt làm bài thứ " + data.AttemptNumber + "/" + data.Quiz.MaxAttempts + ")";
            Title = data.Quiz.QuizName + " - EduOnline";

            rptQuestions.DataSource = data.Questions;
            rptQuestions.DataBind();
        }

        protected void rptQuestions_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType != ListItemType.Item && e.Item.ItemType != ListItemType.AlternatingItem) return;

            Question q = (Question)e.Item.DataItem;
            Repeater rptAnswers = (Repeater)e.Item.FindControl("rptAnswers");
            rptAnswers.DataSource = q.Answers;
            rptAnswers.DataBind();
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            // Đọc các đáp án đã chọn: tên trường q_<QuestionID>, giá trị <AnswerID>.
            // Dữ liệu từ trình duyệt chỉ là "đề xuất"; BLL/DAL kiểm tra AnswerID thuộc đúng câu hỏi.
            Dictionary<int, int> selected = new Dictionary<int, int>();
            foreach (string key in Request.Form.AllKeys)
            {
                if (key == null || !key.StartsWith("q_")) continue;
                int questionId, answerId;
                if (int.TryParse(key.Substring(2), out questionId) &&
                    int.TryParse(Request.Form[key], out answerId))
                {
                    selected[questionId] = answerId;
                }
            }

            int attemptId;
            string error;
            if (new QuizBLL().Submit(QuizId, selected, out attemptId, out error))
            {
                Response.Redirect("~/Student/QuizResult.aspx?attemptId=" + attemptId);
                return;
            }
            ShowError(error);
        }

        private void ShowError(string message)
        {
            pnlQuiz.Visible = false;
            pnlError.Visible = true;
            lblError.Text = Server.HtmlEncode(message);
        }
    }
}
