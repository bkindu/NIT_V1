' VB6: iPanchadhaKinshukadi. Panchadha maitri and kinshukadi names.

Public Module iPanchadhaKinshukadi
    Private iPanchMatri(8, 8) As Integer

    ' VB6: Panchadha_Matri_Calc
    Public Sub Panchadha_Matri_Calc()
        Dim iTemp(8, 8) As Integer
        Dim SR1(8) As Integer, CN1(8) As Integer, MG1(8) As Integer, BD1(8) As Integer, GR1(8) As Integer, SK1(8) As Integer, SN1(8) As Integer

        PrintTopMargin6Rows()
        PrintTxtCentered50("PANCHADHA MAITRI & KINSHUKADI SANGYA")
        PrintTxtCentered50("====================================")

        SR1(3) = 1 : SR1(4) = 1 : SR1(5) = 0 : SR1(6) = 1 : SR1(7) = -1 : SR1(8) = -1
        CN1(2) = 1 : CN1(4) = 0 : CN1(5) = 1 : CN1(6) = 0 : CN1(7) = 0 : CN1(8) = 0
        MG1(2) = 1 : MG1(3) = 1 : MG1(6) = 1 : MG1(5) = -1 : MG1(7) = 0 : MG1(8) = 0
        BD1(2) = 1 : BD1(3) = -1 : BD1(4) = 0 : BD1(6) = 0 : BD1(7) = 1 : BD1(8) = 0
        GR1(2) = 1 : GR1(3) = 1 : GR1(4) = 1 : GR1(5) = -1 : GR1(7) = -1 : GR1(8) = 0
        SK1(2) = -1 : SK1(3) = -1 : SK1(4) = 0 : SK1(5) = 1 : SK1(6) = 0 : SK1(8) = 1
        SN1(2) = -1 : SN1(3) = -1 : SN1(4) = -1 : SN1(5) = 1 : SN1(6) = 0 : SN1(7) = 1

        For Z = 2 To 8
            If Z <> 2 Then iPanchMatri(2, Z) = SR1(Z)
            If Z <> 3 Then iPanchMatri(3, Z) = CN1(Z)
            If Z <> 4 Then iPanchMatri(4, Z) = MG1(Z)
            If Z <> 5 Then iPanchMatri(5, Z) = BD1(Z)
            If Z <> 6 Then iPanchMatri(6, Z) = GR1(Z)
            If Z <> 7 Then iPanchMatri(7, Z) = SK1(Z)
            If Z <> 8 Then iPanchMatri(8, Z) = SN1(Z)
        Next

        For Z = 2 To 8
            For Y = 2 To 8
                iTemp(Z, Y) = iPanchMatri(Z, Y)
            Next
        Next
        FillPanchMatriNames()
        Panchadha_Maitri_Printing("NAISARGIC MAITRI CHAKRA")

        For Z = 2 To 8
            iRasi(Z) = FNTGR(dPlt(Z) / 30) + 1
        Next
        For Z = 2 To 8
            For Y = 2 To 8
                iX = iFNR(iRasi(Y) - iRasi(Z), 12)
                If (iX >= 1 And iX <= 3) Or (iX >= 10 And iX <= 12) Then
                    iPanchMatri(Z, Y) = 1
                Else
                    iPanchMatri(Z, Y) = -1
                End If
            Next
        Next
        FillPanchMatriNames()
        Panchadha_Maitri_Printing("TATKALIK MAITRI CHAKRA")

        For Z = 2 To 8
            For Y = 2 To 8
                iPanchMatri(Z, Y) = iTemp(Z, Y) + iPanchMatri(Z, Y)
            Next
        Next
        FillPanchMatriNames()
        Panchadha_Maitri_Printing("PANCHADHA MAITRI CHAKRA")
    End Sub

    ' VB6: the three identical name loops in Panchadha_Matri_Calc.
    Private Sub FillPanchMatriNames()
        Dim iK As Integer
        For iK = 2 To 8
            For Z = 2 To 8
                If iPanchMatri(iK, Z) = 0 Then sPanchMatri(iK, Z) = "Neutral"
                If iPanchMatri(iK, Z) = -1 Then sPanchMatri(iK, Z) = "Enemy"
                If iPanchMatri(iK, Z) = 1 Then sPanchMatri(iK, Z) = "Friend"
                If iPanchMatri(iK, Z) = 2 Then sPanchMatri(iK, Z) = "G.Friend"
                If iPanchMatri(iK, Z) = -2 Then sPanchMatri(iK, Z) = "G.Enemy"
            Next
        Next
    End Sub

    ' VB6: Panchadha_Maitri_Printing. iSp here is local and does not change the global.
    Private Sub Panchadha_Maitri_Printing(ByVal sMatriTableTitle As String)
        Dim iSp As Integer, iPltAspecting As Integer, iPlt As Integer
        iLM = 10
        iDescM = 12
        iSp = 10
        iLnl = 80
        tt("")
        PrintTxtCentered50(sMatriTableTitle)
        PrintTxtCentered50("-----------------------")
        tt(Space(iLM) & Ql("PLANET", iDescM) & Ql("SURYA", iSp) & Ql("CHANDRA", iSp) & Ql("MANGALA", iSp) & Ql("BUDHA", iSp) & Ql("GURU", iSp) & Ql("SHUKRA", iSp) & Ql("SHANI", iSp))
        tt(Space(iLM) & StrDup(iLnl, "-"))
        iSp = 8
        For iPltAspecting = 2 To 8
            Txt = Left(Choose(iPltAspecting, "", "SURYA's  ", "CHANDRA's ", "MANGALA's ", "BUDHA's", "GURU's", "SHUKRA's", "SHANI's ") & Space(iDescM), iDescM)
            Txt = Space(iLM) & Txt
            For iPlt = 2 To 8
                Txt = Txt & Ql(sPanchMatri(iPltAspecting, iPlt), iSp) & Space(2)
            Next
            tt(Txt)
        Next
        tt(Space(iLM) & StrDup(iLnl, "="))
    End Sub

    ' VB6: KinshukAdi_Sangya
    Public Sub KinshukAdi_Sangya()
        Dim iPt As Integer, Vrg16 As Integer
        Dim iOwnRsi1st(10) As Integer, iOwnRsi2nd(10) As Integer, iUchRsi(10) As Integer, iRsiLrd(12) As Integer
        Dim iBhedakAdiNum(16) As Integer, iParijatAdiNum(10) As Integer, iKinshukAdiNum(8) As Integer
        Dim sBhedak_Adi(16) As String, sParijat_Adi(16) As String, sKinshuk_Adi(16) As String

        iOwnRsi1st(2) = 5
        iOwnRsi1st(3) = 4 : iOwnRsi1st(4) = 1 : iOwnRsi2nd(4) = 8 : iOwnRsi1st(5) = 3
        iOwnRsi2nd(5) = 6 : iOwnRsi1st(6) = 9 : iOwnRsi2nd(6) = 12 : iOwnRsi1st(7) = 2
        iOwnRsi2nd(7) = 7 : iOwnRsi1st(8) = 10 : iOwnRsi2nd(8) = 11
        iUchRsi(2) = 1 : iUchRsi(3) = 2 : iUchRsi(4) = 10 : iUchRsi(5) = 6
        iUchRsi(6) = 4 : iUchRsi(7) = 12 : iUchRsi(8) = 7
        iRsiLrd(1) = 4 : iRsiLrd(2) = 7 : iRsiLrd(3) = 5
        iRsiLrd(4) = 3 : iRsiLrd(5) = 2 : iRsiLrd(6) = 5
        iRsiLrd(7) = 7 : iRsiLrd(8) = 4 : iRsiLrd(9) = 6
        iRsiLrd(10) = 8 : iRsiLrd(11) = 8 : iRsiLrd(12) = 6

        For iPt = 2 To 8
            For Vrg16 = 1 To 16
                If iSodsVrg(Vrg16, iPt) = iUchRsi(iPt) Or iSodsVrg(Vrg16, iPt) = iOwnRsi1st(iPt) Or
                    iSodsVrg(Vrg16, iPt) = iOwnRsi2nd(iPt) Or sPanchMatri(iPt, iRsiLrd(iSodsVrg(Vrg16, iPt))) = "G.Friend" Then
                    iBhedakAdiNum(iPt) = iBhedakAdiNum(iPt) + 1
                End If
                If Vrg16 = 4 Or Vrg16 = 11 Or Vrg16 = 12 Or Vrg16 = 13 Or Vrg16 = 14 Or Vrg16 = 15 Then GoTo LeaveDasVrg
                If iSodsVrg(Vrg16, iPt) = iUchRsi(iPt) Or iSodsVrg(Vrg16, iPt) = iOwnRsi1st(iPt) Or
                    iSodsVrg(Vrg16, iPt) = iOwnRsi2nd(iPt) Or
                    sPanchMatri(iPt, iRsiLrd(iSodsVrg(Vrg16, iPt))) = "G.Friend" Then
                    iParijatAdiNum(iPt) = iParijatAdiNum(iPt) + 1
                End If
