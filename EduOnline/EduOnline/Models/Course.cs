// File: Models/Course.cs
using System;

namespace EduOnline.Models
{
    /// <summary>Khóa học + các thông tin thống kê dùng để hiển thị.</summary>
    public class Course
    {
        public int CourseID { get; set; }
        public string CourseName { get; set; }
        public string Description { get; set; }
        public string Thumbnail { get; set; }      // đường dẫn ảo, ví dụ ~/Uploads/Thumbnails/abc.jpg
        public int CategoryID { get; set; }
        public int InstructorID { get; set; }
        public string Level { get; set; }
        public bool IsFree { get; set; }
        public string Status { get; set; }         // Draft | Pending | Published | Rejected
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        // Dữ liệu lấy từ JOIN / truy vấn con
        public string CategoryName { get; set; }
        public string InstructorName { get; set; }
        public int LessonCount { get; set; }
        public int TotalSeconds { get; set; }
        public int StudentCount { get; set; }
        public double? AvgRating { get; set; }
        public int ReviewCount { get; set; }
    }

    /// <summary>Điều kiện tìm kiếm / lọc khóa học (dùng chung cho trang công khai, Admin, Instructor).</summary>
    public class CourseFilter
    {
        public string Keyword { get; set; }
        public int CategoryId { get; set; }        // 0 = tất cả
        public string Level { get; set; }          // rỗng = tất cả
        public int InstructorId { get; set; }      // 0 = tất cả
        public string Status { get; set; }         // rỗng = tất cả
        public string Sort { get; set; }           // new | popular | rating | name
        public int Page { get; set; }
        public int PageSize { get; set; }

        public CourseFilter()
        {
            Page = 1;
            PageSize = 9;
            Sort = "new";
        }
    }

    /// <summary>Số liệu thống kê hiển thị ở trang chủ.</summary>
    public class HomeStats
    {
        public int StudentCount { get; set; }
        public int InstructorCount { get; set; }
        public int CourseCount { get; set; }
        public int LessonCount { get; set; }
    }
}
