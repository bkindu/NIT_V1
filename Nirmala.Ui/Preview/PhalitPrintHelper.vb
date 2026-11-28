Imports System.Collections.Generic
Imports System.Drawing
Imports System.Drawing.Printing

''' <summary>
''' Paginates and prints Phaladesh (Text_Phalit) content while honoring legacy Chr(12) section
''' breaks and skipping empty/whitespace-only sections so blank pages are never emitted.
''' </summary>
Public NotInheritable Class PhalitPrintHelper
    Private Sub New()
    End Sub

    ''' <summary>
    ''' Splits on Chr(12) form-feed breaks, trims outer blank lines, and drops empty sections
    ''' (such as Remedy emitting Chr(12) before Exit Sub in English mode).
    ''' </summary>
    Public Shared Function SplitNonEmptySections(text As String) As IReadOnlyList(Of String)
        Dim result As New List(Of String)()
        If String.IsNullOrWhiteSpace(text) Then Return result
        Dim normalized = text.Replace(vbCrLf, vbLf).Replace(vbCr, vbLf)
        Dim rawSections = normalized.Split(ChrW(12))
        For Each raw In rawSections
            Dim cleaned = TrimBlankEdges(raw)
            If cleaned.Length > 0 Then result.Add(cleaned)
        Next
        Return result
    End Function

    ''' <summary>
    ''' Splits text into printable pages that fit inside <paramref name="bounds"/> with zero blank pages.
    ''' </summary>
    Public Shared Function Paginate(g As Graphics, text As String, font As Font, bounds As RectangleF) As IReadOnlyList(Of String)
        Dim pages As New List(Of String)()
        If g Is Nothing OrElse font Is Nothing OrElse bounds.Width <= 0 OrElse bounds.Height <= 0 Then Return pages
        Dim sections = SplitNonEmptySections(text)
        If sections.Count = 0 Then Return pages

        Using sf As New StringFormat(StringFormat.GenericTypographic)
            sf.FormatFlags = StringFormatFlags.LineLimit
            sf.Trimming = StringTrimming.Word
            For Each section In sections
                Dim remaining = section
                While remaining.Length > 0
                    remaining = TrimLeadingBlankLines(remaining)
                    If String.IsNullOrWhiteSpace(remaining) Then Exit While
                    Dim chars As Integer = 0
                    Dim lines As Integer = 0
                    g.MeasureString(remaining, font, bounds.Size, sf, chars, lines)
                    If chars <= 0 Then Exit While
                    Dim chunk = remaining.Substring(0, chars).TrimEnd()
                    If Not String.IsNullOrWhiteSpace(chunk) Then
                        pages.Add(chunk)
                    End If
                    remaining = remaining.Substring(chars)
                End While
            Next
        End Using
        Return pages
    End Function

    ''' <summary>Prints Phaladesh text on A4 with 0.5-inch margins and zero blank pages.</summary>
    Public Shared Sub Print(text As String, font As Font)
        If String.IsNullOrWhiteSpace(text) OrElse font Is Nothing Then Return
        Dim pages As IReadOnlyList(Of String) = Nothing
        Dim pageIndex = 0
        Using doc As New PrintDocument()
            doc.DefaultPageSettings.Margins = New Margins(50, 50, 50, 50)
            AddHandler doc.PrintPage,
                Sub(sender As Object, e As PrintPageEventArgs)
                    If pages Is Nothing Then
                        pages = Paginate(e.Graphics, text, font, e.MarginBounds)
                    End If
                    If pages.Count = 0 OrElse pageIndex >= pages.Count Then
                        e.HasMorePages = False
                        Return
                    End If
                    Using brush As New SolidBrush(Theme.BodyText)
                        Using sf As New StringFormat(StringFormat.GenericTypographic)
                            sf.FormatFlags = StringFormatFlags.LineLimit
                            sf.Trimming = StringTrimming.Word
                            e.Graphics.DrawString(pages(pageIndex), font, brush, e.MarginBounds, sf)
                        End Using
                    End Using
                    pageIndex += 1
                    e.HasMorePages = pageIndex < pages.Count
                End Sub
            doc.Print()
        End Using
    End Sub

    Private Shared Function TrimBlankEdges(section As String) As String
        If String.IsNullOrWhiteSpace(section) Then Return ""
        Dim lines = section.Split(ChrW(10))
        Dim first = 0
        While first < lines.Length AndAlso String.IsNullOrWhiteSpace(lines(first))
            first += 1
        End While
        Dim last = lines.Length - 1
        While last >= first AndAlso String.IsNullOrWhiteSpace(lines(last))
            last -= 1
        End While
        If first > last Then Return ""
        Return String.Join(vbLf, lines, first, last - first + 1)
    End Function

    Private Shared Function TrimLeadingBlankLines(text As String) As String
        If String.IsNullOrEmpty(text) Then Return ""
        Dim lines = text.Split(ChrW(10))
        Dim first = 0
        While first < lines.Length AndAlso String.IsNullOrWhiteSpace(lines(first))
            first += 1
        End While
        If first >= lines.Length Then Return ""
        Return String.Join(vbLf, lines, first, lines.Length - first)
    End Function
End Class
