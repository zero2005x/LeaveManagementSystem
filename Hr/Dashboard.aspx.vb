Imports LeaveManagementSystem.Common
Imports LeaveManagementSystem.DAL

Public Class Hr_Dashboard
    Inherits HrBasePage

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            lblCount.Text = ApprovalDAL.CountMyPendingTasks(CurrentUser.EmpId).ToString()
        End If
    End Sub

End Class
