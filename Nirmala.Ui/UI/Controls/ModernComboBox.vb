Imports System.Drawing
Imports System.Windows.Forms

''' <summary>Flat rounded list with a chevron. Used for hour and minute.</summary>
Public Class ModernComboBox
    Inherits Control

    Private ReadOnly _items As New List(Of String)()
    Private ReadOnly _popup As New ToolStripDropDown()
    Private ReadOnly _list As New ListBox()
    Private ReadOnly _host As New FixedHost(_list)
    Private _index As Integer = -1
    Private _open As Boolean
    Private _dropSize As Size
    Private _focus As Boolean

    ''' <summary>Raised when the selected index changes.</summary>
    Public Event SelectedIndexChanged As EventHandler

    ''' <summary>Creates an empty combo.</summary>
    Public Sub New()
        SetStyle(ControlStyles.AllPaintingInWmPaint Or ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw Or ControlStyles.UserPaint, True)
        Height = Theme.InputHeight
        Width = 72
        Cursor = Cursors.Hand
        Font = Theme.Body
        BackColor = Theme.Card
        _list.BorderStyle = BorderStyle.FixedSingle
        _list.Font = Theme.Body
        _list.IntegralHeight = False
        _host.AutoSize = False
        _host.Margin = Padding.Empty
        _popup.AutoSize = False
        _popup.Padding = Padding.Empty
        _popup.Items.Add(_host)
        AddHandler _list.Click, AddressOf Pick
        AddHandler _list.KeyDown, AddressOf ListKey
        AddHandler _popup.Opening, Sub() FitPopup()
        AddHandler _popup.Closed, Sub()
                                       _open = False
                                       Invalidate()
                                   End Sub
    End Sub

    ''' <summary>Choices, in display order.</summary>
    Public ReadOnly Property Items As IList(Of String)
        Get
            Return _items
        End Get
    End Property

    ''' <summary>Zero-based selection. -1 when nothing is selected.</summary>
    Public Property SelectedIndex As Integer
        Get
            Return _index
        End Get
        Set(value As Integer)
            Dim nextIndex = value
            If nextIndex < -1 OrElse nextIndex >= _items.Count Then nextIndex = -1
            If nextIndex = _index Then Return
            _index = nextIndex
            Invalidate()
            RaiseEvent SelectedIndexChanged(Me, EventArgs.Empty)
        End Set
    End Property

    ''' <summary>Text of the selected item, or an empty string.</summary>
    Public ReadOnly Property SelectedText As String
        Get
            If _index < 0 OrElse _index >= _items.Count Then Return ""
            Return _items(_index)
        End Get
    End Property

    ''' <summary>Replaces the list and clears the selection.</summary>
    Public Sub SetItems(values As IEnumerable(Of String))
        _items.Clear()
        If values IsNot Nothing Then _items.AddRange(values)
        _index = -1
        Invalidate()
    End Sub

    ''' <inheritdoc />
    Protected Overrides Sub OnClick(e As EventArgs)
        MyBase.OnClick(e)
        Toggle()
    End Sub

    ''' <inheritdoc />
    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        Dim g = e.Graphics
        Theme.Quality(g)
        Dim parentColor = If(Parent Is Nothing, Theme.Window, Parent.BackColor)
        g.Clear(parentColor)
        Dim rect As New Rectangle(0, 0, Width - 1, Height - 1)
        Using path = Theme.Round(rect, Theme.Px(Me, Theme.RadiusControl))
            Using brush As New SolidBrush(If(Enabled, Theme.Card, Theme.MissingFill))
                g.FillPath(brush, path)
            End Using
            Using pen As New Pen(If(_open OrElse _focus, Theme.Primary, Theme.InputBorder), Theme.BorderWidth)
                g.DrawPath(pen, path)
            End Using
            Region = New Region(path)
        End Using
        Dim caption = If(SelectedText = "", " ", SelectedText)
        Dim textRect As New Rectangle(Theme.Px(Me, 10), 0, Width - Theme.Px(Me, 32), Height)
        TextRenderer.DrawText(g, caption, Font, textRect, Theme.TextPrimary, TextFormatFlags.VerticalCenter Or TextFormatFlags.Left Or TextFormatFlags.NoPrefix)
        Theme.DrawGlyph(g, Glyph.Chevron, 8.0F, New Rectangle(Width - Theme.Px(Me, 24), 0, Theme.Px(Me, 18), Height), Theme.TextMuted)
    End Sub

    Private Sub Toggle()
        _list.Items.Clear()
        Dim item As String
        For Each item In _items
            _list.Items.Add(item)
        Next
        If _index >= 0 Then _list.SelectedIndex = _index
        _list.CreateControl()
        Dim rowHeight = _list.ItemHeight
        If rowHeight < 12 Then rowHeight = TextRenderer.MeasureText("00", _list.Font).Height + 4
        Dim rows = Math.Min(10, Math.Max(1, _items.Count))
        Dim size As New Size(Math.Max(64, Width), (rows * rowHeight) + 4)
        _dropSize = size
        _list.IntegralHeight = False
        _list.ScrollAlwaysVisible = _items.Count > rows
        _list.Size = size
        _host.Size = size
        _popup.Size = size
        _popup.MaximumSize = size
        _open = True
        Invalidate()
        _popup.Show(Me, New Point(0, Height))
        _host.Size = size
        _popup.Size = size
        FitPopup()
        _list.Focus()
    End Sub

    Private Sub FitPopup()
        If _dropSize.Height < 12 Then Return
        _list.Size = _dropSize
        _host.Size = _dropSize
        _popup.MinimumSize = _dropSize
        _popup.MaximumSize = _dropSize
        _popup.Size = _dropSize
    End Sub

    Private NotInheritable Class FixedHost
        Inherits ToolStripControlHost

        Public Sub New(control As Control)
            MyBase.New(control)
            AutoSize = False
        End Sub

        Public Overrides Function GetPreferredSize(proposedSize As Size) As Size
            Return Size
        End Function
    End Class

    ''' <inheritdoc />
    Protected Overrides Sub OnGotFocus(e As EventArgs)
        MyBase.OnGotFocus(e)
        _focus = True
        Invalidate()
    End Sub

    ''' <inheritdoc />
    Protected Overrides Sub OnLostFocus(e As EventArgs)
        MyBase.OnLostFocus(e)
        _focus = False
        Invalidate()
    End Sub

    Private Sub Pick(sender As Object, e As EventArgs)
        SelectedIndex = _list.SelectedIndex
        _popup.Close()
    End Sub

    Private Sub ListKey(sender As Object, e As KeyEventArgs)
        If e.KeyCode = Keys.Enter Then
            Pick(sender, EventArgs.Empty)
            e.Handled = True
        ElseIf e.KeyCode = Keys.Escape Then
            _popup.Close()
            e.Handled = True
        End If
    End Sub
End Class
