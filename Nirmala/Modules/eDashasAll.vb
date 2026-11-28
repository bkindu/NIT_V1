' VB6: eDashasAll. Vimshottari and the other dasha tables.

Public Module eDashasAll
    Private Q As Integer, T As Integer, Z As Integer, iMDasa As Integer, iADasa As Integer, iLoopPD As Integer
    Private sX As String, sY As String, sZ As String
    Private sDashaName As String
    Private sDasaDt As String, saDasaDt(9, 9) As String
    Private sDasaDt_Prev As String, sDasaString As String, sDases_AntrDases As String
    Private dRDASN As Double
    Private iBirthDashaLord As Integer, iDasaYear(18) As Integer
    Private dBirthDashaFraction As Double, dBirthDasaBhogya As Double, dDASN As Double
    Private sDashaLord(18) As String, sDashaLordBrf(18) As String
    Private dJDinYrsWithFrac As Double, dBhogyaDasaFraction As Double, dJD As Double
    Private iYear As Integer, iMonth As Integer, iDay As Integer
    Private DNA As Integer, iTotalDashas As Integer, iDashaTotalYrs As Integer, iDasa_Lord As Integer

    ' VB6: DashasCalcAndPrinting
    Public Sub DashasCalcAndPrinting()
        Dim sAgeDsa(9) As String
        Dim i3DsaGrp As Integer
        Dim iDasaVarsh As Integer
        Dim iEr As Integer, iEc As Integer

        dNakshatarDecimal = 3 / 40 * FNR(dPlt(3), 120)
        iBirthDashaLord = FNTGR(dNakshatarDecimal)
        dBhogyaDasaFraction = -dNakshatarDecimal + FNTGR(dNakshatarDecimal)

        iSp = 10
        For Z = 1 To 18
            iDasaYear(Z) = CInt(Choose(Z, 7, 20, 6, 10, 7, 18, 16, 19, 17, 7, 20, 6, 10, 7, 18, 16, 19, 17))
            sDashaLord(Z) = Left(CStr(Choose(Z, "Ketu", "Sukra", "Surya", "Chandra",
                "Mangla", "Rahu", "Guru", "Sani", "Budha", "Ketu", "Sukra",
                "Surya", "Chandra", "Mangla", "Rahu", "Guru", "Sani", "Budha")) & "       ", 7)
            sDashaLordBrf(Z) = CStr(Choose(Z, "Ket", "Suk", "Sur", "Chn",
                "Mng", "Rah", "Gur", "San", "Bud", "Ket", "Suk",
                "Sur", "Chn", "Mng", "Rah", "Gur", "San", "Bud"))
        Next

        dJDinYrsWithFrac = dJDF / 365.242194
        dDASN = dJDinYrsWithFrac + dBhogyaDasaFraction * iDasaYear(iBirthDashaLord + 1)
        dRDASN = dDASN

        Select Case iBirthDashaLord
            Case 0 : iDasaVarsh = 7
            Case 1 : iDasaVarsh = 20
            Case 2 : iDasaVarsh = 6
            Case 3 : iDasaVarsh = 10
            Case 4 : iDasaVarsh = 7
            Case 5 : iDasaVarsh = 18
            Case 6 : iDasaVarsh = 16
            Case 7 : iDasaVarsh = 19
            Case 8 : iDasaVarsh = 17
            Case 9 : iDasaVarsh = 7
        End Select

        dBirthDasaBhogya = (1 - FNFR(dNakshatarDecimal)) * iDasaVarsh
        iYear = Int(dBirthDasaBhogya)
        dX = FNFR(dBirthDasaBhogya) * 12
        iDay = Int(FNFR(dX) * 30 + 0.5)
        iMonth = Int(dX)

        sDasaDt_Prev = ""
        For iEr = 0 To 9
            For iEc = 0 To 9
                saDasaDt(iEr, iEc) = ""
                sDashaString(iEr, iEc) = ""
            Next
        Next

        For iMDasa = 1 To 9
            For iADasa = 1 To 9
                Q = iMDasa + iBirthDashaLord
                T = iADasa + Q - 1
                If T > 9 Then T = T - 9
                dDASN = dDASN + iDasaYear(Q) * iDasaYear(T) / 120
                sDasaDt = JD2DT(dDASN * 365.242194)
                If dDASN >= dJDinYrsWithFrac Then
                    sDashaString(iMDasa, iADasa) = sDashaLord(T) & " " & sDasaDt
                    saDasaDt(iMDasa, iADasa) = sDashaLord(T) & " " & sDasaDt
                    sDashaString(iMDasa, iADasa) = sDasaDt_Prev & " to " & sDasaDt &
                        " (" & Trim(sDashaLord(Q)) & " - " & Trim(sDashaLord(T)) & ")"
                    sDasaDt_Prev = sDasaDt
                End If
            Next
        Next

        If Q > 9 Then Q = Q - 9

        iSp = 3
        PrintTopMargin6Rows()
        PrintTxtCentered50(sCompanyName)
        tt("")
        PrintTxtCentered50("VIMSHOTTARI DASHA TABLE")
        PrintTxtCentered50("----------------------")
        tt("")
        tt(Space(iSp) & "Mahadasa balance at birth : " & sDashaLord(iBirthDashaLord + 1) & ":- " & iYear & " year " & iMonth & " month " & iDay & " days")
        tt("")
        tt(Space(iSp) & "Dates given below show ending moments of Dasa in AD Era.")
        tt("")

        sX = "y" & CStr(iMonth) & "m" & CStr(iDay) & "d)"
        sAgeDsa(1) = "(Upto age " & CStr(iYear) & sX
        For iX = 2 To 9
            iYear = iYear + iDasaYear(Q + iX)
            sAgeDsa(iX) = "(Upto age " & CStr(iYear) & sX
        Next

        For i3DsaGrp = 1 To 9 Step 3
            tt(Space(iSp) & Ql(StrDup(28, "-"), 31) & Ql(StrDup(28, "-"), 31) & Ql(StrDup(28, "-"), 31))
            iX = Q + i3DsaGrp
            tt(Space(iSp) & Ql("Maha Dasa of " & Trim(sDashaLord(iX)) & " (" & iDasaYear(iX) & "y)", 31) &
                Ql("Maha Dasa of " & Trim(sDashaLord(iX + 1)) & " (" & iDasaYear(iX + 1) & "y)", 31) &
                Ql("Maha Dasa of " & Trim(sDashaLord(iX + 2)) & " (" & iDasaYear(iX + 2) & "y)", 31))
            sX = Mid(sDashaString(i3DsaGrp - 1, 9), 15, 10)
            If sX = "" Then sX = sBirthDt
            tt(Space(iSp) & Ql(sX & " to " & Mid(sDashaString(i3DsaGrp, 9), 15, 10), 31) &
                Ql(Mid(sDashaString(i3DsaGrp, 9), 15, 10) & " to " & Mid(sDashaString(i3DsaGrp + 1, 9), 15, 10), 31) &
                Ql(Mid(sDashaString(i3DsaGrp + 1, 9), 15, 10) & " to " & Mid(sDashaString(i3DsaGrp + 2, 9), 15, 10), 31))
            tt(Space(iSp) & Ql(sAgeDsa(i3DsaGrp), 31) & Ql(sAgeDsa(i3DsaGrp + 1), 31) & Ql(sAgeDsa(i3DsaGrp + 2), 31))
            tt("")
            tt(Space(iSp) & Ql("Antar   Beginning  Enging", 31) & Ql("Antar   Beginning  Enging", 31) & Ql("Antar   Beginning  Enging", 31))
            tt(Space(iSp) & Ql(StrDup(29, "-"), 30) & Ql(StrDup(29, "-"), 30) & Ql(StrDup(29, "-"), 30))

            For Y = 1 To 9
                Txt = sDashaString(i3DsaGrp, Y)
                Txt1 = sDashaString(i3DsaGrp + 1, Y)
                Txt2 = sDashaString(i3DsaGrp + 2, Y)
                If Txt = "" Then
                    Txt = Space(10) & "***********" & Space(10)
                ElseIf Left(Txt, 4) = " to " Then
                    Txt = sBirthDt & Txt
                End If
                Txt = Replace(Txt, " to ", "-")
                Txt1 = Replace(Txt1, " to ", "-")
                Txt2 = Replace(Txt2, " to ", "-")
                sX = Left(Mid(Txt, 24), 3) & "-" & Left(Mid(Txt, InStr(Txt, " - ") + 3), 3) & " " & Left(Txt, 21)
                sY = Left(Mid(Txt1, 24), 3) & "-" & Left(Mid(Txt1, InStr(Txt1, " - ") + 3), 3) & " " & Left(Txt1, 21)
                sZ = Left(Mid(Txt2, 24), 3) & "-" & Left(Mid(Txt2, InStr(Txt2, " - ") + 3), 3) & " " & Left(Txt2, 21)
                tt(Space(iSp) & sX & "| " & sY & "| " & sZ)
            Next
            tt("")
            tt("")
        Next

        tt(Space(iSp) & Ql(StrDup(28, "-"), 31) & Ql(StrDup(28, "-"), 31) & Ql(StrDup(28, "-"), 31))
        Print_NewPage()
        iSp = 10
        PartyantarDasha()
    End Sub

    ' VB6: PartyantarDasha
    Private Sub PartyantarDasha()
        Dim iAntrDasaCount As Integer, Page As Integer

        dJD = DT2JD(Now)
        dJDinYrsWithFrac = dJD / 365.242194
        PrintTopMargin6Rows()
        PrintTxtCentered50("ENDING DATES OF VARIOUS PARTYANTAR  DASAs  OF  VIMSHOTARI")
        PrintTxtCentered50("---------------------------------------------------------")
        tt("")

        dDASN = dRDASN
        bNow = False
        For iMDasa = 1 To 9
            For iADasa = 1 To 9
                For iLoopPD = 1 To 9
                    Q = iMDasa + iBirthDashaLord
                    T = iADasa + Q - 1
                    Z = iLoopPD + T - 1
                    If Q > 9 Then Q = Q - 9
                    If T > 9 Then T = T - 9
                    Do While Z > 9
                        Z = Z - 9
                    Loop
                    dDASN = dDASN + iDasaYear(Q) * iDasaYear(T) * iDasaYear(Z) / 14400
                    sDasaDt = JD2DT(dDASN * 365.242194)
                    If dDASN <= dJDinYrsWithFrac Then GoTo Bef_end_Inr_lup_Pratyntr
                    If iLoopPD = 1 Then
                        tt("")
                        tt(Space(10) & "Partyantars in " & Trim(sDashaLord(Q)) & " Mahadasa " & Trim(sDashaLordBrf(T)) & " Antardasa")
                    End If
                    Txt = Txt & sDashaLord(Z) & Space(3) & sDasaDt & Space(7)
