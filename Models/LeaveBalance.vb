Namespace Models

    Public Class LeaveBalance
        Public Property BalanceId As Long
        Public Property EmpId As Integer
        Public Property LeaveTypeId As Integer
        Public Property LeaveName As String
        Public Property PeriodYear As Integer
        Public Property EntitledHours As Decimal
        Public Property CarriedHours As Decimal
        Public Property UsedHours As Decimal
        Public Property PendingHours As Decimal
        Public Property ExpiredHours As Decimal
        Public Property PaidOutHours As Decimal

        Public ReadOnly Property AvailableHours As Decimal
            Get
                Return EntitledHours + CarriedHours - UsedHours - PendingHours - ExpiredHours - PaidOutHours
            End Get
        End Property
    End Class

End Namespace
