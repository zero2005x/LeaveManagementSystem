Imports System.Web.Security
Imports LeaveManagementSystem.Models
Imports LeaveManagementSystem.DAL

Namespace Common

    ''' <summary>
    ''' 共用基底頁面：確認登入狀態、將 Session 還原為目前使用者資料，並依角色限制存取。
    ''' </summary>
    Public MustInherit Class SecureBasePage
        Inherits System.Web.UI.Page

        Protected Property CurrentUser As UserAccount

        Protected MustOverride ReadOnly Property RequiredRole As String

        Protected Overrides Sub OnInit(e As EventArgs)
            MyBase.OnInit(e)

            Response.Cache.SetCacheability(HttpCacheability.NoCache)
            Response.Cache.SetNoStore()
            Response.Cache.SetExpires(DateTime.UtcNow.AddDays(-1))
            Response.Cache.SetValidUntilExpires(False)

            If Not User.Identity.IsAuthenticated Then
                FormsAuthentication.RedirectToLoginPage()
                Return
            End If

            Dim empId As Integer = Integer.Parse(User.Identity.Name)

            If Session("EmpId") Is Nothing Then
                Dim account As UserAccount = AccountDAL.GetByEmpId(empId)
                If account Is Nothing OrElse Not account.IsActive OrElse account.EmpStatus = "resigned" Then
                    FormsAuthentication.SignOut()
                    FormsAuthentication.RedirectToLoginPage()
                    Return
                End If
                Session("EmpId") = account.EmpId
                Session("Username") = account.Username
                Session("FullName") = account.FullName
                Session("Role") = account.Role
                Session("DeptId") = account.DeptId
                Session("DeptName") = account.DeptName
                Session("HireDate") = account.HireDate
            End If

            If Session("Role").ToString() <> RequiredRole Then
                Response.Redirect("~/Default.aspx", True)
                Return
            End If

            CurrentUser = New UserAccount() With {
                .EmpId = CInt(Session("EmpId")),
                .Username = Session("Username").ToString(),
                .FullName = Session("FullName").ToString(),
                .Role = Session("Role").ToString(),
                .DeptId = CType(Session("DeptId"), Integer?),
                .DeptName = If(Session("DeptName") Is Nothing, "", Session("DeptName").ToString()),
                .HireDate = CDate(Session("HireDate"))
            }
        End Sub

    End Class

    Public MustInherit Class EmployeeBasePage
        Inherits SecureBasePage
        Protected Overrides ReadOnly Property RequiredRole As String
            Get
                Return "employee"
            End Get
        End Property
    End Class

    Public MustInherit Class ManagerBasePage
        Inherits SecureBasePage
        Protected Overrides ReadOnly Property RequiredRole As String
            Get
                Return "manager"
            End Get
        End Property
    End Class

    Public MustInherit Class HrBasePage
        Inherits SecureBasePage
        Protected Overrides ReadOnly Property RequiredRole As String
            Get
                Return "hr"
            End Get
        End Property
    End Class

    Public MustInherit Class AdminBasePage
        Inherits SecureBasePage
        Protected Overrides ReadOnly Property RequiredRole As String
            Get
                Return "admin"
            End Get
        End Property
    End Class

End Namespace
