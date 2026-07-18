Imports System.Data
Imports LeaveManagementSystem.Models

Namespace DAL

    Public Class PositionDAL

        Public Shared Function GetAll() As List(Of Position)
            Dim dt As DataTable = DbHelper.ExecuteTable("SELECT position_id, position_code, position_name, position_level, is_active FROM positions ORDER BY position_level, position_id")
            Dim list As New List(Of Position)
            For Each row As DataRow In dt.Rows
                list.Add(New Position() With {
                    .PositionId = CInt(row("position_id")),
                    .PositionCode = row("position_code").ToString(),
                    .PositionName = row("position_name").ToString(),
                    .PositionLevel = CInt(row("position_level")),
                    .IsActive = CBool(row("is_active"))
                })
            Next
            Return list
        End Function

        Public Shared Sub Add(code As String, name As String, level As Integer)
            DbHelper.ExecuteNonQuery("INSERT INTO positions (position_code, position_name, position_level) VALUES (@Code, @Name, @Level)",
                DbHelper.P("@Code", code), DbHelper.P("@Name", name), DbHelper.P("@Level", level))
        End Sub

        Public Shared Sub Delete(positionId As Integer)
            DbHelper.ExecuteNonQuery("DELETE FROM positions WHERE position_id=@Id", DbHelper.P("@Id", positionId))
        End Sub

    End Class

End Namespace
