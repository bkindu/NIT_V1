' VB6: kGrahBalaCalcPrn. Shadbala and bhava bala.

Public Module kGrahBalaCalcPrn

    Private iSp1 As Integer
    Private iPlt  As Integer, iHs As Integer, iRow As Integer, iCol As Integer
    Private dHsDrBlHsGrTot(12) As Double, HsDyNgtSndBal(12) As Double, dMaMeJpStBalInHs(12) As Double
    
    Private d7VrgBalTot(8) As Double
    Private iRsiLrd(12) As Integer
    
    Private dDiff As Double
    Private SptVrg As Integer, Drsta As Integer, Drist As Integer
    
    Private dDrstiBlGr As Double, dSthanBal(8) As Double, KalaBal(8) As Double
    Private sMonBenMal As String, sMerBenMal As String
    
    Private sLine, sLine1 As String
    'Sapta-Vargi Bala related variables
    Private iSp As Integer, iSwa1(8) As Integer, iSwa2(8) As Integer, iUch(12) As Integer, iMulTkn(12) As Integer
    Private iRs(8) As Integer, H(8) As Integer
    Private sSpVg(16) As String
    Private dSptVrgBal(8) As Double, dSptVrgTotBl(8) As Double, dSptVgBl(9, 8) As Double, SpVgT(7, 8) As Double
    
    'Graha Bala
    Private iNeechAns(8) As Integer
    Private dUchaBal(8) As Double, dNutUnatBal(8) As Double, dPaksaBal(8) As Double
    Private dTriBhagRatri As Double, dTriBhagDin, dChstaRsmi(8) As Double
    Private dCHB(8) As Double, dDNB(8) As Double
    Private dYAB(8) As Double, dKPA(8) As Double
    Private dISB_V(8) As Double, dISB_M(8) As Double, dISB_D(8) As Double, dISB_H(8) As Double, dISB(8) As Double
    Private iVarsPati As Integer, iMaspati As Integer, iHoraPati As Integer, iMtr(8) As Integer, iMatri(8, 8) As Integer
    
    Private dDRB(8) As Double
    Private dAyanBal(8) As Double, dVijayiBal(8) As Double
    Private dDI(8) As Double, dDIB(8) As Double, dNsrgikBal(8) As Double
    Private dSadBalTot(15) As Double
    Private sBalNam(17) As String
    
    'Bhava Bala
    Private iHL(12) As Integer, iRL(24) As Integer
    Private dDrsti(12, 12) As Double, dHsDrBlHsGr(12, 8) As Double
    Private dDrstiBalOnGr(12) As Double, dDrstiTotBal(12, 12) As Double
    Private dDrstiBhavBal(12) As Double, dDishaBhavBal(12) As Double
    Private dBhves_Bl(12) As Double, dBhv_Bl_Tot(12) As Double
    
    'Miscellaneous items
    Private dS_Rsmi(8) As Double, dA_Rsmi(8) As Double, dIstKst_I(8) As Double, dIstKst_K(8) As Double
    Private dPerihelion(8) As Double
    Private dUchRsmi(8) As Double, dChstaKndr(8) As Double, dChstaBlPr(8) As Double
    Private dMadhmGati(8) As Double, dVakriBal(8) As Double, dGatiBal(8) As Double, dVikalBal(8) As Double, dSmagamBal(8) As Double
    

    ' VB6: Graha_Bala_Calc_Printing
Public Sub Graha_Bala_Calc_Printing()
    'PURPOSE: GRAHA BALA of 7 PLANETS, BHAVA-BALA

    Dim Z As Integer, iGrRsi As Integer
    Dim Hs24 As Integer, Hs As Integer
    
    'Sun Rise related variables
    Dim dDinmanHm As Double, dRatriManHm As Double, dArdhRatriHm As Double

    '==========================================================
    
    'Rashi number and House number of 2-10 planets.
    iRasi(1) = FNTGR((dPlt(Z)) / 30) + 1 'Lagan
    
    For Z = 1 To 10
        iRasi(Z) = FNTGR((dPlt(Z)) / 30) + 1 'Rasi of planet
        
        iHsOfPlt(Z) = iFNR(iRasi(Z) - iRasi(1), 12) + 1 'House of planet
    Next Z
    '-----------------------------------------------------------

    dDinmanHm = dSunSetTime - dSunRiseTime
    dRatriManHm = 24 - dDinmanHm
    '==========================================================

    '1. Drig Bal or Dristi Bal (Aspect-strength of planets) (Parasari-P576)
    'A planet aspects another planet.

    'JHANJHAT KI KATHA: See Brihat-Parasar-Hora, Page-576 &
    '(1) Martand-Panchang2006-07, Page-272. Both have not accounted for conjunction.
    '    Parashara's Light 6.1 has accounted for conjunction.
    '    (Ek grah doosre grah ko dekhta hai, dristi daalta hai)

    '(2) Normally no planet aspect 6th house, but VIDHI given by Rishies
    '    gives bala for aspect for 6th house drishti.

    'Ksheena Chandrma: As per Jatak-Parijat, Chapter-2, Saloka9, Page-127
    'Chandrma is ksheena during Krishana Panchami to Amavasya, it is papa graha

    'If Budh is joining Shani, Mangal, Suraj or ksheena Chandrma, it is Papa graha
    'Guru, Shukar, Bali Chandrma, Shubh yut or alone Budh - are Shubha graha

    sMonBenMal = "Shubha": sMerBenMal = "Shubha"
    'Tithi to determine Bali-Chandra or ksheena Chandarma
        dX = FNR(dPlt(3) - dPlt(2), 360) * 60 / 720
        iX = FNTGR(dX) + 1
        If iX >= 20 And iX <= 30 Then sMonBenMal = "Papa" 'Krishana Panchami to Amavasya

    'Determination of Shubha or Papa Budha
    'If Budh is joining Shani, Mangal, Suraj or ksheena Chandrma
    If (iHsOfPlt(5) = iHsOfPlt(2) Or iHsOfPlt(5) = iHsOfPlt(4) Or iHsOfPlt(5) = iHsOfPlt(8)) Or _
       (sMonBenMal = "Papa" And iHsOfPlt(5) = iHsOfPlt(3)) Then
       
            sMerBenMal = "Papa"
    End If
    '---------------------------------------------------------------------

    For Drsta = 2 To 8 'Aspecting planet (Dekhne wala grah or Drasta-grah)
        For Drist = 2 To 8 'Aspected planet (Dekha jaane wala grah, Drisht-grah)

            '---------------------------------------------------------------
            If Drist <> Drsta Then

                'Drist se Drsta grah tak anshon men fasla.
                dDiff = FNR(dPlt(Drist) - dPlt(Drsta), 360) 'Called "Dristi Kendra" in Grah aur Bhav Bala, Page-57

                If dDiff > 30 And dDiff < 300 Then
                    If dDiff > 180 Then
                        dDrstiBlGr = (300 - dDiff) / 2 'Called "Dristi Maan" in unit of "Shashthyamsa"
                    ElseIf dDiff > 150 Then
                        dDrstiBlGr = (dDiff - 150) * 2
                    ElseIf dDiff > 120 Then
                        dDrstiBlGr = 150 - dDiff
                    ElseIf dDiff > 90 Then
                        dDrstiBlGr = (120 - dDiff) / 2 + 30
                    ElseIf dDiff > 60 Then
                        dDrstiBlGr = (dDiff - 60) + 15
                    ElseIf dDiff > 30 Then
                        dDrstiBlGr = (dDiff - 30) / 2
                    End If
                End If

                'For special Dristi of Mangal, Guru & Sani, special Ank will be added as under:
                'But if both planets are in opposition, no mark is to be added
                If dDiff < 150 Or dDiff > 180 Then
                    If (Drsta = 4) And ((dDiff > 90 And dDiff < 120) Or (dDiff > 210 And dDiff < 240)) Then dDrstiBlGr = dDrstiBlGr + 15
                    If (Drsta = 6) And ((dDiff > 120 And dDiff < 250) Or (dDiff > 240 And dDiff < 270)) Then dDrstiBlGr = dDrstiBlGr + 30
                    If (Drsta = 8) And ((dDiff > 60 And dDiff < 90) Or (dDiff > 270 And dDiff < 300)) Then dDrstiBlGr = dDrstiBlGr + 45
                End If

                If Drsta = 2 Or Drsta = 4 Or Drsta = 8 Then dDrstiBlGr = dDrstiBlGr * -1 'Strength of Pap Grah will be (-)negative

                'Chandra and Budh are taken papa graha as under.
                If Drsta = 2 And sMonBenMal = "Papa" Then dDrstiBlGr = dDrstiBlGr * -1
                If Drsta = 5 And sMerBenMal = "Papa" Then dDrstiBlGr = dDrstiBlGr * -1

                '---------------------------------------------------------------

                'Budh aur Guru ke atirikat shesh grahon ki pratyek drisya bhav madhya par drishman ka chauthai lete hain.
                'Budh/4, Guru/4 nahin karte, BVRaman Grah aur Bhav Bal, Page-64

                'B.Parasar Hora, Chap-Graha/Bhava Bala saloka 33, Page 590NewEdition is not understood by me,
                'In Saloka 34, Parasar writes, "Jis bhav men Guru and Budh hoven, uske bhav bal men ek jod dena,
                'yadi Shani Mangal yukat hon to ek ghatane se bhav bal hota hai.
                'To avoid all confusion, BVRaman's VIDHI given in Grah aur Bhav Bal, Page 64 adopted.

                If Drsta = 5 Or Drsta = 6 Then
                    dDrsti(Drist, Drsta) = dDrstiBlGr  'Drist is aspected by Drsta
                Else
                    dDrsti(Drist, Drsta) = dDrstiBlGr / 4
                End If

                'dDrsti(Drist, Drsta) = dDrstiBlGr  'Drist is aspected by Drsta
                dDiff = 0: dDrstiBlGr = 0
                '---------------------------------------------------------------
            End If
        Next Drist
    Next Drsta
    '-----------------------------------------------------------------------
    
    'Addition of all Drishti-Balas on each Graha
    For Drsta = 2 To 8
        For Drist = 2 To 8
            'Calc. Totals of Drishti-Bal on each Graha
            dDrstiBalOnGr(Drsta) = dDrstiBalOnGr(Drsta) + dDrsti(Drsta, Drist) 'Called "Dristi Pind" in Grah aur Bhav Bal, Page-59
            'Displaying Drasta-Grah-Chakram (Page-598 of B.Parasari)
        Next Drist
    Next Drsta
    '-----------------------------------------------------------------------
    'Display is to be made as per Drasta-Grah-Chakram (Page-598 of B.Parasari)
    '==========================================================

    '2. Uchha Bal of 7 Grahas. Tungi Bal, PhalDeepika, Page87. Exaltation
    'Ucha Bal = (Grh Spst (-) Neech Anshas)/3 : If Diff>180 then Diff=360-Diff
    For Z = 2 To 8
        iNeechAns(Z) = CInt(Choose(Z, 0, 190, 213, 118, 345, 275, 177, 20))
    Next

    Txt = ""
    For Z = 2 To 8
        dUchaBal(Z) = PksBalEtc(dPlt(Z), iNeechAns(Z))
    Next Z
    '==========================================================

    '3. SAPAT VARGI BAL
    'In Sapta Varga bal, marks for Ucha rasi are not counted. Not counted in Saptavarga bal.
    'Perhaps Ucha bal has already been counted
    'Grah apne adhi-mitar ki rasi men pada ho to 22.5 ank milenge

    'Own Signs of 7 planets
    iSwa1(2) = 5: iSwa1(3) = 4: iSwa1(4) = 1: iSwa1(5) = 3: iSwa1(6) = 9: iSwa1(7) = 2: iSwa1(8) = 10
    iSwa2(4) = 8: iSwa2(5) = 6: iSwa2(6) = 12: iSwa2(7) = 7: iSwa2(8) = 11

    'iMulTkn(2)=5, Mool-trikon of Sun is Simha(5)
    iMulTkn(2) = 5: iMulTkn(3) = 2: iMulTkn(4) = 1: iMulTkn(5) = 6
    iMulTkn(6) = 9: iMulTkn(7) = 7: iMulTkn(8) = 11

    'Lords of 12 Rashis.
    iRsiLrd(1) = 4: iRsiLrd(2) = 7: iRsiLrd(3) = 5: iRsiLrd(4) = 3: iRsiLrd(5) = 2: iRsiLrd(6) = 5
    iRsiLrd(7) = 7: iRsiLrd(8) = 4: iRsiLrd(9) = 6: iRsiLrd(10) = 8: iRsiLrd(11) = 8: iRsiLrd(12) = 6

    '@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@
    For SptVrg = 1 To 9 'Seven types of Divisions of a Rasi (out of first nine Vargas, leaving 4th & 10th)
        
        If SptVrg = 4 Or SptVrg = 7 Then GoTo Calc7SelectedVrg

        sSpVg(SptVrg) = CStr(Choose(SptVrg, "Rasi", "Hora", "Dreskana", _
            "xChaturthamsa", "Saptamsa", "Navamsa", "xDasmamsa", _
            "Dwadsamsa", "Trisamsa"))
        'xChaturthamsa means that in 7-Vargas, 4th & 10th Varga not counted.
        '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
        
        For iPlt = 2 To 8  '2-8 are seven planets - Sun to Saturn.
            iGrRsi = iSodsVrg(SptVrg, iPlt) 'Sign in which planet is placed.
            iX = iRsiLrd(iGrRsi) 'Lord of Rashi in which planet is placed.

            If iGrRsi = iMulTkn(iPlt) Then
                dSptVrgBal(iPlt) = 45 '45 kalas for Mooltrikona sign.
                GoTo Calc7VrgBal
            ElseIf (iGrRsi = iSwa1(iPlt) Or iGrRsi = iSwa2(iPlt)) And iGrRsi <> iMulTkn(iPlt) Then
                dSptVrgBal(iPlt) = 30 '30 kalas for own sign. (For some grahas, Multrik & Own rashies are same.
                '                     For practical purpose, whole rashi has been taken as Mooltrikon. It is a JHANJHAT KI KATHA.
                GoTo Calc7VrgBal
            End If

            If Trim(sPanchMatri(iPlt, iX)) = "G.Friend" Then dSptVrgBal(iPlt) = 22.5
            If Trim(sPanchMatri(iPlt, iX)) = "Friend" Then dSptVrgBal(iPlt) = 15
            If Trim(sPanchMatri(iPlt, iX)) = "Neutral" Then dSptVrgBal(iPlt) = 7.5
            If Trim(sPanchMatri(iPlt, iX)) = "Enemy" Then dSptVrgBal(iPlt) = 3.75
            If Trim(sPanchMatri(iPlt, iX)) = "G.Enemy" Then dSptVrgBal(iPlt) = 1.8
