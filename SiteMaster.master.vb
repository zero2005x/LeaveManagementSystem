Imports LeaveManagementSystem.DAL

Public Class SiteMaster
    Inherits System.Web.UI.MasterPage

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not Page.User.Identity.IsAuthenticated OrElse Session("Role") Is Nothing Then Return

        Dim role As String = Session("Role").ToString()
        Dim name As String = Session("FullName").ToString()
        Dim empId As Integer = CInt(Session("EmpId"))

        Dim roleLabel As String
        Dim badge As String = ""
        Select Case role
            Case "employee"
                phEmployeeNav.Visible = True
                roleLabel = "員工"
            Case "manager"
                phManagerNav.Visible = True
                roleLabel = "主管"
                badge = RenderBadge(ApprovalDAL.CountMyPendingTasks(empId))
            Case "hr"
                phHrNav.Visible = True
                roleLabel = "人資"
                badge = RenderBadge(ApprovalDAL.CountMyPendingTasks(empId))
            Case "admin"
                phAdminNav.Visible = True
                roleLabel = "系統管理員"
            Case Else
                roleLabel = role
        End Select

        lblUser.Text = name & "（" & roleLabel & "）" & badge
    End Sub

    Private Function RenderBadge(count As Integer) As String
        If count <= 0 Then Return ""
        Return " <span class=""badge"">" & count & "</span>"
    End Function

End Class
