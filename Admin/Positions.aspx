<%@ Page Language="vb" AutoEventWireup="false" MasterPageFile="~/SiteMaster.master" CodeBehind="Positions.aspx.vb" Inherits="LeaveManagementSystem.Admin_Positions" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="card" style="max-width:480px;">
        <h2>新增職位</h2>
        <asp:Label ID="lblMsg" runat="server" Visible="false" />
        <table>
            <tr><td>職位代碼</td><td><asp:TextBox ID="txtCode" runat="server" MaxLength="20" /></td></tr>
            <tr><td>職位名稱</td><td><asp:TextBox ID="txtName" runat="server" MaxLength="100" /></td></tr>
            <tr><td>職級（數字越大越高，供簽核層級判斷）</td><td><asp:TextBox ID="txtLevel" runat="server" TextMode="Number" /></td></tr>
        </table>
        <br />
        <asp:Button ID="btnAdd" runat="server" Text="新增" CssClass="btn" />
    </div>

    <div class="card">
        <h2>職位列表</h2>
        <asp:GridView ID="gvPositions" runat="server" AutoGenerateColumns="false" CssClass="table"
            DataKeyNames="PositionId" OnRowCommand="gvPositions_RowCommand">
            <Columns>
                <asp:BoundField DataField="PositionCode" HeaderText="代碼" />
                <asp:BoundField DataField="PositionName" HeaderText="職位名稱" />
                <asp:BoundField DataField="PositionLevel" HeaderText="職級" />
                <asp:TemplateField HeaderText="操作">
                    <ItemTemplate>
                        <asp:Button runat="server" Text="刪除" CommandName="DeletePosition" CommandArgument='<%# Eval("PositionId") %>' CssClass="btn btn-reject" />
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>
</asp:Content>
