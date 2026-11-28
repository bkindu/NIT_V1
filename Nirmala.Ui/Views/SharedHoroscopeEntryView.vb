Imports System.Collections.Generic
Imports System.Drawing
Imports System.Windows.Forms

''' <summary>One birth form for Kundli, Medium, Detailed, Match Making, Varsh Phal, and Lal Kitab.</summary>
Public Class SharedHoroscopeEntryView
    Inherits UserControl
    Implements IPrintableView

    Private ReadOnly _places As New List(Of String)()
    Private ReadOnly _name As New ModernTextBox()
    Private ReadOnly _father As New ModernTextBox()
    Private ReadOnly _born As New ModernDatePicker()
    Private ReadOnly _hour As New ModernComboBox()
    Private ReadOnly _minute As New ModernComboBox()
    Private ReadOnly _place As New PlaceField()
    Private ReadOnly _male As New ModernRadioButton()
    Private ReadOnly _femaleSex As New ModernRadioButton()
    Private ReadOnly _am As New ModernRadioButton()
    Private ReadOnly _pm As New ModernRadioButton()
    Private ReadOnly _year As New ModernTextBox()
    Private ReadOnly _language As New SegmentedToggle()
    Private ReadOnly _prashan As New ModernCheckBox()
    Private ReadOnly _lalJanam As New ModernRadioButton()
    Private ReadOnly _lalVarsh As New ModernRadioButton()
    Private ReadOnly _serial As New ModernTextBox()
    Private ReadOnly _notes As New ModernTextBox()
    Private ReadOnly _temp As New ModernCheckBox()
    Private ReadOnly _saveYes As New ModernRadioButton()
    Private ReadOnly _saveNo As New ModernRadioButton()
    Private ReadOnly _dataFile As New ModernCheckBox()
    Private ReadOnly _showTitle As New ModernCheckBox()
    Private ReadOnly _topics As New List(Of ModernCheckBox)()
    Private ReadOnly _girlName As New ModernTextBox()
    Private ReadOnly _girlBorn As New ModernDatePicker()
    Private ReadOnly _girlHour As New ModernComboBox()
    Private ReadOnly _girlMinute As New ModernComboBox()
    Private ReadOnly _girlPlace As New PlaceField()
    Private ReadOnly _girlAm As New ModernRadioButton()
    Private ReadOnly _girlPm As New ModernRadioButton()
    Private ReadOnly _boyRecords As New ModernComboBox()
    Private ReadOnly _girlRecords As New ModernComboBox()
    Private ReadOnly _rashiwise As New ModernCheckBox()
    Private ReadOnly _withoutRashi As New ModernCheckBox()
    Private ReadOnly _print As New ModernButton()
    Private ReadOnly _saveState As New Label()
    Private ReadOnly _error As New Label()
    Private ReadOnly _fatherHost As New FieldHost()
    Private ReadOnly _yearHost As New FieldHost()
    Private ReadOnly _languageHost As New FieldHost()
    Private ReadOnly _lalHost As New FieldHost()
    Private ReadOnly _serialHost As New FieldHost()
    Private ReadOnly _saveHost As New FieldHost()
    Private ReadOnly _notesHost As New FieldHost()
    Private ReadOnly _refill As New ModernButton()
    Private ReadOnly _refresh As New ModernButton()
    Private ReadOnly _middle As New Panel()
    Private _topicCard As Panel
    Private ReadOnly _femaleCard As Panel
    Private ReadOnly _columns As New TableLayoutPanel()
    Private ReadOnly _birthGrid As New FormGrid()
    Private ReadOnly _slots As New List(Of GridSlot)()
    Private ReadOnly _printTip As New ToolTip()
    Private _birthCard As CardPanel
    Private _mode As String = AppMenus.DetailedKey

    Private NotInheritable Class GridSlot
        Public Host As Control
        Public Span As Integer
    End Class

    ''' <summary>Raised when Exit is clicked.</summary>
    Public Event ExitRequested As EventHandler
    ''' <summary>Raised when search should open.</summary>
    Public Event SearchRequested As EventHandler
    ''' <summary>Raised when Generate should run the existing calculation.</summary>
    Public Event RunRequested(request As RunRequest)
    ''' <summary>Raised when Print should open the stored Varsh Phal report.</summary>
    Public Event PrintRequested(kind As String)
    ''' <summary>Raised when Varsh Phal inputs no longer match the stored report.</summary>
    Public Event RecordChanged As EventHandler
    ''' <summary>Raised when the selected report type changes.</summary>
    Public Event ModeChanged(key As String)
    ''' <summary>Raised when a status line should change.</summary>
    Public Event StatusChanged(text As String)
    ''' <summary>Raised when Add or Edit Place should open the existing place screen.</summary>
    Public Event PlaceRequested(line As String)

    ''' <summary>Creates the shared form on Detailed Horoscope.</summary>
    Public Sub New(places As IReadOnlyList(Of String))
        Me.New(places, AppMenus.DetailedKey)
    End Sub

    ''' <summary>Creates the shared form with this report already selected.</summary>
    Public Sub New(places As IReadOnlyList(Of String), mode As String)
        _places.AddRange(EntryFields.EnsurePlaces(places))
        _femaleCard = FemaleCard()
        Dock = DockStyle.Fill
        BackColor = Theme.Window
        Build()
        Defaults()
        SelectMode(If(mode = "", AppMenus.DetailedKey, mode), False)
    End Sub

    ''' <summary>The report type now selected.</summary>
    Public ReadOnly Property Mode As String
        Get
            Return _mode
        End Get
    End Property

    ''' <summary>The stored report this screen can print.</summary>
    Public ReadOnly Property ReportKind As String Implements IPrintableView.PrintableKind
        Get
            If _mode = AppMenus.VarshKey Then
                If ReportShelf.Ready("VARSH", RecordKey()) Then Return "VARSH"
                Return ""
            End If
            Dim kind = HoroscopeEntryMode.KindOf(_mode)
            If kind <> "" AndAlso ReportShelf.HasText(kind) Then Return kind
            Return ""
        End Get
    End Property

    Public Function PreparePrintKind() As String Implements IPrintableView.PreparePrintKind
        Return ReportKind
    End Function

    ''' <summary>Reads the place table again after Atlas adds, edits, or the sheet deletes a place.</summary>
    Public Sub ReloadPlaces()
        Dim male = _place.Text
        Dim female = _girlPlace.Text
        _places.Clear()
        Try
            _places.AddRange(PlaceCatalog.LoadLines())
        Catch ex As Exception
            _error.Text = ex.Message
            Return
        End Try
        _place.Lines = _places
        _girlPlace.Lines = _places
        _place.Text = male
        _girlPlace.Text = female
    End Sub

    ''' <summary>Enables Print only when this Varsh Phal reading is stored.</summary>
    Public Sub RefreshPrintState()
        _print.Enabled = ReportKind <> ""
        Dim reason = If(_print.Enabled, "Print the report", "Generate a report first")
        _print.AccessibleDescription = reason
        _printTip.SetToolTip(_print, reason)
    End Sub

    ''' <summary>Copies a found record onto the shared birth fields.</summary>
    Public Sub ApplyFound(hit As SearchHit)
        If hit Is Nothing Then Return
        _name.Text = hit.PersonName
        _born.Text = hit.BirthDate
        _notes.Text = hit.Reference
        _serial.Text = hit.Serial
        If hit.Gender.StartsWith("F", StringComparison.OrdinalIgnoreCase) Then _femaleSex.Checked = True Else _male.Checked = True
        ApplyClock(hit.BirthTime)
        SelectPlace(_place, hit.Place)
    End Sub

    Private Sub Build()
        Dim root As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 1, .RowCount = 3, .BackColor = Theme.Window, .Padding = New Padding(Theme.Px(Me, 24), Theme.Px(Me, 8), Theme.Px(Me, 24), Theme.Px(Me, 8))}
        root.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        root.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
        root.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        root.Controls.Add(Header(), 0, 0)
        root.Controls.Add(Columns(), 0, 1)
        root.Controls.Add(Footer(), 0, 2)
        Controls.Add(root)
    End Sub

    Private Function Header() As Control
        Dim row As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 3, .BackColor = Theme.Window}
        row.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        row.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        row.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        Dim titles As New TableLayoutPanel With {.AutoSize = True, .ColumnCount = 1, .RowCount = 2, .BackColor = Theme.Window, .Margin = New Padding(0, 0, 16, 0)}
        titles.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        titles.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        Dim heading As New Label With {.Text = "Common Horoscope Data Entry", .Font = Theme.PageTitle, .ForeColor = Theme.TextPrimary, .AutoSize = True, .Margin = New Padding(0)}
        Dim subtitle As New Label With {.Text = "Select a report type. Only its controls are shown.", .Font = Theme.Subtitle, .ForeColor = Theme.TextMuted, .AutoSize = True, .Margin = New Padding(0, 2, 0, 0)}
        titles.Controls.Add(heading, 0, 0)
        titles.Controls.Add(subtitle, 0, 1)
        Dim actions As New FlowLayoutPanel With {.AutoSize = True, .FlowDirection = FlowDirection.LeftToRight, .WrapContents = False, .BackColor = Theme.Window, .Padding = New Padding(0, 12, 0, 0)}
        Dim tools As New FlowLayoutPanel With {.Dock = DockStyle.Fill, .FlowDirection = FlowDirection.RightToLeft, .WrapContents = False, .BackColor = Theme.Window, .Padding = New Padding(0, 12, 0, 0)}
        Dim search As New SearchBox With {.Width = 180, .Margin = New Padding(8, 0, 0, 0)}
        AddHandler search.Editor.Click, Sub() RaiseEvent SearchRequested(Me, EventArgs.Empty)
        _dataFile.Text = "Data File"
        _showTitle.Text = "ShowTitle etc."
        _showTitle.Margin = New Padding(8, 6, 0, 0)
        _dataFile.Margin = New Padding(8, 6, 0, 0)
        _refill.Text = "Refill Previous Data"
        _refill.Role = ButtonRole.Secondary
        _refill.Width = 188
        _refill.Height = 36
        _refill.Margin = New Padding(0, 0, 8, 0)
        _refill.AccessibleName = "Refill Previous Data"
        _refresh.Text = "Refresh"
        _refresh.Role = ButtonRole.Secondary
        _refresh.Glyph = Glyph.Refresh
        _refresh.Width = 110
        _refresh.Height = 36
        _refresh.Margin = New Padding(0)
        _refresh.AccessibleName = "Refresh"
        AddHandler _refill.Click, AddressOf RefillPrevious
        AddHandler _refresh.Click, Sub() Defaults()
        actions.Controls.Add(_refill)
        actions.Controls.Add(_refresh)
        tools.Controls.Add(search)
        tools.Controls.Add(_showTitle)
        tools.Controls.Add(_dataFile)
        row.Controls.Add(titles, 0, 0)
        row.Controls.Add(actions, 1, 0)
        row.Controls.Add(tools, 2, 0)
        Return row
    End Function

    Private Function Columns() As Control
        _columns.Dock = DockStyle.Top
        _columns.AutoSize = True
        _columns.AutoSizeMode = AutoSizeMode.GrowAndShrink
        _columns.ColumnCount = 2
        _columns.BackColor = Theme.Window
        _columns.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 60))
        _columns.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 40))
        _columns.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        _columns.Controls.Add(BirthCard(), 0, 0)
        _middle.Dock = DockStyle.Top
        _middle.AutoSize = True
        _middle.AutoSizeMode = AutoSizeMode.GrowAndShrink
        _middle.BackColor = Theme.Window
        _femaleCard.Dock = DockStyle.Top
        _middle.Controls.Add(_femaleCard)
        _columns.Controls.Add(_middle, 1, 0)
        Dim scroll As New Panel With {.Dock = DockStyle.Fill, .AutoScroll = True, .BackColor = Theme.Window}
        scroll.Controls.Add(_columns)
        AddHandler scroll.Resize, Sub() FitColumns()
        Return scroll
    End Function

    Private Function BirthCard() As CardPanel
        Dim card As New CardPanel With {.Dock = DockStyle.Top, .AutoSize = True, .AutoSizeMode = AutoSizeMode.GrowAndShrink, .Margin = New Padding(0, 0, 16, 0)}
        _birthCard = card
        card.Title = "Detailed Horoscope — Birth Details"
        _name.Height = Theme.InputHeight
        _father.Height = Theme.InputHeight
        _year.Height = Theme.InputHeight
        _year.Width = 120
        _place.Height = Theme.InputHeight
        _serial.Width = 120
        _prashan.Text = "Include Prashan Kundli"
        _prashan.Dock = DockStyle.Top
        _male.Text = "Male"
        _femaleSex.Text = "Female"
        _male.Width = 80
        _femaleSex.Width = 90
        _male.GroupKey = "shared-sex"
        _femaleSex.GroupKey = "shared-sex"
        _am.Text = "AM"
        _pm.Text = "PM"
        _am.Width = 52
        _pm.Width = 52
        _am.GroupKey = "shared-ampm"
        _pm.GroupKey = "shared-ampm"
        _lalJanam.Text = "Janam Kundli"
        _lalVarsh.Text = "Varsh Kundli"
        _lalJanam.Width = 130
        _lalVarsh.Width = 130
        _lalJanam.GroupKey = "lal-choice"
        _lalVarsh.GroupKey = "lal-choice"
        _temp.Text = "Temp"
        _language.SetItems(New String() {"Hindi", "Punjabi", "English"})
        _language.Width = 220
        _language.Height = 32
        _hour.SetItems(EntryFields.Hours())
        _minute.SetItems(EntryFields.Minutes())
        _place.Lines = _places
        _place.LoadLines = AddressOf CurrentPlaces
        AddHandler _place.PlaceRequested, Sub(line As String) RaiseEvent PlaceRequested(line)
        AddHandler _place.ValueChanged, AddressOf NoteChange
        _boyRecords.Dock = DockStyle.Top
        _boyRecords.Height = Theme.InputHeight
        FillHost(_fatherHost, "Father's Name", _father)
        FillHost(_yearHost, "Year", _year)
        FillHost(_languageHost, "Language", _language)
        Dim lalRow As New FlowLayoutPanel With {.Height = 32, .WrapContents = False, .BackColor = Theme.Card}
        lalRow.Controls.Add(_lalJanam)
        lalRow.Controls.Add(_lalVarsh)
        FillHost(_lalHost, "Lal Kitab", lalRow)
        FillHost(_serialHost, "Sr. No.", _serial)
        _saveYes.Text = "Save Yes"
        _saveNo.Text = "Save No"
        _saveYes.Width = 100
        _saveNo.Width = 100
        _saveYes.GroupKey = "shared-save"
        _saveNo.GroupKey = "shared-save"
        Dim saveRow As New FlowLayoutPanel With {.Height = 32, .WrapContents = False, .BackColor = Theme.Card}
        saveRow.Controls.Add(_saveYes)
        saveRow.Controls.Add(_saveNo)
        saveRow.Controls.Add(_temp)
        FillHost(_saveHost, "Save birth data", saveRow)
        _notes.Multiline = True
        _notes.Height = Theme.Px(Me, 72)
        _notes.Placeholder = "Reference"
        FillHost(_notesHost, "Reference", _notes)
        _notes.Editor.ScrollBars = ScrollBars.None
        AddHandler _notes.Editor.TextChanged, Sub() _notes.Editor.ScrollBars = If(_notes.Text.Length > 120, ScrollBars.Vertical, ScrollBars.None)
        Slot(_serialHost, 3)
        Slot(_saveHost, 9)
        Slot(Block("Name *", _name), 6)
        Slot(Block("Gender *", SexRow()), 6)
        Slot(_fatherHost, 6)
        Slot(WhenRow("Date of birth (dd.mm.yyyy) *", _born, "Time of birth (hh.mm) *", TimeRow()), 12)
        Slot(PlaceRow("Place *", _place), 12)
        Slot(_notesHost, 12)
        Slot(_yearHost, 6)
        Slot(_languageHost, 6)
        Slot(_lalHost, 12)
        Slot(_prashan, 12)
        Slot(_boyRecords, 12)
        card.Body.Controls.Add(_birthGrid)
        AddHandler _boyRecords.SelectedIndexChanged, Sub() ApplyRecord(_boyRecords.SelectedText, True)
        AddHandler _name.ValueChanged, AddressOf NoteChange
        AddHandler _born.ValueChanged, AddressOf NoteChange
        AddHandler _hour.SelectedIndexChanged, AddressOf NoteChange
        AddHandler _minute.SelectedIndexChanged, AddressOf NoteChange
        AddHandler _am.CheckedChanged, AddressOf NoteChange
        AddHandler _pm.CheckedChanged, AddressOf NoteChange
        AddHandler _place.ValueChanged, AddressOf NoteChange
        AddHandler _language.SelectedIndexChanged, AddressOf NoteChange
        AddHandler _year.ValueChanged, AddressOf NoteChange
        Return card
    End Function

    Private Function TopicCard() As Panel
        Dim card As New CardPanel With {.Dock = DockStyle.Top, .Margin = New Padding(8, 0, 0, 0), .AutoSize = True}
        card.Title = "Horoscope topics"
        Dim links As New FlowLayoutPanel With {.Dock = DockStyle.Top, .Height = 28, .FlowDirection = FlowDirection.RightToLeft, .WrapContents = False, .BackColor = Theme.Card}
        Dim selectAll As New LinkLabel With {.Text = "Select all", .AutoSize = True, .LinkColor = Theme.Primary, .Margin = New Padding(8, 4, 0, 0)}
        Dim clear As New LinkLabel With {.Text = "Clear", .AutoSize = True, .LinkColor = Theme.Primary, .Margin = New Padding(8, 4, 0, 0)}
        AddHandler selectAll.Click, Sub() SelectAllTopics()
        AddHandler clear.Click, Sub() ClearAllTopics()
        links.Controls.Add(selectAll)
        links.Controls.Add(clear)
        Dim grid As New FlowLayoutPanel With {.Dock = DockStyle.Top, .FlowDirection = FlowDirection.TopDown, .WrapContents = False, .AutoSize = True, .AutoSizeMode = AutoSizeMode.GrowAndShrink, .BackColor = Theme.Card}
        Dim groups = New String()() {
            New String() {"Health", "+HEALTH", "-HEALTH"},
            New String() {"Nature", "+NATURE", "-NATURE"},
            New String() {"Study", "+STUDY", "-STUDY"},
            New String() {"Career", "+CAREER", "-CAREER"},
            New String() {"Marriage", "+MARRIAGE", "-MARRIAGE"},
            New String() {"Children", "+CHILDREN", "-CHILDREN"},
            New String() {"Wealth", "+WEALTH", "-WEALTH"},
            New String() {"Property", "+PROPERTY", "-PROPERTY"},
            New String() {"Other", "FATHER", "MOTHER", "MISC", "RELATIONS", "NOTHING"}
        }
        Dim group As String()
        For Each group In groups
            Dim line As New FlowLayoutPanel With {.AutoSize = True, .AutoSizeMode = AutoSizeMode.GrowAndShrink, .WrapContents = group(0) = "Other", .BackColor = Theme.Card, .Margin = New Padding(0, 2, 0, 2)}
            Dim heading As New Label With {.Text = group(0), .Font = Theme.LabelFont, .ForeColor = Theme.TextPrimary, .AutoSize = True, .Margin = New Padding(0, 6, 12, 0), .MinimumSize = New Size(88, 0)}
            line.Controls.Add(heading)
            Dim index As Integer
            For index = 1 To group.Length - 1
                Dim caption = group(index)
                Dim box As New ModernCheckBox With {.Text = caption, .AutoSize = True, .Height = 28, .HighlightWhenChecked = True, .Margin = New Padding(0, 2, 12, 0)}
                If caption = EntryFields.TopicHealth Then box.Checked = True
                AddHandler box.CheckedChanged, AddressOf TopicChanged
                _topics.Add(box)
                line.Controls.Add(box)
            Next
            grid.Controls.Add(line)
        Next
        AddHandler card.Body.SizeChanged, Sub()
                                               Dim inner = Math.Max(40, card.Body.ClientSize.Width - card.Body.Padding.Horizontal)
                                               grid.Width = inner
                                               Dim line As Control
                                               For Each line In grid.Controls
                                                   line.MaximumSize = New Size(inner, 0)
                                                   line.Width = inner
                                               Next
                                           End Sub
        card.Body.Controls.Add(grid)
        card.Body.Controls.Add(links)
        Return card
    End Function

    Private Sub TopicChanged(sender As Object, e As EventArgs)
        Dim box = TryCast(sender, ModernCheckBox)
        If box Is Nothing OrElse Not box.Checked Then Return
        Dim other As ModernCheckBox
        If box.Text = "NOTHING" Then
            For Each other In _topics
                If other IsNot box Then other.Checked = False
            Next
        Else
            For Each other In _topics
                If other.Text = "NOTHING" Then other.Checked = False
            Next
        End If
    End Sub

    ''' <summary>Checks every topic except Nothing.</summary>
    Public Sub SelectAllTopics()
        Dim box As ModernCheckBox
        For Each box In _topics
            box.Checked = box.Text <> "NOTHING"
        Next
    End Sub

    ''' <summary>Clears every topic.</summary>
    Public Sub ClearAllTopics()
        Dim box As ModernCheckBox
        For Each box In _topics
            box.Checked = False
        Next
    End Sub

    ''' <summary>Runs Refill Previous Data.</summary>
    Public Sub RunRefill()
        RefillPrevious(Me, EventArgs.Empty)
    End Sub

    ''' <summary>Restores the default birth values.</summary>
    Public Sub ClearForm()
        Defaults()
    End Sub

    ''' <summary>Runs Generate.</summary>
    Public Sub RunGenerate()
        Generate(Me, EventArgs.Empty)
    End Sub

    ''' <summary>Turns the Data file option on or off.</summary>
    Public Sub ToggleDataFile()
        _dataFile.Checked = Not _dataFile.Checked
    End Sub

    ''' <summary>Turns the Show title option on or off.</summary>
    Public Sub ToggleShowTitle()
        _showTitle.Checked = Not _showTitle.Checked
    End Sub

    Private Function FemaleCard() As Panel
        Dim card As New CardPanel With {.Dock = DockStyle.Top, .AutoSize = True, .AutoSizeMode = AutoSizeMode.GrowAndShrink, .Margin = New Padding(0, 0, 16, 0)}
        card.Title = "Female Data Entry"
        Dim stack As New Panel With {.Dock = DockStyle.Top, .AutoSize = True, .AutoSizeMode = AutoSizeMode.GrowAndShrink, .BackColor = Theme.Card}
        _girlName.Height = Theme.InputHeight
        _girlBorn.Height = Theme.InputHeight
        _girlHour.SetItems(EntryFields.Hours())
        _girlMinute.SetItems(EntryFields.Minutes())
        _girlPlace.Height = Theme.InputHeight
        _girlAm.Text = "AM"
        _girlPm.Text = "PM"
        _girlAm.Width = 52
        _girlPm.Width = 52
        _girlAm.GroupKey = "girl-ampm"
        _girlPm.GroupKey = "girl-ampm"
        _girlPlace.Lines = _places
        _girlPlace.LoadLines = AddressOf CurrentPlaces
        AddHandler _girlPlace.PlaceRequested, Sub(line As String) RaiseEvent PlaceRequested(line)
        _girlRecords.Height = Theme.InputHeight
        _girlRecords.Dock = DockStyle.Top
        _rashiwise.Text = "Muhuratas Rashiwise"
        _withoutRashi.Text = "Muh. without Rashi"
        _rashiwise.Height = 28
        _withoutRashi.Height = 28
        _rashiwise.Width = 220
        _withoutRashi.Width = 220
        Dim flags As New FlowLayoutPanel With {.Dock = DockStyle.Top, .Height = 64, .FlowDirection = FlowDirection.TopDown, .WrapContents = False, .BackColor = Theme.Card}
        flags.Controls.Add(_rashiwise)
        flags.Controls.Add(_withoutRashi)
        Dim save As New ModernButton With {.Text = "Save Female Data", .Role = ButtonRole.Primary, .Width = 170, .Height = 34, .Dock = DockStyle.Top}
        Dim saveMale As New ModernButton With {.Text = "Save Male Data", .Role = ButtonRole.Secondary, .Width = 150, .Height = 34, .Dock = DockStyle.Top}
        _saveState.Dock = DockStyle.Top
        _saveState.Height = 24
        _saveState.ForeColor = Theme.TextMuted
        _saveState.Font = Theme.Small
        _saveState.Text = "Female record is not saved yet."
        AddHandler save.Click, Sub() SaveSide(False)
        AddHandler saveMale.Click, Sub() SaveSide(True)
        AddHandler _girlRecords.SelectedIndexChanged, Sub() ApplyRecord(_girlRecords.SelectedText, False)
        AddHandler _rashiwise.CheckedChanged, Sub()
                                                   If _rashiwise.Checked Then _withoutRashi.Checked = False
                                               End Sub
        AddHandler _withoutRashi.CheckedChanged, Sub()
                                                      If _withoutRashi.Checked Then _rashiwise.Checked = False
                                                  End Sub
        stack.Controls.Add(_saveState)
        stack.Controls.Add(save)
        stack.Controls.Add(saveMale)
        stack.Controls.Add(flags)
        stack.Controls.Add(_girlRecords)
        stack.Controls.Add(PlaceRow("Place", _girlPlace))
        stack.Controls.Add(WhenRow("Date of Birth (dd.mm.yyyy)", _girlBorn, "Time (hh.mm)", GirlTime()))
        stack.Controls.Add(Block("Female Name", _girlName))
        card.Body.Controls.Add(stack)
        Return card
    End Function

    Private Function QuickCard() As CardPanel
        Dim card As New CardPanel With {.Dock = DockStyle.Fill, .Margin = New Padding(8, 0, 0, 0)}
        card.Title = "Quick Actions"
        Dim refill As New ModernButton With {.Text = "Refill Previous Data", .Role = ButtonRole.Secondary, .Dock = DockStyle.Top, .Height = 40}
        Dim note As New Label With {
            .Text = "Refill reads Refill_Horo.Txt and Refill_Match.Txt. It can change the selected report.",
            .Dock = DockStyle.Top,
            .Height = 72,
            .Padding = New Padding(8),
            .BackColor = Theme.InfoFill,
            .ForeColor = Theme.TextMuted,
            .Font = Theme.Small
        }
        Dim notes As New Panel With {.Dock = DockStyle.Fill, .BackColor = Theme.Card, .Padding = New Padding(0, 8, 0, 0)}
        _notes.Multiline = True
        _notes.Dock = DockStyle.Fill
        _notes.Placeholder = "Reference"
        notes.Controls.Add(_notes)
        AddHandler refill.Click, AddressOf RefillPrevious
        card.Body.Controls.Add(notes)
        card.Body.Controls.Add(note)
        card.Body.Controls.Add(refill)
        Return card
    End Function

    Private Function Footer() As Control
        Dim row As New TableLayoutPanel With {.Dock = DockStyle.Top, .AutoSize = True, .AutoSizeMode = AutoSizeMode.GrowAndShrink, .ColumnCount = 3, .RowCount = 1, .BackColor = Theme.Card, .Padding = New Padding(0, 8, 0, 0)}
        row.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        row.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        row.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        row.RowStyles.Add(New RowStyle(SizeType.Absolute, 44))
        AddHandler row.Paint, Sub(sender, args)
                                   Using pen As New Pen(Theme.CardBorder)
                                       args.Graphics.DrawLine(pen, 0, 0, row.Width, 0)
                                   End Using
                               End Sub
        _printTip.ShowAlways = True
        _printTip.SetToolTip(_print, "Generate a report first")
        Dim leave As New ModernButton With {.Text = "Exit", .Role = ButtonRole.Secondary, .Width = 100, .Height = 36, .Margin = New Padding(0, 4, 16, 0)}
        Dim ok As New ModernButton With {.Text = "Generate (OK)", .Role = ButtonRole.Primary, .Width = 140, .Height = 36, .Margin = New Padding(8, 4, 0, 0)}
        _print.Text = "Print"
        _print.Role = ButtonRole.Secondary
        _print.Width = 100
        _print.Height = 36
        _print.Margin = New Padding(0, 4, 0, 0)
        _error.AutoSize = True
        _error.ForeColor = Theme.Error
        _error.Font = Theme.Small
        _error.Dock = DockStyle.Fill
        _error.TextAlign = ContentAlignment.MiddleLeft
        Dim actions As New FlowLayoutPanel With {.AutoSize = True, .AutoSizeMode = AutoSizeMode.GrowAndShrink, .FlowDirection = FlowDirection.LeftToRight, .WrapContents = False, .Margin = Padding.Empty, .BackColor = Theme.Card}
        actions.Controls.Add(_print)
        actions.Controls.Add(ok)
        AddHandler leave.Click, Sub() RaiseEvent ExitRequested(Me, EventArgs.Empty)
        AddHandler ok.Click, AddressOf Generate
        AddHandler _print.Click, Sub() RaiseEvent PrintRequested(If(ReportKind, ""))
        row.Controls.Add(leave, 0, 0)
        row.Controls.Add(_error, 1, 0)
        row.Controls.Add(actions, 2, 0)
        Return row
    End Function

    Private Sub Defaults()
        _name.Text = "Native"
        _male.Checked = True
        _am.Checked = True
        _saveYes.Checked = True
        _showTitle.Checked = True
        _lalJanam.Checked = True
        _born.Text = FormDefaults.Today()
        ApplyNow(_hour, _minute, _am, _pm)
        _year.Text = Date.Today.Year.ToString()
        _language.SelectedIndex = 2
        _father.Text = ""
        _serial.Text = ""
        _notes.Text = ""
        _temp.Checked = False
        _dataFile.Checked = False
        _prashan.Checked = False
        _rashiwise.Checked = False
        _withoutRashi.Checked = False
        _place.Lines = _places
        _girlPlace.Lines = _places
        _place.Text = FormDefaults.Patiala(_places)
        _girlName.Text = "Native"
        _girlBorn.Text = FormDefaults.Today()
        ApplyNow(_girlHour, _girlMinute, _girlAm, _girlPm)
        _girlPlace.Text = FormDefaults.Patiala(_places)
        LoadRecords()
    End Sub

    Private Sub SelectMode(mode As String, tell As Boolean)
        _mode = mode
        Dim detailed = HoroscopeEntryMode.ShowsDetailedExtras(mode)
        Dim match = HoroscopeEntryMode.ShowsFemale(mode)
        If _birthCard IsNot Nothing Then _birthCard.Title = CardHeading(mode)
        Engage(_prashan, HoroscopeEntryMode.ShowsPrashan(mode))
        Engage(_fatherHost, HoroscopeEntryMode.ShowsFather(mode))
        Engage(_yearHost, HoroscopeEntryMode.ShowsYear(mode))
        Engage(_languageHost, HoroscopeEntryMode.ShowsLanguage(mode))
        Engage(_lalHost, HoroscopeEntryMode.ShowsLalChoice(mode))
        Engage(_serialHost, detailed)
        Engage(_saveHost, detailed)
        Engage(_dataFile, detailed OrElse match)
        Engage(_showTitle, detailed OrElse match)
        Engage(_boyRecords, match)
        If detailed Then EnsureTopicCard()
        If _topicCard IsNot Nothing Then Engage(_topicCard, detailed)
        Engage(_femaleCard, match)
        Engage(_notesHost, detailed)
        _middle.Visible = detailed OrElse match
        Engage(_print, mode = AppMenus.VarshKey OrElse mode = AppMenus.DetailedKey OrElse mode = AppMenus.MediumKey)
        FitColumns()
        ReflowBirth()
        _error.Text = ""
        RefreshPrintState()
        If tell Then
            RaiseEvent ModeChanged(mode)
            RaiseEvent RecordChanged(Me, EventArgs.Empty)
        End If
    End Sub

    ''' <summary>Detailed topics are heavy. Build them only the first time Detailed is selected.</summary>
    Private Sub EnsureTopicCard()
        If _topicCard IsNot Nothing Then Return
        _topicCard = TopicCard()
        _topicCard.Dock = DockStyle.Top
        _middle.Controls.Add(_topicCard)
    End Sub

    Private Shared Function CardHeading(mode As String) As String
        Select Case mode
            Case AppMenus.KundliKey
                Return "Kundli - Birth Details"
            Case AppMenus.MediumKey
                Return "Medium Horoscope - Birth Details"
            Case AppMenus.MatchKey
                Return "Male Data Entry"
            Case AppMenus.VarshKey
                Return "Varsh Phal - Birth Details"
            Case AppMenus.LalKey
                Return "Lal Kitab - Birth Details"
            Case Else
                Return "Detailed Horoscope - Birth Details"
        End Select
    End Function

    Private Sub Generate(sender As Object, e As EventArgs)
        _error.Text = ""
        If Not ReadyBirth(True) Then Return
        If _mode = AppMenus.MatchKey AndAlso Not ReadyGirl() Then Return
        RaiseEvent StatusChanged("Working...")
        RaiseEvent RunRequested(CurrentRequest())
        RefreshPrintState()
    End Sub

    Private Function CurrentRequest() As RunRequest
        Dim request As New RunRequest With {
            .Kind = HoroscopeEntryMode.KindOf(_mode),
            .Name = _name.Text.Trim(),
            .Father = If(HoroscopeEntryMode.ShowsFather(_mode), _father.Text.Trim(), ""),
            .BirthDate = _born.Text.Trim(),
            .BirthTime = _hour.SelectedText & "." & _minute.SelectedText,
            .Morning = Not _pm.Checked,
            .Male = Not _femaleSex.Checked,
            .Place = _place.Text.Trim(),
            .Nick = If(_mode = AppMenus.VarshKey, _year.Text.Trim(), ""),
            .Language = If(HoroscopeEntryMode.ShowsLanguage(_mode), _language.SelectedIndex, 2),
            .SpecialNo = _mode = AppMenus.KundliKey AndAlso _prashan.Checked,
            .ShowTitle = _showTitle.Checked,
            .Temp = _mode = AppMenus.DetailedKey AndAlso _temp.Checked,
            .SaveRecord = _mode = AppMenus.DetailedKey AndAlso (_saveYes.Checked OrElse _dataFile.Checked),
            .Reference = If(_mode = AppMenus.DetailedKey, _notes.Text, ""),
            .Serial = If(_mode = AppMenus.DetailedKey, _serial.Text.Trim(), ""),
            .LalJanam = HoroscopeEntryMode.ShowsLalChoice(_mode) AndAlso _lalJanam.Checked
        }
        If _mode = AppMenus.MatchKey Then
            request.GirlName = _girlName.Text.Trim()
            request.GirlDate = _girlBorn.Text.Trim()
            request.GirlTime = GirlClock()
            request.GirlMorning = Not _girlPm.Checked
            request.GirlPlace = _girlPlace.Text.Trim()
            request.Rashiwise = _rashiwise.Checked
            request.WithoutRashi = _withoutRashi.Checked
        End If
        Return request
    End Function

    Private Function ReadyBirth(requirePlace As Boolean) As Boolean
        Dim born As Date
        If Not ModernDatePicker.TryParse(_born.Text, born) Then
            _error.Text = "Enter a date as dd.mm.yyyy"
            Return False
        End If
        If _hour.SelectedText = "" OrElse _minute.SelectedText = "" Then
            _error.Text = "Enter a time as hh.mm"
            Return False
        End If
        If requirePlace AndAlso _place.Text.Trim() = "" Then
            _error.Text = "Please Select Place of Birth from drop down List"
            Return False
        End If
        If _mode = AppMenus.MatchKey AndAlso _name.Text.Trim() = "" Then
            _error.Text = "Enter a name."
            Return False
        End If
        Return True
    End Function

    Private Function ReadyGirl() As Boolean
        _girlName.ErrorText = ""
        _girlBorn.ErrorText = ""
        _girlPlace.ErrorText = ""
        If _girlName.Text.Trim() = "" Then
            _girlName.ErrorText = "Enter a name."
            _error.Text = "Enter the female name."
            Return False
        End If
        Dim born As Date
        If Not ModernDatePicker.TryParse(_girlBorn.Text, born) Then
            _girlBorn.ErrorText = "Enter a date as dd.mm.yyyy"
            _error.Text = "Enter the female date as dd.mm.yyyy"
            Return False
        End If
        If _girlHour.SelectedText = "" OrElse _girlMinute.SelectedText = "" Then
            _error.Text = "Enter the female time as hh.mm"
            Return False
        End If
        If _girlPlace.Text.Trim() = "" Then
            _girlPlace.ErrorText = "Please Select Place of Birth from drop down List"
            _error.Text = "Please Select Place of Birth from drop down List"
            Return False
        End If
        Return True
    End Function

    Private Sub SaveSide(male As Boolean)
        If male Then
            If Not ReadyBirth(True) Then Return
        ElseIf Not ReadyGirl() Then
            Return
        End If
        Dim line = If(male, MaleLine(), GirlLine())
        Dim replace = False
        If MatchFiles.Exists(male, line.PersonName, line.BirthDate) Then
            Dim answer = MessageBox.Show(Me, MatchFiles.SimilarRecordMessage, "Match Making", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
            If answer <> DialogResult.Yes Then Return
            replace = True
        End If
        Try
            MatchFiles.Save(male, line, replace)
            LoadRecords()
            _saveState.Text = If(male, "Male record saved.", "Female record saved.")
            RaiseEvent StatusChanged(_saveState.Text)
        Catch ex As Exception
            _saveState.Text = ex.Message
            RaiseEvent StatusChanged(ex.Message)
        End Try
    End Sub

    Private Function MaleLine() As MatchFiles.MatchLine
        Return New MatchFiles.MatchLine With {
            .PersonName = _name.Text.Trim(),
            .BirthDate = _born.Text.Trim(),
            .BirthTime = _hour.SelectedText & "." & _minute.SelectedText & " " & If(_pm.Checked, "PM", "AM"),
            .Place = ShortPlace(_place.Text)
        }
    End Function

    Private Function GirlLine() As MatchFiles.MatchLine
        Return New MatchFiles.MatchLine With {
            .PersonName = _girlName.Text.Trim(),
            .BirthDate = _girlBorn.Text.Trim(),
            .BirthTime = GirlClock() & " " & If(_girlPm.Checked, "PM", "AM"),
            .Place = ShortPlace(_girlPlace.Text)
        }
    End Function

    Private Shared Function ShortPlace(text As String) As String
        Dim place = If(text, "").Trim()
        Dim comma = place.IndexOf(","c)
        If comma > 0 Then place = place.Substring(0, comma)
        Return place
    End Function

    Private Sub LoadRecords()
        FillRecordBox(_boyRecords, True)
        FillRecordBox(_girlRecords, False)
    End Sub

    Private Shared Sub FillRecordBox(box As ModernComboBox, male As Boolean)
        Dim lines As New List(Of String)()
        Dim row As MatchFiles.MatchLine
        For Each row In MatchFiles.Load(male)
            lines.Add(row.Display)
        Next
        box.SetItems(lines)
    End Sub

    Private Sub ApplyRecord(text As String, male As Boolean)
        If text = "" Then Return
        Dim parts = text.Split(","c)
        If parts.Length < 4 Then Return
        Dim clock = parts(2).Trim()
        Dim hourText = If(clock.Length >= 5, clock.Substring(0, 5), clock)
        If male Then
            _name.Text = parts(0)
            _born.Text = parts(1)
            ApplyClock(hourText)
            If clock.EndsWith("PM", StringComparison.OrdinalIgnoreCase) Then _pm.Checked = True Else _am.Checked = True
            SelectPlace(_place, parts(3).Trim())
        Else
            _girlName.Text = parts(0)
            _girlBorn.Text = parts(1)
            ApplyClockTo(hourText, _girlHour, _girlMinute)
            If clock.EndsWith("PM", StringComparison.OrdinalIgnoreCase) Then _girlPm.Checked = True Else _girlAm.Checked = True
            SelectPlace(_girlPlace, parts(3).Trim())
        End If
    End Sub

    Private Sub RefillPrevious(sender As Object, e As EventArgs)
        Dim detailed = False
        Dim kundli = False
        Dim filePath = FirstFile("Refill_Horo.Txt")
        If filePath <> "" Then
            Dim opened = False
            Try
                FileOpen(1, filePath, OpenMode.Input)
                opened = True
                Dim person = ""
                Dim father = ""
                Dim born = ""
                Dim clock = ""
                Dim place = ""
                Dim reference = ""
                Dim male = False
                Dim morning = False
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
                _father.Text = father
                _born.Text = born
                _notes.Text = reference
                If male Then _male.Checked = True Else _femaleSex.Checked = True
                If morning Then _am.Checked = True Else _pm.Checked = True
                ApplyClock(clock)
                SelectPlace(_place, place)
            Catch
            Finally
                If opened Then
                    Try
                        FileClose(1)
                    Catch
                    End Try
                End If
            End Try
        End If
        RefillMatch()
        If kundli Then
            SelectMode(AppMenus.KundliKey, True)
        ElseIf detailed Then
            SelectMode(AppMenus.DetailedKey, True)
        End If
        RaiseEvent StatusChanged("Previous data restored.")
    End Sub

    Private Sub RefillMatch()
        Dim filePath = FirstFile("Refill_Match.Txt")
        If filePath = "" Then Return
        Dim opened = False
        Try
            FileOpen(1, filePath, OpenMode.Input)
            opened = True
            Dim girlName = ""
            Dim girlDate = ""
            Dim ignored As Date
            Dim girlTime = ""
            Dim unused = ""
            Dim girlPlace = ""
            Input(1, girlName)
            Input(1, girlDate)
            Input(1, ignored)
            Input(1, girlTime)
            Input(1, unused)
            Input(1, girlPlace)
            _girlName.Text = girlName
            _girlBorn.Text = girlDate
            ApplyClockTo(If(girlTime.Length >= 5, girlTime.Substring(0, 5), girlTime), _girlHour, _girlMinute)
            If girlTime.EndsWith("PM", StringComparison.OrdinalIgnoreCase) Then _girlPm.Checked = True Else _girlAm.Checked = True
            SelectPlace(_girlPlace, girlPlace)
        Catch
        Finally
            If opened Then
                Try
                    FileClose(1)
                Catch
                End Try
            End If
        End Try
    End Sub

    Private Shared Function FirstFile(name As String) As String
        Dim here = IO.Path.Combine(Environment.CurrentDirectory, name)
        If IO.File.Exists(here) Then Return here
        Dim legacy = IO.Path.Combine("d:\NirmlaV2", name)
        If IO.File.Exists(legacy) Then Return legacy
        Return ""
    End Function

    Private Sub ApplyClock(clock As String)
        ApplyClockTo(clock, _hour, _minute)
    End Sub

    Private Shared Sub ApplyClockTo(clock As String, hourBox As ModernComboBox, minuteBox As ModernComboBox)
        Dim text = If(clock, "").Trim().Replace(":"c, "."c)
        Dim parts = text.Split("."c)
        Dim hour As Integer
        Dim minute As Integer
        If parts.Length < 2 OrElse Not Integer.TryParse(parts(0), hour) OrElse Not Integer.TryParse(parts(1), minute) Then Return
        If hour = 0 Then hour = 12
        If hour > 12 Then hour -= 12
        If hour >= 1 AndAlso hour <= 12 Then hourBox.SelectedIndex = hour - 1
        If minute >= 0 AndAlso minute <= 59 Then minuteBox.SelectedIndex = minute
    End Sub

    Private Function GirlClock() As String
        Return _girlHour.SelectedText & "." & _girlMinute.SelectedText
    End Function

    Private Function CurrentPlaces() As IReadOnlyList(Of String)
        Return _places
    End Function

    Private Shared Sub ApplyNow(hour As ModernComboBox, minute As ModernComboBox, am As ModernRadioButton, pm As ModernRadioButton)
        Dim clockHour As Integer
        Dim clockMinute As Integer
        Dim morning As Boolean
        FormDefaults.Clock(clockHour, clockMinute, morning)
        If hour IsNot Nothing AndAlso clockHour >= 1 AndAlso clockHour <= 12 Then hour.SelectedIndex = clockHour - 1
        If minute IsNot Nothing AndAlso clockMinute >= 0 AndAlso clockMinute <= 59 Then minute.SelectedIndex = clockMinute
        If morning Then am.Checked = True Else pm.Checked = True
    End Sub

    Private Sub SelectPlace(box As PlaceField, shortName As String)
        Dim line As String
        For Each line In _places
            If line.StartsWith(shortName.Trim() & ",", StringComparison.OrdinalIgnoreCase) Then
                box.Text = line
                Return
            End If
        Next
        If shortName <> "" Then box.Text = shortName
    End Sub

    Private Sub FitColumns()
        If _columns.ColumnStyles.Count < 2 OrElse _birthCard Is Nothing Then Return
        Dim detailed = HoroscopeEntryMode.ShowsDetailedExtras(_mode)
        Dim match = HoroscopeEntryMode.ShowsFemale(_mode)
        Dim wide = _columns.Parent Is Nothing OrElse _columns.Parent.ClientSize.Width >= 1100
        If wide OrElse Not _middle.Visible Then
            _columns.SetColumnSpan(_birthCard, 1)
            _columns.SetColumnSpan(_middle, 1)
            _columns.SetCellPosition(_middle, New TableLayoutPanelCellPosition(1, 0))
            _columns.ColumnStyles(0) = New ColumnStyle(SizeType.Percent, If(match, 50.0F, If(detailed, 60.0F, 100.0F)))
            _columns.ColumnStyles(1) = New ColumnStyle(SizeType.Percent, If(match, 50.0F, If(detailed, 40.0F, 0.0F)))
        Else
            If _columns.RowStyles.Count < 2 Then _columns.RowStyles.Add(New RowStyle(SizeType.AutoSize))
            _columns.ColumnStyles(0) = New ColumnStyle(SizeType.Percent, 100)
            _columns.ColumnStyles(1) = New ColumnStyle(SizeType.Percent, 0)
            _columns.SetColumnSpan(_birthCard, 2)
            _columns.SetColumnSpan(_middle, 2)
            _columns.SetCellPosition(_middle, New TableLayoutPanelCellPosition(0, 1))
        End If
        _birthCard.MaximumSize = If(_middle.Visible, Size.Empty, New Size(Theme.Px(_birthCard, 900), 0))
    End Sub

    Private Sub Slot(host As Control, span As Integer)
        _slots.Add(New GridSlot With {.Host = host, .Span = span})
    End Sub

    Private Sub ReflowBirth()
        _birthGrid.ResetGrid()
        Dim slot As GridSlot
        For Each slot In _slots
            _birthGrid.Place(slot.Host, slot.Span)
        Next
        _birthGrid.Height = _birthGrid.PreferredSize.Height
        If _birthCard IsNot Nothing Then _birthCard.Height = _birthCard.PreferredSize.Height
        _columns.PerformLayout()
    End Sub

    Private Function PlaceRow(caption As String, field As PlaceField) As Control
        Dim host As New Panel With {.Height = Theme.InputHeight + 28, .Dock = DockStyle.Top, .BackColor = Theme.Card}
        Dim label As New Label With {.Text = caption, .Font = Theme.LabelFont, .ForeColor = Theme.BodyText, .Dock = DockStyle.Top, .Height = 20}
        field.Dock = DockStyle.Top
        field.Height = Theme.InputHeight
        host.Controls.Add(field)
        host.Controls.Add(label)
        Return host
    End Function

    Private Sub NoteChange(sender As Object, e As EventArgs)
        RefreshPrintState()
        RaiseEvent RecordChanged(Me, EventArgs.Empty)
    End Sub

    Private Function RecordKey() As String
        Return ReportShelf.VarshKey(_name.Text, _born.Text, _hour.SelectedText & "." & _minute.SelectedText, Not _pm.Checked, Not _femaleSex.Checked, _place.Text, _year.Text, _language.SelectedIndex)
    End Function

    Private Function SexRow() As Control
        Dim row As New FlowLayoutPanel With {.Height = 32, .WrapContents = False, .BackColor = Theme.Card}
        row.Controls.Add(_male)
        row.Controls.Add(_femaleSex)
        Return row
    End Function

    Private Function WhenRow(dateCaption As String, dateField As Control, timeCaption As String, timeField As Control) As Control
        Dim row As New TableLayoutPanel With {.AutoSize = True, .AutoSizeMode = AutoSizeMode.GrowAndShrink, .ColumnCount = 2, .Dock = DockStyle.Top, .BackColor = Theme.Card}
        row.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        row.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50))
        row.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50))
        row.Controls.Add(Labeled(dateCaption, dateField), 0, 0)
        row.Controls.Add(Labeled(timeCaption, timeField), 1, 0)
        Return row
    End Function

    Private Shared Function Labeled(caption As String, field As Control) As Control
        Dim host As New Panel With {.Height = Theme.InputHeight + 24, .Dock = DockStyle.Fill, .BackColor = Theme.Card, .Margin = New Padding(0, 0, 16, 0)}
        Dim label As New Label With {.Text = caption, .Font = Theme.LabelFont, .ForeColor = Theme.BodyText, .AutoSize = False, .Height = 20, .Dock = DockStyle.Top}
        field.Dock = DockStyle.Top
        field.Height = Theme.InputHeight
        field.MinimumSize = New Size(72, Theme.InputHeight)
        host.Controls.Add(field)
        host.Controls.Add(label)
        Return host
    End Function

    Private Function PlaceActions(box As ModernTextBox, list As ListBox) As Control
        Dim row As New FlowLayoutPanel With {.Height = 36, .Dock = DockStyle.Top, .WrapContents = False, .BackColor = Theme.Card, .Padding = New Padding(0, 4, 0, 0)}
        Dim addPlace As New ModernButton With {.Text = "Add Place", .Role = ButtonRole.Secondary, .Width = 96, .Height = 28, .Margin = New Padding(0, 0, 6, 0)}
        Dim editPlace As New ModernButton With {.Text = "Edit Place", .Role = ButtonRole.Secondary, .Width = 96, .Height = 28, .Margin = New Padding(0, 0, 6, 0)}
        Dim deletePlace As New ModernButton With {.Text = "Delete Place", .Role = ButtonRole.Secondary, .Width = 108, .Height = 28}
        AddHandler addPlace.Click, Sub() RaiseEvent PlaceRequested("")
        AddHandler editPlace.Click, Sub() RaiseEvent PlaceRequested(ChosenPlace(box, list))
        AddHandler deletePlace.Click, Sub() DeleteChosenPlace(box, list)
        row.Controls.Add(addPlace)
        row.Controls.Add(editPlace)
        row.Controls.Add(deletePlace)
        Return row
    End Function

    Private Sub DeleteChosenPlace(box As ModernTextBox, list As ListBox)
        Dim line = ChosenPlace(box, list)
        Dim name = line.Split(","c)(0).Trim()
        If name = "" Then
            _error.Text = "Select a place from the list."
            Return
        End If
        Dim answer = MessageBox.Show(Me, "Are you sure to delete this record", "Place", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
        If answer <> DialogResult.Yes Then Return
        Try
            Dim removed = PlaceCatalog.DeletePlace(name)
            If removed = 0 Then
                _error.Text = "Place was not found."
                Return
            End If
            If box.Text.StartsWith(name & ",", StringComparison.OrdinalIgnoreCase) OrElse String.Equals(box.Text, name, StringComparison.OrdinalIgnoreCase) Then box.Text = ""
            ReloadPlaces()
            _error.Text = ""
            RaiseEvent StatusChanged("Place deleted.")
        Catch ex As Exception
            _error.Text = ex.Message
        End Try
    End Sub

    Private Shared Function ChosenPlace(box As ModernTextBox, list As ListBox) As String
        If list.SelectedItem IsNot Nothing Then Return CStr(list.SelectedItem)
        Return If(box.Text, "").Trim()
    End Function

    ''' <summary>Selects a report on this sheet and shows only that report's controls.</summary>
    Public Sub ChooseMode(mode As String)
        SelectMode(mode, True)
    End Sub

    Private Shared Sub Engage(panel As Control, active As Boolean)
        If panel Is Nothing Then Return
        panel.Visible = active
        panel.Enabled = active
        panel.TabStop = active
    End Sub

    Private Function TimeRow() As Control
        Return ClockRow(_hour, _minute, _am, _pm)
    End Function

    Private Function GirlTime() As Control
        Return ClockRow(_girlHour, _girlMinute, _girlAm, _girlPm)
    End Function

    Private Shared Function ClockRow(hour As ModernComboBox, minute As ModernComboBox, am As ModernRadioButton, pm As ModernRadioButton) As Control
        hour.Height = Theme.InputHeight
        minute.Height = Theme.InputHeight
        hour.MaximumSize = New Size(0, 0)
        minute.MaximumSize = New Size(0, 0)
        am.Text = "AM"
        pm.Text = "PM"
        am.Dock = DockStyle.Fill
        pm.Dock = DockStyle.Fill
        hour.Dock = DockStyle.Fill
        minute.Dock = DockStyle.Fill
        Dim row As New TableLayoutPanel With {.Height = Theme.InputHeight, .Dock = DockStyle.Fill, .ColumnCount = 4, .BackColor = Theme.Card, .Margin = New Padding(0)}
        row.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 30))
        row.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 30))
        row.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 20))
        row.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 20))
        row.Controls.Add(hour, 0, 0)
        row.Controls.Add(minute, 1, 0)
        row.Controls.Add(am, 2, 0)
        row.Controls.Add(pm, 3, 0)
        Return row
    End Function

    Private Shared Function Block(caption As String, field As Control) As Panel
        Dim host As New Panel With {.Height = Theme.InputHeight + 28, .Dock = DockStyle.Fill, .BackColor = Theme.Card}
        Dim label As New Label With {.Text = caption, .Font = Theme.LabelFont, .ForeColor = Theme.BodyText, .Dock = DockStyle.Top, .Height = 20, .Padding = New Padding(0, 0, 0, 4)}
        field.Dock = DockStyle.Top
        field.Height = Theme.InputHeight
        field.Margin = Padding.Empty
        host.Controls.Add(field)
        host.Controls.Add(label)
        host.MinimumSize = New Size(0, host.Height)
        Return host
    End Function

    Private Shared Sub FillHost(host As Panel, caption As String, field As Control)
        host.Dock = DockStyle.Fill
        host.BackColor = Theme.Card
        host.Padding = Padding.Empty
        host.Margin = Padding.Empty
        Dim label As New Label With {.Text = caption, .Font = Theme.LabelFont, .ForeColor = Theme.BodyText, .Dock = DockStyle.Top, .Height = 20, .Padding = New Padding(0, 0, 0, 4)}
        field.Dock = DockStyle.Top
        field.Margin = Padding.Empty
        If field.Height < Theme.InputHeight Then field.Height = Theme.InputHeight
        field.MinimumSize = New Size(80, field.Height)
        host.Controls.Add(field)
        host.Controls.Add(label)
        host.Height = 20 + field.Height + 4
        host.MinimumSize = New Size(0, host.Height)
    End Sub
End Class

''' <summary>Caption plus field. Reports its height even after the panel was hidden on another report.</summary>
Friend Class FieldHost
    Inherits Panel

    Public Sub New()
        BackColor = Theme.Card
        Margin = Padding.Empty
    End Sub

    Public Overrides Function GetPreferredSize(proposedSize As Size) As Size
        Dim height = Padding.Vertical
        Dim child As Control
        For Each child In Controls
            If Not child.Visible Then Continue For
            height += Math.Max(child.Height, child.MinimumSize.Height) + child.Margin.Vertical
        Next
        If height < MinimumSize.Height Then height = MinimumSize.Height
        Dim width = proposedSize.Width
        If width <= 0 Then width = Width
        Return New Size(Math.Max(width, 80), height)
    End Function
End Class

''' <summary>One report selector. Selected state uses a border and the caption, not colour alone.</summary>
Friend Class ReportModeButton
    Inherits Control

    Public Property ModeKey As String = ""
    Public Property Caption As String = ""
    Public Property Hint As String = ""
    Public Property GlyphText As String = ""
    Private _selected As Boolean
    Private _hover As Boolean

    Public Sub New()
        SetStyle(ControlStyles.AllPaintingInWmPaint Or ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw Or ControlStyles.UserPaint Or ControlStyles.Selectable, True)
        Height = 68
        Cursor = Cursors.Hand
        TabStop = True
        Margin = New Padding(0, 0, 8, 0)
    End Sub

    Public Property Selected As Boolean
        Get
            Return _selected
        End Get
        Set(value As Boolean)
            _selected = value
            Invalidate()
        End Set
    End Property

    Protected Overrides Sub OnClick(e As EventArgs)
        MyBase.OnClick(e)
    End Sub

    Protected Overrides Sub OnKeyDown(e As KeyEventArgs)
        If e.KeyCode = Keys.Space OrElse e.KeyCode = Keys.Enter Then
            OnClick(EventArgs.Empty)
            e.Handled = True
        End If
        MyBase.OnKeyDown(e)
    End Sub

    Protected Overrides Sub OnMouseEnter(e As EventArgs)
        _hover = True
        Invalidate()
        MyBase.OnMouseEnter(e)
    End Sub

    Protected Overrides Sub OnMouseLeave(e As EventArgs)
        _hover = False
        Invalidate()
        MyBase.OnMouseLeave(e)
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        Dim g = e.Graphics
        Theme.Quality(g)
        Dim fill = If(_selected, Theme.ActiveFill, If(_hover, Theme.HoverFill, Theme.Card))
        Dim border = If(_selected, Theme.Primary, Theme.CardBorder)
        Dim rect As New Rectangle(0, 0, Width - 1, Height - 1)
        Using brush As New SolidBrush(fill)
            g.FillRectangle(brush, rect)
        End Using
        Using pen As New Pen(border, If(_selected, 2.0F, 1.0F))
            g.DrawRectangle(pen, rect)
        End Using
        TextRenderer.DrawText(g, GlyphText, Theme.Icon(16), New Rectangle(8, 8, 24, 24), Theme.Primary, TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter)
        TextRenderer.DrawText(g, If(_selected, "Selected", ""), Theme.Small, New Rectangle(36, 6, Width - 42, 16), Theme.Primary, TextFormatFlags.Left)
        TextRenderer.DrawText(g, Caption, Theme.BodyStrong, New Rectangle(8, 28, Width - 16, 20), Theme.TextPrimary, TextFormatFlags.Left Or TextFormatFlags.EndEllipsis)
        TextRenderer.DrawText(g, Hint, Theme.Small, New Rectangle(8, 46, Width - 16, 16), Theme.TextMuted, TextFormatFlags.Left Or TextFormatFlags.EndEllipsis)
        If Focused Then ControlPaint.DrawFocusRectangle(g, New Rectangle(2, 2, Width - 5, Height - 5))
        AccessibleName = Caption
    End Sub
End Class
