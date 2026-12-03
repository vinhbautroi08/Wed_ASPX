// File: DAL/EnrollmentDAL.cs
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using EduOnline.Models;

namespace EduOnline.DAL
{
    public enum EnrollResult
    {
        Success,
        NotPublished,
        AlreadyEnrolled
    }

    /// <summary>Truy cập bảng Enrollments.</summary>
    public class EnrollmentDAL
    {
        /// <summary>Học viên đã đăng ký (chưa hủy) khóa học này chưa?</summary>
        public bool IsEnrolled(int studentId, int courseId)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(
                "SELECT COUNT(1) FROM Enrollments " +
                "WHERE StudentID = @StudentId AND CourseID = @CourseId AND Status <> 'Cancelled'", conn))
            {
                cmd.Parameters.Add("@StudentId", SqlDbType.Int).Value = studentId;
                cmd.Parameters.Add("@CourseId", SqlDbType.Int).Value = courseId;
                conn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        /// <summary>
        /// Đăng ký khóa học trong một transaction: khóa dòng khóa học, kiểm tra còn Published,
        /// kiểm tra chưa đăng ký rồi mới thêm. UNIQUE(StudentID, CourseID) là lớp bảo vệ cuối cùng.
        /// </summary>
        public EnrollResult Enroll(int studentId, int courseId)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                conn.Open();
                using (SqlTransaction tx = conn.BeginTransaction())
                {
                    try
                    {
                        string status;
                        using (SqlCommand cmd = new SqlCommand(
                            "SELECT Status FROM Courses WITH (UPDLOCK, HOLDLOCK) WHERE CourseID = @CourseId", conn, tx))
                        {
                            cmd.Parameters.Add("@CourseId", SqlDbType.Int).Value = courseId;
                            status = cmd.ExecuteScalar() as string;
                        }
                        if (status != "Published") return EnrollResult.NotPublished;

                        using (SqlCommand cmd = new SqlCommand(
                            "SELECT COUNT(1) FROM Enrollments WHERE StudentID = @StudentId AND CourseID = @CourseId", conn, tx))
                        {
                            cmd.Parameters.Add("@StudentId", SqlDbType.Int).Value = studentId;
                            cmd.Parameters.Add("@CourseId", SqlDbType.Int).Value = courseId;
                            if (Convert.ToInt32(cmd.ExecuteScalar()) > 0) return EnrollResult.AlreadyEnrolled;
                        }

                        using (SqlCommand cmd = new SqlCommand(
                            "INSERT INTO Enrollments (StudentID, CourseID) VALUES (@StudentId, @CourseId)", conn, tx))
                        {
                            cmd.Parameters.Add("@StudentId", SqlDbType.Int).Value = studentId;
                            cmd.Parameters.Add("@CourseId", SqlDbType.Int).Value = courseId;
                            cmd.ExecuteNonQuery();
                        }
                        tx.Commit();
                        return EnrollResult.Success;
                    }
                    catch (SqlException ex)
                    {
                        // 2627 / 2601: hai yêu cầu đăng ký cùng lúc -> vi phạm UNIQUE
                        if (ex.Number == 2627 || ex.Number == 2601) return EnrollResult.AlreadyEnrolled;
                        throw;
                    }
                    // Thoát khối using mà chưa Commit thì transaction tự Rollback
                }
            }
        }

        /// <summary>Các khóa học học viên đã đăng ký, kèm tiến độ và bài học kế tiếp.</summary>
        public List<EnrolledCourse> GetEnrolledCourses(int studentId)
        {
            const string sql =
                "SELECT c.CourseID, c.CourseName, c.Thumbnail, c.[Level], c.Status AS CourseStatus, " +
                "       cat.CategoryName, u.FullName AS InstructorName, e.EnrollDate, e.Status AS EnrollStatus, " +
                "  (SELECT COUNT(*) FROM Sections s INNER JOIN Lessons l ON l.SectionID = s.SectionID " +
                "     WHERE s.CourseID = c.CourseID) AS TotalLessons, " +
                "  (SELECT COUNT(*) FROM Sections s INNER JOIN Lessons l ON l.SectionID = s.SectionID " +
                "     INNER JOIN LessonProgress p ON p.LessonID = l.LessonID AND p.StudentID = e.StudentID AND p.IsCompleted = 1 " +
                "     WHERE s.CourseID = c.CourseID) AS CompletedLessons, " +
                "  ISNULL((SELECT TOP 1 l.LessonID FROM Sections s INNER JOIN Lessons l ON l.SectionID = s.SectionID " +
                "     WHERE s.CourseID = c.CourseID AND NOT EXISTS (SELECT 1 FROM LessonProgress p " +
                "        WHERE p.LessonID = l.LessonID AND p.StudentID = e.StudentID AND p.IsCompleted = 1) " +
                "     ORDER BY s.SortOrder, s.SectionID, l.SortOrder, l.LessonID), 0) AS NextLessonId " +
                "FROM Enrollments e " +
                "INNER JOIN Courses c ON c.CourseID = e.CourseID " +
                "INNER JOIN Categories cat ON cat.CategoryID = c.CategoryID " +
                "INNER JOIN Users u ON u.UserID = c.InstructorID " +
                "WHERE e.StudentID = @StudentId AND e.Status <> 'Cancelled' " +
                "ORDER BY e.EnrollDate DESC";

            List<EnrolledCourse> list = new List<EnrolledCourse>();
            using (SqlConnection conn = DBConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@StudentId", SqlDbType.Int).Value = studentId;
                conn.Open();
                using (SqlDataReader rd = cmd.ExecuteReader())
                {
                    while (rd.Read())
                    {
                        list.Add(new EnrolledCourse
                        {
                            CourseID = rd.GetInt32(rd.GetOrdinal("CourseID")),
                            CourseName = rd.GetString(rd.GetOrdinal("CourseName")),
                            Thumbnail = rd.IsDBNull(rd.GetOrdinal("Thumbnail")) ? null : rd.GetString(rd.GetOrdinal("Thumbnail")),
                            Level = rd.GetString(rd.GetOrdinal("Level")),
                            CourseStatus = rd.GetString(rd.GetOrdinal("CourseStatus")),
                            CategoryName = rd.GetString(rd.GetOrdinal("CategoryName")),
                            InstructorName = rd.GetString(rd.GetOrdinal("InstructorName")),
                            EnrollDate = rd.GetDateTime(rd.GetOrdinal("EnrollDate")),
                            EnrollStatus = rd.GetString(rd.GetOrdinal("EnrollStatus")),
                            TotalLessons = rd.GetInt32(rd.GetOrdinal("TotalLessons")),
                            CompletedLessons = rd.GetInt32(rd.GetOrdinal("CompletedLessons")),
                            NextLessonId = rd.GetInt32(rd.GetOrdinal("NextLessonId"))
                        });
                    }
                }
            }
            return list;
        }
    }
}
