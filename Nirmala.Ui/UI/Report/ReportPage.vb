Imports System.Drawing
Imports System.Windows.Forms

''' <summary>Scrollable report sheet. The shell header and sidebar stay outside this control.</summary>
Public Class ReportPage
    Inherits UserControl

    Private ReadOnly _scroll As New Panel()
    Private ReadOnly _sheet As New TableLayoutPanel()
    Private _row As Integer

    Public Sub New()
        Dock = DockStyle.Fill
        BackColor = Theme.Window
        _scroll.Dock = DockStyle.Fill
        _scroll.AutoScroll = True
        _scroll.HorizontalScroll.Enabled = False
        _scroll.BackColor = Theme.Window
        _sheet.AutoSize = True
        _sheet.AutoSizeMode = AutoSizeMode.GrowAndShrink
        _sheet.ColumnCount = 1
        _sheet.Dock = DockStyle.Top
        _sheet.BackColor = Theme.Window
        _sheet.Padding = New Padding(Theme.PagePadding, 8, Theme.PagePadding, Theme.PagePadding)
        _sheet.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        _scroll.Controls.Add(_sheet)
        Controls.Add(_scroll)
        AddHandler _scroll.Resize, Sub() FitWidth()
    End Sub

    ''' <summary>The cream sheet. Print uses this same stack.</summary>
    Public ReadOnly Property Sheet As Control
        Get
            Return _sheet
        End Get
    End Property

    ''' <summary>Places the title block first.</summary>
    Public Sub SetHeader(header As Control)
        Add(header)
    End Sub

    ''' <summary>Adds one full-width block under the previous one.</summary>
    Public Sub Add(block As Control)
        If block Is Nothing Then Return
        block.Dock = DockStyle.Top
        block.Margin = New Padding(0, 0, 0, 16)
        _sheet.RowCount = _row + 1
        _sheet.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        _sheet.Controls.Add(block, 0, _row)
        _row += 1
        FitWidth()
    End Sub

    Private Sub FitWidth()
        ' Dock Top already uses the scroll width. This only keeps the sideways scrollbar off.
        ' Theme.ReportMaxWidth is not applied here. Do not set a smaller MaximumSize on _sheet.
        _scroll.HorizontalScroll.Enabled = False
        _scroll.HorizontalScroll.Visible = False
    End Sub
End Class
