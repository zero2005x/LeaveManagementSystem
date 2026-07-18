<%@ Page Language="vb" AutoEventWireup="false" MasterPageFile="~/SiteMaster.master" CodeBehind="MyRequests.aspx.vb" Inherits="LeaveManagementSystem.Employee_MyRequests" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="card">
        <h2>我的請假紀錄</h2>
        <asp:Label ID="lblMsg" runat="server" CssClass="msg-ok" Visible="false" />
        <asp:GridView ID="gvRequests" runat="server" AutoGenerateColumns="false" CssClass="table"
            DataKeyNames="LeaveRequestId" OnRowCommand="gvRequests_RowCommand">
            <Columns>
                <asp:BoundField DataField="RequestNo" HeaderText="單號" />
                <asp:BoundField DataField="LeaveName" HeaderText="假別" />
                <asp:BoundField DataField="StartDatetime" HeaderText="起" DataFormatString="{0:yyyy/MM/dd}" />
                <asp:BoundField DataField="EndDatetime" HeaderText="迄" DataFormatString="{0:yyyy/MM/dd}" />
                <asp:BoundField DataField="TotalHours" HeaderText="時數" />
                <asp:BoundField DataField="Reason" HeaderText="事由" />
                <asp:BoundField DataField="ApprovalStatus" HeaderText="狀態" />
                <asp:TemplateField HeaderText="操作">
                    <ItemTemplate>
                        <asp:Button runat="server" Text="取消申請" CommandName="CancelRequest" CommandArgument='<%# Eval("LeaveRequestId") %>'
                            Visible='<%# Eval("ApprovalStatus").ToString() = "pending" %>' CssClass="btn btn-reject" />
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>
</asp:Content>
