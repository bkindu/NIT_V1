' VB6: oYogasWithGrammar.bas
Public Module oYogasWithGrammar
    Dim iGrhBal_Base(8) As Integer
    'General purpose
    Dim A As Integer, B As Integer, C As Integer, D As Integer
    Dim iA  As Integer, iB As Integer, iTb As Integer
    Dim iQ As Integer
    Dim iTithi_Num As Integer
    'RASHIS: Uchch, Neech, Own, Enemy, Neutral Rashi
    Dim U(10) As Integer, N(10) As Integer, O(10) As Integer, M(10) As Integer, S(10) As Integer
    Dim O1(10) As Integer, M1(10) As Integer, S1(10) As Integer
    Dim M2(10) As Integer, S2(10) As Integer
    Dim M3(10) As Integer, M4(10) As Integer, S3(10) As Integer, S4(10) As Integer
    Dim RU(10) As Integer, RN(10) As Integer, RA(10) As Integer, RSM(10) As Integer, RM(10) As Integer, RS(10) As Integer
    '(A) GRAMMAR OF PLANETS
    Dim GrhBal, GB_T(12), GB(8) As Double
    Dim iPlt As Integer, iH As Integer
    Dim RL(24) As Integer, PGRAH(10) As Integer, LG As Integer, R(10) As Integer
    Dim GrTkGrSeGhr(10, 10) As Integer, DH(12, 12) As Integer, BSD(12) As Integer
    Dim DG(10, 10) As Integer, SDH(12) As Integer, PDH(12) As Integer, PV(12, 12) As Integer
    Dim SDG(10) As Integer, PDG(10) As Integer
    Dim SK(10) As Integer, sT(10) As Integer, SP(10) As Integer, SU(10) As Integer
    Dim GrhInBhav(12) As Integer, HO As Integer, GrhRKYInBhav(12) As Integer, HOR As Integer
    '(B) GRAMMAR OF HOUSE
    Dim HsBal As Double, HB_T(12) As Double
    Dim Hs As Integer, BP(13) As Integer, BP_7(13) As Integer, BS(13) As Integer, DISP(12) As Integer
    Dim iDrist As Integer, iDrsta As Integer
    'Dim sPltNamFulHin(11) As String

    ' VB6: Erase on a fixed array zeros it. VB.NET Erase sets the array to Nothing.
    Private Sub ZeroFixed(a As System.Array)
        Array.Clear(a, 0, a.Length)
    End Sub

Public Sub Astrology_Related_Grammar()
    'PURPOSE: Prepares grammar for Predictive astrology
    '       2.Formation of various yogas
    '       3.Calculates & Prints Bhav-bal, Grah-bal in %age.
    'DEPENDENCY (PROGRAMS)
    'Grammar_4_Prediction
    'YOG1
    'YOG2
    'GenYog_Manglik
    'Grah_and_Bhav_Bal_Percent
    'NOTE
    'At the end of this module, there is another module named 'DataFile'
    'Uday-Astha of plaents iUA(2) to iUA(8) are wrong. So, the same have
    'been assigned again through sUdayAsta(2-8). These are correct at
    'this point. Where these are changed, could not be ascertained!???MR
    'BHAV BAL AND GRAH BAL %wise, DISPLAY OF Kundali(originally coded on 15.04.99)
    'Mangat 20-May-2011 03.30 Hours.
    'Conversion into ASP.net 25-Jan-2012
    'Comparison with other softwares & deep checking Mar-Apr, 2012
    'Finely Edited during Feb-2013
    '==========================================================
    'Parameters are Asc,9plts,LG,iHsOfPlt(10),iVM(10),iUA(10) etc
    Call Astrology_Math
    Call Yogas_General
    Call Print_NewPage
    Call Yogas_Particular
    Call Print_NewPage
    'Call Rashi_Gand_Astha_Vakri_Weak_etc
    'Call Manglik_Yoga
    'Call Print_NewPage
    Call Grah_and_Bhav_Bal_Percent
    Call Print_NewPage
End Sub
Public Sub Astrology_Math()
    'PURPOSE: Used in casting Janam-Kundali for Yoga's list.
    '       2.Used in Yog-Research procedure.
    'INPUT: LaganRashi, HouseNumb of 9 Planets,Vakri,Uday
    '       LG,        iHsOfPlt(10), iVM(10),iUA(10)
    'DEPENDENCY OF PROGRAMS: -No-
    '----------------------------------------
    'GRAMMAR_OF_Kundali - VOCABULARY DEVELOPED BY ME.
    '(iA)
    'Variables or Codes utilised exclusively in my Grammmar are as under:-
    '   2=Suraj, 3=Chander, 4=Mangal, 5=Budh, 6=Guru, 7=Shukar, 8=Shani, 9=Rahu, 10=Ketu
    '1. LG=11       means that Rashi No. of lagan is 11 (i.e. Kumbha)
    '   iHsOfPlt(Z)=  House of planet number 'Z' (2 to 10 as explained in above line).
    '2. R(2)=10     means that Rashi of planet no.2 (Suraj) is Rashi no.10 (i.e.Makar)
    '4. RU(Z),RN(Z),RA(Z),RM(Z),RS(Z),RSM(Z)=Z No. Grah ki Rashi Uchh, Neech,Apani,Mitar, Satru ya Sam hona.
    '5. sUdayAsta(3)="Astha" or "Uday".
    '6. VM(4)=1     means that Mangal is Vakri. 0 means Margi
    '7. HL(2)=6     means that lord of 2nd house is 6th planet (Guru)
    '8. PH(HL(2))=8 means that lord of 2nd house is placed in 8th house. Usage PH(Z)=8
    '9. GrTkGrSeGhr(6,4)=8 means that 6th planet (i.e. Guru) is placed in 8th house from 4th planet (i.e. Mangal). TIP, "Graha tak graha se Ghar (i.e.fasla.)"
    '10. DH(3,8)=1   means that planet no.3 (i.e.moon) is aspecting house no.8
    '11. DG(6,4)=1  means that planet no.6 (Guru) is aspected by planet no.4 (MGL): TIP = "Drishat Grah, Greh se"
    '    BSD(1)=1   means that 1st Bhav is Swami Drist
    '12. PDH(8)=1   means that house no.8 is Paap Drishat (Paap Drishat House)
    '    SDH(8)=1   means that house no.8 is Shubh Drishat (Shubh Drishat House)
    '13. PV(2,3)=1  means that there is Sathan Privartan Yog between the lords of 4th & 5th house (i.e. Sun & Mon are placed in Cancer & Leo respectively)
    '14. PDG(6)=1   means that planet no.6 (Guru) is Paap Drishat
    '    SDG(2)=1   means that planet no.2 (Suraj) is Shubh Drishat
    '15. SK(4)=1    means that 4th planet (i.e.Mangal) is placed in Kender Sthan
    '    ST(4)=1    means that 4th planet (i.e.Mangal) is placed in Trikone Sthan
    '    SP(6)=1    means that 6th planet (i.e.Guru) is placed in Paap Sthan
    '    SU(7)=1    means that 7th planet (i.e.Shukar) is placed in Upchay Sthan
    '16. GrhInBhav(1)=2  means that Bhav No.1 contains 2 no.planets therein (7 planets)
    '16a GrhRKYInBhav(1)=2 means that Bhav No.1 contains 2 No. planets (9 planets, including Rah/Ketu)
    '16b HO  =      No.of houses occupied in Kundali (excluding Rahu and Ketu, 7 plts)
    '16c HOR =      No.of houses occupied in Kundali (including Rahu, Ketu also, 9 plts)
    '17. GB_T(2-8)  - Bala of Grah No.2 to 8. Value is -10 to +10 approx.
    '----------------------------------------
    '(iB)
    '1. BS(8)=1    means that 8th house contains 1 Shubh planet
    '   BP(8)=1    means that 8th house contains 1 Paap planet
    '2. DISP(2)=1  means that in Kumbha Lagan Kundali, lord of 2nd house is placed
    '   in 8th (in virgo) whose lord (Mer) is placed in house no.1
    '4. PGRAH(z)=1 means that in any for-next loop of 2-8, pgrah(z) will check
    '              the condition whether coming z is paap grah or not.
    '5. HB_T(1-12) - Bala of House No. 1 to 12. Value is -10 to +10 approx.
    '-----------------------------------------------------------------
    'Exalted, Debilitated, friendly, inimical, own or in neutral sign.
    '(Ucha, neech, mitar, satru, apani, sama Rashi)
    'RU(2)=1 means that planet No.2 (i.e.Suraj) is in its Uchha Rashi.
    'RN(x)=1 means Rashi Neech, RA(x)=Apani Rashi, RM(x)=Mitar Rashi, RS(x)=Satru
    'RSM(x)=1 means Sam Rashi (where x is planet number)
    U(2) = 1: U(3) = 2: U(4) = 10: U(5) = 6: U(6) = 4: U(7) = 12: U(8) = 7
    N(2) = 7: N(3) = 8: N(4) = 4: N(5) = 12: N(6) = 10: N(7) = 6: N(8) = 1
    O(2) = 5: O(3) = 4: O(4) = 1: O1(4) = 8: O(5) = 3: O1(5) = 6: O(6) = 9: O1(6) = 12: O(7) = 2: O1(7) = 7: O(8) = 10: O1(8) = 11
    M(2) = 1: M1(2) = 4: M2(2) = 8: M3(2) = 9: M4(2) = 12: M(3) = 3: M1(3) = 5: M2(3) = 6: M(4) = 4: M1(4) = 5: M2(4) = 9: M2(4) = 12: M(5) = 2: M1(5) = 5: M2(5) = 7: M(6) = 1: M1(6) = 4: M2(6) = 5: M3(6) = 8: M(7) = 3: M1(7) = 6: M2(7) = 10: M3(7) = 11: M(8) = 2: M1(8) = 3: M2(8) = 6: M4(8) = 7
    S(2) = 2: S1(2) = 7: S2(2) = 10: S3(2) = 11: S(4) = 3: S1(4) = 6: S(5) = 4: S(6) = 2: S1(3) = 4: S2(6) = 6: S3(6) = 7: S(7) = 4: S1(7) = 5: S(8) = 1: S1(8) = 4: S2(8) = 5: S4(8) = 8
    '
    'RL(8)=4  means that lord of 8th Rashi (Vrischik) is 4th planet (Mangal)
    RL(1) = 4: RL(2) = 7: RL(3) = 5: RL(4) = 3: RL(5) = 2: RL(6) = 5: RL(7) = 7: RL(8) = 4: RL(9) = 6: RL(10) = 8: RL(11) = 8: RL(12) = 6
    RL(13) = 4: RL(14) = 7: RL(15) = 5: RL(16) = 3: RL(17) = 2: RL(18) = 5: RL(19) = 7: RL(20) = 4: RL(21) = 6: RL(22) = 8: RL(23) = 8: RL(24) = 6
    '
    '3. TO CHECK IF PLANET IN CONSIDERATION IS PAAP OR SHUBH GRAHA
    For Z = 2 To 10
        If Z = 2 Or Z = 4 Or Z = 8 Or Z = 9 Or Z = 10 Then PGRAH(Z) = 1
    Next Z
    '--------------------------------------------------
    'Basic Astro_Grammar_for_mathematics of GRAHAS
    ZeroFixed(iHsOfPlt)
    'LG = FNTGR(dPltS(1)) + 1 'Lagan
    LG = FNTGR((dPlt(1)) / 30) + 1
    For Z = 1 To 10
        R(Z) = FNTGR((dPlt(Z)) / 30) + 1   'Rashi of planet
        iHsOfPlt(Z) = iFNR(R(Z) - LG, 12) + 1 'House of planet
    Next Z
    'GRAMMAR OF PLANETS (A) AND HOUSES (B) BEGINS FROM HERE
    '(A): GRAMMAR OF PLANETS
    'Relationship of Planets with occupied Rashi's swami.
    'Ucha, neech, mitar, satru, apani, sama Rashi.
    'RU(2)=1 means that planet No.2 (i.e.Suraj) is in its Uchha Rashi.
    'RN(x)=1 means Rashi Neech, RA(x)=Apani Rashi, RM(x)=Mitar Rashi, RS(x)=Satru
    'RSM(x)=1 means Sam Rashi (where x is planet number)
    ZeroFixed(RU) : ZeroFixed(RA) : ZeroFixed(RN) : ZeroFixed(RM) : ZeroFixed(RS) : ZeroFixed(RSM)
    For Z = 2 To 9
        If R(Z) = U(Z) Then
            RU(Z) = 1
        ElseIf R(Z) = N(Z) Then
            RN(Z) = 1
        ElseIf R(Z) = O(Z) Or R(Z) = O1(Z) Then
            RA(Z) = 1
        ElseIf R(Z) = M(Z) Or R(Z) = M1(Z) Or R(Z) = M2(Z) Or R(Z) = M3(Z) Or R(Z) = M4(Z) Then
            RM(Z) = 1
        ElseIf R(Z) = S(Z) Or R(Z) = S1(Z) Or R(Z) = S2(Z) Or R(Z) = S3(Z) Then
            RS(Z) = 1
        Else
            RSM(Z) = 1
        End If
    Next Z
    '----------------------------------------
    'UDAY ASTHA OF MOON
    'Moon is Uday for 29 days, hence declared Uday.On Amavasya it is Astha.
    iUA(3) = 0
    iTithi_Num = FNTGR(FNR(dPlt(3) - dPlt(2), 360) / 12 + 1)
    If iTithi_Num > 29 And iTithi_Num < 2 Then '???JS
        iUA(3) = 1
    ElseIf iTithi_Num > 14 And iTithi_Num < 16 Then
        'iUA(3) = 2 'Created for symmetry but used nowhere.
        sUdayAsta(3) = "Poornima"
        'POORNMASI calculated. For future use in any yoga.
    End If
    '----------------------------------------
    'LORDS OF 12 HOUSEs
    'HL(2)=6 means that lord of 2nd house is 6th planet (Guru)
    ZeroFixed(HL)
    For Z = 1 To 12
        HL(Z) = RL(LG + Z - 1)
    Next Z
    '----------------------------------------
    'HOUSEWISE DIFFERENCE BETWEEN TWO PLANETS
    'GrTkGrSeGhr(6,4)=8 means that 6th planet (i.e. Guru) is placed in 8th house from 4th planet (i.e. Mangal).
    'GrTkGrSeGhr(Z, Y)="Z Graha Tak, Y Graha Se Fasla."
    ZeroFixed(GrTkGrSeGhr)
    For Z = 2 To 10
        For Y = 2 To 10
            GrTkGrSeGhr(Z, Y) = 0 'Set to zero
            If Y <> Z Then 'i.e. If Z=sun and Y=sun then calculation not required.
                GrTkGrSeGhr(Z, Y) = iFNR(R(Z) - R(Y) + 12, 12) + 1
            End If
        Next Y
    Next Z
    '----------------------------------------
    'ASPECT OF PLANETS ON HOUSES
    'DH=DRISTI on HOUSE : (Z,HN) = GRAH DEKHE BHAV KO
    '    DH(3,8)=1 means that planet No.3 (i.e. Moon) is aspecting house No.8
    '    Value in variable is 1 or 0: True or False
    ZeroFixed(BSD) : ZeroFixed(DH) 'Set to zero :BSD=BHAV SWAMI DRIST : Hs=VICHARNEEYA BHAV
    For Hs = 1 To 12 'House No. 1 to 12
        'BSD(Hs) = 0 'Set to zero :BSD=BHAV SWAMI DRIST : Hs=VICHARNEEYA BHAV
        For iPlt = 2 To 10 'Planet No. 2 to 10 i.e. Sun to Ketu
            DH(iPlt, Hs) = 0  'Initialisation to zero.  Here outer loop is 1-12 and inner loop is 2-10. In General initialisation, loops are riverse.
            If (iFNR(Hs + 13 - iHsOfPlt(iPlt), 12) = 7) And (iPlt <> 9 Or iPlt <> 10) Then
                DH(iPlt, Hs) = 1 'All planets aspect 7th house
            End If
            If iPlt = 4 Then
                If iFNR(Hs + 13 - iHsOfPlt(iPlt), 12) = 4 Or iFNR(Hs + 13 - iHsOfPlt(iPlt), 12) = 8 Then
                    DH(iPlt, Hs) = 1 'Mangal aspects 4th & 8th.
                End If
            ElseIf iPlt = 6 Or iPlt = 9 Or iPlt = 10 Then
                If iFNR(Hs + 13 - iHsOfPlt(iPlt), 12) = 5 Or iFNR(Hs + 13 - iHsOfPlt(iPlt), 12) = 9 Then
                    DH(iPlt, Hs) = 1 'Guru, Rahu & Ketu aspects 5th & 9th.
                End If
            ElseIf iPlt = 8 Then
                If iFNR(Hs + 13 - iHsOfPlt(iPlt), 12) = 3 Or iFNR(Hs + 13 - iHsOfPlt(iPlt), 12) = 10 Then
                    DH(iPlt, Hs) = 1 'Shani aspects 3rd & 10th.
                End If
            End If
            If DH(iPlt, Hs) > 0 And HL(Hs) = iPlt Then BSD(Hs) = 1 'BSD=BHAV SWAMI DRIST : HOUSE ASPECTED BY OWN LORD
        Next iPlt
    Next Hs
    '----------------------------------------
    'ASPECT OF PLANETS ON OTHER PLANETS
    '    (PLANET ASPECTED BY PLANET)
    '    DG(6,4)=1 means that planet No.6 (Guru) is aspected by planet No.4 (MGL)
    '    TIP:- "Drishti Grah par, Greh se"
    ZeroFixed(DG)
    For iDrist = 2 To 10
        For iDrsta = 2 To 10
            DG(iDrist, iDrsta) = 0 'Set to zero
            If GrTkGrSeGhr(iDrsta, iDrist) = 7 Then DG(iDrist, iDrsta) = 1
            'Mangal, Guru, Shani, Rahu, Ketu ki Vishesh Dristi
            If GrTkGrSeGhr(iDrist, 4) = 4 Or GrTkGrSeGhr(iDrist, 4) = 8 Then DG(iDrist, 4) = 1
            If GrTkGrSeGhr(iDrist, 6) = 5 Or GrTkGrSeGhr(iDrist, 6) = 9 Then DG(iDrist, 6) = 1
            If GrTkGrSeGhr(iDrist, 8) = 3 Or GrTkGrSeGhr(iDrist, 8) = 10 Then DG(iDrist, 8) = 1
            If GrTkGrSeGhr(iDrist, 9) = 5 Or GrTkGrSeGhr(iDrist, 9) = 9 Then DG(iDrist, 9) = 1
            If GrTkGrSeGhr(iDrist, 10) = 5 Or GrTkGrSeGhr(iDrist, 10) = 9 Then DG(iDrist, 10) = 1
        Next iDrsta
    Next iDrist
    '----------------------------------------
    'WHETHER iA HOUSE IS PAAP/SHUBH/PAAPSHUBH DRISHT/ADRISHT
    ' SDH(8)=1 means that house No.8 is Shubh Drishat by 1 planet
    ' PDH(8)=1 means that house No.8 is Paap Drishat by 1 planet
    'Ref:DH(3,8)=1 means that planet No.3 (i.e. Moon) is aspecting house No.8
    '    Value in variable is 1 or 0: True or False
    ZeroFixed(SDH) : ZeroFixed(PDH)
    For Hs = 1 To 12
        For iPlt = 2 To 10
            If iPlt = 3 Or iPlt = 5 Or iPlt = 6 Or iPlt = 7 Then    'If Mon, Mer, Jup, Ven
                If DH(iPlt, Hs) = 1 Then SDH(Hs) = SDH(Hs) + 1
            Else                                        'Otherwise Sun, Mar, Sat, Rah, Ket
                If DH(iPlt, Hs) = 1 Then PDH(Hs) = PDH(Hs) + 1
            End If
        Next iPlt
    Next Hs
    '----------------------------------------==
    'EXCHANGE OF HOUSE LORDS (and not of Rashi Lords)
    'PV(4,5)=1 means that there is Sthan Privartan Yog between the lords of 4th &
    '5th house (And not of Rashis)
    'Note : In BK's Kundali, there is exchange of lords of 1st & 8th houses
    ZeroFixed(PV)
    For X = 1 To 12
        For Y = 1 To 12
            If Y > X Then '1st house need not be compared with 1st. To avoid repetition Y<X is used.
                If Y = iHsOfPlt(HL(X)) And X = iHsOfPlt(HL(Y)) Then PV(X, Y) = 1
            End If
        Next Y
    Next X
    '----------------------------------------==
    'WHETHER iA PLANET IS SHUBH DRISHAT OR PAAP DRISHAT
    ' PDG(6)>0 means that planet No.6 (Guru) is Paap Drishat
    ' SDG(2)>0 means that planet No.2 (Suraj) is Shubh Drishat
    ZeroFixed(PDG) : ZeroFixed(SDG)
    For iDrist = 2 To 10
        For iDrsta = 2 To 10
            If iDrist <> iDrsta Then 'i.e. If Sun=Sun then do not process
                If iDrsta = 3 Or iDrsta = 5 Or iDrsta = 6 Or iDrsta = 7 Then  'Mon, Mer, Jup, Ven
                    If DG(iDrist, iDrsta) = 1 Then SDG(iDrist) = SDG(iDrist) + 1
                Else
                    If DG(iDrist, iDrsta) = 1 Then PDG(iDrist) = PDG(iDrist) + 1
                End If
            End If
        Next iDrsta
    Next iDrist
    '----------------------------------------==
    'WHETHER iA PLANET IS PLACED IN KENDER, TRINE, PAAPSTHAN, UPCHAY HOUSES ===
    ' SK(4)=1 means that 4th planet (i.e.Mangal) is placed in Kender Sthan
    ' ST(4)=1 means that 4th planet (i.e.Mangal) is placed in Trikone Sthan
    ' SP(6)=1 means that 6th planet (i.e.Guru) is placed in Paap Sthan
    ' SU(7)=1 means that 7th planet (i.e.Shukar) is placed in Upchay Sthan
    ZeroFixed(SK) : ZeroFixed(sT) : ZeroFixed(SP) : ZeroFixed(SU)
    For iPlt = 2 To 10
        If iHsOfPlt(iPlt) = 1 Or iHsOfPlt(iPlt) = 4 Or iHsOfPlt(iPlt) = 7 Or iHsOfPlt(iPlt) = 10 Then SK(iPlt) = 1
        If iHsOfPlt(iPlt) = 1 Or iHsOfPlt(iPlt) = 5 Or iHsOfPlt(iPlt) = 9 Then sT(iPlt) = 1
        If iHsOfPlt(iPlt) = 6 Or iHsOfPlt(iPlt) = 8 Or iHsOfPlt(iPlt) = 12 Then SP(iPlt) = 1
        If iHsOfPlt(iPlt) = 3 Or iHsOfPlt(iPlt) = 6 Or iHsOfPlt(iPlt) = 10 Or iHsOfPlt(iPlt) = 11 Then SU(iPlt) = 1
    Next iPlt
    '----------------------------------------==
    'For H = 1 To 12: GrhInBhav(H) = 0: GrhRKYInBhav(H) = 0: Next H 'Set to zero
    ZeroFixed(GrhInBhav)
    'GrhInBhav(1)=2 means that Bhav No.1 contains 2 No.planets in it.
    'This excludes Rahu & Ketu
    For iPlt = 2 To 8
        For Hs = 1 To 12
            If iHsOfPlt(iPlt) = Hs Then
                GrhInBhav(Hs) = GrhInBhav(Hs) + 1
                Exit For
            End If
        Next Hs
    Next iPlt
    '----
    HO = 0 'Set to zero
    For iH = 1 To 12
        If GrhInBhav(iH) > 0 Then HO = HO + 1
        'Number of HOUSES OCCUPIED (which are not vacant, excluding Rah/Ket)
    Next iH
    '----------------------------------------==
    'COUNTING INCLUDING RAHU/KETU
    '(a) GrhRKYInBhav(1)=2 means that Bhav No.1 contains 2 No.planets therein including Rahu & Ketu
    ZeroFixed(GrhRKYInBhav)
    For iPlt = 2 To 10
        For Hs = 1 To 12
            If iHsOfPlt(iPlt) = Hs Then
                GrhRKYInBhav(Hs) = GrhRKYInBhav(Hs) + 1
                Exit For
            End If
        Next Hs
    Next iPlt
    HOR = 0 'Set to zero
    For iH = 1 To 12
        If GrhRKYInBhav(iH) > 0 Then HOR = HOR + 1 'PRINT GrhRKYInBhav(iH)
        'HOR=Houses Occupied including Rah/Ket
        'Number of houses occupied (which are not vacant, including Rah/Ket)
    Next iH
    '----------------------------------------==
    'BRG
    iA = 0
    iA = GrhRKYInBhav(1) + GrhRKYInBhav(5) + GrhRKYInBhav(9)
    Txt = ">>>SRCNMGBDGRSKSNRHKT"
    If iA = 1 Then
        'If only one planet available in Trine.
        For Z = 2 To 10
            If sT(Z) = 1 Then
                sBrg = Mid(Txt, Z * 2, 2)
                Exit For
            End If
        Next Z
    ElseIf iA = 2 Then
        'If only two planets available in Trine.
        For Z = 2 To 9 '10
            For Y = Z + 1 To 10
                If sT(Z) = 1 And sT(Y) = 1 Then
                    sBrg = Mid(Txt, Z * 2, 2) & Mid(Txt, Y * 2, 2)
                    GoTo OutOfLupBrg
                End If
            Next Y
        Next Z
