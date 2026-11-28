Imports System.Drawing
Imports System.Windows.Forms

''' <summary>Rounded field with placeholder, optional clear button, optional icons, and a focus ring.</summary>
Public Class ModernTextBox
    Inherits UserControl

    Private ReadOnly _box As New TextBox()
    Private ReadOnly _clear As New Button()
    Private _leading As String = ""
    Private _trailing As String = ""
    Private _error As String = ""
    Private _showClear As Boolean
    Private _focused As Boolean

    ''' <summary>Raised when the field text changes.</summary>
    Public Event ValueChanged As EventHandler
    ''' <summary>Raised when the trailing icon is clicked.</summary>
    Public Event TrailingClick As EventHandler

    ''' <summary>Creates an empty single-line field.</summary>
    Public Sub New()
        SetStyle(ControlStyles.AllPaintingInWmPaint Or ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw Or ControlStyles.UserPaint, True)
        Height = Theme.InputHeight
        BackColor = Theme.Card
        Font = Theme.Body
        _box.BorderStyle = BorderStyle.None
        _box.Font = Theme.Body
        _box.ForeColor = Theme.BodyText
        _box.BackColor = Theme.Card
        _clear.FlatStyle = FlatStyle.Flat
        _clear.FlatAppearance.BorderSize = 0
        _clear.Text = Glyph.Clear
        _clear.Font = Theme.Icon(8.0F)
        _clear.ForeColor = Theme.TextMuted
        _clear.BackColor = Theme.Card
        _clear.Cursor = Cursors.Hand
        _clear.Visible = False
        _clear.TabStop = False
        Controls.Add(_box)
        Controls.Add(_clear)
        AddHandler _box.TextChanged, AddressOf OnBoxTextChanged
        AddHandler _box.GotFocus, Sub()
                                       _focused = True
                                       Invalidate()
                                   End Sub
        AddHandler _box.LostFocus, Sub()
                                        _focused = False
                                        Invalidate()
                                    End Sub
        AddHandler _clear.Click, Sub()
                                      _box.Text = ""
                                      _box.Focus()
                                  End Sub
        AddHandler MouseClick, Sub() _box.Focus()
    End Sub

    ''' <summary>Field text.</summary>
    Public Overrides Property Text As String
        Get
            Return _box.Text
        End Get
        Set(value As String)
            _box.Text = If(value, "")
        End Set
    End Property

    ''' <summary>Grey hint shown while the field is empty.</summary>
    Public Property Placeholder As String
        Get
            Return _box.PlaceholderText
        End Get
        Set(value As String)
            _box.PlaceholderText = If(value, "")
        End Set
    End Property

    ''' <summary>Icon drawn inside the left edge.</summary>
    Public Property LeadingGlyph As String
        Get
            Return _leading
        End Get
        Set(value As String)
            _leading = If(value, "")
            PerformLayout()
            Invalidate()
        End Set
    End Property

    ''' <summary>Icon drawn inside the right edge. Click raises <see cref="TrailingClick"/>.</summary>
    Public Property TrailingGlyph As String
        Get
            Return _trailing
        End Get
        Set(value As String)
            _trailing = If(value, "")
            PerformLayout()
            Invalidate()
        End Set
    End Property

    ''' <summary>Shows an x that clears the field when text is present.</summary>
    Public Property ShowClear As Boolean
        Get
            Return _showClear
        End Get
        Set(value As Boolean)
            _showClear = value
            UpdateClear()
        End Set
    End Property

    ''' <summary>Message drawn under the field. A non-empty value paints the border red.</summary>
    Public Property ErrorText As String
        Get
            Return _error
        End Get
        Set(value As String)
            _error = If(value, "")
            Invalidate()
        End Set
    End Property

    ''' <summary>When true the field shows text and does not accept typing.</summary>
    Public Property [ReadOnly] As Boolean
        Get
            Return _box.ReadOnly
        End Get
        Set(value As Boolean)
            _box.ReadOnly = value
            If value Then ShowClear = False
        End Set
    End Property

    ''' <summary>True when the field accepts more than one line.</summary>
    Public Property Multiline As Boolean
        Get
            Return _box.Multiline
        End Get
        Set(value As Boolean)
            _box.Multiline = value
            _box.ScrollBars = If(value, ScrollBars.Vertical, ScrollBars.None)
            _box.AcceptsReturn = value
        End Set
    End Property

    ''' <summary>Inner editor, for selection and focus.</summary>
    Public ReadOnly Property Editor As TextBox
        Get
            Return _box
        End Get
    End Property

    ''' <inheritdoc />
    Protected Overrides Sub OnLayout(e As LayoutEventArgs)
        MyBase.OnLayout(e)
        Dim pad = Theme.Px(Me, 10)
        Dim icon = Theme.Px(Me, 22)
        Dim left = pad + If(_leading = "", 0, icon)
        Dim right = pad
        If _showClear AndAlso _box.Text <> "" Then right += icon
        If _trailing <> "" Then right += icon
        _box.SetBounds(left, Math.Max(pad \ 2, (Height - _box.PreferredHeight) \ 2), Math.Max(20, Width - left - right), If(_box.Multiline, Height - pad, _box.PreferredHeight))
        Dim x = Width - pad - icon
        If _trailing <> "" Then x -= icon
        _clear.SetBounds(x, (Height - icon) \ 2, icon, icon)
    End Sub

    ''' <inheritdoc />
    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        Dim g = e.Graphics
        Theme.Quality(g)
        Dim parentColor = If(Parent Is Nothing, Theme.Window, Parent.BackColor)
        g.Clear(parentColor)
        Dim radius = Theme.Px(Me, Theme.RadiusControl)
        Dim rect As New Rectangle(0, 0, Width - 1, Height - 1)
        Dim border = If(Not Enabled, Theme.InputBorder, If(_error <> "", Theme.Error, If(_focused, Theme.Focus, Theme.InputBorder)))
        Using path = Theme.Round(rect, radius)
            Using brush As New SolidBrush(If(Enabled, Theme.Card, Theme.DisabledFill))
                g.FillPath(brush, path)
            End Using
            Using pen As New Pen(border, If(_focused OrElse _error <> "", 2.0F, CSng(Theme.BorderWidth)))
                g.DrawPath(pen, path)
            End Using
            Region = New Region(path)
        End Using
        If _leading <> "" Then
            Theme.DrawGlyph(g, _leading, 10.0F, New Rectangle(Theme.Px(Me, 6), 0, Theme.Px(Me, 22), Height), Theme.TextMuted)
        End If
        If _trailing <> "" Then
            Theme.DrawGlyph(g, _trailing, 10.0F, New Rectangle(Width - Theme.Px(Me, 28), 0, Theme.Px(Me, 22), Height), Theme.TextMuted)
        End If
    End Sub

    ''' <inheritdoc />
    Protected Overrides Sub OnMouseDown(e As MouseEventArgs)
        MyBase.OnMouseDown(e)
        If _trailing <> "" Then
            Dim zone As New Rectangle(Width - Theme.Px(Me, 30), 0, Theme.Px(Me, 30), Height)
            If zone.Contains(e.Location) Then RaiseEvent TrailingClick(Me, EventArgs.Empty)
        End If
    End Sub

    Private Sub OnBoxTextChanged(sender As Object, e As EventArgs)
        UpdateClear()
        RaiseEvent ValueChanged(Me, EventArgs.Empty)
    End Sub

    Private Sub UpdateClear()
        _clear.Visible = _showClear AndAlso _box.Text <> ""
        PerformLayout()
    End Sub
End Class
