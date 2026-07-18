Imports System.Data
Imports LeaveManagementSystem.Models
Imports LeaveManagementSystem.BLL

Namespace DAL

    Public Class AccountDAL

        Public Shared Function Authenticate(username As String, password As String) As UserAccount
            Dim sql As String = "SELECT u.user_id, u.emp_id, u.username, u.password_hash, u.role, u.is_active, " &
                                 "e.full_name, e.dept_id, d.dept_name, e.hire_date, e.emp_status " &
                                 "FROM user_accounts u JOIN employees e ON e.emp_id = u.emp_id LEFT JOIN departments d ON d.dept_id = e.dept_id " &
                                 "WHERE u.username = @Username AND u.is_active = 1 AND e.emp_status <> 'resigned'"
            Dim dt As DataTable = DbHelper.ExecuteTable(sql, DbHelper.P("@Username", username))
            If dt.Rows.Count = 0 Then Return Nothing

            Dim row As DataRow = dt.Rows(0)
            If Not PasswordHelper.VerifyPassword(password, row("password_hash").ToString()) Then Return Nothing

            DbHelper.ExecuteNonQuery("UPDATE user_accounts SET last_login_at=GETDATE() WHERE user_id=@Id", DbHelper.P("@Id", CInt(row("user_id"))))

            Return Map(row)
        End Function

        Public Shared Function GetByEmpId(empId As Integer) As UserAccount
            Dim sql As String = "SELECT u.user_id, u.emp_id, u.username, u.password_hash, u.role, u.is_active, " &
                                 "e.full_name, e.dept_id, d.dept_name, e.hire_date, e.emp_status " &
                                 "FROM user_accounts u JOIN employees e ON e.emp_id = u.emp_id LEFT JOIN departments d ON d.dept_id = e.dept_id " &
                                 "WHERE u.emp_id = @EmpId"
            Dim dt As DataTable = DbHelper.ExecuteTable(sql, DbHelper.P("@EmpId", empId))
            If dt.Rows.Count = 0 Then Return Nothing
            Return Map(dt.Rows(0))
        End Function

        Public Shared Function UsernameExists(username As String) As Boolean
            Return CInt(DbHelper.ExecuteScalar("SELECT COUNT(*) FROM user_accounts WHERE username=@U", DbHelper.P("@U", username))) > 0
        End Function

        Public Shared Sub ResetPassword(empId As Integer, newPassword As String)
            Dim hash As String = PasswordHelper.HashPassword(newPassword)
            DbHelper.ExecuteNonQuery("UPDATE user_accounts SET password_hash=@Hash WHERE emp_id=@EmpId",
                DbHelper.P("@Hash", hash), DbHelper.P("@EmpId", empId))
        End Sub

        Public Shared Sub UpdateRole(empId As Integer, role As String)
            DbHelper.ExecuteNonQuery("UPDATE user_accounts SET role=@Role WHERE emp_id=@EmpId",
                DbHelper.P("@Role", role), DbHelper.P("@EmpId", empId))
        End Sub

        Public Shared Sub SetActive(empId As Integer, isActive As Boolean)
            DbHelper.ExecuteNonQuery("UPDATE user_accounts SET is_active=@Active WHERE emp_id=@EmpId",
                DbHelper.P("@Active", isActive), DbHelper.P("@EmpId", empId))
        End Sub

        Private Shared Function Map(row As DataRow) As UserAccount
            Return New UserAccount() With {
                .UserId = CInt(row("user_id")),
                .EmpId = CInt(row("emp_id")),
                .Username = row("username").ToString(),
                .Role = row("role").ToString(),
                .IsActive = CBool(row("is_active")),
                .FullName = row("full_name").ToString(),
                .DeptId = If(IsDBNull(row("dept_id")), CType(Nothing, Integer?), CInt(row("dept_id"))),
                .DeptName = If(IsDBNull(row("dept_name")), "", row("dept_name").ToString()),
                .HireDate = CDate(row("hire_date")),
                .EmpStatus = row("emp_status").ToString()
            }
        End Function

    End Class

End Namespace
