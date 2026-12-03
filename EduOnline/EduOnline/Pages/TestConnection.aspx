<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="TestConnection.aspx.cs" Inherits="EduOnline.Pages.TestConnection" %>

<!DOCTYPE html>
<html lang="vi">
<head runat="server">
    <meta charset="utf-8" />
    <title>Kiểm tra kết nối - EduOnline</title>
    <style>
        body { font-family: Segoe UI, Arial, sans-serif; background: #F8FAFC; color: #1E293B; margin: 0; }
        .box { max-width: 720px; margin: 60px auto; background: #fff; padding: 32px;
               border-radius: 12px; box-shadow: 0 2px 12px rgba(15,23,42,.08); }
        h1 { color: #2563EB; margin-top: 0; }
        .ok  { color: #16A34A; font-weight: 600; }
        .err { color: #DC2626; font-weight: 600; }
        .btn { background: #2563EB; color: #fff; border: 0; padding: 10px 20px;
               border-radius: 8px; cursor: pointer; font-size: 15px; }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="box">
            <h1>EduOnline – Kiểm tra kết nối CSDL</h1>
            <p><asp:Label ID="lblStatus" runat="server" /></p>
            <asp:Button ID="btnTest" runat="server" Text="Kiểm tra lại" CssClass="btn" OnClick="btnTest_Click" />
        </div>
    </form>
</body>
</html>