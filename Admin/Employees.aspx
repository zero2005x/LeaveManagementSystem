<%@ Page Language="vb" AutoEventWireup="false" MasterPageFile="~/SiteMaster.master" CodeBehind="Employees.aspx.vb" Inherits="LeaveManagementSystem.Admin_Employees" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="card" style="max-width:640px;">
        <h2><asp:Label ID="lblFormTitle" runat="server" Text="新增員工" /></h2>
        <asp:Label ID="lblMsg" runat="server" Visible="false" />
        <asp:HiddenField ID="hidMode" runat="server" Value="Add" />
        <table>
            <tr><td>員工編號</td><td><asp:TextBox ID="txtEmpNo" runat="server" MaxLength="20" /></td></tr>
            <tr id="rowAccount" runat="server"><td>帳號</td><td><asp:TextBox ID="txtAccount" runat="server" MaxLength="50" /></td></tr>
            <tr><td>姓名</td><td><asp:TextBox ID="txtName" runat="server" MaxLength="50" /></td></tr>
            <tr><td>性別</td><td>
                <asp:DropDownList ID="ddlGender" runat="server">
                    <asp:ListItem Text="男" Value="M" />
                    <asp:ListItem Text="女" Value="F" />
                    <asp:ListItem Text="其他" Value="other" />
                </asp:DropDownList>
            </td></tr>
            <tr><td>到職日</td><td><asp:TextBox ID="txtHireDate" runat="server" TextMode="Date" /></td></tr>
            <tr><td>部門</td><td><asp:DropDownList ID="ddlDept" runat="server" DataTextField="DeptName" DataValueField="DeptId" /></td></tr>
            <tr><td>職位</td><td><asp:DropDownList ID="ddlPosition" runat="server" DataTextField="PositionName" DataValueField="PositionId" /></td></tr>
            <tr><td>直屬主管</td><td><asp:DropDownList ID="ddlManager" runat="server" DataTextField="FullName" DataValueField="EmpId" /></td></tr>
            <tr><td>角色</td><td>
                <asp:DropDownList ID="ddlRole" runat="server">
                    <asp:ListItem Text="Employee" Value="employee" />
                    <asp:ListItem Text="Manager" Value="manager" />
                    <asp:ListItem Text="HR" Value="hr" />
                    <asp:ListItem Text="Admin" Value="admin" />
                </asp:DropDownList>
            </td></tr>
            <tr><td>Email</td><td><asp:TextBox ID="txtEmail" runat="server" MaxLength="100" /></td></tr>
            <tr><td>在職狀態</td><td>
                <asp:DropDownList ID="ddlStatus" runat="server">
                    <asp:ListItem Text="在職" Value="active" />
                    <asp:ListItem Text="試用期" Value="probation" />
                    <asp:ListItem Text="留職停薪" Value="unpaid_leave" />
                    <asp:ListItem Text="停職" Value="suspended" />
                    <asp:ListItem Text="離職" Value="resigned" />
                </asp:DropDownList>
            </td></tr>
            <tr id="rowPassword" runat="server"><td>初始密碼</td><td><asp:TextBox ID="txtPassword" runat="server" TextMode="Password" /></td></tr>
        </table>
        <br />
        <asp:Button ID="btnSave" runat="server" Text="儲存" CssClass="btn" />
        <asp:Button ID="btnClear" runat="server" Text="清除表單" CssClass="btn" CausesValidation="false" />
    </div>

    <div class="card">
        <h2>員工列表</h2>
        <asp:GridView ID="gvEmployees" runat="server" AutoGenerateColumns="false" CssClass="table"
            DataKeyNames="EmpId" OnRowCommand="gvEmployees_RowCommand">
            <Columns>
                <asp:BoundField DataField="EmpNo" HeaderText="編號" />
                <asp:BoundField DataField="FullName" HeaderText="姓名" />
                <asp:BoundField DataField="DeptName" HeaderText="部門" />
                <asp:BoundField DataField="PositionName" HeaderText="職位" />
                <asp:BoundField DataField="EmpStatus" HeaderText="狀態" />
                <asp:TemplateField HeaderText="操作">
                    <ItemTemplate>
                        <asp:Button runat="server" Text="編輯" CommandName="EditRow" CommandArgument='<%# Eval("EmpId") %>' CssClass="btn" />
                        <asp:Button runat="server" Text="重設密碼" CommandName="ResetPwd" CommandArgument='<%# Eval("EmpId") %>' CssClass="btn" />
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>
</asp:Content>
