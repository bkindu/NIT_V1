Imports System
Imports System.Collections.Generic
Imports System.Drawing
Imports System.Globalization
Imports System.Windows.Forms

''' <summary>One-day panchang on the shared report sheet. Stored rows win. Otherwise FnPanchang fills the tables.</summary>
Public Class PanchangDashboardView
    Inherits UserControl
    Implements IPrintableView

    Private ReadOnly _math As PanchangMath
    Private ReadOnly _date As New ModernTextBox()
    Private ReadOnly _place As New PlaceField()
    Private ReadOnly _header As New ReportHeader("Panchang")
    Private ReadOnly _chip As New Label()
    Private ReadOnly _limbs As New ReportDataTable()
    Private ReadOnly _times As New KeyValueTable()
    Private ReadOnly _terms As New KeyValueTable()
    Private ReadOnly _limbsSection As New ReportSection("Five limbs of the day")
    Private ReadOnly _timesSection As New ReportSection("Sun and special times")
    Private ReadOnly _termsSection As New ReportSection("Calendar terms")
    Private ReadOnly _chaturSection As New ReportSection("Chatur-Ghatika")
    Private ReadOnly _doshaSection As New ReportSection("Dosha")
    Private ReadOnly _monthSection As New ReportSection("")
    Private _snap As PanchangSnapshot

    Public Event OpenFinder()
    Public Event OpenImport()
    Public Event PrintRequested(model As MuhuratReportModel)
    Public Event PlaceRequested(line As String)
    Public Event StatusChanged(text As String)
    Public Event BackRequested As EventHandler

    Public Sub New(places As IReadOnlyList(Of String), math As PanchangMath)
        _math = math
        Dock = DockStyle.Fill
        BackColor = Theme.Window
        _place.Lines = places
        _place.LoadLines = AddressOf PlaceCatalog.LoadLines
        _place.Text = FormDefaults.Patiala(places)
        _date.Text = FormDefaults.Today()
        AddHandler _place.PlaceRequested, Sub(line As String) RaiseEvent PlaceRequested(line)
        _limbs.SetColumns(New String() {"Element", "Name", "Ends at"})
        _limbsSection.SetBody(_limbs)
        _timesSection.SetBody(_times)
        _termsSection.SetBody(_terms)
        _chaturSection.SetBody(New NoteBox("No day parts for this vaar.", False))
        _doshaSection.SetBody(New NoteBox("", False))
        BuildHeader()
        Dim page As New ReportPage()
        page.SetHeader(_header)
        page.Add(Filters())
        page.Add(_limbsSection)
        page.Add(New ReportSplit(_timesSection, _termsSection))
        page.Add(_chaturSection)
        page.Add(_doshaSection)
        page.Add(_monthSection)
        page.Add(New ReportFooter())
        Controls.Add(page)
        AddHandler VisibleChanged, AddressOf QueueDay
    End Sub

    Private _dayQueued As Boolean

    ''' <summary>Lets the page paint, then reads the day. The astronomy call stays off the first layout.</summary>
    Private Sub QueueDay(sender As Object, e As EventArgs)
        If Not Visible OrElse _dayQueued Then Return
        _dayQueued = True
        Dim run As New Action(AddressOf LoadDay)
        If IsHandleCreated Then
            BeginInvoke(run)
        Else
            AddHandler HandleCreated, Sub() BeginInvoke(run)
        End If
    End Sub

    Private Sub BuildHeader()
        _header.AddButton(Command("Back to Entry", False, Sub() RaiseEvent BackRequested(Me, EventArgs.Empty)))
        _header.AddButton(Command("Export PDF", False, AddressOf RaisePrint))
        _header.AddButton(Command("Print", True, AddressOf RaisePrint))
    End Sub

    Private Function Filters() As Control
        Dim row As New TableLayoutPanel With {.Dock = DockStyle.Top, .AutoSize = True, .ColumnCount = 9, .BackColor = Theme.Window}
        row.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        row.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        row.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        row.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        row.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        row.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        row.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        row.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        row.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        row.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        _date.Dock = DockStyle.Top
        _date.AccessibleName = "Panchang date"
        Dim previous = Command("Previous", False, Sub() Shift(-1))
        Dim today = Command("Today", False, Sub()
                                                _date.Text = FormDefaults.Today()
                                                LoadDay()
                                            End Sub)
        Dim nextDay = Command("Next", False, Sub() Shift(1))
        Dim calculate = Command("Calculate", True, Sub() LoadDay())
        row.Controls.Add(Field("Date (dd.mm.yyyy)", _date), 0, 0)
        row.Controls.Add(Field("", previous), 1, 0)
        row.Controls.Add(Field("", today), 2, 0)
        row.Controls.Add(Field("", nextDay), 3, 0)
        row.Controls.Add(Field("Place", _place), 4, 0)
        row.Controls.Add(Field("", Command("Muhurat Finder", False, Sub() RaiseEvent OpenFinder())), 5, 0)
        row.Controls.Add(Field("", Command("Import", False, Sub() RaiseEvent OpenImport())), 6, 0)
        row.Controls.Add(Field("", calculate), 7, 0)
        _chip.AutoSize = True
        _chip.Font = Theme.ReportLabel
        _chip.ForeColor = Theme.Primary
        _chip.TextAlign = ContentAlignment.MiddleLeft
        _chip.Dock = DockStyle.Fill
        _chip.AccessibleName = "Panchang source"
        row.Controls.Add(Field("", _chip), 8, 0)
        Return row
    End Function

    Private Shared Function Command(text As String, primary As Boolean, handler As EventHandler) As ModernButton
        Dim button As New ModernButton With {
            .Text = text,
            .Role = If(primary, ButtonRole.Primary, ButtonRole.Secondary),
            .Width = Math.Max(96, 12 + text.Length * 8),
            .Height = Theme.ButtonHeight,
            .AccessibleName = text
        }
        AddHandler button.Click, handler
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

    Private Shared Function DbNote() As String
        Return "Panchang database is not connected."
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
        Dim key = PlaceChoice.FromLine(_place.Text).Key
        Dim stored As PanchangSnapshot = Nothing
        Dim dbError = ""
        Try
            stored = New PanchangDailyRepository().Find(day, key)
        Catch ex As Exception
            dbError = ex.Message
        End Try
        If stored IsNot Nothing Then
            _snap = stored
            _chip.Text = If(stored.Source = "", "", stored.Source)
        ElseIf _math IsNot Nothing AndAlso _math.Day IsNot Nothing Then
            _snap = _math.Day(day, _place.Text)
            _chip.Text = "CALCULATED"
        Else
            _snap = New PanchangSnapshot With {.Error = "Calculation is not connected."}
            _chip.Text = ""
        End If
        If _snap Is Nothing Then _snap = New PanchangSnapshot()
        If _snap.Error <> "" Then
            RaiseEvent StatusChanged(_snap.Error)
        ElseIf dbError <> "" AndAlso stored Is Nothing Then
            RaiseEvent StatusChanged(DbNote())
        Else
            Dim name = ChartSession.Current.Name
            RaiseEvent StatusChanged(If(name = "", "Ready", "Ready · " & name))
        End If
        ShowDay(day)
    End Sub

    Private Sub ShowDay(day As Date)
        _header.Subject = day.ToString("dddd, d MMMM yyyy", CultureInfo.InvariantCulture) & " · " & PlaceCaption(_place.Text)
        Dim vaarName = HinduVaar.Name(_snap.Vaar)
        Dim vaarHint = ""
        If vaarName = "" Then
            vaarName = day.ToString("dddd", CultureInfo.InvariantCulture)
            vaarHint = "Derived from the date"
        End If
        Dim rows As New List(Of ReportRow)()
        rows.Add(Limb("Tithi", _snap.Tithi, _snap.TithiEnd, ""))
        rows.Add(Limb("Nakshatra", _snap.Nakshatra, _snap.NakshatraEnd, ""))
        rows.Add(Limb("Yoga", _snap.Yoga, _snap.YogaEnd, ""))
        rows.Add(Limb("Karan", _snap.Karan, _snap.KaranEnd, ""))
        rows.Add(Limb("Vaar", vaarName, "", vaarHint))
        _limbs.SetRows(rows)
        _times.SetRows(New KeyValuePair(Of String, String)() {
            Pair("Sunrise", _snap.Sunrise),
            Pair("Sunset", _snap.Sunset),
            Pair("Abhijit", _snap.Abhijit),
            Pair("Rahu Kaal", _snap.RahuKaal),
            Pair("Dinman", _snap.Dinman),
            Pair("Ishatkal", _snap.Ishatkal)
        })
        Dim chandra = _snap.ChandraMasa
        If chandra = "" Then
            Try
                chandra = New ChandraMasaRepository().NameOn(day)
            Catch
                chandra = ""
            End Try
        End If
        _terms.SetRows(New KeyValuePair(Of String, String)() {
            Pair("Paksha", _snap.Paksha),
            Pair("Moon sign", _snap.Rashi),
            Pair("Vikrami Samvat", _snap.Samvat),
            Pair("Saka", _snap.Saka),
            Pair("Ayan", _snap.Ayan),
            Pair("Gola", _snap.Gola),
            Pair("Ritu", _snap.Ritu),
            Pair("Saur Maas", _snap.SaurMaas),
            Pair("Chandra Masa", chandra)
        })
        ShowParts()
        ShowDosha(day)
        ShowCalendar(day)
    End Sub

    Private Shared Function Limb(element As String, name As String, ends As String, hint As String) As ReportRow
        Return New ReportRow With {
            .Cells = New String() {element, name, ends},
            .Hint = hint,
            .HintColumn = 1,
            .RightAlign = New Boolean() {False, False, True}
        }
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

    Private Sub ShowParts()
        If _snap.Parts Is Nothing OrElse _snap.Parts.Count = 0 Then
            _chaturSection.SetBody(New NoteBox("No day parts for this vaar.", False))
            Return
        End If
        Dim table As New ReportDataTable()
        table.SetColumns(New String() {"Part", "Time", "Effect"})
        Dim rows As New List(Of ReportRow)()
        Dim part As PanchangPart
        For Each part In _snap.Parts
            rows.Add(New ReportRow With {.Cells = New String() {part.Name, part.Clock, part.Effect}})
        Next
        table.SetRows(rows)
        _chaturSection.SetBody(table)
    End Sub

    Private Sub ShowDosha(day As Date)
        Try
            Dim rows = New DoshaPeriodRepository().Covering(day)
            If rows.Count = 0 Then
                _doshaSection.SetBody(New NoteBox("Dosha data not loaded", False))
                Return
            End If
            Dim lines As New List(Of String)()
            Dim row As DoshaSpan
            For Each row In rows
                lines.Add(row.Code & If(row.Note = "", "", "  " & row.Note))
            Next
            _doshaSection.SetBody(New NarrativeBlock(String.Join(Environment.NewLine, lines)))
        Catch
            _doshaSection.SetBody(New NoteBox("Panchang database is not connected, so doshas cannot be shown.", True))
        End Try
    End Sub

    Private Sub ShowCalendar(day As Date)
        _monthSection.TitleText = day.ToString("MMMM yyyy", CultureInfo.InvariantCulture)
        Dim grid As New TableLayoutPanel With {.ColumnCount = 7, .RowCount = 7, .Dock = DockStyle.Top, .Height = Theme.Px(Me, 240), .BackColor = Theme.Window}
        Dim index = 0
        While index < 7
            grid.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F / 7.0F))
            index += 1
        End While
        Dim names = {"Su", "Mo", "Tu", "We", "Th", "Fr", "Sa"}
        index = 0
        While index < 7
            grid.RowStyles.Add(New RowStyle(SizeType.Absolute, Theme.Px(Me, 32)))
            grid.Controls.Add(New Label With {.Text = names(index), .Font = Theme.ReportLabel, .ForeColor = Theme.TextMuted, .TextAlign = ContentAlignment.MiddleCenter, .Dock = DockStyle.Fill}, index, 0)
            index += 1
        End While
        Dim first = New Date(day.Year, day.Month, 1)
        Dim column = CInt(first.DayOfWeek)
        Dim row = 1
        Dim number = 1
        Dim days = Date.DaysInMonth(day.Year, day.Month)
        While number <= days
            If grid.RowStyles.Count <= row Then grid.RowStyles.Add(New RowStyle(SizeType.Absolute, Theme.Px(Me, 32)))
            Dim cell As New Label With {.Text = number.ToString(CultureInfo.InvariantCulture), .TextAlign = ContentAlignment.MiddleCenter, .Dock = DockStyle.Fill, .Font = Theme.Body, .Margin = New Padding(4)}
            If number = day.Day Then
                cell.BackColor = Theme.Primary
                cell.ForeColor = Theme.White
            Else
                cell.ForeColor = Theme.BodyText
            End If
            grid.Controls.Add(cell, column, row)
            column += 1
            If column = 7 Then
                column = 0
                row += 1
            End If
            number += 1
        End While
        grid.Height = Theme.Px(Me, 32) * (row + 1)
        _monthSection.SetBody(grid)
    End Sub

    Public ReadOnly Property PrintableKind As String Implements IPrintableView.PrintableKind
        Get
            Return If(_snap IsNot Nothing, "PANCHANG", "")
        End Get
    End Property

    Public Function PreparePrintKind() As String Implements IPrintableView.PreparePrintKind
        Dim model = BuildPrintModel()
        If model Is Nothing Then Return ""
        Dim text = model.ReportText()
        If String.IsNullOrEmpty(text) Then Return ""
        ReportShelf.Store("PANCHANG", model.Title, "", text)
        Return "PANCHANG"
    End Function

    Private Function BuildPrintModel() As MuhuratReportModel
        If _snap Is Nothing Then Return Nothing
        Dim model As New MuhuratReportModel With {.Title = "PANCHANG  " & _date.Text, .Place = _place.Text}
        model.Rows.Add(New String() {"Tithi", _snap.Tithi, _snap.TithiEnd})
        model.Rows.Add(New String() {"Nakshatra", _snap.Nakshatra, _snap.NakshatraEnd})
        model.Rows.Add(New String() {"Yoga", _snap.Yoga, _snap.YogaEnd})
        model.Rows.Add(New String() {"Karan", _snap.Karan, _snap.KaranEnd})
        model.Rows.Add(New String() {"Vaar", HinduVaar.Name(_snap.Vaar)})
        model.Rows.Add(New String() {"Paksha", _snap.Paksha})
        model.Rows.Add(New String() {"Moon sign", _snap.Rashi})
        model.Rows.Add(New String() {"Sunrise", _snap.Sunrise})
        model.Rows.Add(New String() {"Sunset", _snap.Sunset})
        model.Rows.Add(New String() {"Abhijit", _snap.Abhijit})
        model.Rows.Add(New String() {"Rahu Kaal", _snap.RahuKaal})
        model.Rows.Add(New String() {"Dinman", _snap.Dinman})
        model.Rows.Add(New String() {"Ishatkal", _snap.Ishatkal})
        Return model
    End Function

    Private Sub RaisePrint(sender As Object, e As EventArgs)
        Dim model = BuildPrintModel()
        If model Is Nothing Then Return
        RaiseEvent PrintRequested(model)
    End Sub
End Class
