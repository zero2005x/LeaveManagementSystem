<%@ Page Language="vb" AutoEventWireup="false" MasterPageFile="~/SiteMaster.master" CodeBehind="Dashboard.aspx.vb" Inherits="LeaveManagementSystem.Employee_Dashboard" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="card">
        <h2>我的請假額度（<asp:Label ID="lblYear" runat="server" />）</h2>
        <asp:GridView ID="gvQuota" runat="server" AutoGenerateColumns="false" CssClass="table">
            <Columns>
                <asp:BoundField DataField="LeaveName" HeaderText="假別" />
                <asp:BoundField DataField="EntitledHours" HeaderText="應給額度(小時)" />
                <asp:BoundField DataField="UsedHours" HeaderText="已使用(小時)" />
                <asp:BoundField DataField="PendingHours" HeaderText="簽核中(小時)" />
                <asp:BoundField DataField="AvailableHours" HeaderText="可用(小時)" />
            </Columns>
        </asp:GridView>
    </div>

    <div class="card">
        <h2>最近的請假紀錄</h2>
        <asp:GridView ID="gvRecent" runat="server" AutoGenerateColumns="false" CssClass="table">
            <Columns>
                <asp:BoundField DataField="RequestNo" HeaderText="單號" />
                <asp:BoundField DataField="LeaveName" HeaderText="假別" />
                <asp:BoundField DataField="StartDatetime" HeaderText="起" DataFormatString="{0:yyyy/MM/dd}" />
                <asp:BoundField DataField="EndDatetime" HeaderText="迄" DataFormatString="{0:yyyy/MM/dd}" />
                <asp:BoundField DataField="TotalHours" HeaderText="時數" />
                <asp:BoundField DataField="ApprovalStatus" HeaderText="狀態" />
            </Columns>
        </asp:GridView>
    </div>
</asp:Content>
