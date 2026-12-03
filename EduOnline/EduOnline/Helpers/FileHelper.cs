// File: Helpers/FileHelper.cs
using System;
using System.IO;
using System.Web;

namespace EduOnline.Helpers
{
    /// <summary>
    /// Lưu và xóa ảnh thumbnail một cách an toàn:
    /// - giới hạn dung lượng,
    /// - kiểm tra NỘI DUNG file (chữ ký đầu file), không tin phần mở rộng người dùng gửi,
    /// - tự đặt tên file bằng GUID, bỏ hẳn tên gốc.
    /// </summary>
    public static class FileHelper
    {
        private const string ThumbFolder = "~/Uploads/Thumbnails/";
        private const int MaxThumbBytes = 2 * 1024 * 1024; // 2 MB

        /// <summary>Lưu ảnh thumbnail. Trả về đường dẫn ảo, hoặc null nếu lỗi (error có nội dung).</summary>
        public static string SaveThumbnail(HttpPostedFile file, out string error)
        {
            error = null;
            if (file == null || file.ContentLength == 0)
            {
                error = "Chưa chọn tệp ảnh.";
                return null;
            }
            if (file.ContentLength > MaxThumbBytes)
            {
                error = "Ảnh quá lớn, tối đa 2 MB.";
                return null;
            }

            try
            {
                byte[] head = new byte[12];
                file.InputStream.Position = 0;
                int read = file.InputStream.Read(head, 0, head.Length);
                string ext = DetectImageExtension(head, read);
                if (ext == null)
                {
                    error = "Chỉ chấp nhận ảnh JPG, PNG hoặc WEBP hợp lệ.";
                    return null;
                }

                string folder = HttpContext.Current.Server.MapPath(ThumbFolder);
                Directory.CreateDirectory(folder);

                string fileName = Guid.NewGuid().ToString("N") + ext;
                file.SaveAs(Path.Combine(folder, fileName));
                return ThumbFolder + fileName;
            }
            catch (IOException ex)
            {
                System.Diagnostics.Trace.TraceError(ex.ToString());
                error = "Không lưu được ảnh, vui lòng thử lại.";
                return null;
            }
            catch (UnauthorizedAccessException ex)
            {
                System.Diagnostics.Trace.TraceError(ex.ToString());
                error = "Không có quyền ghi vào thư mục Uploads/Thumbnails.";
                return null;
            }
        }

        /// <summary>Xóa file thumbnail cũ. Chỉ xóa trong đúng thư mục Uploads/Thumbnails.</summary>
        public static void DeleteThumbnail(string virtualPath)
        {
            if (string.IsNullOrEmpty(virtualPath)) return;
            if (!virtualPath.StartsWith(ThumbFolder, StringComparison.OrdinalIgnoreCase)) return;

            try
            {
                // Path.GetFileName loại bỏ mọi thư mục, tránh ../ để thoát khỏi thư mục cho phép
                string name = Path.GetFileName(virtualPath);
                if (string.IsNullOrEmpty(name)) return;
                string physical = HttpContext.Current.Server.MapPath(ThumbFolder + name);
                if (File.Exists(physical)) File.Delete(physical);
            }
            catch (Exception ex)
            {
                // Không để lỗi xóa file làm hỏng nghiệp vụ chính
                System.Diagnostics.Trace.TraceWarning(ex.ToString());
            }
        }

        /// <summary>Nhận diện JPG / PNG / WEBP theo chữ ký đầu file. Trả về phần mở rộng hoặc null.</summary>
        private static string DetectImageExtension(byte[] h, int length)
        {
            if (length >= 3 && h[0] == 0xFF && h[1] == 0xD8 && h[2] == 0xFF) return ".jpg";

            if (length >= 8 && h[0] == 0x89 && h[1] == 0x50 && h[2] == 0x4E && h[3] == 0x47 &&
                h[4] == 0x0D && h[5] == 0x0A && h[6] == 0x1A && h[7] == 0x0A) return ".png";

            // WEBP: "RIFF" ???? "WEBP"
            if (length >= 12 && h[0] == 0x52 && h[1] == 0x49 && h[2] == 0x46 && h[3] == 0x46 &&
                h[8] == 0x57 && h[9] == 0x45 && h[10] == 0x42 && h[11] == 0x50) return ".webp";

            return null;
        }
    }
}
