Friend Module Program

    ' VB6 startup is aData_Entry, which is an MDI child of mdi_Nirmala.
    <STAThread()>
    Friend Sub Main()
        Application.SetHighDpiMode(HighDpiMode.SystemAware)
        Application.EnableVisualStyles()
        Application.SetCompatibleTextRenderingDefault(False)
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException)
        AddHandler Application.ThreadException, AddressOf OnThreadException
        AddHandler AppDomain.CurrentDomain.UnhandledException, AddressOf OnDomainException
        Dim shell As New Nirmala.Ui.MainShell()
        Dim math As New Nirmala.Ui.PanchangMath()
        math.Day = AddressOf PanchangBridge.Read
        math.HinduVaar = AddressOf PanchangBridge.HinduVaar
        math.Rule = AddressOf PanchangBridge.RuleText
        math.Lagna = AddressOf PanchangBridge.LagnaText
        math.Pooja = AddressOf PanchangBridge.PoojaText
        shell.Calculation = math
        Dim bridge As New ShellBridge()
        AddHandler shell.RunRequested, Sub(request As Nirmala.Ui.RunRequest)
                                            sLastPanel = ""
                                            bridge.Run(request)
                                            If request Is Nothing Then Return
                                            If request.Kind = "PALMISTRY" AndAlso bridge.PalmDraft IsNot Nothing AndAlso bridge.PalmDraft.Report <> "" Then
                                                Nirmala.Ui.ChartSession.Current.Palm = bridge.PalmDraft
                                                Nirmala.Ui.ReportShelf.Store("PALMISTRY", Nirmala.Ui.ReportShelf.PalmKey(bridge.PalmDraft), bridge.PalmDraft.FontName, bridge.PalmDraft.Report)
                                                shell.ShowPalmResult(bridge.PalmDraft)
                                            ElseIf request.Kind = "PALM_REFILL" Then
                                                Return
                                            ElseIf request.Kind = "MUHURAT" Then
                                                shell.ApplyMuhuratReport(bridge.LastMuhuratText)
                                            ElseIf request.Kind = "RESEARCH" OrElse request.Kind = "RESEARCH_LIFE" Then
                                                Nirmala.Ui.ReportShelf.Keep("RESEARCH", "RESEARCH", sFontName)
                                            ElseIf sLastPanel = "MATCH_MAKING" Then
                                                Nirmala.Ui.ReportShelf.Keep("MATCH_MAKING", Nirmala.Ui.ReportShelf.MatchKey(request.Name, request.BirthDate, request.BirthTime, request.Morning, request.Place, request.GirlName, request.GirlDate, request.GirlTime, request.GirlMorning, request.GirlPlace), sFontName)
                                                Dim heldMatch = Nirmala.Ui.ReportShelf.Find("MATCH_MAKING")
                                                If heldMatch IsNot Nothing AndAlso heldMatch.Bytes IsNot Nothing AndAlso heldMatch.Bytes.Length > 0 Then
                                                    bridge.HideGanit()
                                                    shell.ShowMatchResult(System.Text.Encoding.GetEncoding(1252).GetString(heldMatch.Bytes))
                                                End If
                                            ElseIf sLastPanel = "LALKITAB" Then
                                                Nirmala.Ui.ReportShelf.Keep("LALKITAB", "LALKITAB", sFontName)
                                                Dim heldLal = Nirmala.Ui.ReportShelf.Find("LALKITAB")
                                                If heldLal IsNot Nothing AndAlso heldLal.Bytes IsNot Nothing Then shell.ShowLalKitab(System.Text.Encoding.GetEncoding(1252).GetString(heldLal.Bytes))
                                            ElseIf sLastPanel = "KUNDALI" OrElse sLastPanel = "PRASHAN" Then
                                                Nirmala.Ui.ReportShelf.Keep(sLastPanel, sLastPanel, sFontName)
                                                shell.ShowBoard(BoardSnapshot.Capture(sLastPanel))
                                            ElseIf bridge.LastKind = "NUMEROLOGY" AndAlso bridge.LastError = "" Then
                                                Nirmala.Ui.ReportShelf.Keep("NUMEROLOGY", Nirmala.Ui.ReportShelf.NumerologyKey(request.Name, request.BirthDate, request.Nick, request.SpecialNo), sFontName)
                                                Dim sheet = NumerologyMath.Calculate(request.Name, request.BirthDate)
                                                sheet.Notice = bridge.LastError
                                                NumerologyMath.ReadPrint(sheet, Tx)
                                                Nirmala.Ui.ChartSession.Current.Name = request.Name
                                                Nirmala.Ui.ChartSession.Current.BirthDate = request.BirthDate
                                                Nirmala.Ui.ChartSession.Current.Nick = request.Nick
                                                Nirmala.Ui.ChartSession.Current.Numerology = sheet
                                                shell.ShowNumerology(sheet)
                                            ElseIf sLastPanel = "DETAILED" OrElse sLastPanel = "MEDIUM" Then
                                                Nirmala.Ui.ReportShelf.Keep(sLastPanel, sLastPanel, sFontName)
                                                ShowPreview(shell, sLastPanel)
                                            ElseIf sLastPanel = "VARSH" Then
                                                Nirmala.Ui.ReportShelf.Keep("VARSH", Nirmala.Ui.ReportShelf.VarshKey(request.Name, request.BirthDate, request.BirthTime, request.Morning, request.Male, request.Place, request.Nick, request.Language), sFontName)
                                                Dim heldVarsh = Nirmala.Ui.ReportShelf.Find("VARSH")
                                                If heldVarsh IsNot Nothing AndAlso heldVarsh.Bytes IsNot Nothing Then
                                                    bridge.HideGanit()
                                                    shell.ShowVarsh(System.Text.Encoding.GetEncoding(1252).GetString(heldVarsh.Bytes))
                                                End If
                                            ElseIf request.Kind = "BIORHYTHMS" Then
                                                Nirmala.Ui.ReportShelf.Keep("BIORHYTHMS", "BIORHYTHMS", sFontName)
                                                bridge.HideGanit()
                                                ShowPreview(shell, "BIORHYTHMS", False)
                                            ElseIf request.Kind = "GRAPHOLOGY" Then
                                                Nirmala.Ui.ReportShelf.Keep("GRAPHOLOGY", "GRAPHOLOGY", sFontName)
                                            End If
                                        End Sub
        AddHandler shell.PrintRequested, Sub(kind As String) ShowPreview(shell, kind, False)
        AddHandler shell.ExportPdfRequested, Sub(kind As String) ShowPreview(shell, kind, True)
        AddHandler shell.PhalitRequested, Sub() ShowPhalit(shell)
        AddHandler shell.LegacyTextRequested, Sub(kind As String) bridge.ShowBoundReport(kind, False)
        AddHandler shell.PlaceRequested, Sub(line As String) ShowAtlas(shell, line)
        AddHandler shell.ReportScreenChanged, Sub(kind As String) bridge.HideGanit()
        Application.Run(shell)
    End Sub

    Private Sub ShowAtlas(shell As Nirmala.Ui.MainShell, line As String)
        Dim atlas = Application.OpenForms.OfType(Of Atlas)().FirstOrDefault()
        If atlas Is Nothing OrElse atlas.IsDisposed Then atlas = New Atlas()
        atlas.Show()
        atlas.BringToFront()
        If line <> "" AndAlso line.Split(","c).Length >= 6 Then
            atlas.Cmb_Place.Text = line
            Try
                atlas.FillTextBoxes()
            Catch
            End Try
        End If
        AddHandler atlas.FormClosed, Sub() shell.ReloadSharedPlaces()
    End Sub

    Private Sub ShowPhalit(owner As Form)
        Dim phalit = Application.OpenForms.OfType(Of Text_Phalit)().FirstOrDefault()
        If phalit Is Nothing OrElse phalit.IsDisposed Then phalit = New Text_Phalit()
        phalit.Show()
        phalit.BringToFront()
    End Sub

    Private Sub ShowPreview(owner As Form, kind As String, Optional startInPdfExport As Boolean = False)
        Dim held = Nirmala.Ui.ReportShelf.Find(kind)
        If held Is Nothing OrElse held.Bytes Is Nothing OrElse held.Bytes.Length = 0 Then Return
        Dim text = System.Text.Encoding.GetEncoding(1252).GetString(held.Bytes)
        Dim upperKind = (If(kind, "")).Trim().ToUpperInvariant()
        Dim isMatch = (upperKind = "MATCH_MAKING")
        Dim hasPhalit = upperKind = "DETAILED" OrElse upperKind = "MEDIUM" OrElse upperKind = "KUNDALI" OrElse upperKind = "PRASHAN" OrElse upperKind = "VARSH"
        Dim matchOne = If(isMatch, Nirmala.Ui.PrintJobContext.ExtractMatchOnePage(text), "")
        Dim percentText = If(upperKind = "DETAILED", Nirmala.Ui.PrintJobContext.ExtractPercentPage(text), "")
        Dim job As New Nirmala.Ui.PrintJobContext With {
            .Kind = kind,
            .Title = Nirmala.Ui.PrintJobContext.TitleForKind(kind),
            .DefaultFileName = Nirmala.Ui.PrintJobContext.FileNameForKind(kind),
            .StartInPdfExport = startInPdfExport,
            .HasSecondaryChart = isMatch,
            .OnPhalit = If(hasPhalit, CType(Sub() ShowPhalit(owner), Action), Nothing),
            .LegacyFont = If(held.FontName = "Kundli" OrElse held.FontName = "Asees", held.FontName, ""),
            .Horoscope = New Nirmala.Ui.StoredReportBuilder(kind, text),
            .MatchMaking = New Nirmala.Ui.StoredReportBuilder("MatchMaking", If(isMatch, text, "")),
            .MatchOnePage = New Nirmala.Ui.StoredReportBuilder("MatchOnePage", matchOne),
            .PercentPage = New Nirmala.Ui.StoredReportBuilder("PercentPage", percentText)
        }
        Using dialog As New Nirmala.Ui.TextGanitPreviewForm(job)
            dialog.ShowDialog(owner)
        End Using
    End Sub

    Private Sub OnThreadException(sender As Object, e As Threading.ThreadExceptionEventArgs)
        LogCrash(e.Exception)
        Dim shell = Application.OpenForms.OfType(Of Nirmala.Ui.MainShell)().FirstOrDefault()
        Dim note = If(sSectionFault <> "", sSectionFault, e.Exception.Message)
        If shell IsNot Nothing Then shell.ShowStatus(note)
    End Sub

    Private Sub OnDomainException(sender As Object, e As UnhandledExceptionEventArgs)
        LogCrash(TryCast(e.ExceptionObject, Exception))
    End Sub

    Private Sub LogCrash(ex As Exception)
        If ex Is Nothing Then Return
        Dim path = IO.Path.Combine(IO.Path.GetTempPath(), "nirmala-run.log")
        IO.File.AppendAllText(path, DateTime.Now.ToString("HH:mm:ss") & vbCrLf & ex.ToString() & vbCrLf & vbCrLf)
    End Sub

End Module
