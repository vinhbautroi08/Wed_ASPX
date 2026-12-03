<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Register.aspx.cs" Inherits="EduOnline.Pages.Register" %>

<!DOCTYPE html>
<html lang="vi">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Đăng ký - EduOnline</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css" rel="stylesheet" />
    <link href="~/Content/css/site.css" rel="stylesheet" />
</head>
<body>
    <form id="form1" runat="server">
        <div class="auth-wrap">
            <div class="edu-card p-4 p-md-5" style="width:100%;max-width:480px;">
                <h1 class="h3 edu-brand mb-1">Tạo tài khoản học viên</h1>
                <p class="text-muted mb-4">Tất cả khóa học trên EduOnline đều miễn phí.</p>

                <asp:Panel ID="pnlMessage" runat="server" Visible="false" CssClass="alert alert-danger">
                    <asp:Label ID="lblMessage" runat="server" />
                </asp:Panel>

                <div class="mb-3">
                    <label class="form-label" for="txtFullName">Họ và tên</label>
                    <asp:TextBox ID="txtFullName" runat="server" CssClass="form-control" MaxLength="100" />
                    <asp:RequiredFieldValidator runat="server" ControlToValidate="txtFullName" Display="Dynamic"
                        CssClass="text-danger small" ErrorMessage="Vui lòng nhập họ tên." />
                </div>
                <div class="mb-3">
                    <label class="form-label" for="txtEmail">Email</label>
                    <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" TextMode="Email" MaxLength="150" />
                    <asp:RequiredFieldValidator runat="server" ControlToValidate="txtEmail" Display="Dynamic"
                        CssClass="text-danger small" ErrorMessage="Vui lòng nhập email." />
                    <asp:RegularExpressionValidator runat="server" ControlToValidate="txtEmail" Display="Dynamic"
                        CssClass="text-danger small" ErrorMessage="Email không hợp lệ."
                        ValidationExpression="^[A-Za-z0-9._%+\-]+@[A-Za-z0-9.\-]+\.[A-Za-z]{2,}$" />
                </div>
                <div class="mb-3">
                    <label class="form-label" for="txtPhone">Số điện thoại (không bắt buộc)</label>
                    <asp:TextBox ID="txtPhone" runat="server" CssClass="form-control" MaxLength="15" />
                </div>
                <div class="mb-3">
                    <label class="form-label" for="txtPassword">Mật khẩu</label>
                    <asp:TextBox ID="txtPassword" runat="server" CssClass="form-control" TextMode="Password" MaxLength="100" />
                    <div class="form-text">Ít nhất 8 ký tự, gồm chữ cái và chữ số.</div>
                    <asp:RequiredFieldValidator runat="server" ControlToValidate="txtPassword" Display="Dynamic"
                        CssClass="text-danger small" ErrorMessage="Vui lòng nhập mật khẩu." />
                </div>
                <div class="mb-3">
                    <label class="form-label" for="txtConfirm">Nhập lại mật khẩu</label>
                    <asp:TextBox ID="txtConfirm" runat="server" CssClass="form-control" TextMode="Password" MaxLength="100" />
                    <asp:CompareValidator runat="server" ControlToValidate="txtConfirm" ControlToCompare="txtPassword"
                        Display="Dynamic" CssClass="text-danger small" ErrorMessage="Mật khẩu xác nhận không khớp." />
                </div>

                <asp:Button ID="btnRegister" runat="server" Text="Đăng ký" CssClass="btn btn-primary w-100"
                    OnClick="btnRegister_Click" />

                <p class="text-center mt-3 mb-0">Đã có tài khoản?
                    <a href="~/Pages/Login.aspx" runat="server">Đăng nhập</a></p>
            </div>
        </div>
    </form>
</body>
</html>