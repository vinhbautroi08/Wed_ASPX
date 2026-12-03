<%@ Page Language="C#" %>
<!DOCTYPE html>
<html lang="vi">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Không có quyền truy cập - EduOnline</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css" rel="stylesheet" />
    <link href="~/Content/css/site.css" rel="stylesheet" />
</head>
<body>
    <form id="form1" runat="server">
        <div class="auth-wrap">
            <div class="edu-card p-5 text-center" style="max-width:480px;">
                <h1 class="h2 text-danger">Không có quyền truy cập</h1>
                <p class="text-muted">Tài khoản của bạn không được phép xem trang này.</p>
                <a href="~/Pages/Login.aspx" runat="server" class="btn btn-primary">Quay về trang của tôi</a>
            </div>
        </div>
    </form>
</body>
</html>