Imports LeaveManagementSystem.Common
Imports LeaveManagementSystem.DAL

Public Class Employee_MyRequests
    Inherits EmployeeBasePage

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            BindGrid()
        End If
    End Sub

    Private Sub BindGrid()
        gvRequests.DataSource = LeaveRequestDAL.GetByEmployee(CurrentUser.EmpId)
        gvRequests.DataBind()
    End Sub

    Protected Sub gvRequests_RowCommand(sender As Object, e As System.Web.UI.WebControls.GridViewCommandEventArgs)
        If e.CommandName = "CancelRequest" Then
            Dim requestId As Long = Long.Parse(e.CommandArgument.ToString())
            Dim req = LeaveRequestDAL.GetById(requestId)
            If req IsNot Nothing AndAlso req.EmpId = CurrentUser.EmpId AndAlso req.ApprovalStatus = "pending" Then
                LeaveRequestDAL.Cancel(requestId, CurrentUser.EmpId)
                ApprovalDAL.WithdrawTasksForRequest(requestId)

                Dim lt = LeaveTypeDAL.GetById(req.LeaveTypeId)
                If lt IsNot Nothing AndAlso lt.RequiresQuota Then
                    LeaveBalanceDAL.ReleasePending(req.EmpId, req.LeaveTypeId, req.StartDatetime.Year, req.TotalHours)
                End If

                lblMsg.Text = "已取消申請"
                lblMsg.Visible = True
            End If
            BindGrid()
        End If
    End Sub

End Class
