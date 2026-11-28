Imports System.Drawing
Imports System.Windows.Forms

''' <summary>Blue radio button. Buttons that share a <see cref="GroupKey"/> and a parent turn each other off.</summary>
Public Class ModernRadioButton
    Inherits Control

    Private _checked As Boolean
    Private _hover As Boolean
    Private _group As String = ""

    ''' <summary>Raised when this button becomes checked or unchecked.</summary>
    Public Event CheckedChanged As EventHandler

    ''' <summary>Creates an unchecked radio.</summary>
    Public Sub New()
        SetStyle(ControlStyles.AllPaintingInWmPaint Or ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw Or ControlStyles.UserPaint, True)
        Height = 28
        Cursor = Cursors.Hand
        Font = Theme.Body
        ForeColor = Theme.TextPrimary
        AccessibleRole = AccessibleRole.RadioButton
    End Sub

    ''' <summary>True when this option is the selected one in its group.</summary>
    Public Property Checked As Boolean
        Get
            Return _checked
        End Get
        Set(value As Boolean)
            If value = _checked Then Return
            _checked = value
            If value Then ClearSiblings()
            Invalidate()
            RaiseEvent CheckedChanged(Me, EventArgs.Empty)
        End Set
    End Property

    ''' <summary>Radios with the same key uncheck each other. An empty key groups by parent.</summary>
    Public Property GroupKey As String
        Get
            Return _group
        End Get
        Set(value As String)
            _group = If(value, "")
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
        Checked = True
        MyBase.OnClick(e)
    End Sub

    ''' <inheritdoc />
    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        Dim g = e.Graphics
        Theme.Quality(g)
        g.Clear(If(Parent Is Nothing, Theme.Card, Parent.BackColor))
        Dim size = Theme.Px(Me, 16)
        Dim y = (Height - size) \ 2
        Dim ring As New Rectangle(1, y, size - 1, size - 1)
        Using pen As New Pen(If(_checked OrElse _hover, Theme.Primary, Theme.InputBorder), 1.6F)
            g.DrawEllipse(pen, ring)
        End Using
        If _checked Then
            Dim dot = Rectangle.Inflate(ring, -4, -4)
            Using brush As New SolidBrush(Theme.Primary)
                g.FillEllipse(brush, dot)
            End Using
        End If
        Dim textRect As New Rectangle(size + Theme.Px(Me, 8), 0, Math.Max(10, Width - size - Theme.Px(Me, 8)), Height)
        TextRenderer.DrawText(g, Text, Font, textRect, If(Enabled, ForeColor, Theme.DisabledText), TextFormatFlags.VerticalCenter Or TextFormatFlags.Left Or TextFormatFlags.NoPrefix)
        If Focused AndAlso ShowFocusCues Then ControlPaint.DrawFocusRectangle(g, ClientRectangle)
    End Sub

    Private Sub ClearSiblings()
        If Parent Is Nothing Then Return
        Dim other As Control
        For Each other In Parent.Controls
            Dim radio = TryCast(other, ModernRadioButton)
            If radio Is Nothing OrElse radio Is Me Then Continue For
            If radio.GroupKey <> _group Then Continue For
            If radio.Checked Then radio.Checked = False
        Next
    End Sub
End Class
