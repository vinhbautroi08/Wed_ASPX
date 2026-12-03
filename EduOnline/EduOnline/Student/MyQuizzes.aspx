<%@ Page Title="Bài kiểm tra - EduOnline" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeBehind="MyQuizzes.aspx.cs" Inherits="EduOnline.Student.MyQuizzes" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container py-5">
        <div class="d-flex justify-content-between align-items-center mb-4">
            <h1 class="h2 mb-0">Bài kiểm tra</h1>
            <div>
                <a href="~/Student/MyAssignments.aspx" runat="server" class="btn btn-outline-primary">Bài tập tự luận</a>
                <a href="~/Student/MyCourses.aspx" runat="server" class="btn btn-outline-secondary">Khóa học của tôi</a>
            </div>
        </div>

        <asp:Panel ID="pnlMessage" runat="server" Visible="false" CssClass="alert alert-warning">
            <asp:Label ID="lblMessage" runat="server" />
        </asp:Panel>

        <asp:Panel ID="pnlEmpty" runat="server" Visible="false" CssClass="edu-card p-5 text-center text-muted">
            Hiện chưa có bài kiểm tra nào trong các khóa học bạn đã đăng ký.
        </asp:Panel>

        <div class="row g-4">
            <asp:Repeater ID="rptQuizzes" runat="server">
                <ItemTemplate>
                    <div class="col-12 col-lg-6">
                        <div class="edu-card p-4 h-100">
                            <div class="small text-muted mb-1"><%#: Eval("CourseName") %></div>
                            <h2 class="h5"><%#: Eval("QuizName") %></h2>
                            <p class="text-muted small mb-2"><%#: Eval("Description") %></p>
                            <div class="small mb-3">
                                <%# Eval("QuestionCount") %> câu · <%#: EduOnline.Helpers.InputHelper.ScoreText(Eval("TotalPoints")) %> điểm ·
                                <%# Eval("DurationMinutes") %> phút · đạt từ <%#: EduOnline.Helpers.InputHelper.ScoreText(Eval("PassingScore")) %>%
                            </div>
                            <div class="small mb-3">
                                Đã làm: <strong><%# Eval("AttemptCount") %>/<%# Eval("MaxAttempts") %></strong> lượt
                                <span class='<%# Eval("BestPercent") == null ? "d-none" : "" %>'> · Điểm cao nhất: <strong><%# Eval("BestPercent") == null ? "" : ((decimal)Eval("BestPercent")).ToString("0.#") + "%" %></strong></span>
                            </div>
                            <asp:HyperLink runat="server" CssClass="btn btn-warning" Text="Tiếp tục làm bài"
                                Visible='<%# (int)Eval("InProgressAttemptId") > 0 %>'
                                NavigateUrl='<%# "~/Student/TakeQuiz.aspx?quizId=" + Eval("QuizID") %>' />
                            <asp:HyperLink runat="server" CssClass="btn btn-primary" Text="Làm bài"
                                Visible='<%# (int)Eval("InProgressAttemptId") == 0 && (int)Eval("AttemptCount") < (int)Eval("MaxAttempts") %>'
                                NavigateUrl='<%# "~/Student/TakeQuiz.aspx?quizId=" + Eval("QuizID") %>' />
                            <asp:HyperLink runat="server" CssClass="btn btn-outline-secondary" Text="Xem kết quả gần nhất"
                                Visible='<%# (int)Eval("LastAttemptId") > 0 %>'
                                NavigateUrl='<%# "~/Student/QuizResult.aspx?attemptId=" + Eval("LastAttemptId") %>' />
                            <asp:Label runat="server" CssClass="text-muted small ms-2" Text="Đã hết lượt làm bài"
                                Visible='<%# (int)Eval("InProgressAttemptId") == 0 && (int)Eval("AttemptCount") >= (int)Eval("MaxAttempts") %>' />
                        </div>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
        </div>
    </div>
</asp:Content>
