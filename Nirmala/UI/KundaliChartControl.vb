Imports System.Drawing.Imaging

''' <summary>North or South Indian kundali. Houses come from <see cref="HouseData"/>; this control does not calculate positions.</summary>
Public Class KundaliChartControl
    Inherits Control

    Private Const LabelWidth As Integer = 72
    Private Const LabelHeight As Integer = 16

    Private Shared ReadOnly NorthBody() As PointF = {
        New PointF(0.5F, 0.2F),
        New PointF(0.25F, 0.13F), New PointF(0.14F, 0.3F), New PointF(0.22F, 0.5F),
        New PointF(0.14F, 0.7F), New PointF(0.25F, 0.87F), New PointF(0.5F, 0.8F),
        New PointF(0.75F, 0.87F), New PointF(0.86F, 0.7F), New PointF(0.78F, 0.5F),
        New PointF(0.86F, 0.3F), New PointF(0.75F, 0.13F)}

    Private Shared ReadOnly NorthSign() As PointF = {
        New PointF(0.5F, 0.08F),
        New PointF(0.14F, 0.06F), New PointF(0.07F, 0.2F), New PointF(0.1F, 0.5F),
        New PointF(0.07F, 0.8F), New PointF(0.14F, 0.94F), New PointF(0.5F, 0.92F),
        New PointF(0.86F, 0.94F), New PointF(0.93F, 0.8F), New PointF(0.9F, 0.5F),
        New PointF(0.93F, 0.2F), New PointF(0.86F, 0.06F)}

    ''' <summary>South Indian fixed signs. Row, column in a 4 by 4 grid. The middle four cells are not houses.</summary>
    Private Shared ReadOnly SouthCell() As Point = {
        New Point(1, 0), New Point(2, 0), New Point(3, 0), New Point(3, 1),
        New Point(3, 2), New Point(3, 3), New Point(2, 3), New Point(1, 3),
        New Point(0, 3), New Point(0, 2), New Point(0, 1), New Point(0, 0)}

    Private ReadOnly _houses As New List(Of HouseData)
    Private ReadOnly _hits As New List(Of Hit)
    Private ReadOnly _tip As New ToolTip()
    Private _style As KundaliStyle = KundaliStyle.NorthIndian
    Private _showDegrees As Boolean
    Private _hoverHouse As Integer

    ''' <summary>Raised when a house is clicked.</summary>
    Public Event HouseClicked(house As HouseData)

    Public Sub New()
        SetStyle(ControlStyles.UserPaint Or ControlStyles.AllPaintingInWmPaint Or
                 ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw, True)
        BackColor = Theme.Surface
        Font = Theme.Semibold
        Height = 420
    End Sub

    ''' <summary>North Indian diamond or South Indian fixed-sign grid.</summary>
    Public Property ChartStyle As KundaliStyle
        Get
            Return _style
        End Get
        Set(value As KundaliStyle)
            _style = value
            Invalidate()
        End Set
    End Property

    ''' <summary>When true, each planet label includes its degree.</summary>
    Public Property ShowDegrees As Boolean
        Get
            Return _showDegrees
        End Get
        Set(value As Boolean)
            _showDegrees = value
            Invalidate()
        End Set
    End Property

    ''' <summary>Replaces the twelve houses. Sign numbers and planet labels are taken from this list.</summary>
    Public Sub SetData(houses As IEnumerable(Of HouseData))
        _houses.Clear()
        If houses IsNot Nothing Then _houses.AddRange(houses)
        _hoverHouse = 0
        Invalidate()
    End Sub

    ''' <summary>Saves the current control image.</summary>
    Public Sub ExportToPng(path As String)
        Using bmp As New Bitmap(Math.Max(1, Width), Math.Max(1, Height))
            DrawToBitmap(bmp, New Rectangle(0, 0, bmp.Width, bmp.Height))
            bmp.Save(path, Imaging.ImageFormat.Png)
        End Using
    End Sub

    ''' <summary>Draws the chart into any rectangle. Used by the screen and by the print sheet.</summary>
    Public Sub PaintInto(g As Graphics, area As Rectangle)
        Theme.Quality(g)
        _hits.Clear()
        If _style = KundaliStyle.SouthIndian Then
            DrawSouth(g, area)
        Else
            DrawNorth(g, area)
        End If
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        Theme.Quality(e.Graphics)
        e.Graphics.Clear(Theme.Surface)
        Dim caption = If(_style = KundaliStyle.SouthIndian, "South Indian", "Janam Lagna Kundli")
        TextRenderer.DrawText(e.Graphics, caption, Theme.Section, New Rectangle(0, 4, Width, 28), Theme.Text,
            TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter)
        Dim side = Math.Min(Width - 24, Height - 48)
        If side < 80 Then Return
        Dim left = (Width - side) \ 2
        PaintInto(e.Graphics, New Rectangle(left, 36, side, side))
    End Sub

    Protected Overrides Sub OnMouseMove(e As MouseEventArgs)
        MyBase.OnMouseMove(e)
        Dim hit = HitAt(e.Location)
        Dim houseNo = 0
        If hit IsNot Nothing Then houseNo = hit.House.HouseNo
        If houseNo = _hoverHouse Then Return
        _hoverHouse = houseNo
        If hit Is Nothing Then
            _tip.SetToolTip(Me, "")
            Return
        End If
        _tip.SetToolTip(Me, TipText(hit.House))
    End Sub

    Protected Overrides Sub OnMouseClick(e As MouseEventArgs)
        MyBase.OnMouseClick(e)
        Dim hit = HitAt(e.Location)
        If hit IsNot Nothing Then RaiseEvent HouseClicked(hit.House)
    End Sub

    Private Sub DrawNorth(g As Graphics, area As Rectangle)
        Dim x = area.X
        Dim y = area.Y
        Dim s = area.Width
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
            g.DrawLine(ink, x, y, x + s, y + s)
            g.DrawLine(ink, x + s, y, x, y + s)
            g.DrawPolygon(ink, New Point() {
                New Point(cx, y), New Point(x + s, cy), New Point(cx, y + s), New Point(x, cy)})
        End Using
        Dim i As Integer
        For i = 0 To 11
            Dim house = HouseOrEmpty(i + 1)
            Dim body = New Rectangle(
                x + CInt(NorthBody(i).X * s) - LabelWidth \ 2,
                y + CInt(NorthBody(i).Y * s) - LabelHeight,
                LabelWidth, LabelHeight * 4)
            Dim signAt As New Rectangle(
                x + CInt(NorthSign(i).X * s) - 14,
                y + CInt(NorthSign(i).Y * s) - 8, 28, 16)
            DrawHouse(g, house, body, signAt)
            _hits.Add(New Hit With {.House = house, .Bounds = body})
        Next
    End Sub

    Private Sub DrawSouth(g As Graphics, area As Rectangle)
        Dim cell = area.Width \ 4
        Dim col As Integer
        Dim row As Integer
        Using ink As New Pen(Theme.ChartInk, 1.4F)
            For row = 0 To 3
                For col = 0 To 3
                    g.DrawRectangle(ink, area.X + col * cell, area.Y + row * cell, cell, cell)
                Next
            Next
        End Using
        Dim signNo As Integer
        For signNo = 1 To 12
            Dim house = HouseBySign(signNo)
            Dim at = SouthCell(signNo - 1)
            Dim rect As New Rectangle(area.X + at.X * cell + 2, area.Y + at.Y * cell + 2, cell - 4, cell - 4)
            If house.HouseNo = 1 Then
                Using wash As New SolidBrush(Color.FromArgb(252, 236, 232))
                    g.FillRectangle(wash, rect)
                End Using
            End If
            Dim body As New Rectangle(rect.X, rect.Y + 18, rect.Width, Math.Max(16, rect.Height - 20))
            DrawHouse(g, house, body, New Rectangle(rect.X, rect.Y, 28, 16))
            _hits.Add(New Hit With {.House = house, .Bounds = rect})
        Next
    End Sub

    Private Sub DrawHouse(g As Graphics, house As HouseData, body As Rectangle, signAt As Rectangle)
        Dim numColor = Theme.Muted
        If house.HouseNo = 1 Then numColor = Theme.Primary
        TextRenderer.DrawText(g, house.SignNo.ToString(), Theme.Small, signAt, numColor,
            TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter)
        Dim lines As New List(Of String)
        Dim planet As PlanetPosition
        For Each planet In house.Planets
            Dim text = planet.ChartLabel()
            If _showDegrees AndAlso planet.ShortCode <> "Asc" Then text &= " " & planet.LongitudeText
            lines.Add(text)
        Next
        Dim i As Integer
        For i = 0 To lines.Count - 1
            Dim lineRect As New Rectangle(body.X, body.Y + i * LabelHeight, body.Width, LabelHeight)
            TextRenderer.DrawText(g, lines(i), Theme.Semibold, lineRect, GlyphColor(lines(i)),
                TextFormatFlags.HorizontalCenter Or TextFormatFlags.EndEllipsis)
        Next
    End Sub

    Private Function HouseOrEmpty(houseNo As Integer) As HouseData
        Dim house As HouseData
        For Each house In _houses
            If house.HouseNo = houseNo Then Return house
        Next
        Return New HouseData With {.HouseNo = houseNo, .SignNo = houseNo}
    End Function

    Private Function HouseBySign(signNo As Integer) As HouseData
        Dim house As HouseData
        For Each house In _houses
            If house.SignNo = signNo Then Return house
        Next
        Return New HouseData With {.HouseNo = 0, .SignNo = signNo}
    End Function

    Private Function HitAt(point As Point) As Hit
        Dim hit As Hit
        For Each hit In _hits
            If hit.Bounds.Contains(point) Then Return hit
        Next
        Return Nothing
    End Function

    Private Shared Function TipText(house As HouseData) As String
        Dim text = "House " & house.HouseNo.ToString() & "  " & house.SignName() & " (" & house.SignNo.ToString() & ")"
        Dim planet As PlanetPosition
        For Each planet In house.Planets
            text &= vbCrLf & planet.Name & "  " & planet.SignName & "  " & planet.LongitudeText
            If planet.Motion <> "" Then text &= "  " & planet.Motion
            If planet.RiseSet <> "" Then text &= "  " & planet.RiseSet
            If planet.NakshatraPada <> "" Then text &= "  " & planet.NakshatraPada
            If planet.Dignity <> "" Then text &= "  " & planet.Dignity
        Next
        Return text
    End Function

    Private Shared Function GlyphColor(label As String) As Color
        Dim code = label
        Dim cut = code.IndexOf("("c)
        If cut > 0 Then code = code.Substring(0, cut)
        cut = code.IndexOf(" "c)
        If cut > 0 Then code = code.Substring(0, cut)
        Select Case code
            Case "Su", "Asc" : Return Theme.Primary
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

    Private Class Hit
        Public Property House As HouseData
        Public Property Bounds As Rectangle
    End Class
End Class
