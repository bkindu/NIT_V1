Imports System
Imports System.Collections.Generic
Imports System.IO
Imports System.Linq
Imports System.Text.Json
Imports System.Text.Json.Serialization

''' <summary>One mantra from Data\mantras.json.</summary>
Public NotInheritable Class MantraItem
    <JsonPropertyName("id")> Public Property Id As Integer
    <JsonPropertyName("day")> Public Property Day As String = ""
    <JsonPropertyName("deity")> Public Property Deity As String = ""
    <JsonPropertyName("title")> Public Property Title As String = ""
    <JsonPropertyName("sanskrit")> Public Property Sanskrit As String = ""
    <JsonPropertyName("transliteration")> Public Property Transliteration As String = ""
    <JsonPropertyName("meaning")> Public Property Meaning As String = ""
    <JsonPropertyName("benefit")> Public Property Benefit As String = ""
    <JsonPropertyName("count")> Public Property Count As Integer
    <JsonPropertyName("audio")> Public Property Audio As String = ""
End Class

''' <summary>File layout of Data\mantras.json.</summary>
Public NotInheritable Class MantraFile
    <JsonPropertyName("version")> Public Property Version As Integer
    <JsonPropertyName("mantras")> Public Property Mantras As List(Of MantraItem) = New List(Of MantraItem)()
End Class

''' <summary>Mantras of the day for the Home flash card.</summary>
Public NotInheritable Class MantraCatalog
    Public Const RelativePath As String = "Data\mantras.json"

    Private ReadOnly _items As List(Of MantraItem)
    Private ReadOnly _random As New Random()

    Private Sub New(items As List(Of MantraItem), path As String, problem As String)
        _items = items
        FilePath = path
        LoadProblem = problem
    End Sub

    ''' <summary>Full path that was read.</summary>
    Public ReadOnly Property FilePath As String

    ''' <summary>Empty when the file loaded; otherwise the note to show.</summary>
    Public ReadOnly Property LoadProblem As String

    Public ReadOnly Property Items As IReadOnlyList(Of MantraItem)
        Get
            Return _items
        End Get
    End Property

    ''' <summary>Reads Data\mantras.json next to the program.</summary>
    Public Shared Function Load() As MantraCatalog
        Return Load(Path.Combine(AppContext.BaseDirectory, RelativePath))
    End Function

    ''' <summary>Reads the file. A missing or unreadable file gives an empty catalog with a note.</summary>
    Public Shared Function Load(file As String) As MantraCatalog
        If Not System.IO.File.Exists(file) Then Return New MantraCatalog(New List(Of MantraItem)(), file, "Mantra file not found: " & RelativePath)
        Try
            Dim parsed = JsonSerializer.Deserialize(Of MantraFile)(System.IO.File.ReadAllText(file))
            Dim list = If(parsed?.Mantras, New List(Of MantraItem)()).Where(Function(m) m IsNot Nothing).ToList()
            If list.Count = 0 Then Return New MantraCatalog(list, file, "No mantras in " & RelativePath)
            Return New MantraCatalog(list, file, "")
        Catch ex As JsonException
            Return New MantraCatalog(New List(Of MantraItem)(), file, "Mantra file could not be read: " & RelativePath)
        Catch ex As IOException
            Return New MantraCatalog(New List(Of MantraItem)(), file, "Mantra file could not be read: " & RelativePath)
        End Try
    End Function

    ''' <summary>The mantra for the weekday; falls back to the first "Any" mantra, then the first item.</summary>
    Public Function ForDay(day As DayOfWeek) As MantraItem
        If _items.Count = 0 Then Return Nothing
        Dim name = day.ToString()
        Dim match = _items.FirstOrDefault(Function(m) String.Equals(m.Day, name, StringComparison.OrdinalIgnoreCase))
        If match IsNot Nothing Then Return match
        match = _items.FirstOrDefault(Function(m) String.Equals(m.Day, "Any", StringComparison.OrdinalIgnoreCase))
        Return If(match, _items(0))
    End Function

    Public Function NextOf(current As MantraItem) As MantraItem
        Return Move(current, 1)
    End Function

    Public Function PreviousOf(current As MantraItem) As MantraItem
        Return Move(current, -1)
    End Function

    ''' <summary>A different mantra when more than one exists.</summary>
    Public Function RandomOf(current As MantraItem) As MantraItem
        If _items.Count = 0 Then Return Nothing
        If _items.Count = 1 Then Return _items(0)
        Dim at = _items.IndexOf(current)
        Dim pick = _random.Next(_items.Count - 1)
        If at >= 0 AndAlso pick >= at Then pick += 1
        Return _items(pick)
    End Function

    ''' <summary>Full path of the audio file, or empty when none is set or it is missing.</summary>
    Public Function AudioPath(item As MantraItem) As String
        If item Is Nothing OrElse String.IsNullOrWhiteSpace(item.Audio) Then Return ""
        Dim full = If(Path.IsPathRooted(item.Audio), item.Audio, Path.Combine(Path.GetDirectoryName(FilePath), item.Audio))
        Return If(System.IO.File.Exists(full), full, "")
    End Function

    Private Function Move(current As MantraItem, delta As Integer) As MantraItem
        If _items.Count = 0 Then Return Nothing
        Dim at = _items.IndexOf(current)
        If at < 0 Then Return _items(0)
        Return _items((at + delta + _items.Count) Mod _items.Count)
    End Function
End Class
