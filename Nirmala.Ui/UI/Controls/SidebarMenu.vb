Imports System.Drawing
Imports System.Windows.Forms

''' <summary>One row in <see cref="SidebarMenu"/>.</summary>
Public Class SideItem
    ''' <summary>Stable key used by navigation.</summary>
    Public Property Key As String = ""
    ''' <summary>Caption shown beside the icon.</summary>
    Public Property Text As String = ""
    ''' <summary>Segoe icon glyph.</summary>
    Public Property Glyph As String = ""
    ''' <summary>Disabled rows stay visible and do not raise a click.</summary>
    Public Property Enabled As Boolean = True
    ''' <summary>Tooltip, used for "Coming soon".</summary>
    Public Property ToolTipText As String = ""
End Class

''' <summary>Vertical menu. The active row uses the peach fill and a 3 px maroon bar. Collapsed shows icons only.</summary>
Public Class SidebarMenu
    Inherits Control

    Private Const ToggleIndex As Integer = -2

    Private ReadOnly _items As New List(Of SideItem)()
    Private ReadOnly _tips As New ToolTip()
    Private _header As String = ""
    Private _active As Integer = -1
    Private _hover As Integer = -1
    Private _collapsed As Boolean
    Private _tipShown As String = ""

    ''' <summary>Raised with the chosen row when an enabled item is clicked or confirmed with Enter.</summary>
    Public Event ItemChosen As EventHandler(Of SideItemEventArgs)

    ''' <summary>Raised after the menu is collapsed or expanded.</summary>
    Public Event CollapsedChanged As EventHandler

    ''' <summary>Creates an empty menu.</summary>
    Public Sub New()
        SetStyle(ControlStyles.AllPaintingInWmPaint Or ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw Or ControlStyles.UserPaint Or ControlStyles.Selectable, True)
        BackColor = Theme.Sidebar
        Width = Theme.SidebarMinWidth
        TabStop = True
        Font = Theme.Body
        AccessibleName = "Side menu"
    End Sub

    ''' <summary>Small label above the first item. Empty hides it. The Data Entry screen uses "CHOICE".</summary>
    Public Property HeaderText As String
        Get
            Return _header
        End Get
        Set(value As String)
            _header = If(value, "")
            Invalidate()
        End Set
    End Property

    ''' <summary>Icon-only rail when True; icon and label when False.</summary>
    Public Property Collapsed As Boolean
        Get
            Return _collapsed
        End Get
        Set(value As Boolean)
            If value = _collapsed Then Return
            _collapsed = value
            Width = ExpectedWidth()
            _tips.SetToolTip(Me, "")
            _tipShown = ""
            Invalidate()
            RaiseEvent CollapsedChanged(Me, EventArgs.Empty)
        End Set
    End Property

    ''' <summary>Width for the current state at this control's DPI.</summary>
    Public Function ExpectedWidth() As Integer
        Return Theme.Px(Me, If(_collapsed, Theme.SidebarCollapsedWidth, Theme.SidebarMinWidth))
    End Function

    ''' <summary>Rows, in visual order.</summary>
    Public ReadOnly Property Items As IList(Of SideItem)
        Get
            Return _items
        End Get
    End Property

    ''' <summary>Index of the highlighted row.</summary>
    Public Property ActiveIndex As Integer
        Get
            Return _active
        End Get
        Set(value As Integer)
            _active = value
            Invalidate()
        End Set
    End Property

    ''' <summary>Replaces the rows and selects the first enabled item.</summary>
    Public Sub SetItems(values As IEnumerable(Of SideItem))
        _items.Clear()
        If values IsNot Nothing Then _items.AddRange(values)
        _active = -1
        Dim i As Integer
        For i = 0 To _items.Count - 1
            If _items(i).Enabled Then
                _active = i
                Exit For
            End If
        Next
        Invalidate()
    End Sub

    ''' <summary>Highlights the row with this key.</summary>
    Public Sub Activate(key As String)
        Dim i As Integer
        For i = 0 To _items.Count - 1
            If String.Equals(_items(i).Key, key, StringComparison.OrdinalIgnoreCase) Then
                _active = i
                Invalidate()
                Return
            End If
        Next
    End Sub

    ''' <inheritdoc />
    Protected Overrides Sub OnMouseMove(e As MouseEventArgs)
        Dim index = IndexAt(e.Y)
        If index <> _hover Then
            _hover = index
            ShowTip(TipFor(index))
            Invalidate()
        End If
        MyBase.OnMouseMove(e)
    End Sub

    ''' <inheritdoc />
    Protected Overrides Sub OnMouseLeave(e As EventArgs)
        _hover = -1
        ShowTip("")
        Invalidate()
        MyBase.OnMouseLeave(e)
    End Sub

    ''' <inheritdoc />
    Protected Overrides Sub OnMouseClick(e As MouseEventArgs)
        Dim index = IndexAt(e.Y)
        If index = ToggleIndex Then
            Collapsed = Not Collapsed
        Else
            Choose(index)
        End If
        MyBase.OnMouseClick(e)
    End Sub

    ''' <inheritdoc />
    Protected Overrides Sub OnKeyDown(e As KeyEventArgs)
        If e.KeyCode = Keys.Down Then
            MoveActive(1)
            e.Handled = True
        ElseIf e.KeyCode = Keys.Up Then
            MoveActive(-1)
            e.Handled = True
        ElseIf e.KeyCode = Keys.Enter Then
            Choose(_active)
            e.Handled = True
        End If
        MyBase.OnKeyDown(e)
    End Sub

    ''' <inheritdoc />
    Protected Overrides Sub OnDpiChangedAfterParent(e As EventArgs)
        Width = ExpectedWidth()
        MyBase.OnDpiChangedAfterParent(e)
    End Sub

    ''' <inheritdoc />
    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        Dim g = e.Graphics
        Theme.Quality(g)
        g.Clear(Theme.Sidebar)
        g.InterpolationMode = Drawing2D.InterpolationMode.HighQualityBicubic
        Dim y = DrawBrand(g)
        DrawToggle(g, y)
        y += RowHeight()
        If _header <> "" AndAlso Not _collapsed Then
            TextRenderer.DrawText(g, _header, Theme.Small, New Rectangle(Theme.Px(Me, 18), y, Width - Theme.Px(Me, 24), Theme.Px(Me, 22)), Theme.TextMuted, TextFormatFlags.Left Or TextFormatFlags.VerticalCenter Or TextFormatFlags.NoPrefix)
            y += Theme.Px(Me, 26)
        End If
        Dim rowH = RowHeight()
        Dim i As Integer
        For i = 0 To _items.Count - 1
            Dim row = RowBox(y)
            Dim item = _items(i)
            If i = _active AndAlso item.Enabled Then
                FillRow(g, row, Theme.ActiveFill)
                Using bar As New SolidBrush(Theme.Primary)
                    g.FillRectangle(bar, row.X, row.Y + Theme.Px(Me, 8), Theme.Px(Me, Theme.ActiveBarWidth), row.Height - Theme.Px(Me, 16))
                End Using
            ElseIf i = _hover AndAlso item.Enabled Then
                FillRow(g, row, Theme.HoverFill)
            End If
            Dim ink = If(item.Enabled, If(i = _active, Theme.Primary, Theme.BodyText), Theme.DisabledText)
            DrawRowContent(g, row, item.Glyph, item.Text, ink, i = _active)
            y += rowH
        Next
    End Sub

    Private Sub DrawToggle(g As Graphics, y As Integer)
        Dim row = RowBox(y)
        If _hover = ToggleIndex Then FillRow(g, row, Theme.HoverFill)
        DrawRowContent(g, row, Glyph.Menu, "Collapse menu", Theme.TextMuted, False)
    End Sub

    Private Sub DrawRowContent(g As Graphics, row As Rectangle, glyphText As String, text As String, ink As Color, strong As Boolean)
        If _collapsed Then
            Theme.DrawGlyph(g, glyphText, 12.0F, row, ink)
            Return
        End If
        Theme.DrawGlyph(g, glyphText, 12.0F, New Rectangle(row.X + Theme.Px(Me, 12), row.Y, Theme.Px(Me, 22), row.Height), ink)
        TextRenderer.DrawText(g, text, If(strong, Theme.BodyStrong, Font), New Rectangle(row.X + Theme.Px(Me, 40), row.Y, row.Width - Theme.Px(Me, 48), row.Height), ink, TextFormatFlags.VerticalCenter Or TextFormatFlags.Left Or TextFormatFlags.EndEllipsis Or TextFormatFlags.NoPrefix)
    End Sub

    Private Sub FillRow(g As Graphics, row As Rectangle, color As Color)
        Using path = Theme.Round(row, Theme.Px(Me, 8))
            Using brush As New SolidBrush(color)
                g.FillPath(brush, path)
            End Using
        End Using
    End Sub

    Private Function RowBox(y As Integer) As Rectangle
        Return New Rectangle(Theme.Px(Me, 8), y, Width - Theme.Px(Me, 16), RowHeight() - Theme.Px(Me, 4))
    End Function

    Private Function RowHeight() As Integer
        Return Theme.Px(Me, 40)
    End Function

    Private Function ToggleTop() As Integer
        Return BrandHeight()
    End Function

    Private Function HeaderOffset() As Integer
        Dim y = ToggleTop() + RowHeight()
        If _header <> "" AndAlso Not _collapsed Then y += Theme.Px(Me, 26)
        Return y
    End Function

    Private Function BrandHeight() As Integer
        If _collapsed Then Return Theme.Px(Me, 8)
        Return Theme.Px(Me, 10) + Theme.Px(Me, 118) + Theme.Px(Me, 14)
    End Function

    Private Function DrawBrand(g As Graphics) As Integer
        If _collapsed Then Return BrandHeight()
        Dim top = Theme.Px(Me, 10)
        Dim boxW = Width - Theme.Px(Me, 28)
        Dim boxH = Theme.Px(Me, 118)
        If BrandMark.Logo IsNot Nothing AndAlso boxW > 0 Then
            Dim scale = Math.Min(boxW / CSng(BrandMark.Logo.Width), boxH / CSng(BrandMark.Logo.Height))
            Dim drawW = CInt(BrandMark.Logo.Width * scale)
            Dim drawH = CInt(BrandMark.Logo.Height * scale)
            Dim x = (Width - drawW) \ 2
            g.DrawImage(BrandMark.Logo, New Rectangle(x, top, drawW, drawH))
        End If
        Using pen As New Pen(Theme.CardBorder, 1)
            g.DrawLine(pen, Theme.Px(Me, 16), top + boxH + Theme.Px(Me, 6), Width - Theme.Px(Me, 16), top + boxH + Theme.Px(Me, 6))
        End Using
        Return BrandHeight()
    End Function

    Private Function IndexAt(mouseY As Integer) As Integer
        Dim toggleY = ToggleTop()
        If mouseY >= toggleY AndAlso mouseY < toggleY + RowHeight() Then Return ToggleIndex
        Dim index = (mouseY - HeaderOffset()) \ RowHeight()
        If mouseY < HeaderOffset() OrElse index < 0 OrElse index >= _items.Count Then Return -1
        Return index
    End Function

    Private Function TipFor(index As Integer) As String
        If index = ToggleIndex Then Return If(_collapsed, "Expand side menu (Ctrl+B)", "Collapse side menu (Ctrl+B)")
        If index < 0 Then Return ""
        Dim item = _items(index)
        If Not item.Enabled AndAlso item.ToolTipText <> "" Then Return item.ToolTipText
        If _collapsed Then Return item.Text
        Return ""
    End Function

    Private Sub ShowTip(text As String)
        If text = _tipShown Then Return
        _tipShown = text
        _tips.SetToolTip(Me, text)
    End Sub

    Private Sub MoveActive(stepBy As Integer)
        If _items.Count = 0 Then Return
        Dim index = _active
        Dim guard As Integer
        Do
            index += stepBy
            If index < 0 Then index = _items.Count - 1
            If index >= _items.Count Then index = 0
            guard += 1
        Loop While Not _items(index).Enabled AndAlso guard <= _items.Count
        _active = index
        Invalidate()
    End Sub

    Private Sub Choose(index As Integer)
        If index < 0 OrElse index >= _items.Count Then Return
        If Not _items(index).Enabled Then Return
        _active = index
        Invalidate()
        RaiseEvent ItemChosen(Me, New SideItemEventArgs(_items(index)))
    End Sub
End Class

''' <summary>Carries the sidebar row that was chosen.</summary>
Public Class SideItemEventArgs
    Inherits EventArgs

    ''' <summary>Creates the event payload.</summary>
    Public Sub New(item As SideItem)
        Me.Item = item
    End Sub

    ''' <summary>The chosen row.</summary>
    Public ReadOnly Property Item As SideItem
End Class
