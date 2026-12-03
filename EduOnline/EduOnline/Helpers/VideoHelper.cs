// File: Helpers/VideoHelper.cs
using System;
using System.Text.RegularExpressions;
using System.Web;

namespace EduOnline.Helpers
{
    /// <summary>Kết quả phân tích một đường dẫn video.</summary>
    public class VideoInfo
    {
        public string Kind { get; set; }       // youtube | vimeo | file | invalid
        public string VideoId { get; set; }    // ID video (YouTube/Vimeo)
        public string Url { get; set; }        // URL https đã được kiểm tra (loại file)
    }

    /// <summary>
    /// Kiểm tra và phân loại đường dẫn video. Chỉ chấp nhận https và các nguồn đã biết:
    /// YouTube, Vimeo hoặc tệp .mp4/.webm/.ogg. Địa chỉ nhúng (iframe) luôn được TỰ DỰNG từ ID
    /// đã kiểm tra, không dùng nguyên URL do người dùng nhập.
    /// </summary>
    public static class VideoHelper
    {
        private static readonly Regex YouTubeId = new Regex(@"^[A-Za-z0-9_-]{6,20}$", RegexOptions.Compiled);
        private static readonly Regex VimeoId = new Regex(@"^\d{4,12}$", RegexOptions.Compiled);

        public const string InvalidMessage =
            "Đường dẫn video không hợp lệ. Chỉ hỗ trợ liên kết https của YouTube, Vimeo " +
            "hoặc tệp video .mp4 / .webm / .ogg.";

        private static VideoInfo Invalid()
        {
            return new VideoInfo { Kind = "invalid" };
        }

        public static VideoInfo Parse(string url)
        {
            if (string.IsNullOrWhiteSpace(url) || url.Length > 1000) return Invalid();

            Uri uri;
            if (!Uri.TryCreate(url.Trim(), UriKind.Absolute, out uri)) return Invalid();
            if (uri.Scheme != Uri.UriSchemeHttps) return Invalid();

            string host = uri.Host.ToLowerInvariant();
            string[] segments = uri.AbsolutePath.Split(new[] { '/' }, StringSplitOptions.RemoveEmptyEntries);

            // ----- YouTube -----
            if (host == "www.youtube.com" || host == "youtube.com" || host == "m.youtube.com" ||
                host == "www.youtube-nocookie.com")
            {
                string id = null;
                if (segments.Length >= 1 && segments[0] == "watch")
                    id = HttpUtility.ParseQueryString(uri.Query)["v"];
                else if (segments.Length >= 2 &&
                         (segments[0] == "embed" || segments[0] == "shorts" || segments[0] == "live"))
                    id = segments[1];

                if (id != null && YouTubeId.IsMatch(id))
                    return new VideoInfo { Kind = "youtube", VideoId = id };
                return Invalid();
            }
            if (host == "youtu.be")
            {
                if (segments.Length >= 1 && YouTubeId.IsMatch(segments[0]))
                    return new VideoInfo { Kind = "youtube", VideoId = segments[0] };
                return Invalid();
            }

            // ----- Vimeo -----
            if (host == "vimeo.com" || host == "www.vimeo.com")
            {
                if (segments.Length >= 1 && VimeoId.IsMatch(segments[0]))
                    return new VideoInfo { Kind = "vimeo", VideoId = segments[0] };
                return Invalid();
            }
            if (host == "player.vimeo.com")
            {
                if (segments.Length >= 2 && segments[0] == "video" && VimeoId.IsMatch(segments[1]))
                    return new VideoInfo { Kind = "vimeo", VideoId = segments[1] };
                return Invalid();
            }

            // ----- Tệp video trực tiếp -----
            string path = uri.AbsolutePath.ToLowerInvariant();
            if (path.EndsWith(".mp4") || path.EndsWith(".webm") || path.EndsWith(".ogg"))
                return new VideoInfo { Kind = "file", Url = uri.AbsoluteUri };

            return Invalid();
        }

        /// <summary>Kiểm tra URL khi giảng viên lưu bài giảng.</summary>
        public static bool Validate(string url, out string error)
        {
            error = null;
            if (Parse(url).Kind == "invalid")
            {
                error = InvalidMessage;
                return false;
            }
            return true;
        }

        /// <summary>Tên nguồn video để hiển thị trong bảng quản lý.</summary>
        public static string KindName(object url)
        {
            switch (Parse(url as string).Kind)
            {
                case "youtube": return "YouTube";
                case "vimeo": return "Vimeo";
                case "file": return "Tệp video";
                default: return "Không hợp lệ";
            }
        }

        /// <summary>Link mở video gốc (đã mã hóa thuộc tính HTML); "#" nếu URL không hợp lệ.</summary>
        public static string SafeLink(object url)
        {
            string s = url as string;
            return Parse(s).Kind == "invalid" ? "#" : HttpUtility.HtmlAttributeEncode(s.Trim());
        }

        public static string VimeoEmbedUrl(string id)
        {
            return "https://player.vimeo.com/video/" + id;
        }
    }
}