Calc7VrgBal:
            dSptVgBl(SptVrg, iPlt) = dSptVrgBal(iPlt)
        Next iPlt
        '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

Calc7SelectedVrg:
    Next SptVrg
    '@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@

    For iPlt = 2 To 8
        dSptVrgTotBl(iPlt) = dSptVgBl(1, iPlt) + dSptVgBl(2, iPlt) + _
            dSptVgBl(3, iPlt) + dSptVgBl(5, iPlt) + _
            dSptVgBl(6, iPlt) + dSptVgBl(8, iPlt) + dSptVgBl(9, iPlt)
    Next iPlt
    '----------------------------------------------------------------

    '4. Yugam-Ayugam Bal
    'iSodsVrg(1, Z), here 1 is Lagan Kundli Grahas, (Shodas Varag, 16 Divisions)
    'in iSodsVrg(2, Z), 2 is Navamsa Kundli Grahas,
    'and Z stand for sun thru Sat (2-8)
    'Some Granthkars do not count Navamsa rasi but Parasar counts. So we count here
    For Z = 2 To 8
        If Z = 3 Or Z = 7 Then 'Mon & Ven female planets gain bal in even signs (female signs).
            If iSodsVrg(1, Z) Mod 2 = 0 Then dYAB(Z) = 15 'Female planets gain bal in female/even sign in Rashi-Kundli
            If iSodsVrg(6, Z) Mod 2 = 0 Then dYAB(Z) = dYAB(Z) + 15 'In Even navamsa sign also
        Else 'All other planets gain bal in odd signs. Budh and Shani are also taken as male planets for this purpose in Granth
            If iSodsVrg(1, Z) Mod 2 = 1 Then dYAB(Z) = 15 'Male planets gain bal in male/Odd sign in Rashi-Kundli
            If iSodsVrg(6, Z) Mod 2 = 1 Then dYAB(Z) = dYAB(Z) + 15 'Odd navamsa sign
        End If
    Next Z
    '---------------------------------------------------------------------

    '5. Kender-Panfar-Apokalim Bal
    'Some Granthkars take 1,4,7,10 rasis present in Kendra Bhavas but Parasar take Bhavas,
    '"Kendradishu sathita lagnaat...". So we consider Bhavas.
    For Z = 2 To 8
        'House of a planet
        H(Z) = iFNR(FNTGR(dPlt(Z) / 30) - FNTGR(dPlt(1) / 30), 12) + 1 '???MR
        If H(Z) = 1 Or H(Z) = 4 Or H(Z) = 7 Or H(Z) = 10 Then
            dKPA(Z) = 60 'Any planet in Kender attains 60 Kala bal
        ElseIf H(Z) = 2 Or H(Z) = 5 Or H(Z) = 8 Or H(Z) = 11 Then
            dKPA(Z) = 30 'Any planet in Panfar attains 30 Kala bal
        ElseIf H(Z) = 3 Or H(Z) = 6 Or H(Z) = 9 Or H(Z) = 12 Then
            dKPA(Z) = 15 'Any planet in Apokalim attains 15 Kala bal
        End If
    Next Z
    '----------------------------------------------------------------

    '6. Dreskan Bal
    'In Sapta Varga bal, marks for Drekkana rasi have already been counted,
    'why Dreskan bal is counted again here?

    For Z = 2 To 8
        dX = FNFR(dPltS(Z)) * 100   'Past degrees of a planet in a Sign (Vicharneeya Rashi ke Bhukat Ansh)
        If Z = 2 Or Z = 4 Or Z = 6 Then
            If dX <= 10 Then dDRB(Z) = 15
        ElseIf Z = 5 Or Z = 8 Then
            If dX > 10 And dX <= 20 Then dDRB(Z) = 15
        ElseIf Z = 3 Or Z = 7 Then
            If dX > 20 And dX <= 30 Then dDRB(Z) = 15
        End If
    Next Z
    '---------------------------------------------------------------------

    'SATHAN BAL: Total of Bala No.1 to 6 is called 'Sathan Bala'
    '1.Drishti bal + 2.Uchha Bal  +3.Sapt Vargi Bal +
    '4.Yugam-Ayugam Bal + 5.Kender-Panfar-Apokalim Bal +6.Dreskan Bal
    For iPlt = 2 To 8
        dSthanBal(iPlt) = dUchaBal(iPlt) + _
                       dSptVrgTotBl(iPlt) + _
                       dYAB(iPlt) + _
                       dKPA(iPlt) + _
                       dDRB(iPlt)
    Next iPlt
    '---------------------------------------------------------------------

    '7. Dig Bal of Grahas(Directional strength of planets)
    For Z = 2 To 8
        If Z = 2 Or Z = 4 Then 'Sun & Mar gain Disha-bal in 10th house.
            dY = dBhavSpasta(4 * 2)
        ElseIf Z = 3 Or Z = 7 Then 'Mon & Ven in 4th house
            dY = dBhavSpasta(10 * 2)
        ElseIf Z = 5 Or Z = 6 Then 'Mer & Jup in 1st house
            dY = dBhavSpasta(7 * 2) 'FNR(dPlt(1) - 180, 360) '7th Bhava Spasta
        ElseIf Z = 8 Then 'Sat gain bal in 7th house so found
            dY = dBhavSpasta(2) 'Lagan Spasta
        End If
        dDIB(Z) = PksBalEtc(dPlt(Z), dY)
    Next Z
    '---------------------------------------------------------------------

    '8. NUT-UNNAT BAL
    'At midnoon, .... planets gain 100% while others gain 100% are midnight

    'Purvam Natam sayat dinratri khandam....Tajik Neelkanthi, Page-36
    'NutKal=IstKal-Dina Ardh or IstKal-Ratri Ardh. Or 60+IstKal if result minus.
    '(If IstKal<Din-Ardh then Nut is Poorav otherwise Par (or Paschim
    ' Unnat Ghati Pal = Din Ardh or Ratri Ardh - Nut)
    'Available formula in GWBASIC prog. by JSS could not be converted & understood by me

    dArdhRatriHm = (dDinmanHm + dRatriManHm) / 2

    For Z = 2 To 8
        dNutUnatBal(Z) = FNR(dBirthIstKalGp - (dArdhRatriHm * 2.5), 60)
        If dNutUnatBal(Z) > 30 Then
            dNutUnatBal(Z) = (60 - dNutUnatBal(Z)) * 2
        Else
            dNutUnatBal(Z) = dNutUnatBal(Z) * 2
        End If

        If Z = 3 Or Z = 4 Or Z = 8 Then
            dNutUnatBal(Z) = 60 - dNutUnatBal(Z)
        End If
    Next Z

    dNutUnatBal(5) = 60 'Nu-Unnat strength of Mercury is always 60 kala.
    '----------------------------------------------------------------

    '9. Paksha Bal
    'For some planets Paksha is 100% on Poornima and for others 100% on Amavasya
    'Some planets are bali in bright half and others in dark half

    dX = PksBalEtc(dPlt(3), dPlt(2))
    dPaksaBal(2) = 60 - dX
    dPaksaBal(3) = dX 'dX*2 'As per note at page 78, Phal Deepika & as per others, as Moon has no Chesta bala.
    dPaksaBal(4) = 60 - dX
    dPaksaBal(5) = dX
    dPaksaBal(6) = dX
    dPaksaBal(7) = dX
    dPaksaBal(8) = 60 - dX
    '----------------------------------------------------------------

    '10. TriBhag Bal : Diva-Ratri Bal(Day-Night strength)
    'Duration of day or duration of night is divided into 3 equal parts
    'Certain planets gain bala in certain sixth part of Ahoratra.

    dDNB(6) = 60 'Jupiter
    If dBirthIstKalGp > (dDinmanHm * 2.5) Then  'If birth at night time
        dTriBhagRatri = (dBirthIstKalGp - (dDinmanHm * 2.5)) _
                        / ((dRatriManHm * 2.5)) * 3

        If dTriBhagRatri < 1 Then
            dDNB(2) = 60
        ElseIf dTriBhagRatri < 2 Then
            dDNB(7) = 60
        ElseIf dTriBhagRatri < 3 Then
            dDNB(4) = 60
        End If

    Else
        dTriBhagDin = dBirthIstKalGp / (dDinmanHm * 2.5) * 3 'Birth of day time

        If dTriBhagDin < 1 Then
            dDNB(5) = 60
        ElseIf dTriBhagDin < 2 Then
            dDNB(2) = 60
        ElseIf dTriBhagDin < 3 Then
            dDNB(8) = 60
        End If

    End If
    '-----------------------------------------------------

    '11. Abda-bal or Varshesh Bal or Varsh Swami Bal
    'Birth Year's 1st day of week strength (Savan year counted from epoch i.e. Sristyadi Ahargan)
    iVarsPati = CInt(FNR(Fix((dJDFsr - 818) / 360) * 3, 7) + 2) '???MR before sunrise birth
    Select Case iVarsPati
        Case 1: dISB_V(2) = 15
        Case 2: dISB_V(3) = 15
        Case 3: dISB_V(4) = 15
        Case 4: dISB_V(5) = 15
        Case 5: dISB_V(6) = 15
        Case 6: dISB_V(7) = 15
        Case 7: dISB_V(8) = 15
    End Select
    '-----------------------------------------------------

    '12. Maas Bal
    'Birth Month's 1st day of week strength (Savan months counted from epoch i.e. Sristyadi Ahargan)

    'Srishti ke aadi se arambh ho kar, 360 dinon ka ek varsh hoga, aur
    '30 dinon ka maas hoga. Is kram se janam ka varsh, maas aur
    'suryodya se agle suryodya tak ka vaar hoga.

    iMaspati = FNTGR(FNR(Fix((dJDFsr - 818) / 30) * 2, 7) + 2) '???MR before sunrise birth
    Select Case iMaspati
        Case 1: dISB_M(2) = 30
        Case 2: dISB_M(3) = 30
        Case 3: dISB_M(4) = 30
        Case 4: dISB_M(5) = 30
        Case 5: dISB_M(6) = 30
        Case 6: dISB_M(7) = 30
        Case 7: dISB_M(8) = 30
    End Select
    '-----------------------------------------------------

    '13. Vaar Bal (Strength for birth day of week)
    Select Case iVaarAnkHindu
        Case 1: dISB_D(2) = 45
        Case 2: dISB_D(3) = 45
        Case 3: dISB_D(4) = 45
        Case 4: dISB_D(5) = 45
        Case 5: dISB_D(6) = 45
        Case 6: dISB_D(7) = 45
        Case 7: dISB_D(8) = 45
    End Select
    '-----------------------------------------------------

    '14. Hora Swami Bal
    'Hindu vaar ka arambh suryodya se hota hai. 24 ghanton me se pahle
    'ghante usi vaar ki hora rahti hai. Doosre ghante us vaar se chhate
    'grah ki hora hoti hai. Isi kram se 24 Vaar hora vidyamaan rahti hai.

    If dBirthIstKalGp < (dDinmanHm * 2.5) Then
        iX = FNTGR(dBirthIstKalGp / (dDinmanHm * 2.5) * 12)
    Else
        iX = 12 + FNTGR(dBirthIstKalGp / 60 - (dDinmanHm * 2.5)) * 12
    End If

    iHoraPati = iFNR(iX * 5 + iVaarAnkHindu + 1, 7) - 1

    If iHoraPati < 1 Then iHoraPati = iHoraPati + 7
    Select Case iHoraPati
        Case 1: dISB_H(2) = 60
        Case 2: dISB_H(3) = 60
        Case 3: dISB_H(4) = 60
        Case 4: dISB_H(5) = 60
        Case 5: dISB_H(6) = 60
        Case 6: dISB_H(7) = 60
        Case 7: dISB_H(8) = 60
    End Select

    For Z = 2 To 8
        dISB(Z) = dISB_V(Z) + dISB_M(Z) + dISB_D(Z) + dISB_H(Z)
    Next Z
    '--------------------------------------------------------------------------

    '15. Ayan Bal
    'Distance of a planet from equator on either side i.e. north or south is
    'Ayan bala.
    '"Grah ka apne smeeptam sampat bindu se antar kranti ka nirnay karta hai"

    'Sripati dwara likhi gai Yah Kranti Sathool hai at Page 46
    '(Niryana Surya + Ayanamsa)- 270  'i.e. winter solstice,
    'it can be called Declineation strength
    'Yadi shesh-phal 180 se adhik ho to 360 me se ghatayenge.
    'Teen se bhag kar ke Ayan-bal prapat hoga.
    'Chander aur Shani ka Ayan-bal 60-Uprokat-bal hoga. Arthaat Dakshin pakas men bali honge
    'Sripati dwara likhi gai Yah Kranti Sathool hai
    'Sooksham Kranti astronomy se nikal kar Keshav Ke Sootra se Ayan Bal nikala jaye
    'The same Formula has been taken by BV Ramans in his book Grah Aur Bhav Bal, Page 41
    'In Granthas, highest kranti is taken as 24 whereas modern astronomy verified it as 23.27
    'So instead of taking 24, I have taken as 23.27

    dX = FNDG(23.27)
    For Z = 2 To 8
        Select Case Z
            Case 2, 7, 8
                dAyanBal(Z) = 60 * (dX - dDCL(Z)) / (dX * 2)
                dAyanBal(Z) = FNR(dAyanBal(Z), 60) '???JS
            Case Else
                dAyanBal(Z) = 60 * (dX + dDCL(Z)) / (dX * 2)
                dAyanBal(Z) = FNR(dAyanBal(Z), 60) '???JS
        End Select
    Next Z
    
