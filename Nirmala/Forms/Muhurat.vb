' VB6: Muhurat. Muhurat and kaal shudhi. No SQL on this form.

Partial Public Class Muhurat
    Private Txt As String
    Private bFirstRun As Boolean
    Private dtEnd As Date, dt2Calc As Date
    Private dPltPrevDy(9) As Double
    Private dJDF2Check As Double
    Private sTimeForMuhurat As String
    Private sAnyMuhOccurs As String
    Private dtMuhurtaDate As Date, dt2Check As Date, Dt2End As Date
    Private iLnl As Integer
    Private sSunRise_Or_GivenTime As String, sOptMuh As String
    Private dMuhurtaTime As Double, dBeginTime As Double
    Private dJDF_Start As Double, dJDF_End As Double
    Private dPlt_M(12) As Double, dDCL_C(10) As Double
    Private iRsi_C As Integer, iUA_C(8) As Integer, iVM_M(8) As Integer
    Private dSunSyn As Double, dMonSyn As Double
    Private dTitBukGP As Double, dTitBogGP As Double, dTitKulGP As Double
    Private dKrnKulGP As Double, dYogKulGP As Double, dNakKulGP As Double, dNakBukKla As Double
    Private iTithiNum As Integer
    Private sTithiNam As String
    Private iVaarAnkHindu As Integer
    Private dNakBukGP As Double, dNakBogGP As Double
    Private iNakNum As Integer, iTitNum As Integer, iYogNum As Integer, iKrnNum As Integer
    Private sNakNam As String, sYogNam As String
    Private dNakBogKla As Double
    Private dYogBukGP As Double, dYogBogGP As Double
    Private dKrnBukGP As Double, dKrnBogGP As Double
    Private sKrnNam As String
    Private dNakEndingTm As Double
    Private iMuh_forms As Integer
    Private sTitEndingTm As String, sNakEndingTm As String, sYogEndingTm As String, sKrnEndingTm As String
    Private sDosha As String
    Private dTitEndingTm As Double, dKrnEndingTm As Double, dYogEndingTm As Double

    Public Sub New()
        InitializeComponent()
        Dim host = Application.OpenForms.OfType(Of mdi_Nirmala)().FirstOrDefault()
        If host IsNot Nothing Then MdiParent = host
    End Sub

    ''' <summary>When true, the calculation stays off-screen. The shell shows the printed text.</summary>
    Friend Property ShellHosted As Boolean

    ' VB6: Cmd_OK_Click
    Private Sub Cmd_OK_Click() Handles Cmd_OK.Click
        iLM = 7
        iSp = 15
        iLnl = 64
        Tx = ""
        bFirstRun = True
        sAnyMuhOccurs = "No"
        sDosha = ""
        Txt = Txt_DtFromOnMuhurat.Text
        If Not Nirmala.Ui.MuhuratDate.TryParse(Txt, "dd.MM.yyyy", dtMuhurtaDate) Then
            MsgBox("Enter a date as dd.mm.yyyy")
            If Not ShellHosted Then Me.Show()
            Exit Sub
        End If
        If chkSunRiseTimeMuh.Checked Then
            sSunRise_Or_GivenTime = "SunRiseTimePanchang"
            dMuhurtaTime = FNDG(8)
        Else
            sTimeForMuhurat = Txt_TimeForMuhurat.Text
            Dim clockValue As Double
            If Not Double.TryParse(Txt_TimeForMuhurat.Text, clockValue) Then
                MsgBox("Enter the time as hh.mm")
                If Not ShellHosted Then Me.Show()
                Exit Sub
            End If
            dMuhurtaTime = FNDG(clockValue)
            sSunRise_Or_GivenTime = "GivenTimePanchang"
        End If
        Txt = Cmb_Place.Text
        If Txt = "" Or InStr(Txt, ",") = 0 Then
            MsgBox("Please click 'Place' from drop down List")
            If Not ShellHosted Then Me.Show()
            Exit Sub
        End If
        String_Builder(Txt, ",")
        sBirthPlace = sData(1)
        sCountry = sData(2)
        dLatt = FNDG(Val(sData(3)))
        dLong = FNDG(Val(sData(4)))
        dTimeZone = FNDG(Val(sData(5)))
        sSummerTime = sData(6)
        If sCountry <> "INDIA" Then
            MsgBox("Not valid for Places outside India, Consult Nirmala Astrology")
            If Not ShellHosted Then Me.Show()
            Exit Sub
        End If
        dJDF_Start = DT2JD(dtMuhurtaDate)
        dJDF2Check = dJDF_Start + (dMuhurtaTime - 5.5) / 24
        dt2Check = dtMuhurtaDate
        Dt2End = dt2Check.AddDays(30)
        Do While dt2Check <= Dt2End
            SunRiseSetTimeZST(dJDF2Check, dLatt, dLong, dTimeZone, sSummerTime)
            sSunRiseTime = Format_RAK(FNDM(dSunRiseTime))
            sSunSetTime = Format_RAK(FNDM(dSunSetTime))
            PlanetsLongLattDeclRet(dJDFsr)
            For Z = 2 To 10
                dPlt_M(Z) = dPlt(Z)
                If Z >= 4 And Z <= 8 Then iVM_M(Z) = CInt(iVM(Z))
            Next
            If sSunRise_Or_GivenTime = "SunRiseTimePanchang" Then
                dX = dJDFsr
                dBeginTime = dSunRiseTime
            Else
                dX = dJDF2Check
                dBeginTime = dMuhurtaTime
            End If
            sResult = FnPanchang(dX, dBeginTime, dLong, dLatt, dTimeZone, sSummerTime)
            iVaarAnkHindu = CInt(Val(sData(19)))
            If iVaarAnkHindu < 1 Or iVaarAnkHindu > 7 Then iVaarAnkHindu = VaarAnkHindu(dJDFsr, dSunRiseTime, dLong, dLatt, dTimeZone, sSummerTime)
            sVaarHindu = CStr(Choose(iVaarAnkHindu, "Sunday", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday"))
            sTithiNam = sData(0)
            iTitNum = CInt(sData(1))
            dTitBukGP = CDbl(sData(2))
            dTitBogGP = CDbl(sData(3))
            dTitEndingTm = dTitBogGP / 2.5 + dSunRiseTime
            dTitKulGP = dTitBukGP + dTitBogGP
            sKrnNam = sData(4)
            iKrnNum = CInt(sData(5))
            dKrnBukGP = CDbl(sData(6))
            dKrnBogGP = CDbl(sData(7))
            dKrnEndingTm = dKrnBogGP / 2.5 + dSunRiseTime
            dKrnKulGP = dKrnBukGP + dKrnBogGP
            sYogNam = sData(8)
            iYogNum = CInt(sData(9))
            dYogBukGP = CDbl(sData(10))
            dYogBogGP = CDbl(sData(11))
            dYogEndingTm = dYogBogGP / 2.5 + dSunRiseTime
            dYogKulGP = dYogBukGP + dYogBogGP
            sNakNam = sData(12)
            iNakNum = CInt(sData(13))
            dNakBukGP = CDbl(sData(14))
            dNakBogGP = CDbl(sData(15))
            dNakEndingTm = dNakBogGP / 2.5 + dSunRiseTime
            dNakKulGP = dNakBukGP + dNakBogGP
            If Opt_ChaturGhatika.Checked Then
                sOptMuh = "Chatur Ghatika Muhurata"
                Chatur_Ghatika_Muhurata()
                sAnyMuhOccurs = "Yes"
                Exit Do
            ElseIf Opt_Abhijit.Checked Then
                Abhijit_Muhurat()
                sOptMuh = "All Purpose Abhijit Muhurat"
                sAnyMuhOccurs = "Yes"
                Exit Do
            ElseIf OptRahuKaal.Checked Then
                sOptMuh = "Rahu Kaal"
                Rahu_Kaal(dt2Check)
                sAnyMuhOccurs = "Yes"
                Exit Do
            ElseIf Opt_Pusya.Checked Then
                Pusya()
                sOptMuh = "Pusya Muhurat"
            ElseIf Opt_General.Checked Then
                sOptMuh = "Sarvarth Sidhi etc. Muhurat"
                Sarvarth_Sidhi_Yog_Etc()
            ElseIf Opt_GrihArambh.Checked Then
                sOptMuh = "Grih Arambha Muhurata"
                Grih_Arambh_Muhurata()
            ElseIf Opt_NewGrihParvesha.Checked Then
                sOptMuh = "New Griha Parvesha Muhurata"
                New_Grih_Parvesh_Muhurata()
            ElseIf Opt_OldGrihParvesha.Checked Then
                sOptMuh = "Old Griha Parvesha Muhurata"
                Old_Grih_Parvesh_Muhurata()
            ElseIf Opt_Shop.Checked Then
                sOptMuh = "Shop Muhurata"
                Shop_Muhurata()
            Else
                Marriage_Muhuratas(iRasiNum_M, iRasiNum_F, sNativeName_M, sNativeName_F)
                GoTo Display_Result
            End If
            dt2Check = dt2Check.AddDays(1)
            dJDF2Check = dJDF2Check + 1
        Loop
        If sAnyMuhOccurs <> "Yes" Then
            tt(UCase(sOptMuh) & " IS NOT AVAILABLE DURING THIS PERIOD")
        End If
Display_Result:
        Txt = ""
        If sSunRise_Or_GivenTime = "SunRiseTimePanchang" Then
            Txt = Txt & "MUHURTAS PREVAILING AT SUNRISE TIME FROM " & dtMuhurtaDate & " TO " & dtMuhurtaDate.AddDays(30)
        Else
            Txt = Txt & "MUHURTAS PREVAILING AT REQUIRED TIME i.e. " & Txt_TimeForMuhurat.Text & " FROM " & dtMuhurtaDate & " TO " & dtMuhurtaDate.AddDays(30)
        End If
        Tx = Txt & vbCrLf & Tx
        rtb_Default_Settings_and_Display()
    End Sub

    ''' <summary>Runs the existing Find click after the shell has filled the controls.</summary>
    Friend Sub RunFromShell()
        Cmd_OK_Click()
    End Sub

    ''' <summary>Runs one existing muhurat rule and returns the text it added. Does not show the form.</summary>
    Friend Function DayRule(kind As String, day As Date, placeLine As String, useSunrise As Boolean, clock As String, resetTitle As Boolean) As String
        ShellHosted = True
        If placeLine = "" OrElse InStr(placeLine, ",") = 0 Then Return "Please click 'Place' from drop down List"
        If resetTitle Then bFirstRun = True
        Dim saved = Tx
        Tx = ""
        Try
            dt2Check = day.Date
            dtMuhurtaDate = day.Date
            Txt = placeLine
            String_Builder(Txt, ",")
            sBirthPlace = sData(1)
            sCountry = sData(2)
            dLatt = FNDG(Val(sData(3)))
            dLong = FNDG(Val(sData(4)))
            dTimeZone = FNDG(Val(sData(5)))
            sSummerTime = sData(6)
            If useSunrise Then
                sSunRise_Or_GivenTime = "SunRiseTimePanchang"
                dMuhurtaTime = FNDG(8)
            Else
                Dim clockValue As Double
                If Not Double.TryParse(clock, clockValue) Then Return "Enter the time as hh.mm"
                dMuhurtaTime = FNDG(clockValue)
                sSunRise_Or_GivenTime = "GivenTimePanchang"
            End If
            dJDF_Start = DT2JD(day.Date)
            dJDF2Check = dJDF_Start + (dMuhurtaTime - 5.5) / 24
            dtBirth = day.Date
            SunRiseSetTimeZST(dJDF2Check, dLatt, dLong, dTimeZone, sSummerTime)
            PlanetsLongLattDeclRet(dJDFsr)
            If sSunRise_Or_GivenTime = "SunRiseTimePanchang" Then
                dX = dJDFsr
                dBeginTime = dSunRiseTime
            Else
                dX = dJDF2Check
                dBeginTime = dMuhurtaTime
            End If
            FnPanchang(dX, dBeginTime, dLong, dLatt, dTimeZone, sSummerTime)
            iVaarAnkHindu = CInt(Val(sData(19)))
            If iVaarAnkHindu < 1 Or iVaarAnkHindu > 7 Then iVaarAnkHindu = VaarAnkHindu(dJDFsr, dSunRiseTime, dLong, dLatt, dTimeZone, sSummerTime)
            sVaarHindu = CStr(Choose(iVaarAnkHindu, "Sunday", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday"))
            iTitNum = CInt(Val(sData(1)))
            dTitEndingTm = CDbl(Val(sData(3))) / 2.5 + dSunRiseTime
            iKrnNum = CInt(Val(sData(5)))
            sKrnNam = sData(4)
            iYogNum = CInt(Val(sData(9)))
            dYogBukGP = CDbl(Val(sData(10)))
            dNakEndingTm = CDbl(Val(sData(15))) / 2.5 + dSunRiseTime
            iNakNum = CInt(Val(sData(13)))
            sNakNam = sData(12)
            Select Case kind
                Case "PUSYA" : Pusya()
                Case "ALL_PURPOSE" : Sarvarth_Sidhi_Yog_Etc()
                Case "GRIH_ARAMBH"
                    sOptMuh = "Grih Arambha Muhurata"
                    Grih_Arambh_Muhurata()
                Case "NEW_PARVESH"
                    sOptMuh = "New Griha Parvesha Muhurata"
                    New_Grih_Parvesh_Muhurata()
                Case "OLD_PARVESH"
                    sOptMuh = "Old Griha Parvesha Muhurata"
                    Old_Grih_Parvesh_Muhurata()
                Case "SHOP"
                    sOptMuh = "Shop Muhurata"
                    Shop_Muhurata()
                Case Else
                    Return ""
            End Select
            Return If(Tx, "")
        Finally
            Tx = saved
        End Try
    End Function

    ' VB6: RichTextBox1_Default_Settings_and_Display
    Public Sub RichTextBox1_Default_Settings_and_Display()
        Fra_Muhurat.Visible = False
        chkSunRiseTimeMuh.Visible = False
        Cmd_Gochar_DataFile_Preparation.Visible = False
        Cmd_LongOfPlanets.Visible = False
        Lbl_Place.Visible = False
        Lbl_TimeForMuhurat.Visible = False
        Txt_9PltFileFrom.Visible = False
        Txt_9PltFileTo.Visible = False
        Txt_DtFromOnMuhurat.Visible = False
        Txt_YearForGrhSpst.Visible = False
        Txt_TimeForMuhurat.Visible = False
        Cmb_Place.Visible = False
        cmbKaalShudhiMain.Visible = False
        cmbKaalShudhiSub.Visible = False
        Txt = "NIRMALA ASTROLOGY, 58-A/ST-3, SIDHU COLONY, BHADSON ROAD, PATIALA" & vbCrLf
        Txt = Txt & "                 Contact: 2361787, 9855110123" & vbCrLf & vbCrLf
        If sSunRise_Or_GivenTime = "SunRiseTimePanchang" Then
            Txt = Txt & "MUHURTAS PREVAILING AT SUNRISE TIME " & dtMuhurtaDate & " TO " & dtMuhurtaDate.AddDays(30)
        Else
            Txt = Txt & "MUHURTAS PREVAILING AT REQUIRED TIME FROM " & dtMuhurtaDate & " TO " & dtMuhurtaDate.AddDays(30)
        End If
        Tx = Txt & vbCrLf & Tx
        RichTextBox1.Text = Tx
        RichTextBox1.SetBounds(720 \ 15, 120 \ 15, 10575 \ 15, 6855 \ 15)
        RichTextBox1.Font = New Font("Courier New", 10.0F)
        RichTextBox1.Select(0, RichTextBox1.TextLength)
        RichTextBox1.SelectionRightIndent = 500 \ 15
        RichTextBox1.SelectionIndent = 500 \ 15
        RichTextBox1.Select(0, 0)
        If Not ShellHosted Then Me.Show()
    End Sub

    ' VB6: Abhijit_Muhurat
    Private Sub Abhijit_Muhurat()
        Dim dDiva15thPart As Double, dZ As Double
        PrintTxtCentered32("ABHIJIT MUHURATA FOR " & Txt_DtFromOnMuhurat.Text)
        tt("")
        tt(Space(iLM) & "Abhijit spans 24 minutes before and 24 minutes after the apparent mid-noon, " &
            "i.e. approximately 48 minutes are alloted for 1 Muhurta. " &
            "Exact mathematical calculation of almost all Muhurtas is calculated here.")
        tt(Space(iLM) & "This is one of the above stated '30-Dvi-Ghatika Muhurtas' and is omnipotent Muhurta, " &
            "also called 'Vijaya Muhurta' (means victory).")
        tt(Space(iLM) & "Any job initiated or performed during this period will be accomplished without any " &
            "obstructions. So, any job can be performed during this period except southward journey.")
        tt(Replicate("-", iLnl))
        tt("")
        If iVaarAnkHindu = 4 Then
            PrintTxtCentered32("ABHIJIT MUHURATA IS INAUSPICIOUS TODAY BEING WEDNESDAY.")
        Else
            sAnyMuhOccurs = "Yes"
            tt("WATCH TIME (in running hours i.e. 0-24 Hours)")
            tt("")
            dX = (dSunSetTime - dSunRiseTime) / 2 + dSunRiseTime
            dDiva15thPart = dX / 15
            dY = dX - (dDiva15thPart / 2)
            dZ = dX + (dDiva15thPart / 2)
            tt(Qr(Kla(FNDM(dY)), iLM) & " hours to " & Qr(Kla(FNDM(dZ)), iLM) & " hours")
            dY = (2 / 60) / 12 * (dSunSetTime - dSunRiseTime)
            tt("")
            tt("(For selecting indepth Abhijit Muhurta in minute detail, below mentioned " &
                "period of about 4 minutes may be abandoned, if desirable.")
            tt("")
            tt(Qr(Kla(FNDM(dX - dY)), iLM) & " hours to " & Qr(Kla(FNDM(dX - dY + dY * 2)), iLM) & " hours")
        End If
        tt(Replicate("-", iLnl))
        tt("")
        tt("DOSHA PREVAILING IN THIS MUHURAT:")
        tt(Muhurat_Dosha_Manual_and_Auto(dt2Check, dPlt(2), iYogNum, sKrnNam))
    End Sub

    ' VB6: Chatur_Ghatika_Muhurata
    Private Sub Chatur_Ghatika_Muhurata()
        Dim d8thPartOfDay As Double, d8thPartOfNgt As Double
        Dim dGhati4MuhDayTm(8) As Double, dGhati4MuhNgtTm(16) As Double
        Dim s4G(16) As String
        dDinmaan = dSunSetTime - dSunRiseTime
        d8thPartOfDay = dDinmaan / 8
        d8thPartOfNgt = (24 - dDinmaan) / 8
        For Z = 0 To 8
            dGhati4MuhDayTm(Z) = FNDM(dSunRiseTime + (d8thPartOfDay * Z))
            dGhati4MuhNgtTm(Z + 8) = FNDM(dSunSetTime + (d8thPartOfNgt * Z))
        Next
        Select Case iVaarAnkHindu
            Case 1
                s4G(1) = "UDVEGA" : s4G(2) = "CHARA" : s4G(3) = "LABHA" : s4G(4) = "AMRITA" : s4G(5) = "KAAL" : s4G(6) = "SHUBHA" : s4G(7) = "ROGA" : s4G(8) = "UDVEGA"
                s4G(9) = "SHUBHA" : s4G(10) = "AMRITA" : s4G(11) = "CHARA" : s4G(12) = "ROGA" : s4G(13) = "KAAL" : s4G(14) = "LABHA" : s4G(15) = "UDVEGA" : s4G(16) = "SHUBHA"
            Case 2
                s4G(1) = "AMRITA" : s4G(2) = "KAAL" : s4G(3) = "SHUBHA" : s4G(4) = "ROGA" : s4G(5) = "UDVEGA" : s4G(6) = "CHARA" : s4G(7) = "LABHA" : s4G(8) = "AMRITA"
                s4G(9) = "CHARA" : s4G(10) = "ROGA" : s4G(11) = "KAAL" : s4G(12) = "LABHA" : s4G(13) = "UDVEGA" : s4G(14) = "SHUBHA" : s4G(15) = "AMRITA" : s4G(16) = "CHARA"
            Case 3
                s4G(1) = "ROGA" : s4G(2) = "UDVEGA" : s4G(3) = "CHARA" : s4G(4) = "LABHA" : s4G(5) = "AMRITA" : s4G(6) = "KAAL" : s4G(7) = "SHUBHA" : s4G(8) = "ROGA"
                s4G(9) = "KAAL" : s4G(10) = "LABHA" : s4G(11) = "UDVEGA" : s4G(12) = "SHUBHA" : s4G(13) = "AMRITA" : s4G(14) = "CHARA" : s4G(15) = "ROGA" : s4G(16) = "KAAL"
            Case 4
                s4G(1) = "LABHA" : s4G(2) = "AMRITA" : s4G(3) = "KAAL" : s4G(4) = "SHUBHA" : s4G(5) = "ROGA" : s4G(6) = "UDVEGA" : s4G(7) = "CHARA" : s4G(8) = "LABHA"
                s4G(9) = "UDVEGA" : s4G(10) = "SHUBHA" : s4G(11) = "AMRITA" : s4G(12) = "CHARA" : s4G(13) = "ROGA" : s4G(14) = "KAAL" : s4G(15) = "LABHA" : s4G(16) = "UDVEGA"
            Case 5
                s4G(1) = "SHUBHA" : s4G(2) = "ROGA" : s4G(3) = "UDVEGA" : s4G(4) = "CHARA" : s4G(5) = "LABHA" : s4G(6) = "AMRITA" : s4G(7) = "KAAL" : s4G(8) = "SHUBHA"
                s4G(9) = "AMRITA" : s4G(10) = "CHARA" : s4G(11) = "ROGA" : s4G(12) = "KAAL" : s4G(13) = "LABHA" : s4G(14) = "UDVEGA" : s4G(15) = "SHUBHA" : s4G(16) = "AMRITA"
            Case 6
                s4G(1) = "CHARA" : s4G(2) = "LABHA" : s4G(3) = "AMRITA" : s4G(4) = "KAAL" : s4G(5) = "SHUBHA" : s4G(6) = "ROGA" : s4G(7) = "UDVEGA" : s4G(8) = "CHARA"
                s4G(9) = "ROGA" : s4G(10) = "KAAL" : s4G(11) = "LABHA" : s4G(12) = "UDVEGA" : s4G(13) = "SHUBHA" : s4G(14) = "AMRITA" : s4G(15) = "CHARA" : s4G(16) = "ROGA"
            Case 7
                s4G(1) = "KAAL" : s4G(2) = "SHUBHA" : s4G(3) = "ROGA" : s4G(4) = "UDVEGA" : s4G(5) = "CHARA" : s4G(6) = "LABHA" : s4G(7) = "AMRITA" : s4G(8) = "KAAL"
                s4G(9) = "LABHA" : s4G(10) = "UDVEGA" : s4G(11) = "SHUBHA" : s4G(12) = "AMRITA" : s4G(13) = "CHARA" : s4G(14) = "ROGA" : s4G(15) = "KAAL" : s4G(16) = "LABHA"
        End Select
        Txt = "CHATUR-GHATIKA MUHURAT FOR " & Txt_DtFromOnMuhurat.Text
        Tx = Space(CInt(iLnl / 2 - Len(Txt) / 2)) & Txt
        tt("")
        tt(Space(iLM) & "Seven Days of week are significators of seven major planets. " &
            "Their effect was studied and narrated by the Rishies. " &
            "Commencing from Sunrise, an Ahoratra (day & night) is divided (and named) into several below noted parts. " &
            "When a Vara is divided in 30 parts, each part is called 30-Muhurtas. Each part " &
            "is called 'Prahras' when divided in 8 parts. " &
            "3 parts of a day are forenoon, noon and afternoon. 5 parts are morning, forenoon, " &
            "noon, afternoon and evening. There are two Sandhyas (twilight).  " &
            "Certain time spans of a Ahoratra are governed by the 7 planets - by diving a day " &
            "in 15 parts or in 8 parts, called Kulika-Adi Muhurtas.  " &
            "Other portions are like Rahu-Kala. These divisions of Ahoratra are different from Sooksama Panchanga.")
        tt(Space(iLM) & "A day of 30 ghaties (12 hours in modern unit of time) is divided into 8 equal parts (4 ghaties), " &
            "so called Chatur-Ghatika or Chau-Ghadia. As name of each Chatur-Ghatika implies, " &
            "'Udvega' means activities initiated during this period will be source of worry, 'Chara' means this time span is " &
            "auspicious for moveable jobs i.e. activities involving travelling" &
            "'Labha' means Profits, 'Amrita' means Panacea, 'Kala' means Death inflicting, " &
            "'Shubha' means Auspicious and 'Roga' means Disease")
        Txt1 = ""
        tt(Replicate("-", iLnl))
        tt("CHATUR-GHATIKA   WATCH TIME       EFFECT")
        tt(Replicate("-", iLnl))
        For Z = 1 To 16
            Select Case s4G(Z)
                Case "UDVEGA" : Txt1 = "Jobs initiated will be source of worry"
                Case "CHARA" : Txt1 = "Auspicious for moveable activities - travelling"
                Case "LABHA" : Txt1 = "Jobs will give many profits, gains"
                Case "AMRITA" : Txt1 = "Panacea for health - start taking medicine/edible"
                Case "KAAL" : Txt1 = "Jobs undertaken may cause problems- death inflicting"
                Case "SHUBHA" : Txt1 = "Jobs started may prove auspicious"
                Case "ROGA" : Txt1 = "Activities undertaken may cause disease"
            End Select
            iSp = 7
            If Z <= 8 Then
                tt(Ql(CStr(Z) & ". ", 4) & Ql(s4G(Z), iSp) & " : " & Qr(Kla(dGhati4MuhDayTm(Z - 1)), iLM) & " to " & Qr(Kla(dGhati4MuhDayTm(Z)), iLM) & Space(1) & Txt1)
            Else
                tt(Ql(CStr(Z) & ". ", 4) & Ql(s4G(Z), iSp) & " : " & Qr(Kla(dGhati4MuhNgtTm(Z - 1)), iLM) & " to " & Qr(Kla(dGhati4MuhNgtTm(Z)), iLM) & Space(1) & Txt1)
            End If
        Next
        tt(Replicate("-", iLnl))
        tt("DOSHA PREVAILING IN THIS MUHURAT:")
        tt(Muhurat_Dosha_Manual_and_Auto(dt2Check, dPlt(2), iYogNum, sKrnNam))
    End Sub

    ' VB6: Rahu_Kaal
    Private Sub Rahu_Kaal(ByVal dt2Check As Date)
        Dim sDate As String
        tt("WATCH TIMINGS FOR RAHU-KAAL FOR 1 YEAR FROM DATED " & Txt_DtFromOnMuhurat.Text)
        tt(Replicate("-", iLnl))
        tt("")
        dt2Check = dt2Check.AddDays(-1)
        For Z = 1 To 365
            dt2Calc = dt2Check.AddDays(Z)
            sDate = Format(dt2Calc, "dd-MMM-yyyy")
            iX = Weekday(dt2Calc)
            Select Case iX
                Case 1 : tt(sDate & "  04.30 pm to 06.00 pm  ")
                Case 2 : tt(sDate & "  07.30 am to 09.00 am  ")
                Case 3 : tt(sDate & "  03.00 pm to 04.30 pm  ")
                Case 4 : tt(sDate & "  12.00 Nn to 01.30 pm  ")
                Case 5 : tt(sDate & "  01.30 pm to 03.00 pm  ")
                Case 6 : tt(sDate & "  10.30 am to 12.00 Nn  ")
                Case 7 : tt(sDate & "  09.00 am to 10.30 am  ")
            End Select
        Next
    End Sub

    ' VB6: Pusya
    Private Sub Pusya()
        Dim iSaurMonthNum As Integer
        If iNakNum = 8 Then
            iSaurMonthNum = CInt(FNTGR(dPlt_M(2)) + 1)
            If iVaarAnkHindu = 6 Then
                tt(Format(dt2Check, "dd-MMM-yy") & ": PUSYA MUHURTA IS INAUSPICIOUS, BEING FRIDAY")
            ElseIf iVaarAnkHindu = 5 And iTitNum = 9 Then
                tt(Format(dt2Check, "dd-MMM-yy") & ": PUSYA MUHURTA IS INAUSPICIOUS BEING THURSDAY & NAVAMI TITHI")
            ElseIf iSaurMonthNum = 2 Or iSaurMonthNum = 8 Then
                tt("PUSYA MUHURTA IS INAUSPICIOUS IN THIS SAUR-MASA (Solar Month)")
            Else
                tt(Format(dt2Check, "dd-MMM-yy") & "  " & sVaarHindu & "  " & Kla(FNDM(dBeginTime)) & "Hr. to " & Kla(FNDM(dNakEndingTm)))
                tt(Replicate("-", iLnl)) : tt("DOSHA PREVAILING IN THIS MUHURAT:")
                tt(Muhurat_Dosha_Manual_and_Auto(dt2Check, dPlt(2), iYogNum, sKrnNam))
            End If
            sAnyMuhOccurs = "Yes"
        End If
    End Sub

    ' VB6: Sarvarth_Sidhi_Yog_Etc
    Private Sub Sarvarth_Sidhi_Yog_Etc()
        Dim sSarvarthForms As String, sSidhiForms As String, sAmritForms As String
        sSarvarthForms = "No"
        sSidhiForms = "No"
        sAmritForms = "No"
        If bFirstRun = True Then
            bFirstRun = False
            tt("       SIDHI, SARVARTH SIDHI, AMRIT, RAVI, DVI-PUSHKAR & TRI-PUSHKAR YOGAS")
            tt("* Sidhi/Sarvarth/Amrit Yogas cancel Dosha of Karkach/Dagdh/VishAkhya Yogas")
            tt("* Ravi yog also cancels many evil effects of Muhurats. (Ref.MC/S27/P29)")
            tt("* Any activity initiated/performed in this Muhurata gets repeated, may it be gain or loss, victory or defeat. If a thing is purchased, the same will be purchased again.")
            tt("  If some event takes place in Dwipuskar Yog, it is repeated second time also.  May it be positive or may it be negative. (MC/P116)")
            tt("* Any activity initiated/performed in this Muhurata gets repeated two times, may it be gain or loss, victory or defeat. If a thing is purchased, the same will be purchased again for two times more.")
            tt("  If some event takes place in Tripuskar Yog, it is repeated thrice. (Ref:MC/P116)")
            tt("(Ref: Agani Purana, Ch-126, Page-278.  Muhurata Chintamani, Page-116)")
            tt("")
        End If
        Select Case iVaarAnkHindu
            Case 1 : If iNakNum = 13 Or iNakNum = 19 Or iNakNum = 8 Or iNakNum = 1 Or iNakNum = 12 Or iNakNum = 21 Or iNakNum = 26 Then sAnyMuhOccurs = "Yes"
            Case 2 : If iNakNum = 22 Or iNakNum = 4 Or iNakNum = 5 Or iNakNum = 8 Or iNakNum = 17 Then sAnyMuhOccurs = "Yes"
            Case 3 : If iNakNum = 1 Or iNakNum = 26 Or iNakNum = 3 Or iNakNum = 9 Then sAnyMuhOccurs = "Yes"
            Case 4 : If iNakNum = 4 Or iNakNum = 17 Or iNakNum = 13 Or iNakNum = 3 Or iNakNum = 5 Then sAnyMuhOccurs = "Yes"
            Case 5 : If iNakNum = 27 Or iNakNum = 17 Or iNakNum = 1 Or iNakNum = 7 Or iNakNum = 8 Then sAnyMuhOccurs = "Yes"
            Case 6 : If iNakNum = 27 Or iNakNum = 17 Or iNakNum = 1 Or iNakNum = 7 Or iNakNum = 22 Then sAnyMuhOccurs = "Yes"
            Case 7 : If iNakNum = 22 Or iNakNum = 4 Or iNakNum = 15 Then sAnyMuhOccurs = "Yes"
        End Select
        If sAnyMuhOccurs = "Yes" Then
            sSarvarthForms = "Yes"
            tt(Format(dt2Check, "dd-MMM-yy") & " " & sVaarHindu & "  " & Kla(FNDM(dBeginTime)) & "Hr. to " & Kla(FNDM(dNakEndingTm)) & " (Sarvarth Sidhi Yoga)")
            tt("")
        End If
        Select Case iVaarAnkHindu
            Case 1 : If iNakNum = 19 Then sAnyMuhOccurs = "Yes" : sSidhiForms = "Yes"
            Case 2 : If iNakNum = 22 Then sAnyMuhOccurs = "Yes" : sSidhiForms = "Yes"
            Case 3 : If iNakNum = 26 Then sAnyMuhOccurs = "Yes" : sSidhiForms = "Yes"
            Case 4 : If iNakNum = 3 Then sAnyMuhOccurs = "Yes" : sSidhiForms = "Yes"
            Case 5 : If iNakNum = 7 Then sAnyMuhOccurs = "Yes" : sSidhiForms = "Yes"
            Case 6 : If iNakNum = 11 Then sAnyMuhOccurs = "Yes" : sSidhiForms = "Yes"
            Case 7 : If iNakNum = 15 Then sAnyMuhOccurs = "Yes" : sSidhiForms = "Yes"
        End Select
        Select Case iVaarAnkHindu
            Case 1 : If iNakNum = 12 Or iNakNum = 13 Then sAnyMuhOccurs = "Yes" : sAmritForms = "Yes"
            Case 2 : If iNakNum = 4 Or iNakNum = 5 Then sAnyMuhOccurs = "Yes" : sAmritForms = "Yes"
            Case 3 : If iNakNum = 1 Then sAnyMuhOccurs = "Yes" : sAmritForms = "Yes"
            Case 4 : If iNakNum = 17 Then sAnyMuhOccurs = "Yes" : sAmritForms = "Yes"
            Case 5 : If iNakNum = 8 Then sAnyMuhOccurs = "Yes" : sAmritForms = "Yes"
            Case 6 : If iNakNum = 27 Then sAnyMuhOccurs = "Yes" : sAmritForms = "Yes"
            Case 7 : If iNakNum = 4 Then sAnyMuhOccurs = "Yes" : sAmritForms = "Yes"
        End Select
        If sSidhiForms = "Yes" And sAmritForms = "Yes" Then
            tt("Amrit Sidhi Yog and Sidhi Yog fall on the same day, it is Vish Yog (poisonous) " &
                "instead of Amrit. So avoid this Muhurata for auspicious activities")
            tt(" AMRIT SIDHI YOGASCH YADYEKDINE BHAVET, TADINANTU BHAVENASTAM MADHU SARAP VISH  TATHA.")
            tt("")
        ElseIf sSidhiForms = "Yes" Then
            tt(Format(dt2Check, "dd-MMM-yy") & " " & sVaarHindu & "  " & Kla(FNDM(dBeginTime)) & "Hr. to " & Kla(FNDM(dNakEndingTm)) & " (Sidhi Yoga)")
            tt("")
        ElseIf sAmritForms = "Yes" Then
            tt(Format(dt2Check, "dd-MMM-yy") & " " & sVaarHindu & "  " & Kla(FNDM(dBeginTime)) & "Hr. to " & Kla(FNDM(dNakEndingTm)) & " (Amrit Yoga)")
            tt("")
        End If
        iX = CInt(FNTGR(FNR(dPlt_M(2) * 3 / 40, 27)) + 1)
        iY = iFNR(iNakNum - iX, 27) + 1
        If iY = 4 Or iY = 6 Or iY = 9 Or iY = 10 Or iY = 13 Or iY = 20 Then
            sAnyMuhOccurs = "Yes"
            tt(Format(dt2Check, "dd-MMM-yy") & " " & sVaarHindu & "  " & Kla(FNDM(dBeginTime)) & "Hr.(before sunrise too) to " & Kla(FNDM(dNakEndingTm)) & " (Ravi Yoga)")
            tt("")
        End If
        If (iNakNum = 5 Or iNakNum = 14 Or iNakNum = 23) And
            (iVaarAnkHindu = 1 Or iVaarAnkHindu = 3 Or iVaarAnkHindu = 7) And
            (iTithiNum = 2 Or iTithiNum = 7 Or iTithiNum = 12) Then
            sAnyMuhOccurs = "Yes"
            tt(Format(dt2Check, "dd-MMM-yy") & " " & sVaarHindu & "  " & Kla(FNDM(dBeginTime)) & "Hr. to " & Kla(FNDM(dNakEndingTm)) & " (sDvipushkarVTN Yoga)")
            tt("")
        End If
        If (iNakNum = 3 Or iNakNum = 7 Or iNakNum = 12 Or iNakNum = 16 Or iNakNum = 21 Or iNakNum = 26) And
            (iVaarAnkHindu = 1 Or iVaarAnkHindu = 3 Or iVaarAnkHindu = 7) And
            (iTithiNum = 2 Or iTithiNum = 7 Or iTithiNum = 12) Then
            sAnyMuhOccurs = "Yes"
            tt(Format(dt2Check, "dd-MMM-yy") & " " & sVaarHindu & "  " & Kla(FNDM(dBeginTime)) & "Hr. to " & Kla(FNDM(dNakEndingTm)) & " (Tri-Pushkar Yoga)")
            tt("")
        End If
        If sAnyMuhOccurs = "Yes" Then
            tt("DOSHA PREVAILING IN THIS MUHURAT:")
            tt(Muhurat_Dosha_Manual_and_Auto(dt2Check, dPlt(2), iYogNum, sKrnNam))
            tt(Replicate("-", iLnl))
            bFirstRun = False
        End If
    End Sub

    ' VB6: Grih_Arambh_Muhurata
    Private Sub Grih_Arambh_Muhurata()
        Txt = Muhurta_Data(dt2Check, sOptMuh)
        If Txt <> "" Then
            tt(Format(dt2Check, "dd-MMM-yy") & ":" & sVaarHindu & ", " & Txt)
            sAnyMuhOccurs = "Yes"
            Exit Sub
        End If
        dAyanamsa = Ayanamsa_Calc(dJDF2Check)
        dPlt_M(2) = FNR(SunBriefSyn(dJDF2Check) - dAyanamsa, 360)
        dX = (dPlt_M(2) / 30) * 30
        If (dX > 4 And dX < 6) Or (dX > 6 And dX < 8) Or (dX > 8 And dX < 11) Or
            (dX > 20 And dX < 22) Or (dX > 23 And dX < 25) Then
            sDosha = "Bhumi Shayan Dosha"
        End If
        If (iTitNum = 2 Or iTitNum = 3 Or iTitNum = 5 Or iTitNum = 6 Or iTitNum = 7 Or iTitNum = 10 Or iTitNum = 11 Or
            iTitNum = 12 Or iTitNum = 13 Or iTitNum = 15 Or iTitNum = 16) And
            (iVaarAnkHindu = 2 Or iVaarAnkHindu = 4 Or iVaarAnkHindu = 5 Or iVaarAnkHindu = 6 Or iVaarAnkHindu = 7) And
            (iNakNum = 4 Or iNakNum = 5 Or iNakNum = 13 Or iNakNum = 14 Or iNakNum = 15 Or iNakNum = 17 Or
            iNakNum = 12 Or iNakNum = 21 Or iNakNum = 23 Or iNakNum = 24 Or iNakNum = 26 Or iNakNum = 27) Then
            Check_Dosha_and_Print()
        End If
    End Sub

    ' VB6: New_Grih_Parvesh_Muhurata
    Private Sub New_Grih_Parvesh_Muhurata()
        Txt = Muhurta_Data(dt2Check, sOptMuh)
        If Txt <> "" Then
            tt(Format(dt2Check, "dd-MMM-yy") & ":" & sVaarHindu & ", " & Txt)
            sAnyMuhOccurs = "Yes"
            Exit Sub
        End If
        If (iTitNum = 4 Or iTitNum = 9 Or iTitNum = 14 Or iTitNum = 19 Or iTitNum = 24 Or iTitNum = 29 Or iTitNum = 30) Then
        Else
            If (iVaarAnkHindu = 2 Or iVaarAnkHindu = 5 Or iVaarAnkHindu = 7) And
                (iNakNum = 4 Or iNakNum = 5 Or iNakNum = 12 Or iNakNum = 14 Or iNakNum = 17 Or iNakNum = 23 Or iNakNum = 26 Or iNakNum = 27) Then
                Check_Dosha_and_Print()
            End If
        End If
    End Sub

    ' VB6: Old_Grih_Parvesh_Muhurata
    Private Sub Old_Grih_Parvesh_Muhurata()
        Txt = Muhurta_Data(dt2Check, sOptMuh)
        If Txt <> "" Then
            tt(Format(dt2Check, "dd-MMM-yy") & ":" & sVaarHindu & ", " & Txt)
            sAnyMuhOccurs = "Yes"
            Exit Sub
        End If
        If (iTitNum = 4 Or iTitNum = 9 Or iTitNum = 14 Or iTitNum = 19 Or iTitNum = 24 Or iTitNum = 29 Or iTitNum = 30) Then
        Else
            If (iVaarAnkHindu = 2 Or iVaarAnkHindu = 5 Or iVaarAnkHindu = 7) And
                (iNakNum = 4 Or iNakNum = 5 Or iNakNum = 12 Or iNakNum = 14 Or iNakNum = 17 Or iNakNum = 23 Or iNakNum = 26 Or iNakNum = 27) Or
                iNakNum = 8 Or iNakNum = 15 Or iNakNum = 23 Or iNakNum = 24 Then
                Check_Dosha_and_Print()
            End If
        End If
    End Sub

    ' VB6: Shop_Muhurata
    Private Sub Shop_Muhurata()
        Txt = Muhurta_Data(dt2Check, sOptMuh)
        If Txt <> "" Then
            tt(Format(dt2Check, "dd-MMM-yy") & ":" & sVaarHindu & ", " & Txt)
            sAnyMuhOccurs = "Yes"
            Exit Sub
        End If
        If (iTitNum = 4 Or iTitNum = 9 Or iTitNum = 14 Or iTitNum = 19 Or iTitNum = 24 Or iTitNum = 29 Or iTitNum = 30) Then
        Else
            If (iVaarAnkHindu = 2 Or iVaarAnkHindu = 4 Or iVaarAnkHindu = 5 Or iVaarAnkHindu = 6 Or iVaarAnkHindu = 7 Or iVaarAnkHindu = 1) And
                (iNakNum = 1 Or iNakNum = 4 Or iNakNum = 8 Or iNakNum = 12 Or iNakNum = 13 Or iNakNum = 14 Or iNakNum = 21 Or iNakNum = 26 Or iNakNum = 27) Then
                Check_Dosha_and_Print()
            End If
        End If
    End Sub

    ' VB6: Check_Dosha_and_Print
    Private Sub Check_Dosha_and_Print()
        If dTitEndingTm < dNakEndingTm Then dX = dTitEndingTm Else dX = dNakEndingTm
        Txt = Kla(FNDM(dX))
        tt(Replicate("-", iLnl))
        tt(Format(dt2Check, "dd-MMM-yy") & ":" & sVaarHindu & ", " & Kla(FNDM(dBeginTime)) & "Hr. to " & Txt & "Hr.(" & sTithiNam & ", " & sNakNam & ")")
        tt("DOSHA PREVAILING IN THIS MUHURAT:")
        tt(Muhurat_Dosha_Manual_and_Auto(dt2Check, dPlt(2), iYogNum, sKrnNam))
        sAnyMuhOccurs = "Yes"
    End Sub

    ' VB6: PrintTxtCentered32
    Private Sub PrintTxtCentered32(Txt As String)
        tt(Space(CInt(32 - Len(Txt) / 2)) & Txt)
    End Sub

    ' VB6: Cmd_Print_Click
    Private Sub Cmd_Print_Click() Handles Cmd_Print.Click
        PrintRTFWithMargins(RichTextBox1, 1, 1, 1, 1)
    End Sub

    ' VB6: cmbKaalShudhiMain_Click
    Private Sub cmbKaalShudhiMain_Click() Handles cmbKaalShudhiMain.SelectionChangeCommitted
        cmbKaalShudhiSub.Items.Clear()
        For Z = 1 To 20
            Select Case cmbKaalShudhiMain.Text
                Case "Suksam5Ang"
                    If Z > 4 Then Exit For
                    Txt = CStr(Choose(Z, "Suksam_Tithi_Karna", "Suksam_Vara", "Suksam_Nakshatra", "Suksam_Yoga"))
                Case "Vara_Vibhajan"
                    If Z > 12 Then Exit For
                    Txt = CStr(Choose(Z, "Chatur_Ghatika_Muhurata", "Morning_Evening_Sandhya", "Astha_Prahras", "Sangav_Adi_5Bhag", "Muhurat30_Ahoratra", "Abhijit_Muhurata", "Kulika_Adi_UpGrahas", "Vela16inVara", "Vaar_Vela", "Yaama_Ardha", "Panch_Bhoot_Uday", "Rahu_Kala"))
                Case "Kaal_Shudhi"
                    If Z > 11 Then Exit For
                    Txt = CStr(Choose(Z, "Introductory_4KaalShudhi", "Samvatsra_Shudhi", "Ayan_Shudhi", "Saur_Maas_Shudhi", "Chandra_Maas_Shudhi", "Paksha_Shudhi", "Tithi_Shudhi", "Vaar_Shudhi", "AnandAdi27Yog", "Tithi_Shudhi", "Nakshatra_Shudhi", "Yoga_Shudhi", "Karna_Shudhi", "Taara_Shudhi"))
                Case "Vivah_Muhurta_10Dosh_Vichar"
                    If Z > 10 Then Exit For
                    Txt = CStr(Choose(Z, "Introductory_4Vivah", "Lata_Dosha", "Paata_Dosha", "Yuti_Dosha", "Vedha_Dosha", "Jaamitra_Dosha", "Baana_Dosha", "Ekargal_Dosha", "Upgraha_Dosha", "Kranti_Samya_Dosha", "Dagdha_Tithi_Dosha"))
                Case "Yatra_Muhurta_Vichar_Todayz"
                    If Z > 28 Then Exit For
                    Txt = CStr(Choose(Z, "Introductory_4Yatra", "Chandra_Rashi_4Yatra", "Ayana_Shudhi_4Yatra", "Shukra_Sammukh_etc_4Yatra", "Pathi_Rahu_4Yatra", "Gorakh_4Yatra", "Yudha_4Yatra", "Sarva_Ank_Yoga_4Yatra", "Aadal_Bhrama_Dosha_4Yatra", "Haiber_Yoga_4Yatra", "Ghabad_4Yatra", "Nakshatrik_Pind_4Yatra", "Chandra_12_Avasthas_4Yatra", "Janma_Gochar_Rashis_4Yatra", "Nakshatras_N_Southward_4Yatra", "Chandra_Vasa_4Yatra", "Yaama_Ardh_Aatmak_Rahu_4Yatra", "Muhurta_Aatmak_Rahu_4Yatra", "Chandra_Ghaat_Dosha_4Yatra", "Nakshatra_Charna_Ghaat_4Yatra", "Ghaat_Varadi_4Yatra", "Gaja_Chakra_4Yatra", "Ashva_Chakra_4Yatra", "Surya_Kaalanal_Chakra_4Yatra", "Chandra_Kaalanal_Chakra_4Yatra", "Laalatik_Yoga", "Yoga_Adhiyoga_YogaAdhiyoga", "Vakri_Graha_wise_Ashubh_Vara_4Yatra"))
                Case "Misc_Muhurta_Yogas"
                    If Z > 4 Then Exit For
                    Txt = CStr(Choose(Z, "Sapta_Shalaka_Vedh_Shudhi", "Kartari_Yoga", "Dash_Yoga_Dosha", "Agani_Vasa_and_Home_Ahuti_Shudhi", "Kooram_Vasa_Shudhi", "Kalash_Chakra_Shudhi"))
                Case "Muhurta_Lagna_and_Kundli_Shudhi"
                    If Z > 12 Then Exit For
                    Txt = CStr(Choose(Z, "Lagnaz_Last_Navamsha", "Badhir_Kanadi_Rashi_Shudhi", "Dvadasa_Rashi_Shudhi", "Electional_Kundli_Shudhi", "Lagna_and_Chandra_Kartari_Dosha", "Chandra_in_Lagna_Kundli_Shudhi", "Chandra_in_6_8_12_House", "Chandra_Joining_Krura_Graha", "Krura_Graha_in_Lagna", "", "", ""))
                Case "Max_Report"
                    If Z > 1 Then Exit For
            End Select
            cmbKaalShudhiSub.Items.Add(Txt)
        Next
        cmbKaalShudhiSub.Text = cmbKaalShudhiMain.Text
    End Sub

    ' VB6: cmd_Kaal_Shudhi_Click
    Private Sub cmd_Kaal_Shudhi_Click() Handles cmd_Kaal_Shudhi.Click
        TodayzKaalShudhiMain(cmbKaalShudhiMain.Text, cmbKaalShudhiSub.Text)
    End Sub

    ' VB6: Cmd_Gochar_DataFile_Preparation_Click
    Private Sub Cmd_Gochar_DataFile_Preparation_Click() Handles Cmd_Gochar_DataFile_Preparation.Click
        Grah9_Rasi_Pravesh_Dt_DataFile_Creation(Txt_9PltFileFrom.Text, Txt_9PltFileTo.Text)
    End Sub

    ' VB6: Cmd_LongOfPlanets_Click
    Private Sub Cmd_LongOfPlanets_Click() Handles Cmd_LongOfPlanets.Click
        Create_YearlyDataFile_4_Longitudes_of_9Planets(Txt_YearForGrhSpst.Text)
    End Sub

    ' VB6: Cmd_Cancel_Click
    Private Sub Cmd_Cancel_Click() Handles Cmd_Cancel.Click
        Me.Close()
    End Sub

    ' VB6: Txt_DtFromOnMuhurat_LostFocus
    Private Sub Txt_DtFromOnMuhurat_LostFocus() Handles Txt_DtFromOnMuhurat.Leave
        sX = Txt_DtFromOnMuhurat.Text
        If Mid(sX, 3, 1) = "-" Or Mid(sX, 6, 1) = "-" Then
            sX = Replace(sX, "-", ".", 1, 2)
        ElseIf Mid(sX, 3, 1) = "/" Or Mid(sX, 6, 1) = "/" Then
            sX = Replace(sX, "/", ".", 1, 2)
        End If
        Txt = Chk_Validity_Dt(sX)
        If Txt <> "" Then Txt_DtFromOnMuhurat.Focus()
    End Sub

    ' VB6: Form_Load
    Private Sub Form_Load() Handles Me.Load
        modTheme.ApplyTheme(Me)
        Txt_DtFromOnMuhurat.Text = Format(Today, "dd.MM.yyyy")
        FillPlacesInCombo("Muhurat")
        For Z = 1 To 8
            Txt = CStr(Choose(Z, "Suksam5Ang", "Vara_Vibhajan", "Kaal_Shudhi", "Vivah_Muhurta_10Dosh_Vichar", "Yatra_Muhurta_Vichar_Todayz", "Misc_Muhurta_Yogas", "Muhurta_Lagna_and_Kundli_Vichar", "Max_Report"))
            cmbKaalShudhiMain.Items.Add(Txt)
        Next
        ArrangeUi()
    End Sub

    Private Sub ArrangeUi()
        Dim stack = PageShell.Mount(Me, "Muhurat", "Kaal shudhi, dosha and marriage dates.")
        Dim split = PageShell.Split(stack)
        Dim left = split.Controls("PageLeft")
        Dim right = split.Controls("PageRight")
        Dim kind = PageShell.CardGrid("MUHURAT TYPE")
        Fra_Muhurat.Text = ""
        Dim y = 8
        For Each radioName As String In New String() {"Opt_Pusya", "Opt_Abhijit", "Opt_ChaturGhatika", "Opt_General", "Opt_Det_Marriage_Muhurat", "OptRahuKaal", "Opt_GrihArambh", "Opt_NewGrihParvesha", "Opt_OldGrihParvesha", "Opt_Shop"}
            Dim found = Fra_Muhurat.Controls.Find(radioName, False)
            If found.Length = 0 Then Continue For
            found(0).SetBounds(8, y, 360, 26)
            y += 30
        Next
        Fra_Muhurat.Height = y + 8
        PageShell.Span(kind, Fra_Muhurat)
        PageShell.AddCard(left, kind)
        Dim whenCard = PageShell.CardGrid("")
        Label1.Text = "Search from date"
        Lbl_TimeForMuhurat.Text = "Time"
        chkSunRiseTimeMuh.Text = "Sunrise time muhurat"
        Txt_DtFromOnMuhurat.Width = 150
        PageShell.Beside(whenCard, Label1, Txt_DtFromOnMuhurat)
        Txt_TimeForMuhurat.Width = 90
        PageShell.Beside(whenCard, Lbl_TimeForMuhurat, Txt_TimeForMuhurat, chkSunRiseTimeMuh)
        Cmb_Place.Width = 320
        Cmb_Place.Height = 120
        PageShell.Beside(whenCard, Lbl_Place, Cmb_Place)
        Dim tools As New FlowLayoutPanel() With {.AutoSize = True, .WrapContents = False, .BackColor = Theme.Surface}
        tools.Controls.Add(cmd_Kaal_Shudhi)
        tools.Controls.Add(Cmd_Gochar_DataFile_Preparation)
        PageShell.Span(whenCard, tools)
        PageShell.AddCard(right, whenCard)
        Dim files = PageShell.CardGrid("Files")
        PageShell.Span(files, Txt_9PltFileFrom)
        PageShell.Span(files, Txt_9PltFileTo)
        PageShell.Span(files, Txt_YearForGrhSpst)
        PageShell.Span(files, Cmd_LongOfPlanets)
        PageShell.AddCard(stack, files)
        Dim result = PageShell.CardGrid("Result")
        PageShell.Reading(result, RichTextBox1)
        PageShell.AddCard(stack, result)
        Cmd_OK.Text = "Get Muhurat"
        cmd_Kaal_Shudhi.Text = "Kaal Shudhi"
        Cmd_Print.Text = "Print"
        Cmd_Gochar_DataFile_Preparation.Text = "Gochar data file"
        Cmd_LongOfPlanets.Text = "Planet longitudes"
        Cmd_Cancel.Text = "Exit"
        PageShell.PaintSecondary(cmd_Kaal_Shudhi)
        PageShell.PaintSecondary(Cmd_Gochar_DataFile_Preparation)
        PageShell.Buttons(Me, Cmd_OK, New Button() {Cmd_Print, Cmd_Cancel}, True)
        PageShell.StyleChoices(Me)
        Me.CancelButton = Cmd_Cancel
    End Sub
End Class
