Imports System
Imports System.Collections.Generic
Imports System.Globalization

''' <summary>Shared display rules for empty values, text-art rules, and repeated lines.</summary>
Public NotInheritable Class ReportText
    Private Sub New()
    End Sub

    Public Const Missing As String = "No value returned"
    Public Const CompanyLine As String = "NIRMALA ASTROLOGY, 58-A/3, SIDHU COL, BHADSON RD, PTA, Ph:2361787, 9855110123"

    ''' <summary>True when the stored text has nothing to show.</summary>
    Public Shared Function IsMissing(value As String) As Boolean
        Dim text = If(value, "").Trim()
        Return text = "" OrElse text = "—" OrElse text = "-" OrElse text = "--"
    End Function

    ''' <summary>Value text, or the shared missing phrase.</summary>
    Public Shared Function Display(value As String) As String
        If IsMissing(value) Then Return Missing
        Return value.Trim()
    End Function

    ''' <summary>True when the line is only "=", "-" or "*" characters.</summary>
    Public Shared Function IsRule(line As String) As Boolean
        Dim text = If(line, "").Trim()
        If text.Length < 3 Then Return False
        Return text.Trim("="c).Length = 0 OrElse text.Trim("-"c).Length = 0 OrElse text.Trim("*"c).Length = 0
    End Function

    ''' <summary>Drops rule lines and a line that repeats the one before it.</summary>
    Public Shared Function CleanLines(lines As IEnumerable(Of String)) As List(Of String)
        Dim cleaned As New List(Of String)()
        If lines Is Nothing Then Return cleaned
        Dim previous = ""
        Dim line As String
        For Each line In lines
            Dim text = If(line, "").Trim()
            If text = "" OrElse IsRule(text) Then Continue For
            If String.Equals(text, previous, StringComparison.OrdinalIgnoreCase) Then Continue For
            cleaned.Add(text)
            previous = text
        Next
        Return cleaned
    End Function

    ''' <summary>Turns an all-cap heading into sentence case. Mixed case is left as stored.</summary>
    Public Shared Function SentenceCase(heading As String) As String
        Dim text = If(heading, "").Trim()
        If text = "" Then Return ""
        Dim letters = text.Replace(" ", "").Replace("-", "")
        If letters = "" OrElse letters <> letters.ToUpperInvariant() Then Return text
        Dim lower = text.ToLower(CultureInfo.InvariantCulture)
        Return Char.ToUpper(lower(0), CultureInfo.InvariantCulture) & lower.Substring(1)
    End Function
End Class