OutOfLupBrg:
    End If
    '(B): GRAMMAR OF HOUSES
    '18. HOW MANY PLANETS ARE OCCUPYING ANY HOUSE, ARE THEY SHUBH OR PAAP?
    ' BS(8)=1 means that 8th house contains 1 Shubh planet
    ' BP(8)=1 means that 8th house contains 1 Paap planet
    ' For Paap-Kartari Yoga, Rahu-Ketu are not to be considered, hence BP_7(iH) has been created.
    ' BP_7 means 7 planets. Shubh Grahas remain the same.
    ZeroFixed(BS) : ZeroFixed(BP) : ZeroFixed(BP_7)
    For iPlt = 2 To 10
        For iH = 1 To 12
            If iPlt = 3 Or iPlt = 5 Or iPlt = 6 Or iPlt = 7 Then 'Benefic planets
                If iHsOfPlt(iPlt) = iH Then
                    BS(iH) = BS(iH) + 1
                End If
            Else 'Benefic planets
                If iHsOfPlt(iPlt) = iH Then
                    If iPlt <= 8 Then BP_7(iH) = BP_7(iH) + 1
                    BP(iH) = BP(iH) + 1
                End If
            End If
        Next iH
    Next iPlt
    '----------------------------------------=
    'IN WHICH HOUSE DOES THE ADHISHTHATA (dispositor) OF iA HOUSE LORD LIE?
    'DISP(2)=1 means that in Kumbha Lagan Kundali, lord of 2nd house is placed
    'in 8th (in virgo) whose lord (Mer) is placed in house No.1
    ZeroFixed(DISP)
    For Hs = 1 To 12
        DISP(Hs) = iHsOfPlt(HL(iHsOfPlt(HL(Hs))))
    Next Hs
    '====================Grammar Ends here =============================
    'BALA OF GRAHAS ACCORDING TO MY FORMULA
    'GRAH IS WEAK,STRONG
    ' GB_T(6)<1 means that Grah No 6 (i.e.Guru) is Weak. This is not 0 and 1 only
    ' GB_T(6)>0 means that Grah No.6 (i.e.Guspru) is Strong.
    '*******************************************************************
    'Large For-Next Loop begings from here to calculate Graha Bala
    For Z = 2 To 8
        'If Z = 6 Then Stop
        ' UCHA=3, NEECH=-3, SWAI=2, SATRU=-2, MITAR=1, RASHI SANDHI=-1
        GrhBal = 0
        GB_T(Z) = 0
        If RU(Z) = 1 Then
            GrhBal = GrhBal + 3
        ElseIf RN(Z) = 1 Then
            GrhBal = GrhBal - 3
        ElseIf RA(Z) = 1 Then
            GrhBal = GrhBal + 2
        ElseIf RM(Z) = 1 Then
            GrhBal = GrhBal + 1
        ElseIf RS(Z) = 1 Then
            GrhBal = GrhBal - 1
        End If
        '---------------------------------------------
        'Planet in Rashi Sandhi
        dX = FNR(dPlt(Z), 30)
        If dX > 29 And dX < 1 Then
            GrhBal = GrhBal - 1
        End If
        '---------------------------------------------
        ' TRIKON or KENDER=1, TRIK=-1
        '(Planet in Evil or auspicious house)
        If SP(Z) = 1 Then
            GrhBal = GrhBal - 1
        ElseIf sT(Z) = 1 Then
            GrhBal = GrhBal + 1
        ElseIf SK(Z) = 1 Then
            GrhBal = GrhBal + 1
        End If
        '--------------------------------------------
        'UDAY=Normal state, ASTHA=-1,  VAKRI=-1, MARGI=Normal state
        If Z >= 4 And Z <= 8 Then
            If iUA(Z) = 1 Then
                GrhBal = GrhBal - 1
            Else
                GrhBal = GrhBal + 1
            End If
            If iVM(Z) = 1 Then
                GrhBal = GrhBal - 1
            Else
                GrhBal = GrhBal + 1
            End If
        End If
        '--------------------------------------------
        'SHUBH OR PAAP DRISHT-YUKAT
        'DRISTI: DG(Z,2)=1 means that Dekhe Grah No. Z ko Grah No.2
        'YUTI  : GrTkGrSeGhr(Z, 2) = 1 means that Grah Tak Grah Se Gharon ka Fasla. 1=Usi Ghar Men YUTI
        'Shubh Grah ki Dristi/Yuti Ka +1/+2 Aur Paap Grah ki Dristi/Yuti ka -1/-2 Ank honge.
        'Yahan 'Z' Vicharneey Grah hai. 'G' Se 9 Grahon ke liye 9 Chakkar Lagaye Jayenge.
        'Z' DRISHAT GRAH hai aur 2,3,4... aadi DRASHTA GRAH HAIN.
        If (Z <> 2) And ((DG(Z, 2) = 1) Or (GrTkGrSeGhr(Z, 2) = 1)) Then GrhBal = GrhBal - 1
        If (Z <> 3) And ((DG(Z, 3) = 1) Or (GrTkGrSeGhr(Z, 3) = 1)) Then GrhBal = GrhBal + 1
        If (Z <> 4) And ((DG(Z, 4) = 1) Or (GrTkGrSeGhr(Z, 4) = 1)) Then GrhBal = GrhBal - 2
        If (Z <> 5) And ((DG(Z, 5) = 1) Or (GrTkGrSeGhr(Z, 5) = 1)) Then GrhBal = GrhBal + 1
        If (Z <> 6) And ((DG(Z, 6) = 1) Or (GrTkGrSeGhr(Z, 6) = 1)) Then GrhBal = GrhBal + 3
        If (Z <> 7) And ((DG(Z, 7) = 1) Or (GrTkGrSeGhr(Z, 7) = 1)) Then GrhBal = GrhBal + 2
        If (Z <> 8) And ((DG(Z, 8) = 1) Or (GrTkGrSeGhr(Z, 8) = 1)) Then GrhBal = GrhBal - 3
        If (Z <> 9) And ((DG(Z, 9) = 1) Or (GrTkGrSeGhr(Z, 9) = 1)) Then GrhBal = GrhBal - 1
        If (Z <> 10) And ((DG(Z, 10) = 1) Or (GrTkGrSeGhr(Z, 10) = 1)) Then GrhBal = GrhBal - 1
        '-------------------------------------------------------------
        'If Suraj, Mangal, Shani, Rahu or Ketu are placed in 6th house, these are favourable?
        'But in cases where Suraj is causing malefic effect being afflicted in 6th, how will it be judged?
        'So I am not including this effect.
        '-------------------------------------------------------------
        dX = (GrhBal + 10) * 100 / 20 'Last version's formula
        If dX > 95 Then dX = 95 Else If dX < 5 Then dX = 5
        iGBPerc(Z) = FNTGR(dX)
        GB_T(Z) = GrhBal 'Storing in Array variable for use in House-Bal
        '-------------------------------------------------------------
'       By Jasdeep
'        If GrhBal = 0 Then
'            dX = 10
'        ElseIf GrhBal < 0 Then
'            dX = (GrhBal + 21) * 2.5
'        Else
'            dX = (GrhBal + 21) * 2.5
'        End If
        '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
        'DETAIL OF AQUIRED BAL OF PLANETS
        'A) Ucha  Neech  Swa  Mitar Shatru Neutral  Rashi-Sandhi
        ' +3     -3    +2    +1    -1      0        -1
        'B) Kender/Trikona    Trik    Others
        '    +1             -1       0
        'C) Uday       Astha
        ' +1          -1
        'D) Margi      Vakri
        ' +1          -1
        'E) Shubh or Paap Drishat/Yukat
        'SR     CN      MG      BD      GR      SK      SN      RH      KT
        '-1     +1      -2      +1      +3      +2      -3      -1      -1
        'A)+3, B)+1, C)+1, D)+1 E)+1+1+3+2    = +13
        'A)-3, B)-1, C)-1, D)-1 E)-1-2-3-1-1  = -14
        'Thus, range becomes from -14 to +13 i.e. 27. And points gained are out of 27.
        'To make both sides equal added 14 to both figures and divided by 27.
        'As such, equation to get %age becomes:  Points obtained/27 x 100
        '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
        'iGrhBal_Base(Z) = GrhBal
        'GB_T(Z) = GrhBal 'Range from -14 to +13: Storing in Array variable for use in House-Bal
        'GrhBal = GrhBal + 14
        'dX = GrhBal / 27 * 100
        'iGBPerc(Z) = FNTGR(dX)
        '-------------------------------------------------------------
    Next Z
    '******************************************************************************************
    'TO FIND STRENGTH OF A HOUSE
    'To calculate BALA for Bhavastha graha(s).
    '@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@
    'Large For Next Loop of 12 Houses
    For Hs = 1 To 12
        HsBal = 0
        'RASHI-WISE strength of the planet located in a House
        '++++++++++++++++++++++
        If GrhRKYInBhav(Hs) > 0 Then
            '(If House is empty then do not enter in this code)
            'Rashiwise Bal of the Grah which is Placed in a House.
            For iPlt = 2 To 8
                If iHsOfPlt(iPlt) = Hs Then 'If Planet 'iPlt' is in House No. 'Hs' only then process
                    If RU(iPlt) = 1 Then
                        HsBal = HsBal + 3
                    ElseIf RN(iPlt) = 1 Then
                        HsBal = HsBal - 3
                    ElseIf RA(iPlt) = 1 Then
                        HsBal = HsBal + 2
                    ElseIf RM(iPlt) = 1 Then
                        HsBal = HsBal + 1
                    ElseIf RS(iPlt) = 1 Then
                        HsBal = HsBal - 1
                    End If 'If Planet 'iPlt' is in House No. 'Hs' only then process
                End If
            Next iPlt 'Rashiwise Grah Bal
            '-----------------------------------------------
            ' HsBal means Bhav Paap or Shubh Grah Yukat
            ' (Whether planet placed in a House is Shubh or Paap)
            For iPlt = 2 To 10
                If iHsOfPlt(iPlt) = Hs Then
                    '(Process only if 'iPlt' is placed in House No.'Hs')
                    'HsBal = HsBal + CType(Choose(iPlt, 0, -1, 1, -2, 1, 3, 2, -3, -1, -1), Double)
                    HsBal = HsBal + CDbl(Choose(iPlt, 0, -1, 1, -2, 1, 3, 2, -3, -1, -1))
                End If  'If any planet is occupying House No.'Hs', only then process.
            Next iPlt
        End If 'Process not required if Bhav was empty
        '-----------------------------------------------
        '++++++++++++++++++++++ House vacant of any planet or not.
        '(3) IS PLANET LOCATED IN A HOUSE, LORD OF SHUBH OR PAAP HOUSE?
        For iPlt = 2 To 8
            If HL(Hs) <> iPlt Then
                'Lord occupying own house is not bad, so do not process
                'House lord placed in own house is dealt separately
                If iHsOfPlt(iPlt) = Hs Then
                    'House is empty then don't process
                    iA = 0
                    iB = 0
                    If iPlt = HL(6) Or iPlt = HL(8) Or iPlt = HL(12) Then iA = 1
                    If iPlt = HL(1) Or iPlt = HL(4) Or iPlt = HL(7) Or iPlt = HL(10) Or iPlt = HL(5) Or iPlt = HL(9) Then iB = 1
                    'Yadi Bhavasth Grah Trik aur Kender/Trikon Donon ka Swami ho.
                    If iA = 1 And iB = 1 Then HsBal = HsBal + 0
                    'Yadi Trik Ka hi Swami ho. Ya/aur Sam bhav ka swami ho
                    If iA = 1 And iB = 0 Then HsBal = HsBal - 1
                    'Yadi Kender/Trikon ka Swami ho. Ya/Aur Sam bhav ka swami ho.
                    If iA = 0 And iB = 1 Then HsBal = HsBal + 1
                End If
                '(House is empty)
            End If
            '(Lord occupying own house is not processed)
        Next iPlt
        '------------------------------------------------
        ' House aspected by Shubh or Paap planet
        For iPlt = 2 To 10
            Select Case iPlt
                Case 2: If DH(2, Hs) = 1 Then HsBal = HsBal - 1
                Case 3: If DH(3, Hs) = 1 Then HsBal = HsBal + 1
                Case 4: If DH(4, Hs) = 1 Then HsBal = HsBal - 2
                Case 5: If DH(5, Hs) = 1 Then HsBal = HsBal + 1
                Case 6: If DH(6, Hs) = 1 Then HsBal = HsBal + 3
                Case 7: If DH(7, Hs) = 1 Then HsBal = HsBal + 2
                Case 8: If DH(8, Hs) = 1 Then HsBal = HsBal - 3
                Case 9: If DH(9, Hs) = 1 Then HsBal = HsBal - 1
                Case 10: If DH(10, Hs) = 1 Then HsBal = HsBal - 1
            End Select
        Next iPlt
        '------------------------------------------------
        ' House Lord aspecting own house OR placed in own house
        If iHsOfPlt(HL(Hs)) = Hs Then
            'Placed in own house
            HsBal = HsBal + 1
            GoTo OutIf_HsBal2
            'If in own house, can't aspect own house
        End If
        'Aspects own house
        For iPlt = 2 To 8
            If DH(iPlt, Hs) > 0 And HL(Hs) = iPlt Then
                HsBal = HsBal + 1
            End If
        Next iPlt
OutIf_HsBal2:
        '------------------------------------------------
        ' A House hemmed in between 2 benefics or 2 malefics
        ' (Paap Kartari or Shubh Kartari Yoga)
        BS(0) = BS(12): BS(13) = BS(1)
        BP_7(0) = BP_7(12): BP_7(13) = BP_7(1)
        If BS(Hs - 1) > 0 And BS(Hs + 1) > 0 And BP_7(Hs - 1) = 0 And BP_7(Hs + 1) = 0 Then
            HsBal = HsBal + 1
        End If
        If BP_7(Hs - 1) > 0 And BP_7(Hs + 1) > 0 And BS(Hs - 1) = 0 And BS(Hs + 1) = 0 Then
            HsBal = HsBal - 1
        End If
        '------------------------------------------------
        'Bhavesh Bal
        HsBal = HsBal + GB_T(HL(Hs))
        HB_T(Hs) = HsBal
        'Bala of each Bhava in Percentage
        dX = HB_T(Hs) + 10 'Last version's figure
        dX = dX * 100 / 20
        If dX > 95 Then dX = 95 Else If dX < 5 Then dX = 5
        iHsBalPerc(Hs) = CInt(dX)
        '------------------------------------------------
        'DETAIL OF AQUIRED BAL OF HOUSES
        'A) Ucha  Neech  Swa  Mitar Shatru Neutral  Rashi-Sandhi (Rashiwise Bal of placed planet, if any)
        '   +3     -3    +2    +1    -1      0        -1
        'B) Bhav Shubh or Paap Yukat
        '   SR     CN      MG      BD      GR      SK      SN      RH      KT
        '   -1     +1      -2      +1      +3      +2      -3      -1      -1
        'C) Is placed planet (if any) lord of Kender/Trikona or of Trik house
        '                                           +1                 -1
        'D) Bhav Shubh or Paap Drishat
        '   SR     CN      MG      BD      GR      SK      SN      RH      KT
        '   -1     +1      -2      +1      +3      +2      -3      -1      -1
        'E) House occupied by own lord or aspected by own lord
        '    +1
        'F) House forming Shubh-Kartari or Paap-Kartari Yoga
        '                       +1                 -1
        'G) Bhavesh Bal
        '    +13  -14
        'A)+3, B)+1+1+3+2,      C)+1, D)+1+1+3+2,   E)+1, F)+1  G)+13    = +33
        'A)-3, B)-1-2-3-1-1,    C)-1, D)-1-2-3-1-1  E) 0  F)-1  G)-14    = -35
        'Thus, range becomes from -35 to +33 i.e. 68. And points gained are out of 68.
        'To make both sides equal added 35 to both figures and divided by 68.
        'As such, equation to get %age becomes:  Points obtained/68 x 100
        'HsBal = HsBal + 35
        'dX = HsBal / 68 * 100
        'iHsBalPerc(Hs) = CInt(dX)
        '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    Next Hs
    '@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@
    '==================================================================
End Sub
Private Sub Grah_and_Bhav_Bal_Percent()
    'Printing of the Page showing Graha-Spasta with Janam Kundli
    Dim sHsBalPerc(12) As String, sGBPerc(8) As String
    For Hs = 1 To 12
        sHsBalPerc(Hs) = Right(" " & Trim(CStr(iHsBalPerc(Hs))), 2)
        If Hs <= 8 Then
            sGBPerc(Hs) = Right(" " & Trim(CStr(iGBPerc(Hs))), 2)
        End If
    Next Hs
    '---------------------------------------------------------------
    iSp = 15
    '---------------------------------------------------------------
    'Calculation of Nakshatar and corresponding Charan of all planets.
    For Z = 1 To 10
        dNakshatarDecimal = 60 * dPlt(Z) / 800
        '(Duration of Nakshatar is 800 minutes of arc)
        NakNumber(Z) = FNTGR(dNakshatarDecimal) + 1
        NakCharan(Z) = FNTGR(FNFR(dNakshatarDecimal) * 4) + 1
    Next Z
    '---------------------------------------------------------------
    For Z = 1 To 10
        iRasi(Z) = FNTGR((dPlt(Z)) / 30) + 1
    Next Z
    '---------------------------------------------------------------
    'For use in Printing of Kundali
    Lag = iRasi(1): Sun = iRasi(2): Mon = iRasi(3): Mar = iRasi(4): Mer = iRasi(5)
    Jup = iRasi(6): Ven = iRasi(7): Sat = iRasi(8): Rah = iRasi(9): Ket = iRasi(10)
    '---------------------------------------------------------------
    'Ucha, Sway, Mitra, Sama, Shatru, Neecha Rashi
    Call Uchadi_Avasthas 'Input is iRasi(10)
    'Moola-Trikona Rashi is only used for Display Purpose & is used in Sapta-Vargi-Bal and
    'not anywhere else throughout Ganita of Janam-Patri.
    'The Results as obtained above Results further corrected for Mooltrikon.
    'Swa-Rashi still tobe verified. '???MR
    If dPlt(2) > 120 And dPlt(2) < 140.0001 Then sUchhadi_Avstha(2) = "Mooltrikon"
    If dPlt(3) > 30 And dPlt(3) < 33.0001 Then sUchhadi_Avstha(3) = "Mooltrikon"
    If dPlt(4) > 0 And dPlt(4) < 12.0001 Then sUchhadi_Avstha(4) = "Mooltrikon"
    If dPlt(5) > 150 And dPlt(5) < 165.0001 Then sUchhadi_Avstha(5) = "Mooltrikon"
    If dPlt(6) > 240 And dPlt(6) < 250.0001 Then sUchhadi_Avstha(6) = "Mooltrikon"
    If dPlt(7) > 180 And dPlt(7) < 195.0001 Then sUchhadi_Avstha(7) = "Mooltrikon"
    If dPlt(8) > 300 And dPlt(8) < 320.0001 Then sUchhadi_Avstha(8) = "Mooltrikon"
    '---------------------------------------------------------------
    'Declaration of Vakri-Marg-Sighar, Sadodya-Astha-Uday, Gati, Avastha
    sVakMar(1) = "-": sVakMar(2) = "Sighar": sVakMar(3) = "Sighar"
    sVakMar(9) = "Vakri": sVakMar(10) = "Vakri"
    sUchhadi_Avstha(1) = "-": sUchhadi_Avstha(9) = "-": sUchhadi_Avstha(10) = "-"
    sUdayAsta(1) = "-": sUdayAsta(2) = "Sadodya": sUdayAsta(3) = "Sadodya"
    sUdayAsta(9) = "-": sUdayAsta(10) = "-"
    '---------------------------------------------------------------
    'Option for Janam Kundali or Prashan Kundali
    '(This condition is other than 'Include Prashan Kundali' which is coded after printing this code)
    Txt = ""
    dY = DT2JD(CStr(DateAndTime.Today))
    dY = (dY - dJDF) / 365.25
    iX = Int(dY)
    dX = FNFR(dY) * 12
    iY = Int(FNFR(dX) * 30 + 0.5)
    iZ = Int(dX)
    sAge = "Age:" & Trim(CStr(CStr(iX))) & "y" & CStr(iZ) & "m" '& CStr(iY) & "d"
    'xxx
    iSp = 7
    'Call PrintTopMargin6Rows
    'For iX = 1 To 3: tt (vbCrLf): Next iX
    tt (vbCrLf)
    'PrintTxtCentered50 (sCompanyName)
    tt ("")
    tt (Space(iSp) & "NAME       : " & Ql(sNativeName & Txt, iSp + 36) & Space(2) & Ql("BIRTH PLACE  : " & sBirthPlace, 32))
    ' VB6 Format "dd-mmm-yy" is the month name. This runtime treats those m's as minutes.
    sX = sBirthDt & " " & sEngDayOfWeek & ",(" & sAge & " on " & DateAndTime.Today.ToString("dd-MMM-yy", System.Globalization.CultureInfo.InvariantCulture) & ")"
    tt (Space(iSp) & "DT OF BIRTH: " & Ql(sX & Txt, iSp + 38) & Space(0) & "TIME OF BIRTH: " & sBirthTime)
    '---------------------------------------------------------------
    iLM = 5
    iSp = 7:
    tt ("")
    tt (Space(iSp + iLM + 3) & "NIRAYANA GRAHA SPASTA")
    tt (Space(iSp + iLM) & StrDup(iLnl, "-"))
    tt (Space(iSp + iLM) & Ql("Name", 14) & Ql("Graha", 13) & Ql("Gati", iSp) & Ql("Margi/", iSp + 1) & Ql("Uday/", iSp + 1) & Ql("Nak/", iSp - 2) & Ql("NAK.-SWAMI", iSp + 9) & Ql("Ucha-", iSp))
    tt (Space(iSp + iLM) & Ql("", 14) & Ql(" s  " & Chr(186) & "  " & Chr(39) & "  " & Chr(34), 13) & Ql("", iSp) & Ql("Vakar", iSp + 1) & Ql("Asta ", iSp + 1) & Ql("Pad", iSp - 2) & Ql("Grh Devta ", iSp + 9) & Ql("adi", iSp))
    '---------------------------------------------------------------
    tt (Space(iSp + iLM) & StrDup(iLnl, "-"))
    sPltNamFulHin(9) = "Rahu"
    For Z = 1 To 10
        sX = Choose(NakNumber(Z), "Aswini", "Yam", "Agani", "Brahma", "Chandra", "Shiv", "Aditi", "Guru", "Sarpa", "Pitar", "Bhag", "Aryama", "Surya", "Tvasta", "Vayu", "Indragni", "Mitar", "Inder", "Rakshas", "Jal", "Visvedev", "Vishnu", "Dasu", "Varun", "Ajpad", "Ahirbudhany", "Poosha")
        sY = Choose(NakNumber(Z), "Ket", "Suk", "Sur", "Cha", "Man", "Rah", "Gur", "San", "Bud", "Ket", "Suk", "Sur", "Cha", "Man", "Rah", "Gur", "San", "Bud", "Ket", "Suk", "Sur", "Cha", "Man", "Rah", "Gur", "San", "Bud")
        sTxt = Kala(dGati(Z))
        If Z = 1 Then sTxt = " -" 'Gati of Lagan is "-"
        If Z = 9 Or Z = 10 Then sTxt = "  3:11" 'Gati of Lagan is "-"
            Txt = (Space(iSp + iLM) & Ql(sPltNamFulHin(Z), 7) & " (" & sPltNam(Z) & ")" & " " & Ql(Format_RAKV(FNQ(dPlt(Z))), 12) & Ql(sTxt, 8) & Ql(sVakMar(Z), 8) & Ql(sUdayAsta(Z), 8) & Ql(Right(" " & CStr(NakNumber(Z)), 2) & "/" & CStr(NakCharan(Z)), 5) & Ql(sY, 4) & Ql(sX, 12) & Ql(sUchhadi_Avstha(Z), 8))
            tt (Txt)
    Next Z
    sX = ""
    tt ("")
    '---------------------------------------------------------------
    iKundaliTabSetting = 15
    tt (Print_Kundli_Sng)
    iLM = 7 '14
    iSp = 10
    iLnl = 87
    iSp = 3
    'tt ("")
    tt (Space(iLM) & StrDup(iLnl, "-"))
    tt (Space(iLM) & "Above figure represents 12 divisions of the sky at birth moment & place. Below lines")
    tt (Space(iLM) & "represent 12 divisions of human life. Their effect on this person's life is as under:-")
    tt ("")
    tt(Space(iLM) & "1. Self,          Health, Body, Nature, Personality...            " & Space(iSp) & "1. = " & sHsBalPerc(1) & "%" & Percent2Word(iHsBalPerc(1)))
    tt(Space(iLM) & "2. Money,         Family(KUTUMB), Speech(VANI), Food(KHAN-PAN)    " & Space(iSp) & "2. = " & sHsBalPerc(2) & "%" & Percent2Word(iHsBalPerc(2)))
    tt(Space(iLM) & "3. Brother-sister,Courage, Communication, Throat/Lungs/Ear...     " & Space(iSp) & "3. = " & sHsBalPerc(3) & "%" & Percent2Word(iHsBalPerc(3)))
    tt(Space(iLM) & "4. Home,Property, Mother, Comfort, Vehicle, Education,Heart/Chest " & Space(iSp) & "4. = " & sHsBalPerc(4) & "%" & Percent2Word(iHsBalPerc(4)))
    tt(Space(iLM) & "5. Children,      Intelligence, hobby/Creativity, Love, Stomach   " & Space(iSp) & "5. = " & sHsBalPerc(5) & "%" & Percent2Word(iHsBalPerc(5)))
    tt(Space(iLM) & "6. Enemy, Debt,   Disease, NANAKE, NAUKAR, GULAMI, Court-case     " & Space(iSp) & "6. = " & sHsBalPerc(6) & "%" & Percent2Word(iHsBalPerc(6)))
    tt(Space(iLM) & "7. Married life,  Partners, Kidney...                             " & Space(iSp) & "7. = " & sHsBalPerc(7) & "%" & Percent2Word(iHsBalPerc(7)))
    tt(Space(iLM) & "8. Legacy,Pension,Insurance,KLANK/KHOON-KHARABA/MRITYU-TULYA KASHT" & Space(iSp) & "8. = " & sHsBalPerc(8) & "%" & Percent2Word(iHsBalPerc(8)))
    tt(Space(iLM) & "9. Luck,          Beliefs/Religion/GURU-KRIPA, VIDESH-YATRA...    " & Space(iSp) & "9. = " & sHsBalPerc(9) & "%" & Percent2Word(iHsBalPerc(9)))
    tt(Space(iLM) & "10.Career,        Father, Social-Status, Fame...                  " & Space(iSp) & "10.= " & sHsBalPerc(10) & "%" & Percent2Word(iHsBalPerc(10)))
    tt(Space(iLM) & "11.Gains(LABH),   Friends, Desires/Ambitions...                   " & Space(iSp) & "11.= " & sHsBalPerc(11) & "%" & Percent2Word(iHsBalPerc(11)))
    tt(Space(iLM) & "12.Expenditure,   Losses, DADAKE, GUPT-SHATRU/CHINTA, Jail, Eye..." & Space(iSp) & "12.= " & sHsBalPerc(12) & "%" & Percent2Word(iHsBalPerc(12)))
    'tt ("")
    iSp = 3
    tt (Space(iLM) & StrDup(iLnl, "-"))
    'tt ("")
    tt (Space(iLM) & "Strength of each planet is given below for deeper judgement and its remedy:-")
    'tt ("")
    'tt (Space(iLM) & "     Though above table of houses is  main tool for studying")
    'tt (Space(iLM) & "human life, yet for a specific clarity, strength of seven")
    'tt (Space(iLM) & "main planets is needed, which is indicated hereunder:-")
    tt(Space(iLM) & "Suraj   : Father, king, power, vitality, heart                   " & Space(iSp) & "SUR = " & sGBPerc(2) & "%" & Percent2Word(iGBPerc(2)))
    tt(Space(iLM) & "Chandrma: Mother, mind/inner-self, chest, travels, liquids       " & Space(iSp) & "CHA = " & sGBPerc(3) & "%" & Percent2Word(iGBPerc(3)))
    tt(Space(iLM) & "Mangal  : Brother, energy, enemy, land, surgery(RAKT-PAAT)       " & Space(iSp) & "MGL = " & sGBPerc(4) & "%" & Percent2Word(iGBPerc(4)))
    tt(Space(iLM) & "Budh    : Mama,VIDYA-VANI-PADHAI-LIKHAI-CHHAPAI,business,nerves  " & Space(iSp) & "BUD = " & sGBPerc(5) & "%" & Percent2Word(iGBPerc(5)))
    tt(Space(iLM) & "Guru    : Children, finance, Guru, wisdom, luck, cough           " & Space(iSp) & "GUR = " & sGBPerc(6) & "%" & Percent2Word(iGBPerc(6)))
    tt(Space(iLM) & "Shukar  : Wife/husband,luxury, art/music/beauty, kidney          " & Space(iSp) & "SUK = " & sGBPerc(7) & "%" & Percent2Word(iGBPerc(7)))
    tt(Space(iLM) & "Shani   : Aged persons, GULAMI, sorrows, joints/bones/chronic    " & Space(iSp) & "SAN = " & sGBPerc(8) & "%" & Percent2Word(iGBPerc(8)))
    iSp = 10 'Restored default value
    iLM = 10
    iLnl = 80
    'Display.Show vbModal
