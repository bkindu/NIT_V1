Imports System.Drawing
Imports System.Windows.Forms

''' <summary>Single-choice pill. The selected segment is filled blue. Used for AM/PM and Hindi/Pbi/Eng.</summary>
Public Class SegmentedToggle
    Inherits Control

    Private ReadOnly _items As New List(Of String)()
    Private _index As Integer

    ''' <summary>Raised when the selected segment changes.</summary>
    Public Event SelectedIndexChanged As EventHandler

    ''' <summary>Creates an empty toggle.</summary>
    Public Sub New()
        SetStyle(ControlStyles.AllPaintingInWmPaint Or ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw Or ControlStyles.UserPaint, True)
        Height = Theme.InputHeight
        Width = 160
        Cursor = Cursors.Hand
        Font = Theme.BodyStrong
        BackColor = Theme.Card
    End Sub

    ''' <summary>Segment captions.</summary>
    Public ReadOnly Property Items As IList(Of String)
        Get
            Return _items
        End Get
    End Property

    ''' <summary>Selected segment, starting at 0.</summary>
    Public Property SelectedIndex As Integer
        Get
            Return _index
        End Get
        Set(value As Integer)
            If _items.Count = 0 Then
                _index = 0
                Return
            End If
            Dim nextIndex = Math.Max(0, Math.Min(value, _items.Count - 1))
            If nextIndex = _index Then Return
            _index = nextIndex
            Invalidate()
            RaiseEvent SelectedIndexChanged(Me, EventArgs.Empty)
        End Set
    End Property

    ''' <summary>Caption of the selected segment.</summary>
    Public ReadOnly Property SelectedText As String
        Get
            If _index < 0 OrElse _index >= _items.Count Then Return ""
            Return _items(_index)
        End Get
    End Property

    ''' <summary>Replaces the segments and selects the first.</summary>
    Public Sub SetItems(values As IEnumerable(Of String))
        _items.Clear()
        If values IsNot Nothing Then _items.AddRange(values)
        _index = 0
        Invalidate()
    End Sub

    ''' <inheritdoc />
    Protected Overrides Sub OnMouseDown(e As MouseEventArgs)
        MyBase.OnMouseDown(e)
        If _items.Count = 0 Then Return
        Dim width = ClientSize.Width \ _items.Count
        If width <= 0 Then Return
        SelectedIndex = Math.Min(_items.Count - 1, e.X \ width)
    End Sub

    ''' <inheritdoc />
    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        Dim g = e.Graphics
        Theme.Quality(g)
        Dim parentColor = If(Parent Is Nothing, Theme.Window, Parent.BackColor)
        g.Clear(parentColor)
        If _items.Count = 0 Then Return
        Dim radius = Theme.Px(Me, Theme.RadiusControl)
        Dim outer As New Rectangle(0, 0, Width - 1, Height - 1)
        Using path = Theme.Round(outer, radius)
            Using brush As New SolidBrush(Theme.HoverFill)
                g.FillPath(brush, path)
            End Using
            Region = New Region(path)
        End Using
        Dim segW = outer.Width / CSng(_items.Count)
        Dim i As Integer
        For i = 0 To _items.Count - 1
            Dim seg As New Rectangle(CInt(i * segW) + 2, 2, Math.Max(1, CInt(segW) - 4), outer.Height - 4)
            Dim selected = (i = _index)
            If selected Then
                Using segPath = Theme.Round(seg, Math.Max(4, radius - 2))
                    Using brush As New SolidBrush(Theme.Primary)
                        g.FillPath(brush, segPath)
                    End Using
                End Using
            End If
            TextRenderer.DrawText(g, _items(i), Font, seg, If(selected, Theme.White, Theme.TextMuted), TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter Or TextFormatFlags.NoPrefix)
        Next
    End Sub
End Class
