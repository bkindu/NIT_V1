Imports System
Imports System.Collections.Generic
Imports System.Drawing
Imports System.Windows.Forms

''' <summary>Two to four key results. Label above the value.</summary>
Public Class SummaryStrip
    Inherits TableLayoutPanel

    Public Sub New()
        AutoSize = True
        AutoSizeMode = AutoSizeMode.GrowAndShrink
        Dock = DockStyle.Top
        BackColor = Theme.Card
        Padding = New Padding(8, 8, 8, 8)
        Margin = New Padding(0, 0, 0, 8)
        RowCount = 1
        RowStyles.Add(New RowStyle(SizeType.AutoSize))
    End Sub

    Public Sub SetItems(items As IList(Of KeyValuePair(Of String, String)))
        Controls.Clear()
        ColumnStyles.Clear()
        Dim count = If(items Is Nothing, 0, Math.Min(6, items.Count))
        ColumnCount = Math.Max(1, count)
        Dim index = 0
        While index < count
            ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F / count))
            Dim item = items(index)
            Dim cell As New TableLayoutPanel With {.Dock = DockStyle.Top, .AutoSize = True, .ColumnCount = 1, .RowCount = 2, .BackColor = Theme.Card, .Margin = New Padding(8, 4, 8, 4)}
            cell.RowStyles.Add(New RowStyle(SizeType.AutoSize))
            cell.RowStyles.Add(New RowStyle(SizeType.AutoSize))
            cell.Controls.Add(New Label With {.Text = item.Key, .AutoSize = True, .Font = Theme.ReportLabel, .ForeColor = Theme.TextMuted, .Margin = Padding.Empty}, 0, 0)
            cell.Controls.Add(New Label With {.Text = ReportText.Display(item.Value), .AutoSize = True, .Font = Theme.SectionTitle, .ForeColor = Theme.TextPrimary, .Margin = New Padding(0, 2, 0, 0)}, 0, 1)
            Controls.Add(cell, index, 0)
            index += 1
        End While
        MinimumSize = New Size(0, Theme.Px(Me, 64))
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        MyBase.OnPaint(e)
        Using pen As New Pen(Theme.CardBorder)
            e.Graphics.DrawRectangle(pen, 0, 0, Width - 1, Height - 1)
        End Using
    End Sub
End Class
