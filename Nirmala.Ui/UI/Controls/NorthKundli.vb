Imports System.Collections.Generic
Imports System.Drawing
Imports System.Windows.Forms

''' <summary>North Indian diamond drawn from sign numbers and planet letters already printed.</summary>
Public Class NorthKundli
    Inherits Control

    Private Shared ReadOnly BodyAt() As PointF = {
        New PointF(0.5F, 0.18F),
        New PointF(0.22F, 0.12F), New PointF(0.12F, 0.28F), New PointF(0.2F, 0.5F),
        New PointF(0.12F, 0.72F), New PointF(0.22F, 0.88F), New PointF(0.5F, 0.82F),
        New PointF(0.78F, 0.88F), New PointF(0.88F, 0.72F), New PointF(0.8F, 0.5F),
        New PointF(0.88F, 0.28F), New PointF(0.78F, 0.12F)}
    Private Shared ReadOnly SignAt() As PointF = {
        New PointF(0.5F, 0.06F),
        New PointF(0.12F, 0.05F), New PointF(0.05F, 0.18F), New PointF(0.08F, 0.5F),
        New PointF(0.05F, 0.82F), New PointF(0.12F, 0.95F), New PointF(0.5F, 0.94F),
        New PointF(0.88F, 0.95F), New PointF(0.95F, 0.82F), New PointF(0.92F, 0.5F),
        New PointF(0.95F, 0.18F), New PointF(0.88F, 0.05F)}

    Private ReadOnly _signs(11) As String
    Private ReadOnly _labels(11) As String
    Private _found As Boolean

    Public Sub New()
        SetStyle(ControlStyles.AllPaintingInWmPaint Or ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw Or ControlStyles.UserPaint, True)
        BackColor = Theme.Card
        MinimumSize = New Size(160, 160)
    End Sub

    ''' <summary>True when at least one house was read from the printed chart.</summary>
    Public ReadOnly Property Found As Boolean
        Get
            Return _found
        End Get
    End Property

    ''' <summary>House 1 is the first entry. Missing houses stay blank.</summary>
    Public Sub Apply(diagram As KundliDiagram)
        Dim index As Integer
        For index = 0 To 11
            _signs(index) = ""
            _labels(index) = ""
        Next
        _found = diagram IsNot Nothing AndAlso diagram.Found
        If _found Then
            For index = 0 To 11
                _signs(index) = diagram.Signs(index)
                _labels(index) = diagram.Labels(index)
            Next
        End If
        Invalidate()
    End Sub

    ''' <summary>Fills the twelve houses from lists already on the board. House 1 is index 0.</summary>
    Public Sub ShowHouses(signs As IList(Of String), labels As IList(Of String))
        Dim index As Integer
        For index = 0 To 11
            _signs(index) = ""
            _labels(index) = ""
        Next
        _found = False
        If signs IsNot Nothing Then
            For index = 0 To Math.Min(11, signs.Count - 1)
                _signs(index) = If(signs(index), "")
                If _signs(index) <> "" Then _found = True
            Next
        End If
        If labels IsNot Nothing Then
            For index = 0 To Math.Min(11, labels.Count - 1)
                _labels(index) = If(labels(index), "")
                If _labels(index) <> "" Then _found = True
            Next
        End If
        Invalidate()
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        MyBase.OnPaint(e)
        Dim g = e.Graphics
        Theme.Quality(g)
        g.Clear(Theme.Card)
        If Not _found Then
            TextRenderer.DrawText(g, "This chart is not in this report.", Theme.Body, ClientRectangle, Theme.TextMuted, TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter)
            Return
        End If
        Dim side = Math.Min(ClientSize.Width, ClientSize.Height) - 8
        If side < 80 Then Return
        Dim x = (ClientSize.Width - side) \ 2
        Dim y = Math.Max(0, (ClientSize.Height - side) \ 2)
        Dim centerX = x + side \ 2
        Dim centerY = y + side \ 2
        Using wash As New SolidBrush(Theme.ChartFill)
            g.FillPolygon(wash, New Point() {
                New Point(centerX, y),
                New Point(x + side, centerY),
                New Point(centerX, y + side),
                New Point(x, centerY)})
        End Using
        Using ink As New Pen(Theme.Primary, 1.6F)
            g.DrawRectangle(ink, x, y, side, side)
            g.DrawLine(ink, x, y, x + side, y + side)
            g.DrawLine(ink, x + side, y, x, y + side)
            g.DrawPolygon(ink, New Point() {
                New Point(centerX, y), New Point(x + side, centerY), New Point(centerX, y + side), New Point(x, centerY)})
        End Using
        Dim signFont = If(side >= 420, Theme.CardTitle, Theme.BodyStrong)
        Dim labelW = Math.Max(88, side \ 5)
        Dim labelH = If(side >= 420, 52, 40)
        Dim i As Integer
        For i = 0 To 11
            Dim signRect As New Rectangle(x + CInt(SignAt(i).X * side) - 16, y + CInt(SignAt(i).Y * side) - 12, 32, 24)
            TextRenderer.DrawText(g, _signs(i), signFont, signRect, Theme.TextMuted, TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter)
            Dim body As New Rectangle(x + CInt(BodyAt(i).X * side) - labelW \ 2, y + CInt(BodyAt(i).Y * side) - labelH \ 2, labelW, labelH)
            DrawPrinted(g, _labels(i), body)
        Next
    End Sub

    ''' <summary>Draws the printed tokens, two per line, in the maroon used for graha names.</summary>
    Private Shared Sub DrawPrinted(g As Graphics, text As String, bounds As Rectangle)
        If text Is Nothing OrElse text = "" OrElse bounds.Width < 8 OrElse bounds.Height < 8 Then Return
        Dim tokens = text.Split({" "c}, StringSplitOptions.RemoveEmptyEntries)
        If tokens.Length = 0 Then Return
        Dim lines = (tokens.Length + 1) \ 2
        Dim lineHeight = Math.Max(12, Math.Min(18, bounds.Height \ lines))
        Dim font = If(lineHeight >= 16, Theme.Small, Theme.Small)
        Dim y = bounds.Y + Math.Max(0, (bounds.Height - lines * lineHeight) \ 2)
        Dim index = 0
        While index < tokens.Length AndAlso y + lineHeight <= bounds.Bottom + 1
            Dim line = tokens(index)
            If index + 1 < tokens.Length Then line &= " " & tokens(index + 1)
            TextRenderer.DrawText(g, line, font, New Rectangle(bounds.X, y, bounds.Width, lineHeight), Theme.Primary, TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter Or TextFormatFlags.EndEllipsis Or TextFormatFlags.NoPadding)
            y += lineHeight
            index += 2
        End While
    End Sub
End Class