'    'Formula by Jasdeep Sandhu (For the sake of comparison by critical customers)
'    dX = PksBalEtc(dPlt(2) + dAyanamsa, 270)
'
'    dAyanBal(2) = dX 'dX*2 'As per note at page 80, Phal Deepika, as Sun has no Chesta bala.
'    dAyanBal(3) = 60 - dX
'    dAyanBal(4) = dX
'    dAyanBal(5) = dX
'    dAyanBal(6) = dX
'    dAyanBal(7) = dX
'    dAyanBal(8) = 60 - dX
    '-----------------------------------------------------

    '16. VIJIT BAL or YUDH BAL. Not Calculated. Simply zeros being displayed.

    'Sripatipaddhati, Chapter 3, Saloka 16, Page 47 says
    'When two planets are in conjunction, i.e., in planetary fight - and their longitudes
    'agree even to a minute (...SADRISH KALYO...) -
    'the total strength of each should first be calculated and
    'the difference in their strength should be divided to the strength of the victorious
    'planet in the North and to be subtracted from that of the vanquished planet in the
    'South.

    'By Parasar/Brihad Jatak: That planet is overcome which is rough, discoloured
    'or south of the other. That is the conquerer whose disc is the brighter and larger
    'whether it be north or south of the other.

    'BVRaman's Bhav aur Grah Bal, Page 42 says:
    'Jin do grahon ka yudh ho, unke (1)Sathan bal, (2)digbal aur (3)kala bal ko joda. Donon ke is balon
    'ka antar kiya. Is antar ko yudh karta donon grahon ke oopri bhag ke vyas ke antar se bhag do.
    'Prapat yudh bal hai. Isko vijayi grah ke kala bal men jod dena chahiye aur prajit graha ke
    'kala bala men se ghatana chahiye. Donon dashaon men prinam graha yudh ke pashchat kala bala
    'darshata hai.
    'BIMB PRIMAN: (Disc size) : Mangal=9.4", Budh=6.6", Guru=190.4", Shukar=16.6", Shani=158.0"

    'In Gopesh Kumar Ojha's note, Phal Deepika, page 71,  there is almost same wording.
    '--------------------------------------------------------------------------

    'KAAL BAL: (TEMPORAL STRENGTH) Total of Bala No. 7 to 14 is 'Kaal Bala'
    '1.Dig Bal + 2.Nut Unnat Bal  +3.Paksha Bal +
    '4.Diva-Ratri Bal + 5.Vars-Mas-Din-Horesh Bal
    For iPlt = 2 To 8
        KalaBal(iPlt) = dDIB(iPlt) + dNutUnatBal(iPlt) + _
                       dPaksaBal(iPlt) + dDNB(iPlt) + _
                       dISB(iPlt) + dAyanBal(iPlt) + dVijayiBal(iPlt)
    Next iPlt
    '-------------------------------------------------------------------

    '17. Chesta Bal
    'When planet is at the nearest point to Earth is called Chesta Bali when
    'it exerts maximum effect on earth

    'In Parasar Text, old formula requires Sheeghroch point (the farthest point from earth)
    'Jasdeep has devised another formula abandoning this.

    
    'While calculating mean planets, longitude have been noticed as changed
    'so stored here for re-assigning as dPltDN(Z)
    
    Dim dAyanamsa1 As Double, dPlt1(10) As Double
    
    dAyanamsa1 = dAyanamsa
    For Z = 1 To 10
        dPlt1(Z) = dPlt(Z)
    Next Z
    
    Mean_Planets(dJDF)


    dAyanamsa = dAyanamsa1
    For Z = 1 To 10
        dPlt(Z) = dPlt1(Z)
    Next Z

    dCHB(2) = dAyanBal(2)    'Surya Ka Ayan Bal hi Chesta Bal Hai
    dCHB(3) = dPaksaBal(3)   'Chandrma Ka Paksha Bal hi Chesta Bal Hai

    'OUTER OR SUPERIOR PLANETS i.e. MANGAL, GURU, SHANI
    'INNER or INFERIOR PLANETS can be combust & retrograde at the same but
    'superior planets are either combust or retrograde at a time.

    For Z = 4 To 8
        If Z = 4 Or Z = 6 Or Z = 8 Then 'Mangal, Guru & Shani
            dX = (dMeanPlanet(Z) + dPlt(Z)) / 2
            dX = dX - dMeanPlanet(2)
            dX = FNR(dX, 360)
        ElseIf Z = 5 Or Z = 7 Then 'Bud & Shukar
            dX = (dMeanPlanet(2) + dPlt(Z)) / 2
            dX = FNR(dX - dMeanPlanet(Z), 360)
        End If
        dCHB(Z) = PksBalEtc(dX, 180)
        'If dCHB(Z) > 60 Then dCHB(Z) = 60 '???js
    Next Z

    '18. Naisargic Bal
    dNsrgikBal(2) = 60
    dNsrgikBal(3) = 60 * 6 / 7
    dNsrgikBal(4) = 60 * 2 / 7
    dNsrgikBal(5) = 60 * 3 / 7
    dNsrgikBal(6) = 60 * 4 / 7
    dNsrgikBal(7) = 60 * 5 / 7
    dNsrgikBal(8) = 60 / 7
    '===================================================================

    'Addition of all types of (sixfold) Balas of one planet.
    For Z = 2 To 8 '???MR to Verify inclusion of all balas
        dSadBalTot(Z) = dDrstiBalOnGr(Z) + dUchaBal(Z) + dDIB(Z) + dAyanBal(Z) _
        + dCHB(Z) + dPaksaBal(Z) + dDRB(Z) + dDNB(Z) _
        + dKPA(Z) + dYAB(Z) + dISB(Z) + dNsrgikBal(Z) _
        + dNutUnatBal(Z) + dSptVrgTotBl(Z)
    Next Z


    'dSadBalTot(iPlt) = dSadBalTot(iPlt) + dUchaBal(iPlt)  'Total of all (six) types of Balas of one planet.

    'Calculation of Sad-Balas ends here
    '===================================================================

    '19. Misc.Bala - GRAHON KA GATI-BAL

    'Planetary Mean-motion-strength (Grahon Ki Madhyam Gati Ka Bal)
    'It is used for calculating sheeghar or mand gati of grahas.
    dMadhmGati(2) = 59.13666667 'Values from Lahiri's Ephemeris
    dMadhmGati(3) = 790.5833333
    dMadhmGati(4) = 31.44166667
    dMadhmGati(5) = 245.54 '245:32.4
    dMadhmGati(6) = 4.985 '4:59.6
    dMadhmGati(7) = 96.12833333
    dMadhmGati(8) = 2.031666667
    '-----------------------------------------------------------------------

    'GATI-BALA (Planetary Motion-strength) & combustion-bala (Gati-bal aur Asta-bal)

    'Vakri Bal & Uday-Astha Bal
    'Quote from Parasar in Sripatipaddhati, Chapter 3, Saloka 16, Page 47,  says:
    'Gati Bal : Vakra Gati=60, (retrograde motion of planet)
    'Riju Gati: Anuvakra Gati or Margi (direction motion).
    
    'Vikal Gati=15 Virupas : quote says, whose light is overpowered by Sun and which is Vikala
    '  or stationery.  When direct to retrograde or retrograde to direct, planet is stationery.
    '  Astha is something else. ???JHANJHAT
    
    'Mand Gati: When the planet has INCREASING direct motion less than the mean motion
    'Mandtar Gati: When the planet has DECREASING direct motion less than the mean motion
    'Seeghar Gati=45 Virupas: When the planet has DECREASING direct motion less than the mean motion
    'Seeghartar Gati=30 Virupas: When the planet has INCREASING direct motion less than the mean motion
    '"stationery" state of a planet is missing
    '--------------------------------------------------------------------------

    'Gati of 8 planets. If Gati<Average, it is Mand(7.5). Gati>Average is Shighar(45)
    'If Gati=Average is normal(should be 30). If Gati=0, bala should be 0.
    'Mandtar and Sheeghartar is not defined. Imagination not adopted.
    For Z = 2 To 8
        'Mand-Gati Bal
        '(If daily motion of Planet < Mean daily motion then planet is moving slow)
        If dGati(Z) < dMadhmGati(Z) Then
            dGatiBal(Z) = 7.5 'or 15 Virupas for direct Mandgati, 7.5 for retrograde Mandgati.
        'Shighar Bal
        ElseIf dGati(Z) > dMadhmGati(Z) Then
            dGatiBal(Z) = 60 * 0.75 '45
        'Normal (If GrahGati is equal to Madhyam Gati)
        ElseIf dGati(Z) > dMadhmGati(Z) Then
            dGatiBal(Z) = 60 * 0.5  '30
        ElseIf dGati(Z) = 0 Then
            'Stambhan or Stationery'???MR
            dGatiBal(Z) = 0
        End If
    Next Z
    '--------------------------------------------------------------------------
    
    For Z = 2 To 8
        If Z <> 2 And Z <> 3 Then 'As Sun & Mon are never Retrograde
            If iVM(Z) = 1 Then
                dVakriBal(Z) = 60
            Else
                dVakriBal(Z) = 60 * 0.5 '30
            End If
        End If
    Next Z
    '--------------------------------------------------------------------------
            
    'Vikala Gati Bala (Uday-Astha), see note in Gati bala
    For Z = 4 To 8
        If iUA(Z) = 1 Then
            dVikalBal(Z) = 60 * 0.25 '15 Virupas 'Quote from Parasar given in Sripatipaddhati, Page 49
        Else
            dVikalBal(Z) = 60
        End If
    '--------------------------------------------------------------------------
        
    'Smagam Bal i.e. Deep-Conjunction of a planet with Moon
        If Z <> 3 Then
            If dPlt(Z) > dPlt(3) Then
                dX = dPlt(Z) - dPlt(3)
            Else
                dX = dPlt(3) - dPlt(Z)
            End If
    
            If dX < 0.25 Then
                dSmagamBal(Z) = 60 * 0.5 '30 Virupas 'Quote from Parasar given in Sripatipaddhati,  Page 49
            Else
                dSmagamBal(Z) = 0
            End If
        End If
    Next Z
    '--------------------------------------------------------------------------
    
    '20. Misc.Bala - Calculation of Ucha Rashmi
    ' Full-precision Double; round only at print. Do not route through FNQ/FNTGR.
    dX = 0: dY = 0
    For Z = 2 To 8
        dX = FNR(dPlt(Z) - iNeechAns(Z), 360)
        If dX > 180 Then dX = 360 - dX
        Dim uchSign = Math.Floor(dX / 30.0R)
        Dim uchDegInSign = dX - uchSign * 30.0R
        dUchRsmi(Z) = (uchSign + 2.0R) + (uchDegInSign * 2.0R) / 60.0R
    Next Z
    '---------------------------------------------------------------------

    '21. Misc.Bala - Chesta Kendra Sadhan
    '(as per Parasari Page 608, Salok 29)
    'Chesta Bal as per Parasari system
    'dShighroch(4) = 109.6625 : dShighroch(5) = 149.7866667
    'dShighroch(6) = 109.6625 : dShighroch(7) = 197.3338889
    'dShighroch(8) = 109.6625
    '------------------------

    'Suggested by Jasdeep
    'Perihelion of planets contained in Lahiri's Ephemeris 1997 as on 0 Jan 1997 (GMT)
    'Rate of change is negligible, so can be used for +-50 years safely
    'dShighroch(2) = 259.0738889 '8:19:4:26
    'dShighroch(3) = 297.4961111 '9:27:29:46
    'dShighroch(4) = 312.2227778 '10:12:13:22
    'dShighroch(5) = 53.59694444 '1:23:35:49
    'dShighroch(6) = 351.5377778 '11:21:32:16
    'dShighroch(7) = 107.8513889 '3:17:51:5
    'dShighroch(8) = 65.60694444 '2:5:36:25

    'The farthest point of Moon from Earth is called Perigee
    'and farthest point of other planets from the Sun is called Perihelion
    '------------------------

    'Shaktidhar Sharma, in Martand Panchang 2006-07, page 284 gives
    'tables. Sheegroch calculated as per these tables does not tally
    'with that of Raman or Lahiri or Parasari. I did not program using these values.
    '------------------------

    'Above figures are variable & needs to be corrected for given dJD
    'Bangalore Venkat Raman's book 'Grah aur Bhav Bal' has given Tables
    'for finding Shighroch of Budh and Shukar.
    'Shighroch of Superior planets i.e. Mangal, Guru & Saturn are
    'to be used as Mean Sun. I have coded his table & formula in
    'program named 'Sheeghroch'
    '------------------------

    For Z = 2 To 8
        'Method for Sun and Mon
        If Z = 2 Or Z = 3 Then
            dX = (dMeanPlanet(Z) - dPlt(Z)) / 2 + dAyanamsa + 90
            dChstaKndr(Z) = FNR(360 - dX, 360)
        Else
            'Other 5 planets (Tara Grahas)
            dX = FNR(dMeanPlanet(Z) - dPlt(Z), 360) / 2 + dMeanPlanet(Z)
            dChstaKndr(Z) = FNR(dX - dShighroch(Z), 360) 'Based on BVRaman's Book Bhav aur Grah Bala
            'dChstaKndr(Z) = FNR(dX - dPerihelion(Z), 360) 'Based on values developed by our Kepler Program
        End If

        'Chesta Bal Sadhan (As per Parasari=ChstaBlPr)
        dChstaBlPr(Z) = dChstaKndr(Z) / 3
    Next Z
    '---------------------------------------------------------------------

    '22. Misc.Bala - Chesta Rashmi Sadhan
    ' Full-precision Double from Chesta Kendra; no FNQ truncation.
    dY = 0
    For Z = 2 To 8
        dX = FNR(dPlt(Z) - dChstaKndr(Z), 360)
        If dX > 180 Then dX = 360 - dX
        Dim chSign = Math.Floor(dX / 30.0R)
        Dim chDegInSign = dX - chSign * 30.0R
        dChstaRsmi(Z) = (chSign + 2.0R) + (chDegInSign * 2.0R) / 60.0R
    Next Z
    '---------------------------------------------------------------------

    '23. Misc.Bala - Shubh-Ashbuha Rashmi Sadhan
    For Z = 2 To 8
        dS_Rsmi(Z) = (dUchRsmi(Z) + dChstaRsmi(Z)) / 2
        dA_Rsmi(Z) = 480 - dS_Rsmi(Z) '8 Anshas (-) above result
    Next Z
    '---------------------------------------------------------------------

    '24. Misc.Bala - Ishta-Kasta Sadhan (As per Parasari & as per Raman's book 'Grah aur Bhav Bal', page 69)
    
    GoTo BVRamanzIstaKsta
    'As per Parasari
    For Z = 2 To 8
        'Grahon ke Uchh rashmi aur chesta rashmi men se 1-1 ansh ghataya
        'fir 10 se guna kiya. Dono ka yog kiya. Adha kiya. Ishat aaya. Isko 60 men se ghataya to kasht aya.

        dX = (dUchRsmi(Z) - 60) * 10
        dY = (dChstaRsmi(Z) - 60) * 10

        dIstKst_I(Z) = ((dX + dY) / 2)
        dIstKst_K(Z) = 60 - dIstKst_I(Z)
    Next Z
BVRamanzIstaKsta:
    '---------------------------------------------------------------------

    'As per Raman's book 'Grah aur Bhav Bal', page 69
    For Z = 2 To 8
        dIstKst_I(Z) = Math.Sqrt(dUchaBal(Z) * dCHB(Z))
        dIstKst_K(Z) = Math.Sqrt((60 - dUchaBal(Z)) * (60 - dCHB(Z)))
    Next Z
