<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Profile.aspx.cs" Inherits="EduOnline.Pages.Profile" %>

<!DOCTYPE html>
<html lang="vi">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Hồ sơ cá nhân - EduOnline</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css" rel="stylesheet" />
    <link href="~/Content/css/site.css" rel="stylesheet" />
</head>
<body>
    <form id="form1" runat="server">
        <div class="container py-5" style="max-width:720px;">
            <div class="d-flex justify-content-between align-items-center mb-4">
                <h1 class="h3 edu-brand mb-0">Hồ sơ cá nhân</h1>
                <asp:HyperLink ID="hlHome" runat="server" CssClass="btn btn-outline-secondary btn-sm" Text="← Về trang của tôi" />
            </div>

            <asp:Panel ID="pnlMessage" runat="server" Visible="false" CssClass="alert alert-success">
                <asp:Label ID="lblMessage" runat="server" />
            </asp:Panel>

            <!-- Thông tin cá nhân -->
            <div class="edu-card p-4 mb-4">
                <h2 class="h5 mb-3">Thông tin tài khoản</h2>
                <div class="row mb-2">
                    <div class="col-sm-3 text-muted">Email</div>
                    <div class="col-sm-9"><asp:Label ID="lblEmail" runat="server" /></div>
                </div>
                <div class="row mb-3">
                    <div class="col-sm-3 text-muted">Vai trò</div>
                    <div class="col-sm-9"><asp:Label ID="lblRole" runat="server" /></div>
                </div>
                <div class="mb-3">
                    <label class="form-label" for="txtFullName">Họ và tên</label>
                    <asp:TextBox ID="txtFullName" runat="server" CssClass="form-control" MaxLength="100" />
                    <asp:RequiredFieldValidator runat="server" ControlToValidate="txtFullName" Display="Dynamic"
                        ValidationGroup="Info" CssClass="text-danger small" ErrorMessage="Vui lòng nhập họ tên." />
                </div>
                <div class="mb-3">
                    <label class="form-label" for="txtPhone">Số điện thoại</label>
                    <asp:TextBox ID="txtPhone" runat="server" CssClass="form-control" MaxLength="15" />
                </div>
                <asp:Button ID="btnSaveInfo" runat="server" Text="Lưu thay đổi" CssClass="btn btn-primary"
                    ValidationGroup="Info" OnClick="btnSaveInfo_Click" />
            </div>

            <!-- Đổi mật khẩu -->
            <div class="edu-card p-4">
                <h2 class="h5 mb-3">Đổi mật khẩu</h2>
                <div class="mb-3">
                    <label class="form-label" for="txtOldPassword">Mật khẩu hiện tại</label>
                    <asp:TextBox ID="txtOldPassword" runat="server" CssClass="form-control" TextMode="Password" MaxLength="100" />
                    <asp:RequiredFieldValidator runat="server" ControlToValidate="txtOldPassword" Display="Dynamic"
                        ValidationGroup="Pwd" CssClass="text-danger small" ErrorMessage="Vui lòng nhập mật khẩu hiện tại." />
                </div>
                <div class="mb-3">
                    <label class="form-label" for="txtNewPassword">Mật khẩu mới</label>
                    <asp:TextBox ID="txtNewPassword" runat="server" CssClass="form-control" TextMode="Password" MaxLength="100" />
                    <div class="form-text">Ít nhất 8 ký tự, gồm chữ cái và chữ số.</div>
                    <asp:RequiredFieldValidator runat="server" ControlToValidate="txtNewPassword" Display="Dynamic"
                        ValidationGroup="Pwd" CssClass="text-danger small" ErrorMessage="Vui lòng nhập mật khẩu mới." />
                </div>
                <div class="mb-3">
                    <label class="form-label" for="txtConfirmPassword">Nhập lại mật khẩu mới</label>
                    <asp:TextBox ID="txtConfirmPassword" runat="server" CssClass="form-control" TextMode="Password" MaxLength="100" />
                    <asp:CompareValidator runat="server" ControlToValidate="txtConfirmPassword" ControlToCompare="txtNewPassword"
                        Display="Dynamic" ValidationGroup="Pwd" CssClass="text-danger small"
                        ErrorMessage="Mật khẩu xác nhận không khớp." />
                </div>
                <asp:Button ID="btnChangePassword" runat="server" Text="Đổi mật khẩu" CssClass="btn btn-primary"
                    ValidationGroup="Pwd" OnClick="btnChangePassword_Click" />
            </div>
        </div>
    </form>
</body>
</html>