<%@ Page Language="vb" AutoEventWireup="false" MasterPageFile="~/SiteMaster.master" CodeBehind="ApprovalFlows.aspx.vb" Inherits="LeaveManagementSystem.Admin_ApprovalFlows" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="card" style="max-width:480px;">
        <h2>新增簽核流程（假別：請假）</h2>
        <asp:Label ID="lblMsg" runat="server" Visible="false" />
        <table>
            <tr><td>流程名稱</td><td><asp:TextBox ID="txtFlowName" runat="server" MaxLength="50" /></td></tr>
            <tr><td>適用部門</td><td><asp:DropDownList ID="ddlFlowDept" runat="server" DataTextField="DeptName" DataValueField="DeptId" /></td></tr>
        </table>
        <br />
        <asp:Button ID="btnAddFlow" runat="server" Text="新增流程" CssClass="btn" />
    </div>

    <div class="card">
        <h2>流程列表</h2>
        <asp:GridView ID="gvFlows" runat="server" AutoGenerateColumns="false" CssClass="table"
            DataKeyNames="FlowId" OnRowCommand="gvFlows_RowCommand">
            <Columns>
                <asp:BoundField DataField="FlowName" HeaderText="流程名稱" />
                <asp:BoundField DataField="DeptName" HeaderText="適用部門" />
                <asp:TemplateField HeaderText="操作">
                    <ItemTemplate>
                        <asp:Button runat="server" Text="管理關卡" CommandName="SelectFlow" CommandArgument='<%# Eval("FlowId") %>' CssClass="btn" />
                        <asp:Button runat="server" Text="刪除流程" CommandName="DeleteFlow" CommandArgument='<%# Eval("FlowId") %>' CssClass="btn btn-reject" />
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>

    <asp:Panel ID="pnlSteps" runat="server" Visible="false">
        <div class="card" style="max-width:560px;">
            <h2>新增關卡：<asp:Label ID="lblSelectedFlow" runat="server" /></h2>
            <table>
                <tr><td>順序</td><td><asp:TextBox ID="txtStepOrder" runat="server" TextMode="Number" /></td></tr>
                <tr><td>簽核人取得方式</td><td>
                    <asp:DropDownList ID="ddlApproverType" runat="server">
                        <asp:ListItem Text="直屬主管" Value="direct_manager" />
                        <asp:ListItem Text="部門主管" Value="dept_manager" />
                        <asp:ListItem Text="指定員工" Value="specific_employee" />
                        <asp:ListItem Text="職級門檻" Value="position_level" />
                        <asp:ListItem Text="人資(HR)" Value="hr" />
                    </asp:DropDownList>
                </td></tr>
                <tr><td>指定員工（僅「指定員工」需要）</td><td><asp:DropDownList ID="ddlApproverEmp" runat="server" DataTextField="FullName" DataValueField="EmpId" /></td></tr>
                <tr><td>職級門檻（僅「職級門檻」需要）</td><td><asp:TextBox ID="txtApproverLevel" runat="server" TextMode="Number" /></td></tr>
            </table>
            <br />
            <asp:Button ID="btnAddStep" runat="server" Text="新增關卡" CssClass="btn" />

            <h3>已設定關卡</h3>
            <asp:GridView ID="gvSteps" runat="server" AutoGenerateColumns="false" CssClass="table"
                DataKeyNames="StepId" OnRowCommand="gvSteps_RowCommand">
                <Columns>
                    <asp:BoundField DataField="StepOrder" HeaderText="順序" />
                    <asp:BoundField DataField="ApproverType" HeaderText="簽核人取得方式" />
                    <asp:BoundField DataField="ApproverEmpName" HeaderText="指定員工" />
                    <asp:BoundField DataField="ApproverPositionLevel" HeaderText="職級門檻" />
                    <asp:TemplateField HeaderText="操作">
                        <ItemTemplate>
                            <asp:Button runat="server" Text="刪除" CommandName="DeleteStep" CommandArgument='<%# Eval("StepId") %>' CssClass="btn btn-reject" />
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </div>
    </asp:Panel>
</asp:Content>
