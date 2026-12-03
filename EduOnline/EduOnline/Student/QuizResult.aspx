<%@ Page Title="Kết quả bài kiểm tra - EduOnline" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeBehind="QuizResult.aspx.cs" Inherits="EduOnline.Student.QuizResult" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container py-5" style="max-width:860px;">

        <asp:Panel ID="pnlError" runat="server" Visible="false" CssClass="text-center">
            <h1 class="h4"><asp:Label ID="lblError" runat="server" /></h1>
            <a href="~/Student/MyQuizzes.aspx" runat="server" class="btn btn-primary mt-3">Về danh sách bài kiểm tra</a>
        </asp:Panel>

        <asp:Panel ID="pnlResult" runat="server">
            <div class="edu-card p-4 p-md-5 text-center mb-4">
                <div class="text-muted"><asp:Label ID="lblQuizName" runat="server" /></div>
                <div class="display-4 fw-bold my-2"><asp:Label ID="lblScore" runat="server" /></div>
                <div class="h5"><asp:Label ID="lblPercent" runat="server" /></div>
                <div class="my-3"><asp:Label ID="lblStatus" runat="server" CssClass="badge fs-6" /></div>
                <div class="small text-muted"><asp:Label ID="lblDetail" runat="server" /></div>
                <div class="mt-4">
                    <asp:HyperLink ID="hlRetry" runat="server" CssClass="btn btn-primary" Text="Làm lại" Visible="false" />
                    <a href="~/Student/MyQuizzes.aspx" runat="server" class="btn btn-outline-secondary">Danh sách bài kiểm tra</a>
                </div>
            </div>

            <asp:Panel ID="pnlNote" runat="server" Visible="false" CssClass="alert alert-info">
                Đáp án đúng sẽ được hiển thị khi bạn đạt điểm yêu cầu hoặc đã dùng hết số lượt làm bài.
            </asp:Panel>

            <h2 class="h5 mb-3">Chi tiết bài làm</h2>
            <asp:Repeater ID="rptReview" runat="server">
                <ItemTemplate>
                    <div class="edu-card p-3 mb-3">
                        <div class="d-flex justify-content-between gap-2">
                            <div class="fw-semibold">Câu <%# Container.ItemIndex + 1 %>.
                                <span class="pre-line"><%#: Eval("QuestionContent") %></span></div>
                            <span class='badge align-self-start text-nowrap <%# (bool)Eval("IsCorrect") ? "bg-success" : "bg-danger" %>'>
                                <%# (bool)Eval("IsCorrect") ? "Đúng" : "Sai" %> · <%#: EduOnline.Helpers.InputHelper.ScoreText(Eval("EarnedPoints")) %>/<%#: EduOnline.Helpers.InputHelper.ScoreText(Eval("Points")) %>
                            </span>
                        </div>
                        <div class="mt-2 small">Bạn chọn:
                            <span class='<%# (bool)Eval("IsCorrect") ? "text-success" : "text-danger" %>'>
                                <%#: Eval("ChosenText") == null ? "(Không trả lời)" : Eval("ChosenText") %></span></div>
                        <div class='small mt-1 <%# Eval("CorrectText") == null || (bool)Eval("IsCorrect") ? "d-none" : "" %>'>Đáp án đúng:
                            <span class="text-success fw-semibold"><%#: Eval("CorrectText") %></span></div>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
        </asp:Panel>
    </div>
</asp:Content>
