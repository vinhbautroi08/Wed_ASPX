// File: Pages/SubmissionFile.ashx.cs
using System;
using System.IO;
using System.Web;
using System.Web.SessionState;
using EduOnline.BLL;
using EduOnline.Helpers;
using EduOnline.Models;

namespace EduOnline.Pages
{
    /// <summary>
    /// Tải file bài nộp (?id=SubmissionID). File nằm trong App_Data nên không truy cập trực tiếp được;
    /// handler kiểm tra quyền: học viên nộp bài, giảng viên chủ khóa học hoặc Admin.
    /// </summary>
    public class SubmissionFile : IHttpHandler, IRequiresSessionState
    {
        public bool IsReusable
        {
            get { return false; }
        }

        public void ProcessRequest(HttpContext context)
        {
            HttpResponse res = context.Response;

            int id;
            if (!int.TryParse(context.Request.QueryString["id"], out id) || id <= 0)
            {
                NotFound(res);
                return;
            }

            string error;
            Submission s = new AssignmentBLL().GetSubmissionForDownload(id, out error);
            string path = s == null ? null : SubmissionFileHelper.GetPhysicalPath(s.FileURL);
            if (path == null || !File.Exists(path))
            {
                NotFound(res);
                return;
            }

            // Tên tải về do hệ thống đặt, không dùng tên file người dùng
            string ext = Path.GetExtension(path);
            string downloadName = "BaiNop_" + s.SubmissionID + ext;

            res.Clear();
            res.ContentType = SubmissionFileHelper.ContentTypeFor(path);
            res.AddHeader("Content-Disposition", "attachment; filename=\"" + downloadName + "\"");
            res.AddHeader("X-Content-Type-Options", "nosniff");
            res.Cache.SetCacheability(HttpCacheability.Private);
            res.TransmitFile(path);
        }

        private static void NotFound(HttpResponse res)
        {
            res.StatusCode = 404;
            res.TrySkipIisCustomErrors = true;
            res.ContentType = "text/plain";
            res.Write("Khong tim thay tep.");
        }
    }
}
