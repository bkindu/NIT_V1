Imports System.Collections.Generic
Imports System.Drawing
Imports System.Windows.Forms

''' <summary>Prashan Kundli page. The name stays Prasan Lagan. Time and place follow the existing form.</summary>
Public Class PrashanKundliView
    Inherits UserControl
    Implements IPrintableView

    Public Const QuestionLimit As Integer = 500
    Public Const LegacyPlace As String = "PATIALA,INDIA,30.19,76.24,5.30,N"

    Private ReadOnly _places As IReadOnlyList(Of String)
    Private ReadOnly _tips As New ToolTip()
    Private ReadOnly _special As New ModernCheckBox()
    Private ReadOnly _nick As New ModernTextBox()
    Private ReadOnly _name As New ModernTextBox()
    Private ReadOnly _born As New ModernDatePicker()
    Private ReadOnly _hour As New ModernComboBox()
    Private ReadOnly _minute As New ModernComboBox()
    Private ReadOnly _clock As New ModernTextBox()
    Private ReadOnly _am As New ModernRadioButton()
    Private ReadOnly _pm As New ModernRadioButton()
    Private ReadOnly _place As New PlaceField()
    Private ReadOnly _language As New SegmentedToggle()
    Private ReadOnly _question As New ModernTextBox()
    Private ReadOnly _count As New Label()
    Private ReadOnly _dataFile As New ModernCheckBox()
    Private ReadOnly _showTitle As New ModernCheckBox()
    Private ReadOnly _note As New Label()

    ''' <summary>Raised when Exit is clicked.</summary>
    Public Event ExitRequested As EventHandler

    ''' <summary>Raised when the status text should change.</summary>
    Public Event StatusChanged(text As String)

    ''' <summary>Raised when Generate should run the existing prashan chart.</summary>
    Public Event RunRequested(request As RunRequest)

    ''' <summary>Raised when Print should open the stored Prashan report.</summary>
    Public Event PrintRequested(kind As String)

    ''' <summary>Raised when Add or Edit Place should open Atlas.</summary>
    Public Event PlaceRequested(line As String)

    Private ReadOnly _print As New ModernButton()

    Public ReadOnly Property PrintableKind As String Implements IPrintableView.PrintableKind
        Get
            Return If(ReportShelf.HasText("PRASHAN"), "PRASHAN", "")
        End Get
    End Property

    Public Function PreparePrintKind() As String Implements IPrintableView.PreparePrintKind
        Return PrintableKind
    End Function

    Public Sub RefreshPrintState()
        _print.Enabled = ReportShelf.HasText("PRASHAN")
        _tips.SetToolTip(_print, If(_print.Enabled, "Print the report", "Generate a report first"))
    End Sub

    ''' <summary>Creates the Prashan Kundli page.</summary>
    Public Sub New(places As IReadOnlyList(Of String))
        _places = EntryFields.EnsurePlaces(places)
        Dock = DockStyle.Fill
        BackColor = Theme.Window
        Build()
    End Sub

    Private Sub Build()
        Dim root As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 1, .BackColor = Theme.Window, .Padding = New Padding(16, 8, 16, 8)}
        root.RowCount = 3
        root.RowStyles.Add(New RowStyle(SizeType.Absolute, 72))
        root.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
        root.RowStyles.Add(New RowStyle(SizeType.Absolute, 48))
        root.Controls.Add(Header(), 0, 0)
        root.Controls.Add(Body(), 0, 1)
        root.Controls.Add(Footer(), 0, 2)
        Controls.Add(root)

        _showTitle.Checked = True
        _name.Text = "Prasan Lagan"
        _nick.Placeholder = "Nick name"
        _born.Text = Date.Today.ToString("dd.MM.yyyy")
        _hour.SetItems(EntryFields.Hours())
        _minute.SetItems(EntryFields.Minutes())
        Dim clockHour As Integer
        Dim clockMinute As Integer
        Dim morning As Boolean
        FormDefaults.Clock(clockHour, clockMinute, morning)
        _hour.SelectedIndex = clockHour - 1
        _minute.SelectedIndex = clockMinute
        If morning Then _am.Checked = True Else _pm.Checked = True
        SyncClock()
        AddHandler _hour.SelectedIndexChanged, Sub() SyncClock()
        AddHandler _minute.SelectedIndexChanged, Sub() SyncClock()
        _language.SetItems(New String() {"Hindi", "Pbi", "Eng"})
        _language.SelectedIndex = 2
        _question.Placeholder = "Enter the question or consultation details..."
        _question.Multiline = True
        _question.Editor.MaxLength = QuestionLimit
        _question.Editor.ScrollBars = ScrollBars.Vertical
        AddHandler _question.ValueChanged, Sub() _count.Text = _question.Text.Length.ToString() & "/" & QuestionLimit.ToString() & " characters"
        _count.Text = "0/" & QuestionLimit.ToString() & " characters"
        _place.Lines = _places
        _place.LoadLines = AddressOf PlaceCatalog.LoadLines
        AddHandler _place.PlaceRequested, Sub(line As String) RaiseEvent PlaceRequested(line)
        _place.Text = FormDefaults.Patiala(_places)
        SetStatus("Ready")
    End Sub

    Private Function Header() As Control
        Dim row As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 2, .BackColor = Theme.Window}
        row.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 62))
        row.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 38))
        Dim titles As New Panel With {.Dock = DockStyle.Fill, .BackColor = Theme.Window}
        Dim mark As New Label With {.Text = ChrW(&H2753), .Font = Theme.PageTitle, .ForeColor = Theme.Primary, .AutoSize = True, .Location = New Point(0, 0)}
        Dim heading As New Label With {.Text = "Prashan Kundli", .Font = Theme.PageTitle, .ForeColor = Theme.TextPrimary, .AutoSize = True, .Location = New Point(56, 0)}
        Dim subtitle As New Label With {.Text = "Enter the question or number to generate a prashan chart", .Font = Theme.Subtitle, .ForeColor = Theme.TextMuted, .AutoSize = True, .Location = New Point(58, 40)}
        titles.Controls.Add(mark)
        titles.Controls.Add(heading)
        titles.Controls.Add(subtitle)
        Dim tools As New FlowLayoutPanel With {.Dock = DockStyle.Fill, .FlowDirection = FlowDirection.RightToLeft, .WrapContents = False, .BackColor = Theme.Window, .Padding = New Padding(0, 8, 0, 0)}
        _showTitle.Text = "ShowTitle etc."
        _dataFile.Text = "Data File"
        Dim refill As New ModernButton With {.Text = "Refill Previous Data", .Role = ButtonRole.Secondary, .Width = 188, .Height = 36, .Margin = New Padding(8, 0, 0, 0)}
        Dim refresh As New ModernButton With {.Text = "Refresh", .Glyph = Glyph.Refresh, .Role = ButtonRole.Secondary, .Width = 112, .Height = 36, .Margin = New Padding(8, 0, 0, 0)}
        AddHandler refill.Click, AddressOf RefillPrevious
        AddHandler refresh.Click, AddressOf RefreshPlaces
        tools.Controls.Add(_showTitle)
        tools.Controls.Add(_dataFile)
        tools.Controls.Add(refresh)
        tools.Controls.Add(refill)
        row.Controls.Add(titles, 0, 0)
        row.Controls.Add(tools, 1, 0)
        Return row
    End Function

    Private Function Body() As Control
        Dim grid As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 2, .BackColor = Theme.Window}
        grid.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 64))
        grid.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 36))
        grid.Controls.Add(DetailsCard(), 0, 0)
        grid.Controls.Add(SideColumn(), 1, 0)
        Return grid
    End Function

    Private Function DetailsCard() As CardPanel
        Dim card As New CardPanel With {.Dock = DockStyle.Fill, .Margin = New Padding(0, 0, 12, 0), .ShowHeader = False}
        Dim stack As New Panel With {.Dock = DockStyle.Fill, .AutoScroll = True, .BackColor = Theme.Card}
        _special.Text = "Check Special No."
        _language.Width = 196
        _language.Height = 32
        Dim top As New TableLayoutPanel With {.Height = 40, .Dock = DockStyle.Top, .ColumnCount = 2, .BackColor = Theme.Card}
        top.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 55))
        top.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 45))
        Dim langCaption As New Label With {.Text = "Language", .Font = Theme.Small, .ForeColor = Theme.TextMuted, .AutoSize = True, .Location = New Point(0, 0)}
        _language.Location = New Point(0, 16)
        Dim langHost As New Panel With {.Dock = DockStyle.Fill, .BackColor = Theme.Card}
        langHost.Controls.Add(_language)
        langHost.Controls.Add(langCaption)
        top.Controls.Add(_special, 0, 0)
        top.Controls.Add(langHost, 1, 0)
        _nick.Height = Theme.InputHeight
        _name.Height = Theme.InputHeight
        _born.Height = Theme.InputHeight
        _clock.Height = Theme.InputHeight
        _place.Height = Theme.InputHeight
        _am.Text = "AM"
        _pm.Text = "PM"
        _am.Width = 70
        _pm.Width = 70
        _am.GroupKey = "prashan-ampm"
        _pm.GroupKey = "prashan-ampm"
        _hour.Dock = DockStyle.Fill
        _minute.Dock = DockStyle.Fill
        _am.Dock = DockStyle.Fill
        _pm.Dock = DockStyle.Fill
        Dim timeRow As New TableLayoutPanel With {.Height = Theme.InputHeight, .Dock = DockStyle.Top, .ColumnCount = 4, .BackColor = Theme.Card}
        timeRow.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 30))
        timeRow.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 30))
        timeRow.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 20))
        timeRow.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 20))
        timeRow.Controls.Add(_hour, 0, 0)
        timeRow.Controls.Add(_minute, 1, 0)
        timeRow.Controls.Add(_am, 2, 0)
        timeRow.Controls.Add(_pm, 3, 0)
        Dim hint As New Label With {.Text = "You can enter a name, number or any reference for this prashan.", .Font = Theme.Small, .ForeColor = Theme.TextMuted, .AutoSize = True, .Dock = DockStyle.Top, .Padding = New Padding(0, 0, 0, 6)}
        stack.Controls.Add(InfoStrip())
        stack.Controls.Add(FieldBlock("Place", _place, 72))
        stack.Controls.Add(FieldBlock("Time (hh.mm)", timeRow, 68))
        stack.Controls.Add(FieldBlock("Date of Prashan (dd.mm.yyyy)", _born, 68))
        stack.Controls.Add(hint)
        stack.Controls.Add(FieldBlock("Name or Number", _name, 56))
        stack.Controls.Add(FieldBlock("Nick Name (if any)", _nick, 56))
        stack.Controls.Add(top)
        card.Body.Controls.Add(stack)
        Return card
    End Function

    Private Shared Function InfoStrip() As Control
        Dim strip As New Panel With {.Height = 58, .Dock = DockStyle.Top, .BackColor = Theme.InfoFill, .Margin = New Padding(0, 8, 0, 0), .Padding = New Padding(10, 6, 8, 6)}
        Dim icon As New Label With {.Text = ChrW(&H2139), .Font = Theme.CardTitle, .ForeColor = Theme.Primary, .AutoSize = True, .Location = New Point(8, 8)}
        Dim line1 As New Label With {.Text = "Prashan Lagan is generated from the selected number and date.", .Font = Theme.BodyStrong, .ForeColor = Theme.Primary, .AutoSize = True, .Location = New Point(36, 6)}
        Dim line2 As New Label With {.Text = "Ensure you have entered the correct details before generating the chart.", .Font = Theme.Small, .ForeColor = Theme.TextMuted, .AutoSize = True, .Location = New Point(36, 28)}
        strip.Controls.Add(line2)
        strip.Controls.Add(line1)
        strip.Controls.Add(icon)
        line1.AccessibleName = "Prashan Lagan is generated from the selected number and date."
        Return strip
    End Function

    Private Function SideColumn() As Control
        Return QuestionCard()
    End Function

    Private Function QuestionCard() As CardPanel
        Dim card As New CardPanel With {.Dock = DockStyle.Fill, .Margin = New Padding(0)}
        card.HeaderGlyph = Glyph.Document
        card.Title = "Question Details (Optional)"
        _question.Dock = DockStyle.Fill
        _count.Dock = DockStyle.Bottom
        _count.Height = 22
        _count.TextAlign = ContentAlignment.MiddleRight
        _count.Font = Theme.Small
        _count.ForeColor = Theme.TextMuted
        card.Body.Controls.Add(_question)
        card.Body.Controls.Add(_count)
        Return card
    End Function

    Private Function Footer() As Control
        Dim bar As New Panel With {.Dock = DockStyle.Fill, .BackColor = Theme.Window, .Padding = New Padding(0, 6, 0, 0)}
        _note.AutoSize = True
        _note.Font = Theme.Small
        _note.ForeColor = Theme.TextMuted
        _note.Dock = DockStyle.Left
        _note.Padding = New Padding(0, 8, 0, 0)
        Dim right As New FlowLayoutPanel With {.Dock = DockStyle.Right, .AutoSize = True, .FlowDirection = FlowDirection.LeftToRight, .WrapContents = False, .BackColor = Theme.Window}
        Dim exitButton As New ModernButton With {.Text = "Exit", .Role = ButtonRole.Secondary, .Width = 100, .Height = Theme.ButtonHeight, .Margin = New Padding(0, 0, 8, 0)}
        _print.Text = "Print"
        _print.Role = ButtonRole.Secondary
        _print.Width = 100
        _print.Height = Theme.ButtonHeight
        _print.Margin = New Padding(0, 0, 8, 0)
        Dim ok As New ModernButton With {.Text = "Generate (OK)", .Role = ButtonRole.Primary, .Width = 140, .Height = Theme.ButtonHeight, .MinimumSize = New Size(140, Theme.ButtonHeight), .Margin = New Padding(0)}
        AddHandler exitButton.Click, Sub() RaiseEvent ExitRequested(Me, EventArgs.Empty)
        AddHandler _print.Click, Sub() RaiseEvent PrintRequested("PRASHAN")
        AddHandler ok.Click, AddressOf Generate
        right.Controls.Add(exitButton)
        right.Controls.Add(_print)
        right.Controls.Add(ok)
        bar.Controls.Add(_note)
        bar.Controls.Add(right)
        RefreshPrintState()
        Return bar
    End Function

    Private Shared Function FieldBlock(caption As String, field As Control, height As Integer) As Panel
        Dim host As New Panel With {.Height = height, .Dock = DockStyle.Top, .BackColor = Theme.Card}
        Dim label = EntryFields.Caption(caption)
        label.Location = New Point(0, 0)
        field.Dock = DockStyle.None
        field.Location = New Point(0, 24)
        field.Anchor = AnchorStyles.Left Or AnchorStyles.Right Or AnchorStyles.Top
        host.Height = Math.Max(height, 24 + Math.Max(field.Height, Theme.InputHeight) + 8)
        AddHandler host.Resize, Sub() field.Width = Math.Max(120, host.ClientSize.Width - 8)
        host.Controls.Add(field)
        host.Controls.Add(label)
        Return host
    End Function

    Private Sub Generate(sender As Object, e As EventArgs)
        _name.ErrorText = ""
        _born.ErrorText = ""
        _clock.ErrorText = ""
        _place.ErrorText = ""
        _question.ErrorText = ""
        If _name.Text.Trim() = "" Then
            _name.ErrorText = "Enter a name or number."
            _name.Focus()
            SetStatus("Enter a name or number.")
            Return
        End If
        Dim born As Date
        If Not ModernDatePicker.TryParse(_born.Text, born) Then
            _born.ErrorText = "Enter a date as dd.mm.yyyy"
            _born.Focus()
            SetStatus("Enter a date as dd.mm.yyyy")
            Return
        End If
        If Not TimeOk(_clock.Text) Then
            _clock.ErrorText = "Enter time as hh.mm"
            _clock.Focus()
            SetStatus("Enter time as hh.mm")
            Return
        End If
        If Not _am.Checked AndAlso Not _pm.Checked Then
            SetStatus("Select AM or PM.")
            _am.Focus()
            Return
        End If
        If _place.Text.Trim() = "" OrElse _place.Text.IndexOf(","c) < 0 Then
            _place.ErrorText = "Please click 'Place' from drop down List"
            _place.Focus()
            SetStatus("Please click 'Place' from drop down List")
            Return
        End If
        If _question.Text.Length > QuestionLimit Then
            _question.ErrorText = "The question is longer than " & QuestionLimit.ToString() & " characters."
            _question.Focus()
            SetStatus("The question is too long.")
            Return
        End If
        SetStatus("Prashan details are ready.")
        RaiseEvent RunRequested(New RunRequest With {
            .Kind = "PRASHAN",
            .Name = _name.Text.Trim(),
            .Nick = _nick.Text.Trim(),
            .BirthDate = _born.Text.Trim(),
            .BirthTime = _clock.Text.Trim(),
            .Morning = Not _pm.Checked,
            .Male = True,
            .Place = _place.Text.Trim(),
            .ShowTitle = _showTitle.Checked,
            .SpecialNo = _special.Checked,
            .Language = _language.SelectedIndex
        })
    End Sub

    Private Sub SyncClock()
        If _hour.SelectedText = "" OrElse _minute.SelectedText = "" Then Return
        _clock.Text = _hour.SelectedText & "." & _minute.SelectedText
    End Sub

    Private Sub ApplyPrashanClock(clock As String)
        Dim text = If(clock, "").Trim().Replace(":"c, "."c)
        Dim parts = text.Split("."c)
        Dim hour As Integer
        Dim minute As Integer
        If parts.Length < 2 OrElse Not Integer.TryParse(parts(0), hour) OrElse Not Integer.TryParse(parts(1), minute) Then Return
        If hour = 0 Then hour = 12
        If hour > 12 Then hour -= 12
        If hour >= 1 AndAlso hour <= 12 Then _hour.SelectedIndex = hour - 1
        If minute >= 0 AndAlso minute <= 59 Then _minute.SelectedIndex = minute
        SyncClock()
    End Sub

    Private Shared Function TimeOk(text As String) As Boolean
        Dim parts = If(text, "").Trim().Split("."c)
        If parts.Length <> 2 Then Return False
        Dim hour As Integer
        Dim minute As Integer
        If Not Integer.TryParse(parts(0), hour) OrElse Not Integer.TryParse(parts(1), minute) Then Return False
        Return hour >= 0 AndAlso hour <= 23 AndAlso minute >= 0 AndAlso minute <= 59 AndAlso parts(1).Length = 2
    End Function

    Private Sub RefillPrevious(sender As Object, e As EventArgs)
        Dim path = IO.Path.Combine(Environment.CurrentDirectory, "Refill_Horo.Txt")
        If Not IO.File.Exists(path) Then path = IO.Path.Combine("d:\NirmlaV2", "Refill_Horo.Txt")
        If Not IO.File.Exists(path) Then
            SetStatus("No previous data.")
            Return
        End If
        Dim opened As Boolean = False
        Try
            FileOpen(1, path, OpenMode.Input)
            opened = True
            Dim person As String = ""
            Dim father As String = ""
            Dim born As String = ""
            Dim clock As String = ""
            Dim place As String = ""
            Dim reference As String = ""
            Dim male As Boolean = False
            Dim morning As Boolean = False
            Dim detailed As Boolean = False
            Dim kundli As Boolean = False
            Input(1, person)
            Input(1, male)
            Input(1, father)
            Input(1, born)
            Input(1, clock)
            Input(1, morning)
            Input(1, place)
            Input(1, detailed)
            Input(1, kundli)
            Input(1, reference)
            _name.Text = person
            _born.Text = born
            ApplyPrashanClock(clock)
            If morning Then _am.Checked = True Else _pm.Checked = True
            Dim line As String
            For Each line In _places
                If line.StartsWith(place.Trim() & ",", StringComparison.OrdinalIgnoreCase) Then
                    _place.Text = line
                    Exit For
                End If
            Next
            SetStatus("Ready")
        Catch
            SetStatus("No previous data.")
        Finally
            If opened Then
                Try
                    FileClose(1)
                Catch
                End Try
            End If
        End Try
    End Sub

    Private Sub RefreshPlaces(sender As Object, e As EventArgs)
        Dim current = _place.Text
        _place.Lines = _places
        _place.Text = current
        SetStatus("Ready")
    End Sub

    Private Sub SetStatus(text As String)
        _note.Text = text
        RaiseEvent StatusChanged(text)
    End Sub
End Class
