// File: Models/Review.cs
using System;

namespace EduOnline.Models
{
    public class Review
    {
        public int ReviewID { get; set; }
        public int CourseID { get; set; }
        public int StudentID { get; set; }
        public int Rating { get; set; }             // 1..5
        public string Comment { get; set; }
        public DateTime CreatedAt { get; set; }

        public string StudentName { get; set; }
        public string CourseName { get; set; }
    }
}
