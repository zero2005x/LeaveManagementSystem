<%@ Page Language="vb" AutoEventWireup="false" MasterPageFile="~/SiteMaster.master" CodeBehind="Dashboard.aspx.vb" Inherits="LeaveManagementSystem.Admin_Dashboard" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="card">
        <h2>系統概況</h2>
        <table>
            <tr><td>員工人數</td><td><asp:Label ID="lblEmpCount" runat="server" /></td></tr>
            <tr><td>部門數</td><td><asp:Label ID="lblDeptCount" runat="server" /></td></tr>
            <tr><td>已設定簽核流程數</td><td><asp:Label ID="lblFlowCount" runat="server" /></td></tr>
        </table>
    </div>
</asp:Content>
