Imports LeaveManagementSystem.Common
Imports LeaveManagementSystem.DAL
Imports System.Web.UI.WebControls

Public Class Manager_ApproveList
    Inherits ManagerBasePage

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            BindGrid()
        End If
    End Sub

    Private Sub BindGrid()
        gvPending.DataSource = ApprovalDAL.GetMyPendingTasks(CurrentUser.EmpId)
        gvPending.DataBind()
    End Sub

    Protected Sub gvPending_RowCommand(sender As Object, e As GridViewCommandEventArgs)
        Dim taskId As Long = Long.Parse(e.CommandArgument.ToString())
        Dim btn As Button = CType(e.CommandSource, Button)
        Dim row As GridViewRow = CType(btn.NamingContainer, GridViewRow)
        Dim txtComment As TextBox = CType(row.FindControl("txtComment"), TextBox)
        Dim comment As String = If(txtComment IsNot Nothing, txtComment.Text.Trim(), "")

        If e.CommandName = "Approve" Then
            If ApprovalDAL.Approve(taskId, CurrentUser.EmpId, comment) Then
                lblMsg.Text = "已核准，若還有下一關將自動轉交下一位簽核人。"
                lblMsg.Visible = True
            End If
        ElseIf e.CommandName = "Reject" Then
            If ApprovalDAL.Reject(taskId, CurrentUser.EmpId, comment) Then
                lblMsg.Text = "已退回申請。"
                lblMsg.Visible = True
            End If
        End If

        BindGrid()
    End Sub

End Class
