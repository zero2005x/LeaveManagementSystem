<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="Login.aspx.vb" Inherits="LeaveManagementSystem.Login" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>登入 - 電力公司請假管理系統</title>
    <style>
        body { font-family: "Microsoft JhengHei", Arial, sans-serif; background: #0d3b66; display: flex; align-items: center; justify-content: center; height: 100vh; margin: 0; }
        .login-box { background: #fff; padding: 32px 36px; border-radius: 8px; width: 320px; box-shadow: 0 4px 16px rgba(0,0,0,.3); }
        .login-box h1 { font-size: 18px; margin: 0 0 20px; color: #0d3b66; text-align: center; }
        .field { margin-bottom: 14px; }
        .field label { display: block; font-size: 13px; margin-bottom: 4px; color: #444; }
        .field input { width: 100%; box-sizing: border-box; padding: 8px; border: 1px solid #ccc; border-radius: 4px; font-size: 14px; }
        .btn-login { width: 100%; padding: 10px; background: #0d3b66; color: #fff; border: none; border-radius: 4px; font-size: 14px; cursor: pointer; margin-top: 6px; }
        .msg-error { color: #b33951; font-size: 13px; margin-bottom: 10px; text-align: center; }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="login-box">
            <h1>電力公司請假管理系統</h1>
            <asp:Label ID="lblError" runat="server" CssClass="msg-error" Visible="false" />
            <div class="field">
                <label for="txtAccount">帳號</label>
                <asp:TextBox ID="txtAccount" runat="server" MaxLength="20" />
            </div>
            <div class="field">
                <label for="txtPWD">密碼</label>
                <asp:TextBox ID="txtPWD" runat="server" TextMode="Password" />
            </div>
            <asp:Button ID="btnLogin" runat="server" Text="登入" CssClass="btn-login" />
        </div>
    </form>
</body>
</html>
