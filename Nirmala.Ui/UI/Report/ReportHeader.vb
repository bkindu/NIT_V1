Imports System.Drawing
Imports System.Windows.Forms

''' <summary>Page title, one subject line, and the action buttons. The two text rows do not share a cell.</summary>
Public Class ReportHeader
    Inherits TableLayoutPanel

    Private ReadOnly _title As New Label()
    Private ReadOnly _subject As New Label()
    Private ReadOnly _actions As New FlowLayoutPanel()
    Private ReadOnly _tips As New ToolTip()

    Public Sub New(title As String)
        AutoSize = True
        AutoSizeMode = AutoSizeMode.GrowAndShrink
        Dock = DockStyle.Top
        ColumnCount = 2
        RowCount = 2
        BackColor = Theme.Window
        Margin = New Padding(0, 0, 0, 8)
        ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        RowStyles.Add(New RowStyle(SizeType.AutoSize))
        RowStyles.Add(New RowStyle(SizeType.AutoSize))
        _title.Text = If(title, "")
        _title.Font = Theme.ReportTitle
        _title.ForeColor = Theme.TextPrimary
        _title.AutoSize = True
        _title.Margin = New Padding(0, 0, 16, 0)
        _title.AccessibleName = _title.Text
        _subject.AutoSize = True
        _subject.Font = Theme.Body
        _subject.ForeColor = Theme.TextMuted
        _subject.Margin = New Padding(0, 4, 0, 0)
        _actions.AutoSize = True
        _actions.AutoSizeMode = AutoSizeMode.GrowAndShrink
        _actions.FlowDirection = FlowDirection.LeftToRight
        _actions.WrapContents = False
        _actions.BackColor = Theme.Window
        _actions.Margin = New Padding(0, 8, 0, 0)
        _actions.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        Controls.Add(_title, 0, 0)
        Controls.Add(_actions, 1, 0)
        Controls.Add(_subject, 0, 1)
        SetRowSpan(_actions, 2)
    End Sub

    ''' <summary>One line under the title.</summary>
    Public Property Subject As String
        Get
            Return _subject.Text
        End Get
        Set(value As String)
            _subject.Text = If(value, "")
            _subject.AccessibleName = _subject.Text
        End Set
    End Property

    ''' <summary>Adds an action at the right of the title row.</summary>
    Public Sub AddButton(button As Button)
        If button Is Nothing Then Return
        button.Margin = New Padding(8, 0, 0, 0)
        button.Height = Theme.ButtonHeight
        _actions.Controls.Add(button)
    End Sub

    ''' <summary>Adds the standard Export PDF and Print buttons with consistent disabled tooltip.</summary>
    Public Sub AddPrintActions(canPrint As Boolean, onPrint As Action, Optional onPdf As Action = Nothing)
        Dim pdfAction = If(onPdf, onPrint)
        Dim pdfBtn As New ModernButton With {
            .Text = "Export PDF",
            .Role = ButtonRole.Secondary,
            .AutoSize = True,
            .MinimumSize = New Size(100, Theme.ButtonHeight),
            .Height = Theme.ButtonHeight,
            .Padding = New Padding(14, 0, 14, 0),
            .Enabled = canPrint
        }
        Dim printBtn As New ModernButton With {
            .Text = "Print",
            .Role = ButtonRole.Primary,
            .AutoSize = True,
            .MinimumSize = New Size(100, Theme.ButtonHeight),
            .Height = Theme.ButtonHeight,
            .Padding = New Padding(14, 0, 14, 0),
            .Enabled = canPrint
        }
        Dim tip = If(canPrint, "Open print preview", "Generate a report first")
        _tips.SetToolTip(pdfBtn, If(canPrint, "Export report to PDF", "Generate a report first"))
        _tips.SetToolTip(printBtn, tip)
        If pdfAction IsNot Nothing Then AddHandler pdfBtn.Click, Sub() pdfAction()
        If onPrint IsNot Nothing Then AddHandler printBtn.Click, Sub() onPrint()
        AddButton(pdfBtn)
        AddButton(printBtn)
    End Sub
End Class
