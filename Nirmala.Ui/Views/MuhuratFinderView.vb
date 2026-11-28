Imports System
Imports System.Collections.Generic
Imports System.Drawing
Imports System.Globalization
Imports System.Windows.Forms

''' <summary>Searches a muhurat type. Special rows come from MySQL. Empty specials use the existing rule.</summary>
Public Class MuhuratFinderView
    Inherits UserControl
    Implements IPrintableView

    Private ReadOnly _math As PanchangMath
    Private ReadOnly _date As New ModernTextBox()
    Private ReadOnly _place As New PlaceField()
    Private ReadOnly _sunrise As New ModernCheckBox()
    Private ReadOnly _clock As New ModernTextBox()
    Private ReadOnly _kindRadios As New List(Of ModernRadioButton)()
    Private ReadOnly _skip As New ModernCheckBox()
    Private ReadOnly _boy As New ModernComboBox()
    Private ReadOnly _girl As New ModernComboBox()
    Private ReadOnly _facts As New KeyValueTable()
    Private ReadOnly _grid As New DataGridView()
    Private ReadOnly _hits As New List(Of MuhuratHit)()
    Private ReadOnly _print As ModernButton
    Private _kind As MuhuratKind

    Public Event BackRequested()
    Public Event PlaceRequested(line As String)
    Public Event PrintRequested(model As MuhuratReportModel)
    Public Event StatusChanged(text As String)

    Public ReadOnly Property PrintableKind As String Implements IPrintableView.PrintableKind
        Get
            Return If(_hits.Count > 0, "MUHURAT", "")
        End Get
    End Property

    Public Function PreparePrintKind() As String Implements IPrintableView.PreparePrintKind
        If _hits.Count = 0 Then Return ""
        Dim model = Report()
        If model Is Nothing Then Return ""
        Dim text = model.ReportText()
        If String.IsNullOrEmpty(text) Then Return ""
        ReportShelf.Store("MUHURAT", model.Title, "", text)
        Return "MUHURAT"
    End Function

    Public Sub New(places As IReadOnlyList(Of String), math As PanchangMath)
        _math = math
        Dock = DockStyle.Fill
        BackColor = Theme.Window
        _place.Lines = places
        _place.LoadLines = AddressOf PlaceCatalog.LoadLines
        _place.Text = FormDefaults.Patiala(places)
        _place.AccessibleName = "Place"
        _date.Text = FormDefaults.Today()
        _date.AccessibleName = "From date"
        _clock.AccessibleName = "Time"
        PrepareCheck(_sunrise, "Sunrise", True)
        PrepareCheck(_skip, "Skip dates earlier than today + 15 days", True)
        AddHandler _sunrise.CheckedChanged, Sub() _clock.Enabled = Not _sunrise.Checked
        _clock.Enabled = False
        FillRashi(_boy)
        FillRashi(_girl)
        _boy.AccessibleName = "Boy rashi"
        _girl.AccessibleName = "Girl rashi"
        Dim kind As MuhuratKind
        For Each kind In MuhuratKind.All()
            Dim radio As New ModernRadioButton With {
                .Text = kind.Title,
                .GroupKey = "muhurat-kind",
                .Height = Theme.ButtonHeight,
                .MinimumSize = New Size(0, Theme.ButtonHeight),
                .Dock = DockStyle.Fill,
                .Font = Theme.Body,
                .ForeColor = Theme.BodyText,
                .Margin = New Padding(0, 0, 0, Theme.Px(Me, 4)),
                .AccessibleName = kind.Title
            }
            _kindRadios.Add(radio)
        Next
        If _kindRadios.Count > 0 Then _kindRadios(0).Checked = True
        _grid.Dock = DockStyle.Fill
        _grid.ReadOnly = True
        _grid.AllowUserToAddRows = False
        _grid.RowHeadersVisible = False
        _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        _grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        _grid.ColumnHeadersHeight = Theme.InputHeight
        _grid.RowTemplate.Height = Theme.InputHeight
        _grid.Columns.Add("date", "Date")
        _grid.Columns.Add("vaar", "Vaar")
        _grid.Columns.Add("time", "Muhurat time")
        _grid.Columns.Add("source", "Source")
        _grid.Columns.Add("dosha", "Dosha")
        _grid.Columns.Add("details", "Details")
        DataGridStyler.Apply(_grid)
        ShowFacts("", "", "")
        _print = Command("Print", True, Sub() RaiseEvent PrintRequested(Report()))
        _print.Enabled = False
        _print.AccessibleDescription = "Search for a muhurat first"
        AddHandler _place.PlaceRequested, Sub(line As String) RaiseEvent PlaceRequested(line)
        Dim root As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 1,
            .RowCount = 2,
            .BackColor = Theme.Window,
            .Padding = New Padding(Theme.Px(Me, Theme.PagePadding))
        }
        root.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        root.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        root.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
        root.Controls.Add(Filters(), 0, 0)
        root.Controls.Add(BodyRow(), 0, 1)
        Controls.Add(root)
    End Sub

    Private Function Filters() As Control
        Dim grid As New FormGrid With {.BackColor = Theme.Window}
        Dim search As ModernButton = Command("Search", True, AddressOf RunSearch)
        grid.Place(Labeled("From date (dd.mm.yyyy)", _date, False), 3)
        grid.Place(Labeled("Time (hh.mm)", _clock, False), 2)
        grid.Place(Labeled(" ", _sunrise, False), 2)
        grid.Place(Labeled("Place", _place, False), 3)
        grid.Place(Labeled(" ", search, False), 2)
        Return grid
    End Function

    Private Function BodyRow() As Control
        Dim row As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 2,
            .RowCount = 1,
            .BackColor = Theme.Window,
            .Margin = New Padding(0, Theme.Px(Me, 8), 0, 0)
        }
        row.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 28))
        row.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 72))
        row.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
        Dim listCard As New CardPanel With {.Dock = DockStyle.Fill, .Title = "Type", .Margin = New Padding(0, 0, Theme.Px(Me, 8), 0)}
        Dim kinds As New TableLayoutPanel With {
            .Dock = DockStyle.Top,
            .AutoSize = True,
            .AutoSizeMode = AutoSizeMode.GrowAndShrink,
            .ColumnCount = 1,
            .BackColor = Theme.Card
        }
        kinds.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        Dim index = 0
        Dim radio As ModernRadioButton
        For Each radio In _kindRadios
            kinds.RowCount = index + 1
            kinds.RowStyles.Add(New RowStyle(SizeType.AutoSize))
            kinds.Controls.Add(radio, 0, index)
            index += 1
        Next
        listCard.Body.Controls.Add(kinds)
        Dim result As New CardPanel With {.Dock = DockStyle.Fill, .Title = "Results", .Margin = Padding.Empty}
        Dim stack As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 1,
            .RowCount = 5,
            .BackColor = Theme.Card
        }
        stack.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        stack.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        stack.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        stack.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        stack.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
        stack.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        _facts.Margin = New Padding(0, 0, 0, Theme.Px(Me, 8))
        _skip.Dock = DockStyle.Top
        _skip.Margin = New Padding(0, 0, 0, Theme.Px(Me, 8))
        Dim rashis As New FormGrid With {.BackColor = Theme.Card}
        rashis.Place(Labeled("Boy rashi", _boy, True), 6)
        rashis.Place(Labeled("Girl rashi", _girl, True), 6)
        stack.Controls.Add(_facts, 0, 0)
        stack.Controls.Add(_skip, 0, 1)
        stack.Controls.Add(rashis, 0, 2)
        stack.Controls.Add(_grid, 0, 3)
        stack.Controls.Add(Actions(), 0, 4)
        result.Body.Controls.Add(stack)
        row.Controls.Add(listCard, 0, 0)
        row.Controls.Add(result, 1, 0)
        Return row
    End Function

    Private Function Actions() As Control
        Dim bar As New TableLayoutPanel With {
            .Dock = DockStyle.Top,
            .AutoSize = True,
            .ColumnCount = 2,
            .BackColor = Theme.Card,
            .Margin = New Padding(0, Theme.Px(Me, 16), 0, 0)
        }
        bar.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50))
        bar.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50))
        bar.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        Dim width = Math.Max(96, 12 + "Back to Entry".Length * 8)
        Dim back As ModernButton = Command("Back to Entry", False, Sub() RaiseEvent BackRequested())
        back.Width = width
        _print.Width = width
        back.Anchor = AnchorStyles.Left
        _print.Anchor = AnchorStyles.Right
        back.Dock = DockStyle.None
        _print.Dock = DockStyle.None
        bar.Controls.Add(back, 0, 0)
        bar.Controls.Add(_print, 1, 0)
        Return bar
    End Function

    Private Function Command(text As String, primary As Boolean, handler As EventHandler) As ModernButton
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

    Private Sub PrepareCheck(box As ModernCheckBox, caption As String, checked As Boolean)
        box.Text = caption
        box.Font = Theme.Body
        box.ForeColor = Theme.BodyText
        box.Height = Theme.ButtonHeight
        box.Dock = DockStyle.Top
        box.AccessibleName = caption
        box.Checked = checked
    End Sub

    Private Function Labeled(caption As String, child As Control, onCard As Boolean) As Control
        Dim host As New TableLayoutPanel With {
            .Dock = DockStyle.Top,
            .AutoSize = True,
            .AutoSizeMode = AutoSizeMode.GrowAndShrink,
            .ColumnCount = 1,
            .RowCount = 2,
            .Margin = Padding.Empty,
            .BackColor = If(onCard, Theme.Card, Theme.Window)
        }
        host.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        host.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        host.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        host.Controls.Add(New Label With {
            .Text = caption,
            .AutoSize = True,
            .Font = Theme.LabelFont,
            .ForeColor = Theme.BodyText,
            .Margin = New Padding(0, 0, 0, Theme.Px(Me, 4))
        }, 0, 0)
        child.Dock = DockStyle.Top
        child.Margin = Padding.Empty
        host.Controls.Add(child, 0, 1)
        Return host
    End Function

    Private Sub ShowFacts(kind As String, period As String, found As String)
        Dim rows As New List(Of KeyValuePair(Of String, String))()
        rows.Add(New KeyValuePair(Of String, String)("Type", kind))
        rows.Add(New KeyValuePair(Of String, String)("Period", period))
        rows.Add(New KeyValuePair(Of String, String)("Found", found))
        _facts.SetRows(rows)
    End Sub

    Private Sub FillRashi(box As ModernComboBox)
        box.Items.Add("All rashi")
        Dim rashis = {"Mesha", "Vrishabha", "Mithuna", "Karka", "Simha", "Kanya", "Tula", "Vrishchika", "Dhanu", "Makara", "Kumbha", "Meena"}
        For Each rashi In rashis
            box.Items.Add(rashi)
        Next
        box.SelectedIndex = 0
    End Sub

    Private Sub RunSearch(sender As Object, e As EventArgs)
        Dim day As Date
        If Not MuhuratDate.TryParse(_date.Text, "dd.MM.yyyy", day) Then
            RaiseEvent StatusChanged("Enter a date as dd.mm.yyyy")
            Return
        End If
        If _place.Text = "" Then
            RaiseEvent StatusChanged("Please click 'Place' from drop down List")
            Return
        End If
        If Not _sunrise.Checked AndAlso _clock.Text.Trim() = "" Then
            RaiseEvent StatusChanged("Enter the time as hh.mm")
            Return
        End If
        _kind = SelectedKind()
        UseWaitCursor = True
        Try
            _hits.Clear()
            If _kind.Code = "RAHU" Then
                _hits.AddRange(MuhuratSearch.Rahu(day, AddressOf VaarNumber, AddressOf DoshaText))
            ElseIf _kind.Code = "ABHIJIT" OrElse _kind.Code = "CHATUR" Then
                AddCalculated(day)
            ElseIf _kind.Code = "VIVAH" Then
                AddMarriage(day)
            Else
                AddSpecialOrRule(day)
            End If
            Bind()
            Dim last = day.AddDays(_kind.Days - 1)
            ShowFacts(_kind.Title,
                      day.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture) & " – " & last.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture),
                      _hits.Count.ToString(CultureInfo.InvariantCulture))
            RaiseEvent StatusChanged("Ready")
        Finally
            UseWaitCursor = False
        End Try
    End Sub

    Private Sub AddCalculated(day As Date)
        If _math Is Nothing OrElse _math.Day Is Nothing Then
            RaiseEvent StatusChanged("Calculation is not connected.")
            Return
        End If
        Dim snap = _math.Day(day, _place.Text)
        If snap Is Nothing OrElse snap.Error <> "" Then
            RaiseEvent StatusChanged(If(snap Is Nothing, "No result", snap.Error))
            Return
        End If
        If _kind.Code = "ABHIJIT" Then
            _hits.Add(MuhuratSearch.FromSnapshot(day, HinduVaar.Name(snap.Vaar), snap.Abhijit, "", DoshaText(day)))
        Else
            Dim detail = ""
            For Each part In snap.Parts
                detail &= part.Name & " " & part.Clock & " " & part.Effect & Environment.NewLine
            Next
            _hits.Add(MuhuratSearch.FromSnapshot(day, HinduVaar.Name(snap.Vaar), snap.Sunrise & " – " & snap.Sunset, detail, DoshaText(day)))
        End If
    End Sub

    Private Sub AddMarriage(day As Date)
        Dim rows As List(Of VivahDateRow) = Nothing
        Try
            rows = New VivahMuhurtaRepository().Dates(day, day.AddDays(_kind.Days - 1), RashiNo(_boy), SideOf(_boy))
        Catch ex As Exception
            RaiseEvent StatusChanged(ex.Message)
            Return
        End Try
        _hits.AddRange(MuhuratSearch.Marriage(rows, _skip.Checked, Date.Today, AddressOf VaarName, AddressOf DoshaText, AddressOf MarriageDetail))
        If _hits.Count = 0 Then RaiseEvent StatusChanged("No rows in vivah_muhurta_date for this period.")
    End Sub

    Private Function MarriageDetail(day As Date) As String
        Dim text = ""
        Try
            Dim lagnas = New VivahMuhurtaRepository().Lagnas(day)
            For Each row In lagnas
                Dim clock = ""
                If _math IsNot Nothing AndAlso _math.Lagna IsNot Nothing Then clock = _math.Lagna(day, _place.Text, row.LagnaNo)
                text &= "Lagna " & row.LagnaNo.ToString(CultureInfo.InvariantCulture) & " " & clock & " " & row.Remark & Environment.NewLine
            Next
        Catch ex As Exception
            text = ex.Message
        End Try
        If _math IsNot Nothing AndAlso _math.Pooja IsNot Nothing Then text &= _math.Pooja(day, _place.Text, RashiNo(_boy), RashiNo(_girl))
        Return text
    End Function

    Private Sub AddSpecialOrRule(day As Date)
        Dim specials As List(Of SpecialMuhurat) = Nothing
        If _kind.UsesSpecial Then
            Try
                specials = New MuhuratSpecialRepository().ForRange(_kind.Code, day, day.AddDays(_kind.Days - 1))
            Catch ex As Exception
                RaiseEvent StatusChanged(ex.Message)
                Return
            End Try
        End If
        _hits.AddRange(MuhuratSearch.SpecialOrRule(_kind, day, specials, AddressOf VaarName, AddressOf DoshaText, AddressOf RuleText))
    End Sub

    Private Function RuleText(day As Date, first As Boolean) As String
        If _math Is Nothing OrElse _math.Rule Is Nothing Then Return ""
        Return _math.Rule(_kind.Code, day, _place.Text, _sunrise.Checked, _clock.Text, first)
    End Function

    Private Function VaarNumber(day As Date) As Integer
        If _math Is Nothing OrElse _math.HinduVaar Is Nothing Then Return 0
        Return _math.HinduVaar(day, _place.Text)
    End Function

    Private Function VaarName(day As Date) As String
        Return HinduVaar.Name(VaarNumber(day))
    End Function

    Private Function DoshaText(day As Date) As String
        Try
            Dim rows = New DoshaPeriodRepository().Covering(day)
            If rows.Count = 0 Then Return ""
            Dim names As New List(Of String)()
            For Each row In rows
                names.Add(row.Code)
            Next
            Return String.Join(", ", names)
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function

    Private Function SelectedKind() As MuhuratKind
        Dim all = MuhuratKind.All()
        Dim index = 0
        Dim radio As ModernRadioButton
        For Each radio In _kindRadios
            If radio.Checked Then Return all(Math.Min(index, all.Count - 1))
            index += 1
        Next
        Return all(0)
    End Function

    Private Shared Function RashiNo(box As ModernComboBox) As Integer
        Return Math.Max(0, box.SelectedIndex)
    End Function

    Private Shared Function SideOf(box As ModernComboBox) As String
        If box.SelectedIndex <= 0 Then Return "ALL"
        Return "BOY"
    End Function

    Private Sub Bind()
        _grid.Rows.Clear()
        For Each hit In _hits
            _grid.Rows.Add(hit.Date.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture),
                           ReportText.Display(hit.Vaar),
                           ReportText.Display(hit.Time),
                           ReportText.Display(hit.Source),
                           ReportText.Display(hit.Dosha),
                           ReportText.Display(hit.Details))
        Next
        _print.Enabled = _hits.Count > 0
        _print.AccessibleDescription = If(_print.Enabled, "Print", "Search for a muhurat first")
    End Sub

    Private Function Report() As MuhuratReportModel
        Dim start As Date
        MuhuratDate.TryParse(_date.Text, "dd.MM.yyyy", start)
        Dim model As New MuhuratReportModel With {
            .Title = If(_kind Is Nothing, "MUHURAT", _kind.Title.ToUpperInvariant()) & "  " & start.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture),
            .Place = _place.Text
        }
        For Each hit In _hits
            model.Rows.Add(New String() {hit.Date.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture), hit.Vaar, hit.Time, hit.Details})
        Next
        Return model
    End Function
End Class
