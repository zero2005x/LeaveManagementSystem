<%@ Page Language="vb" AutoEventWireup="false" MasterPageFile="~/SiteMaster.master" CodeBehind="Dashboard.aspx.vb" Inherits="LeaveManagementSystem.Manager_Dashboard" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="card">
        <h2>待簽核請假</h2>
        <p>目前有 <strong><asp:Label ID="lblCount" runat="server" /></strong> 件待您簽核的申請。</p>
        <a class="btn" href="~/Manager/ApproveList.aspx" runat="server">前往簽核</a>
    </div>
</asp:Content>
