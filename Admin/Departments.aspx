<%@ Page Language="vb" AutoEventWireup="false" MasterPageFile="~/SiteMaster.master" CodeBehind="Departments.aspx.vb" Inherits="LeaveManagementSystem.Admin_Departments" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="card" style="max-width:480px;">
        <h2>新增部門</h2>
        <asp:Label ID="lblMsg" runat="server" Visible="false" />
        <table>
            <tr><td>部門代碼</td><td><asp:TextBox ID="txtDeptCode" runat="server" MaxLength="20" /></td></tr>
            <tr><td>部門名稱</td><td><asp:TextBox ID="txtDeptName" runat="server" MaxLength="100" /></td></tr>
        </table>
        <br />
        <asp:Button ID="btnAdd" runat="server" Text="新增" CssClass="btn" />
    </div>

    <div class="card">
        <h2>部門列表</h2>
        <asp:GridView ID="gvDepts" runat="server" AutoGenerateColumns="false" CssClass="table"
            DataKeyNames="DeptId" OnRowCommand="gvDepts_RowCommand">
            <Columns>
                <asp:BoundField DataField="DeptCode" HeaderText="代碼" />
                <asp:BoundField DataField="DeptName" HeaderText="部門名稱" />
                <asp:TemplateField HeaderText="主管">
                    <ItemTemplate>
                        <asp:DropDownList runat="server" ID="ddlManager" DataTextField="FullName" DataValueField="EmpId" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="操作">
                    <ItemTemplate>
                        <asp:Button runat="server" Text="設定主管" CommandName="SetManager" CommandArgument='<%# Eval("DeptId") %>' CssClass="btn" />
                        <asp:Button runat="server" Text="刪除" CommandName="DeleteDept" CommandArgument='<%# Eval("DeptId") %>' CssClass="btn btn-reject" />
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>
</asp:Content>
