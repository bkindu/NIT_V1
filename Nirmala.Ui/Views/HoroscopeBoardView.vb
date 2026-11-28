Imports System
Imports System.Collections.Generic
Imports System.Drawing
Imports System.Windows.Forms

''' <summary>
''' Screen name: Horoscope board (Kundli aur Prashan ka result).
''' File: Nirmala.Ui\Views\HoroscopeBoardView.vb
''' Yahan se sirf is screen ka layout badalta hai. Hisaab nahi.
'''
''' Upar se neeche yeh controls hain:
''' ReportHeader          title, Back to Entry, Export PDF, Print
''' SummaryStrip          Rashi, Nakshatra, Tithi, Yoga, Lagna
''' ReportSplit           Birth data | Calendarical terms. Unki column width KeyValueTable.SetQuad mein hai (22, 28, 22, 28)
''' TopBand left  30%     Lagna Kundli, uske neeche Planet strength
''' TopBand right 70%     12 divisions of life
''' ReportDataTable       Nirayana Graha Spasta
''' ReportSplit           Suryodya Kaalik Panchang | Hora and Ghat Chakram
''' ReportSection         Taatkalik Panchang
''' ReportSplit           Miscellaneous data | Planet number
''' ReportFooter          neeche ki company line
'''
''' 12 divisions aur Planet strength ki andar ki width (naam, bar, %, verdict)
''' ProgressMeter.vb ke New() mein hai. Is file mein nahi.
''' </summary>
Public Class HoroscopeBoardView
    Inherits UserControl
    Implements IPrintableView

    Private ReadOnly _board As HoroscopeBoard

    ''' <summary>Raised when Print or Export PDF should open the stored Text Ganit report.</summary>
    Public Event PrintRequested(kind As String)

    ''' <summary>Raised when Back to Entry is clicked.</summary>
    Public Event BackRequested As EventHandler

    ''' <summary>Raised when Predictions (Phalit) is clicked.</summary>
    Public Event PhalitRequested As EventHandler

    Public ReadOnly Property PrintableKind As String Implements IPrintableView.PrintableKind
        Get
            Dim kind = If(_board.Kind, "")
            Return If(ReportShelf.HasText(kind), kind, "")
        End Get
    End Property

    Public Function PreparePrintKind() As String Implements IPrintableView.PreparePrintKind
        Return PrintableKind
    End Function

    Public Sub New(board As HoroscopeBoard)
        _board = If(board, New HoroscopeBoard())
        Dock = DockStyle.Fill
        BackColor = Theme.Window
        Build()
    End Sub

    Private Sub Build()
        SuspendLayout()
        Dim header As New ReportHeader(If(_board.Title = "", "Kundli", _board.Title))
        header.Subject = If(_board.Subtitle = "", "Stored report", _board.Subtitle)
        Dim kind = If(_board.Kind, "")
        Dim canPrint = ReportShelf.HasText(kind)
        header.AddButton(Command("Back to Entry", False, Sub() RaiseEvent BackRequested(Me, EventArgs.Empty)))
        header.AddButton(Command("Predictions", False, Sub() RaiseEvent PhalitRequested(Me, EventArgs.Empty)))
        header.AddPrintActions(canPrint, Sub() RaiseEvent PrintRequested(kind))
        Dim page As New ReportPage()
        page.SetHeader(header)
        page.Add(Summary())
        page.Add(New ReportSplit(PairSection("Birth data", _board.Birth), PairSection("Calendarical terms", _board.Calendar)))
        page.Add(TopBand())
        page.Add(GrahaSection())
        page.Add(New ReportSplit(PairSection("Suryodya Kaalik Panchang", _board.Sunrise), PairSection("Hora and Ghat Chakram", Join(_board.Hora, _board.Ghat))))
        page.Add(CurrentSection())
        page.Add(New ReportSplit(PairSection("Miscellaneous data", _board.Misc), PairSection("Planet number", _board.Mapping)))
        If _board.Footer <> "" Then
            page.Add(New Label With {.Text = _board.Footer, .AutoSize = True, .Font = Theme.ReportLabel, .ForeColor = Theme.TextMuted, .Margin = New Padding(0, 8, 0, 0)})
        Else
            page.Add(New ReportFooter())
        End If
        Controls.Add(page)
        ResumeLayout(True)
    End Sub

    Private Function Summary() As Control
        Dim strip As New SummaryStrip()
        strip.SetItems(New KeyValuePair(Of String, String)() {
            Item("Rashi (Moon sign)", Find(_board.Hora, "Rashi")),
            Item("Nakshatra", Find(_board.Sunrise, "Nakshatra")),
            Item("Tithi", Find(_board.Sunrise, "Tithi")),
            Item("Yoga", Find(_board.Sunrise, "Yoga")),
            Item("Lagna (ASC)", LagnaPosition())
        })
        Return strip
    End Function

    Private Shared Function PairSection(title As String, pairs As IList(Of BoardPair)) As ReportSection
        Dim section As New ReportSection(title)
        Dim table As New KeyValueTable()
        table.SetQuad(ToPairs(pairs))
        section.SetBody(table)
        Return section
    End Function

    Private Function CurrentSection() As ReportSection
        Dim section As New ReportSection("Taatkalik Panchang")
        section.Note = "Ghati-Palatmak - Bhukat / Bhogya"
        Dim table As New ReportDataTable()
        table.MaroonHeader = True
        table.SetColumns(New String() {"Element", "Name", "Bhukat", "Bhogya"})
        Dim rows As New List(Of ReportRow)()
        If _board.Current IsNot Nothing Then
            Dim pair As BoardPair
            For Each pair In _board.Current
                rows.Add(CurrentRow(pair))
            Next
        End If
        table.SetRows(rows)
        section.SetBody(table)
        Return section
    End Function

    Private Shared Function CurrentRow(pair As BoardPair) As ReportRow
        Dim name = If(pair.Value, "")
        Dim bhukat = ""
        Dim bhogya = ""
        Dim dash = name.IndexOf("—"c)
        If dash < 0 Then dash = name.IndexOf("-"c)
        If dash >= 0 Then
            Dim right = name.Substring(dash + 1).Trim()
            name = name.Substring(0, dash).Trim()
            Dim slash = right.IndexOf("/"c)
            If slash >= 0 Then
                bhukat = right.Substring(0, slash).Trim()
                bhogya = right.Substring(slash + 1).Trim()
            Else
                bhukat = right
            End If
        End If
        Return New ReportRow With {
            .Cells = New String() {pair.Label, name, bhukat, bhogya},
            .ShowMissing = True
        }
    End Function

    Private Function TopBand() As Control
        Dim band As New TableLayoutPanel With {
            .Dock = DockStyle.Top,
            .AutoSize = True,
            .AutoSizeMode = AutoSizeMode.GrowAndShrink,
            .ColumnCount = 2,
            .RowCount = 1,
            .BackColor = Theme.Window,
            .Margin = Padding.Empty
        }
        ' Screen: Horoscope board. Control: TopBand.
        ' Pehla number = left column (Lagna Kundli + Planet strength). Doosra = 12 divisions of life.
        ' Dono ka jod 100 rakho. Example: kundli badi karni ho to 40 aur 60.
        band.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 30))
        band.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 70))
        band.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        Dim gap = Theme.Px(Me, 16)
        Dim left As New TableLayoutPanel With {
            .Dock = DockStyle.Top,
            .AutoSize = True,
            .AutoSizeMode = AutoSizeMode.GrowAndShrink,
            .ColumnCount = 1,
            .RowCount = 2,
            .BackColor = Theme.Window,
            .Margin = New Padding(0, 0, gap, 0)
        }
        left.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        left.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        left.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        Dim chart = ChartColumn()
        chart.Margin = Padding.Empty
        Dim strength = MeterColumn("Planet strength", _board.Strength, 0, 2, 3)
        strength.Margin = New Padding(0, gap, 0, 0)
        left.Controls.Add(chart, 0, 0)
        left.Controls.Add(strength, 0, 1)
        Dim life = MeterColumn("12 divisions of life", _board.Life, -1, 2, 3)
        life.Margin = Padding.Empty
        band.Controls.Add(left, 0, 0)
        band.Controls.Add(life, 1, 0)
        Return band
    End Function

    Private Function ChartColumn() As ReportSection
        Dim section As New ReportSection("Lagna Kundli")
        section.Margin = Padding.Empty
        Dim chart As New NorthIndianChart()
        chart.ChartTitle = ""
        chart.ShowHouses(_board.HouseSigns, _board.HouseLabels)
        section.SetBody(chart)
        Return section
    End Function

    Private Function MeterColumn(title As String, rows As IList(Of String()), captionIndex As Integer, scoreIndex As Integer, tagIndex As Integer) As ReportSection
        Dim section As New ReportSection(title)
        section.SetBody(MeterSection(rows, captionIndex, scoreIndex, tagIndex))
        Return section
    End Function

    Private Function GrahaSection() As ReportSection
        Dim section As New ReportSection("Nirayana Graha Spasta")
        Dim table As New ReportDataTable()
        table.MaroonHeader = True
        table.SetColumns(New String() {"Graha", "Position", "Gati", "Margi/Vakri", "Udya/Astha", "Nak/Pada", "Nak-Swami", "Grh Devta", "Ucha-adi"})
        Dim rows As New List(Of ReportRow)()
        If _board.Graha IsNot Nothing Then
            Dim cells As String()
            For Each cells In _board.Graha
                rows.Add(GrahaRow(cells))
            Next
        End If
        table.SetRows(rows)
        section.SetBody(table)
        Return section
    End Function

    Private Shared Function GrahaRow(cells As String()) As ReportRow
        Dim row As New ReportRow With {.Cells = cells, .ShowMissing = True}
        Dim name = At(cells, 0)
        If name.StartsWith("Lagna", StringComparison.OrdinalIgnoreCase) Then row.RowBack = Theme.ActiveFill
        Dim dignity = At(cells, 8)
        Dim ink = Color.Empty
        If dignity.IndexOf("Neecha", StringComparison.OrdinalIgnoreCase) >= 0 Then ink = Theme.Error
        If dignity.IndexOf("Ucha", StringComparison.OrdinalIgnoreCase) >= 0 OrElse dignity.IndexOf("Mooltrikon", StringComparison.OrdinalIgnoreCase) >= 0 Then ink = Theme.Success
        If Not ink.IsEmpty Then
            Dim colors(8) As Color
            colors(8) = ink
            row.CellInk = colors
        End If
        Return row
    End Function

    Private Shared Function MeterSection(rows As IList(Of String()), captionIndex As Integer, scoreIndex As Integer, tagIndex As Integer) As Control
        Dim stack As New TableLayoutPanel With {.AutoSize = True, .AutoSizeMode = AutoSizeMode.GrowAndShrink, .ColumnCount = 1, .Dock = DockStyle.Top, .BackColor = Theme.Window}
        stack.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        If rows Is Nothing OrElse rows.Count = 0 Then
            stack.Controls.Add(New NoteBox("No value returned", False), 0, 0)
            Return stack
        End If
        Dim index = 0
        Dim row As String()
        For Each row In rows
            stack.RowCount = index + 1
            stack.RowStyles.Add(New RowStyle(SizeType.AutoSize))
            Dim caption = At(row, captionIndex)
            If captionIndex < 0 Then caption = (At(row, 0) & " " & At(row, 1)).Trim()
            Dim meter As New ProgressMeter()
            meter.Bind(caption, At(row, scoreIndex), At(row, tagIndex))
            stack.Controls.Add(meter, 0, index)
            index += 1
        Next
        Return stack
    End Function

    Private Function LagnaPosition() As String
        If _board.Graha Is Nothing OrElse _board.Graha.Count = 0 Then Return ""
        Return At(_board.Graha(0), 1)
    End Function

    Private Shared Function Find(pairs As IList(Of BoardPair), label As String) As String
        If pairs Is Nothing Then Return ""
        Dim pair As BoardPair
        For Each pair In pairs
            If String.Equals(pair.Label, label, StringComparison.OrdinalIgnoreCase) Then Return pair.Value
        Next
        Return ""
    End Function

    Private Shared Function Join(left As IList(Of BoardPair), right As IList(Of BoardPair)) As List(Of BoardPair)
        Dim both As New List(Of BoardPair)()
        If left IsNot Nothing Then both.AddRange(left)
        If right IsNot Nothing Then both.AddRange(right)
        Return both
    End Function

    Private Shared Function ToPairs(items As IList(Of BoardPair)) As List(Of KeyValuePair(Of String, String))
        Dim rows As New List(Of KeyValuePair(Of String, String))()
        If items Is Nothing Then Return rows
        Dim item As BoardPair
        For Each item In items
            rows.Add(New KeyValuePair(Of String, String)(If(item.Label, ""), If(item.Value, "")))
        Next
        Return rows
    End Function

    Private Shared Function Item(label As String, value As String) As KeyValuePair(Of String, String)
        Return New KeyValuePair(Of String, String)(label, If(value, ""))
    End Function

    Private Shared Function At(row As String(), index As Integer) As String
        If row Is Nothing OrElse index < 0 OrElse index >= row.Length OrElse row(index) Is Nothing Then Return ""
        Return row(index)
    End Function

    Private Shared Function Command(text As String, primary As Boolean, handler As EventHandler, Optional enabled As Boolean = True) As ModernButton
        Dim button As New ModernButton With {
            .Text = text,
            .Role = If(primary, ButtonRole.Primary, ButtonRole.Secondary),
            .Width = Math.Max(96, 12 + text.Length * 8),
            .Height = Theme.ButtonHeight,
            .Enabled = enabled,
            .AccessibleName = text
        }
        If Not enabled Then button.AccessibleDescription = "No stored report yet"
        AddHandler button.Click, handler
        Return button
    End Function
End Class
