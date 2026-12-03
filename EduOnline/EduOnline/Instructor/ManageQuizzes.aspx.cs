// File: Instructor/ManageQuizzes.aspx.cs
using System;
using System.Collections.Generic;
using System.Web.UI.WebControls;
using EduOnline.BLL;
using EduOnline.Helpers;
using EduOnline.Models;

namespace EduOnline.Instructor
{
    /// <summary>Quản lý bài kiểm tra của một khóa học (?courseId=...). Chỉ giảng viên chủ khóa học.</summary>
    public partial class ManageQuizzes : InstructorPage
    {
        private readonly QuizBLL _bll = new QuizBLL();

        protected int CourseId
        {
            get
            {
                int id;
                return int.TryParse(Request.QueryString["courseId"], out id) && id > 0 ? id : 0;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            string error;
            Course course = _bll.GetCourseForManage(CourseId, out error);
            if (course == null)
            {
                Response.Redirect("~/Instructor/MyCourses.aspx");
                return;
            }
            if (!IsPostBack)
            {
                lblCourseName.Text = Server.HtmlEncode(course.CourseName);
                LoadList();
            }
        }

        private void LoadList()
        {
            List<Quiz> list = _bll.GetQuizzes(CourseId);
            rptQuizzes.DataSource = list;
            rptQuizzes.DataBind();
            pnlEmpty.Visible = list.Count == 0;
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            int id;
            int.TryParse(hfId.Value, out id);
            string error;
            bool ok = id > 0
                ? _bll.UpdateQuiz(id, txtName.Text, txtDesc.Text, txtDuration.Text, txtPassing.Text, txtMaxAttempts.Text, out error)
                : _bll.AddQuiz(CourseId, txtName.Text, txtDesc.Text, txtDuration.Text, txtPassing.Text, txtMaxAttempts.Text, out error);

            if (ok)
            {
                ShowMessage(id > 0 ? "Đã cập nhật bài kiểm tra." : "Đã tạo bài kiểm tra. Hãy thêm câu hỏi rồi xuất bản.", true);
                ResetForm();
                LoadList();
            }
            else
            {
                ShowMessage(error, false);
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            ResetForm();
        }

        protected void rptQuizzes_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int id;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out id)) return;

            string error = null;
            switch (e.CommandName)
            {
                case "edit":
                    Course c;
                    Quiz q = _bll.GetQuizForManage(id, out c, out error);
                    if (q == null || q.CourseID != CourseId) { ShowMessage("Không tìm thấy bài kiểm tra.", false); return; }
                    hfId.Value = q.QuizID.ToString();
                    txtName.Text = q.QuizName;
                    txtDesc.Text = q.Description;
                    txtDuration.Text = q.DurationMinutes.ToString();
                    txtPassing.Text = InputHelper.ScoreText(q.PassingScore);
                    txtMaxAttempts.Text = q.MaxAttempts.ToString();
                    lblFormTitle.Text = "Sửa bài kiểm tra";
                    btnCancel.Visible = true;
                    return;

                case "publish":
                    if (_bll.SetPublished(id, true, out error)) ShowMessage("Đã xuất bản bài kiểm tra.", true);
                    else ShowMessage(error, false);
                    break;
                case "unpublish":
                    if (_bll.SetPublished(id, false, out error)) ShowMessage("Đã ẩn bài kiểm tra.", true);
                    else ShowMessage(error, false);
                    break;
                case "delete":
                    if (_bll.DeleteQuiz(id, out error)) ShowMessage("Đã xóa bài kiểm tra.", true);
                    else ShowMessage(error, false);
                    break;
            }
            LoadList();
        }

        private void ResetForm()
        {
            hfId.Value = "0";
            txtName.Text = "";
            txtDesc.Text = "";
            txtDuration.Text = "15";
            txtPassing.Text = "50";
            txtMaxAttempts.Text = "3";
            lblFormTitle.Text = "Tạo bài kiểm tra";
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
