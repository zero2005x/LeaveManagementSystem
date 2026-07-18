Public Class DefaultPage
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not User.Identity.IsAuthenticated OrElse Session("Role") Is Nothing Then
            Response.Redirect("~/Login.aspx", True)
            Return
        End If

        Select Case Session("Role").ToString()
            Case "employee"
                Response.Redirect("~/Employee/Dashboard.aspx", True)
            Case "manager"
                Response.Redirect("~/Manager/Dashboard.aspx", True)
            Case "hr"
                Response.Redirect("~/Hr/Dashboard.aspx", True)
            Case "admin"
                Response.Redirect("~/Admin/Dashboard.aspx", True)
            Case Else
                Response.Redirect("~/Login.aspx", True)
        End Select
    End Sub

End Class
