Imports System.Drawing
Imports System.Windows.Forms

''' <summary>Dashboard title, subtitle, and the three page actions.</summary>
Public Class DashboardPageHeader
    Inherits TableLayoutPanel

    ''' <summary>Raised when Back to Entry is clicked.</summary>
    Public Event BackRequested As EventHandler

    ''' <summary>Raised when Export PDF is clicked. The existing print form does the work.</summary>
    Public Event ExportRequested As EventHandler

    ''' <summary>Raised when Print is clicked.</summary>
    Public Event PrintClicked As EventHandler

    ''' <summary>Creates the header. Print and Export stay disabled until a stored report exists.</summary>
    Public Sub New(title As String, subtitle As String, canPrint As Boolean)
        Dock = DockStyle.Top
        Height = 72
        ColumnCount = 2
        RowCount = 1
        BackColor = Theme.Window
        ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        Dim titles As New Panel With {.Dock = DockStyle.Fill, .BackColor = Theme.Window}
        Dim heading As New Label With {.Text = title, .Font = Theme.PageTitle, .ForeColor = Theme.TextPrimary, .AutoSize = True, .Location = New Point(0, 4), .AccessibleName = title}
        Dim line As New Label With {.Text = subtitle, .Font = Theme.Subtitle, .ForeColor = Theme.TextMuted, .AutoSize = True, .Location = New Point(2, 40), .AccessibleName = subtitle}
        titles.Controls.Add(heading)
        titles.Controls.Add(line)
        Dim tools As New FlowLayoutPanel With {.AutoSize = True, .WrapContents = False, .FlowDirection = FlowDirection.LeftToRight, .BackColor = Theme.Window, .Anchor = AnchorStyles.Right Or AnchorStyles.Top, .Margin = New Padding(0, 12, 0, 0)}
        tools.Controls.Add(Action("Back to Entry", ButtonRole.Secondary, True, AddressOf RaiseBack))
        tools.Controls.Add(Action("Export PDF", ButtonRole.Secondary, canPrint, AddressOf RaiseExport))
        tools.Controls.Add(Action("Print", ButtonRole.Primary, canPrint, AddressOf RaisePrint))
        Controls.Add(titles, 0, 0)
        Controls.Add(tools, 1, 0)
    End Sub

    Private Function Action(caption As String, role As ButtonRole, enabled As Boolean, handler As EventHandler) As ModernButton
        Dim button As New ModernButton With {.Text = caption, .Role = role, .AutoSize = False, .Width = If(caption.Length > 8, 140, 96), .Height = 36, .Margin = New Padding(8, 0, 0, 0), .Enabled = enabled, .AccessibleName = caption}
        If Not enabled Then button.AccessibleDescription = "No stored report yet"
        AddHandler button.Click, handler
        Return button
    End Function

    Private Sub RaiseBack(sender As Object, e As EventArgs)
        RaiseEvent BackRequested(Me, EventArgs.Empty)
    End Sub

    Private Sub RaiseExport(sender As Object, e As EventArgs)
        RaiseEvent ExportRequested(Me, EventArgs.Empty)
    End Sub

    Private Sub RaisePrint(sender As Object, e As EventArgs)
        RaiseEvent PrintClicked(Me, EventArgs.Empty)
    End Sub
End Class
