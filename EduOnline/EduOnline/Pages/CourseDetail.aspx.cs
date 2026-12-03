// File: Pages/CourseDetail.aspx.cs
using System;
using System.Collections.Generic;
using System.Web.UI.WebControls;
using EduOnline.BLL;
using EduOnline.Helpers;
using EduOnline.Models;

namespace EduOnline.Pages
{
    public partial class CourseDetail : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;

            int id;
            if (!int.TryParse(Request.QueryString["id"], out id) || id <= 0)
            {
                ShowNotFound();
                return;
            }

            CourseBLL bll = new CourseBLL();

            // Khóa học chưa xuất bản chỉ chủ sở hữu hoặc Admin xem được (xem trước)
            Course c = bll.GetForView(id);
            if (c == null)
            {
                ShowNotFound();
                return;
            }

            // Mọi nội dung do người dùng nhập đều được mã hóa HTML trước khi hiển thị
            lblName.Text = Server.HtmlEncode(c.CourseName);
            lblDescription.Text = Server.HtmlEncode(c.Description);
            lblInstructor.Text = Server.HtmlEncode(c.InstructorName);
            lblCategory.Text = Server.HtmlEncode(c.CategoryName);
            lblLevel.Text = Server.HtmlEncode(c.Level);
            lblLevel.CssClass = "badge " + FormatHelper.LevelClass(c.Level);
            lblRating.Text = Server.HtmlEncode(FormatHelper.Rating(c.AvgRating, c.ReviewCount));
            lblStudents.Text = c.StudentCount.ToString();
            lblLessons.Text = c.LessonCount.ToString();
            lblDuration.Text = FormatHelper.Duration(c.TotalSeconds);
            lblUpdated.Text = FormatHelper.Date(c.UpdatedAt ?? c.CreatedAt);
            imgThumb.ImageUrl = FormatHelper.Thumb(c.Thumbnail);
            Title = c.CourseName + " - EduOnline";

            // Banner xem trước khi chưa xuất bản
            if (c.Status != "Published")
            {
                pnlPreview.Visible = true;
                lblStatus.Text = Server.HtmlEncode(FormatHelper.StatusText(c.Status));
            }

            // Đề cương: chương + bài học (không có link video)
            List<Section> outline = bll.GetOutline(id);
            pnlNoOutline.Visible = outline.Count == 0;
            rptSections.DataSource = outline;
            rptSections.DataBind();

            ConfigureEnrollArea(c);
            LoadReviews(c);
        }

        /// <summary>Gắn danh sách bài học vào Repeater con của từng chương.</summary>
        protected void rptSections_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType != ListItemType.Item && e.Item.ItemType != ListItemType.AlternatingItem) return;

            Section section = (Section)e.Item.DataItem;
            Repeater rptLessons = (Repeater)e.Item.FindControl("rptLessons");
            rptLessons.DataSource = section.Lessons;
            rptLessons.DataBind();
        }

        /// <summary>Đăng ký học miễn phí. StudentID lấy từ Session trong BLL; CourseID kiểm tra lại ở server.</summary>
        protected void btnEnroll_Click(object sender, EventArgs e)
        {
            int id;
            if (!int.TryParse(Request.QueryString["id"], out id) || id <= 0)
            {
                ShowNotFound();
                return;
            }

            string error;
            if (new EnrollmentBLL().Enroll(id, out error))
            {
                // Tải lại trang (tránh gửi lại form) và hiện thông báo thành công
                Response.Redirect("~/Pages/CourseDetail.aspx?id=" + id + "&enrolled=1");
                return;
            }

            pnlEnrollMsg.Visible = true;
            pnlEnrollMsg.CssClass = "alert alert-danger py-2 small";
            lblEnrollMsg.Text = Server.HtmlEncode(error);
        }

        /// <summary>Danh sách đánh giá + form đánh giá (chỉ học viên đã đăng ký khóa học Published).</summary>
        private void LoadReviews(Course c)
        {
            ReviewBLL bll = new ReviewBLL();

            List<Review> reviews = c.Status == "Published" ? bll.GetCourseReviews(c.CourseID) : new List<Review>();
            rptReviews.DataSource = reviews;
            rptReviews.DataBind();
            pnlNoReviews.Visible = reviews.Count == 0;

            if (!bll.CanReview(c.CourseID)) return;

            pnlReviewForm.Visible = true;
            for (int i = 5; i >= 1; i--)
                ddlRating.Items.Add(new ListItem(new string('★', i) + new string('☆', 5 - i) + " (" + i + " sao)", i.ToString()));

            // Điền sẵn đánh giá cũ (nếu có) để học viên sửa
            Review mine = bll.GetMyReview(c.CourseID);
            if (mine != null)
            {
                ddlRating.SelectedValue = mine.Rating.ToString();
                txtComment.Text = mine.Comment;
                btnReview.Text = "Cập nhật đánh giá";
            }
            if (Request.QueryString["reviewed"] == "1")
            {
                pnlReviewMsg.Visible = true;
                lblReviewMsg.Text = "Cảm ơn bạn đã đánh giá khóa học!";
            }
        }

        protected void btnReview_Click(object sender, EventArgs e)
        {
            int id;
            if (!int.TryParse(Request.QueryString["id"], out id) || id <= 0)
            {
                ShowNotFound();
                return;
            }

            int rating;
            int.TryParse(ddlRating.SelectedValue, out rating);

            string error;
            if (new ReviewBLL().SaveReview(id, rating, txtComment.Text, out error))
            {
                Response.Redirect("~/Pages/CourseDetail.aspx?id=" + id + "&reviewed=1#reviews");
                return;
            }

            pnlReviewMsg.Visible = true;
            pnlReviewMsg.CssClass = "alert alert-danger py-2 small";
            lblReviewMsg.Text = Server.HtmlEncode(error);
        }

        private void ConfigureEnrollArea(Course c)
        {
            bool published = c.Status == "Published";
            if (!AuthHelper.IsAuthenticated)
            {
                pnlGuest.Visible = published;
                hlLogin.NavigateUrl = "~/Pages/Login.aspx?ReturnUrl=" + Server.UrlEncode(Request.RawUrl);
            }
            else if (AuthHelper.CurrentRole == RoleNames.Student)
            {
                pnlStudent.Visible = published;
                if (published)
                {
                    // Đã đăng ký rồi thì thay nút đăng ký bằng nút "Vào học"
                    bool enrolled = new EnrollmentBLL().IsEnrolled(c.CourseID);
                    btnEnroll.Visible = !enrolled;
                    hlLearn.Visible = enrolled;
                    hlLearn.NavigateUrl = "~/Student/Learning.aspx?courseId=" + c.CourseID;

                    if (enrolled && Request.QueryString["enrolled"] == "1")
                    {
                        pnlEnrollMsg.Visible = true;
                        lblEnrollMsg.Text = "Đăng ký thành công! Bạn có thể bắt đầu học ngay.";
                    }
                }
            }
            else
            {
                pnlOther.Visible = true;
            }
        }

        private void ShowNotFound()
        {
            pnlContent.Visible = false;
            pnlNotFound.Visible = true;
            Response.StatusCode = 404;
            Response.TrySkipIisCustomErrors = true;
        }
    }
}
