' VB6: jUpGrahLgnCalcPrn. Dhoomadi, gulikadi, special lagnas, mean planets.

Public Module jUpGrahLgnCalcPrn
    Private dUpGrahSr(6) As Double
    Private dUpGrahBP(11) As Double
    Private dUpGrahMantresvr(8) As Double
    Private dF1(8) As Double
    Private sUpgrhSr(8) As String
    Private sUpGrahBP(11) As String
    Private sUpGrahMantresvr(8) As String

    ' VB6: UpGrahas_Lagnas_Objects
    Public Sub UpGrahas_Lagnas_Objects()
        Dim dSidTimU As Double
        Dim dRatriMaan As Double

        iSp = 10

        For Z = 1 To 8
            sUpgrhSr(Z) = CStr(Choose(Z, "DHOOM", "INDERCHAAP", "VYATIPAAT", "PRIVESH", "SHIKHI(UpKetu,Chap)", "-", "-", "-"))
            sUpGrahMantresvr(Z) = CStr(Choose(Z, "KAAL", "PARIDHI", "MRITYU", "ARDH-PRAHAR", "YAMA-KANTAK", "KODAND", "MANDI", "-"))
            sUpGrahBP(Z) = CStr(Choose(Z, "KAAL", "PARIDHI", "MRITYU", "ARDH-PRAHAR", "YAMA-KANTAK", "-", "GULIK", "-"))
        Next

        dRatriMaan = 60 - dDinmaan

        dUpGrahSr(1) = FNR(dPlt(2) + 133.333333, 360)
        dUpGrahSr(2) = FNR(dUpGrahSr(1) + 180, 360)
        dUpGrahSr(3) = FNR(360 - dUpGrahSr(1), 360)
        dUpGrahSr(4) = FNR(dUpGrahSr(3) + 180, 360)
        dUpGrahSr(5) = FNR(dPlt(2) - 30, 360)
        dUpGrahSr(6) = dPlt(2)

        For Z = 1 To 8
            If dBirthIstKalGp < dDinmaan Then
                dF1(Z) = FNR(-4 * iVaarAnkHindu + 4 * Z - 28, 30) * dDinmaan / 30
            Else
                dF1(Z) = FNR(-4 * iVaarAnkHindu + 4 * Z - 14, 30) * dRatriMaan / 30 + dDinmaan
            End If
            dSidTimU = dSiderealTime + (FNR(dF1(Z) - dBirthIstKalGp, 60) * 6)
            dX = FNAT(0.9174 * FNTN(dSidTimU) + 0.398 * FNTN(dLatt) / FNCS(dSidTimU)) + 90 + dSidTimU - FNAT(FNTN(dSidTimU)) - dAyanamsa
            dUpGrahMantresvr(Z) = FNR(dX, 360)
        Next

        For Z = 1 To 8
            If dBirthIstKalGp < dDinmaan Then
                dF1(Z) = FNR(Z - iVaarAnkHindu - 2, 8) * dDinmaan / 8
            Else
                dF1(Z) = FNR(Z - 4 - iVaarAnkHindu, 8) * dRatriMaan / 8 + dDinmaan
            End If
            dSidTimU = dSiderealTime + (FNR(dF1(Z) - dBirthIstKalGp, 60) / 2.5) * 15
            ' VB6 computes obliquity here and never reads it.
            dX = FNAT(0.9174 * FNTN(dSidTimU) + 0.398 * FNTN(FNDG(dLatt)) / FNCS(dSidTimU)) + 90 + dSidTimU - FNAT(FNTN(dSidTimU)) - dAyanamsa
            dUpGrahBP(Z) = FNR(dX, 360)
        Next

        Mean_Planets(dJDF)

        iDescM = 20
        iLM = 10
        iSp = 20

        PrintTopMargin6Rows()
        PrintTxtCentered50("DHOOMADI / GULIKADI UPGRAHAS (Aprakashita Graha, Chhaya Graha or Objects)")
        PrintTxtCentered50("AND SPECIAL LAGANAS WITH PRANPADESHTA")
        tt(Space(iLM) & StrDup(iLnl, "="))
        tt("")

        PrintTxtCentered50("DHOOMADI UPGRAHAS (SUN BASED SHADOWY PLANETS)")
        PrintUpGrahTitle()
        For Z = 1 To 6 Step 2
            Txt = Space(iLM) & Ql(sUpgrhSr(Z), iDescM) & Ql(Format_RAKV(FNQ(dUpGrahSr(Z))), iSp)
            If Z <> 5 Then
                Txt = Txt & Ql(sUpgrhSr(Z + 1), iDescM) & Ql(Format_RAKV(FNQ(dUpGrahSr(Z + 1))), iSp)
            End If
            tt(Txt)
        Next

        tt("") : tt("")
        PrintTxtCentered50("GULIKADI UPGRAHAS (As per Mantreshwar)")
        PrintUpGrahTitle()
        For Z = 1 To 8 Step 2
            Txt = Space(iLM) & Ql(sUpGrahMantresvr(Z), iDescM) & Ql(Format_RAKV(FNQ(dUpGrahMantresvr(Z))), iSp)
            If Z <> 7 Then
                Txt = Txt & Ql(sUpGrahMantresvr(Z + 1), iDescM) & Ql(Format_RAKV(FNQ(dUpGrahMantresvr(Z + 1))), iSp)
            End If
            tt(Txt)
        Next

        tt("") : tt("")
        PrintTxtCentered50("GULIKADI UPGRAHAS (As per Sage Parashar)")
        PrintUpGrahTitle()
        For Z = 1 To 8 Step 2
            Txt = Space(iLM) & Ql(sUpGrahBP(Z), iDescM) & Ql(Format_RAKV(FNQ(dUpGrahBP(Z))), iSp)
            If Z = 5 Or Z = 7 Then
            Else
                Txt = Txt & Ql(sUpGrahBP(Z + 1), iDescM) & Ql(Format_RAKV(FNQ(dUpGrahBP(Z + 1))), iSp)
            End If
            tt(Txt)
        Next

        tt("") : tt("")
        PrintTxtCentered50("VARIOUS SPECIAL LAGNAS OR OBJECTS(According to Sage Parashar)")
        PrintUpGrahTitle()
        For Z = 1 To 6 Step 2
            Txt = CStr(Choose(Z, "PRANPAD", "PRANPADEST(Ghati)", "BHAVA LAGNA", "GHATI LAGNA", "HORA LAGNA", "VARNAD LAGNA"))
            dX = Choose(Z, dPranPadLgn, dPranPadIshat, dBhavLgn, dGhatiLgn, dHoraLgn, dVrndLgn)
            Txt1 = CStr(Choose(Z + 1, "PRANPAD", "PRANPADEST(Ghati)", "BHAVA LAGNA", "GHATI LAGNA", "HORA LAGNA", "VARNAD LAGNA"))
            dY = Choose(Z + 1, dPranPadLgn, dPranPadIshat, dBhavLgn, dGhatiLgn, dHoraLgn, dVrndLgn)
            tt(Space(iLM) & Ql(Txt, iDescM) & Ql(Format_RAKV(FNQ(dX)), iSp) & Ql(Txt1, iDescM) & Ql(Format_RAKV(FNQ(dY)), iSp))
        Next

        tt("") : tt("")
        PrintTxtCentered50("MADHYAM SPASTA GRAHAS (MEAN PLANETS)")
        PrintUpGrahTitle()
        For Z = 2 To 8 Step 2
            ' The VB6 line closes the parenthesis before the second planet. That planet is still part of this line.
            tt(Space(iLM) & Ql(sPltNamFulHin(Z), iDescM) & Ql(Format_RAKV(FNQ(dMeanPlanet(Z))), iSp) &
               Ql(sPltNamFulHin(Z + 1), iDescM) & Ql(Format_RAKV(FNQ(dMeanPlanet(Z + 1))), iSp))
        Next

        tt("") : tt("")
        PrintTxtCentered50("SHEEGHROCHA OF GRAHAS")
        tt(Space(iLM) & "(Somewhat aphelion, speed of planet is the slowest & the farthest point from Sun)")
        PrintUpGrahTitle()
        For Z = 4 To 8 Step 2
            Txt = Space(iLM) & Ql(sPltNamFulHin(Z), iDescM) & Ql(Format_RAKV(FNQ(dShighroch(Z))), iSp)
            If Z <> 8 Then
                Txt = Txt & Ql(sPltNamFulHin(Z + 1), iDescM) & Ql(Format_RAKV(FNQ(dShighroch(Z + 1))), iSp)
            End If
            tt(Txt)
        Next

        Print_NewPage()
    End Sub

    ' VB6: PrintUpGrahTitle
    Private Sub PrintUpGrahTitle()
        tt(Space(iLM) & StrDup(iLnl, "-"))
        tt(Space(iLM) & Ql("UPGRAHA", iDescM) & Ql("Rs An Ka Vikala", iSp) & Ql("UPGRAHA", iDescM) & Ql("Rs An Ka Vikala", iSp))
        tt(Space(iLM) & StrDup(iLnl, "-"))
    End Sub
End Module
