Imports LeaveManagementSystem.Models

Namespace BLL

    ''' <summary>
    ''' 特休天數計算（依 annual_leave_rules 資料表年資級距）與工作日計算（排除週末與國定假日）。
    ''' </summary>
    Public Class LeaveCalculator

        Public Shared Function SeniorityMonths(hireDate As Date, asOf As Date) As Integer
            Dim months As Integer = (asOf.Year - hireDate.Year) * 12 + (asOf.Month - hireDate.Month)
            If asOf.Day < hireDate.Day Then months -= 1
            Return Math.Max(months, 0)
        End Function

        ''' <summary>依年資級距表計算特休天數；十年以上級距在基準天數上，每滿一年加一日，加至30日為止。</summary>
        Public Shared Function CalcAnnualQuotaDays(hireDate As Date, asOf As Date, rules As List(Of AnnualLeaveRule)) As Decimal
            Dim months As Integer = SeniorityMonths(hireDate, asOf)

            Dim matched As AnnualLeaveRule = Nothing
            For Each r In rules
                If months >= r.SeniorityMinMonths AndAlso (Not r.SeniorityMaxMonths.HasValue OrElse months < r.SeniorityMaxMonths.Value) Then
                    matched = r
                    Exit For
                End If
            Next
            If matched Is Nothing Then Return 0D

            If Not matched.SeniorityMaxMonths.HasValue Then
                Dim years As Integer = months \ 12
                Dim extraYears As Integer = years - 10
                Return Math.Min(matched.EntitledDays + extraYears + 1D, 30D)
            End If

            Return matched.EntitledDays
        End Function

        Public Shared Function CalcWorkingDays(startDate As Date, endDate As Date, holidays As HashSet(Of Date)) As Decimal
            If endDate < startDate Then Return 0D

            Dim count As Decimal = 0D
            Dim d As Date = startDate.Date
            While d <= endDate.Date
                If d.DayOfWeek <> DayOfWeek.Saturday AndAlso d.DayOfWeek <> DayOfWeek.Sunday AndAlso Not holidays.Contains(d) Then
                    count += 1D
                End If
                d = d.AddDays(1)
            End While
            Return count
        End Function

    End Class

End Namespace
