Imports System.Drawing
Imports System.Windows.Forms

''' <summary>Toolbar action: icon and a two-line caption. Hover, pressed, disabled, and focus are drawn.</summary>
Public Class ToolbarButton
    Inherits Control

    Private _hover As Boolean
    Private _pressed As Boolean
    Private _mark As String = ""
    Private _glyph As Boolean = True
    Private _markColor As Color = Theme.Primary

    ''' <summary>Creates an empty toolbar button.</summary>
    Public Sub New()
        SetStyle(ControlStyles.AllPaintingInWmPaint Or ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw Or ControlStyles.UserPaint Or ControlStyles.Selectable, True)
        Height = 56
        Width = 108
        Cursor = Cursors.Hand
        Font = New Font("Segoe UI", 8.0F, FontStyle.Regular)
        ForeColor = Theme.TextPrimary
        TabStop = True
        Margin = New Padding(2, 4, 2, 4)
    End Sub

    ''' <summary>Icon character. A Segoe glyph, or a short word such as PDF when <see cref="MarkIsGlyph"/> is false.</summary>
    Public Property Mark As String
        Get
            Return _mark
        End Get
        Set(value As String)
            _mark = If(value, "")
            Invalidate()
        End Set
    End Property

    ''' <summary>True when <see cref="Mark"/> is a Segoe icon.</summary>
    Public Property MarkIsGlyph As Boolean
        Get
            Return _glyph
        End Get
        Set(value As Boolean)
            _glyph = value
            Invalidate()
        End Set
    End Property

    ''' <summary>Icon colour.</summary>
    Public Property MarkColor As Color
        Get
            Return _markColor
        End Get
        Set(value As Color)
            _markColor = value
            Invalidate()
        End Set
    End Property

    ''' <inheritdoc />
    Protected Overrides Sub OnTextChanged(e As EventArgs)
        MyBase.OnTextChanged(e)
        If Text = "" Then
            Width = 36
        Else
            Dim widest = 0
            Dim part As String
            For Each part In Text.Split({ChrW(10), ChrW(13)})
                If part <> "" Then widest = Math.Max(widest, TextRenderer.MeasureText(part, Font).Width)
            Next
            Width = widest + 44
        End If
        Invalidate()
    End Sub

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
    Protected Overrides Sub OnMouseDown(e As MouseEventArgs)
        _pressed = True
        Invalidate()
        MyBase.OnMouseDown(e)
    End Sub

    ''' <inheritdoc />
    Protected Overrides Sub OnMouseUp(e As MouseEventArgs)
        _pressed = False
        Invalidate()
        MyBase.OnMouseUp(e)
    End Sub

    ''' <inheritdoc />
    Protected Overrides Sub OnEnabledChanged(e As EventArgs)
        Invalidate()
        MyBase.OnEnabledChanged(e)
    End Sub

    ''' <inheritdoc />
    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        Dim g = e.Graphics
        Theme.Quality(g)
        Dim fill = If(Parent Is Nothing, Theme.Card, Parent.BackColor)
        If Enabled AndAlso _pressed Then
            fill = Theme.ActiveFill
        ElseIf Enabled AndAlso _hover Then
            fill = Theme.HoverFill
        End If
        g.Clear(fill)
        Dim iconBox As New Rectangle(4, (Height - 28) \ 2, 28, 28)
        Dim ink = If(Enabled, _markColor, Theme.DisabledText)
        If _glyph Then
            Theme.DrawGlyph(g, _mark, 14.0F, iconBox, ink)
        Else
            TextRenderer.DrawText(g, _mark, New Font("Segoe UI", 8.0F, FontStyle.Bold), iconBox, ink, TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter)
        End If
        Dim textRect As New Rectangle(34, 4, Math.Max(20, Width - 38), Height - 8)
        TextRenderer.DrawText(g, Text, Font, textRect, If(Enabled, ForeColor, Theme.DisabledText), TextFormatFlags.Left Or TextFormatFlags.VerticalCenter Or TextFormatFlags.WordBreak)
        If Focused AndAlso ShowFocusCues Then ControlPaint.DrawFocusRectangle(g, New Rectangle(0, 0, Width - 1, Height - 1))
    End Sub
End Class

''' <summary>Colour choice: a filled circle and a label. Radios with the same group turn each other off.</summary>
Public Class ColorRadio
    Inherits Control

    Private _checked As Boolean
    Private _hover As Boolean
    Private _group As String = "ink"
    Private _swatch As Color = Color.Black

    ''' <summary>Raised when the choice changes.</summary>
    Public Event CheckedChanged As EventHandler

    ''' <summary>Creates an unchecked colour radio.</summary>
    Public Sub New()
        SetStyle(ControlStyles.AllPaintingInWmPaint Or ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw Or ControlStyles.UserPaint Or ControlStyles.Selectable, True)
        Height = 28
        Width = 88
        Cursor = Cursors.Hand
        Font = Theme.Body
        TabStop = True
    End Sub

    ''' <summary>True when this colour is selected.</summary>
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

    ''' <summary>Circle colour.</summary>
    Public Property Swatch As Color
        Get
            Return _swatch
        End Get
        Set(value As Color)
            _swatch = value
            Invalidate()
        End Set
    End Property

    ''' <summary>Radios that share this key uncheck each other.</summary>
    Public Property GroupKey As String
        Get
            Return _group
        End Get
        Set(value As String)
            _group = If(value, "")
        End Set
    End Property

    ''' <inheritdoc />
    Protected Overrides Sub OnClick(e As EventArgs)
        Checked = True
        MyBase.OnClick(e)
    End Sub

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
    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        Dim g = e.Graphics
        Theme.Quality(g)
        g.Clear(If(Parent Is Nothing, Theme.Card, Parent.BackColor))
        Dim size = 16
        Dim y = (Height - size) \ 2
        Dim ring As New Rectangle(1, y, size - 1, size - 1)
        Using pen As New Pen(If(_checked OrElse _hover, Theme.Primary, Theme.InputBorder), 1.4F)
            g.DrawEllipse(pen, ring)
        End Using
        Dim dot = Rectangle.Inflate(ring, -3, -3)
        Using brush As New SolidBrush(_swatch)
            g.FillEllipse(brush, dot)
        End Using
        TextRenderer.DrawText(g, Text, Font, New Rectangle(size + 8, 0, Math.Max(10, Width - size - 8), Height), Theme.TextPrimary, TextFormatFlags.VerticalCenter Or TextFormatFlags.Left)
        If Focused AndAlso ShowFocusCues Then ControlPaint.DrawFocusRectangle(g, ClientRectangle)
    End Sub

    Private Sub ClearSiblings()
        If Parent Is Nothing Then Return
        Dim other As Control
        For Each other In Parent.Controls
            Dim radio = TryCast(other, ColorRadio)
            If radio Is Nothing OrElse radio Is Me OrElse radio.GroupKey <> _group Then Continue For
            If radio.Checked Then radio.Checked = False
        Next
    End Sub
