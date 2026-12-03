// File: Models/Section.cs (cập nhật Giai đoạn 4: thêm LessonCount, TotalSeconds)
using System.Collections.Generic;

namespace EduOnline.Models
{
    public class Section
    {
        public int SectionID { get; set; }
        public int CourseID { get; set; }
        public string SectionName { get; set; }
        public int SortOrder { get; set; }
        public List<Lesson> Lessons { get; set; }

        // Dùng cho trang quản lý chương (không cần nạp cả danh sách bài học)
        public int LessonCount { get; set; }
        public int TotalSeconds { get; set; }

        public Section()
        {
            Lessons = new List<Lesson>();
        }
    }
}
