Imports System.Data
Imports LeaveManagementSystem.Models

Namespace DAL

    ''' <summary>
    ''' 通用簽核流程引擎：依 approval_flows/approval_flow_steps 設定，解析簽核人並推進 approval_tasks。
    ''' 本次僅套用於請假(form_type='leave')。
    ''' </summary>
    Public Class ApprovalDAL

        ' ---------- 流程設定 (Admin 管理用) ----------

        Public Shared Function GetFlows() As List(Of ApprovalFlow)
            Dim sql As String = "SELECT f.flow_id, f.flow_name, f.form_type, f.dept_id, d.dept_name, f.is_active " &
                                 "FROM approval_flows f LEFT JOIN departments d ON d.dept_id = f.dept_id ORDER BY f.flow_id"
            Dim dt As DataTable = DbHelper.ExecuteTable(sql)
            Dim list As New List(Of ApprovalFlow)
            For Each row As DataRow In dt.Rows
                list.Add(New ApprovalFlow() With {
                    .FlowId = CInt(row("flow_id")), .FlowName = row("flow_name").ToString(), .FormType = row("form_type").ToString(),
                    .DeptId = If(IsDBNull(row("dept_id")), CType(Nothing, Integer?), CInt(row("dept_id"))),
                    .DeptName = If(IsDBNull(row("dept_name")), "（全公司預設）", row("dept_name").ToString()),
                    .IsActive = CBool(row("is_active"))
                })
            Next
            Return list
        End Function

        Public Shared Function CreateFlow(flowName As String, formType As String, deptId As Integer?) As Integer
            Dim sql As String = "INSERT INTO approval_flows (flow_name, form_type, dept_id) VALUES (@Name, @Type, @Dept); SELECT SCOPE_IDENTITY();"
            Return CInt(DbHelper.ExecuteScalar(sql, DbHelper.P("@Name", flowName), DbHelper.P("@Type", formType), DbHelper.P("@Dept", deptId)))
        End Function

        Public Shared Sub DeleteFlow(flowId As Integer)
            DbHelper.ExecuteNonQuery("DELETE FROM approval_flow_steps WHERE flow_id=@Id", DbHelper.P("@Id", flowId))
            DbHelper.ExecuteNonQuery("DELETE FROM approval_flows WHERE flow_id=@Id", DbHelper.P("@Id", flowId))
        End Sub

        Public Shared Function GetSteps(flowId As Integer) As List(Of ApprovalFlowStep)
            Dim sql As String = "SELECT s.step_id, s.flow_id, s.step_order, s.approver_type, s.approver_emp_id, e.full_name AS approver_name, " &
                                 "s.approver_position_level, s.condition_min_hours " &
                                 "FROM approval_flow_steps s LEFT JOIN employees e ON e.emp_id = s.approver_emp_id " &
                                 "WHERE s.flow_id=@FlowId ORDER BY s.step_order"
            Dim dt As DataTable = DbHelper.ExecuteTable(sql, DbHelper.P("@FlowId", flowId))
            Dim list As New List(Of ApprovalFlowStep)
            For Each row As DataRow In dt.Rows
                list.Add(New ApprovalFlowStep() With {
                    .StepId = CInt(row("step_id")), .FlowId = CInt(row("flow_id")), .StepOrder = CInt(row("step_order")),
                    .ApproverType = row("approver_type").ToString(),
                    .ApproverEmpId = If(IsDBNull(row("approver_emp_id")), CType(Nothing, Integer?), CInt(row("approver_emp_id"))),
                    .ApproverEmpName = If(IsDBNull(row("approver_name")), "", row("approver_name").ToString()),
                    .ApproverPositionLevel = If(IsDBNull(row("approver_position_level")), CType(Nothing, Integer?), CInt(row("approver_position_level"))),
                    .ConditionMinHours = If(IsDBNull(row("condition_min_hours")), CType(Nothing, Decimal?), CDec(row("condition_min_hours")))
                })
            Next
            Return list
        End Function

        Public Shared Sub AddStep(flowId As Integer, stepOrder As Integer, approverType As String, approverEmpId As Integer?, approverPositionLevel As Integer?)
            DbHelper.ExecuteNonQuery(
                "INSERT INTO approval_flow_steps (flow_id, step_order, approver_type, approver_emp_id, approver_position_level) VALUES (@Flow, @Order, @Type, @Emp, @Level)",
                DbHelper.P("@Flow", flowId), DbHelper.P("@Order", stepOrder), DbHelper.P("@Type", approverType),
                DbHelper.P("@Emp", approverEmpId), DbHelper.P("@Level", approverPositionLevel))
        End Sub

        Public Shared Sub DeleteStep(stepId As Integer)
            DbHelper.ExecuteNonQuery("DELETE FROM approval_flow_steps WHERE step_id=@Id", DbHelper.P("@Id", stepId))
        End Sub

        ' ---------- 流程解析 ----------

        Private Shared Function ResolveFlow(deptId As Integer?, formType As String) As ApprovalFlow
            If deptId.HasValue Then
                Dim deptFlows = GetFlows().FindAll(Function(f) f.FormType = formType AndAlso f.IsActive AndAlso f.DeptId.HasValue AndAlso f.DeptId.Value = deptId.Value)
                If deptFlows.Count > 0 Then Return deptFlows(0)
            End If
            Dim defaultFlows = GetFlows().FindAll(Function(f) f.FormType = formType AndAlso f.IsActive AndAlso Not f.DeptId.HasValue)
            If defaultFlows.Count > 0 Then Return defaultFlows(0)
            Return Nothing
        End Function

        Private Shared Function ResolveApprover(flowStep As ApprovalFlowStep, requesterEmpId As Integer, requesterDeptId As Integer?) As Integer?
            Select Case flowStep.ApproverType
                Case "direct_manager"
                    Dim emp = EmployeeDAL.GetById(requesterEmpId)
                    If emp IsNot Nothing AndAlso emp.DirectManagerId.HasValue Then Return emp.DirectManagerId.Value
                    Return ResolveDeptManager(requesterDeptId)

                Case "dept_manager"
                    Return ResolveDeptManager(requesterDeptId)

                Case "specific_employee"
                    Return flowStep.ApproverEmpId

                Case "position_level"
                    Return ResolveByPositionLevel(requesterDeptId, requesterEmpId, flowStep.ApproverPositionLevel.GetValueOrDefault())

                Case "hr"
                    Return ResolveHr()

                Case Else
                    Return Nothing
            End Select
        End Function

        Private Shared Function ResolveDeptManager(deptId As Integer?) As Integer?
            If Not deptId.HasValue Then Return ResolveHr()
            Dim dept = DepartmentDAL.GetById(deptId.Value)
            If dept IsNot Nothing AndAlso dept.ManagerEmpId.HasValue Then Return dept.ManagerEmpId.Value
            Return ResolveHr()
        End Function

        Private Shared Function ResolveByPositionLevel(deptId As Integer?, excludeEmpId As Integer, minLevel As Integer) As Integer?
            Dim sql As String = "SELECT TOP 1 e.emp_id FROM employees e JOIN positions p ON p.position_id = e.position_id " &
                                 "WHERE p.position_level >= @Level AND e.emp_id <> @Exclude AND e.emp_status IN ('active','probation') " &
                                 If(deptId.HasValue, "AND e.dept_id = @Dept ", "") &
                                 "ORDER BY p.position_level ASC"
            Dim ps As New List(Of System.Data.SqlClient.SqlParameter) From {
                DbHelper.P("@Level", minLevel), DbHelper.P("@Exclude", excludeEmpId)
            }
            If deptId.HasValue Then ps.Add(DbHelper.P("@Dept", deptId.Value))
            Dim result As Object = DbHelper.ExecuteScalar(sql, ps.ToArray())
            If result Is Nothing OrElse IsDBNull(result) Then Return ResolveHr()
            Return CInt(result)
        End Function

        Private Shared Function ResolveHr() As Integer?
            Dim result As Object = DbHelper.ExecuteScalar(
                "SELECT TOP 1 u.emp_id FROM user_accounts u JOIN employees e ON e.emp_id = u.emp_id " &
                "WHERE u.role='hr' AND u.is_active=1 AND e.emp_status <> 'resigned' ORDER BY u.emp_id")
            If result Is Nothing OrElse IsDBNull(result) Then Return Nothing
            Return CInt(result)
        End Function

        ' ---------- 送簽 / 簽核 ----------

        Public Shared Function SubmitForApproval(leaveRequestId As Long, requesterEmpId As Integer, requesterDeptId As Integer?, totalHours As Decimal) As Boolean
            Dim flow = ResolveFlow(requesterDeptId, "leave")
            If flow Is Nothing Then Return False

            Dim steps = GetSteps(flow.FlowId).FindAll(Function(s) Not s.ConditionMinHours.HasValue OrElse totalHours >= s.ConditionMinHours.Value)
            If steps.Count = 0 Then Return False

            Dim firstStep = steps(0)
            Dim approverEmpId = ResolveApprover(firstStep, requesterEmpId, requesterDeptId)
            If Not approverEmpId.HasValue Then Return False

            CreateTask(leaveRequestId, firstStep.StepOrder, approverEmpId.Value)
            Return True
        End Function

        Private Shared Sub CreateTask(leaveRequestId As Long, stepOrder As Integer, approverEmpId As Integer)
            DbHelper.ExecuteNonQuery(
                "INSERT INTO approval_tasks (form_type, form_id, step_order, approver_emp_id, action) VALUES ('leave', @FormId, @Order, @Approver, 'pending')",
                DbHelper.P("@FormId", leaveRequestId), DbHelper.P("@Order", stepOrder), DbHelper.P("@Approver", approverEmpId))
        End Sub

        Public Shared Function GetMyPendingTasks(approverEmpId As Integer) As List(Of ApprovalTask)
            Dim sql As String = "SELECT t.task_id, t.form_type, t.form_id, t.step_order, t.approver_emp_id, t.action, t.comment, t.acted_at, t.created_at, " &
                                 "r.request_no, e.full_name AS employee_name, d.dept_name, lt.leave_name, r.start_datetime, r.end_datetime, r.total_hours, r.reason " &
                                 "FROM approval_tasks t " &
                                 "JOIN leave_requests r ON r.leave_request_id = t.form_id AND t.form_type = 'leave' " &
                                 "JOIN employees e ON e.emp_id = r.emp_id " &
                                 "LEFT JOIN departments d ON d.dept_id = e.dept_id " &
                                 "JOIN leave_types lt ON lt.leave_type_id = r.leave_type_id " &
                                 "WHERE t.approver_emp_id=@Approver AND t.action='pending' ORDER BY t.created_at"
            Dim dt As DataTable = DbHelper.ExecuteTable(sql, DbHelper.P("@Approver", approverEmpId))
            Dim list As New List(Of ApprovalTask)
            For Each row As DataRow In dt.Rows
                list.Add(New ApprovalTask() With {
                    .TaskId = CLng(row("task_id")), .FormType = row("form_type").ToString(), .FormId = CLng(row("form_id")),
                    .StepOrder = CInt(row("step_order")), .ApproverEmpId = CInt(row("approver_emp_id")), .Action = row("action").ToString(),
                    .Comment = If(IsDBNull(row("comment")), "", row("comment").ToString()),
                    .ActedAt = If(IsDBNull(row("acted_at")), CType(Nothing, Date?), CDate(row("acted_at"))),
                    .CreatedAt = CDate(row("created_at")),
                    .RequestNo = row("request_no").ToString(), .EmployeeName = row("employee_name").ToString(),
                    .DeptName = If(IsDBNull(row("dept_name")), "", row("dept_name").ToString()), .LeaveName = row("leave_name").ToString(),
                    .StartDatetime = CDate(row("start_datetime")), .EndDatetime = CDate(row("end_datetime")),
                    .TotalHours = CDec(row("total_hours")), .Reason = If(IsDBNull(row("reason")), "", row("reason").ToString())
                })
            Next
            Return list
        End Function

        Public Shared Function CountMyPendingTasks(approverEmpId As Integer) As Integer
            Return CInt(DbHelper.ExecuteScalar("SELECT COUNT(*) FROM approval_tasks WHERE approver_emp_id=@Id AND action='pending'", DbHelper.P("@Id", approverEmpId)))
        End Function

        Public Shared Function Approve(taskId As Long, actingEmpId As Integer, comment As String) As Boolean
            Dim task = GetTask(taskId)
            If task Is Nothing OrElse task.Action <> "pending" OrElse task.ApproverEmpId <> actingEmpId Then Return False

            DbHelper.ExecuteNonQuery("UPDATE approval_tasks SET action='approved', comment=@Comment, acted_at=GETDATE() WHERE task_id=@Id",
                DbHelper.P("@Comment", comment), DbHelper.P("@Id", taskId))

            Dim req = LeaveRequestDAL.GetById(task.FormId)
            If req Is Nothing Then Return True

            Dim flow = ResolveFlow(req.DeptId, "leave")
            Dim nextStep As ApprovalFlowStep = Nothing
            If flow IsNot Nothing Then
                Dim steps = GetSteps(flow.FlowId).FindAll(Function(s) Not s.ConditionMinHours.HasValue OrElse req.TotalHours >= s.ConditionMinHours.Value)
                For Each s In steps
                    If s.StepOrder > task.StepOrder Then
                        nextStep = s
                        Exit For
                    End If
                Next
            End If

            If nextStep IsNot Nothing Then
                Dim nextApprover = ResolveApprover(nextStep, req.EmpId, req.DeptId)
                If nextApprover.HasValue Then
                    CreateTask(req.LeaveRequestId, nextStep.StepOrder, nextApprover.Value)
                    Return True
                End If
            End If

            ' 沒有下一關：最終核准
            LeaveRequestDAL.SetStatus(req.LeaveRequestId, "approved")
            Dim lt = LeaveTypeDAL.GetById(req.LeaveTypeId)
            If lt IsNot Nothing AndAlso lt.RequiresQuota Then
                LeaveBalanceDAL.ReleasePendingToUsed(req.EmpId, req.LeaveTypeId, req.StartDatetime.Year, req.TotalHours)
            End If
            Return True
        End Function

        Public Shared Function Reject(taskId As Long, actingEmpId As Integer, comment As String) As Boolean
            Dim task = GetTask(taskId)
            If task Is Nothing OrElse task.Action <> "pending" OrElse task.ApproverEmpId <> actingEmpId Then Return False

            DbHelper.ExecuteNonQuery("UPDATE approval_tasks SET action='rejected', comment=@Comment, acted_at=GETDATE() WHERE task_id=@Id",
                DbHelper.P("@Comment", comment), DbHelper.P("@Id", taskId))

            Dim req = LeaveRequestDAL.GetById(task.FormId)
            If req Is Nothing Then Return True

            LeaveRequestDAL.SetStatus(req.LeaveRequestId, "rejected")
            Dim lt = LeaveTypeDAL.GetById(req.LeaveTypeId)
            If lt IsNot Nothing AndAlso lt.RequiresQuota Then
                LeaveBalanceDAL.ReleasePending(req.EmpId, req.LeaveTypeId, req.StartDatetime.Year, req.TotalHours)
            End If
            Return True
        End Function

        Private Shared Function GetTask(taskId As Long) As ApprovalTask
            Dim dt As DataTable = DbHelper.ExecuteTable(
                "SELECT task_id, form_type, form_id, step_order, approver_emp_id, action FROM approval_tasks WHERE task_id=@Id", DbHelper.P("@Id", taskId))
            If dt.Rows.Count = 0 Then Return Nothing
            Dim row = dt.Rows(0)
            Return New ApprovalTask() With {
                .TaskId = CLng(row("task_id")), .FormType = row("form_type").ToString(), .FormId = CLng(row("form_id")),
                .StepOrder = CInt(row("step_order")), .ApproverEmpId = CInt(row("approver_emp_id")), .Action = row("action").ToString()
            }
        End Function

        ''' <summary>員工取消申請時，一併撤回尚未處理的簽核任務。</summary>
        Public Shared Sub WithdrawTasksForRequest(leaveRequestId As Long)
            DbHelper.ExecuteNonQuery(
                "UPDATE approval_tasks SET action='returned', acted_at=GETDATE() WHERE form_type='leave' AND form_id=@Id AND action='pending'",
                DbHelper.P("@Id", leaveRequestId))
        End Sub

        ' ---------- 我最近的申請簽核軌跡 (員工用) ----------

        Public Shared Function GetTaskHistoryForRequest(leaveRequestId As Long) As List(Of ApprovalTask)
            Dim sql As String = "SELECT t.task_id, t.form_type, t.form_id, t.step_order, t.approver_emp_id, t.action, t.comment, t.acted_at, t.created_at, e.full_name AS employee_name " &
                                 "FROM approval_tasks t JOIN employees e ON e.emp_id = t.approver_emp_id " &
                                 "WHERE t.form_type='leave' AND t.form_id=@Id ORDER BY t.step_order"
            Dim dt As DataTable = DbHelper.ExecuteTable(sql, DbHelper.P("@Id", leaveRequestId))
            Dim list As New List(Of ApprovalTask)
            For Each row As DataRow In dt.Rows
                list.Add(New ApprovalTask() With {
                    .TaskId = CLng(row("task_id")), .StepOrder = CInt(row("step_order")), .ApproverEmpId = CInt(row("approver_emp_id")),
                    .Action = row("action").ToString(), .Comment = If(IsDBNull(row("comment")), "", row("comment").ToString()),
                    .ActedAt = If(IsDBNull(row("acted_at")), CType(Nothing, Date?), CDate(row("acted_at"))),
                    .EmployeeName = row("employee_name").ToString()
                })
            Next
            Return list
        End Function

    End Class

End Namespace
