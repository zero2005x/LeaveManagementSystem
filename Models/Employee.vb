Namespace Models

    Public Class Employee
        Public Property EmpId As Integer
        Public Property EmpNo As String
        Public Property FullName As String
        Public Property Gender As String
        Public Property BirthDate As Date?
        Public Property DeptId As Integer?
        Public Property DeptName As String
        Public Property PositionId As Integer?
        Public Property PositionName As String
        Public Property DirectManagerId As Integer?
        Public Property HireDate As Date
        Public Property EmploymentType As String
        Public Property LeaveYearBasis As String
        Public Property WeeklyWorkHours As Decimal
        Public Property Email As String
        Public Property Mobile As String
        Public Property EmpStatus As String
        Public ReadOnly Property IsActive As Boolean
            Get
                Return EmpStatus <> "resigned"
            End Get
        End Property
    End Class

End Namespace
