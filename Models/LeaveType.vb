Namespace Models

    Public Class LeaveType
        Public Property LeaveTypeId As Integer
        Public Property LeaveCode As String
        Public Property LeaveName As String
        Public Property PayRate As Decimal
        Public Property QuotaBasis As String
        Public Property AnnualQuotaDays As Decimal?
        Public Property MinUnit As String
        Public Property GenderLimit As String
        Public Property RequireProof As Boolean
        Public Property IsActive As Boolean

        Public ReadOnly Property RequiresQuota As Boolean
            Get
                Return QuotaBasis <> "unlimited"
            End Get
        End Property
    End Class

End Namespace
