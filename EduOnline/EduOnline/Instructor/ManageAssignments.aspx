<%@ Page Title="Bài tập - Giảng viên" Language="C#" MasterPageFile="~/InstructorMaster.master" AutoEventWireup="true" CodeBehind="ManageAssignments.aspx.cs" Inherits="EduOnline.Instructor.ManageAssignments" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="d-flex justify-content-between align-items-start flex-wrap gap-2 mb-3">
        <div>
            <h1 class="h3 mb-1">Bài tập tự luận</h1>
            <div class="text-muted">Khóa học: <asp:Label ID="lblCourseName" runat="server" CssClass="fw-semibold" /></div>
        </div>
        <a href="~/Instructor/MyCourses.aspx" runat="server" class="btn btn-outline-secondary">← Khóa học của tôi</a>
    </div>
    <ul class="nav nav-pills mb-4">
        <li class="nav-item"><a class="nav-link" href='<%= ResolveUrl("~/Instructor/ManageSections.aspx?courseId=" + CourseId) %>'>Chương &amp; bài giảng</a></li>
        <li class="nav-item"><a class="nav-link " href='<%= ResolveUrl("~/Instructor/ManageQuizzes.aspx?courseId=" + CourseId) %>'>Bài kiểm tra</a></li>
        <li class="nav-item"><a class="nav-link active" href='<%= ResolveUrl("~/Instructor/ManageAssignments.aspx?courseId=" + CourseId) %>'>Bài tập</a></li>
    </ul>


    <asp:Panel ID="pnlMessage" runat="server" Visible="false" CssClass="alert alert-success">
        <asp:Label ID="lblMessage" runat="server" />
    </asp:Panel>

    <div class="row g-4">
        <div class="col-lg-4">
            <div class="edu-card p-4">
                <h2 class="h5 mb-3"><asp:Label ID="lblFormTitle" runat="server" Text="Tạo bài tập" /></h2>
                <asp:HiddenField ID="hfId" runat="server" Value="0" />
                <div class="mb-3">
                    <label class="form-label" for="<%= txtTitle.ClientID %>">Tiêu đề</label>
                    <asp:TextBox ID="txtTitle" runat="server" CssClass="form-control" MaxLength="200" />
                    <asp:RequiredFieldValidator runat="server" ControlToValidate="txtTitle" Display="Dynamic"
                        ValidationGroup="Asg" CssClass="text-danger small" ErrorMessage="Vui lòng nhập tiêu đề." />
                </div>
                <div class="mb-3">
                    <label class="form-label" for="<%= txtDescription.ClientID %>">Yêu cầu bài tập</label>
                    <asp:TextBox ID="txtDescription" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="6" MaxLength="10000" />
                    <asp:RequiredFieldValidator runat="server" ControlToValidate="txtDescription" Display="Dynamic"
                        ValidationGroup="Asg" CssClass="text-danger small" ErrorMessage="Vui lòng nhập yêu cầu bài tập." />
                </div>
                <div class="row g-2 mb-3">
                    <div class="col-7">
                        <label class="form-label small" for="<%= txtDue.ClientID %>">Hạn nộp (để trống = không giới hạn)</label>
                        <asp:TextBox ID="txtDue" runat="server" CssClass="form-control" TextMode="DateTimeLocal" />
                    </div>
                    <div class="col-5">
                        <label class="form-label small" for="<%= txtMaxScore.ClientID %>">Điểm tối đa</label>
                        <asp:TextBox ID="txtMaxScore" runat="server" CssClass="form-control" MaxLength="6" Text="10" />
                    </div>
                </div>
                <asp:Button ID="btnSave" runat="server" Text="Lưu" CssClass="btn btn-primary" ValidationGroup="Asg" OnClick="btnSave_Click" />
                <asp:Button ID="btnCancel" runat="server" Text="Hủy" CssClass="btn btn-outline-secondary" Visible="false"
                    CausesValidation="false" OnClick="btnCancel_Click" />
            </div>
        </div>

        <div class="col-lg-8">
            <div class="edu-card p-3">
                <div class="table-responsive">
                    <table class="table table-edu align-middle mb-0">
                        <thead>
                            <tr><th>Bài tập</th><th>Hạn nộp</th><th>Điểm tối đa</th><th>Bài nộp</th><th class="text-end">Thao tác</th></tr>
                        </thead>
                        <tbody>
                            <asp:Repeater ID="rptAssignments" runat="server" OnItemCommand="rptAssignments_ItemCommand">
                                <ItemTemplate>
                                    <tr>
                                        <td style="min-width:160px;" class="fw-semibold"><%#: Eval("Title") %></td>
                                        <td class="small"><%# Eval("DueDate") == null ? "Không giới hạn" : EduOnline.Helpers.InputHelper.DateTimeText(Eval("DueDate")) %></td>
                                        <td><%#: EduOnline.Helpers.InputHelper.ScoreText(Eval("MaxScore")) %></td>
                                        <td><%# Eval("SubmissionCount") %> <span class="small text-muted">(<%# Eval("UngradedCount") %> chưa chấm)</span></td>
                                        <td class="text-end text-nowrap">
                                            <asp:HyperLink runat="server" CssClass="btn btn-sm btn-primary" Text="Chấm bài"
                                                NavigateUrl='<%# "~/Instructor/GradeSubmissions.aspx?assignmentId=" + Eval("AssignmentID") %>' />
                                            <asp:LinkButton runat="server" CommandName="edit" CommandArgument='<%# Eval("AssignmentID") %>'
                                                CssClass="btn btn-sm btn-outline-primary">Sửa</asp:LinkButton>
                                            <asp:LinkButton runat="server" CommandName="delete" CommandArgument='<%# Eval("AssignmentID") %>'
                                                OnClientClick="return confirm('Xóa bài tập này?');"
                                                CssClass="btn btn-sm btn-outline-danger">Xóa</asp:LinkButton>
                                        </td>
                                    </tr>
                                </ItemTemplate>
                            </asp:Repeater>
                        </tbody>
                    </table>
                </div>
                <asp:Panel ID="pnlEmpty" runat="server" Visible="false" CssClass="text-center text-muted py-4">
                    Khóa học chưa có bài tập nào.
                </asp:Panel>
            </div>
        </div>
    </div>
</asp:Content>