'===================================================================

    '25. BHAVA-BALA Sadhan (Strength of Houses)
    'Bhava Bal comprises of 3 types of Balas i.e.
    '1.Grahon Ka Sapta-Vargi Bal (already calculated as dSptVrgTotBl(2-8)),
    '2.Bhava-Dig Bal and Bhava-Drig Bal
    '3.Disha Bal of Bhavas or Dik Bal or Dig Bal (Directional strength of houses)
    '            i.e. dBhavSpasta(2),dBhavSpasta(4)& so on, are Bhava Madhya Bindus.

    '25(a) DISHA BAL of Bhavas
    Dim dBM1 As Double, dBM4 As Double, dBM7 As Double, dBM10 As Double

    dBM1 = dPlt(1) '1st Bhava Spasta or 1st Bhava Madhya
    dBM4 = FNR(dPlt(11) + 180, 360) '4th house Spasta
    dBM7 = FNR(dPlt(1) + 180, 360) '7th Bhava Spasta
    dBM10 = dPlt(11) '10th Bhava Spasta

    '@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@
    'For Z = 1 To 12 : Txt = Txt & CStr(Z) & " " & FNQ(dBhavSpasta(Z * 2)) & vbCrLf : Next Z
    'MsgBox(Txt)
    For Z = 1 To 12
        'Is House, in question, occupied by (Chatuspad Rasi)
        'i.e. Mesh-Vrish(0-60), Simha(120-150),
        'Dhan-2nd half(from 255) & Makar-1st half(upto 285)
        If (dBhavSpasta(Z * 2) <= 60) Or _
           (dBhavSpasta(Z * 2) > 120 And dBhavSpasta(Z * 2) <= 150) Or _
           (dBhavSpasta(Z * 2) > 255 And dBhavSpasta(Z * 2) <= 285) Then

            'BhavSpasta in question (-) 4th BhavSpasta
            'If above rasies fall in 7th house, Disha-bhava-bala will be zero (as 7th-7th=0)
            'And so on for 1st, 4th, 10th houses.
            dX = FNR(dBhavSpasta(Z * 2) - dBM4, 360)
            '---------------------------------------------------

            'Is House occupied by (Nar Rasis)
            'i.e. Mithun(60-90), Kanya-Tula(150-210),
            'Dhan-1st half(240-255), Kumbha(300-330)
        ElseIf _
        (dBhavSpasta(Z * 2) > 60 And dBhavSpasta(Z * 2) <= 90) Or _
           (dBhavSpasta(Z * 2) > 150 And dBhavSpasta(Z * 2) <= 210) Or _
           (dBhavSpasta(Z * 2) > 240 And dBhavSpasta(Z * 2) <= 255) Or _
           (dBhavSpasta(Z * 2) > 300 And dBhavSpasta(Z * 2) <= 330) Then

            'BhavSpasta (-) 7th BhavSpasta
            dX = FNR(dBhavSpasta(Z * 2) - dBM7, 360)
            '---------------------------------------------------

            'If house occupied by Keet Rasi (Vrischik 210-240)
        ElseIf (dBhavSpasta(Z * 2) > 210 And dBhavSpasta(Z * 2) <= 240) Then
            'BhavSpasta (-) 1st BhavSpasta
            dX = FNR(dBhavSpasta(Z * 2) - dBM1, 360)
            '---------------------------------------------------

            'If Jalchar Rasi i.e. Karak(90-120),
            'Makar-2nd half(285-300), Meen(330-360)
        ElseIf (dBhavSpasta(Z * 2) > 90 And dBhavSpasta(Z * 2) <= 120) Or _
               (dBhavSpasta(Z * 2) > 285 And dBhavSpasta(Z * 2) <= 300) Or _
               (dBhavSpasta(Z * 2) > 330 And dBhavSpasta(Z * 2) <= 360) Then

            'BhavSpasta (-) 10th BhavSpasta
            dX = FNR(dBhavSpasta(Z * 2) - dBM10, 360)
            '---------------------------------------------------
        End If

        'Answer should be within 180 (difference of Bhava-Madhya from 7th house)
        If dX > 180 Then dX = 360 - dX
        dDishaBhavBal(Z) = dX / 3

    Next Z
    '@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@
    '---------------------------------------------------------------------

    'BHAVESH BAL
    '25(b) House-strength of Lords of Houses No.1 to 12
    'which is already calculated in Graha's Sad-Bal-Sadhan.

    iRasi(1) = FNTGR(dPltS(1)) + 1

    'LORDSHIPs of RASIs
    'iRL(8)=4  means that lord of 8th rasi (Vrischik) is 4th planet (Mangal)
    iRL(1) = 4: iRL(2) = 7: iRL(3) = 5: iRL(4) = 3: iRL(5) = 2: iRL(6) = 5
    iRL(7) = 7: iRL(8) = 4: iRL(9) = 6: iRL(10) = 8: iRL(11) = 8: iRL(12) = 6
    iRL(13) = 4: iRL(14) = 7: iRL(15) = 5: iRL(16) = 3: iRL(17) = 2: iRL(18) = 5
    iRL(19) = 7: iRL(20) = 4: iRL(21) = 6: iRL(22) = 8: iRL(23) = 8: iRL(24) = 6

    'LORDSHIPs OF 12 HOUSEs
    'iHL(2)=6 means that lord of 2nd house is 6th planet (Guru)
    For Z = 1 To 12
        iHL(Z) = iRL(iRasi(1) + Z - 1) 'msgbox "LORD OF HOUSE NO.";Z;" IS PLANET NO. =";iHL(Z):STOP
        dBhves_Bl(Z) = dSptVrgTotBl(iHL(Z))
    Next Z
    '---------------------------------------------------------------------

    '25(c) Dristi Bal of Bhavas
    BhavDristi_Bal
    '---------------------------------------------------------------------

    '25(d) Bhava-Bala for Day, Night or Sandhi kaal birth
    'B. Parasar-Hora, Grah-Bala, Saloka-35, Page-591 New book
    '   Din men janam ho to Shirsodaya Rasi (3,5,6,7,8,11) ke bhav bali hote hain,
    '   Sandhya samay men Ubhyodaya Rasi (12) balwan aur
    '   ratri men Mesh,Vrish,Karka,Makra aur Dhanu balwan hote hain.

    'Midnoon, Midnight, Sunrise/Sunset are central points of maximum bala
    'if birth on those moments for respective rasi, bala is 100% otherwise diminishing upto 0%
    'Below given 'dX' is ratio of Ghatipal for 0-100%

    '---------------------------------------------------------------------
    'Grah_In_Bhav_Bal()
    'TESTING
    'dBirthIstKalGp = 12 '??? Put comment after test

    Dim HsDyNgtSndBal(12) As Double, dDMx As Double, dRMx As Double
    Dim iHsNum As Integer
    Dim sDayNgtSdy As String
    '25(d) Bhava-Bala for Day, Night or Sandhi kaal birth

    'If FNR((dPlt(2) - dPlt(1)), 360) < 180 Then NGT = 1 'Formula to find day or night birth
    dDMx = (dDinmanHm * 2.5)
    dRMx = (dRatriManHm * 2.5)

    'If (dBirthIstKalGp < 3) Or (dBirthIstKalGp > 58) Then
    If dBirthIstKalGp > 58 Then 'Pratah Sandhya begins from 2 ghaties before Sunrise upto Sunrise time.
        sDayNgtSdy = "Sandhya"
        dX = Math.Abs(dBirthIstKalGp - 59)
        dX = 60 - (dX * 60) 'Brackets not required, but for understanding & clarity
        'iX = 0
        'If IK=59 then bal=100%, if IK=58 or IK=60 then bal=0%.
        'In case of birth within 2 ghaties before sunrise
    ElseIf dBirthIstKalGp > dDMx And dBirthIstKalGp < (dDMx + 2) Then
        'Sayam Sandhya begins from Sunset and lasts upto 2 ghaties after sunset
        sDayNgtSdy = "Sandhya"
        dX = Math.Abs(dBirthIstKalGp - (dDMx + 1)) '100% bal is at point which is 1 ghati after sunset
        dX = 60 - (dX * 60)
        'iX = 0
    ElseIf dBirthIstKalGp > (dDMx + 2) And dBirthIstKalGp <= 58 Then
        '(If birth during night (not counted both sandhya kalas)
        sDayNgtSdy = "Night"
        dY = dDMx + dRMx / 2 'ArdhRatri's IK. It is around 45 ghaties
        dX = Math.Abs(dBirthIstKalGp - dY) / ((dRMx - 4) / 2) '100% bal at midnight
        dX = 60 - (dX * 60)
        'iX = 0
        'If IK=Midnight ghaties(dY) then bal=100%, if IK at start of night then bal=0%
        'Say, birth at 45GP, dDMx=30, ArdhRatri=45 then IK45-30DM/15Ratri30/2=1 i.e. 100%
    Else
        sDayNgtSdy = "Day"
        'Distance measured from Midnoon upto BirthIshtKal, on either side.
        dY = dDMx / 2
        dX = Math.Abs(dBirthIstKalGp - dY) / dY '100% bal at midnight
        dX = 60 - (dX * 60)
    End If

    HsDyNgtSndBal(0) = 60 'dX * 60 'Result put in zero index of 1-12 houses
    'I could not calculate this fraction dX, so I gave 60 marks to Day, Night or Sandhya birth

    For Hs24 = 1 To 23 Step 2
        iHsNum = FNTGR(Hs24 / 2) + 1

        iX = FNTGR(FNQ(dBhavSpasta(Hs24)) + 1)

        'Birth during day and Bhava occupied by Shirsodaya Rashi
        If sDayNgtSdy = "Day" And _
          (iX = 3 Or iX = 5 Or iX = 6 Or iX = 7 Or iX = 8 Or iX = 11) Then
            HsDyNgtSndBal(iHsNum) = HsDyNgtSndBal(0) '60 - dX * 60
        ElseIf sDayNgtSdy = "Sandhya" And iX = 12 Then
            HsDyNgtSndBal(iHsNum) = HsDyNgtSndBal(0) '60 - dX * 60
        ElseIf sDayNgtSdy = "Night" And _
          (iX = 1 Or iX = 2 Or iX = 4 Or iX = 10 Or iX = 9) Then
            HsDyNgtSndBal(iHsNum) = HsDyNgtSndBal(0) '60 - dX * 60
        End If
    Next Hs24
    '--------------------------------------------------------

    Dim dMaMeJpStBalInHs(12) As Double
    'B.Parasar Hora, Grah Bala, Saloka 34, Page591 New book
    'Jis Bhav men Guru aur Budh hoven, us bhav bal men ek jod dena,
    'yadi Shani Mangal (SURAJ) yut hon to ek roop ghatane se bhav bal hota hai.
    'Also see Page 55 of SripatiPaddti
    For Hs = 1 To 12
        For Z = 2 To 8
            If iHsOfPlt(Z) = Hs Then
                Select Case Z
                    Case 2
                        dMaMeJpStBalInHs(Hs) = dMaMeJpStBalInHs(Hs) - 60
                    Case 4
                        dMaMeJpStBalInHs(Hs) = dMaMeJpStBalInHs(Hs) - 60
                    Case 5
                        dMaMeJpStBalInHs(Hs) = dMaMeJpStBalInHs(Hs) + 60
                    Case 6
                        dMaMeJpStBalInHs(Hs) = dMaMeJpStBalInHs(Hs) + 60
                    Case 8
                        dMaMeJpStBalInHs(Hs) = dMaMeJpStBalInHs(Hs) - 60
                End Select

            End If
        Next Z
    Next Hs
    '--------------------------------------------------------

    'Total Bhava-Bala
    For Hs = 1 To 12
        dBhv_Bl_Tot(Hs) = dSadBalTot(iHL(Hs)) + _
                         dDishaBhavBal(Hs) + _
                         dDrstiBhavBal(Hs) + _
                         HsDyNgtSndBal(Hs) + _
                         dMaMeJpStBalInHs(Hs)
    Next Hs
    '--------------------------------------------------------
    'Calculation of BHAVA-BALA ends here

    Printing_GrahBalasEtc

End Sub


    ' VB6: Printing_GrahBalasEtc
Private Sub Printing_GrahBalasEtc()
    'Display of Grah Bal begins from here
    
    Dim i7Vrg As Integer, iBal As Integer, iHsBal As Integer
    Dim sDesc  As String, sLine2 As String, sLine3 As String
    
    iLM = 10
    iDescM = 15
    iSp = 3 'To leave space between columns
    iSp1 = 10
    iLnl = 82
    '--------------------------------------------------------
    
    PrintTopMargin6Rows
    PrintTxtCentered50("VARIOUS BALA-RELATED FEATURES OF GRAHAS")
    '---------------------------------------------------------------------
    
    'DRISHTI BALA
    Print_Title_and_Line_of_7plts("DRIGA BALA OF GRAHAS")
    
    '@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@
    For iRow = 2 To 11
        sLine = "": sDesc = ""
        sDesc = Left(Choose(iRow, "", "Surya", "Chandra", "Mangla", "Budha", "Guru", _
                          "Shukra", "Shani", "Dristi Pind", "Bala (Parasar)", "Bala (Others)") & Space(iDescM), iDescM)
            
            '~~~~~~~~~~~~~~~
            Select Case iRow
                Case 2 To 8: For iPlt = 2 To 8: sLine = sLine & Space(iSp) & Kla(dDrsti(iPlt, iRow)): Next iPlt
                Case 9
                    tt(Space(iLM) & StrDup(iLnl, "-")) 'tt(Space(iLM) & StrDup(iLnl, "-"))
                    For iPlt = 2 To 8: sLine = sLine & Space(iSp) & Kla(dDrstiBalOnGr(iPlt)): Next iPlt 'Dristi Pind
                Case 10: For iPlt = 2 To 8: sLine = sLine & Space(iSp) & Kla(dDrstiBalOnGr(iPlt) / 4): Next iPlt 'Bala as per Parasar
                    '(One-fourth of all the 7 planets i.e. (Dristi pind)/4 is Driga-Bala)
                Case 11
                    'One-fourth of all planets except Mercury and Jupiter
                    For iPlt = 2 To 8
                        If iPlt = 6 Or iPlt = 7 Then
                            sLine = sLine & Space(iSp) & Kla(dDrstiBalOnGr(iPlt))
                        Else
                            sLine = sLine & Space(iSp) & Kla(dDrstiBalOnGr(iPlt) / 4)
                        End If
                    Next iPlt 'Bala as per others
            End Select
            '~~~~~~~~~~~~~~~
        
         tt(Space(iLM) & sDesc & Mid(sLine, 4)) 'Extra 3(iSp) spaces are prefixed, so require trimming
        '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    Next iRow
    '@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@
    
    tt(Space(iLM) & StrDup(iLnl, "-"))
    '--------------------------------------------------------
    
    'SAPAT VARGI BAL
    Print_Title_and_Line_of_7plts("SAPTA VARGA BAL OF GRAHAS (in Vimshopaka or Viswas)")
    
    '@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@
    For i7Vrg = 1 To 11
        '7 Vargas tobe selected out of 13-Vargas which are Rashi to Trisamsa. xChaturthamsa given below means not utilized, just for understanding purpose.
        If i7Vrg = 4 Or i7Vrg = 7 Then GoTo ReadNext7Varg
    
        sLine = "": sDesc = ""
        sDesc = Left(Choose(i7Vrg, "Rasi", "Hora", "Dreskana", "xChaturthamsa", "Saptamsa", "Navamsa", "xDasmamsa", "Dwadsamsa", "Trisamsa", "Bal Yog", "Vimshopak Bala") & Space(iDescM), iDescM)
            
            '~~~~~~~~~~~~~~~
            Select Case i7Vrg
                Case 1 To 9: For iPlt = 2 To 8: sLine = sLine & Space(iSp) & Kla(dSptVgBl(i7Vrg, iPlt)): Next iPlt
                Case 10
                    tt(Space(iLM) & StrDup(iLnl, "-"))
                    For iPlt = 2 To 8: sLine = sLine & Space(iSp) & Kla(dSptVrgTotBl(iPlt)): Next iPlt
                Case 11
                    For iPlt = 2 To 8: sLine = sLine & Space(iSp) & Kla(dSptVrgTotBl(iPlt) / 60 * 20): Next iPlt
            End Select
            '~~~~~~~~~~~~~~~
        
        'Print #1, Tab(iSp1); sDesc & Mid(sLine, 4) 'Extra 3(iSp) spaces are prefixed, so require trimming
        tt(Space(iLM) & sDesc & Mid(sLine, 4)) 'Extra 3(iSp) spaces are prefixed, so require trimming
        '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
            
