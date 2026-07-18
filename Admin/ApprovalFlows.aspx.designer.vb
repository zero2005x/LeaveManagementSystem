Option Strict On
Option Explicit On

Partial Public Class Admin_ApprovalFlows

    Protected WithEvents lblMsg As Global.System.Web.UI.WebControls.Label
    Protected WithEvents txtFlowName As Global.System.Web.UI.WebControls.TextBox
    Protected WithEvents ddlFlowDept As Global.System.Web.UI.WebControls.DropDownList
    Protected WithEvents btnAddFlow As Global.System.Web.UI.WebControls.Button
    Protected WithEvents gvFlows As Global.System.Web.UI.WebControls.GridView
    Protected WithEvents pnlSteps As Global.System.Web.UI.WebControls.Panel
    Protected WithEvents lblSelectedFlow As Global.System.Web.UI.WebControls.Label
    Protected WithEvents txtStepOrder As Global.System.Web.UI.WebControls.TextBox
    Protected WithEvents ddlApproverType As Global.System.Web.UI.WebControls.DropDownList
    Protected WithEvents ddlApproverEmp As Global.System.Web.UI.WebControls.DropDownList
    Protected WithEvents txtApproverLevel As Global.System.Web.UI.WebControls.TextBox
    Protected WithEvents btnAddStep As Global.System.Web.UI.WebControls.Button
    Protected WithEvents gvSteps As Global.System.Web.UI.WebControls.GridView

End Class
