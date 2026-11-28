Imports System.ComponentModel

' VB6: Text_Ganit. Ganit text. No SQL.

Partial Public Class Text_Ganit
    ' Menu strip sits in the client area. VB6 client top was already below the menu.
    Private Const MenuDrop As Integer = 28
    Private lTot_Length As Long, lLength_Start As Long
    Private birthChart As KundaliChartControl
    Private planetGrid As DataGridView
    Private chartDoc As ChartDocument
    Private chartStyleButton As Button
    Private exportButton As Button
    Private sheetButton As Button
    Private strengthButton As Button
    Private strengthPage As StrengthPage
    Private strengthCts As Threading.CancellationTokenSource

    ' VB6: Cmd_OK_Click
    Public Sub Cmd_OK_Click() Handles Cmd_OK.Click
        RichTextBox1.Height = 6855 \ 15
        RichTextBox1.Left = 720 \ 15
        RichTextBox1.Top = (120 \ 15) + MenuDrop
        RichTextBox1.Width = 10575 \ 15

        RichTextBox1.LoadFile(".\Text_Ganit.TXT", RichTextBoxStreamType.PlainText)

        ' Sodas Varg kundalies print as two across, so the font drops from 10 to 6.75.
        If sChoice = "DETAILED" Then
            lLength_Start = RtfFind("CHANDER KUNDALI")
            SetCaret(0)
            lTot_Length = RtfFind("End of Various Kundalies")
            SelectRange(lLength_Start, lTot_Length - lLength_Start)
            SetSelFont(size:=6.75F)
            SetCaret(0)
            RtfFind("HOROSCOPE")

        ElseIf sChoice = "MEDIUM" Then
            SetCaret(RtfFind("CHANDER KUNDALI"))
            SelectRange(RichTextBox1.SelectionStart, 22000)
            SetSelFont(size:=6.75F)
            SetCaret(0)
            RtfFind("HOROSCOPE")
            cmd_Prediction.Visible = False

        ElseIf sChoice = "NUMEROLOGY" Then
            SetSelFont(size:=10)
            SetCaret(0)
            cmd_Prediction.Visible = False

        ElseIf sChoice = "KUNDALI" Or sChoice = "PRASHAN" Then
            cmd_Prediction.Visible = False

        ElseIf sChoice = "MATCH_MAKING" Then
            lLength_Start = RtfFind("#")
            SetCaret(0)
            lTot_Length = RtfFind("ASATA KOOT MILAN") - 38
            SelectRange(lLength_Start, lTot_Length - lLength_Start)
            SetSelFont(size:=6.75F)
            SetCaret(0)
            RtfFind("NIRMALA ASTROLOGY")
            cmd_Prediction.Visible = False

        ElseIf sChoice = "VARSH" Then
            lTot_Length = RtfFind("...") + 2
            SetCaret(0)
            SelectRange(0, lTot_Length)
            SetBoxFont("Courier New", 8, True)
            SetSelFont("Courier New", 8, 1)
            SetCaret(lTot_Length + 1)
            SelectRange(lTot_Length + 1, Len(RichTextBox1.Text) - lTot_Length)
            RichTextBox1.SelectionIndent = 1000 \ 15
            Select Case sFontName
                Case "Kundli" : SetSelFont("Kundli", 16)
                Case "Asees" : SetSelFont("Asees", 12)
            End Select
            SetCaret(0)

        ElseIf sChoice = "LALKITAB" Then
            lTot_Length = RtfFind("...") + 2
            SetCaret(0)
            SelectRange(0, lTot_Length)
            SetBoxFont("Courier New", 8, True)
            SetSelFont("Courier New", 8, 1)
            SetCaret(lTot_Length + 1)
            SelectRange(lTot_Length + 1, Len(RichTextBox1.Text) - lTot_Length)
            RichTextBox1.SelectionIndent = 1000 \ 15
            Select Case sFontName
                Case "Kundli" : SetSelFont("Kundli", 16)
                Case "Asees" : SetSelFont("Asees", 12)
                Case "Courier New" : SetSelFont("Courier New", 10)
            End Select
            SetCaret(0)
            cmd_Prediction.Visible = False
        End If

        Me.Visible = True
        RichTextBox1.Focus()
        Chk_Bold_NormalPrinting()
        FillPositions()
    End Sub

    ' VB6: cmd_Prediction_Click
    Public Sub cmd_Prediction_Click() Handles cmd_Prediction.Click
        ShowTextPhalit()
    End Sub

    ' VB6: cmdPrnHoroscope_Click
    Private Sub cmdPrnHoroscope_Click() Handles cmdPrnHoroscope.Click
        Print_Horoscope_on_Paper()
    End Sub

    ' VB6: Cmd_Print_Click
    Public Sub Cmd_Print_Click() Handles cmd_Print.Click
        PrintRTFWithMargins(RichTextBox1, 1, 1, 0.5F, 1)
    End Sub

    ' VB6: mnuPrnMatch1page_Click
    Public Sub mnuPrnMatch1page_Click() Handles mnuPrnMatch1page.Click
        SetCaret(0)
        iX = CInt(RtfFind("PARTICULAR"))
        SetCaret(0)
        iY = CInt(RtfFind("GUNA MATCHING"))
        SelectRange(iX - 16, iY - iX)
        SetSelFont(size:=8.5F, bold:=1)
        SelPrint(RichTextBox1)
        SetCaret(0)
    End Sub

    ' VB6: PrintMatchOnPaper_Click
    Public Sub PrintMatchOnPaper_Click() Handles PrintMatchOnPaper.Click
        SetBoxFont(RichTextBox1.Font.Name, RichTextBox1.Font.Size, True)
        PrintRTFWithMargins(RichTextBox1, 1, 1, 0.5F, 1)
    End Sub

    ' VB6: Cmd_Cancel_Click
    Public Sub Cmd_Cancel_Click() Handles Cmd_Cancel.Click
        iSodasV = 0
        Me.Close()
        ShowDataEntry()
    End Sub

    ' VB6: opt_Red_Click
    Private Sub opt_Red_Click() Handles opt_Red.Click
        ChangeFontColor("Red")
    End Sub

    ' VB6: opt_Blue_Click
    Private Sub opt_Blue_Click() Handles opt_Blue.Click
        ChangeFontColor("Blue")
    End Sub

    ' VB6: opt_Megenta_Click
    Private Sub opt_Megenta_Click() Handles opt_Megenta.Click
        ChangeFontColor("Magenta")
    End Sub

    ' VB6: opt_Black_Click
    Private Sub opt_Black_Click() Handles opt_Black.Click
        ChangeFontColor("Black")
    End Sub

    ' VB6: Chk_Bold_NormalPrinting
    Private Sub Chk_Bold_NormalPrinting()
        If RichTextBox1.TextLength = 0 Then Exit Sub
        If Chk_BoldorNormalPrinting.Checked Then
            SelectRange(1, Len(RichTextBox1.Text))
            SetSelFont(bold:=1)
            SetCaret(0)
        Else
            SelectRange(0, Len(RichTextBox1.Text))
            SetSelFont(bold:=0)
            SetCaret(0)
        End If
    End Sub

    ' VB6: ChangeFontColor
    Private Function ChangeFontColor(colorname As String) As Object
        If RichTextBox1.TextLength = 0 Then
            ChangeFontColor = Nothing
            Exit Function
        End If
        SelectRange(1, Len(RichTextBox1.Text))
        If colorname = "Red" Then
            RichTextBox1.SelectionColor = Color.Red
        ElseIf colorname = "Magenta" Then
            RichTextBox1.SelectionColor = Color.Magenta
        ElseIf colorname = "Blue" Then
            RichTextBox1.SelectionColor = Color.Blue
        Else
            RichTextBox1.SelectionColor = Color.Black
        End If
        SetCaret(0)
        ChangeFontColor = Nothing
    End Function

    ' VB6: Chk_BoldorNormalPrinting_Click. Value = 1 in Load fires this too.
    Private Sub Chk_BoldorNormalPrinting_Click() Handles Chk_BoldorNormalPrinting.CheckedChanged
        Chk_Bold_NormalPrinting()
    End Sub

    ' VB6: Form_Load
    Public Sub Form_Load() Handles Me.Load
        modTheme.ApplyTheme(Me)
        RichTextBox1.Font = New Font("Courier New", 8.25!)
        RichTextBox1.BorderStyle = BorderStyle.None
        ChangeFontColor("Black")
        Chk_BoldorNormalPrinting.Checked = True
        Cmd_OK.PerformClick()
        ArrangeUi()
    End Sub

    Private Function DashHead() As String
        Dim who = sNativeName
        If who Is Nothing OrElse who = "" Then who = "Native"
        Return who & "    " & sBirthDt & "    " & sBirthTime & "    " & sBirthPlace
    End Function

    Private Sub FillPositions()
        chartDoc = ChartBuilder.FromEngine()
        If chartDoc.Planets.Count = 0 AndAlso RichTextBox1.TextLength > 0 Then
            chartDoc = ChartBuilder.FromReport(RichTextBox1.Text)
        End If
        Dim heads = Me.Controls.Find("DashHead", True)
        If heads.Length > 0 Then
            If chartDoc.Info.Name <> "" Then
                heads(0).Text = chartDoc.Info.HeaderLine()
            Else
                heads(0).Text = DashHead()
            End If
        End If
        If birthChart IsNot Nothing Then birthChart.SetData(chartDoc.Houses)
        If planetGrid Is Nothing Then Return
        planetGrid.DataSource = chartDoc.Planets
    End Sub

    Private Sub ColorPlanetRow(sender As Object, e As DataGridViewCellFormattingEventArgs)
        If e.RowIndex < 0 OrElse chartDoc Is Nothing Then Return
        If e.RowIndex >= chartDoc.Planets.Count Then Return
        Dim planet = chartDoc.Planets(e.RowIndex)
        Dim back = Color.White
        If e.RowIndex Mod 2 = 1 Then back = Color.FromArgb(252, 247, 241)
        If planet.IsSet Then
            back = Theme.PrimarySoft
        ElseIf planet.IsRetrograde Then
            back = Color.FromArgb(255, 244, 214)
        ElseIf planet.Dignity = "Ucha" OrElse planet.Dignity = "Mitra" Then
            back = Color.FromArgb(226, 242, 230)
        ElseIf planet.Dignity = "Satru" OrElse planet.Dignity = "Neecha" Then
            back = Color.FromArgb(252, 228, 226)
        End If
        e.CellStyle.BackColor = back
        e.CellStyle.ForeColor = Theme.Text
    End Sub

    Private Sub SortPlanetColumn(sender As Object, e As DataGridViewCellMouseEventArgs)
        If e.ColumnIndex < 0 OrElse chartDoc Is Nothing Then Return
        Dim prop = planetGrid.Columns(e.ColumnIndex).DataPropertyName
        Dim rows = chartDoc.Planets.ToList()
        rows.Sort(Function(a, b) String.Compare(CellText(a, prop), CellText(b, prop), StringComparison.OrdinalIgnoreCase))
        chartDoc.Planets = New BindingList(Of PlanetPosition)(rows)
        planetGrid.DataSource = chartDoc.Planets
    End Sub

    Private Shared Function CellText(planet As PlanetPosition, prop As String) As String
        Select Case prop
            Case "Name" : Return planet.Name
            Case "SignLabel" : Return planet.SignLabel
            Case "LongitudeText" : Return planet.LongitudeText
            Case "SpeedText" : Return planet.SpeedText
            Case "Motion" : Return planet.Motion
            Case "RiseSet" : Return planet.RiseSet
            Case "NakshatraPada" : Return planet.NakshatraPada
            Case "NakLordGraha" : Return planet.NakLordGraha
            Case "NakLordDevta" : Return planet.NakLordDevta
            Case "Dignity" : Return planet.Dignity
            Case Else : Return ""
        End Select
    End Function

    Private Sub ToggleChartStyle(sender As Object, e As EventArgs)
        If birthChart Is Nothing Then Return
        If birthChart.ChartStyle = KundaliStyle.NorthIndian Then
            birthChart.ChartStyle = KundaliStyle.SouthIndian
            chartStyleButton.Text = "North Indian"
        Else
            birthChart.ChartStyle = KundaliStyle.NorthIndian
            chartStyleButton.Text = "South Indian"
        End If
    End Sub

    Private Sub ExportChartPng(sender As Object, e As EventArgs)
        If birthChart Is Nothing Then Return
        Using dialog As New SaveFileDialog()
            dialog.Filter = "PNG image|*.png"
            dialog.FileName = "Kundali.png"
            If dialog.ShowDialog(Me) <> DialogResult.OK Then Return
            birthChart.ExportToPng(dialog.FileName)
        End Using
    End Sub

    Private Sub PrintChartSheet(sender As Object, e As EventArgs)
        If chartDoc Is Nothing Then FillPositions()
        ChartSheetPrint.PrintSheet(Me, chartDoc, birthChart.ChartStyle, birthChart.ShowDegrees)
    End Sub

    Private Async Sub OnStrengths(sender As Object, e As EventArgs)
        If strengthPage Is Nothing Then Return
        strengthButton.Enabled = False
        strengthPage.Visible = True
        strengthPage.BringToFront()
        strengthPage.ShowStatus("Reading scores...")
        Dim shot = EngineScoreSource.Capture()
        Dim note = ""
        If Not shot.HasScores Then
            shot = EngineScoreSource.Sample()
            note = "Sample page. Generate Detailed or Medium horoscope for this birth's scores. "
        ElseIf chartDoc Is Nothing OrElse chartDoc.Planets.Count = 0 Then
            note = "Planet positions are not on the chart yet. Scores are from the last calculation. "
        End If
        If strengthCts IsNot Nothing Then strengthCts.Cancel()
        strengthCts = New Threading.CancellationTokenSource()
        Dim token = strengthCts.Token
        Try
            Dim built = Await Threading.Tasks.Task.Run(Function()
                                                            Dim catalog = StrengthCatalog.Load()
                                                            Dim calc As New SnapshotStrengthCalculator()
                                                            Dim life = calc.Calculate(shot, catalog, token)
                                                            Dim planets = calc.CalculatePlanets(shot, catalog, token)
                                                            Return Tuple.Create(life, planets)
                                                        End Function, token)
            Dim info As ChartInfo = Nothing
            Dim houses As IList(Of HouseData) = Nothing
            If chartDoc IsNot Nothing Then
                info = chartDoc.Info
                houses = chartDoc.Houses
            End If
            strengthPage.Bind(info, houses, built.Item1, built.Item2)
            strengthPage.ShowStatus(note & "Bands from the report: below 33 Not Good, below 50 Average, 50 and above Good.")
        Catch ex As OperationCanceledException
            strengthPage.ShowStatus("Cancelled.")
        Catch ex As Exception
            strengthPage.ShowStatus(ex.Message)
        Finally
            strengthButton.Enabled = True
        End Try
    End Sub

    Private Sub OnHouseClicked(house As HouseData)
        If planetGrid Is Nothing OrElse house Is Nothing Then Return
        planetGrid.ClearSelection()
        Dim row As DataGridViewRow
        For Each row In planetGrid.Rows
            Dim planet = TryCast(row.DataBoundItem, PlanetPosition)
            If planet Is Nothing Then Continue For
            If planet.SignNo = house.SignNo Then row.Selected = True
        Next
    End Sub

    Private Sub AddGridColumn(prop As String, header As String, width As Integer)
        Dim column As New DataGridViewTextBoxColumn()
        column.DataPropertyName = prop
        column.HeaderText = header
        column.Name = prop
        column.MinimumWidth = width
        column.SortMode = DataGridViewColumnSortMode.Programmatic
        planetGrid.Columns.Add(column)
    End Sub

    Private Sub ArrangeUi()
        PageShell.Mount(Me, "Horoscope", "Chart and graha positions from this birth.")
        Dim pages = Me.Controls.Find("PageScroll", True)
        Dim scroll = pages(0)
        Dim host As New Panel()
        host.Dock = DockStyle.Fill
        host.BackColor = Theme.Bg
        Dim head As New Label()
        head.Name = "DashHead"
        head.Dock = DockStyle.Top
        head.Height = 48
        head.Padding = New Padding(16, 8, 16, 8)
        head.Font = Theme.Semibold
        head.ForeColor = Theme.Text
        head.BackColor = Theme.Surface
        head.Text = DashHead()
        birthChart = New KundaliChartControl()
        AddHandler birthChart.HouseClicked, AddressOf OnHouseClicked
        planetGrid = New DataGridView()
        planetGrid.ReadOnly = True
        planetGrid.AllowUserToAddRows = False
        planetGrid.AllowUserToDeleteRows = False
        planetGrid.RowHeadersVisible = False
        planetGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        planetGrid.BackgroundColor = Theme.Surface
        planetGrid.BorderStyle = BorderStyle.None
        planetGrid.ScrollBars = ScrollBars.None
        planetGrid.RowTemplate.Height = 28
        planetGrid.ColumnHeadersHeight = 32
        planetGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        planetGrid.EnableHeadersVisualStyles = False
        planetGrid.ColumnHeadersDefaultCellStyle.BackColor = Theme.Bg
        planetGrid.ColumnHeadersDefaultCellStyle.ForeColor = Theme.Muted
        planetGrid.ColumnHeadersDefaultCellStyle.Font = Theme.Semibold
        planetGrid.DefaultCellStyle.Font = Theme.Body
        planetGrid.DefaultCellStyle.SelectionBackColor = Theme.PrimarySoft
        planetGrid.DefaultCellStyle.SelectionForeColor = Theme.Text
        planetGrid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(252, 247, 241)
        planetGrid.AutoGenerateColumns = False
        AddGridColumn("Name", "Graha", 72)
        AddGridColumn("SignLabel", "Sign", 88)
        AddGridColumn("LongitudeText", "Degree", 78)
        AddGridColumn("SpeedText", "Gati", 52)
        AddGridColumn("Motion", "Margi/Vakri", 64)
        AddGridColumn("RiseSet", "Udya/Astha", 64)
        AddGridColumn("NakshatraPada", "Nak/Pad", 96)
        AddGridColumn("NakLordGraha", "Nak-Swami", 56)
        AddGridColumn("NakLordDevta", "Devta", 72)
        AddGridColumn("Dignity", "Ucha-adi", 56)
        AddHandler planetGrid.CellFormatting, AddressOf ColorPlanetRow
        AddHandler planetGrid.ColumnHeaderMouseClick, AddressOf SortPlanetColumn
        FillPositions()
        RichTextBox1.BorderStyle = BorderStyle.None
        RichTextBox1.BackColor = Theme.Surface
        RichTextBox1.WordWrap = False
        RichTextBox1.RightMargin = 0
        RichTextBox1.ScrollBars = RichTextBoxScrollBars.Both
        RichTextBox1.ForeColor = Theme.Text
        Dim reading As New Panel()
        reading.Visible = False
        reading.Controls.Add(RichTextBox1)
        RichTextBox1.Dock = DockStyle.Fill
        Chk_BoldorNormalPrinting.Text = "Bold"
        Frame1.Visible = False
        reading.Controls.Add(Chk_BoldorNormalPrinting)
        reading.Controls.Add(Frame1)
        host.Dock = DockStyle.None
        host.Controls.Add(birthChart)
        host.Controls.Add(planetGrid)
        host.Controls.Add(reading)
        host.Controls.Add(head)
        Dim placeChart =
            Sub()
                Dim width = Math.Max(720, scroll.ClientSize.Width)
                If strengthPage IsNot Nothing AndAlso strengthPage.Visible Then
                    host.SetBounds(0, 0, width, Math.Max(480, scroll.ClientSize.Height))
                    Return
                End If
                Dim top = head.Height + 8
                Const chartSize As Integer = 320
                Dim rows = 10
                If planetGrid.Rows.Count > 0 Then rows = planetGrid.Rows.Count
                Dim gridH = planetGrid.ColumnHeadersHeight + (planetGrid.RowTemplate.Height * rows) + 2
                Dim block = Math.Max(chartSize, gridH)
                Dim gridLeft = chartSize + 16
                birthChart.SetBounds(8, top, chartSize, chartSize)
                planetGrid.SetBounds(gridLeft, top, Math.Max(480, width - gridLeft - 16), block)
                host.SetBounds(0, 0, width, top + block + 16)
            End Sub
        AddHandler scroll.Resize, Sub() placeChart()
        strengthPage = New StrengthPage()
        strengthPage.Visible = False
        strengthPage.Dock = DockStyle.Fill
        AddHandler strengthPage.VisibleChanged, Sub() placeChart()
        AddHandler strengthPage.BackRequested, Sub() strengthPage.Visible = False
        AddHandler strengthPage.CancelRequested, Sub()
                                                      If strengthCts IsNot Nothing Then strengthCts.Cancel()
                                                  End Sub
        host.Controls.Add(strengthPage)
        scroll.Controls.Add(host)
        host.BringToFront()
        If IO.File.Exists(".\Text_Ganit.Txt") Then
            RichTextBox1.LoadFile(".\Text_Ganit.Txt", RichTextBoxStreamType.PlainText)
        End If
        RichTextBox1.Select(0, 0)
        Cmd_OK.Text = "Reload reading"
        cmd_Print.Text = "Print"
        cmdPrnHoroscope.Text = "Print Horoscope"
        cmd_Prediction.Text = "Life reading"
        Cmd_Cancel.Text = "Exit"
        chartStyleButton = New Button() With {.Text = "South Indian"}
        exportButton = New Button() With {.Text = "Export PNG"}
        sheetButton = New Button() With {.Text = "Print sheet"}
        strengthButton = New Button() With {.Text = "Strengths"}
        AddHandler chartStyleButton.Click, AddressOf ToggleChartStyle
        AddHandler exportButton.Click, AddressOf ExportChartPng
        AddHandler sheetButton.Click, AddressOf PrintChartSheet
        AddHandler strengthButton.Click, AddressOf OnStrengths
        PageShell.Buttons(Me, cmdPrnHoroscope, New Button() {strengthButton, chartStyleButton, exportButton, sheetButton, Cmd_OK, cmd_Print, cmd_Prediction, Cmd_Cancel}, True)
        PageShell.StyleChoices(Me)
        Me.CancelButton = Cmd_Cancel
        placeChart()
    End Sub

    ' VB6: PercentPage_Click
    Private Sub PercentPage_Click() Handles PercentPage.Click
        iLM = 5
        bNow = False
        SafeFileClose(1)
        FileOpen(1, ".\Text_Ganit.Txt", OpenMode.Input)
        Try
            RichTextBox1.Text = ""
            SetBoxFont("Courier New", 8, True)
            Do While Not EOF(1)
                sTxt = LineInput(1)
                If Trim(sTxt) = "Page No. :29" Then
                    For iX = 1 To 8
                        Txt = LineInput(1)
                    Next
                    Do While Not EOF(1)
                        sTxt = LineInput(1)
                        If Trim(sTxt) = "Page No. :30" Then GoTo OutOfLoops
                        If InStr(sTxt, "#") > 0 Then
                            sY = "" : sZ = ""
                            For iY = 1 To Len(sTxt)
                                sX = Mid(sTxt, iY, 1)
                                If sX <> "#" Then
                                    sY = sX
                                Else
                                    sY = Replace(sX, "#", " ")
                                End If
                                sZ = sZ & sY
                            Next
                            sTxt = sZ
                        End If
                        If bNow = False Then
                            RichTextBox1.Text = RichTextBox1.Text & Mid(sTxt, 8)
                            bNow = True
                        Else
                            RichTextBox1.Text = RichTextBox1.Text & vbCrLf & Mid(sTxt, 8)
                        End If
                    Loop
                End If
            Loop
