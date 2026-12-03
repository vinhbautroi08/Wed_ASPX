// File: Helpers/InputHelper.cs
using System;
using System.Globalization;

namespace EduOnline.Helpers
{
    /// <summary>Đọc dữ liệu nhập (số thập phân, ngày giờ) và định dạng ngày giờ để hiển thị.</summary>
    public static class InputHelper
    {
        /// <summary>
        /// Đọc số thập phân, chấp nhận cả "7,5" (kiểu Việt Nam) và "7.5". Không cho dấu phân cách hàng nghìn
        /// để "1.5" không bị hiểu nhầm thành 15.
        /// </summary>
        public static bool TryDecimal(string text, out decimal value)
        {
            value = 0;
            if (string.IsNullOrWhiteSpace(text)) return false;
            text = text.Trim();
            return decimal.TryParse(text, NumberStyles.AllowDecimalPoint, CultureInfo.CurrentCulture, out value) ||
                   decimal.TryParse(text, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out value);
        }

        public static bool TryInt(string text, out int value)
        {
            value = 0;
            if (string.IsNullOrWhiteSpace(text)) return false;
            return int.TryParse(text.Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out value);
        }

        /// <summary>Đổi giá trị của ô datetime-local ("yyyy-MM-ddTHH:mm", giờ địa phương) sang UTC.</summary>
        public static bool TryLocalInputToUtc(string text, out DateTime utc)
        {
            utc = DateTime.MinValue;
            DateTime local;
            if (!DateTime.TryParseExact((text ?? "").Trim(), "yyyy-MM-ddTHH:mm", CultureInfo.InvariantCulture,
                                        DateTimeStyles.None, out local))
                return false;
            utc = DateTime.SpecifyKind(local, DateTimeKind.Local).ToUniversalTime();
            return true;
        }

        /// <summary>Giá trị UTC trong DB -> chuỗi cho ô datetime-local (giờ địa phương).</summary>
        public static string UtcToLocalInput(DateTime? utc)
        {
            if (!utc.HasValue) return "";
            return DateTime.SpecifyKind(utc.Value, DateTimeKind.Utc).ToLocalTime()
                           .ToString("yyyy-MM-ddTHH:mm", CultureInfo.InvariantCulture);
        }

        /// <summary>Hiển thị ngày giờ (giờ địa phương), ví dụ 25/12/2026 14:30.</summary>
        public static string DateTimeText(object utc)
        {
            if (utc == null || utc == DBNull.Value) return "";
            DateTime d = Convert.ToDateTime(utc);
            return DateTime.SpecifyKind(d, DateTimeKind.Utc).ToLocalTime().ToString("dd/MM/yyyy HH:mm");
        }

        /// <summary>Hiển thị điểm, bỏ phần thập phân thừa: 8 hoặc 7,5.</summary>
        public static string ScoreText(object score)
        {
            if (score == null || score == DBNull.Value) return "";
            return Convert.ToDecimal(score).ToString("0.##");
        }
    }
}
