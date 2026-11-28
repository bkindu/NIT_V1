\xEF\xBB\xBFImports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Windows.Forms

' ───────────────────────── Base ─────────────────────────
Public MustInherit Class PaintedControl
    Inherits Control

    Protected Sub New()
        SetStyle(ControlStyles.UserPaint Or ControlStyles.AllPaintingInWmPaint Or
                 ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw, True)
    End Sub

    Protected ReadOnly Property ParentBack As Color
        Get
            If Parent Is Nothing Then Return Theme.Surface
            Return Parent.BackColor
        End Get
    End Property
End Class

' ───────────────────────── Card ─────────────────────────
Public Class Card
    Inherits Panel

    Public Property Radius As Integer = 16

    Public Sub New()
        Me.DoubleBuffered = True
        Me.ResizeRedraw = True
        Me.BackColor = Theme.Surface
    End Sub

    Protected Overrides Sub OnPaintBackground(e As PaintEventArgs)
        If Parent Is Nothing Then
            e.Graphics.Clear(Theme.Bg)
        Else
            e.Graphics.Clear(Parent.BackColor)
        End If
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        Theme.Quality(e.Graphics)
        Using path As GraphicsPath = Theme.Round(New Rectangle(0, 0, Width - 1, Height - 1), Radius)
            Using fill As New SolidBrush(Theme.Surface)
                e.Graphics.FillPath(fill, path)
            End Using
            Using pen As New Pen(Theme.Line)
                e.Graphics.DrawPath(pen, path)
            End Using
        End Using
    End Sub
End Class

' ───────────────────────── Buttons ─────────────────────────
Public Enum BtnKind
    Primary
    Secondary
    Danger
End Enum

Public Class RoundButton
    Inherits Button

    Public Property Kind As BtnKind = BtnKind.Primary
    Private _hover As Boolean
    Private _down As Boolean

    Public Sub New()
        SetStyle(ControlStyles.UserPaint Or ControlStyles.AllPaintingInWmPaint Or ControlStyles.OptimizedDoubleBuffer, True)
        Me.FlatStyle = FlatStyle.Flat
        Me.FlatAppearance.BorderSize = 0
        Me.Cursor = Cursors.Hand
        Me.Font = Theme.Semibold
        Me.Height = 40
    End Sub

    Protected Overrides Sub OnMouseEnter(e As EventArgs)
        _hover = True : Invalidate() : MyBase.OnMouseEnter(e)
    End Sub
    Protected Overrides Sub OnMouseLeave(e As EventArgs)
        _hover = False : _down = False : Invalidate() : MyBase.OnMouseLeave(e)
    End Sub
    Protected Overrides Sub OnMouseDown(mevent As MouseEventArgs)
        _down = True : Invalidate() : MyBase.OnMouseDown(mevent)
    End Sub
    Protected Overrides Sub OnMouseUp(mevent As MouseEventArgs)
        _down = False : Invalidate() : MyBase.OnMouseUp(mevent)
    End Sub

    Protected Overrides Sub OnPaint(pevent As PaintEventArgs)
        Dim g As Graphics = pevent.Graphics
        Theme.Quality(g)
        If Parent Is Nothing Then g.Clear(Theme.Surface) Else g.Clear(Parent.BackColor)

        Dim fill As Color, fg As Color, border As Color
        Select Case Kind
            Case BtnKind.Secondary
                fill = If(_hover, Theme.PrimarySoft, Theme.Surface)
                fg = Theme.Text
                border = If(_hover, Theme.Primary, Theme.Line)
            Case BtnKind.Danger
                fill = If(_down, ControlPaint.Dark(Theme.Error, 0.1F), Theme.Error)
                fg = Color.White
                border = fill
            Case Else
                If _down Then
                    fill = ControlPaint.Dark(Theme.Primary, 0.1F)
                ElseIf _hover Then
                    fill = ControlPaint.Light(Theme.Primary, 0.12F)
                Else
                    fill = Theme.Primary
                End If
                fg = Color.White
                border = fill
        End Select

        Using path As GraphicsPath = Theme.Round(New Rectangle(0, 0, Width - 1, Height - 1), 10)
            Using b As New SolidBrush(fill)
                g.FillPath(b, path)
            End Using
            Using p As New Pen(border)
                g.DrawPath(p, path)
            End Using
        End Using
        If Me.Focused AndAlso Me.ShowFocusCues Then
            Using ring As GraphicsPath = Theme.Round(New Rectangle(2, 2, Width - 5, Height - 5), 8)
                Using p As New Pen(Theme.Primary, 2)
                    g.DrawPath(p, ring)
                End Using
            End Using
        End If
        TextRenderer.DrawText(g, Text, Font, ClientRectangle, fg,
            TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter Or
            TextFormatFlags.EndEllipsis Or TextFormatFlags.NoPrefix)
    End Sub
