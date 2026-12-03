// File: BLL/LessonBLL.cs
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using EduOnline.DAL;
using EduOnline.Helpers;
using EduOnline.Models;

namespace EduOnline.BLL
{
    /// <summary>
    /// Nghiệp vụ chương và bài giảng. Chỉ giảng viên SỞ HỮU khóa học mới được thao tác;
    /// quyền được kiểm tra qua chuỗi bài học -> chương -> khóa học -> InstructorID (từ Session).
    /// </summary>
    public class LessonBLL
    {
        private readonly LessonDAL _dal = new LessonDAL();
        private readonly CourseDAL _courseDal = new CourseDAL();

        private const string SystemError = "Hệ thống đang gặp sự cố, vui lòng thử lại sau.";
        private const string NoPermission = "Bạn không có quyền thực hiện thao tác này.";

        private static bool IsInstructor
        {
            get { return AuthHelper.IsAuthenticated && AuthHelper.CurrentRole == RoleNames.Instructor; }
        }

        // =====================================================================
        //  KIỂM TRA QUYỀN SỞ HỮU
        // =====================================================================

        /// <summary>Khóa học thuộc giảng viên đang đăng nhập (mọi trạng thái). Null nếu không phải.</summary>
        public Course GetCourseForManage(int courseId, out string error)
        {
            error = null;
            Course c = IsInstructor ? _courseDal.GetById(courseId) : null;
            if (c == null || c.InstructorID != AuthHelper.CurrentUserId)
            {
                error = "Không tìm thấy khóa học của bạn.";
                return null;
            }
            return c;
        }

        /// <summary>Chương thuộc khóa học của giảng viên đang đăng nhập.</summary>
        public Section GetSectionForManage(int sectionId, out Course course, out string error)
        {
            course = null;
            error = null;
            Section s = IsInstructor ? _dal.GetSection(sectionId) : null;
            if (s == null)
            {
                error = "Không tìm thấy chương học.";
                return null;
            }
            course = GetCourseForManage(s.CourseID, out error);
            return course == null ? null : s;
        }

        /// <summary>Bài học thuộc khóa học của giảng viên đang đăng nhập.</summary>
        public Lesson GetLessonForManage(int lessonId, out Section section, out string error)
        {
            section = null;
            error = null;
            Lesson l = IsInstructor ? _dal.GetLesson(lessonId) : null;
            if (l == null)
            {
                error = "Không tìm thấy bài giảng.";
                return null;
            }
            Course course;
            section = GetSectionForManage(l.SectionID, out course, out error);
            return section == null ? null : l;
        }

        // =====================================================================
        //  CHƯƠNG
        // =====================================================================

        public List<Section> GetSections(int courseId)
        {
            string error;
            if (GetCourseForManage(courseId, out error) == null) return new List<Section>();
            return _dal.GetSectionsWithCounts(courseId);
        }

        public bool AddSection(int courseId, string name, out string error)
        {
            if (GetCourseForManage(courseId, out error) == null) return false;
            name = Clean(name);
            if (!ValidateSectionName(name, out error)) return false;
            return Run(() => _dal.InsertSection(courseId, name), out error);
        }

        public bool RenameSection(int sectionId, string name, out string error)
        {
            Course c;
            if (GetSectionForManage(sectionId, out c, out error) == null) return false;
            name = Clean(name);
            if (!ValidateSectionName(name, out error)) return false;
            return Run(() => _dal.RenameSection(sectionId, name), out error);
        }

        public bool DeleteSection(int sectionId, out string error)
        {
            Course c;
            if (GetSectionForManage(sectionId, out c, out error) == null) return false;
            return Run(() => _dal.DeleteSection(sectionId), out error);
        }

        public bool MoveSection(int sectionId, bool up, out string error)
        {
            Course c;
            Section s = GetSectionForManage(sectionId, out c, out error);
            if (s == null) return false;
            return Run(() => _dal.MoveSection(s.CourseID, sectionId, up), out error);
        }

        // =====================================================================
        //  BÀI GIẢNG
        // =====================================================================

