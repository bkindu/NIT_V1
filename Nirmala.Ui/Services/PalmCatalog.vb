Imports System.Collections.Generic
Imports System.IO
Imports System.Text

''' <summary>One line from PalmIndex.txt. A heading has no code.</summary>
Public NotInheritable Class PalmLine
    Public Property Text As String = ""
    Public Property Code As String = ""
    Public Property Number As String = ""
    Public Property Label As String = ""
    Public Property IsHeading As Boolean
End Class

''' <summary>One PalmIndex group, in file order.</summary>
Public NotInheritable Class PalmGroup
    Public Property Title As String = ""
    Public Property Column As Integer
    Public Property Tab As String = "More"
    Public Property Lines As New List(Of PalmLine)()
End Class

''' <summary>One reading returned by the existing palm builder.</summary>
Public NotInheritable Class PalmPiece
    Public Property Line As String = ""
    Public Property Code As String = ""
    Public Property Text As String = ""
    Public Property Kind As String = "Feature"
End Class

''' <summary>The palm selection and the report the builder just wrote.</summary>
Public NotInheritable Class PalmDraft
    Public Property Name As String = ""
    Public Property Language As Integer
    Public Property Mount As String = "Mount"
    Public Property Remedy As String = "Remedy"
    Public Property Lucky As String = "Lucky"
    Public Property Lines As New List(Of String)()
    Public Property Pieces As New List(Of PalmPiece)()
    Public Property Report As String = ""
    Public Property FontName As String = ""
End Class

