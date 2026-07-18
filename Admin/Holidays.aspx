<%@ Page Language="vb" AutoEventWireup="false" MasterPageFile="~/SiteMaster.master" CodeBehind="Holidays.aspx.vb" Inherits="LeaveManagementSystem.Admin_Holidays" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="card" style="max-width:480px;">
        <h2>新增假日</h2>
        <asp:Label ID="lblMsg" runat="server" Visible="false" />
        <table>
            <tr><td>日期</td><td><asp:TextBox ID="txtDate" runat="server" TextMode="Date" /></td></tr>
            <tr><td>說明</td><td><asp:TextBox ID="txtDesc" runat="server" MaxLength="50" /></td></tr>
        </table>
        <br />
        <asp:Button ID="btnAdd" runat="server" Text="新增" CssClass="btn" />
    </div>

    <div class="card">
        <h2>假日列表</h2>
        <asp:GridView ID="gvHolidays" runat="server" AutoGenerateColumns="false" CssClass="table"
            DataKeyNames="holiday_date" OnRowCommand="gvHolidays_RowCommand">
            <Columns>
                <asp:BoundField DataField="holiday_date" HeaderText="日期" DataFormatString="{0:yyyy/MM/dd}" />
                <asp:BoundField DataField="holiday_name" HeaderText="說明" />
                <asp:BoundField DataField="day_type" HeaderText="類型" />
                <asp:TemplateField HeaderText="操作">
                    <ItemTemplate>
                        <asp:Button runat="server" Text="刪除" CommandName="DeleteHoliday" CommandArgument='<%# Eval("holiday_date", "{0:yyyy-MM-dd}") %>' CssClass="btn btn-reject" />
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>
</asp:Content>
