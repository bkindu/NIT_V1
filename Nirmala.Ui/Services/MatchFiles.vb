Imports System.Collections.Generic
Imports System.IO
Imports Microsoft.VisualBasic

''' <summary>Boy and girl match lines in MatchRecMale.Txt and MatchRecFemale.Txt. Not the database.</summary>
Public NotInheritable Class MatchFiles
    Private Shared _maleCache As List(Of MatchLine)
    Private Shared _femaleCache As List(Of MatchLine)

    Private Sub New()
    End Sub

    Public Const SimilarRecordMessage As String = "Similar Record already exists, do you want to save it?"

    ''' <summary>One saved line: name, date, time with AM/PM, and the short place name.</summary>
    Public Class MatchLine
        Public Property PersonName As String = ""
        Public Property BirthDate As String = ""
        Public Property BirthTime As String = ""
        Public Property Place As String = ""

        ''' <summary>The combo text. Commas separate the four fields, so a name cannot contain a comma.</summary>
        Public ReadOnly Property Display As String
            Get
                Return PersonName & "," & BirthDate & "," & BirthTime & "," & Place
            End Get
        End Property
    End Class

    ''' <summary>Reads the text file. A missing file is an empty list. Disk is read once per process until cleared or saved.</summary>
    Public Shared Function Load(male As Boolean) As List(Of MatchLine)
        Dim cached = If(male, _maleCache, _femaleCache)
        If cached IsNot Nothing Then Return Clone(cached)
        Dim rows = ReadDisk(male)
        Store(male, rows)
        Return Clone(rows)
    End Function

    ''' <summary>Drops the in-memory lists so the next Load reads the files again.</summary>
    Public Shared Sub ClearCache()
        _maleCache = Nothing
        _femaleCache = Nothing
    End Sub

    ''' <summary>Appends a line, or replaces the line with the same name and date. Returns false when the user declines a replacement.</summary>
    Public Shared Function Save(male As Boolean, line As MatchLine, allowReplace As Boolean) As Boolean
        Dim rows = Load(male)
        Dim index As Integer = -1
        Dim i As Integer
        For i = 0 To rows.Count - 1
            If String.Equals(rows(i).PersonName, line.PersonName, StringComparison.OrdinalIgnoreCase) AndAlso rows(i).BirthDate = line.BirthDate Then
                index = i
                Exit For
            End If
        Next
        If index >= 0 AndAlso Not allowReplace Then Return False
        If index >= 0 Then
            rows(index) = line
        Else
            rows.Add(line)
        End If
        Rewrite(male, rows)
        Return True
    End Function

    ''' <summary>True when a line with this name and date is already in the file.</summary>
    Public Shared Function Exists(male As Boolean, person As String, born As String) As Boolean
        Dim row As MatchLine
        For Each row In Load(male)
            If String.Equals(row.PersonName, person, StringComparison.OrdinalIgnoreCase) AndAlso row.BirthDate = born Then Return True
        Next
        Return False
    End Function

    Private Shared Function ReadDisk(male As Boolean) As List(Of MatchLine)
        Dim rows As New List(Of MatchLine)()
        Dim path = Find(FileName(male))
        If path = "" Then Return rows
        Dim opened As Boolean = False
        Try
            FileSystem.FileOpen(1, path, OpenMode.Input)
            opened = True
            Do While Not FileSystem.EOF(1)
                Dim person As String = ""
                Dim born As String = ""
                Dim time As String = ""
                Dim place As String = ""
                FileSystem.Input(1, person)
                FileSystem.Input(1, born)
                FileSystem.Input(1, time)
                FileSystem.Input(1, place)
                rows.Add(New MatchLine With {.PersonName = person, .BirthDate = born, .BirthTime = time, .Place = place})
            Loop
        Catch
            rows.Clear()
        Finally
            If opened Then
                Try
                    FileSystem.FileClose(1)
                Catch
                End Try
            End If
        End Try
        Return rows
    End Function

    Private Shared Sub Rewrite(male As Boolean, rows As List(Of MatchLine))
        Dim filePath = Path.Combine(Environment.CurrentDirectory, FileName(male))
        FileSystem.FileOpen(1, filePath, OpenMode.Output)
        Try
            Dim row As MatchLine
            For Each row In rows
                FileSystem.WriteLine(1, row.PersonName, row.BirthDate, row.BirthTime, row.Place)
            Next
        Finally
            FileSystem.FileClose(1)
        End Try
        Store(male, rows)
    End Sub

    Private Shared Sub Store(male As Boolean, rows As List(Of MatchLine))
        Dim copy = Clone(rows)
        If male Then
            _maleCache = copy
        Else
            _femaleCache = copy
        End If
    End Sub

    Private Shared Function Clone(rows As List(Of MatchLine)) As List(Of MatchLine)
        Dim copy As New List(Of MatchLine)()
        If rows Is Nothing Then Return copy
        Dim row As MatchLine
        For Each row In rows
            copy.Add(New MatchLine With {
                .PersonName = row.PersonName,
                .BirthDate = row.BirthDate,
                .BirthTime = row.BirthTime,
                .Place = row.Place
            })
        Next
        Return copy
    End Function

    Private Shared Function FileName(male As Boolean) As String
        If male Then Return "MatchRecMale.Txt"
        Return "MatchRecFemale.Txt"
    End Function

    Private Shared Function Find(fileName As String) As String
        Dim here = Path.Combine(Environment.CurrentDirectory, fileName)
        If File.Exists(here) AndAlso New FileInfo(here).Length > 0 Then Return here
        Dim legacy = Path.Combine("d:\NirmlaV2", fileName)
        If File.Exists(legacy) AndAlso New FileInfo(legacy).Length > 0 Then Return legacy
        Return ""
    End Function
End Class