End Class

''' <summary>Portrait or landscape, with a small page icon.</summary>
Public Class OrientationRadio
    Inherits Control

    Private _checked As Boolean
    Private _hover As Boolean
    Private _landscape As Boolean
    Private _group As String = "orient"

    ''' <summary>Raised when the choice changes.</summary>
    Public Event CheckedChanged As EventHandler

    ''' <summary>Creates an unchecked orientation radio.</summary>
    Public Sub New()
        SetStyle(ControlStyles.AllPaintingInWmPaint Or ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw Or ControlStyles.UserPaint Or ControlStyles.Selectable, True)
        Height = 32
        Width = 130
        Cursor = Cursors.Hand
        Font = Theme.Body
        TabStop = True
    End Sub

    ''' <summary>True when this orientation is selected.</summary>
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

    ''' <summary>True draws a wide page. False draws a tall page.</summary>
    Public Property Landscape As Boolean
        Get
            Return _landscape
        End Get
        Set(value As Boolean)
            _landscape = value
            Invalidate()
        End Set
    End Property

    ''' <summary>Radios that share this key uncheck each other.</summary>
    Public Property GroupKey As String
        Get
            Return _group
        End Get
        Set(value As String)
            _group = If(value, "")
        End Set
    End Property

    ''' <inheritdoc />
    Protected Overrides Sub OnClick(e As EventArgs)
        Checked = True
        MyBase.OnClick(e)
    End Sub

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
    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        Dim g = e.Graphics
        Theme.Quality(g)
        g.Clear(If(Parent Is Nothing, Theme.Card, Parent.BackColor))
        Dim dot As New Rectangle(1, (Height - 16) \ 2, 15, 15)
        Using pen As New Pen(If(_checked OrElse _hover, Theme.Primary, Theme.InputBorder), 1.4F)
            g.DrawEllipse(pen, dot)
        End Using
        If _checked Then
            Using brush As New SolidBrush(Theme.Primary)
                g.FillEllipse(brush, Rectangle.Inflate(dot, -4, -4))
            End Using
        End If
        Dim page As Rectangle
        If _landscape Then
            page = New Rectangle(28, (Height - 12) \ 2, 18, 12)
        Else
            page = New Rectangle(30, (Height - 18) \ 2, 12, 18)
        End If
        Using pen As New Pen(Theme.TextMuted, 1.2F)
            g.DrawRectangle(pen, page)
        End Using
        TextRenderer.DrawText(g, Text, Font, New Rectangle(52, 0, Math.Max(10, Width - 54), Height), Theme.TextPrimary, TextFormatFlags.VerticalCenter Or TextFormatFlags.Left)
        If Focused AndAlso ShowFocusCues Then ControlPaint.DrawFocusRectangle(g, ClientRectangle)
    End Sub

    Private Sub ClearSiblings()
        If Parent Is Nothing Then Return
        Dim other As Control
        For Each other In Parent.Controls
            Dim radio = TryCast(other, OrientationRadio)
            If radio Is Nothing OrElse radio Is Me OrElse radio.GroupKey <> _group Then Continue For
            If radio.Checked Then radio.Checked = False
        Next
    End Sub
End Class

''' <summary>Whole-number margin from 0 to 50.</summary>
Public Class MarginUpDown
    Inherits UserControl

    Private ReadOnly _box As New TextBox()
    Private ReadOnly _up As New Button()
    Private ReadOnly _down As New Button()
    Private _value As Integer = 15

    ''' <summary>Raised when the number changes.</summary>
    Public Event ValueChanged As EventHandler

    ''' <summary>Creates a margin box at 15.</summary>
    Public Sub New()
        Height = Theme.InputHeight
        Width = 120
        BackColor = Theme.Card
        _box.BorderStyle = BorderStyle.None
        _box.Font = Theme.Body
        _box.Text = "15"
        _up.Text = ChrW(&HE70E)
        _down.Text = ChrW(&HE70D)
        _up.Font = Theme.Icon(8.0F)
        _down.Font = Theme.Icon(8.0F)
        _up.FlatStyle = FlatStyle.Flat
        _down.FlatStyle = FlatStyle.Flat
        _up.FlatAppearance.BorderSize = 0
        _down.FlatAppearance.BorderSize = 0
        Controls.Add(_box)
        Controls.Add(_up)
        Controls.Add(_down)
        AddHandler _up.Click, Sub() Value += 1
        AddHandler _down.Click, Sub() Value -= 1
        AddHandler _box.Leave, Sub() Commit()
        AddHandler _box.KeyDown, Sub(sender As Object, e As KeyEventArgs)
                                      If e.KeyCode = Keys.Enter Then
                                          Commit()
                                          e.SuppressKeyPress = True
                                      End If
                                  End Sub
    End Sub

    ''' <summary>Margin in millimetres, clamped to 0..50.</summary>
    Public Property Value As Integer
        Get
            Return _value
        End Get
        Set(value As Integer)
            Dim nextValue = PrintSettings.ClampMargin(value)
            If nextValue = _value AndAlso _box.Text = nextValue.ToString() Then Return
            _value = nextValue
            _box.Text = _value.ToString()
            RaiseEvent ValueChanged(Me, EventArgs.Empty)
        End Set
    End Property

    ''' <inheritdoc />
    Protected Overrides Sub OnLayout(e As LayoutEventArgs)
        MyBase.OnLayout(e)
        Dim spin = 18
        _up.SetBounds(Width - spin - 2, 2, spin, (Height \ 2) - 2)
        _down.SetBounds(Width - spin - 2, Height \ 2, spin, (Height \ 2) - 2)
        _box.SetBounds(8, (Height - _box.PreferredHeight) \ 2, Math.Max(20, Width - spin - 14), _box.PreferredHeight)
    End Sub

    ''' <inheritdoc />
    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        Dim g = e.Graphics
        Theme.Quality(g)
        g.Clear(If(Parent Is Nothing, Theme.Card, Parent.BackColor))
        Using path = Theme.Round(New Rectangle(0, 0, Width - 1, Height - 1), Theme.RadiusControl)
            Using brush As New SolidBrush(Theme.Card)
                g.FillPath(brush, path)
            End Using
            Using pen As New Pen(Theme.InputBorder, 1)
                g.DrawPath(pen, path)
            End Using
        End Using
    End Sub

    Private Sub Commit()
        Dim number As Integer
        If Integer.TryParse(_box.Text, number) Then
            Value = number
        Else
            _box.Text = _value.ToString()
        End If
    End Sub
End Class
