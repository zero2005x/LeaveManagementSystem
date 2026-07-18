<%@ Page Language="vb" AutoEventWireup="false" MasterPageFile="~/SiteMaster.master" CodeBehind="NewRequest.aspx.vb" Inherits="LeaveManagementSystem.Employee_NewRequest" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="card" style="max-width:480px;">
        <h2>申請請假</h2>
        <asp:Label ID="lblMsg" runat="server" Visible="false" />
        <table>
            <tr><td>假別</td><td><asp:DropDownList ID="ddlType" runat="server" DataTextField="LeaveName" DataValueField="LeaveTypeId" /></td></tr>
            <tr><td>起始日期</td><td><asp:TextBox ID="txtStart" runat="server" TextMode="Date" /></td></tr>
            <tr><td>結束日期</td><td><asp:TextBox ID="txtEnd" runat="server" TextMode="Date" /></td></tr>
            <tr><td>事由</td><td><asp:TextBox ID="txtReason" runat="server" TextMode="MultiLine" Rows="4" Columns="30" /></td></tr>
        </table>
        <br />
        <asp:Button ID="btnSubmit" runat="server" Text="送出申請" CssClass="btn" />
    </div>
</asp:Content>
