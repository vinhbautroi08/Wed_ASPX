// File: Instructor/MyCourses.aspx.cs
using System;
using System.Collections.Generic;
using System.Web.UI.WebControls;
using EduOnline.BLL;
using EduOnline.Helpers;
using EduOnline.Models;

namespace EduOnline.Instructor
{
    // Chỉ Instructor được vào (InstructorPage kiểm tra ở server)
    public partial class MyCourses : InstructorPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;

            ddlStatus.Items.Add(new ListItem("Tất cả trạng thái", ""));
            ddlStatus.Items.Add(new ListItem("Bản nháp", "Draft"));
            ddlStatus.Items.Add(new ListItem("Chờ duyệt", "Pending"));
            ddlStatus.Items.Add(new ListItem("Đã xuất bản", "Published"));
            ddlStatus.Items.Add(new ListItem("Bị từ chối", "Rejected"));

            // Thông báo sau khi lưu ở trang CourseCreate (dùng mã ngắn, không đưa chữ từ URL ra màn hình)
            switch (Request.QueryString["msg"])
            {
                case "saved": ShowMessage("Đã lưu khóa học (bản nháp).", true); break;
                case "submitted": ShowMessage("Đã gửi khóa học cho Admin duyệt.", true); break;
                case "submitfail":
                    ShowMessage("Đã lưu khóa học nhưng chưa gửi duyệt được: khóa học cần có ít nhất 1 chương và 1 bài giảng. " +
                                "Hãy bấm \"Nội dung\" để thêm bài giảng rồi gửi duyệt.", false);
                    break;
            }
            LoadData();
        }

        private void LoadData()
        {
            // Danh sách luôn lọc theo giảng viên đang đăng nhập (lấy từ Session trong BLL)
            List<Course> list = new CourseBLL().GetMyCourses(ddlStatus.SelectedValue);
            rptCourses.DataSource = list;
            rptCourses.DataBind();
            pnlEmpty.Visible = list.Count == 0;
        }

        protected void ddlStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadData();
        }

        protected void rptCourses_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int id;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out id)) return;

            CourseBLL bll = new CourseBLL();
            string error = null;
            bool ok = false;
            string success = "";

            switch (e.CommandName)
            {
                case "submit":
                    ok = bll.Submit(id, out error);
                    success = "Đã gửi khóa học cho Admin duyệt.";
                    break;
                case "withdraw":
                    ok = bll.Withdraw(id, out error);
                    success = "Đã thu hồi yêu cầu duyệt, khóa học trở về bản nháp.";
                    break;
                case "delete":
                    ok = bll.Delete(id, out error);
                    success = "Đã xóa khóa học.";
                    break;
                default:
                    return;
            }

            ShowMessage(ok ? success : error, ok);
            LoadData();
        }

        private void ShowMessage(string text, bool success)
        {
            pnlMessage.Visible = true;
            pnlMessage.CssClass = "alert " + (success ? "alert-success" : "alert-danger");
            lblMessage.Text = Server.HtmlEncode(text);
        }
    }
}
