// File: Student/Learning.aspx.cs
using System;
using System.Collections.Generic;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI.WebControls;
using EduOnline.BLL;
using EduOnline.Helpers;
using EduOnline.Models;

namespace EduOnline.Student
{
    /// <summary>
    /// Trang học video (?courseId=...&amp;lessonId=...). Chỉ học viên đã đăng ký khóa học Published.
    /// Việc lưu tiến độ khi đang xem do Content/js/learning.js gọi Student/ProgressHandler.ashx.
    /// </summary>
    public partial class Learning : StudentPage
    {
        // Dùng trong template .aspx để tô sáng bài đang học và dựng liên kết
        protected int CurrentLessonId { get; private set; }
        protected int CourseIdValue { get; private set; }

        private int QueryInt(string key)
        {
            int v;
            return int.TryParse(Request.QueryString[key], out v) && v > 0 ? v : 0;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return; // Nút hoàn thành xử lý rồi Redirect nên không cần nạp lại ở postback

            int courseId = QueryInt("courseId");
            if (courseId == 0)
            {
                Response.Redirect("~/Student/MyCourses.aspx");
                return;
            }
            CourseIdValue = courseId;

            string error;
            LearningData data = new EnrollmentBLL().GetLearningData(courseId, QueryInt("lessonId"), out error);

            if (data == null)
            {
                if (error == EnrollmentBLL.NotEnrolled)
                {
                    // Chưa đăng ký -> về trang chi tiết để đăng ký
                    Response.Redirect("~/Pages/CourseDetail.aspx?id=" + courseId);
                    return;
                }
                pnlLearn.Visible = false;
                pnlError.Visible = true;
                lblError.Text = Server.HtmlEncode(error);
                return;
            }

            lblCourseName.Text = Server.HtmlEncode(data.Course.CourseName);
            litProgress.Text = BuildProgressHtml(data.Percent);

            if (data.Current == null)
            {
                pnlPlayer.Visible = false;
                pnlNoLessons.Visible = true;
                return;
            }

            // Luôn dùng địa chỉ có lessonId để các nút thao tác biết đang học bài nào
            if (QueryInt("lessonId") != data.Current.LessonID)
            {
                Response.Redirect("~/Student/Learning.aspx?courseId=" + courseId + "&lessonId=" + data.Current.LessonID);
                return;
            }

            CurrentLessonId = data.Current.LessonID;
            Lesson lesson = data.Current;

            Title = lesson.LessonTitle + " - " + data.Course.CourseName;
            lblLessonTitle.Text = Server.HtmlEncode(lesson.LessonTitle);
            lblDuration.Text = FormatHelper.Duration(lesson.DurationSeconds);
            lblLessonDesc.Text = Server.HtmlEncode(lesson.Description ?? "");

            // Nút bài trước / tiếp theo
            SetNav(hlPrev, data.Previous, courseId);
            SetNav(hlNext, data.Next, courseId);

            // Nút hoàn thành / bỏ hoàn thành
            btnMarkDone.Visible = !lesson.IsCompleted;
            btnMarkUndone.Visible = lesson.IsCompleted;

            // Danh sách chương + bài học
            rptSections.DataSource = data.Sections;
            rptSections.DataBind();

            RenderPlayer(lesson, courseId);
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

        private void SetNav(HyperLink link, Lesson target, int courseId)
        {
            if (target == null)
            {
                link.Enabled = false;
                link.CssClass += " disabled";
                return;
            }
            link.NavigateUrl = "~/Student/Learning.aspx?courseId=" + courseId + "&lessonId=" + target.LessonID;
        }

        private static string BuildProgressHtml(int percent)
        {
            return "<div class=\"progress\" style=\"height:12px;\"><div id=\"progressBar\" " +
                   "class=\"progress-bar bg-success\" role=\"progressbar\" style=\"width:" + percent + "%\">" +
                   percent + "%</div></div>";
        }

        /// <summary>Dựng trình phát phù hợp nguồn video. URL video đã được kiểm tra lại ở phía server.</summary>
        private void RenderPlayer(Lesson lesson, int courseId)
        {
            VideoInfo video = VideoHelper.Parse(lesson.VideoURL);

            switch (video.Kind)
            {
                case "youtube":
                    // Trình phát YouTube được learning.js tạo từ videoId đã kiểm tra
                    litPlayer.Text = "<div class=\"ratio ratio-16x9 bg-dark rounded-3 overflow-hidden\"><div id=\"player\"></div></div>";
                    break;

                case "vimeo":
                    litPlayer.Text = "<div class=\"ratio ratio-16x9 bg-dark rounded-3 overflow-hidden\">" +
                        "<iframe src=\"" + HttpUtility.HtmlAttributeEncode(VideoHelper.VimeoEmbedUrl(video.VideoId)) + "\" " +
                        "title=\"" + HttpUtility.HtmlAttributeEncode(lesson.LessonTitle) + "\" " +
                        "allow=\"autoplay; fullscreen; picture-in-picture\" allowfullscreen></iframe></div>";
                    break;

                case "file":
                    litPlayer.Text = "<video id=\"html5video\" class=\"w-100 rounded-3 bg-dark\" controls preload=\"metadata\" " +
                        "src=\"" + HttpUtility.HtmlAttributeEncode(video.Url) + "\">" +
                        "Trình duyệt của bạn không hỗ trợ phát video.</video>";
                    break;

                default:
                    litPlayer.Text = "<div class=\"alert alert-warning\">Video của bài học này chưa khả dụng. " +
                                     "Vui lòng liên hệ giảng viên.</div>";
                    break;
            }

            // Token chống CSRF cho ProgressHandler: tạo một lần cho mỗi phiên đăng nhập
            string token = Session["ProgressToken"] as string;
            if (string.IsNullOrEmpty(token))
            {
                token = Guid.NewGuid().ToString("N");
                Session["ProgressToken"] = token;
            }

            // Vị trí bắt đầu: tiếp tục từ chỗ xem dở (bỏ qua nếu bài đã hoàn thành)
            int start = lesson.IsCompleted ? 0 : lesson.LastPositionSeconds;

            Dictionary<string, object> cfg = new Dictionary<string, object>();
            cfg["kind"] = video.Kind;
            cfg["videoId"] = video.VideoId ?? "";
            cfg["start"] = start;
            cfg["lessonId"] = lesson.LessonID;
            cfg["courseId"] = courseId;
            cfg["token"] = token;
            cfg["handler"] = ResolveUrl("~/Student/ProgressHandler.ashx");

            // Thay "<" để chuỗi JSON không thể kết thúc thẻ script sớm
            string json = new JavaScriptSerializer().Serialize(cfg).Replace("<", "\\u003c");
            litConfig.Text = "<script>window.EDU_LEARN=" + json + ";</script>";
        }

        // ---------- Đánh dấu hoàn thành thủ công (cần cho Vimeo hoặc khi không có JS) ----------
        protected void btnMarkDone_Click(object sender, EventArgs e)
        {
            SetCompleted(true);
        }

        protected void btnMarkUndone_Click(object sender, EventArgs e)
        {
            SetCompleted(false);
        }

        private void SetCompleted(bool completed)
        {
            int lessonId = QueryInt("lessonId");
            int percent;
            string error;
            // BLL kiểm tra học viên (từ Session) đã đăng ký khóa học chứa bài học này
            new EnrollmentBLL().SetCompleted(lessonId, completed, -1, out percent, out error);
            Response.Redirect(Request.RawUrl); // tải lại để cập nhật giao diện (tránh gửi lại form)
        }
    }
}
