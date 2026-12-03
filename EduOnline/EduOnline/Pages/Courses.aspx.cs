// File: Pages/Courses.aspx.cs
using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI.WebControls;
using EduOnline.BLL;
using EduOnline.Helpers;
using EduOnline.Models;

namespace EduOnline.Pages
{
    /// <summary>
    /// Danh sách khóa học công khai. Bộ lọc đi theo query string (?q=&cat=&level=&sort=&page=)
    /// nên có thể chia sẻ đường dẫn và nút Back hoạt động đúng.
    /// </summary>
    public partial class Courses : System.Web.UI.Page
    {
        private const int PageSize = 9;

        private static readonly string[] SortKeys = { "new", "popular", "rating", "name" };

        // Giá trị bộ lọc hiện tại (đã làm sạch)
        private string _q;
        private int _cat;
        private string _level;
        private string _sort;
        private int _page;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return; // Khi bấm "Áp dụng" sẽ Redirect sang URL mới

            ReadQueryString();
            FillDropdowns();

            txtSearch.Text = _q;
            ddlCategory.SelectedValue = _cat.ToString();
            ddlLevel.SelectedValue = _level;
            ddlSort.SelectedValue = _sort;

            int total;
            List<Course> courses = new CourseBLL().SearchPublished(_q, _cat, _level, _sort, _page, PageSize, out total);

            // Trang vượt quá số trang thực tế -> quay về trang 1
            if (courses.Count == 0 && _page > 1)
            {
                Response.Redirect(BuildUrl(_q, _cat, _level, _sort, 1));
                return;
            }

            cgCourses.Courses = courses;
            lblResult.Text = "Tìm thấy " + total + " khóa học";

            int totalPages = (int)Math.Ceiling(total / (double)PageSize);
            rptPager.DataSource = FormatHelper.BuildPager(_page, totalPages,
                p => BuildUrl(_q, _cat, _level, _sort, p));
            rptPager.DataBind();
        }

        protected void btnFilter_Click(object sender, EventArgs e)
        {
            int cat;
            int.TryParse(ddlCategory.SelectedValue, out cat);
            Response.Redirect(BuildUrl(txtSearch.Text.Trim(), cat, ddlLevel.SelectedValue, ddlSort.SelectedValue, 1));
        }

        /// <summary>Đọc và kiểm tra giá trị từ query string; giá trị sai sẽ bị bỏ qua.</summary>
        private void ReadQueryString()
        {
            _q = (Request.QueryString["q"] ?? "").Trim();
            if (_q.Length > 100) _q = _q.Substring(0, 100);

            int.TryParse(Request.QueryString["cat"], out _cat);
            if (_cat < 0) _cat = 0;

            _level = Request.QueryString["level"] ?? "";
            if (Array.IndexOf(CourseBLL.Levels, _level) < 0) _level = "";

            _sort = Request.QueryString["sort"] ?? "new";
            if (Array.IndexOf(SortKeys, _sort) < 0) _sort = "new";

            int.TryParse(Request.QueryString["page"], out _page);
            if (_page < 1) _page = 1;
        }

        private void FillDropdowns()
        {
            ddlCategory.Items.Add(new ListItem("Tất cả danh mục", "0"));
            foreach (Category c in new CategoryBLL().GetActive())
                ddlCategory.Items.Add(new ListItem(c.CategoryName, c.CategoryID.ToString()));
            // Nếu URL chứa danh mục không tồn tại/đã ẩn thì chọn "Tất cả"
            if (ddlCategory.Items.FindByValue(_cat.ToString()) == null) _cat = 0;

            ddlLevel.Items.Add(new ListItem("Tất cả trình độ", ""));
            foreach (string level in CourseBLL.Levels)
                ddlLevel.Items.Add(new ListItem(level, level));

            ddlSort.Items.Add(new ListItem("Mới nhất", "new"));
            ddlSort.Items.Add(new ListItem("Nhiều học viên nhất", "popular"));
            ddlSort.Items.Add(new ListItem("Đánh giá cao nhất", "rating"));
            ddlSort.Items.Add(new ListItem("Tên A → Z", "name"));
        }

        private static string BuildUrl(string q, int cat, string level, string sort, int page)
        {
            List<string> parts = new List<string>();
            if (!string.IsNullOrEmpty(q)) parts.Add("q=" + HttpUtility.UrlEncode(q));
            if (cat > 0) parts.Add("cat=" + cat);
            if (!string.IsNullOrEmpty(level)) parts.Add("level=" + HttpUtility.UrlEncode(level));
            if (!string.IsNullOrEmpty(sort) && sort != "new") parts.Add("sort=" + sort);
            if (page > 1) parts.Add("page=" + page);

            string url = VirtualPathUtility.ToAbsolute("~/Pages/Courses.aspx");
            return parts.Count == 0 ? url : url + "?" + string.Join("&", parts);
        }
    }
}
