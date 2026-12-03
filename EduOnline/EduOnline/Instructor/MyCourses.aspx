<%@ Page Title="Khóa học của tôi - Giảng viên" Language="C#" MasterPageFile="~/InstructorMaster.master" AutoEventWireup="true" CodeBehind="MyCourses.aspx.cs" Inherits="EduOnline.Instructor.MyCourses" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="d-flex justify-content-between align-items-center mb-4">
        <h1 class="h3 mb-0">Khóa học của tôi</h1>
        <a href="~/Instructor/CourseCreate.aspx" runat="server" class="btn btn-primary">+ Tạo khóa học</a>
    </div>

    <asp:Panel ID="pnlMessage" runat="server" Visible="false" CssClass="alert alert-success">
        <asp:Label ID="lblMessage" runat="server" />
    </asp:Panel>

    <div class="edu-card p-3">
        <div class="row g-2 mb-3">
            <div class="col-md-4">
                <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-select" AutoPostBack="true"
                    OnSelectedIndexChanged="ddlStatus_SelectedIndexChanged" />
            </div>
        </div>

        <div class="table-responsive">
            <table class="table table-edu align-middle mb-0">
                <thead>
                    <tr><th></th><th>Khóa học</th><th>Trạng thái</th><th>Học viên</th><th>Cập nhật</th><th class="text-end">Thao tác</th></tr>
                </thead>
                <tbody>
                    <asp:Repeater ID="rptCourses" runat="server" OnItemCommand="rptCourses_ItemCommand">
                        <ItemTemplate>
                            <tr>
                                <td><img class="thumb-sm" alt="" src="<%# EduOnline.Helpers.FormatHelper.Thumb(Eval("Thumbnail")) %>" /></td>
                                <td style="min-width:220px;">
                                    <div class="fw-semibold"><%#: Eval("CourseName") %></div>
                                    <div class="small text-muted"><%#: Eval("CategoryName") %> · <%#: Eval("Level") %></div>
                                </td>
                                <td><span class='badge <%# EduOnline.Helpers.FormatHelper.StatusClass(Eval("Status")) %>'><%#: EduOnline.Helpers.FormatHelper.StatusText(Eval("Status")) %></span></td>
                                <td><%# Eval("StudentCount") %></td>
                                <td><%# EduOnline.Helpers.FormatHelper.Date(Eval("UpdatedAt") ?? Eval("CreatedAt")) %></td>
                                <td class="text-end text-nowrap">
                                    <asp:HyperLink runat="server" CssClass="btn btn-sm btn-primary" Text="Nội dung"
                                        NavigateUrl='<%# "~/Instructor/ManageSections.aspx?courseId=" + Eval("CourseID") %>' />
                                    <asp:HyperLink runat="server" CssClass="btn btn-sm btn-outline-secondary" Text="Xem"
                                        NavigateUrl='<%# "~/Pages/CourseDetail.aspx?id=" + Eval("CourseID") %>' Target="_blank" />
                                    <asp:HyperLink runat="server" CssClass="btn btn-sm btn-outline-primary" Text="Sửa"
                                        Visible='<%# Eval("Status").ToString() == "Draft" || Eval("Status").ToString() == "Rejected" %>'
                                        NavigateUrl='<%# "~/Instructor/CourseCreate.aspx?id=" + Eval("CourseID") %>' />
                                    <asp:LinkButton runat="server" CommandName="submit" CommandArgument='<%# Eval("CourseID") %>'
                                        Visible='<%# Eval("Status").ToString() == "Draft" || Eval("Status").ToString() == "Rejected" %>'
                                        OnClientClick="return confirm('Gửi khóa học này cho Admin duyệt?');"
                                        CssClass="btn btn-sm btn-success">Gửi duyệt</asp:LinkButton>
                                    <asp:LinkButton runat="server" CommandName="withdraw" CommandArgument='<%# Eval("CourseID") %>'
                                        Visible='<%# Eval("Status").ToString() == "Pending" %>'
                                        CssClass="btn btn-sm btn-outline-warning">Thu hồi</asp:LinkButton>
                                    <asp:LinkButton runat="server" CommandName="delete" CommandArgument='<%# Eval("CourseID") %>'
                                        Visible='<%# Eval("Status").ToString() == "Draft" || Eval("Status").ToString() == "Rejected" %>'
                                        OnClientClick="return confirm('Xóa khóa học này? Hành động không thể hoàn tác.');"
                                        CssClass="btn btn-sm btn-outline-danger">Xóa</asp:LinkButton>
                                </td>
                            </tr>
                        </ItemTemplate>
                    </asp:Repeater>
                </tbody>
            </table>
        </div>
        <asp:Panel ID="pnlEmpty" runat="server" Visible="false" CssClass="text-center text-muted py-4">
            Bạn chưa có khóa học nào ở trạng thái này.
        </asp:Panel>
    </div>
</asp:Content>
