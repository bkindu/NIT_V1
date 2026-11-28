Imports System.Data
Imports System.Xml.Linq
Imports Microsoft.Data.SqlClient

Public Module modDB
    Private _connectionString As String

    ' New. Not a VB6 port. All SQL goes through these four methods.
    Public Function GetConnection() As SqlConnection
        Return New SqlConnection(ConnectionString())
    End Function

    Public Function ExecuteQuery(sql As String, ParamArray params() As SqlParameter) As DataTable
        Dim table As New DataTable()
        Using con = GetConnection()
            Using cmd As New SqlCommand(sql, con)
                AddParams(cmd, params)
                Using adapter As New SqlDataAdapter(cmd)
                    adapter.Fill(table)
                End Using
            End Using
        End Using
        Return table
    End Function

    Public Function ExecuteNonQuery(sql As String, ParamArray params() As SqlParameter) As Integer
        Using con = GetConnection()
            Using cmd As New SqlCommand(sql, con)
                AddParams(cmd, params)
                con.Open()
                Return cmd.ExecuteNonQuery()
            End Using
        End Using
    End Function

    Public Function ExecuteScalar(sql As String, ParamArray params() As SqlParameter) As Object
        Using con = GetConnection()
            Using cmd As New SqlCommand(sql, con)
                AddParams(cmd, params)
                con.Open()
                Return cmd.ExecuteScalar()
            End Using
        End Using
    End Function

    Private Sub AddParams(cmd As SqlCommand, params() As SqlParameter)
        If params Is Nothing Then Return
        For Each p In params
            If p IsNot Nothing Then cmd.Parameters.Add(p)
        Next
    End Sub

    Private Function ConnectionString() As String
        If _connectionString IsNot Nothing Then Return _connectionString
        Dim baseDir = AppContext.BaseDirectory
        Dim asmName = Reflection.Assembly.GetExecutingAssembly().GetName().Name
        Dim candidates = {
            IO.Path.Combine(baseDir, asmName & ".dll.config"),
            IO.Path.Combine(baseDir, asmName & ".exe.config")
        }
        Dim path = candidates.FirstOrDefault(Function(p) IO.File.Exists(p))
        If path Is Nothing Then
            Throw New InvalidOperationException("App config not found next to the executable.")
        End If
        Dim doc = XDocument.Load(path)
        Dim node = doc.Root?.Element("connectionStrings")?.Elements("add").
            FirstOrDefault(Function(el) el.Attribute("name")?.Value = "NirmalaDB")
        Dim value = node?.Attribute("connectionString")?.Value
        If String.IsNullOrWhiteSpace(value) Then
            Throw New InvalidOperationException("Connection string NirmalaDB is missing from App.config.")
        End If
        _connectionString = value
        Return _connectionString
    End Function
End Module
