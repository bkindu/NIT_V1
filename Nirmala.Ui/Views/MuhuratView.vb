Imports System.Collections.Generic
Imports System.Drawing
Imports System.Windows.Forms

''' <summary>Muhurat screen. The results grid stays empty because the existing search prints text and does not grade timings.</summary>
Public Class MuhuratView
    Inherits UserControl
    Implements IPrintableView

    Private ReadOnly _places As IReadOnlyList(Of String)
    Private ReadOnly _language As New SegmentedToggle()
    Private ReadOnly _eventType As New ModernComboBox()
    Private ReadOnly _eventName As New ModernTextBox()
    Private ReadOnly _start As New ModernDatePicker()
    Private ReadOnly _end As New ModernDatePicker()
    Private ReadOnly _place As New PlaceField()
    Private ReadOnly _nakshatra As New ModernComboBox()
    Private ReadOnly _tithi As New ModernComboBox()
    Private ReadOnly _weekday As New ModernComboBox()
    Private ReadOnly _morning As New ModernCheckBox()
    Private ReadOnly _afternoon As New ModernCheckBox()
    Private ReadOnly _evening As New ModernCheckBox()
    Private ReadOnly _night As New ModernCheckBox()
    Private ReadOnly _useBirth As New ModernCheckBox()
    Private ReadOnly _dataFile As New ModernCheckBox()
    Private ReadOnly _showTitle As New ModernCheckBox()
    Private ReadOnly _grid As New DataGridView()
    Private ReadOnly _report As New RichTextBox()
    Private ReadOnly _count As New Label()
    Private ReadOnly _empty As New Label()
    Private _detailScroll As Panel = Nothing
    Private _followEnd As Boolean = True

    ''' <summary>Raised when Exit is clicked.</summary>
    Public Event ExitRequested As EventHandler

    ''' <summary>Raised when Find should run the existing muhurat report.</summary>
    Public Event RunRequested(request As RunRequest)

    ''' <summary>Raised when Print should open the stored Muhurat report.</summary>
    Public Event PrintRequested(kind As String)

    ''' <summary>Raised when Add or Edit Place should open Atlas.</summary>
    Public Event PlaceRequested(line As String)

    Private ReadOnly _print As New ModernButton()
    Private ReadOnly _printTip As New ToolTip()

    Public ReadOnly Property PrintableKind As String Implements IPrintableView.PrintableKind
        Get
            Return If(ReportShelf.HasText("MUHURAT"), "MUHURAT", "")
        End Get
    End Property

    Public Function PreparePrintKind() As String Implements IPrintableView.PreparePrintKind
        Return PrintableKind
    End Function

    Public Sub RefreshPrintState()
        _print.Enabled = ReportShelf.HasText("MUHURAT")
        _printTip.SetToolTip(_print, If(_print.Enabled, "Print the report", "Generate a report first"))
    End Sub

    ''' <summary>Creates the Muhurat screen.</summary>
    Public Sub New(places As IReadOnlyList(Of String))
        _places = EntryFields.EnsurePlaces(places)
        Dock = DockStyle.Fill
        BackColor = Theme.Window
        Build()
    End Sub

    ''' <inheritdoc />
    Protected Overrides Sub OnPaintBackground(e As PaintEventArgs)
        MyBase.OnPaintBackground(e)
        Dim g = e.Graphics
        Theme.Quality(g)
        Dim originX = Width - Theme.Px(Me, 280)
        Dim originY = Height - Theme.Px(Me, 180)
        Using pen As New Pen(Color.FromArgb(28, Theme.Primary), 1.2F)
            g.DrawEllipse(pen, originX, originY - 40, 200, 200)
            g.DrawEllipse(pen, originX + 30, originY - 10, 140, 140)
        End Using
        TextRenderer.DrawText(g, "Plan Today" & vbCrLf & "for a Brighter Tomorrow", Theme.Subtitle, New Rectangle(originX, Height - Theme.Px(Me, 70), 240, 50), Color.FromArgb(90, Theme.TextMuted), TextFormatFlags.Right Or TextFormatFlags.WordBreak)
    End Sub

    Private Sub Build()
        Dim root As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 1, .BackColor = Theme.Window, .Padding = New Padding(20, 12, 20, 8)}
        root.RowCount = 3
        root.RowStyles.Add(New RowStyle(SizeType.Absolute, 72))
        root.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
        root.RowStyles.Add(New RowStyle(SizeType.Absolute, 52))
        root.Controls.Add(Header(), 0, 0)
        root.Controls.Add(Body(), 0, 1)
        root.Controls.Add(Footer(), 0, 2)
        Controls.Add(root)

        _eventType.SetItems(EventTypes())
        _eventType.SelectedIndex = 0
        _eventName.Placeholder = "Event or person name"
        _nakshatra.SetItems(New String() {"Any"})
        _nakshatra.SelectedIndex = 0
        _tithi.SetItems(New String() {"Any"})
        _tithi.SelectedIndex = 0
        _weekday.SetItems(New String() {"Any", "Sunday", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday"})
        _weekday.SelectedIndex = 0
        _language.SetItems(New String() {"Hindi", "Pbi", "Eng"})
        _language.SelectedIndex = 2
        _morning.Checked = True
        _afternoon.Checked = True
        _evening.Checked = True
        _showTitle.Checked = True
        Dim today = Date.Today
        _start.Text = today.ToString("dd.MM.yyyy")
        _end.Text = today.AddDays(30).ToString("dd.MM.yyyy")
        AddHandler _start.ValueChanged, AddressOf StartChanged
        SelectPlace()
        If _eventName.Text = "" Then _eventName.Text = "Native"
        If _detailScroll IsNot Nothing Then _detailScroll.AutoScrollPosition = Point.Empty
        AddHandler HandleCreated, Sub()
                                       BeginInvoke(Sub()
                                                       If _detailScroll IsNot Nothing Then _detailScroll.AutoScrollPosition = Point.Empty
                                                   End Sub)
                                   End Sub
    End Sub

    Private Shared Function EventTypes() As IReadOnlyList(Of String)
        Return New String() {
            "Marriage", "Abhijit", "Chatur Ghatika", "Rahu Kaal", "Pusya", "Sarvarth Sidhi",
            "Grih Arambha", "New Griha Parvesha", "Old Griha Parvesha", "Shop"
        }
    End Function

    Private Sub StartChanged(sender As Object, e As EventArgs)
        If Not _followEnd Then Return
        Dim startDate As Date
        If Not ModernDatePicker.TryParse(_start.Text, startDate) Then Return
        _followEnd = False
        _end.Text = startDate.AddDays(30).ToString("dd.MM.yyyy")
        _followEnd = True
    End Sub

    Private Sub SelectPlace()
        _place.Lines = _places
        _place.LoadLines = AddressOf PlaceCatalog.LoadLines
        AddHandler _place.PlaceRequested, Sub(line As String) RaiseEvent PlaceRequested(line)
        _place.Text = FormDefaults.Patiala(_places)
    End Sub

    Private Function Header() As Control
        Dim row As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 2, .BackColor = Theme.Window}
        row.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 70))
        row.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 30))
        Dim titles As New Panel With {.Dock = DockStyle.Fill, .BackColor = Theme.Window}
        Dim heading As New Label With {.Text = "Muhurat", .Font = Theme.PageTitle, .ForeColor = Theme.TextPrimary, .AutoSize = True, .Location = New Point(0, 0)}
        Dim subtitle As New Label With {.Text = "Find auspicious timings for important events", .Font = Theme.Subtitle, .ForeColor = Theme.TextMuted, .AutoSize = True, .Location = New Point(168, 14)}
        titles.Controls.Add(heading)
        titles.Controls.Add(subtitle)
        AddHandler titles.Paint, Sub(sender As Object, args As PaintEventArgs)
                                      EntryFields.PaintUnderline(args.Graphics, 2, 46, 92)
                                  End Sub
        Dim tools As New FlowLayoutPanel With {.Dock = DockStyle.Fill, .FlowDirection = FlowDirection.RightToLeft, .WrapContents = False, .BackColor = Theme.Window, .Padding = New Padding(0, 6, 0, 0)}
        _showTitle.Text = "ShowTitle etc."
        _dataFile.Text = "Data File"
        _showTitle.Margin = New Padding(8, 6, 0, 0)
        _dataFile.Margin = New Padding(8, 6, 0, 0)
        tools.Controls.Add(_showTitle)
        tools.Controls.Add(_dataFile)
        row.Controls.Add(titles, 0, 0)
        row.Controls.Add(tools, 1, 0)
        Return row
    End Function

    Private Function Body() As Control
        Dim grid As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 1, .BackColor = Theme.Window}
        grid.RowCount = 2
        grid.RowStyles.Add(New RowStyle(SizeType.Percent, 54))
        grid.RowStyles.Add(New RowStyle(SizeType.Percent, 46))
        Dim top As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 2, .BackColor = Theme.Window}
        top.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 62))
        top.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 38))
        top.Controls.Add(DetailsCard(), 0, 0)
        top.Controls.Add(PreferencesCard(), 1, 0)
        grid.Controls.Add(top, 0, 0)
        grid.Controls.Add(ResultsCard(), 0, 1)
        Return grid
    End Function

    Private Function DetailsCard() As CardPanel
        Dim card As New CardPanel With {.Dock = DockStyle.Fill, .Margin = New Padding(0, 0, 12, 8)}
        card.HeaderGlyph = Glyph.Calendar
        card.Title = "Muhurat Details"
        Dim stack As New Panel With {.Dock = DockStyle.Fill, .AutoScroll = True, .BackColor = Theme.Card}
        _detailScroll = stack
        _eventType.Height = Theme.InputHeight
        _eventName.Height = Theme.InputHeight
        _place.Height = Theme.InputHeight
        AddHandler stack.Resize, Sub()
                                      Dim width = Math.Max(200, stack.ClientSize.Width - 8)
                                      For Each child As Control In stack.Controls
                                          child.Width = width
                                      Next
                                  End Sub
        stack.Controls.Add(FieldBlock("Place", _place, 72))
        stack.Controls.Add(FieldBlock("Preferred Date Range", DateRange(), 78))
        stack.Controls.Add(FieldBlock("Event / Person Name", _eventName, 58))
        stack.Controls.Add(FieldBlock("Event Type", _eventType, 58))
        card.Body.Controls.Add(stack)
        PlaceLanguage(card)
        Return card
    End Function

    Private Function DateRange() As Control
        Dim range As New TableLayoutPanel With {.Dock = DockStyle.Top, .Height = 58, .ColumnCount = 2, .BackColor = Theme.Card}
        range.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50))
        range.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50))
        _start.Dock = DockStyle.Top
        _end.Dock = DockStyle.Top
        _start.Height = Theme.InputHeight
        _end.Height = Theme.InputHeight
        range.Controls.Add(DatePart("Start Date", _start), 0, 0)
        range.Controls.Add(DatePart("End Date", _end), 1, 0)
        Return range
    End Function

    Private Shared Function DatePart(caption As String, picker As ModernDatePicker) As Control
        Dim part As New Panel With {.Dock = DockStyle.Fill, .Height = 56, .BackColor = Theme.Card, .Margin = New Padding(0, 0, 8, 0)}
        Dim label As New Label With {.Text = caption, .AutoSize = True, .Font = Theme.Small, .ForeColor = Theme.TextMuted, .Location = New Point(0, 0)}
        picker.Location = New Point(0, 18)
        picker.Anchor = AnchorStyles.Left Or AnchorStyles.Right Or AnchorStyles.Top
        picker.Width = 180
        AddHandler part.Resize, Sub() picker.Width = Math.Max(80, part.Width - 8)
        part.Controls.Add(picker)
        part.Controls.Add(label)
        Return part
    End Function

    Private Sub PlaceLanguage(card As CardPanel)
        Dim caption As New Label With {.Text = "Language", .AutoSize = True, .Font = Theme.Small, .ForeColor = Theme.TextMuted, .BackColor = Theme.Card}
        _language.Width = 196
        _language.Height = 32
        _language.BackColor = Theme.Card
        card.Controls.Add(_language)
        card.Controls.Add(caption)
        AddHandler card.Resize, Sub()
                                     _language.Location = New Point(Math.Max(120, card.Width - _language.Width - 28), 12)
                                     caption.Location = New Point(_language.Left - caption.Width - 8, 20)
                                 End Sub
        _language.BringToFront()
        caption.BringToFront()
    End Sub

    Private Function PreferencesCard() As CardPanel
        Dim card As New CardPanel With {.Dock = DockStyle.Fill, .Margin = New Padding(0, 0, 0, 8)}
        card.HeaderGlyph = Glyph.Settings
        card.Title = "Preferences"
        Dim stack As New Panel With {.Dock = DockStyle.Fill, .AutoScroll = True, .BackColor = Theme.Card}
        _nakshatra.Height = Theme.InputHeight
        _tithi.Height = Theme.InputHeight
        _weekday.Height = Theme.InputHeight
        Dim times As New Panel With {.Height = 118, .Dock = DockStyle.Top, .BackColor = Theme.Card}
        Dim timeCaption = EntryFields.Caption("Time of Day")
        timeCaption.Location = New Point(0, 4)
        _morning.Text = "Morning (6 AM - 12 PM)"
        _afternoon.Text = "Afternoon (12 PM - 6 PM)"
        _evening.Text = "Evening (6 PM - 12 AM)"
        _night.Text = "Night (12 AM - 6 AM)"
        _morning.Location = New Point(0, 24)
        _afternoon.Location = New Point(0, 50)
        _evening.Location = New Point(210, 24)
        _night.Location = New Point(210, 50)
        times.Controls.Add(timeCaption)
        times.Controls.Add(_morning)
        times.Controls.Add(_afternoon)
        times.Controls.Add(_evening)
        times.Controls.Add(_night)
        _useBirth.Text = "Use birth details"
        _useBirth.Location = New Point(0, 4)
        Dim hint As New Label With {.Text = "Consider native's birth chart while finding suitable timings", .AutoSize = False, .Height = 32, .Font = Theme.Small, .ForeColor = Theme.TextMuted, .Location = New Point(28, 28)}
        Dim birth As New Panel With {.Height = 68, .Dock = DockStyle.Top, .BackColor = Theme.Card}
        AddHandler birth.Resize, Sub() hint.Width = Math.Max(80, birth.Width - 36)
        birth.Controls.Add(hint)
        birth.Controls.Add(_useBirth)
        AddHandler stack.Resize, Sub()
                                      Dim width = Math.Max(180, stack.ClientSize.Width - 8)
                                      For Each child As Control In stack.Controls
                                          child.Width = width
                                      Next
                                  End Sub
        stack.Controls.Add(birth)
        stack.Controls.Add(times)
        stack.Controls.Add(FieldBlock("Weekday", _weekday, 58))
        stack.Controls.Add(FieldBlock("Tithi", _tithi, 58))
        stack.Controls.Add(FieldBlock("Nakshatra", _nakshatra, 58))
        card.Body.Controls.Add(stack)
        Return card
    End Function

    Private Function ResultsCard() As CardPanel
        Dim card As New CardPanel With {.Dock = DockStyle.Fill, .Margin = New Padding(0, 0, 0, 4)}
        card.HeaderGlyph = Glyph.List
        card.Title = "Auspicious Time Results"
        StyleGrid()
        _grid.Dock = DockStyle.Fill
        Dim host As New Panel With {.Dock = DockStyle.Fill, .BackColor = Theme.Card}
        _empty.Text = "No timings listed. Quality is not graded."
        _empty.Font = Theme.Body
        _empty.ForeColor = Theme.TextMuted
        _empty.TextAlign = ContentAlignment.MiddleCenter
        _empty.BackColor = Theme.Card
        _report.Dock = DockStyle.Fill
        _report.ReadOnly = True
        _report.BorderStyle = BorderStyle.None
        _report.Font = New Font("Courier New", 10.0F)
        _report.BackColor = Theme.Card
        _report.ForeColor = Theme.TextPrimary
        _report.Visible = False
        _report.DetectUrls = False
        _report.WordWrap = False
        _report.ScrollBars = RichTextBoxScrollBars.Both
        host.Controls.Add(_grid)
        host.Controls.Add(_empty)
        host.Controls.Add(_report)
        AddHandler host.Resize, Sub()
                                     _empty.SetBounds(0, _grid.ColumnHeadersHeight, host.Width, Math.Max(36, host.Height - _grid.ColumnHeadersHeight))
                                     _empty.BringToFront()
                                 End Sub
        card.Body.Padding = New Padding(12, 4, 12, 12)
        card.Body.Controls.Add(host)
        PlaceResultTools(card)
        Return card
    End Function

    Private Sub PlaceResultTools(card As CardPanel)
        _count.Text = "0 suitable timings"
        _count.AutoSize = True
        _count.Font = Theme.Small
        _count.ForeColor = Theme.TextMuted
        _count.BackColor = Theme.Card
        Dim refresh As New ModernButton With {.Text = "Refresh", .Role = ButtonRole.Secondary, .Glyph = Glyph.Refresh, .Height = 32}
        Dim clear As New ModernButton With {.Text = "Clear", .Role = ButtonRole.Secondary, .Glyph = Glyph.Broom, .Height = 32}
        refresh.MinimumSize = New Size(96, 32)
        clear.MinimumSize = New Size(84, 32)
        refresh.Width = 108
        clear.Width = 92
        AddHandler refresh.Click, Sub() FindMuhurat()
        AddHandler clear.Click, Sub() ClearResults()
        card.Controls.Add(clear)
        card.Controls.Add(refresh)
        card.Controls.Add(_count)
        AddHandler card.Resize, Sub()
                                     clear.Location = New Point(Math.Max(8, card.Width - clear.Width - 24), 10)
                                     refresh.Location = New Point(clear.Left - refresh.Width - 8, 10)
                                     _count.Location = New Point(Math.Max(180, refresh.Left - _count.Width - 12), 16)
                                 End Sub
        clear.BringToFront()
        refresh.BringToFront()
        _count.BringToFront()
    End Sub

    Private Sub StyleGrid()
        _grid.AllowUserToAddRows = False
        _grid.AllowUserToDeleteRows = False
        _grid.ReadOnly = True
        _grid.RowHeadersVisible = False
        _grid.BorderStyle = BorderStyle.None
        _grid.BackgroundColor = Theme.Card
        _grid.GridColor = Theme.CardBorder
        _grid.EnableHeadersVisualStyles = False
        _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        _grid.MultiSelect = False
        _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        _grid.ColumnHeadersHeight = 34
        _grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        _grid.RowTemplate.Height = 34
        _grid.ColumnHeadersDefaultCellStyle.BackColor = Theme.Zebra
        _grid.ColumnHeadersDefaultCellStyle.ForeColor = Theme.TextMuted
        _grid.ColumnHeadersDefaultCellStyle.Font = Theme.Small
        _grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Theme.Zebra
        _grid.DefaultCellStyle.Font = Theme.Body
        _grid.DefaultCellStyle.ForeColor = Theme.TextPrimary
        _grid.DefaultCellStyle.SelectionBackColor = Theme.ActiveFill
        _grid.DefaultCellStyle.SelectionForeColor = Theme.TextPrimary
        _grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal
        AddColumn("Date", 16)
        AddColumn("Day", 14)
        AddColumn("Muhurat", 28)
        AddColumn("Start Time", 14)
        AddColumn("End Time", 14)
        AddColumn("Quality", 14)
    End Sub

    Private Sub AddColumn(caption As String, weight As Single)
        Dim column As New DataGridViewTextBoxColumn With {.HeaderText = caption, .FillWeight = weight, .SortMode = DataGridViewColumnSortMode.NotSortable}
        _grid.Columns.Add(column)
    End Sub

    Private Function Footer() As Control
        Dim bar As New Panel With {.Dock = DockStyle.Fill, .BackColor = Theme.Window, .Padding = New Padding(0, 6, 0, 0)}
        Dim right As New FlowLayoutPanel With {.Dock = DockStyle.Right, .AutoSize = True, .FlowDirection = FlowDirection.LeftToRight, .WrapContents = False, .BackColor = Theme.Window}
        Dim exitButton As New ModernButton With {.Text = "Exit", .Role = ButtonRole.Secondary, .Width = 100, .Height = Theme.ButtonHeight, .Margin = New Padding(0, 0, 8, 0)}
        _print.Text = "Print"
        _print.Role = ButtonRole.Secondary
        _print.Width = 100
        _print.Height = Theme.ButtonHeight
        _print.Margin = New Padding(0, 0, 8, 0)
        Dim ok As New ModernButton With {.Text = "Generate Muhurat", .Role = ButtonRole.Primary, .Width = 168, .Height = Theme.ButtonHeight, .AccessibleName = "Generate Muhurat", .Margin = New Padding(0)}
        AddHandler exitButton.Click, Sub() RaiseEvent ExitRequested(Me, EventArgs.Empty)
        AddHandler _print.Click, Sub() RaiseEvent PrintRequested("MUHURAT")
        AddHandler ok.Click, Sub() FindMuhurat()
        right.Controls.Add(exitButton)
        right.Controls.Add(_print)
        right.Controls.Add(ok)
        bar.Controls.Add(right)
        RefreshPrintState()
        Return bar
    End Function

    Private Shared Function FieldBlock(caption As String, field As Control, height As Integer) As Panel
        Dim block As New Panel With {.Height = height, .Dock = DockStyle.Top, .BackColor = Theme.Card}
        Dim label = EntryFields.Caption(caption)
        label.Location = New Point(0, 0)
        field.Dock = DockStyle.None
        field.Location = New Point(0, 24)
        field.Anchor = AnchorStyles.Left Or AnchorStyles.Right Or AnchorStyles.Top
        block.Height = Math.Max(height, 24 + Math.Max(field.Height, Theme.InputHeight) + 8)
        AddHandler block.Resize, Sub() field.Width = Math.Max(120, block.ClientSize.Width - 8)
        block.Controls.Add(field)
        block.Controls.Add(label)
        label.BringToFront()
        Return block
    End Function

    ''' <summary>Checks the place and dates. Rows stay empty because timings are not graded.</summary>
    Private Sub FindMuhurat()
        _place.ErrorText = ""
        _start.ErrorText = ""
        _end.ErrorText = ""
        Dim startDate As Date
        If Not ModernDatePicker.TryParse(_start.Text, startDate) Then
            _start.ErrorText = "Enter a date as dd.mm.yyyy"
            Return
        End If
        Dim endDate As Date
        If Not ModernDatePicker.TryParse(_end.Text, endDate) Then
            _end.ErrorText = "Enter a date as dd.mm.yyyy"
            Return
        End If
        If endDate < startDate Then
            _end.ErrorText = "End date is before the start date"
            Return
        End If
        Dim line = _place.Text.Trim()
        If line = "" OrElse line.IndexOf(","c) < 0 Then
            _place.ErrorText = "Please click 'Place' from drop down List"
            Return
        End If
        Dim parts = line.Split(","c)
        If parts.Length < 2 OrElse Not parts(1).Trim().Equals("INDIA", StringComparison.OrdinalIgnoreCase) Then
            _place.ErrorText = "Not valid for Places outside India, Consult Nirmala Astrology"
            Return
        End If
        ClearResults()
        RaiseEvent RunRequested(New RunRequest With {
            .Kind = "MUHURAT",
            .EventType = _eventType.SelectedText,
            .BirthDate = _start.Text.Trim(),
            .Place = line,
            .UseSunrise = _useBirth.Checked,
            .ShowTitle = _showTitle.Checked,
            .Language = _language.SelectedIndex
        })
    End Sub

    ''' <summary>Shows the text the existing Muhurat routine printed. The grid is not filled with grades.</summary>
    Public Sub ShowPrinted(text As String)
        _report.Text = If(text, "")
        Dim has = _report.Text.Trim() <> ""
        _report.Visible = has
        _grid.Visible = Not has
        _empty.Visible = Not has
        If has Then _report.BringToFront()
        _count.Text = If(has, "Printed report", "0 suitable timings")
        RefreshPrintState()
    End Sub

    Private Sub ClearResults()
        _grid.Rows.Clear()
        _report.Clear()
        _report.Visible = False
        _grid.Visible = True
        _count.Text = "0 suitable timings"
        _empty.Visible = True
    End Sub
End Class
