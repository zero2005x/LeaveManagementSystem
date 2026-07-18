Imports LeaveManagementSystem.Common
Imports LeaveManagementSystem.DAL

Public Class Hr_Calendar
    Inherits HrBasePage

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            ddlDept.DataSource = DepartmentDAL.GetAll()
            ddlDept.DataBind()
            ddlDept.Items.Insert(0, New System.Web.UI.WebControls.ListItem("（全部部門）", ""))

            txtStart.Text = New Date(Date.Today.Year, Date.Today.Month, 1).ToString("yyyy-MM-dd")
            txtEnd.Text = New Date(Date.Today.Year, Date.Today.Month, 1).AddMonths(1).AddDays(-1).ToString("yyyy-MM-dd")
            RunQuery()
        End If
    End Sub

    Protected Sub btnQuery_Click(sender As Object, e As EventArgs) Handles btnQuery.Click
        RunQuery()
    End Sub

    Private Sub RunQuery()
        Dim startDate As Date
        Dim endDate As Date
        If Not Date.TryParse(txtStart.Text, startDate) OrElse Not Date.TryParse(txtEnd.Text, endDate) Then Return

        Dim deptId As Integer? = Nothing
        If Not String.IsNullOrEmpty(ddlDept.SelectedValue) Then
            deptId = Integer.Parse(ddlDept.SelectedValue)
        End If

        gvCalendar.DataSource = LeaveRequestDAL.GetApprovedInRange(startDate, endDate, deptId)
        gvCalendar.DataBind()
    End Sub

End Class
