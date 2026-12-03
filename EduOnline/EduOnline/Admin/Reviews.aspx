<%@ Page Title="Đánh giá - Quản trị" Language="C#" MasterPageFile="~/AdminMaster.master" AutoEventWireup="true" CodeBehind="Reviews.aspx.cs" Inherits="EduOnline.Admin.Reviews" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <h1 class="h3 mb-4">Quản lý đánh giá khóa học</h1>

    <asp:Panel ID="pnlMessage" runat="server" Visible="false" CssClass="alert alert-success">
        <asp:Label ID="lblMessage" runat="server" />
    </asp:Panel>

    <asp:Panel ID="pnlFilter" runat="server" DefaultButton="btnFilter" CssClass="edu-card p-3 mb-4">
        <div class="row g-2 align-items-end">
            <div class="col-md-3">
                <label class="form-label small mb-1" for="<%= ddlRating.ClientID %>">Số sao</label>
                <asp:DropDownList ID="ddlRating" runat="server" CssClass="form-select" />
            </div>
            <div class="col-md-7">
                <label class="form-label small mb-1" for="<%= txtSearch.ClientID %>">Tên khóa học, học viên hoặc nội dung nhận xét</label>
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
                    <tr><th>Khóa học</th><th>Học viên</th><th>Đánh giá</th><th>Ngày</th><th class="text-end">Thao tác</th></tr>
                </thead>
                <tbody>
                    <asp:Repeater ID="rptReviews" runat="server" OnItemCommand="rptReviews_ItemCommand">
                        <ItemTemplate>
                            <tr>
                                <td style="min-width:160px;" class="fw-semibold"><%#: Eval("CourseName") %></td>
                                <td><%#: Eval("StudentName") %></td>
                                <td style="min-width:220px;">
                                    <span class="rating"><%# new string('★', (int)Eval("Rating")) + new string('☆', 5 - (int)Eval("Rating")) %></span>
                                    <div class="small pre-line"><%#: Eval("Comment") %></div>
                                </td>
                                <td class="small"><%#: EduOnline.Helpers.FormatHelper.Date(Eval("CreatedAt")) %></td>
                                <td class="text-end">
                                    <asp:LinkButton runat="server" CommandName="delete" CommandArgument='<%# Eval("ReviewID") %>'
                                        OnClientClick="return confirm('Xóa đánh giá này?');"
                                        CssClass="btn btn-sm btn-outline-danger">Xóa</asp:LinkButton>
                                </td>
                            </tr>
                        </ItemTemplate>
                    </asp:Repeater>
                </tbody>
            </table>
        </div>
        <asp:Panel ID="pnlEmpty" runat="server" Visible="false" CssClass="text-center text-muted py-4">
            Không có đánh giá nào phù hợp.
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
