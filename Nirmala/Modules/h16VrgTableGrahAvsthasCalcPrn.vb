' VB6: h16VrgTableGrahAvsthasCalcPrn. Shodasha varga table and graha avasthas.

Public Module h16VrgTableGrahAvsthasCalcPrn
    Private iPlt As Integer

    ' VB6: Varg16_Table_Printing
    Public Sub Varg16_Table_Printing()
        Dim iVrg As Integer

        PrintTopMargin6Rows()
        Print_Title_and_Line_of_9plts("SHODASHA VARGA TABLE")
        iSp = 4
        iX = 0

        For iVrg = 1 To 16
            ' 1-based rashi numbers (1=Mesha .. 12=Meena), aligned to SUR..KET (indices 2..10).
            ' Qr appends a trailing space before Right(..., width), so width=3 preserves 2-digit signs (10..12).
            sX = Choose(iVrg, "RASHI", "HORA", "DRESHKANA", "CHATURTHAMSHA", "SAPTAMSHA", "NAVAMSHA", "DASMAMSHA", "DWADSHAMSHA", "TRISHAMSA(D-30)",
                "SODSHAMSHA(D-16)", "VIMSHAMSHA", "SIDHAMSA", "BHAMSHAMSHA", "KHAVEDAMSHA(D-40)", "AKASVEDAMSHA(D-45)", "SHASTAYAMSHA")
            Txt = Space(iLM) & Ql(sX, 18)
            For iPlt = 2 To 10
                Dim signNo = iSodsVrg(iVrg, iPlt)
                If signNo < 1 OrElse signNo > 12 Then signNo = 0
                If iPlt = 2 Then
                    Txt = Txt & Qr(CStr(signNo), 3)
                Else
                    Txt = Txt & Space(iSp) & Qr(CStr(signNo), 3)
                End If
            Next
            tt(Txt)
        Next

        tt(Space(iLM) & StrDup(iLnl, "-"))
        tt("")
        tt("")

        Txt = ""
        For iVrg = 2 To 16
            For iPlt = 2 To 8
                dX = FNFR(dPlt(iPlt) / 30) * 30
                iY = iSodsVrg(iVrg, iPlt) Mod 2
                Select Case iVrg
                    Case 2
                        If iY = 0 Then
                            If dX <= 15 Then iX = 1 Else iX = 2
                        Else
                            If dX > 15 Then iX = 1 Else iX = 2
                        End If
                        Txt = Txt & " " & sPltNam(iPlt) & "=" & Choose(iX, "Pitar", "Deviyan")
                    Case 3
                        iX = CInt(dX / 10 + 0.5)
                        Txt = Txt & " " & sPltNam(iPlt) & "=" & Choose(iX, "Narad", "Agastya", "Durvasa")
                    Case 4
                        iX = CInt(dX / 7.5 + 0.5)
                        Txt = Txt & " " & sPltNam(iPlt) & "=" & Choose(iX, "Sanak", "Sanandan", "SanatKumar", "Sanatan")
                    Case 5
                        iX = CInt(dX / 4.28563888888889 + 0.5)
                        Txt = Txt & " " & sPltNam(iPlt) & "=" & Choose(iX, "Ksar", "Ksheer", "Dadhi", "Aajya", "Iksuras", "Madya", "ShudhJal")
                    Case 6
                        iX = CInt(dX / 3.33333333333333 + 0.5)
                        Txt = Txt & " " & sPltNam(iPlt) & "=" & Choose(iX, "Dev", "Nar", "Rakshas", "Dev", "Nar", "Rakshas", "Dev", "Nar", "Rakshas")
                    Case 7
                        iX = CInt(dX / 3 + 0.5)
                        If iY = 0 Then iX = 10 - iX + 1
                        Txt = Txt & " " & sPltNam(iPlt) & "=" & Choose(iX, "Inder", "Agani", "Yama", "Rakshas", "Varun", "Maruta", "Kuber", "Ishan", "Brahma", "Anant")
                    Case 8
                        iX = CInt(dX / 2.5 + 0.5)
                        Txt = Txt & " " & sPltNam(iPlt) & "=" & Choose(iX, "Ganesh", "Aswini", "Yam", "Ahi", "Ganesh", "Aswini", "Yam", "Ahi", "Ganesh", "Aswini", "Yam", "Ahi")
                    Case 9
                        dY = FNR(dPlt(iPlt), 60)
                        Select Case dY
                            Case Is <= 5 : sX = "Vanhi"
                            Case Is <= 10 : sX = "Vayu"
                            Case Is <= 18 : sX = "Inder"
                            Case Is <= 25 : sX = "Dhanad"
                            Case Is <= 30 : sX = "Jalad"
                            Case Is <= 35 : sX = "Jalad"
                            Case Is <= 42 : sX = "Dhanad"
                            Case Is <= 50 : sX = "Inder"
                            Case Is <= 55 : sX = "Vayu"
                            Case Is <= 60 : sX = "Vanhi"
                        End Select
                        Txt = Txt & " " & sPltNam(iPlt) & "=" & sX
                    Case 10
                        iX = CInt(dX / 1.875 + 0.5)
                        If iY = 0 Then iX = 10 - iX + 1
                        Txt = Txt & " " & sPltNam(iPlt) & "=" & Choose(iX, "Brahma", "Vishnu", "Shiv", "Surya", "Brahma", "Vishnu", "Shiv", "Surya", "Brahma", "Vishnu", "Shiv", "Surya", "Brahma", "Vishnu", "Shiv", "Surya")
                    Case 11
                        iX = CInt(dX / 1.5 + 0.5)
                        If iY = 1 Then
                            Txt = Txt & " " & sPltNam(iPlt) & "=" & Choose(iX, "Kali", "Gauri", "Jaya", "Luxmi", "Vijya", "Vimla", "Sati", "Tara", "Jwalamukhi", "Shweta", "Lalita", "Bagla", "Prtyngira", "Shachi", "Raudri", "Bhawani", "Varda", "Jaya", "Tripura", "Sumukhi")
                        Else
                            Txt = Txt & " " & sPltNam(iPlt) & "=" & Choose(iX, "Daya", "Medha", "Chhinshis", "Pisachini", "Dhumavati", "Matangi", "Bala", "Bhadra", "Aruna", "Anala", "Pingla", "Chhuchhuka", "Ghora", "Varahi", "Vaisnvi", "Sita", "Bhuvnesri", "Bhairvi", "Mangla", "Aprajita")
                        End If
                    Case 12
                        iX = CInt(dX / 1.25 + 0.5)
                        If iY = 0 Then iX = 10 - iX + 1
                        Txt = Txt & " " & sPltNam(iPlt) & "=" & Choose(iX, "Skand", "Pasudhar", "Anal", "Visvak", "Bhag", "Mitar", "Yam", "Antak", "VrisDhwaj", "Govind", "Madan", "Bhim", "Skand", "Pasudhar", "Anal", "Visvak", "Bhag", "Mitar", "Yam", "Antak", "VrisDhwaj", "Govind", "Madan", "Bhim")
                    Case 13
                        iX = CInt(dX / 1.11111111111111 + 0.5)
                        Txt = Txt & " " & sPltNam(iPlt) & "=" & Choose(iX, "Aswini", "Yam", "Agni", "Brahma", "Chandar", "Shankar", "Aditi", "Jeev", "Ahi", "Pitar", "Bhag", "Aryama", "Ark", "Tvasta", "Vayu", "Sakragni", "Mitar", "Vasav", "Nirrati", "Udak", "Visvedev", "Govind", "Vasu", "Varun", "Ajpat", "Ahirbudhany", "Poosa")
                    Case 14
                        iX = CInt(dX / 0.75 + 0.5)
                        Txt = Txt & " " & sPltNam(iPlt) & "=" & Choose(iX, "Vishnu", "Chandar", "Mrichi", "Tvasta", "Dhata", "Shiv", "Ravi", "Yam", "Yakshesh", "Gandarv", "Kaal", "Varun", "Vishnu", "Chandar", "Mrichi", "Tvasta", "Dhata", "Shiv", "Ravi", "Yam", "Yakshesh", "Gandarv", "Kaal", "Varun", "Vishnu", "Chandar", "Mrichi", "Tvasta", "Dhata", "Shiv", "Ravi", "Yam", "Yakshesh", "Gandarv", "Kaal", "Varun", "Vishnu", "Chandar", "Mrichi", "Tvasta")
                    Case 15
                        iX = CInt(dX / 4.28563888888889 + 0.5)
                        iZ = iSodsVrg(iVrg, iPlt)
                        If iZ = 1 Or iZ = 4 Or iZ = 7 Or iZ = 10 Then
                            Txt = Txt & " " & sPltNam(iPlt) & "=" & Choose(iX, "Brahma", "Shankar", "Vishnu", "Brahma", "Shankar", "Vishnu", "Brahma", "Shankar", "Vishnu", "Brahma", "Shankar", "Vishnu", "Brahma", "Shankar", "Vishnu", "Brahma", "Shankar", "Vishnu", "Brahma", "Shankar", "Vishnu", "Brahma", "Shankar", "Vishnu", "Brahma", "Shankar", "Vishnu")
                        ElseIf iZ = 2 Or iZ = 5 Or iZ = 8 Or iZ = 11 Then
                            Txt = Txt & " " & sPltNam(iPlt) & "=" & Choose(iX, "Shankar", "Vishnu", "Brahma", "Shankar", "Vishnu", "Brahma", "Shankar", "Vishnu", "Brahma", "Shankar", "Vishnu", "Brahma", "Shankar", "Vishnu", "Brahma", "Shankar", "Vishnu", "Brahma", "Shankar", "Vishnu", "Brahma", "Shankar", "Vishnu", "Brahma", "Shankar", "Vishnu", "Brahma")
                        ElseIf iZ = 3 Or iZ = 6 Or iZ = 9 Or iZ = 12 Then
                            Txt = Txt & " " & sPltNam(iPlt) & "=" & Choose(iX, "Vishnu", "Brahma", "Shankar", "Vishnu", "Brahma", "Shankar", "Vishnu", "Brahma", "Shankar", "Vishnu", "Brahma", "Shankar", "Vishnu", "Brahma", "Shankar", "Vishnu", "Brahma", "Shankar", "Vishnu", "Brahma", "Shankar", "Vishnu", "Brahma", "Shankar", "Vishnu", "Brahma", "Shankar")
                        End If
                    Case 16
                        iX = CInt(dX / 0.5 + 0.5)
                        If iY = 0 Then iX = 10 - iX + 1
                        Txt = Txt & " " & sPltNam(iPlt) & "=" & Choose(iX, "Ghor", "Rakshas", "Dev", "Kuber", "Yaks", "Kinar", "Bhrast", "Kulghan", "Garal", "Agani", "Maya", "Purish", "Apanpati", "MrutvDans", "Kaal", "Ahibhag", "Amrit", "Chander", "Mridu", "Komal", "Heramb", "Brahm", "Vishnu", "Maheswar", "Dev", "Ardar", "Kalinash", "Ksitisvar", "Kamlakar", "Gulik", "Mrityu", "Kaal", "Davagni", "Ghor", "Yam", "Kantak", "Sudha", "Amrit", "PuranChandr", "VisPrdagdh", "Kulnash", "VansKsay", "Utpat", "Kaal", "Somya", "Komal", "Shital", "Dranstakra", "Indumukh", "Parvin", "Kalagni", "Dandayudh", "Nirmal", "Somya", "Karur", "Atishobh", "Sudha", "Pyodhish", "Bhraman", "Indurekha")
                End Select
            Next
            tt("Varg-" & CStr(iVrg) & " " & Txt)
            Txt = ""
        Next
    End Sub

    ' VB6: Graha_Avasthas_Calc_Printing
    Public Sub Graha_Avasthas_Calc_Printing()
        Dim iAvsta As Integer, iJ As Integer, iI As Integer
        Dim dPchar As Double
        Dim sNasrgik(9) As String, sBalyadi(9) As String, sJagrtadi(9) As String, sArohi(9) As String
        Dim sPravas(9) As String, sShaynAvas(12) As String, sDipatadi(9) As String
        Dim sCharadiList(9) As String, sCharadiResult(9) As String, sPRV(12) As String
        Dim iaNkt(9) As Integer, iaGN(9) As Integer, iaAvstha(9) As Integer

        iSp = 10
        For iAvsta = 2 To 9
            sNasrgik(iAvsta) = Choose(iAvsta, "Praud", "Nasta", "Kishor", "Tarun", "Kumar",
                "Vyask", "Yuva", "Varidh", "Vyovrid", "Vyovrid")
            sNasrgik(iAvsta) = Left(sNasrgik(iAvsta) & Space(iSp), iSp)

            iX = FNR(dPlt(iAvsta), 60)
            If iX <= 4 Then
                sBalyadi(iAvsta) = "Balya"
            ElseIf iX <= 12 Then
                sBalyadi(iAvsta) = "Kumar"
            ElseIf iX <= 18 Then
                sBalyadi(iAvsta) = "Yuva"
            ElseIf iX <= 24 Then
                sBalyadi(iAvsta) = "Vridh"
            ElseIf iX <= 30 Then
                sBalyadi(iAvsta) = "Mrita"
            ElseIf iX <= 36 Then
                sBalyadi(iAvsta) = "Mrita"
            ElseIf iX <= 42 Then
                sBalyadi(iAvsta) = "Vridh"
            ElseIf iX <= 48 Then
                sBalyadi(iAvsta) = "Yuva"
            ElseIf iX <= 54 Then
                sBalyadi(iAvsta) = "Kumar"
            ElseIf iX <= 60 Then
                sBalyadi(iAvsta) = "Balya"
            End If
            sBalyadi(iAvsta) = Left(sBalyadi(iAvsta) & Space(iSp), iSp)

            iX = CInt(FNR(dPlt(iAvsta), 60))
            If iX <= 10 Then
                sJagrtadi(iAvsta) = "Jagrat"
            ElseIf iX <= 20 Then
                sJagrtadi(iAvsta) = "Swapna"
            ElseIf iX <= 30 Then
                sJagrtadi(iAvsta) = "Suspat"
            ElseIf iX <= 40 Then
                sJagrtadi(iAvsta) = "Suspat"
            ElseIf iX <= 50 Then
                sJagrtadi(iAvsta) = "Swapna"
            ElseIf iX <= 60 Then
                sJagrtadi(iAvsta) = "Jagrat"
            End If
            sJagrtadi(iAvsta) = Left(sJagrtadi(iAvsta) & Space(iSp), iSp)

            Select Case iAvsta
                Case 2 : If dPlt(2) < 10 Or dPlt(2) > 190 Then sArohi(2) = "Arohi" Else sArohi(2) = "Avrohi"
                Case 3 : If dPlt(3) < 33 Or dPlt(3) > 213 Then sArohi(3) = "Arohi" Else sArohi(3) = "Avrohi"
                Case 4 : If dPlt(4) < 298 Or dPlt(4) > 118 Then sArohi(4) = "Arohi" Else sArohi(4) = "Avrohi"
                Case 5 : If dPlt(5) < 165 Or dPlt(5) > 345 Then sArohi(5) = "Arohi" Else sArohi(5) = "Avrohi"
                Case 6 : If dPlt(6) < 95 Or dPlt(6) > 275 Then sArohi(6) = "Arohi" Else sArohi(6) = "Avrohi"
                Case 7 : If dPlt(7) < 357 Or dPlt(6) > 177 Then sArohi(7) = "Arohi" Else sArohi(7) = "Avrohi"
                Case 8 : If dPlt(8) < 200 Or dPlt(8) > 20 Then sArohi(8) = "Arohi" Else sArohi(8) = "Avrohi"
                Case 9 : If dPlt(9) < 90 Or dPlt(8) > 270 Then sArohi(9) = "Arohi" Else sArohi(9) = "Avrohi"
            End Select
            sArohi(iAvsta) = Left(sArohi(iAvsta) & Space(iSp), iSp)

            sCharadiList(iAvsta) = Left(Choose(iAvsta, "", "Atam", "Amatya", "Bhratr", "Matri",
                "Putra", "Gyati", "Istri", "Pitri") & Space(iSp), iSp)

            For iJ = 2 To 9
                dPchar = dPlt(iJ)
                iX = 2
                For iI = 2 To 9
                    If dPchar >= dPlt(iI) Then GoTo Read_Next_PltChr
                    iX = iX + 1
