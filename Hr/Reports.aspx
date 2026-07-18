<%@ Page Language="vb" AutoEventWireup="false" MasterPageFile="~/SiteMaster.master" CodeBehind="Reports.aspx.vb" Inherits="LeaveManagementSystem.Hr_Reports" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="card" style="max-width:520px;">
        <h2>請假報表</h2>
        <table>
            <tr><td>起始日期</td><td><asp:TextBox ID="txtStart" runat="server" TextMode="Date" /></td></tr>
            <tr><td>結束日期</td><td><asp:TextBox ID="txtEnd" runat="server" TextMode="Date" /></td></tr>
            <tr><td>部門</td><td><asp:DropDownList ID="ddlDept" runat="server" DataTextField="DeptName" DataValueField="DeptId" /></td></tr>
        </table>
        <br />
        <asp:Button ID="btnPreview" runat="server" Text="預覽" CssClass="btn" />
        <asp:Button ID="btnExport" runat="server" Text="匯出 CSV" CssClass="btn" CausesValidation="false" />
    </div>

    <div class="card">
        <h2>預覽（僅顯示已核准的請假）</h2>
        <asp:GridView ID="gvReport" runat="server" AutoGenerateColumns="false" CssClass="table">
            <Columns>
                <asp:BoundField DataField="RequestNo" HeaderText="單號" />
                <asp:BoundField DataField="EmployeeName" HeaderText="姓名" />
                <asp:BoundField DataField="DeptName" HeaderText="部門" />
                <asp:BoundField DataField="LeaveName" HeaderText="假別" />
                <asp:BoundField DataField="StartDatetime" HeaderText="起" DataFormatString="{0:yyyy/MM/dd}" />
                <asp:BoundField DataField="EndDatetime" HeaderText="迄" DataFormatString="{0:yyyy/MM/dd}" />
                <asp:BoundField DataField="TotalHours" HeaderText="時數" />
            </Columns>
        </asp:GridView>
    </div>
</asp:Content>