Bef_end_Inr_lup_Pratyntr:
                Next
                If dDASN <= dJDinYrsWithFrac Then Txt = ""
                If Txt <> "" Then
                    tt(Space(11) & Trim(Left(Txt, 78)))
                    tt(Space(11) & Trim(Mid(Txt, 79, 78)))
                    tt(Space(11) & Trim(Mid(Txt, 158, 80)))
                    tt("")
                    iAntrDasaCount = iAntrDasaCount + 1
                    If iAntrDasaCount Mod 11 = 0 Then
                        Page = Page + 1
                        If Page = Pages_Reqd Then Print_NewPage() : bNow = True : GoTo End_Prt
                        Print_NewPage()
                        PrintTopMargin6Rows()
                    End If
                End If
                Txt = ""
            Next
            If iMDasa >= 9 Then iMDasa = iMDasa - 9 : If iMDasa = 0 Then iMDasa = 1
        Next
End_Prt:
        If bNow = False Then
            Print_NewPage()
        End If
        If sChoice = "DETAILED" Then
            Ashtottari78DashasKritikaadiAardraadiDasha()
            YoginiDasha()
            Shodshottari106Dasha()
            Panchottari105Dasha()
            Shatabadika100Dasha()
            Chaturshityabadika84Dasha()
            Davisapatika72Dasha()
            Sashathihayani36Dasha()
            SandhyaDasha()
            PachakDasha()
        Else
            Exit Sub
        End If
    End Sub

    ' VB6: VimshottariDasha
    Private Sub VimshottariDasha()
        iTotalDashas = 9 : iDashaTotalYrs = 120 : sDashaName = "VIMSHOTTARI"
        dBirthDashaFraction = iTotalDashas * FNFR((3 / 40 * dPlt(3) + DNA) / iTotalDashas + 100)
        iBirthDashaLord = FNTGR(dBirthDashaFraction) + 1
        PrintingOfDashas()
    End Sub

    ' VB6: Ashtottari78DashasKritikaadiAardraadiDasha
    Private Sub Ashtottari78DashasKritikaadiAardraadiDasha()
        Dim dNak As Double
        sDashaName = "KRITTIKADI_ASHTOTTARI"
        dNak = 3 / 40 * dPlt(3) + 1
        dNak = 27 * FNFR((dNak - 3) / 27 + 100)
        If dNak <= 3 Then
            iBirthDashaLord = 1
            dBhogyaDasaFraction = dNak / 3
        ElseIf dNak <= 7 Then
            iBirthDashaLord = 2
            dBhogyaDasaFraction = (dNak - 3) / 4
        ElseIf dNak <= 10 Then
            iBirthDashaLord = 3
            dBhogyaDasaFraction = (dNak - 7) / 3
        ElseIf dNak <= 14 Then
            iBirthDashaLord = 4
            dBhogyaDasaFraction = (dNak - 10) / 4
        ElseIf dNak <= 17 Then
            iBirthDashaLord = 5
            dBhogyaDasaFraction = (dNak - 14) / 3
        ElseIf dNak <= 20 Then
            iBirthDashaLord = 6
            dBhogyaDasaFraction = (dNak - 17) / 3
        ElseIf dNak <= 23 Then
            iBirthDashaLord = 7
            dBhogyaDasaFraction = (dNak - 20) / 3
        ElseIf dNak <= 27 Then
            iBirthDashaLord = 8
            dBhogyaDasaFraction = (dNak - 23) / 4
        End If
        DashaCommon78()
        DashaCommon78_2ndProcedure()

        sDashaName = "ARDRADI_ASHTOTTARI"
        dNak = 27 * FNFR((dNak - 6) / 27 + 100)
        If dNak <= 4 Then
            iBirthDashaLord = 1
            dBhogyaDasaFraction = dNak / 4
        ElseIf dNak <= 7 Then
            iBirthDashaLord = 2
            dBhogyaDasaFraction = (dNak - 4) / 3
        ElseIf dNak <= 11 Then
            iBirthDashaLord = 3
            dBhogyaDasaFraction = (dNak - 7) / 4
        ElseIf dNak <= 14 Then
            iBirthDashaLord = 4
            dBhogyaDasaFraction = (dNak - 11) / 3
        ElseIf dNak <= 17 Then
            iBirthDashaLord = 5
            dBhogyaDasaFraction = (dNak - 14) / 3
        ElseIf dNak <= 20 Then
            iBirthDashaLord = 6
            dBhogyaDasaFraction = (dNak - 17) / 3
        ElseIf dNak <= 23 Then
            iBirthDashaLord = 7
            dBhogyaDasaFraction = (dNak - 20) / 4
        ElseIf dNak <= 27 Then
            iBirthDashaLord = 8
            dBhogyaDasaFraction = (dNak - 23) / 3
        End If
        DashaCommon78()
        DashaCommon78_2ndProcedure()
        Print_NewPage()
    End Sub

    ' VB6: DashaCommon78_2ndProcedure
    Private Sub DashaCommon78_2ndProcedure()
        If sDashaName = "KRITTIKADI_ASHTOTTARI" Then
            PrintTopMargin6Rows()
            PrintTxtCentered50("ASTOTTARI (KRITIKADI) DASHA OF PLANETS")
        Else
            PrintTxtCentered50("ASTOTTARI (ARDRADI) DASHA OF PLANETS")
        End If
        PrintTxtCentered50("DASHA BALANCE AT BIRTH " & sDashaLord(iBirthDashaLord) & ":- " & iYear & "-" & iMonth & "-" & iDay)
        Txt = ""
        dDASN = dRDASN
        For iMDasa = 1 To 8
            For iADasa = 1 To 8
                If (iMDasa = 1) And (iADasa = 1) Then
                    sDasaString = sBirthDt
                End If
                Q = iMDasa + iBirthDashaLord - 1
                T = iADasa + Q - 1
                If T > 8 Then T = T - 8
                dDASN = dDASN + iDasaYear(Q) * iDasaYear(T) / 108
                sDasaDt = JD2DT(dDASN * 365.242194)
                sDases_AntrDases = sDashaLord(Q) & "-" & sDashaLord(T)
                If dDASN >= dJDinYrsWithFrac Then
                    Txt = Txt & sDases_AntrDases & ":" & sDasaDt & ","
                End If
            Next
            If Txt <> "" Then
                tt(Space(7) & Trim(Left(Txt, 76)))
                tt(Space(7) & Trim(Mid(Txt, 77)))
                tt("")
            End If
            Txt = ""
            If iMDasa = 8 Then Exit For
            ' Heading names the NEXT mahadasa (same array as row lords — not a stale Brf).
            tt(Space(4) & "Antardasas in Mahadasa of " & NextMahadasaName(Q + 1, 8))
        Next
        If sDashaName = "KRITTIKADI_ASHTOTTARI" Then
            tt(StrDup(80, "-"))
        End If
    End Sub

    ' VB6: DashaCommon78
    Private Sub DashaCommon78()
        dJDinYrsWithFrac = dJDF / 365.242194
        iTotalDashas = 8
        iDashaTotalYrs = 108
        For Z = 1 To 16
            iDasaYear(Z) = CInt(Choose(Z, 6, 15, 8, 17, 10, 19, 12, 21, 6, 15, 8, 17, 10, 19, 12, 21))
            ' Unique short lords — keep Sur=Sun only; sync Brf so headings cannot drift to another system.
            sDashaLord(Z) = CStr(Choose(Z, "Sur", "Chn", "Mgl", "Bud",
                "San", "Gur", "Rah", "Suk", "Sur", "Chn", "Mgl", "Bud",
                "San", "Gur", "Rah", "Suk"))
            sDashaLordBrf(Z) = sDashaLord(Z)
        Next
        dDASN = dJDinYrsWithFrac - dBhogyaDasaFraction * iDasaYear(iBirthDashaLord)
        dRDASN = dDASN
        dBirthDasaBhogya = (iDasaYear(iBirthDashaLord) - dBhogyaDasaFraction * iDasaYear(iBirthDashaLord))
        iYear = Int(dBirthDasaBhogya)
        iMonth = FNFR(dBirthDasaBhogya) * 12
        iDay = Int(FNFR(iMonth) * 30 + 0.5)
        iMonth = Int(iMonth) : If iDay = 30 Then iDay = 0 : iMonth = iMonth + 1
        If iMonth = 12 Then iMonth = 0 : iYear = iYear + 1
        If iDay = 30 Then
            iDay = 0
            iMonth = iMonth + 1
        End If
    End Sub

    ' VB6: YoginiDasha
    Private Sub YoginiDasha()
        DNA = -5
        iTotalDashas = 8
        iDashaTotalYrs = 36
        sDashaName = "YOGINI"
        dBirthDashaFraction = iTotalDashas * FNFR((3 / 40 * dPlt(3) + DNA) / iTotalDashas + 100)
        iBirthDashaLord = FNTGR(dBirthDashaFraction) + 1
        For Z = 1 To 16
            iDasaYear(Z) = CInt(Choose(Z, 1, 2, 3, 4, 5, 6, 7, 8, 1, 2, 3, 4, 5, 6, 7, 8))
            sDashaLord(Z) = CStr(Choose(Z, "Mgl", "Png", "Dny", "Brm",
                "Bdr", "Ulk", "Sid", "Snk", "Mgl", "Png", "Dny", "Brm",
                "Bdr", "Ulk", "Sid", "Snk"))
            sDashaLordBrf(Z) = sDashaLord(Z)
        Next
        PrintingOfDashas()
    End Sub

    ' VB6: Shodshottari106Dasha (legacy year total 106; JHora Shodashottari is often 116 —
    ' keep 106 to match Indu / existing printed dates unless owner changes it).
    Private Sub Shodshottari106Dasha()
        DNA = -7
        iTotalDashas = 8
        iDashaTotalYrs = 106
        sDashaName = "SODSHOTTARI"
        dBirthDashaFraction = iTotalDashas * FNFR((3 / 40 * dPlt(3) + DNA) / iTotalDashas + 100)
        iBirthDashaLord = FNTGR(dBirthDashaFraction) + 1
        For Z = 1 To 16
            iDasaYear(Z) = CInt(Choose(Z, 11, 12, 13, 14, 15, 16, 17, 18, 11, 12, 13, 14, 15, 16, 17, 18))
            ' Must fill Lord (rows + balance), not only Brf — VB6 left Yogini names in Lord.
            sDashaLord(Z) = CStr(Choose(Z, "Sur", "Mng", "Gur", "San",
                "Ket", "Cnd", "Bud", "Suk", "Sur", "Mng", "Gur", "San",
                "Ket", "Cnd", "Bud", "Suk"))
            sDashaLordBrf(Z) = sDashaLord(Z)
        Next
        PrintingOfDashas()
    End Sub

    ' VB6: Panchottari105Dasha
    Private Sub Panchottari105Dasha()
        DNA = -15
        iTotalDashas = 7
        iDashaTotalYrs = 105
        sDashaName = "PANCHOTTARI"
        dBirthDashaFraction = iTotalDashas * FNFR((3 / 40 * dPlt(3) + DNA) / iTotalDashas + 100)
        iBirthDashaLord = FNTGR(dBirthDashaFraction) + 1
        For Z = 1 To 14
            iDasaYear(Z) = CInt(Choose(Z, 12, 13, 14, 15, 16, 17, 18, 12, 13, 14, 15, 16, 17, 18))
            sDashaLordBrf(Z) = CStr(Choose(Z, "Sur", "Bud", "San", "Mgl", "Suk",
                "Cnd", "Gur", "Sur", "Bud", "San", "Mgl", "Suk", "Cnd", "Gur"))
            sDashaLord(Z) = sDashaLordBrf(Z)
        Next
        PrintingOfDashas()
    End Sub

    ' VB6: Shatabadika100Dasha
    Private Sub Shatabadika100Dasha()
        DNA = 1
        iTotalDashas = 7
        iDashaTotalYrs = 100
        sDashaName = "SHATABADIKA"
        dBirthDashaFraction = iTotalDashas * FNFR((3 / 40 * dPlt(3) + DNA) / iTotalDashas + 100)
        iBirthDashaLord = FNTGR(dBirthDashaFraction) + 1
        For Z = 1 To 14
            iDasaYear(Z) = CInt(Choose(Z, 5, 5, 10, 10, 20, 20, 30, 5, 5, 10, 10, 20, 20, 30))
            sDashaLord(Z) = CStr(Choose(Z, "Sur", "Chn", "Suk", "Bud", "Gur",
                "Mgl", "San", "Sur", "Chn", "Suk", "Bud", "Gur", "Mgl", "San"))
            sDashaLordBrf(Z) = sDashaLord(Z)
        Next
        PrintingOfDashas()
    End Sub

    ' VB6: Chaturshityabadika84Dasha
    Private Sub Chaturshityabadika84Dasha()
        sDashaName = "CHATURSHITYABADIKA"
        DNA = -14
        iTotalDashas = 7
        iDashaTotalYrs = 84
        sDashaName = "CHATURSHITYABDIKA"
        dBirthDashaFraction = iTotalDashas * FNFR((3 / 40 * dPlt(3) + DNA) / iTotalDashas + 100)
        iBirthDashaLord = FNTGR(dBirthDashaFraction) + 1
        For Z = 1 To 14
            iDasaYear(Z) = 12
            sDashaLordBrf(Z) = CStr(Choose(Z, "Sur", "Chn", "Mgl", "Bud", "Gur",
                "Suk", "San", "Sur", "Chn", "Mgl", "Bud", "Gur",
                "Suk", "San"))
            sDashaLord(Z) = sDashaLordBrf(Z)
        Next
        PrintingOfDashas()
    End Sub

    ' VB6: Davisapatika72Dasha
    Private Sub Davisapatika72Dasha()
        DNA = -18
        iTotalDashas = 8
        iDashaTotalYrs = 72
        sDashaName = "DAVISAPATIKA"
        dBirthDashaFraction = iTotalDashas * FNFR((3 / 40 * dPlt(3) + DNA) / iTotalDashas + 100)
        iBirthDashaLord = FNTGR(dBirthDashaFraction) + 1
        For Z = 1 To 16
            iDasaYear(Z) = 9
            sDashaLordBrf(Z) = CStr(Choose(Z, "Sur", "Chn", "Suk", "Bud", "Gur",
                "Mgl", "San", "Rah", "Sur", "Chn", "Suk", "Bud", "Gur",
                "Mgl", "San", "Rah"))
            sDashaLord(Z) = sDashaLordBrf(Z)
        Next
        PrintingOfDashas()
    End Sub

    ' VB6: Sashathihayani36Dasha
    Private Sub Sashathihayani36Dasha()
        DNA = -26
        iTotalDashas = 8
        iDashaTotalYrs = 36
        sDashaName = "SASHATHIHAYANI"
        dBirthDashaFraction = iTotalDashas * FNFR((3 / 40 * dPlt(3) + DNA) / iTotalDashas + 100)
        iBirthDashaLord = FNTGR(dBirthDashaFraction) + 1
        For Z = 1 To 16
            iDasaYear(Z) = CInt(Choose(Z, 10, 10, 10, 6, 6, 6, 6, 6, 10, 10, 10, 6, 6, 6, 6, 6))
            sDashaLordBrf(Z) = CStr(Choose(Z, "Sur", "Chn", "Mgl", "Bud", "Gur",
                "Suk", "San", "Rah", "Sur", "Chn", "Mgl", "Bud", "Gur",
                "Suk", "San", "Rah"))
            sDashaLord(Z) = sDashaLordBrf(Z)
        Next
        PrintingOfDashas()
    End Sub

    ' VB6: SandhyaDasha
    Private Sub SandhyaDasha()
        Dim iLord As Integer
        iDasa_Lord = FNTGR(dPltS(1)) + 1
        dDASN = dJDF / 365.242194
        iYear = DateAndTime.Year(dtBirth)
        If iDasa_Lord = 1 Or iDasa_Lord = 8 Then
            iLord = 3
        ElseIf iDasa_Lord = 2 Or iDasa_Lord = 7 Then
            iLord = 6
        ElseIf iDasa_Lord = 3 Or iDasa_Lord = 6 Then
            iLord = 4
        ElseIf iDasa_Lord = 4 Then
            iLord = 2
        ElseIf iDasa_Lord = 5 Then
            iLord = 1
        ElseIf iDasa_Lord = 10 Or iDasa_Lord = 11 Then
            iLord = 7
        ElseIf iDasa_Lord = 9 Or iDasa_Lord = 12 Then
            iLord = 5
        End If
        For Z = 1 To 18
            sDashaLord(Z) = Left(Choose(Z, "Surya", "Chandra", "Mangla", "Budha", "Guru",
                "Shukra", "Shani", "Rahu", "Ketu", "Surya", "Chandra", "Mangla", "Budha", "Guru",
                "Shukra", "Shani", "Rahu", "Ketu") & "'s" & Space(10), 10)
        Next
        tt("") : tt("")
        PrintTxtCentered50("SANDHYA DASHA")
        tt("")
        iLord = iLord - 1
        iX = 0
        For Z = 1 To 9
            iLord = iLord + 1
            If iLord > 9 Then iLord = iLord - 9
            iYear = iYear + 10
            Txt = sDashaLord(Z) & " Sandhya Dasha  " & Left(sBirthDt, 2) & "-" & Mid(sBirthDt, 4, 2) & "-" & Trim(Str(iYear))
            PrintTxtCentered50(Txt)
            Txt = ""
        Next
        tt("") : tt("")
    End Sub

    ' VB6: PachakDasha
    Private Sub PachakDasha()
        sDashaName = "PACHAK"
        For Z = 1 To 12
            iDasaYear(Z) = CInt(Choose(Z, 697, 348, 348, 349, 232, 232,
                232, 232, 232, 232, 232, 233))
            sDashaLord(Z) = Left(CStr(Choose(Z, "First", "Second", "Third", "Fourth", "Fifth",
                "Sixth", "Seventh", "Eighth", "Ninth", "Tenth", "Eleventh", "Twelfth") & Space(10)), 10)
        Next
        PrintTxtCentered50("PACHAK DASHA")
        dX = 0
        For Z = 1 To 12
            dX = dX + iDasaYear(Z)
            dDASN = dX / 365.242194
            sDasaDt = JD2DT(dDASN * 365.242194)
            Txt = sDashaLord(Z) & " House " & Space(5) & sDasaDt
            PrintTxtCentered50(Txt)
            Txt = ""
        Next
        Print_NewPage()
    End Sub

    ' VB6: PrintingOfDashas
    Private Sub PrintingOfDashas()
        dBirthDasaBhogya = (1 - FNFR(dBirthDashaFraction)) * iDasaYear(iBirthDashaLord)
        iYear = Int(dBirthDasaBhogya)
        iMonth = FNFR(dBirthDasaBhogya) * 12
        iDay = Int(FNFR(iMonth) * 30 + 0.5)
        iMonth = Int(iMonth) : If iDay = 30 Then iDay = 0 : iMonth = iMonth + 1
        If iMonth = 12 Then iMonth = 0 : iYear = iYear + 1
        PrintTopMargin6Rows()
        PrintTxtCentered50(sDashaName & " DASHA OF PLANETS")
        PrintTxtCentered50("DASHA BALANCE AT BIRTH " & sDashaLord(iBirthDashaLord) & ":- " & iYear & "-" & iMonth & "-" & iDay)
        tt("")
        Txt = ""
        dJDinYrsWithFrac = dJDF / 365.242194
        dDASN = dJDinYrsWithFrac - FNFR(dBirthDashaFraction) * iDasaYear(iBirthDashaLord)
        For iMDasa = 1 To iTotalDashas
            For iADasa = 1 To iTotalDashas
                If (iMDasa = 1) And (iADasa = 1) Then sDasaString = sBirthDt
                Q = iMDasa + iBirthDashaLord - 1
                T = iADasa + Q - 1
                If T > iTotalDashas Then
                    T = T - iTotalDashas
                End If
                dDASN = dDASN + iDasaYear(Q) * iDasaYear(T) / iDashaTotalYrs
                sDasaDt = JD2DT(dDASN * 365.242194)
                sDases_AntrDases = sDashaLord(Q) & "-" & sDashaLord(T)
                If dDASN >= dJDinYrsWithFrac Then
                    Txt = Txt & sDases_AntrDases & ":" & sDasaDt & ","
                End If
            Next
            If Txt <> "" Then
                tt(Space(7) & Trim(Left(Txt, 76)))
                tt(Space(7) & Trim(Mid(Txt, 77)))
            End If
            Txt = ""
            If iMDasa = iTotalDashas Then Exit For
            tt(Space(4) & "Antardasas in Mahadasa of " & NextMahadasaName(Q + 1, iTotalDashas))
        Next
        If sDashaName = "SODSHOTTARI" Or sDashaName = "SHATABADIKA" Or sDashaName = "DAVISAPATIKA" Then
            Print_NewPage()
        End If
    End Sub

    ''' <summary>Prefer the system that filled sDashaLord; fall back to Brf. Avoids Vimshottari leftovers.</summary>
    Private Function NextMahadasaName(index As Integer, cycle As Integer) As String
        Dim i = index
        If cycle < 1 Then cycle = 8
        Do While i > cycle
            i -= cycle
        Loop
        If i < 1 Then i = 1
        Dim name = Trim(sDashaLord(i))
        If name = "" Then name = Trim(sDashaLordBrf(i))
        Return name
    End Function

    ' VB6: Age. Not called. True counts as -1.
    Private Function Age(ByVal Date1 As Date, ByVal Date2 As Date) As String
        Dim Y As Integer
        Dim M As Integer
        Dim D As Integer
        Dim Temp1 As Date
        Temp1 = DateSerial(DateAndTime.Year(Date2), DateAndTime.Month(Date1), DateAndTime.Day(Date1))
        Y = DateAndTime.Year(Date2) - DateAndTime.Year(Date1) + (Temp1 > Date2)
        M = DateAndTime.Month(Date2) - DateAndTime.Month(Date1) - (12 * (Temp1 > Date2))
        D = DateAndTime.Day(Date2) - DateAndTime.Day(Date1)
        If D < 0 Then
            M = M - 1
            D = DateAndTime.Day(DateSerial(DateAndTime.Year(Date2), DateAndTime.Month(Date2) + 1, 0)) + D + 1
        End If
        Age = Y & " years " & M & " months " & D & " days"
    End Function
End Module
