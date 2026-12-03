// File: Admin/Reviews.aspx.cs
using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI.WebControls;
using EduOnline.BLL;
using EduOnline.Helpers;
using EduOnline.Models;

namespace EduOnline.Admin
{
    /// <summary>Admin kiểm duyệt đánh giá khóa học. Bộ lọc nằm trên query string (?rating=&q=&page=).</summary>
    public partial class Reviews : AdminPage
    {
        private const int PageSize = 15;

        private int _rating;
        private string _q;
        private int _page;

        protected void Page_Load(object sender, EventArgs e)
        {
            ReadQueryString();

            if (!IsPostBack)
            {
                ddlRating.Items.Add(new ListItem("Tất cả", "0"));
                for (int i = 5; i >= 1; i--)
                    ddlRating.Items.Add(new ListItem(i + " sao", i.ToString()));
                ddlRating.SelectedValue = _rating.ToString();
                txtSearch.Text = _q;
                LoadData();
            }
        }

        private void ReadQueryString()
        {
            int.TryParse(Request.QueryString["rating"], out _rating);
            if (_rating < 0 || _rating > 5) _rating = 0;
            _q = (Request.QueryString["q"] ?? "").Trim();
            if (_q.Length > 100) _q = _q.Substring(0, 100);
            int.TryParse(Request.QueryString["page"], out _page);
            if (_page < 1) _page = 1;
        }

        protected void btnFilter_Click(object sender, EventArgs e)
        {
            int rating;
            int.TryParse(ddlRating.SelectedValue, out rating);
            Response.Redirect(BuildUrl(rating, txtSearch.Text.Trim(), 1));
        }

        private void LoadData()
        {
            int total;
            List<Review> list = new ReviewBLL().SearchForAdmin(_q, _rating, _page, PageSize, out total);
            if (list.Count == 0 && _page > 1)
            {
                _page--;
                list = new ReviewBLL().SearchForAdmin(_q, _rating, _page, PageSize, out total);
            }

            rptReviews.DataSource = list;
            rptReviews.DataBind();
            pnlEmpty.Visible = list.Count == 0;
            lblResult.Text = "Tổng cộng " + total + " đánh giá";

            int totalPages = (int)Math.Ceiling(total / (double)PageSize);
            rptPager.DataSource = FormatHelper.BuildPager(_page, totalPages, p => BuildUrl(_rating, _q, p));
            rptPager.DataBind();
        }

        protected void rptReviews_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int id;
            if (e.CommandName != "delete" || !int.TryParse(Convert.ToString(e.CommandArgument), out id)) return;

            string error;
            bool ok = new ReviewBLL().Delete(id, out error);
            pnlMessage.Visible = true;
            pnlMessage.CssClass = "alert " + (ok ? "alert-success" : "alert-danger");
            lblMessage.Text = Server.HtmlEncode(ok ? "Đã xóa đánh giá." : error);
            LoadData();
        }

        private static string BuildUrl(int rating, string q, int page)
        {
            List<string> parts = new List<string>();
            if (rating > 0) parts.Add("rating=" + rating);
            if (!string.IsNullOrEmpty(q)) parts.Add("q=" + HttpUtility.UrlEncode(q));
            if (page > 1) parts.Add("page=" + page);
            string url = VirtualPathUtility.ToAbsolute("~/Admin/Reviews.aspx");
            return parts.Count == 0 ? url : url + "?" + string.Join("&", parts);
        }
    }
}
