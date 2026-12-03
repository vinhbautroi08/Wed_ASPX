<%@ Page Title="Chương học - Giảng viên" Language="C#" MasterPageFile="~/InstructorMaster.master" AutoEventWireup="true" CodeBehind="ManageSections.aspx.cs" Inherits="EduOnline.Instructor.ManageSections" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="d-flex justify-content-between align-items-start flex-wrap gap-2 mb-4">
        <div>
            <h1 class="h3 mb-1">Nội dung khóa học</h1>
            <div class="text-muted">
                <asp:Label ID="lblCourseName" runat="server" CssClass="fw-semibold" />
                <asp:Label ID="lblStatus" runat="server" CssClass="badge ms-2" />
            </div>
        </div>
        <a href="~/Instructor/MyCourses.aspx" runat="server" class="btn btn-outline-secondary">← Khóa học của tôi</a>
    </div>

    <ul class="nav nav-pills mb-4">
        <li class="nav-item"><a class="nav-link active" href='<%= ResolveUrl("~/Instructor/ManageSections.aspx?courseId=" + CourseId) %>'>Chương &amp; bài giảng</a></li>
        <li class="nav-item"><a class="nav-link" href='<%= ResolveUrl("~/Instructor/ManageQuizzes.aspx?courseId=" + CourseId) %>'>Bài kiểm tra</a></li>
        <li class="nav-item"><a class="nav-link " href='<%= ResolveUrl("~/Instructor/ManageAssignments.aspx?courseId=" + CourseId) %>'>Bài tập</a></li>
    </ul>


    <asp:Panel ID="pnlMessage" runat="server" Visible="false" CssClass="alert alert-success">
        <asp:Label ID="lblMessage" runat="server" />
    </asp:Panel>

    <div class="row g-4">
        <!-- Form thêm / sửa chương -->
        <div class="col-lg-4">
            <div class="edu-card p-4">
                <h2 class="h5 mb-3"><asp:Label ID="lblFormTitle" runat="server" Text="Thêm chương" /></h2>
                <asp:HiddenField ID="hfId" runat="server" Value="0" />
                <div class="mb-3">
                    <label class="form-label" for="<%= txtName.ClientID %>">Tên chương</label>
                    <asp:TextBox ID="txtName" runat="server" CssClass="form-control" MaxLength="200"
                        placeholder="Ví dụ: Chương 1: Giới thiệu" />
                    <asp:RequiredFieldValidator runat="server" ControlToValidate="txtName" Display="Dynamic"
                        ValidationGroup="Sec" CssClass="text-danger small" ErrorMessage="Vui lòng nhập tên chương." />
                </div>
                <asp:Button ID="btnSave" runat="server" Text="Lưu" CssClass="btn btn-primary" ValidationGroup="Sec" OnClick="btnSave_Click" />
                <asp:Button ID="btnCancel" runat="server" Text="Hủy" CssClass="btn btn-outline-secondary" Visible="false"
                    CausesValidation="false" OnClick="btnCancel_Click" />
            </div>
        </div>

        <!-- Danh sách chương -->
        <div class="col-lg-8">
            <div class="edu-card p-3">
                <div class="table-responsive">
                    <table class="table table-edu align-middle mb-0">
                        <thead>
                            <tr><th style="width:50px;">#</th><th>Chương</th><th>Bài giảng</th><th class="text-end">Thao tác</th></tr>
                        </thead>
                        <tbody>
                            <asp:Repeater ID="rptSections" runat="server" OnItemCommand="rptSections_ItemCommand">
                                <ItemTemplate>
                                    <tr>
                                        <td><%# Container.ItemIndex + 1 %></td>
                                        <td class="fw-semibold"><%#: Eval("SectionName") %></td>
                                        <td>
                                            <a href='<%# ResolveUrl("~/Instructor/ManageLessons.aspx?sectionId=" + Eval("SectionID")) %>'
                                               class="text-decoration-none"><%# Eval("LessonCount") %> bài giảng</a>
                                            <div class="small text-muted"><%#: EduOnline.Helpers.FormatHelper.Duration(Eval("TotalSeconds")) %></div>
                                        </td>
                                        <td class="text-end text-nowrap">
                                            <asp:LinkButton runat="server" CommandName="up" CommandArgument='<%# Eval("SectionID") %>'
                                                CssClass="btn btn-sm btn-outline-secondary" ToolTip="Lên">↑</asp:LinkButton>
                                            <asp:LinkButton runat="server" CommandName="down" CommandArgument='<%# Eval("SectionID") %>'
                                                CssClass="btn btn-sm btn-outline-secondary" ToolTip="Xuống">↓</asp:LinkButton>
                                            <asp:HyperLink runat="server" CssClass="btn btn-sm btn-primary" Text="Bài giảng"
                                                NavigateUrl='<%# "~/Instructor/ManageLessons.aspx?sectionId=" + Eval("SectionID") %>' />
                                            <asp:LinkButton runat="server" CommandName="edit" CommandArgument='<%# Eval("SectionID") %>'
                                                CssClass="btn btn-sm btn-outline-primary">Sửa tên</asp:LinkButton>
                                            <asp:LinkButton runat="server" CommandName="delete" CommandArgument='<%# Eval("SectionID") %>'
                                                OnClientClick="return confirm('Xóa chương này cùng toàn bộ bài giảng và tiến độ học của học viên trong chương?');"
                                                CssClass="btn btn-sm btn-outline-danger">Xóa</asp:LinkButton>
                                        </td>
                                    </tr>
                                </ItemTemplate>
                            </asp:Repeater>
                        </tbody>
                    </table>
                </div>
                <asp:Panel ID="pnlEmpty" runat="server" Visible="false" CssClass="text-center text-muted py-4">
                    Khóa học chưa có chương nào. Hãy thêm chương đầu tiên ở khung bên trái.
                </asp:Panel>
            </div>
        </div>
    </div>
</asp:Content>
