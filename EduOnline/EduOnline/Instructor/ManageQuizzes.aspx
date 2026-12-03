<%@ Page Title="Bài kiểm tra - Giảng viên" Language="C#" MasterPageFile="~/InstructorMaster.master" AutoEventWireup="true" CodeBehind="ManageQuizzes.aspx.cs" Inherits="EduOnline.Instructor.ManageQuizzes" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="d-flex justify-content-between align-items-start flex-wrap gap-2 mb-3">
        <div>
            <h1 class="h3 mb-1">Bài kiểm tra trắc nghiệm</h1>
            <div class="text-muted">Khóa học: <asp:Label ID="lblCourseName" runat="server" CssClass="fw-semibold" /></div>
        </div>
        <a href="~/Instructor/MyCourses.aspx" runat="server" class="btn btn-outline-secondary">← Khóa học của tôi</a>
    </div>
    <ul class="nav nav-pills mb-4">
        <li class="nav-item"><a class="nav-link" href='<%= ResolveUrl("~/Instructor/ManageSections.aspx?courseId=" + CourseId) %>'>Chương &amp; bài giảng</a></li>
        <li class="nav-item"><a class="nav-link active" href='<%= ResolveUrl("~/Instructor/ManageQuizzes.aspx?courseId=" + CourseId) %>'>Bài kiểm tra</a></li>
        <li class="nav-item"><a class="nav-link " href='<%= ResolveUrl("~/Instructor/ManageAssignments.aspx?courseId=" + CourseId) %>'>Bài tập</a></li>
    </ul>


    <asp:Panel ID="pnlMessage" runat="server" Visible="false" CssClass="alert alert-success">
        <asp:Label ID="lblMessage" runat="server" />
    </asp:Panel>

    <div class="row g-4">
        <div class="col-lg-4">
            <div class="edu-card p-4">
                <h2 class="h5 mb-3"><asp:Label ID="lblFormTitle" runat="server" Text="Tạo bài kiểm tra" /></h2>
                <asp:HiddenField ID="hfId" runat="server" Value="0" />
                <div class="mb-3">
                    <label class="form-label" for="<%= txtName.ClientID %>">Tên bài kiểm tra</label>
                    <asp:TextBox ID="txtName" runat="server" CssClass="form-control" MaxLength="200" />
                    <asp:RequiredFieldValidator runat="server" ControlToValidate="txtName" Display="Dynamic"
                        ValidationGroup="Quiz" CssClass="text-danger small" ErrorMessage="Vui lòng nhập tên bài kiểm tra." />
                </div>
                <div class="mb-3">
                    <label class="form-label" for="<%= txtDesc.ClientID %>">Mô tả</label>
                    <asp:TextBox ID="txtDesc" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="3" MaxLength="1000" />
                </div>
                <div class="row g-2 mb-3">
                    <div class="col-4">
                        <label class="form-label small" for="<%= txtDuration.ClientID %>">Thời gian (phút)</label>
                        <asp:TextBox ID="txtDuration" runat="server" CssClass="form-control" MaxLength="3" Text="15" />
                    </div>
                    <div class="col-4">
                        <label class="form-label small" for="<%= txtPassing.ClientID %>">Điểm đạt (%)</label>
                        <asp:TextBox ID="txtPassing" runat="server" CssClass="form-control" MaxLength="6" Text="50" />
                    </div>
                    <div class="col-4">
                        <label class="form-label small" for="<%= txtMaxAttempts.ClientID %>">Số lượt làm</label>
                        <asp:TextBox ID="txtMaxAttempts" runat="server" CssClass="form-control" MaxLength="2" Text="3" />
                    </div>
                </div>
                <asp:Button ID="btnSave" runat="server" Text="Lưu" CssClass="btn btn-primary" ValidationGroup="Quiz" OnClick="btnSave_Click" />
                <asp:Button ID="btnCancel" runat="server" Text="Hủy" CssClass="btn btn-outline-secondary" Visible="false"
                    CausesValidation="false" OnClick="btnCancel_Click" />
                <div class="form-text mt-2">Bài kiểm tra mới ở trạng thái ẩn. Thêm câu hỏi rồi bấm "Xuất bản" để học viên làm bài.</div>
            </div>
        </div>

        <div class="col-lg-8">
            <div class="edu-card p-3">
                <div class="table-responsive">
                    <table class="table table-edu align-middle mb-0">
                        <thead>
                            <tr><th>Bài kiểm tra</th><th>Cấu hình</th><th>Câu hỏi</th><th>Lượt làm</th><th>Trạng thái</th><th class="text-end">Thao tác</th></tr>
                        </thead>
                        <tbody>
                            <asp:Repeater ID="rptQuizzes" runat="server" OnItemCommand="rptQuizzes_ItemCommand">
                                <ItemTemplate>
                                    <tr>
                                        <td style="min-width:160px;">
                                            <div class="fw-semibold"><%#: Eval("QuizName") %></div>
                                            <div class="small text-muted"><%#: Eval("Description") %></div>
                                        </td>
                                        <td class="small"><%# Eval("DurationMinutes") %> phút<br />Đạt ≥ <%#: EduOnline.Helpers.InputHelper.ScoreText(Eval("PassingScore")) %>%<br />Tối đa <%# Eval("MaxAttempts") %> lượt</td>
                                        <td class="small"><%# Eval("QuestionCount") %> câu<br /><%#: EduOnline.Helpers.InputHelper.ScoreText(Eval("TotalPoints")) %> điểm</td>
                                        <td><%# Eval("AttemptCount") %></td>
                                        <td><span class='badge <%# (bool)Eval("IsPublished") ? "bg-success" : "bg-secondary" %>'><%# (bool)Eval("IsPublished") ? "Đã xuất bản" : "Đang ẩn" %></span></td>
                                        <td class="text-end text-nowrap">
                                            <asp:HyperLink runat="server" CssClass="btn btn-sm btn-primary" Text="Câu hỏi"
                                                NavigateUrl='<%# "~/Instructor/QuizQuestions.aspx?quizId=" + Eval("QuizID") %>' />
                                            <asp:HyperLink runat="server" CssClass="btn btn-sm btn-outline-secondary" Text="Kết quả"
                                                NavigateUrl='<%# "~/Instructor/QuizResults.aspx?quizId=" + Eval("QuizID") %>' />
                                            <asp:LinkButton runat="server" CommandName="edit" CommandArgument='<%# Eval("QuizID") %>'
                                                CssClass="btn btn-sm btn-outline-primary">Sửa</asp:LinkButton>
                                            <asp:LinkButton runat="server" CommandName="publish" CommandArgument='<%# Eval("QuizID") %>'
                                                Visible='<%# !(bool)Eval("IsPublished") %>' CssClass="btn btn-sm btn-success">Xuất bản</asp:LinkButton>
                                            <asp:LinkButton runat="server" CommandName="unpublish" CommandArgument='<%# Eval("QuizID") %>'
                                                Visible='<%# (bool)Eval("IsPublished") %>' CssClass="btn btn-sm btn-outline-warning">Ẩn</asp:LinkButton>
                                            <asp:LinkButton runat="server" CommandName="delete" CommandArgument='<%# Eval("QuizID") %>'
                                                OnClientClick="return confirm('Xóa bài kiểm tra này?');"
                                                CssClass="btn btn-sm btn-outline-danger">Xóa</asp:LinkButton>
                                        </td>
                                    </tr>
                                </ItemTemplate>
                            </asp:Repeater>
                        </tbody>
                    </table>
                </div>
                <asp:Panel ID="pnlEmpty" runat="server" Visible="false" CssClass="text-center text-muted py-4">
                    Khóa học chưa có bài kiểm tra nào.
                </asp:Panel>
            </div>
        </div>
    </div>
</asp:Content>
