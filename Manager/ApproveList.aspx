<%@ Page Language="vb" AutoEventWireup="false" MasterPageFile="~/SiteMaster.master" CodeBehind="ApproveList.aspx.vb" Inherits="LeaveManagementSystem.Manager_ApproveList" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="card">
        <h2>待我簽核的請假申請</h2>
        <asp:Label ID="lblMsg" runat="server" CssClass="msg-ok" Visible="false" />
        <asp:GridView ID="gvPending" runat="server" AutoGenerateColumns="false" CssClass="table"
            DataKeyNames="TaskId" OnRowCommand="gvPending_RowCommand">
            <Columns>
                <asp:BoundField DataField="RequestNo" HeaderText="單號" />
                <asp:BoundField DataField="EmployeeName" HeaderText="員工" />
                <asp:BoundField DataField="DeptName" HeaderText="部門" />
                <asp:BoundField DataField="LeaveName" HeaderText="假別" />
                <asp:BoundField DataField="StartDatetime" HeaderText="起" DataFormatString="{0:yyyy/MM/dd}" />
                <asp:BoundField DataField="EndDatetime" HeaderText="迄" DataFormatString="{0:yyyy/MM/dd}" />
                <asp:BoundField DataField="TotalHours" HeaderText="時數" />
                <asp:BoundField DataField="Reason" HeaderText="事由" />
                <asp:TemplateField HeaderText="意見">
                    <ItemTemplate>
                        <asp:TextBox runat="server" ID="txtComment" Columns="18" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="操作">
                    <ItemTemplate>
                        <asp:Button runat="server" Text="核准" CommandName="Approve" CommandArgument='<%# Eval("TaskId") %>' CssClass="btn" />
                        <asp:Button runat="server" Text="退回" CommandName="Reject" CommandArgument='<%# Eval("TaskId") %>' CssClass="btn btn-reject" />
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>
</asp:Content>