End Class

' ───────────────────────── Text box ─────────────────────────
Public Class ThemedTextBox
    Inherits PaintedControl

    Private Declare Unicode Function SendMessage Lib "user32.dll" Alias "SendMessageW" _
        (hWnd As IntPtr, msg As Integer, wParam As Integer, lParam As String) As IntPtr
    Private Const EM_SETCUEBANNER As Integer = &H1501

    Protected ReadOnly Inner As New TextBox()
    Private _focused As Boolean
    Private _hasError As Boolean
    Private _placeholder As String = ""

    Public Sub New()
        Me.Size = New Size(240, 42)
        Inner.BorderStyle = BorderStyle.None
        Inner.Font = Theme.Body
        Inner.ForeColor = Theme.Text
        Inner.BackColor = Theme.Bg
        Me.Controls.Add(Inner)
        AddHandler Inner.GotFocus, AddressOf InnerGotFocus
        AddHandler Inner.LostFocus, AddressOf InnerLostFocus
        AddHandler Inner.TextChanged, AddressOf InnerTextChanged
        AddHandler Inner.HandleCreated, AddressOf InnerHandleCreated
    End Sub

    Private Sub InnerGotFocus(sender As Object, e As EventArgs)
        _focused = True : Inner.BackColor = Theme.Surface : Invalidate()
    End Sub
    Private Sub InnerLostFocus(sender As Object, e As EventArgs)
        _focused = False : Inner.BackColor = Theme.Bg : Invalidate()
    End Sub
    Private Sub InnerTextChanged(sender As Object, e As EventArgs)
        If _hasError Then HasError = False
        OnTextChanged(e)
    End Sub
    Private Sub InnerHandleCreated(sender As Object, e As EventArgs)
        ApplyCue()
    End Sub
    Private Sub ApplyCue()
        If Inner.IsHandleCreated Then SendMessage(Inner.Handle, EM_SETCUEBANNER, 1, _placeholder)
    End Sub

    Public Overrides Property Text As String
        Get
            If Inner Is Nothing Then Return String.Empty
            Return Inner.Text
        End Get
        Set(value As String)
            If Inner IsNot Nothing Then Inner.Text = value
        End Set
    End Property

    Public Property Placeholder As String
        Get
            Return _placeholder
        End Get
        Set(value As String)
            _placeholder = value
            ApplyCue()
        End Set
    End Property

    Public Property HasError As Boolean
        Get
            Return _hasError
        End Get
        Set(value As Boolean)
            _hasError = value
            Invalidate()
        End Set
    End Property

    Protected Overrides Sub OnLayout(e As LayoutEventArgs)
        MyBase.OnLayout(e)
        If Inner Is Nothing Then Return
        Inner.Width = Math.Max(10, Width - 28)
        Inner.Location = New Point(14, (Height - Inner.Height) \ 2)
    End Sub
    Protected Overrides Sub OnMouseDown(e As MouseEventArgs)
        MyBase.OnMouseDown(e)
        Inner.Focus()
    End Sub
    Protected Overrides Sub OnGotFocus(e As EventArgs)
        MyBase.OnGotFocus(e)
        Inner.Focus()
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        Dim g As Graphics = e.Graphics
        Theme.Quality(g)
        g.Clear(ParentBack)
        Dim border As Color = Theme.Line
        If _hasError Then
            border = Theme.Error
        ElseIf _focused Then
            border = Theme.Primary
        End If
        Using path As GraphicsPath = Theme.Round(New Rectangle(1, 1, Width - 3, Height - 3), 10)
            Using b As New SolidBrush(If(_focused, Theme.Surface, Theme.Bg))
                g.FillPath(b, path)
            End Using
            Using pen As New Pen(border, If(_focused OrElse _hasError, 2.0F, 1.0F))
                g.DrawPath(pen, path)
            End Using
        End Using
    End Sub
