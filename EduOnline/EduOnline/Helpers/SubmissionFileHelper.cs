// File: Helpers/SubmissionFileHelper.cs
using System;
using System.IO;
using System.Web;

namespace EduOnline.Helpers
{
    /// <summary>
    /// Lưu file bài nộp trong App_Data/Assignments (ASP.NET chặn truy cập trực tiếp thư mục này).
    /// File chỉ được tải về qua Pages/SubmissionFile.ashx sau khi kiểm tra quyền.
    /// </summary>
    public static class SubmissionFileHelper
    {
        private const string Folder = "~/App_Data/Assignments/";
        private const int MaxBytes = 5 * 1024 * 1024; // 5 MB

        public const string AllowedText = "PDF, DOCX, ZIP, TXT, PNG hoặc JPG, tối đa 5 MB";

        /// <summary>Lưu file, trả về đường dẫn ảo; null nếu không hợp lệ (error có nội dung).</summary>
        public static string Save(HttpPostedFile file, out string error)
        {
            error = null;
            if (file == null || file.ContentLength == 0)
            {
                error = "Chưa chọn tệp.";
                return null;
            }
            if (file.ContentLength > MaxBytes)
            {
                error = "Tệp quá lớn, tối đa 5 MB.";
                return null;
            }

            // 1. Phần mở rộng phải nằm trong danh sách cho phép
            string ext = Path.GetExtension(file.FileName ?? "").ToLowerInvariant();
            if (Array.IndexOf(new[] { ".pdf", ".docx", ".zip", ".txt", ".png", ".jpg", ".jpeg" }, ext) < 0)
            {
                error = "Chỉ chấp nhận tệp " + AllowedText + ".";
                return null;
            }
            if (ext == ".jpeg") ext = ".jpg";

            try
            {
                // 2. Nội dung thực tế của file phải khớp loại file
                byte[] head = new byte[4096];
                file.InputStream.Position = 0;
                int read = file.InputStream.Read(head, 0, head.Length);
                if (!ContentMatches(ext, head, read))
                {
                    error = "Nội dung tệp không khớp với định dạng " + ext + ".";
                    return null;
                }

                // 3. Tên file do hệ thống tạo (GUID), bỏ hoàn toàn tên gốc
                string folder = HttpContext.Current.Server.MapPath(Folder);
                Directory.CreateDirectory(folder);
                string name = Guid.NewGuid().ToString("N") + ext;
                file.SaveAs(Path.Combine(folder, name));
                return Folder + name;
            }
            catch (IOException ex)
            {
                System.Diagnostics.Trace.TraceError(ex.ToString());
                error = "Không lưu được tệp, vui lòng thử lại.";
                return null;
            }
            catch (UnauthorizedAccessException ex)
            {
                System.Diagnostics.Trace.TraceError(ex.ToString());
                error = "Không có quyền ghi vào thư mục lưu bài nộp.";
                return null;
            }
        }

        public static void Delete(string virtualPath)
        {
            string physical = GetPhysicalPath(virtualPath);
            if (physical == null) return;
            try
            {
                if (File.Exists(physical)) File.Delete(physical);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceWarning(ex.ToString());
            }
        }

        /// <summary>Đường dẫn vật lý của file bài nộp; null nếu đường dẫn không nằm trong thư mục cho phép.</summary>
        public static string GetPhysicalPath(string virtualPath)
        {
            if (string.IsNullOrEmpty(virtualPath) ||
                !virtualPath.StartsWith(Folder, StringComparison.OrdinalIgnoreCase)) return null;
            string name = Path.GetFileName(virtualPath); // loại bỏ mọi thư mục con / ../
            if (string.IsNullOrEmpty(name)) return null;
            return HttpContext.Current.Server.MapPath(Folder + name);
        }

        public static string ContentTypeFor(string fileName)
        {
            switch (Path.GetExtension(fileName ?? "").ToLowerInvariant())
            {
                case ".pdf": return "application/pdf";
                case ".docx": return "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
                case ".zip": return "application/zip";
                case ".txt": return "text/plain; charset=utf-8";
                case ".png": return "image/png";
                case ".jpg": return "image/jpeg";
                default: return "application/octet-stream";
            }
        }

        private static bool ContentMatches(string ext, byte[] h, int n)
        {
            switch (ext)
            {
                case ".pdf":
                    return n >= 4 && h[0] == 0x25 && h[1] == 0x50 && h[2] == 0x44 && h[3] == 0x46;      // %PDF
                case ".docx":
                case ".zip":
                    return n >= 4 && h[0] == 0x50 && h[1] == 0x4B && h[2] == 0x03 && h[3] == 0x04;      // PK..
                case ".png":
                    return n >= 8 && h[0] == 0x89 && h[1] == 0x50 && h[2] == 0x4E && h[3] == 0x47 &&
                           h[4] == 0x0D && h[5] == 0x0A && h[6] == 0x1A && h[7] == 0x0A;
                case ".jpg":
                    return n >= 3 && h[0] == 0xFF && h[1] == 0xD8 && h[2] == 0xFF;
                case ".txt":
                    for (int i = 0; i < n; i++) if (h[i] == 0) return false; // văn bản thuần không chứa byte 0
                    return true;
                default:
                    return false;
            }
        }
    }
}