OutOfLoops:
        Finally
            SafeFileClose(1)
        End Try

        sData = Split(RichTextBox1.Text, Chr(10))
        For iX = 0 To UBound(sData)
            sX = sData(iX)
            If InStr(sX, Chr(12)) > 0 Or (InStr(sX, Chr(13)) > 0 And Len(sX) = 1) Or
                Trim(sX) = "" Or InStr(sX, "Ucha-") > 0 Then GoTo Read_Next_Rec

            If InStr(sX, "Neecha") > 0 Then
                lLength_Start = RtfFind(sX)
                SetCaret(0)
                lTot_Length = Len(sX)
                PaintRange(lLength_Start, lTot_Length, Color.Red)
            ElseIf InStr(sX, "Ucha") > 0 Or InStr(sX, "Mooltrik") > 0 Then
                lLength_Start = RtfFind(sX)
                SetCaret(0)
                lTot_Length = Len(sX)
                PaintRange(lLength_Start, lTot_Length, Color.FromArgb(0, 153, 0))
            ElseIf InStr(sX, "NIRAYANA") > 0 Then
                lLength_Start = RtfFind(sX)
                SetCaret(0)
                lTot_Length = Len(sX)
                SelectRange(lLength_Start, lTot_Length)
                RichTextBox1.SelectionColor = Color.FromArgb(102, 0, 0)
                SetSelFont("Bookman Old Style", 10)
            ElseIf InStr(sX, "BIRTH PLACE") > 0 Then
                lLength_Start = RtfFind("NAME") + 12
                SetCaret(0)
                lTot_Length = 20
                PaintRange(lLength_Start, lTot_Length, Color.FromArgb(0, 0, 205))
                SetCaret(0)
                lLength_Start = RtfFind("BIRTH PLACE") + 14
                lTot_Length = 15
                PaintRange(lLength_Start, lTot_Length, Color.FromArgb(0, 0, 205))
            ElseIf InStr(sX, "DT OF BIRTH:") > 0 Then
                lLength_Start = RtfFind("DT OF BIRTH:") + 13
                SetCaret(0)
                lTot_Length = 10
                PaintRange(lLength_Start, lTot_Length, Color.FromArgb(0, 0, 205))
                SetCaret(0)
                lLength_Start = RtfFind("TIME OF BIRTH:") + 15
                SetCaret(0)
                lTot_Length = 10
                PaintRange(lLength_Start, lTot_Length, Color.FromArgb(0, 0, 205))
            End If

            SetCaret(0)
            If InStr(sX, "Astha") > 0 Then
                If InStr(sX, "Rahu") > 0 Or InStr(sX, "Ketu") > 0 Then GoTo Read_Next_Rec
                lLength_Start = RtfFind(sX)
                SetCaret(0)
                lTot_Length = Len(Mid(sX, 1, InStr(sX, "Astha") + 4))
                PaintRange(lLength_Start, lTot_Length, Color.FromArgb(128, 0, 0))
            End If
            SetCaret(0)

            SetCaret(0)
            If InStr(sX, "Vakri") > 0 Then
                If InStr(sX, "Rahu") > 0 Or InStr(sX, "Ketu") > 0 Then GoTo Read_Next_Rec
                lLength_Start = RtfFind(sX)
                SetCaret(0)
                lTot_Length = Len(Mid(sX, 1, InStr(sX, "Vakri") + 4))
                PaintRange(lLength_Start, lTot_Length, Color.FromArgb(220, 20, 60))
            End If
            SetCaret(0)

            If InStr(sX, ":") > 0 Then
                If Mid(sX, InStr(sX, ":"), 4) = ":00:" Or Mid(sX, InStr(sX, ":"), 4) = ":29:" Or
                    Mid(sX, InStr(sX, ":"), 4) = ":01:" Then
                    lLength_Start = RtfFind(sX)
                    SetCaret(0)
                    lTot_Length = 30
                    PaintRange(lLength_Start, lTot_Length, Color.FromArgb(255, 69, 0))
                End If
            End If
            SetCaret(0)

            If InStr(sX, "%") > 0 Then
                iY = CInt(Val(Mid(sX, InStr(sX, "=") + 1, 3)))
                If iY < 35 Then
                    lLength_Start = RtfFind(sX)
                    SetCaret(0)
                    lTot_Length = Len(sX)
                    PaintRange(lLength_Start, lTot_Length, Color.Red)
                ElseIf iY >= 60 Then
                    lLength_Start = RtfFind(sX)
                    SetCaret(0)
                    lTot_Length = Len(sX)
                    PaintRange(lLength_Start, lTot_Length, Color.FromArgb(0, 153, 0))
                End If
                SetCaret(0)
            End If
