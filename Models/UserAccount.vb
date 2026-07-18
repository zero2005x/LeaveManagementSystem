Namespace Models

    Public Class UserAccount
        Public Property UserId As Integer
        Public Property EmpId As Integer
        Public Property Username As String
        Public Property PasswordHash As String
        Public Property Role As String
        Public Property IsActive As Boolean

        ' 附帶員工資料，登入後一次取得
        Public Property FullName As String
        Public Property DeptId As Integer?
        Public Property DeptName As String
        Public Property HireDate As Date
        Public Property EmpStatus As String
    End Class

End Namespace
