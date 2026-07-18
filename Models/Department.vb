Namespace Models

    Public Class Department
        Public Property DeptId As Integer
        Public Property DeptCode As String
        Public Property DeptName As String
        Public Property ParentDeptId As Integer?
        Public Property ManagerEmpId As Integer?
        Public Property ManagerName As String
        Public Property SortOrder As Integer
        Public Property IsActive As Boolean
    End Class

End Namespace
