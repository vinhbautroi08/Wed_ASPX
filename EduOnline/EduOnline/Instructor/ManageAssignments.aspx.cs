// File: Instructor/ManageAssignments.aspx.cs
using System;
using System.Collections.Generic;
using System.Web.UI.WebControls;
using EduOnline.BLL;
using EduOnline.Helpers;
using EduOnline.Models;

namespace EduOnline.Instructor
{
    /// <summary>Quản lý bài tập tự luận của một khóa học (?courseId=...). Chỉ giảng viên chủ khóa học.</summary>
    public partial class ManageAssignments : InstructorPage
    {
        private readonly AssignmentBLL _bll = new AssignmentBLL();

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
            List<Assignment> list = _bll.GetAssignments(CourseId);
            rptAssignments.DataSource = list;
            rptAssignments.DataBind();
            pnlEmpty.Visible = list.Count == 0;
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            int id;
            int.TryParse(hfId.Value, out id);
            string error;
            bool ok = id > 0
                ? _bll.UpdateAssignment(id, txtTitle.Text, txtDescription.Text, txtDue.Text, txtMaxScore.Text, out error)
                : _bll.AddAssignment(CourseId, txtTitle.Text, txtDescription.Text, txtDue.Text, txtMaxScore.Text, out error);

            if (ok)
            {
                ShowMessage(id > 0 ? "Đã cập nhật bài tập." : "Đã tạo bài tập.", true);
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

        protected void rptAssignments_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int id;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out id)) return;

            string error = null;
            switch (e.CommandName)
            {
                case "edit":
                    Course c;
                    Assignment a = _bll.GetAssignmentForManage(id, out c, out error);
                    if (a == null || a.CourseID != CourseId) { ShowMessage("Không tìm thấy bài tập.", false); return; }
                    hfId.Value = a.AssignmentID.ToString();
                    txtTitle.Text = a.Title;
                    txtDescription.Text = a.Description;
                    txtDue.Text = InputHelper.UtcToLocalInput(a.DueDate);
                    txtMaxScore.Text = InputHelper.ScoreText(a.MaxScore);
                    lblFormTitle.Text = "Sửa bài tập";
                    btnCancel.Visible = true;
                    return;

                case "delete":
                    if (_bll.DeleteAssignment(id, out error)) ShowMessage("Đã xóa bài tập.", true);
                    else ShowMessage(error, false);
                    break;
            }
            LoadList();
        }

        private void ResetForm()
        {
            hfId.Value = "0";
            txtTitle.Text = "";
            txtDescription.Text = "";
            txtDue.Text = "";
            txtMaxScore.Text = "10";
            lblFormTitle.Text = "Tạo bài tập";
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
