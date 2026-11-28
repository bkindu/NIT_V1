Imports System
Imports System.Collections.Generic
Imports System.Drawing
Imports System.Windows.Forms

''' <summary>Label and value rows. Maroon labels are for kundli particulars. Panchang uses plain labels.</summary>
Public Class KeyValueTable
    Inherits TableLayoutPanel

    Public Property MaroonLabels As Boolean

    Public Sub New()
        ColumnCount = 2
        AutoSize = True
        AutoSizeMode = AutoSizeMode.GrowAndShrink
        Dock = DockStyle.Top
        BackColor = Theme.Window
        Margin = Padding.Empty
        ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 46))
        ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 54))
    End Sub

    ''' <summary>Replaces every row. An empty value shows the shared missing phrase.</summary>
    Public Sub SetRows(rows As IList(Of KeyValuePair(Of String, String)))
        SuspendLayout()
        Controls.Clear()
        RowStyles.Clear()
        Dim count = If(rows Is Nothing, 0, rows.Count)
        RowCount = Math.Max(1, count)
        Dim rowHeight = Theme.Px(Me, 34)
        If count = 0 Then
            RowStyles.Add(New RowStyle(SizeType.Absolute, rowHeight))
            Controls.Add(ValueLabel(ReportText.Missing, True), 0, 0)
            SetColumnSpan(GetControlFromPosition(0, 0), 2)
            Height = rowHeight
            ResumeLayout()
            Return
        End If
        Dim index = 0
        Dim row As KeyValuePair(Of String, String)
        For Each row In rows
            RowStyles.Add(New RowStyle(SizeType.Absolute, rowHeight))
            Controls.Add(NameLabel(row.Key), 0, index)
            Controls.Add(ValueLabel(ReportText.Display(row.Value), ReportText.IsMissing(row.Value)), 1, index)
            index += 1
        Next
        Height = rowHeight * count
        ResumeLayout()
    End Sub

    ''' <summary>Two label/value pairs on each row. Empty values use the shared missing phrase.</summary>
    ''' <summary>
    ''' Screen: Horoscope board, Birth data aur Calendarical terms.
    ''' Control: KeyValueTable. Ek row mein do pairs: label 22%, value 28%, label 22%, value 28%. Jod 100.
    ''' Value kat raha ho to 28 badhao aur usi pair ka 22 utna kam karo.
    ''' </summary>
    Public Sub SetQuad(rows As IList(Of KeyValuePair(Of String, String)))
        MaroonLabels = True
        SuspendLayout()
        Controls.Clear()
        RowStyles.Clear()
        ColumnStyles.Clear()
        ColumnCount = 4
        ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 22))
        ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 28))
        ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 22))
        ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 28))
        Dim count = If(rows Is Nothing, 0, rows.Count)
        Dim visual = Math.Max(1, (count + 1) \ 2)
        RowCount = visual
        Dim rowHeight = Theme.Px(Me, 34)
        Dim index = 0
        While index < visual
            RowStyles.Add(New RowStyle(SizeType.Absolute, rowHeight))
            Dim left = index * 2
            If left < count Then
                Controls.Add(NameLabel(rows(left).Key), 0, index)
                Controls.Add(ValueLabel(ReportText.Display(rows(left).Value), ReportText.IsMissing(rows(left).Value)), 1, index)
            End If
            Dim right = left + 1
            If right < count Then
                Controls.Add(NameLabel(rows(right).Key), 2, index)
                Controls.Add(ValueLabel(ReportText.Display(rows(right).Value), ReportText.IsMissing(rows(right).Value)), 3, index)
            End If
            index += 1
        End While
        If count = 0 Then Controls.Add(ValueLabel(ReportText.Missing, True), 0, 0)
        Height = rowHeight * visual
        ResumeLayout()
    End Sub

    Private Function NameLabel(text As String) As Label
        Dim label As New Label With {
            .Text = text,
            .Dock = DockStyle.Fill,
            .TextAlign = ContentAlignment.MiddleLeft,
            .Margin = Padding.Empty,
            .Padding = New Padding(8, 0, 8, 0),
            .AccessibleName = text
        }
        If MaroonLabels Then
            label.BackColor = Theme.Primary
            label.ForeColor = Theme.White
            label.Font = Theme.BodyStrong
        Else
            label.BackColor = Theme.Window
            label.ForeColor = Theme.BodyText
            label.Font = Theme.Body
        End If
        Return label
    End Function

    Private Shared Function ValueLabel(text As String, missing As Boolean) As Label
        Return New Label With {
            .Text = text,
            .Dock = DockStyle.Fill,
            .Font = If(missing, Theme.ReportMissing, Theme.ReportValue),
            .ForeColor = If(missing, Theme.TextMuted, Theme.BodyText),
            .TextAlign = ContentAlignment.MiddleLeft,
            .Margin = Padding.Empty,
            .Padding = New Padding(8, 0, 0, 0),
            .AccessibleName = text
        }
    End Function
End Class
