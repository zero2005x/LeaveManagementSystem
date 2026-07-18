Imports System.Data

Namespace DAL

    Public Class HolidayDAL

        Public Shared Function GetAll() As DataTable
            Return DbHelper.ExecuteTable("SELECT holiday_date, holiday_name, day_type FROM holidays ORDER BY holiday_date")
        End Function

        Public Shared Function GetHolidaySet() As HashSet(Of Date)
            Dim dt As DataTable = DbHelper.ExecuteTable("SELECT holiday_date FROM holidays")
            Dim holidaySet As New HashSet(Of Date)
            For Each row As DataRow In dt.Rows
                holidaySet.Add(CDate(row("holiday_date")))
            Next
            Return holidaySet
        End Function

        Public Shared Sub Add(holidayDate As Date, name As String)
            DbHelper.ExecuteNonQuery("INSERT INTO holidays (holiday_date, holiday_name) VALUES (@Date, @Name)",
                DbHelper.P("@Date", holidayDate), DbHelper.P("@Name", name))
        End Sub

        Public Shared Sub Delete(holidayDate As Date)
            DbHelper.ExecuteNonQuery("DELETE FROM holidays WHERE holiday_date=@Date", DbHelper.P("@Date", holidayDate))
        End Sub

    End Class

End Namespace
