Imports System.Drawing
Imports System.Windows.Forms

''' <summary>Bottom bar: product line on the left, Ready and the Num Lock mark on the right.</summary>
Public Class StatusStripBar
    Inherits Control

    Private ReadOnly _timer As New Timer()
    Private _left As String = "Niraml V2 | Astrology Software"
    Private _state As String = "Ready"

    ''' <summary>Creates the status bar and starts watching Num Lock.</summary>
    Public Sub New()
        SetStyle(ControlStyles.AllPaintingInWmPaint Or ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw Or ControlStyles.UserPaint, True)
        Height = Theme.StatusBarHeight
        Dock = DockStyle.Bottom
        BackColor = Theme.Card
        Font = Theme.Small
        _timer.Interval = 400
        AddHandler _timer.Tick, Sub() Invalidate()
        _timer.Start()
    End Sub

    ''' <summary>Left-hand product line.</summary>
    Public Property LeftText As String
        Get
            Return _left
        End Get
        Set(value As String)
            _left = If(value, "")
            Invalidate()
        End Set
    End Property

    ''' <summary>Status word. Defaults to Ready.</summary>
    Public Property StateText As String
        Get
            Return _state
        End Get
        Set(value As String)
            _state = If(value, "")
            Invalidate()
        End Set
    End Property

    ''' <inheritdoc />
    Protected Overrides Sub Dispose(disposing As Boolean)
        If disposing Then _timer.Dispose()
        MyBase.Dispose(disposing)
    End Sub

    ''' <inheritdoc />
    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        Dim g = e.Graphics
        Theme.Quality(g)
        g.Clear(Theme.DeepMaroon)
        Using pen As New Pen(Theme.LightGold, 2)
            g.DrawLine(pen, 0, 0, Width, 0)
        End Using
        TextRenderer.DrawText(g, _left, Font, New Rectangle(Theme.Px(Me, 16), 0, Width \ 2, Height), Theme.LightGold, TextFormatFlags.VerticalCenter Or TextFormatFlags.Left Or TextFormatFlags.EndEllipsis Or TextFormatFlags.NoPrefix)
        Dim numOn = IsKeyLocked(Keys.NumLock)
        Dim numText = If(numOn, "Num", "")
        Dim numWidth = Theme.Px(Me, 48)
        TextRenderer.DrawText(g, numText, Font, New Rectangle(Width - numWidth - Theme.Px(Me, 8), 0, numWidth, Height), Theme.LightGold, TextFormatFlags.VerticalCenter Or TextFormatFlags.HorizontalCenter Or TextFormatFlags.NoPrefix)
        TextRenderer.DrawText(g, _state, Font, New Rectangle(Width \ 2, 0, Width \ 2 - numWidth - Theme.Px(Me, 16), Height), Theme.LightGold, TextFormatFlags.VerticalCenter Or TextFormatFlags.Right Or TextFormatFlags.NoPrefix)
    End Sub
End Class
