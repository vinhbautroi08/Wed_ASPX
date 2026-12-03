<%@ Page Title="Câu hỏi - Giảng viên" Language="C#" MasterPageFile="~/InstructorMaster.master" AutoEventWireup="true" CodeBehind="QuizQuestions.aspx.cs" Inherits="EduOnline.Instructor.QuizQuestions" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="d-flex justify-content-between align-items-start flex-wrap gap-2 mb-4">
        <div>
            <h1 class="h3 mb-1">Câu hỏi trắc nghiệm</h1>
            <div class="text-muted">
                Bài kiểm tra: <asp:Label ID="lblQuizName" runat="server" CssClass="fw-semibold" />
                <asp:Label ID="lblSummary" runat="server" CssClass="ms-2" />
            </div>
        </div>
        <asp:HyperLink ID="hlBack" runat="server" CssClass="btn btn-outline-secondary" Text="← Danh sách bài kiểm tra" />
    </div>

    <asp:Panel ID="pnlMessage" runat="server" Visible="false" CssClass="alert alert-success">
        <asp:Label ID="lblMessage" runat="server" />
    </asp:Panel>

    <asp:Panel ID="pnlLocked" runat="server" Visible="false" CssClass="alert alert-warning">
        Bài kiểm tra đã có học viên làm nên <strong>không thể thêm, sửa hoặc xóa câu hỏi</strong> để không làm sai lệch điểm đã chấm.
        Nếu cần thay đổi, hãy tạo một bài kiểm tra mới.
    </asp:Panel>

    <div class="row g-4">
        <!-- Form thêm / sửa câu hỏi -->
        <asp:Panel ID="pnlForm" runat="server" CssClass="col-lg-5">
            <div class="edu-card p-4">
                <h2 class="h5 mb-3"><asp:Label ID="lblFormTitle" runat="server" Text="Thêm câu hỏi" /></h2>
                <asp:HiddenField ID="hfId" runat="server" Value="0" />
                <div class="mb-3">
                    <label class="form-label" for="<%= txtContent.ClientID %>">Nội dung câu hỏi</label>
                    <asp:TextBox ID="txtContent" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="3" MaxLength="2000" />
                    <asp:RequiredFieldValidator runat="server" ControlToValidate="txtContent" Display="Dynamic"
                        ValidationGroup="Q" CssClass="text-danger small" ErrorMessage="Vui lòng nhập nội dung câu hỏi." />
                </div>
                <div class="mb-3">
                    <label class="form-label small" for="<%= txtPoints.ClientID %>">Điểm của câu hỏi</label>
                    <asp:TextBox ID="txtPoints" runat="server" CssClass="form-control" MaxLength="6" Text="1" Style="max-width:120px;" />
                </div>
                <label class="form-label">Các đáp án (để trống ô không dùng, cần ít nhất 2 đáp án)</label>
                <div class="input-group mb-2"><span class="input-group-text">A</span><asp:TextBox ID="txtA1" runat="server" CssClass="form-control" MaxLength="1000" /></div>
                <div class="input-group mb-2"><span class="input-group-text">B</span><asp:TextBox ID="txtA2" runat="server" CssClass="form-control" MaxLength="1000" /></div>
                <div class="input-group mb-2"><span class="input-group-text">C</span><asp:TextBox ID="txtA3" runat="server" CssClass="form-control" MaxLength="1000" /></div>
                <div class="input-group mb-3"><span class="input-group-text">D</span><asp:TextBox ID="txtA4" runat="server" CssClass="form-control" MaxLength="1000" /></div>
                <div class="mb-3">
                    <label class="form-label" for="<%= ddlCorrect.ClientID %>">Đáp án đúng</label>
                    <asp:DropDownList ID="ddlCorrect" runat="server" CssClass="form-select" Style="max-width:160px;" />
                </div>
                <asp:Button ID="btnSave" runat="server" Text="Lưu câu hỏi" CssClass="btn btn-primary" ValidationGroup="Q" OnClick="btnSave_Click" />
                <asp:Button ID="btnCancel" runat="server" Text="Hủy" CssClass="btn btn-outline-secondary" Visible="false"
                    CausesValidation="false" OnClick="btnCancel_Click" />
            </div>
        </asp:Panel>

        <!-- Danh sách câu hỏi -->
        <asp:Panel ID="pnlList" runat="server" CssClass="col-lg-7">
            <asp:Repeater ID="rptQuestions" runat="server" OnItemCommand="rptQuestions_ItemCommand" OnItemDataBound="rptQuestions_ItemDataBound">
                <ItemTemplate>
                    <div class="edu-card p-3 mb-3">
                        <div class="d-flex justify-content-between gap-2">
                            <div class="fw-semibold">Câu <%# Container.ItemIndex + 1 %>.
                                <span class="pre-line"><%#: Eval("QuestionContent") %></span>
                            </div>
                            <span class="badge bg-primary-subtle text-primary-emphasis align-self-start text-nowrap"><%#: EduOnline.Helpers.InputHelper.ScoreText(Eval("Points")) %> điểm</span>
                        </div>
                        <ul class="list-unstyled mt-2 mb-2">
                            <asp:Repeater ID="rptAnswers" runat="server">
                                <ItemTemplate>
                                    <li class='<%# (bool)Eval("IsCorrect") ? "text-success fw-semibold" : "" %>'>
                                        <%# (bool)Eval("IsCorrect") ? "✔" : "○" %> <%#: Eval("AnswerContent") %>
                                    </li>
                                </ItemTemplate>
                            </asp:Repeater>
                        </ul>
                        <div class="text-end text-nowrap">
                            <asp:LinkButton runat="server" CommandName="up" CommandArgument='<%# Eval("QuestionID") %>'
                                Visible='<%# !QuizLocked %>' CssClass="btn btn-sm btn-outline-secondary">↑</asp:LinkButton>
                            <asp:LinkButton runat="server" CommandName="down" CommandArgument='<%# Eval("QuestionID") %>'
                                Visible='<%# !QuizLocked %>' CssClass="btn btn-sm btn-outline-secondary">↓</asp:LinkButton>
                            <asp:LinkButton runat="server" CommandName="edit" CommandArgument='<%# Eval("QuestionID") %>'
                                Visible='<%# !QuizLocked %>' CssClass="btn btn-sm btn-outline-primary">Sửa</asp:LinkButton>
                            <asp:LinkButton runat="server" CommandName="delete" CommandArgument='<%# Eval("QuestionID") %>'
                                Visible='<%# !QuizLocked %>' OnClientClick="return confirm('Xóa câu hỏi này?');"
                                CssClass="btn btn-sm btn-outline-danger">Xóa</asp:LinkButton>
                        </div>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
            <asp:Panel ID="pnlEmpty" runat="server" Visible="false" CssClass="edu-card p-4 text-center text-muted">
                Bài kiểm tra chưa có câu hỏi nào.
            </asp:Panel>
        </asp:Panel>
    </div>
</asp:Content>
