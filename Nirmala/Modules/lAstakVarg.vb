' VB6: lAstakVarg. Ashtakavarga tables, trikona, ekadhipatya, and pinda.

Public Module lAstakVarg

    Private iQ As Integer
    Private X As Integer, Y As Integer, iGr As Integer

    Private sTkSdn(12) As String, sEkSdn(9) As String
    Private iTkSdn(12) As Integer, iEkSdn(12) As Integer, RGY(12) As Integer
    Private iRM_Lst(12) As Integer, iGrPndLst(9) As Integer

    ' VB6: Astak_Varg
    Public Sub Astak_Varg()
        Dim sRekha(9, 9) As String, sGrSeRekha(9, 9) As String, sAVgen(9) As String

        Dim iGr As Integer, iRs As Integer, iPlt8Vrg As Integer, iPlt As Integer, Z As Integer
        Dim sText As String
        Dim iRsiPind(8) As Integer, iGrhPind(8) As Integer, iRsiPindTot(8) As Integer, iGrhPindTot(8) As Integer

        Dim iTot8Vgen(9, 12) As Integer, iTotSrvAV(12) As Integer
        Dim iTkSdnTot(12) As Integer, iTotTkSdn(9, 12) As Integer
        Dim iEkSdnTot(9, 12) As Integer
        Dim sTotEachPltAV(9) As String

        iRasi(9) = iRasi(1)
        sPltNamFulHin(9) = "Lagna"

        iLM = 10
        iDescM = 15
        iSp = 6
        iLnl = 72

        sText = "Non_Parasar"

        sRekha(2, 2) = "110100111110"
        sRekha(2, 3) = "001001000110"
        sRekha(2, 4) = "110100111110"
        sRekha(2, 5) = "001011001111"
        sRekha(2, 6) = "000011001010"
        sRekha(2, 7) = "000001100001"
        sRekha(2, 8) = "110100111110"
        sRekha(2, 9) = "001101000111"
        sRekha(3, 2) = "001001110110"
        sRekha(3, 3) = "101001100110"
        sRekha(3, 4) = "011011001110"
        sRekha(3, 5) = "101110110110"
        sRekha(3, 6) = "100100110111"
        sRekha(3, 7) = "001110101110"
        sRekha(3, 8) = "001011000010"
        sRekha(3, 9) = "001001000110"
        sRekha(4, 2) = "001011000110"
        sRekha(4, 3) = "001001000010"
        sRekha(4, 4) = "110100110110"
        sRekha(4, 5) = "001011000010"
        sRekha(4, 6) = "000001000111"
        sRekha(4, 7) = "000001010011"
        sRekha(4, 8) = "100100111110"
        sRekha(4, 9) = "101001000110"
        sRekha(5, 2) = "000011001011"
        sRekha(5, 3) = "010101010110"
        sRekha(5, 4) = "110100111110"
        sRekha(5, 5) = "101011001111"
        sRekha(5, 6) = "000001010011"
        sRekha(5, 7) = "111110011010"
        sRekha(5, 8) = "110100111110"
        sRekha(5, 9) = "110101010110"
        sRekha(6, 2) = "111100111110"
        sRekha(6, 3) = "010010101010"
        sRekha(6, 4) = "110100110110"
        sRekha(6, 5) = "110111001110"
        sRekha(6, 6) = "111100110110"
        sRekha(6, 7) = "010011001110"
        sRekha(6, 8) = "001011000001"
        sRekha(6, 9) = "110111101110"
        sRekha(7, 2) = "000000010011"
        sRekha(7, 3) = "111110011011"
        sRekha(7, 4) = "001011001011"
        sRekha(7, 5) = "001011001010"
        sRekha(7, 6) = "000010011110"
        sRekha(7, 7) = "111110011110"
        sRekha(7, 8) = "001110011110"
        sRekha(7, 9) = "111110011010"
        sRekha(8, 2) = "110100110110"
        sRekha(8, 3) = "001001000010"
        sRekha(8, 4) = "001011000111"
        sRekha(8, 5) = "000001011111"
        sRekha(8, 6) = "000011000011"
        sRekha(8, 7) = "000001000011"
        sRekha(8, 8) = "001011000010"
        sRekha(8, 9) = "101101000110"
        sRekha(9, 2) = "001101000111"
        sRekha(9, 3) = "001001000110"
        sRekha(9, 4) = "101001000110"
        sRekha(9, 5) = "110101010110"
        sRekha(9, 6) = "110111101110"
        sRekha(9, 7) = "111110011010"
        sRekha(9, 8) = "101101000110"
        sRekha(9, 9) = "001001000110"

        If sText = "Varahamihira" Then
            sRekha(3, 6) = "110100110110"
        ElseIf sText = "Parasara" Then
            sRekha(2, 8) = "111100111010"
            sRekha(3, 3) = "101001101110"
            sRekha(3, 4) = "011011000110"
            sRekha(3, 6) = "110100110110"
            sRekha(3, 8) = "001011100010"
            sRekha(6, 8) = "101011000001"
            sRekha(7, 4) = "001101001011"
            sRekha(7, 5) = "001010000010"
        End If

        PrintTopMargin6Rows()
        PrintTxtCentered50(sCompanyName)
        PrintTxtCentered50("A S T A K    V A R G A    T A B L E")

        For iPlt = 2 To 9
            PrintTxtCentered50(sPltNamFulHin(iPlt) & " ASTAK VARG")
            Print_MeshadiRow_Lined()

            For iPlt8Vrg = 2 To 9
                iX = iRasi(iPlt8Vrg) - 1
                sGrSeRekha(iPlt, iPlt8Vrg) = Right(sRekha(iPlt, iPlt8Vrg), iX) & Left(sRekha(iPlt, iPlt8Vrg), 12 - iX)
                tt(Space(iLM) & Ql(sPltNamFulHin(iPlt8Vrg), iDescM) & sFormat(sGrSeRekha(iPlt, iPlt8Vrg)))
            Next iPlt8Vrg

            Txt = ""
            sAVgen(iPlt) = ""
            For iRs = 1 To 12
                iTot8Vgen(iPlt, iRs) = 0
                For iGr = 2 To 9
                    sGrSeRekha(iPlt, iGr) = Right(sRekha(iPlt, iGr), iRasi(iGr) - 1) & Left(sRekha(iPlt, iGr), (12 - iRasi(iGr) + 1))
                    iTot8Vgen(iPlt, iRs) = CInt(Mid(sGrSeRekha(iPlt, iGr), iRs, 1)) + iTot8Vgen(iPlt, iRs)
                Next iGr

                Txt = Txt & Right(Space(iSp - 2) & CStr(iTot8Vgen(iPlt, iRs)), 5)
                sTotEachPltAV(iPlt) = sTotEachPltAV(iPlt) & CStr(iTot8Vgen(iPlt, iRs)) & Space(iSp - 2)
            Next iRs

            tt(Space(iLM) & StrDup(iLnl, "-"))
            tt(Space(iLM) & Ql("TOTAL", iDescM - 4) & Txt)
            tt(Space(iLM) & StrDup(iLnl, "-"))

            If iPlt = 5 Or iPlt = 9 Then
                Print_NewPage()
                PrintTopMargin6Rows()
            End If
        Next iPlt

        PrintTxtCentered50("SARVASTAK VARG")
        tt(Space(iLM) & StrDup(iLnl, "-"))
        Print_MeshadiRow_Lined()

        Txt = ""
        For iRs = 2 To 9
            tt(Space(iLM) & Ql(sPltNamFulHin(iRs), iDescM) & sTotEachPltAV(iRs))
        Next iRs

        Txt = ""
        For iRs = 1 To 12
            iTotSrvAV(iRs) = iTot8Vgen(2, iRs) + iTot8Vgen(3, iRs) + iTot8Vgen(4, iRs) + iTot8Vgen(5, iRs) + iTot8Vgen(6, iRs) + iTot8Vgen(7, iRs) + iTot8Vgen(8, iRs) + iTot8Vgen(9, iRs)
            Txt = Txt & Right(Space(iSp - 2) & Str(iTotSrvAV(iRs)), 5)
        Next iRs

        tt(Space(iLM) & StrDup(iLnl, "-"))
        tt(Space(iLM) & Ql("TOTAL", iDescM - 4) & Txt)
        tt(Space(iLM) & StrDup(iLnl, "-"))

        Txt = ""
        sTxt = ""

        tt("")
        PrintTxtCentered50("TRIKONA SODHAN")
        tt(Space(iLM) & StrDup(iLnl, "-"))
        Print_MeshadiRow_Lined()

        For iGr = 2 To 9
            sTkSdn(iGr) = TrikonSodhan_NorthIndian(sTotEachPltAV(iGr))
            tt(Space(iLM) & Ql(sPltNamFulHin(iGr), iDescM - 4) & sTkSdn(iGr))
        Next iGr
        Tx = Tx & sTxt

        Txt = ""
        sTxt = ""

        For iGr = 2 To 9
            For iQ = 1 To 12
                iTkSdn(iQ) = CInt(Mid(sTkSdn(iGr), iQ * 5, 1))
                iTotTkSdn(iGr, iQ) = iTkSdn(iQ)
            Next iQ
        Next iGr

        For iRs = 1 To 12
            iTotSrvAV(iRs) = iTotTkSdn(2, iRs) + iTotTkSdn(3, iRs) + iTotTkSdn(4, iRs) + iTotTkSdn(5, iRs) + iTotTkSdn(6, iRs) + iTotTkSdn(7, iRs) + iTotTkSdn(8, iRs) + iTotTkSdn(9, iRs)
            Txt = Txt & Right(Space(iSp) & Str(iTotSrvAV(iRs)), 5)
        Next iRs

        tt(Space(iLM) & StrDup(iLnl, "-"))
        tt(Space(iLM) & Ql("TOTAL", iDescM - 4) & Txt)
        tt(Space(iLM) & StrDup(iLnl, "-"))

        Txt = ""
        sTxt = ""

        tt("")
        PrintTxtCentered50("EKADHIPATYA SODHAN")
        tt(Space(iLM) & StrDup(iLnl, "-"))
        Print_MeshadiRow_Lined()

        For Z = 1 To 12
            If Z = iRasi(2) Or Z = iRasi(3) Or Z = iRasi(4) Or Z = iRasi(5) Or Z = iRasi(6) Or Z = iRasi(7) Or Z = iRasi(8) Then
                RGY(Z) = 1
            End If
        Next Z

        For iGr = 2 To 9
            If sText = "Parasara" Then
                Txt = EkdPtySodhan_Parasar(sTkSdn(iGr))
            ElseIf sText = "Non_Parasar" Then
                Txt = EkdPtySodhan_Non_Parasar(sTkSdn(iGr))
            End If

            sEkSdn(iGr) = Txt
            tt(Space(iLM) & Ql(sPltNamFulHin(iGr), iDescM) & Trim(Txt))
        Next iGr

        Txt = ""
        sTxt = ""

        For iGr = 2 To 9
            For iQ = 1 To 12
                iEkSdn(iQ) = CInt(Mid(sEkSdn(iGr), iQ * 5, 1))
                iEkSdnTot(iGr, iQ) = iEkSdn(iQ)
            Next iQ
        Next iGr

        For iRs = 1 To 12
            iTotSrvAV(iRs) = iEkSdnTot(2, iRs) + iEkSdnTot(3, iRs) + iEkSdnTot(4, iRs) + iEkSdnTot(5, iRs) + iEkSdnTot(6, iRs) + iEkSdnTot(7, iRs) + iEkSdnTot(8, iRs) + iEkSdnTot(9, iRs)
            Txt = Txt & Right(Space(iSp) & Str(iTotSrvAV(iRs)), 5)
        Next iRs

        tt(Space(iLM) & StrDup(iLnl, "-"))
        tt(Space(iLM) & Ql("TOTAL", iDescM - 4) & Txt)
        tt(Space(iLM) & StrDup(iLnl, "-"))

        iGrPndLst(2) = 5 : iGrPndLst(3) = 5 : iGrPndLst(4) = 8
        iGrPndLst(5) = 5 : iGrPndLst(6) = 10 : iGrPndLst(7) = 7
        iGrPndLst(8) = 5

        iRM_Lst(1) = 7 : iRM_Lst(2) = 10 : iRM_Lst(3) = 8
        iRM_Lst(4) = 4 : iRM_Lst(5) = 10 : iRM_Lst(6) = 5
        iRM_Lst(7) = 7 : iRM_Lst(8) = 8 : iRM_Lst(9) = 9
        iRM_Lst(10) = 5 : iRM_Lst(11) = 11 : iRM_Lst(12) = 12

        For iGr = 2 To 8
            Txt = Pind_Sodhan(sEkSdn(iGr))
            iRsiPind(iGr) = CInt(Mid(Txt, 1, InStr(Txt, ",") - 1))
            iGrhPind(iGr) = CInt(Mid(Txt, InStr(Txt, ",") + 1))
            iRsiPindTot(iGr) = iRsiPind(iGr) + iGrhPind(iGr)
        Next iGr

        iDescM = 12
        iSp = 10
        iLnl = 82

        Print_Title_and_Line_of_7plts("PIND SADHAN")

        Txt = ""
        sTxt = ""
        sTxt1 = ""
        For iGr = 2 To 8
            Txt = Txt & Qr(CStr(iRsiPind(iGr)), iSp)
            sTxt = sTxt & Qr(CStr(iGrhPind(iGr)), iSp)
            sTxt1 = sTxt1 & Qr(CStr(iRsiPindTot(iGr)), iSp)
        Next iGr

        tt(Space(iLM) & Ql("RASI PIND", iDescM - 1) & Txt)
        tt(Space(iLM) & Ql("GRAHA PIN", iDescM - 1) & sTxt)
        tt(Space(iLM) & StrDup(iLnl, "-"))
        tt(Space(iLM) & Ql("TOTAL PIND", iDescM - 1) & sTxt1)
        tt(Space(iLM) & StrDup(iLnl, "-"))

        Print_NewPage()
    End Sub

    ' VB6: Print_MeshadiRow_Lined
    Private Sub Print_MeshadiRow_Lined()
        tt(Space(iLM) & "RASIs --->    Mes  Vrs  Mit  Krk  Sim  Kan  Tul  Vrk  Dhn  Mkr  Kum  Min")
        tt(Space(iLM) & StrDup(iLnl, "-"))
    End Sub

    ' VB6: sFormat
    Private Function sFormat(ByVal sT As String) As String
        Dim X As Integer, YY As Integer
        Txt = ""
        For X = 1 To 12
            YY = CInt(Mid(sT, X, 1))
            Txt = Txt & "    " & CStr(YY)
        Next X
        sFormat = Trim(Txt)
    End Function

    ' VB6: TrikonSodhan_NorthIndian
    Private Function TrikonSodhan_NorthIndian(ByVal sSarv8each As String) As String
        Dim iRsTikri As Integer, iTkSdnC(12) As Integer
        Dim iLowest As Integer
        iSp = 4
        sSarv8each = Space(iSp) & sSarv8each

        For iQ = 1 To 12
            iTkSdnC(iQ) = CInt(Mid(sSarv8each, iQ * 5, 1))
        Next iQ

        For iRsTikri = 1 To 4
            If iTkSdnC(iRsTikri) >= iTkSdnC(4 + iRsTikri) Then
                iLowest = iTkSdnC(4 + iRsTikri)
            Else
                iLowest = iTkSdnC(iRsTikri)
            End If

            If iLowest > iTkSdnC(8 + iRsTikri) Then
                iLowest = iTkSdnC(8 + iRsTikri)
            Else
                iLowest = iLowest
            End If

            iTkSdn(iRsTikri) = iTkSdnC(iRsTikri) - iLowest
            iTkSdn(4 + iRsTikri) = iTkSdnC(4 + iRsTikri) - iLowest
            iTkSdn(8 + iRsTikri) = iTkSdnC(8 + iRsTikri) - iLowest
            iLowest = 0
        Next iRsTikri

        Txt = ""
        For iQ = 1 To 12
            Txt = Txt & Space(iSp) & CStr(iTkSdn(iQ))
        Next iQ

        TrikonSodhan_NorthIndian = Txt
    End Function

    ' VB6: TrikonSodhan_HoraRatan
    Private Function TrikonSodhan_HoraRatan(ByVal sSarv8each As String) As String
        Dim iRsTikri As Integer, iTkSdnC(12) As Integer
        Dim iLowest As Integer
        iSp = 4
        sSarv8each = Space(iSp) & sSarv8each

        For iQ = 1 To 12
            iTkSdnC(iQ) = CInt(Mid(sSarv8each, iQ * 5, 1))
        Next iQ

        For iRsTikri = 1 To 4
            If iTkSdnC(iRsTikri) >= iTkSdnC(4 + iRsTikri) Then
                iLowest = iTkSdnC(4 + iRsTikri)
            Else
                iLowest = iTkSdnC(iRsTikri)
            End If

            If iLowest > iTkSdnC(8 + iRsTikri) Then
                iLowest = iTkSdnC(8 + iRsTikri)
            Else
                iLowest = iLowest
            End If

            iTkSdn(iRsTikri) = iLowest
            iTkSdn(4 + iRsTikri) = iLowest
            iTkSdn(8 + iRsTikri) = iLowest
            iLowest = 0
        Next iRsTikri

        Txt = ""
        For iQ = 1 To 12
            Txt = Txt & Space(iSp) & CStr(iTkSdn(iQ))
        Next iQ

        TrikonSodhan_HoraRatan = Txt
    End Function

    ' VB6: EkdPtySodhan_Parasar
    Private Function EkdPtySodhan_Parasar(ByVal sTkSdn As String) As String
        Txt = ""

        For iQ = 1 To 12
            iTkSdn(iQ) = CInt(Mid(sTkSdn, iQ * 5, 1))
        Next iQ

        For Z = 1 To 5
            X = CInt(Choose(Z, 1, 2, 3, 9, 10))
            Y = CInt(Choose(Z, 8, 7, 6, 12, 11))

            If iTkSdn(X) = 0 Or iTkSdn(Y) = 0 Then
                iEkSdn(X) = 0 : iEkSdn(Y) = 0
                GoTo Bef_Z_Ekd
            End If

            If RGY(X) = 0 And RGY(Y) = 0 Then
                If iTkSdn(X) = iTkSdn(Y) Then
                    iEkSdn(X) = 0
                    iEkSdn(Y) = 0
                ElseIf iTkSdn(X) <> iTkSdn(Y) Then
                    If iTkSdn(X) > iTkSdn(Y) Then
                        iX = iTkSdn(X) - iTkSdn(Y)
                        iEkSdn(X) = iX
                        iEkSdn(Y) = iTkSdn(Y)
                    Else
                        iX = iTkSdn(Y) - iTkSdn(X)
                        iEkSdn(Y) = iX
                        iEkSdn(X) = iTkSdn(X)
                    End If
                End If
            ElseIf RGY(X) = 1 And RGY(Y) = 1 Then
                iEkSdn(X) = iTkSdn(X)
                iEkSdn(Y) = iTkSdn(Y)
            ElseIf (RGY(X) = 1 And RGY(Y) = 0) Or (RGY(X) = 0 And RGY(Y) = 1) Then
                If iTkSdn(X) = iTkSdn(Y) Then
                    If RGY(X) = 0 Then
                        iEkSdn(X) = 0
                        iEkSdn(Y) = iTkSdn(Y)
                    Else
                        iEkSdn(Y) = 0
                        iEkSdn(X) = iTkSdn(Y)
                    End If
                ElseIf iTkSdn(X) > iTkSdn(Y) Then
                    If RGY(X) = 0 Then
                        iX = iTkSdn(X) - iTkSdn(Y)
                        iEkSdn(X) = iX
                        iEkSdn(Y) = iTkSdn(Y)
                    Else
                        iX = iTkSdn(Y) - iTkSdn(X)
                        iEkSdn(Y) = iX
                        iEkSdn(X) = iTkSdn(X)
                    End If
                ElseIf iTkSdn(X) < iTkSdn(Y) Then
                    If RGY(X) = 0 Then
                        iX = iTkSdn(X) - iTkSdn(Y)
                        iEkSdn(X) = iX
                        iEkSdn(Y) = iTkSdn(Y)
                    Else
                        iX = iTkSdn(Y) - iTkSdn(X)
                        iEkSdn(Y) = iX
                        iEkSdn(X) = iTkSdn(X)
                    End If
                End If
            End If

            iEkSdn(4) = iTkSdn(4)
            iEkSdn(5) = iTkSdn(5)