End Sub
Private Sub Yogas_General()
    'Testing of Yogas
    'iHsOfPlt(3) = 1
    'iHsOfPlt(9) = 1
    Dim P, X, Y, Z As Integer
    '--------------------------------------------
    'Default setting
    iLM = 10
    '--------------------------------------------
    Call PrintTopMargin6Rows
    PrintTxtCentered50 ("MAJOR GENERAL YOGAS FOUND IN THE HOROSCOPE")
    tt ("")
    '==========================================================================
    'YOGAS THROUGH SPECIFIC LAGNA, LORDS, ASPECTS OF PLANETS/LORDS,
    'WITHOUT NAME OF A PLANET (exception: planet name used only in yogas for specific Lagna)
    'malefic/benefic or Swa/Shatru/Sama/Uchh/Neech/MoolTrikona Rashi, Uday/Astha/Vakri, Bali/Nirbal etc.
    'i.e. all types of conditions are applying
    '--------------------------------------------------------------------------
    'Yogas arising out of a SPECIFIC LAGNA
    'GANDHARV
    If (LG = 2 Or LG = 7) And SK(6) = 1 And SK(7) = 1 Then
        tt (Space(iLM) & "GANDHARV YOG")
        tt (Space(iLM) & "     Lagan is Vrish or Tula.  Guru and Shukar are placed in kender")
        tt (Space(iLM) & "houses.")
        tt ("")
        sYog_Forms(1) = "Y"
    End If
    'DEV_1
    If LG = 2 And iHsOfPlt(3) = 1 And SK(2) = 1 And SK(6) = 1 And SK(8) = 1 Then
        tt (Space(iLM) & "DEV YOG")
        tt (Space(iLM) & "     Chander is placed in Vrish  lagan.  Planets  Suraj,  Guru and")
        tt (Space(iLM) & "Shani are placed in kender houses.")
        tt ("")
        sYog_Forms(2) = "Y"
    End If
    'DEV_2
    If LG = 7 And iHsOfPlt(2) = 7 And iHsOfPlt(3) = 7 And SDH(7) = 1 Then
        tt (Space(iLM) & "DEV YOG")
        tt (Space(iLM) & "     In Tula lagan KUNDLI, conjunction of Suraj and  Chander, seen")
        tt (Space(iLM) & "by the benefics, is occupying 7th house.")
        tt ("")
        sYog_Forms(3) = "Y"
    End If
    'DEV_3
    If (LG = 1 Or LG = 5 Or LG = 9) And iHsOfPlt(4) = 1 And (DG(4, 2) = 1 Or DG(4, 3) = 1 Or DG(4, 6) = 1) Then
        tt (Space(iLM) & "DEV YOG")
        tt (Space(iLM) & "     Mangal is placed in 1st house in Mesh/Simha/Dhan lagan KUNDLI.")
        tt (Space(iLM) & "Mangal is also aspected by Mitar Grahas.")
        tt ("")
        sYog_Forms(4) = "Y"
    End If
    'SARASWATI
    If LG = 9 And iHsOfPlt(3) = 4 And iHsOfPlt(6) = 8 Then
        tt (Space(iLM) & "SARASWATI YOG")
        tt (Space(iLM) & "     In  Dhan lagan KUNDLI, Chander and Guru are placed in 4th and")
        tt (Space(iLM) & "8th houses respectively.")
        tt ("")
        sYog_Forms(5) = "Y"
    End If
    'DEVENDER
    If PV(1, 11) = 1 And (LG = 2 Or LG = 5 Or LG = 8 Or LG = 11) And (iHsOfPlt(HL(2)) = 10 Or iHsOfPlt(HL(10)) = iHsOfPlt(HL(2))) Then
        tt (Space(iLM) & "DEVENDER YOG")
        tt (Space(iLM) & "     In Vrish/Simha/Vrischik/Kumbha lagan KUNDLI, there is Privar-")
        tt (Space(iLM) & "tan yog between the lords of 1st house & 11th house.  Lord  of  2nd")
        tt (Space(iLM) & "house,in conjunction with lord of 10th house,is placed in 10 house.")
        tt ("")
        sYog_Forms(6) = "Y"
    End If
    'AKHAND SAMARAJYA PATI YOG
    If (LG = 2 Or LG = 11) And ((iFNR(iHsOfPlt(6) - iHsOfPlt(3), 3) = 0) Or (iFNR(iHsOfPlt(HL(2)) - iHsOfPlt(3), 3) = 0) Or (iFNR(iHsOfPlt(HL(9)) - iHsOfPlt(3), 3) = 0)) Then
        tt (Space(iLM) & "AKHAND SAMARAJYA-PATI YOG")
        tt (Space(iLM) & "     Lagan is either Vrish or Kumbha.  Guru and lords or 2nd & 9th")
        tt (Space(iLM) & "houses are placed in kender to Chander.")
        tt ("")
        sYog_Forms(7) = "Y"
    End If
    'RAJ RAJESHWAR YOG
    If LG = 4 And iHsOfPlt(3) = 1 And iHsOfPlt(2) = 9 Then
        tt (Space(iLM) & "RAJ-RAJESWAR YOG")
        tt (Space(iLM) & "     RAJ-RAJESWAR yog is formed as Som is placed in Karak lagan and")
        tt (Space(iLM) & "Ravi is in 9th house.")
        tt ("")
        sYog_Forms(8) = "Y"
    End If
    'RUDAR YOG_1
    If (LG = 8 Or LG = 9) And iHsOfPlt(6) = 12 And (iHsOfPlt(8) = 11 Or iHsOfPlt(2) = 11) Then
        tt (Space(iLM) & "RUDAR YOG")
        tt (Space(iLM) & "    RUDAR yog forms when Guru is placed in 12th house (in Dhan/Meen")
        tt (Space(iLM) & "lagan KUNDLI) and Sani/Ravi is in 11th house.")
        tt ("")
        sYog_Forms(9) = "Y"
    End If
    'GAJPATI YOG
    If LG = 1 And iHsOfPlt(7) = 1 And DH(4, 1) = 1 And DH(8, 1) = 1 And DH(6, 1) = 1 And iHsOfPlt(2) = 7 And iHsOfPlt(3) = 7 And iHsOfPlt(5) = 7 Then
        tt (Space(iLM) & "GAJPATI YOG")
        tt (Space(iLM) & "    GAJPATI YOG is formed as Shukar is placed in Mesh lagan and is")
        tt (Space(iLM) & "aspected by all planets.")
        tt ("")
        sYog_Forms(10) = "Y"
    End If
    'RAHU KRITO ARISHAT BHANG
    If (LG = 1 Or LG = 2 Or LG = 4) And (iHsOfPlt(9) <> 2 Or iHsOfPlt(9) <> 9 Or iHsOfPlt(9) <> 10) Then
        tt (Space(iLM) & "RAHU KRITO ARIST BHANG YOG")
        tt (Space(iLM) & "     RAHU KRITO ARISTBHANG YOG is formed as it is placed in a house")
        tt (Space(iLM) & "other than 2nd/9th/10th, in a KUNDLI of Mesh/Vrishabha/Karka lagan.")
        tt ("")
        sYog_Forms(11) = "Y"
    End If
    '------------------------------------------------------------------
    'YOGAS THROUGH Houses and Lords only (without any additional condition)
    '101. VIPREET RAAJYOG
    iX = HL(6): iY = HL(8): iZ = HL(12)
    If SP(iX) = 1 And SP(iY) = 1 And SP(iZ) = 1 Then
        tt (Space(iLM) & "VIPREET RAAJYOG")
        tt (Space(iLM) & "     All the 3 lords of Trik houses are placed in Trik houses.")
        tt ("")
        sYog_Forms(101) = "Y"
    End If
    '102. HARSH
    If iHsOfPlt(HL(6)) = 6 Then
        tt (Space(iLM) & "HARSH YOG")
        tt (Space(iLM) & "     Lord of 6th house is placed in 6th house.")
        tt ("")
        sYog_Forms(102) = "Y"
    End If
    '103. SARAL
    If iHsOfPlt(HL(8)) = 8 Then
        tt (Space(iLM) & "SARAL YOG")
        tt (Space(iLM) & "     Lord of eithth house is placed in 8th house.")
        tt ("")
        sYog_Forms(103) = "Y"
    End If
    '104. VIMAL
    If iHsOfPlt(HL(12)) = 12 Then
        tt (Space(iLM) & "VIMAL YOG")
        tt (Space(iLM) & "     Lord of 12th house is placed in 12th house.")
        tt ("")
        sYog_Forms(104) = "Y"
    End If
    '105. BRAHMAND
    If BP(3) + BP(6) + BP(11) = 3 And SDG(HL(1)) = 1 Then
        tt (Space(iLM) & "BRAHAMAND YOG")
        tt (Space(iLM) & "     All the malefic planets are placed in 3rd, 6th and 11th houses")
        tt (Space(iLM) & "while lagnesh is aspected by the benefics.")
        tt ("")
        sYog_Forms(105) = "Y"
    End If
    '-------------------------------------------------------------------------
    'Without name of a planet, With other Conditions
    '106. BHERI
    If (GrhInBhav(1) + GrhInBhav(2) + GrhInBhav(7) + GrhInBhav(12) = 7) And (GB(HL(10)) = 1) Then 'GoSub 2340
        tt (Space(iLM) & "BHERI YOG")
        tt (Space(iLM) & "     All the 7  planets  are  occupying 1st, 2nd, 7th or 12th house")
        tt (Space(iLM) & "while lord of 10th house is strong.                       (VP,P193/new188)")
        tt ("")
        sYog_Forms(106) = "Y"
    End If
    '107. MATASYA
    If BP(9) > 0 And (BP(4) > 0 Or BP(8) > 0) And BP(5) > 0 And BS(5) > 0 Then
        tt (Space(iLM) & "MATSAYA YOG")
        tt (Space(iLM) & "     A paapi is present in  9th  house,  4th  or  8th house is also")
        tt (Space(iLM) & "having a paapi therein while 5th house is occupying papi and  Shubh")
        tt (Space(iLM) & "planet.")
        tt ("")
        sYog_Forms(107) = "Y"
    End If
    '108. CHAAMAR
    'X=HL(1) : IF RU(X)=1 AND SK(Z)=1 AND DG(X,6) THEN GOSUB
    '???MR
    '109. KAAHAL YOG
    If HL(4) <> HL(9) Then
        iX = GrTkGrSeGhr(HL(4), HL(9))
        If GB(HL(1)) = 1 And (iX = 1 Or iX = 4 Or iX = 7 Or iX = 10) Then
            tt (Space(iLM) & "KAHAL YOG")
            tt (Space(iLM) & "     Lagnesh is strong whereas lords of 4th & 9th  houses  are  in")
            tt (Space(iLM) & "kender to each other.")
            tt ("")
            sYog_Forms(109) = "Y"
        End If
    End If
    '110. CHHAP
    If iHsOfPlt(HL(1)) = 1 And PV(4, 10) = 1 Then
        tt (Space(iLM) & "CHHAP YOG")
        tt (Space(iLM) & "     Lagnesh is placed in lagan while there is Privartan yog between")
        tt (Space(iLM) & "the lords of 4th & 10th houses.")
        tt ("")
        sYog_Forms(110) = "Y"
    End If
    '111. PARVAT
    iX = HL(1): iY = HL(12): iZ = GrTkGrSeGhr(iX, iY)
    If HL(1) <> HL(12) Then
        If (iZ = 1 Or iZ = 4 Or iZ = 7 Or iZ = 10) And SDG(iX) = 1 And SDG(iY) = 1 Then
            tt (Space(iLM) & "PARVAT YOG")
            tt (Space(iLM) & "     Lagnesh is in kender to lord of 10th house & both are aspected")
            tt (Space(iLM) & "by the benefics.")
            tt ("")
            sYog_Forms(111) = "Y"
        End If
    End If
    '112. LAGNADHI
    If BP(4) > 0 Or (BS(6) > 0 And PDH(6) = 0 And SDH(6) > 0) Or (BS(7) > 0 And PDH(7) = 0 And SDH(7) > 0) Or (BS(8) > 0 And PDH(8) = 0 And SDH(8) > 0) Then
        tt (Space(iLM) & "LAGNADHI YOG")
        tt (Space(iLM) & "     Benefic planets are occupying the 6th, the  7th  and  the  8th")
        tt (Space(iLM) & "bhava from the Lagna and are not Paap  drishat  rather  are  Shubh")
        tt (Space(iLM) & "drishat.  Paap grahas are not placed in 4th house.")
        tt ("")
        sYog_Forms(112) = "Y"
    End If
    '113. LAGNESH KRITO ARISHAT BHANG
    If GB(HL(1)) = 1 And SK(HL(1)) = 1 And SDG(HL(1)) = 1 Then
        tt (Space(iLM) & "LAGNESH-KRITO-ARITHAT-BHANG YOG")
        tt (Space(iLM) & "     Lagnesh is strong, aspected by Shubh Grahas or  joining  Shubh")
        tt (Space(iLM) & "Grahas and is placed in kender houses.")
        tt ("")
        sYog_Forms(113) = "Y"
    End If
    '114. KHADAG
    iX = HL(1)
    If PV(2, 9) = 1 And (SK(iX) = 1 Or sT(iX) = 1) Then
        tt (Space(iLM) & "KHADAG YOG")
        tt (Space(iLM) & "     There is exchange yog between the lords of 2nd and 9th houses")
        tt (Space(iLM) & "Lagnesh is placed in kender/trine house.")
        tt ("")
        sYog_Forms(114) = "Y"
    End If
    '115. SHANKH
    iX = GrTkGrSeGhr(HL(5), HL(6))
    If (iX = 1 Or iX = 4 Or iX = 7 Or iX = 10) And GB(HL(1)) = 1 Then
        tt (Space(iLM) & "SHANKH YOG")
        tt (Space(iLM) & "     Lords of fifth & sixth  houses are placed in kender housxe with")
        tt (Space(iLM) & "respect to each other.  Lagnesh is strong.")
        tt ("")
        sYog_Forms(115) = "Y"
    End If
    '116. SHANKH
    iX = R(HL(1)): iY = R(HL(10))
    If (iX = 1 Or iX = 4 Or iX = 7 Or iX = 10) And (iY = 1 Or iY = 4 Or iY = 7 Or iY = 10) And GB(HL(9)) = 1 Then
        tt (Space(iLM) & "SHANKH YOG")
        tt (Space(iLM) & "     Lagnesh  and lord of 10th house are placed in Char Rasis. Lord")
        tt (Space(iLM) & "of 9th house is strong.")
        tt ("")
        sYog_Forms(116) = "Y"
    End If
    '117.LAKSHAMI
    X = HL(9)
    If SK(X) = 1 And (RU(X) = 1 Or RA(X) = 1) And GB(HL(1)) = 1 Then
        tt (Space(iLM) & "LAKSHAMI YOG")
        tt (Space(iLM) & "     Lord of 9th house (in its Own/Uchha rasi) is placed in  Kender")
        tt (Space(iLM) & "house.  Lagnesh is strong.")
        tt ("")
        sYog_Forms(117) = "Y"
    End If
    '118. SRINATH
    X = HL(10)
    If RU(X) = 1 And iHsOfPlt(X) = iHsOfPlt(HL(9)) And iHsOfPlt(HL(7)) = 10 Then
        tt (Space(iLM) & "SHRI NATH YOG")
        tt (Space(iLM) & "     Lord  of 10th house is in its Uchha rasi and is in conjunction")
        tt (Space(iLM) & "with lord of 9th house.")
        tt ("")
        sYog_Forms(118) = "Y"
    End If
    '119. NABHAS
    iA = 0
    If (iHsOfPlt(3) = 10 And RA(3) = 1) Or (iHsOfPlt(5) = 10 And RA(5) = 1) Or (iHsOfPlt(6) = 10 And RA(6) = 1) Or (iHsOfPlt(7) = 10 And RA(7) = 1) Then iA = 1
    If iA = 1 And iHsOfPlt(HL(1)) = 10 And iHsOfPlt(HL(9)) = 9 Then
        tt (Space(iLM) & "NABHAS YOG")
        tt (Space(iLM) & "     iA benefic planet of its own rasi is placed in 10th house which")
        tt (Space(iLM) & "is  also  conjoined  with  lagnesh.  Lord of 9th house is placed in")
        tt (Space(iLM) & "9th house.")
        tt ("")
        sYog_Forms(119) = "Y"
    End If
    '120. JAYA
    If RN(HL(6)) = 1 And RU(HL(10)) = 1 Then
        tt (Space(iLM) & "JAYA YOG")
        tt (Space(iLM) & "     Lords of 6th house  & 10th houses are placed  in  their  Neech")
        tt (Space(iLM) & "rasi and Uchha rasi respectively.")
        tt ("")
        sYog_Forms(120) = "Y"
    End If
    '121.SHIV
    If iHsOfPlt(HL(5)) = 9 And iHsOfPlt(HL(9)) = 10 And iHsOfPlt(HL(10)) = 5 Then
        tt (Space(iLM) & "SHIV YOG")
        tt (Space(iLM) & "     Lords of house No.5, 9 and 10 are placed in house No.9, 10 and")
        tt (Space(iLM) & "5 respectively.")
        tt ("")
        sYog_Forms(121) = "Y"
    End If
    '122. NIRMAAN
    If LG <> 6 Then
        If iHsOfPlt(HL(2)) = iHsOfPlt(HL(9)) And SDG(HL(2)) = 1 Then
            tt (Space(iLM) & "NIRMAAN YOG")
            tt (Space(iLM) & "     There is conjunction of lord of 2nd house & lord of 9th house,")
            tt (Space(iLM) & "aspected by Shubh Grahas.")
            tt ("")
            sYog_Forms(122) = "Y"
        End If
    End If
    '123. BHHAGYAVAAN
    If LG <> 5 Or LG <> 7 Or LG <> 11 Then 'Srimali has not given this condition at page 75/JyotishYogDeepika
        X = HL(4): Y = HL(5): Z = HL(9)
        If iHsOfPlt(X) = iHsOfPlt(Y) And iHsOfPlt(X) = iHsOfPlt(Z) And SK(X) = 1 Then
            tt (Space(iLM) & "BHAGYAVAN YOG")
            tt (Space(iLM) & "     There is conjunction of lords of 4th house, 5th house and  9th")
            tt (Space(iLM) & "house in any Kender Bhava.")
            tt ("")
            sYog_Forms(123) = "Y"
        End If
    End If
    '124. LAKSHAMI PRAPATI ???MR
        sYog_Forms(124) = "Y"
    '125. SAARV BHAUM  ???MR
        sYog_Forms(125) = "Y"
    '126. SHATRU VRIDHI
    X = iHsOfPlt(HL(6)): Y = iHsOfPlt(HL(8)): iA = 0
    '???MR
    'If shubh grahas are joining Yuti of (6th+8th) in any house
    If X = Y And (iHsOfPlt(3) = X Or iHsOfPlt(5) = X Or iHsOfPlt(6) = X Or iHsOfPlt(7) = X) Then
        sYog_Forms(126) = "Y"
    ElseIf X = Y And X = 4 Then
        sYog_Forms(126) = "Y"
    End If
    If sYog_Forms(126) = "Y" Then
        tt (Space(iLM) & "SHATRU VRIDHI YOG")
        tt (Space(iLM) & "     There is a conjunction of lords of sixth house and 8th house.")
        tt (Space(iLM) & "Benefic planet is joining this conjuntion or this  Yuti is in 4th")
        tt (Space(iLM) & "house.")
        tt ("")
    End If
    '127. KOORAM
    iA = 0: iB = 0
    For Z = 2 To 8
        If PGRAH(Z) = 1 Then
            If (RU(Z) = 1 Or RA(Z) = 1 Or RM(Z) = 1) And (iHsOfPlt(Z) = 1 Or iHsOfPlt(Z) = 3 Or iHsOfPlt(Z) = 11) Then iB = iB + 1
        Else
            If (RU(Z) = 1 Or RA(Z) = 1 Or RM(Z) = 1) And (iHsOfPlt(Z) > 4 And iHsOfPlt(Z) < 8) Then iA = iA + 1
        End If
    Next Z
    If iA > 0 And iB > 0 Then
        tt (Space(iLM) & "KOORAM YOG")
        tt (Space(iLM) & "     A Shubh Graha of its Own/Uchha/Mitar rasi, is placed  in  5th/")
        tt (Space(iLM) & "6th/7th house whereas a Paap  Graha of its Own/Uchha/Mitar rasi, is")
        tt (Space(iLM) & "located in 1st/3rd/11th house.")
        tt ("")
        sYog_Forms(127) = "Y"
    End If
    '128. PADAM
    X = iFNR(iHsOfPlt(3) + 7, 12) + 1 '9th bhava with respect to Moon
    If iHsOfPlt(HL(9)) = 9 And iHsOfPlt(HL(X)) = 9 Then
        tt (Space(iLM) & "PADAM YOG")
        tt (Space(iLM) & "     Lord of 9th house is placed in 9th house in  conjunction  with")
        tt (Space(iLM) & "lord of 9th house when counted from Chander Rasi.")
        tt ("")
        sYog_Forms(128) = "Y"
    End If
    '129. HARIHARBRAHAM YOG
    Z = iHsOfPlt(HL(2))
    X = iFNR(Z + 6, 12) + 1
    Y = iFNR(Z + 10, 12) + 1
    If BS(X) + BS(Y) = 3 Then
        tt (Space(iLM) & "HARI-HAR-BRAHAM YOG")
        tt (Space(iLM) & "     The benefic planets are placed in 8th/12th house from the lord")
        tt (Space(iLM) & "of 2nd house.")
        tt ("")
        sYog_Forms(129) = "Y"
    End If
    'HARIHARBRAHAM YOG
    P = iHsOfPlt(HL(1)) 'House No.of Lagnesh
    X = iFNR(P + 2, 12) + 1 'Bhav No.from lagan (of 4th house from Lagnesh
    Y = iFNR(P + 8, 12) + 1 'Bhav No.from lagan (of 10th  ''   ''   ''
    Z = iFNR(P + 9, 12) + 1 'Bhav No.from lagan (of 11th  ''   ''   ''
    iA = 0
    'For Q = 2 To 7
    '    If Q = 2 Or Q = 4 Or Q = 7 Then GoTo 5780 Else GoTo 5790
    '    If iHsOfPlt(Q) = X Or iHsOfPlt(Q) = Y Or iHsOfPlt(Q) = Z Then iA = iA + 1
    'Next Q
    'If iA = 3 Then 'GoSub 3550
    '    PrintLine(1, "HARI-HAR-BRAHAM YOG
    '    PrintLine(1, "     Suraj, Mangal and Shukar are placed either  in  4th or 10th or
    '    PrintLine(1, "or 11th house from lagnesh.
    '    Tx=Tx & vbnewline: CC = CC + 4
    'sYog_Forms(130) = "Y"
    'End If
    'RISHI
    iA = 0: iB = 0
    For Z = 2 To 8
        If DH(Z, 1) = 1 Then iB = iB + 1
    Next Z
    For Z = 2 To 8
        If RA(Z) = 1 And SK(Z) = 1 Then iA = iA + 1
    Next Z
    If iA > 0 And iB > 0 Then
        tt (Space(iLM) & "RISHI YOG")
        tt (Space(iLM) & "     A planet of its own rasi, is placed in kender house.  Lagan is")
        tt (Space(iLM) & "aspected by 2 planets.")
        tt ("")
        sYog_Forms(131) = "Y"
    End If
    'PRIVARTAN
    For X = 1 To 12
        For Y = 1 To 12
            If PV(X, Y) = 1 Then
                iA = 1
                If X <> Y Then
                    tt (Space(iLM) & "PARIVARTAN YOG (EXCHANGE YOG)")
                    tt (Space(iLM) & "     Lord of house No. " & CStr(X) & "  is  placed   in  house  number " & CStr(Y))
                    tt (Space(iLM) & "whereas lord of house No. " & CStr(Y) & " is placed in house number " & CStr(X) & ".")
                    tt ("")
                    sYog_Forms(132) = "Y"
                End If
            End If
        Next Y
    Next X
    'MAHA LAKSHAMI
    X = HL(1): Y = HL(2)
    If sT(X) = 1 And iHsOfPlt(Y) = 11 And (SDH(2) = 1 Or BSD(2) = 1) Then
        tt (Space(iLM) & "MAHA-LAKSHAMI YOG")
        tt (Space(iLM) & "     Lagnesh is placed in trikon house and lord of 2nd house (Shubh")
        tt (Space(iLM) & "yukat/drishat) is in 11th house.")
        tt ("")
        sYog_Forms(133) = "Y"
    End If
    'LAKSHAMI PRAPATI
    X = HL(5): Y = HL(9)
    If iHsOfPlt(X) = 5 And iHsOfPlt(Y) = 9 Then
        'Do nothing
    ElseIf DG(X, Y) = 1 And DG(Y, X) = 1 Then
        tt (Space(iLM) & "LAKSHAMI PRAPATI YOG")
        tt (Space(iLM) & "     Lord of 5th house is placed in its own house whereas  lord of")
        tt (Space(iLM) & "9th house is placed in 9th house (or are aspecting each other).")
        tt ("")
        sYog_Forms(134) = "Y"
    End If
    'MAHABHAGYA
    iA = 0: iB = 0: iX = 0
    For Z = 1 To 3
        If R(Z) Mod 2 = 0 Then iA = iA + 1 'in Even signs
        If R(Z) Mod 2 = 1 Then iB = iB + 1 'in Odd signs
    Next Z
    If FNR((dPlt(2) - dPlt(1)), 360) < 180 Then iX = 1 'This is night birth
    If iA = 3 And iX = 1 And UCase(sGender) = "FEMALE" Then 'Gender
        tt ("MAHABHAGYA YOG")
        tt ("     Lagan, Surya  and  Chander,  all  the three are placed in even")
        tt ("rashis, birth is during night time & being the female  native, this")
        tt ("is Mahabhagya yog.")
        tt ("")
    ElseIf iB = 3 And iX = 0 And UCase(sGender) = "MALE" Then
        tt ("MAHABHAGYA YOG")
        tt ("     Lagan, Surya  and  Chander, all  the  three  are placed in odd")
        tt ("rashis, birth is during day time and being the male native, this is")
        tt ("Mahabhagya yog.")
        tt ("")
       sYog_Forms(135) = "Y"
    End If
    'MRIGENDER YOG (NEECH BHANG RAJYOG)
    For Z = 2 To 8
        If RN(Z) = 1 And SK(RL(U(HL(iHsOfPlt(Z))))) = 1 Then
            tt (Space(iLM) & "NEECH-BHANG RAJYOG (from Uchh Rashish)")
            tt (Space(iLM) & "     The planet " & sPltNamFulHin(Z) & " occupying its Neech-Rasi is forming Neech")
            tt (Space(iLM) & "Bhang Rajyog in the KUNDLI  because  lord  of UCHHA-RASI,  of  the")
            tt (Space(iLM) & "planet which is dispositor of Neech Graha,i.e. " & sPltNamFulHin(RL(U(HL(iHsOfPlt(Z))))))
            tt (Space(iLM) & "is placed in Kender house to Lagan.")
            tt ("")
            sYog_Forms(136) = "Y"
        ElseIf RN(Z) = 1 And SK(HL(iHsOfPlt(Z))) = 1 Then
            tt (Space(iLM) & "NEECH-BHANG RAJYOG (Dispositor from Lagan)")
            tt (Space(iLM) & "     The planet " & sPltNamFulHin(Z) & " occupying its Neech-Rasi is forming Neech")
            tt (Space(iLM) & "Bhang Raajyog in the  KUNDLI  because  dispositor  of Neech Graha")
            tt (Space(iLM) & "i.e. " & sPltNamFulHin(HL(iHsOfPlt(Z))) & " placed in Kender house from Lagna.")
            tt ("")
            sYog_Forms(136) = "Y"
        End If
    Next Z
    'NRIP (DIGBAL)
    iA = 0
    If iHsOfPlt(2) = 10 Then iA = iA + 1
    If iHsOfPlt(3) = 4 Then iA = iA + 1
    If iHsOfPlt(4) = 10 Then iA = iA + 1
    If iHsOfPlt(5) = 1 Then iA = iA + 1
    If iHsOfPlt(6) = 1 Then iA = iA + 1
    If iHsOfPlt(7) = 4 Then iA = iA + 1
    If iA > 1 Then
        tt (Space(iLM) & "DIK BAL YOG")
        tt (Space(iLM) & "     Because more than one  planet  is  gaining  Dik-Bal, therefore")
        tt (Space(iLM) & "Dikbal yog forms.")
        tt ("")
        sYog_Forms(137) = "Y"
    End If
    'NRIP YOG (UCHHA)
    iA = 0
    For Z = 2 To 8
        If RU(Z) = 1 Then iA = iA + 1
    Next Z
    If iA > 1 Then
        tt (Space(iLM) & "NRIP YOG")
        tt (Space(iLM) & "     Because  more  than  one  planet is placed in respective Uchha")
        tt (Space(iLM) & "rashis, Nrip yog forms.")
        tt ("")
        sYog_Forms(138) = "Y"
    End If
    'KULWARDHAN YOG
    iA = 0
    For Z = 4 To 8
        If FNR(R(Z) - LG, 12) = 4 Or FNR(R(Z) - R(2), 12) = 4 Or FNR(R(Z) - R(3), 12) = 4 Then iA = iA + 1
    Next Z
    If iA = 5 Then
        tt (Space(iLM) & "KULWARDHAN YOG")
        tt (Space(iLM) & "     All the planets are  placed  in  5th house  with  respect  to")
        tt (Space(iLM) & "Sudarshan Chakar.")
        tt ("")
        sYog_Forms(139) = "Y"
    End If
    'VANCHANA CHOR BHETI
    X = HL(1)
    If BP(1) > 0 And (iHsOfPlt(8) = X Or iHsOfPlt(9) = X Or iHsOfPlt(10) = X) Then 'GoSub 2480
        tt (Space(iLM) & "VANCHANA CHOR BHETI YOG")
        tt (Space(iLM) & "     A paap planet is present in  Lagna  bhava  and  lagnesh is in")
        tt (Space(iLM) & "conjunction with Rahu/Shani/Ketu.")
        tt ("")
        sYog_Forms(140) = "Y"
    End If
    'CHAMAR YOG (With Guru)
    X = HL(1)
    If RU(X) = 1 And SK(X) = 1 And DG(X, 6) = 1 Then
        tt (Space(iLM) & "CHAMAR YOG (With Guru)")
        tt (Space(iLM) & "     Lagnesh of Uchha rasi, is placed in Kender and is aspected  by")
        tt (Space(iLM) & "Guru.")
        tt ("")
        sYog_Forms(141) = "Y"
    End If
    '142. VIDESH YATRA YOG (SHRIMALI)
    If (iHsOfPlt(HL(1)) = 1 And iHsOfPlt(HL(9)) = 9) Or iHsOfPlt(HL(1)) = 9 And iHsOfPlt(HL(9)) = 1 Then
        tt (Space(iLM) & "VIDESH YATRA YOG")
        tt (Space(iLM) & "     Either Lagnesh and Navmesh are in their own houses or are having")
        tt (Space(iLM) & "Parivartan Yoga.")
        tt ("")
        sYog_Forms(142) = "Y"
    End If
