// File: Models/Category.cs
namespace EduOnline.Models
{
    public class Category
    {
        public int CategoryID { get; set; }
        public string CategoryName { get; set; }
        public string Description { get; set; }
        public bool Status { get; set; }          // true = đang hiển thị, false = đã ẩn
        public int CourseCount { get; set; }      // tổng số khóa học thuộc danh mục
        public int PublishedCount { get; set; }   // số khóa học đã xuất bản
    }
}
