<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="EduOnline.Pages.Login" %>

<!DOCTYPE html>
<html lang="vi">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Đăng nhập - EduOnline</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css" rel="stylesheet" />
    <link href="~/Content/css/site.css" rel="stylesheet" />
    <link href="~/Content/css/auth.css" rel="stylesheet" />
</head>
<body class="auth-page">
    <form id="form1" runat="server">
        <div class="auth-layout">

            <!-- Bên trái: giới thiệu -->
            <section class="auth-hero">
                <a class="auth-brand" href="~/Pages/Home.aspx" runat="server">EduOnline</a>
                <h1>Nền tảng học trực tuyến<br />hoàn toàn miễn phí<br /><span class="hl">dành cho sinh viên</span></h1>
                <ul class="auth-points">
                    <li>Học qua video bài giảng mọi lúc, mọi nơi</li>
                    <li>Làm bài kiểm tra và nhận điểm ngay</li>
                    <li>Theo dõi tiến độ học tập của chính bạn</li>
                    <li>Nộp bài tập và nhận nhận xét từ giảng viên</li>
                </ul>
            </section>

            <!-- Bên phải: thẻ đăng nhập -->
            <div class="auth-card-wrap">
                <div class="auth-card">
                    <h2>Học tập không giới hạn – Kiến thức trong tầm tay cùng EduOnline</h2>

                    <asp:Panel ID="pnlMessage" runat="server" Visible="false" CssClass="alert alert-danger">
                        <asp:Label ID="lblMessage" runat="server" />
                    </asp:Panel>

                    <div class="auth-field">
                        <asp:TextBox ID="txtEmail" runat="server" CssClass="auth-input" TextMode="Email" MaxLength="150"
                            placeholder="Email*" autocomplete="username" aria-label="Email" />
                        <asp:RequiredFieldValidator runat="server" ControlToValidate="txtEmail" Display="Dynamic"
                            CssClass="auth-error" ErrorMessage="Vui lòng nhập email." />
                    </div>

                    <div class="auth-field">
                        <asp:TextBox ID="txtPassword" runat="server" CssClass="auth-input" TextMode="Password" MaxLength="100"
                            placeholder="Mật khẩu*" autocomplete="current-password" aria-label="Mật khẩu" Style="padding-right:52px;" />
                        <button type="button" class="toggle-eye" id="btnEye" aria-label="Hiện hoặc ẩn mật khẩu" title="Hiện / ẩn mật khẩu">
                            <svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2"
                                 stroke-linecap="round" stroke-linejoin="round" aria-hidden="true">
                                <path d="M1 12s4-8 11-8 11 8 11 8-4 8-11 8-11-8-11-8z"></path>
                                <circle cx="12" cy="12" r="3"></circle>
                            </svg>
                        </button>
                        <asp:RequiredFieldValidator runat="server" ControlToValidate="txtPassword" Display="Dynamic"
                            CssClass="auth-error" ErrorMessage="Vui lòng nhập mật khẩu." />
                    </div>

                    <asp:Button ID="btnLogin" runat="server" Text="Đăng nhập" CssClass="auth-btn" OnClick="btnLogin_Click" />

                    <p class="auth-foot">Nếu bạn chưa có tài khoản, vui lòng
                        <a href="~/Pages/Register.aspx" runat="server">Đăng ký</a></p>
                </div>
            </div>
        </div>
    </form>

    <script>
        // Hiện / ẩn mật khẩu
        (function () {
            var input = document.getElementById('<%= txtPassword.ClientID %>');
            var btn = document.getElementById('btnEye');
            if (!input || !btn) return;
            btn.addEventListener('click', function () {
                input.type = input.type === 'password' ? 'text' : 'password';
                input.focus();
            });
        })();
    </script>
</body>
</html>
