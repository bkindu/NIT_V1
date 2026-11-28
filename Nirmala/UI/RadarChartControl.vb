''' <summary>Twelve-axis chart of the life-area percentages.</summary>
Public Class RadarChartControl
    Inherits Control

    Private Const Rings As Integer = 4
    Private Const RingStep As Integer = 25
    Private ReadOnly _items As New List(Of BarItem)

    Public Sub New()
        SetStyle(ControlStyles.UserPaint Or ControlStyles.AllPaintingInWmPaint Or
                 ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw, True)
        BackColor = Theme.Surface
        Height = 360
    End Sub

    Public Sub SetItems(items As IEnumerable(Of BarItem))
        _items.Clear()
        If items IsNot Nothing Then _items.AddRange(items)
        Invalidate()
    End Sub

    Public Sub PaintInto(g As Graphics, area As Rectangle)
        Theme.Quality(g)
        If _items.Count < 3 Then Return
        Dim cx = area.X + area.Width \ 2
        Dim cy = area.Y + area.Height \ 2
        Dim radius = Math.Min(area.Width, area.Height) \ 2 - 36
        If radius < 40 Then Return
        Using ringPen As New Pen(Theme.Line)
            Dim ring As Integer
            For ring = 1 To Rings
                Dim r = CInt(radius * (ring / CSng(Rings)))
                g.DrawEllipse(ringPen, cx - r, cy - r, r * 2, r * 2)
            Next
        End Using
        Dim points(_items.Count - 1) As PointF
        Dim i As Integer
        For i = 0 To _items.Count - 1
            Dim angle = -Math.PI / 2 + (2 * Math.PI * i / _items.Count)
            Dim spoke As New PointF(CSng(cx + Math.Cos(angle) * radius), CSng(cy + Math.Sin(angle) * radius))
            Using pen As New Pen(Theme.Line)
                g.DrawLine(pen, cx, cy, spoke.X, spoke.Y)
            End Using
            Dim scale = _items(i).Percent / 100.0R
            points(i) = New PointF(CSng(cx + Math.Cos(angle) * radius * scale), CSng(cy + Math.Sin(angle) * radius * scale))
            Dim labelAt As New Rectangle(CInt(cx + Math.Cos(angle) * (radius + 18)) - 28, CInt(cy + Math.Sin(angle) * (radius + 18)) - 8, 56, 16)
            TextRenderer.DrawText(g, _items(i).Key, Theme.Small, labelAt, Theme.Text, TextFormatFlags.HorizontalCenter)
        Next
        Using fill As New SolidBrush(Color.FromArgb(70, PercentBarPainter.GoodColor))
            g.FillPolygon(fill, points)
        End Using
        Using edge As New Pen(PercentBarPainter.GoodColor, 1.6F)
            g.DrawPolygon(edge, points)
        End Using
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        e.Graphics.Clear(BackColor)
        TextRenderer.DrawText(e.Graphics, "Life areas", Theme.Section, New Rectangle(0, 0, Width, 28), Theme.Text,
            TextFormatFlags.HorizontalCenter)
        PaintInto(e.Graphics, New Rectangle(0, 28, Width, Height - 28))
    End Sub
End Class
