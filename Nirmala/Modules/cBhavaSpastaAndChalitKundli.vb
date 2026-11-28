' VB6: cBhavaSpastaAndChalitKundli. Bhava spashta and chalit chakra.

Public Module cBhavaSpastaAndChalitKundli
    Private sHouseName(25) As String
    Private sArohiAvrohi(9) As String
    Private dDrstiBhavBal(9) As Double

    ' VB6: BhavaSpastaAndChalitKundli
    Public Sub BhavaSpastaAndChalitKundli()
        Dim dXRR As Double, dXDD As Double
        Dim Plt As Integer, Z As Integer, Hs As Integer, iHN(10) As Integer

        iSp = 15
        Txt = FnBhava_Calc()

        For Z = 1 To 12
            sHouseName(Z * 2) = CStr(Choose(Z, "LAGAN", "SECOND", "THIRD", "FOURTH",
                "FIFTH", "SIXTH", "SEVENTH", "EIGHTH", "NINTH",
                "TENTH", "ELEVENTH", "TWELFTH"))
        Next

        For Plt = 2 To 10
            For Hs = 1 To 12
                iX = 1 + Hs * 2
                dBhavSpasta(27) = dBhavSpasta(3)
                dXDD = FNR(dPlt(Plt) - dBhavSpasta(iX), 360)
                dXRR = FNR(dPlt(Plt) - dBhavSpasta(iX + 2), 360)
                If dXRR > dXDD Then Exit For
            Next
            iHN(Plt) = FNTGR(FNR(Hs + FNTGR(dPlt(1) / 30), 12)) + 1
        Next

        Lag = FNTGR(dPlt(1) / 30) + 1
        Sun = iHN(2)
        Mon = iHN(3)
        Mar = iHN(4)
        Mer = iHN(5)
        Jup = iHN(6)
        Ven = iHN(7)
        Sat = iHN(8)
        Rah = iHN(9)
        Ket = iHN(10)

        PrintBhavaSpastaAndChalitKundli()
    End Sub

    ' VB6: PrintBhavaSpastaAndChalitKundli
    Private Sub PrintBhavaSpastaAndChalitKundli()
        Dim iCol As Integer, sLine As String, sLine1 As String

        PrintTopMargin6Rows()
        PrintTxtCentered50(sCompanyName)
        tt("")

        PrintTxtCentered50("BHAVA SPASTA")
        PrintTxtCentered50("============")
        tt("")
        tt("")
        tt(Space(iSp + 15) & "BHAVA MADHYA" & Space(15) & "BHAVA SANDHI")
        tt(Space(iSp + 15) & "============" & Space(15) & "============")
        tt("")

        For Z = 1 To 12
            dX = FNQ(dBhavSpasta(Z * 2))
            Txt = Space(iSp + 10) & Ql(sHouseName(Z * 2), 10) & Format_RAKV(dX)
            dX = FNQ(dBhavSpasta(Z * 2 + 1))
            Txt = Txt & Space(5) & Ql("SANDHI", 10) & Format_RAKV(dX)
            tt(Txt)
            Txt = ""
        Next

        tt("")
        tt("")
        tt("")
        PrintTxtCentered50("CHALIT CHAKRA")
        PrintTxtCentered50("=============")
        tt(Print_Kundli_Sng())

        iLM = 10
        iDescM = 15
        iSp = 10
        iLnl = 82
        sLine = "" : sLine1 = ""

        tt("")
        Print_Title_and_Line_of_7plts("KRANTI (DECLINATION) AND SHAR (LATITUDE)")

        For iCol = 2 To 8
            sLine = sLine & Ql(Kla(FNDM(dDCL(iCol))), iSp)
            sLine1 = sLine1 & Ql(Kla(FNDM(dLTP(iCol))), iSp)
        Next

        tt(Space(iLM) & Ql("KRANTI", iDescM) & sLine)
        tt(Space(iLM) & Ql("SHAR", iDescM) & sLine1)
        tt(Space(iLM) & StrDup(iLnl, "-"))
        Print_NewPage()
    End Sub

    ' VB6: FnBhava_Calc
    Private Function FnBhava_Calc() As String
        Dim dSasthyans As Double, dBhav As Double
        Dim dNhouse As Double

        dSasthyans = FNR(dPlt(1) - dPlt(11), 360)
        dSasthyans = dSasthyans / 3

        dNhouse = 10
        Do While dNhouse < 13
            dBhav = (dNhouse - 10) * dSasthyans + dPlt(11)
            dBhav = FNR(dBhav, 360)
            dBhavSpasta(FNTGR(dNhouse * 2)) = dBhav
            dBhavSpasta(FNTGR((dNhouse - 6) * 2)) = dBhav + 180
            If dBhavSpasta(FNTGR((dNhouse - 6) * 2)) > 360 Then
                dBhavSpasta(FNTGR((dNhouse - 6) * 2)) = dBhavSpasta(FNTGR((dNhouse - 6) * 2)) - 360
            End If
            dNhouse = CSng(dNhouse + 0.5)
        Loop

        dSasthyans = 60 - dSasthyans
        dNhouse = 1
        Do While dNhouse < 4
            dBhav = (dNhouse - 1) * dSasthyans + dPlt(1)
            dBhavSpasta(FNTGR(dNhouse * 2)) = FNR(dBhav, 360)
            dBhavSpasta(FNTGR((dNhouse + 6) * 2)) = dBhavSpasta(FNTGR(dNhouse * 2)) + 180
            If dBhavSpasta(FNTGR((dNhouse + 6) * 2)) > 360 Then
                dBhavSpasta(FNTGR((dNhouse + 6) * 2)) = dBhavSpasta(FNTGR((dNhouse + 6) * 2)) - 360
            End If
            dNhouse = dNhouse + 0.5
        Loop

        FnBhava_Calc = "Result stored in Array dBhavSpasta(25)"
    End Function

    ' VB6: Grah_In_Bhav_Bal
    Private Sub Grah_In_Bhav_Bal()
        Dim Plt As Integer, iHsNum As Integer, Hs24 As Integer
        Dim dGrhInBhvBal As Double, dDiff As Double, dX As Double

        For Plt = 2 To 8
            For Hs24 = 2 To 24 Step 2
                iHsNum = iHsNum + 1
                If iHsOfPlt(Plt) = iHsNum Then
                    dDiff = dBhavSpasta(Hs24) - dPlt(Plt)
                    If Math.Abs(dDiff) > 60 Then dDiff = dDiff + 360
                    If dDiff < 0 Then
                        dX = dBhavSpasta(Hs24 + 1) - dBhavSpasta(Hs24 - 1)
                        sArohiAvrohi(Plt) = "Avrohi"
                        dGrhInBhvBal = 60 - Math.Abs(dDiff) * 60 / (dX / 2)
                    Else
                        sArohiAvrohi(Plt) = "Arohi"
                        dGrhInBhvBal = Math.Abs(dDiff - dX) / 2
                    End If
                    Exit For
                End If
            Next
            dDrstiBhavBal(Plt) = dDrstiBhavBal(Plt) + dGrhInBhvBal
            dDiff = 0 : dGrhInBhvBal = 0 : iHsNum = 0
        Next
    End Sub
End Module
