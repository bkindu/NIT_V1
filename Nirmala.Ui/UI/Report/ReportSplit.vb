Imports System
Imports System.Drawing
Imports System.Windows.Forms

''' <summary>Two columns (equal by default). Below 1100 px the right block moves under the left.</summary>
Public Class ReportSplit
    Inherits TableLayoutPanel

    Private ReadOnly _left As Control
    Private ReadOnly _right As Control
    Private ReadOnly _leftPercent As Single
    Private _stacked As Boolean

    Public Sub New(left As Control, right As Control)
        Me.New(left, right, 50.0F)
    End Sub

    ''' <summary>Left column takes <paramref name="leftPercent"/> of the width; the right column the rest.</summary>
    Public Sub New(left As Control, right As Control, leftPercent As Single)
        _leftPercent = Math.Max(10.0F, Math.Min(90.0F, leftPercent))
        _left = left
        _right = right
        AutoSize = True
        AutoSizeMode = AutoSizeMode.GrowAndShrink
        Dock = DockStyle.Top
        ColumnCount = 2
        RowCount = 1
        BackColor = Theme.Window
        ColumnStyles.Add(New ColumnStyle(SizeType.Percent, _leftPercent))
        ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F - _leftPercent))
        RowStyles.Add(New RowStyle(SizeType.AutoSize))
        If left IsNot Nothing Then
            left.Dock = DockStyle.Top
            left.Margin = New Padding(0, 0, 12, 0)
            Controls.Add(left, 0, 0)
        End If
        If right IsNot Nothing Then
            right.Dock = DockStyle.Top
            right.Margin = New Padding(12, 0, 0, 0)
            Controls.Add(right, 1, 0)
        End If
        AddHandler Resize, Sub() Fit()
    End Sub

    Private Sub Fit()
        Dim stack = Width > 0 AndAlso Width < 1100
        If stack = _stacked Then Return
        _stacked = stack
        SuspendLayout()
        If stack Then
            ColumnStyles(0) = New ColumnStyle(SizeType.Percent, 100)
            ColumnStyles(1) = New ColumnStyle(SizeType.Percent, 0)
            If RowStyles.Count < 2 Then RowStyles.Add(New RowStyle(SizeType.AutoSize))
            If _left IsNot Nothing Then SetColumnSpan(_left, 2)
            If _right IsNot Nothing Then
                SetColumnSpan(_right, 2)
                SetCellPosition(_right, New TableLayoutPanelCellPosition(0, 1))
                _right.Margin = New Padding(0, 12, 0, 0)
            End If
        Else
            ColumnStyles(0) = New ColumnStyle(SizeType.Percent, _leftPercent)
            ColumnStyles(1) = New ColumnStyle(SizeType.Percent, 100.0F - _leftPercent)
            If _left IsNot Nothing Then SetColumnSpan(_left, 1)
            If _right IsNot Nothing Then
                SetColumnSpan(_right, 1)
                SetCellPosition(_right, New TableLayoutPanelCellPosition(1, 0))
                _right.Margin = New Padding(12, 0, 0, 0)
            End If
        End If
        ResumeLayout()
    End Sub
End Class
