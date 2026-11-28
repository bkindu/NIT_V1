Imports System.Collections.Generic
Imports System.Drawing
Imports System.Windows.Forms

''' <summary>Match Making page. Records stay in the match text files. Edit loads a line into the card.</summary>
Public Class MatchMakingView
    Inherits UserControl

    Private ReadOnly _places As IReadOnlyList(Of String)
    Private ReadOnly _tips As New ToolTip()
    Private ReadOnly _male As New BirthSide()
    Private ReadOnly _female As New BirthSide()
    Private ReadOnly _dataFile As New ModernCheckBox()
    Private ReadOnly _showTitle As New ModernCheckBox()
    Private ReadOnly _rashiwise As New ModernCheckBox()
    Private ReadOnly _withoutRashi As New ModernCheckBox()
    Private ReadOnly _note As New Label()
    Private _busy As Boolean

    ''' <summary>Raised when Exit is clicked.</summary>
    Public Event ExitRequested As EventHandler

    ''' <summary>Raised when the status text should change.</summary>
    Public Event StatusChanged(text As String)

    ''' <summary>Raised when Calculate Match should run the existing match.</summary>
    Public Event RunRequested(request As RunRequest)

    ''' <summary>Creates the Match Making page.</summary>
    Public Sub New(places As IReadOnlyList(Of String))
        _places = EntryFields.EnsurePlaces(places)
        Dock = DockStyle.Fill
        BackColor = Theme.Window
        Build()
    End Sub

    Private Sub Build()
        Dim root As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 1, .BackColor = Theme.Window, .Padding = New Padding(16, 8, 16, 8)}
        root.RowCount = 3
        root.RowStyles.Add(New RowStyle(SizeType.Absolute, 78))
        root.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
        root.RowStyles.Add(New RowStyle(SizeType.Absolute, 48))
        root.Controls.Add(Header(), 0, 0)
        root.Controls.Add(Body(), 0, 1)
        root.Controls.Add(Footer(), 0, 2)
        Controls.Add(root)

        _showTitle.Checked = True
        _male.Male.Checked = True
        _male.Am.Checked = True
        _male.NameBox.Text = "Native"
        _male.DateBox.Text = "08.02.1981"
        _male.TimeBox.Text = "07.47"
        _female.Female.Checked = True
        _female.NameBox.Placeholder = "Name"
        _female.TimeBox.Placeholder = "hh.mm"
        BindPlaces(_male)
        BindPlaces(_female)
        _female.PlaceBox.Text = ""
        _female.List.ClearSelected()
        LoadRecords(_male, True)
        LoadRecords(_female, False)
        WirePlace(_male)
        WirePlace(_female)
        AddHandler _rashiwise.CheckedChanged, Sub()
                                                   If _rashiwise.Checked Then _withoutRashi.Checked = False
                                               End Sub
        AddHandler _withoutRashi.CheckedChanged, Sub()
                                                      If _withoutRashi.Checked Then _rashiwise.Checked = False
                                                  End Sub
        SetStatus("Ready")
    End Sub

    Private Function Header() As Control
        Dim row As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 2, .BackColor = Theme.Window}
        row.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 46))
        row.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 54))
        Dim titles As New Panel With {.Dock = DockStyle.Fill, .BackColor = Theme.Window}
        Dim mark As New Label With {.Text = ChrW(&H2665), .Font = Theme.PageTitle, .ForeColor = Theme.Primary, .AutoSize = True, .Location = New Point(0, 0)}
        Dim heading As New Label With {.Text = "Match Making", .Font = Theme.PageTitle, .ForeColor = Theme.TextPrimary, .AutoSize = True, .Location = New Point(36, 0)}
        Dim subtitle As New Label With {.Text = "Compare birth details and check compatibility", .Font = Theme.Subtitle, .ForeColor = Theme.TextMuted, .AutoSize = True, .Location = New Point(40, 40)}
        titles.Controls.Add(mark)
        titles.Controls.Add(heading)
        titles.Controls.Add(subtitle)
        Dim flags As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 2, .RowCount = 2, .BackColor = Theme.Window}
        flags.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50))
        flags.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50))
        _dataFile.Text = "Data File"
        _showTitle.Text = "ShowTitle etc."
        _rashiwise.Text = "Muhuratas Rashiwise"
        _withoutRashi.Text = "Muh. without Rashi"
        flags.Controls.Add(_dataFile, 0, 0)
        flags.Controls.Add(_showTitle, 1, 0)
        flags.Controls.Add(_rashiwise, 0, 1)
        flags.Controls.Add(_withoutRashi, 1, 1)
        row.Controls.Add(titles, 0, 0)
        row.Controls.Add(flags, 1, 0)
        Return row
    End Function

    Private Function Body() As Control
        Dim grid As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 1, .BackColor = Theme.Window}
        grid.RowCount = 2
        grid.RowStyles.Add(New RowStyle(SizeType.Percent, 62))
        grid.RowStyles.Add(New RowStyle(SizeType.Percent, 38))
        Dim top As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 3, .BackColor = Theme.Window}
        top.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 40))
        top.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 40))
        top.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 20))
        top.Controls.Add(PersonCard(_male, True), 0, 0)
        top.Controls.Add(PersonCard(_female, False), 1, 0)
        top.Controls.Add(QuickCard(), 2, 0)
        grid.Controls.Add(top, 0, 0)
        grid.Controls.Add(RecordsCard(), 0, 1)
        Return grid
    End Function

    Private Function PersonCard(side As BirthSide, male As Boolean) As CardPanel
        Dim card As New CardPanel With {.Dock = DockStyle.Fill, .Margin = New Padding(0, 0, 8, 8), .ShowHeader = False}
        Dim stack As New Panel With {.Dock = DockStyle.Fill, .AutoScroll = True, .BackColor = Theme.Card}
        Dim title As New Label With {
            .Text = If(male, ChrW(&H2642) & "   Male Birth Data", ChrW(&H2640) & "   Female Birth Data"),
            .Font = Theme.CardTitle,
            .ForeColor = If(male, Theme.Primary, ColorTranslator.FromHtml("#C23B7A")),
            .AutoSize = True,
            .Dock = DockStyle.Top,
            .Height = 32,
            .Padding = New Padding(0, 0, 0, 6)
        }
        side.NameBox.Height = Theme.InputHeight
        side.DateBox.Height = Theme.InputHeight
        side.TimeBox.Height = Theme.InputHeight
        side.PlaceBox.Height = Theme.InputHeight
        side.PlaceBox.LeadingGlyph = Glyph.Search
        side.Male.Text = "Male"
        side.Female.Text = "Female"
        side.Male.Width = 80
        side.Female.Width = 90
        side.Male.GroupKey = If(male, "sex-m", "sex-f")
        side.Female.GroupKey = side.Male.GroupKey
        side.Am.Text = "AM"
        side.Pm.Text = "PM"
        side.Am.Width = 70
        side.Pm.Width = 70
        side.Am.GroupKey = If(male, "ampm-m", "ampm-f")
        side.Pm.GroupKey = side.Am.GroupKey
        Dim sex As New FlowLayoutPanel With {.Height = 32, .Dock = DockStyle.Top, .WrapContents = False, .BackColor = Theme.Card}
        sex.Controls.Add(side.Male)
        sex.Controls.Add(side.Female)
        Dim timeRow As New TableLayoutPanel With {.Height = 36, .Dock = DockStyle.Top, .ColumnCount = 2, .BackColor = Theme.Card}
        timeRow.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        timeRow.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 150))
        side.TimeBox.Dock = DockStyle.Fill
        Dim ampm As New FlowLayoutPanel With {.Dock = DockStyle.Fill, .WrapContents = False, .BackColor = Theme.Card}
        ampm.Controls.Add(side.Am)
        ampm.Controls.Add(side.Pm)
        timeRow.Controls.Add(side.TimeBox, 0, 0)
        timeRow.Controls.Add(ampm, 1, 0)
        Dim lists As New TableLayoutPanel With {.Height = 128, .Dock = DockStyle.Top, .ColumnCount = 2, .BackColor = Theme.Card}
        lists.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 148))
        lists.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        Dim buttons As New FlowLayoutPanel With {.Dock = DockStyle.Fill, .FlowDirection = FlowDirection.TopDown, .WrapContents = False, .BackColor = Theme.Card}
        buttons.Controls.Add(PlaceButton("Add Place", Glyph.Add))
        buttons.Controls.Add(PlaceButton("Delete Place", Glyph.Delete))
        buttons.Controls.Add(PlaceButton("Edit Place", Glyph.Edit))
        side.List.Dock = DockStyle.Fill
        side.List.IntegralHeight = False
        side.List.Font = Theme.Small
        side.List.BorderStyle = BorderStyle.FixedSingle
        lists.Controls.Add(buttons, 0, 0)
        lists.Controls.Add(side.List, 1, 0)
        stack.Controls.Add(lists)
        stack.Controls.Add(FieldBlock("Place", side.PlaceBox, 56))
        stack.Controls.Add(FieldBlock("Time (hh.mm)", timeRow, 58))
        stack.Controls.Add(FieldBlock("Date of Birth (dd.mm.yyyy)", side.DateBox, 56))
        stack.Controls.Add(FieldBlock("", sex, 36))
        stack.Controls.Add(FieldBlock("Name", side.NameBox, 56))
        stack.Controls.Add(title)
        card.Body.Controls.Add(stack)
        Return card
    End Function

    Private Function PlaceButton(caption As String, glyph As String) As ModernButton
        Dim button As New ModernButton With {.Text = caption, .Glyph = glyph, .Role = ButtonRole.Secondary, .Width = 140, .Height = 34, .Margin = New Padding(0, 0, 0, 4)}
        button.MinimumSize = New Size(140, 34)
        _tips.SetToolTip(button, "The place table is not changed from this page.")
        AddHandler button.Click, Sub() SetStatus("Place lines stay in the place list.")
        Return button
    End Function

    Private Function QuickCard() As CardPanel
        Dim card As New CardPanel With {.Dock = DockStyle.Fill, .Margin = New Padding(0, 0, 0, 8)}
        card.HeaderGlyph = Glyph.Refresh
        card.Title = "Quick Actions"
        Dim refill As New ModernButton With {.Text = "Refill Previous Data", .Role = ButtonRole.Secondary, .Glyph = Glyph.Document, .Dock = DockStyle.Top, .Height = 40}
        Dim refresh As New ModernButton With {.Text = "Refresh", .Role = ButtonRole.Secondary, .Glyph = Glyph.Refresh, .Dock = DockStyle.Top, .Height = 40, .Margin = New Padding(0, 8, 0, 0)}
        refill.MinimumSize = New Size(120, 40)
        refresh.MinimumSize = New Size(120, 40)
        _tips.SetToolTip(refill, "Load the last male and female details from Refill_Match.Txt.")
        _tips.SetToolTip(refresh, "Reload places and records. Typed text stays.")
        AddHandler refill.Click, AddressOf RefillPrevious
        AddHandler refresh.Click, AddressOf RefreshLists
        card.Body.Controls.Add(refresh)
        card.Body.Controls.Add(refill)
        Return card
    End Function

    Private Function RecordsCard() As CardPanel
        Dim card As New CardPanel With {.Dock = DockStyle.Fill, .Margin = New Padding(0, 0, 0, 4)}
        card.HeaderGlyph = Glyph.Contact
        card.Title = "Records && Actions"
        Dim grid As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 2, .RowCount = 2, .BackColor = Theme.Card}
        grid.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50))
        grid.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50))
        grid.RowStyles.Add(New RowStyle(SizeType.Percent, 55))
        grid.RowStyles.Add(New RowStyle(SizeType.Percent, 45))
        grid.Controls.Add(RecordColumn(_male, True), 0, 0)
        grid.Controls.Add(RecordColumn(_female, False), 1, 0)
        grid.Controls.Add(CalculateBlock(), 0, 1)
        grid.SetColumnSpan(grid.GetControlFromPosition(0, 1), 2)
        card.Body.Controls.Add(grid)
        Return card
    End Function

    Private Function RecordColumn(side As BirthSide, male As Boolean) As Control
        Dim wrap As New Panel With {.Dock = DockStyle.Fill, .BackColor = Theme.Card, .Padding = New Padding(4, 0, 12, 0)}
        Dim caption As New Label With {.Text = If(male, "Birth Record of Boys", "Birth Record of Girls"), .Font = Theme.Small, .ForeColor = Theme.TextMuted, .AutoSize = True, .Location = New Point(4, 0)}
        side.Records.Location = New Point(4, 20)
        side.Records.Height = Theme.InputHeight
        side.Records.Anchor = AnchorStyles.Left Or AnchorStyles.Right Or AnchorStyles.Top
        Dim edit As New ModernButton With {.Text = "Edit", .Glyph = Glyph.Edit, .Role = ButtonRole.Secondary, .Width = 88, .Height = 34, .Location = New Point(4, 62)}
        Dim save As New ModernButton With {.Text = If(male, "Save male's Record", "Save female's Record"), .Glyph = Glyph.Save, .Role = ButtonRole.Primary, .Width = 190, .Height = 34, .Location = New Point(100, 62)}
        edit.MinimumSize = New Size(88, 34)
        save.MinimumSize = New Size(160, 34)
        _tips.SetToolTip(edit, "Load the selected line into the card.")
        _tips.SetToolTip(save, "Save this line in the match text file.")
        AddHandler edit.Click, Sub() EditRecord(side)
        AddHandler save.Click, Sub() SaveRecord(side, male)
        AddHandler side.Records.SelectedIndexChanged, Sub() ApplySelected(side)
        AddHandler wrap.Resize, Sub() side.Records.Width = Math.Max(80, wrap.Width - 16)
        wrap.Controls.Add(save)
        wrap.Controls.Add(edit)
        wrap.Controls.Add(side.Records)
        wrap.Controls.Add(caption)
        Return wrap
    End Function

    Private Function CalculateBlock() As Control
        Dim wrap As New Panel With {.Dock = DockStyle.Fill, .BackColor = Theme.Card}
        Dim button As New ModernButton With {.Text = "Calculate Match", .Role = ButtonRole.Primary, .Glyph = ChrW(&H2665), .Width = 220, .Height = 40}
        button.MinimumSize = New Size(200, 40)
        Dim hint As New Label With {.Text = "View Compatibility Report", .Font = Theme.Small, .ForeColor = Theme.TextMuted, .AutoSize = True}
        AddHandler button.Click, AddressOf CalculateMatch
        AddHandler wrap.Resize, Sub()
                                     button.Location = New Point(Math.Max(0, (wrap.Width - button.Width) \ 2), 4)
                                     hint.Location = New Point(button.Left + 36, button.Bottom + 2)
                                 End Sub
        wrap.Controls.Add(hint)
        wrap.Controls.Add(button)
        Return wrap
    End Function

    Private Function Footer() As Control
        Dim bar As New Panel With {.Dock = DockStyle.Fill, .BackColor = Theme.Window}
        _note.AutoSize = True
        _note.Font = Theme.Small
        _note.ForeColor = Theme.TextMuted
        _note.Location = New Point(0, 14)
        Dim ok As New ModernButton With {.Text = "OK", .Role = ButtonRole.Primary, .Width = 110, .Height = 36}
        Dim exitButton As New ModernButton With {.Text = "Exit", .Role = ButtonRole.Secondary, .Glyph = Glyph.Close, .Width = 100, .Height = 36}
        AddHandler exitButton.Click, Sub() RaiseEvent ExitRequested(Me, EventArgs.Empty)
        AddHandler ok.Click, AddressOf Accept
        AddHandler bar.Resize, Sub()
                                    ok.Location = New Point(bar.Width - ok.Width, 6)
                                    exitButton.Location = New Point(ok.Left - exitButton.Width - 8, 6)
                                End Sub
        bar.Controls.Add(_note)
        bar.Controls.Add(ok)
        bar.Controls.Add(exitButton)
        Return bar
    End Function

    Private Shared Function FieldBlock(caption As String, field As Control, height As Integer) As Panel
        Dim block As New Panel With {.Height = height, .Dock = DockStyle.Top, .BackColor = Theme.Card}
        If caption <> "" Then
            Dim label = EntryFields.Caption(caption)
            label.Location = New Point(0, 0)
            block.Controls.Add(label)
            field.Location = New Point(0, 18)
        Else
            field.Location = New Point(0, 0)
        End If
        field.Dock = DockStyle.None
        field.Anchor = AnchorStyles.Left Or AnchorStyles.Right Or AnchorStyles.Top
        AddHandler block.Resize, Sub() field.Width = Math.Max(80, block.Width - 4)
        block.Controls.Add(field)
        Return block
    End Function

    Private Sub BindPlaces(side As BirthSide)
        EntryFields.BindPlaces(side.List, _places, side.PlaceBox)
    End Sub

    Private Sub WirePlace(side As BirthSide)
        AddHandler side.PlaceBox.ValueChanged, Sub() EntryFields.FilterPlaces(side.List, _places, side.PlaceBox.Text)
        AddHandler side.List.Click, Sub() TakePlace(side)
        AddHandler side.List.KeyDown, Sub(sender As Object, e As KeyEventArgs)
                                           If e.KeyCode = Keys.Enter Then
                                               TakePlace(side)
                                               e.Handled = True
                                           ElseIf e.KeyCode = Keys.Escape Then
                                               side.List.ClearSelected()
                                               e.Handled = True
                                           End If
                                       End Sub
    End Sub

    Private Shared Sub TakePlace(side As BirthSide)
        If side.List.SelectedItem Is Nothing Then Return
        side.PlaceBox.Text = CStr(side.List.SelectedItem)
        side.PlaceBox.ErrorText = ""
    End Sub

    Private Sub LoadRecords(side As BirthSide, male As Boolean)
        Dim rows = MatchFiles.Load(male)
        Dim lines As New List(Of String)()
        Dim row As MatchFiles.MatchLine
        For Each row In rows
            lines.Add(row.Display)
        Next
        side.Records.SetItems(lines)
    End Sub

    Private Sub ApplySelected(side As BirthSide)
        If side.Records.SelectedIndex < 0 Then Return
        Dim parts = side.Records.SelectedText.Split(","c)
        If parts.Length < 4 Then Return
        side.NameBox.Text = parts(0)
        side.DateBox.Text = parts(1)
        Dim clock = parts(2).Trim()
        side.TimeBox.Text = If(clock.Length >= 5, clock.Substring(0, 5), clock)
        If clock.EndsWith("PM", StringComparison.OrdinalIgnoreCase) Then
            side.Pm.Checked = True
        ElseIf clock.EndsWith("AM", StringComparison.OrdinalIgnoreCase) Then
            side.Am.Checked = True
        End If
        Dim shortPlace = parts(3).Trim()
        Dim line As String
        For Each line In _places
            If line.StartsWith(shortPlace & ",", StringComparison.OrdinalIgnoreCase) Then
                side.PlaceBox.Text = line
                side.List.SelectedItem = line
                Exit For
            End If
        Next
    End Sub

    Private Sub EditRecord(side As BirthSide)
        If side.Records.SelectedIndex < 0 Then
            SetStatus("Select a record.")
            Return
        End If
        ApplySelected(side)
        side.NameBox.Focus()
        SetStatus("Ready")
    End Sub

    Private Sub SaveRecord(side As BirthSide, male As Boolean)
        If _busy Then Return
        If Not Valid(side, True) Then Return
        Dim line = CurrentLine(side)
        Dim replace = False
        If MatchFiles.Exists(male, line.PersonName, line.BirthDate) Then
            Dim answer = MessageBox.Show(Me, MatchFiles.SimilarRecordMessage, "Match Making", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
            If answer <> DialogResult.Yes Then
                SetStatus("Ready")
                Return
            End If
            replace = True
        End If
        _busy = True
        Try
            MatchFiles.Save(male, line, replace)
            LoadRecords(side, male)
            SetStatus("Ready")
        Catch ex As Exception
            SetStatus(ex.Message)
        Finally
            _busy = False
        End Try
    End Sub

    Private Shared Function CurrentLine(side As BirthSide) As MatchFiles.MatchLine
        Dim ampm = If(side.Pm.Checked, "PM", "AM")
        Dim place = side.PlaceBox.Text.Trim()
        Dim comma = place.IndexOf(","c)
        If comma > 0 Then place = place.Substring(0, comma)
        Return New MatchFiles.MatchLine With {
            .PersonName = side.NameBox.Text.Trim(),
            .BirthDate = side.DateBox.Text.Trim(),
            .BirthTime = side.TimeBox.Text.Trim() & " " & ampm,
            .Place = place
        }
    End Function

    Private Sub CalculateMatch(sender As Object, e As EventArgs)
        If Not Valid(_male, True) Then Return
        If Not Valid(_female, True) Then Return
        SetStatus("Both birth details are ready.")
        RaiseEvent RunRequested(New RunRequest With {
            .Kind = "MATCH_MAKING",
            .Name = _male.NameBox.Text.Trim(),
            .BirthDate = _male.DateBox.Text.Trim(),
            .BirthTime = _male.TimeBox.Text.Trim(),
            .Morning = Not _male.Pm.Checked,
            .Male = Not _male.Female.Checked,
            .Place = _male.PlaceBox.Text.Trim(),
            .ShowTitle = _showTitle.Checked,
            .GirlName = _female.NameBox.Text.Trim(),
            .GirlDate = _female.DateBox.Text.Trim(),
            .GirlTime = _female.TimeBox.Text.Trim(),
            .GirlMorning = Not _female.Pm.Checked,
            .GirlPlace = _female.PlaceBox.Text.Trim(),
            .Rashiwise = _rashiwise.Checked,
            .WithoutRashi = _withoutRashi.Checked
        })
    End Sub

    Private Sub Accept(sender As Object, e As EventArgs)
        CalculateMatch(sender, e)
    End Sub

    Private Function Valid(side As BirthSide, requireName As Boolean) As Boolean
        side.NameBox.ErrorText = ""
        side.DateBox.ErrorText = ""
        side.TimeBox.ErrorText = ""
        side.PlaceBox.ErrorText = ""
        If requireName AndAlso side.NameBox.Text.Trim() = "" Then
            side.NameBox.ErrorText = "Enter a name."
            side.NameBox.Focus()
            SetStatus("Enter a name.")
            Return False
        End If
        Dim born As Date
        If Not ModernDatePicker.TryParse(side.DateBox.Text, born) Then
            side.DateBox.ErrorText = "Enter a date as dd.mm.yyyy"
            side.DateBox.Focus()
            SetStatus("Enter a date as dd.mm.yyyy")
            Return False
        End If
        If Not TimeOk(side.TimeBox.Text) Then
            side.TimeBox.ErrorText = "Enter time as hh.mm"
            side.TimeBox.Focus()
            SetStatus("Enter time as hh.mm")
            Return False
        End If
        If Not side.Am.Checked AndAlso Not side.Pm.Checked Then
            SetStatus("Select AM or PM.")
            side.Am.Focus()
            Return False
        End If
        If side.PlaceBox.Text.Trim() = "" OrElse side.PlaceBox.Text.IndexOf(","c) < 0 Then
            side.PlaceBox.ErrorText = "Please Select Place of Birth from drop down list"
            side.PlaceBox.Focus()
            SetStatus("Please Select Place of Birth from drop down list")
            Return False
        End If
        Return True
    End Function

    Private Shared Function TimeOk(text As String) As Boolean
        Dim parts = If(text, "").Trim().Split("."c)
        If parts.Length <> 2 Then Return False
        Dim hour As Integer
        Dim minute As Integer
        If Not Integer.TryParse(parts(0), hour) OrElse Not Integer.TryParse(parts(1), minute) Then Return False
        Return hour >= 0 AndAlso hour <= 12 AndAlso minute >= 0 AndAlso minute <= 59 AndAlso parts(1).Length = 2
    End Function

    Private Sub RefillPrevious(sender As Object, e As EventArgs)
        Dim path = IO.Path.Combine(Environment.CurrentDirectory, "Refill_Match.Txt")
        If Not IO.File.Exists(path) Then path = IO.Path.Combine("d:\NirmlaV2", "Refill_Match.Txt")
        If Not IO.File.Exists(path) Then
            SetStatus("No previous match data.")
            Return
        End If
        Dim opened As Boolean = False
        Try
            FileOpen(1, path, OpenMode.Input)
            opened = True
            Dim girlName As String = ""
            Dim girlDate As String = ""
            Dim girlDateValue As Date = Date.MinValue
            Dim girlTime As String = ""
            Dim girlTime24 As String = ""
            Dim girlPlace As String = ""
            Dim boyName As String = ""
            Dim boyDate As String = ""
            Dim boyTime As String = ""
            Dim boyPlace As String = ""
            Input(1, girlName)
            Input(1, girlDate)
            Input(1, girlDateValue)
            Input(1, girlTime)
            Input(1, girlTime24)
            Input(1, girlPlace)
            Input(1, boyName)
            Input(1, boyDate)
            Input(1, boyTime)
            Input(1, boyPlace)
            ApplyRefill(_female, girlName, girlDate, girlTime, girlPlace)
            ApplyRefill(_male, boyName, boyDate, boyTime, boyPlace)
            SetStatus("Ready")
        Catch
            SetStatus("No previous match data.")
        Finally
            If opened Then
                Try
                    FileClose(1)
                Catch
                End Try
            End If
        End Try
    End Sub

    Private Sub ApplyRefill(side As BirthSide, person As String, born As String, clock As String, place As String)
        side.NameBox.Text = person
        side.DateBox.Text = born
        Dim trimmed = If(clock, "").Trim()
        side.TimeBox.Text = If(trimmed.Length >= 5, trimmed.Substring(0, 5), trimmed)
        If trimmed.EndsWith("PM", StringComparison.OrdinalIgnoreCase) Then
            side.Pm.Checked = True
        ElseIf trimmed.EndsWith("AM", StringComparison.OrdinalIgnoreCase) Then
            side.Am.Checked = True
        End If
        Dim line As String
        For Each line In _places
            If line.StartsWith(place.Trim() & ",", StringComparison.OrdinalIgnoreCase) Then
                side.PlaceBox.Text = line
                Exit For
            End If
        Next
    End Sub

    Private Sub RefreshLists(sender As Object, e As EventArgs)
        Dim malePlace = _male.PlaceBox.Text
        Dim femalePlace = _female.PlaceBox.Text
        BindPlaces(_male)
        BindPlaces(_female)
        _male.PlaceBox.Text = malePlace
        _female.PlaceBox.Text = femalePlace
        EntryFields.FilterPlaces(_male.List, _places, malePlace)
        EntryFields.FilterPlaces(_female.List, _places, femalePlace)
        LoadRecords(_male, True)
        LoadRecords(_female, False)
        SetStatus("Ready")
    End Sub

    Private Sub SetStatus(text As String)
        _note.Text = text
        RaiseEvent StatusChanged(text)
    End Sub

    ''' <summary>Controls for one person.</summary>
    Private NotInheritable Class BirthSide
        Public ReadOnly NameBox As New ModernTextBox()
        Public ReadOnly DateBox As New ModernDatePicker()
        Public ReadOnly TimeBox As New ModernTextBox()
        Public ReadOnly PlaceBox As New ModernTextBox()
        Public ReadOnly List As New ListBox()
        Public ReadOnly Male As New ModernRadioButton()
        Public ReadOnly Female As New ModernRadioButton()
        Public ReadOnly Am As New ModernRadioButton()
        Public ReadOnly Pm As New ModernRadioButton()
        Public ReadOnly Records As New ModernComboBox()
    End Class
End Class
