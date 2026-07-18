Imports System.Data
Imports LeaveManagementSystem.Models
Imports LeaveManagementSystem.BLL

Namespace DAL

    Public Class LeaveBalanceDAL

        Private Const HoursPerDay As Decimal = 8D

        Private Shared Function DefaultEntitledDays(lt As LeaveType, hireDate As Date, year As Integer, rules As List(Of AnnualLeaveRule)) As Decimal
            Select Case lt.QuotaBasis
                Case "by_seniority"
                    Return LeaveCalculator.CalcAnnualQuotaDays(hireDate, New Date(year, 12, 31), rules)
                Case "unlimited"
                    Return 0D
                Case Else
                    Return If(lt.AnnualQuotaDays.HasValue, lt.AnnualQuotaDays.Value, 0D)
            End Select
        End Function

        ''' <summary>取得（若不存在則自動建立）員工某年度某假別的額度，單位為小時。</summary>
        Public Shared Function GetOrCreateBalance(empId As Integer, lt As LeaveType, year As Integer, hireDate As Date, rules As List(Of AnnualLeaveRule)) As LeaveBalance
            Dim dt As DataTable = DbHelper.ExecuteTable(
                "SELECT balance_id, entitled_hours, carried_hours, used_hours, pending_hours, expired_hours, paid_out_hours " &
                "FROM leave_balances WHERE emp_id=@Emp AND leave_type_id=@Type AND period_year=@Year",
                DbHelper.P("@Emp", empId), DbHelper.P("@Type", lt.LeaveTypeId), DbHelper.P("@Year", year))

            If dt.Rows.Count = 0 Then
                Dim entitledHours As Decimal = DefaultEntitledDays(lt, hireDate, year, rules) * HoursPerDay
                DbHelper.ExecuteNonQuery(
                    "INSERT INTO leave_balances (emp_id, leave_type_id, period_year, entitled_hours) VALUES (@Emp, @Type, @Year, @Hours)",
                    DbHelper.P("@Emp", empId), DbHelper.P("@Type", lt.LeaveTypeId), DbHelper.P("@Year", year), DbHelper.P("@Hours", entitledHours))
                Return New LeaveBalance() With {.EmpId = empId, .LeaveTypeId = lt.LeaveTypeId, .LeaveName = lt.LeaveName, .PeriodYear = year, .EntitledHours = entitledHours}
            End If

            Dim row As DataRow = dt.Rows(0)
            Return New LeaveBalance() With {
                .BalanceId = CLng(row("balance_id")), .EmpId = empId, .LeaveTypeId = lt.LeaveTypeId, .LeaveName = lt.LeaveName, .PeriodYear = year,
                .EntitledHours = CDec(row("entitled_hours")), .CarriedHours = CDec(row("carried_hours")), .UsedHours = CDec(row("used_hours")),
                .PendingHours = CDec(row("pending_hours")), .ExpiredHours = CDec(row("expired_hours")), .PaidOutHours = CDec(row("paid_out_hours"))
            }
        End Function

        Public Shared Function GetBalancesForYear(empId As Integer, year As Integer, hireDate As Date) As List(Of LeaveBalance)
            Dim rules As List(Of AnnualLeaveRule) = LeaveTypeDAL.GetAnnualLeaveRules()
            Dim result As New List(Of LeaveBalance)
            For Each lt In LeaveTypeDAL.GetAll()
                If lt.RequiresQuota Then
                    result.Add(GetOrCreateBalance(empId, lt, year, hireDate, rules))
                End If
            Next
            Return result
        End Function

        Public Shared Sub AddPending(empId As Integer, leaveTypeId As Integer, year As Integer, hours As Decimal)
            DbHelper.ExecuteNonQuery(
                "UPDATE leave_balances SET pending_hours = pending_hours + @Hours, updated_at=GETDATE() WHERE emp_id=@Emp AND leave_type_id=@Type AND period_year=@Year",
                DbHelper.P("@Hours", hours), DbHelper.P("@Emp", empId), DbHelper.P("@Type", leaveTypeId), DbHelper.P("@Year", year))
        End Sub

        Public Shared Sub ReleasePendingToUsed(empId As Integer, leaveTypeId As Integer, year As Integer, hours As Decimal)
            DbHelper.ExecuteNonQuery(
                "UPDATE leave_balances SET pending_hours = pending_hours - @Hours, used_hours = used_hours + @Hours, updated_at=GETDATE() " &
                "WHERE emp_id=@Emp AND leave_type_id=@Type AND period_year=@Year",
                DbHelper.P("@Hours", hours), DbHelper.P("@Emp", empId), DbHelper.P("@Type", leaveTypeId), DbHelper.P("@Year", year))
        End Sub

        Public Shared Sub ReleasePending(empId As Integer, leaveTypeId As Integer, year As Integer, hours As Decimal)
            DbHelper.ExecuteNonQuery(
                "UPDATE leave_balances SET pending_hours = pending_hours - @Hours, updated_at=GETDATE() WHERE emp_id=@Emp AND leave_type_id=@Type AND period_year=@Year",
                DbHelper.P("@Hours", hours), DbHelper.P("@Emp", empId), DbHelper.P("@Type", leaveTypeId), DbHelper.P("@Year", year))
        End Sub

    End Class

End Namespace
