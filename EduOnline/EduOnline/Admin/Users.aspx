<%@ Page Title="Người dùng - Quản trị" Language="C#" MasterPageFile="~/AdminMaster.master" AutoEventWireup="true" CodeBehind="Users.aspx.cs" Inherits="EduOnline.Admin.Users" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <h1 class="h3 mb-4">Quản lý người dùng</h1>

    <asp:Panel ID="pnlMessage" runat="server" Visible="false" CssClass="alert alert-success">
        <asp:Label ID="lblMessage" runat="server" />
    </asp:Panel>

    <asp:Panel ID="pnlFilter" runat="server" DefaultButton="btnFilter" CssClass="edu-card p-3 mb-4">
        <div class="row g-2 align-items-end">
            <div class="col-md-3">
                <label class="form-label small mb-1" for="<%= ddlRole.ClientID %>">Vai trò</label>
                <asp:DropDownList ID="ddlRole" runat="server" CssClass="form-select" />
            </div>
            <div class="col-md-3">
                <label class="form-label small mb-1" for="<%= ddlStatus.ClientID %>">Trạng thái</label>
                <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-select" />
            </div>
            <div class="col-md-4">
                <label class="form-label small mb-1" for="<%= txtSearch.ClientID %>">Họ tên hoặc email</label>
                <asp:TextBox ID="txtSearch" runat="server" CssClass="form-control" MaxLength="100" />
            </div>
            <div class="col-md-2">
                <asp:Button ID="btnFilter" runat="server" Text="Lọc" CssClass="btn btn-primary w-100" OnClick="btnFilter_Click" />
            </div>
        </div>
    </asp:Panel>

    <div class="edu-card p-3">
        <p class="text-muted small mb-2"><asp:Label ID="lblResult" runat="server" /></p>
        <div class="table-responsive">
            <table class="table table-edu align-middle mb-0">
                <thead>
                    <tr><th>Người dùng</th><th>Vai trò</th><th>Hoạt động</th><th>Ngày tạo</th><th>Trạng thái</th><th class="text-end">Thao tác</th></tr>
                </thead>
                <tbody>
                    <asp:Repeater ID="rptUsers" runat="server" OnItemCommand="rptUsers_ItemCommand">
                        <ItemTemplate>
                            <tr>
                                <td><div class="fw-semibold"><%#: Eval("FullName") %></div><div class="small text-muted"><%#: Eval("Email") %></div></td>
                                <td><span class='badge <%# Eval("RoleName").ToString() == "Admin" ? "bg-dark" : (Eval("RoleName").ToString() == "Instructor" ? "bg-primary" : "bg-secondary") %>'><%#: EduOnline.Helpers.AuthHelper.GetRoleDisplayName(Eval("RoleName").ToString()) %></span></td>
                                <td class="small">
                                    <%# Eval("RoleName").ToString() == "Instructor" ? Eval("CourseCount") + " khóa học" : (Eval("RoleName").ToString() == "Student" ? Eval("EnrollCount") + " khóa đã đăng ký" : "—") %>
                                </td>
                                <td class="small"><%#: EduOnline.Helpers.FormatHelper.Date(Eval("CreatedAt")) %></td>
                                <td><span class='badge <%# (bool)Eval("Status") ? "bg-success" : "bg-danger" %>'><%# (bool)Eval("Status") ? "Hoạt động" : "Đã khóa" %></span></td>
                                <td class="text-end text-nowrap">
                                    <asp:LinkButton runat="server" CommandName="promote" CommandArgument='<%# Eval("UserID") %>'
                                        Visible='<%# Eval("RoleName").ToString() == "Student" %>'
                                        OnClientClick="return confirm('Cấp quyền Giảng viên cho tài khoản này?');"
                                        CssClass="btn btn-sm btn-outline-primary">Cấp quyền GV</asp:LinkButton>
                                    <asp:LinkButton runat="server" CommandName="demote" CommandArgument='<%# Eval("UserID") %>'
                                        Visible='<%# Eval("RoleName").ToString() == "Instructor" %>'
                                        OnClientClick="return confirm('Đưa tài khoản này về vai trò Học viên?');"
                                        CssClass="btn btn-sm btn-outline-secondary">Thu hồi quyền GV</asp:LinkButton>
                                    <asp:LinkButton runat="server" CommandName="lock" CommandArgument='<%# Eval("UserID") %>'
                                        Visible='<%# Eval("RoleName").ToString() != "Admin" && (bool)Eval("Status") %>'
                                        OnClientClick="return confirm('Khóa tài khoản này? Người dùng sẽ bị đăng xuất ở lần thao tác tiếp theo.');"
                                        CssClass="btn btn-sm btn-outline-danger">Khóa</asp:LinkButton>
                                    <asp:LinkButton runat="server" CommandName="unlock" CommandArgument='<%# Eval("UserID") %>'
                                        Visible='<%# Eval("RoleName").ToString() != "Admin" && !(bool)Eval("Status") %>'
                                        CssClass="btn btn-sm btn-success">Mở khóa</asp:LinkButton>
                                </td>
                            </tr>
                        </ItemTemplate>
                    </asp:Repeater>
                </tbody>
            </table>
        </div>
        <asp:Panel ID="pnlEmpty" runat="server" Visible="false" CssClass="text-center text-muted py-4">
            Không có người dùng nào phù hợp.
        </asp:Panel>

        <nav class="mt-3" aria-label="Phân trang">
            <ul class="pagination justify-content-center mb-0">
                <asp:Repeater ID="rptPager" runat="server">
                    <ItemTemplate>
                        <li class='page-item <%# (bool)Eval("Active") ? "active" : "" %> <%# Eval("Url") == null ? "disabled" : "" %>'>
                            <a class="page-link" href='<%# Eval("Url") ?? "#" %>'><%#: Eval("Text") %></a>
                        </li>
                    </ItemTemplate>
                </asp:Repeater>
            </ul>
        </nav>
    </div>
</asp:Content>