End Class

' ───────────────────────── Segmented control (replaces radio pairs) ─────────────────────────
Public Class SegmentedControl
    Inherits PaintedControl

    Private _items As String() = {"A", "B"}
    Private _sel As Integer
    Private _accent As Color = Theme.Primary
    Public Event SelectedIndexChanged As EventHandler

    Public Sub New()
        Me.Size = New Size(200, 38)
        Me.TabStop = True
        Me.Cursor = Cursors.Hand
        Me.Font = Theme.Semibold
    End Sub

    Public Property Items As String()
        Get
            Return _items
        End Get
        Set(value As String())
            _items = value
            Invalidate()
        End Set
    End Property

    Public Property AccentColor As Color
        Get
            Return _accent
        End Get
        Set(value As Color)
            _accent = value
            Invalidate()
        End Set
    End Property

    Public ReadOnly Property SelectedText As String
        Get
            Return _items(_sel)
        End Get
    End Property

    Public Property SelectedIndex As Integer
        Get
            Return _sel
        End Get
        Set(value As Integer)
            If value = _sel OrElse value < 0 OrElse value >= _items.Length Then Return
            _sel = value
            Invalidate()
            RaiseEvent SelectedIndexChanged(Me, EventArgs.Empty)
        End Set
    End Property

    Protected Overrides Sub OnMouseDown(e As MouseEventArgs)
        MyBase.OnMouseDown(e)
        Me.Focus()
        SelectedIndex = Theme.Clamp(e.X * _items.Length \ Math.Max(1, Width), 0, _items.Length - 1)
    End Sub
    Protected Overrides Function IsInputKey(keyData As Keys) As Boolean
        Return keyData = Keys.Left OrElse keyData = Keys.Right OrElse MyBase.IsInputKey(keyData)
    End Function
    Protected Overrides Sub OnKeyDown(e As KeyEventArgs)
        MyBase.OnKeyDown(e)
        If e.KeyCode = Keys.Left Then SelectedIndex = _sel - 1
        If e.KeyCode = Keys.Right Then SelectedIndex = _sel + 1
    End Sub
    Protected Overrides Sub OnGotFocus(e As EventArgs)
        MyBase.OnGotFocus(e) : Invalidate()
    End Sub
    Protected Overrides Sub OnLostFocus(e As EventArgs)
        MyBase.OnLostFocus(e) : Invalidate()
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        Dim g As Graphics = e.Graphics
        Theme.Quality(g)
        g.Clear(ParentBack)
        Using path As GraphicsPath = Theme.Round(New Rectangle(0, 0, Width - 1, Height - 1), 10)
            Using b As New SolidBrush(Theme.Bg)
                g.FillPath(b, path)
            End Using
            Using p As New Pen(If(Me.Focused, Theme.Primary, Theme.Line))
                g.DrawPath(p, path)
            End Using
        End Using
        Dim n As Integer = _items.Length
        Dim w As Integer = (Width - 6) \ n
        For i As Integer = 0 To n - 1
            Dim r As New Rectangle(3 + i * w, 3, w, Height - 7)
            If i = _sel Then
                Using path As GraphicsPath = Theme.Round(r, 8)
                    Using b As New SolidBrush(_accent)
                        g.FillPath(b, path)
                    End Using
                End Using
            End If
            TextRenderer.DrawText(g, _items(i), Font, r, If(i = _sel, Color.White, Theme.Muted),
                TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter Or TextFormatFlags.NoPrefix)
        Next
    End Sub
End Class

