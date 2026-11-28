Imports System.Drawing.Drawing2D

''' <summary>One labelled percentage row drawn by <see cref="PercentBarListControl"/>.</summary>
Public Class BarItem
    Public Property Key As String = ""
    Public Property Title As String = ""
    Public Property Description As String = ""
    Public Property Percent As Integer
    Public Property Verdict As StrengthVerdict
    Public Property VerdictText As String = ""
End Class

''' <summary>Draws the horizontal bars. The control and the print sheet both call this.</summary>
Public NotInheritable Class PercentBarPainter
    Private Sub New()
    End Sub

    Public Const RowHeight As Integer = 36
    Public Const HeaderHeight As Integer = 28
    Public Const KeyWidth As Integer = 44
    Public Const TitleWidth As Integer = 110
    Public Const ValueWidth As Integer = 48
    Public Const VerdictWidth As Integer = 78
    Public Const BarRadius As Integer = 6
    Public Const GridQuarter As Integer = 25
    Public Shared ReadOnly GoodColor As Color = Color.FromArgb(46, 139, 87)
    Public Shared ReadOnly AverageColor As Color = Color.FromArgb(196, 138, 16)
    Public Shared ReadOnly NotGoodColor As Color = Color.FromArgb(196, 69, 54)
    Public Shared ReadOnly TrackColor As Color = Color.FromArgb(236, 232, 226)

    Public Shared Function ColorOf(verdict As StrengthVerdict) As Color
        Select Case verdict
            Case StrengthVerdict.NotGood : Return NotGoodColor
            Case StrengthVerdict.Average : Return AverageColor
            Case Else : Return GoodColor
        End Select
    End Function

    Public Shared Function HatchOf(verdict As StrengthVerdict) As HatchStyle
        Select Case verdict
            Case StrengthVerdict.NotGood : Return HatchStyle.ForwardDiagonal
            Case StrengthVerdict.Average : Return HatchStyle.Horizontal
            Case Else : Return HatchStyle.LightUpwardDiagonal
        End Select
    End Function

    Public Shared Function PreferredHeight(count As Integer) As Integer
        Return HeaderHeight + Math.Max(0, count) * RowHeight + 8
    End Function

    Public Shared Sub Draw(g As Graphics, area As Rectangle, heading As String, items As IList(Of BarItem), shown As IList(Of Single))
        Theme.Quality(g)
        TextRenderer.DrawText(g, heading, Theme.Section, New Rectangle(area.X, area.Y, area.Width, HeaderHeight), Theme.Text,
            TextFormatFlags.Left Or TextFormatFlags.VerticalCenter)
        If items Is Nothing Then Return
        Dim i As Integer
        For i = 0 To items.Count - 1
            Dim y = area.Y + HeaderHeight + i * RowHeight
            Dim row As New Rectangle(area.X, y, area.Width, RowHeight)
            If i Mod 2 = 1 Then
                Using wash As New SolidBrush(Color.FromArgb(252, 247, 241))
                    g.FillRectangle(wash, row)
                End Using
            End If
            Dim item = items(i)
            Dim value = item.Percent
            If shown IsNot Nothing AndAlso i < shown.Count Then value = CInt(Math.Round(shown(i)))
            DrawRow(g, row, item, value)
        Next
    End Sub

    Private Shared Sub DrawRow(g As Graphics, row As Rectangle, item As BarItem, shown As Integer)
        Dim keyRect As New Rectangle(row.X + 4, row.Y, KeyWidth, row.Height)
        Dim titleRect As New Rectangle(keyRect.Right, row.Y, TitleWidth, row.Height)
        Dim verdictRect As New Rectangle(row.Right - VerdictWidth, row.Y, VerdictWidth - 4, row.Height)
        Dim valueRect As New Rectangle(verdictRect.X - ValueWidth, row.Y, ValueWidth, row.Height)
        Dim barRect As New Rectangle(titleRect.Right + 8, row.Y + 10, Math.Max(20, valueRect.X - titleRect.Right - 16), row.Height - 20)
        TextRenderer.DrawText(g, item.Key, Theme.Semibold, keyRect, Theme.Text, TextFormatFlags.Left Or TextFormatFlags.VerticalCenter)
        TextRenderer.DrawText(g, item.Title, Theme.Body, titleRect, Theme.Text, TextFormatFlags.Left Or TextFormatFlags.VerticalCenter Or TextFormatFlags.EndEllipsis)
        Using track As New SolidBrush(TrackColor)
            FillRound(g, track, barRect, BarRadius)
        End Using
        Dim span = Math.Max(0, Math.Min(MaxPercent, shown))
        Dim fillW = CInt(barRect.Width * (span / CSng(MaxPercent)))
        If fillW > 0 Then
            Dim fill As New Rectangle(barRect.X, barRect.Y, Math.Max(BarRadius, fillW), barRect.Height)
            Using brush As New HatchBrush(HatchOf(item.Verdict), Color.FromArgb(90, Color.White), ColorOf(item.Verdict))
                FillRound(g, brush, fill, BarRadius)
            End Using
        End If
        DrawGrid(g, barRect)
        TextRenderer.DrawText(g, shown.ToString() & "%", Theme.Small, valueRect, Theme.Text, TextFormatFlags.Right Or TextFormatFlags.VerticalCenter)
        TextRenderer.DrawText(g, item.VerdictText, Theme.Small, verdictRect, ColorOf(item.Verdict), TextFormatFlags.Left Or TextFormatFlags.VerticalCenter)
    End Sub

    Private Shared Sub DrawGrid(g As Graphics, bar As Rectangle)
        Using pen As New Pen(Color.FromArgb(80, Theme.Muted))
            Dim mark As Integer
            For mark = GridQuarter To MaxPercent - GridQuarter Step GridQuarter
                Dim x = bar.X + CInt(bar.Width * (mark / CSng(MaxPercent)))
                g.DrawLine(pen, x, bar.Y, x, bar.Bottom)
            Next
        End Using
    End Sub

    Private Shared Sub FillRound(g As Graphics, brush As Brush, rect As Rectangle, radius As Integer)
        Using path = Theme.Round(rect, radius)
            g.FillPath(brush, path)
        End Using
    End Sub

    Private Const MaxPercent As Integer = 100
