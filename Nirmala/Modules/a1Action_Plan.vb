' VB6: a1Action_Plan. Calculation entry point.

Public Module a1Action_Plan
    ''' <summary>Set when Control_Panel finishes. Empty when the entry form stops before the calculation.</summary>
    Public sLastPanel As String = ""

    ''' <summary>Shown in the status bar when a report section throws. Empty after a clean run.</summary>
    Public sSectionFault As String = ""

    Private Sub RunReportSection(name As String, work As System.Action)
        Try
            work.Invoke()
        Catch ex As Exception
            sSectionFault = "Section " & name & " failed"
            Dim logPath = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "nirmala-report.log")
            System.IO.File.AppendAllText(logPath, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") & " " & sSectionFault & System.Environment.NewLine & ex.ToString() & System.Environment.NewLine)
            Throw New System.InvalidOperationException(sSectionFault, ex)
        End Try
    End Sub

    ' VB6: Control_Panel
    Public Sub Control_Panel()
        Tx = ""
        sDisplayMode = "SCREEN"
        iLM = 10
        iDescM = 12
        iSp = 10
        iLnl = 80
        ' Cover sheet is unnumbered; first Print_NewPage becomes "Page No. :1".
        ibkNewPage = 0

        For Z = 1 To 10
            sPltNam(Z) = Choose(Z, "ASC", "SUN", "MON", "MAR", "MER", "JUP", "VEN", "SAT", "RAH", "KET")
            sPltNamFulHin(Z) = Choose(Z, "Lagna", "Surya", "Chandra", "Mangla", "Budha", "Guru", "Sukra", "Sani", "Rahu", "Ketu")
        Next

        Basic_Astronomy_Calc()

        sSectionFault = ""
        FileOpen(1, ".\Text_Ganit.Txt", OpenMode.Output)
        Dim fault As Exception = Nothing
        Try
            If sChoice = "MUHURAT" Then
                Dim muh = Application.OpenForms.OfType(Of Muhurat)().FirstOrDefault()
                If muh Is Nothing Then muh = New Muhurat()
                muh.Show()
                Exit Sub
            ElseIf sChoice = "LALKITAB" Then
                Panchang_Calc_and_Print()
                Lal_Kitab()
            ElseIf sChoice = "MATCH_MAKING" Then
                Kundli_Milaan_Detailed()
            ElseIf sChoice = "VARSH" Then
                VarshPhalTajik()
            ElseIf sChoice = "KUNDALI" Or sChoice = "PRASHAN" Then
                Panchang_Calc_and_Print()
                PlanetsLongAndKundli_Printing_Janam_Patri()
            ElseIf sChoice = "MEDIUM" Then
                Panchang_Calc_and_Print()
                PlanetsLongAndKundli_Printing_Janam_Patri()
                BhavaSpastaAndChalitKundli()
                Pages_Reqd = 5 : DashasCalcAndPrinting()
                Varg16KundaliesCalcAndPrinting()
                Astak_Varg()
                Graha_Bala_Calc_Printing()
                Astrology_Related_Grammar()
            Else
                RunReportSection("Panchang", Sub() Panchang_Calc_and_Print())
                RunReportSection("Graha spasta", Sub() PlanetsLongAndKundli_Printing_Janam_Patri())
                RunReportSection("Bhava spasta", Sub() BhavaSpastaAndChalitKundli())
                RunReportSection("Vimshottari", Sub()
                                                    Pages_Reqd = 5
                                                    DashasCalcAndPrinting()
                                                End Sub)
                RunReportSection("Shodasha varga", Sub() Varg16KundaliesCalcAndPrinting())
                RunReportSection("Special lagnas", Sub() Special_Lagnas_Calc_Printing())
                RunReportSection("Varga table", Sub() Varg16_Table_Printing())
                RunReportSection("Avasthas", Sub() Graha_Avasthas_Calc_Printing())
                RunReportSection("Panchadha maitri", Sub() Panchadha_Matri_Calc())
                RunReportSection("Kinshukadi", Sub() KinshukAdi_Sangya())
                RunReportSection("Upagrahas", Sub() UpGrahas_Lagnas_Objects())
                RunReportSection("Graha bala", Sub() Graha_Bala_Calc_Printing())
                RunReportSection("Astakvarga", Sub() Astak_Varg())
                RunReportSection("Melapak", Sub() Matching_for_27Nak())
                RunReportSection("Yogas", Sub() Astrology_Related_Grammar())
            End If
        Catch ex As Exception
            fault = ex
        Finally
            Try
                FileClose(1)
            Catch
            End Try
            WriteTextGanit(Tx)
        End Try
        If fault IsNot Nothing Then Throw fault

        sLastPanel = sChoice
        If sChoice = "KUNDALI" OrElse sChoice = "PRASHAN" OrElse sChoice = "LALKITAB" Then Return
        If sChoice = "DETAILED" OrElse sChoice = "MEDIUM" OrElse sChoice = "VARSH" OrElse sChoice = "MATCH_MAKING" Then Return
        Dim ganit = Application.OpenForms.OfType(Of Text_Ganit)().FirstOrDefault()
        Dim fresh = ganit Is Nothing OrElse ganit.IsDisposed
        If fresh Then
            ganit = New Text_Ganit()
            Dim host = Application.OpenForms.OfType(Of mdi_Nirmala)().FirstOrDefault()
            If host IsNot Nothing Then ganit.MdiParent = host
        End If
        ganit.Show()
        ganit.BringToFront()
        If Not fresh Then ganit.Cmd_OK_Click()
    End Sub

End Module