        public List<Lesson> GetLessons(int sectionId)
        {
            Course c;
            string error;
            if (GetSectionForManage(sectionId, out c, out error) == null) return new List<Lesson>();
            return _dal.GetLessons(sectionId);
        }

        public bool AddLesson(int sectionId, string title, string url, string description,
                              string minutes, string seconds, out string error)
        {
            Course c;
            if (GetSectionForManage(sectionId, out c, out error) == null) return false;

            Lesson l = BuildLesson(title, url, description, minutes, seconds, out error);
            if (l == null) return false;
            l.SectionID = sectionId;
            return Run(() => _dal.InsertLesson(l), out error);
        }

        public bool UpdateLesson(int lessonId, string title, string url, string description,
                                 string minutes, string seconds, out string error)
        {
            Section s;
            if (GetLessonForManage(lessonId, out s, out error) == null) return false;

            Lesson l = BuildLesson(title, url, description, minutes, seconds, out error);
            if (l == null) return false;
            l.LessonID = lessonId;
            return Run(() => _dal.UpdateLesson(l), out error);
        }

        public bool DeleteLesson(int lessonId, out string error)
        {
            Section s;
            if (GetLessonForManage(lessonId, out s, out error) == null) return false;
            return Run(() => _dal.DeleteLesson(lessonId), out error);
        }

        public bool MoveLesson(int lessonId, bool up, out string error)
        {
            Section s;
            if (GetLessonForManage(lessonId, out s, out error) == null) return false;
            return Run(() => _dal.MoveLesson(s.SectionID, lessonId, up), out error);
        }

        // =====================================================================
        //  HÀM DÙNG CHUNG
        // =====================================================================

        private static string Clean(string s)
        {
            return (s ?? "").Trim();
        }

        private static bool ValidateSectionName(string name, out string error)
        {
            error = null;
            if (name.Length < 2 || name.Length > 200)
            {
                error = "Tên chương phải từ 2 đến 200 ký tự.";
                return false;
            }
            return true;
        }

        /// <summary>Kiểm tra dữ liệu bài giảng; trả về null (kèm error) nếu không hợp lệ.</summary>
        private static Lesson BuildLesson(string title, string url, string description,
                                          string minutes, string seconds, out string error)
        {
            error = null;
            title = Clean(title);
            url = Clean(url);
            description = Clean(description);

            if (title.Length < 2 || title.Length > 200)
            {
                error = "Tiêu đề bài giảng phải từ 2 đến 200 ký tự.";
                return null;
            }
            if (!VideoHelper.Validate(url, out error)) return null;
            if (description.Length > 5000)
            {
                error = "Mô tả tối đa 5000 ký tự.";
                return null;
            }

            int min = 0, sec = 0;
            if (!string.IsNullOrWhiteSpace(minutes) && !int.TryParse(minutes.Trim(), out min))
            {
                error = "Số phút không hợp lệ.";
                return null;
            }
            if (!string.IsNullOrWhiteSpace(seconds) && !int.TryParse(seconds.Trim(), out sec))
            {
                error = "Số giây không hợp lệ.";
                return null;
            }
            if (min < 0 || min > 600 || sec < 0 || sec > 59)
            {
                error = "Thời lượng không hợp lệ (phút 0–600, giây 0–59).";
                return null;
            }

            return new Lesson
            {
                LessonTitle = title,
                VideoURL = url,
                Description = description,
                DurationSeconds = min * 60 + sec
            };
        }

        /// <summary>Chạy một thao tác DAL và gom lỗi SQL thành thông báo thân thiện.</summary>
        private static bool Run<T>(Func<T> action, out string error)
        {
            error = null;
            try
            {
                object result = action();
                if (result is bool && !(bool)result)
                {
                    error = "Không tìm thấy dữ liệu cần thao tác.";
                    return false;
                }
                return true;
            }
            catch (SqlException ex)
            {
                System.Diagnostics.Trace.TraceError(ex.ToString());
                error = SystemError;
                return false;
            }
        }
    }
}
