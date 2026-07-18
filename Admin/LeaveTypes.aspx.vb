Imports LeaveManagementSystem.Common
Imports LeaveManagementSystem.DAL
Imports System.Web.UI.WebControls

Public Class Admin_LeaveTypes
    Inherits AdminBasePage

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            BindGrid()
        End If
    End Sub

    Private Sub BindGrid()
        gvTypes.DataSource = LeaveTypeDAL.GetAllIncludingInactive()
        gvTypes.DataBind()
    End Sub

    Protected Sub gvTypes_RowCommand(sender As Object, e As GridViewCommandEventArgs)
        If e.CommandName = "ToggleActive" Then
            Dim id As Integer = Integer.Parse(e.CommandArgument.ToString())
            Dim lt = LeaveTypeDAL.GetById(id)
            If lt IsNot Nothing Then
                LeaveTypeDAL.SetActive(id, Not lt.IsActive)
                lblMsg.Text = "已更新啟用狀態"
                lblMsg.Visible = True
            End If
            BindGrid()
        End If
    End Sub

End Class
