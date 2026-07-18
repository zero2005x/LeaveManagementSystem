Imports LeaveManagementSystem.Common
Imports LeaveManagementSystem.DAL
Imports System.Web.UI.WebControls

Public Class Admin_Positions
    Inherits AdminBasePage

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            BindGrid()
        End If
    End Sub

    Private Sub BindGrid()
        gvPositions.DataSource = PositionDAL.GetAll()
        gvPositions.DataBind()
    End Sub

    Protected Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        Dim code As String = txtCode.Text.Trim()
        Dim name As String = txtName.Text.Trim()
        Dim level As Integer
        If String.IsNullOrEmpty(code) OrElse String.IsNullOrEmpty(name) OrElse Not Integer.TryParse(txtLevel.Text, level) Then
            ShowMessage("請完整輸入職位代碼、名稱與職級", True)
            Return
        End If
        PositionDAL.Add(code, name, level)
        txtCode.Text = ""
        txtName.Text = ""
        txtLevel.Text = ""
        ShowMessage("職位新增成功", False)
        BindGrid()
    End Sub

    Protected Sub gvPositions_RowCommand(sender As Object, e As GridViewCommandEventArgs)
        If e.CommandName = "DeletePosition" Then
            PositionDAL.Delete(Integer.Parse(e.CommandArgument.ToString()))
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