' ───────────────────────── Toggle switch (replaces checkboxes) ─────────────────────────
Public Class ToggleSwitch
    Inherits PaintedControl

    Private _on As Boolean
    Public Event CheckedChanged As EventHandler

    Public Sub New()
        Me.Height = 28
        Me.Width = 140
        Me.TabStop = True
        Me.Cursor = Cursors.Hand
        Me.Font = Theme.Body
    End Sub

    Public Property [Checked] As Boolean
        Get
            Return _on
        End Get
        Set(value As Boolean)
            If _on = value Then Return
            _on = value
            Invalidate()
            RaiseEvent CheckedChanged(Me, EventArgs.Empty)
        End Set
    End Property

    Protected Overrides Sub OnTextChanged(e As EventArgs)
        MyBase.OnTextChanged(e)
        Me.Width = TextRenderer.MeasureText(Text, Font).Width + 54
        Invalidate()
    End Sub
    Protected Overrides Sub OnClick(e As EventArgs)
        MyBase.OnClick(e)
        Me.Focus()
        [Checked] = Not _on
    End Sub
    Protected Overrides Function IsInputKey(keyData As Keys) As Boolean
        Return keyData = Keys.Space OrElse MyBase.IsInputKey(keyData)
    End Function
    Protected Overrides Sub OnKeyDown(e As KeyEventArgs)
        MyBase.OnKeyDown(e)
        If e.KeyCode = Keys.Space Then [Checked] = Not _on
    End Sub
    Protected Overrides Sub OnGotFocus(e As EventArgs)
        MyBase.OnGotFocus(e) : Invalidate()
    End Sub
    Protected Overrides Sub OnLostFocus(e As EventArgs)
        MyBase.OnLostFocus(e) : Invalidate()
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        Dim g As Graphics = e.Graphics
        Theme.Quality(g)
        g.Clear(ParentBack)
        Dim track As New Rectangle(0, 4, 38, 20)
        Using path As GraphicsPath = Theme.Round(track, 10)
            Using b As New SolidBrush(If(_on, Theme.Primary, Theme.Line))
                g.FillPath(b, path)
            End Using
        End Using
        If Me.Focused Then
            Using ring As GraphicsPath = Theme.Round(Rectangle.Inflate(track, 2, 2), 12)
                Using p As New Pen(Theme.Primary, 2)
                    g.DrawPath(p, ring)
                End Using
            End Using
        End If
        Using b As New SolidBrush(Color.White)
            g.FillEllipse(b, If(_on, 20, 2), 6, 16, 16)
        End Using
        TextRenderer.DrawText(g, Text, Font, New Rectangle(48, 0, Math.Max(1, Width - 48), Height), Theme.Text,
            TextFormatFlags.VerticalCenter Or TextFormatFlags.NoPrefix)
    End Sub
End Class

' ───────────────────────── Searchable place picker ─────────────────────────
Public Class Place
    Public ReadOnly Name As String
    Public ReadOnly Coords As String

    Public Sub New(placeName As String, placeCoords As String)
        Me.Name = placeName
        Me.Coords = placeCoords
    End Sub

    Public Overrides Function ToString() As String
        Return Me.Name & "  " & ChrW(183) & "  " & Me.Coords
    End Function
End Class

