// File: Models/Quiz.cs
using System;
using System.Collections.Generic;

namespace EduOnline.Models
{
    public class Quiz
    {
        public int QuizID { get; set; }
        public int CourseID { get; set; }
        public string QuizName { get; set; }
        public string Description { get; set; }
        public int DurationMinutes { get; set; }
        public decimal PassingScore { get; set; }   // phần trăm (0-100) tổng điểm
        public int MaxAttempts { get; set; }
        public bool IsPublished { get; set; }
        public DateTime CreatedAt { get; set; }

        // Thông tin thống kê / JOIN
        public string CourseName { get; set; }
        public int QuestionCount { get; set; }
        public decimal TotalPoints { get; set; }
        public int AttemptCount { get; set; }       // giảng viên: tổng lượt làm; học viên: số lượt của mình

        // Chỉ dùng cho học viên
        public int InProgressAttemptId { get; set; }
        public int LastAttemptId { get; set; }
        public decimal? BestPercent { get; set; }
    }

    public class Question
    {
        public int QuestionID { get; set; }
        public int QuizID { get; set; }
        public string QuestionContent { get; set; }
        public decimal Points { get; set; }
        public int SortOrder { get; set; }
        public List<Answer> Answers { get; set; }

        public Question()
        {
            Answers = new List<Answer>();
        }
    }

    public class Answer
    {
        public int AnswerID { get; set; }
        public int QuestionID { get; set; }
        public string AnswerContent { get; set; }
        // Chỉ được nạp khi người xem có quyền (giảng viên, hoặc học viên sau khi chấm xong)
        public bool IsCorrect { get; set; }
    }

    public class QuizAttempt
    {
        public int AttemptID { get; set; }
        public int QuizID { get; set; }
        public int StudentID { get; set; }
        public DateTime StartedAt { get; set; }
        public DateTime? SubmittedAt { get; set; }
        public decimal? Score { get; set; }
        public decimal? TotalPoints { get; set; }
        public string Status { get; set; }          // InProgress | Submitted | TimedOut

        public string StudentName { get; set; }
        public string StudentEmail { get; set; }
        public string QuizName { get; set; }
        public int CourseID { get; set; }
        public int DurationMinutes { get; set; }
        public decimal PassingScore { get; set; }
        public int MaxAttempts { get; set; }
        public DateTime ServerNowUtc { get; set; }  // giờ máy chủ SQL tại thời điểm đọc

        public decimal Percent
        {
            get { return (TotalPoints.HasValue && TotalPoints.Value > 0 && Score.HasValue) ? Score.Value * 100 / TotalPoints.Value : 0; }
        }

        /// <summary>Số giây còn lại (không âm) tính theo giờ máy chủ.</summary>
        public int RemainingSeconds
        {
            get
            {
                double left = StartedAt.AddMinutes(DurationMinutes).Subtract(ServerNowUtc).TotalSeconds;
                return left <= 0 ? 0 : (int)Math.Ceiling(left);
            }
        }
    }

    /// <summary>Một dòng trong phần xem lại bài làm.</summary>
    public class AttemptReviewItem
    {
        public int QuestionID { get; set; }
        public string QuestionContent { get; set; }
        public decimal Points { get; set; }
        public decimal EarnedPoints { get; set; }
        public bool IsCorrect { get; set; }
        public string ChosenText { get; set; }      // null = không chọn
        public string CorrectText { get; set; }     // null = chưa được phép hiển thị
    }

    /// <summary>Dữ liệu trang làm bài (KHÔNG có đáp án đúng).</summary>
    public class TakeQuizData
    {
        public Quiz Quiz { get; set; }
        public QuizAttempt Attempt { get; set; }
        public List<Question> Questions { get; set; }
        public int AttemptNumber { get; set; }      // đây là lượt làm thứ mấy của học viên
    }

    /// <summary>Dữ liệu trang kết quả.</summary>
    public class QuizResultData
    {
        public QuizAttempt Attempt { get; set; }
        public Quiz Quiz { get; set; }
        public List<AttemptReviewItem> Review { get; set; }
        public bool Passed { get; set; }
        public bool ShowCorrect { get; set; }
        public int AttemptsLeft { get; set; }
    }
}
