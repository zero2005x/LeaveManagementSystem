Option Strict On
Option Explicit On

Partial Public Class Admin_Employees

    Protected WithEvents lblFormTitle As Global.System.Web.UI.WebControls.Label
    Protected WithEvents lblMsg As Global.System.Web.UI.WebControls.Label
    Protected WithEvents hidMode As Global.System.Web.UI.WebControls.HiddenField
    Protected WithEvents txtEmpNo As Global.System.Web.UI.WebControls.TextBox
    Protected WithEvents rowAccount As Global.System.Web.UI.HtmlControls.HtmlTableRow
    Protected WithEvents txtAccount As Global.System.Web.UI.WebControls.TextBox
    Protected WithEvents txtName As Global.System.Web.UI.WebControls.TextBox
    Protected WithEvents ddlGender As Global.System.Web.UI.WebControls.DropDownList
    Protected WithEvents txtHireDate As Global.System.Web.UI.WebControls.TextBox
    Protected WithEvents ddlDept As Global.System.Web.UI.WebControls.DropDownList
    Protected WithEvents ddlPosition As Global.System.Web.UI.WebControls.DropDownList
    Protected WithEvents ddlManager As Global.System.Web.UI.WebControls.DropDownList
    Protected WithEvents ddlRole As Global.System.Web.UI.WebControls.DropDownList
    Protected WithEvents txtEmail As Global.System.Web.UI.WebControls.TextBox
    Protected WithEvents ddlStatus As Global.System.Web.UI.WebControls.DropDownList
    Protected WithEvents rowPassword As Global.System.Web.UI.HtmlControls.HtmlTableRow
    Protected WithEvents txtPassword As Global.System.Web.UI.WebControls.TextBox
    Protected WithEvents btnSave As Global.System.Web.UI.WebControls.Button
    Protected WithEvents btnClear As Global.System.Web.UI.WebControls.Button
    Protected WithEvents gvEmployees As Global.System.Web.UI.WebControls.GridView

End Class
