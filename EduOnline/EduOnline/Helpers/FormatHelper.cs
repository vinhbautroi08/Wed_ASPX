// File: Helpers/FormatHelper.cs
using System;
using System.Collections.Generic;
using System.Web;

namespace EduOnline.Helpers
{
    /// <summary>Một nút trong thanh phân trang.</summary>
    public class PagerItem
    {
        public string Text { get; set; }
        public string Url { get; set; }       // null = không bấm được (dấu ...)
        public bool Active { get; set; }
    }

    /// <summary>Các hàm định dạng dùng trong giao diện (.aspx).</summary>
    public static class FormatHelper
    {
        // Ảnh mặc định (SVG nhúng sẵn) khi khóa học chưa có thumbnail
        private const string PlaceholderThumb =
            "data:image/svg+xml;utf8,%3Csvg xmlns='http://www.w3.org/2000/svg' width='640' height='360'%3E" +
            "%3Cdefs%3E%3ClinearGradient id='g' x1='0' y1='0' x2='1' y2='1'%3E" +
            "%3Cstop offset='0' stop-color='%232563EB'/%3E%3Cstop offset='1' stop-color='%230F172A'/%3E" +
            "%3C/linearGradient%3E%3C/defs%3E%3Crect width='640' height='360' fill='url(%23g)'/%3E" +
            "%3Ctext x='320' y='195' font-family='Segoe UI,Arial' font-size='44' font-weight='700' " +
            "fill='white' fill-opacity='.85' text-anchor='middle'%3EEduOnline%3C/text%3E%3C/svg%3E";

        /// <summary>Đổi đường dẫn ảo của thumbnail thành URL; chỉ chấp nhận thư mục Uploads/Thumbnails.</summary>
        public static string Thumb(object path)
        {
            string p = path as string;
            if (string.IsNullOrEmpty(p) ||
                !p.StartsWith("~/Uploads/Thumbnails/", StringComparison.OrdinalIgnoreCase) ||
                p.Contains(".."))
            {
                return PlaceholderThumb;
            }
            return VirtualPathUtility.ToAbsolute(p);
        }

        /// <summary>Đổi số giây thành "2 giờ 15 phút".</summary>
        public static string Duration(object seconds)
        {
            int s = seconds == null || seconds == DBNull.Value ? 0 : Convert.ToInt32(seconds);
            int minutes = s / 60;
            int hours = minutes / 60;
            minutes = minutes % 60;
            if (hours > 0) return hours + " giờ " + minutes + " phút";
            return minutes + " phút";
        }

        /// <summary>Đổi số giây thành "12:30" cho từng bài học.</summary>
        public static string ClockTime(object seconds)
        {
            int s = seconds == null || seconds == DBNull.Value ? 0 : Convert.ToInt32(seconds);
            return (s / 60) + ":" + (s % 60).ToString("00");
        }

        public static string LevelClass(object level)
        {
            switch (level as string)
            {
                case "Cơ bản": return "bg-success";
                case "Trung bình": return "bg-warning text-dark";
                case "Nâng cao": return "bg-danger";
                default: return "bg-secondary";
            }
        }

        public static string StatusText(object status)
        {
            switch (status as string)
            {
                case "Draft": return "Bản nháp";
                case "Pending": return "Chờ duyệt";
                case "Published": return "Đã xuất bản";
                case "Rejected": return "Bị từ chối";
                default: return "";
            }
        }

        public static string StatusClass(object status)
        {
            switch (status as string)
            {
                case "Draft": return "bg-secondary";
                case "Pending": return "bg-warning text-dark";
                case "Published": return "bg-success";
                case "Rejected": return "bg-danger";
                default: return "bg-secondary";
            }
        }

        /// <summary>Hiển thị điểm đánh giá, ví dụ "★ 4,5 (12)".</summary>
        public static string Rating(object avg, object count)
        {
            if (avg == null || avg == DBNull.Value) return "Chưa có đánh giá";
            return "★ " + Convert.ToDouble(avg).ToString("0.0") + " (" + count + ")";
        }

        /// <summary>Ngày giờ trong DB lưu UTC; đổi sang giờ máy chủ để hiển thị.</summary>
        public static string Date(object value)
        {
            if (value == null || value == DBNull.Value) return "";
            DateTime d = Convert.ToDateTime(value);
            return DateTime.SpecifyKind(d, DateTimeKind.Utc).ToLocalTime().ToString("dd/MM/yyyy");
        }

        /// <summary>
        /// Tạo danh sách nút phân trang: luôn có trang đầu, trang cuối và 2 trang quanh trang hiện tại.
        /// urlFor trả về URL tuyệt đối của một số trang.
        /// </summary>
        public static List<PagerItem> BuildPager(int current, int totalPages, Func<int, string> urlFor)
        {
            List<PagerItem> items = new List<PagerItem>();
            if (totalPages <= 1) return items;

            if (current > 1)
                items.Add(new PagerItem { Text = "«", Url = HttpUtility.HtmlAttributeEncode(urlFor(current - 1)) });

            int last = 0;
            for (int p = 1; p <= totalPages; p++)
            {
                if (p == 1 || p == totalPages || Math.Abs(p - current) <= 2)
                {
                    if (last != 0 && p - last > 1)
                        items.Add(new PagerItem { Text = "…", Url = null });
                    items.Add(new PagerItem
                    {
                        Text = p.ToString(),
                        Url = HttpUtility.HtmlAttributeEncode(urlFor(p)),
                        Active = (p == current)
                    });
                    last = p;
                }
            }

            if (current < totalPages)
                items.Add(new PagerItem { Text = "»", Url = HttpUtility.HtmlAttributeEncode(urlFor(current + 1)) });
            return items;
        }
    }
}
