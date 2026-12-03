// File: Instructor/ManageSections.aspx.cs
using System;
using System.Collections.Generic;
using System.Web.UI.WebControls;
using EduOnline.BLL;
using EduOnline.Helpers;
using EduOnline.Models;

namespace EduOnline.Instructor
{
    /// <summary>Quản lý chương của một khóa học (?courseId=...). Chỉ giảng viên chủ khóa học.</summary>
    public partial class ManageSections : InstructorPage
    {
        private readonly LessonBLL _bll = new LessonBLL();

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
                // Không phải khóa học của mình
                Response.Redirect("~/Instructor/MyCourses.aspx");
                return;
            }

            if (!IsPostBack)
            {
                lblCourseName.Text = Server.HtmlEncode(course.CourseName);
                lblStatus.Text = Server.HtmlEncode(FormatHelper.StatusText(course.Status));
                lblStatus.CssClass = "badge ms-2 " + FormatHelper.StatusClass(course.Status);
                if (Request.QueryString["msg"] == "needcontent")
                    ShowMessage("Hãy thêm ít nhất 1 chương và 1 bài giảng trước khi gửi duyệt.", false);
                LoadList();
            }
        }

        private void LoadList()
        {
            List<Section> list = _bll.GetSections(CourseId);
            rptSections.DataSource = list;
            rptSections.DataBind();
            pnlEmpty.Visible = list.Count == 0;
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            int id;
            int.TryParse(hfId.Value, out id);

            string error;
            bool ok = id > 0
                ? _bll.RenameSection(id, txtName.Text, out error)
                : _bll.AddSection(CourseId, txtName.Text, out error);

            if (ok)
            {
                ShowMessage(id > 0 ? "Đã đổi tên chương." : "Đã thêm chương.", true);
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

        protected void rptSections_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            // CommandArgument đến từ trình duyệt: kiểm tra số hợp lệ; quyền sở hữu do BLL kiểm tra
            int id;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out id)) return;

            string error = null;
            switch (e.CommandName)
            {
                case "edit":
                    Course c;
                    Section s = _bll.GetSectionForManage(id, out c, out error);
                    if (s == null || s.CourseID != CourseId) { ShowMessage("Không tìm thấy chương học.", false); return; }
                    hfId.Value = s.SectionID.ToString();
                    txtName.Text = s.SectionName;
                    lblFormTitle.Text = "Đổi tên chương";
                    btnCancel.Visible = true;
                    return;

                case "up":
                    if (!_bll.MoveSection(id, true, out error)) ShowMessage(error, false);
                    break;
                case "down":
                    if (!_bll.MoveSection(id, false, out error)) ShowMessage(error, false);
                    break;
                case "delete":
                    if (_bll.DeleteSection(id, out error)) ShowMessage("Đã xóa chương.", true);
                    else ShowMessage(error, false);
                    break;
            }
            LoadList();
        }

        private void ResetForm()
        {
            hfId.Value = "0";
            txtName.Text = "";
            lblFormTitle.Text = "Thêm chương";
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
