Namespace Models

    Public Class ApprovalFlow
        Public Property FlowId As Integer
        Public Property FlowName As String
        Public Property FormType As String
        Public Property DeptId As Integer?
        Public Property DeptName As String
        Public Property IsActive As Boolean
    End Class

    Public Class ApprovalFlowStep
        Public Property StepId As Integer
        Public Property FlowId As Integer
        Public Property StepOrder As Integer
        Public Property ApproverType As String
        Public Property ApproverEmpId As Integer?
        Public Property ApproverEmpName As String
        Public Property ApproverPositionLevel As Integer?
        Public Property ConditionMinHours As Decimal?
    End Class

    Public Class ApprovalTask
        Public Property TaskId As Long
        Public Property FormType As String
        Public Property FormId As Long
        Public Property StepOrder As Integer
        Public Property ApproverEmpId As Integer
        Public Property Action As String
        Public Property Comment As String
        Public Property ActedAt As Date?
        Public Property CreatedAt As Date

        ' 顯示用
        Public Property RequestNo As String
        Public Property EmployeeName As String
        Public Property DeptName As String
        Public Property LeaveName As String
        Public Property StartDatetime As Date
        Public Property EndDatetime As Date
        Public Property TotalHours As Decimal
        Public Property Reason As String
    End Class

End Namespace
