' VB6: bPlanetsLongAndKundli_Printing. Graha spashta and the birth chart page.

Public Module bPlanetsLongAndKundli_Printing
    ' VB6: PlanetsLongAndKundli_Printing_Janam_Patri
    Public Sub PlanetsLongAndKundli_Printing_Janam_Patri()
        Dim dtPrashan As Date
        Dim dPrashanTime As Double
        Dim sPrashanDt As String
        Dim sPrashanTime As String
        Dim entry = Application.OpenForms.OfType(Of aData_Entry)().FirstOrDefault()

        iSp = 15

        For Z = 1 To 10
            dNakshatarDecimal = 60 * dPlt(Z) / 800
            NakNumber(Z) = FNTGR(dNakshatarDecimal) + 1
            NakCharan(Z) = FNTGR(FNFR(dNakshatarDecimal) * 4) + 1
        Next

        For Z = 1 To 10
            iRasi(Z) = FNTGR(dPlt(Z) / 30) + 1
        Next

        Lag = iRasi(1) : Sun = iRasi(2) : Mon = iRasi(3) : Mar = iRasi(4) : Mer = iRasi(5)
        Jup = iRasi(6) : Ven = iRasi(7) : Sat = iRasi(8) : Rah = iRasi(9) : Ket = iRasi(10)

        Uchadi_Avasthas()

        If dPlt(2) > 120 And dPlt(2) < 140.0001 Then sUchhadi_Avstha(2) = "Mooltrikon"
        If dPlt(3) > 30 And dPlt(3) < 33.0001 Then sUchhadi_Avstha(3) = "Mooltrikon"
        If dPlt(4) > 0 And dPlt(4) < 12.0001 Then sUchhadi_Avstha(4) = "Mooltrikon"
        If dPlt(5) > 150 And dPlt(5) < 165.0001 Then sUchhadi_Avstha(5) = "Mooltrikon"
        If dPlt(6) > 240 And dPlt(6) < 250.0001 Then sUchhadi_Avstha(6) = "Mooltrikon"
        If dPlt(7) > 180 And dPlt(7) < 195.0001 Then sUchhadi_Avstha(7) = "Mooltrikon"
        If dPlt(8) > 300 And dPlt(8) < 320.0001 Then sUchhadi_Avstha(8) = "Mooltrikon"

        ' Motion / Uday-Asta labels: keep Sun/Moon Sadodya; nodes never combust.
        If String.IsNullOrEmpty(sVakMar(2)) Then sVakMar(2) = "Sighar"
        If String.IsNullOrEmpty(sVakMar(3)) Then sVakMar(3) = "Sighar"
        sVakMar(1) = "-"
        sVakMar(9) = "Vakri"
        sVakMar(10) = "Vakri"
        sUchhadi_Avstha(1) = "-" : sUchhadi_Avstha(9) = "-" : sUchhadi_Avstha(10) = "-"
        sUdayAsta(1) = "-" : sUdayAsta(2) = "Sadodya" : sUdayAsta(3) = "Sadodya"
        sUdayAsta(9) = "-" : sUdayAsta(10) = "-"

        If entry IsNot Nothing AndAlso entry.Chk_Prashan_Kundli.Checked Then bNow = True Else bNow = False

        If bNow = True Then
            'PrintTxtCentered50(sCompanyName)
        Else
            PrintTopMargin6Rows()
            PrintTxtCentered50(sCompanyName)
            tt("")
        End If

        Txt = ""
        ' Age from system date vs DOB — always, not only for Opt_Kundli.
        dY = DT2JD(Date.Today)
        dY = (dY - dJDF) / 365.25R
        iX = CInt(Int(dY))
        dX = FNFR(dY) * 12.0R
        iY = CInt(Int(FNFR(dX) * 30.0R + 0.5R))
        iZ = CInt(Int(dX))
        Dim ageOn = Date.Today.ToString("dd-MMM-yy", System.Globalization.CultureInfo.InvariantCulture)
        sAge = "(Age:" & CStr(iX) & "y" & CStr(iZ) & "m on " & ageOn & ")"

        If sNativeName = "PRASAN LAGAN" Then
            tt(Space(iSp) & Ql("PRASHAN KUNDALI", iSp + 30) & "Birth Place: " & sBirthPlace)
            tt(Space(iSp) & Ql("Date       : " & sBirthDt & " (" & sEngDayOfWeek & ")", 45) & "Time       : " & sBirthTime)
        Else
            If sGender = "" Then Txt = "" Else Txt = " (" & sGender & ")"
            tt(Space(iSp) & "Name       : " & Ql(sNativeName & Txt, iSp + 18) & Space(5) & "Birth Place: " & sBirthPlace)
            Tx = Mid(Tx, 2)
            tt(Space(iSp) & "Dt of birth: " & Ql(sBirthDt & " " & sEngDayOfWeek & "," & sAge, 48) & "Time       : " & sBirthTime)
        End If

        iSp = 7
        If bNow = False Then
            tt(Space(iSp) & "NIRAYANA GRAHA SPASTA")
        End If

        tt(Space(iSp) & StrDup(iLnl, "-"))
        tt(Space(iSp) & Ql("Name", 14) & Ql("Graha", 13) & Ql("Gati", iSp) & Ql("Margi/", iSp + 1) & Ql("Udya/", iSp + 1) & Ql("Nak/", iSp - 2) & Ql("NAK.-SWAMI", iSp + 9) & Ql("Ucha-", iSp))
        tt(Space(iSp) & Ql("", 14) & Ql(" s  " & Chr(186) & "  " & Chr(39) & "  " & Chr(34), 13) &
            Ql("", iSp) & Ql("Vakri", iSp + 1) & Ql("Astha", iSp + 1) & Ql("Pad", iSp - 2) & Ql("Grh Devta ", iSp + 9) & Ql("adi", iSp))
        tt(Space(iSp) & StrDup(iLnl, "-"))

        For Z = 1 To 10
            sX = Choose(NakNumber(Z), "Aswini", "Yam", "Agani", "Brahma", "Chandra", "Shiv", "Aditi", "Guru", "Sarpa", "Pitar", "Bhag", "Aryama", "Surya", "Tvasta", "Vayu", "Indragni", "Mitar", "Inder", "Rakshas", "Jal", "Visvedev", "Vishnu", "Dasu", "Varun", "Ajpad", "Ahirbudhany", "Poosha")
            sY = Choose(NakNumber(Z), "Ket", "Suk", "Sur", "Cha", "Man", "Rah", "Gur", "San", "Bud", "Ket", "Suk", "Sur", "Cha", "Man", "Rah", "Gur", "San", "Bud", "Ket", "Suk", "Sur", "Cha", "Man", "Rah", "Gur", "San", "Bud")
            sTxt = Kala(dGati(Z))
            If Z = 1 Then sTxt = " -"
            If Z = 9 Or Z = 10 Then sTxt = "  3:11"
            tt(Space(iSp) & Ql(sPltNamFulHin(Z), 7) & " (" & sPltNam(Z) & ")" & " " &
                Ql(Format_RAKV(FNQ(dPlt(Z))), 12) &
                Ql(sTxt, 8) &
                Ql(sVakMar(Z), 8) &
                Ql(sUdayAsta(Z), 8) &
                Ql(Right(" " & CStr(NakNumber(Z)), 2) & "/" & CStr(NakCharan(Z)), 5) &
                Ql(sY, 4) &
                Ql(sX, 12) &
                Ql(sUchhadi_Avstha(Z), 8))
            If Not bNow = True Then
                tt("")
            End If
        Next
        sX = ""

        tt(Space(iSp) & "JANAM LAGAN KUNDALI")
        tt(Print_Kundli_Sng())

        If entry IsNot Nothing AndAlso entry.Chk_Prashan_Kundli.Checked Then
            dtPrashan = DateSerial(DateAndTime.Year(Now), DateAndTime.Month(Now), DateAndTime.Day(Now))
            sPrashanDt = CStr(DateAndTime.Day(Now)) & "." & CStr(DateAndTime.Month(Now)) & "." & CStr(DateAndTime.Year(Now))
            sX = DateAndTime.Hour(Now)
            sX = Right(" " & sX, 2)
            sY = DateAndTime.Minute(Now)
            If Len(sY) = 1 Then sY = "0" & sY
            sPrashanTime = sX & ":" & sY
            dPrashanTime = FNDG(sX & "." & sY)

            dLatt = FNDG("30.19") : dLong = FNDG("76.25") : sBirthPlace = "PATIALA"
            dJDF = DT2JD(dtPrashan) + (dPrashanTime - 5.5) / 24
            ST_Lagn_Dasam(dJDF, dLatt, dLong)
            dPltS(1) = FNQ(dPlt(1))
            PlanetsLongLattDeclRet(dJDF)

            ' The VB6 line closes the parenthesis before " at ". The place is part of this heading.
            tt(Space(iSp) & "PRASHAN LAGAN KUNDALI : " & sPrashanDt & " : " & sPrashanTime & " Hrs." & " at " & sBirthPlace)

            For Z = 1 To 10
                dNakshatarDecimal = 60 * dPlt(Z) / 800
                NakNumber(Z) = FNTGR(dNakshatarDecimal) + 1
                NakCharan(Z) = FNTGR(FNFR(dNakshatarDecimal) * 4) + 1
            Next

            For Z = 1 To 10
                iRasi(Z) = FNTGR(dPlt(Z) / 30) + 1
            Next

            Lag = iRasi(1) : Sun = iRasi(2) : Mon = iRasi(3) : Mar = iRasi(4) : Mer = iRasi(5)
            Jup = iRasi(6) : Ven = iRasi(7) : Sat = iRasi(8) : Rah = iRasi(9) : Ket = iRasi(10)

            Uchadi_Avasthas()

            If dPlt(2) > 120 And dPlt(2) < 140.0001 Then sUchhadi_Avstha(2) = "Mooltrikon"
            If dPlt(3) > 30 And dPlt(3) < 33.0001 Then sUchhadi_Avstha(3) = "Mooltrikon"
            If dPlt(4) > 0 And dPlt(4) < 12.0001 Then sUchhadi_Avstha(4) = "Mooltrikon"
            If dPlt(5) > 150 And dPlt(5) < 165.0001 Then sUchhadi_Avstha(5) = "Mooltrikon"
            If dPlt(6) > 240 And dPlt(6) < 250.0001 Then sUchhadi_Avstha(6) = "Mooltrikon"
            If dPlt(7) > 180 And dPlt(7) < 195.0001 Then sUchhadi_Avstha(7) = "Mooltrikon"
            If dPlt(8) > 300 And dPlt(8) < 320.0001 Then sUchhadi_Avstha(8) = "Mooltrikon"

            sVakMar(1) = "-" : sVakMar(9) = "Vakri" : sVakMar(10) = "Vakri"
            If String.IsNullOrEmpty(sVakMar(2)) Then sVakMar(2) = "Sighar"
            If String.IsNullOrEmpty(sVakMar(3)) Then sVakMar(3) = "Sighar"
            sUchhadi_Avstha(1) = "-" : sUchhadi_Avstha(9) = "-" : sUchhadi_Avstha(10) = "-"
            sUdayAsta(1) = "-" : sUdayAsta(2) = "Sadodya" : sUdayAsta(3) = "Sadodya"
            sUdayAsta(9) = "-" : sUdayAsta(10) = "-"

            For Z = 1 To 10
                sX = Choose(NakNumber(Z), "Aswini", "Yam", "Agani", "Brahma", "Chandra", "Shiv", "Aditi", "Guru", "Sarpa", "Pitar", "Bhag", "Aryama", "Surya", "Tvasta", "Vayu", "Indragni", "Mitar", "Inder", "Rakshas", "Jal", "Visvedev", "Vishnu", "Dasu", "Varun", "Ajpad", "Ahirbudhany", "Poosha")
                sY = Choose(NakNumber(Z), "Ket", "Suk", "Sur", "Cha", "Man", "Rah", "Gur", "San", "Bud", "Ket", "Suk", "Sur", "Cha", "Man", "Rah", "Gur", "San", "Bud", "Ket", "Suk", "Sur", "Cha", "Man", "Rah", "Gur", "San", "Bud")
                sTxt = Kala(dGati(Z))
                If Z = 1 Then sTxt = " -"
                If Z = 9 Or Z = 10 Then sTxt = "  3:11"
                tt(Space(iSp) & Ql(sPltNamFulHin(Z), 7) & " (" & sPltNam(Z) & ")" & " " &
                    Ql(Format_RAKV(FNQ(dPlt(Z))), 12) &
                    Ql(sTxt, 8) &
                    Ql(sVakMar(Z), 8) &
                    Ql(sUdayAsta(Z), 8) &
                    Ql(Right(" " & CStr(NakNumber(Z)), 2) & "/" & CStr(NakCharan(Z)), 5) &
                    Ql(sY, 4) &
                    Ql(sX, 12) &
                    Ql(sUchhadi_Avstha(Z), 8))
                If Not bNow = True Then
                    tt("")
                End If
            Next
            sX = ""
            tt(Print_Kundli_Sng())
        End If

        If bNow = False Then
            Print_NewPage()
        End If
    End Sub
End Module
