<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="CourseGrid.ascx.cs" Inherits="EduOnline.Controls.CourseGrid" %>

<asp:Panel ID="pnlEmpty" runat="server" Visible="false" CssClass="alert alert-light text-center border">
    Chưa có khóa học nào phù hợp.
</asp:Panel>

<div class="row g-4">
    <asp:Repeater ID="rptCourses" runat="server">
        <ItemTemplate>
            <div class="col-12 col-md-6 col-lg-4">
                <a class="course-card" href='<%# ResolveUrl("~/Pages/CourseDetail.aspx?id=" + Eval("CourseID")) %>'>
                    <img class="course-thumb" alt=""
                         src="<%# EduOnline.Helpers.FormatHelper.Thumb(Eval("Thumbnail")) %>" />
                    <div class="p-3">
                        <div class="mb-2">
                            <span class="badge bg-primary-subtle text-primary-emphasis"><%#: Eval("CategoryName") %></span>
                            <span class="badge <%# EduOnline.Helpers.FormatHelper.LevelClass(Eval("Level")) %>"><%#: Eval("Level") %></span>
                        </div>
                        <div class="course-title mb-1"><%#: Eval("CourseName") %></div>
                        <div class="course-meta mb-2">Giảng viên: <%#: Eval("InstructorName") %></div>
                        <div class="course-meta mb-2">
                            <%# Eval("LessonCount") %> bài học ·
                            <%#: EduOnline.Helpers.FormatHelper.Duration(Eval("TotalSeconds")) %> ·
                            <%# Eval("StudentCount") %> học viên
                        </div>
                        <div class="d-flex justify-content-between align-items-center">
                            <span class="rating"><%#: EduOnline.Helpers.FormatHelper.Rating(Eval("AvgRating"), Eval("ReviewCount")) %></span>
                            <span class="price-free">Miễn phí</span>
                        </div>
                    </div>
                </a>
            </div>
        </ItemTemplate>
    </asp:Repeater>
</div>
