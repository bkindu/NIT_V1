Imports System.Collections.Generic
Imports System.Drawing
Imports System.Windows.Forms

''' <summary>Horizontal module buttons. Disabled rows stay visible and do not navigate.</summary>
Public Class ModuleNavigationBar
    Inherits Panel

    Private ReadOnly _flow As New FlowLayoutPanel()
    Private ReadOnly _buttons As New List(Of NavButton)()
    Private ReadOnly _tips As New ToolTip()

    ''' <summary>Raised when an enabled module is chosen.</summary>
    Public Event ItemChosen As EventHandler(Of SideItemEventArgs)

    ''' <summary>Creates an empty bar.</summary>
    Public Sub New()
        Height = 76
        BackColor = Theme.Window
        Padding = New Padding(8, 6, 8, 6)
        _flow.Dock = DockStyle.Fill
        _flow.WrapContents = False
        _flow.AutoScroll = True
        _flow.BackColor = Theme.Window
        _flow.FlowDirection = FlowDirection.LeftToRight
        Controls.Add(_flow)
    End Sub

    ''' <summary>Replaces the buttons.</summary>
    Public Sub SetItems(items As IReadOnlyList(Of SideItem))
        _flow.Controls.Clear()
        _buttons.Clear()
        If items Is Nothing Then Return
        Dim item As SideItem
        For Each item In items
            Dim button As New NavButton(item)
            _tips.SetToolTip(button, If(item.ToolTipText = "", item.Text, item.ToolTipText))
            AddHandler button.Click, Sub(sender As Object, e As EventArgs)
                                          Dim chosen = DirectCast(sender, NavButton)
                                          If Not chosen.Item.Enabled Then Return
                                          RaiseEvent ItemChosen(Me, New SideItemEventArgs(chosen.Item))
                                      End Sub
            AddHandler button.KeyDown, AddressOf MoveFocus
            _buttons.Add(button)
            _flow.Controls.Add(button)
        Next
    End Sub

    ''' <summary>Marks the module whose key matches. Disabled rows are never marked.</summary>
    Public Property ActiveKey As String
        Get
            Dim button As NavButton
            For Each button In _buttons
                If button.Selected Then Return button.Item.Key
            Next
            Return ""
        End Get
        Set(value As String)
            Dim button As NavButton
            For Each button In _buttons
                button.Selected = button.Item.Enabled AndAlso button.Item.Key = value
            Next
        End Set
    End Property

    Private Sub MoveFocus(sender As Object, e As KeyEventArgs)
        If e.KeyCode <> Keys.Left AndAlso e.KeyCode <> Keys.Right Then Return
        Dim index = _buttons.IndexOf(DirectCast(sender, NavButton))
        If index < 0 Then Return
        Dim stepBy = If(e.KeyCode = Keys.Right, 1, -1)
        Dim nextIndex = index + stepBy
        Do While nextIndex >= 0 AndAlso nextIndex < _buttons.Count
            If _buttons(nextIndex).Item.Enabled Then
                _buttons(nextIndex).Focus()
                e.Handled = True
                Return
            End If
            nextIndex += stepBy
        Loop
    End Sub

    Private NotInheritable Class NavButton
        Inherits Control

        Private _hover As Boolean
        Private _pressed As Boolean
        Private _selected As Boolean

        Public ReadOnly Item As SideItem

        Public Sub New(item As SideItem)
            Me.Item = item
            SetStyle(ControlStyles.AllPaintingInWmPaint Or ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw Or ControlStyles.UserPaint Or ControlStyles.Selectable, True)
            Width = 108
            Height = 62
            Margin = New Padding(0, 0, 6, 0)
            Cursor = If(item.Enabled, Cursors.Hand, Cursors.Default)
            Enabled = item.Enabled
            TabStop = item.Enabled
            AccessibleName = item.Text
        End Sub

        Public Property Selected As Boolean
            Get
                Return _selected
            End Get
            Set(value As Boolean)
                _selected = value
                Invalidate()
            End Set
        End Property

        Protected Overrides Sub OnMouseEnter(e As EventArgs)
            _hover = True
            Invalidate()
            MyBase.OnMouseEnter(e)
        End Sub

        Protected Overrides Sub OnMouseLeave(e As EventArgs)
            _hover = False
            _pressed = False
            Invalidate()
            MyBase.OnMouseLeave(e)
        End Sub

        Protected Overrides Sub OnMouseDown(e As MouseEventArgs)
            _pressed = True
            Invalidate()
            MyBase.OnMouseDown(e)
        End Sub

        Protected Overrides Sub OnMouseUp(e As MouseEventArgs)
            _pressed = False
            Invalidate()
            MyBase.OnMouseUp(e)
        End Sub

        Protected Overrides Sub OnKeyDown(e As KeyEventArgs)
            If Item.Enabled AndAlso (e.KeyCode = Keys.Enter OrElse e.KeyCode = Keys.Space) Then
                OnClick(EventArgs.Empty)
                e.Handled = True
            End If
            MyBase.OnKeyDown(e)
        End Sub

        Protected Overrides Sub OnPaint(e As PaintEventArgs)
            Dim g = e.Graphics
            Theme.Quality(g)
            g.Clear(Theme.Window)
            Dim fill = Theme.Card
            Dim ink = Theme.Primary
            Dim icon = Theme.Gold
            Dim border = Theme.CardBorder
            If Not Item.Enabled Then
                fill = Theme.MissingFill
                ink = Theme.DisabledText
                icon = Theme.DisabledText
                border = Theme.CardBorder
            ElseIf _selected Then
                fill = Theme.Primary
                ink = Theme.White
                icon = Theme.LightGold
                border = Theme.Primary
            ElseIf _pressed Then
                fill = Theme.ActiveFill
                border = Theme.LightGold
            ElseIf _hover OrElse Focused Then
                fill = Theme.Cream
                border = Theme.LightGold
            End If
            Dim rect As New Rectangle(0, 0, Width - 1, Height - 1)
            Using path = Theme.Round(rect, Theme.Px(Me, 8))
                Using brush As New SolidBrush(fill)
                    g.FillPath(brush, path)
                End Using
                Using pen As New Pen(border, If(_selected OrElse Focused, 2, 1))
                    g.DrawPath(pen, path)
                End Using
            End Using
            Theme.DrawGlyph(g, Item.Glyph, 14.0F, New Rectangle(0, 6, Width, 24), icon)
            TextRenderer.DrawText(g, Item.Text, Theme.Small, New Rectangle(4, 30, Width - 8, 28), ink, TextFormatFlags.HorizontalCenter Or TextFormatFlags.Top Or TextFormatFlags.WordBreak Or TextFormatFlags.EndEllipsis)
        End Sub
    End Class
End Class