End Sub
Private Sub Yogas_Particular()
    'YOGAS THROUGH RASIS AND PLANETS ONLY     (Originally coded on 25.10.1995)
    Dim P, X, Y, Z As Integer
    '--------------------------------------------
    Dim C, D As Integer
    '===========================================================================
    Call PrintTopMargin6Rows
    PrintTxtCentered50 ("MAJOR SPECIFIC YOGAS FOUND IN THE HOROSCOPE")
    'PrintTxtCentered50 ("===========================================")
    tt ("")
    '==========================================================================
    'YOGAS THROUGH PLANETS AND RASHIES ONLY          30.12.1994 ******
    'There is no condition of planets' name, aspect of a planet/Lord,  malefic/benefic or
    'Swa/Shatru/Sama/Uchh/Neech/MoolTrikona Rashi, Uday/Astha/Vakri etc.
    'RAJJU, MUSAL, NAL YOG
    'All planets in Chara Rashis
    iA = 0
    iB = 0
    C = 0
    For Z = 2 To 8
        If R(Z) = 1 Or R(Z) = 4 Or R(Z) = 7 Or R(Z) = 10 Then iA = iA + 1
        If R(Z) = 2 Or R(Z) = 5 Or R(Z) = 8 Or R(Z) = 11 Then iB = iB + 1
        If R(Z) = 3 Or R(Z) = 6 Or R(Z) = 9 Or R(Z) = 12 Then C = C + 1
    Next Z
    If iA = 7 Then
        tt (Space(iLM) & "RAJJU YOG (7 Grahas in Char Rashies)")
        tt (Space(iLM) & "     All the 7 planets are placed in CHAR RASIS,hence RAJJU yog is")
        tt (Space(iLM) & "forming.")
        tt ("")
        sYog_Forms(201) = "Y"
    ElseIf iB = 7 Then
        'MUSAL YOG
        'All planets in Sathir Rashis
        tt (Space(iLM) & "MUSAL YOG (7 Grahas in Achar Rashies)")
        tt (Space(iLM) & "     All the 7 planets are placed in SATHIR RASIS, so,MUSAL yog is")
        tt (Space(iLM) & "forming.")
        tt ("")
        sYog_Forms(202) = "Y"
    ElseIf C = 7 Then
        'NAL YOG
        tt (Space(iLM) & "NAL YOG (7 Grahas in Dwiswabhav Rashies)")
        tt (Space(iLM) & "     All the 7 planets are placed in DWISWABHAV RASIS, hence NAL YOG")
        tt (Space(iLM) & "is forming.")
        tt ("")
        sYog_Forms(203) = "Y"
    End If
    '----------------------------------------
    'CHATUSCHAKRA YOG
    iA = 0
    For Z = 2 To 8
        If R(Z) = 5 Or R(Z) = 6 Or R(Z) = 8 Or R(Z) = 11 Or R(Z) = 12 Then iA = iA + 1
    Next Z
    If iA = 7 Then
        tt (Space(iLM) & "CHATUSCHAKRA YOG (7 Grahas in specific Rashies")
        tt (Space(iLM) & "     All the 7 planets are placed in 5,6,8,11 & 12 rasis,hence")
        tt (Space(iLM) & "CHATUSCHAKRA yog is forming.")
        tt ("")
        sYog_Forms(204) = "Y"
    End If
    '----------------------------------------
    'Hora Ratnam, Page 18:  Maan Sagari Page 218 YogayogNirupan
    'SINHANSAN YOG
    iA = 0
    For Z = 2 To 8
        If R(Z) = 2 Or R(Z) = 5 Or R(Z) = 6 Or R(Z) = 8 Or R(Z) = 9 Or R(Z) = 11 Or R(Z) = 12 Then iA = iA + 1
    Next Z
    If iA = 7 Then
        tt (Space(iLM) & "SINHANSAN YOG (7 Grahas in specific Rashies)")
        tt (Space(iLM) & "     All the 7 planets are placed in 2,5,6,8,9,11 & 12 RASIS,hence")
        tt (Space(iLM) & "SINHANSAN yog is forming.")
        tt ("")
        sYog_Forms(205) = "Y"
    End If
    'KANAK DAND YOG
    iA = 0
    For Z = 2 To 8
        If R(Z) = 1 Or R(Z) = 2 Or R(Z) = 7 Or R(Z) = 12 Then iA = iA + 1
    Next Z
    If iA = 7 Then
        tt (Space(iLM) & "KANAK DAND YOG (7 Grahas in specific Rashies)")
        tt (Space(iLM) & "     All the 7 planets are placed in 1, 2, 7 and 12 RASIS, hence")
        tt (Space(iLM) & "KANAK DAND yog is forming.")
        tt ("")
        sYog_Forms(206) = "Y"
    End If
    iA = 0
    For Z = 2 To 8
        If R(Z) = 2 Or R(Z) = 3 Or R(Z) = 8 Or R(Z) = 9 Then iA = iA + 1
    Next Z
    If iA = 7 Then
        tt (Space(iLM) & "DAMRUK YOG (7 Grahas in specific Rashies)")
        tt (Space(iLM) & "     All the 7 planets are placed in 2,3,8 & 9 RASIS ,hence")
        tt (Space(iLM) & "DAMRUK yog is forming.")
        tt ("")
        sYog_Forms(207) = "Y"
    End If
    'DAMRUK YOG
    iA = 0
    For Z = 2 To 8
        If R(Z) = 5 Or R(Z) = 6 Or R(Z) = 11 Or R(Z) = 12 Then iA = iA + 1
    Next Z
    If iA = 7 Then
        tt (Space(iLM) & "DAMRUK YOG (7 Grahas in specific Rashies)")
        tt (Space(iLM) & "     All the 7 planets are placed in 5, 6, 11 and 12 RASIS, hence")
        tt (Space(iLM) & "DAMRUK yog is forming.")
        tt ("")
        sYog_Forms(208) = "Y"
    End If
    'DOLA (CHHATAR-PRAD, DHAWAJOTTAM) YOG
    iA = 0
    For Z = 2 To 8
        If R(Z) = 1 Or R(Z) = 2 Or R(Z) = 12 Then iA = iA + 1
    Next Z
    If iA = 7 Then
        tt (Space(iLM) & "DOLA (CHHATAR-PRAD, DHAWAJOTTAM) YOG, 7 Grahas in specific Rashies)")
        tt (Space(iLM) & "     All the 7 planets are placed in 1, 2 and 12 RASIS, hence")
        tt (Space(iLM) & "DOLA (OR CHHATAR-PRAD OR DHAWAJOTTAM yog is forming.")
        tt ("")
        sYog_Forms(209) = "Y"
    End If
    'RAJ YOG (7 Grah in 2,9,12 Rashies)")
    iA = 0
    For Z = 2 To 8
        If R(Z) = 2 Or R(Z) = 9 Or R(Z) = 12 Then iA = iA + 1
    Next Z
    If iA = 7 Then
        tt (Space(iLM) & "RAJ YOG (7 Grah in 2,9,12 Rashies)")
        tt (Space(iLM) & "     All the 7 planets are placed in 2,9 & 12 RASIS, hence")
        tt (Space(iLM) & "RAJYOG is forming.")
        tt ("")
        sYog_Forms(210) = "Y"
    End If
    'RAJ YOG (2,3,5,6,9 & 12 RASIS)
    iA = 0
    For Z = 2 To 8
        If R(Z) = 2 Or R(Z) = 3 Or R(Z) = 5 Or R(Z) = 6 Or R(Z) = 9 Or R(Z) = 12 Then iA = iA + 1
    Next Z
    If iA = 7 Then
        tt (Space(iLM) & "RAJ YOG  (7 Grahas in specific Rashies)")
        tt (Space(iLM) & "     All the 7 planets are placed in 2,3,5,6,9 & 12 RASIS, hence")
        tt (Space(iLM) & "RAJYOG is forming.")
        tt ("")
        sYog_Forms(211) = "Y"
    End If
    'HANS YOG
    iA = 0
    For Z = 2 To 8
        If R(Z) = 1 Or R(Z) = 7 Or R(Z) = 8 Or R(Z) = 9 Or R(Z) = 10 Or R(Z) = 11 Then iA = iA + 1
    Next Z
    If iA = 7 Then
        tt (Space(iLM) & "HANS YOG (7 Grahas in 1,7,8,9,10 & 11 RASIS")
        tt (Space(iLM) & "     All the 7 planets are placed in 1,7,8,9,10 & 11 RASIS, hence")
        tt (Space(iLM) & "HANS YOG is forming.")
        tt ("")
        sYog_Forms(212) = "Y"
    End If
    'RAJHANS YOG (Maan Sagari, Page 228)
    iA = 0
    For Z = 2 To 10
        If R(Z) = 1 Or R(Z) = 3 Or R(Z) = 5 Or R(Z) = 7 Or R(Z) = 9 Or R(Z) = 11 Then iA = iA + 1
    Next Z
    If iA = 9 Then
        tt (Space(iLM) & "RAJHANS YOG (Maan Sagar,  7 Grahas in specific Rashies)")
        tt (Space(iLM) & "     All the 9 planets are placed in 1,3,5,7,9 & 11 RASIS, hence")
        tt (Space(iLM) & "RAJHANS YOG is forming.")
        tt ("")
        sYog_Forms(213) = "Y"
    End If
    'VEENA (or VALLAKI) YOG)
    If HO = 7 Then
        tt (Space(iLM) & "VEENA YOG (or VALLAKI YOG, UNDER NABHAS-SANKHYA")
        tt (Space(iLM) & "     All seven planets are placed in any seven rashis.")
        tt ("")
        sYog_Forms(214) = "Y"
    End If
    'DAMINI (or DAAM) YOG
    If HO = 6 Then
        tt (Space(iLM) & "DAMINI YOG (or DAAM YOG, UNDER NABHAS-SANKHYA)")
        tt (Space(iLM) & "     All the seven planets are posited in any six rashis.")
        tt ("")
        sYog_Forms(215) = "Y"
    End If
    'PAASH
    If HO = 5 Then
        tt (Space(iLM) & "PAASH YOG (UNDER NABHAS-SANKHYA)")
        tt (Space(iLM) & "     All the 7 planets are posited in 5 rashis.")
        tt ("")
        sYog_Forms(216) = "Y"
    End If
    'KEDAR
    If HO = 4 Then
        tt (Space(iLM) & "KEDAR YOG (UNDER NABHAS-SANKHYA)")
        tt (Space(iLM) & "     All the seven planets are posited in the four rashis.")
        tt ("")
        sYog_Forms(217) = "Y"
    End If
    'SHOOL
    If HO = 3 Then
        tt (Space(iLM) & "SHOOL YOG (UNDER NABHAS-SANKHYA)")
        tt (Space(iLM) & "     All the seven planets are posited in three rashis.")
        tt ("")
        sYog_Forms(218) = "Y"
    End If
    'YUG
    If HO = 2 Then
        tt (Space(iLM) & "YUG YOG (UNDER NABHAS-SANKHYA)")
        tt (Space(iLM) & "     All the 7 planets are posited in two rashis.")
        tt ("")
        sYog_Forms(219) = "Y"
    End If
    'GOL
    If HO = 1 Then
        tt (Space(iLM) & "GOL YOG (UNDER NABHAS-SANKHYA)")
        tt (Space(iLM) & "     All the seven planets are posited in any one rashi.")
        tt ("")
        sYog_Forms(220) = "Y"
    End If
    'KAILASH YOG
    If (R(3) = 9 Or R(3) = 12) And GrTkGrSeGhr(2, 3) = 7 And (iHsOfPlt(4) = 1 Or iHsOfPlt(4) = 5 Or iHsOfPlt(4) = 10) And (iHsOfPlt(8) = 1 Or iHsOfPlt(8) = 5 Or iHsOfPlt(8) = 10) Then
        tt (Space(iLM) & "KAILASH YOG")
        tt (Space(iLM) & "      KAILASH yog is formed as Som is in Dhan/Meen, Ravi is in 7th house")
        tt (Space(iLM) & "to Som whereas Mangal & Sani are placed either in 1st or 5th or 10th house")
        tt ("")
        sYog_Forms(221) = "Y"
    End If
    'Testing of Kaal Nidhi Yog
    'iHsOfPlt(6) = 2
    'iHsOfPlt(7) = iHsOfPlt(6)
    'iHsOfPlt(5) = iHsOfPlt(6)
    'DG(6, 5) = 1
    'DG(6, 7) = 1
    'LG = 10
    'GB(HL(1)) = 1  'Lagnesh strong
    'KAAL NIDHI YOG
    If (iHsOfPlt(6) = 2 Or iHsOfPlt(6) = 5) And ((iHsOfPlt(6) = iHsOfPlt(5) And iHsOfPlt(6) = iHsOfPlt(7)) Or (DG(6, 5) = 1 And DG(6, 7) = 1)) And (LG = 10 Or LG = 11 Or LG = 2 Or LG = 10 = 3) And GB(HL(1)) = 1 Then
            tt (Space(iLM) & "KAAL-NIDHI YOG")
            tt (Space(iLM) & "    KAAL-NIDHI YOG is formed as Guru while placed in 2nd/5th house,is")
            tt (Space(iLM) & "aspected by/placed in the rasi of Budh/Shukar. Rashi of Budh or Shukar")
            tt (Space(iLM) & "be in 5th house. Lagnesh must be strong")
            tt ("")
        sYog_Forms(222) = "Y"
    End If
    'PUNAR-HANS YOG (MaanSagari/YogayogPhal, Page 220)
    iX = 0
    For iPlt = 2 To 8
        If R(iPlt) = 1 Or R(iPlt) = 7 Or R(iPlt) = 8 Or R(iPlt) = 9 Or R(iPlt) = 11 Then iX = iX + 1
    Next iPlt
    If iX = 7 Then
        tt (Space(iLM) & "PUNAR-HANS YOG (Maan Sagari)")
        tt (Space(iLM) & "     All the seven planets occupying Mesh, Tula, Vrischik, Dhanu and Kumbha Rashies.")
        tt ("")
        sYog_Forms(223) = "Y"
    End If
    'CHAAP YOG (means Dhanus, MaanSagari/YogayogPhal, Page 220)
    If R(4) = 1 And R(7) = 11 And (R(6) = 9 Or R(6) = 12) Then
        tt (Space(iLM) & "CHAAP YOG (Maan Sagari)")
        tt (Space(iLM) & "     Mangal is placed in Mesh, Guru is in own sign and Shukar is")
        tt (Space(iLM) & "occupying Kumbha Rashi.")
        tt ("")
        sYog_Forms(224) = "Y"
    End If
    'DAND YOG (means stick of wood called LAATHHI, MaanSagari/YogayogPhal, Page 220)
    iX = 0
    For iPlt = 2 To 8
        If R(iPlt) = 3 Or R(iPlt) = 4 Or R(iPlt) = 6 Or R(iPlt) = 9 Or R(iPlt) = 12 Then iX = iX + 1
    Next iPlt
    If iX = 7 Then
        tt (Space(iLM) & "DAND YOG (Maan Sagari, 7 Grahas in specific Rashies)")
        tt (Space(iLM) & "     All the seven planets occupying Mithun, Karka, Kanya, Dhanu and Meen Rashies.")
        tt ("")
        sYog_Forms(225) = "Y"
    End If
    '226. MAHARAJA-ADHIRAJ YOG
    If LG = 1 And R(5) = 1 And R(6) = 4 Then
        tt (Space(iLM) & "MAHARAJA-ADHIRAJ YOG")
        tt (Space(iLM) & "     If Lagan is Mesh, Budh is in Lagan and Guru is placed in Karka Rashi.")
        tt ("")
        sYog_Forms(226) = "Y"
    End If
    'DIVYA YOG (SHRIMALI)
    iX = 0: iY = 0: iZ = 0: iA = 0: iB = 0
    Txt = ""
    If LG = 7 Then
        If R(3) = 9 And R(5) = 7 And R(3) = R(6) And R(3) = R(7) And R(4) = 6 And R(8) = 10 Then
            iX = 1
            Txt = "In Tula lagan, Budh is in 1st house, there is conjunction of Chander, Guru and Shukar."
            Txt = Txt & " Mangal is in Kanya and Shani in 4th house of Makar."
        End If
    ElseIf LG = 10 Then
        If R(3) = 4 And R(4) = 10 Then
            iY = 1
            Txt = "In Makar lagan, Chander is in Karka Rashi and Mangal is in Makar."
        End If
    ElseIf LG = 12 Then
        If GB_T(3) > 0 And R(4) = 10 And R(8) = 11 Then
            iZ = 1
            Txt = "In Meen lagan, Chander is Bali whereas Mangal is in Makar and Shani in Kumbha."
        End If
    ElseIf R(5) = 6 And R(3) = 12 And R(4) = 4 And (R(8) = 9 Or R(8) = 10) Then
            iA = 1
            Txt = "Budh is in Kanya Rashi, Chander in Meen, Mangal in Karka and Shani is either in Dhanu/Makar."
    ElseIf R(4) = 10 And R(2) = 1 And R(6) = 11 Then
            iB = 1
            Txt = "Mangal is in Makar Rashi, Surya in Mesh and Guru is in Kumbha Rashi."
    End If
    If iX = 1 Or iY = 1 Or iZ = 1 Or iA = 1 Or iB = 1 Then
        tt (Space(iLM) & "MAHARAJA-ADHIRAJ YOG")
        tt (Space(iLM) & Txt)
        tt ("")
        sYog_Forms(227) = "Y"
    End If
    '==========================================================================
    'YOGAS THROUGH PLANETS AND HOUSES ONLY          30.12.1994 ******
    'There is no condition of Rashi, name of a planet, aspect of a planet/Lord, malefic/benefic or
    'Swa/Shatru/Sama/Uchh/Neech/MoolTrikona Rashi, Uday/Astha/Vakri etc.
    '==========================================================================
    'SHUBH KARTARI YOGA TO BHAVA
    BS(0) = BS(12): BS(13) = BS(1): BP_7(0) = BP_7(12): BP_7(13) = BP_7(1)
    '???MR  To check its feasibility
    For H = 1 To 12
        If BS(H - 1) > 0 And BS(H + 1) > 0 And BP_7(H - 1) = 0 And BP_7(H + 1) = 0 Then
            tt (Space(iLM) & "SHUBH KARTARI YOG TO BHAVA")
            tt (Space(iLM) & "     House No. " & H & " is hemmed  in  between  two  benefic  planets,")
            tt (Space(iLM) & "therefore, the yog forms.")
            tt ("")
            sYog_Forms(251) = "Y"
        End If
    Next H
    'PAAP KARTARI YOGA TO BHAVA
    'BP(0) = BP(12): BP(13) = BP(1)
    For H = 1 To 12
        If BP_7(H - 1) > 0 And BP_7(H + 1) > 0 And BS(H - 1) = 0 And BS(H + 1) = 0 Then
            tt (Space(iLM) & "PAAP KARTARI YOG TO BHAVA")
            tt (Space(iLM) & "     House  No. " & CStr(H) & " is  hemmed  in  between  two  malefic planets")
            tt (Space(iLM) & "therefore, the yog forms.")
            tt ("")
            sYog_Forms(252) = "Y"
        End If
    Next H
    'SHUBH KARTARI TO GRAHA
    For Z = 2 To 8
        If BS(iHsOfPlt(Z) - 1) > 0 And BS(iHsOfPlt(Z) + 1) > 0 And BP_7(iHsOfPlt(Z) - 1) = 0 And BP_7(iHsOfPlt(Z) + 1) = 0 Then
            tt (Space(iLM) & "SHUBH KARTARI YOG TO GRAH")
            tt (Space(iLM) & "     " & sPltNamFulHin(Z) & " is hemmed in between two benefic planets, therefore,")
            tt (Space(iLM) & "the yog forms.")
            tt ("")
            sYog_Forms(253) = "Y"
        End If
    Next Z
    'PAAP KARTARI TO GRAHA
    For Z = 2 To 8
        If BP_7(iHsOfPlt(Z) - 1) > 0 And BP_7(iHsOfPlt(Z) + 1) > 0 And BS(iHsOfPlt(Z) - 1) = 0 And BS(iHsOfPlt(Z) + 1) = 0 Then
            tt (Space(iLM) & "PAAP KARTARI YOG TO GRAHA")
            tt (Space(iLM) & "     " & sPltNamFulHin(Z) & " is hemmed in between two malefic planets, therefore,")
            tt (Space(iLM) & "the yog forms.")
            tt ("")
            sYog_Forms(254) = "Y"
        End If
    Next Z
    'VASUMATI YOG
    iA = 0
    For Z = 2 To 8: X = iHsOfPlt(Z)
        If X = 3 Or X = 6 Or X = 10 Or X = 11 Then iA = iA + 1
    Next Z
    If iA = 7 Then
        tt (Space(iLM) & "VASUMATI YOG")
        tt (Space(iLM) & "     All the seven planets are occupying UPCHAY houses.  Hence, the")
        tt (Space(iLM) & "yog forms.")
        tt ("")
        sYog_Forms(255) = "Y"
    End If
    'NANDA YOG, Maan Sagari, Page 227)
    If HOR > 5 Then
        iA = 0: iB = 0
        For H = 1 To 12
            If GrhRKYInBhav(H) = 2 Then iA = iA + 1
            If GrhRKYInBhav(H) = 1 Then iB = iB + 1
        Next H
        If iA = 3 And iB = 3 Then
            tt (Space(iLM) & "NANDA YOG (Maan Sagari)")
            tt (Space(iLM) & "     3 houses of the KUNDLI are occupying two planets in each case")
            tt (Space(iLM) & "whereas  three  houses  of  the KUNDLI are occupying one planet in")
            tt (Space(iLM) & "each case.")
            tt ("")
            sYog_Forms(256) = "Y"
        End If
    End If
    'MALIKA
    iA = 0
    If HO = 7 Then
        For Z = 2 To 8
            For Y = 2 To 8
                If FNR(iHsOfPlt(Z) - iHsOfPlt(Y), 12) = 1 Then GoTo lblMalika
            Next Y
            Exit For
