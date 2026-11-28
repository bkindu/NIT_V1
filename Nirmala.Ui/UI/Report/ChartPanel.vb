Imports System
Imports System.Collections.Generic
Imports System.Drawing
Imports System.Windows.Forms

''' <summary>One chart, a pair, or rows of two. The count comes from the data.</summary>
Public Class ChartPanel
    Inherits TableLayoutPanel

    Public Sub New()
        AutoSize = True
        AutoSizeMode = AutoSizeMode.GrowAndShrink
        Dock = DockStyle.Top
        BackColor = Theme.Window
        Margin = Padding.Empty
    End Sub

    Public Sub ShowCharts(charts As IList(Of NorthIndianChart))
        Controls.Clear()
        ColumnStyles.Clear()
        RowStyles.Clear()
        Dim count = If(charts Is Nothing, 0, charts.Count)
        If count = 0 Then Return
        Dim columns = If(count = 1, 1, 2)
        ColumnCount = columns
        Dim index = 0
        While index < columns
            ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F / columns))
            index += 1
        End While
        index = 0
        While index < count
            Dim row = index \ columns
            Dim column = index Mod columns
            If RowStyles.Count <= row Then
                RowCount = row + 1
                RowStyles.Add(New RowStyle(SizeType.AutoSize))
            End If
            charts(index).Margin = New Padding(8)
            Controls.Add(charts(index), column, row)
            index += 1
        End While
    End Sub
End Class
