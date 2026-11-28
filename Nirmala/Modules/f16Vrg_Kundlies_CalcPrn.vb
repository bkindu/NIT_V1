' VB6: f16Vrg_Kundlies_CalcPrn. Sixteen division charts.

Public Module f16Vrg_Kundlies_CalcPrn
    ' VB6: Varg16KundaliesCalcAndPrinting
    Public Sub Varg16KundaliesCalcAndPrinting()
        Dim iVarg As Integer

        iSp = 3
        Txt = FnShodashVargCalc()

        For Z = 1 To 16
            sSodsVrgNam(Z) = CStr(Choose(Z, "CHANDER", "HORA", "DRESHKANA", "CHATURTHAMSHA", "SAPTAMSHA", "NAVAMSHA",
                "DASMAMSHA", "DWADSHAMSHA", "TRISHAMSA", "SODSMAMSHA", "VIMSAMSHA", "SIDHAMSA", "BHAMSHEMSA",
                "KHAVEDAMSA", "AKSAVEDAMSA", "SHASTAYAMSHA"))
        Next

        PrintTopMargin6Rows()
        PrintTxtCentered50("SHODASHA VARAGA KUNDALIES (16-Division Charts)")

        For iVarg = 1 To 16 Step 2
            Lag = iSodsVrg(iVarg, 1) : Sun = iSodsVrg(iVarg, 2) : Mon = iSodsVrg(iVarg, 3) : Mar = iSodsVrg(iVarg, 4)
            Mer = iSodsVrg(iVarg, 5) : Jup = iSodsVrg(iVarg, 6) : Ven = iSodsVrg(iVarg, 7) : Sat = iSodsVrg(iVarg, 8)
            Rah = iSodsVrg(iVarg, 9) : Ket = iSodsVrg(iVarg, 10)

            Lag1 = iSodsVrg(iVarg + 1, 1) : Sun1 = iSodsVrg(iVarg + 1, 2) : Mon1 = iSodsVrg(iVarg + 1, 3) : Mar1 = iSodsVrg(iVarg + 1, 4)
            Mer1 = iSodsVrg(iVarg + 1, 5) : Jup1 = iSodsVrg(iVarg + 1, 6) : Ven1 = iSodsVrg(iVarg + 1, 7) : Sat1 = iSodsVrg(iVarg + 1, 8)
            Rah1 = iSodsVrg(iVarg + 1, 9) : Ket1 = iSodsVrg(iVarg + 1, 10)

            If iVarg = 1 Then Lag = iSodsVrg(1, 3) : sSodsVrgNam(1) = "CHANDER"

            ' BPHS division numbers. Trimsamsa is D-30 (was mislabelled D-13).
            sX = "    (D-" & Choose(iVarg, "1 for Rashi/Chandra", "2 for Wealth", "3 for Co-Borns", "4 for Fortunes", "7 for Children/Grand", "9 for Spouse", "10 for Power/Position", "12 for Parents", "30 for Evil Effects", "16 for Conveyances", "20 for Science/Worship", "24 for Learning", "27 for Strength/Weakness", "40 for Auspicious/Inauspicious", "45 for All Indications", "60 for All Indications") & ")"
            sY = "    (D-" & Choose(iVarg + 1, "1 for Rashi/Chandra", "2 for Wealth", "3 for Co-Borns", "4 for Fortunes", "7 for Children/Grand", "9 for Spouse", "10 for Power/Position", "12 for Parents", "30 for Evil Effects", "16 for Conveyances", "20 for Science/Worship", "24 for Learning", "27 for Strength/Weakness", "40 for Auspicious/Inauspicious", "45 for All Indications", "60 for All Indications") & ")"

            tt(Space(0) & Ql(sSodsVrgNam(iVarg) & " KUNDALI" & sX, 63) & sSodsVrgNam(iVarg + 1) & " KUNDALI" & sY)
            tt(Print2Kundlies())

            If iVarg = 7 Or iVarg = 15 Then
                Print_NewPage()
                PrintTopMargin6Rows()
                If iVarg = 7 Then
                    PrintTxtCentered50("SHODASHA VARAGA KUNDALIES (Continued from pre-page)")
                End If
            End If
        Next

        sSodsVrgNam(1) = "RASHI"
    End Sub

    ' VB6: FnShodashVargCalc. The source Dim iSodasV is local, so its zero never reached SodsVrgStor.
    ' The store uses the global counter. Reset it here or the next chart writes past iSodsVrg(16).
    Private Function FnShodashVargCalc() As String
        Dim Z As Integer
        Dim iRsi(12) As Integer

        iSodasV = 0
        Txt = "" : Txt1 = ""

        For Z = 1 To 10
            iRasi(Z) = FNTGR(dPlt(Z) / 30) + 1
        Next
        SodsVrgStor()

        For Z = 1 To 10
            iX = FNTGR((dPlt(Z) + 15) / 30)
            iRasi(Z) = -iFNR(iX, 2) + 5
        Next
        SodsVrgStor()

        For Z = 1 To 10
            iX = iFNR(FNTGR(dPlt(Z) / 10), 3) * 4 + FNTGR(dPlt(Z) / 30) + 1
            iRasi(Z) = iFNR(iX, 12)
            If iRasi(Z) = 0 Then iRasi(Z) = 12
        Next
        SodsVrgStor()

        For Z = 1 To 10
            iX = iFNR(FNTGR(dPlt(Z) / 7.5), 4) * 3 + FNTGR(dPlt(Z) / 30) + 1
            iRasi(Z) = iFNR(iX, 12)
            If iRasi(Z) = 0 Then iRasi(Z) = 12
        Next
        SodsVrgStor()

        For Z = 1 To 10
            iRasi(Z) = FNTGR(FNR(7 * dPlt(Z), 360) / 30) + 1
        Next
        SodsVrgStor()

        For Z = 1 To 10
            iRasi(Z) = FNTGR(FNR(9 * dPlt(Z), 360) / 30) + 1
            iRsi(Z) = iRasi(Z)
            Txt1 = Txt1 & "," & iRsi(Z)
        Next
        SodsVrgStor()

        For Z = 1 To 10
            iX = FNTGR(FNC2(10, dPlt(Z)) + FNTGR(FNQ(dPlt(Z))) + 8 * FNC3(dPlt(Z)) + 1)
            iRasi(Z) = iFNR(iX, 12)
            If iRasi(Z) = 0 Then iRasi(Z) = 12
        Next
        SodsVrgStor()

        For Z = 1 To 10
            iX = FNTGR(dPlt(Z) / 30) + FNTGR(dPlt(Z) / 2.5) + 1
            iRasi(Z) = iFNR(iX, 12)
            If iRasi(Z) = 0 Then iRasi(Z) = 12
        Next
        SodsVrgStor()

        For Z = 1 To 10
            dX = FNR(dPlt(Z), 60)
            Select Case dX
                Case Is <= 5
                    iRasi(Z) = 1
                Case Is <= 10
                    iRasi(Z) = 11
                Case Is <= 18
                    iRasi(Z) = 9
                Case Is <= 25
                    iRasi(Z) = 3
                Case Is <= 30
                    iRasi(Z) = 7
                Case Is <= 35
                    iRasi(Z) = 2
                Case Is <= 42
                    iRasi(Z) = 6
                Case Is <= 50
                    iRasi(Z) = 12
                Case Is <= 55
                    iRasi(Z) = 10
                Case Is <= 60
                    iRasi(Z) = 8
            End Select
        Next
        SodsVrgStor()

        For Z = 1 To 10
            iRasi(Z) = FNTGR(FNR(16 * dPlt(Z), 360) / 30) + 1
        Next
        SodsVrgStor()

        For Z = 1 To 10
            iRasi(Z) = FNTGR(FNR(20 * dPlt(Z), 360) / 30) + 1
        Next
        SodsVrgStor()

        For Z = 1 To 10
            iX = FNTGR(FNC2(24, dPlt(Z)) - FNC3(dPlt(Z)) + 5)
            iRasi(Z) = iFNR(iX, 12)
            If iRasi(Z) = 0 Then iRasi(Z) = 12
        Next
        SodsVrgStor()

        For Z = 1 To 10
            iRasi(Z) = FNTGR(FNR(27 * dPlt(Z), 360) / 30) + 1
        Next
        SodsVrgStor()

        For Z = 1 To 10
            iX = FNTGR(FNC2(40, dPlt(Z)) + FNC3(dPlt(Z)) * 6 + 1)
            iRasi(Z) = iFNR(iX, 12)
            If iRasi(Z) = 0 Then iRasi(Z) = 12
        Next
        SodsVrgStor()

        For Z = 1 To 10
            iX = FNTGR(FNC2(45, dPlt(Z)) + 4 * Int(FNR(dPlt(Z), 90) / 30))
            iRasi(Z) = iFNR(iX, 12) + 1
        Next
        SodsVrgStor()

        For Z = 1 To 10
            iX = FNTGR(dPlt(Z) / 30) + FNTGR(dPlt(Z) / 0.5) + 1
            iRasi(Z) = iFNR(iFNR(iX, 60), 12)
            If iRasi(Z) = 0 Then iRasi(Z) = 12
        Next
        SodsVrgStor()

        FnShodashVargCalc = "Value stored in array variable named 'iSodsVrg(iSodasV,iGrh)"
    End Function

    ' VB6: SodsVrgStor
    Private Sub SodsVrgStor()
        Dim iGrh As Integer
        iSodasV = iSodasV + 1
        For iGrh = 1 To 10
            iSodsVrg(iSodasV, iGrh) = iRasi(iGrh)
        Next
    End Sub
End Module