lblMalika:      iA = iA + 1
        Next Z
    End If
    If iA = 6 Then
        tt (Space(iLM) & "MALIKA YOG (or Pankati Yog")
        tt (Space(iLM) & "     All the seven planets are occupying seven  consecutive  houses")
        tt (Space(iLM) & "in the KUNDLI, hence Malika yog is forming.")
        tt ("")
        sYog_Forms(257) = "Y"
    End If
    '==================== NABHAS YOGAS ========================================
    'AAKRITI YOG**************************************************************
    'See also Page 181 of Parashari New Edition besides Srimali
    'SHAKAT (UNDER NABHAS-AAKRITI) 'Shakat means Cart, Rehri/Gadda/Chhakra
    If GrhInBhav(1) + GrhInBhav(7) = 7 Then
        tt (Space(iLM) & "SHAKAT YOG (UNDER NABHAS-AAKRITI")
        tt (Space(iLM) & "     All the 7 planets are placed either in the  first  house and/or in")
        tt (Space(iLM) & "the seventh house.")
        tt ("")
        sYog_Forms(258) = "Y"
    End If
    'GADA YOG (UNDER NABHAS-AAKRITI)
    If GrhInBhav(1) + GrhInBhav(4) + GrhInBhav(7) + GrhInBhav(10) = 7 Then
        If GrhInBhav(1) + GrhInBhav(4) = 7 Or GrhInBhav(4) + GrhInBhav(7) = 7 Or GrhInBhav(7) + GrhInBhav(10) = 7 Or GrhInBhav(10) + GrhInBhav(1) = 7 Then
            tt (Space(iLM) & "GADA YOG (UNDER NABHAS-AAKRITI")
            tt (Space(iLM) & "     All the 7 planets are placed in adjacent two kender houses.")
            tt ("")
            sYog_Forms(259) = "Y"
        End If
    End If
    'SHRINGATAK
    If GrhInBhav(1) + GrhInBhav(5) + GrhInBhav(9) = 7 Then
        tt (Space(iLM) & "SHRINGATAK YOG (UNDER NABHAS-AAKRITI")
        tt (Space(iLM) & "     All the seven planets are placed in 1st,5th & 9th houses only.")
        tt ("")
        sYog_Forms(260) = "Y"
    End If
    'PAKSHI (VIHAG)
    If GrhInBhav(4) + GrhInBhav(10) = 7 Then
        tt (Space(iLM) & "PAKASHI YOG (or Vihag Yog UNDER NABHAS-AAKRITI")
        tt (Space(iLM) & "     All the seven planets are placed in 4th and 10th houses only.")
        tt ("")
        sYog_Forms(261) = "Y"
    End If
    'HAL  (UNDER NABHAS-AAKRITI")
    If GrhInBhav(2) + GrhInBhav(6) + GrhInBhav(10) = 7 Or GrhInBhav(3) + GrhInBhav(7) + GrhInBhav(11) = 7 Or GrhInBhav(4) + GrhInBhav(8) + GrhInBhav(12) = 7 Then
        tt (Space(iLM) & "HAL YOG  (UNDER NABHAS-AAKRITI")
        tt (Space(iLM) & "     All the 7 planets are placed either in house numbers 2, 6, 10")
        tt (Space(iLM) & "or in house numbers 3, 7, 11 or in house numbers 4, 8, 12.")
        tt ("")
        sYog_Forms(262) = "Y"
    End If
    'AMAR OR KAMAL OR CHATUS-SAGAR
    If GrhInBhav(1) + GrhInBhav(4) + GrhInBhav(7) + GrhInBhav(10) = 7 Then
        tt (Space(iLM) & "KAMAL YOG (CHATUS SAGAR or AMAR UNDER NABHAS-AAKRITI")
        tt (Space(iLM) & "     All the seven planets are placed only in the kender houses.")
        tt ("")
        sYog_Forms(263) = "Y"
    End If
    'VAAPI
    If GrhInBhav(1) + GrhInBhav(4) + GrhInBhav(7) + GrhInBhav(10) = 0 Then
        tt (Space(iLM) & "VAAPI YOG (UNDER NABHAS-AAKRITI")
        tt (Space(iLM) & "     All  the  7 planets are placed in the houses other than kender")
        tt (Space(iLM) & "bhavas.")
        tt ("")
        sYog_Forms(264) = "Y"
    End If
    'YOOP
    If GrhInBhav(1) + GrhInBhav(2) + GrhInBhav(3) + GrhInBhav(4) = 7 Then
        tt (Space(iLM) & "YOOP YOG (UNDER NABHAS-AAKRITI")
        tt (Space(iLM) & "     All the 7 planets are occupying the 1st,2nd, 3rd & 4th houses.")
        tt ("")
        sYog_Forms(265) = "Y"
    End If
    'SHAR or ISHU
    If GrhInBhav(4) + GrhInBhav(5) + GrhInBhav(6) + GrhInBhav(7) = 7 Then
        tt (Space(iLM) & "SHAR (or ISHU Yog UNDER NABHAS-AAKRITI")
        tt (Space(iLM) & "     All the 7 planets are posited in the 4th,5th,6th & 7th houses.")
        tt ("")
        sYog_Forms(266) = "Y"
    End If
    'SHAKATI
    If GrhInBhav(7) + GrhInBhav(8) + GrhInBhav(9) + GrhInBhav(10) = 7 Then
        tt (Space(iLM) & "SHAKTI YOG (UNDER NABHAS-AAKRITI")
        tt (Space(iLM) & "     All  the  7  planets  are  posited in the 7th, 8th, 9th & 10th")
        tt (Space(iLM) & "houses.")
        tt ("")
        sYog_Forms(267) = "Y"
    End If
    'DAND
    If GrhInBhav(10) + GrhInBhav(11) + GrhInBhav(12) + GrhInBhav(1) = 7 Then
        tt (Space(iLM) & "DANDA YOG (UNDER NABHAS-AAKRITI")
        tt (Space(iLM) & "     All the 7 planets are posited in the 10th, 11th, 12th  and 1st")
        tt (Space(iLM) & "houses.")
        tt ("")
        sYog_Forms(268) = "Y"
    End If
    'NAUKA
    If GrhInBhav(1) + GrhInBhav(2) + GrhInBhav(3) + GrhInBhav(4) + GrhInBhav(5) + GrhInBhav(6) + GrhInBhav(7) = 7 Then 'GoSub 4680
        tt (Space(iLM) & "NAUKA YOG (UNDER NABHAS-AAKRITI")
        tt (Space(iLM) & "     All the 7 planets are in the seven houses from the Lagan (upto")
        tt (Space(iLM) & "7th house)")
        tt ("")
        sYog_Forms(269) = "Y"
    End If
    'RAAJYOGA          -Sarvarth Chintamani p-163/ch 9/s-127
    If GrhInBhav(1) + GrhInBhav(2) + GrhInBhav(3) + GrhInBhav(4) + GrhInBhav(5) + GrhInBhav(6) = 7 Then 'GoSub 4720
        tt (Space(iLM) & "RAJ YOG (7 Grah from 1-6)")
        tt (Space(iLM) & "     All the 7 planets are posited in the houses  from Lagan to 6th")
        tt (Space(iLM) & "house.")
        tt ("")
        sYog_Forms(270) = "Y"
    End If
    'KOOT
    If GrhInBhav(4) + GrhInBhav(5) + GrhInBhav(6) + GrhInBhav(7) + GrhInBhav(8) + GrhInBhav(9) + GrhInBhav(10) = 7 Then 'GoSub 4760
        tt (Space(iLM) & "KOOT YOG (UNDER NABHAS-AAKRITI")
        tt (Space(iLM) & "     All the seven  planets are in the  seven  houses  from the 4th")
        tt (Space(iLM) & "house  (upto 10th house).")
        tt ("")
        sYog_Forms(271) = "Y"
    End If
    'CHHATAR
    If GrhInBhav(7) + GrhInBhav(8) + GrhInBhav(9) + GrhInBhav(10) + GrhInBhav(11) + GrhInBhav(12) + GrhInBhav(1) = 7 Then 'GoSub 4800
        tt (Space(iLM) & "CHHATAR YOG (UNDER NABHAS-AAKRITI")
        tt (Space(iLM) & "     All the 7 planets are in the seven houses from  the  7th house")
        tt (Space(iLM) & "(upto 1st house).")
        tt ("")
        sYog_Forms(272) = "Y"
    End If
    'DHANUSH (or CHAAP YOG)
    If GrhInBhav(10) + GrhInBhav(11) + GrhInBhav(12) + GrhInBhav(1) + GrhInBhav(2) + GrhInBhav(3) + GrhInBhav(4) = 7 Then 'GoSub 4840
        tt (Space(iLM) & "DHANUSH YOG (UNDER NABHAS-AAKRITI")
        tt (Space(iLM) & "     All the 7 planets are in the seven houses from the 10th  house")
        tt (Space(iLM) & "(upto 4th house).")
        tt ("")
        sYog_Forms(273) = "Y"
    End If
    'ARDH-CHANDER, See Page 180 of Parashari New Edition  ****************
    'CHAKAR (6 odd houses....)
    If GrhInBhav(1) + GrhInBhav(3) + GrhInBhav(5) + GrhInBhav(7) + GrhInBhav(9) + GrhInBhav(11) = 7 Then
        tt (Space(iLM) & "CHAKAR YOG (UNDER NABHAS-AAKRITI")
        tt (Space(iLM) & "     All the 7 planets are in the 6 odd houses i.e.  the  1st, 3rd,")
        tt (Space(iLM) & "5th, 7th, 9th and 11th houses.")
        tt ("")
        sYog_Forms(274) = "Y"
    End If
    'SAMUDARA          -Sarvarth Chintamani p-163/ch 9/s-127
    If GrhInBhav(2) + GrhInBhav(4) + GrhInBhav(6) + GrhInBhav(8) + GrhInBhav(10) + GrhInBhav(12) = 7 Then 'GoSub 4960
        tt (Space(iLM) & "SAMUDAR YOG (UNDER NABHAS-AAKRITI")
        tt (Space(iLM) & "     All  the 7 planets are in the 6 even houses i.e., the 2nd, 4th")
        tt (Space(iLM) & "6th, 8th, 10th and 12th houses.")
        tt ("")
        sYog_Forms(275) = "Y"
    End If
    '--------------------------------------------------------------------------
    'Hora Ratnam, 2nd Part, Chapter-6, Nabhas Yogphal, Page 13
    'KINKAR YOG
    iA = 0
    For Z = 2 To 8
        If iHsOfPlt(Z) = 2 Or iHsOfPlt(Z) = 4 Or iHsOfPlt(Z) = 11 Then iA = iA + 1
    Next Z
    If iA = 7 Then
        tt (Space(iLM) & "KINKAR YOG")
        tt (Space(iLM) & "     All the 7 planets are placed in house No.2,4 & 11, so KINKAR YOG")
        tt (Space(iLM) & "is forming.")
        tt ("")
        sYog_Forms(276) = "Y"
    End If
    'KRISHYA YOG
    iA = 0
    For Z = 2 To 8
        If iHsOfPlt(Z) = 7 Or iHsOfPlt(Z) = 8 Then iA = iA + 1
    Next Z
    If iA = 7 Then
        tt (Space(iLM) & "KRISHYA YOG")
        tt (Space(iLM) & "     All the 7 planets are placed in house No.7 and 8, so KRISHYA YOG")
        tt (Space(iLM) & "is forming.")
        tt ("")
        sYog_Forms(277) = "Y"
    End If
    'SHRUT YOG
    iA = 0
    For Z = 2 To 8
        If iHsOfPlt(Z) = 4 Or iHsOfPlt(Z) = 5 Then iA = iA + 1
    Next Z
    If iA = 7 Then 'GoTo 1660
        tt (Space(iLM) & "SHRUT YOG")
        tt (Space(iLM) & "     All the 7 planets are placed in house No.4 and 5, so SHARUT  YOG")
        tt (Space(iLM) & "is forming.")
        tt ("")
        sYog_Forms(278) = "Y"
    End If
    'VIVARIDHI YOG
    iA = 0
    For Z = 2 To 8
        If iHsOfPlt(Z) = 2 Or iHsOfPlt(Z) = 11 Then iA = iA + 1
    Next Z
    If iA = 7 Then
        tt (Space(iLM) & "VIVARIDHI YOG")
        tt (Space(iLM) & "     All the 7 planets are placed in house No.2 and 11, so VIVARIDHI YOG")
        tt (Space(iLM) & "is forming.")
        tt ("")
        sYog_Forms(279) = "Y"
    End If
    'SHRUTI YOG
    iA = 0
    For Z = 2 To 8
        If iHsOfPlt(Z) = 3 Or iHsOfPlt(Z) = 4 Then iA = iA + 1
    Next Z
    If iA = 7 Then
        tt (Space(iLM) & "SHRUTI YOG")
        tt (Space(iLM) & "     All the 7 planets are placed in house No.3 and 10, so SHARUTI YOG")
        tt (Space(iLM) & "is forming.")
        tt ("")
        sYog_Forms(280) = "Y"
    End If
    'KARAN YOG
    iA = 0
    For Z = 2 To 8
        If iHsOfPlt(Z) = 9 Or iHsOfPlt(Z) = 10 Then iA = iA + 1
    Next Z
    If iA = 7 Then
        tt (Space(iLM) & "KARAN YOG")
        tt (Space(iLM) & "     All the 7 planets are placed in house No.9 and 10, so KARAN   YOG")
        tt (Space(iLM) & "is forming.")
        tt ("")
        sYog_Forms(281) = "Y"
    End If
    'KOORAM YOG
    iA = 0
    For Z = 2 To 8
        If iHsOfPlt(Z) = 1 Or iHsOfPlt(Z) = 12 Then iA = iA + 1
    Next Z
    If iA = 7 Then
        tt (Space(iLM) & "KOORAM YOG (Hora Ratnam)")
        tt (Space(iLM) & "     All the 7 planets are placed in house No.1 and 12, so KOORAM  YOG")
        tt (Space(iLM) & "is forming.")
        tt ("")
        sYog_Forms(282) = "Y"
    End If
    'MAHAKOORAM YOG
    iA = 0
    For Z = 2 To 8
        If iHsOfPlt(Z) = 6 Or iHsOfPlt(Z) = 7 Then iA = iA + 1
    Next Z
    If iA = 7 Then
        tt (Space(iLM) & "MAHAKOORAM YOG (Hora Ratnam)")
        tt (Space(iLM) & "     All the 7 planets are placed in house No.6 and 7, so MAHAKOORAM YOG")
        tt (Space(iLM) & "is forming.")
        tt ("")
        sYog_Forms(283) = "Y"
    End If
    'MUSAL YOG
    iA = 0
    For Z = 2 To 8
        If iHsOfPlt(Z) = 1 Or iHsOfPlt(Z) = 3 Then iA = iA + 1
    Next Z
    If iA = 7 Then
        tt (Space(iLM) & "MUSAL YOG (Hora Ratnam)")
        tt (Space(iLM) & "     All the 7 planets are placed in house No.1 and 3, so MUSHAL  YOG")
        tt (Space(iLM) & "is forming.")
        tt ("")
        sYog_Forms(284) = "Y"
    End If
    'MUDGAR YOG
    iA = 0
    For Z = 2 To 8
        If iHsOfPlt(Z) = 4 Or iHsOfPlt(Z) = 6 Then iA = iA + 1
    Next Z
    If iA = 7 Then
        tt (Space(iLM) & "MUDGAR YOG (Hora Ratnam)")
        tt (Space(iLM) & "     All the 7 planets are placed in house No.4 and 6, so MUDGAR  YOG")
        tt (Space(iLM) & "is forming.")
        tt ("")
        sYog_Forms(285) = "Y"
    End If
    'PAASH YOG
    iA = 0
    For Z = 2 To 8
        If iHsOfPlt(Z) = 7 Or iHsOfPlt(Z) = 9 Then iA = iA + 1
    Next Z
    If iA = 7 Then
        tt (Space(iLM) & "PAASH YOG (Hora Ratnam)")
        tt (Space(iLM) & "     All the 7 planets are placed in house No.7 and 9, so PAASH   YOG")
        tt (Space(iLM) & "is forming.")
        tt ("")
        sYog_Forms(286) = "Y"
    End If
    '
    iA = 0
    For Z = 2 To 8
        If iHsOfPlt(Z) = 10 Or iHsOfPlt(Z) = 12 Then iA = iA + 1
    Next Z
    If iA = 7 Then
        tt (Space(iLM) & "ANKUSH YOG (Hora Ratnam)")
        tt (Space(iLM) & "     All the 7 planets are placed in house No.10 and 12, so ANKUSH  YOG")
        tt (Space(iLM) & "is forming.")
        tt ("")
        sYog_Forms(287) = "Y"
    End If
    'JANGAL YOG
    If HO <> 5 Then
        iA = 0
        For Z = 2 To 8
            If iHsOfPlt(Z) > 3 And iHsOfPlt(Z) < 9 Then iA = iA + 1
        Next Z
        If iA = 7 Then
            tt (Space(iLM) & "JANGAL YOG (Hora Ratnam)")
            tt (Space(iLM) & "     All the 7 planets are placed between 4th & 8th houses one by one")
            tt (Space(iLM) & "so JANGAL yog is forming.")
            tt ("")
            sYog_Forms(288) = "Y"
        End If
    End If
    'NISHRAYANI YOG
    If HO = 5 Then
        iA = 0
        For Z = 2 To 8
            If iHsOfPlt(Z) > 6 And iHsOfPlt(Z) < 12 Then iA = iA + 1
        Next Z
        If iA = 7 Then
            tt (Space(iLM) & "NIH SHRAYANI YOG (Hora Ratnam)")
            tt (Space(iLM) & "    All the 7 planets are placed between 7th & 11th houses one by one")
            tt (Space(iLM) & "so NIH-SHARAYANI yog is forming.")
            tt ("")
            sYog_Forms(289) = "Y"
        End If
    End If
    'KUNT YOG
    If HO <> 5 Then
        iA = 0
        For Z = 2 To 8
            If iHsOfPlt(Z) > 9 And iHsOfPlt(Z) < 3 Then iA = iA + 1
        Next Z
        If iA = 7 Then
            tt (Space(iLM) & "KUNT YOG (Hora Ratnam)")
            tt (Space(iLM) & "    All the 7 planets are placed between 10th & 2nd houses one by one")
            tt (Space(iLM) & "so KUNT yog is forming.")
            tt ("")
            sYog_Forms(290) = "Y"
        End If
    End If
    'PARVARAJYA YOG
    iA = 0: iB = 0
    For H = 1 To 12
        If GrhInBhav(H) > 3 Then iA = 1: If H = 1 Or H = 3 Or H = 5 Or H = 9 Then iB = 1
    Next H
    If iA = 1 Then
        If iB <> 1 Then
            tt (Space(iLM) & "PARVARJAYA YOG")
            tt (Space(iLM) & "     There is a  conjunction of four (or more than four) planets in")
            tt (Space(iLM) & "the house other than house No.1,3,5,9. Had this conjunction been in 1st, 3rd,")
            tt (Space(iLM) & "5th or 9th house, it would have been a Raaj Yoga.")
            tt ("")
            sYog_Forms(291) = "Y"
        Else
    'PARVARAJYA YOGBHANG KRITO KSHITIPAL YOGA
            tt (Space(iLM) & "RAAJ YOGA BY CALCELLATION OF PARVARJAYA YOG")
            tt (Space(iLM) & "     There is a  conjunction of four (or more than four) planets in")
            tt (Space(iLM) & "the house No.1st, 3rd, 5th or 9th. This is Raaj Yoga as per Shalok: ")
            tt (Space(iLM) & "Dhee, Dharama, Dushchikya, Tanu Sathito Va")
            tt (Space(iLM) & "Jaata,     Sujaata     Kshitipaal    Tulya")
            sYog_Forms(292) = "Y"
        End If
    End If
    'RAJYA
    If GrhInBhav(3) + GrhInBhav(4) + GrhInBhav(5) = 7 Then
        tt (Space(iLM) & "RAJYA YOG")
        tt (Space(iLM) & "     All the 7 planets are placed between the houses - 3rd and 5th.")
        tt ("")
        sYog_Forms(293) = "Y"
    End If
    'KARIKA (Maan Sagri/p228)
    If GrhInBhav(4) + GrhInBhav(5) + GrhInBhav(7) = 7 Then
        tt (Space(iLM) & "KAARIKA YOG (Maan Sagari)")
        tt (Space(iLM) & "     All the 7 planets are placed in the house number 4,5 & 7 only.")
        tt ("")
        sYog_Forms(294) = "Y"
    End If
    'RAJYA_1
    If (GrhInBhav(2) + GrhInBhav(9)) = 2 And (GrhInBhav(3) + GrhInBhav(4) + GrhInBhav(5)) = 3 And (GrhInBhav(1) + GrhInBhav(7)) = 2 Then 'GoSub 2220
        tt (Space(iLM) & "RAJYA YOG")
        tt (Space(iLM) & "     Two planets are placed in houses No.2 and/or 9.  Three planets")
        tt (Space(iLM) & "are placed in houses No. 3/4/5 and 2 planets are in house No.1/7.")
        tt ("")
        sYog_Forms(295) = "Y"
    End If
    'CHANDER-MANGAL YOG
    If iHsOfPlt(3) = iHsOfPlt(4) Then
        tt (Space(iLM) & "CHANDER-MANGAL YOG")
        tt (Space(iLM) & "     Conjunction of Chander and Mangal in any house of Kundali.")
        tt ("")
        sYog_Forms(296) = "Y"
    End If
    'DHAWAJ YOG (MaanSagari/YogayogPhal, Page 298)
    If (iHsOfPlt(3) = 1 And iHsOfPlt(5) = 1 And iHsOfPlt(6) = 1 And iHsOfPlt(7) = 1) And (iHsOfPlt(2) = 8 And iHsOfPlt(4) = 8 And iHsOfPlt(8) = 8) Then
        tt (Space(iLM) & "DHAWAJ YOG (Maan Sagari)")
        tt (Space(iLM) & "     All Karur Grahas in 8th house and all Saumyas in 1st house.")
        'Native is Nayak.
        tt ("")
        sYog_Forms(297) = "Y"
    End If
    'HANS YOG (MaanSagari/YogayogPhal, Page 298)
    If (GrhInBhav(1) + GrhInBhav(5) + GrhInBhav(7) + GrhInBhav(9)) = 7 Then
        tt (Space(iLM) & "DHAWAJ YOG (Maan Sagari)")
        tt (Space(iLM) & "     All planets occupying 1st, 5th, 7th and 9th houses.")
        tt ("")
        sYog_Forms(298) = "Y"
    End If
