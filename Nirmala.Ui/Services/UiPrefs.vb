Imports System.Collections.Generic
Imports System.IO
Imports System.Text

''' <summary>Small per-user screen settings in %AppData%\NirmalaAstro\ui-prefs.txt, one key=value per line.</summary>
Public NotInheritable Class UiPrefs
    Public Const SidebarCollapsedKey As String = "SidebarCollapsed"

    Private Shared _path As String = ""

    Private Sub New()
    End Sub

    ''' <summary>File used for the settings. Tests point this at a temporary file.</summary>
    Public Shared Property FilePath As String
        Get
            If _path = "" Then _path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "NirmalaAstro", "ui-prefs.txt")
            Return _path
        End Get
        Set(value As String)
            _path = If(value, "")
        End Set
    End Property

    ''' <summary>True/False setting. Missing or unreadable values return the fallback.</summary>
    Public Shared Function GetFlag(key As String, fallback As Boolean) As Boolean
        Dim text = ReadAll()
        Dim value As String = Nothing
        If Not text.TryGetValue(key, value) Then Return fallback
        Dim parsed As Boolean
        If Boolean.TryParse(value, parsed) Then Return parsed
        Return fallback
    End Function

    ''' <summary>Stores a True/False setting. Write errors are ignored; the screen keeps working.</summary>
    Public Shared Sub SetFlag(key As String, value As Boolean)
        Dim text = ReadAll()
        text(key) = value.ToString()
        Try
            Directory.CreateDirectory(Path.GetDirectoryName(FilePath))
            Dim lines As New List(Of String)()
            For Each pair In text
                lines.Add(pair.Key & "=" & pair.Value)
            Next
            File.WriteAllLines(FilePath, lines, Encoding.UTF8)
        Catch ex As IOException
        Catch ex As UnauthorizedAccessException
        End Try
    End Sub

    Private Shared Function ReadAll() As Dictionary(Of String, String)
        Dim values As New Dictionary(Of String, String)(StringComparer.OrdinalIgnoreCase)
        Try
            If Not File.Exists(FilePath) Then Return values
            For Each line In File.ReadAllLines(FilePath, Encoding.UTF8)
                Dim cut = line.IndexOf("="c)
                If cut <= 0 Then Continue For
                values(line.Substring(0, cut).Trim()) = line.Substring(cut + 1).Trim()
            Next
        Catch ex As IOException
        Catch ex As UnauthorizedAccessException
        End Try
        Return values
    End Function
End Class
