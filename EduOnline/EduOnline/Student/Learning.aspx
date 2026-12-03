<%@ Page Title="Học - EduOnline" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeBehind="Learning.aspx.cs" Inherits="EduOnline.Student.Learning" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <asp:Panel ID="pnlError" runat="server" Visible="false" CssClass="container py-5 text-center">
        <h1 class="h4"><asp:Label ID="lblError" runat="server" /></h1>
        <a href="~/Student/MyCourses.aspx" runat="server" class="btn btn-primary mt-3">Về khóa học của tôi</a>
    </asp:Panel>

    <asp:Panel ID="pnlLearn" runat="server">
        <!-- Thanh tiêu đề khóa học + tiến độ -->
        <div class="bg-dark text-white py-3">
            <div class="container-fluid px-lg-4">
                <div class="row align-items-center g-2">
                    <div class="col-lg-8">
                        <a href="~/Student/MyCourses.aspx" runat="server" class="text-white-50 text-decoration-none small">← Khóa học của tôi</a>
                        <div class="h5 mb-1"><asp:Label ID="lblCourseName" runat="server" /></div>
                        <a class="btn btn-sm btn-outline-light" href='<%= ResolveUrl("~/Student/MyQuizzes.aspx?courseId=" + CourseIdValue) %>'>Bài kiểm tra</a>
                        <a class="btn btn-sm btn-outline-light" href='<%= ResolveUrl("~/Student/MyAssignments.aspx?courseId=" + CourseIdValue) %>'>Bài tập</a>
                    </div>
                    <div class="col-lg-4">
                        <div class="small mb-1">Tiến độ khóa học</div>
                        <asp:Literal ID="litProgress" runat="server" />
                    </div>
                </div>
            </div>
        </div>

        <asp:Panel ID="pnlNoLessons" runat="server" Visible="false" CssClass="container py-5 text-center text-muted">
            Giảng viên đang cập nhật bài giảng cho khóa học này. Bạn hãy quay lại sau nhé.
        </asp:Panel>

        <asp:Panel ID="pnlPlayer" runat="server">
            <div class="container-fluid px-lg-4 py-3">
                <div class="row g-3">
                    <!-- Khu vực video -->
                    <div class="col-lg-8">
                        <asp:Literal ID="litPlayer" runat="server" />

                        <div class="d-flex flex-wrap gap-2 align-items-center my-3">
                            <asp:HyperLink ID="hlPrev" runat="server" CssClass="btn btn-outline-secondary" Text="← Bài trước" />
                            <asp:Button ID="btnMarkDone" runat="server" CssClass="btn btn-success" Text="Đánh dấu đã hoàn thành" OnClick="btnMarkDone_Click" />
                            <asp:Button ID="btnMarkUndone" runat="server" CssClass="btn btn-outline-success" Text="✔ Đã hoàn thành (bấm để bỏ)" OnClick="btnMarkUndone_Click" />
                            <asp:HyperLink ID="hlNext" runat="server" CssClass="btn btn-primary ms-auto" Text="Bài tiếp theo →" />
                        </div>
                        <div class="small text-muted mb-3"><span id="saveStatus"></span></div>

                        <div class="edu-card p-4">
                            <h1 class="h4"><asp:Label ID="lblLessonTitle" runat="server" /></h1>
                            <div class="text-muted small mb-3">Thời lượng: <asp:Label ID="lblDuration" runat="server" /></div>
                            <div class="pre-line"><asp:Label ID="lblLessonDesc" runat="server" /></div>
                        </div>
                    </div>

                    <!-- Danh sách chương và bài học -->
                    <div class="col-lg-4">
                        <div class="edu-card p-3">
                            <h2 class="h6 mb-3">Nội dung khóa học</h2>
                            <asp:Repeater ID="rptSections" runat="server" OnItemDataBound="rptSections_ItemDataBound">
                                <ItemTemplate>
                                    <div class="border rounded-3 mb-2 overflow-hidden">
                                        <div class="bg-light px-3 py-2 fw-semibold small"><%#: Eval("SectionName") %></div>
                                        <div class="list-group list-group-flush">
                                            <asp:Repeater ID="rptLessons" runat="server">
                                                <ItemTemplate>
                                                    <a class='list-group-item list-group-item-action d-flex gap-2 <%# (int)Eval("LessonID") == CurrentLessonId ? "active" : "" %>'
                                                       href='<%# ResolveUrl("~/Student/Learning.aspx?courseId=" + CourseIdValue + "&lessonId=" + Eval("LessonID")) %>'>
                                                        <span id='lesson-check-<%# Eval("LessonID") %>'><%# (bool)Eval("IsCompleted") ? "✔" : "○" %></span>
                                                        <span class="flex-grow-1"><%#: Eval("LessonTitle") %></span>
                                                        <span class="small"><%#: EduOnline.Helpers.FormatHelper.ClockTime(Eval("DurationSeconds")) %></span>
                                                    </a>
                                                </ItemTemplate>
                                            </asp:Repeater>
                                        </div>
                                    </div>
                                </ItemTemplate>
                            </asp:Repeater>
                        </div>
                    </div>
                </div>
            </div>
        </asp:Panel>
    </asp:Panel>

    <%-- Cấu hình cho trình phát (do server tạo) phải nằm TRƯỚC file learning.js --%>
    <asp:Literal ID="litConfig" runat="server" />
    <script src='<%= ResolveUrl("~/Content/js/learning.js") %>'></script>
</asp:Content>