Read_Next_Rec:
        Next
    End Sub

    ' VB6: PercentPage_Click1. Not wired to a control. Kept.
    Private Sub PercentPage_Click1()
        iLM = 5
        Dim lines As New List(Of String)
        SafeFileClose(1)
        FileOpen(1, ".\Text_Ganit.Txt", OpenMode.Input)
        Try
            Do While Not EOF(1)
                sTxt = LineInput(1)
                If Trim(sTxt) = "Page No. :29" Then
                    Do While Not EOF(1)
                        sTxt = LineInput(1)
                        If Trim(sTxt) = "Page No. :30" Then GoTo OutOfLoops1
                        lines.Add(If(iLM <= 1, sTxt, Space(iLM - 1) & sTxt))
                    Loop
                End If
            Loop
OutOfLoops1:
        Finally
            SafeFileClose(1)
        End Try
        PrintTabbedLines(lines, 9, True)
    End Sub

    Private Function RtfFind(s As String) As Long
        Dim startAt = RichTextBox1.SelectionStart
        If startAt < 0 Then startAt = 0
        If startAt > RichTextBox1.TextLength Then startAt = RichTextBox1.TextLength
        RtfFind = RichTextBox1.Find(s, startAt, RichTextBoxFinds.None)
    End Function

    Private Sub SetCaret(pos As Long)
        Dim p = CInt(pos)
        If p < 0 Then p = 0
        If p > RichTextBox1.TextLength Then p = RichTextBox1.TextLength
        RichTextBox1.Select(p, 0)
    End Sub

    Private Sub SelectRange(startPos As Long, length As Long)
        Dim p = CInt(startPos)
        Dim n = CInt(length)
        If p < 0 Then Throw New ArgumentOutOfRangeException(NameOf(startPos))
        If p > RichTextBox1.TextLength Then Throw New ArgumentOutOfRangeException(NameOf(startPos))
        If n < 0 Then n = 0
        If p + n > RichTextBox1.TextLength Then n = RichTextBox1.TextLength - p
        RichTextBox1.Select(p, n)
    End Sub

    Private Sub PaintRange(startPos As Long, length As Long, c As Color)
        SelectRange(startPos, length)
        RichTextBox1.SelectionColor = c
    End Sub

    Private Sub SetBoxFont(name As String, size As Single, bold As Boolean)
        RichTextBox1.Font = New Font(name, size, If(bold, FontStyle.Bold, FontStyle.Regular))
    End Sub

    Private Sub SetSelFont(Optional name As String = Nothing, Optional size As Single = -1, Optional bold As Integer = -1)
        Dim base = If(RichTextBox1.SelectionFont, RichTextBox1.Font)
        Dim n = If(name, base.Name)
        Dim s = If(size < 0, base.Size, size)
        Dim style = base.Style
        If bold = 1 Then
            style = style Or FontStyle.Bold
        ElseIf bold = 0 Then
            style = CType(CInt(style) And Not CInt(FontStyle.Bold), FontStyle)
        End If
        RichTextBox1.SelectionFont = New Font(n, s, style)
    End Sub

    Private Sub ShowTextPhalit()
        Dim f = Application.OpenForms.OfType(Of Text_Phalit)().FirstOrDefault()
        If f Is Nothing Then
            f = New Text_Phalit()
            f.MdiParent = Me.MdiParent
        End If
        f.Show()
    End Sub

    Private Sub ShowDataEntry()
        Dim entry = Application.OpenForms.OfType(Of aData_Entry)().FirstOrDefault()
        If entry Is Nothing Then
            entry = New aData_Entry()
            entry.MdiParent = Me.MdiParent
        End If
        entry.Show()
    End Sub

    Private Sub SafeFileClose(n As Integer)
        Try
            FileClose(n)
        Catch
        End Try
    End Sub
End Class
