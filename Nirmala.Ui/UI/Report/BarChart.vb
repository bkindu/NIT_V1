Imports System
Imports System.Collections.Generic
Imports System.Drawing
Imports System.Windows.Forms

''' <summary>Count tiles for numbers 1 to 9, with a bar under each tile that has a count.</summary>
Public Class BarChart
    Inherits Control

    Private _counts As Integer() = New Integer() {0, 0, 0, 0, 0, 0, 0, 0, 0}
    Private _caption As String = ""

    Public Sub New()
        SetStyle(ControlStyles.AllPaintingInWmPaint Or ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw Or ControlStyles.UserPaint, True)
        Dock = DockStyle.Top
        BackColor = Theme.Window
        AccessibleName = "Number frequency"
        Height = Theme.Px(Me, 148)
        MinimumSize = New Size(0, Height)
    End Sub

    Public Property Caption As String
        Get
            Return _caption
        End Get
        Set(value As String)
            _caption = If(value, "")
            Invalidate()
        End Set
    End Property

    Public Sub SetCounts(counts As IList(Of Integer))
        Dim index = 0
        While index < 9
            _counts(index) = 0
            If counts IsNot Nothing AndAlso index < counts.Count Then _counts(index) = Math.Max(0, counts(index))
            index += 1
        End While
        Invalidate()
    End Sub

    Public Overrides Function GetPreferredSize(proposedSize As Size) As Size
        Return New Size(Math.Max(proposedSize.Width, Theme.Px(Me, 320)), Height)
    End Function

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        Dim g = e.Graphics
        Theme.Quality(g)
        g.Clear(BackColor)
        Dim max = 1
        Dim count As Integer
        For Each count In _counts
            If count > max Then max = count
        Next
        Dim left = Theme.Px(Me, 8)
        Dim slot = Math.Max(Theme.Px(Me, 36), (Width - left * 2) \ 9)
        Dim tileHeight = Theme.Px(Me, 48)
        Dim top = Theme.Px(Me, 4)
        Dim barTop = top + tileHeight + Theme.Px(Me, 10)
        Dim barRoom = Math.Max(Theme.Px(Me, 36), Height - barTop - Theme.Px(Me, 8))
        Dim index = 0
        While index < 9
            Dim value = _counts(index)
            Dim missing = value = 0
            Dim x = left + index * slot
            Dim tile As New Rectangle(x + Theme.Px(Me, 4), top, Math.Max(Theme.Px(Me, 24), slot - Theme.Px(Me, 8)), tileHeight)
            Using path = Theme.Round(tile, Theme.RadiusControl)
                Using brush As New SolidBrush(If(missing, Theme.Card, Theme.NumberColor(index + 1)))
                    g.FillPath(brush, path)
                End Using
                If missing Then
                    Using pen As New Pen(Theme.Error, 1.6F)
                        g.DrawPath(pen, path)
                    End Using
                End If
            End Using
            Dim ink = If(missing, Theme.BodyText, Theme.OnPrimary)
            Dim countInk = If(missing, Theme.TextMuted, Theme.OnPrimary)
            TextRenderer.DrawText(g, (index + 1).ToString(), Theme.ReportLabel, New Rectangle(tile.X, tile.Y + Theme.Px(Me, 4), tile.Width, Theme.Px(Me, 18)), ink, TextFormatFlags.HorizontalCenter)
            TextRenderer.DrawText(g, value.ToString(), Theme.BodyStrong, New Rectangle(tile.X, tile.Y + Theme.Px(Me, 22), tile.Width, Theme.Px(Me, 22)), countInk, TextFormatFlags.HorizontalCenter)
            If value > 0 Then
                Dim barHeight = Math.Max(Theme.Px(Me, 4), CInt(barRoom * (value / CSng(max))))
                Dim barWidth = Math.Max(Theme.Px(Me, 10), tile.Width \ 2)
                Dim bar As New Rectangle(tile.X + (tile.Width - barWidth) \ 2, barTop + barRoom - barHeight, barWidth, barHeight)
                Using brush As New SolidBrush(Theme.NumberColor(index + 1))
                    g.FillRectangle(brush, bar)
                End Using
            End If
            index += 1
        End While
        If _caption <> "" Then
            TextRenderer.DrawText(g, _caption, Theme.ReportLabel, New Rectangle(left, Height - Theme.Px(Me, 18), Width - left * 2, Theme.Px(Me, 16)), Theme.TextMuted, TextFormatFlags.Left)
        End If
    End Sub
End Class
