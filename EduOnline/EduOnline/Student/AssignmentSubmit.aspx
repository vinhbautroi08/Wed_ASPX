<%@ Page Title="Nộp bài tập - EduOnline" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeBehind="AssignmentSubmit.aspx.cs" Inherits="EduOnline.Student.AssignmentSubmit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container py-5" style="max-width:860px;">

        <asp:Panel ID="pnlError" runat="server" Visible="false" CssClass="text-center">
            <h1 class="h4"><asp:Label ID="lblError" runat="server" /></h1>
            <a href="~/Student/MyAssignments.aspx" runat="server" class="btn btn-primary mt-3">Về danh sách bài tập</a>
        </asp:Panel>

        <asp:Panel ID="pnlMain" runat="server">
            <a href="~/Student/MyAssignments.aspx" runat="server" class="text-decoration-none small">← Danh sách bài tập</a>

            <asp:Panel ID="pnlMessage" runat="server" Visible="false" CssClass="alert alert-success mt-3">
                <asp:Label ID="lblMessage" runat="server" />
            </asp:Panel>

            <div class="edu-card p-4 mt-3 mb-4">
                <div class="small text-muted"><asp:Label ID="lblCourse" runat="server" /></div>
                <h1 class="h3"><asp:Label ID="lblTitle" runat="server" /></h1>
                <div class="small mb-3">
                    Hạn nộp: <strong><asp:Label ID="lblDue" runat="server" /></strong> ·
                    Điểm tối đa: <strong><asp:Label ID="lblMax" runat="server" /></strong>
                </div>
                <div class="pre-line"><asp:Label ID="lblDescription" runat="server" /></div>
            </div>

            <!-- Điểm và nhận xét của giảng viên -->
            <asp:Panel ID="pnlGraded" runat="server" Visible="false" CssClass="edu-card p-4 mb-4 border border-success">
                <h2 class="h5 text-success">Kết quả chấm bài</h2>
                <div class="display-6 fw-bold"><asp:Label ID="lblScore" runat="server" /></div>
                <div class="small text-muted mb-2">Chấm lúc <asp:Label ID="lblGradedAt" runat="server" /></div>
                <div class="fw-semibold">Nhận xét của giảng viên</div>
                <div class="pre-line"><asp:Label ID="lblFeedback" runat="server" /></div>
            </asp:Panel>

            <!-- Bài đã nộp -->
            <asp:Panel ID="pnlSubmitted" runat="server" Visible="false" CssClass="alert alert-primary">
                Bạn đã nộp bài lúc <strong><asp:Label ID="lblSubmittedAt" runat="server" /></strong>.
                <asp:HyperLink ID="hlFile" runat="server" CssClass="ms-2" Text="Tải tệp đã nộp" Visible="false" />
            </asp:Panel>

            <asp:Panel ID="pnlClosed" runat="server" Visible="false" CssClass="alert alert-danger">
                <asp:Label ID="lblClosed" runat="server" />
            </asp:Panel>

            <!-- Form nộp bài -->
            <asp:Panel ID="pnlForm" runat="server" CssClass="edu-card p-4">
                <h2 class="h5 mb-3">Bài làm của bạn</h2>
                <div class="mb-3">
                    <label class="form-label" for="<%= txtContent.ClientID %>">Nội dung (văn bản)</label>
                    <asp:TextBox ID="txtContent" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="8" MaxLength="10000" />
                </div>
                <div class="mb-3">
                    <label class="form-label" for="<%= fuFile.ClientID %>">Tệp đính kèm (không bắt buộc)</label>
                    <asp:FileUpload ID="fuFile" runat="server" CssClass="form-control" accept=".pdf,.docx,.zip,.txt,.png,.jpg,.jpeg" />
                    <div class="form-text">Định dạng: <%= EduOnline.Helpers.SubmissionFileHelper.AllowedText %>. Bạn có thể nộp lại cho đến hết hạn, miễn là bài chưa được chấm.</div>
                </div>
                <asp:Button ID="btnSubmit" runat="server" Text="Nộp bài" CssClass="btn btn-primary" OnClick="btnSubmit_Click" />
            </asp:Panel>
        </asp:Panel>
    </div>
</asp:Content>
