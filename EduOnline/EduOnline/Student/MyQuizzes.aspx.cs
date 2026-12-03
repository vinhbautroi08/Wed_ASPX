// File: Student/MyQuizzes.aspx.cs
using System;
using System.Collections.Generic;
using EduOnline.BLL;
using EduOnline.Helpers;
using EduOnline.Models;

namespace EduOnline.Student
{
    // Chỉ Student được vào. Có thể lọc theo khóa học: ?courseId=...
    public partial class MyQuizzes : StudentPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;

            int courseId;
            if (!int.TryParse(Request.QueryString["courseId"], out courseId)) courseId = 0;

            // StudentID lấy từ Session trong BLL; chỉ trả về bài của khóa học đã đăng ký
            List<Quiz> list = new QuizBLL().GetMyQuizzes(courseId);
            rptQuizzes.DataSource = list;
            rptQuizzes.DataBind();
            pnlEmpty.Visible = list.Count == 0;

            if (Request.QueryString["msg"] == "noresult")
            {
                pnlMessage.Visible = true;
                lblMessage.Text = "Không tìm thấy kết quả bài làm.";
            }
        }
    }
}
