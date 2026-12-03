// File: Models/Assignment.cs
using System;

namespace EduOnline.Models
{
    public class Assignment
    {
        public int AssignmentID { get; set; }
        public int CourseID { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime? DueDate { get; set; }      // UTC; null = không có hạn nộp
        public decimal MaxScore { get; set; }
        public DateTime CreatedAt { get; set; }

        public string CourseName { get; set; }
        public int SubmissionCount { get; set; }
        public int UngradedCount { get; set; }

        // Chỉ dùng cho học viên
        public int MySubmissionId { get; set; }
        public DateTime? MySubmittedAt { get; set; }
        public decimal? MyScore { get; set; }
        public DateTime? MyGradedAt { get; set; }

        public bool IsOverdue
        {
            get { return DueDate.HasValue && DateTime.UtcNow > DueDate.Value; }
        }
    }

    public class Submission
    {
        public int SubmissionID { get; set; }
        public int AssignmentID { get; set; }
        public int StudentID { get; set; }
        public string Content { get; set; }
        public string FileURL { get; set; }         // đường dẫn ảo trong App_Data/Assignments
        public DateTime SubmittedAt { get; set; }
        public decimal? Score { get; set; }
        public string Feedback { get; set; }
        public DateTime? GradedAt { get; set; }
        public int? GradedBy { get; set; }

        public string StudentName { get; set; }
        public string StudentEmail { get; set; }
        public string AssignmentTitle { get; set; }
        public decimal MaxScore { get; set; }
        public DateTime? DueDate { get; set; }
        public int CourseID { get; set; }
        public int InstructorID { get; set; }       // giảng viên sở hữu khóa học

        public bool IsGraded
        {
            get { return GradedAt.HasValue; }
        }

        public bool IsLate
        {
            get { return DueDate.HasValue && SubmittedAt > DueDate.Value; }
        }
    }
}
