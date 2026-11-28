Imports System
Imports System.Collections.Generic
Imports System.Drawing
Imports System.Windows.Forms

''' <summary>Name pyramid. Each row is the digit row already calculated. The last cell uses the primary fill.</summary>
Public Class PyramidChart
    Inherits Control

    Private ReadOnly _rows As New List(Of Integer())()
    Private _number As Integer

    Public Sub New()
        SetStyle(ControlStyles.AllPaintingInWmPaint Or ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw Or ControlStyles.UserPaint, True)
        Dock = DockStyle.Top
        BackColor = Theme.Window
        AccessibleName = "Pyramid of name"
        Height = Theme.Px(Me, 48)
    End Sub

    ''' <summary>Shows the stored pyramid rows and the pyramid number under them.</summary>
    Public Sub ShowRows(rows As IList(Of Integer()), pyramidNumber As Integer)
        _rows.Clear()
        If rows IsNot Nothing Then
            Dim row As Integer()
            For Each row In rows
                _rows.Add(row)
            Next
        End If
        _number = pyramidNumber
        Dim rowsHigh = Math.Max(1, _rows.Count)
        Height = Theme.Px(Me, 12) + rowsHigh * Theme.Px(Me, 32) + Theme.Px(Me, 28)
        MinimumSize = New Size(0, Height)
        Invalidate()
    End Sub

    Public Overrides Function GetPreferredSize(proposedSize As Size) As Size
        Return New Size(Math.Max(proposedSize.Width, Theme.Px(Me, 160)), Height)
    End Function

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        MyBase.OnPaint(e)
        Theme.Quality(e.Graphics)
        If _rows.Count = 0 Then
            TextRenderer.DrawText(e.Graphics, ReportText.Missing, Theme.ReportMissing, ClientRectangle, Theme.TextMuted, TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter)
            Return
        End If
        Dim cell = Theme.Px(Me, 26)
        Dim stepX = Theme.Px(Me, 30)
        Dim stepY = Theme.Px(Me, 32)
        Dim top = Theme.Px(Me, 4)
        Dim rowIndex = 0
        Dim row As Integer()
        For Each row In _rows
            Dim rowWidth = Math.Max(0, row.Length) * stepX
            Dim x = Math.Max(Theme.Px(Me, 4), (ClientSize.Width - rowWidth) \ 2)
            Dim cellIndex = 0
            While cellIndex < row.Length
                Dim last = rowIndex = _rows.Count - 1
                Dim bounds As New Rectangle(x, top, cell, Theme.Px(Me, 24))
                Dim fill = If(last, Theme.Primary, Theme.NumberColor(row(cellIndex)))
                Using path = Theme.Round(bounds, Theme.RadiusControl)
                    Using brush As New SolidBrush(fill)
                        e.Graphics.FillPath(brush, path)
                    End Using
                End Using
                TextRenderer.DrawText(e.Graphics, row(cellIndex).ToString(), Theme.Small, bounds, Theme.OnPrimary, TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter)
                x += stepX
                cellIndex += 1
            End While
            top += stepY
            rowIndex += 1
        Next
        Dim prefix = "Pyramid number of your name is "
        Dim numberText = _number.ToString()
        Dim prefixSize = TextRenderer.MeasureText(e.Graphics, prefix, Theme.Body, New Size(Integer.MaxValue, Theme.Px(Me, 22)), TextFormatFlags.NoPadding)
        Dim numberSize = TextRenderer.MeasureText(e.Graphics, numberText, Theme.BodyStrong, New Size(Integer.MaxValue, Theme.Px(Me, 22)), TextFormatFlags.NoPadding)
        Dim captionY = top + Theme.Px(Me, 4)
        Dim captionX = Math.Max(Theme.Px(Me, 4), (ClientSize.Width - prefixSize.Width - numberSize.Width) \ 2)
        TextRenderer.DrawText(e.Graphics, prefix, Theme.Body, New Point(captionX, captionY), Theme.TextMuted, TextFormatFlags.NoPadding)
        TextRenderer.DrawText(e.Graphics, numberText, Theme.BodyStrong, New Point(captionX + prefixSize.Width, captionY), Theme.Primary, TextFormatFlags.NoPadding)
    End Sub
End Class
