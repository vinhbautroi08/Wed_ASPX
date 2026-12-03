// File: Pages/TestConnection.aspx.cs
using System;
using EduOnline.DAL;

namespace EduOnline.Pages
{
    // Trang tạm để kiểm tra kết nối. Xóa trang này trước khi nộp/triển khai.
    public partial class TestConnection : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Tự kiểm tra khi trang mở lần đầu
            if (!IsPostBack)
            {
                RunTest();
            }
        }

        protected void btnTest_Click(object sender, EventArgs e)
        {
            RunTest();
        }

        private void RunTest()
        {
            string message;
            bool ok = DBConnection.TestConnection(out message);

            // HtmlEncode để tránh chèn mã HTML từ thông báo lỗi
            lblStatus.Text = Server.HtmlEncode(message);
            lblStatus.CssClass = ok ? "ok" : "err";
        }
    }
}