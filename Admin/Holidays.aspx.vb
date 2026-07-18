Imports LeaveManagementSystem.Common
Imports LeaveManagementSystem.DAL
Imports System.Web.UI.WebControls

Public Class Admin_Holidays
    Inherits AdminBasePage

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            BindGrid()
        End If
    End Sub

    Private Sub BindGrid()
        gvHolidays.DataSource = HolidayDAL.GetAll()
        gvHolidays.DataBind()
    End Sub

    Protected Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        Dim d As Date
        If Not Date.TryParse(txtDate.Text, d) Then
            ShowMessage("請輸入有效的日期", True)
            Return
        End If
        HolidayDAL.Add(d, txtDesc.Text.Trim())
        txtDate.Text = ""
        txtDesc.Text = ""
        ShowMessage("假日新增成功", False)
        BindGrid()
    End Sub

    Protected Sub gvHolidays_RowCommand(sender As Object, e As GridViewCommandEventArgs)
        If e.CommandName = "DeleteHoliday" Then
            Dim d As Date = Date.Parse(e.CommandArgument.ToString())
            HolidayDAL.Delete(d)
            ShowMessage("已刪除", False)
            BindGrid()
        End If
    End Sub

    Private Sub ShowMessage(msg As String, isError As Boolean)
        lblMsg.Text = msg
        lblMsg.CssClass = If(isError, "msg-error", "msg-ok")
        lblMsg.Visible = True
    End Sub

End Class