'    'EKAVALI YOG (MaanSagari/YogayogPhal, Page 219)
'    bNow = False
'    iZ = 0
'    'Imaginative Data for testing
'    'iHsOfPlt(2) = 12: iHsOfPlt(3) = 1: iHsOfPlt(4) = 2: iHsOfPlt(5) = 3: iHsOfPlt(6) = 4: iHsOfPlt(7) = 5: iHsOfPlt(8) = 6
'
'    For iX = 1 To 12
'        'Find house Number Occupied with any of 7 planets, commencing from Lagan Bhava
'        If iHsOfPlt(2) = iX Or iHsOfPlt(3) = iX Or iHsOfPlt(4) = iX Or '           iHsOfPlt(5) = iX Or iHsOfPlt(6) = iX Or iHsOfPlt(7) = iX Or iHsOfPlt(8) = iX Then
'
'            For iY = iX + 1 To iX + 6 'Count from the house next to above
'                If iHsOfPlt(2) = iY Or iHsOfPlt(3) = iY Or iHsOfPlt(4) = iY Or '                    iHsOfPlt(5) = iY Or iHsOfPlt(6) = iY Or iHsOfPlt(7) = iY Or iHsOfPlt(8) = iY Then
'                    'do nothing
'                Else
'                    bNow = True
'                End If
'            Next iY
'        End If
'
'    Next iX
'
'    If bNow = False Then
'        tt (Space(iLM) & "EKAVALI YOG (Maan Sagari)")
'        tt (Space(iLM) & "     All the 7 planets occupying 7 consecutive houses commencing from any house.")
'        tt ("")
'        sYog_Forms(299) = "Y"
'    End If
    'VAAPI YOG (MAAN SAGARI, PAGE 221)
    bNow = False
    iX = 0
    For iPlt = 2 To 8
        If iHsOfPlt(iPlt) = 1 Or iHsOfPlt(iPlt) = 2 Or iHsOfPlt(iPlt) = 12 Then iX = iX + 1
    Next iPlt
    If iX = 0 Then
        tt (Space(iLM) & "VAAPI YOG (7 Grahas not in 1,2,12 Maan Sagari)")
        tt (Space(iLM) & "     All the 7 planets occupying the houses other than 1st, 2nd and 12th house.")
        tt ("")
        sYog_Forms(300) = "Y"
    End If
    'PAARAVAT YOG
    iX = 0
    For iPlt = 2 To 8
        If iHsOfPlt(iPlt) = 1 Or iHsOfPlt(iPlt) = 2 Or iHsOfPlt(iPlt) = 3 Or iHsOfPlt(iPlt) = 10 Or iHsOfPlt(iPlt) = 11 Or iHsOfPlt(iPlt) = 12 Then iX = iX + 1
    Next iPlt
    If iX = 7 Then
        tt (Space(iLM) & "PAARAVAT YOG (7 Grahas in 1,2,3,10,11,12 houses)")
        tt (Space(iLM) & "     All the 7 planets occupying house No. 1, 2, 3, 10, 11, 12.")
        tt ("")
        sYog_Forms(301) = "Y"
    End If
    '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    'PARVAT YOG (Hora Ratnam/2nd Part/Chap-6/SH-69/Page-16)
    iX = 0: iY = 0
    For iPlt = 2 To 8
        If iPlt = 2 Or iPlt = 4 Or iPlt = 8 Then 'Paap Graha
            If iHsOfPlt(iPlt) = 1 Or iHsOfPlt(iPlt) = 7 Or iHsOfPlt(iPlt) = 10 Then iX = iX + 1
        Else 'Shubh Grahas
            If iHsOfPlt(iPlt) = 1 Or iHsOfPlt(iPlt) = 7 Or iHsOfPlt(iPlt) = 10 Then iY = iY + 1
        End If
    Next iPlt
    If iX = 0 And iY = 4 Then
        tt (Space(iLM) & "PARVAT YOG (Hora Ratnam/Chap-6/Sh-69/Page-16)")
        tt (Space(iLM) & "     All the benefit planets placed in 1st, 7th and 10th houses and no malefic")
        tt (Space(iLM) & "planets should be placled in these 1st, 7th and 10th houses.")
        tt ("")
        sYog_Forms(302) = "Y"
    End If
    If iX = 3 And iY = 0 Then
        tt (Space(iLM) & "KALASH YOG (Hora Ratnam/Chap-6/Sh-70/Page-16)")
        tt (Space(iLM) & "     All the malefic planets placed in 1st, 7th and 10th houses and no benefic")
        tt (Space(iLM) & "planets should be placled in these 1st, 7th and 10th houses.")
        tt ("")
        sYog_Forms(303) = "Y"
    End If
    '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    'SARPA YOG (Hora Ratnam/2nd Part/Chap-6/Sh-56/Page-14)
    iX = 0: iY = 0
    For iPlt = 2 To 8
        If iPlt = 2 Or iPlt = 4 Or iPlt = 8 Then 'Paap Graha
            If iHsOfPlt(iPlt) = 5 Or iHsOfPlt(iPlt) = 9 Then iX = iX + 1
        Else 'Shubh Grahas
            If iHsOfPlt(iPlt) = 1 Or iHsOfPlt(iPlt) = 4 Or iHsOfPlt(iPlt) = 7 Or iHsOfPlt(iPlt) = 10 Then iY = iY + 1
        End If
    Next iPlt
    If iX = 3 And iY = 4 Then
        tt (Space(iLM) & "SARPA YOG (Hora Ratnam/2nd Part/Chap-6/Sh-63/Page-15)")
        tt (Space(iLM) & "     All the malefic planets are placed in 5th and 9th house whereas all")
        tt (Space(iLM) & "benefic planets are occupying Kender Bhavas.")
        tt ("")
        sYog_Forms(304) = "Y"
    End If
    '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    'SHAYANI YOG (Hora Ratnam/2nd Part/Chap-6/Sh-63/Page-15)
    iX = 0
    For iPlt = 2 To 8
        If iHsOfPlt(iPlt) <= 5 Then
            iX = iX + 1
        End If
    Next iPlt
    If iX = 7 Then
        tt (Space(iLM) & "SHAYANI YOG (Hora Ratnam/2nd Part/Chap-6/Sh-63/Page-15)")
        tt (Space(iLM) & "     All the 7 planets are placed from  1st house to 5th house.")
        tt ("")
        sYog_Forms(305) = "Y"
    End If
    '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    'SHRESATHA YOG (Hora Ratnam/2nd Part/Chap-6/Sh-73/Page-17)
    iX = 0: iY = 0
    For iPlt = 2 To 8
        If iPlt = 2 Or iPlt = 4 Or iPlt = 8 Then 'Paap Graha
            If iHsOfPlt(iPlt) = 6 Or iHsOfPlt(iPlt) = 7 Or iHsOfPlt(iPlt) = 8 Then iX = iX + 1
        Else 'Shubh Grahas
            If iHsOfPlt(iPlt) = 6 Or iHsOfPlt(iPlt) = 7 Or iHsOfPlt(iPlt) = 8 Then iY = iY + 1
        End If
    Next iPlt
    If iX = 0 And iY = 4 Then
        tt (Space(iLM) & "SHRESATHA YOG (Hora Ratnam/2nd Part/Chap-6/Sh-73/Page-17)")
        tt (Space(iLM) & "     All the benefic planets are placed in 6th, 7th and 8th house whereas no")
        tt (Space(iLM) & "malefic planet is occupying these houses.")
        tt ("")
        sYog_Forms(306) = "Y"
    End If
    '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    'PIPEELIKA YOG (Hora Ratnam/2nd Part/Chap-6/Sh-76/Page-18)
    iX = 0: iY = 0
    iA = 0: iB = 0
    'iHsOfPlt(2) = 6: iHsOfPlt(4) = 6: iHsOfPlt(8) = 12
    'iHsOfPlt(3) = 9: iHsOfPlt(5) = 3: iHsOfPlt(6) = 3: iHsOfPlt(7) = 9
    For iPlt = 2 To 8
        If iPlt = 2 Or iPlt = 4 Or iPlt = 8 Then 'Paap Graha
            If iHsOfPlt(iPlt) = 3 Or iHsOfPlt(iPlt) = 9 Then iX = iX + 1
            If iHsOfPlt(iPlt) = 6 Or iHsOfPlt(iPlt) = 12 Then iA = iA + 1
        Else 'Shubh Grahas
            If iHsOfPlt(iPlt) = 6 Or iHsOfPlt(iPlt) = 12 Then iY = iY + 1
            If iHsOfPlt(iPlt) = 3 Or iHsOfPlt(iPlt) = 9 Then iB = iB + 1
        End If
    Next iPlt
    If iX = 3 And iY = 4 Then
        tt (Space(iLM) & "PIPEELIKA YOG (Hora Ratnam/2nd Part/Chap-6/Sh-76/Page-18)")
        tt (Space(iLM) & "     All the benefic planets are placed in 6th, 12th house whereas")
        tt (Space(iLM) & "malefic planet is occupying 3rd and 9th houses.")
        tt ("")
        sYog_Forms(307) = "Y"
    End If
    If iA = 3 And iB = 4 Then
        tt (Space(iLM) & "GARTA YOG (Hora Ratnam/2nd Part/Chap-6/Sh-77/Page-18)")
        tt (Space(iLM) & "     All the benefic planets are placed in 6th, 12th house whereas")
        tt (Space(iLM) & "malefic planet is occupying 3rd and 9th houses.")
        tt ("")
        sYog_Forms(308) = "Y"
    End If
    '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    'NADI YOG (Hora Ratnam/2nd Part/Chap-6/Sh-78/Page-18)
    iX = 0: iY = 0
    iA = 0: iB = 0
    'iHsOfPlt(2) = 6: iHsOfPlt(4) = 6: iHsOfPlt(8) = 12
    'iHsOfPlt(3) = 9: iHsOfPlt(5) = 3: iHsOfPlt(6) = 3: iHsOfPlt(7) = 9
    For iPlt = 2 To 8
        If iPlt = 2 Or iPlt = 4 Or iPlt = 8 Then 'Paap Graha
            If iHsOfPlt(iPlt) = 2 Or iHsOfPlt(iPlt) = 8 Then iX = iX + 1
            If iHsOfPlt(iPlt) = 5 Or iHsOfPlt(iPlt) = 11 Then iA = iA + 1
        Else 'Shubh Grahas
            If iHsOfPlt(iPlt) = 5 Or iHsOfPlt(iPlt) = 11 Then iY = iY + 1
            If iHsOfPlt(iPlt) = 6 Or iHsOfPlt(iPlt) = 8 Then iB = iB + 1
        End If
    Next iPlt
    If iX = 3 And iY = 4 Then
        tt (Space(iLM) & "NADI YOG (Hora Ratnam/2nd Part/Chap-6/Sh-78/Page-18)")
        tt (Space(iLM) & "     All the benefic planets are placed in 5th, 11th house whereas")
        tt (Space(iLM) & "malefic planet is occupying 2nd and 8th houses.")
        tt ("")
        sYog_Forms(309) = "Y"
    End If
    If iA = 3 And iB = 4 Then
        tt (Space(iLM) & "NAD YOG (Hora Ratnam/2nd Part/Chap-6/Sh-79/Page-18)")
        tt (Space(iLM) & "     All the benefic planets are placed in 6th, 8th house whereas")
        tt (Space(iLM) & "malefic planet is occupying 5th and 11th houses.")
        tt ("")
        sYog_Forms(310) = "Y"
    End If
    '=================================================================
    'There is no condition of name of a planet, aspect of a planet/Lord or
    'Swa/Shatru/Sama/Uchh/Neech/MoolTrikona Rashi, Uday/Astha/Vakri etc.
    'Condition applies of HOUSES AND malefic/benefic Planets
    'MAJOR HEADING IS NAABHAS AADI YOGAS (DAL, AAKRITI, SANKHYA..)
    'DAL YOG ******************************************************************
    'MAALA
    If SK(3) = 1 And SK(5) = 1 And SK(6) = 1 And SK(7) = 1 Then
        tt (Space(iLM) & "MAALA YOG (Shubh & Ashubh Grah Vichar")
        tt (Space(iLM) & "     All the Shubh Grahas are placed in Kenderas. Parasar")
        tt ("writes 7 planets in any 3 Kendras, (Page 179New Edition)")
        tt ("")
        sYog_Forms(351) = "Y"
    End If
    'SARPA
    If SK(2) = 1 And SK(4) = 1 And SK(8) = 1 Then
        tt (Space(iLM) & "SARPA YOG (Shubh & Ashubh Grah Vichar")
        tt (Space(iLM) & "     All the Paap Grahas are placed in Kenderas. Parasar")
        tt ("writes 7 planets in any 3 Kendras, (Page 179New Edition)")
        tt ("")
        sYog_Forms(352) = "Y"
    End If
    'PARAVAT YOGA
    If (SK(3) = 1 Or SK(5) = 1 Or SK(6) = 1 Or SK(7) = 1) And (iHsOfPlt(2) <> 6 And iHsOfPlt(4) <> 6 And iHsOfPlt(8) <> 6) And (iHsOfPlt(2) <> 8 And iHsOfPlt(4) <> 8 And iHsOfPlt(8) <> 8) Then 'GoSub 2030
        tt (Space(iLM) & "PARVAT YOG (6-8 Bhav empty")
        tt (Space(iLM) & "     The benefic planet(s) is/are in Kendra  houses.  The  6th  and")
        tt (Space(iLM) & "the 8th bhavas are either vacant or occupied by benefic planets. (Parasar/Page 187n)")
        tt ("")
        sYog_Forms(353) = "Y"
    End If
    'RAJYA_2
    If (BS(9) + BS(11) = 4) And (BP(6) + BP(10) = 3) Then
        tt (Space(iLM) & "RAJYA YOG (Shubh in 9/11, Paapi in 6/10)")
        tt (Space(iLM) & "     All the benefic planets are placed in house  No.9 or 11 only &")
        tt (Space(iLM) & "all malefic planets are placed in house No. 6 or 10 only.")
        tt ("")
        sYog_Forms(354) = "Y"
    End If
    'RAJYA LAKSHAN
    If iHsOfPlt(3) = 1 And iHsOfPlt(5) = 1 And iHsOfPlt(6) = 1 And iHsOfPlt(7) = 1 Then
        tt (Space(iLM) & "RAJYA LAKSHAN YOG")
        tt (Space(iLM) & "     All the benefic planets are placed in Lagan.")
        tt ("")
        sYog_Forms(355) = "Y"
    End If
    'CHAMAR
    If BS(1) = 2 Or BS(7) = 2 Or BS(9) = 2 Or BS(10) = 2 Then
        tt (Space(iLM) & "CHAMAR YOG (2 Shubh in 1,7,9,10)")
        tt (Space(iLM) & "     Two benefic planets are posited in the 1st, the 7th, the  9th")
        tt (Space(iLM) & "or the 10th bhava, there becomes the Chamar yoga.")
        tt ("")
        sYog_Forms(356) = "Y"
    End If
    '=======================================================================
    'YOGAS THROUGH SURAJ                       * 7.1.95
    'Prior to this point, there was no condition of name of a Planet in yogas
    '=======================================================================
    'Vesi Yog
    iA = 0: iB = 0
    If GrTkGrSeGhr(4, 2) = 2 Or GrTkGrSeGhr(5, 2) = 2 Or GrTkGrSeGhr(6, 2) = 2 Or GrTkGrSeGhr(7, 2) = 2 Or GrTkGrSeGhr(8, 2) = 2 Then iA = 1
    If iA = 1 Then
        tt (Space(iLM) & "VESI YOG")
        tt (Space(iLM) & "     Out of 6 planets, there is/are planet(s) in 2nd house from Suraj.")
        tt ("")
        sYog_Forms(401) = "Y"
    End If
    'Vasi Yog
    If GrTkGrSeGhr(4, 2) = 12 Or GrTkGrSeGhr(5, 2) = 12 Or GrTkGrSeGhr(6, 2) = 12 Or GrTkGrSeGhr(7, 2) = 12 Or GrTkGrSeGhr(8, 2) = 12 Then iB = 1
    If iA = 1 Then
        tt (Space(iLM) & "VASI YOG")
        tt (Space(iLM) & "     Out of 6 planets, there is planet in 12th house from Suraj, so")
        tt (Space(iLM) & "VASI YOG is formed.")
        tt ("")
        sYog_Forms(402) = "Y"
    End If
    'Ubhay Charik Yog
    If iA = 1 And iB = 1 Then
        tt (Space(iLM) & "UBHAYCHARIK YOG")
        tt (Space(iLM) & "     Out of 6 planets, there is(are) planet(s) in 2nd & 12th house from")
        tt (Space(iLM) & "Suraj, so UBHAYCHARIK YOG is formed")
        tt ("")
        sYog_Forms(403) = "Y"
    End If
    'Budh Aditya Yog
    If iHsOfPlt(2) = iHsOfPlt(5) Then
        tt (Space(iLM) & "BUDHADITYA YOG")
        tt (Space(iLM) & "     Planet Suraj and Budh are conjoined together, so BUDHADITYA YOG is")
        tt (Space(iLM) & "formed.")
        tt ("")
        sYog_Forms(404) = "Y"
    End If
    'BRAHMA
    iX = GrTkGrSeGhr(2, HL(1)): iY = GrTkGrSeGhr(4, HL(1)): iZ = GrTkGrSeGhr(7, HL(1))
    If (iX = 4 Or iX = 10 Or iX = 11) And (iY = 4 Or iY = 10 Or iY = 11) And (iZ = 4 Or iZ = 10 Or iZ = 11) Then
        tt (Space(iLM) & "BRAHAMA YOG")
        tt (Space(iLM) & "     Planets Suraj,  Mangal and Shukar are placed in  4th/10th/11th")
        tt (Space(iLM) & "houses from Lagnesh.")
        tt ("")
        sYog_Forms(405) = "Y"
    End If
    'KAILASH YOG
    If iHsOfPlt(4) = 1 And iHsOfPlt(3) = 10 And iHsOfPlt(8) = 10 And RA(5) = 1 And iHsOfPlt(2) = iHsOfPlt(5) Then
        tt (Space(iLM) & "KAILASH YOG")
        tt (Space(iLM) & "     Suraj & Budh are conjoined in rasi of Budh, conjunction of Chander")
        tt (Space(iLM) & "& Sani is located in 10th, Mangal is in Lagan, so KAILASH YOG is formed")
        tt ("")
        sYog_Forms(406) = "Y"
    End If
    'BHASKAR YOG
    If GrTkGrSeGhr(3, 2) = 12 And (GrTkGrSeGhr(6, 3) = 5 Or GrTkGrSeGhr(6, 3) = 9) And GrTkGrSeGhr(5, 2) = 2 Then
        tt (Space(iLM) & "BHASKAR YOG")
        tt (Space(iLM) & "     Budh is in 2nd from Suraj, Moon is in 12th to Suraj and Guru is")
        tt (Space(iLM) & "in Trikon to Moon, so BHASKAR YOG is formed.")
        tt ("")
        sYog_Forms(407) = "Y"
    End If
    'TRILOCHAN YOG
    If (GrTkGrSeGhr(3, 2) = 5 Or GrTkGrSeGhr(3, 2) = 9) And (GrTkGrSeGhr(4, 3) = 5 Or GrTkGrSeGhr(4, 3) = 9) And iHsOfPlt(2) <> iHsOfPlt(4) Then
        tt (Space(iLM) & "TRILOCHAN YOG")
        tt (Space(iLM) & "     Ravi, Som and Mangal are placed in trine to each other, so TRILOCHAN")
        tt (Space(iLM) & "yog is formed.")
        tt ("")
        sYog_Forms(408) = "Y"
    End If
    'KUSUM YOG
    If iHsOfPlt(2) = 2 And iHsOfPlt(3) = 7 And iHsOfPlt(6) = 1 Then
        tt (Space(iLM) & "KUSUM YOG")
        tt (Space(iLM) & "     Ravi is in 2nd, Som is in 7th and Guru is in Lagan, so KUSUM YOG")
        tt (Space(iLM) & "is formed.")
        tt ("")
        sYog_Forms(409) = "Y"
    End If
    'RAVI
    If iHsOfPlt(2) = 10 And iHsOfPlt(8) = 3 And iHsOfPlt(HL(10)) = 3 Then
        tt (Space(iLM) & "RAVI YOG")
        tt (Space(iLM) & "     Ravi is in 10th, 10th lord + Sani are placed in 3rd house, so")
        tt (Space(iLM) & "RAVI YOG is formed.")
        tt ("")
        sYog_Forms(410) = "Y"
    End If
    'DURDHARSH YOG
    If iHsOfPlt(2) = 12 And iHsOfPlt(4) = 8 And iHsOfPlt(9) = 6 And iHsOfPlt(8) = 4 Then
        tt (Space(iLM) & "DURDHARSH YOG")
        tt (Space(iLM) & "     Ravi in 12th, Mangal in 8th, Rahu in 6th and Papi in 4th house")
        tt (Space(iLM) & "form DURDHARSH YOG")
        tt ("")
        sYog_Forms(411) = "Y"
    End If
    'ARVIND (OR DEV)
    If GB(2) > 0 Or GB(3) > 0 Or GB(6) > 0 Then
        If (iHsOfPlt(2) = 3 Or iHsOfPlt(2) = 5 Or iHsOfPlt(2) = 9) And (iHsOfPlt(3) = 3 Or iHsOfPlt(3) = 5 Or iHsOfPlt(3) = 9) And (iHsOfPlt(6) = 3 Or iHsOfPlt(6) = 5 Or iHsOfPlt(6) = 9) Then
            tt (Space(iLM) & "DEV (or ARVIND) YOG")
            tt (Space(iLM) & "     Strong Ravi, Som and Guru are placed in 3rd, 5th or 9th houses")
            tt (Space(iLM) & "so, DEV (or ARVIND ) yog is formed.")
            tt ("")
            sYog_Forms(412) = "Y"
        End If
    End If
    '------------------------------------------------------------------------
    'YOGAS THROUGH CHANDER                       * 7.1.95
    'GRAHAN_1 (Chander-Rahu)
    If iHsOfPlt(3) = iHsOfPlt(9) Then
        tt (Space(iLM) & "GRAHAN YOG")
        tt (Space(iLM) & "     GRAHAN yog is formed as Chander is conjoining Rahu.")
        tt ("")
        sYog_Forms(451) = "Y"
    End If
    'GRAHAN_2 (Chander-Ketu)
    If iHsOfPlt(3) = iHsOfPlt(10) Then
        tt (Space(iLM) & "GRAHAN YOG")
        tt (Space(iLM) & "     GRAHAN yog is formed as Chander is conjoining Ketu.")
        tt ("")
        sYog_Forms(452) = "Y"
    End If
    'Sunapha
    iA = 0: iB = 0
    If GrTkGrSeGhr(4, 3) = 2 Or GrTkGrSeGhr(5, 3) = 2 Or GrTkGrSeGhr(6, 3) = 2 Or GrTkGrSeGhr(7, 3) = 2 Or GrTkGrSeGhr(8, 3) = 2 Then
        iA = 1   'Sunapha yog is forming
        tt (Space(iLM) & "ANAPHA YOG")
        tt (Space(iLM) & "     2nd house to Som, is not empty, so ANAPHA YOG is forming.")
        tt ("")
        sYog_Forms(453) = "Y"
    End If
    'Anapha
    If GrTkGrSeGhr(4, 3) = 12 Or GrTkGrSeGhr(5, 3) = 12 Or GrTkGrSeGhr(6, 3) = 12 Or GrTkGrSeGhr(7, 3) = 12 Or GrTkGrSeGhr(8, 3) = 12 Then
        iB = 1   'Anapha yog is forming
        tt (Space(iLM) & "ANAPHA YOG")
        tt (Space(iLM) & "     12th house to Som, is not empty, so ANAPHA YOG is forming.")
        tt ("")
        sYog_Forms(454) = "Y"
    End If
    'Durdhara
    If iA = 1 And iB = 1 Then
        tt (Space(iLM) & "DURDHARA YOG")
        tt (Space(iLM) & "     2nd & 12th houses to Som are not empty, so DURDHARA YOG is forming.")
        tt ("")
        sYog_Forms(455) = "Y"
    End If
    'Kemdrum
    If iA = 0 And iB = 0 Then
        tt (Space(iLM) & "KEMDRUM YOG")
        tt (Space(iLM) & "     2nd & 12th houses to Som are empty, so KEMDRUM YOG is forming.")
        tt ("")
        sYog_Forms(456) = "Y"
    End If
    'Amala
    If GrTkGrSeGhr(5, 3) = 10 Or GrTkGrSeGhr(6, 3) = 10 Or GrTkGrSeGhr(7, 3) = 10 Then
        tt (Space(iLM) & "AMALA YOG")
        tt (Space(iLM) & "     A benefic planet is placed in 10th house to Som, AMALA YOG is formed.")
        tt ("")
        sYog_Forms(457) = "Y"
    End If
    'Shakat (From Chander)
    If SK(6) = 0 And (GrTkGrSeGhr(6, 3) = 6 Or GrTkGrSeGhr(6, 3) = 7 Or GrTkGrSeGhr(6, 3) = 8) Then
        tt (Space(iLM) & "SHAKAT YOG (From Chander")
        tt (Space(iLM) & "     Guru is not placed in Kender but is placed in 6th/7th/8th house")
        tt (Space(iLM) & "from Som, SHAKAT yog is formed.")
        tt ("")
        sYog_Forms(458) = "Y"
    End If
    'Gaj Kesari
    If GrTkGrSeGhr(6, 3) = 4 Or GrTkGrSeGhr(6, 3) = 7 Or GrTkGrSeGhr(6, 3) = 10 Then
        tt (Space(iLM) & "GAJKESARI YOG")
        tt (Space(iLM) & "     Guru is placed in Kender to Som, GAJKESARI yog is formed.")
        tt ("")
        sYog_Forms(459) = "Y"
    End If
    'Chandradhi Yog
    iA = 0
    If GrTkGrSeGhr(5, 3) = 6 Or GrTkGrSeGhr(5, 3) = 7 Or GrTkGrSeGhr(5, 3) = 8 Then iA = iA + 1
    If GrTkGrSeGhr(6, 3) = 6 Or GrTkGrSeGhr(6, 3) = 7 Or GrTkGrSeGhr(6, 3) = 8 Then iA = iA + 1
    If GrTkGrSeGhr(7, 3) = 6 Or GrTkGrSeGhr(7, 3) = 7 Or GrTkGrSeGhr(7, 3) = 8 Then iA = iA + 1
    If iA > 0 Then
        tt (Space(iLM) & "CHANDRADHI YOG (or ADHI YOG)")
        tt (Space(iLM) & "     Benefic planet is placed in 6th/7th/8th house to Som, CHANDRADHI")
        tt (Space(iLM) & "yog is formed.")
        tt ("")
        sYog_Forms(460) = "Y"
    End If
    'Inder Yog
    If GrTkGrSeGhr(4, 3) = 3 And iHsOfPlt(4) = iHsOfPlt(7) And GrTkGrSeGhr(6, 3) = 9 And iHsOfPlt(6) = iHsOfPlt(8) Then
        tt (Space(iLM) & "INDER YOG")
        tt (Space(iLM) & "     There is conjunction of Mangal & Shukar in 3rd house to Som and")
        tt (Space(iLM) & "conjunction of Guru & Sani is in 9th house to Som, INDER yog is formed.")
        tt ("")
        sYog_Forms(461) = "Y"
    End If
    'Mahender yog
    If iHsOfPlt(3) = 1 And iHsOfPlt(6) = 4 And iHsOfPlt(7) = 10 And RA(8) = 1 Then
        tt (Space(iLM) & "MAHENDER YOG")
        tt (Space(iLM) & "     MAHENDER YOG is formed as Som is in Lagan, Guru in 4th, Shukar")
        tt (Space(iLM) & "in 10th and Sani is in own sign.")
        tt ("")
        sYog_Forms(462) = "Y"
    End If
    'Manmahender Yog
    If RU(HL(1)) = 1 And DG(HL(1), 3) = 1 Then
        tt (Space(iLM) & "MANMAHENDER YOG")
        tt (Space(iLM) & "     MANMAHENDER yog is formed as Som is aspecting exalted Lagnesh.")
        tt ("")
        sYog_Forms(463) = "Y"
    End If
    'Surpati yog
    If GB(3) = 1 And iHsOfPlt(3) = 9 And iHsOfPlt(4) = 2 And iHsOfPlt(8) = 10 Then
        tt (Space(iLM) & "SURPATI YOG")
        tt (Space(iLM) & "     SURPATI yog is formed as strong Som is in 9th house, Mangal is in")
        tt (Space(iLM) & "2nd and Sani is in 10th house.")
        tt ("")
        sYog_Forms(464) = "Y"
    End If
    'Vikram Yog
    If (iHsOfPlt(3) = 1 Or iHsOfPlt(3) = 4 Or iHsOfPlt(3) = 10) And GrTkGrSeGhr(2, 3) = 7 And iHsOfPlt(2) = iHsOfPlt(7) And DG(3, 6) = 1 Then
        tt (Space(iLM) & "VIKRAM YOG")
        tt (Space(iLM) & "     VIKRAM yog forms when Som is placed in 1st/4th/7th house and")
        tt (Space(iLM) & "conjunction of Ravi & Shukar falls in 7th house to Som and Som is seen")
        tt ("")
        sYog_Forms(465) = "Y"
    End If
    'Tarit
    If GB(3) = 1 And SK(3) = 1 And iUA(3) = 2 And SDG(3) = 1 Then
        tt (Space(iLM) & "TARIT YOG")
        tt (Space(iLM) & "     TARIT yog is formed as strong and full Som is placed in Kender.")
        tt ("")
        sYog_Forms(466) = "Y"
    End If
    'Arvind Yog
    If GB(3) = 1 And (iHsOfPlt(3) = 4 Or iHsOfPlt(3) = 7 Or iHsOfPlt(3) = 10) And DG(3, 6) = 1 And DG(3, 7) = 1 Then
        tt (Space(iLM) & "ARVIND YOG")
        tt (Space(iLM) & "     ARVIND yog is formed as strong Som is placed in 4th/7th/10th house")
        tt (Space(iLM) & "and Chander is aspected by Guru and Shukar.")
        tt ("")
        sYog_Forms(467) = "Y"
    End If
    'SHARDA YOG
    If (GrTkGrSeGhr(6, 3) = 5 Or GrTkGrSeGhr(6, 3) = 9) And GrTkGrSeGhr(5, 6) = 3 And (GrTkGrSeGhr(4, 5) = 5 Or GrTkGrSeGhr(4, 5) = 9) Then
        tt (Space(iLM) & "SHARDA YOG")
        tt (Space(iLM) & "     SHARDA yog is formed as Guru is placed in 5th/9th house, Budh is")
        tt (Space(iLM) & "in 3rd to Guru & Mangal is in Trikon to Budh.")
        tt ("")
        sYog_Forms(468) = "Y"
    End If
    'KUSUM YOG
    If (LG = 2 Or LG = 5 Or LG = 8 Or LG = 11) And iHsOfPlt(3) = 5 And iHsOfPlt(8) = 10 And SK(7) = 1 Then
        tt (Space(iLM) & "KUSUM YOG")
        tt (Space(iLM) & "     KUSUM yog is formed as lagan rasi No.is 2/5/8/11, Som is in 5th")
        tt (Space(iLM) & "Sani is in 10th and Shukar is in Kender.")
        tt ("")
        sYog_Forms(469) = "Y"
    End If
    'MAHA PATAK YOG (Maan Sagar, Page 229)
    If iHsOfPlt(3) = iHsOfPlt(9) And DG(3, 6) = 1 And BP(iHsOfPlt(6)) > 0 Then
        tt (Space(iLM) & "MAHA PATAK YOG (Maan Sagari)")
        tt (Space(iLM) & "     MAHA PATAK yog is formed as there is conjunction of Som & Rahu.")
        tt (Space(iLM) & "aspected by Guru which is joining a malefic planet.")
        tt ("")
        sYog_Forms(470) = "Y"
    End If
    'PISHACH GRASTHA
    If iHsOfPlt(3) = iHsOfPlt(9) And iHsOfPlt(3) = 1 And (iHsOfPlt(2) = 5 Or iHsOfPlt(2) = 9) And (iHsOfPlt(4) = 5 Or iHsOfPlt(4) = 9) And (iHsOfPlt(8) = 5 Or iHsOfPlt(8) = 9) Then
        tt (Space(iLM) & "PISHACH-GRASTHA YOG")
        tt (Space(iLM) & "     PISHACH-GRASTHA yog is formed as conjunction of  Chander and")
        tt (Space(iLM) & "Rahu is falling in lagan and there are malefic planets in Trikona.")
        tt ("")
        sYog_Forms(471) = "Y"
    End If
    'CHANDER KRITO ARIST BHANG_1
    If GrTkGrSeGhr(3, 2) = 7 Then
        tt (Space(iLM) & "CHANDER-KRITO-ARIST BHANG YOG")
        tt (Space(iLM) & "     CHANDER-KRITO-ARIST BHANG yog is formed as Ravi is in 7th house to Som")
        tt ("")
        sYog_Forms(472) = "Y"
    End If
    'CHANDER KRITO ARISHAT BHANG_2
    If GB(3) = 1 And SDG(3) = 1 Then
        tt (Space(iLM) & "CHANDER KRITO ARIST BHANG YOG")
        tt (Space(iLM) & "     Som is placed in own/exaltation/friendly rasi and is aspected by")
        tt (Space(iLM) & "benefic planet, CHANDER KRITO ARIST yog is formed.")
        tt ("")
        sYog_Forms(473) = "Y"
    End If
    'INDER YOG
    If iHsOfPlt(3) = 5 And PV(5, 11) = 1 Then
        tt (Space(iLM) & "INDER YOG")
        tt (Space(iLM) & "     INDER yog is formed as Som is in 5th house and there is exchange")
        tt (Space(iLM) & "yog between the lords of 5th and 11th houses.")
        tt ("")
        sYog_Forms(474) = "Y"
    End If
    'HARIHARBRAHAM YOG
    P = iHsOfPlt(HL(7))       'House No.of Saptamesh
    X = iFNR(P + 2, 12) + 1 'Bhav No.from lagan (of 4th house from Saptamesh
    Y = iFNR(P + 6, 12) + 1 'Bhav No.from lagan (of 8th  ''   ''   ''
    Z = iFNR(P + 7, 12) + 1 'Bhav No.from lagan (of 9th  ''   ''   ''
    iA = 0
    For Q = 3 To 6
        If Q <> 4 Then
            If iHsOfPlt(Q) = X Or iHsOfPlt(Q) = Y Or iHsOfPlt(Q) = Z Then iA = iA + 1 '???MR
        End If
    Next Q
    If iA = 3 Then
        tt (Space(iLM) & "HARI-HAR-BRAHAM YOG")
        tt (Space(iLM) & "     Chander, Budh  and Guru are placed either in 4th or 8th or 9th")
        tt (Space(iLM) & "houses from lord of 7th house.")
        tt ("")
        sYog_Forms(475) = "Y"
    End If
    'VEER YOG (Srimali)
    iA = 0
    iB = 0
    For iPlt = 2 To 8
        If iPlt = 2 Or iPlt = 4 Or iPlt = 8 Then
            If iHsOfPlt(iPlt) = 3 Then iA = iA + 1
        Else
            If iHsOfPlt(iPlt) = 3 Then iB = iB + 1
        End If
    Next iPlt
    If iA = 2 And iB = 1 And DH(3, 3) = 1 Then
        tt (Space(iLM) & "VEER YOG")
        tt (Space(iLM) & "     If there are 3 planets in 3rd house (2 malefic and 1 benefic planet) and ")
        tt (Space(iLM) & "Chander is aspecting the 3rd house.")
        tt ("")
        sYog_Forms(476) = "Y"
    End If
    'RASHMI YOG (Poornima) SHRIMALI)
    If sUdayAsta(3) = "Poornima" And iHsOfPlt(3) = 1 And (iHsOfPlt(HL(1)) = 9 Or iHsOfPlt(HL(1)) = 10) Then
        tt (Space(iLM) & "RASHMI YOG (Poornima)")
        tt (Space(iLM) & "     If birth happens on Poornima, Chander is in Lagan, Lagnesh is in 9th or 10th house")
        tt ("")
        sYog_Forms(477) = "Y"
    'RASHMI YOG, Mangal Uchha (SHRIMALI)
    ElseIf R(4) = 10 And GB_T(4) > 0 And DG(4, 2) = 1 And DG(4, 3) = 1 And DG(4, 6) = 1 Then
        tt (Space(iLM) & "RASHMI YOG (Mangal Uchha)")
        tt (Space(iLM) & "     If Mangal is in its Uchha Rashi, is Bali and is aspected by Surya, Chander & Guru.")
        tt ("")
        sYog_Forms(478) = "Y"
    End If
    '========================================================================
    'YOGAS THROUGH MANGAL   * 8.1.95
    '501. RUCHAK
    If SK(4) = 1 And (RU(4) = 1 Or RA(4) = 1) Then
        tt (Space(iLM) & "RUCHAK YOG")
        tt (Space(iLM) & "     RUCHAK YOG is formed as Mangal is placed in kender in its own/exalted")
        tt ("")
        sYog_Forms(501) = "Y"
    End If
    'DRIDH
    If iHsOfPlt(4) = 3 And iHsOfPlt(9) = 3 And (iHsOfPlt(8) = 1 Or GrhInBhav(9) <> 0) Then
        tt (Space(iLM) & "DRIDH YOG")
        tt (Space(iLM) & "     DRIDH YOG is formed as there is conjunction of Mangal & Rahu in")
        tt (Space(iLM) & "3rd house and a planet (while located in kender/trikon) is aspecting")
        tt (Space(iLM) & "it.")
        tt ("")
        sYog_Forms(502) = "Y"
    End If
    'CHANDER YOG
    If (iHsOfPlt(HL(9)) = 2 Or iHsOfPlt(HL(9)) = 3) And RU(HL(1)) = 1 And iHsOfPlt(HL(1)) = 1 And DG(HL(1), 4) = 1 Then
        tt (Space(iLM) & "     CHANDER YOG is formed as Mangal is aspecting an exalted planet")
        tt (Space(iLM) & "which is placed in lagan and 9th house is located in 2nd/3rd house.")
        tt ("")
        sYog_Forms(503) = "Y"
    End If
    'DATA (Maan Sagari, Page 227)
    If iHsOfPlt(4) = 10 And iHsOfPlt(5) = 7 And iHsOfPlt(6) = 1 And iHsOfPlt(7) = 4 Then
        tt (Space(iLM) & "DATA YOG (Maan Sagari")
        tt (Space(iLM) & "     DATA yog is formed as Mangal is in 10th, Budh in 7th, Guru in")
        tt (Space(iLM) & "1st and Shukar is placed in 4th house.")
        tt ("")
        sYog_Forms(504) = "Y"
    End If
    '--------------------------------------------------------------------------
    'YOGAS THROUGH BUDH
    'BHADAR YOG
    If SK(5) = 1 And (RU(5) = 1 Or RA(5) = 1) Then
        tt (Space(iLM) & "BHADAR YOG")
        tt (Space(iLM) & "    BHADAR yog is formed as Budh is placed in kender in its own/exalted")
        tt (Space(iLM) & "rasi.")
        tt ("")
        sYog_Forms(551) = "Y"
    End If
    '--------------------------------------------------------------------------
    'YOGAS THROUGH GURU
    'HANS YOG
    If SK(6) = 1 And (RU(6) = 1 Or RA(6) = 1) Then
        tt (Space(iLM) & "HANS YOG")
        tt (Space(iLM) & "    HANS yog is formed as Guru is placed in kender in its own/exalted")
        tt (Space(iLM) & "rasi.")
        tt ("")
        sYog_Forms(601) = "Y"
    End If
    'GAJPATI YOG
    If iHsOfPlt(6) = 1 And SK(5) = 1 And (DG(5, HL(9)) = 1 Or DG(5, HL(11)) = 1 Or iHsOfPlt(5) = iHsOfPlt(HL(9)) Or iHsOfPlt(5) = iHsOfPlt(HL(11))) Then
        tt (Space(iLM) & "GAJPATI YOG")
        tt (Space(iLM) & "    Guru is in lagan, Budh in kender is aspected by/conjoined with")
        tt (Space(iLM) & "9th/11th lord, GAJ-PATI YOG is formed.")
        tt ("")
        sYog_Forms(602) = "Y"
    End If
    'RUDAR YOG_2
    If iHsOfPlt(5) = iHsOfPlt(6) And (R(5) = 5 Or R(5) = 9) Then
        tt (Space(iLM) & "RUDAR YOG")
        tt (Space(iLM) & "    Strong Budh & Guru are conjoining in the KUNDLI, so RUDAR YOG is")
        tt (Space(iLM) & "formed.")
        tt ("")
        sYog_Forms(603) = "Y"
    End If
    'PARAVAT YOG (with Guru)
    If iHsOfPlt(6) = 1 And SK(5) = 1 And DG(5, HL(9)) = 1 Then
        tt (Space(iLM) & "PARVAT YOG (With Guru)")
        tt (Space(iLM) & "    PARAVAT yog is formed as Guru is in lagan and Budh while placed in")
        tt (Space(iLM) & "kender, is aspected by 9th lord.")
        tt ("")
        sYog_Forms(604) = "Y"
    End If
    'TARIT YOG
    If iHsOfPlt(6) = iHsOfPlt(7) And iHsOfPlt(6) = 2 Then
        tt (Space(iLM) & "TARIT YOG")
        tt (Space(iLM) & "    TARIT YOG is formed Guru & Shukar are conjoined in 2nd house.")
        tt ("")
        sYog_Forms(605) = "Y"
    End If
    'BHERI YOG
    If SK(6) = 1 And SK(7) = 1 And SK(HL(1)) = 1 And GB(HL(9)) = 1 Then
        tt (Space(iLM) & "BHERI YOG")
        tt (Space(iLM) & "    BHERI YOG is formed as Guru, Shukar, lagnesh are placed in kender")
        tt (Space(iLM) & "and 9th lord is strong. (Parashari, Page 188n")
        tt ("")
        sYog_Forms(606) = "Y"
    End If
    'BRAHAM YOG
    X = GrTkGrSeGhr(5, HL(1))
    Y = GrTkGrSeGhr(5, HL(10))
    If SK(6) = 1 And SK(7) = 1 And SK(HL(9)) = 1 And SK(HL(11)) = 1 And (X = 1 Or X = 4 Or X = 7 Or X = 10 Or Y = 1 Or Y = 4 Or Y = 7 Or Y = 10) Then
        tt (Space(iLM) & "BRAHAM YOG")
        tt (Space(iLM) & "    Guru & Shukar are in Kender, lords of 9th & 11th houses are in")
        tt (Space(iLM) & "kender to both of them whereas lagnesh & 10th lord are placed in")
        tt (Space(iLM) & "Kender to Budh.  So, BRAHAM YOG is formed.")
        tt ("")
        sYog_Forms(607) = "Y"
    End If
    'GAU YOG
    If dPlt(6) > 240 And dPlt(6) < 254 And iHsOfPlt(HL(2)) = iHsOfPlt(6) And RU(HL(1)) = 1 Then
        tt (Space(iLM) & "GAU YOG")
        tt (Space(iLM) & "    Guru is in its Mooltrikon rasi and is conjunct with lord of 2nd")
        tt (Space(iLM) & "house.  Lagnesh is posited in its Uchha rasi.  Therefore, GAU YOG")
        tt (Space(iLM) & "forms.")
        tt ("")
        sYog_Forms(608) = "Y"
    End If
    'ANSHAVTAR YOG
    If iHsOfPlt(6) = iHsOfPlt(7) And SK(6) = 1 And SK(8) = 1 And (LG = 1 Or LG = 4 Or LG = 7 Or LG = 10) Then
        tt (Space(iLM) & "ANSHAVTAR YOG")
        tt (Space(iLM) & "    ANSHAVTAR YOG is formed as conjunction of Guru & Shukar is falling")
        tt (Space(iLM) & "in kender, lagan is occupied by Char rasi and Sani is in Kender.")
        tt ("")
        sYog_Forms(609) = "Y"
    End If
    'NAGENDER YOG
    If iHsOfPlt(HL(9)) = 3 And DG(HL(9), 6) = 1 Then
        tt (Space(iLM) & "NAGENDER YOG")
        tt (Space(iLM) & "    NAGENDER YOG is formed as Guru is aspecting the 9th lord which is")
        tt (Space(iLM) & "located in 3rd house.")
        tt ("")
        sYog_Forms(610) = "Y"
    End If
    'BUDH YOG
    If iHsOfPlt(6) = 1 And SK(3) = 1 And GrTkGrSeGhr(9, 3) = 2 And GrTkGrSeGhr(2, 3) = 4 And iHsOfPlt(2) = iHsOfPlt(4) Then
        tt (Space(iLM) & "BUDH YOG")
        tt (Space(iLM) & "    BUDH YOG is formed as Guru is in lagan, Som is in kender to Guru")
        tt (Space(iLM) & "& Rahu is in 2nd to Som whereas conjunction of Ravi and Shukar fell")
        tt (Space(iLM) & "in 4th house to Som.")
        tt ("")
        sYog_Forms(611) = "Y"
    End If
    '========================================================================
    'YOGAS THROUGH SHUKAR * 8.1.95
    '=========================================================================
    'MALAVAYA YOG
    If SK(7) = 1 And (RU(7) = 1 Or RA(7) = 1) Then
        tt (Space(iLM) & "MALAVAYA YOG")
        tt (Space(iLM) & "    MALAVAYA YOG is formed as Shukar is placed in kender while being")
        tt (Space(iLM) & "located in its own/exalted sign.")
        tt ("")
        sYog_Forms(651) = "Y"
    End If
    'MARUT YOG
    iA = GrTkGrSeGhr(2, 3)
    If (GrTkGrSeGhr(7, 6) = 5 Or GrTkGrSeGhr(7, 6) = 9) And GrTkGrSeGhr(3, 6) = 5 And (iA = 1 Or iA = 4 Or iA = 7 Or iA = 10) Then
        tt (Space(iLM) & "MARUT YOG")
        tt (Space(iLM) & "    MARUT YOG is formed as Guru is placed in trikon to Shukar,Som is")
        tt (Space(iLM) & "in 5th to Guru whereas Ravi is in kender to Som.")
        tt ("")
        sYog_Forms(652) = "Y"
    End If
    'MANMAHENDER YOG
    If iHsOfPlt(7) = 2 And RS(7) <> 0 And RN(7) <> 0 And GB(HL(1)) = 1 Then
        tt (Space(iLM) & "MANMAHENDER YOG")
        tt (Space(iLM) & "    MANMAHENDER YOG is formed as Shukar is placed in 2nd house while it is not located in its Neech/shatru rasi and lagnesh is strong.")
        tt ("")
        sYog_Forms(653) = "Y"
    End If
    'VIDYUT
    X = HL(11)
    Y = GrTkGrSeGhr(7, HL(1))
    If RU(X) = 1 And iHsOfPlt(7) = iHsOfPlt(X) And (Y = 1 Or Y = 4 Or Y = 7 Or Y = 10) Then
        tt (Space(iLM) & "VIDYUT YOG")
        tt (Space(iLM) & "     There is conjunction of Shukar and lord of  11th house ( which")
        tt (Space(iLM) & "is in its Uchha rasi) in kender house from Lagnesh.")
        tt ("")
        sYog_Forms(654) = "Y"
    End If
    '-------------------------------------------------------------------------=
    'YOGAS THROUGH SHANI
    'SHASH YOG
    If SK(8) = 1 And (RU(8) = 1 Or RA(8) = 1) Then
        tt (Space(iLM) & "SHASH YOG")
        tt (Space(iLM) & "    SHASH YOG is formed as Sani is placed in kender while being")
        tt (Space(iLM) & "located in its own/exalted sign.")
        tt ("")
        sYog_Forms(701) = "Y"
    End If
    'SURPATI YOG
    If (SK(8) = 1 Or sT(8) = 1) And (RU(8) = 1 Or RA(8) = 1) And (DG(8, HL(10)) = 1 Or iHsOfPlt(8) = iHsOfPlt(HL(10))) Then
        tt (Space(iLM) & "SURPATI YOG")
        tt (Space(iLM) & "    SURPATI YOG is formed as lord of 10th house is aspecting/conjoining")
        tt (Space(iLM) & "Sani which is placed in kender and is located in its own/exalted rasi.")
        tt ("")
        sYog_Forms(702) = "Y"
    End If
    'PARAVAT YOG
    If GB(8) = 1 And (SK(8) = 1 Or sT(8) = 1) And (DG(8, HL(2)) = 1 Or DG(8, HL(11)) = 1) Then
        tt (Space(iLM) & "PARVAT YOG")
        tt (Space(iLM) & "    PARAVAT YOG is formed through Sani placed in exalted/own/mitar rasi")
        tt (Space(iLM) & "which is located in kender and is aspected by 2nd/11th lord.")
        tt ("")
        sYog_Forms(703) = "Y"
    End If
    'MUKUT YOG
    If iHsOfPlt(8) = 10 And GrTkGrSeGhr(6, HL(9)) = 9 And (GrTkGrSeGhr(3, HL(9)) = 5 Or GrTkGrSeGhr(5, HL(9)) = 5 Or GrTkGrSeGhr(7, HL(9)) = 5) Then
        tt (Space(iLM) & "KUMUT YOG")
        tt (Space(iLM) & "    MUKUT YOG is formed as Sani is placed in 10th house, Guru is")
        tt (Space(iLM) & "placed in 9th to 9th lord and a benefic planet occupies 9th house to")
        tt (Space(iLM) & "Guru.")
        tt ("")
        sYog_Forms(704) = "Y"
    End If
    '-------------------------------------------------------------------------=
    'YOGAS THROUGH RAHU/KETU
    'KALSARP YOG
    iA = 0
    For Z = 2 To 8
        If FNR(dPlt(9) - dPlt(Z), 360) < 180 Then iA = iA + 1
    Next Z
    If iA = 0 Or iA = 7 Then
        tt (Space(iLM) & "KALSARAP YOG")
        tt (Space(iLM) & "     All the planets are placed on one side of Rahu and Ketu, hence")
        tt (Space(iLM) & "the yog forms.")
        tt ("")
        sYog_Forms(751) = "Y"
    Else
        tt (Space(iLM) & "KALSARAP YOG DOES NOT FORM")
        tt (Space(iLM) & "     Whole of planets in Janam-Kundli are not placed on ")
        tt (Space(iLM) & "any one side of Rahu and Ketu, hence this yoga is not found in this Kundli.")
        tt ("")
        sYog_Forms(752) = "Y"
    End If
    'SURPATI YOG
    If iHsOfPlt(9) = 5 And iHsOfPlt(3) = iHsOfPlt(4) And (iHsOfPlt(3) = 2 Or iHsOfPlt(3) = 3) Then
        tt (Space(iLM) & "SURPATI YOG")
        tt (Space(iLM) & "    SURPATI YOG is formed as Rahu is placed in 5th house and there is")
        tt (Space(iLM) & "a conjunction of Som & Mangal in 2nd/3rd house.")
        tt ("")
        sYog_Forms(753) = "Y"
    End If
    'RAHU KRITO ARISHAT BHANG
    iA = iHsOfPlt(3): iB = iHsOfPlt(5): C = iHsOfPlt(6): D = iHsOfPlt(7): X = iHsOfPlt(9)
    If (X = 3 And (iA = 9 Or iB = 9 Or C = 7 Or C = 9 Or C = 11 Or D = 9)) Or (X = 6 And (iA = 12 Or iB = 12 Or C = 10 Or C = 12 Or C = 2 Or D = 12)) Or (X = 11 And (iA = 5 Or iB = 5 Or C = 3 Or C = 5 Or C = 7 Or D = 5)) Then
        tt (Space(iLM) & "RAHU KRITO ARISHAT BHANG  YOG")
        tt (Space(iLM) & "    RAHUKRITOARISTBHANG YOG is formed as it is placed in 3rd/6th/11th")
        tt (Space(iLM) & "house and is aspected by a benefic planet.")
        tt ("")
        sYog_Forms(754) = "Y"
    End If
    'CHAKAR YOG (With Rahu)
    If iHsOfPlt(9) = 10 And iHsOfPlt(HL(10)) = 1 And iHsOfPlt(HL(1)) = 9 Then
        tt (Space(iLM) & "CHAKAR YOG")
        tt (Space(iLM) & "     CHAKAR YOG is formed as Rahu is placed in 10th, 10th lord is in")
        tt (Space(iLM) & "1st and lagnesh is located in 9th house.")
        tt ("")
        sYog_Forms(755) = "Y"
    End If
    'DEVAMSA
    '???MR Needs to be reviewed
    iA = 0: X = R(HL(1))
    If iHsOfPlt(8) = 11 And iHsOfPlt(9) = 10 And DG(8, HL(9)) = 1 Then
        iA = 1
    End If
    'If Lagnesh not joining Neechasth Papi then yog forms.
    If (R(2) = 7 And R(2) <> R(HL(1))) Or (R(4) = 4 And R(4) <> R(HL(1))) Or (R(8) = 1 And R(8) <> R(HL(1))) Then
        tt (Space(iLM) & "DEVANS YOG")
        tt (Space(iLM) & "     Sani, in  11th  house, is aspected by lord of 9th  house, Rahu")
        tt (Space(iLM) & "being in 10th house, lagnesh is not conjoined with any planet loca-")
        tt (Space(iLM) & "ted in the sign of its debilitation.")
        tt ("")
        sYog_Forms(756) = "Y"
    End If
    'txtReport.Text = Tx
