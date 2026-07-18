Imports System.Data
Imports LeaveManagementSystem.Models

Namespace DAL

    Public Class LeaveTypeDAL

        Public Shared Function GetAll() As List(Of LeaveType)
            Dim dt As DataTable = DbHelper.ExecuteTable(
                "SELECT leave_type_id, leave_code, leave_name, pay_rate, quota_basis, annual_quota_days, min_unit, gender_limit, require_proof, is_active " &
                "FROM leave_types WHERE is_active = 1 ORDER BY sort_order, leave_type_id")
            Dim list As New List(Of LeaveType)
            For Each row As DataRow In dt.Rows
                list.Add(Map(row))
            Next
            Return list
        End Function

        Public Shared Function GetAllIncludingInactive() As List(Of LeaveType)
            Dim dt As DataTable = DbHelper.ExecuteTable(
                "SELECT leave_type_id, leave_code, leave_name, pay_rate, quota_basis, annual_quota_days, min_unit, gender_limit, require_proof, is_active " &
                "FROM leave_types ORDER BY sort_order, leave_type_id")
            Dim list As New List(Of LeaveType)
            For Each row As DataRow In dt.Rows
                list.Add(Map(row))
            Next
            Return list
        End Function

        Public Shared Sub SetActive(leaveTypeId As Integer, isActive As Boolean)
            DbHelper.ExecuteNonQuery("UPDATE leave_types SET is_active=@Active WHERE leave_type_id=@Id",
                DbHelper.P("@Active", isActive), DbHelper.P("@Id", leaveTypeId))
        End Sub

        Public Shared Function GetById(leaveTypeId As Integer) As LeaveType
            Dim dt As DataTable = DbHelper.ExecuteTable(
                "SELECT leave_type_id, leave_code, leave_name, pay_rate, quota_basis, annual_quota_days, min_unit, gender_limit, require_proof, is_active " &
                "FROM leave_types WHERE leave_type_id=@Id", DbHelper.P("@Id", leaveTypeId))
            If dt.Rows.Count = 0 Then Return Nothing
            Return Map(dt.Rows(0))
        End Function

        Public Shared Function GetAnnualLeaveRules() As List(Of AnnualLeaveRule)
            Dim dt As DataTable = DbHelper.ExecuteTable(
                "SELECT rule_id, seniority_min_months, seniority_max_months, entitled_days FROM annual_leave_rules ORDER BY seniority_min_months")
            Dim list As New List(Of AnnualLeaveRule)
            For Each row As DataRow In dt.Rows
                list.Add(New AnnualLeaveRule() With {
                    .RuleId = CInt(row("rule_id")),
                    .SeniorityMinMonths = CInt(row("seniority_min_months")),
                    .SeniorityMaxMonths = If(IsDBNull(row("seniority_max_months")), CType(Nothing, Integer?), CInt(row("seniority_max_months"))),
                    .EntitledDays = CDec(row("entitled_days"))
                })
            Next
            Return list
        End Function

        Private Shared Function Map(row As DataRow) As LeaveType
            Return New LeaveType() With {
                .LeaveTypeId = CInt(row("leave_type_id")),
                .LeaveCode = row("leave_code").ToString(),
                .LeaveName = row("leave_name").ToString(),
                .PayRate = CDec(row("pay_rate")),
                .QuotaBasis = row("quota_basis").ToString(),
                .AnnualQuotaDays = If(IsDBNull(row("annual_quota_days")), CType(Nothing, Decimal?), CDec(row("annual_quota_days"))),
                .MinUnit = row("min_unit").ToString(),
                .GenderLimit = row("gender_limit").ToString(),
                .RequireProof = CBool(row("require_proof")),
                .IsActive = CBool(row("is_active"))
            }
        End Function

    End Class

End Namespace
