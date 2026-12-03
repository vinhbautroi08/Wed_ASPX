<%@ Page Title="Khóa học của tôi - EduOnline" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeBehind="MyCourses.aspx.cs" Inherits="EduOnline.Student.MyCourses" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container py-5">
        <div class="d-flex justify-content-between align-items-center mb-4">
            <h1 class="h2 mb-0">Khóa học của tôi</h1>
            <a href="~/Pages/Courses.aspx" runat="server" class="btn btn-outline-primary">Khám phá thêm khóa học</a>
        </div>

        <asp:Panel ID="pnlEmpty" runat="server" Visible="false" CssClass="edu-card p-5 text-center">
            <h2 class="h5">Bạn chưa đăng ký khóa học nào</h2>
            <p class="text-muted">Chọn một khóa học miễn phí để bắt đầu học ngay hôm nay.</p>
            <a href="~/Pages/Courses.aspx" runat="server" class="btn btn-primary">Xem danh sách khóa học</a>
        </asp:Panel>

        <div class="row g-4">
            <asp:Repeater ID="rptCourses" runat="server">
                <ItemTemplate>
                    <div class="col-12 col-md-6 col-lg-4">
                        <div class="course-card">
                            <img class="course-thumb" alt="" src="<%# EduOnline.Helpers.FormatHelper.Thumb(Eval("Thumbnail")) %>" />
                            <div class="p-3">
                                <div class="mb-2">
                                    <span class="badge bg-primary-subtle text-primary-emphasis"><%#: Eval("CategoryName") %></span>
                                    <span class="badge <%# EduOnline.Helpers.FormatHelper.LevelClass(Eval("Level")) %>"><%#: Eval("Level") %></span>
                                    <span class='badge bg-success <%# Eval("EnrollStatus").ToString() == "Completed" ? "" : "d-none" %>'>Đã hoàn thành</span>
                                </div>
                                <div class="course-title mb-1"><%#: Eval("CourseName") %></div>
                                <div class="course-meta mb-3">Giảng viên: <%#: Eval("InstructorName") %></div>

                                <div class="d-flex justify-content-between small mb-1">
                                    <span><%# Eval("CompletedLessons") %>/<%# Eval("TotalLessons") %> bài học</span>
                                    <span class="fw-semibold"><%# Eval("ProgressPercent") %>%</span>
                                </div>
                                <div class="progress mb-3" style="height:8px;">
                                    <div class="progress-bar bg-success" role="progressbar"
                                         style='width:<%# Eval("ProgressPercent") %>%'></div>
                                </div>

                                <asp:HyperLink runat="server" CssClass="btn btn-primary w-100"
                                    Visible='<%# Eval("CourseStatus").ToString() == "Published" && (int)Eval("TotalLessons") > 0 %>'
                                    Text='<%# (int)Eval("CompletedLessons") == 0 ? "Bắt đầu học" : ((int)Eval("ProgressPercent") == 100 ? "Xem lại khóa học" : "Tiếp tục học") %>'
                                    NavigateUrl='<%# "~/Student/Learning.aspx?courseId=" + Eval("CourseID") + "&lessonId=" + Eval("NextLessonId") %>' />
                                <div class='text-center small mt-2 <%# Eval("CourseStatus").ToString() == "Published" ? "" : "d-none" %>'>
                                    <a href='<%# ResolveUrl("~/Student/MyQuizzes.aspx?courseId=" + Eval("CourseID")) %>'>Bài kiểm tra</a> ·
                                    <a href='<%# ResolveUrl("~/Student/MyAssignments.aspx?courseId=" + Eval("CourseID")) %>'>Bài tập</a>
                                </div>
                                <asp:Label runat="server" CssClass="d-block text-center text-muted small"
                                    Visible='<%# Eval("CourseStatus").ToString() != "Published" %>'
                                    Text="Khóa học tạm ngừng hiển thị" />
                                <asp:Label runat="server" CssClass="d-block text-center text-muted small"
                                    Visible='<%# Eval("CourseStatus").ToString() == "Published" && (int)Eval("TotalLessons") == 0 %>'
                                    Text="Giảng viên đang cập nhật bài giảng" />
                            </div>
                        </div>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
        </div>
    </div>
</asp:Content>
