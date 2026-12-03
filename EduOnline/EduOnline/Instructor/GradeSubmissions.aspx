<%@ Page Title="Chấm bài tập - Giảng viên" Language="C#" MasterPageFile="~/InstructorMaster.master" AutoEventWireup="true" CodeBehind="GradeSubmissions.aspx.cs" Inherits="EduOnline.Instructor.GradeSubmissions" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="d-flex justify-content-between align-items-start flex-wrap gap-2 mb-4">
        <div>
            <h1 class="h3 mb-1">Chấm bài tập</h1>
            <div class="text-muted">
                <asp:Label ID="lblTitle" runat="server" CssClass="fw-semibold" /> ·
                Điểm tối đa: <asp:Label ID="lblMax" runat="server" />
            </div>
        </div>
        <asp:HyperLink ID="hlBack" runat="server" CssClass="btn btn-outline-secondary" Text="← Danh sách bài tập" />
    </div>

    <asp:Panel ID="pnlMessage" runat="server" Visible="false" CssClass="alert alert-success">
        <asp:Label ID="lblMessage" runat="server" />
    </asp:Panel>

    <!-- Khung chấm điểm -->
    <asp:Panel ID="pnlGrade" runat="server" Visible="false" CssClass="edu-card p-4 mb-4">
        <asp:HiddenField ID="hfSubId" runat="server" Value="0" />
        <div class="d-flex justify-content-between flex-wrap">
            <h2 class="h5">Bài nộp của <asp:Label ID="lblStudent" runat="server" /></h2>
            <div class="small text-muted">Nộp lúc <asp:Label ID="lblSubmittedAt" runat="server" /> <asp:Label ID="lblLate" runat="server" /></div>
        </div>
        <div class="border rounded-3 p-3 bg-light my-3 pre-line"><asp:Label ID="lblContent" runat="server" /></div>
        <div class="mb-3">
            <asp:HyperLink ID="hlFile" runat="server" CssClass="btn btn-sm btn-outline-primary" Text="Tải tệp đính kèm" Visible="false" />
        </div>
        <div class="row g-3">
            <div class="col-md-3">
                <label class="form-label" for="<%= txtScore.ClientID %>">Điểm</label>
                <asp:TextBox ID="txtScore" runat="server" CssClass="form-control" MaxLength="6" />
                <asp:RequiredFieldValidator runat="server" ControlToValidate="txtScore" Display="Dynamic"
                    ValidationGroup="Grade" CssClass="text-danger small" ErrorMessage="Vui lòng nhập điểm." />
            </div>
            <div class="col-md-9">
                <label class="form-label" for="<%= txtFeedback.ClientID %>">Nhận xét cho học viên</label>
                <asp:TextBox ID="txtFeedback" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="3" MaxLength="5000" />
            </div>
        </div>
        <div class="mt-3">
            <asp:Button ID="btnGrade" runat="server" Text="Lưu điểm" CssClass="btn btn-primary" ValidationGroup="Grade" OnClick="btnGrade_Click" />
            <asp:Button ID="btnClose" runat="server" Text="Đóng" CssClass="btn btn-outline-secondary" CausesValidation="false" OnClick="btnClose_Click" />
        </div>
    </asp:Panel>

    <div class="edu-card p-3">
        <div class="row g-2 mb-3">
            <div class="col-md-4">
                <asp:DropDownList ID="ddlFilter" runat="server" CssClass="form-select" AutoPostBack="true"
                    OnSelectedIndexChanged="ddlFilter_SelectedIndexChanged" />
            </div>
        </div>
        <div class="table-responsive">
            <table class="table table-edu align-middle mb-0">
                <thead>
                    <tr><th>Học viên</th><th>Nộp lúc</th><th>Tệp</th><th>Điểm</th><th class="text-end">Thao tác</th></tr>
                </thead>
                <tbody>
                    <asp:Repeater ID="rptSubmissions" runat="server" OnItemCommand="rptSubmissions_ItemCommand">
                        <ItemTemplate>
                            <tr>
                                <td><div class="fw-semibold"><%#: Eval("StudentName") %></div><div class="small text-muted"><%#: Eval("StudentEmail") %></div></td>
                                <td class="small"><%#: EduOnline.Helpers.InputHelper.DateTimeText(Eval("SubmittedAt")) %>
                                    <span class='badge bg-danger <%# (bool)Eval("IsLate") ? "" : "d-none" %>'>Trễ hạn</span></td>
                                <td><%# string.IsNullOrEmpty(Convert.ToString(Eval("FileURL"))) ? "—" : "Có" %></td>
                                <td>
                                    <span class='<%# (bool)Eval("IsGraded") ? "fw-semibold" : "text-muted" %>'>
                                        <%# (bool)Eval("IsGraded") ? EduOnline.Helpers.InputHelper.ScoreText(Eval("Score")) + " / " + EduOnline.Helpers.InputHelper.ScoreText(Eval("MaxScore")) : "Chưa chấm" %>
                                    </span>
                                </td>
                                <td class="text-end">
                                    <asp:LinkButton runat="server" CommandName="grade" CommandArgument='<%# Eval("SubmissionID") %>'
                                        CssClass="btn btn-sm btn-primary" CausesValidation="false"><%# (bool)Eval("IsGraded") ? "Xem / chấm lại" : "Chấm điểm" %></asp:LinkButton>
                                </td>
                            </tr>
                        </ItemTemplate>
                    </asp:Repeater>
                </tbody>
            </table>
        </div>
        <asp:Panel ID="pnlEmpty" runat="server" Visible="false" CssClass="text-center text-muted py-4">
            Chưa có bài nộp nào.
        </asp:Panel>
    </div>
</asp:Content>
