Imports LeaveManagementSystem.Common
Imports LeaveManagementSystem.DAL

Public Class Admin_Dashboard
    Inherits AdminBasePage

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            lblEmpCount.Text = EmployeeDAL.GetAll().Count.ToString()
            lblDeptCount.Text = DepartmentDAL.GetAll().Count.ToString()
            lblFlowCount.Text = ApprovalDAL.GetFlows().Count.ToString()
        End If
    End Sub

End Class
