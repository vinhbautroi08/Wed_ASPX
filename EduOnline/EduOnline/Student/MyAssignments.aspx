<%@ Page Title="Bài tập - EduOnline" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeBehind="MyAssignments.aspx.cs" Inherits="EduOnline.Student.MyAssignments" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container py-5">
        <div class="d-flex justify-content-between align-items-center mb-4">
            <h1 class="h2 mb-0">Bài tập tự luận</h1>
            <div>
                <a href="~/Student/MyQuizzes.aspx" runat="server" class="btn btn-outline-primary">Bài kiểm tra</a>
                <a href="~/Student/MyCourses.aspx" runat="server" class="btn btn-outline-secondary">Khóa học của tôi</a>
            </div>
        </div>

        <asp:Panel ID="pnlEmpty" runat="server" Visible="false" CssClass="edu-card p-5 text-center text-muted">
            Hiện chưa có bài tập nào trong các khóa học bạn đã đăng ký.
        </asp:Panel>

        <div class="edu-card p-3">
            <div class="table-responsive">
                <table class="table table-edu align-middle mb-0">
                    <thead>
                        <tr><th>Bài tập</th><th>Khóa học</th><th>Hạn nộp</th><th>Trạng thái</th><th class="text-end"></th></tr>
                    </thead>
                    <tbody>
                        <asp:Repeater ID="rptAssignments" runat="server">
                            <ItemTemplate>
                                <tr>
                                    <td style="min-width:180px;" class="fw-semibold"><%#: Eval("Title") %></td>
                                    <td class="small"><%#: Eval("CourseName") %></td>
                                    <td class="small"><%# Eval("DueDate") == null ? "Không giới hạn" : EduOnline.Helpers.InputHelper.DateTimeText(Eval("DueDate")) %></td>
                                    <td>
                                        <span class='badge <%# Eval("MyGradedAt") != null ? "bg-success" : ((int)Eval("MySubmissionId") > 0 ? "bg-primary" : ((bool)Eval("IsOverdue") ? "bg-danger" : "bg-secondary")) %>'>
                                            <%# Eval("MyGradedAt") != null
                                                ? "Đã chấm: " + EduOnline.Helpers.InputHelper.ScoreText(Eval("MyScore")) + "/" + EduOnline.Helpers.InputHelper.ScoreText(Eval("MaxScore"))
                                                : ((int)Eval("MySubmissionId") > 0 ? "Đã nộp (chờ chấm)" : ((bool)Eval("IsOverdue") ? "Quá hạn" : "Chưa nộp")) %>
                                        </span>
                                    </td>
                                    <td class="text-end">
                                        <asp:HyperLink runat="server" CssClass="btn btn-sm btn-primary"
                                            Text='<%# Eval("MyGradedAt") != null || ((int)Eval("MySubmissionId") == 0 && (bool)Eval("IsOverdue")) ? "Xem" : ((int)Eval("MySubmissionId") > 0 ? "Xem / nộp lại" : "Nộp bài") %>'
                                            NavigateUrl='<%# "~/Student/AssignmentSubmit.aspx?assignmentId=" + Eval("AssignmentID") %>' />
                                    </td>
                                </tr>
                            </ItemTemplate>
                        </asp:Repeater>
                    </tbody>
                </table>
            </div>
        </div>
    </div>
</asp:Content>
