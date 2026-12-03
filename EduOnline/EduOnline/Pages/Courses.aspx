<%@ Page Title="Khóa học - EduOnline" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeBehind="Courses.aspx.cs" Inherits="EduOnline.Pages.Courses" %>
<%@ Register Src="~/Controls/CourseGrid.ascx" TagPrefix="edu" TagName="CourseGrid" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container py-5">
        <h1 class="h2 mb-4">Tất cả khóa học</h1>

        <div class="row g-4">
            <!-- Bộ lọc -->
            <div class="col-lg-3">
                <asp:Panel ID="pnlFilter" runat="server" DefaultButton="btnFilter" CssClass="edu-card p-3">
                    <div class="mb-3">
                        <label class="form-label fw-semibold" for="<%= txtSearch.ClientID %>">Tìm kiếm</label>
                        <asp:TextBox ID="txtSearch" runat="server" CssClass="form-control" MaxLength="100"
                            placeholder="Tên khóa học hoặc giảng viên" />
                    </div>
                    <div class="mb-3">
                        <label class="form-label fw-semibold" for="<%= ddlCategory.ClientID %>">Danh mục</label>
                        <asp:DropDownList ID="ddlCategory" runat="server" CssClass="form-select" />
                    </div>
                    <div class="mb-3">
                        <label class="form-label fw-semibold" for="<%= ddlLevel.ClientID %>">Trình độ</label>
                        <asp:DropDownList ID="ddlLevel" runat="server" CssClass="form-select" />
                    </div>
                    <div class="mb-3">
                        <label class="form-label fw-semibold" for="<%= ddlSort.ClientID %>">Sắp xếp</label>
                        <asp:DropDownList ID="ddlSort" runat="server" CssClass="form-select" />
                    </div>
                    <asp:Button ID="btnFilter" runat="server" Text="Áp dụng" CssClass="btn btn-primary w-100 mb-2" OnClick="btnFilter_Click" />
                    <a href="~/Pages/Courses.aspx" runat="server" class="btn btn-outline-secondary w-100">Xóa bộ lọc</a>
                </asp:Panel>
            </div>

            <!-- Kết quả -->
            <div class="col-lg-9">
                <p class="text-muted"><asp:Label ID="lblResult" runat="server" /></p>
                <edu:CourseGrid ID="cgCourses" runat="server" />

                <nav class="mt-4" aria-label="Phân trang">
                    <ul class="pagination justify-content-center">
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
        </div>
    </div>
</asp:Content>
