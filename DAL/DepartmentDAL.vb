Imports System.Data
Imports LeaveManagementSystem.Models

Namespace DAL

    Public Class DepartmentDAL

        Public Shared Function GetAll() As List(Of Department)
            Dim sql As String = "SELECT d.dept_id, d.dept_code, d.dept_name, d.parent_dept_id, d.manager_emp_id, d.sort_order, d.is_active, m.full_name AS manager_name " &
                                 "FROM departments d LEFT JOIN employees m ON m.emp_id = d.manager_emp_id ORDER BY d.sort_order, d.dept_id"
            Dim dt As DataTable = DbHelper.ExecuteTable(sql)
            Dim list As New List(Of Department)
            For Each row As DataRow In dt.Rows
                list.Add(Map(row))
            Next
            Return list
        End Function

        Public Shared Function GetById(deptId As Integer) As Department
            Dim sql As String = "SELECT d.dept_id, d.dept_code, d.dept_name, d.parent_dept_id, d.manager_emp_id, d.sort_order, d.is_active, m.full_name AS manager_name " &
                                 "FROM departments d LEFT JOIN employees m ON m.emp_id = d.manager_emp_id WHERE d.dept_id=@Id"
            Dim dt As DataTable = DbHelper.ExecuteTable(sql, DbHelper.P("@Id", deptId))
            If dt.Rows.Count = 0 Then Return Nothing
            Return Map(dt.Rows(0))
        End Function

        Public Shared Sub Add(deptCode As String, deptName As String)
            DbHelper.ExecuteNonQuery("INSERT INTO departments (dept_code, dept_name) VALUES (@Code, @Name)",
                DbHelper.P("@Code", deptCode), DbHelper.P("@Name", deptName))
        End Sub

        Public Shared Sub UpdateManager(deptId As Integer, managerEmpId As Integer?)
            DbHelper.ExecuteNonQuery("UPDATE departments SET manager_emp_id=@Mgr, updated_at=GETDATE() WHERE dept_id=@Id",
                DbHelper.P("@Mgr", managerEmpId), DbHelper.P("@Id", deptId))
        End Sub

        Public Shared Sub Delete(deptId As Integer)
            DbHelper.ExecuteNonQuery("DELETE FROM departments WHERE dept_id=@Id", DbHelper.P("@Id", deptId))
        End Sub

        Private Shared Function Map(row As DataRow) As Department
            Return New Department() With {
                .DeptId = CInt(row("dept_id")),
                .DeptCode = row("dept_code").ToString(),
                .DeptName = row("dept_name").ToString(),
                .ParentDeptId = If(IsDBNull(row("parent_dept_id")), CType(Nothing, Integer?), CInt(row("parent_dept_id"))),
                .ManagerEmpId = If(IsDBNull(row("manager_emp_id")), CType(Nothing, Integer?), CInt(row("manager_emp_id"))),
                .ManagerName = If(IsDBNull(row("manager_name")), "", row("manager_name").ToString()),
                .SortOrder = CInt(row("sort_order")),
                .IsActive = CBool(row("is_active"))
            }
        End Function

    End Class

End Namespace