Public Class PlaceCombo
    Inherits ThemedTextBox

    Public ReadOnly Places As New List(Of Place)()
    Private _selected As Place
    Private ReadOnly lb As New ListBox()
    Private ReadOnly dd As New ToolStripDropDown()
    Private ReadOnly host As ToolStripControlHost
    Private _suppress As Boolean

    Public Sub New()
        lb.BorderStyle = BorderStyle.None
        lb.DrawMode = DrawMode.OwnerDrawFixed
        lb.ItemHeight = 34
        lb.IntegralHeight = False
        lb.BackColor = Theme.Surface
        lb.TabStop = False

        dd.AutoClose = False
        dd.Padding = Padding.Empty
        dd.BackColor = Theme.Surface
        host = New ToolStripControlHost(lb)
        host.Margin = Padding.Empty
        host.Padding = Padding.Empty
        host.AutoSize = False
        dd.Items.Add(host)

        AddHandler lb.DrawItem, AddressOf DrawRow
        AddHandler lb.Click, AddressOf RowClick
        AddHandler Inner.Enter, AddressOf InnerEnter
        AddHandler Inner.TextChanged, AddressOf InnerChanged
        AddHandler Inner.Leave, AddressOf InnerLeave
        AddHandler Inner.KeyDown, AddressOf InnerKey
    End Sub

    Public ReadOnly Property Selected As Place
        Get
            Return _selected
        End Get
    End Property

    Public Sub SetPlace(p As Place)
        _suppress = True
        _selected = p
        If p Is Nothing Then Inner.Text = "" Else Inner.Text = p.ToString()
        _suppress = False
    End Sub

    Private Sub InnerEnter(sender As Object, e As EventArgs)
        Inner.SelectAll()
        OpenList()
    End Sub
    Private Sub InnerChanged(sender As Object, e As EventArgs)
        If Not _suppress AndAlso Inner.Focused Then OpenList()
    End Sub
    Private Sub InnerLeave(sender As Object, e As EventArgs)
        If Not lb.Focused Then dd.Close()
    End Sub
    Private Sub RowClick(sender As Object, e As EventArgs)
        PickCurrent()
    End Sub

    Private Sub OpenList()
        Dim key As String = Inner.Text.Split(ChrW(183))(0).Trim()
        Dim hits As New List(Of Place)()
        For Each p As Place In Places
            If p.Name.IndexOf(key, StringComparison.OrdinalIgnoreCase) >= 0 Then hits.Add(p)
            If hits.Count >= 50 Then Exit For
        Next
        lb.BeginUpdate()
        lb.Items.Clear()
        For Each p As Place In hits
            lb.Items.Add(p)
        Next
        lb.EndUpdate()
        If hits.Count = 0 Then
            dd.Close()
            Return
        End If
        lb.SelectedIndex = 0
        Dim sz As New Size(Width, Math.Min(hits.Count, 6) * lb.ItemHeight + 4)
        lb.Size = sz
        host.Size = sz
        If Not dd.Visible Then dd.Show(Me, New Point(0, Height + 4))
    End Sub

    Private Sub PickCurrent()
        If TypeOf lb.SelectedItem Is Place Then SetPlace(DirectCast(lb.SelectedItem, Place))
        dd.Close()
        Inner.Focus()
    End Sub

    Private Sub InnerKey(sender As Object, e As KeyEventArgs)
        If Not dd.Visible Then Return
        Select Case e.KeyCode
            Case Keys.Down
                lb.SelectedIndex = Math.Min(lb.Items.Count - 1, lb.SelectedIndex + 1)
                e.Handled = True : e.SuppressKeyPress = True
            Case Keys.Up
                lb.SelectedIndex = Math.Max(0, lb.SelectedIndex - 1)
                e.Handled = True : e.SuppressKeyPress = True
            Case Keys.Enter
                PickCurrent()
                e.Handled = True : e.SuppressKeyPress = True
            Case Keys.Escape
                dd.Close()
                e.Handled = True : e.SuppressKeyPress = True
        End Select
    End Sub

    Private Sub DrawRow(sender As Object, e As DrawItemEventArgs)
        If e.Index < 0 Then Return
        Dim p As Place = DirectCast(lb.Items(e.Index), Place)
        Dim isSel As Boolean = (e.State And DrawItemState.Selected) = DrawItemState.Selected
        Using b As New SolidBrush(If(isSel, Theme.PrimarySoft, Theme.Surface))
            e.Graphics.FillRectangle(b, e.Bounds)
        End Using
        Dim r As Rectangle = Rectangle.Inflate(e.Bounds, -12, 0)
        TextRenderer.DrawText(e.Graphics, p.Name, Theme.Semibold, r, Theme.Text,
            TextFormatFlags.Left Or TextFormatFlags.VerticalCenter)
        TextRenderer.DrawText(e.Graphics, p.Coords, Theme.Small, r, Theme.Muted,
            TextFormatFlags.Right Or TextFormatFlags.VerticalCenter)
    End Sub
End Class

' ───────────────────────── Sidebar navigation ─────────────────────────
Public Class NavButton
    Inherits PaintedControl

    Private _active As Boolean
    Private _hover As Boolean
    Public Property Glyph As String = ""
    Public Property Soon As Boolean

    Public Sub New()
        Me.Size = New Size(204, 40)
        Me.Cursor = Cursors.Hand
        Me.Font = Theme.Body
        Me.Margin = New Padding(0, 1, 0, 1)
    End Sub

    Public Property Active As Boolean
        Get
            Return _active
        End Get
        Set(value As Boolean)
            _active = value
            Invalidate()
        End Set
    End Property

    Protected Overrides Sub OnMouseEnter(e As EventArgs)
        _hover = True : Invalidate() : MyBase.OnMouseEnter(e)
    End Sub
    Protected Overrides Sub OnMouseLeave(e As EventArgs)
        _hover = False : Invalidate() : MyBase.OnMouseLeave(e)
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        Dim g As Graphics = e.Graphics
        Theme.Quality(g)
        g.Clear(Theme.Side)
        If _active OrElse (_hover AndAlso Not Soon) Then
            Using path As GraphicsPath = Theme.Round(New Rectangle(0, 0, Width - 1, Height - 1), 10)
                Using b As New SolidBrush(If(_active, Theme.Accent, Theme.SideHover))
                    g.FillPath(b, path)
                End Using
            End Using
        End If
        Dim fg As Color = Theme.SideText
        If _active Then
            fg = Theme.AccentInk
        ElseIf Soon Then
            fg = Color.FromArgb(110, Theme.SideText)
        End If
        TextRenderer.DrawText(g, Glyph, Theme.Symbol, New Rectangle(10, 0, 26, Height), fg,
            TextFormatFlags.VerticalCenter Or TextFormatFlags.HorizontalCenter)
        TextRenderer.DrawText(g, Text, If(_active, Theme.Semibold, Theme.Body), New Rectangle(42, 0, Width - 42, Height), fg,
            TextFormatFlags.VerticalCenter Or TextFormatFlags.EndEllipsis Or TextFormatFlags.NoPrefix)
    End Sub
