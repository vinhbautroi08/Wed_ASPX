// File: Admin/Users.aspx.cs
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
    /// Admin quản lý người dùng: lọc, khóa / mở khóa, cấp / thu hồi quyền giảng viên.
    /// Bộ lọc nằm trên query string (?role=&status=&q=&page=). Tài khoản Admin chỉ xem, không sửa.
    /// </summary>
    public partial class Users : AdminPage
    {
        private const int PageSize = 15;
        private static readonly string[] Roles = { "", "Student", "Instructor", "Admin" };
        private static readonly string[] Statuses = { "", "active", "locked" };

        private string _role;
        private string _status;
        private string _q;
        private int _page;

        protected void Page_Load(object sender, EventArgs e)
        {
            ReadQueryString();

            if (!IsPostBack)
            {
                ddlRole.Items.Add(new ListItem("Tất cả vai trò", ""));
                ddlRole.Items.Add(new ListItem("Học viên", "Student"));
                ddlRole.Items.Add(new ListItem("Giảng viên", "Instructor"));
                ddlRole.Items.Add(new ListItem("Quản trị viên", "Admin"));
                ddlStatus.Items.Add(new ListItem("Tất cả trạng thái", ""));
                ddlStatus.Items.Add(new ListItem("Đang hoạt động", "active"));
                ddlStatus.Items.Add(new ListItem("Đã khóa", "locked"));

                ddlRole.SelectedValue = _role;
                ddlStatus.SelectedValue = _status;
                txtSearch.Text = _q;
                LoadData();
            }
        }

        private void ReadQueryString()
        {
            _role = Request.QueryString["role"] ?? "";
            if (Array.IndexOf(Roles, _role) < 0) _role = "";
            _status = Request.QueryString["status"] ?? "";
            if (Array.IndexOf(Statuses, _status) < 0) _status = "";
            _q = (Request.QueryString["q"] ?? "").Trim();
            if (_q.Length > 100) _q = _q.Substring(0, 100);
            int.TryParse(Request.QueryString["page"], out _page);
            if (_page < 1) _page = 1;
        }

        protected void btnFilter_Click(object sender, EventArgs e)
        {
            Response.Redirect(BuildUrl(ddlRole.SelectedValue, ddlStatus.SelectedValue, txtSearch.Text.Trim(), 1));
        }

        private void LoadData()
        {
            int total;
            List<AdminUserRow> list = new UserAdminBLL().Search(_role, _status, _q, _page, PageSize, out total);
            if (list.Count == 0 && _page > 1)
            {
                _page--;
                list = new UserAdminBLL().Search(_role, _status, _q, _page, PageSize, out total);
            }

            rptUsers.DataSource = list;
            rptUsers.DataBind();
            pnlEmpty.Visible = list.Count == 0;
            lblResult.Text = "Tổng cộng " + total + " tài khoản";

            int totalPages = (int)Math.Ceiling(total / (double)PageSize);
            rptPager.DataSource = FormatHelper.BuildPager(_page, totalPages, p => BuildUrl(_role, _status, _q, p));
            rptPager.DataBind();
        }

        protected void rptUsers_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            // CommandArgument đến từ trình duyệt: kiểm tra số hợp lệ; quyền Admin do BLL kiểm tra lại
            int id;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out id)) return;

            UserAdminBLL bll = new UserAdminBLL();
            string error = null;
            bool ok;
            string success;

            switch (e.CommandName)
            {
                case "lock":
                    ok = bll.SetActive(id, false, out error);
                    success = "Đã khóa tài khoản.";
                    break;
                case "unlock":
                    ok = bll.SetActive(id, true, out error);
                    success = "Đã mở khóa tài khoản.";
                    break;
                case "promote":
                    ok = bll.SetInstructor(id, true, out error);
                    success = "Đã cấp quyền Giảng viên.";
                    break;
                case "demote":
                    ok = bll.SetInstructor(id, false, out error);
                    success = "Đã đưa tài khoản về vai trò Học viên.";
                    break;
                default:
                    return;
            }

            pnlMessage.Visible = true;
            pnlMessage.CssClass = "alert " + (ok ? "alert-success" : "alert-danger");
            lblMessage.Text = Server.HtmlEncode(ok ? success : error);
            LoadData();
        }

        private static string BuildUrl(string role, string status, string q, int page)
        {
            List<string> parts = new List<string>();
            if (!string.IsNullOrEmpty(role)) parts.Add("role=" + HttpUtility.UrlEncode(role));
            if (!string.IsNullOrEmpty(status)) parts.Add("status=" + HttpUtility.UrlEncode(status));
            if (!string.IsNullOrEmpty(q)) parts.Add("q=" + HttpUtility.UrlEncode(q));
            if (page > 1) parts.Add("page=" + page);
            string url = VirtualPathUtility.ToAbsolute("~/Admin/Users.aspx");
            return parts.Count == 0 ? url : url + "?" + string.Join("&", parts);
        }
    }
}
