' North Indian lagna chart. Reads houses already calculated in iHsOfPlt and Lag.
Public Class NorthChart
    Inherits Control

    Private ReadOnly _planets(12) As String
    Private _lagnaSign As Integer = 1
    Private _ready As Boolean

    Public Sub New()
        SetStyle(ControlStyles.UserPaint Or ControlStyles.AllPaintingInWmPaint Or
                 ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw, True)
        BackColor = Theme.Surface
        Height = 420
        Font = Theme.Semibold
    End Sub

    Public Sub LoadBirth()
        Dim i As Integer
        For i = 1 To 12
            _planets(i) = ""
        Next
        Dim abbr() As String = {"", "", "Su", "Mo", "Ma", "Me", "Ju", "Ve", "Sa", "Ra", "Ke"}
        _ready = False
        Dim lagnaSign = iRasi(1)
        If lagnaSign < 1 OrElse lagnaSign > 12 Then lagnaSign = Lag
        If lagnaSign < 1 OrElse lagnaSign > 12 Then lagnaSign = 1
        _lagnaSign = lagnaSign
        For i = 2 To 10
            If iRasi(i) < 1 OrElse iRasi(i) > 12 Then Continue For
            Dim house = 1
            If lagnaSign >= 1 AndAlso lagnaSign <= 12 Then house = iFNR(iRasi(i) - lagnaSign, 12) + 1
            If house < 1 OrElse house > 12 Then Continue For
            If _planets(house) <> "" Then _planets(house) &= " "
            _planets(house) &= abbr(i)
            _ready = True
        Next
        Invalidate()
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        Dim g = e.Graphics
        Theme.Quality(g)
        g.Clear(Theme.Surface)
        Dim title = "Janam Lagna Kundli"
        TextRenderer.DrawText(g, title, Theme.Section, New Rectangle(0, 4, Width, 28), Theme.Text,
            TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter)

        Dim side = Math.Min(Width - 48, Height - 56)
        If side < 80 Then Return
        Dim left = (Width - side) \ 2
        Dim top = 36 + (Height - 40 - side) \ 2
        DrawDiamond(g, left, top, side)
    End Sub

    Private Sub DrawDiamond(g As Graphics, x As Integer, y As Integer, s As Integer)
        Dim tl As New Point(x, y)
        Dim tr As New Point(x + s, y)
        Dim br As New Point(x + s, y + s)
        Dim bl As New Point(x, y + s)
        Dim tm As New Point(x + s \ 2, y)
        Dim rm As New Point(x + s, y + s \ 2)
        Dim bm As New Point(x + s \ 2, y + s)
        Dim lm As New Point(x, y + s \ 2)
        Dim cx = x + s \ 2
        Dim cy = y + s \ 2
        Using wash As New SolidBrush(Color.FromArgb(252, 236, 232))
            g.FillPolygon(wash, New Point() {
                New Point(cx, y),
                New Point(x + (3 * s) \ 4, y + s \ 4),
                New Point(cx, cy),
                New Point(x + s \ 4, y + s \ 4)})
        End Using
        Using ink As New Pen(Theme.ChartInk, 1.4F)
            g.DrawRectangle(ink, x, y, s, s)
            g.DrawLine(ink, tl, br)
            g.DrawLine(ink, tr, bl)
            g.DrawPolygon(ink, New Point() {tm, rm, bm, lm})
        End Using

        DrawHouse(g, x, y, s, 1, 0.5F, 0.2F, 0.5F, 0.08F)
        DrawHouse(g, x, y, s, 2, 0.25F, 0.13F, 0.14F, 0.06F)
        DrawHouse(g, x, y, s, 3, 0.14F, 0.3F, 0.07F, 0.2F)
        DrawHouse(g, x, y, s, 4, 0.22F, 0.5F, 0.1F, 0.5F)
        DrawHouse(g, x, y, s, 5, 0.14F, 0.7F, 0.07F, 0.8F)
        DrawHouse(g, x, y, s, 6, 0.25F, 0.87F, 0.14F, 0.94F)
        DrawHouse(g, x, y, s, 7, 0.5F, 0.8F, 0.5F, 0.92F)
        DrawHouse(g, x, y, s, 8, 0.75F, 0.87F, 0.86F, 0.94F)
        DrawHouse(g, x, y, s, 9, 0.86F, 0.7F, 0.93F, 0.8F)
        DrawHouse(g, x, y, s, 10, 0.78F, 0.5F, 0.9F, 0.5F)
        DrawHouse(g, x, y, s, 11, 0.86F, 0.3F, 0.93F, 0.2F)
        DrawHouse(g, x, y, s, 12, 0.75F, 0.13F, 0.86F, 0.06F)
    End Sub

    Private Sub DrawHouse(g As Graphics, x As Integer, y As Integer, s As Integer, house As Integer, px As Single, py As Single, nx As Single, ny As Single)
        Dim rasi = ((_lagnaSign - 1 + (house - 1)) Mod 12) + 1
        Dim nr As New Rectangle(x + CInt(nx * s) - 12, y + CInt(ny * s) - 8, 24, 16)
        Dim numColor = Theme.Muted
        If house = 1 Then numColor = Theme.Primary
        TextRenderer.DrawText(g, rasi.ToString(), Theme.Small, nr, numColor, TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter)

        Dim body = _planets(house)
        If house = 1 Then
            If body <> "" Then body = "La " & body Else body = "La"
        End If
        If body = "" Then Return
        Dim parts = body.Split(" "c)
        Dim lineH = 16
        Dim block = parts.Length * lineH
        Dim startY = y + CInt(py * s) - block \ 2
        Dim i As Integer
        For i = 0 To parts.Length - 1
            Dim r As New Rectangle(x + CInt(px * s) - 28, startY + i * lineH, 56, lineH)
            TextRenderer.DrawText(g, parts(i), Theme.Semibold, r, PlanetColor(parts(i)),
                TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter)
        Next
    End Sub

    Private Shared Function PlanetColor(name As String) As Color
        Select Case name
            Case "Su", "La" : Return Theme.Primary
            Case "Mo" : Return Theme.PlanetMoon
            Case "Ma" : Return Theme.Rose
            Case "Me" : Return Theme.Success
            Case "Ju" : Return Theme.PlanetJupiter
            Case "Ve" : Return Theme.PlanetVenus
            Case "Sa" : Return Theme.PlanetSaturn
            Case "Ra" : Return Theme.PlanetRahu
            Case "Ke" : Return Theme.PlanetKetu
            Case Else : Return Theme.Text
        End Select
    End Function
End Class
