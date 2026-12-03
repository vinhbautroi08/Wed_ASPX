// File: Models/Lesson.cs (cập nhật Giai đoạn 4: thêm IsCompleted, LastPositionSeconds)
using System;

namespace EduOnline.Models
{
    public class Lesson
    {
        public int LessonID { get; set; }
        public int SectionID { get; set; }
        public string LessonTitle { get; set; }
        public string VideoURL { get; set; }      // chỉ nạp cho giảng viên chủ khóa học và học viên đã đăng ký
        public string Description { get; set; }
        public int DurationSeconds { get; set; }
        public int SortOrder { get; set; }
        public DateTime CreatedAt { get; set; }

        // Tiến độ của học viên đang học (chỉ có giá trị khi nạp cho học viên)
        public bool IsCompleted { get; set; }
        public int LastPositionSeconds { get; set; }
    }
}