End Sub
Private Sub Manglik_Yoga()
    '"MANGLIK VICHAR     21.10.95
    Dim Manglik_Yoga As String = "", Manglik_Cancellation As String = ""
    Dim Chk1 As String = "", Chk2 As String = ""
    Manglik_Cancellation = ""
    Chk1 = "": Chk2 = ""
    tt ("")
    tt (Space(iLM) & "MANGLIK VICHAR")
    tt (Space(iLM) & "==============")
    'TO FIND WHETHER NATIVE IS MANGLIK, NON-MANGLIK OR CANCELLED MANGLIK
    If iHsOfPlt(4) <> 1 And iHsOfPlt(4) <> 4 And iHsOfPlt(4) <> 7 And iHsOfPlt(4) <> 8 And iHsOfPlt(4) <> 12 Then
        Manglik_Yoga = "NO"
           '"12345678901234567890123456789012345678901234567890123456789012345678901234567890
        '             10        20        30       40        50         60       70        80
        tt (Space(iLM) & "     Because Mangal is placed in house No. " & CStr(iHsOfPlt(4)) & "from Lagan KUNDLI,")
        tt (Space(iLM) & "hence, there is NO MANGLIK YOG in this Janam KUNDLI.")
        Exit Sub
    End If
    '-------------------------------------------------
    'MANGLIK BHANG (CANCELLATION OF MANGLIK)
    '1.
    If iHsOfPlt(4) = 1 And LG = 1 Then
        tt ("     Though roughly,KUNDLI is MANGLIK from lagan KUNDLI yet due to the fact that")
        tt ("Mangal is occupying 1st house and is placed in Mesh Rasi, therefore, Manglik yoga")
        tt ("has been cancelled as per Saloka :-")
        Tx = CStr(Tx & vbCrLf & Txt = Salokas_for_Manglik_Bhang(1650))
        Manglik_Cancellation = "Y"
    End If
    '2.
    If iHsOfPlt(4) = 4 And LG = 5 Then
        tt ("     Though,  roughly, KUNDLI is  MANGLIK from lagan KUNDLI yet, due to the fact")
        tt ("that Mangal is occupying 4th house and is placed in VRISCHIKA  Rasi,  therefore,")
        tt ("Manglik yoga has been cancelled as per Saloka :-")
        Tx = CStr(Tx & vbCrLf & Txt = Salokas_for_Manglik_Bhang(1650))
        'GoSub 1650
        Manglik_Cancellation = "Y"
    End If
    '3.
    If iHsOfPlt(4) = 7 And LG = 8 Then
        tt ("     Though, roughly, KUNDLI is MANGLIK from lagan KUNDLI yet, due to the fact")
        tt ("that Mangal is occupying 7th house and is placed in VRISH Rasi, therefore, ")
        tt ("Manglik yoga has been cancelled as per Saloka :-")
        Tx = CStr(Tx & vbCrLf & Txt = Salokas_for_Manglik_Bhang(1650))
        'GoSub 1650
        Manglik_Cancellation = "Y"
    End If
    '4.
    If iHsOfPlt(4) = 7 And LG = 4 Then
        tt ("     Though, roughly, KUNDLI is MANGLIK from lagan KUNDLI yet, due to the fact")
        tt ("that Mangal is occupying 7th house and is placed in MAKAR Rasi, therefore,")
        tt ("Manglik yoga has been cancelled as per Saloka :-")
        Tx = CStr(CStr(Tx & vbCrLf & Txt = Salokas_for_Manglik_Bhang(1830)))
        'GoSub 1830
        Manglik_Cancellation = "Y"
    End If
    '5.
    If iHsOfPlt(4) = 8 And LG = 4 Then
        tt ("     Though, roughly, KUNDLI is MANGLIK from lagan KUNDLI yet, due to the fact")
        tt ("that Mangal is occupying 8th house and is placed in KUMBH Rasi, therefore, Manglik")
        tt ("yoga has been cancelled as per Saloka :-")
        Tx = CStr(Tx & vbCrLf & Txt = Salokas_for_Manglik_Bhang(1650))
        Manglik_Cancellation = "Y"
    End If
    '6.
    If iHsOfPlt(4) = 8 And LG = 9 Then
        tt ("     Though, roughly, KUNDLI is MANGLIK from lagan KUNDLI yet, due to the fact")
        tt ("that Mangal is occupying 8th  house  and is placed in NEECH Rasi, therefore,")
        tt ("Manglik yoga has been cancelled as per Saloka :-")
        Tx = CStr(Tx & vbCrLf & Txt = Salokas_for_Manglik_Bhang(1830))
        'GoSub 1830
        Manglik_Cancellation = "Y"
    End If
    '7.
    If iHsOfPlt(4) = 12 And LG = 10 Then
        tt ("     Though, roughly, KUNDLI is MANGLIK from lagan KUNDLI yet, due to the fact")
        tt ("that Mangal is occupying 12th house and is placed in DHANU Rasi, therefore,")
        tt ("Manglik yoga has been cancelled as per Saloka :-")
        Tx = CStr(Tx & vbCrLf & Txt = Salokas_for_Manglik_Bhang(1650))
        Manglik_Cancellation = "Y"
    End If
    '8.
    If iHsOfPlt(4) = 8 And (LG = 8 Or LG = 11) Then
        tt (Space(iLM) & "     Though, roughly, KUNDLI is MANGLIK from lagan KUNDLI yet,due to")
        tt ("the fact that Mangal is occupying 8th house and is placed in SATRU Rasi,therefore,")
        tt ("Manglik yoga has been cancelled as per Saloka :-")
        Txt = Salokas_for_Manglik_Bhang(1710)
        Txt = Salokas_for_Manglik_Bhang(1711)
        'GoSub 1710
        'GoSub 1711
        Manglik_Cancellation = "Y"
    End If
    '9.
    If DG(4, 6) = 1 Then
        tt (Space(iLM) & "     Though, roughly, KUNDLI is Manglik from Lagan KUNDLI yet  because")
        tt ("Mangal is aspected by Guru(with full aspect),Manglik yoga has been cancelled as per")
        tt ("Saloka :-")
        Tx = CStr(Tx & vbCrLf & Txt = Salokas_for_Manglik_Bhang(1860))
        'GoSub 1860
        Manglik_Cancellation = "Y"
    End If
    '10.
    If iHsOfPlt(4) = iHsOfPlt(9) Then
        tt (Space(iLM) & "     Though, roughly, KUNDLI is Manglik from Lagan KUNDLI yet because")
        tt ("Mangal is  conjoined  with  Rahu , Manglik Yoga has been cancelled as per Saloka:-")
        Tx = CStr(Tx & vbCrLf & Txt = Salokas_for_Manglik_Bhang(1860))
        'GoSub 1860
        Manglik_Cancellation = "Y"
    End If
    '11.
    If iHsOfPlt(3) = 2 And iHsOfPlt(7) = 2 Then
        tt (Space(iLM) & "      Though , roughly , KUNDLI  is Manglik  from  Lagan KUNDLI yet ")
        tt ("because there is  conjunction  of  Chander  and Shukar in  2nd house  therefore,")
        tt ("Manglik Yoga has becausebeen cancelled as per Saloka :-")
        Tx = CStr(Tx & vbCrLf & Txt = Salokas_for_Manglik_Bhang(1860))
        'GoSub 1860
        Manglik_Cancellation = "Y"
    End If
    '12.
    If GB(6) = 1 And (iHsOfPlt(6) = 1 Or iHsOfPlt(6) = 7) Then
        tt (Space(iLM) & "      Though,  roughly,  KUNDLI is  Manglik  from Lagan  KUNDLI yet")
        tt ("because strong Guru (not placed in Neech / enemical Rasi) is occupying 1st / 7th")
        tt ("house, Mangalik yoga has been cancelled as per Saloka :-")
        Tx = CStr(Tx & vbCrLf & Txt = Salokas_for_Manglik_Bhang(1710))
        'GoSub 1710
        Manglik_Cancellation = "Y"
    End If
    '13.
    If GB(7) = 1 And (iHsOfPlt(7) = 1 Or iHsOfPlt(7) = 7) Then
        tt (Space(iLM) & "      Though, roughly, KUNDLI is  Manglik  from  Lagan  KUNDLI  yet")
        tt ("because strong Shukar ( not placed in Neech/enemical Rasi ) is occupying 1st/7th")
        tt ("house, Mangalik yoga has been cancelled as per Saloka :-")
        Tx = CStr(Tx & vbCrLf & Txt = Salokas_for_Manglik_Bhang(1710))
        'GoSub 1710
        Manglik_Cancellation = "Y"
    End If
    '14.
    If ((iHsOfPlt(8) = 3 Or iHsOfPlt(8) = 6 Or iHsOfPlt(8) = 11)) And ((iHsOfPlt(9) = 3 Or iHsOfPlt(9) = 6 Or iHsOfPlt(9) = 11)) And ((iHsOfPlt(2) = 3 Or iHsOfPlt(2) = 6 Or iHsOfPlt(2) = 11)) And ((SK(3) = 1 Or sT(3) = 1)) And ((SK(5) = 1 Or sT(5) = 1)) And ((SK(6) = 1 Or sT(6) = 1)) And ((SK(7) = 1 Or sT(7) = 1)) Then
        tt (Space(iLM) & "     Though, roughly, KUNDLI  is  Manglik  from  Lagan  KUNDLI  yet")
        tt ("because  Shubh Grahas are occupying KENDER/TRIKONAS  where PAPIS  are  occupying")
        tt ("3rd/6th/11th house of the KUNDLI, so,Manglik Yoga yoga has been cancelled as per")
        tt ("Saloka :- ")
        Tx = CStr(Tx & vbCrLf & Txt = Salokas_for_Manglik_Bhang(1740))
        'GoSub 1740
        Manglik_Cancellation = "Y"
    End If
    '15.
    If iVM(4) = 1 Then
        tt (Space(iLM) & "     Though,  roughly,  KUNDLI is  Manglik  from  Lagan KUNDLI yet")
        tt ("because Mangal is VAKRI, Manglik Yoga is cancelled as per Saloka:-")
        Tx = CStr(Tx & vbCrLf & Txt = Salokas_for_Manglik_Bhang(1710))
        'GoSub 1710
        Manglik_Cancellation = "Y"
    End If
    '16.
    If iUA(4) = 1 Then
        tt (Space(iLM) & "     Though, roughly,  KUNDLI  is  Manglik  from  Lagan  KUNDLI yet")
        tt ("because Mangal is ASTHA, Manglik Yoga has been cancelled as per Saloka :-")
        Txt = Salokas_for_Manglik_Bhang(1710)
        tt("" & Txt)
        'GoSub 1710
        Manglik_Cancellation = "Y"
    End If
    If Manglik_Cancellation = "Y" Then
        tt (Space(iLM) & "     As a result,this native is slightly MANGLIK from Janam KUNDLI.")
    Else
        'PrintLine(1,    "12345678901234567890123456789012345678901234567890123456789012345678901234567890
        '                         10        20        30       40        50         60       70        80
        tt (Space(iLM) & "     As a result,  since Mangal is  placed in  house No." & CStr(iHsOfPlt(4)) & ",from  Lagan  KUNDLI,")
        tt (Space(iLM) & "hence, MANGLIK YOG is forming.  Almost  every  Salok has been studied but there")
        tt (Space(iLM) & "is no valid cancellation of MANGLIK YOGA.")
    End If
