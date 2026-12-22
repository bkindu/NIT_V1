Imports System
Imports System.Collections.Generic
Imports System.Drawing
Imports System.Globalization
Imports System.Windows.Forms

''' <summary>Start page: zodiac cards, today's panchang with start and end times, kaal periods, and the mantra card.</summary>
Public Class HomeView
    Inherits UserControl

    Private ReadOnly _math As Func(Of PanchangMath)
    Private ReadOnly _date As New ModernTextBox()
    Private ReadOnly _place As New PlaceField()
    Private ReadOnly _header As New ReportHeader("Home")
    Private ReadOnly _strip As New FlowLayoutPanel()
    Private ReadOnly _cards As New List(Of ZodiacCard)()
    Private ReadOnly _summary As New SummaryStrip()
    Private ReadOnly _limbs As New ReportDataTable()
    Private ReadOnly _kaal As New ReportDataTable()
    Private ReadOnly _sunMoon As New KeyValueTable()
    Private ReadOnly _terms As New KeyValueTable()
    Private ReadOnly _zodiacSection As New ReportSection("Rashi today")
    Private ReadOnly _limbsSection As New ReportSection("Panchang")
    Private ReadOnly _kaalSection As New ReportSection("Kaal and muhurat")
    Private ReadOnly _sunMoonSection As New ReportSection("Sun and Moon")
    Private ReadOnly _termsSection As New ReportSection("Calendar terms")
    Private ReadOnly _mantraSection As New ReportSection("Mantra of the day")
    Private ReadOnly _mantra As MantraCard
    Private ReadOnly _clock As New Timer() With {.Interval = 60000}
    Private _snap As PanchangSnapshot
    Private _shownDay As Date
    Private _dayQueued As Boolean

    Public Event PlaceRequested(line As String)
    Public Event StatusChanged(text As String)
    Public Event OpenPanchang()

    Public Sub New(places As IReadOnlyList(Of String), math As Func(Of PanchangMath))
        _math = math
        Dock = DockStyle.Fill
        BackColor = Theme.Window
        _place.Lines = places
        _place.LoadLines = AddressOf PlaceCatalog.LoadLines
        _place.Text = FormDefaults.Patiala(places)
        _date.Text = FormDefaults.Today()
        _date.AccessibleName = "Home date"
        AddHandler _place.PlaceRequested, Sub(line As String) RaiseEvent PlaceRequested(line)

        _limbs.SetColumns(PanchangRows.LimbColumns)
        _kaal.SetColumns(PanchangRows.KaalColumns)
        _limbsSection.SetBody(_limbs)
        _kaalSection.SetBody(_kaal)
        _sunMoonSection.SetBody(_sunMoon)
        _termsSection.SetBody(_terms)
        _zodiacSection.SetBody(BuildStrip())
        _zodiacSection.Note = "Moon sign at sunrise is highlighted"
        _mantra = New MantraCard(MantraCatalog.Load())
        _mantraSection.SetBody(_mantra)

        _header.AddButton(Command("Open full Panchang", False, Sub() RaiseEvent OpenPanchang()))

        Dim page As New ReportPage()
        page.SetHeader(_header)
        page.Add(Filters())
        page.Add(_zodiacSection)
        page.Add(New ReportSplit(LeftColumn(), _mantraSection, 66.0F))
        page.Add(New ReportFooter())
        Controls.Add(page)

        AddHandler _clock.Tick, Sub() ShowRunning()
        AddHandler VisibleChanged, AddressOf OnShown
    End Sub

    Private Sub OnShown(sender As Object, e As EventArgs)
        _clock.Enabled = Visible
        If Not Visible OrElse _dayQueued Then Return
        _dayQueued = True
        Dim run As New Action(AddressOf LoadDay)
        If IsHandleCreated Then
            BeginInvoke(run)
        Else
            AddHandler HandleCreated, Sub() BeginInvoke(run)
        End If
    End Sub

    Protected Overrides Function ProcessCmdKey(ByRef msg As Message, keyData As Keys) As Boolean
        If keyData = Keys.F5 Then
            LoadDay()
            Return True
        End If
        If keyData = Keys.Return AndAlso _date.ContainsFocus Then
            LoadDay()
            Return True
        End If
        Return MyBase.ProcessCmdKey(msg, keyData)
    End Function

    Private Function LeftColumn() As Control
        Dim stack As New TableLayoutPanel With {.Dock = DockStyle.Top, .AutoSize = True, .AutoSizeMode = AutoSizeMode.GrowAndShrink, .ColumnCount = 1, .BackColor = Theme.Window}
        stack.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        Dim blocks As Control() = {_summary, _limbsSection, _kaalSection, New ReportSplit(_sunMoonSection, _termsSection)}
        Dim row = 0
        For Each block In blocks
            stack.RowStyles.Add(New RowStyle(SizeType.AutoSize))
            block.Dock = DockStyle.Top
            stack.Controls.Add(block, 0, row)
            row += 1
        Next
        stack.RowCount = row
        Return stack
    End Function

    Private Function BuildStrip() As Control
        _strip.AutoSize = False
        _strip.WrapContents = True
        _strip.Dock = DockStyle.Top
        _strip.BackColor = Theme.Window
        _strip.Margin = Padding.Empty
        _strip.Padding = Padding.Empty
        For Each rashi In RashiCatalog.All()
            Dim card As New ZodiacCard(rashi)
            _cards.Add(card)
            _strip.Controls.Add(card)
        Next
        AddHandler _strip.Resize, Sub() FitStrip()
        FitStrip()
        Return _strip
    End Function

    Private Sub FitStrip()
        If _cards.Count = 0 Then Return
        Dim card = _cards(0)
        Dim cellW = card.Width + card.Margin.Horizontal
        Dim cellH = card.Height + card.Margin.Vertical
        Dim perRow = Math.Max(1, _strip.ClientSize.Width \ Math.Max(1, cellW))
        Dim rows = (_cards.Count + perRow - 1) \ perRow
        Dim wanted = rows * cellH
        If _strip.Height <> wanted Then _strip.Height = wanted
    End Sub

    Private Function Filters() As Control
        Dim row As New TableLayoutPanel With {.Dock = DockStyle.Top, .AutoSize = True, .ColumnCount = 6, .BackColor = Theme.Window}
        row.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        row.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        row.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        row.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        row.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        row.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        row.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        row.Controls.Add(Field("Date (dd.mm.yyyy)", _date), 0, 0)
        row.Controls.Add(Field("", Command("Previous", False, Sub() Shift(-1))), 1, 0)
        row.Controls.Add(Field("", Command("Today", False, Sub()
                                                               _date.Text = FormDefaults.Today()
                                                               LoadDay()
                                                           End Sub)), 2, 0)
        row.Controls.Add(Field("", Command("Next", False, Sub() Shift(1))), 3, 0)
        row.Controls.Add(Field("Place", _place), 4, 0)
        Dim refresh = Command("Refresh", True, Sub() LoadDay())
        refresh.Glyph = Glyph.Refresh
        row.Controls.Add(Field("", refresh), 5, 0)
        Return row
    End Function

    Private Shared Function Command(text As String, primary As Boolean, handler As Action) As ModernButton
        Dim button As New ModernButton With {
            .Text = text,
            .Role = If(primary, ButtonRole.Primary, ButtonRole.Secondary),
            .Width = Math.Max(96, 12 + text.Length * 8 + If(primary, 24, 0)),
            .Height = Theme.ButtonHeight,
            .AccessibleName = text
        }
        AddHandler button.Click, Sub() handler()
        Return button
    End Function

    Private Shared Function Field(caption As String, child As Control) As Control
        Dim host As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 1, .RowCount = 2, .Margin = New Padding(0, 0, 8, 0), .BackColor = Theme.Window}
        host.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        host.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        host.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        host.Controls.Add(New Label With {.Text = caption, .Dock = DockStyle.Fill, .TextAlign = ContentAlignment.BottomLeft, .Font = Theme.ReportLabel, .ForeColor = Theme.TextMuted, .Margin = Padding.Empty}, 0, 0)
        child.Dock = DockStyle.Fill
        child.Margin = Padding.Empty
        host.Controls.Add(child, 0, 1)
        host.Height = 20 + Theme.InputHeight
        Return host
    End Function

    Private Sub Shift(days As Integer)
        Dim day As Date
        If Not MuhuratDate.TryParse(_date.Text, "dd.MM.yyyy", day) Then
            RaiseEvent StatusChanged("Enter a date as dd.mm.yyyy")
            Return
        End If
        _date.Text = day.AddDays(days).ToString("dd.MM.yyyy", CultureInfo.InvariantCulture)
        LoadDay()
    End Sub

    Private Sub LoadDay()
        Dim day As Date
        If Not MuhuratDate.TryParse(_date.Text, "dd.MM.yyyy", day) Then
            RaiseEvent StatusChanged("Enter a date as dd.mm.yyyy")
            Return
        End If
        If _place.Text = "" Then
            RaiseEvent StatusChanged("Please click 'Place' from drop down List")
            Return
        End If
        Dim math = If(_math Is Nothing, Nothing, _math())
        If math Is Nothing OrElse math.Day Is Nothing Then
            _snap = New PanchangSnapshot With {.Error = "Calculation is not connected."}
        Else
            _snap = math.Day(day, _place.Text)
        End If
        If _snap Is Nothing Then _snap = New PanchangSnapshot With {.Error = "No panchang for this day."}
        RaiseEvent StatusChanged(If(_snap.Error <> "", _snap.Error, "Ready"))
        _shownDay = day
        ShowDay()
    End Sub

    Private Sub ShowDay()
        Dim day = _shownDay
        _header.Subject = day.ToString("dddd, d MMMM yyyy", CultureInfo.InvariantCulture) & " · " & PlaceCaption(_place.Text)
        Dim vaarName = HinduVaar.Name(_snap.Vaar)
        If vaarName = "" Then vaarName = day.ToString("dddd", CultureInfo.InvariantCulture)
        _summary.SetItems(New KeyValuePair(Of String, String)() {
            Pair("Tithi", _snap.Tithi),
            Pair("Nakshatra", _snap.Nakshatra),
            Pair("Vaar", vaarName),
            Pair("Moon sign", _snap.Rashi)
        })
        _limbsSection.Note = If(_snap.HasTimes, "Times are local clock time", "Start times are not available for this day")
        _sunMoon.SetRows(PanchangRows.SunMoon(_snap))
        Dim chandra = _snap.ChandraMasa
        If chandra = "" Then
            Try
                chandra = New ChandraMasaRepository().NameOn(day)
            Catch
                chandra = ""
            End Try
        End If
        _terms.SetRows(New KeyValuePair(Of String, String)() {
            Pair("Vikrami Samvat", _snap.Samvat),
            Pair("Saka", _snap.Saka),
            Pair("Chandra Masa", chandra),
            Pair("Paksha", _snap.Paksha),
            Pair("Ritu", _snap.Ritu),
            Pair("Ayan", _snap.Ayan),
            Pair("Sun sign", _snap.SunSign),
            Pair("Moon sign", _snap.Rashi)
        })
        For Each card In _cards
            card.SetMoon(_snap.MoonSignNo)
        Next
        _mantra.ShowDay(day.DayOfWeek)
        ShowRunning()
    End Sub

    ''' <summary>Redraws the limb and kaal tables so the running item stays highlighted.</summary>
    Private Sub ShowRunning()
        If _snap Is Nothing Then Return
        Dim now = Date.Now
        Dim limbs = PanchangRows.Limbs(_snap, _shownDay, now)
        Dim kaal = PanchangRows.Kaal(_snap, now)
        Dim key = RunningKey(limbs) & "|" & RunningKey(kaal)
        If _snapShown Is _snap AndAlso key = _runningKey Then Return
        _snapShown = _snap
        _runningKey = key
        _limbs.SetRows(limbs)
        _kaal.SetRows(kaal)
    End Sub

    Private _snapShown As PanchangSnapshot
    Private _runningKey As String = ""

    Private Shared Function RunningKey(rows As List(Of ReportRow)) As String
        Dim marks As New List(Of String)()
        For index = 0 To rows.Count - 1
            If Not rows(index).RowBack.IsEmpty Then marks.Add(index.ToString(CultureInfo.InvariantCulture))
        Next
        Return String.Join(",", marks)
    End Function

    Private Shared Function Pair(label As String, value As String) As KeyValuePair(Of String, String)
        Return New KeyValuePair(Of String, String)(label, If(value, ""))
    End Function

    Private Shared Function PlaceCaption(line As String) As String
        If line Is Nothing OrElse line.Trim() = "" Then Return ""
        Dim parts = line.Split(","c)
        Dim city = TitleWord(parts(0))
        If parts.Length < 2 Then Return city
        Dim country = TitleWord(parts(1))
        If country = "" Then Return city
        Return city & ", " & country
    End Function

    Private Shared Function TitleWord(value As String) As String
        Dim text = If(value, "").Trim().ToLower(CultureInfo.InvariantCulture)
        If text = "" Then Return ""
        Return CultureInfo.InvariantCulture.TextInfo.ToTitleCase(text)
    End Function

    Protected Overrides Sub Dispose(disposing As Boolean)
        If disposing Then _clock.Dispose()
        MyBase.Dispose(disposing)
    End Sub
End Class
