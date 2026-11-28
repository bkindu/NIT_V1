Imports System.Collections.Generic
Imports System.Text

''' <summary>Splits a legacy report into sheets at the Page No. footer. The footer stays on its sheet. A form feed is the break and is not drawn.</summary>
Public NotInheritable Class LegacyPages
    Private Sub New()
    End Sub

    ''' <summary>One sheet per legacy page. Lines inside a sheet are separated by a line feed.</summary>
    Public Shared Function Split(report As String) As IReadOnlyList(Of String)
        Dim sheets As New List(Of String)()
        Dim page As New List(Of String)()
        Dim line As String
        For Each line In Lines(If(report, ""))
            If line = ChrW(12).ToString() Then
                Close(sheets, page)
                page = New List(Of String)()
                Continue For
            End If
            page.Add(line)
            If line.IndexOf("Page No. :", StringComparison.Ordinal) >= 0 Then
                Close(sheets, page)
                page = New List(Of String)()
            End If
        Next
        Close(sheets, page)
        If sheets.Count = 0 Then sheets.Add("")
        Return sheets
    End Function

    ''' <summary>Lines of one sheet. The line feed used by <see cref="Split"/> is the separator.</summary>
    Public Shared Function LinesOf(page As String) As IReadOnlyList(Of String)
        If page Is Nothing OrElse page.Length = 0 Then Return New String() {""}
        Return page.Split(ChrW(10))
    End Function

    ''' <summary>True when the sheet has at least one non-whitespace character.</summary>
    Public Shared Function HasContent(page As String) As Boolean
        If page Is Nothing OrElse page.Length = 0 Then Return False
        Dim line As String
        For Each line In LinesOf(page)
            If line.Trim().Length > 0 Then Return True
        Next
        Return False
    End Function

    ''' <summary>Drops trailing blank lines. Empty or whitespace-only sheets become Nothing.</summary>
    Public Shared Function CompactSheet(page As String) As String
        If Not HasContent(page) Then Return Nothing
        Dim rows = New List(Of String)(LinesOf(page))
        While rows.Count > 0 AndAlso rows(rows.Count - 1).Trim().Length = 0
            rows.RemoveAt(rows.Count - 1)
        End While
        Return String.Join(ChrW(10), rows)
    End Function

    ''' <summary>Compacts each sheet and drops whitespace-only ones. Keeps one empty sheet when nothing remains.</summary>
    Public Shared Function CompactSheets(sheets As IReadOnlyList(Of String)) As IReadOnlyList(Of String)
        Dim result As New List(Of String)()
        If sheets Is Nothing Then
            result.Add("")
            Return result
        End If
        Dim sheet As String
        For Each sheet In sheets
            Dim packed = CompactSheet(sheet)
            If packed IsNot Nothing Then result.Add(packed)
        Next
        If result.Count = 0 Then result.Add("")
        Return result
    End Function

    Private Shared Sub Close(sheets As List(Of String), page As List(Of String))
        If page.Count = 0 Then Return
        Dim packed = CompactSheet(String.Join(ChrW(10), page))
        If packed Is Nothing Then Return
        sheets.Add(packed)
    End Sub

    Private Shared Function Lines(report As String) As List(Of String)
        Dim rows As New List(Of String)()
        Dim buffer As New StringBuilder()
        Dim index = 0
        While index < report.Length
            Dim ch = report(index)
            If ch = ChrW(12) Then
                If buffer.Length > 0 Then
                    rows.Add(buffer.ToString())
                    buffer.Clear()
                End If
                rows.Add(ChrW(12).ToString())
                index += 1
            ElseIf ch = ChrW(13) OrElse ch = ChrW(10) Then
                If ch = ChrW(13) AndAlso index + 1 < report.Length AndAlso report(index + 1) = ChrW(10) Then index += 1
                rows.Add(buffer.ToString())
                buffer.Clear()
                index += 1
            Else
                buffer.Append(ch)
                index += 1
            End If
        End While
        If buffer.Length > 0 Then rows.Add(buffer.ToString())
        Return rows
    End Function
End Class