End Sub
Private Function Salokas_for_Manglik_Bhang(ByVal iX As Integer) As String
    Salokas_for_Manglik_Bhang = ""
    'SALOKAs FOR CANCELLATION OF MANGLIK DOSH
    Select Case iX
        Case 1650
            tt ("     SANI BHAUMO ATHVA KASCHIT PAPO VA TADRISHO BHAVET")
            tt ("     TESHVEV   BHAVNESHVEV    BHAUMDOSH     VINASHKRIT")
        Case 1650
            tt ("     AJE  LAGNE  VYAYE CHAPE PATALE VRISCHIKE SATHITE")
            tt ("     VRISHE JAYA GHATE RANDHRE, BHAUMDOSHO NA VIDYATE")
        Case 1650
            tt ("     JAMITRE CHA YADA SAURIRLAGNE VA HIBUKE LATHVA")
            tt ("     ASTAME    DVADSE   VAPI  BHAUMDOSH VINASHKRIT")
        Case 1710
            tt ("     SABLE  GURAO BHRIGAO VA LAGNE LDYOONE APIVA ATHVA")
            tt ("     VAKRINI NEECHARIGRIHE VAARKSTHEPI VA NA KUJ DOSHE")
        Case 1711
            tt ("     NEECH RASI GATE BHAUME SATRUKSHETRE GATE APIVA")
            tt ("     KUJASTAMODBHAVO  DOSHO  KINCHIDAPI  NA VIDYATE")
        Case 1740
            tt ("     KENDER KANE SHUBHADAYE CHA TRISADAYE APYASADGRAHA")
            tt ("     TATHA  BHAUMASYA   DOSHO  NA  MADAN  MADAPASTATHA")
            tt ("     RASIMAITAR YADAYATI GANAIKAYAM VA YADA BHAVET")
            tt ("     ATHVA   GUN   BAHULAYE  BHAUM DOSH NA VIDYATE")
        Case 1830
            tt ("     AJE  LAGNE  VYAYE  CHAPE  PATALE VRISCHIKE KUJE")
            tt ("     DYOONE MRIGE KARKICHASTAU BHAUM DOSH NA VIDYATE")
        Case 1860
            tt ("     NA MANGALI CHANDER BHRIGU DVITEEYE," & "     NA MANGALI  PASYATI  YASYA  JEEVAH," & "     NA  MANGALI  KENDERGATE  CHA  RAHU," & "     NA  MANGALI   MANGAL   RAHU   YOGE")
    End Select
    'Salokas_for_Manglik_Bhang = Tx
End Function
Private Sub Rashi_Gand_Astha_Vakri_Weak_etc()
    'Default setting
    iLM = 10
    Call PrintTopMargin6Rows
    tt (Space(iLM) & "                       INTRODUCTORY OF " & sNativeName)
    tt ("")
    tt (Space(iLM) & "       Native took  birth on " & sBirthDt & " at " & sBirthTime & "  at " & sBirthPlace & ".")
    tt ("")
    tt (Space(iLM) & "Janam Kundali has been cast on above data and  results, as  envisaged by  our Rishis through")
    tt ("")
    tt (Space(iLM) & "texts are enumerated as follows:-")
    tt ("")
    tt (Space(iLM) & "       Rashi (as per Hindu Astrology) of the native is " & sNameLetter & ".  Rashi Name may")
    tt ("")
    tt (Space(iLM) & "begin from - " & sRashiNameFrom & ".")
    tt ("")
    tt (Space(iLM) & "       To be more precise, name should start from letters '" & sNameLetter & "'.")
    tt ("")
    tt (Space(iLM) & "       Nakshatar is " & sBirthNakNam & " (" & CStr(iBirthNakNum) & ") and Charan No. is " & CStr(iBirthNakCharan) & ". ")
    tt ("")
    '---------------------------------------------------------------------------------------------------------
    'Whether native took birth under Gandmool effect or not
        If (iBirthNakNum = 1 And iBirthNakCharan = 1) Or (iBirthNakNum = 9 And iBirthNakCharan = 2 Or iBirthNakCharan = 3 Or iBirthNakCharan = 4) Or (iBirthNakNum = 10 And iBirthNakCharan = 1 Or iBirthNakCharan = 2) Or (iBirthNakNum = 18) Or (iBirthNakNum = 19) Or (iBirthNakNum = 27 And iBirthNakCharan = 4) Then
                tt (Space(iLM) & "      (As per Granth, 'Muhurat Chintamani' and others and as advocated by")
                tt ("")
                tt (Space(iLM) & "author of 'Martand Panchang' at Page No.80, birth is auspicious if it ")
                tt ("")
                tt (Space(iLM) & "happens to be either in 2nd/3rd/4th Charan of Ashwini, 4th Charan of")
                tt ("")
                tt (Space(iLM) & "Magha, 1st/2nd/3rd Charan of Revati.)")
                tt ("")
                tt (Space(iLM) & "       Native is Gandmool born. Merely whole Nakshatar has not been")
                tt ("")
                tt (Space(iLM) & "taken in to  account  rather  calculations  up  to Charan level are")
                tt ("")
                tt (Space(iLM) & "considered.")
                tt ("")
        Else
                tt (Space(iLM) & "       Native is not Gandmool born.  Calculation has been performed")
                tt ("")
                tt (Space(iLM) & "upto Charan level.")
                tt ("")
                tt ("")
        End If
    '---------------------------------------------------------------------------------------------------------
    tt (Space(iLM) & "       Name of birth 'PAYA' is " & sPayaNam & ".")
    tt ("")
    '---------------------------------------------------------------------------------------------------------
    tt (Space(iLM) & "       Sun sign (SAYAN SUN Rashi) of the native is " & sSunSignName & ".")
    '---------------------------------------------------------------------------------------------------------
    'Astha Grahas (Listing Combust Planets)
    Txt = ""
    If iUA(4) = 1 Then Txt = "Mangal"
    If iUA(5) = 1 Then Txt = Txt & " Budh"
    If iUA(6) = 1 Then Txt = Txt & " Guru"
    If iUA(7) = 1 Then Txt = Txt & " Shukar"
    If iUA(8) = 1 Then Txt = Txt & " Shani"
    tt ("")
    If Txt = "" Then
        tt (Space(iLM) & "       Mangal, Budh, Guru, Shukar or Shani is not Astha in the Kundali.")
    Else
        tt (Space(iLM) & "       ASTHA PLANET : " & Txt)
    End If
    '---------------------------------------------------------------------------------------------------------
    'Vakri Grahas (Listing Retrograde planets)
    Txt = ""
    If iVM(4) = 1 Then Txt = "Mangal"
    If iVM(5) = 1 Then Txt = Txt & " Budh"
    If iVM(6) = 1 Then Txt = Txt & " Guru"
    If iVM(7) = 1 Then Txt = Txt & " Shukar"
    If iVM(8) = 1 Then Txt = Txt & " Shani"
    tt ("")
    If Txt = "" Then
        tt (Space(iLM) & "       Mangal, Budh, Guru, Shukar or Shani is not Vakri in the Kundali.")
    Else
        tt (Space(iLM) & "       VAKRI PLANET : " & Txt)
    End If
    '==========================================================================
    'Nirbal Grahas (Listing weak planets)
    Txt = ""
    If iGBPerc(2) < 33 Then Txt = "Suraj"
    If iGBPerc(3) < 33 Then Txt = Txt & " Chander"
    If iGBPerc(4) < 33 Then Txt = Txt & " Mangal"
    If iGBPerc(5) < 33 Then Txt = Txt & " Budh"
    If iGBPerc(6) < 33 Then Txt = Txt & " Guru"
    If iGBPerc(7) < 33 Then Txt = Txt & " Shukar"
    If iGBPerc(8) < 33 Then Txt = Txt & " Shani"
    tt ("")
    If Txt = "" Then
        tt (Space(iLM) & "       No planet is weak in the Kundali.")
    Else
        tt (Space(iLM) & "       WEAK PLANET : " & Txt)
    End If
End Sub
Private Function Percent2Word(dX)
    Select Case dX
    Case Is < 33
        sX = "Not Good"
    Case Is < 50
        sX = "Average"
    Case Is >= 50
        sX = "Good"
    Case Is >= 75
        sX = "V.Good"
    End Select
    Percent2Word = " " & sX
End Function
End Module
