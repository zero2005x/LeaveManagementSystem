Imports LeaveManagementSystem.Common
Imports LeaveManagementSystem.DAL

Public Class Employee_Dashboard
    Inherits EmployeeBasePage

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            Dim year As Integer = Date.Today.Year
            lblYear.Text = year.ToString() & " 年度"

            gvQuota.DataSource = LeaveBalanceDAL.GetBalancesForYear(CurrentUser.EmpId, year, CurrentUser.HireDate)
            gvQuota.DataBind()

            Dim recent = LeaveRequestDAL.GetByEmployee(CurrentUser.EmpId)
            If recent.Count > 10 Then recent = recent.GetRange(0, 10)
            gvRecent.DataSource = recent
            gvRecent.DataBind()
        End If
    End Sub

End Class
