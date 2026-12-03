// File: Admin/Courses.aspx.cs
using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI.WebControls;
using EduOnline.BLL;
using EduOnline.Helpers;
using EduOnline.Models;

namespace EduOnline.Admin
{
    /// <summary>
    /// Admin duyệt / từ chối / xóa khóa học. Bộ lọc nằm trên query string (?status=&cat=&q=&page=).
    /// Lần đầu vào trang (chưa có status) mặc định lọc "Chờ duyệt".
    /// </summary>
    public partial class Courses : AdminPage
    {
        private const int PageSize = 10;
        private static readonly string[] Statuses = { "", "Pending", "Published", "Rejected", "Draft" };

        private string _status;
        private int _cat;
        private string _q;
        private int _page;

        protected void Page_Load(object sender, EventArgs e)
        {
            ReadQueryString();

            if (!IsPostBack)
            {
                FillFilters();
                ddlStatus.SelectedValue = _status;
                ddlCategory.SelectedValue = _cat.ToString();
                txtSearch.Text = _q;
                LoadData();
            }
        }

        protected void btnFilter_Click(object sender, EventArgs e)
        {
            int cat;
            int.TryParse(ddlCategory.SelectedValue, out cat);
            Response.Redirect(BuildUrl(ddlStatus.SelectedValue, cat, txtSearch.Text.Trim(), 1));
        }

        private void ReadQueryString()
        {
            // Chưa có tham số status -> mặc định xem khóa học chờ duyệt
            string status = Request.QueryString["status"];
            _status = status == null ? "Pending" : status;
            if (Array.IndexOf(Statuses, _status) < 0) _status = "";

            int.TryParse(Request.QueryString["cat"], out _cat);
            if (_cat < 0) _cat = 0;

            _q = (Request.QueryString["q"] ?? "").Trim();
            if (_q.Length > 100) _q = _q.Substring(0, 100);

            int.TryParse(Request.QueryString["page"], out _page);
            if (_page < 1) _page = 1;
        }

        private void FillFilters()
        {
            ddlStatus.Items.Add(new ListItem("Tất cả", ""));
            ddlStatus.Items.Add(new ListItem("Chờ duyệt", "Pending"));
            ddlStatus.Items.Add(new ListItem("Đã xuất bản", "Published"));
            ddlStatus.Items.Add(new ListItem("Bị từ chối", "Rejected"));
            ddlStatus.Items.Add(new ListItem("Bản nháp", "Draft"));

            ddlCategory.Items.Add(new ListItem("Tất cả danh mục", "0"));
            foreach (Category c in new CategoryBLL().GetAll())
                ddlCategory.Items.Add(new ListItem(c.CategoryName, c.CategoryID.ToString()));
            if (ddlCategory.Items.FindByValue(_cat.ToString()) == null) _cat = 0;
        }

        private void LoadData()
        {
            int total;
            List<Course> list = new CourseBLL().SearchForAdmin(_status, _q, _cat, _page, PageSize, out total);

            // Sau khi xóa/duyệt có thể trang hiện tại không còn dòng nào -> lùi về trang trước
            if (list.Count == 0 && _page > 1)
            {
                _page--;
                list = new CourseBLL().SearchForAdmin(_status, _q, _cat, _page, PageSize, out total);
            }

            rptCourses.DataSource = list;
            rptCourses.DataBind();
            pnlEmpty.Visible = list.Count == 0;
            lblResult.Text = "Tổng cộng " + total + " khóa học";

            int totalPages = (int)Math.Ceiling(total / (double)PageSize);
            rptPager.DataSource = FormatHelper.BuildPager(_page, totalPages, p => BuildUrl(_status, _cat, _q, p));
            rptPager.DataBind();
        }

        protected void rptCourses_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            // CommandArgument đến từ trình duyệt nên phải kiểm tra; quyền Admin được BLL kiểm tra lại
            int id;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out id)) return;

            CourseBLL bll = new CourseBLL();
            string error = null;
            bool ok = false;
            string success = "";

            switch (e.CommandName)
            {
                case "approve":
                    ok = bll.Approve(id, out error);
                    success = "Đã duyệt và xuất bản khóa học.";
                    break;
                case "reject":
                    ok = bll.Reject(id, out error);
                    success = "Đã từ chối / gỡ khóa học khỏi trang công khai.";
                    break;
                case "delete":
                    ok = bll.Delete(id, out error);
                    success = "Đã xóa khóa học.";
                    break;
                default:
                    return;
            }

            pnlMessage.Visible = true;
            pnlMessage.CssClass = "alert " + (ok ? "alert-success" : "alert-danger");
            lblMessage.Text = Server.HtmlEncode(ok ? success : error);
            LoadData();
        }

        private static string BuildUrl(string status, int cat, string q, int page)
        {
            // status luôn được ghi vào URL (kể cả rỗng = "Tất cả") để phân biệt với lần vào đầu tiên
            List<string> parts = new List<string> { "status=" + HttpUtility.UrlEncode(status ?? "") };
            if (cat > 0) parts.Add("cat=" + cat);
            if (!string.IsNullOrEmpty(q)) parts.Add("q=" + HttpUtility.UrlEncode(q));
            if (page > 1) parts.Add("page=" + page);
            return VirtualPathUtility.ToAbsolute("~/Admin/Courses.aspx") + "?" + string.Join("&", parts);
        }
    }
}
