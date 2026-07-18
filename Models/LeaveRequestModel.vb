Namespace Models

    Public Class LeaveRequestModel
        Public Property LeaveRequestId As Long
        Public Property RequestNo As String
        Public Property EmpId As Integer
        Public Property EmployeeName As String
        Public Property DeptId As Integer?
        Public Property DeptName As String
        Public Property LeaveTypeId As Integer
        Public Property LeaveName As String
        Public Property StartDatetime As Date
        Public Property EndDatetime As Date
        Public Property TotalHours As Decimal
        Public Property TotalDays As Decimal?
        Public Property Reason As String
        Public Property ApprovalStatus As String
        Public Property AppliedAt As Date
    End Class

End Namespace
