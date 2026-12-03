<%@ Page Title="Kết quả kiểm tra - Giảng viên" Language="C#" MasterPageFile="~/InstructorMaster.master" AutoEventWireup="true" CodeBehind="QuizResults.aspx.cs" Inherits="EduOnline.Instructor.QuizResults" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="d-flex justify-content-between align-items-start flex-wrap gap-2 mb-4">
        <div>
            <h1 class="h3 mb-1">Kết quả bài kiểm tra</h1>
            <div class="text-muted">
                <asp:Label ID="lblQuizName" runat="server" CssClass="fw-semibold" /> ·
                <asp:Label ID="lblSummary" runat="server" />
            </div>
        </div>
        <asp:HyperLink ID="hlBack" runat="server" CssClass="btn btn-outline-secondary" Text="← Danh sách bài kiểm tra" />
    </div>

    <div class="edu-card p-3">
        <div class="table-responsive">
            <table class="table table-edu align-middle mb-0">
                <thead>
                    <tr><th>Học viên</th><th>Bắt đầu</th><th>Nộp lúc</th><th>Điểm</th><th>Tỷ lệ</th><th>Trạng thái</th></tr>
                </thead>
                <tbody>
                    <asp:Repeater ID="rptAttempts" runat="server">
                        <ItemTemplate>
                            <tr>
                                <td><div class="fw-semibold"><%#: Eval("StudentName") %></div><div class="small text-muted"><%#: Eval("StudentEmail") %></div></td>
                                <td class="small"><%#: EduOnline.Helpers.InputHelper.DateTimeText(Eval("StartedAt")) %></td>
                                <td class="small"><%#: EduOnline.Helpers.InputHelper.DateTimeText(Eval("SubmittedAt")) %></td>
                                <td><%# Eval("Score") == null ? "—" : EduOnline.Helpers.InputHelper.ScoreText(Eval("Score")) + " / " + EduOnline.Helpers.InputHelper.ScoreText(Eval("TotalPoints")) %></td>
                                <td><%# Eval("Score") == null ? "—" : ((decimal)Eval("Percent")).ToString("0.#") + "%" %></td>
                                <td>
                                    <span class='badge <%# Eval("Status").ToString() == "Submitted" ? "bg-success" : (Eval("Status").ToString() == "TimedOut" ? "bg-danger" : "bg-warning text-dark") %>'>
                                        <%# Eval("Status").ToString() == "Submitted" ? "Đã nộp" : (Eval("Status").ToString() == "TimedOut" ? "Hết giờ" : "Đang làm") %>
                                    </span>
                                </td>
                            </tr>
                        </ItemTemplate>
                    </asp:Repeater>
                </tbody>
            </table>
        </div>
        <asp:Panel ID="pnlEmpty" runat="server" Visible="false" CssClass="text-center text-muted py-4">
            Chưa có học viên nào làm bài kiểm tra này.
        </asp:Panel>
    </div>
</asp:Content>