ReadNext7Varg:
    Next i7Vrg
    '@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@
    
    tt(Space(iLM) & StrDup(iLnl, "-"))
    '---------------------------------------------------------------------
    
    'Miscellaneous Balas etc
    Print_Title_and_Line_of_7plts("DETAIL & OTHER FEATURES OF GRAHA BALA")
    
    '@@@@@@@@@@@@@@@@@@@@@@@@@
    For iRow = 1 To 11
        sLine = "": sDesc = ""
    
        sDesc = Left(Choose(iRow, "Abda Bala", "Masa Bala", "Vara Bala", "Hora Bala", "Ucha Rashmi", _
                          "Chesta Kender", "Chesta Rasmi", "Gati Bala", "Gati(Vkr)Bal", "Vikal(Ast)Bal", "Smagam Bala") & Space(iDescM), iDescM)
            Select Case iRow
                Case 1: For iPlt = 2 To 8: sLine = sLine & Space(iSp) & Kla(dISB_V(iPlt)): Next iPlt
                Case 2: For iPlt = 2 To 8: sLine = sLine & Space(iSp) & Kla(dISB_M(iPlt)): Next iPlt
                Case 3: For iPlt = 2 To 8: sLine = sLine & Space(iSp) & Kla(dISB_D(iPlt)): Next iPlt
                Case 4: For iPlt = 2 To 8: sLine = sLine & Space(iSp) & Kla(dISB_H(iPlt)): Next iPlt
                Case 5: For iPlt = 2 To 8: sLine = sLine & Space(iSp) & Kla(dUchRsmi(iPlt)): Next iPlt
                Case 6: For iPlt = 2 To 8: sLine = sLine & Space(iSp) & Kla(dChstaKndr(iPlt)): Next iPlt
                Case 7: For iPlt = 2 To 8: sLine = sLine & Space(iSp) & Kla(dChstaRsmi(iPlt)): Next iPlt
                Case 8: For iPlt = 2 To 8: sLine = sLine & Space(iSp) & Kla(dGatiBal(iPlt)): Next iPlt
                Case 9: For iPlt = 2 To 8: sLine = sLine & Space(iSp) & Kla(dVakriBal(iPlt)): Next iPlt
                Case 10: For iPlt = 2 To 8: sLine = sLine & Space(iSp) & Kla(dVikalBal(iPlt)): Next iPlt
                Case 11: For iPlt = 2 To 8: sLine = sLine & Space(iSp) & Kla(dSmagamBal(iPlt)): Next iPlt
            End Select
        
        tt(Space(iLM) & sDesc & Mid(sLine, 4)) 'Extra 3(iSp) spaces are prefixed, so require trimming
    Next iRow
    '@@@@@@@@@@@@@@@@@@@@@@@@@@
        
    tt(Space(iLM) & StrDup(iLnl, "-"))
    
        tt(Space(iLM) & "NOTE:-Bala of Vakra Graha is 60 Virupas & Margi's 30.")
        tt(Space(iLM) & "Gati Bala of Stambha(stationery)'s 0, Mand 7.5 & Sheeghar 45.")
        tt(Space(iLM) & "Mandtar & Sheeghartar Gaties having negligible change are not taken into account.")
        Print_NewPage
    '========================================================================
    
    'SHADA-BALA OF GRAHAS - PRINTING ON SCREEN
        'Surya ko yadi 6.5 Roop bal prapat hon to bali kahlata hai
        'Chander=6 , Mangal=5 , Budh=7 , Guru=6.5 , Shukar=5.5 , Shani=5
        '(PhalDeepika, Page98). Also see standards for detailed balas there.
    
    PrintTopMargin6Rows
    Print_Title_and_Line_of_7plts("SHADA-BALA OF GRAHAS")
    
    '@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@
    For iBal = 1 To 17
        
        sLine = "": sDesc = ""
        'Indenting done by prefixing variable extra spaces
        sDesc = Left(Choose(iBal, "  UCHCHA", "  SAPTVARGA", "  OJAYUGMA", "  KENDRA", "  DREKKANA", "1.STHANA", "2.DIG", _
           "  NATONNATA", "  PAKSHA", "  DIVA3BHAGA", "  ISHA", "  AYANA", "  VIJAYEE", "3.KALA", "4.CHESTA", "5.NAISARGA", _
           "6.DRISTI") & Space(iDescM), iDescM)
            
            Select Case iBal
                Case 1: For iPlt = 2 To 8: sLine = sLine & Space(iSp) & Kla(dUchaBal(iPlt)): Next iPlt '(i) Uchha Bal
                Case 2: For iPlt = 2 To 8: sLine = sLine & Space(iSp) & Kla(dSptVrgBal(iPlt)): Next iPlt '(ii) Sapat Vargi Bal
                Case 3: For iPlt = 2 To 8: sLine = sLine & Space(iSp) & Kla(dYAB(iPlt)): Next iPlt '(iii) Yugam Ayugam Bal
                Case 4: For iPlt = 2 To 8: sLine = sLine & Space(iSp) & Kla(dKPA(iPlt)): Next iPlt '(iv) Kender Panfar Adi Bal
                Case 5: For iPlt = 2 To 8: sLine = sLine & Space(iSp) & Kla(dDRB(iPlt)): Next iPlt '(v) Dreskana Bal
                Case 6: For iPlt = 2 To 8: sLine = sLine & Space(iSp) & Kla(dSthanBal(iPlt)): Next iPlt '1. STHANA BALA (Total of above 5 balas i.e. Uchcha+7Vargi+Yugmayugm+Kendradi+Dreskana
                Case 7: For iPlt = 2 To 8: sLine = sLine & Space(iSp) & Kla(dDIB(iPlt)): Next iPlt '2. DIG BALA (or Disha Bala, Directional strength of planets)
                Case 8: For iPlt = 2 To 8: sLine = sLine & Space(iSp) & Kla(dNutUnatBal(iPlt)): Next iPlt '(i) Nut Unnat Bal
                Case 9: For iPlt = 2 To 8: sLine = sLine & Space(iSp) & Kla(dPaksaBal(iPlt)): Next iPlt '(ii) Paksha Bal
                Case 10: For iPlt = 2 To 8: sLine = sLine & Space(iSp) & Kla(dDNB(iPlt)): Next iPlt '(iii) Diva-Ratri (Tri-Bhag) Bala
                Case 11: For iPlt = 2 To 8: sLine = sLine & Space(iSp) & Kla(dISB(iPlt)): Next iPlt '(iv) Isha Bal
                Case 12: For iPlt = 2 To 8: sLine = sLine & Space(iSp) & Kla(dAyanBal(iPlt)): Next iPlt '(v) Ayana Bala
                Case 13: For iPlt = 2 To 8: sLine = sLine & Space(iSp) & Kla(dVijayiBal(iPlt)): Next iPlt '(vi) Vijayi Bal or Yudh Bal
                Case 14: For iPlt = 2 To 8: sLine = sLine & Space(iSp) & Kla(KalaBal(iPlt)): Next iPlt '3. KALA BALA (Total of above 6 balas)
                Case 15: For iPlt = 2 To 8: sLine = sLine & Space(iSp) & Kla(dCHB(iPlt)): Next iPlt '4. CHESTA BALA
                Case 16: For iPlt = 2 To 8: sLine = sLine & Space(iSp) & Kla(dNsrgikBal(iPlt)): Next iPlt '5. NAISARGIK BALA
                Case 17: For iPlt = 2 To 8: sLine = sLine & Space(iSp) & Kla(dDrstiBalOnGr(iPlt)): Next iPlt '6. DRISTI BALA. Following the principle of Parasar, one-fourth of total bala has not been taken for any dristi.
            End Select
        
        tt(Space(iLM) & sDesc & Mid(sLine, 4)) 'Extra 3(iSp) spaces are prefixed, so require trimming
        tt("")
    
    Next iBal
    '@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@
    
        tt(Space(iLM) & StrDup(iLnl, "-"))
        
        sLine = "": sLine1 = "": sLine2 = "": sLine3 = ""
        
        '@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@
        For iPlt = 2 To 8
            'Shadbala Pinda (in Shasthyamsa)
            sLine = sLine & Space(iSp) & Kla(dSadBalTot(iPlt))
            
            'Make Roop from Shasthyamsa
            dX = dSadBalTot(iPlt) / 60
            sLine1 = sLine1 & Space(iSp) & Kla(dX)
            
            'Norm as per Mantreswar's PhalDeepika, 4/22-23, Page-98
            dY = CDbl(Choose(iPlt - 1, 6.5, 6, 5, 7, 6.5, 5.5, 5))
            sLine2 = sLine2 & Space(iSp) & Kla(dY)
            
            'Percentage of strength: Shadbala Rupa / Min.Reqd.Rupa * 100
            Dim pct = If(dY > 0.0R, (dX / dY) * 100.0R, 0.0R)
            sLine3 = sLine3 & Space(iSp) & Kla(pct)
        Next iPlt
        '@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@
    
        tt(Space(iLM - 1) & "ShadbalaPinda" & sLine): tt("")
        tt(Space(iLM - 1) & "Shadbala Rupa" & sLine1): tt("")
        tt(Space(iLM - 1) & "Min.Reqd.Rupa" & sLine2):  tt("")
        tt(Space(iLM - 1) & "%age Obtained" & sLine3)
        tt(Space(iLM) & StrDup(iLnl, "-"))
