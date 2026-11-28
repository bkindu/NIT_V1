Imports System
Imports System.Collections.Generic
Imports System.Drawing
Imports System.Drawing.Imaging
Imports System.Windows.Forms

''' <summary>Numerology reading on the shared report sheet. The figures are the ones already calculated.</summary>
Public Class NumerologyDashboardView
    Inherits UserControl
    Implements IPrintableView

    Private ReadOnly _sheet As NumerologyResult
    Private ReadOnly _page As New ReportPage()
    Private ReadOnly _tip As New ToolTip()

    ''' <summary>Raised when the user wants to enter another name.</summary>
    Public Event AgainRequested As EventHandler

    ''' <summary>Raised when Print or Export PDF should open the stored Text Ganit report.</summary>
    Public Event PrintRequested(kind As String)

    Public ReadOnly Property PrintableKind As String Implements IPrintableView.PrintableKind
        Get
            Return If(ReportShelf.HasText("NUMEROLOGY"), "NUMEROLOGY", "")
        End Get
    End Property

    Public Function PreparePrintKind() As String Implements IPrintableView.PreparePrintKind
        Return PrintableKind
    End Function

    ''' <summary>Creates the dashboard for one finished calculation.</summary>
    Public Sub New(sheet As NumerologyResult)
        _sheet = If(sheet, New NumerologyResult())
        Dock = DockStyle.Fill
        BackColor = Theme.Window
        Build()
    End Sub

    Private Sub Build()
        Dim header As New ReportHeader("Numerology")
        header.Subject = SubjectLine()
        Dim canPrint = ReportShelf.HasText("NUMEROLOGY")
        header.AddButton(Command("Back to Entry", False, Sub() RaiseEvent AgainRequested(Me, EventArgs.Empty), True))
        header.AddButton(Command("Export PNG", False, AddressOf ExportPng, True))
        header.AddPrintActions(canPrint, Sub() RaiseEvent PrintRequested("NUMEROLOGY"))
        _page.SetHeader(header)
        If _sheet.Notice <> "" Then _page.Add(New NoteBox(_sheet.Notice, True))
        _page.Add(Summary())
        _page.Add(New ReportSplit(NameSection(), LettersSection()))
        _page.Add(PyramidSection())
        _page.Add(New ReportSplit(EffectSection("Effect of vowels", VowelNote(), _sheet.VowelText), EffectSection("Effect of consonants", ConsonantNote(), _sheet.ConsonantText)))
        _page.Add(FrequencySection())
        If _sheet.MissingNumbers.Count > 0 Then _page.Add(New NoteBox(MissingNote(), True))
        _page.Add(New ReportSplit(EffectSection("Controlling number", "", ControllingBody()), BirthColumn()))
        _page.Add(LifeSection())
        _page.Add(New ReportFooter())
        Controls.Add(_page)
    End Sub

    Private Function Summary() As Control
        Dim strip As New SummaryStrip()
        strip.SetItems(New KeyValuePair(Of String, String)() {
            Item("Soul urge - Vowels", _sheet.SoulUrgeNumber.ToString()),
            Item("Pyramid - Name", _sheet.PyramidNumber.ToString()),
            Item("Controlling - Highest count", _sheet.HighestCountNumber.ToString()),
            Item("Birth day - Day of month", _sheet.BirthDay.ToString()),
            Item("Birth number", _sheet.BirthNumber.ToString()),
            Item("Compound number of name", _sheet.CompoundNumber.ToString())
        })
        Return strip
    End Function

    Private Function NameSection() As ReportSection
        Dim section As New ReportSection("Name and date of birth")
        Dim table As New KeyValueTable()
        Dim born = ChartSession.Current.BirthDate
        table.SetQuad(New List(Of KeyValuePair(Of String, String)) From {
            Item("Name in full", _sheet.FullName),
            Item("Nick name", ChartSession.Current.Nick),
            Item("Date of birth", If(born, "")),
            Item("Day", WeekdayName())
        })
        section.SetBody(table)
        Return section
    End Function

    Private Function LettersSection() As ReportSection
        Dim section As New ReportSection("Name letters")
        Dim tokens As New TokenRow()
        Dim list As New List(Of ReportToken)()
        Dim letter As LetterValue
        For Each letter In _sheet.LetterValues
            list.Add(New ReportToken With {.Letter = letter.Letter, .Number = letter.Number.ToString(), .Vowel = letter.IsVowel})
        Next
        tokens.SetTokens(list)
        Dim caption As New Label With {
            .AutoSize = True,
            .Font = Theme.ReportLabel,
            .ForeColor = Theme.TextMuted,
            .Text = LettersCaption(),
            .Margin = New Padding(0, 4, 0, 0)
        }
        section.SetBody(Stack(tokens, caption))
        Return section
    End Function

    Private Function PyramidSection() As ReportSection
        Dim section As New ReportSection("Pyramid of name")
        Dim chart As New PyramidChart()
        chart.ShowRows(_sheet.PyramidRows, _sheet.PyramidNumber)
        section.SetBody(chart)
        Return section
    End Function

    Private Shared Function EffectSection(title As String, note As String, paragraph As String) As ReportSection
        Dim section As New ReportSection(title)
        section.Note = note
        section.SetBody(Narrative(paragraph))
        Return section
    End Function

    Private Function FrequencySection() As ReportSection
        Dim section As New ReportSection("Number frequency")
        Dim chart As New BarChart()
        chart.SetCounts(_sheet.NumberCounts)
        section.SetBody(chart)
        Return section
    End Function

    Private Function BirthColumn() As Control
        Return Stack(EffectSection("Day of birth", "", DayText()), EffectSection("Birth number", "", BirthText()))
    End Function

    Private Function LifeSection() As ReportSection
        Dim section As New ReportSection("Life reading - numerology")
        Dim table As New KeyValueTable()
        table.SetQuad(New List(Of KeyValuePair(Of String, String)) From {
            Item("Name in full", _sheet.FullName),
            Item("Date of birth", ChartSession.Current.BirthDate),
            Item("Birth number", _sheet.BirthNumber.ToString()),
            Item("Compound number", _sheet.CompoundNumber.ToString())
        })
        section.SetBody(table)
        Return section
    End Function

    Private Function SubjectLine() As String
        Dim name = If(_sheet.FullName = "", ReportText.Missing, _sheet.FullName)
        Dim day = WeekdayName()
        If day = "" Then day = ReportText.Missing
        Return name & " - " & _sheet.BirthDay.ToString() & " - " & day & " - Age " & AgeYears().ToString() & " - Eng"
    End Function

    Private Function LettersCaption() As String
        Return "Joined: " & Shown(_sheet.JoinedName) & "  ·  Numbers: " & Shown(_sheet.NumberString) & "  ·  " & Group(_sheet.VowelCount, "vowels", _sheet.Vowels) & "  ·  " & Group(_sheet.ConsonantCount, "consonants", _sheet.Consonants)
    End Function

    Private Function VowelNote() As String
        Dim text = _sheet.VowelCount.ToString() & " vowels"
        If _sheet.Vowels <> "" Then text &= " - " & _sheet.Vowels
        Return text & " - Soul urge " & _sheet.SoulUrgeNumber.ToString()
    End Function

    Private Function ConsonantNote() As String
        Dim text = _sheet.ConsonantCount.ToString() & " consonants"
        If _sheet.Consonants <> "" Then text &= " - " & _sheet.Consonants
        Return text
    End Function

    Private Function ControllingBody() As String
        Dim tied = ""
        If _sheet.TiedNumbers.Count > 1 Then tied = " Tied: " & String.Join(", ", _sheet.TiedNumbers) & "."
        Dim lead = "Highest count of number found in name = " & _sheet.HighestCountNumber.ToString() & " (" & _sheet.HighestCountTimes.ToString() & " times)." & tied
        If _sheet.ControllingText = "" Then Return lead
        Return lead & " " & _sheet.ControllingText
    End Function

    Private Function DayText() As String
        If _sheet.BirthDayText <> "" Then Return _sheet.BirthDayText
        If _sheet.BirthDay <= 0 Then Return ""
        Return "Born on the " & Ordinal(_sheet.BirthDay) & " day of the month."
    End Function

    Private Function BirthText() As String
        If _sheet.BirthAdvice <> "" Then Return _sheet.BirthAdvice
        If _sheet.BirthNumber <= 0 Then Return ""
        Return "Your birth number is " & _sheet.BirthNumber.ToString() & "."
    End Function

    Private Function MissingNote() As String
        Return "Missing numbers: " & String.Join(", ", _sheet.MissingNumbers) & ". Traits of these numbers may be lacking."
    End Function

    Private Function WeekdayName() As String
        Dim born = BirthDate()
        If born = Date.MinValue Then Return ""
        Return born.ToString("dddd")
    End Function

    Private Shared Function BirthDate() As Date
        Dim text = ChartSession.Current.BirthDate
        If text Is Nothing OrElse text.Length < 10 Then Return Date.MinValue
        Try
            Return New Date(CInt(text.Substring(text.Length - 4, 4)), CInt(text.Substring(3, 2)), CInt(text.Substring(0, 2)))
        Catch
            Return Date.MinValue
        End Try
    End Function

    Private Shared Function AgeYears() As Integer
        Dim born = BirthDate()
        If born = Date.MinValue Then Return 0
        Dim today = Date.Today
        Dim years = today.Year - born.Year
        If today.Month < born.Month OrElse (today.Month = born.Month AndAlso today.Day < born.Day) Then years -= 1
        Return years
    End Function

    Private Shared Function Ordinal(day As Integer) As String
        Dim suffix = "th"
        If day Mod 100 < 11 OrElse day Mod 100 > 13 Then
            Select Case day Mod 10
                Case 1 : suffix = "st"
                Case 2 : suffix = "nd"
                Case 3 : suffix = "rd"
            End Select
        End If
        Return day.ToString() & suffix
    End Function

    Private Shared Function Group(count As Integer, word As String, letters As String) As String
        Dim text = count.ToString() & " " & word
        If letters <> "" Then text &= " (" & letters & ")"
        Return text
    End Function

    Private Shared Function Shown(value As String) As String
        If ReportText.IsMissing(value) Then Return ReportText.Missing
        Return value
    End Function

    Private Shared Function Narrative(text As String) As NarrativeBlock
        Dim missing = ReportText.IsMissing(text)
        Dim block As New NarrativeBlock(ReportText.Display(text))
        If missing Then
            block.Font = Theme.ReportMissing
            block.ForeColor = Theme.TextMuted
        End If
        Return block
    End Function

    Private Shared Function Stack(top As Control, bottom As Control) As TableLayoutPanel
        Dim panel As New TableLayoutPanel With {
            .AutoSize = True,
            .AutoSizeMode = AutoSizeMode.GrowAndShrink,
            .Dock = DockStyle.Top,
            .ColumnCount = 1,
            .RowCount = 2,
            .BackColor = Theme.Window,
            .Margin = Padding.Empty
        }
        panel.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        panel.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        panel.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        If top IsNot Nothing Then
            top.Margin = New Padding(0, 0, 0, 8)
            panel.Controls.Add(top, 0, 0)
        End If
        If bottom IsNot Nothing Then panel.Controls.Add(bottom, 0, 1)
        Return panel
    End Function

    Private Shared Function Item(label As String, value As String) As KeyValuePair(Of String, String)
        Return New KeyValuePair(Of String, String)(label, If(value, ""))
    End Function

    Private Function Command(text As String, primary As Boolean, handler As EventHandler, enabled As Boolean) As ModernButton
        Dim button As New ModernButton With {
            .Text = text,
            .Role = If(primary, ButtonRole.Primary, ButtonRole.Secondary),
            .AutoSize = True,
            .Height = Theme.ButtonHeight,
            .Enabled = enabled,
            .AccessibleName = text
        }
        If Not enabled Then _tip.SetToolTip(button, "Generate a report first")
        AddHandler button.Click, handler
        Return button
    End Function

    Private Sub OpenPrint(sender As Object, e As EventArgs)
        RaiseEvent PrintRequested("NUMEROLOGY")
    End Sub

    Private Sub ExportPng(sender As Object, e As EventArgs)
        Using dialog As New SaveFileDialog()
            dialog.Filter = "PNG image|*.png"
            dialog.FileName = "Numerology.png"
            If dialog.ShowDialog(FindForm()) <> DialogResult.OK Then Return
            Dim sheet = _page.Sheet
            Using bitmap As New Bitmap(Math.Max(sheet.Width, 1), Math.Max(sheet.Height, 1))
                sheet.DrawToBitmap(bitmap, New Rectangle(Point.Empty, bitmap.Size))
                bitmap.Save(dialog.FileName, ImageFormat.Png)
            End Using
        End Using
    End Sub
End Class