''' <summary>Reads PalmIndex.txt. It does not invent lines that are not in the file.</summary>
Public NotInheritable Class PalmCatalog
    Private Shared _cachedGroups As IReadOnlyList(Of PalmGroup)

    Private Sub New()
    End Sub

    ''' <summary>Reads .\PalmIndex.Txt, then the legacy folder. Cached in memory after first load.</summary>
    Public Shared Function LoadFromDisk() As IReadOnlyList(Of PalmGroup)
        If _cachedGroups IsNot Nothing AndAlso _cachedGroups.Count > 0 Then Return _cachedGroups
        Dim path = ".\PalmIndex.Txt"
        If Not File.Exists(path) Then path = "d:\NirmlaV2\PalmIndex.Txt"
        If Not File.Exists(path) Then Return New List(Of PalmGroup)()
        _cachedGroups = Parse(Encoding.Default.GetString(File.ReadAllBytes(path)))
        Return _cachedGroups
    End Function

    ''' <summary>The code inside the last parentheses, or an empty string.</summary>
    Public Shared Function CodeOf(line As String) As String
        If line Is Nothing Then Return ""
        Dim open = line.LastIndexOf("("c)
        Dim close = line.LastIndexOf(")"c)
        If open < 0 OrElse close <= open OrElse close <> line.Length - 1 Then Return ""
        Return line.Substring(open + 1, close - open - 1).Trim()
    End Function

    ''' <summary>Groups and features in file order. Blank lines are skipped.</summary>
    Public Shared Function Parse(text As String) As IReadOnlyList(Of PalmGroup)
        Dim groups As New List(Of PalmGroup)()
        If text Is Nothing Then Return groups
        If text.StartsWith(ChrW(&HFEFF)) Then text = text.Substring(1)
        Dim current As PalmGroup = Nothing
        Dim raw = text.Replace(vbCrLf, vbLf).Replace(vbCr, vbLf)
        Dim row As String
        For Each row In raw.Split(ChrW(10))
            If row = "" Then Continue For
            Dim code = CodeOf(row)
            If code = "" Then
                current = New PalmGroup With {.Title = row, .Column = ColumnOf(row), .Tab = TabOf(row)}
                current.Lines.Add(New PalmLine With {.Text = row, .Label = row, .IsHeading = True})
                groups.Add(current)
            Else
                If current Is Nothing Then
                    current = New PalmGroup With {.Title = "Catalog", .Column = 2, .Tab = "More"}
                    groups.Add(current)
                End If
                current.Lines.Add(Feature(row, code))
            End If
        Next
        Return groups
    End Function

    ''' <summary>Parvat values from the legacy mount list. Mount skips the lookup.</summary>
    Public Shared Function Mounts() As IReadOnlyList(Of String)
        Return New String() {
            "Mount", "SR", "CN", "MG", "BD", "GR", "SK", "SN", "RH", "KT",
            "SRCN", "SRMG", "SRBD", "SRGR", "SRSK", "SKSN", "SRRH", "SRKT",
            "CNMG", "CNBD", "CNGR", "CNSK", "CNSN", "CNRH", "CNKT",
            "MGBD", "MGGR", "MGSK", "MGSN", "MGRH", "MGKT",
            "BDGR", "BDSK", "BDSN", "BDRH", "BDKT",
            "GRSK", "GRSN", "GRRH", "GRKT", "SKSN", "SKRH", "SKKT", "SNRH", "SNKT",
            "R1", "R2", "R3", "R4", "R5", "R6", "R7", "R8", "R9", "R10", "R11", "R12"}
    End Function

    ''' <summary>Upay values from the legacy remedy list. Remedy skips the lookup.</summary>
    Public Shared Function Remedies() As IReadOnlyList(Of String)
        Return New String() {"Remedy", "SRU", "CNU", "MGU", "BDU", "GRU", "SKU", "SNU", "RHU", "KTU"}
    End Function

    ''' <summary>Lucky values from the legacy list. Lucky skips the lookup.</summary>
    Public Shared Function Luckies() As IReadOnlyList(Of String)
        Return New String() {"Lucky", "N1", "N2", "N3", "N4", "N5", "N6", "N7", "N8", "N9"}
    End Function

    ''' <summary>Tabs that contain at least one group.</summary>
    Public Shared Function Tabs() As IReadOnlyList(Of String)
        Return New String() {"Palm & Hand", "Thumb", "Head", "Fate", "Heart", "Life", "Sun", "Health", "Marriage", "Children", "More"}
    End Function

    Private Shared Function Feature(line As String, code As String) As PalmLine
        Dim open = line.LastIndexOf("("c)
        Dim body = line.Substring(0, open).Trim()
        Dim number = ""
        Dim label = body
        Dim dot = body.IndexOf("."c)
        Dim parsed As Integer
        If dot > 0 AndAlso dot <= 3 AndAlso Integer.TryParse(body.Substring(0, dot), parsed) Then
            number = parsed.ToString()
            label = body.Substring(dot + 1).Trim()
        End If
        Return New PalmLine With {.Text = line, .Code = code, .Number = number, .Label = label}
    End Function

    Private Shared Function ColumnOf(title As String) As Integer
        Select Case title
            Case "TYPE OF PALM", "TYPE OF HAND", "TYPE OF THUMB", "LINE OF HEAD", "COMMENCEMENT OF LINE OF HEAD", "TERMINATION OF LINE OF HEAD"
                Return 0
            Case "MISCELLANEOUS TYPE OF LINE OF HEAD", "LINE OF FATE", "RISING POINT OF LINE OF FATE", "TERMINATION OF LINE OF FATE", "LINE OF HEART", "COMMENCEMENT OF LINE OF HEART"
                Return 1
            Case Else
                Return 2
        End Select
    End Function

    Private Shared Function TabOf(title As String) As String
        Select Case title
            Case "TYPE OF PALM", "TYPE OF HAND"
                Return "Palm & Hand"
            Case "TYPE OF THUMB"
                Return "Thumb"
            Case "LINE OF HEAD", "COMMENCEMENT OF LINE OF HEAD", "TERMINATION OF LINE OF HEAD", "MISCELLANEOUS TYPE OF LINE OF HEAD"
                Return "Head"
            Case "LINE OF FATE", "RISING POINT OF LINE OF FATE", "TERMINATION OF LINE OF FATE"
                Return "Fate"
            Case "LINE OF HEART", "COMMENCEMENT OF LINE OF HEART"
                Return "Heart"
            Case "LINE OF LIFE", "Line of Life : General"
                Return "Life"
            Case "LINE OF SUN", "Commencement of Line of Sun"
                Return "Sun"
            Case "LINE OF HEALTH", "Commencement of Line of Health"
                Return "Health"
            Case "LINE OF UNION (MARRIAGE)", "GENERAL"
                Return "Marriage"
            Case "LINES OF CHILDREN"
                Return "Children"
            Case Else
                Return "More"
        End Select
    End Function
End Class
