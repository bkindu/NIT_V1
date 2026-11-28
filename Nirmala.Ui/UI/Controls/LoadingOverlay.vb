Imports System
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Windows.Forms

''' <summary>Theme-styled loading overlay shown over the content area on navigation, generation, and print.</summary>
Public Class LoadingOverlay
    Inherits Control

    Private ReadOnly _timer As New Timer()
    Private _angle As Single
    Private _message As String = "Loading..."

    Public Sub New()
        SetStyle(ControlStyles.AllPaintingInWmPaint Or ControlStyles.OptimizedDoubleBuffer Or ControlStyles.UserPaint Or ControlStyles.ResizeRedraw, True)
        Dock = DockStyle.Fill
        BackColor = Theme.Window
        Visible = False
        _timer.Interval = 40
        AddHandler _timer.Tick, Sub()
                                    _angle = (_angle + 18.0F) Mod 360.0F
                                    Invalidate()
                                End Sub
    End Sub

    ''' <summary>Text shown inside the centered loader card.</summary>
    Public Property Message As String
        Get
            Return _message
        End Get
        Set(value As String)
            _message = If(String.IsNullOrWhiteSpace(value), "Loading...", value)
            Invalidate()
        End Set
    End Property

    ''' <summary>Displays the overlay immediately and starts the spinner animation.</summary>
    Public Sub ShowMessage(text As String)
        _message = If(String.IsNullOrWhiteSpace(text), "Loading...", text)
        Visible = True
        BringToFront()
        _timer.Start()
        Invalidate()
        Update()
    End Sub

    ''' <summary>Stops the spinner and hides the overlay.</summary>
    Public Sub HideOverlay()
        _timer.Stop()
        Visible = False
    End Sub

    Protected Overrides Sub Dispose(disposing As Boolean)
        If disposing Then
            _timer.Stop()
            _timer.Dispose()
        End If
        MyBase.Dispose(disposing)
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        MyBase.OnPaint(e)
        Dim g = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias
        Using bg As New SolidBrush(Theme.Window)
            g.FillRectangle(bg, ClientRectangle)
        End Using

        Dim cardW = Theme.Px(Me, 320)
        Dim cardH = Theme.Px(Me, 124)
        Dim cardX = Math.Max(0, (Width - cardW) \ 2)
        Dim cardY = Math.Max(0, (Height - cardH) \ 2)
        Dim cardRect As New Rectangle(cardX, cardY, cardW, cardH)
        Dim radius = Theme.Px(Me, Theme.RadiusCard)

        Using path = RoundedRect(cardRect, radius)
            Using fill As New SolidBrush(Theme.Card)
                g.FillPath(fill, path)
            End Using
            Using border As New Pen(Theme.CardBorder, 1.0F)
                g.DrawPath(border, path)
            End Using
        End Using

        Dim ringSize = Theme.Px(Me, 34)
        Dim ringX = cardX + (cardW - ringSize) \ 2
        Dim ringY = cardY + Theme.Px(Me, 22)
        Dim ringRect As New Rectangle(ringX, ringY, ringSize, ringSize)

        Using track As New Pen(Theme.CardBorder, Theme.Px(Me, 3))
            g.DrawEllipse(track, ringRect)
        End Using
        Using arc As New Pen(Theme.Primary, Theme.Px(Me, 3))
            arc.StartCap = LineCap.Round
            arc.EndCap = LineCap.Round
            g.DrawArc(arc, ringRect, _angle, 100.0F)
        End Using

        Dim textTop = ringY + ringSize + Theme.Px(Me, 14)
        Dim textRect As New Rectangle(cardX + Theme.Px(Me, 16), textTop, cardW - Theme.Px(Me, 32), cardH - (textTop - cardY) - Theme.Px(Me, 12))
        TextRenderer.DrawText(g, _message, Theme.CardTitle, textRect, Theme.Heading, TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter Or TextFormatFlags.EndEllipsis)
    End Sub

    Private Shared Function RoundedRect(bounds As Rectangle, radius As Integer) As GraphicsPath
        Dim d = Math.Max(2, radius * 2)
        Dim path As New GraphicsPath()
        path.AddArc(bounds.Left, bounds.Top, d, d, 180, 90)
        path.AddArc(bounds.Right - d, bounds.Top, d, d, 270, 90)
        path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90)
        path.AddArc(bounds.Left, bounds.Bottom - d, d, d, 90, 90)
        path.CloseFigure()
        Return path
    End Function
End Class
