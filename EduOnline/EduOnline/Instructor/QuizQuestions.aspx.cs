// File: Instructor/QuizQuestions.aspx.cs
using System;
using System.Collections.Generic;
using System.Web.UI.WebControls;
using EduOnline.BLL;
using EduOnline.Helpers;
using EduOnline.Models;

namespace EduOnline.Instructor
{
    /// <summary>Thêm / sửa / xóa / sắp xếp câu hỏi và đáp án của một bài kiểm tra (?quizId=...).</summary>
    public partial class QuizQuestions : InstructorPage
    {
        private readonly QuizBLL _bll = new QuizBLL();
        private Quiz _quiz;

        /// <summary>Bài đã có lượt làm: khóa chỉnh sửa (dùng trong template .aspx).</summary>
        protected bool QuizLocked { get; private set; }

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
            Course course;
            string error;
            _quiz = _bll.GetQuizForManage(QuizId, out course, out error);
            if (_quiz == null)
            {
                Response.Redirect("~/Instructor/MyCourses.aspx");
                return;
            }
            hlBack.NavigateUrl = "~/Instructor/ManageQuizzes.aspx?courseId=" + _quiz.CourseID;
            QuizLocked = _bll.IsLocked(QuizId);

            if (!IsPostBack)
            {
                lblQuizName.Text = Server.HtmlEncode(_quiz.QuizName);
                ddlCorrect.Items.Add(new ListItem("Đáp án A", "0"));
                ddlCorrect.Items.Add(new ListItem("Đáp án B", "1"));
                ddlCorrect.Items.Add(new ListItem("Đáp án C", "2"));
                ddlCorrect.Items.Add(new ListItem("Đáp án D", "3"));
                LoadList();
            }
        }

        private void LoadList()
        {
            QuizLocked = _bll.IsLocked(QuizId);
            pnlLocked.Visible = QuizLocked;
            pnlForm.Visible = !QuizLocked;
            pnlList.CssClass = QuizLocked ? "col-12" : "col-lg-7";

            List<Question> list = _bll.GetQuestionsForManage(QuizId);
            rptQuestions.DataSource = list;
            rptQuestions.DataBind();
            pnlEmpty.Visible = list.Count == 0;

            decimal total = 0;
            foreach (Question q in list) total += q.Points;
            lblSummary.Text = "· " + list.Count + " câu · " + InputHelper.ScoreText(total) + " điểm";
        }

        protected void rptQuestions_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType != ListItemType.Item && e.Item.ItemType != ListItemType.AlternatingItem) return;

            Question q = (Question)e.Item.DataItem;
            Repeater rptAnswers = (Repeater)e.Item.FindControl("rptAnswers");
            rptAnswers.DataSource = q.Answers;
            rptAnswers.DataBind();
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            int id;
            int.TryParse(hfId.Value, out id);
            int correct;
            int.TryParse(ddlCorrect.SelectedValue, out correct);

            string error;
            string[] answers = { txtA1.Text, txtA2.Text, txtA3.Text, txtA4.Text };
            if (_bll.SaveQuestion(QuizId, id, txtContent.Text, txtPoints.Text, answers, correct, out error))
            {
                ShowMessage(id > 0 ? "Đã cập nhật câu hỏi." : "Đã thêm câu hỏi.", true);
                ResetForm();
            }
            else
            {
                ShowMessage(error, false);
            }
            LoadList();
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            ResetForm();
        }

        protected void rptQuestions_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int id;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out id)) return;

            string error = null;
            switch (e.CommandName)
            {
                case "edit":
                    Question q = _bll.GetQuestionsForManage(QuizId).Find(x => x.QuestionID == id);
                    if (q == null || _bll.IsLocked(QuizId)) { ShowMessage("Không thể sửa câu hỏi này.", false); break; }
                    hfId.Value = q.QuestionID.ToString();
                    txtContent.Text = q.QuestionContent;
                    txtPoints.Text = InputHelper.ScoreText(q.Points);
                    TextBox[] boxes = { txtA1, txtA2, txtA3, txtA4 };
                    for (int i = 0; i < boxes.Length; i++)
                    {
                        boxes[i].Text = i < q.Answers.Count ? q.Answers[i].AnswerContent : "";
                        if (i < q.Answers.Count && q.Answers[i].IsCorrect) ddlCorrect.SelectedValue = i.ToString();
                    }
                    lblFormTitle.Text = "Sửa câu hỏi";
                    btnCancel.Visible = true;
                    break;

                case "up":
                    if (!_bll.MoveQuestion(id, true, out error)) ShowMessage(error, false);
                    break;
                case "down":
                    if (!_bll.MoveQuestion(id, false, out error)) ShowMessage(error, false);
                    break;
                case "delete":
                    if (_bll.DeleteQuestion(id, out error)) ShowMessage("Đã xóa câu hỏi.", true);
                    else ShowMessage(error, false);
                    break;
            }
            LoadList();
        }

        private void ResetForm()
        {
            hfId.Value = "0";
            txtContent.Text = "";
            txtPoints.Text = "1";
            txtA1.Text = txtA2.Text = txtA3.Text = txtA4.Text = "";
            ddlCorrect.SelectedIndex = 0;
            lblFormTitle.Text = "Thêm câu hỏi";
            btnCancel.Visible = false;
        }

        private void ShowMessage(string text, bool success)
        {
            pnlMessage.Visible = true;
            pnlMessage.CssClass = "alert " + (success ? "alert-success" : "alert-danger");
            lblMessage.Text = Server.HtmlEncode(text);
        }
    }
}