'        tt(Space(iLM) & StrDup(iLnl, "-"))
        
        Print_NewPage
    '======================================================================
    
    'PRINTING OF STRENGTH OF HOUSES (BHAVA BALA) begins
    
    'tt("")
    'tt("")
    PrintTopMargin6Rows
    Print_Title_and_Line_of_7plts("BHAVA DRIGA BALA (ASPECT STRENGTH ON HOUSES)")
    
    sLine = ""
    '@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@
    For iHs = 1 To 12
        sLine = ""
        sDesc = Left(Choose(iHs, "1st House", "2nd House", "3rd House", "4th House", "5th House", "6th House", "7th House", "8th House", "9th House", "10th House", "11th House", "12th House") & Space(12), 12)
        
        For iPlt = 2 To 8
            sLine = sLine & Space(iSp) & Kla(dHsDrBlHsGr(iHs, iPlt))
            dHsDrBlHsGrTot(iHs) = dHsDrBlHsGrTot(iHs) + dHsDrBlHsGr(iHs, iPlt)
        Next iPlt
       
        tt(Space(iLM) & sDesc & sLine)
    Next iHs
    '@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@
    
    tt(Space(iLM) & StrDup(iLnl, "-"))
    '-----------------------------------------------------------------
    
    'FINAL BHAVA BALA
    'Printing of 12 houses was out of borders of paper,
    'so, font size has been reduced 9instead of 10 which has again been set as default i.e. 10 at the end of House Printing
    'iSp1 = 12
    PrintTxtCentered50("TOTAL BHAVA BALA")
    sLine = ""
        
    tt(Space(iLM) & StrDup(iLnl, "-"))
    
    For Z = 1 To 12: sLine = sLine & Ql(Trim(CStr((Z))), 7): Next Z
    
    tt(Space(iLM) & sLine)
    tt(Space(iLM) & StrDup(iLnl, "-"))
    
    '@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@
    For iHsBal = 1 To 5
        sLine = ""
        sDesc = Left(Choose(iHsBal, "Bhavesh Bal", "Disha Bal", "Dristi Bal", "Diva-Ratri-Sandhya Bal", "Vishesh Bal") & Space(23), 23)
        Select Case iHsBal
            Case 1: For Z = 1 To 12: sLine = sLine & Kla(dBhves_Bl(Z)): Next Z
            Case 2: For Z = 1 To 12: sLine = sLine & Kla(dDishaBhavBal(Z)): Next Z
            Case 3: For Z = 1 To 12: sLine = sLine & Kla(dDrstiBhavBal(Z)): Next Z
            Case 4: For Z = 1 To 12: sLine = sLine & Kla(HsDyNgtSndBal(Z)): Next Z
            Case 5: For Z = 1 To 12: sLine = sLine & Kla(dMaMeJpStBalInHs(Z)): Next Z
        End Select
        '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
        
        tt(Space(iLM) & sDesc)
        tt(Space(iLM) & Mid(sLine, 2))
        '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    Next iHsBal
    '@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@
    
    sLine = ""
        
        tt(Space(iLM) & StrDup(iLnl, "-"))
            For Z = 1 To 12: sLine = sLine & Kla(dBhv_Bl_Tot(Z)): Next Z
            'Print #1, Tab(iSp1); "Total:" & sLine
            tt(Space(iLM - 1) & sLine)
            tt(Space(iLM) & StrDup(iLnl, "-"))
    'Bhav Bal ends here
    'Hard copy/ Page ends here
    '---------------------------------------------------
    
    'Default values
    iLM = 10
    iDescM = 15 'Default value is 12
    iSp = 10
    iLnl = 82
    
    'SHUBH-ASHUBHA RASHMI
    'tt("")
    tt("")
    Print_Title_and_Line_of_7plts("SHUBH-ASHUBHA RASHMI SADHAN")
    sLine = "": sLine1 = ""
    
    For iCol = 2 To 8
        sLine = sLine & Ql(Kla(dS_Rsmi(iCol)), iSp)
        sLine1 = sLine1 & Ql(Kla(dA_Rsmi(iCol)), iSp)
    Next iCol

    tt(Space(iLM) & Ql("Shubh", iDescM) & sLine)
    tt(Space(iLM) & Ql("Ashubh", iDescM) & sLine1)
    
    tt(Space(iLM) & StrDup(iLnl, "-"))
    'Print #1, "Total   ";: For Z = 1 To 7: Print #1, Tab(Z * 7); Kala(Bhv_Bl_Tot(Z));: Next Z: Print #1,
    'tt(StrDup(80, "-"))
    '---------------------------------------------------------------------
    
    'ISHAT-KASHAT
    
    sLine = "": sLine1 = ""
    'tt("")
    tt("")
    Print_Title_and_Line_of_7plts("ISHAT-KASHAT SADHAN")
    
    For iCol = 2 To 8
        sLine = sLine & Ql(Kla(dIstKst_I(iCol)), iSp)
        sLine1 = sLine1 & Ql(Kla(dIstKst_K(iCol)), iSp)
    Next iCol
    
    tt(Space(iLM) & Ql("Ishat", iDescM) & sLine)
    tt(Space(iLM) & Ql("Kasta", iDescM) & sLine1)
    
    tt(Space(iLM) & StrDup(iLnl, "-"))
    'Print #1, "Total   ";: For Z = 1 To 7: Print #1, Tab(Z * 7); Kala(Bhv_Bl_Tot(Z));: Next Z: Print #1,
    'tt(StrDup(80, "-"))
    '---------------------------------------------------------------------------------------------------------------------
    
    'CALCULATION & PRINTING OF VARGOTTAMA GRAHAS (Commentator of Sripati Paddhati writes,
        '"Why vargottama has not been dealt anywhere for strength?". A planet is Vargottama in two ways:-
        '1. If in Navamsa kundli, a planet is placed in the same sign in which it is located in Janama Kundli
        '2. Longitude of a planet in Chara Rashi is below 3Ansha-20kala, in Achara Rashi >13-20 and <16-40, in Dvi>26-40
        
        Txt = "": Txt1 = ""
        For iPlt = 2 To 8
            If iRasi(iPlt) = iSodsVrg(6, iPlt) Then
                Txt = Txt & " " & sPltNamFulHin(iPlt)
            End If
    
            dX = (dPlt(iPlt) / 30) * 30 'Answer is only Ansh-kala-vikala in a Rashi (abandoning Rashi)
            If (dX <= 3.333333) And (iRasi(iPlt) = 1 Or iRasi(iPlt) = 4 Or iRasi(iPlt) = 7 Or iRasi(iPlt) = 10) Then
                Txt1 = Txt1 & " " & sPltNamFulHin(iPlt)
            ElseIf (dX >= 13.333333 And dX <= 16.6666667) And (iRasi(iPlt) = 2 Or iRasi(iPlt) = 5 Or iRasi(iPlt) = 8 Or iRasi(iPlt) = 11) Then
                Txt1 = Txt1 & " " & sPltNamFulHin(iPlt)
            ElseIf (dX >= 26.66666667) And (iRasi(iPlt) = 3 Or iRasi(iPlt) = 6 Or iRasi(iPlt) = 9 Or iRasi(iPlt) = 12) Then
                Txt1 = Txt1 & " " & sPltNamFulHin(iPlt)
            End If
        Next iPlt
    
    
        tt("")
        tt("")
        PrintTxtCentered50("VARGOTTAMA GRAHAS")
        tt("")
        
        tt(Space(iLM) & "A planet is Vargottama is considered in two ways:-")
        tt(Space(iLM) & "1. If in Navamsa kundli, a planet is placed in the same sign in which")
        tt(Space(iLM) & "   it is located in Janama Kundli")
        tt(Space(iLM) & "2. Longitude of a planet in moveable sign is below 3 Ansha-20 Kala, in")
        tt(Space(iLM) & "   immoveable sign >13-20 and <16-40, in mixed >26-40")
        
        If Txt = "" Then
            tt(Space(iLM) & "Vargottama Planet (Method 1 above) : " & "No planet")
        Else
            tt(Space(iLM) & "Vargottama Planet (Method 1 above) :" & Txt)
        End If
    
        If Txt1 = "" Then
            tt(Space(iLM) & "Vargottama Planet (Method 2 above) : " & "No planet")
        Else
            tt(Space(iLM) & "Vargottama Planet (Method 2 above) : " & Txt1)
        End If
        
        tt(Space(iLM) & StrDup(iLnl, "-"))
        
        Print_NewPage

End Sub


    ' VB6: BhavDristi_Bal
Private Sub BhavDristi_Bal()
    'Drig Bal or Dristi Bal (Planetary Aspects)

    '(1) Due to the fact that Houses are of unequal length, a planet may aspect
    'a house which is not possible in equal length of houses.
    'e.g. Mangal is aspecting 2nd house in BK's Kundli
    '(2) Normally no planet aspect 6th house, but VIDHI given by Rishies
    '    gives bala for aspect for 6th house drishti.

    Dim Drsta As Integer, iHsNum As Integer, Hs24 As Integer
    Dim dDrstiBlHs As Double, dDrstiHs(12, 8) As Double, dDiff As Double
    '--------------------------------------------------

    For Drsta = 2 To 8
        For Hs24 = 2 To 24 Step 2
            iHsNum = iHsNum + 1 'Counter for House Numbers (1-12)
            dDiff = FNR(dBhavSpasta(Hs24) - dPlt(Drsta), 360)
            '---------------------------------------------------------

            If dDiff > 30 And dDiff < 300 Then
                If dDiff > 180 Then
                    dDrstiBlHs = (300 - dDiff) / 2
                ElseIf dDiff > 150 Then
                    dDrstiBlHs = (dDiff - 150) * 2
                ElseIf dDiff > 120 Then
                    dDrstiBlHs = 150 - dDiff
                ElseIf dDiff > 90 Then
                    dDrstiBlHs = (120 - dDiff) / 2 + 30
                ElseIf dDiff > 60 Then
                    dDrstiBlHs = (dDiff - 60) + 15
                ElseIf dDiff > 30 Then
                    dDrstiBlHs = (dDiff - 30) / 2
                End If

                'For special Dristi of Mangal, Guru & Sani, special Ank will be added as under:
                'But if both planets are in opposition, no mark is to be added
                If dDiff < 150 Or dDiff > 180 Then
                    If (Drsta = 4) And ((dDiff > 90 And dDiff < 120) Or (dDiff > 210 And dDiff < 240)) Then dDrstiBlHs = dDrstiBlHs + 15
                    If (Drsta = 6) And ((dDiff > 120 And dDiff < 250) Or (dDiff > 240 And dDiff < 270)) Then dDrstiBlHs = dDrstiBlHs + 30
                    If (Drsta = 8) And ((dDiff > 60 And dDiff < 90) Or (dDiff > 270 And dDiff < 300)) Then dDrstiBlHs = dDrstiBlHs + 45
                End If

                If Drsta = 2 Or Drsta = 4 Or Drsta = 8 Then dDrstiBlHs = dDrstiBlHs * -1 'Strength of Pap Grah will be (-)negative
                '---------------------------------------------------------------

                'Budh aur Guru ke atirikat shesh grahon ki pratyek drisya bhav madhya par drishman ka chauthai lete hain.
                'Budh/4, Guru/4 nahin karte, BVRaman Grah aur Bhav Bal, Page-64
                'B.Parasar Hora, Graha/Bhava Bala saloka 33, Page 590NewEdition is not understood by me,
                'In Saloka 34, Parasar writes, "Jis bhav men Guru and Budh hoven, uske bhav bal men ek jod dena,
                'yadi Shani Mangal yukat hon to ek ghatane se bhav bal hota hai.
                'To avoid all confusion, BVRaman's VIDHI given in Grah aur Bhav Bal, Page 64 adopted.
                'Parasari's, Saloka 35/Page 591NewBook, Bhava-bala stated for Kala-Visheshe Bala-Adhikyata has been added separately.

                'Made One dimensional array for totalling purpose
                If Drsta = 5 Or Drsta = 6 Then
                    dDrstiBhavBal(iHsNum) = dDrstiBhavBal(iHsNum) + dDrstiBlHs
                Else
                    dDrstiBhavBal(iHsNum) = dDrstiBhavBal(iHsNum) + dDrstiBlHs / 4
                End If

                'Made Two dimensional array for display
                If Drsta = 5 Or Drsta = 6 Then
                    dHsDrBlHsGr(iHsNum, Drsta) = dDrstiBlHs 'dDrstiBhavBal(iHsNum)
                Else
                    dHsDrBlHsGr(iHsNum, Drsta) = dDrstiBlHs / 4 'dDrstiBhavBal(iHsNum) / 4
                End If

                'Chandra and Budha are always taken benefic planets in Bhava Bala.
                'In Graha bala, ksheena Chandra, Papa yukat Budh are malefic.

            End If '<30 or >300
            dDiff = 0: dDrstiBlHs = 0

        Next Hs24
        iHsNum = 0

    Next Drsta
End Sub


    ' VB6: Mean_Planets. Private here, so this module does not call the copy in a2. This one also calls Kepler.
Private Sub Mean_Planets(ByVal dJDFx As Double)
    'Calculation of Mean Planets
    'Inputs are dMeanP=Mean Longitude
    'at epoch i.e. 1.1.1900, 0h:0m (i.e. end of 31-Dec-1899 24h.00m)
    'dP=Revolution period
    
    'NOTE: Mean longitudes calculated as under are as per Granthas just for developing code
    'but for the sake of uniformity with Lahiri ephemeris, Kepler has been used near end of this code.
    
    Dim Z As Integer
    Dim dMeanP As Double, dP As Double

    For Z = 2 To 9
        Select Case Z
            Case 2: dMeanP = 256.7433333: dP = 365.25636
            Case 3: dMeanP = 241.3855556: dP = 27.321661
            Case 4: dMeanP = 271.0275: dP = 686.97982
            Case 5: dMeanP = 153.6722222: dP = 87.969256
            Case 6: dMeanP = 215.5472222: dP = 4332.589
            Case 7: dMeanP = 319.5055556: dP = 224.7008
            Case 8: dMeanP = 244.0875: dP = 10759.23
            Case 9: dMeanP = 236.747696777777: dP = 6793.47
        End Select

        If Z = 9 Then
            dMeanPlanet(Z) = FNR(-1 * FNFR(dJDFx / dP) * 360 + dMeanP, 360)
        Else
            dMeanPlanet(Z) = FNR(FNFR(dJDFx / dP) * 360 + dMeanP, 360)
        End If
        Txt = sPltNamFulHin(Z) & "  " & RAKV(FNQ(dMeanPlanet(Z)))
        
        'Calculation of Moon compared with calculator, found same
        'At 5.29, it is nearer to Lahiri's figure.
    Next Z
    
    'MsgBox(sPltNam(2) & "  " & dPlt(2) & vbCrLf & sPltNam(3) & "  " & dPlt(3) & vbCrLf & sPltNam(4) & "  " & dPlt(4) & vbCrLf & sPltNam(5) & "  " & dPlt(5) & vbCrLf & sPltNam(6) & "  " & dPlt(6) & vbCrLf & sPltNam(7) & "  " & dPlt(7) & vbCrLf & sPltNam(8) & "  " & dPlt(8) & vbCrLf & sPltNam(9) & "  " & dPlt(9))
    '-------------------------------------------------------------------------

    'Nirayana Perihelion of Tara-Grahas as per modern astronomy which are accurate
    'whereas above calculations calculate approximated values. These are just for developing program.
    
    Sheeghroch(dJDFx)

    Kepler(dJDFx)
    '-------------------------------------------------------------------------

    'iX = 0 'breakpoint
    'MsgBox(sPltNam(2) & "  " & RAKV(FNQ(dMeanPlanet(2))) & vbCrLf & _
    '        sPltNam(3) & "  " & RAKV(FNQ(dMeanPlanet(3))) & vbCrLf & _
    '        sPltNam(4) & "  " & RAKV(FNQ(dMeanPlanet(4))) & vbCrLf & _
    '        sPltNam(5) & "  " & RAKV(FNQ(dMeanPlanet(5))) & vbCrLf & _
    '        sPltNam(6) & "  " & RAKV(FNQ(dMeanPlanet(6))) & vbCrLf & _
    '        sPltNam(7) & "  " & RAKV(FNQ(dMeanPlanet(7))) & vbCrLf & _
    '        sPltNam(8) & "  " & RAKV(FNQ(dMeanPlanet(8))) & vbCrLf & _
    '        sPltNam(9) & "  " & RAKV(FNQ(dMeanPlanet(9))) & vbCrLf)

End Sub


    ' VB6: Sheeghroch. This copy walks every digit. The public one in a2 exits when the day count is shorter than 5 digits.
