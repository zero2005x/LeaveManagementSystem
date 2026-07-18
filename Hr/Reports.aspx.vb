Imports LeaveManagementSystem.Common
Imports LeaveManagementSystem.DAL
Imports LeaveManagementSystem.Models
Imports System.Text

Public Class Hr_Reports
    Inherits HrBasePage

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            ddlDept.DataSource = DepartmentDAL.GetAll()
            ddlDept.DataBind()
            ddlDept.Items.Insert(0, New System.Web.UI.WebControls.ListItem("（全部部門）", ""))

            txtStart.Text = New Date(Date.Today.Year, 1, 1).ToString("yyyy-MM-dd")
            txtEnd.Text = New Date(Date.Today.Year, 12, 31).ToString("yyyy-MM-dd")
        End If
    End Sub

    Private Function GetDeptId() As Integer?
        If String.IsNullOrEmpty(ddlDept.SelectedValue) Then Return Nothing
        Return Integer.Parse(ddlDept.SelectedValue)
    End Function

    Protected Sub btnPreview_Click(sender As Object, e As EventArgs) Handles btnPreview.Click
        Dim startDate As Date
        Dim endDate As Date
        If Not Date.TryParse(txtStart.Text, startDate) OrElse Not Date.TryParse(txtEnd.Text, endDate) Then Return

        gvReport.DataSource = LeaveRequestDAL.GetApprovedInRange(startDate, endDate, GetDeptId())
        gvReport.DataBind()
    End Sub

    Protected Sub btnExport_Click(sender As Object, e As EventArgs) Handles btnExport.Click
        Dim startDate As Date
        Dim endDate As Date
        If Not Date.TryParse(txtStart.Text, startDate) OrElse Not Date.TryParse(txtEnd.Text, endDate) Then Return

        Dim records As List(Of LeaveRequestModel) = LeaveRequestDAL.GetApprovedInRange(startDate, endDate, GetDeptId())

        Dim sb As New StringBuilder()
        sb.AppendLine("單號,姓名,部門,假別,起始日,結束日,時數")
        For Each r In records
            sb.AppendLine(String.Join(",", {
                CsvField(r.RequestNo), CsvField(r.EmployeeName), CsvField(r.DeptName), CsvField(r.LeaveName),
                CsvField(r.StartDatetime.ToString("yyyy/MM/dd")), CsvField(r.EndDatetime.ToString("yyyy/MM/dd")), CsvField(r.TotalHours.ToString())
            }))
        Next

        Response.Clear()
        Response.ContentType = "text/csv; charset=utf-8"
        Response.AddHeader("Content-Disposition", "attachment; filename=LeaveReport_" & DateTime.Now.ToString("yyyyMMddHHmmss") & ".csv")
        Response.BinaryWrite(Encoding.UTF8.GetPreamble())
        Response.Write(sb.ToString())
        Response.End()
    End Sub

    Private Function CsvField(value As String) As String
        If value Is Nothing Then value = ""
        Return """" & value.Replace("""", """""") & """"
    End Function

End Class
