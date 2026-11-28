Imports System.Collections.Generic
Imports System.Drawing
Imports System.Windows.Forms

''' <summary>One letter or number tile.</summary>
Public Class ReportToken
    Public Property Letter As String = ""
    Public Property Number As String = ""
    Public Property Vowel As Boolean
End Class

''' <summary>Coloured letter tiles for a name. The number sits under the letter.</summary>
Public Class TokenRow
    Inherits FlowLayoutPanel

    Public Sub New()
        AutoSize = True
        AutoSizeMode = AutoSizeMode.GrowAndShrink
        Dock = DockStyle.Top
        WrapContents = True
        BackColor = Theme.Window
        Margin = Padding.Empty
    End Sub

    Public Sub SetTokens(tokens As IList(Of ReportToken))
        Controls.Clear()
        If tokens Is Nothing Then Return
        Dim token As ReportToken
        For Each token In tokens
            Controls.Add(Tile(token))
        Next
    End Sub

    Private Function Tile(token As ReportToken) As Control
        Dim host As New TableLayoutPanel With {
            .Width = Theme.Px(Me, 52),
            .Height = Theme.Px(Me, 68),
            .Margin = New Padding(0, 0, Theme.Px(Me, 8), Theme.Px(Me, 8)),
            .BackColor = If(token.Vowel, Theme.VowelTile, Theme.ActiveFill),
            .ColumnCount = 1,
            .RowCount = 3,
            .Padding = New Padding(0, Theme.Px(Me, 4), 0, Theme.Px(Me, 2))
        }
        host.RowStyles.Add(New RowStyle(SizeType.Percent, 42))
        host.RowStyles.Add(New RowStyle(SizeType.Percent, 32))
        host.RowStyles.Add(New RowStyle(SizeType.Percent, 26))
        Dim parsed = 0
        Dim numberInk = Theme.TextMuted
        If Integer.TryParse(token.Number, parsed) AndAlso parsed >= 1 AndAlso parsed <= 9 Then numberInk = Theme.NumberColor(parsed)
        host.Controls.Add(New Label With {.Text = token.Letter, .Dock = DockStyle.Fill, .TextAlign = ContentAlignment.BottomCenter, .Font = Theme.BodyStrong, .ForeColor = Theme.BodyText, .Margin = Padding.Empty}, 0, 0)
        host.Controls.Add(New Label With {.Text = token.Number, .Dock = DockStyle.Fill, .TextAlign = ContentAlignment.MiddleCenter, .Font = Theme.ReportLabel, .ForeColor = numberInk, .Margin = Padding.Empty}, 0, 1)
        host.Controls.Add(New Label With {.Text = If(token.Vowel, "V", "C"), .Dock = DockStyle.Fill, .TextAlign = ContentAlignment.TopCenter, .Font = Theme.Small, .ForeColor = Theme.TextMuted, .Margin = Padding.Empty}, 0, 2)
        host.AccessibleName = token.Letter & " " & token.Number
        Return host
    End Function
End Class
