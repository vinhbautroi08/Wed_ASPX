// File: Helpers/ChartHelper.cs
using System.Collections.Generic;
using System.Web.Script.Serialization;
using EduOnline.Models;

namespace EduOnline.Helpers
{
    /// <summary>Tạo cấu hình biểu đồ và đoạn script gửi cho trình duyệt.</summary>
    public static class ChartHelper
    {
        /// <summary>Biểu đồ một chuỗi dữ liệu từ danh sách (tên, giá trị).</summary>
        public static ChartConfig Single(string id, string type, string seriesLabel, List<NamedValue> data,
                                         bool horizontal, bool percent)
        {
            ChartConfig c = new ChartConfig { Id = id, Type = type, Horizontal = horizontal, Percent = percent };
            ChartDataset ds = new ChartDataset { Label = seriesLabel };
            foreach (NamedValue v in data)
            {
                c.Labels.Add(v.Name);
                ds.Data.Add(decimal.Round(v.Value, 1));
            }
            c.Datasets.Add(ds);
            return c;
        }

        /// <summary>Thêm một chuỗi dữ liệu nữa (cùng nhãn trục) vào biểu đồ đã có.</summary>
        public static void AddSeries(ChartConfig c, string seriesLabel, List<NamedValue> data)
        {
            ChartDataset ds = new ChartDataset { Label = seriesLabel };
            foreach (NamedValue v in data) ds.Data.Add(decimal.Round(v.Value, 1));
            c.Datasets.Add(ds);
        }

        /// <summary>
        /// Đoạn script ghi cấu hình vào window.EDU_CHARTS. Thay "&lt;" để dữ liệu (ví dụ tên khóa học)
        /// không thể đóng thẻ script sớm.
        /// </summary>
        public static string ToScript(List<ChartConfig> charts)
        {
            string json = new JavaScriptSerializer().Serialize(charts).Replace("<", "\\u003c");
            return "<script>window.EDU_CHARTS=" + json + ";</script>";
        }
    }
}
