Imports System.Collections.Generic
Imports System.Drawing
Imports System.Windows.Forms

''' <summary>Scrollable paper. One bitmap per sheet, scaled by the zoom.</summary>
Public Class PagePreviewControl
    Inherits Panel

    Private Const Gap As Integer = 24
    Private Shared ReadOnly Surface As Color = Theme.HexColor("#D5DEEA")

    Private ReadOnly _cache As New Dictionary(Of Integer, Bitmap)()
    Private _pages As IReadOnlyList(Of String) = Array.Empty(Of String)()
    Private _settings As New PrintSettings()
    Private _highlights As IReadOnlyList(Of TextSpan) = Array.Empty(Of TextSpan)()
    Private _zoom As Single = 1.0F
    Private _fit As String = "100%"
    Private _fontSize As Single = 10.0F
    Private _active As Integer
    Private _dragging As Boolean
    Private _drag As Point
    Private _scroll As Point

    ''' <summary>Raised when Ctrl and the wheel change the zoom.</summary>
    Public Event ZoomRequested(delta As Integer)

    ''' <summary>Creates the blue-grey preview surface.</summary>
    Public Sub New()
        SetStyle(ControlStyles.AllPaintingInWmPaint Or ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw Or ControlStyles.UserPaint Or ControlStyles.Selectable, True)
        BackColor = Surface
        TabStop = True
        AutoScroll = True
    End Sub

    ''' <summary>Draws these sheets. Pass the same list again after a settings change.</summary>
    Public Sub ShowReport(pages As IReadOnlyList(Of String), settings As PrintSettings, zoomText As String, highlights As IReadOnlyList(Of TextSpan), activePage As Integer)
        _pages = If(pages, Array.Empty(Of String)())
        _settings = If(settings, New PrintSettings())
        _highlights = If(highlights, Array.Empty(Of TextSpan)())
        _active = activePage
        _fit = If(zoomText, "100%")
        _fontSize = PrintSettings.PaperPoint
        ClearCache()
        ApplyZoom()
        UpdateScroll()
        ScrollTo(activePage)
        Invalidate()
    End Sub

    ''' <inheritdoc />
    Protected Overrides Sub OnMouseWheel(e As MouseEventArgs)
        If (ModifierKeys And Keys.Control) = Keys.Control Then
            RaiseEvent ZoomRequested(e.Delta)
            Return
        End If
        MyBase.OnMouseWheel(e)
        Invalidate()
    End Sub

    ''' <inheritdoc />
    Protected Overrides Sub OnMouseDown(e As MouseEventArgs)
        Focus()
        If e.Button = MouseButtons.Middle Then
            _dragging = True
            _drag = e.Location
            _scroll = AutoScrollPosition
            Cursor = Cursors.SizeAll
        End If
        MyBase.OnMouseDown(e)
    End Sub

    ''' <inheritdoc />
    Protected Overrides Sub OnMouseMove(e As MouseEventArgs)
        If _dragging Then
            Dim dx = e.X - _drag.X
            Dim dy = e.Y - _drag.Y
            AutoScrollPosition = New Point(-_scroll.X - dx, -_scroll.Y - dy)
            Invalidate()
        End If
        MyBase.OnMouseMove(e)
    End Sub

    ''' <inheritdoc />
    Protected Overrides Sub OnMouseUp(e As MouseEventArgs)
        _dragging = False
        Cursor = Cursors.Default
        MyBase.OnMouseUp(e)
    End Sub

    ''' <inheritdoc />
    Protected Overrides Sub OnResize(e As EventArgs)
        MyBase.OnResize(e)
        If _fit = "Fit Width" OrElse _fit = "Fit Page" Then ApplyZoom()
        UpdateScroll()
        Invalidate()
    End Sub

    ''' <inheritdoc />
    Protected Overrides Sub OnScroll(se As ScrollEventArgs)
        MyBase.OnScroll(se)
        Invalidate()
    End Sub

    ''' <inheritdoc />
    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        Dim g = e.Graphics
        Theme.Quality(g)
        g.Clear(Surface)
        g.TranslateTransform(AutoScrollPosition.X, AutoScrollPosition.Y)
        Dim index = 0
        Dim y = Gap
        While index < _pages.Count
            Dim sheet = PageBitmap(index)
            Dim scaledW = CInt(Math.Round(sheet.Width * _zoom))
            Dim scaledH = CInt(Math.Round(sheet.Height * _zoom))
            Dim x = Math.Max(Gap, (Math.Max(ClientSize.Width, scaledW + Gap * 2) - scaledW) \ 2)
            Using shadow As New SolidBrush(Color.FromArgb(40, 27, 42, 74))
                g.FillRectangle(shadow, x + 4, y + 6, scaledW, scaledH)
            End Using
            g.DrawImage(sheet, New Rectangle(x, y, scaledW, scaledH))
            y += scaledH + Gap
            index += 1
        End While
    End Sub

    ''' <inheritdoc />
    Protected Overrides Sub Dispose(disposing As Boolean)
        If disposing Then ClearCache()
        MyBase.Dispose(disposing)
    End Sub

    Private Sub ApplyZoom()
        Dim paper = PaperPixels()
        If _fit = "Fit Width" Then
            _zoom = Math.Max(0.25F, CSng(Math.Max(40, ClientSize.Width - Gap * 2)) / paper.Width)
        ElseIf _fit = "Fit Page" Then
            Dim zx = CSng(Math.Max(40, ClientSize.Width - Gap * 2)) / paper.Width
            Dim zy = CSng(Math.Max(40, ClientSize.Height - Gap * 2)) / paper.Height
            _zoom = Math.Max(0.25F, Math.Min(zx, zy))
        Else
            Dim percent = 100
            Dim digits = _fit.Replace("%", "").Trim()
            If Not Integer.TryParse(digits, percent) Then percent = 100
            If percent < 25 Then percent = 25
            If percent > 400 Then percent = 400
            _zoom = percent / 100.0F
        End If
    End Sub

    Private Sub UpdateScroll()
        Dim paper = PaperPixels()
        Dim scaledH = CInt(Math.Round(paper.Height * _zoom))
        Dim scaledW = CInt(Math.Round(paper.Width * _zoom))
        Dim height = Gap + Math.Max(1, _pages.Count) * (scaledH + Gap)
        Dim width = scaledW + Gap * 2
        AutoScrollMinSize = New Size(width, height)
    End Sub

    Private Sub ScrollTo(activePage As Integer)
        If activePage < 0 Then Return
        Dim paper = PaperPixels()
        Dim scaledH = CInt(Math.Round(paper.Height * _zoom))
        AutoScrollPosition = New Point(0, activePage * (scaledH + Gap))
    End Sub

    Private Function PageBitmap(index As Integer) As Bitmap
        Dim cached As Bitmap = Nothing
        If _cache.TryGetValue(index, cached) Then Return cached
        Dim paper = PaperPixels()
        Dim bitmap As New Bitmap(Math.Max(1, paper.Width), Math.Max(1, paper.Height))
        Using g = Graphics.FromImage(bitmap)
            g.PageUnit = GraphicsUnit.Pixel
            g.Clear(Color.White)
            Dim marks As IReadOnlyList(Of TextSpan) = Nothing
            If index = _active Then marks = _highlights
            Dim renderer As New ReportPageRenderer()
            renderer.Draw(g, _pages(index), _settings, New RectangleF(0, 0, bitmap.Width, bitmap.Height), ReportPageRenderer.PaperPoint(_pages(index), _settings.ReportKind), marks)
        End Using
        _cache(index) = bitmap
        Return bitmap
    End Function

    Private Function PaperPixels() As Size
        Dim dpi = 96.0F
        Dim width = Math.Max(1, CInt(Math.Round(_settings.OrientedWidthMm / 25.4R * dpi)))
        Dim height = Math.Max(1, CInt(Math.Round(_settings.OrientedHeightMm / 25.4R * dpi)))
        Return New Size(width, height)
    End Function

    Private Sub ClearCache()
        Dim bitmap As Bitmap
        For Each bitmap In _cache.Values
            bitmap.Dispose()
        Next
        _cache.Clear()
    End Sub
End Class
