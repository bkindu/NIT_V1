Imports System.Drawing
Imports System.Windows.Forms

''' <summary>Blue title bar: star, caption, minimise, maximise, and close. Drag and double-click are reported to the window.</summary>
Public Class AppTitleBar
    Inherits Control

    Private ReadOnly _min As New CaptionButton(Glyph.Minimize)
    Private ReadOnly _max As New CaptionButton(Glyph.Maximize)
    Private ReadOnly _close As New CaptionButton(Glyph.Close)
    Private _caption As String = "Niraml V2 — Data Entry Sheet"
    Private _maximised As Boolean

    ''' <summary>Raised when minimise is clicked.</summary>
    Public Event MinimizeClicked As EventHandler
    ''' <summary>Raised when maximise or restore is clicked.</summary>
    Public Event MaximizeClicked As EventHandler
    ''' <summary>Raised when close is clicked.</summary>
    Public Event CloseClicked As EventHandler
    ''' <summary>Raised when the caption area is double-clicked.</summary>
    Public Event CaptionDoubleClick As EventHandler

    ''' <summary>Creates the title bar and its three window buttons.</summary>
    Public Sub New()
        SetStyle(ControlStyles.AllPaintingInWmPaint Or ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw Or ControlStyles.UserPaint, True)
        Height = Theme.TitleBarHeight
        Dock = DockStyle.Top
        BackColor = Theme.DeepMaroon
        ForeColor = Theme.White
        Font = Theme.BodyStrong
        _close.IsClose = True
        Controls.Add(_min)
        Controls.Add(_max)
        Controls.Add(_close)
        AddHandler _min.Click, Sub() RaiseEvent MinimizeClicked(Me, EventArgs.Empty)
        AddHandler _max.Click, Sub() RaiseEvent MaximizeClicked(Me, EventArgs.Empty)
        AddHandler _close.Click, Sub() RaiseEvent CloseClicked(Me, EventArgs.Empty)
        AddHandler MouseDoubleClick, Sub(sender As Object, e As MouseEventArgs)
                                          If DraggableAt(e.Location) Then RaiseEvent CaptionDoubleClick(Me, EventArgs.Empty)
                                      End Sub
    End Sub

    ''' <summary>Caption drawn beside the star.</summary>
    Public Property Caption As String
        Get
            Return _caption
        End Get
        Set(value As String)
            _caption = If(value, "")
            Invalidate()
        End Set
    End Property

    ''' <summary>Switches the middle button between maximise and restore.</summary>
    Public Property Maximised As Boolean
        Get
            Return _maximised
        End Get
        Set(value As Boolean)
            _maximised = value
            _max.Glyph = If(value, Glyph.Restore, Glyph.Maximize)
        End Set
    End Property

    ''' <summary>True when this point should drag the window rather than click a button.</summary>
    Public Function DraggableAt(local As Point) As Boolean
        Return Not _min.Bounds.Contains(local) AndAlso Not _max.Bounds.Contains(local) AndAlso Not _close.Bounds.Contains(local)
    End Function

    ''' <inheritdoc />
    Protected Overrides Sub OnResize(e As EventArgs)
        MyBase.OnResize(e)
        Dim w = Theme.Px(Me, 46)
        Dim h = Height
        _close.SetBounds(Width - w, 0, w, h)
        _max.SetBounds(_close.Left - w, 0, w, h)
        _min.SetBounds(_max.Left - w, 0, w, h)
    End Sub

    ''' <inheritdoc />
    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        Dim g = e.Graphics
        Theme.Quality(g)
        If ClientRectangle.Width > 0 AndAlso ClientRectangle.Height > 0 Then
            Using wash As New Drawing2D.LinearGradientBrush(ClientRectangle, Theme.DeepMaroon, Theme.Primary, Drawing2D.LinearGradientMode.Horizontal)
                g.FillRectangle(wash, ClientRectangle)
            End Using
        End If
        Using gold As New Pen(Theme.LightGold, 2)
            g.DrawLine(gold, 0, Height - 2, Width, Height - 2)
        End Using
        g.InterpolationMode = Drawing2D.InterpolationMode.HighQualityBicubic
        Dim image = BrandAssets.Logo()
        Dim maxSide = Theme.Px(Me, 36)
        Dim drawW = maxSide
        Dim drawH = maxSide
        If image IsNot Nothing AndAlso image.Width > 0 AndAlso image.Height > 0 Then
            Dim scale = Math.Min(maxSide / CSng(image.Width), maxSide / CSng(image.Height))
            drawW = Math.Max(1, CInt(image.Width * scale))
            drawH = Math.Max(1, CInt(image.Height * scale))
        End If
        Dim box As New Rectangle(Theme.Px(Me, 12), (Height - drawH) \ 2, drawW, drawH)
        If image IsNot Nothing Then g.DrawImage(image, box)
        Dim textX = box.Right + Theme.Px(Me, 10)
        Dim textRect As New Rectangle(textX, 0, _min.Left - textX - Theme.Px(Me, 8), Height)
        TextRenderer.DrawText(g, _caption, Font, textRect, Theme.White, TextFormatFlags.VerticalCenter Or TextFormatFlags.EndEllipsis Or TextFormatFlags.Left Or TextFormatFlags.NoPrefix)
    End Sub

    Private NotInheritable Class CaptionButton
        Inherits Control

        Private _hover As Boolean
        Public Property Glyph As String
        Public Property IsClose As Boolean

        Public Sub New(glyphText As String)
            SetStyle(ControlStyles.AllPaintingInWmPaint Or ControlStyles.OptimizedDoubleBuffer Or ControlStyles.UserPaint Or ControlStyles.SupportsTransparentBackColor, True)
            BackColor = Color.Transparent
            Glyph = glyphText
            Cursor = Cursors.Hand
        End Sub

        Protected Overrides Sub OnMouseEnter(e As EventArgs)
            _hover = True
            Invalidate()
            MyBase.OnMouseEnter(e)
        End Sub

        Protected Overrides Sub OnMouseLeave(e As EventArgs)
            _hover = False
            Invalidate()
            MyBase.OnMouseLeave(e)
        End Sub

        Protected Overrides Sub OnPaint(e As PaintEventArgs)
            Dim g = e.Graphics
            Theme.Quality(g)
            If _hover Then
                Using brush As New SolidBrush(If(IsClose, Theme.HexColor("#E04848"), Theme.PrimaryHover))
                    g.FillRectangle(brush, ClientRectangle)
                End Using
            End If
            Theme.DrawGlyph(g, Glyph, 10.0F, ClientRectangle, Theme.White)
        End Sub
    End Class
End Class