Private Sub Sheeghroch(ByVal dJDFx As Double)
    'PURPOSE: Coding for use of a table in book 'Bhav aur Grah Bal' written by BV Raman
    'Its result is not of much accuracy. But tallies with output of Book.
    'This prog. is executed from MeanPlanets. Prog. inputs MeanSun
    
    'APHELION is Sheeghroch (Speed of planet is the slowest). The farthest point from Sun. Apogee is similar word for Moon.
    'Periphelion is Mandoch (at fastest speed). The nearest point from Sun. Perigee is similar word for Moon.

    'NOTE: Nirayana Perihelion of Tara-Grahas as per modern astronomy which are accurate in the program calling this sub-procedure.
    '      whereas below calculations show approximated values. These are just for developing program.
    
    Dim dW As Double, dY As Double, dZ As Double

    'Shighroch of Mangal, Guru and Shani is same as Mean long. of Sun.
    'In reality, Mean Sun is to be used for calc of Mar,Jup,Sat
    'as contained in formula of Jasdeep used in prog.

    dShighroch(4) = dMeanPlanet(2)
    dShighroch(6) = dMeanPlanet(2)
    dShighroch(8) = dMeanPlanet(2)

    'dShighroch(5) and dShighroch(6), the inner planets is to be calculated
    dX = 0
    Txt = CStr(Math.Round(dJDFx, 0))
    For Z = Len(Txt) - 1 To 0 Step -1
        iX = CInt(Mid(Txt, Len(Txt) - Z, 1))
        If iX = 0 Then GoTo BeforeNxtShighroch 'As there is no value for zero
        Select Case Z + 1
            Case 1
                dW = CDbl(Choose(iX, 4.09, 8.14, 12.28, 16.37, 20.46, 24.55, 28.65, 32.74, 36.83))
                dY = CDbl(Choose(iX, 1.6, 3.2, 4.81, 6.41, 8.01, 9.61, 11.21, 12.82, 14.42))
            Case 2
                dW = CDbl(Choose(iX, 40.92, 81.84, 122.77, 163.69, 204.62, 245.54, 286.46, 327.38, 8.31))
                dY = CDbl(Choose(iX, 16.02, 32.04, 48.06, 64.09, 80.11, 96.13, 112.15, 128.17, 144.19))
            Case 3
                dW = CDbl(Choose(iX, 49.23, 98.46, 147.69, 196.93, 246.16, 295.39, 344.62, 33.85, 83.09))
                dY = CDbl(Choose(iX, 160.21, 320.43, 120.64, 280.86, 81.07, 241.29, 41.5, 210.72, 1.93))
            Case 4
                dW = CDbl(Choose(iX, 132.32, 264.64, 36.95, 169.27, 301.59, 73.91, 206.34, 338.5, 110.86))
                dY = CDbl(Choose(iX, 162.15, 324.29, 126.44, 288.59, 90.73, 252.88, 55.02, 217.17, 19.32))
            Case 5
                dW = CDbl(Choose(iX, 243.18, 126.36, 9.54, 252.72, 135.9, 19.08, 262.26, 145.44, 28.63))
                dY = CDbl(Choose(iX, 181.46, 2.93, 184.39, 5.86, 187.32, 8.78, 190.25, 11.71, 193.18))
        End Select
        dX = dX + dW
        dZ = dZ + dY
BeforeNxtShighroch:
    Next Z

    'Correction for fraction of day i.e. Time of birth
    dW = FNFR(dJDFx)
    dX = dX + dW * 4.09
    dZ = dZ + dW * 1.6

    'For Budh
    dX = dX + 164
    iX = FNTGR(Int(dJDFx / 365.25))
    dX = dX + 6.67 - 0.00133 * iX
    dX = FNR(dX, 360)

    'For Shukar
    dZ = dZ + 328.51
    dZ = dZ + 5 - 0.001 * iX
    dZ = FNR(dZ, 360)

    'MsgBox("Budh/Shukar ka Sheeghroch= " & FNQ(dX) & ", " & FNQ(dZ))
    dShighroch(5) = dX
    dShighroch(7) = dZ
End Sub


    ' VB6: Mean_Planets_with3Terms
Public Sub Mean_Planets_with3Terms(ByVal dJDFx As Double)
    'For curiosity sake, stored for record.
    'This was used in calculating Graha bala
    'Moon is not mean rather I think is is moon using limited terms ???JS

    Dim dB As Double, dM As Double, dX As Double, dY As Double, dMP(8) As Double
    Dim dE As Double, dR As Double, dP As Double, dS As Double, N_d As Double, dT As Double, dL As Double, dQ As Double
    Dim M As Double, R As Double, P As Double, S As Double, N As Double, T As Double
    Dim dAry(8) As Double, dPltMean(10) As Double
    Dim Z As Integer

    dE = Ayanamsa_Calc(dJDFx)

    dB = dJDFx
    dM = FNFR(2.994397 + dJDFx / 365.25964) * 360
    dX = 1.9142998 * FNSN(dM) + FNSN(2 * dM) / 50.0290666 + FNSN(3 * dM) / 3455.396
    dY = FNFR((279.205588 + dB * 0.98564735 + dX) / 360 + 100) * 360
    dPltMean(2) = FNR(dY - dX - dE, 360)
    dAry(2) = FNQ(dPltMean(2))
    '-----------------

    dB = dB / 36525!

    For Z = 4 To 8
        Select Case Z
            Case 4: M = 319.26739: R = 19139.8585: P = 285.43176: S = 1.0697667: N = 48.78644: T = 0.7709917
            Case 5: M = 100.2332: R = 149472.5153: P = 28.7537528: S = 0.37028056: S = 47.146: T = 1.1852003
            Case 6: M = 225.28676: R = 3034.692024: P = 273.27754: S = 0.599432: N = 99.44339: T = 1.01053
            Case 7: M = 211.802136: R = 58517.8039: P = 54.384186: S = 0.508186: N = 75.78: T = 0.89985
            Case 8: M = 175.4495: R = 1221.551468: P = 338.3078: S = 1.089221: S = 112.7904: T = 0.873195
        End Select

        dM = FNCV(dM, dR, dB)
        dP = FNCV(dP, dS, dB)
        N_d = FNCV(N_d, dT, dB)
        'K# = K# + dB * K1#
        'O#=0
        dPltMean(Z) = FNR(dM + dP + N_d - dE, 360)
        dAry(Z) = FNQ(dPltMean(Z))
    Next Z
    '-----------------

    dB = dJDFx
    
    'MOON 'Is this not true Nirayan moon instead of Mean Moon.
    dT = FNFR(0.957339194 + dB / 29.5305888) * 360: dM = FNFR(0.8043461 + dB / 27.55455) * 360: dR = FNFR(0.0128784 + dB / 27.212221) * 360: dQ = FNFR(0.9943973 + dB / 365.25964) * 360: dL = FNFR(0.732905462 + dB / 27.32158222) * 360
    dT = FNFR(0.957339194 + dB / 29.5305888) * 360: dM = FNFR(0.8043461 + dB / 27.55455) * 360: dR = FNFR(0.0128784 + dB / 27.212221) * 360: dQ = FNFR(0.9943973 + dB / 365.25964) * 360: dL = FNFR(0.732905462 + dB / 27.32158222) * 360
    dX = dL * 60 + 377.3 * FNSN(dM) + 12.8 * FNSN(2 * dM) + 0.6 * FNSN(3 * dM) + 76.4 * FNSN(2 * dT - dM) + 0.5 * FNSN(4 * dT - 2 * dM) - 2.1 * FNSN(dT) + 39.5 * FNSN(2 * dT) + 0.2 * FNSN(4 * dT) - 11.1 * FNSN(dQ) - 0.1 * FNSN(2 * dQ) - 6.9 * FNSN(2 * dR)
    dX = dX + 3.5 * FNSN(2 * dT - 2 * dM) + 3.4 * FNSN(2 * dT - dM - dQ) + 3.2 * FNSN(2 * dT + dM) + 2.8 * FNSN(2 * dT - dQ) + 2.5 * FNSN(dM - dQ) - 1.8 * FNSN(dM + dQ)
    dX = dX + 59 / 60 * FNSN(2 * dT - 2 * dR) + 39 / 60 * FNSN(4 * dT - dM) - 85 / 60 * FNSN(2 * dR - dM)
    dX = dX / 60
    dX = FNR(dX - dE, 360)
    dAry(3) = FNQ(dX)
    '-----------------
End Sub


    ' VB6: Kepler
