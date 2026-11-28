Imports System.Collections.Generic
Imports System.Text

''' <summary>The Lal Kitab pages already written. Fields stay empty when the text does not contain them.</summary>
Public NotInheritable Class LalKitabSheet
    Public Property YearOfAge As String = ""
    Public Property BirthDate As String = ""
    Public Property BirthTime As String = ""
    Public Property Place As String = ""
    Public Property SystemName As String = ""
    Public Property Publisher As String = ""
    Public Property JanamChart As String = ""
    Public Property VarshChart As String = ""
    Public Property RemedyNote As String = ""
    Public Property Remainder As String = ""
    Public Property PageLabel As String = ""
    Public Property SplitOk As Boolean
End Class

''' <summary>Splits a finished Lal Kitab report. It does not calculate houses.</summary>
Public NotInheritable Class LalKitabReport
    Private Sub New()
    End Sub

    ''' <summary>Reads titles, the two charts, and the remedy note from the stored report.</summary>
    Public Shared Function Read(text As String) As LalKitabSheet
        Dim sheet As New LalKitabSheet()
        If text Is Nothing Then text = ""
        Dim lines = SplitLines(text)
        sheet.YearOfAge = After(text, "year of age =")
        sheet.SystemName = If(text.IndexOf("JYOTISH KI LAL-KITAB", StringComparison.Ordinal) >= 0, "JYOTISH KI LAL-KITAB", "")
        ReadBirth(text, sheet)
        Dim janam = IndexOfTitle(lines, "JANAM KUNDLI")
        Dim varsh = IndexOfTitle(lines, "VARSH KUNDLI")
        Dim remedy = IndexOfContains(lines, "REMEDIES ARE GIVEN")
        sheet.Publisher = PublisherLine(lines, If(janam >= 0, janam, lines.Count))
        sheet.PageLabel = PageLabel(text)
        If janam >= 0 AndAlso varsh > janam Then
            Dim janamEnd = varsh
            Dim varshEnd = If(remedy > varsh, remedy, lines.Count)
            sheet.JanamChart = Join(lines, janam + 1, janamEnd)
            sheet.VarshChart = Join(lines, varsh + 1, varshEnd)
            sheet.SplitOk = True
        End If
        If remedy >= 0 Then
            sheet.RemedyNote = lines(remedy).Trim()
            sheet.Remainder = Join(lines, remedy + 1, lines.Count)
        ElseIf Not sheet.SplitOk Then
            sheet.Remainder = text
        End If
        Return sheet
    End Function

    Private Shared Function SplitLines(text As String) As List(Of String)
        Dim rows As New List(Of String)()
        Dim raw = text.Replace(vbCrLf, vbLf).Replace(vbCr, vbLf)
        Dim row As String
        For Each row In raw.Split(ChrW(10))
            rows.Add(row)
        Next
        Return rows
    End Function

    Private Shared Function IndexOfTitle(lines As IReadOnlyList(Of String), title As String) As Integer
        Dim index As Integer
        For index = 0 To lines.Count - 1
            If lines(index).Trim() = title Then Return index
        Next
        Return -1
    End Function

    Private Shared Function IndexOfContains(lines As IReadOnlyList(Of String), token As String) As Integer
        Dim index As Integer
        For index = 0 To lines.Count - 1
            If lines(index).IndexOf(token, StringComparison.Ordinal) >= 0 Then Return index
        Next
        Return -1
    End Function

    Private Shared Function Join(lines As IReadOnlyList(Of String), from As Integer, until As Integer) As String
        Dim builder As New StringBuilder()
        Dim index As Integer
        For index = from To until - 1
            If builder.Length > 0 Then builder.Append(vbLf)
            builder.Append(lines(index))
        Next
        Return builder.ToString()
    End Function

    Private Shared Function After(text As String, token As String) As String
        Dim at = text.IndexOf(token, StringComparison.OrdinalIgnoreCase)
        If at < 0 Then Return ""
        Dim rest = text.Substring(at + token.Length).Trim()
        Dim digits As New StringBuilder()
        Dim character As Char
        For Each character In rest
            If Char.IsDigit(character) Then
                digits.Append(character)
            ElseIf digits.Length > 0 Then
                Exit For
            End If
        Next
        Return digits.ToString()
    End Function

    Private Shared Sub ReadBirth(text As String, sheet As LalKitabSheet)
        Dim marker = "Dt of birth :"
        Dim at = text.IndexOf(marker, StringComparison.Ordinal)
        If at < 0 Then Return
        Dim lineEnd = text.IndexOf(ChrW(10), at)
        If lineEnd < 0 Then lineEnd = text.IndexOf(ChrW(13), at)
        Dim line = If(lineEnd < 0, text.Substring(at), text.Substring(at, lineEnd - at))
        Dim rest = line.Substring(marker.Length).Trim()
        Dim open = rest.IndexOf("("c)
        Dim close = rest.IndexOf(")"c)
        Dim placeAt = rest.IndexOf("Place :", StringComparison.Ordinal)
        If open > 0 AndAlso close > open AndAlso placeAt > close Then
            sheet.BirthDate = rest.Substring(0, open).Trim()
            sheet.BirthTime = rest.Substring(open + 1, close - open - 1).Trim()
            sheet.Place = rest.Substring(placeAt + "Place :".Length).Trim()
        Else
            sheet.BirthDate = rest
        End If
    End Sub

    Private Shared Function PublisherLine(lines As IReadOnlyList(Of String), before As Integer) As String
        Dim found = ""
        Dim index As Integer
        Dim limit = Math.Min(before, lines.Count)
        For index = 0 To limit - 1
            If lines(index).IndexOf("NIRMALA ASTROLOGY", StringComparison.Ordinal) >= 0 Then found = lines(index).Trim()
        Next
        Return found
    End Function

    Private Shared Function PageLabel(text As String) As String
        Dim count = 0
        Dim from = 0
        Dim first = ""
        Do
            Dim at = text.IndexOf("Page No. :", from, StringComparison.Ordinal)
            If at < 0 Then Exit Do
            count += 1
            If first = "" Then
                Dim rest = text.Substring(at + "Page No. :".Length).Trim()
                Dim digits As New StringBuilder()
                Dim character As Char
                For Each character In rest
                    If Char.IsDigit(character) Then
                        digits.Append(character)
                    Else
                        Exit For
                    End If
                Next
                first = digits.ToString()
            End If
            from = at + 10
        Loop
        If count = 0 Then Return ""
        If first = "" Then first = "1"
        If count = 1 Then Return "Page " & first
        Return "Page " & first & " · " & count.ToString() & " pages"
    End Function
End Class
