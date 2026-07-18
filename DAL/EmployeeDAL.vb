Imports System.Data
Imports LeaveManagementSystem.Models
Imports LeaveManagementSystem.BLL

Namespace DAL

    Public Class EmployeeDAL

        Private Const BaseSelect As String =
            "SELECT e.emp_id, e.emp_no, e.full_name, e.gender, e.birth_date, e.dept_id, d.dept_name, e.position_id, p.position_name, " &
            "e.direct_manager_id, e.hire_date, e.employment_type, e.leave_year_basis, e.weekly_work_hours, e.email, e.mobile, e.emp_status " &
            "FROM employees e LEFT JOIN departments d ON d.dept_id = e.dept_id LEFT JOIN positions p ON p.position_id = e.position_id "

        Public Shared Function GetAll() As List(Of Employee)
            Dim dt As DataTable = DbHelper.ExecuteTable(BaseSelect & " ORDER BY e.emp_no")
            Dim list As New List(Of Employee)
            For Each row As DataRow In dt.Rows
                list.Add(Map(row))
            Next
            Return list
        End Function

        Public Shared Function GetById(empId As Integer) As Employee
            Dim dt As DataTable = DbHelper.ExecuteTable(BaseSelect & " WHERE e.emp_id=@Id", DbHelper.P("@Id", empId))
            If dt.Rows.Count = 0 Then Return Nothing
            Return Map(dt.Rows(0))
        End Function

        Public Shared Function EmpNoExists(empNo As String) As Boolean
            Return CInt(DbHelper.ExecuteScalar("SELECT COUNT(*) FROM employees WHERE emp_no=@No", DbHelper.P("@No", empNo))) > 0
        End Function

        ''' <summary>建立員工資料與登入帳號。</summary>
        Public Shared Function CreateEmployeeWithAccount(empNo As String, fullName As String, gender As String,
                deptId As Integer?, positionId As Integer?, directManagerId As Integer?, hireDate As Date,
                email As String, username As String, password As String, role As String) As Integer

            Dim sql As String = "INSERT INTO employees (emp_no, full_name, gender, dept_id, position_id, direct_manager_id, hire_date, email, emp_status) " &
                                 "VALUES (@No, @Name, @Gender, @Dept, @Pos, @Mgr, @Hire, @Email, 'active'); SELECT SCOPE_IDENTITY();"
            Dim empId As Integer = CInt(DbHelper.ExecuteScalar(sql,
                DbHelper.P("@No", empNo), DbHelper.P("@Name", fullName), DbHelper.P("@Gender", gender),
                DbHelper.P("@Dept", deptId), DbHelper.P("@Pos", positionId), DbHelper.P("@Mgr", directManagerId),
                DbHelper.P("@Hire", hireDate), DbHelper.P("@Email", email)))

            Dim hash As String = PasswordHelper.HashPassword(password)
            DbHelper.ExecuteNonQuery(
                "INSERT INTO user_accounts (emp_id, username, password_hash, role) VALUES (@EmpId, @User, @Hash, @Role)",
                DbHelper.P("@EmpId", empId), DbHelper.P("@User", username), DbHelper.P("@Hash", hash), DbHelper.P("@Role", role))

            Return empId
        End Function

        Public Shared Sub UpdateEmployee(empId As Integer, fullName As String, gender As String, deptId As Integer?,
                positionId As Integer?, directManagerId As Integer?, hireDate As Date, email As String, empStatus As String)
            DbHelper.ExecuteNonQuery(
                "UPDATE employees SET full_name=@Name, gender=@Gender, dept_id=@Dept, position_id=@Pos, direct_manager_id=@Mgr, " &
                "hire_date=@Hire, email=@Email, emp_status=@Status, updated_at=GETDATE() WHERE emp_id=@Id",
                DbHelper.P("@Name", fullName), DbHelper.P("@Gender", gender), DbHelper.P("@Dept", deptId),
                DbHelper.P("@Pos", positionId), DbHelper.P("@Mgr", directManagerId), DbHelper.P("@Hire", hireDate),
                DbHelper.P("@Email", email), DbHelper.P("@Status", empStatus), DbHelper.P("@Id", empId))
        End Sub

        Private Shared Function Map(row As DataRow) As Employee
            Return New Employee() With {
                .EmpId = CInt(row("emp_id")),
                .EmpNo = row("emp_no").ToString(),
                .FullName = row("full_name").ToString(),
                .Gender = If(IsDBNull(row("gender")), "", row("gender").ToString()),
                .BirthDate = If(IsDBNull(row("birth_date")), CType(Nothing, Date?), CDate(row("birth_date"))),
                .DeptId = If(IsDBNull(row("dept_id")), CType(Nothing, Integer?), CInt(row("dept_id"))),
                .DeptName = If(IsDBNull(row("dept_name")), "", row("dept_name").ToString()),
                .PositionId = If(IsDBNull(row("position_id")), CType(Nothing, Integer?), CInt(row("position_id"))),
                .PositionName = If(IsDBNull(row("position_name")), "", row("position_name").ToString()),
                .DirectManagerId = If(IsDBNull(row("direct_manager_id")), CType(Nothing, Integer?), CInt(row("direct_manager_id"))),
                .HireDate = CDate(row("hire_date")),
                .EmploymentType = row("employment_type").ToString(),
                .LeaveYearBasis = row("leave_year_basis").ToString(),
                .WeeklyWorkHours = CDec(row("weekly_work_hours")),
                .Email = If(IsDBNull(row("email")), "", row("email").ToString()),
                .Mobile = If(IsDBNull(row("mobile")), "", row("mobile").ToString()),
                .EmpStatus = row("emp_status").ToString()
            }
        End Function

    End Class

End Namespace
