// File: Student/AssignmentSubmit.aspx.cs
using System;
using EduOnline.BLL;
using EduOnline.Helpers;
using EduOnline.Models;

namespace EduOnline.Student
{
    /// <summary>
    /// Xem đề, nộp bài và xem điểm (?assignmentId=...). Chỉ học viên đã đăng ký khóa học.
    /// Hạn nộp, quyền truy cập và việc bài đã chấm hay chưa đều được kiểm tra lại ở server khi nộp.
    /// </summary>
    public partial class AssignmentSubmit : StudentPage
    {
        private readonly AssignmentBLL _bll = new AssignmentBLL();

        private int AssignmentId
        {
            get
            {
                int id;
                return int.TryParse(Request.QueryString["assignmentId"], out id) && id > 0 ? id : 0;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            string error;
            Assignment a = _bll.GetAssignmentForStudent(AssignmentId, out error);
            if (a == null)
            {
                pnlMain.Visible = false;
                pnlError.Visible = true;
                lblError.Text = Server.HtmlEncode(error);
                return;
            }

            lblCourse.Text = Server.HtmlEncode(a.CourseName);
            lblTitle.Text = Server.HtmlEncode(a.Title);
            lblMax.Text = InputHelper.ScoreText(a.MaxScore);
            lblDue.Text = a.DueDate.HasValue ? InputHelper.DateTimeText(a.DueDate) : "Không giới hạn";
            lblDescription.Text = Server.HtmlEncode(a.Description ?? "");

            Submission sub = _bll.GetMySubmission(AssignmentId);
            bool canSubmit = !a.IsOverdue;

            if (sub != null)
            {
                pnlSubmitted.Visible = true;
                lblSubmittedAt.Text = InputHelper.DateTimeText(sub.SubmittedAt);
                hlFile.Visible = !string.IsNullOrEmpty(sub.FileURL);
                hlFile.NavigateUrl = "~/Pages/SubmissionFile.ashx?id=" + sub.SubmissionID;
                if (!IsPostBack) txtContent.Text = sub.Content;

                if (sub.IsGraded)
                {
                    pnlGraded.Visible = true;
                    lblScore.Text = InputHelper.ScoreText(sub.Score) + " / " + InputHelper.ScoreText(sub.MaxScore);
                    lblGradedAt.Text = InputHelper.DateTimeText(sub.GradedAt);
                    lblFeedback.Text = string.IsNullOrEmpty(sub.Feedback)
                        ? "(Giảng viên chưa có nhận xét)" : Server.HtmlEncode(sub.Feedback);
                    canSubmit = false; // bài đã chấm thì không sửa nữa
                }
            }

            if (!canSubmit)
            {
                pnlForm.Visible = false;
                if (sub == null || !sub.IsGraded)
                {
                    pnlClosed.Visible = true;
                    lblClosed.Text = sub == null ? "Đã quá hạn nộp bài." : "Đã quá hạn nộp. Bài nộp hiện tại được giữ nguyên.";
                }
            }

            if (!IsPostBack && Request.QueryString["saved"] == "1")
            {
                pnlMessage.Visible = true;
                lblMessage.Text = "Đã lưu bài nộp của bạn.";
            }
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            string error;
            System.Web.HttpPostedFile file = fuFile.HasFile ? fuFile.PostedFile : null;

            if (_bll.Submit(AssignmentId, txtContent.Text, file, out error))
            {
                Response.Redirect("~/Student/AssignmentSubmit.aspx?assignmentId=" + AssignmentId + "&saved=1");
                return;
            }

            pnlMessage.Visible = true;
            pnlMessage.CssClass = "alert alert-danger mt-3";
            lblMessage.Text = Server.HtmlEncode(error);
        }
    }
}
