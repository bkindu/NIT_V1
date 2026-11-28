Imports System.Drawing
Imports System.Windows.Forms

''' <summary>Rounded square checkbox. The box is blue with a white tick when checked.</summary>
Public Class ModernCheckBox
    Inherits Control

    Private _checked As Boolean
    Private _hover As Boolean
    Private _highlight As Boolean

    ''' <summary>Raised when the checked state changes.</summary>
    Public Event CheckedChanged As EventHandler

    ''' <summary>Creates an unchecked box.</summary>
    Public Sub New()
        SetStyle(ControlStyles.AllPaintingInWmPaint Or ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw Or ControlStyles.UserPaint, True)
        Height = 28
        Cursor = Cursors.Hand
        Font = Theme.Body
        ForeColor = Theme.TextPrimary
        AccessibleRole = AccessibleRole.CheckButton
        Width = 160
    End Sub

    ''' <inheritdoc />
    Protected Overrides Sub OnTextChanged(e As EventArgs)
        MyBase.OnTextChanged(e)
        Width = TextRenderer.MeasureText(Text, Font).Width + 40
    End Sub

    ''' <summary>True when the box is on.</summary>
    Public Property Checked As Boolean
        Get
            Return _checked
        End Get
        Set(value As Boolean)
            If value = _checked Then Return
            _checked = value
            Invalidate()
            RaiseEvent CheckedChanged(Me, EventArgs.Empty)
        End Set
    End Property

    ''' <summary>Paints a light-blue row behind the caption while checked. Used by the topic list.</summary>
    Public Property HighlightWhenChecked As Boolean
        Get
            Return _highlight
        End Get
        Set(value As Boolean)
            _highlight = value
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
        Invalidate()
        MyBase.OnMouseLeave(e)
    End Sub

    ''' <inheritdoc />
    Protected Overrides Sub OnClick(e As EventArgs)
        Checked = Not Checked
        MyBase.OnClick(e)
    End Sub

    ''' <inheritdoc />
    Protected Overrides Sub OnKeyDown(e As KeyEventArgs)
        If e.KeyCode = Keys.Space Then
            Checked = Not Checked
            e.Handled = True
        End If
        MyBase.OnKeyDown(e)
    End Sub

    ''' <inheritdoc />
    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        Dim g = e.Graphics
        Theme.Quality(g)
        Dim back = If(Parent Is Nothing, Theme.Card, Parent.BackColor)
        If _highlight AndAlso _checked Then back = Theme.ActiveFill
        g.Clear(back)
        Dim boxSize = Theme.Px(Me, 16)
        Dim y = (Height - boxSize) \ 2
        Dim rect As New Rectangle(0, y, boxSize, boxSize)
        Dim radius = Theme.Px(Me, 4)
        Using path = Theme.Round(rect, radius)
            If _checked Then
                Using brush As New SolidBrush(Theme.Primary)
                    g.FillPath(brush, path)
                End Using
                Using pen As New Pen(Theme.White, 1.8F)
                    g.DrawLines(pen, New Point() {
                        New Point(rect.X + 3, rect.Y + boxSize \ 2),
                        New Point(rect.X + boxSize \ 2 - 1, rect.Bottom - 4),
                        New Point(rect.Right - 3, rect.Y + 4)
                    })
                End Using
            Else
                Using brush As New SolidBrush(Theme.Card)
                    g.FillPath(brush, path)
                End Using
                Using pen As New Pen(If(_hover, Theme.Primary, Theme.InputBorder), Theme.BorderWidth)
                    g.DrawPath(pen, path)
                End Using
            End If
        End Using
        Dim textRect As New Rectangle(boxSize + Theme.Px(Me, 8), 0, Math.Max(10, Width - boxSize - Theme.Px(Me, 8)), Height)
        TextRenderer.DrawText(g, Text, Font, textRect, If(Enabled, ForeColor, Theme.DisabledText), TextFormatFlags.VerticalCenter Or TextFormatFlags.Left Or TextFormatFlags.EndEllipsis Or TextFormatFlags.NoPrefix)
        If Focused AndAlso ShowFocusCues Then ControlPaint.DrawFocusRectangle(g, ClientRectangle)
    End Sub
End Class
