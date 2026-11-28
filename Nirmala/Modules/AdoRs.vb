' Small stand-in for the VB6 recordset the later modules still open by name.

Public Class AdoRs
    Private table As DataTable
    Private row As Integer

    Public State As Integer

    Public Sub OpenQ(sql As String)
        table = modDB.ExecuteQuery(sql)
        row = 0
        State = 1
    End Sub

    Public Sub Close()
        table = Nothing
        row = 0
        State = 0
    End Sub

    Public ReadOnly Property IsEOF As Boolean
        Get
            Return table Is Nothing OrElse row >= table.Rows.Count
        End Get
    End Property

    Public ReadOnly Property RecordCount As Integer
        Get
            If table Is Nothing Then Return 0
            Return table.Rows.Count
        End Get
    End Property

    Public Function Field(name As Object) As Object
        Dim value = table.Rows(row)(CStr(name))
        If value Is Nothing OrElse IsDBNull(value) Then Return ""
        Return value
    End Function

    Public Sub MoveNext()
        row += 1
    End Sub
End Class