Read_Next_PltChr:
                Next
                sCharadiResult(iJ) = sCharadiList(iX)
            Next

            For Z = 1 To 12
                sPRV(Z) = Choose(Z, "Pravas", "Nasta", "Mrit", "Jaya",
                    "Hasya", "Rati", "Mud", "Supat",
                    "Bhukat", "Javar", "Kamp", "Sthir")
            Next
            iX = FNR(FNFR(dPlt(iAvsta) / 30) * 30 / 2.5 + 1, 12)
            If iX = 0 Then iX = 12
            sPravas(iAvsta) = sPRV(iX)
            sPravas(iAvsta) = Left(sPravas(iAvsta) & Space(iSp), iSp)

            For Z = 1 To 12
                sShaynAvas(Z) = Left(Choose(Z, "Shyan", "Upvesn", "Ntrpani", "Prkasn",
                    "Gaman", "Agman", "Sahavas", "Agam",
                    "Bhojan", "Nrtlips", "Kautik", "Nidra") & Space(iSp), iSp)
            Next
            iaNkt(iAvsta) = CInt(FNTGR(3 / 40 * (dPlt(iAvsta)) + 1))
            iaGN(iAvsta) = CInt(FNR(FNTGR(FNFR(dPlt(iAvsta) / 30) * 30 / 3.333 + 1), 12))
            iaAvstha(iAvsta) = CInt(FNR((iaNkt(3) * iAvsta - 1 * iaGN(iAvsta) + iaNkt(3) + CInt(dBirthIstKalGp) + FNTGR(dPltS(1)) + 1), 12))
            If iaAvstha(iAvsta) = 0 Then iaAvstha(iAvsta) = 12
            sShaynAvas(iAvsta) = sShaynAvas(iaAvstha(iAvsta))
        Next

        For Z = 1 To 10
            iRasi(Z) = FNTGR(FNQ(dPlt(Z))) + 1
        Next
        Uchadi_Avasthas()

        For Z = 2 To 9
            If iRasi(Z) = 1 Or iRasi(Z) = 8 Or iRasi(Z) = 10 Or iRasi(Z) = 11 Then
                sDipatadi(Z) = "Khal   "
            ElseIf iRasi(Z) = 3 Or iRasi(Z) = 3 Or iRasi(Z) = 6 Or iRasi(Z) = 9 Or iRasi(Z) = 12 Or iRasi(Z) = 2 Or iRasi(Z) = 7 Then
                sDipatadi(Z) = "Shant  "
            End If
            Select Case sUchhadi_Avstha(Z)
                Case "Ucha" : sDipatadi(Z) = "Dipat"
                Case "Neecha" : sDipatadi(Z) = "Deen"
                Case "Swa" : sDipatadi(Z) = "Swast"
                Case "Mitra" : sDipatadi(Z) = "Harshit"
                Case "Satru" : sDipatadi(Z) = "AtiDuki"
            End Select
            If iUA(Z) = 1 Then sDipatadi(Z) = "Krodhi"
            If Z = 4 Or Z = 8 Then
            Else
                If iRasi(Z) = iRasi(4) Or iRasi(Z) = iRasi(8) Then sDipatadi(Z) = "Vikal"
            End If
            sDipatadi(Z) = Left(sDipatadi(Z) & Space(iSp), iSp)
        Next

        iLM = 5
        Txt = "" : Txt1 = ""
        tt("")
        tt("")
        tt("")
        PrintTxtCentered50("VARIOUS AVASTHAS ETC.OF PLANETS")
        PrintTxtCentered50("===============================")
        tt("")
        iSp = 10
        iLnl = 87
        For Z = 1 To 9
            Txt = Txt & Left(Choose(Z, "AVSTH", "SUR", "CHN", "MGL", "BUD", "GUR", "SUK", "SAN", "RAH") & Space(iSp), iSp)
        Next
        tt(Space(iLM) & Txt)
        tt(Space(iLM) & StrDup(iLnl, "-"))
        Txt = "" : Txt1 = ""

        For iAvsta = 1 To 9
            Txt1 = Left(Choose(iAvsta, "NATRL", "BALYA", "JAGRT", "AROHI", "CHAR", "STHIR", "PRAVAS", "SHAYAN", "DIPAT") & Space(iSp), iSp)
            Select Case iAvsta
                Case 1 : For iPlt = 2 To 9 : Txt = Txt & sNasrgik(iPlt) : Next
                Case 2 : For iPlt = 2 To 9 : Txt = Txt & sBalyadi(iPlt) : Next
                Case 3 : For iPlt = 2 To 9 : Txt = Txt & sJagrtadi(iPlt) : Next
                Case 4 : For iPlt = 2 To 9 : Txt = Txt & sArohi(iPlt) : Next
                Case 5 : For iPlt = 2 To 9 : Txt = Txt & sCharadiResult(iPlt) : Next
                Case 6 : For iPlt = 2 To 9 : Txt = Txt & sCharadiList(iPlt) : Next
                Case 7 : For iPlt = 2 To 9 : Txt = Txt & sPravas(iPlt) : Next
                Case 8 : For iPlt = 2 To 9 : Txt = Txt & sShaynAvas(iPlt) : Next
                Case 9 : For iPlt = 2 To 9 : Txt = Txt & sDipatadi(iPlt) : Next
            End Select
            tt(Space(iLM) & Txt1 & Txt)
            Txt = ""
        Next
        tt(Space(iLM) & StrDup(iLnl, "-"))
        Print_NewPage()
    End Sub
End Module
