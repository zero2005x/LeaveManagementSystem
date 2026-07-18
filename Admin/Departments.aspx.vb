Imports LeaveManagementSystem.Common
Imports LeaveManagementSystem.DAL
Imports System.Web.UI.WebControls

Public Class Admin_Departments
    Inherits AdminBasePage

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            BindGrid()
        End If
    End Sub

    Private Sub BindGrid()
        gvDepts.DataSource = DepartmentDAL.GetAll()
        gvDepts.DataBind()
    End Sub

    Protected Sub gvDepts_RowDataBound(sender As Object, e As GridViewRowEventArgs) Handles gvDepts.RowDataBound
        If e.Row.RowType <> DataControlRowType.DataRow Then Return

        Dim dept As LeaveManagementSystem.Models.Department = CType(e.Row.DataItem, LeaveManagementSystem.Models.Department)
        Dim ddl As DropDownList = CType(e.Row.FindControl("ddlManager"), DropDownList)

        Dim candidates = EmployeeDAL.GetAll().FindAll(Function(emp) emp.EmpStatus <> "resigned")
        ddl.Items.Clear()
        ddl.Items.Add(New ListItem("（未指派）", ""))
        For Each c In candidates
            ddl.Items.Add(New ListItem(c.FullName & " (" & c.EmpNo & ")", c.EmpId.ToString()))
        Next
        If dept.ManagerEmpId.HasValue Then
            Dim item As ListItem = ddl.Items.FindByValue(dept.ManagerEmpId.Value.ToString())
            If item IsNot Nothing Then ddl.SelectedValue = dept.ManagerEmpId.Value.ToString()
        End If
    End Sub

    Protected Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        Dim code As String = txtDeptCode.Text.Trim()
        Dim name As String = txtDeptName.Text.Trim()
        If String.IsNullOrEmpty(code) OrElse String.IsNullOrEmpty(name) Then
            ShowMessage("請輸入部門代碼與名稱", True)
            Return
        End If
        DepartmentDAL.Add(code, name)
        txtDeptCode.Text = ""
        txtDeptName.Text = ""
        ShowMessage("部門新增成功", False)
        BindGrid()
    End Sub

    Protected Sub gvDepts_RowCommand(sender As Object, e As GridViewCommandEventArgs)
        Dim deptId As Integer = Integer.Parse(e.CommandArgument.ToString())

        Select Case e.CommandName
            Case "SetManager"
                Dim btn As Button = CType(e.CommandSource, Button)
                Dim row As GridViewRow = CType(btn.NamingContainer, GridViewRow)
                Dim ddl As DropDownList = CType(row.FindControl("ddlManager"), DropDownList)
                Dim managerEmpId As Integer? = If(String.IsNullOrEmpty(ddl.SelectedValue), CType(Nothing, Integer?), Integer.Parse(ddl.SelectedValue))
                DepartmentDAL.UpdateManager(deptId, managerEmpId)
                ShowMessage("主管已更新", False)

            Case "DeleteDept"
                DepartmentDAL.Delete(deptId)
                ShowMessage("部門已刪除", False)
        End Select

        BindGrid()
    End Sub

    Private Sub ShowMessage(msg As String, isError As Boolean)
        lblMsg.Text = msg
        lblMsg.CssClass = If(isError, "msg-error", "msg-ok")
        lblMsg.Visible = True
    End Sub

End Class
