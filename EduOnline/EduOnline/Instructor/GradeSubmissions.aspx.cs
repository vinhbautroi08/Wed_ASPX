// File: Instructor/GradeSubmissions.aspx.cs
using System;
using System.Collections.Generic;
using System.Web.UI.WebControls;
using EduOnline.BLL;
using EduOnline.Helpers;
using EduOnline.Models;

namespace EduOnline.Instructor
{
    /// <summary>Giảng viên xem bài nộp, chấm điểm và nhận xét (?assignmentId=...).</summary>
    public partial class GradeSubmissions : InstructorPage
    {
        private readonly AssignmentBLL _bll = new AssignmentBLL();
        private Assignment _assignment;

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
            Course course;
            string error;
            _assignment = _bll.GetAssignmentForManage(AssignmentId, out course, out error);
            if (_assignment == null)
            {
                Response.Redirect("~/Instructor/MyCourses.aspx");
                return;
            }
            hlBack.NavigateUrl = "~/Instructor/ManageAssignments.aspx?courseId=" + _assignment.CourseID;

            if (!IsPostBack)
            {
                lblTitle.Text = Server.HtmlEncode(_assignment.Title);
                lblMax.Text = InputHelper.ScoreText(_assignment.MaxScore);
                ddlFilter.Items.Add(new ListItem("Tất cả bài nộp", "all"));
                ddlFilter.Items.Add(new ListItem("Chỉ bài chưa chấm", "ungraded"));
                LoadList();
            }
        }

        private void LoadList()
        {
            List<Submission> list = _bll.GetSubmissionsForManage(AssignmentId, ddlFilter.SelectedValue == "ungraded");
            rptSubmissions.DataSource = list;
            rptSubmissions.DataBind();
            pnlEmpty.Visible = list.Count == 0;
        }

        protected void ddlFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadList();
        }

        protected void rptSubmissions_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int id;
            if (e.CommandName != "grade" || !int.TryParse(Convert.ToString(e.CommandArgument), out id)) return;

            string error;
            Submission s = _bll.GetSubmissionForGrading(id, out error);
            if (s == null || s.AssignmentID != AssignmentId)
            {
                ShowMessage("Không tìm thấy bài nộp.", false);
                return;
            }

            hfSubId.Value = s.SubmissionID.ToString();
            lblStudent.Text = Server.HtmlEncode(s.StudentName + " (" + s.StudentEmail + ")");
            lblSubmittedAt.Text = InputHelper.DateTimeText(s.SubmittedAt);
            lblLate.Text = s.IsLate ? "<span class=\"badge bg-danger\">Trễ hạn</span>" : "";
            // Nội dung do học viên nhập: luôn mã hóa HTML trước khi hiển thị
            lblContent.Text = string.IsNullOrEmpty(s.Content) ? "(Không có nội dung văn bản)" : Server.HtmlEncode(s.Content);
            hlFile.Visible = !string.IsNullOrEmpty(s.FileURL);
            hlFile.NavigateUrl = "~/Pages/SubmissionFile.ashx?id=" + s.SubmissionID;
            txtScore.Text = s.Score.HasValue ? InputHelper.ScoreText(s.Score) : "";
            txtFeedback.Text = s.Feedback;
            pnlGrade.Visible = true;
        }

        protected void btnGrade_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            int id;
            int.TryParse(hfSubId.Value, out id);
            string error;

            // Bài nộp phải thuộc bài tập đang mở và khóa học của giảng viên (BLL kiểm tra)
            Submission s = _bll.GetSubmissionForGrading(id, out error);
            if (s == null || s.AssignmentID != AssignmentId)
            {
                ShowMessage("Không tìm thấy bài nộp.", false);
                return;
            }

            if (_bll.Grade(id, txtScore.Text, txtFeedback.Text, out error))
            {
                ShowMessage("Đã lưu điểm và nhận xét.", true);
                pnlGrade.Visible = false;
                LoadList();
            }
            else
            {
                ShowMessage(error, false);
            }
        }

        protected void btnClose_Click(object sender, EventArgs e)
        {
            pnlGrade.Visible = false;
        }

        private void ShowMessage(string text, bool success)
        {
            pnlMessage.Visible = true;
            pnlMessage.CssClass = "alert " + (success ? "alert-success" : "alert-danger");
            lblMessage.Text = Server.HtmlEncode(text);
        }
    }
}
