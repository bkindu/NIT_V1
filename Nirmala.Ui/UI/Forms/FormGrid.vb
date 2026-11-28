Imports System.Drawing
Imports System.Windows.Forms

''' <summary>12-column field grid. A hidden control is skipped, so the next field moves up.</summary>
Public Class FormGrid
    Inherits TableLayoutPanel

    Private _column As Integer
    Private _row As Integer

    ''' <summary>Creates an empty 12-column grid that grows with its fields.</summary>
    Public Sub New()
        ColumnCount = 12
        AutoSize = True
        AutoSizeMode = AutoSizeMode.GrowAndShrink
        Dock = DockStyle.Top
        BackColor = Theme.Card
        Margin = Padding.Empty
        Padding = Padding.Empty
        Dim index As Integer
        For index = 0 To 11
            ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F / 12.0F))
        Next
    End Sub

    ''' <summary>Clears placed fields and starts again at the first cell.</summary>
    Public Sub ResetGrid()
        Controls.Clear()
        RowStyles.Clear()
        RowCount = 0
        _column = 0
        _row = 0
    End Sub

    ''' <summary>Places a field. Span 3 is a short field, 6 is half a row, 12 is the full row.</summary>
    Public Sub Place(field As Control, span As Integer)
        If field Is Nothing OrElse Not field.Visible Then Return
        If span < 1 Then span = 1
        If span > 12 Then span = 12
        If _column + span > 12 Then
            _column = 0
            _row += 1
        End If
        While RowStyles.Count <= _row
            RowCount = _row + 1
            RowStyles.Add(New RowStyle(SizeType.AutoSize))
        End While
        field.Dock = DockStyle.Fill
        field.Margin = New Padding(0, 0, Theme.Px(Me, 16), Theme.Px(Me, 16))
        Controls.Add(field, _column, _row)
        SetColumnSpan(field, span)
        _column += span
        If _column >= 12 Then
            _column = 0
            _row += 1
        End If
    End Sub

    ''' <summary>Row height follows each field, including fields that were hidden on another report.</summary>
    Public Overrides Function GetPreferredSize(proposedSize As Size) As Size
        Dim width = proposedSize.Width
        If width <= 0 Then width = Width
        If width <= 0 Then width = 640
        Dim rowHeight As New Dictionary(Of Integer, Integer)()
        Dim child As Control
        For Each child In Controls
            If Not child.Visible Then Continue For
            Dim pos = GetPositionFromControl(child)
            Dim span = Math.Max(1, GetColumnSpan(child))
            Dim childWidth = Math.Max(40, CInt(width * span / 12.0F) - child.Margin.Horizontal)
            Dim pref = child.GetPreferredSize(New Size(childWidth, 0))
            Dim height = Math.Max(pref.Height, child.MinimumSize.Height) + child.Margin.Vertical
            Dim current As Integer = 0
            rowHeight.TryGetValue(pos.Row, current)
            If height > current Then rowHeight(pos.Row) = height
        Next
        Dim total = Padding.Vertical
        Dim value As Integer
        For Each value In rowHeight.Values
            total += value
        Next
        Return New Size(width, total)
    End Function
End Class
