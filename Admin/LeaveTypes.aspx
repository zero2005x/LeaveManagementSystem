<%@ Page Language="vb" AutoEventWireup="false" MasterPageFile="~/SiteMaster.master" CodeBehind="LeaveTypes.aspx.vb" Inherits="LeaveManagementSystem.Admin_LeaveTypes" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="card">
        <h2>假別管理</h2>
        <asp:Label ID="lblMsg" runat="server" CssClass="msg-ok" Visible="false" />
        <asp:GridView ID="gvTypes" runat="server" AutoGenerateColumns="false" CssClass="table"
            DataKeyNames="LeaveTypeId" OnRowCommand="gvTypes_RowCommand">
            <Columns>
                <asp:BoundField DataField="LeaveCode" HeaderText="代碼" />
                <asp:BoundField DataField="LeaveName" HeaderText="假別名稱" />
                <asp:BoundField DataField="PayRate" HeaderText="給薪比率" />
                <asp:BoundField DataField="QuotaBasis" HeaderText="額度計算基礎" />
                <asp:BoundField DataField="AnnualQuotaDays" HeaderText="年度上限(天)" />
                <asp:BoundField DataField="GenderLimit" HeaderText="性別限制" />
                <asp:BoundField DataField="IsActive" HeaderText="啟用中" />
                <asp:TemplateField HeaderText="操作">
                    <ItemTemplate>
                        <asp:Button runat="server" Text='<%# If(CBool(Eval("IsActive")), "停用", "啟用") %>' CommandName="ToggleActive" CommandArgument='<%# Eval("LeaveTypeId") %>' CssClass="btn btn-reject" />
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>
</asp:Content>
