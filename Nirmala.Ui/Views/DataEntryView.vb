Imports System.Collections.Generic
Imports System.Drawing
Imports System.Windows.Forms

''' <summary>Birth Details screen used by the modules other than Detailed Horoscope.</summary>
Public Class DataEntryView
    Inherits UserControl
    Implements IPrintableView

    Private ReadOnly _places As IReadOnlyList(Of String)
    Private ReadOnly _name As New ModernTextBox()
    Private ReadOnly _born As New ModernDatePicker()
    Private ReadOnly _hour As New ModernComboBox()
    Private ReadOnly _minute As New ModernComboBox()
    Private ReadOnly _clock As New ModernTextBox()
    Private ReadOnly _ampm As New SegmentedToggle()
    Private ReadOnly _place As New PlaceField()
    Private ReadOnly _male As New ModernRadioButton()
    Private ReadOnly _female As New ModernRadioButton()
    Private ReadOnly _language As New SegmentedToggle()
    Private ReadOnly _prashan As New ModernCheckBox()
    Private ReadOnly _dataFile As New ModernCheckBox()
    Private ReadOnly _showTitle As New ModernCheckBox()
    Private ReadOnly _print As New ModernButton()
    Private _choiceKey As String = AppMenus.MediumKey

    ''' <summary>Raised when Exit is clicked.</summary>
    Public Event ExitRequested As EventHandler

    ''' <summary>Raised when the birth fields no longer match the stored Varsh Phal report.</summary>
    Public Event RecordChanged As EventHandler

    ''' <summary>Raised when Print should print this Varsh Phal report from Text Ganit.</summary>
    Public Event PrintRequested(kind As String)

    ''' <summary>Raised when OK should run the existing calculation.</summary>
    Public Event RunRequested(request As RunRequest)

    ''' <summary>Raised when Add or Edit Place should open Atlas.</summary>
    Public Event PlaceRequested(line As String)

    ''' <summary>Menu key of the module that opened this screen.</summary>
    Public Property ChoiceKey As String
        Get
            Return _choiceKey
        End Get
        Set(value As String)
            _choiceKey = If(value, "")
            If _print IsNot Nothing Then
                _print.Visible = _choiceKey = AppMenus.VarshKey OrElse _choiceKey = AppMenus.BioKey OrElse _choiceKey = AppMenus.GraphKey
                RefreshPrintState()
            End If
        End Set
    End Property

    ''' <summary>Stored report kind when this screen has a printable report ready.</summary>
    Public ReadOnly Property ReportKind As String Implements IPrintableView.PrintableKind
        Get
            If _choiceKey = AppMenus.VarshKey Then
                If ReportShelf.Ready("VARSH", RecordKey()) Then Return "VARSH"
                Return ""
            End If
            If _choiceKey = AppMenus.BioKey Then
                Return If(ReportShelf.HasText("BIORHYTHMS"), "BIORHYTHMS", "")
            End If
            If _choiceKey = AppMenus.GraphKey Then
                Return If(ReportShelf.HasText("GRAPHOLOGY"), "GRAPHOLOGY", "")
            End If
            Return ""
        End Get
    End Property

    Public Function PreparePrintKind() As String Implements IPrintableView.PreparePrintKind
        Return ReportKind
    End Function

    ''' <summary>Creates the Birth Details screen.</summary>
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
        Dim originY = Height - Theme.Px(Me, 220)
        Using pen As New Pen(Color.FromArgb(28, Theme.Primary), 1.2F)
            g.DrawEllipse(pen, originX, originY - 40, 200, 200)
            g.DrawEllipse(pen, originX + 30, originY - 10, 140, 140)
        End Using
        TextRenderer.DrawText(g, "Plan Today" & vbCrLf & "for a Brighter Tomorrow", Theme.Subtitle, New Rectangle(originX, Height - Theme.Px(Me, 70), 240, 50), Color.FromArgb(90, Theme.TextMuted), TextFormatFlags.Right Or TextFormatFlags.WordBreak)
    End Sub

    Private Sub Build()
        Dim root As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 1, .RowCount = 2, .BackColor = Theme.Window, .Padding = New Padding(20, 16, 20, 12)}
        root.RowCount = 3
        root.RowStyles.Clear()
        root.RowStyles.Add(New RowStyle(SizeType.Absolute, 78))
        root.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
        root.RowStyles.Add(New RowStyle(SizeType.Absolute, 56))
        root.Controls.Add(Header(), 0, 0)
        root.Controls.Add(Body(), 0, 1)
        root.Controls.Add(Footer(), 0, 2)
        Controls.Add(root)

        _male.Checked = True
        _hour.SetItems(EntryFields.Hours())
        _minute.SetItems(EntryFields.Minutes())
        _ampm.SetItems(New String() {"AM", "PM"})
        _language.SetItems(New String() {"Hindi", "Pbi", "Eng"})
        _language.SelectedIndex = 2
        _showTitle.Checked = True
        _name.Text = "Native"
        _born.Text = FormDefaults.Today()
        ApplyNow()
        _place.Lines = _places
        _place.LoadLines = AddressOf PlaceCatalog.LoadLines
        _place.Text = FormDefaults.Patiala(_places)
        AddHandler _place.PlaceRequested, Sub(line As String) RaiseEvent PlaceRequested(line)
        AddHandler _place.ValueChanged, AddressOf NoteChange
        AddHandler _hour.SelectedIndexChanged, AddressOf SyncClockFromParts
        AddHandler _minute.SelectedIndexChanged, AddressOf SyncClockFromParts
        AddHandler _name.ValueChanged, AddressOf NoteChange
        AddHandler _born.ValueChanged, AddressOf NoteChange
        AddHandler _clock.ValueChanged, AddressOf NoteChange
        AddHandler _ampm.SelectedIndexChanged, AddressOf NoteChange
        AddHandler _place.ValueChanged, AddressOf NoteChange
        AddHandler _male.CheckedChanged, AddressOf NoteChange
        AddHandler _female.CheckedChanged, AddressOf NoteChange
        AddHandler _language.SelectedIndexChanged, AddressOf NoteChange
        RefreshPrintState()
    End Sub

    Private Function Footer() As Control
        Dim bar As New Panel With {.Dock = DockStyle.Fill, .BackColor = Theme.Window}
        _print.Text = "Print"
        _print.Role = ButtonRole.Primary
        _print.Width = 110
        _print.Height = 38
        _print.Enabled = False
        _print.Visible = False
        _print.Location = New Point(0, 8)
        Dim ok As New ModernButton With {.Text = "OK", .Role = ButtonRole.Primary, .Width = 110, .Height = 38}
        Dim exitButton As New ModernButton With {.Text = "Exit", .Role = ButtonRole.Secondary, .Width = 100, .Height = 38}
        AddHandler _print.Click, Sub() RaiseEvent PrintRequested(ReportKind)
        AddHandler exitButton.Click, Sub() RaiseEvent ExitRequested(Me, EventArgs.Empty)
        AddHandler ok.Click, Sub() RaiseEvent RunRequested(CurrentRequest())
        AddHandler bar.Resize, Sub()
                                   ok.Location = New Point(bar.Width - ok.Width, 8)
                                   exitButton.Location = New Point(ok.Left - exitButton.Width - 8, 8)
                               End Sub
        bar.Controls.Add(_print)
        bar.Controls.Add(ok)
        bar.Controls.Add(exitButton)
        Return bar
    End Function

    Private Sub ApplyNow()
        Dim hour As Integer
        Dim minute As Integer
        Dim morning As Boolean
        FormDefaults.Clock(hour, minute, morning)
        _hour.SelectedIndex = hour - 1
        _minute.SelectedIndex = minute
        _clock.Text = hour.ToString("00") & "." & minute.ToString("00")
        _ampm.SelectedIndex = If(morning, 0, 1)
    End Sub

    Private Sub NoteChange(sender As Object, e As EventArgs)
        RefreshPrintState()
        RaiseEvent RecordChanged(Me, EventArgs.Empty)
    End Sub

    ''' <summary>Enables Print only for Varsh Phal when these inputs match the stored report.</summary>
    Public Sub RefreshPrintState()
        _print.Enabled = ReportKind <> ""
    End Sub

    Private Function RecordKey() As String
        Return ReportShelf.VarshKey(_name.Text, _born.Text, _clock.Text, _ampm.SelectedIndex <> 1, Not _female.Checked, _place.Text, "", _language.SelectedIndex)
    End Function

    Private Function Header() As Control
        Dim row As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 3, .BackColor = Theme.Window}
        row.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        row.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        row.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        Dim titles As New Panel With {.AutoSize = True, .BackColor = Theme.Window, .Margin = New Padding(0, 4, 16, 0)}
        Dim heading As New Label With {.Text = "Birth Details", .Font = Theme.PageTitle, .ForeColor = Theme.TextPrimary, .AutoSize = True, .Location = New Point(0, 0)}
        Dim subtitle As New Label With {.Text = "Accurate Data for Deeper Insights", .Font = Theme.Subtitle, .ForeColor = Theme.TextMuted, .AutoSize = True, .Location = New Point(210, 14)}
        titles.Controls.Add(heading)
        titles.Controls.Add(subtitle)
        AddHandler titles.Paint, Sub(sender As Object, e As PaintEventArgs)
                                     EntryFields.PaintUnderline(e.Graphics, 2, 48, 72)
                                 End Sub
        Dim actions As New FlowLayoutPanel With {.AutoSize = True, .FlowDirection = FlowDirection.LeftToRight, .WrapContents = False, .BackColor = Theme.Window, .Padding = New Padding(0, 12, 0, 0)}
        Dim tools As New FlowLayoutPanel With {.Dock = DockStyle.Fill, .FlowDirection = FlowDirection.RightToLeft, .WrapContents = False, .BackColor = Theme.Window, .Padding = New Padding(0, 16, 0, 0)}
        _showTitle.Text = "ShowTitle etc."
        _dataFile.Text = "Data File"
        _showTitle.Margin = New Padding(8, 6, 0, 0)
        _dataFile.Margin = New Padding(8, 6, 0, 0)
        Dim refill As New ModernButton With {.Text = "Refill Previous Data", .Role = ButtonRole.Secondary, .Width = 188, .Height = 36, .Margin = New Padding(0, 0, 8, 0)}
        Dim refresh As New ModernButton With {.Text = "Refresh", .Glyph = Glyph.Refresh, .Role = ButtonRole.Secondary, .Width = 112, .Height = 36, .Margin = New Padding(0)}
        AddHandler refill.Click, AddressOf RefillPrevious
        AddHandler refresh.Click, AddressOf RefreshForm
        actions.Controls.Add(refill)
        actions.Controls.Add(refresh)
        tools.Controls.Add(_showTitle)
        tools.Controls.Add(_dataFile)
        row.Controls.Add(titles, 0, 0)
        row.Controls.Add(actions, 1, 0)
        row.Controls.Add(tools, 2, 0)
        Return row
    End Function

    Private Function Body() As Control
        Return FormCard()
    End Function

    Private Function FormCard() As CardPanel
        Dim card As New CardPanel With {.Dock = DockStyle.Fill, .Margin = New Padding(0), .ShowHeader = False}
        Dim stack As New Panel With {.Dock = DockStyle.Fill, .AutoScroll = True, .BackColor = Theme.Card, .Padding = New Padding(4, 4, 12, 8)}
        _prashan.Text = "Include Prashan Kundli"
        _prashan.Dock = DockStyle.Top
        _prashan.Height = 28
        _language.Width = 220
        _language.Height = 34
        Dim langWrap As New Panel With {.Height = 58, .Dock = DockStyle.Top, .BackColor = Theme.Card}
        Dim langCaption As New Label With {.Text = "Language", .Font = Theme.LabelFont, .ForeColor = Theme.BodyText, .AutoSize = True, .Location = New Point(0, 0)}
        _language.Location = New Point(0, 24)
        langWrap.Controls.Add(_language)
        langWrap.Controls.Add(langCaption)
        _name.Height = Theme.InputHeight
        _born.Height = Theme.InputHeight
        _place.Height = Theme.InputHeight
        Dim sex As New FlowLayoutPanel With {.Height = 32, .Dock = DockStyle.Top, .WrapContents = False, .BackColor = Theme.Card}
        _male.Text = "Male"
        _female.Text = "Female"
        _male.Width = 80
        _female.Width = 90
        _male.GroupKey = "sex2"
        _female.GroupKey = "sex2"
        sex.Controls.Add(_male)
        sex.Controls.Add(_female)
        stack.Controls.Add(StackBlock("Place", _place))
        stack.Controls.Add(WhenBlock())
        stack.Controls.Add(StackBlock("Gender", sex))
        stack.Controls.Add(StackBlock("Name", _name))
        stack.Controls.Add(langWrap)
        stack.Controls.Add(_prashan)
        card.Body.Controls.Add(stack)
        Return card
    End Function

    Private Function WhenBlock() As Control
        Dim row As New TableLayoutPanel With {.Height = 70, .Dock = DockStyle.Top, .ColumnCount = 2, .BackColor = Theme.Card}
        row.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 55))
        row.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 45))
        _born.Dock = DockStyle.Top
        _born.Height = Theme.InputHeight
        Dim dateHost = StackBlock("Date of Birth (dd.mm.yyyy)", _born)
        Dim timeHost = StackBlock("Time (hh.mm)", BirthTimeRow())
        dateHost.Dock = DockStyle.Fill
        timeHost.Dock = DockStyle.Fill
        row.Controls.Add(dateHost, 0, 0)
        row.Controls.Add(timeHost, 1, 0)
        Return row
    End Function

    Private Function BirthTimeRow() As Control
        _hour.MaximumSize = New Size(96, Theme.InputHeight)
        _minute.MaximumSize = New Size(96, Theme.InputHeight)
        _ampm.MaximumSize = New Size(168, Theme.InputHeight)
        _hour.Dock = DockStyle.Fill
        _minute.Dock = DockStyle.Fill
        _ampm.Dock = DockStyle.Fill
        Dim row As New TableLayoutPanel With {.Height = Theme.InputHeight, .Dock = DockStyle.Top, .ColumnCount = 3, .BackColor = Theme.Card}
        row.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 84))
        row.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 84))
        row.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 168))
        row.Controls.Add(_hour, 0, 0)
        row.Controls.Add(_minute, 1, 0)
        row.Controls.Add(_ampm, 2, 0)
        Return row
    End Function

    Private Shared Function StackBlock(caption As String, field As Control) As Panel
        Dim host As New Panel With {.Dock = DockStyle.Top, .BackColor = Theme.Card, .Padding = New Padding(0, 0, 0, 8)}
        Dim labelHeight = If(caption = "", 0, 22)
        Dim label As New Label With {.Text = caption, .Font = Theme.LabelFont, .ForeColor = Theme.BodyText, .Dock = DockStyle.Top, .Height = labelHeight}
        field.Dock = DockStyle.Top
        If field.Height < 28 Then field.Height = Theme.InputHeight
        host.Controls.Add(field)
        host.Controls.Add(label)
        host.Height = label.Height + field.Height + host.Padding.Bottom
        Return host
    End Function

    Private Function CurrentRequest() As RunRequest
        Dim kind = "MEDIUM"
        Select Case ChoiceKey
            Case AppMenus.KundliKey
                kind = "KUNDALI"
            Case AppMenus.VarshKey
                kind = "VARSH"
            Case AppMenus.NumerologyKey
                kind = "NUMEROLOGY"
            Case AppMenus.LalKey
                kind = "LALKITAB"
            Case AppMenus.BioKey
                kind = "BIORHYTHMS"
            Case AppMenus.GraphKey
                kind = "GRAPHOLOGY"
        End Select
        Return New RunRequest With {
            .Kind = kind,
            .Name = _name.Text.Trim(),
            .BirthDate = _born.Text.Trim(),
            .BirthTime = _clock.Text.Trim(),
            .Morning = _ampm.SelectedIndex <> 1,
            .Male = Not _female.Checked,
            .Place = _place.Text.Trim(),
            .ShowTitle = _showTitle.Checked,
            .SpecialNo = _prashan.Checked,
            .Language = _language.SelectedIndex
        }
    End Function

    ''' <summary>Copies one search row onto this screen.</summary>
    Public Sub ApplyFound(hit As SearchHit)
        If hit Is Nothing Then Return
        _name.Text = hit.PersonName
        _born.Text = hit.BirthDate
        If hit.Gender.StartsWith("F", StringComparison.OrdinalIgnoreCase) Then _female.Checked = True Else _male.Checked = True
        ApplyClock(hit.BirthTime)
        Dim line As String
        For Each line In _places
            If line.StartsWith(hit.Place.Trim() & ",", StringComparison.OrdinalIgnoreCase) Then
                _place.Text = line
                Return
            End If
        Next
        If hit.Place <> "" Then _place.Text = hit.Place
    End Sub

    Private Sub ApplyClock(clock As String)
        Dim text = If(clock, "").Trim().Replace(":"c, "."c)
        Dim parts = text.Split("."c)
        Dim hour As Integer
        Dim minute As Integer
        If parts.Length < 2 OrElse Not Integer.TryParse(parts(0), hour) OrElse Not Integer.TryParse(parts(1), minute) Then Return
        Dim morning = True
        If hour > 12 Then
            morning = False
            hour -= 12
        ElseIf hour = 12 Then
            morning = False
        ElseIf hour = 0 Then
            hour = 12
        End If
        _clock.Text = hour.ToString("00") & "." & minute.ToString("00")
        If hour >= 1 AndAlso hour <= 12 Then _hour.SelectedIndex = hour - 1
        If minute >= 0 AndAlso minute <= 59 Then _minute.SelectedIndex = minute
        _ampm.SelectedIndex = If(morning, 0, 1)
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
            _born.Text = born
            _clock.Text = clock
            If male Then _male.Checked = True Else _female.Checked = True
            _ampm.SelectedIndex = If(morning, 0, 1)
            Dim line As String
            For Each line In _places
                If line.StartsWith(place.Trim() & ",", StringComparison.OrdinalIgnoreCase) Then
                    _place.Text = line
                    Exit For
                End If
            Next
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
        _male.Checked = True
        _born.Text = FormDefaults.Today()
        ApplyNow()
        _prashan.Checked = False
        _place.Lines = _places
        _place.Text = FormDefaults.Patiala(_places)
    End Sub

    Private Sub SyncClockFromParts(sender As Object, e As EventArgs)
        If _hour.SelectedText = "" OrElse _minute.SelectedText = "" Then Return
        _clock.Text = _hour.SelectedText & "." & _minute.SelectedText
    End Sub

    ''' <summary>Exit and OK buttons for the shell footer.</summary>
    Public Function CommandButtons() As ModernButton()
        Dim ok As New ModernButton With {.Text = "OK", .Role = ButtonRole.Primary, .Width = 110}
        Dim exitButton As New ModernButton With {.Text = "Exit", .Role = ButtonRole.Secondary, .Width = 100}
        AddHandler exitButton.Click, Sub() RaiseEvent ExitRequested(Me, EventArgs.Empty)
        Return New ModernButton() {exitButton, ok}
    End Function
End Class