End Class

''' <summary>Horizontal percentage bars for life areas or grahas.</summary>
Public Class PercentBarListControl
    Inherits Control

    Private Const AnimMs As Integer = 400
    Private ReadOnly _items As New List(Of BarItem)
    Private ReadOnly _shown As New List(Of Single)
    Private ReadOnly _tip As New ToolTip()
    Private ReadOnly _timer As New Timer()
    Private _heading As String = ""
    Private _started As DateTime
    Private _animate As Boolean = True
    Private _hover As Integer = -1

    ''' <summary>Raised when a row is clicked.</summary>
    Public Event ItemClicked(item As BarItem)

    Public Sub New()
        SetStyle(ControlStyles.UserPaint Or ControlStyles.AllPaintingInWmPaint Or
                 ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw, True)
        BackColor = Theme.Surface
        _timer.Interval = 16
        AddHandler _timer.Tick, AddressOf OnTick
    End Sub

    Public Property Heading As String
        Get
            Return _heading
        End Get
        Set(value As String)
            _heading = If(value, "")
            Invalidate()
        End Set
    End Property

    ''' <summary>When false, bars jump to the final percent.</summary>
    Public Property Animate As Boolean
        Get
            Return _animate
        End Get
        Set(value As Boolean)
            _animate = value
        End Set
    End Property

    Public Sub SetItems(items As IEnumerable(Of BarItem))
        _timer.Stop()
        _items.Clear()
        _shown.Clear()
        If items IsNot Nothing Then _items.AddRange(items)
        Dim item As BarItem
        For Each item In _items
            _shown.Add(0.0F)
        Next
        Height = PercentBarPainter.PreferredHeight(_items.Count)
        _started = DateTime.UtcNow
        If _animate AndAlso _items.Count > 0 Then
            _timer.Start()
        Else
            Finish()
        End If
        Invalidate()
    End Sub

    Public Sub PaintInto(g As Graphics, area As Rectangle)
        PercentBarPainter.Draw(g, area, _heading, _items, _shown)
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        e.Graphics.Clear(BackColor)
        PaintInto(e.Graphics, ClientRectangle)
    End Sub

    Protected Overrides Sub OnMouseMove(e As MouseEventArgs)
        MyBase.OnMouseMove(e)
        Dim index = RowAt(e.Y)
        If index = _hover Then Return
        _hover = index
        If index < 0 Then
            _tip.SetToolTip(Me, "")
        Else
            _tip.SetToolTip(Me, _items(index).Title & vbCrLf & _items(index).Description)
        End If
    End Sub

    Protected Overrides Sub OnMouseClick(e As MouseEventArgs)
        MyBase.OnMouseClick(e)
        Dim index = RowAt(e.Y)
        If index >= 0 Then RaiseEvent ItemClicked(_items(index))
    End Sub

    Protected Overrides Sub Dispose(disposing As Boolean)
        If disposing Then _timer.Dispose()
        MyBase.Dispose(disposing)
    End Sub

    Private Sub OnTick(sender As Object, e As EventArgs)
        Dim t = CSng((DateTime.UtcNow - _started).TotalMilliseconds / AnimMs)
        If t >= 1.0F Then
            Finish()
            Return
        End If
        Dim ease = 1.0F - (1.0F - t) * (1.0F - t) * (1.0F - t)
        Dim i As Integer
        For i = 0 To _items.Count - 1
            _shown(i) = _items(i).Percent * ease
        Next
        Invalidate()
    End Sub

    Private Sub Finish()
        _timer.Stop()
        Dim i As Integer
        For i = 0 To _items.Count - 1
            _shown(i) = _items(i).Percent
        Next
        Invalidate()
    End Sub

    Private Function RowAt(y As Integer) As Integer
        Dim index = (y - PercentBarPainter.HeaderHeight) \ PercentBarPainter.RowHeight
        If index < 0 OrElse index >= _items.Count Then Return -1
        Return index
    End Function
End Class
