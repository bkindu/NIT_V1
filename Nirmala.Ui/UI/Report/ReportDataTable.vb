Imports System
Imports System.Collections.Generic
Imports System.Drawing
Imports System.Windows.Forms

''' <summary>One row of a report table. Hint is a muted second line in one cell.</summary>
Public Class ReportRow
    Public Property Cells As String()
    Public Property Hint As String = ""
    Public Property HintColumn As Integer = 1
    Public Property RightAlign As Boolean()
    Public Property RowBack As Color
    Public Property CellInk As Color()
    Public Property ShowMissing As Boolean
End Class

''' <summary>Header on cream, thin row rules, optional right-aligned numbers.</summary>
Public Class ReportDataTable
    Inherits TableLayoutPanel

    Private _headers As String() = New String() {}

    ''' <summary>Maroon header with white text. Panchang keeps the cream header.</summary>
    Public Property MaroonHeader As Boolean

    Public Sub New()
        AutoSize = True
        AutoSizeMode = AutoSizeMode.GrowAndShrink
        Dock = DockStyle.Top
        BackColor = Theme.Window
        Margin = Padding.Empty
    End Sub

    ''' <summary>Column titles. Right-aligned columns are for numbers and clock times.</summary>
    Public Sub SetColumns(headers As IList(Of String))
        Dim count = If(headers Is Nothing, 0, headers.Count)
        ReDim _headers(Math.Max(0, count) - 1)
        ColumnCount = Math.Max(1, count)
        ColumnStyles.Clear()
        Dim index = 0
        While index < count
            _headers(index) = headers(index)
            ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F / count))
            index += 1
        End While
    End Sub

    ''' <summary>Replaces the body under the header.</summary>
    Public Sub SetRows(rows As IList(Of ReportRow))
        SuspendLayout()
        Controls.Clear()
        RowStyles.Clear()
        Dim columns = Math.Max(1, _headers.Length)
        Dim headerHeight = Theme.Px(Me, 32)
        Dim rowHeight = Theme.Px(Me, 36)
        Dim hintExtra = Theme.Px(Me, 16)
        RowCount = 1
        RowStyles.Add(New RowStyle(SizeType.Absolute, headerHeight))
        Dim column = 0
        While column < columns
            Dim title = If(column < _headers.Length, _headers(column), "")
            Controls.Add(Cell(title, True, False, "", If(MaroonHeader, Theme.Primary, Theme.Card), If(MaroonHeader, Theme.White, Theme.TextMuted), False), column, 0)
            column += 1
        End While
        Dim total = headerHeight
        Dim index = 0
        Dim count = If(rows Is Nothing, 0, rows.Count)
        While index < count
            Dim row = rows(index)
            Dim tall = row IsNot Nothing AndAlso row.Hint <> ""
            Dim height = If(tall, rowHeight + hintExtra, rowHeight)
            RowCount = index + 2
            RowStyles.Add(New RowStyle(SizeType.Absolute, height))
            column = 0
            While column < columns
                Dim text = ""
                If row IsNot Nothing AndAlso row.Cells IsNot Nothing AndAlso column < row.Cells.Length Then text = If(row.Cells(column), "")
                Dim right = row IsNot Nothing AndAlso row.RightAlign IsNot Nothing AndAlso column < row.RightAlign.Length AndAlso row.RightAlign(column)
                Dim hint = If(tall AndAlso column = row.HintColumn, row.Hint, "")
                Dim back = Theme.Window
                If row IsNot Nothing AndAlso Not row.RowBack.IsEmpty Then back = row.RowBack
                Dim ink = Theme.BodyText
                If row IsNot Nothing AndAlso row.CellInk IsNot Nothing AndAlso column < row.CellInk.Length AndAlso Not row.CellInk(column).IsEmpty Then ink = row.CellInk(column)
                Dim missing = row IsNot Nothing AndAlso row.ShowMissing
                Controls.Add(Cell(text, False, right, hint, back, ink, missing), column, index + 1)
                column += 1
            End While
            total += height
            index += 1
        End While
        Height = total
        ResumeLayout()
    End Sub

    Private Function Cell(text As String, header As Boolean, right As Boolean, hint As String, back As Color, ink As Color, showMissing As Boolean) As Control
        Dim missing = Not header AndAlso showMissing AndAlso ReportText.IsMissing(text)
        Dim host As New Panel With {.Dock = DockStyle.Fill, .Margin = Padding.Empty, .BackColor = back}
        AddHandler host.Paint, Sub(sender, args)
                                    Using pen As New Pen(Theme.CardBorder)
                                        args.Graphics.DrawLine(pen, 0, host.Height - 1, host.Width, host.Height - 1)
                                    End Using
                                End Sub
        Dim align = If(right, ContentAlignment.MiddleRight, ContentAlignment.MiddleLeft)
        Dim shown = If(missing, ReportText.Missing, text)
        Dim label As New Label With {
            .Text = shown,
            .Dock = DockStyle.Top,
            .Height = Theme.Px(Me, 28),
            .Font = If(header, Theme.BodyStrong, If(missing, Theme.ReportMissing, Theme.Body)),
            .ForeColor = If(missing, Theme.TextMuted, ink),
            .BackColor = back,
            .TextAlign = align,
            .Padding = New Padding(4, 4, 8, 0),
            .AccessibleName = If(shown = "", text, shown)
        }
        If hint <> "" Then
            Dim note As New Label With {
                .Text = hint,
                .Dock = DockStyle.Top,
                .Height = Theme.Px(Me, 16),
                .Font = Theme.ReportMissing,
                .ForeColor = Theme.TextMuted,
                .TextAlign = ContentAlignment.TopLeft,
                .Padding = New Padding(4, 0, 8, 0)
            }
            host.Controls.Add(note)
        End If
        host.Controls.Add(label)
        Return host
    End Function
End Class
