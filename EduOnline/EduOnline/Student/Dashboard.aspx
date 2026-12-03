<%@ Page Title="Bảng điều khiển - EduOnline" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeBehind="Dashboard.aspx.cs" Inherits="EduOnline.Student.Dashboard" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container py-5">
        <div class="d-flex justify-content-between align-items-center flex-wrap gap-2 mb-4">
            <div>
                <h1 class="h3 mb-1">Xin chào, <asp:Label ID="lblName" runat="server" />!</h1>
                <p class="text-muted mb-0">Theo dõi tiến độ học tập của bạn.</p>
            </div>
            <div>
                <a href="~/Student/MyCourses.aspx" runat="server" class="btn btn-primary">Khóa học của tôi</a>
                <a href="~/Student/MyQuizzes.aspx" runat="server" class="btn btn-outline-primary">Bài kiểm tra</a>
                <a href="~/Student/MyAssignments.aspx" runat="server" class="btn btn-outline-primary">Bài tập</a>
                <a href="~/Pages/Courses.aspx" runat="server" class="btn btn-outline-secondary">Khám phá khóa học</a>
            </div>
        </div>

        <div class="row g-3 mb-4">
            <div class="col-6 col-lg-3">
                <div class="edu-card p-3 h-100">
                    <div class="text-muted small">Khóa học đã đăng ký</div>
                    <div class="h2 mb-0"><asp:Label ID="lblEnrolled" runat="server" /></div>
                </div>
            </div>
            <div class="col-6 col-lg-3">
                <div class="edu-card p-3 h-100">
                    <div class="text-muted small">Bài học đã hoàn thành</div>
                    <div class="h2 mb-0"><asp:Label ID="lblLessonsDone" runat="server" /></div>
                </div>
            </div>
            <div class="col-6 col-lg-3">
                <div class="edu-card p-3 h-100">
                    <div class="text-muted small">Bài kiểm tra cần làm</div>
                    <div class="h2 mb-0"><asp:Label ID="lblQuizTodo" runat="server" /></div>
                </div>
            </div>
            <div class="col-6 col-lg-3">
                <div class="edu-card p-3 h-100">
                    <div class="text-muted small">Bài tập chưa nộp</div>
                    <div class="h2 mb-0"><asp:Label ID="lblAssignTodo" runat="server" /></div>
                </div>
            </div>
        </div>

        <asp:Panel ID="pnlEmpty" runat="server" Visible="false" CssClass="edu-card p-5 text-center mb-4">
            <h2 class="h5">Bạn chưa đăng ký khóa học nào</h2>
            <p class="text-muted">Chọn một khóa học miễn phí để bắt đầu.</p>
            <a href="~/Pages/Courses.aspx" runat="server" class="btn btn-primary">Xem danh sách khóa học</a>
        </asp:Panel>

        <asp:Panel ID="pnlData" runat="server">
            <div class="row g-4">
                <div class="col-lg-7">
                    <div class="edu-card p-4 mb-4">
                        <h2 class="h6 mb-3">Tiến độ từng khóa học (%)</h2>
                        <div style="height:260px;"><canvas id="chartProgress"></canvas></div>
                    </div>
                    <div class="edu-card p-4">
                        <h2 class="h6 mb-3">Tiếp tục học</h2>
                        <asp:Panel ID="pnlNoContinue" runat="server" Visible="false" CssClass="text-muted">Bạn đã hoàn thành tất cả khóa học. Chúc mừng!</asp:Panel>
                        <asp:Repeater ID="rptContinue" runat="server">
                            <ItemTemplate>
                                <div class="d-flex align-items-center gap-3 mb-3">
                                    <div class="flex-grow-1">
                                        <div class="fw-semibold"><%#: Eval("CourseName") %></div>
                                        <div class="progress" style="height:8px;">
                                            <div class="progress-bar bg-success" style='width:<%# Eval("ProgressPercent") %>%'></div>
                                        </div>
                                        <div class="small text-muted"><%# Eval("CompletedLessons") %>/<%# Eval("TotalLessons") %> bài học · <%# Eval("ProgressPercent") %>%</div>
                                    </div>
                                    <asp:HyperLink runat="server" CssClass="btn btn-sm btn-primary" Text="Học tiếp"
                                        NavigateUrl='<%# "~/Student/Learning.aspx?courseId=" + Eval("CourseID") + "&lessonId=" + Eval("NextLessonId") %>' />
                                </div>
                            </ItemTemplate>
                        </asp:Repeater>
                    </div>
                </div>

                <div class="col-lg-5">
                    <div class="edu-card p-4 mb-4">
                        <h2 class="h6 mb-3">Bài kiểm tra sắp tới</h2>
                        <asp:Panel ID="pnlNoQuiz" runat="server" Visible="false" CssClass="text-muted small">Hiện không có bài kiểm tra nào cần làm.</asp:Panel>
                        <asp:Repeater ID="rptQuizzes" runat="server">
                            <ItemTemplate>
                                <div class="d-flex justify-content-between align-items-center border-bottom py-2">
                                    <div>
                                        <div class="fw-semibold"><%#: Eval("QuizName") %></div>
                                        <div class="small text-muted"><%#: Eval("CourseName") %> · <%# Eval("DurationMinutes") %> phút</div>
                                    </div>
                                    <asp:HyperLink runat="server" CssClass="btn btn-sm btn-outline-primary" Text="Làm bài"
                                        NavigateUrl='<%# "~/Student/TakeQuiz.aspx?quizId=" + Eval("QuizID") %>' />
                                </div>
                            </ItemTemplate>
                        </asp:Repeater>
                    </div>

                    <div class="edu-card p-4">
                        <h2 class="h6 mb-3">Bài tập chưa hoàn thành</h2>
                        <asp:Panel ID="pnlNoAssign" runat="server" Visible="false" CssClass="text-muted small">Bạn không có bài tập nào cần nộp.</asp:Panel>
                        <asp:Repeater ID="rptAssignments" runat="server">
                            <ItemTemplate>
                                <div class="d-flex justify-content-between align-items-center border-bottom py-2">
                                    <div>
                                        <div class="fw-semibold"><%#: Eval("Title") %></div>
                                        <div class="small text-muted"><%#: Eval("CourseName") %> · Hạn: <%# Eval("DueDate") == null ? "không giới hạn" : EduOnline.Helpers.InputHelper.DateTimeText(Eval("DueDate")) %></div>
                                    </div>
                                    <asp:HyperLink runat="server" CssClass="btn btn-sm btn-outline-primary" Text="Nộp bài"
                                        NavigateUrl='<%# "~/Student/AssignmentSubmit.aspx?assignmentId=" + Eval("AssignmentID") %>' />
                                </div>
                            </ItemTemplate>
                        </asp:Repeater>
                    </div>
                </div>
            </div>
        </asp:Panel>
    </div>

    <asp:Literal ID="litCharts" runat="server" />
    <script src="https://cdn.jsdelivr.net/npm/chart.js@4.4.3/dist/chart.umd.min.js"></script>
    <script src='<%= ResolveUrl("~/Content/js/dashboard.js") %>'></script>

</asp:Content>
