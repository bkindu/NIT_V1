Imports System.Drawing
Imports System.Windows.Forms

''' <summary>Numerology entry: name, nickname, and date of birth.</summary>
Public Class NumerologyEntryView
    Inherits UserControl
    Implements IPrintableView

    Private ReadOnly _name As New ModernTextBox()
    Private ReadOnly _nick As New ModernTextBox()
    Private ReadOnly _born As New ModernDatePicker()
    Private ReadOnly _special As New ModernCheckBox()
    Private ReadOnly _message As New Label()
    Private ReadOnly _print As New ModernButton()

    ''' <summary>Raised when Exit is clicked.</summary>
    Public Event ExitRequested As EventHandler

    ''' <summary>Raised when the name or date no longer matches the stored report.</summary>
    Public Event RecordChanged As EventHandler

    ''' <summary>Raised when Print should print this numerology report from Text Ganit.</summary>
    Public Event PrintRequested(kind As String)

    ''' <summary>Raised when OK should run numerology.</summary>
    Public Event RunRequested(request As RunRequest)

    ''' <summary>NUMEROLOGY when the stored report matches these inputs.</summary>
    Public ReadOnly Property ReportKind As String Implements IPrintableView.PrintableKind
        Get
            If ReportShelf.Ready("NUMEROLOGY", RecordKey()) Then Return "NUMEROLOGY"
            Return ""
        End Get
    End Property

    Public Function PreparePrintKind() As String Implements IPrintableView.PreparePrintKind
        Return ReportKind
    End Function

    ''' <summary>Creates the numerology entry sheet.</summary>
    Public Sub New()
        Dock = DockStyle.Fill
        BackColor = Theme.Window
        Font = Theme.Body
        Build()
        Dim session = ChartSession.Current
        _name.Text = If(session.Name = "", "Native", session.Name)
        _born.Text = If(session.BirthDate = "", FormDefaults.Today(), session.BirthDate)
        AddHandler _name.ValueChanged, AddressOf NoteChange
        AddHandler _nick.ValueChanged, AddressOf NoteChange
        AddHandler _born.ValueChanged, AddressOf NoteChange
        AddHandler _special.CheckedChanged, AddressOf NoteChange
        RefreshPrintState()
    End Sub

    Private Sub Build()
        Dim root As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 1, .RowCount = 3, .Padding = New Padding(20, 16, 20, 12), .BackColor = Theme.Window}
        root.RowStyles.Add(New RowStyle(SizeType.Absolute, 78))
        root.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
        root.RowStyles.Add(New RowStyle(SizeType.Absolute, 56))
        root.Controls.Add(Header(), 0, 0)
        root.Controls.Add(Body(), 0, 1)
        root.Controls.Add(Footer(), 0, 2)
        Controls.Add(root)
    End Sub

    Private Function Header() As Control
        Dim titles As New Panel With {.Dock = DockStyle.Fill, .BackColor = Theme.Window}
        Dim heading As New Label With {.Text = "Numerology", .Font = Theme.PageTitle, .ForeColor = Theme.TextPrimary, .AutoSize = True, .Location = New Point(0, 0)}
        Dim subtitle As New Label With {.Text = "Name and date of birth", .Font = Theme.Subtitle, .ForeColor = Theme.TextMuted, .AutoSize = True, .Location = New Point(220, 14)}
        titles.Controls.Add(heading)
        titles.Controls.Add(subtitle)
        Return titles
    End Function

    Private Function Body() As Control
        Dim card As New CardPanel()
        card.Dock = DockStyle.Top
        card.Height = 280
        card.Title = "Birth details"
        card.HeaderGlyph = Glyph.Contact
        Dim grid As New TableLayoutPanel With {.Dock = DockStyle.Top, .Height = 180, .ColumnCount = 2, .RowCount = 4, .BackColor = Theme.Card}
        grid.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 160))
        grid.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        AddRow(grid, 0, "Name", _name)
        _nick.Placeholder = "Nick name, if any"
        AddRow(grid, 1, "Nick name", _nick)
        AddRow(grid, 2, "Date of birth", _born)
        _special.Text = "Check Special No."
        _special.Dock = DockStyle.Left
        _special.Width = 220
        grid.Controls.Add(_special, 1, 3)
        _message.Dock = DockStyle.Top
        _message.Height = 28
        _message.ForeColor = Theme.Error
        _message.Font = Theme.Small
        card.Body.Controls.Add(_message)
        card.Body.Controls.Add(grid)
        Return card
    End Function

    Private Shared Sub AddRow(grid As TableLayoutPanel, row As Integer, caption As String, field As Control)
        grid.RowStyles.Add(New RowStyle(SizeType.Absolute, 44))
        Dim label As New Label With {.Text = caption, .Dock = DockStyle.Fill, .TextAlign = ContentAlignment.MiddleLeft, .ForeColor = Theme.TextMuted, .Font = Theme.Body}
        field.Dock = DockStyle.Fill
        field.Margin = New Padding(0, 4, 0, 4)
        grid.Controls.Add(label, 0, row)
        grid.Controls.Add(field, 1, row)
    End Sub

    Private Function Footer() As Control
        Dim bar As New Panel With {.Dock = DockStyle.Fill, .BackColor = Theme.Window}
        _print.Text = "Print"
        _print.Role = ButtonRole.Primary
        _print.Width = 110
        _print.Height = 38
        _print.Enabled = False
        _print.Location = New Point(0, 8)
        Dim ok As New ModernButton With {.Text = "OK", .Role = ButtonRole.Primary, .Width = 110, .Height = 38}
        Dim exitButton As New ModernButton With {.Text = "Exit", .Role = ButtonRole.Secondary, .Width = 100, .Height = 38}
        AddHandler _print.Click, Sub() RaiseEvent PrintRequested("NUMEROLOGY")
        AddHandler exitButton.Click, Sub() RaiseEvent ExitRequested(Me, EventArgs.Empty)
        AddHandler ok.Click, Sub() Submit()
        AddHandler bar.Resize, Sub()
                                    ok.Location = New Point(bar.Width - ok.Width, 8)
                                    exitButton.Location = New Point(ok.Left - exitButton.Width - 8, 8)
                                End Sub
        bar.Controls.Add(_print)
        bar.Controls.Add(ok)
        bar.Controls.Add(exitButton)
        Return bar
    End Function

    Private Sub NoteChange(sender As Object, e As EventArgs)
        RefreshPrintState()
        RaiseEvent RecordChanged(Me, EventArgs.Empty)
    End Sub

    ''' <summary>Enables Print only when these inputs match the stored numerology report.</summary>
    Public Sub RefreshPrintState()
        _print.Enabled = ReportKind <> ""
    End Sub

    Private Function RecordKey() As String
        Return ReportShelf.NumerologyKey(_name.Text, _born.Text, _nick.Text, _special.Checked)
    End Function

    Private Sub Submit()
        Dim reason = NumerologyCheck.Reject(_name.Text, _born.Text, _special.Checked)
        _name.ErrorText = ""
        _born.ErrorText = ""
        _message.Text = reason
        If reason <> "" Then Return
        ChartSession.Current.Name = _name.Text.Trim()
        ChartSession.Current.BirthDate = _born.Text.Trim()
        RaiseEvent RunRequested(New RunRequest With {
            .Kind = "NUMEROLOGY",
            .Name = _name.Text.Trim(),
            .Nick = _nick.Text.Trim(),
            .BirthDate = _born.Text.Trim(),
            .BirthTime = "07.47",
            .Morning = True,
            .Male = True,
            .ShowTitle = True,
            .SpecialNo = _special.Checked,
            .Language = 2
        })
    End Sub
End Class
