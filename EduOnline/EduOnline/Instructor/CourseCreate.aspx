<%@ Page Title="Tạo / sửa khóa học - Giảng viên" Language="C#" MasterPageFile="~/InstructorMaster.master" AutoEventWireup="true" CodeBehind="CourseCreate.aspx.cs" Inherits="EduOnline.Instructor.CourseCreate" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="d-flex justify-content-between align-items-center mb-4">
        <h1 class="h3 mb-0"><asp:Label ID="lblTitle" runat="server" Text="Tạo khóa học mới" /></h1>
        <a href="~/Instructor/MyCourses.aspx" runat="server" class="btn btn-outline-secondary">← Quay lại</a>
    </div>

    <asp:Panel ID="pnlMessage" runat="server" Visible="false" CssClass="alert alert-danger">
        <asp:Label ID="lblMessage" runat="server" />
    </asp:Panel>

    <div class="edu-card p-4" style="max-width:820px;">
        <div class="mb-3">
            <label class="form-label fw-semibold" for="<%= txtName.ClientID %>">Tên khóa học</label>
            <asp:TextBox ID="txtName" runat="server" CssClass="form-control" MaxLength="200" />
            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtName" Display="Dynamic"
                CssClass="text-danger small" ErrorMessage="Vui lòng nhập tên khóa học." />
        </div>

        <div class="row g-3 mb-3">
            <div class="col-md-6">
                <label class="form-label fw-semibold" for="<%= ddlCategory.ClientID %>">Danh mục</label>
                <asp:DropDownList ID="ddlCategory" runat="server" CssClass="form-select" />
            </div>
            <div class="col-md-6">
                <label class="form-label fw-semibold" for="<%= ddlLevel.ClientID %>">Trình độ</label>
                <asp:DropDownList ID="ddlLevel" runat="server" CssClass="form-select" />
            </div>
        </div>

        <div class="mb-3">
            <label class="form-label fw-semibold" for="<%= txtDescription.ClientID %>">Mô tả khóa học</label>
            <asp:TextBox ID="txtDescription" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="7" MaxLength="5000" />
            <div class="form-text">Từ 20 đến 5000 ký tự.</div>
            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtDescription" Display="Dynamic"
                CssClass="text-danger small" ErrorMessage="Vui lòng nhập mô tả khóa học." />
        </div>

        <div class="mb-4">
            <label class="form-label fw-semibold" for="<%= fuThumbnail.ClientID %>">Ảnh đại diện (thumbnail)</label>
            <div class="mb-2">
                <asp:Image ID="imgThumb" runat="server" CssClass="course-thumb rounded-3" Style="max-width:280px;" Visible="false" AlternateText="" />
            </div>
            <asp:FileUpload ID="fuThumbnail" runat="server" CssClass="form-control" accept=".jpg,.jpeg,.png,.webp" />
            <div class="form-text">JPG, PNG hoặc WEBP, tối đa 2 MB. Bỏ trống nếu không muốn thay đổi.</div>
        </div>

        <asp:Button ID="btnSaveDraft" runat="server" Text="Lưu bản nháp" CssClass="btn btn-primary" OnClick="btnSaveDraft_Click" />
        <asp:Button ID="btnSubmit" runat="server" Text="Lưu và gửi duyệt" CssClass="btn btn-success" OnClick="btnSubmit_Click" />
    </div>
</asp:Content>
