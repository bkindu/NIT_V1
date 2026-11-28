' VB6: gSpl_LgnKundlies_CalcPrn. Special lagna charts.

Public Module gSpl_LgnKundlies_CalcPrn
    ' VB6: Special_Lagnas_Calc_Printing
    Public Sub Special_Lagnas_Calc_Printing()
        Dim dHighestDeg As Double
        Dim iBhavLgn As Integer, iGhatiLgn As Integer, HoraLgn As Integer
        Dim VrndLgn As Integer, PadLagan As Integer, Pad_Lagan As Integer
        Dim UpPadLgn As Integer, UpPad_Lgn As Integer, KarkanshLgn As Integer

        iTb = 3

        For Z = 1 To 10
            iRasi(Z) = FNTGR(FNQ(dPlt(Z))) + 1
        Next

        Sun = iRasi(2) : Mon = iRasi(3) : Mar = iRasi(4) : Mer = iRasi(5)
        Jup = iRasi(6) : Ven = iRasi(7) : Sat = iRasi(8) : Rah = iRasi(9)
        Ket = iRasi(10)
        Sun1 = iRasi(2) : Mon1 = iRasi(3) : Mar1 = iRasi(4) : Mer1 = iRasi(5)
        Jup1 = iRasi(6) : Ven1 = iRasi(7) : Sat1 = iRasi(8) : Rah1 = iRasi(9)
        Ket1 = iRasi(10)

        dBhavLgn = FNQ(FNR(dPlt(2) + dBirthIstKalGp * 6, 360))
        iBhavLgn = FNTGR(dBhavLgn) + 1

        dGhatiLgn = FNQ(FNR(dPlt(2) + dBirthIstKalGp * 30, 360))
        iGhatiLgn = FNTGR(dGhatiLgn) + 1

        dHoraLgn = FNQ(FNR(dPlt(2) + dBirthIstKalGp * 12, 360))
        HoraLgn = FNTGR(dHoraLgn) + 1

        dVrndLgn = FNR(dPlt(1) + dHoraLgn, 360)
        ' Mod binds before +, same as the VB6 line.
        If FNTGR(FNQ(dVrndLgn)) + 1 Mod 2 = 0 Then
            dVrndLgn = FNQ(FNR((360 - dVrndLgn), 360))
        Else
            dVrndLgn = FNQ(dVrndLgn)
        End If
        VrndLgn = FNTGR(dVrndLgn) + 1

        If iRasi(1) = 1 Or iRasi(1) = 8 Then PadLagan = iRasi(4)
        If iRasi(1) = 2 Or iRasi(1) = 7 Then PadLagan = iRasi(7)
        If iRasi(1) = 3 Or iRasi(1) = 6 Then PadLagan = iRasi(5)
        If iRasi(1) = 4 Then PadLagan = iRasi(3)
        If iRasi(1) = 5 Then PadLagan = iRasi(2)
        If iRasi(1) = 9 Or iRasi(1) = 12 Then PadLagan = iRasi(6)
        If iRasi(1) = 10 Or iRasi(1) = 11 Then PadLagan = iRasi(8)
        Pad_Lagan = FNR((PadLagan - iRasi(1)) * 2 + iRasi(1), 12)
        If Pad_Lagan = 0 Then Pad_Lagan = 12

        If iRasi(1) Mod 2 = 0 Then
            UpPadLgn = FNR(iRasi(1) - 1, 12)
        Else
            UpPadLgn = FNR(iRasi(1) + 1, 12)
        End If
        If UpPadLgn = 0 Then UpPadLgn = 12
        If UpPadLgn = 1 Or UpPadLgn = 8 Then PadLagan = iRasi(4)
        If UpPadLgn = 2 Or UpPadLgn = 7 Then PadLagan = iRasi(7)
        If UpPadLgn = 3 Or UpPadLgn = 6 Then PadLagan = iRasi(5)
        If UpPadLgn = 4 Then PadLagan = iRasi(3)
        If UpPadLgn = 5 Then PadLagan = iRasi(2)
        If UpPadLgn = 9 Or UpPadLgn = 12 Then PadLagan = iRasi(6)
        If UpPadLgn = 10 Or UpPadLgn = 11 Then PadLagan = iRasi(8)
        UpPad_Lgn = FNR((PadLagan - UpPadLgn) * 2 + UpPadLgn, 12)
        If UpPad_Lgn = 0 Then UpPad_Lgn = 12

        dHighestDeg = 0
        For Z = 2 To 8
            dX = FNR(dPlt(Z), 30)
            If dX > dHighestDeg Then
                dHighestDeg = dX
                KarkanshLgn = Z
            End If
        Next

        dPranPadIshat = dBirthIstKalGp * 120 + dPlt(2) - 20 * FNTGR(dPltS(2))
        dPranPadLgn = FNR(dPranPadIshat - 30, 360)
        dPranPadIshat = (60 - FNR(dPranPadLgn - dPlt(1) - 60, 120)) / 120 + dBirthIstKalGp

        tt("")
        tt(Space(50) & "VARIOUS SPECIAL LAGANA KUNDALIES")

        Lag = iBhavLgn
        Lag1 = iGhatiLgn
        tt(Space(iSp) & Ql("BHAV LAGAN KUNDALI", 68) & "GHATI LAGAN KUNDALI")
        tt(Print2Kundlies())

        Lag = HoraLgn
        Lag1 = VrndLgn
        tt(Space(iSp) & Ql("HORA LAGAN KUNDALI", 68) & "VARNAD LAGAN KUNDALI")
        tt(Print2Kundlies())

        Lag = Pad_Lagan
        Lag1 = UpPad_Lgn
        tt(Space(iSp) & Ql("PAD LAGAN KUNDALI", 68) & "UPPAD LAGAN KUNDALI")
        tt(Print2Kundlies())

        Lag = KarkanshLgn : Sun = iSodsVrg(6, 2) : Mon = iSodsVrg(6, 3)
        Mar = iSodsVrg(6, 4) : Mer = iSodsVrg(6, 5) : Jup = iSodsVrg(6, 6)
        Ven = iSodsVrg(6, 7) : Sat = iSodsVrg(6, 8) : Rah = iSodsVrg(6, 9)
        Ket = iSodsVrg(6, 10)

        Lag1 = iRasi(1)
        Sun1 = iRasi(2) : Mon1 = iRasi(3) : Mar1 = iRasi(4) : Mer1 = iRasi(5)
        Jup1 = iRasi(6) : Ven1 = iRasi(7) : Sat1 = iRasi(8) : Rah1 = iRasi(9)
        Ket1 = iRasi(10)

        tt(Space(iSp) & Ql("KARKAMSHA LAGAN KUNDALI", 68) & "JANAM LAGAN KUNDALI  (D-1 for Physique)")
        tt(Print2Kundlies())
        tt(Space(iSp) & "End of Various Kundalies")
        Print_NewPage()
    End Sub
End Module
