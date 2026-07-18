Imports System.Web.Security
Imports LeaveManagementSystem.DAL
Imports LeaveManagementSystem.Models

Public Class Login
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If User.Identity.IsAuthenticated Then
            RedirectByRole()
        End If
    End Sub

    Protected Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        Dim username As String = txtAccount.Text.Trim()
        Dim password As String = txtPWD.Text

        If String.IsNullOrEmpty(username) OrElse String.IsNullOrEmpty(password) Then
            ShowError("請輸入帳號與密碼")
            Return
        End If

        Dim account As UserAccount = AccountDAL.Authenticate(username, password)
        If account Is Nothing Then
            ShowError("帳號或密碼錯誤")
            Return
        End If

        FormsAuthentication.SetAuthCookie(account.EmpId.ToString(), False)

        Session("EmpId") = account.EmpId
        Session("Username") = account.Username
        Session("FullName") = account.FullName
        Session("Role") = account.Role
        Session("DeptId") = account.DeptId
        Session("DeptName") = account.DeptName
        Session("HireDate") = account.HireDate

        RedirectByRole()
    End Sub

    Private Sub RedirectByRole()
        Dim role As String = If(Session("Role") IsNot Nothing, Session("Role").ToString(), "")
        Select Case role
            Case "employee"
                Response.Redirect("~/Employee/Dashboard.aspx", True)
            Case "manager"
                Response.Redirect("~/Manager/Dashboard.aspx", True)
            Case "hr"
                Response.Redirect("~/Hr/Dashboard.aspx", True)
            Case "admin"
                Response.Redirect("~/Admin/Dashboard.aspx", True)
            Case Else
                FormsAuthentication.SignOut()
                Session.Clear()
        End Select
    End Sub

    Private Sub ShowError(msg As String)
        lblError.Text = msg
        lblError.Visible = True
    End Sub

End Class