Bef_Z_Ekd:
        Next Z

        For iQ = 1 To 12
            Txt = Txt & Space(iSp) & CStr(iEkSdn(iQ))
        Next iQ

        EkdPtySodhan_Parasar = Txt
    End Function

    ' VB6: EkdPtySodhan_Non_Parasar
    Private Function EkdPtySodhan_Non_Parasar(ByVal sTkSdn As String) As String
        Txt = ""

        For iQ = 1 To 12
            iTkSdn(iQ) = CInt(Mid(sTkSdn, iQ * 5, 1))
        Next iQ

        For Z = 1 To 5
            X = CInt(Choose(Z, 1, 2, 3, 9, 10))
            Y = CInt(Choose(Z, 8, 7, 6, 12, 11))

            If iTkSdn(X) = 0 Or iTkSdn(Y) = 0 Then
                iEkSdn(X) = iTkSdn(X)
                iEkSdn(Y) = iTkSdn(Y)
                GoTo Bef_Z_Ekd
            End If

            If RGY(X) = 0 And RGY(Y) = 0 Then
                If iTkSdn(X) = iTkSdn(Y) Then
                    iEkSdn(X) = 0
                    iEkSdn(Y) = 0
                ElseIf iTkSdn(X) <> iTkSdn(Y) Then
                    If iTkSdn(X) < iTkSdn(Y) Then
                        iEkSdn(X) = iTkSdn(X)
                        iEkSdn(Y) = iTkSdn(X)
                    Else
                        iEkSdn(Y) = iTkSdn(Y)
                        iEkSdn(X) = iTkSdn(Y)
                    End If
                End If
            ElseIf RGY(X) = 1 And RGY(Y) = 1 Then
                iEkSdn(X) = iTkSdn(X)
                iEkSdn(Y) = iTkSdn(Y)
            ElseIf (RGY(X) = 1 And RGY(Y) = 0) Or (RGY(X) = 0 And RGY(Y) = 1) Then
                If RGY(X) = 1 And RGY(X) = RGY(Y) Then
                    iEkSdn(X) = iTkSdn(X)
                    iEkSdn(Y) = 0
                ElseIf RGY(Y) = 1 And iTkSdn(X) = iTkSdn(Y) Then
                    iEkSdn(X) = 0
                    iEkSdn(Y) = iTkSdn(Y)
                ElseIf RGY(X) = 1 And iTkSdn(X) < iTkSdn(Y) Then
                    iEkSdn(X) = iTkSdn(X)
                    iEkSdn(Y) = iTkSdn(X)
                ElseIf RGY(Y) = 1 And iTkSdn(Y) < iTkSdn(X) Then
                    iEkSdn(Y) = iTkSdn(Y)
                    iEkSdn(X) = iTkSdn(Y)
                ElseIf RGY(X) = 0 And iTkSdn(X) < iTkSdn(Y) Then
                    iEkSdn(X) = 0
                    iEkSdn(Y) = iTkSdn(Y)
                ElseIf RGY(Y) = 0 And iTkSdn(Y) < iTkSdn(X) Then
                    iEkSdn(Y) = 0
                    iEkSdn(X) = iTkSdn(X)
                End If
            End If

            iEkSdn(4) = iTkSdn(4)
            iEkSdn(5) = iTkSdn(5)
