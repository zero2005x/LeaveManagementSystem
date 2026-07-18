Imports LeaveManagementSystem.Common
Imports LeaveManagementSystem.DAL
Imports System.Web.UI.WebControls

Public Class Admin_ApprovalFlows
    Inherits AdminBasePage

    Private Property SelectedFlowId As Integer?
        Get
            If ViewState("SelectedFlowId") Is Nothing Then Return Nothing
            Return CInt(ViewState("SelectedFlowId"))
        End Get
        Set(value As Integer?)
            ViewState("SelectedFlowId") = value
        End Set
    End Property

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            ddlFlowDept.DataSource = DepartmentDAL.GetAll()
            ddlFlowDept.DataBind()
            ddlFlowDept.Items.Insert(0, New ListItem("（全公司預設）", ""))

            ddlApproverEmp.DataSource = EmployeeDAL.GetAll().FindAll(Function(emp) emp.EmpStatus <> "resigned")
            ddlApproverEmp.DataBind()

            BindFlows()
        End If
    End Sub

    Private Sub BindFlows()
        gvFlows.DataSource = ApprovalDAL.GetFlows()
        gvFlows.DataBind()
        ShowSteps()
    End Sub

    Private Sub ShowSteps()
        If Not SelectedFlowId.HasValue Then
            pnlSteps.Visible = False
            Return
        End If
        Dim flow = ApprovalDAL.GetFlows().Find(Function(f) f.FlowId = SelectedFlowId.Value)
        If flow Is Nothing Then
            pnlSteps.Visible = False
            Return
        End If
        pnlSteps.Visible = True
        lblSelectedFlow.Text = flow.FlowName & "（" & flow.DeptName & "）"
        gvSteps.DataSource = ApprovalDAL.GetSteps(SelectedFlowId.Value)
        gvSteps.DataBind()
    End Sub

    Protected Sub btnAddFlow_Click(sender As Object, e As EventArgs) Handles btnAddFlow.Click
        Dim name As String = txtFlowName.Text.Trim()
        If String.IsNullOrEmpty(name) Then
            ShowMessage("請輸入流程名稱", True)
            Return
        End If
        Dim deptId As Integer? = If(String.IsNullOrEmpty(ddlFlowDept.SelectedValue), CType(Nothing, Integer?), Integer.Parse(ddlFlowDept.SelectedValue))
        ApprovalDAL.CreateFlow(name, "leave", deptId)
        txtFlowName.Text = ""
        ShowMessage("流程新增成功，請點選「管理關卡」設定簽核順序。", False)
        BindFlows()
    End Sub

    Protected Sub gvFlows_RowCommand(sender As Object, e As GridViewCommandEventArgs)
        Dim flowId As Integer = Integer.Parse(e.CommandArgument.ToString())
        Select Case e.CommandName
            Case "SelectFlow"
                SelectedFlowId = flowId
            Case "DeleteFlow"
                ApprovalDAL.DeleteFlow(flowId)
                If SelectedFlowId = flowId Then SelectedFlowId = Nothing
                ShowMessage("流程已刪除", False)
        End Select
        BindFlows()
    End Sub

    Protected Sub btnAddStep_Click(sender As Object, e As EventArgs) Handles btnAddStep.Click
        If Not SelectedFlowId.HasValue Then Return

        Dim stepOrder As Integer
        If Not Integer.TryParse(txtStepOrder.Text, stepOrder) Then
            ShowMessage("請輸入關卡順序", True)
            Return
        End If

        Dim approverType As String = ddlApproverType.SelectedValue
        Dim approverEmpId As Integer? = Nothing
        Dim approverLevel As Integer? = Nothing

        If approverType = "specific_employee" Then
            If ddlApproverEmp.SelectedIndex < 0 Then
                ShowMessage("請選擇指定員工", True)
                Return
            End If
            approverEmpId = Integer.Parse(ddlApproverEmp.SelectedValue)
        ElseIf approverType = "position_level" Then
            Dim level As Integer
            If Not Integer.TryParse(txtApproverLevel.Text, level) Then
                ShowMessage("請輸入職級門檻", True)
                Return
            End If
            approverLevel = level
        End If

        ApprovalDAL.AddStep(SelectedFlowId.Value, stepOrder, approverType, approverEmpId, approverLevel)
        txtStepOrder.Text = ""
        txtApproverLevel.Text = ""
        ShowMessage("關卡新增成功", False)
        BindFlows()
    End Sub

    Protected Sub gvSteps_RowCommand(sender As Object, e As GridViewCommandEventArgs)
        If e.CommandName = "DeleteStep" Then
            ApprovalDAL.DeleteStep(Integer.Parse(e.CommandArgument.ToString()))
            ShowMessage("關卡已刪除", False)
        End If
        BindFlows()
    End Sub

    Private Sub ShowMessage(msg As String, isError As Boolean)
        lblMsg.Text = msg
        lblMsg.CssClass = If(isError, "msg-error", "msg-ok")
        lblMsg.Visible = True
    End Sub

End Class
