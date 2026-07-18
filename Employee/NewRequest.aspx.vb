Imports LeaveManagementSystem.Common
Imports LeaveManagementSystem.DAL
Imports LeaveManagementSystem.BLL

Public Class Employee_NewRequest
    Inherits EmployeeBasePage

    Private Const HoursPerDay As Decimal = 8D

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            ddlType.DataSource = LeaveTypeDAL.GetAll()
            ddlType.DataBind()
        End If
    End Sub

    Protected Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click
        Dim leaveTypeId As Integer = Integer.Parse(ddlType.SelectedValue)
        Dim lt = LeaveTypeDAL.GetById(leaveTypeId)

        Dim startDate As Date
        Dim endDate As Date
        If Not Date.TryParse(txtStart.Text, startDate) OrElse Not Date.TryParse(txtEnd.Text, endDate) Then
            ShowMessage("請輸入有效的起訖日期", True)
            Return
        End If

        If endDate < startDate Then
            ShowMessage("結束日期不可早於起始日期", True)
            Return
        End If

        Dim emp = EmployeeDAL.GetById(CurrentUser.EmpId)
        If lt.GenderLimit <> "all" AndAlso emp IsNot Nothing AndAlso Not String.IsNullOrEmpty(emp.Gender) AndAlso emp.Gender <> lt.GenderLimit Then
            ShowMessage("此假別不適用於您的性別設定", True)
            Return
        End If

        Dim holidays As HashSet(Of Date) = HolidayDAL.GetHolidaySet()
        Dim totalDays As Decimal = LeaveCalculator.CalcWorkingDays(startDate, endDate, holidays)
        If totalDays <= 0D Then
            ShowMessage("所選期間內沒有需請假的工作日", True)
            Return
        End If
        Dim totalHours As Decimal = totalDays * HoursPerDay

        If lt.RequiresQuota Then
            Dim rules = LeaveTypeDAL.GetAnnualLeaveRules()
            Dim balance = LeaveBalanceDAL.GetOrCreateBalance(CurrentUser.EmpId, lt, startDate.Year, CurrentUser.HireDate, rules)
            If totalHours > balance.AvailableHours Then
                ShowMessage("額度不足，剩餘 " & balance.AvailableHours & " 小時，本次申請 " & totalHours & " 小時", True)
                Return
            End If
        End If

        Dim requestId As Long = LeaveRequestDAL.Create(CurrentUser.EmpId, leaveTypeId, startDate, endDate, totalHours, totalDays, txtReason.Text.Trim())

        If lt.RequiresQuota Then
            LeaveBalanceDAL.AddPending(CurrentUser.EmpId, leaveTypeId, startDate.Year, totalHours)
        End If

        Dim submitted As Boolean = ApprovalDAL.SubmitForApproval(requestId, CurrentUser.EmpId, CurrentUser.DeptId, totalHours)
        If Not submitted Then
            ShowMessage("申請已建立，但找不到可指派的簽核人，請聯繫系統管理員。", True)
            Return
        End If

        ShowMessage("申請已送出，共計 " & totalDays & " 天（" & totalHours & " 小時），等待簽核。", False)
        txtStart.Text = ""
        txtEnd.Text = ""
        txtReason.Text = ""
    End Sub

    Private Sub ShowMessage(msg As String, isError As Boolean)
        lblMsg.Text = msg
        lblMsg.CssClass = If(isError, "msg-error", "msg-ok")
        lblMsg.Visible = True
    End Sub

End Class
