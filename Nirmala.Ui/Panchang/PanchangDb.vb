Imports System
Imports System.Data
Imports System.IO
Imports System.Linq
Imports System.Xml.Linq
Imports Microsoft.Data.SqlClient

''' <summary>Opens NirmalaDB. Panchang tables live in that same SQL Server database.</summary>
Public NotInheritable Class PanchangDb
    Private Sub New()
    End Sub

    Public Shared Function ConnectionString() As String
        Dim bases = {AppContext.BaseDirectory, Directory.GetCurrentDirectory()}
        Dim names = {"Nirmala.dll.config", "Nirmala.exe.config", "Nirmala.Ui.dll.config", "App.config"}
        For Each baseDir In bases
            For Each name In names
                Dim filePath = Path.Combine(baseDir, name)
                If Not File.Exists(filePath) Then Continue For
                Dim doc = XDocument.Load(filePath)
                Dim node = doc.Root?.Element("connectionStrings")?.Elements("add").
                    FirstOrDefault(Function(el) el.Attribute("name")?.Value = "NirmalaDB")
                Dim value = node?.Attribute("connectionString")?.Value
                If Not String.IsNullOrWhiteSpace(value) Then Return value
            Next
        Next
        Throw New InvalidOperationException("Connection string NirmalaDB is missing from App.config.")
    End Function

    Public Shared Function Open() As SqlConnection
        Dim connection As New SqlConnection(ConnectionString())
        connection.Open()
        Return connection
    End Function

    Public Shared Function Procedure(connection As SqlConnection, procedureName As String) As SqlCommand
        Dim command = connection.CreateCommand()
        command.CommandType = CommandType.StoredProcedure
        command.CommandText = procedureName
        Return command
    End Function
End Class
