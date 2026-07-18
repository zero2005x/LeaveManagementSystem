Imports System.Data
Imports System.Data.SqlClient
Imports LeaveManagementSystem.Models

Namespace DAL

    Public Class LeaveRequestDAL

        Private Const BaseSelect As String =
            "SELECT r.leave_request_id, r.request_no, r.emp_id, e.full_name AS employee_name, e.dept_id, d.dept_name, " &
            "r.leave_type_id, lt.leave_name, r.start_datetime, r.end_datetime, r.total_hours, r.total_days, r.reason, r.approval_status, r.applied_at " &
            "FROM leave_requests r " &
            "JOIN employees e ON e.emp_id = r.emp_id " &
            "LEFT JOIN departments d ON d.dept_id = e.dept_id " &
            "JOIN leave_types lt ON lt.leave_type_id = r.leave_type_id "

        Public Shared Function Create(empId As Integer, leaveTypeId As Integer, startDate As Date, endDate As Date, totalHours As Decimal, totalDays As Decimal, reason As String) As Long
            Dim sql As String = "INSERT INTO leave_requests (request_no, emp_id, leave_type_id, start_datetime, end_datetime, total_hours, total_days, reason, approval_status) " &
                                 "VALUES ('PENDING', @Emp, @Type, @Start, @End, @Hours, @Days, @Reason, 'pending'); SELECT SCOPE_IDENTITY();"
            Dim newId As Long = CLng(DbHelper.ExecuteScalar(sql,
                DbHelper.P("@Emp", empId), DbHelper.P("@Type", leaveTypeId), DbHelper.P("@Start", startDate),
                DbHelper.P("@End", endDate.AddDays(1).AddSeconds(-1)), DbHelper.P("@Hours", totalHours), DbHelper.P("@Days", totalDays), DbHelper.P("@Reason", reason)))

            Dim requestNo As String = "LV" & DateTime.Now.ToString("yyyyMMdd") & "-" & newId.ToString("D4")
            DbHelper.ExecuteNonQuery("UPDATE leave_requests SET request_no=@No WHERE leave_request_id=@Id",
                DbHelper.P("@No", requestNo), DbHelper.P("@Id", newId))

            Return newId
        End Function

        Public Shared Function GetById(leaveRequestId As Long) As LeaveRequestModel
            Dim dt As DataTable = DbHelper.ExecuteTable(BaseSelect & " WHERE r.leave_request_id=@Id", DbHelper.P("@Id", leaveRequestId))
            If dt.Rows.Count = 0 Then Return Nothing
            Return Map(dt.Rows(0))
        End Function

        Public Shared Function GetByEmployee(empId As Integer) As List(Of LeaveRequestModel)
            Dim dt As DataTable = DbHelper.ExecuteTable(BaseSelect & " WHERE r.emp_id=@Emp ORDER BY r.applied_at DESC", DbHelper.P("@Emp", empId))
            Dim list As New List(Of LeaveRequestModel)
            For Each row As DataRow In dt.Rows
                list.Add(Map(row))
            Next
            Return list
        End Function

        Public Shared Function GetApprovedInRange(startDate As Date, endDate As Date, Optional deptId As Integer? = Nothing) As List(Of LeaveRequestModel)
            Dim sql As String = BaseSelect & " WHERE r.approval_status='approved' AND r.start_datetime <= @End AND r.end_datetime >= @Start"
            Dim ps As New List(Of SqlParameter) From {DbHelper.P("@Start", startDate), DbHelper.P("@End", endDate)}
            If deptId.HasValue Then
                sql &= " AND e.dept_id = @DeptId"
                ps.Add(DbHelper.P("@DeptId", deptId.Value))
            End If
            sql &= " ORDER BY r.start_datetime"
            Dim dt As DataTable = DbHelper.ExecuteTable(sql, ps.ToArray())
            Dim list As New List(Of LeaveRequestModel)
            For Each row As DataRow In dt.Rows
                list.Add(Map(row))
            Next
            Return list
        End Function

        Public Shared Sub Cancel(leaveRequestId As Long, empId As Integer)
            DbHelper.ExecuteNonQuery(
                "UPDATE leave_requests SET approval_status='cancelled', updated_at=GETDATE() WHERE leave_request_id=@Id AND emp_id=@Emp AND approval_status='pending'",
                DbHelper.P("@Id", leaveRequestId), DbHelper.P("@Emp", empId))
        End Sub

        Public Shared Sub SetStatus(leaveRequestId As Long, status As String)
            DbHelper.ExecuteNonQuery("UPDATE leave_requests SET approval_status=@Status, updated_at=GETDATE() WHERE leave_request_id=@Id",
                DbHelper.P("@Status", status), DbHelper.P("@Id", leaveRequestId))
        End Sub

        Private Shared Function Map(row As DataRow) As LeaveRequestModel
            Return New LeaveRequestModel() With {
                .LeaveRequestId = CLng(row("leave_request_id")),
                .RequestNo = row("request_no").ToString(),
                .EmpId = CInt(row("emp_id")),
                .EmployeeName = row("employee_name").ToString(),
                .DeptId = If(IsDBNull(row("dept_id")), CType(Nothing, Integer?), CInt(row("dept_id"))),
                .DeptName = If(IsDBNull(row("dept_name")), "", row("dept_name").ToString()),
                .LeaveTypeId = CInt(row("leave_type_id")),
                .LeaveName = row("leave_name").ToString(),
                .StartDatetime = CDate(row("start_datetime")),
                .EndDatetime = CDate(row("end_datetime")),
                .TotalHours = CDec(row("total_hours")),
                .TotalDays = If(IsDBNull(row("total_days")), CType(Nothing, Decimal?), CDec(row("total_days"))),
                .Reason = If(IsDBNull(row("reason")), "", row("reason").ToString()),
                .ApprovalStatus = row("approval_status").ToString(),
                .AppliedAt = CDate(row("applied_at"))
            }
        End Function

    End Class

End Namespace
