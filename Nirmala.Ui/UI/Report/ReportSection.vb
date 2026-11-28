Imports System
Imports System.Drawing
Imports System.Windows.Forms

''' <summary>Section title, a hairline rule, then one content block. Height follows the content.</summary>
Public Class ReportSection
    Inherits TableLayoutPanel

    Private ReadOnly _title As New Label()
    Private ReadOnly _note As New Label()
    Private ReadOnly _rule As New Panel()
    Private _body As Control

    Public Sub New(title As String)
        AutoSize = True
        AutoSizeMode = AutoSizeMode.GrowAndShrink
        Dock = DockStyle.Top
        ColumnCount = 2
        RowCount = 3
        BackColor = Theme.Window
        Margin = New Padding(0, 4, 0, 8)
        ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        RowStyles.Add(New RowStyle(SizeType.AutoSize))
        RowStyles.Add(New RowStyle(SizeType.Absolute, 9))
        RowStyles.Add(New RowStyle(SizeType.AutoSize))
        _title.AutoSize = True
        _title.Font = Theme.SectionTitle
        _title.ForeColor = Theme.TextPrimary
        _title.Margin = New Padding(0)
        _title.Text = If(title, "")
        _title.AccessibleName = _title.Text
        _note.AutoSize = True
        _note.Font = Theme.ReportLabel
        _note.ForeColor = Theme.TextMuted
        _note.Margin = New Padding(16, 8, 0, 0)
        _note.Anchor = AnchorStyles.Right Or AnchorStyles.Bottom
        _rule.Height = 1
        _rule.Dock = DockStyle.Top
        _rule.BackColor = Theme.CardBorder
        _rule.Margin = New Padding(0, 4, 0, 4)
        Controls.Add(_title, 0, 0)
        Controls.Add(_note, 1, 0)
        Controls.Add(_rule, 0, 1)
        SetColumnSpan(_rule, 2)
    End Sub

    ''' <summary>Muted text on the title row, to the right of the title.</summary>
    Public Property Note As String
        Get
            Return _note.Text
        End Get
        Set(value As String)
            _note.Text = If(value, "")
        End Set
    End Property

    Public Property TitleText As String
        Get
            Return _title.Text
        End Get
        Set(value As String)
            _title.Text = If(value, "")
            _title.AccessibleName = _title.Text
        End Set
    End Property

    ''' <summary>Replaces the content under the rule.</summary>
    Public Sub SetBody(child As Control)
        If child Is Nothing OrElse child Is _body Then Return
        If _body IsNot Nothing Then
            Controls.Remove(_body)
            _body.Dispose()
        End If
        _body = child
        child.Dock = DockStyle.Top
        child.Margin = New Padding(0, 4, 0, 0)
        Controls.Add(child, 0, 2)
        SetColumnSpan(child, 2)
    End Sub
End Class