Bef_Z_Ekd:
        Next Z

        For iQ = 1 To 12
            Txt = Txt & Space(iSp) & CStr(iEkSdn(iQ))
        Next iQ

        EkdPtySodhan_Non_Parasar = Txt
    End Function

    ' VB6: Pind_Sodhan. Local iX and iY shadow the globals. The return string carries both values.
    Private Function Pind_Sodhan(ByVal sEkdSdn As String) As String
        Dim iX As Integer, iY As Integer, iRs As Integer, iEkdSdn(12) As Integer

        Txt = ""
        For iQ = 1 To 12
            iEkdSdn(iQ) = CInt(Mid(sEkdSdn, iQ * 5, 1))
        Next iQ

        For iRs = 1 To 12
            iX = iX + iEkdSdn(iRs) * iRM_Lst(iRs)
            For iGr = 2 To 8
                If iRasi(iGr) = iRs Then
                    iY = iY + iEkdSdn(iRs) * iGrPndLst(iGr)
                End If
            Next iGr
        Next iRs

        Pind_Sodhan = CStr(iX) & "," & CStr(iY)
    End Function

    ' VB6: Q12. Te() stays empty, so the twelve columns are blank.
    Public Function Q12(ByVal Txt As String, ByVal Text As String) As String
        Dim Te(12) As String
        Q12 = Ql(Txt, iSp)
        For Z = 1 To 12
            Q12 = Q12 & Qr(Te(Z), iDescM)
        Next
    End Function
End Module
