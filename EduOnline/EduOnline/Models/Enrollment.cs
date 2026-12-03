// File: Models/Enrollment.cs
using System;
using System.Collections.Generic;

namespace EduOnline.Models
{
    public class Enrollment
    {
        public int EnrollmentID { get; set; }
        public int StudentID { get; set; }
        public int CourseID { get; set; }
        public DateTime EnrollDate { get; set; }
        public string Status { get; set; }     // Active | Completed | Cancelled
    }

    /// <summary>Khóa học mà học viên đã đăng ký, kèm tiến độ.</summary>
    public class EnrolledCourse
    {
        public int CourseID { get; set; }
        public string CourseName { get; set; }
        public string Thumbnail { get; set; }
        public string CategoryName { get; set; }
        public string InstructorName { get; set; }
        public string Level { get; set; }
        public string CourseStatus { get; set; }   // trạng thái khóa học (Published...)
        public string EnrollStatus { get; set; }   // Active | Completed
        public DateTime EnrollDate { get; set; }
        public int TotalLessons { get; set; }
        public int CompletedLessons { get; set; }
        public int NextLessonId { get; set; }      // bài đầu tiên chưa hoàn thành (0 = không có)

        public int ProgressPercent
        {
            get { return TotalLessons == 0 ? 0 : CompletedLessons * 100 / TotalLessons; }
        }
    }

    /// <summary>Dữ liệu cho trang học video.</summary>
    public class LearningData
    {
        public Course Course { get; set; }
        public List<Section> Sections { get; set; }
        public Lesson Current { get; set; }
        public Lesson Previous { get; set; }
        public Lesson Next { get; set; }
        public int CompletedCount { get; set; }
        public int TotalCount { get; set; }

        public int Percent
        {
            get { return TotalCount == 0 ? 0 : CompletedCount * 100 / TotalCount; }
        }
    }
}
