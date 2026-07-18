Imports LeaveManagementSystem.Common
Imports LeaveManagementSystem.DAL
Imports System.Web.UI.WebControls

Public Class Admin_Employees
    Inherits AdminBasePage

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            LoadLists()
            BindGrid()
            ResetForm()
        End If
    End Sub

    Private Sub LoadLists()
        ddlDept.DataSource = DepartmentDAL.GetAll()
        ddlDept.DataBind()
        ddlDept.Items.Insert(0, New ListItem("（未指派）", ""))

        ddlPosition.DataSource = PositionDAL.GetAll()
        ddlPosition.DataBind()
        ddlPosition.Items.Insert(0, New ListItem("（未指派）", ""))

        ddlManager.DataSource = EmployeeDAL.GetAll().FindAll(Function(emp) emp.EmpStatus <> "resigned")
        ddlManager.DataBind()
        ddlManager.Items.Insert(0, New ListItem("（未指派）", ""))
    End Sub

    Private Sub BindGrid()
        gvEmployees.DataSource = EmployeeDAL.GetAll()
        gvEmployees.DataBind()
    End Sub

    Private Sub ResetForm()
        hidMode.Value = "Add"
        lblFormTitle.Text = "新增員工"
        txtEmpNo.Text = ""
        txtEmpNo.Enabled = True
        txtAccount.Text = ""
        rowAccount.Visible = True
        txtName.Text = ""
        txtHireDate.Text = ""
        txtEmail.Text = ""
        txtPassword.Text = ""
        ddlStatus.SelectedValue = "active"
        rowPassword.Visible = True
    End Sub

    Protected Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        ResetForm()
    End Sub

    Protected Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Dim fullName As String = txtName.Text.Trim()
        Dim gender As String = ddlGender.SelectedValue
        Dim hireDate As Date
        If Not Date.TryParse(txtHireDate.Text, hireDate) Then
            ShowMessage("請輸入有效的到職日", True)
            Return
        End If
        Dim deptId As Integer? = If(String.IsNullOrEmpty(ddlDept.SelectedValue), CType(Nothing, Integer?), Integer.Parse(ddlDept.SelectedValue))
        Dim positionId As Integer? = If(String.IsNullOrEmpty(ddlPosition.SelectedValue), CType(Nothing, Integer?), Integer.Parse(ddlPosition.SelectedValue))
        Dim managerId As Integer? = If(String.IsNullOrEmpty(ddlManager.SelectedValue), CType(Nothing, Integer?), Integer.Parse(ddlManager.SelectedValue))
        Dim role As String = ddlRole.SelectedValue
        Dim email As String = txtEmail.Text.Trim()
        Dim status As String = ddlStatus.SelectedValue

        If hidMode.Value = "Add" Then
            Dim empNo As String = txtEmpNo.Text.Trim()
            Dim account As String = txtAccount.Text.Trim()
            If String.IsNullOrEmpty(empNo) OrElse String.IsNullOrEmpty(account) OrElse String.IsNullOrEmpty(fullName) OrElse String.IsNullOrEmpty(txtPassword.Text) Then
                ShowMessage("員工編號、帳號、姓名、初始密碼皆為必填", True)
                Return
            End If
            If EmployeeDAL.EmpNoExists(empNo) Then
                ShowMessage("此員工編號已存在", True)
                Return
            End If
            If AccountDAL.UsernameExists(account) Then
                ShowMessage("此帳號已存在", True)
                Return
            End If
            EmployeeDAL.CreateEmployeeWithAccount(empNo, fullName, gender, deptId, positionId, managerId, hireDate, email, account, txtPassword.Text, role)
            ShowMessage("員工新增成功", False)
        Else
            Dim empId As Integer = Integer.Parse(hidMode.Value)
            EmployeeDAL.UpdateEmployee(empId, fullName, gender, deptId, positionId, managerId, hireDate, email, status)
            AccountDAL.UpdateRole(empId, role)
            ShowMessage("員工資料已更新", False)
        End If

        LoadLists()
        BindGrid()
        ResetForm()
    End Sub

    Protected Sub gvEmployees_RowCommand(sender As Object, e As GridViewCommandEventArgs)
        Dim empId As Integer = Integer.Parse(e.CommandArgument.ToString())

        Select Case e.CommandName
            Case "EditRow"
                Dim emp = EmployeeDAL.GetById(empId)
                If emp Is Nothing Then Return
                Dim account = AccountDAL.GetByEmpId(empId)

                hidMode.Value = empId.ToString()
                lblFormTitle.Text = "編輯員工：" & emp.FullName
                txtEmpNo.Text = emp.EmpNo
                txtEmpNo.Enabled = False
                rowAccount.Visible = False
                txtName.Text = emp.FullName
                If Not String.IsNullOrEmpty(emp.Gender) Then ddlGender.SelectedValue = emp.Gender
                txtHireDate.Text = emp.HireDate.ToString("yyyy-MM-dd")
                If emp.DeptId.HasValue Then ddlDept.SelectedValue = emp.DeptId.Value.ToString() Else ddlDept.SelectedValue = ""
                If emp.PositionId.HasValue Then ddlPosition.SelectedValue = emp.PositionId.Value.ToString() Else ddlPosition.SelectedValue = ""
                If emp.DirectManagerId.HasValue Then ddlManager.SelectedValue = emp.DirectManagerId.Value.ToString() Else ddlManager.SelectedValue = ""
                If account IsNot Nothing Then ddlRole.SelectedValue = account.Role
                txtEmail.Text = emp.Email
                ddlStatus.SelectedValue = emp.EmpStatus
                rowPassword.Visible = False
                lblMsg.Visible = False

            Case "ResetPwd"
                AccountDAL.ResetPassword(empId, "Passw0rd!")
                ShowMessage("該員工密碼已重設為預設密碼 Passw0rd!", False)
                BindGrid()
        End Select
    End Sub

    Private Sub ShowMessage(msg As String, isError As Boolean)
        lblMsg.Text = msg
        lblMsg.CssClass = If(isError, "msg-error", "msg-ok")
        lblMsg.Visible = Not String.IsNullOrEmpty(msg)
    End Sub

End Class
