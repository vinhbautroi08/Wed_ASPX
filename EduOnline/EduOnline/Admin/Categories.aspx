<%@ Page Title="Danh mục khóa học - Quản trị" Language="C#" MasterPageFile="~/AdminMaster.master" AutoEventWireup="true" CodeBehind="Categories.aspx.cs" Inherits="EduOnline.Admin.Categories" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <h1 class="h3 mb-4">Danh mục khóa học</h1>

    <asp:Panel ID="pnlMessage" runat="server" Visible="false" CssClass="alert alert-success">
        <asp:Label ID="lblMessage" runat="server" />
    </asp:Panel>

    <div class="row g-4">
        <!-- Form thêm / sửa -->
        <div class="col-lg-4">
            <div class="edu-card p-4">
                <h2 class="h5 mb-3"><asp:Label ID="lblFormTitle" runat="server" Text="Thêm danh mục" /></h2>
                <asp:HiddenField ID="hfId" runat="server" Value="0" />
                <div class="mb-3">
                    <label class="form-label" for="<%= txtName.ClientID %>">Tên danh mục</label>
                    <asp:TextBox ID="txtName" runat="server" CssClass="form-control" MaxLength="100" />
                    <asp:RequiredFieldValidator runat="server" ControlToValidate="txtName" Display="Dynamic"
                        ValidationGroup="Cat" CssClass="text-danger small" ErrorMessage="Vui lòng nhập tên danh mục." />
                </div>
                <div class="mb-3">
                    <label class="form-label" for="<%= txtDesc.ClientID %>">Mô tả</label>
                    <asp:TextBox ID="txtDesc" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="3" MaxLength="500" />
                </div>
                <asp:Button ID="btnSave" runat="server" Text="Lưu" CssClass="btn btn-primary" ValidationGroup="Cat" OnClick="btnSave_Click" />
                <asp:Button ID="btnCancel" runat="server" Text="Hủy" CssClass="btn btn-outline-secondary" Visible="false"
                    CausesValidation="false" OnClick="btnCancel_Click" />
            </div>
        </div>

        <!-- Danh sách -->
        <div class="col-lg-8">
            <div class="edu-card p-3">
                <div class="table-responsive">
                    <table class="table table-edu align-middle mb-0">
                        <thead>
                            <tr><th>Tên danh mục</th><th>Khóa học</th><th>Trạng thái</th><th class="text-end">Thao tác</th></tr>
                        </thead>
                        <tbody>
                            <asp:Repeater ID="rptCategories" runat="server" OnItemCommand="rptCategories_ItemCommand">
                                <ItemTemplate>
                                    <tr>
                                        <td>
                                            <div class="fw-semibold"><%#: Eval("CategoryName") %></div>
                                            <div class="small text-muted"><%#: Eval("Description") %></div>
                                        </td>
                                        <td><%# Eval("PublishedCount") %> / <%# Eval("CourseCount") %></td>
                                        <td>
                                            <span class='badge <%# (bool)Eval("Status") ? "bg-success" : "bg-secondary" %>'>
                                                <%# (bool)Eval("Status") ? "Đang hiển thị" : "Đã ẩn" %>
                                            </span>
                                        </td>
                                        <td class="text-end text-nowrap">
                                            <asp:LinkButton runat="server" CommandName="edit" CommandArgument='<%# Eval("CategoryID") %>'
                                                CssClass="btn btn-sm btn-outline-primary" CausesValidation="false">Sửa</asp:LinkButton>
                                            <asp:LinkButton runat="server" CommandName="hide" CommandArgument='<%# Eval("CategoryID") %>'
                                                Visible='<%# (bool)Eval("Status") %>'
                                                CssClass="btn btn-sm btn-outline-secondary" CausesValidation="false">Ẩn</asp:LinkButton>
                                            <asp:LinkButton runat="server" CommandName="show" CommandArgument='<%# Eval("CategoryID") %>'
                                                Visible='<%# !(bool)Eval("Status") %>'
                                                CssClass="btn btn-sm btn-outline-success" CausesValidation="false">Hiện</asp:LinkButton>
                                            <asp:LinkButton runat="server" CommandName="delete" CommandArgument='<%# Eval("CategoryID") %>'
                                                CssClass="btn btn-sm btn-outline-danger" CausesValidation="false"
                                                OnClientClick="return confirm('Xóa danh mục này?');">Xóa</asp:LinkButton>
                                        </td>
                                    </tr>
                                </ItemTemplate>
                            </asp:Repeater>
                        </tbody>
                    </table>
                </div>
                <div class="small text-muted mt-2">Cột "Khóa học": đã xuất bản / tổng số.</div>
            </div>
        </div>
    </div>
</asp:Content>
