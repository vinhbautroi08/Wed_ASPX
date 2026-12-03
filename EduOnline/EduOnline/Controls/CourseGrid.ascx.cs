// File: Controls/CourseGrid.ascx.cs
using System;
using System.Collections.Generic;
using EduOnline.Models;

namespace EduOnline.Controls
{
    /// <summary>Lưới thẻ khóa học dùng chung cho trang chủ và trang danh sách.</summary>
    public partial class CourseGrid : System.Web.UI.UserControl
    {
        /// <summary>Gán danh sách khóa học để hiển thị.</summary>
        public List<Course> Courses
        {
            set
            {
                bool hasData = value != null && value.Count > 0;
                rptCourses.DataSource = value;
                rptCourses.DataBind();
                pnlEmpty.Visible = !hasData;
            }
        }
    }
}
