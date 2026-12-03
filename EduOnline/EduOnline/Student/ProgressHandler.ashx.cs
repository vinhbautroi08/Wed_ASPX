// File: Student/ProgressHandler.ashx.cs
using System;
using System.Web;
using System.Web.SessionState;
using EduOnline.BLL;
using EduOnline.Helpers;

namespace EduOnline.Student
{
    /// <summary>
    /// Nhận yêu cầu lưu tiến độ từ trình phát video (AJAX).
    /// Bảo vệ: chỉ POST, phải đăng nhập là Student, tài khoản còn hoạt động,
    /// có token trong Session (chống CSRF). StudentID luôn lấy từ Session,
    /// BLL kiểm tra học viên đã đăng ký khóa học chứa bài học đó.
    /// </summary>
    public class ProgressHandler : IHttpHandler, IRequiresSessionState
    {
        public bool IsReusable
        {
            get { return false; }
        }

        public void ProcessRequest(HttpContext context)
        {
            HttpResponse res = context.Response;
            res.ContentType = "application/json";
            res.Cache.SetCacheability(HttpCacheability.NoCache);
            res.Cache.SetNoStore();

            if (context.Request.HttpMethod != "POST")
            {
                Fail(res, 405, "method");
                return;
            }
            if (!AuthHelper.IsAuthenticated || AuthHelper.CurrentRole != RoleNames.Student)
            {
                Fail(res, 401, "auth");
                return;
            }
            if (!new UserBLL().IsAccountActive(AuthHelper.CurrentUserId))
            {
                Fail(res, 401, "locked");
                return;
            }

            // Kiểm tra token do trang Learning.aspx tạo và lưu trong Session
            string expected = context.Session["ProgressToken"] as string;
            string actual = context.Request.Headers["X-Edu-Token"];
            if (string.IsNullOrEmpty(expected) || !SameText(expected, actual))
            {
                Fail(res, 403, "token");
                return;
            }

            string action = context.Request.Form["action"];
            int lessonId, position;
            if (!int.TryParse(context.Request.Form["lessonId"], out lessonId) || lessonId <= 0 ||
                !int.TryParse(context.Request.Form["position"], out position))
            {
                Fail(res, 400, "input");
                return;
            }

            EnrollmentBLL bll = new EnrollmentBLL();
            string error;

            if (action == "position")
            {
                if (bll.SavePosition(lessonId, position, out error))
                    res.Write("{\"ok\":true}");
                else
                    Fail(res, 400, "denied");
            }
            else if (action == "complete")
            {
                int percent;
                if (bll.SetCompleted(lessonId, true, position, out percent, out error))
                    res.Write("{\"ok\":true,\"percent\":" + percent + "}");
                else
                    Fail(res, 400, "denied");
            }
            else
            {
                Fail(res, 400, "action");
            }
        }

        private static void Fail(HttpResponse res, int statusCode, string code)
        {
            res.StatusCode = statusCode;
            res.TrySkipIisCustomErrors = true;
            res.Write("{\"ok\":false,\"error\":\"" + code + "\"}");
        }

        /// <summary>So sánh chuỗi thời gian cố định (tránh tấn công đo thời gian).</summary>
        private static bool SameText(string a, string b)
        {
            if (a == null || b == null || a.Length != b.Length) return false;
            int diff = 0;
            for (int i = 0; i < a.Length; i++) diff |= a[i] ^ b[i];
            return diff == 0;
        }
    }
}