End Class

Public Class Sidebar
    Inherits Panel

    Private ReadOnly flow As New FlowLayoutPanel()
    Private _current As NavButton
    Public Event ItemClicked(name As String)

    Public Sub New()
        Me.Width = 232
        Me.Dock = DockStyle.Left
        Me.BackColor = Theme.Side

        flow.Dock = DockStyle.Fill
        flow.FlowDirection = FlowDirection.TopDown
        flow.WrapContents = False
        flow.AutoScroll = True
        flow.BackColor = Theme.Side
        flow.Padding = New Padding(14, 0, 0, 0)

        Dim brand As New Label()
        brand.Text = ChrW(&H263E) & "  Niramal"
        brand.Dock = DockStyle.Top
        brand.Height = 72
        brand.ForeColor = Color.White
        brand.Font = New Font("Segoe UI Semibold", 16.0F)
        brand.TextAlign = ContentAlignment.MiddleLeft
        brand.Padding = New Padding(22, 0, 0, 0)

        Me.Controls.Add(flow)
        Me.Controls.Add(brand)
    End Sub

    Public Sub Group(title As String)
        Dim l As New Label()
        l.Text = title
        l.AutoSize = False
        l.Size = New Size(204, 30)
        l.ForeColor = Color.FromArgb(130, Theme.SideText)
        l.Font = Theme.Small
        l.TextAlign = ContentAlignment.BottomLeft
        l.Padding = New Padding(10, 0, 0, 2)
        l.Margin = New Padding(0, 8, 0, 0)
        flow.Controls.Add(l)
    End Sub

    Public Sub Item(text As String, glyph As String, Optional active As Boolean = False, Optional soon As Boolean = False)
        Dim b As New NavButton()
        b.Text = text
        b.Glyph = glyph
        b.Active = active
        b.Soon = soon
        If active Then _current = b
        AddHandler b.Click, AddressOf NavClick
        flow.Controls.Add(b)
    End Sub

    Private Sub NavClick(sender As Object, e As EventArgs)
        Dim b As NavButton = DirectCast(sender, NavButton)
        If b.Soon Then Return
        If _current IsNot Nothing Then _current.Active = False
        b.Active = True
        _current = b
        RaiseEvent ItemClicked(b.Text)
    End Sub
End Class

' ───────────────────────── Toast ─────────────────────────
Public NotInheritable Class Toast
    Private Sub New()
    End Sub

    Public Shared Sub Show(host As Control, text As String, Optional isError As Boolean = False)
        Dim l As New Label()
        l.Text = text
        l.AutoSize = True
        l.Padding = New Padding(16, 10, 16, 10)
        l.Font = Theme.Body
        l.BackColor = If(isError, Theme.Error, Theme.Text)
        l.ForeColor = Color.White
        l.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        host.Controls.Add(l)
        l.Location = New Point(host.ClientSize.Width - l.PreferredSize.Width - 24, 20)
        l.BringToFront()

        Dim t As New System.Windows.Forms.Timer()
        t.Interval = 2200
        AddHandler t.Tick, Sub(s As Object, ev As EventArgs)
                               t.Stop()
                               t.Dispose()
                               host.Controls.Remove(l)
                               l.Dispose()
                           End Sub
        t.Start()
    End Sub
End Class