Public Function Kepler(ByVal dJDFx As Double) As Double()
    'Dependency dJDFX
    Dim dNutationAyan As Double, MP(8) As Double
    '-------------------------------------------
    
    Dim Panchgrahi As Integer, Y As Integer, Z As Integer

    Dim dRahMean As Double
    Dim Y_d As Double, YQQ_d As Double, M_d As Double, X_d As Double, XX_d As Double, R_d As Double, H_d As Double, J_d As Double 'Sun
    Dim MM_d As Double, YY_d As Double, dJuliYrNum As Double
    Dim MAS As Double, DHL As Double, dR As Double
    Dim V_d As Double, U_d As Double, WW_d As Double, W_d As Double, TS_d As Double
    Dim dJuliYr As Double, MSNQQ_d As Double, MSAQQ_d As Double, RHUQQ_d As Double, ABBQQ_d As Double, NUTQQ_d As Double, MQQ_d As Double
    Dim XQQ_d As Double, XLQQ_d As Double, MMQQ_d As Double, XXQQ_d As Double, DLQQ_d As Double
    Dim PSLQQ_d As Double, VQQ_d As Double, QVQQ_d As Double, PSVQQ_d As Double, QJQQ_d As Double, PSJQQ_d As Double, QMQQ_d As Double, PSMQQ_d As Double, QCQQ_d As Double, PSCQQ_d As Double
    Dim DRVQQ_d As Double, DRJQQ_d As Double, DRCQQ_d As Double, DRQQ_d As Double

    Dim M1X_d(8) As Double, dM1X(8) As Double, MAP(8) As Double
    Dim M1_d As Double, M2_d As Double, M3_d As Double   'Elements of Planets
    Dim P_d As Double, P1_d As Double, P2_d As Double, P3_d As Double
    Dim K_d As Double, K1_d As Double, K2_d As Double, K3_d As Double
    Dim L_d As Double, L1_d As Double, L2_d As Double, L3_d As Double
    Dim N_d As Double, N1_d As Double, N2_d As Double, N3_d As Double
    Dim Q_d As Double, O_d As Double

    Dim sPltNam(11) As String
    '--------------------------------

    'GENERAL ASSIGNMENTS
    For Z = 1 To 10
        sPltNam(Z) = Choose(Z, "ASC", "SUN", "MON", "MAR", "MER", "JUP", "VEN", "SAT", "RAH", "KET")
    Next Z

    'KEPLER:
    'Dependency: dJDFX

    'Longitude of Rahu(Accurate Mean Rahu is re-calculated at the end of 7 planets)
    dRahMean = FNR((259.2097527 - 1934.138634 * dJDFx / 36525!), 360) + 7.48 / 3600 * (dJDFx / 36525) ^ 2

    dAyanamsa = 22.462056 + dJDFx / 26163.259 - 17.23 / 3600 * FNSN(dRahMean) + _
    0.21 / 3600 * FNSN(2 * dRahMean) - 3.142 / 3600
    '----------------------------------------------------------------------------------

    'CALCULATION OF SUN
    'NUTATION, ABBERATION
    dJuliYr = dJDFx / 36525
    MSNQQ_d = 279.2038555 + (129602768.13 / 3600) * dJuliYr + 1.089 / 3600 * dJuliYr * dJuliYr
    MSAQQ_d = 357.9830444 + (129596579.1 / 3600) * dJuliYr - (0.541 / 3600) * dJuliYr * dJuliYr - (0.012 / 3600) * dJuliYr * dJuliYr * dJuliYr
    RHUQQ_d = 259.2097527 - (6962911.23 / 3600) * dJuliYr + 7.48 / 3600 * dJuliYr * dJuliYr
    ABBQQ_d = 1 * (-20.5 - 0.34 * FNCS(MSAQQ_d)) / 3600
    NUTQQ_d = -1.27 * FNSN(2 * MSNQQ_d) + 0.13 * FNSN(MSAQQ_d) - 0.05 * FNSN(3 * MSNQQ_d + 79) - 17.23 * FNSN(RHUQQ_d) + 0.21 * FNSN(2 * RHUQQ_d)
    NUTQQ_d = 1 * NUTQQ_d / 3600
    MAS = MSAQQ_d

    MQQ_d = FNR(MSAQQ_d, 360)
    MAS = MQQ_d
    XQQ_d = 6910.057 * FNSN(MQQ_d) + 72.338 * FNSN(2 * MQQ_d) + 1.054 * FNSN(3 * MQQ_d) + 0.018 * FNSN(4 * MQQ_d)
    XLQQ_d = -17.24 * (dJuliYr + 0.003 * dJuliYr * dJuliYr) * FNSN(MQQ_d) - 0.361 * dJuliYr * FNSN(2 * MQQ_d)

    dNutationAyan = XLQQ_d
    'dNutation Obliquity = 9.203 * FNCS(MQQ_d)

    XQQ_d = (XQQ_d + XLQQ_d) / 3600
    MMQQ_d = MQQ_d
    XXQQ_d = XQQ_d
    YQQ_d = MSNQQ_d + XQQ_d

    'To Calculate Sun's Longitude of Peter Duffet Smith
    'Further correction for Sun using Peter Duffet Smith's formulae
    PSLQQ_d = 6.4 * FNSN(231.19 + 20.2 * dJuliYr) + (1.882 - 0.016 * dJuliYr) * FNSN(57.24 + 150.27 * dJuliYr) + 0.266 * FNSN(31.8 + 119 * dJuliYr) + 0.202 * FNSN(315.6 + 893 * dJuliYr)
    VQQ_d = FNDG(62.4544361) + (81066394.75 / 3600) * dJuliYr + (0.02581 / 3600) * dJuliYr * dJuliYr
    QVQQ_d = VQQ_d + 180
    PSVQQ_d = 4.84 * FNSN(QVQQ_d) - 5.53 * FNSN(2 * QVQQ_d) - 0.67 * FNSN(3 * QVQQ_d) - 0.21 * FNSN(4 * QVQQ_d) - 0.12 * FNSN(2 * QVQQ_d + MSAQQ_d) - 2.5 * FNSN(MSAQQ_d + 12 - 2 * QVQQ_d) - 1.56 * FNSN(MSAQQ_d + 12 - 3 * QVQQ_d) + 0.14 * FNSN(MSAQQ_d + 12 - 4 * QVQQ_d) - 1.02 * FNSN(2 * MSAQQ_d + 40 - 3 * QVQQ_d)

    PSVQQ_d = 4.84 * FNSN(QVQQ_d) - 5.53 * FNSN(2 * QVQQ_d) - 0.67 * _
    FNSN(3 * QVQQ_d) - 0.21 * FNSN(4 * QVQQ_d) - 0.12 * FNSN(2 * QVQQ_d + MSAQQ_d) _
    - 2.5 * FNSN(MSAQQ_d + 12 - 2 * QVQQ_d) - 1.56 * FNSN(MSAQQ_d + 12 - 3 * QVQQ_d) _
    + 0.14 * FNSN(MSAQQ_d + 12 - 4 * QVQQ_d) - 1.02 * FNSN(2 * MSAQQ_d + 40 - 3 * QVQQ_d)

    PSVQQ_d = PSVQQ_d - 0.15 * FNSN(2 * MSAQQ_d + 40 - 4 * QVQQ_d) + 0.12 * FNSN(2 * MSAQQ_d + _
    40 - 5 * QVQQ_d) - 0.15 * FNSN(MSAQQ_d + 56 - 5 * QVQQ_d)

    QJQQ_d = 180 - FNDG(41.114619) - (118672080.98 / 3600) * dJuliYr + (0.11613) * dJuliYr * dJuliYr

    PSJQQ_d = 7.21 * FNSN(QJQQ_d - 1.083333) - 2.73 * FNSN(12 * QJQQ_d - 0.25) - 0.16 * _
    FNSN(3 * QJQQ_d + 4.85) + 2.6 * FNSN(QJQQ_d + MSAQQ_d + 85.7667) - 1.67 * _
    FNSN(2 * QJQQ_d + MSAQQ_d - 22.6)

    PSJQQ_d = PSJQQ_d - 0.56 * FNSN(3 * QJQQ_d + MSAQQ_d + 87.2) - 0.16 * _
    FNSN(MSAQQ_d - QJQQ_d + 20.1) - 0.21 * FNSN(3 * QJQQ_d + 2 * MSAQQ_d + 77)

    QMQQ_d = 195.8056 + 191.4048157 * dJuliYr * 100 - MSAQQ_d + 5.29

    PSMQQ_d = 2.04 * FNSN(2 * QMQQ_d + 0.25) + 0.27 * FNSN(QMQQ_d - 0.6) _
    - 1.77 * FNSN(2 * QMQQ_d + MSAQQ_d - 36.25167) - 0.58 * _
    FNSN(4 * QMQQ_d + 2 * MSAQQ_d + 84) - 0.5 * FNSN(4 * QMQQ_d + MSAQQ_d - 47) _
    - 0.43 * FNSN(3 * QMQQ_d + MSAQQ_d - 47.7)

    PSMQQ_d = PSMQQ_d - 0.43 * FNSN(3 * QMQQ_d + MSAQQ_d - 47.7)

    QCQQ_d = FNDG(344.38316) + (1602961611.18 / 3600) * dJuliYr - (5.169 / 3600) _
    * dJuliYr * dJuliYr + (0.0068 / 3600) * dJuliYr * dJuliYr * dJuliYr

    PSCQQ_d = 6.44 * FNSN(QCQQ_d) - 0.42 * FNSN(QCQQ_d - MSAQQ_d)

    DLQQ_d = (PSLQQ_d + PSMQQ_d + PSJQQ_d + PSVQQ_d + PSCQQ_d) / 3600

    DRVQQ_d = -1.12 * FNCS(QVQQ_d) + 3.25 * FNCS(2 * QVQQ_d + 0.1167) + _
    0.5 * FNCS(3 * QVQQ_d - 1.0833) + 0.18 * FNCS(4 * QVQQ_d - 0.24) + 0.08 * FNCS(5 * QVQQ_d - 3)

    DRJQQ_d = 3.36 * FNCS(QJQQ_d - 1.1) - 1.91 * FNCS(2 * QJQQ_d - 0.2167) - 0.13 * FNCS(3 * QJQQ_d + 4.35)
    DRCQQ_d = 6.35 * FNCS(QCQQ_d)
    DRQQ_d = DRVQQ_d + DRJQQ_d + DRCQQ_d
    DRQQ_d = DRQQ_d / (dRCN * 3600)

    YQQ_d = YQQ_d + NUTQQ_d + ABBQQ_d + DLQQ_d
    YQQ_d = FNR(YQQ_d, 360)
    Y_d = YQQ_d
    '-----------------------------------------------------------------------------------

    'Mean anamoly of Sun
    M_d = FNFR(2.994397 + dJDFx / 365.25964) * 360
    MM_d = M_d

    'Sayan Sun's true long.
    X_d = 1.9142998 * FNSN(M_d) + _
        FNSN(2 * M_d) / 50.0290666 + FNSN(3 * M_d) _
        / 3455.396 'Process of geocentric Sun's true long.
    XX_d = X_d
    '(Above values are used in calculation of Panch-Grahi)

    dPlt(2) = FNR(Y_d, 360)
    '-----------------------------------------------------------------------------------

    'KEY ELEMENTS TO CALCULATE PANCH-GRAHI
    'Sun Earth distance in Au units.
    R_d = 0.99972091 / (1 + 0.016706 * FNCS(MM_d + XX_d)) + DRQQ_d
    H_d = Y_d
    J_d = R_d

    dJuliYrNum = (dJDFx - 0.5) / 36525 'JT in centuries
    '(dJDFx converted for use of Peter Duffett Smith instead of Nautical almanac)

    '@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@
    For Panchgrahi = 1 To 5
        Select Case Panchgrahi
            'Processing Elements of Panch-Grahi
            Case 1 'Mars
                M_d = 293.737334: M1_d = 53.17137642: M2_d = 0.0003107: M3_d = 0
                P_d = 334.218203: P1_d = 1.8407584: P2_d = 0.0001299: P3_d = -0.00000119
                K_d = 0.0933129: K1_d = 0.000092064: K2_d = 0.000000077: K3_d = 0
                L_d = 1.850333: L1_d = -0.000675: L2_d = 0.0000126: L3_d = 0
                N_d = 48.786442: N1_d = 0.7709917: N2_d = -0.0000014: N3_d = -0.00000533
                Q_d = 1.5236883: sTxt = "Mars"
            Case 2 'Mercury
                M_d = 178.179078: M1_d = 415.2057519: M2_d = 0.0003011: M3_d = 0
                P_d = 75.899697: P1_d = 1.5554889: P2_d = 0.0002947: P3_d = 0
                K_d = 0.20561421: K1_d = 0.00002046: K2_d = 0.00000003: K3_d = 0
                L_d = 7.002881: L1_d = 0.0018608: L2_d = -0.0000183: L3_d = 0
                N_d = 47.145944: N1_d = 1.1852083: N2_d = 0.0001739: N3_d = 0
                Q_d = 0.3870986: sTxt = "Mercury"
            Case 3 'Jupiter
                M_d = 238.049257: M1_d = 8.434172183: M2_d = 0.0003347: M3_d = -0.00000165
                P_d = 12.720972: P1_d = 1.6099617: P2_d = 0.00105627: P3_d = -0.00000343
                K_d = 0.04833475: K1_d = 0.00016418: K2_d = -0.0000004676: K3_d = -0.0000000017
                L_d = 1.308736: L1_d = -0.0056961: L2_d = 0.0000039: L3_d = 0
                N_d = 99.443414: N1_d = 1.01053: N2_d = 0.00035222: N3_d = -0.00000851
                Q_d = 5.202561: sTxt = "Jupiter"
            Case 4 'Venus
                M_d = 342.767053: M1_d = 162.5533664: M2_d = 0.0003097: M3_d = 0
                P_d = 130.163833: P1_d = 1.4080361: P2_d = -0.0009764: P3_d = 0
                K_d = 0.00682069: K1_d = -0.00004774: K2_d = 0.000000091: K3_d = 0
                L_d = 3.393631: L1_d = 0.0010058: L2_d = -0.000001: L3_d = 0
                N_d = 75.779647: N1_d = 0.89985: N2_d = 0.00041: N3_d = 0
                Q_d = 0.7233316: sTxt = "Venus"
            Case 5 'Saturn
                M_d = 266.564377: M1_d = 3.398638567: M2_d = 0.0003245: M3_d = -0.0000058
                P_d = 91.098214: P1_d = 1.9584158: P2_d = 0.00082636: P3_d = 0.00000461
                K_d = 0.05589232: K1_d = -0.0003455: K2_d = -0.000000728: K3_d = 0.00000000074
                L_d = 2.492519: L1_d = -0.0039189: L2_d = -0.00001549: L3_d = 0.00000004
                N_d = 112.790414: N1_d = 0.8731951: N2_d = -0.00015218: N3_d = -0.00000531
                Q_d = 9.554747: sTxt = "Saturn"
        End Select

        'Above Elements applied on data prepared from SUN
        M_d = (M_d - P_d) + dJuliYrNum * (360 * M1_d - P1_d) _
              + dJuliYrNum * dJuliYrNum * (M2_d - P2_d) _
              + dJuliYrNum * dJuliYrNum * dJuliYrNum * (M3_d - P3_d)
        M1X_d(Panchgrahi) = M_d

        'Nirayana Perihelion of Tara-Grahas
        dX = P_d + dJuliYrNum * P1_d _
            + dJuliYrNum * dJuliYrNum * P2_d _
            + dJuliYrNum * dJuliYrNum * dJuliYrNum * P3_d
        dPerihelion(Panchgrahi) = FNQ(FNR(dX - dAyanamsa, 360))
        '----------------------------------------------

        P_d = (P_d - N_d) + dJuliYrNum * (P1_d - N1_d) _
            + dJuliYrNum * dJuliYrNum * (P2_d - N2_d) _
            + dJuliYrNum * dJuliYrNum * dJuliYrNum * (P3_d - N3_d)

        N_d = N_d + N1_d * dJuliYrNum + _
            N2_d * dJuliYrNum * dJuliYrNum + _
            N3_d * dJuliYrNum * dJuliYrNum * dJuliYrNum

        'Nirayana Longitudes of Mean Planets. Almost tallies with Lahiri Ephemeris 1997
        MP(Panchgrahi + 3) = FNQ(FNR(M_d + P_d + N_d - dAyanamsa, 360))
        '----------------------------------------------

        K_d = K_d + K1_d * dJuliYrNum + _
            K2_d * dJuliYrNum * dJuliYrNum + _
            K3_d * dJuliYrNum * dJuliYrNum * dJuliYrNum

        L_d = L_d + L1_d * dJuliYrNum + _
            L2_d * dJuliYrNum * dJuliYrNum + _
            L3_d * dJuliYrNum * dJuliYrNum * dJuliYrNum

        MAP(1) = M1X_d(2)
        MAP(2) = M1X_d(4)
        MAP(3) = M1X_d(1)
        MAP(4) = M1X_d(3)
        MAP(5) = M1X_d(5)
        '--------- Heliocentric to Geocentric Conversion -----------------------

        For Y = 1 To 6
            O_d = M_d + K_d * FNSN(O_d) * dRCN
        Next Y

        V_d = 2 * FNAT(Math.Sqrt((1 + K_d) / (1 - K_d)) * FNTN(O_d / 2)) + P_d
        U_d = FNAT(FNTN(V_d) * FNCS(L_d)) '+ DL_per
        U_d = FNFR(U_d / 360 + 100) * 360
        YY_d = Math.Abs(FNFR((U_d - V_d) / 360) - 0.5)

        If YY_d <= 0.25 Then
            U_d = U_d + 180
        End If

        U_d = U_d + N_d
        WW_d = Q_d * (1 - K_d * FNCS(O_d))
        W_d = Q_d * (1 - K_d * FNCS(O_d)) * FNCS(FNASN(FNSN(L_d) * FNSN(V_d) + DHL * dRCN)) + dR
        X_d = H_d + FNAT(FNSN(U_d - H_d) * W_d / (J_d + W_d * FNCS(U_d - H_d)))
        X_d = FNR(X_d, 360)

        TS_d = FNCS(U_d - H_d) + (WW_d * J_d + (WW_d + J_d) * Math.Sqrt(WW_d * J_d) * W_d / WW_d) / (WW_d * WW_d + J_d * J_d + WW_d * J_d)
        YY_d = Math.Abs(FNFR((X_d - U_d) / 360) - 0.5)

        If YY_d <= 0.25 Then
            X_d = X_d + 180
        End If
        '--------------------------------------

        If W_d < J_d Then
            YY_d = Math.Abs(FNFR((X_d - H_d) / 360) - 0.5)

            If YY_d <= 0.25 Then
                X_d = X_d + 180
            End If

            YY_d = FNCS(X_d - H_d)

            If YY_d <= 0 Then
                X_d = X_d + 180
            End If
        End If

        If TS_d > 0 Then
            dPlt(Panchgrahi + 3) = FNR(FNQ(X_d), 12)
            iVM(Panchgrahi + 3) = 0
            'sVakMar(Panchgrahi + 3) = "Margi"
        Else
            dPlt(Panchgrahi + 3) = FNR(FNQ(X_d), 12)
            iVM(Panchgrahi + 3) = 1
            'sVakMar(Panchgrahi + 3) = "Vakri"
        End If

        dPlt(Panchgrahi + 3) = FNR(X_d, 360)
        '--------------------------------------
    Next Panchgrahi
    '@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@
    '----------------------------
    'True Ayanamsa by applying Nutation value for Ayanamsa
    dAyanamsa = dAyanamsa - dNutationAyan / 3600
    '----------------------------

    'TRUE RAHU, LATITUDE AND DECLINATION OF PLANETS----------------------
    dPlt(9) = dRahMean 'Mean Rahu (Calculated in the beginning)
    dPlt(10) = FNR(dPlt(9) + 180, 360)
    '----------------------------

    'SAYAN TO NIRAYAN CONVERSION
    For Z = 2 To 10
        If Z <> 3 Then
            dPlt(Z) = FNR(dPlt(Z) - dAyanamsa, 360)  'In Deg.Decimals form
            dPltS(Z) = FNQ(dPlt(Z))                  'In Ras Ans Kal form
        End If
    Next Z

    'End of Graha-Spasta, Kranti, Shar, Ayanamsa, Madhyam Rahu, Spast Rahu
    'IN DEGREES
    'MsgBox(sPltNam(2) & "  " & dPlt(2) & vbCrLf & sPltNam(3) & "  " & dPlt(3) & vbCrLf & sPltNam(4) & "  " & dPlt(4) & vbCrLf & sPltNam(5) & "  " & dPlt(5) & vbCrLf & sPltNam(6) & "  " & dPlt(6) & vbCrLf & sPltNam(7) & "  " & dPlt(7) & vbCrLf & sPltNam(8) & "  " & dPlt(8) & vbCrLf & sPltNam(9) & "  " & dPlt(9))

    'IN RASHI-ANSH-KALA-VIKALA
    'MsgBox(sPltNam(2) & "  " & RAKV(dPltS(2)) & vbCrLf & _
    '        sPltNam(3) & "  " & RAKV(dPltS(3)) & vbCrLf & _
    '        sPltNam(4) & "  " & RAKV(dPltS(4)) & vbCrLf & _
    '        sPltNam(5) & "  " & RAKV(dPltS(5)) & vbCrLf & _
    '        sPltNam(6) & "  " & RAKV(dPltS(6)) & vbCrLf & _
    '        sPltNam(7) & "  " & RAKV(dPltS(7)) & vbCrLf & _
    '        sPltNam(8) & "  " & RAKV(dPltS(8)) & vbCrLf & _
    '        sPltNam(9) & "  " & RAKV(dPltS(9)))
    Kepler = dAry
End Function


    ' VB6: FNCV
Private Function FNCV(ByVal dX As Double, ByVal dY As Double, ByVal dB As Double) As Double
    FNCV = FNFR((dX + dY * dB) / 360 + 100) * 360
End Function


End Module
