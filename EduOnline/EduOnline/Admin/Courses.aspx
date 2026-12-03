<%@ Page Title="Quản lý khóa học - Quản trị" Language="C#" MasterPageFile="~/AdminMaster.master" AutoEventWireup="true" CodeBehind="Courses.aspx.cs" Inherits="EduOnline.Admin.Courses" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <h1 class="h3 mb-4">Duyệt &amp; quản lý khóa học</h1>

    <asp:Panel ID="pnlMessage" runat="server" Visible="false" CssClass="alert alert-success">
        <asp:Label ID="lblMessage" runat="server" />
    </asp:Panel>

    <!-- Bộ lọc -->
    <asp:Panel ID="pnlFilter" runat="server" DefaultButton="btnFilter" CssClass="edu-card p-3 mb-4">
        <div class="row g-2 align-items-end">
            <div class="col-md-3">
                <label class="form-label small mb-1" for="<%= ddlStatus.ClientID %>">Trạng thái</label>
                <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-select" />
            </div>
            <div class="col-md-3">
                <label class="form-label small mb-1" for="<%= ddlCategory.ClientID %>">Danh mục</label>
                <asp:DropDownList ID="ddlCategory" runat="server" CssClass="form-select" />
            </div>
            <div class="col-md-4">
                <label class="form-label small mb-1" for="<%= txtSearch.ClientID %>">Tên khóa học / giảng viên</label>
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
                    <tr><th></th><th>Khóa học</th><th>Giảng viên</th><th>Danh mục</th><th>Trạng thái</th><th>Ngày tạo</th><th class="text-end">Thao tác</th></tr>
                </thead>
                <tbody>
                    <asp:Repeater ID="rptCourses" runat="server" OnItemCommand="rptCourses_ItemCommand">
                        <ItemTemplate>
                            <tr>
                                <td><img class="thumb-sm" alt="" src="<%# EduOnline.Helpers.FormatHelper.Thumb(Eval("Thumbnail")) %>" /></td>
                                <td style="min-width:220px;">
                                    <a href='<%# ResolveUrl("~/Pages/CourseDetail.aspx?id=" + Eval("CourseID")) %>' target="_blank"
                                       class="fw-semibold text-decoration-none"><%#: Eval("CourseName") %></a>
                                    <div class="small text-muted"><%#: Eval("Level") %> · <%# Eval("LessonCount") %> bài học</div>
                                </td>
                                <td><%#: Eval("InstructorName") %></td>
                                <td><%#: Eval("CategoryName") %></td>
                                <td><span class='badge <%# EduOnline.Helpers.FormatHelper.StatusClass(Eval("Status")) %>'><%#: EduOnline.Helpers.FormatHelper.StatusText(Eval("Status")) %></span></td>
                                <td><%# EduOnline.Helpers.FormatHelper.Date(Eval("CreatedAt")) %></td>
                                <td class="text-end text-nowrap">
                                    <asp:LinkButton runat="server" CommandName="approve" CommandArgument='<%# Eval("CourseID") %>'
                                        Visible='<%# Eval("Status").ToString() == "Pending" || Eval("Status").ToString() == "Rejected" %>'
                                        CssClass="btn btn-sm btn-success">Duyệt</asp:LinkButton>
                                    <asp:LinkButton runat="server" CommandName="reject" CommandArgument='<%# Eval("CourseID") %>'
                                        Visible='<%# Eval("Status").ToString() == "Pending" || Eval("Status").ToString() == "Published" %>'
                                        OnClientClick="return confirm('Từ chối / gỡ khóa học này khỏi trang công khai?');"
                                        CssClass="btn btn-sm btn-outline-warning">Từ chối / Gỡ</asp:LinkButton>
                                    <asp:LinkButton runat="server" CommandName="delete" CommandArgument='<%# Eval("CourseID") %>'
                                        OnClientClick="return confirm('Xóa vĩnh viễn khóa học này?');"
                                        CssClass="btn btn-sm btn-outline-danger">Xóa</asp:LinkButton>
                                </td>
                            </tr>
                        </ItemTemplate>
                    </asp:Repeater>
                </tbody>
            </table>
        </div>
        <asp:Panel ID="pnlEmpty" runat="server" Visible="false" CssClass="text-center text-muted py-4">
            Không có khóa học nào phù hợp bộ lọc.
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
