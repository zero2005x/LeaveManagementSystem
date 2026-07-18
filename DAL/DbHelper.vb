Imports System.Data
Imports System.Data.SqlClient
Imports System.Configuration

Namespace DAL

    ''' <summary>
    ''' 輕量 ADO.NET 包裝，統一管理連線字串與參數化查詢。
    ''' </summary>
    Public Class DbHelper

        Private Shared ReadOnly ConnString As String =
            ConfigurationManager.ConnectionStrings("LeaveDB").ConnectionString

        Public Shared Function GetConnection() As SqlConnection
            Return New SqlConnection(ConnString)
        End Function

        Public Shared Function ExecuteNonQuery(sql As String, ParamArray parameters As SqlParameter()) As Integer
            Using conn As SqlConnection = GetConnection()
                Using cmd As New SqlCommand(sql, conn)
                    If parameters IsNot Nothing Then cmd.Parameters.AddRange(parameters)
                    conn.Open()
                    Return cmd.ExecuteNonQuery()
                End Using
            End Using
        End Function

        Public Shared Function ExecuteScalar(sql As String, ParamArray parameters As SqlParameter()) As Object
            Using conn As SqlConnection = GetConnection()
                Using cmd As New SqlCommand(sql, conn)
                    If parameters IsNot Nothing Then cmd.Parameters.AddRange(parameters)
                    conn.Open()
                    Return cmd.ExecuteScalar()
                End Using
            End Using
        End Function

        Public Shared Function ExecuteTable(sql As String, ParamArray parameters As SqlParameter()) As DataTable
            Using conn As SqlConnection = GetConnection()
                Using cmd As New SqlCommand(sql, conn)
                    If parameters IsNot Nothing Then cmd.Parameters.AddRange(parameters)
                    Using adapter As New SqlDataAdapter(cmd)
                        Dim dt As New DataTable()
                        adapter.Fill(dt)
                        Return dt
                    End Using
                End Using
            End Using
        End Function

        Public Shared Function P(name As String, value As Object) As SqlParameter
            Return New SqlParameter(name, If(value, DBNull.Value))
        End Function

    End Class

End Namespace
