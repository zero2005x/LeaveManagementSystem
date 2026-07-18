<%@ Page Language="vb" AutoEventWireup="false" MasterPageFile="~/SiteMaster.master" CodeBehind="Calendar.aspx.vb" Inherits="LeaveManagementSystem.Hr_Calendar" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="card" style="max-width:520px;">
        <h2>請假月曆查詢</h2>
        <table>
            <tr><td>起始日期</td><td><asp:TextBox ID="txtStart" runat="server" TextMode="Date" /></td></tr>
            <tr><td>結束日期</td><td><asp:TextBox ID="txtEnd" runat="server" TextMode="Date" /></td></tr>
            <tr><td>部門</td><td><asp:DropDownList ID="ddlDept" runat="server" DataTextField="DeptName" DataValueField="DeptId" /></td></tr>
        </table>
        <br />
        <asp:Button ID="btnQuery" runat="server" Text="查詢" CssClass="btn" />
    </div>

    <div class="card">
        <h2>已核准之請假（依日期排序）</h2>
        <asp:GridView ID="gvCalendar" runat="server" AutoGenerateColumns="false" CssClass="table">
            <Columns>
                <asp:BoundField DataField="EmployeeName" HeaderText="員工" />
                <asp:BoundField DataField="DeptName" HeaderText="部門" />
                <asp:BoundField DataField="LeaveName" HeaderText="假別" />
                <asp:BoundField DataField="StartDatetime" HeaderText="起" DataFormatString="{0:yyyy/MM/dd}" />
                <asp:BoundField DataField="EndDatetime" HeaderText="迄" DataFormatString="{0:yyyy/MM/dd}" />
                <asp:BoundField DataField="TotalHours" HeaderText="時數" />
            </Columns>
        </asp:GridView>
    </div>
</asp:Content>
