Imports System.Collections.Generic
Imports System.Drawing
Imports System.Windows.Forms

''' <summary>Detailed Horoscope entry screen. Layout follows the detailed horoscope mockup.</summary>
Public Class DetailedHoroscopeEntryView
    Inherits UserControl

    Private ReadOnly _places As IReadOnlyList(Of String)
    Private ReadOnly _name As New ModernTextBox()
    Private ReadOnly _father As New ModernTextBox()
    Private ReadOnly _born As New ModernDatePicker()
    Private ReadOnly _hour As New ModernComboBox()
    Private ReadOnly _minute As New ModernComboBox()
    Private ReadOnly _place As New ModernTextBox()
    Private ReadOnly _placeList As New ListBox()
    Private ReadOnly _serial As New ModernTextBox()
    Private ReadOnly _notes As New ModernTextBox()
    Private ReadOnly _topicSearch As New SearchBox()
    Private ReadOnly _topicChecks As New List(Of ModernCheckBox)()
    Private ReadOnly _male As New ModernRadioButton()
    Private ReadOnly _female As New ModernRadioButton()
    Private ReadOnly _saveYes As New ModernRadioButton()
    Private ReadOnly _saveNo As New ModernRadioButton()
    Private ReadOnly _am As New ModernRadioButton()
    Private ReadOnly _pm As New ModernRadioButton()
    Private ReadOnly _temp As New ModernCheckBox()
    Private ReadOnly _dataFile As New ModernCheckBox()
    Private ReadOnly _showTitle As New ModernCheckBox()

    ''' <summary>Raised when Exit is clicked.</summary>
    Public Event ExitRequested As EventHandler
    ''' <summary>Raised when the header search box is used.</summary>
    Public Event SearchRequested As EventHandler
    ''' <summary>Raised when OK or Place should run the existing form.</summary>
    Public Event RunRequested(request As RunRequest)

    ''' <summary>Creates the entry screen.</summary>
    Public Sub New(places As IReadOnlyList(Of String))
        _places = EntryFields.EnsurePlaces(places)
        Dock = DockStyle.Fill
        BackColor = Theme.Window
        Font = Theme.Body
        Build()
    End Sub

    ''' <summary>True when Data File is checked.</summary>
    Public ReadOnly Property SaveDataFile As Boolean
        Get
            Return _dataFile.Checked
        End Get
    End Property

    ''' <summary>True when Show Title is checked.</summary>
    Public ReadOnly Property ShowTitle As Boolean
        Get
            Return _showTitle.Checked
        End Get
    End Property

    ''' <summary>True when the record is marked temporary.</summary>
    Public ReadOnly Property IsTemp As Boolean
        Get
            Return _temp.Checked
        End Get
    End Property

    Private Sub Build()
        Dim root As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 1,
            .RowCount = 3,
            .BackColor = Theme.Window,
            .Padding = New Padding(16, 12, 16, 8)
        }
        root.RowStyles.Add(New RowStyle(SizeType.Absolute, 84))
        root.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
        root.RowStyles.Add(New RowStyle(SizeType.Absolute, 168))

        root.Controls.Add(BuildHeader(), 0, 0)
        root.Controls.Add(BuildColumns(), 0, 1)
        root.Controls.Add(BuildFooter(), 0, 2)
        Controls.Add(root)

        _name.Text = "Native"
        _male.Checked = True
        _am.Checked = True
        _saveYes.Checked = True
        _showTitle.Checked = True
        _born.Text = "08.02.1981"
        _hour.SetItems(EntryFields.Hours())
        _hour.SelectedIndex = 6
        _minute.SetItems(EntryFields.Minutes())
        _minute.SelectedIndex = 47
        _place.TrailingGlyph = Glyph.Search
        _place.ShowClear = False
        EntryFields.BindPlaces(_placeList, _places, _place)
        AddHandler _place.ValueChanged, Sub() EntryFields.FilterPlaces(_placeList, _places, _place.Text)
        AddHandler _placeList.Click, Sub() TakePlace()
        AddHandler _placeList.KeyDown, Sub(sender As Object, e As KeyEventArgs)
                                            If e.KeyCode = Keys.Enter Then TakePlace()
                                        End Sub
        AddHandler _topicSearch.ValueChanged, AddressOf FilterTopics
    End Sub

    Private Function BuildHeader() As Control
        Dim row As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 2, .BackColor = Theme.Window}
        row.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 60))
        row.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 40))
        Dim title As New Panel With {.Dock = DockStyle.Fill, .BackColor = Theme.Window}
        Dim mark As New Label With {.Text = Glyph.Star, .Font = Theme.Icon(16), .ForeColor = Theme.Primary, .TextAlign = ContentAlignment.MiddleCenter, .Bounds = New Rectangle(0, 8, 36, 36)}
        Dim heading As New Label With {.Text = "Detailed Horoscope", .Font = Theme.PageTitle, .ForeColor = Theme.TextPrimary, .AutoSize = True, .Location = New Point(44, 4)}
        Dim subtitle As New Label With {.Text = "Enter birth details to generate and save horoscope data", .Font = Theme.Body, .ForeColor = Theme.TextMuted, .AutoSize = True, .Location = New Point(46, 40)}
        title.Controls.Add(mark)
        title.Controls.Add(heading)
        title.Controls.Add(subtitle)
        Dim tools As New FlowLayoutPanel With {.Dock = DockStyle.Fill, .FlowDirection = FlowDirection.RightToLeft, .WrapContents = False, .BackColor = Theme.Window, .Padding = New Padding(0, 16, 0, 0)}
        Dim search As New SearchBox With {.Width = 220, .Margin = New Padding(8, 0, 0, 0)}
        AddHandler search.Editor.Click, Sub() RaiseEvent SearchRequested(Me, EventArgs.Empty)
        _dataFile.Text = "Data File"
        _showTitle.Text = "ShowTitle etc."
        _showTitle.Margin = New Padding(12, 4, 8, 0)
        _dataFile.Margin = New Padding(12, 4, 0, 0)
        tools.Controls.Add(search)
        tools.Controls.Add(_showTitle)
        tools.Controls.Add(_dataFile)
        row.Controls.Add(title, 0, 0)
        row.Controls.Add(tools, 1, 0)
        Return row
    End Function

    Private Function BuildColumns() As Control
        Dim grid As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 3, .BackColor = Theme.Window}
        grid.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 36))
        grid.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 34))
        grid.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 30))
        grid.Controls.Add(BirthCard(), 0, 0)
        grid.Controls.Add(TopicCard(), 1, 0)
        grid.Controls.Add(ActionCard(), 2, 0)
        Return grid
    End Function

    Private Function BirthCard() As CardPanel
        Dim card As New CardPanel With {.Dock = DockStyle.Fill, .Margin = New Padding(0, 0, 8, 0)}
        card.HeaderGlyph = Glyph.Contact
        card.Title = "Birth Details"
        Dim body = card.Body
        Dim stack As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 1, .AutoScroll = True, .BackColor = Theme.Card}
        stack.RowStyles.Clear()
        stack.Controls.Add(EntryFields.Caption("Name"))
        Dim nameRow As New TableLayoutPanel With {.Dock = DockStyle.Top, .Height = 36, .ColumnCount = 2, .BackColor = Theme.Card}
        nameRow.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        nameRow.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 88))
        _name.Dock = DockStyle.Fill
        _temp.Text = "Temp"
        _temp.Dock = DockStyle.Fill
        nameRow.Controls.Add(_name, 0, 0)
        nameRow.Controls.Add(_temp, 1, 0)
        stack.Controls.Add(nameRow)
        stack.Controls.Add(EntryFields.Caption("Gender"))
        Dim sex As New FlowLayoutPanel With {.Dock = DockStyle.Top, .Height = 32, .WrapContents = False, .BackColor = Theme.Card}
        _male.Text = "Male"
        _female.Text = "Female"
        _male.Width = 80
        _female.Width = 90
        _male.GroupKey = "sex"
        _female.GroupKey = "sex"
        sex.Controls.Add(_male)
        sex.Controls.Add(_female)
        stack.Controls.Add(sex)
        stack.Controls.Add(EntryFields.Caption("Father's Name"))
        _father.Dock = DockStyle.Top
        _father.Height = Theme.InputHeight
        stack.Controls.Add(_father)
        stack.Controls.Add(EntryFields.Caption("Date of Birth (dd.mm.yyyy)"))
        Dim dateRow As New TableLayoutPanel With {.Dock = DockStyle.Top, .Height = 40, .ColumnCount = 4, .BackColor = Theme.Card}
        dateRow.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        dateRow.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 64))
        dateRow.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 64))
        dateRow.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 112))
        _born.Dock = DockStyle.Fill
        _hour.Dock = DockStyle.Fill
        _minute.Dock = DockStyle.Fill
        _am.Text = "AM"
        _pm.Text = "PM"
        _am.Width = 48
        _pm.Width = 48
        _am.GroupKey = "ampm"
        _pm.GroupKey = "ampm"
        Dim ampm As New FlowLayoutPanel With {.Dock = DockStyle.Fill, .WrapContents = False, .BackColor = Theme.Card}
        ampm.Controls.Add(_am)
        ampm.Controls.Add(_pm)
        dateRow.Controls.Add(_born, 0, 0)
        dateRow.Controls.Add(_hour, 1, 0)
        dateRow.Controls.Add(_minute, 2, 0)
        dateRow.Controls.Add(ampm, 3, 0)
        stack.Controls.Add(dateRow)
        stack.Controls.Add(EntryFields.Caption("Place"))
        _place.Dock = DockStyle.Top
        _place.Height = Theme.InputHeight
        stack.Controls.Add(_place)
        Dim placeRow As New TableLayoutPanel With {.Dock = DockStyle.Top, .Height = 132, .ColumnCount = 2, .BackColor = Theme.Card}
        placeRow.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 110))
        placeRow.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        Dim buttons As New FlowLayoutPanel With {.Dock = DockStyle.Fill, .FlowDirection = FlowDirection.TopDown, .WrapContents = False, .BackColor = Theme.Card}
        buttons.Controls.Add(PlaceCommand("Add Place"))
        buttons.Controls.Add(PlaceCommand("Del Place"))
        buttons.Controls.Add(PlaceCommand("Edit Place"))
        _placeList.Dock = DockStyle.Fill
        _placeList.BorderStyle = BorderStyle.FixedSingle
        _placeList.Font = Theme.Small
        _placeList.IntegralHeight = False
        placeRow.Controls.Add(buttons, 0, 0)
        placeRow.Controls.Add(_placeList, 1, 0)
        stack.Controls.Add(placeRow)
        stack.Controls.Add(EntryFields.Caption("Sr. No."))
        _serial.Width = 120
        _serial.Dock = DockStyle.Left
        stack.Controls.Add(_serial)
        body.Controls.Add(stack)
        Return card
    End Function

    Private Function TopicCard() As CardPanel
        Dim card As New CardPanel With {.Dock = DockStyle.Fill, .Margin = New Padding(8, 0, 8, 0)}
        card.HeaderGlyph = Glyph.Document
        card.Title = "Horoscope Topics"
        Dim body = card.Body
        _topicSearch.Placeholder = "Search topics..."
        _topicSearch.Dock = DockStyle.Top
        Dim grid As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 2, .AutoScroll = True, .BackColor = Theme.Card, .Padding = New Padding(0, 8, 0, 0)}
        grid.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50))
        grid.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50))
        Dim names = EntryFields.Topics()
        Dim half = (names.Count + 1) \ 2
        Dim i As Integer
        For i = 0 To names.Count - 1
            Dim box As New ModernCheckBox With {.Text = names(i), .Dock = DockStyle.Top, .Height = 28, .HighlightWhenChecked = True, .Margin = New Padding(0)}
            If names(i) = EntryFields.TopicHealth Then box.Checked = True
            _topicChecks.Add(box)
            Dim col = If(i < half, 0, 1)
            Dim row = If(i < half, i, i - half)
            While grid.RowCount <= row
                grid.RowStyles.Add(New RowStyle(SizeType.Absolute, 28))
                grid.RowCount += 1
            End While
            grid.Controls.Add(box, col, row)
        Next
        body.Controls.Add(grid)
        body.Controls.Add(_topicSearch)
        Return card
    End Function

    Private Function ActionCard() As CardPanel
        Dim card As New CardPanel With {.Dock = DockStyle.Fill, .Margin = New Padding(8, 0, 0, 0)}
        card.HeaderGlyph = Glyph.Save
        card.Title = "Birth Data Actions"
        Dim body = card.Body
        Dim stack As New FlowLayoutPanel With {.Dock = DockStyle.Top, .FlowDirection = FlowDirection.TopDown, .WrapContents = False, .AutoSize = True, .BackColor = Theme.Card}
        stack.Controls.Add(New Label With {.Text = "Save Birth Data", .Font = Theme.BodyStrong, .ForeColor = Theme.TextPrimary, .AutoSize = True, .Margin = New Padding(0, 4, 0, 6)})
        _saveYes.Text = "Yes"
        _saveNo.Text = "No"
        _saveYes.Width = 70
        _saveNo.Width = 70
        _saveYes.GroupKey = "save"
        _saveNo.GroupKey = "save"
        Dim yesNo As New FlowLayoutPanel With {.AutoSize = True, .WrapContents = False, .BackColor = Theme.Card}
        yesNo.Controls.Add(_saveYes)
        yesNo.Controls.Add(_saveNo)
        stack.Controls.Add(yesNo)
        Dim refill = ActionButton("Refill Previous Data", Glyph.Refresh, ButtonRole.Secondary)
        Dim refresh = ActionButton("Refresh", Glyph.Refresh, ButtonRole.Secondary)
        AddHandler refill.Click, AddressOf RefillPrevious
        AddHandler refresh.Click, AddressOf RefreshForm
        stack.Controls.Add(refill)
        stack.Controls.Add(refresh)
        body.Controls.Add(stack)
        Return card
    End Function

    Private Function BuildFooter() As Control
        Dim row As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 2, .BackColor = Theme.Window, .Padding = New Padding(0, 8, 0, 0)}
        row.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 70))
        row.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 30))
        Dim notes As New CardPanel With {.Dock = DockStyle.Fill, .Margin = New Padding(0, 0, 8, 0)}
        notes.HeaderGlyph = Glyph.Edit
        notes.Title = "Reference / Address"
        _notes.Multiline = True
        _notes.Dock = DockStyle.Fill
        _notes.Placeholder = "Enter reference, notes or address here..."
        notes.Body.Controls.Add(_notes)
        Dim commands As New CardPanel With {.Dock = DockStyle.Fill, .Margin = New Padding(8, 0, 0, 0), .ShowHeader = False}
        Dim bar As New FlowLayoutPanel With {.Dock = DockStyle.Fill, .FlowDirection = FlowDirection.RightToLeft, .WrapContents = False, .BackColor = Theme.Card, .Padding = New Padding(8)}
        Dim ok As New ModernButton With {.Text = "OK", .Role = ButtonRole.Primary, .Width = 120}
        Dim exitButton As New ModernButton With {.Text = "Exit", .Role = ButtonRole.Secondary, .Width = 110}
        AddHandler exitButton.Click, Sub() RaiseEvent ExitRequested(Me, EventArgs.Empty)
        AddHandler ok.Click, Sub() RaiseEvent RunRequested(CurrentRequest())
        bar.Controls.Add(ok)
        bar.Controls.Add(exitButton)
        commands.Body.Controls.Add(bar)
        row.Controls.Add(notes, 0, 0)
        row.Controls.Add(commands, 1, 0)
        Return row
    End Function

    Private Function PlaceCommand(caption As String) As ModernButton
        Dim button = PlaceButton(caption)
        AddHandler button.Click, Sub() RaiseEvent RunRequested(New RunRequest With {.Kind = "ATLAS"})
        Return button
    End Function

    Private Function CurrentRequest() As RunRequest
        Return New RunRequest With {
            .Kind = "DETAILED",
            .Name = _name.Text.Trim(),
            .Father = _father.Text.Trim(),
            .BirthDate = _born.Text.Trim(),
            .BirthTime = _hour.SelectedText & "." & _minute.SelectedText,
            .Morning = Not _pm.Checked,
            .Male = Not _female.Checked,
            .Place = _place.Text.Trim(),
            .Reference = _notes.Text,
            .Serial = _serial.Text.Trim(),
            .SaveRecord = _saveYes.Checked OrElse _dataFile.Checked,
            .ShowTitle = _showTitle.Checked,
            .Temp = _temp.Checked
        }
    End Function

    ''' <summary>Copies one search row onto this screen.</summary>
    Public Sub ApplyFound(hit As SearchHit)
        If hit Is Nothing Then Return
        _name.Text = hit.PersonName
        _born.Text = hit.BirthDate
        _notes.Text = hit.Reference
        _serial.Text = hit.Serial
        If hit.Gender.StartsWith("F", StringComparison.OrdinalIgnoreCase) Then _female.Checked = True Else _male.Checked = True
        ApplyClock(hit.BirthTime)
        SelectPlace(hit.Place)
    End Sub

    Private Sub ApplyClock(clock As String)
        Dim text = If(clock, "").Trim().Replace(":"c, "."c)
        Dim parts = text.Split("."c)
        Dim hour As Integer
        Dim minute As Integer
        If parts.Length < 2 OrElse Not Integer.TryParse(parts(0), hour) OrElse Not Integer.TryParse(parts(1), minute) Then Return
        Dim morning = True
        If hour >= 12 Then
            morning = False
            If hour > 12 Then hour -= 12
        End If
        If hour = 0 Then hour = 12
        If hour >= 1 AndAlso hour <= 12 Then _hour.SelectedIndex = hour - 1
        If minute >= 0 AndAlso minute <= 59 Then _minute.SelectedIndex = minute
        If morning Then _am.Checked = True Else _pm.Checked = True
    End Sub

    Private Sub SelectPlace(shortName As String)
        Dim line As String
        For Each line In _places
            If line.StartsWith(shortName.Trim() & ",", StringComparison.OrdinalIgnoreCase) Then
                _place.Text = line
                _placeList.SelectedItem = line
                Return
            End If
        Next
        If shortName <> "" Then _place.Text = shortName
    End Sub

    Private Sub RefillPrevious(sender As Object, e As EventArgs)
        Dim filePath = IO.Path.Combine(Environment.CurrentDirectory, "Refill_Horo.Txt")
        If Not IO.File.Exists(filePath) Then filePath = IO.Path.Combine("d:\NirmlaV2", "Refill_Horo.Txt")
        If Not IO.File.Exists(filePath) Then Return
        Dim opened As Boolean = False
        Try
            FileOpen(1, filePath, OpenMode.Input)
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
            _father.Text = father
            _born.Text = born
            _notes.Text = reference
            If male Then _male.Checked = True Else _female.Checked = True
            If morning Then _am.Checked = True Else _pm.Checked = True
            ApplyClock(clock)
            SelectPlace(place)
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

    Private Sub RefreshForm(sender As Object, e As EventArgs)
        _name.Text = "Native"
        _father.Text = ""
        _male.Checked = True
        _am.Checked = True
        _born.Text = "08.02.1981"
        _hour.SelectedIndex = 6
        _minute.SelectedIndex = 47
        _notes.Text = ""
        _serial.Text = ""
        _saveYes.Checked = True
        EntryFields.BindPlaces(_placeList, _places, _place)
    End Sub

    Private Sub FilterTopics(sender As Object, e As EventArgs)
        Dim query = _topicSearch.Text.Trim()
        Dim box As ModernCheckBox
        For Each box In _topicChecks
            box.Visible = query = "" OrElse box.Text.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0
        Next
    End Sub

    Private Sub TakePlace()
        If _placeList.SelectedItem Is Nothing Then Return
        _place.Text = CStr(_placeList.SelectedItem)
    End Sub

    Private Shared Function PlaceButton(caption As String) As ModernButton
        Return New ModernButton With {.Text = caption, .Role = ButtonRole.Secondary, .Width = 100, .Height = 32, .Margin = New Padding(0, 0, 0, 6)}
    End Function

    Private Shared Function ActionButton(caption As String, glyph As String, role As ButtonRole) As ModernButton
        Return New ModernButton With {.Text = caption, .Glyph = glyph, .Role = role, .Width = 220, .Margin = New Padding(0, 8, 0, 0)}
    End Function
End Class
