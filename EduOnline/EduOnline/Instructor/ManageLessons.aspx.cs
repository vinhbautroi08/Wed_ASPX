// File: Instructor/ManageLessons.aspx.cs
using System;
using System.Collections.Generic;
using System.Web.UI.WebControls;
using EduOnline.BLL;
using EduOnline.Helpers;
using EduOnline.Models;

namespace EduOnline.Instructor
{
    /// <summary>Quản lý bài giảng video của một chương (?sectionId=...). Chỉ giảng viên chủ khóa học.</summary>
    public partial class ManageLessons : InstructorPage
    {
        private readonly LessonBLL _bll = new LessonBLL();

        private int SectionId
        {
            get
            {
                int id;
                return int.TryParse(Request.QueryString["sectionId"], out id) && id > 0 ? id : 0;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            Course course;
            string error;
            Section section = _bll.GetSectionForManage(SectionId, out course, out error);
            if (section == null)
            {
                Response.Redirect("~/Instructor/MyCourses.aspx");
                return;
            }

            hlBack.NavigateUrl = "~/Instructor/ManageSections.aspx?courseId=" + course.CourseID;

            if (!IsPostBack)
            {
                lblCourseName.Text = Server.HtmlEncode(course.CourseName);
                lblSectionName.Text = Server.HtmlEncode(section.SectionName);
                LoadList();
            }
        }

        private void LoadList()
        {
            List<Lesson> list = _bll.GetLessons(SectionId);
            rptLessons.DataSource = list;
            rptLessons.DataBind();
            pnlEmpty.Visible = list.Count == 0;
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            int id;
            int.TryParse(hfId.Value, out id);

            string error;
            bool ok = id > 0
                ? _bll.UpdateLesson(id, txtTitle.Text, txtVideoUrl.Text, txtDescription.Text,
                                    txtMinutes.Text, txtSeconds.Text, out error)
                : _bll.AddLesson(SectionId, txtTitle.Text, txtVideoUrl.Text, txtDescription.Text,
                                 txtMinutes.Text, txtSeconds.Text, out error);

            if (ok)
            {
                ShowMessage(id > 0 ? "Đã cập nhật bài giảng." : "Đã thêm bài giảng.", true);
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

        protected void rptLessons_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int id;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out id)) return;

            string error = null;
            switch (e.CommandName)
            {
                case "edit":
                    Section s;
                    Lesson l = _bll.GetLessonForManage(id, out s, out error);
                    // Bài học phải thuộc đúng chương đang mở
                    if (l == null || l.SectionID != SectionId) { ShowMessage("Không tìm thấy bài giảng.", false); return; }
                    hfId.Value = l.LessonID.ToString();
                    txtTitle.Text = l.LessonTitle;
                    txtVideoUrl.Text = l.VideoURL;
                    txtMinutes.Text = (l.DurationSeconds / 60).ToString();
                    txtSeconds.Text = (l.DurationSeconds % 60).ToString();
                    txtDescription.Text = l.Description;
                    lblFormTitle.Text = "Sửa bài giảng";
                    btnCancel.Visible = true;
                    return;

                case "up":
                    if (!_bll.MoveLesson(id, true, out error)) ShowMessage(error, false);
                    break;
                case "down":
                    if (!_bll.MoveLesson(id, false, out error)) ShowMessage(error, false);
                    break;
                case "delete":
                    if (_bll.DeleteLesson(id, out error)) ShowMessage("Đã xóa bài giảng.", true);
                    else ShowMessage(error, false);
                    break;
            }
            LoadList();
        }

        private void ResetForm()
        {
            hfId.Value = "0";
            txtTitle.Text = "";
            txtVideoUrl.Text = "";
            txtMinutes.Text = "0";
            txtSeconds.Text = "0";
            txtDescription.Text = "";
            lblFormTitle.Text = "Thêm bài giảng";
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