LeaveDasVrg:
                If Vrg16 = 4 Or Vrg16 = 7 Or Vrg16 = 10 Or Vrg16 = 11 Or
                    Vrg16 = 12 Or Vrg16 = 13 Or Vrg16 = 14 Or
                    Vrg16 = 15 Or Vrg16 = 16 Then GoTo LeaveSptVrg
                If iSodsVrg(Vrg16, iPt) = iUchRsi(iPt) Or iSodsVrg(Vrg16, iPt) = iOwnRsi1st(iPt) Or
                    iSodsVrg(Vrg16, iPt) = iOwnRsi2nd(iPt) Or sPanchMatri(iPt, iRsiLrd(iSodsVrg(Vrg16, iPt))) = "G.Friend" Then
                    iKinshukAdiNum(iPt) = iKinshukAdiNum(iPt) + 1
                End If
LeaveSptVrg:
            Next
        Next

        For Z = 2 To 16
            Txt = Choose(Z, "", "BHEDAK", "KUSUM", "NAGPUSAY",
                "KANDUK", "KERAL", "KALAP", "CHANDANVAN", "PURANCHANDER",
                "UCHAISRAVA", "DHANVANTARI", "SURYAKANT", "VIDRUM",
                "SHAKRASIMHASAN", "GOLOKAM", "SRIVALLABH")
            sBhedak_Adi(Z) = Left(Txt & Space(11), 11)
        Next
        For Z = 2 To 10
            Txt = Choose(Z, "", "PARIJAT", "UTTAM", "GOPURAM",
                "SIMHASAN", "PARAVAT", "DEVLOK", "BRAHAMLOK", "SAKARVAHAN",
                "SRIDHAM")
            sParijat_Adi(Z) = Left(Txt & Space(11), 11)
        Next
        For Z = 2 To 7
            Txt = CStr(Choose(Z, "", "KINSHUK", "VYANJAN", "CHAMAR",
                "CHHATAR", "KUNDAL", "MUKUT"))
            sKinshuk_Adi(Z) = Left(Txt & Space(11), 11)
        Next

        iDescM = 20
        iSp = 20
        tt("")
        PrintTxtCentered50("KINSHUKADI DEFINITIONS")
        PrintTxtCentered50("======================")
        tt(Space(iLM) & Ql("PLANET", iDescM) & Ql("IN SODAMSHVARG", iSp) & Ql("IN DASHVARG", iSp) & "IN SAPTAMSVARG")
        tt(Space(iLM) & StrDup(iLnl, "-"))
        For Z = 2 To 8
            tt(Space(iLM) &
                Ql(UCase(sPltNamFulHin(Z)), iDescM) &
                Ql(sBhedak_Adi(iBhedakAdiNum(Z)), iSp) &
                Ql(sParijat_Adi(iParijatAdiNum(Z)), iSp) &
                Ql(sKinshuk_Adi(iKinshukAdiNum(Z)), iSp))
        Next
        Print_NewPage()
    End Sub
End Module
