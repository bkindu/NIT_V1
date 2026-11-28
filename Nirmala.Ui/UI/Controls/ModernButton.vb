Imports System.Drawing
Imports System.Windows.Forms

''' <summary>Primary is maroon with white text. Secondary is a cream button with a border.</summary>
Public Enum ButtonRole
    Primary
    Secondary
End Enum

''' <summary>Flat rounded button with an optional icon and hover, pressed, disabled, and focus states.</summary>
Public Class ModernButton
    Inherits Button

    Private _role As ButtonRole = ButtonRole.Primary
    Private _glyph As String = ""
    Private _hover As Boolean
    Private _pressed As Boolean

    ''' <summary>Creates a primary button.</summary>
    Public Sub New()
        SetStyle(ControlStyles.AllPaintingInWmPaint Or ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw Or ControlStyles.UserPaint, True)
        FlatStyle = FlatStyle.Flat
        FlatAppearance.BorderSize = 0
        Font = Theme.BodyStrong
        Cursor = Cursors.Hand
        Height = Theme.ButtonHeight
        Padding = New Padding(14, 0, 14, 0)
        AutoSize = False
        MinimumSize = New Size(96, Theme.ButtonHeight)
    End Sub

    ''' <summary>Primary or secondary face.</summary>
    Public Property Role As ButtonRole
        Get
            Return _role
        End Get
        Set(value As ButtonRole)
            _role = value
            Invalidate()
        End Set
    End Property

    ''' <summary>Optional leading icon glyph.</summary>
    Public Property Glyph As String
        Get
            Return _glyph
        End Get
        Set(value As String)
            _glyph = If(value, "")
            Invalidate()
        End Set
    End Property

    ''' <inheritdoc />
    Protected Overrides Sub OnMouseEnter(e As EventArgs)
        _hover = True
        Invalidate()
        MyBase.OnMouseEnter(e)
    End Sub

    ''' <inheritdoc />
    Protected Overrides Sub OnMouseLeave(e As EventArgs)
        _hover = False
        _pressed = False
        Invalidate()
        MyBase.OnMouseLeave(e)
    End Sub

    ''' <inheritdoc />
    Protected Overrides Sub OnMouseDown(mevent As MouseEventArgs)
        _pressed = True
        Invalidate()
        MyBase.OnMouseDown(mevent)
    End Sub

    ''' <inheritdoc />
    Protected Overrides Sub OnMouseUp(mevent As MouseEventArgs)
        _pressed = False
        Invalidate()
        MyBase.OnMouseUp(mevent)
    End Sub

    ''' <inheritdoc />
    Protected Overrides Sub OnEnabledChanged(e As EventArgs)
        Invalidate()
        MyBase.OnEnabledChanged(e)
    End Sub

    ''' <inheritdoc />
    Protected Overrides Sub OnPaint(pevent As PaintEventArgs)
        Dim g = pevent.Graphics
        Theme.Quality(g)
        Dim parentColor = If(Parent Is Nothing, Theme.Window, Parent.BackColor)
        g.Clear(parentColor)
        Dim radius = Theme.Px(Me, Theme.RadiusControl)
        Dim rect As New Rectangle(0, 0, Width - 1, Height - 1)
        Dim fill As Color
        Dim ink As Color
        Dim border As Color
        If Not Enabled Then
            fill = Theme.DisabledFill
            ink = Theme.DisabledText
            border = Theme.InputBorder
        ElseIf _role = ButtonRole.Secondary Then
            fill = If(_pressed, Theme.ActiveFill, If(_hover, Theme.HoverFill, Theme.Card))
            ink = Theme.TextPrimary
            border = If(Focused, Theme.Focus, If(_hover, Theme.LightGold, Theme.CardBorder))
        Else
            fill = If(_pressed, Theme.PrimaryPressed, If(_hover, Theme.PrimaryHover, Theme.Primary))
            ink = Theme.White
            border = fill
        End If
        Using path = Theme.Round(rect, radius)
            Using brush As New SolidBrush(fill)
                g.FillPath(brush, path)
            End Using
            Using pen As New Pen(border, Theme.BorderWidth)
                g.DrawPath(pen, path)
            End Using
            If Focused AndAlso Enabled Then
                Using focusPen As New Pen(If(_role = ButtonRole.Primary, Theme.Window, Theme.Focus), 2.0F)
                    g.DrawPath(focusPen, path)
                End Using
            End If
        End Using
        Dim textRect = rect
        If _glyph <> "" Then
            Dim iconBox As New Rectangle(Theme.Px(Me, 12), 0, Theme.Px(Me, 20), Height)
            Theme.DrawGlyph(g, _glyph, 11.0F, iconBox, ink)
            textRect = New Rectangle(iconBox.Right, 0, Width - iconBox.Right - Theme.Px(Me, 8), Height)
        End If
        TextRenderer.DrawText(g, Text, Font, textRect, ink, TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter Or TextFormatFlags.EndEllipsis Or TextFormatFlags.NoPrefix)
    End Sub
End Class
