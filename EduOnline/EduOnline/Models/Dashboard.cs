// File: Models/Dashboard.cs
using System;
using System.Collections.Generic;

namespace EduOnline.Models
{
    /// <summary>Một cặp (tên, giá trị) dùng cho biểu đồ.</summary>
    public class NamedValue
    {
        public string Name { get; set; }
        public decimal Value { get; set; }
    }

    public class AdminStats
    {
        public int TotalUsers { get; set; }
        public int StudentCount { get; set; }
        public int InstructorCount { get; set; }
        public int TotalCourses { get; set; }
        public int PendingCourses { get; set; }
        public int PublishedCourses { get; set; }
        public int EnrollmentCount { get; set; }
        public int ReviewCount { get; set; }

        public List<NamedValue> EnrollmentsByMonth { get; set; }
        public List<NamedValue> NewUsersByMonth { get; set; }
        public List<NamedValue> CoursesByStatus { get; set; }     // Name = mã trạng thái (Draft, Pending...)
        public List<NamedValue> TopCourses { get; set; }
    }

    public class InstructorStats
    {
        public int TotalCourses { get; set; }
        public int PublishedCourses { get; set; }
        public int StudentCount { get; set; }
        public int UngradedCount { get; set; }
        public decimal? AvgQuizPercent { get; set; }

        public List<NamedValue> StudentsPerCourse { get; set; }
        public List<NamedValue> QuizAverages { get; set; }
        public List<Submission> RecentUngraded { get; set; }
    }

    /// <summary>Một dòng trong trang "Học viên của tôi" của giảng viên.</summary>
    public class StudentProgressRow
    {
        public int StudentID { get; set; }
        public string StudentName { get; set; }
        public string StudentEmail { get; set; }
        public int CourseID { get; set; }
        public string CourseName { get; set; }
        public DateTime EnrollDate { get; set; }
        public string EnrollStatus { get; set; }
        public int TotalLessons { get; set; }
        public int CompletedLessons { get; set; }
        public decimal? AvgQuizPercent { get; set; }

        public int ProgressPercent
        {
            get { return TotalLessons == 0 ? 0 : CompletedLessons * 100 / TotalLessons; }
        }
    }

    /// <summary>Một dòng trong trang quản lý người dùng của Admin.</summary>
    public class AdminUserRow
    {
        public int UserID { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string RoleName { get; set; }
        public bool Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public int CourseCount { get; set; }        // số khóa học đã tạo (giảng viên)
        public int EnrollCount { get; set; }        // số khóa học đã đăng ký (học viên)
    }

    // ---- Cấu hình biểu đồ gửi cho Chart.js (Content/js/dashboard.js) ----
    public class ChartDataset
    {
        public string Label { get; set; }
        public List<decimal> Data { get; set; }

        public ChartDataset()
        {
            Data = new List<decimal>();
        }
    }

    public class ChartConfig
    {
        public string Id { get; set; }              // id của thẻ canvas
        public string Type { get; set; }            // bar | line | doughnut
        public bool Horizontal { get; set; }        // biểu đồ cột ngang
        public bool Percent { get; set; }           // trục giá trị cố định 0-100
        public List<string> Labels { get; set; }
        public List<ChartDataset> Datasets { get; set; }

        public ChartConfig()
        {
            Labels = new List<string>();
            Datasets = new List<ChartDataset>();
        }
    }
}
