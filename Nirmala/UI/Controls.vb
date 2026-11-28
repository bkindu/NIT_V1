Imports System.Drawing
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
        brand.ForeColor = Theme.Text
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

' ───────────────────────── Page shell used by every form ─────────────────────────
Public NotInheritable Class PageShell
    Private Shared _fitting As Boolean

    Private Sub New()
    End Sub

    Public Shared Function Mount(host As Form, title As String, subtitle As String) As Panel
        host.BackColor = Theme.Bg
        host.KeyPreview = True
        host.MinimumSize = New Size(720, 480)
        If host.IsMdiChild Then
            host.FormBorderStyle = FormBorderStyle.None
            host.ControlBox = False
            host.WindowState = FormWindowState.Maximized
        End If

        Dim header As New Panel()
        header.Name = "PageHeader"
        header.Dock = DockStyle.None
        header.Height = 84
        header.BackColor = Theme.Bg
        Dim titleLbl As New Label()
        titleLbl.Name = "PageTitle"
        titleLbl.Text = title
        titleLbl.Font = Theme.Title
        titleLbl.ForeColor = Theme.Text
        titleLbl.AutoSize = True
        titleLbl.Location = New Point(24, 14)
        Dim subLbl As New Label()
        subLbl.Text = subtitle
        subLbl.Font = Theme.Body
        subLbl.ForeColor = Theme.Muted
        subLbl.AutoSize = True
        subLbl.Location = New Point(24, 48)
        header.Controls.Add(titleLbl)
        If subtitle <> "" Then
            header.Controls.Add(subLbl)
        Else
            titleLbl.Location = New Point(24, 24)
            header.Height = 72
        End If
        AddHandler header.Paint, Sub(s As Object, ev As PaintEventArgs)
                                      Dim lineY = titleLbl.Bottom + 6
                                      Using accent As New Pen(Theme.Primary, 3)
                                          ev.Graphics.DrawLine(accent, 24, lineY, 68, lineY)
                                      End Using
                                  End Sub

        Dim scroll As New Panel()
        scroll.Name = "PageScroll"
        scroll.Dock = DockStyle.None
        scroll.AutoScroll = True
        scroll.BackColor = Theme.Bg
        scroll.Padding = New Padding(24, 16, 24, 16)

        Dim stack As New Panel()
        stack.Name = "PageStack"
        stack.BackColor = Theme.Bg
        stack.Location = New Point(0, 0)
        scroll.Controls.Add(stack)

        Dim bar As New Panel()
        bar.Name = "PageActionBar"
        bar.Dock = DockStyle.None
        bar.Height = 76
        bar.BackColor = Theme.Bg
        bar.Padding = New Padding(24, 16, 24, 16)
        AddHandler bar.Paint, Sub(s As Object, ev As PaintEventArgs)
                                   Using pen As New Pen(Theme.Line, 1)
                                       ev.Graphics.DrawLine(pen, 0, 0, bar.Width, 0)
                                   End Using
                               End Sub

        host.Controls.Add(scroll)
        host.Controls.Add(header)
        host.Controls.Add(bar)
        Dim place =
            Sub()
                Dim topH = header.Height
                Dim botH = bar.Height
                header.SetBounds(0, 0, host.ClientSize.Width, topH)
                bar.SetBounds(0, Math.Max(topH, host.ClientSize.Height - botH), host.ClientSize.Width, botH)
                scroll.SetBounds(0, topH, host.ClientSize.Width, Math.Max(80, host.ClientSize.Height - topH - botH))
                header.BringToFront()
                bar.BringToFront()
                scroll.BringToFront()
                header.BringToFront()
                bar.BringToFront()
            End Sub
        AddHandler host.Resize, Sub(s As Object, ev As EventArgs) place()
        AddHandler scroll.Resize, Sub(s As Object, ev As EventArgs) Fit(stack)
        AddHandler host.Shown, Sub(s As Object, ev As EventArgs)
                                    If host.IsMdiChild Then host.WindowState = FormWindowState.Maximized
                                    place()
                                    Fit(stack)
                                End Sub
        place()
        Return stack
    End Function

    Public Shared Function CardGrid(caption As String) As TableLayoutPanel
        Dim card As New Card()
        card.Margin = New Padding(0, 0, 0, 16)
        card.Padding = New Padding(20, 16, 20, 16)
        card.BackColor = Theme.Surface
        Dim grid As New TableLayoutPanel()
        grid.AutoSize = True
        grid.AutoSizeMode = AutoSizeMode.GrowAndShrink
        grid.ColumnCount = 2
        grid.Dock = DockStyle.None
        grid.Margin = Padding.Empty
        grid.BackColor = Theme.Surface
        grid.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 140.0F))
        grid.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        If caption <> "" Then
            Dim cap As New Label()
            cap.Text = caption
            cap.Font = Theme.Section
            cap.ForeColor = Theme.Text
            cap.AutoSize = True
            cap.Margin = New Padding(0, 0, 0, 12)
            Dim row = NextRow(grid)
            grid.Controls.Add(cap, 0, row)
            grid.SetColumnSpan(cap, 2)
        End If
        card.Controls.Add(grid)
        Return grid
    End Function

    Public Shared Sub AddCard(stack As Control, grid As TableLayoutPanel)
        Dim card As Card = CType(grid.Parent, Card)
        card.AutoSize = False
        card.Dock = DockStyle.None
        stack.Controls.Add(card)
    End Sub

    Public Shared Function Split(host As Panel) As Panel
        Dim row As New Panel()
        row.Name = "PageSplit"
        row.BackColor = Theme.Bg
        Dim left As New Panel()
        left.Name = "PageLeft"
        left.BackColor = Theme.Bg
        Dim right As New Panel()
        right.Name = "PageRight"
        right.BackColor = Theme.Bg
        row.Controls.Add(left)
        row.Controls.Add(right)
        host.Controls.Add(row)
        Return row
    End Function

    Private Shared Function NextRow(grid As TableLayoutPanel) As Integer
        Dim row = grid.RowCount
        grid.RowCount = row + 1
        Dim style As New RowStyle(SizeType.AutoSize)
        If grid.RowStyles.Count > row Then
            grid.RowStyles(row) = style
        Else
            grid.RowStyles.Add(style)
        End If
        Return row
    End Function

    Public Shared Sub Field(grid As TableLayoutPanel, caption As Control, editor As Control)
        Dim row = NextRow(grid)
        caption.AutoSize = True
        caption.Margin = New Padding(0, 8, 16, 8)
        caption.ForeColor = Theme.Muted
        caption.Font = Theme.Body
        Dim capLabel = TryCast(caption, Label)
        If capLabel IsNot Nothing Then capLabel.TextAlign = ContentAlignment.MiddleLeft
        caption.Visible = editor.Visible
        AddHandler editor.VisibleChanged, Sub()
                                               caption.Visible = editor.Visible
                                               Refit(editor.FindForm())
                                           End Sub
        Prepare(editor)
        grid.Controls.Add(caption, 0, row)
        grid.Controls.Add(editor, 1, row)
    End Sub

    Public Shared Sub Span(grid As TableLayoutPanel, editor As Control)
        Dim row = NextRow(grid)
        Prepare(editor)
        grid.Controls.Add(editor, 0, row)
        grid.SetColumnSpan(editor, 2)
        AddHandler editor.VisibleChanged, Sub() Refit(editor.FindForm())
    End Sub

    Public Shared Sub Inline(grid As TableLayoutPanel, ParamArray editors() As Control)
        Dim flow As New FlowLayoutPanel()
        flow.AutoSize = True
        flow.AutoSizeMode = AutoSizeMode.GrowAndShrink
        flow.WrapContents = False
        flow.BackColor = Theme.Surface
        flow.Margin = New Padding(0, 6, 0, 6)
        flow.Dock = DockStyle.Top
        flow.Height = 40
        For Each editor In editors
            editor.Dock = DockStyle.None
            editor.Width = 148
            editor.Margin = New Padding(0, 0, 12, 0)
            Prepare(editor)
            flow.Controls.Add(editor)
            AddHandler editor.VisibleChanged, Sub()
                                                   Dim any = False
                                                   For Each item As Control In flow.Controls
                                                       If MarkedVisible(item) Then any = True
                                                   Next
                                                   flow.Visible = any
                                               End Sub
        Next
        Dim open = False
        For Each editor In editors
            If MarkedVisible(editor) Then open = True
        Next
        flow.Visible = open
        Span(grid, flow)
    End Sub

    Public Shared Sub Beside(grid As TableLayoutPanel, caption As Control, ParamArray editors() As Control)
        Dim flow As New FlowLayoutPanel()
        flow.AutoSize = True
        flow.AutoSizeMode = AutoSizeMode.GrowAndShrink
        flow.WrapContents = False
        flow.BackColor = Theme.Surface
        flow.Margin = New Padding(0, 2, 0, 2)
        flow.MinimumSize = New Size(80, 40)
        For Each editor In editors
            editor.Dock = DockStyle.None
            editor.Anchor = AnchorStyles.Left Or AnchorStyles.Top
            editor.Margin = New Padding(0, 2, 10, 2)
            StyleEditor(editor)
            Dim simple = TypeOf editor Is ComboBox AndAlso DirectCast(editor, ComboBox).DropDownStyle = ComboBoxStyle.Simple
            If TypeOf editor Is GroupBox Then
                editor.Height = 36
            ElseIf TypeOf editor Is Button OrElse TypeOf editor Is Label Then
            ElseIf simple Then
                If editor.Height < 40 Then editor.Height = 36
            Else
                editor.Height = 34
            End If
            flow.Controls.Add(editor)
        Next
        Dim sync =
            Sub()
                Dim any = False
                For Each item As Control In flow.Controls
                    If MarkedVisible(item) Then any = True
                Next
                If flow.Visible <> any Then flow.Visible = any
            End Sub
        For Each editor In editors
            AddHandler editor.VisibleChanged, Sub() sync()
        Next
        sync()
        Dim row = NextRow(grid)
        caption.AutoSize = True
        caption.Margin = New Padding(0, 10, 12, 8)
        caption.ForeColor = Theme.Muted
        caption.Font = Theme.Body
        Dim capLabel = TryCast(caption, Label)
        If capLabel IsNot Nothing Then capLabel.TextAlign = ContentAlignment.MiddleLeft
        caption.Visible = flow.Visible
        AddHandler flow.VisibleChanged, Sub()
                                             caption.Visible = MarkedVisible(flow)
                                             Refit(flow.FindForm())
                                         End Sub
        grid.Controls.Add(caption, 0, row)
        grid.Controls.Add(flow, 1, row)
    End Sub

    Public Shared Sub Reading(grid As TableLayoutPanel, box As RichTextBox)
        box.BorderStyle = BorderStyle.None
        box.BackColor = Theme.Surface
        box.Dock = DockStyle.Fill
        box.Margin = New Padding(0, 8, 0, 0)
        box.MinimumSize = New Size(200, 360)
        box.ScrollBars = RichTextBoxScrollBars.Both
        box.WordWrap = False
        Fill(grid, box)
    End Sub

    Public Shared Sub Fill(grid As TableLayoutPanel, box As Control)
        box.Dock = DockStyle.Fill
        box.Margin = New Padding(0, 8, 0, 0)
        If box.MinimumSize.Height < 360 Then box.MinimumSize = New Size(200, 360)
        Dim row = NextRow(grid)
        grid.RowStyles(row) = New RowStyle(SizeType.Percent, 100.0F)
        grid.Controls.Add(box, 0, row)
        grid.SetColumnSpan(box, 2)
        grid.Tag = box
    End Sub

    Private Shared Sub Prepare(editor As Control)
        StyleEditor(editor)
        editor.Margin = New Padding(0, 4, 0, 4)
        editor.Anchor = AnchorStyles.Left Or AnchorStyles.Right Or AnchorStyles.Top
        Dim simple = TypeOf editor Is ComboBox AndAlso DirectCast(editor, ComboBox).DropDownStyle = ComboBoxStyle.Simple
        Dim multi = TypeOf editor Is TextBox AndAlso DirectCast(editor, TextBox).Multiline
        If TypeOf editor Is RichTextBox Then
            editor.Dock = DockStyle.Fill
        ElseIf simple Then
            editor.Dock = DockStyle.Top
            editor.Height = 128
        ElseIf multi Then
            editor.Dock = DockStyle.Top
            If editor.Height < 72 Then editor.Height = 88
        ElseIf TypeOf editor Is ListBox Then
            editor.Dock = DockStyle.Top
            If editor.Height < 100 Then editor.Height = 140
        ElseIf TypeOf editor Is GroupBox Then
            editor.Dock = DockStyle.Top
            If editor.Height < 64 Then editor.Height = 64
            editor.BackColor = Theme.Surface
        Else
            editor.Dock = DockStyle.Top
            If editor.Height < 28 Then editor.Height = 32
        End If
    End Sub

    Private Shared Function PageOf(any As Control) As Panel
        Dim c As Control = any
        Do While c IsNot Nothing
            If c.Name = "PageStack" Then Return DirectCast(c, Panel)
            c = c.Parent
        Loop
        Dim form = any.FindForm()
        If form Is Nothing Then Return Nothing
        Dim found = form.Controls.Find("PageStack", True)
        If found.Length = 0 Then Return Nothing
        Return DirectCast(found(0), Panel)
    End Function

    Private Shared Sub StyleEditor(editor As Control)
        If TypeOf editor Is TextBoxBase Then
            Dim box = DirectCast(editor, TextBoxBase)
            box.BorderStyle = BorderStyle.FixedSingle
            box.BackColor = Theme.Input
            box.ForeColor = Theme.Text
            If Not TypeOf editor Is RichTextBox Then box.Font = Theme.Body
        ElseIf TypeOf editor Is ComboBox Then
            Dim combo = DirectCast(editor, ComboBox)
            combo.FlatStyle = FlatStyle.Flat
            combo.BackColor = Theme.Surface
            combo.ForeColor = Theme.Text
            combo.Font = Theme.Body
        ElseIf TypeOf editor Is ListBox Then
            editor.BackColor = Theme.Surface
            editor.ForeColor = Theme.Text
            editor.Font = Theme.Body
        End If
        If editor.Height < 28 AndAlso Not TypeOf editor Is RichTextBox Then editor.Height = 32
    End Sub

    Private Shared Sub Fit(stack As Panel)
        If stack Is Nothing OrElse stack.Parent Is Nothing Then Return
        If _fitting Then Return
        _fitting = True
        Try
            Dim scroll = stack.Parent
            Dim w = scroll.ClientSize.Width - scroll.Padding.Horizontal
            If w < 560 Then w = 560
            Dim y = 0
            Dim used = 0
            For Each c As Control In stack.Controls
                If c.Name = "PageSplit" Then
                    Dim h = LayoutSplit(DirectCast(c, Panel), w)
                    c.SetBounds(0, y, w, h)
                    y += h
                    used += h
                End If
            Next
            Dim cards As New List(Of Card)
            For Each c As Control In stack.Controls
                Dim card = TryCast(c, Card)
                If card IsNot Nothing Then cards.Add(card)
            Next
            Dim fill As Card = Nothing
            For Each card In cards
                If FillBox(card) IsNot Nothing Then
                    fill = card
                Else
                    SizeCard(card, w, 0)
                    If card.Visible AndAlso card.Height > 0 Then used += card.Height + 16
                End If
            Next
            If fill IsNot Nothing Then
                Dim room = scroll.ClientSize.Height - used - 8
                If room < 420 Then room = 420
                SizeCard(fill, w, room)
            End If
            For Each card In cards
                If Not card.Visible OrElse card.Height = 0 Then Continue For
                card.Location = New Point(0, y)
                y += card.Height + 16
            Next
            stack.Size = New Size(w, Math.Max(y, scroll.ClientSize.Height))
        Finally
            _fitting = False
        End Try
    End Sub

    Private Shared Function MarkedVisible(c As Control) As Boolean
        Dim getState = GetType(Control).GetMethod("GetState", Reflection.BindingFlags.Instance Or Reflection.BindingFlags.NonPublic)
        Return CBool(getState.Invoke(c, New Object() {2}))
    End Function

    Private Shared Function LayoutSplit(split As Panel, width As Integer) As Integer
        Dim left = DirectCast(split.Controls("PageLeft"), Panel)
        Dim right = DirectCast(split.Controls("PageRight"), Panel)
        Dim gap = 16
        Dim leftW = Math.Min(720, CInt(width * 0.6))
        If leftW > width - 260 Then leftW = Math.Max(420, width - 280)
        Dim rightW = Math.Max(220, width - leftW - gap)
        Dim lh = StackCards(left, leftW)
        Dim rh = StackCards(right, rightW)
        Dim h = Math.Max(lh, rh)
        If h < 8 Then h = 8
        left.SetBounds(0, 0, leftW, h)
        right.SetBounds(leftW + gap, 0, rightW, h)
        Return h
    End Function

    Private Shared Function StackCards(host As Panel, width As Integer) As Integer
        Dim y = 0
        For Each c As Control In host.Controls
            Dim card = TryCast(c, Card)
            If card Is Nothing Then Continue For
            SizeCard(card, width, 0)
            If card.Visible AndAlso card.Height > 0 Then
                card.Location = New Point(0, y)
                y += card.Height + 16
            End If
        Next
        Return y
    End Function

    Private Shared Function FillBox(card As Card) As Control
        For Each ch As Control In card.Controls
            Dim grid = TryCast(ch, TableLayoutPanel)
            If grid IsNot Nothing AndAlso TypeOf grid.Tag Is Control AndAlso grid.Controls.Contains(DirectCast(grid.Tag, Control)) Then
                Return DirectCast(grid.Tag, Control)
            End If
        Next
        Return Nothing
    End Function

    Private Shared Sub SizeCard(card As Card, width As Integer, room As Integer)
        card.Width = width
        Dim grid As TableLayoutPanel = Nothing
        For Each ch As Control In card.Controls
            grid = TryCast(ch, TableLayoutPanel)
            If grid IsNot Nothing Then Exit For
        Next
        If grid Is Nothing Then
            card.Height = 48
            Return
        End If
        Dim any = False
        For Each c As Control In grid.Controls
            If MarkedVisible(c) AndAlso c.Font IsNot Theme.Section Then any = True
        Next
        card.Visible = any
        If Not any Then
            card.Height = 0
            Return
        End If
        Dim inner = width - card.Padding.Horizontal
        If inner < 180 Then inner = 180
        grid.AutoSize = False
        grid.Location = New Point(card.Padding.Left, card.Padding.Top)
        grid.Width = inner
        Dim box = TryCast(grid.Tag, Control)
        If box IsNot Nothing AndAlso room > 0 Then
            Dim others = 0
            For Each c As Control In grid.Controls
                If Object.ReferenceEquals(c, box) Then Continue For
                others += Math.Max(c.Height, c.PreferredSize.Height) + c.Margin.Vertical
            Next
            Dim boxH = room - card.Padding.Vertical - others - 12
            If boxH < 360 Then boxH = 360
            box.MinimumSize = New Size(200, boxH)
            box.Width = Math.Max(200, inner - box.Margin.Horizontal)
            box.Height = boxH
            box.PerformLayout()
        End If
        grid.PerformLayout()
        Dim pref = grid.GetPreferredSize(New Size(inner, 0))
        Dim measured = MeasuredHeight(grid)
        Dim h = pref.Height
        If h < measured Then h = measured
        If box IsNot Nothing AndAlso room > 0 AndAlso h < room - card.Padding.Vertical Then h = room - card.Padding.Vertical
        grid.Height = h
        card.Height = h + card.Padding.Vertical
    End Sub

    Private Shared Function MeasuredHeight(grid As TableLayoutPanel) As Integer
        Dim h = 0
        For Each c As Control In grid.Controls
            If Not MarkedVisible(c) Then Continue For
            h += Math.Max(c.Height, 32) + c.Margin.Vertical
        Next
        Return h
    End Function

    Public Shared Sub Refit(host As Form)
        If host Is Nothing Then Return
        Dim found = host.Controls.Find("PageStack", True)
        If found.Length = 0 Then Return
        Fit(DirectCast(found(0), Panel))
    End Sub

    Public Shared Sub Buttons(host As Form, primary As Button, secondaries As Button(), Optional clusterOnRight As Boolean = False)
        Dim bar As Control = host.Controls("PageActionBar")
        If bar Is Nothing Then Return
        Dim left As New FlowLayoutPanel()
        left.Dock = DockStyle.Left
        left.AutoSize = True
        left.WrapContents = False
        left.BackColor = Theme.Bg
        Dim right As New FlowLayoutPanel()
        right.Dock = DockStyle.Right
        right.AutoSize = True
        right.WrapContents = False
        right.FlowDirection = FlowDirection.RightToLeft
        right.BackColor = Theme.Bg
        Dim i As Integer
        If primary IsNot Nothing Then
            PaintPrimary(primary)
            right.Controls.Add(primary)
            host.AcceptButton = primary
        End If
        If secondaries IsNot Nothing Then
            For i = 0 To secondaries.Length - 1
                PaintSecondary(secondaries(i))
                If clusterOnRight Then
                    right.Controls.Add(secondaries(i))
                Else
                    left.Controls.Add(secondaries(i))
                End If
            Next
        End If
        bar.Controls.Add(left)
        bar.Controls.Add(right)
    End Sub

    Public Shared Sub PaintPrimary(b As Button)
        b.FlatStyle = FlatStyle.Flat
        b.FlatAppearance.BorderSize = 0
        b.BackColor = Theme.Primary
        b.ForeColor = Color.White
        b.Font = Theme.Semibold
        b.AutoSize = True
        b.MinimumSize = New Size(120, 40)
        b.Padding = New Padding(16, 6, 16, 6)
        b.Margin = New Padding(8, 0, 0, 0)
        b.Cursor = Cursors.Hand
        RoundButton(b)
    End Sub

    Public Shared Sub PaintSecondary(b As Button)
        b.FlatStyle = FlatStyle.Flat
        b.FlatAppearance.BorderSize = 1
        b.FlatAppearance.BorderColor = Theme.Line
        b.BackColor = Theme.Surface
        b.ForeColor = Theme.Text
        b.Font = Theme.Semibold
        b.AutoSize = True
        b.MinimumSize = New Size(88, 40)
        b.Padding = New Padding(12, 6, 12, 6)
        b.Margin = New Padding(0, 0, 8, 0)
        b.Cursor = Cursors.Hand
        RoundButton(b)
    End Sub

    Public Shared Sub EachControl(root As Control, visit As Action(Of Control))
        For Each c As Control In root.Controls
            visit(c)
            If c.HasChildren Then EachControl(c, visit)
        Next
    End Sub

    Public Shared Sub StyleChoices(root As Control)
        EachControl(root, AddressOf StyleOneChoice)
    End Sub

    Private Shared Sub StyleOneChoice(c As Control)
        Dim radio = TryCast(c, RadioButton)
        If radio IsNot Nothing Then
            If radio.Appearance = Appearance.Button Then Return
            radio.FlatStyle = FlatStyle.Flat
            radio.FlatAppearance.BorderSize = 0
            radio.BackColor = If(radio.Parent Is Nothing, Theme.Surface, radio.Parent.BackColor)
            AddHandler radio.Paint, AddressOf PaintRadio
            Return
        End If
        Dim check = TryCast(c, CheckBox)
        If check Is Nothing Then Return
        check.FlatStyle = FlatStyle.Flat
        check.FlatAppearance.BorderSize = 0
        check.BackColor = If(check.Parent Is Nothing, Theme.Surface, check.Parent.BackColor)
        AddHandler check.Paint, AddressOf PaintCheck
    End Sub

    Private Shared Sub PaintRadio(sender As Object, e As PaintEventArgs)
        Dim box = DirectCast(sender, RadioButton)
        Dim g = e.Graphics
        Theme.Quality(g)
        Dim y = Math.Max(0, (box.Height - 16) \ 2)
        Using bg As New SolidBrush(box.BackColor)
            g.FillRectangle(bg, 0, 0, 20, box.Height)
        End Using
        Using pen As New Pen(If(box.Checked, Theme.Primary, Theme.Line), 1.6F)
            g.DrawEllipse(pen, 1, y, 14, 14)
        End Using
        If box.Checked Then
            Using fill As New SolidBrush(Theme.Primary)
                g.FillEllipse(fill, 4, y + 3, 8, 8)
            End Using
        End If
    End Sub

    Private Shared Sub PaintCheck(sender As Object, e As PaintEventArgs)
        Dim box = DirectCast(sender, CheckBox)
        Dim g = e.Graphics
        Theme.Quality(g)
        Dim y = Math.Max(0, (box.Height - 16) \ 2)
        Using bg As New SolidBrush(box.BackColor)
            g.FillRectangle(bg, 0, 0, 20, box.Height)
        End Using
        Dim rect As New Rectangle(1, y, 14, 14)
        If box.Checked Then
            Using fill As New SolidBrush(Theme.Primary)
                g.FillRectangle(fill, rect)
            End Using
            Using pen As New Pen(Color.White, 1.8F)
                g.DrawLines(pen, New Point() {New Point(4, y + 7), New Point(7, y + 11), New Point(12, y + 4)})
            End Using
        Else
            Using pen As New Pen(Theme.Line, 1.4F)
                g.DrawRectangle(pen, rect)
            End Using
        End If
    End Sub

    Private Shared Sub RoundButton(b As Button)
        Dim apply =
            Sub()
                Dim w = Math.Max(1, b.Width)
                Dim h = Math.Max(1, b.Height)
                b.Region = New Region(Theme.Round(New Rectangle(0, 0, w, h), 8))
            End Sub
        AddHandler b.Resize, Sub() apply()
        apply()
    End Sub

    Public Shared Sub PaintDanger(b As Button)
        PaintSecondary(b)
        b.ForeColor = Theme.Error
        b.FlatAppearance.BorderColor = Theme.Error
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
