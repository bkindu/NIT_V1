' VB6: qVarshPhal.bas
Public Module qVarshPhal
    Dim iBirthRsi(10) As Integer, iVarshRsi(10) As Integer, Q As Integer, I As Integer
    Dim iAddNum2BirthRsi As Integer, iRsi_in3Pataka(10) As Integer, iMonLgn_or_Lgn As Integer
    Dim sNightBirth As String = ""
    Dim sSaham(50) As String, sMuddaDasha As String = ""
    Dim dSahamTmp As Double, dPlt1 As Double, dPlt2 As Double
    Dim dPlt_Vrs(10) As Double
Public Sub VarshPhalTajik()
    'VARSH PHAL TEXT  (Originally coded on 1-Aug-1996)
    '2nd update in 2003
    '3rd update in VB.net on 24-May-2011, 03.00AM
    '4th update in ASP.net on 7-Feb-2012.
    'Edited during Apr-2013
    'INPUTS: sDtBirth, dtBirth dBirthTime, dLong, dLatt
    Dim iMudDasa As Integer, iPlt As Integer
    sConnectionString = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" & sFilePath & "\Indu.mdb;Persist Security Info=False"
    rsPlaceSub = New AdoRs()
    'General
    Dim dtVrsParves As Date
    Dim dJDF_Birth As Double, dJDF_Varsh As Double, dVrs_Parvesh_Time As Double
    Dim dPltS_Vrs(10) As Double
    Dim dPlt_Birth(12) As Double, dPltS_Birth(12) As Double
    Dim iNakNum_Birth As Integer, iNakNam_Vrs As Integer
    Dim sNakNam_Birth As String = "", sNakNam_Vrs As String = "", sAM_PM As String = ""
    'Muntha & Tripataka
    Dim sMunth As String = "", sASH As String = ""
    Dim iMuntha As Integer, iTriRsiPati As Integer, K(10) As Integer, TPR(10) As Integer
    'Saham
    Dim dYSH As Double, dMHT As Double, dBHR As Double, dPTR As Double, dMTR As Double, dJIV As Double
    Dim dKRM As Double, dROG As Double, dKLH As Double, dBND As Double, dVNK1 As Double
    Dim dVIV As Double, dSRD As Double, dVPR As Double, dSTRU As Double, dPNY As Double, dVDY As Double
    'Dasa
    Dim sDt_From As String = "", sTo As String = "", sDasaPati As String = "", sDt_Upto As String = ""
    Dim iVrs_DasaLrd_Num As Integer, iCompleted_Yrs As Integer
    Dim iDasaLrdYr(20) As Integer, iDasaCount As Integer
    Dim sDat As String = "", sDasa_End(19) As String, sDasaLrdNam(20) As String
    Dim dDASN As Double, dRDASN As Double, dBhogyaDasaFrac As Double
    Dim dNak As Double
    'Panch-Adhikari
    Dim iSamayPati As Integer, iJanamLgnPati As Integer, iVarshLgnPati As Integer, iMunthaPati As Integer
    Dim B(8) As Integer
    'Harsh-Adi Bal
    Dim RL(12) As Integer
    Dim SWB(10) As Integer, iHsOfPltVrs(12) As Integer, HB(10) As Integer, PIB(10) As Integer, DRB(10) As Integer, D7(10) As Integer
    '---------------------------------------------------------
    'Settings
    iLM = 5
    iSp = 5
    '---------------------------------------------------------
    'Birth planets being copied by new defined name
    For Z = 1 To 10
        dPlt_Birth(Z) = dPlt(Z)
        dPltS_Birth(Z) = FNQ(dPlt(Z))
        iBirthRsi(Z) = FNTGR(dPltS_Birth(Z)) + 1 'Rashi number of lgn + 9 planets
    Next Z
    '---------------------------------------------------------------------
    'Julian Days with fraction from global variable
    dJDF_Birth = dJDF
    'Birth Nakshatar
    iNakNum_Birth = FNTGR(FNR(dPlt_Birth(3) * 3 / 40, 27)) + 1
    sNakNam_Birth = CStr(Choose(iNakNum_Birth, "ASHWINI", "BHARANI", "KRITIKA", "ROHINI", "MRIGSHIRA", "ARDRA", "PUNARVASU", "PUSHYA", "ASHLESHA", "MAGHA", "P.PHALGUNI", "U.PHALGUNI", "HASTA", "CHITRA", "SWATI", "VISAKHA", "ANURADHA", "JYESTHA", "MOOLA", "P.SHADA", "U.SHADA", "SHARAWAN", "DHANISTHA", "SHATBHISHA", "P.BHADRAPAD", "U.BHADRAPAD", "REVATI"))
    '============================================================
    'Varsh Parvesh Kaal
    '~~~~
    sX = "01.01." & sPresentDate
    dtVrsParves = CDate(DateSerial(Right(sX, 4), Mid(sX, 4, 2), Left(sX, 2)))
    dX = DT2JD(dtVrsParves)
    dJDF_Varsh = dX
    iCompleted_Yrs = Int((dJDF_Varsh - dJDF_Birth) / 365.2563628) + 1 'Completed years of age on asked year
     'There is truncation error in case of birth date 31 or 30th Dec of any year
    'iCompleted_Yrs = iCompleted_Yrs - 1
    dJDF_Varsh = iCompleted_Yrs * 365.2563628 + dJDF_Birth
    dVrs_Parvesh_Time = FNR(24 * FNFR(dJDF_Varsh) + dTimeZone, 24)
    Txt = JD2DT(dJDF_Varsh)
    dtVrsParves = CDate(DateSerial(Right(Txt, 4), Mid(Txt, 4, 2), Left(Txt, 2)))
    Txt = ""
    'sX = JD2DT(dJDF_Varsh)
    'dtVrsParves = CDate(DateSerial(Right(sX, 4), Mid(sX, 4, 2), Left(sX, 2)))
    'iCompleted_Yrs = year(dtBegCurYear) - year(dtBirth) 'Completed years of age
    'JT# = Complete_Yrs * 365.2563628 + dJDF_Birth
    'Varsh_Time# = FNR(24 * FNFR#(JT#) + 5.5, 24)
    'Varsh_Date$ = JD2DT(JT#)
    '~~~~
    'dtBegCurYear = CDate(DateSerial(year(Now), month(dtBirth), DateAndTime.Day(dtBirth)))
    'iCompleted_Yrs = year(dtBegCurYear) - year(dtBirth) 'Completed years of age
    'dJDF_Varsh = iCompleted_Yrs * 365.2563628 + dJDF
    'dVrs_Parvesh_Time = FNR(24 * FNFR(dJDF_Varsh) + dTimeZone, 24)
    'Txt = JD2DT(dJDF_Varsh)
    'dtVrsParves = CDate(DateSerial(Right(Txt, 4), Mid(Txt, 4, 2), Left(Txt, 2)))
    '------------------------------------------------------------
    'Precession, PLANETARY Longitudes, Retrogression, Latitudes, Declination.
    '(Ayanamsa & Nirayan Nav-Graha spasta, Vakri-Margi, Shara, Kranti)
    Call PlanetsLongLattDeclRet(dJDF_Varsh)
    '--------------------------------
    'SIDEREAL TIME, ASCENDANT AND MC (Medium Coeli OR mid-heaven)
    '(Sampatik Kaal, Lagan spasta & Dasham Bhav Spasta)
    Call ST_Lagn_Dasam(dJDF_Varsh, dLatt, dLong)
    '--------------------------------
    'Planetary longitudes for Varsh-Phal (Varsh-Parvesh Kaalik Graha-Spasta)
    For Z = 1 To 10
        dPlt_Vrs(Z) = dPlt(Z) 'Planetary longitudes in degrees
        dPltS_Vrs(Z) = FNQ(dPlt_Vrs(Z)) 'PL in RAKV
        iVarshRsi(Z) = FNTGR(dPltS_Vrs(Z)) + 1 'Rashi number of lgn + 9 planets
        iHsOfPltVrs(Z) = iFNR(iVarshRsi(Z) - iVarshRsi(1), 12) + 1 'House of planet in Kundli
    Next Z
    '---------------------------------------------------------------------
    'Varsh-Parvesh Kaalik Nakshatar Number and name
    iNakNam_Vrs = FNTGR(FNR(dPlt_Vrs(3) * 3 / 40, 27)) + 1
    sNakNam_Vrs = CStr(Choose(iNakNam_Vrs, "ASHWINI", "BHARANI", "KRITIKA", "ROHINI", "MRIGSHIRA", "ARDRA", "PUNARVASU", "PUSHYA", "ASHLESHA", "MAGHA", "P.PHALGUNI", "U.PHALGUNI", "HASTA", "CHITRA", "SWATI", "VISAKHA", "ANURADHA", "JYESTHA", "MOOLA", "P.SHADA", "U.SHADA", "SHARAWAN", "DHANISTHA", "SHATBHISHA", "P.BHADRAPAD", "U.BHADRAPAD", "REVATI"))
    '1st Page (of Varshphal in hard copy of Horoscope)
    'showing Calculation
    sAM_PM = " AM"
    If dVrs_Parvesh_Time >= 13 Then
        sAM_PM = " PM"
        dVrs_Parvesh_Time = dVrs_Parvesh_Time - 12
    End If
    If dVrs_Parvesh_Time >= 12 Then sAM_PM = " PM"
    '====================================================================
    'MUDDA DASHA: Assignments
    For Z = 1 To 19
        iDasaLrdYr(Z) = CInt(Choose(Z, 7, 20, 6, 10, 7, 18, 16, 19, 17, 7, 20, 6, 10, 7, 18, 16, 19, 17, 7))
        sDasaLrdNam(Z) = CStr(Choose(Z, "KET", "SUK", "SUR", "CHN", "MAN", "RAH", "GUR", "SAN", "BUD", "KET", "SUK", "SUR", "CHN", "MAN", "RAH", "GUR", "SAN", "BUD", "KET"))
    Next Z
    '----------------------------------------
    'Mudda Dasha Calculation
    iVrs_DasaLrd_Num = iFNR(iCompleted_Yrs + iNakNum_Birth - 2, 9)
    If iVrs_DasaLrd_Num = 0 Then iVrs_DasaLrd_Num = 9
    dNak = 3 / 40 * FNR(dPlt_Vrs(3), 120)
    'iVrs_DasaLrd_Num are Ket=1, Shu=2, Sur=3, Cha=4, Man=5, Rah=6, Gur=7, Sha=8, Bud=9
    dBhogyaDasaFrac = -dNak + FNTGR(dNak)
    dDASN = dJDF_Varsh / 365.242194
    dRDASN = dDASN
    '----------------------------------------
    For iMudDasa = 1 To 9
        Q = iMudDasa + iVrs_DasaLrd_Num + 1
        dDASN = dDASN + (iDasaLrdYr(Q) * (365.242194 / 120)) / 365.242194
        sDat = JD2DT(dDASN * 365.242194)
        sDasa_End(iMudDasa) = sDasaLrdNam(Q) + " : " + sDat
    Next iMudDasa
    '====================================================================
    'CALCULATION OF SAHAMS BEGIN FROM HERE
    'If birth falls during day or during night.
    '(This is not native's real birth rather varsh phal beginning time)
    'See Punya Saham, Page-163 Tajik Neelkanthi
    sNightBirth = "NO"
    If FNR((dPlt_Vrs(2) - dPlt_Vrs(1)), 360) < 180 Then
        sNightBirth = "YES"
    End If
    Q = 0
    'dPlt(1) = 272: dPlt(2) = 114.42: dPlt(3) = 227.43: dPlt(4) = 194.53: dPlt(5) = 113.8: dPlt(6) = 203.13: dPlt(7) = 149.85: dPlt(8) = 316.92
    '1.
    Q = Q + 1
    sSaham(Q) = "PUNYA"
    dPlt1 = dPlt(3): dPlt2 = dPlt(2): Call Saham_Help(dPlt1, dPlt2): dPNY = dSahamTmp
    '2.
    Q = Q + 1
    sSaham(Q) = "VIDYA"
    'swap values
    dX = dPlt1: dY = dPlt2
    dPlt1 = dY: dPlt2 = dX: Call Saham_Help(dPlt1, dPlt2): dVDY = dSahamTmp
    '3.
    Q = Q + 1: sSaham(Q) = "YASH"
    dPlt1 = dPlt(6): dPlt2 = dPNY: Call Saham_Help(dPlt1, dPlt2): dYSH = dSahamTmp
    '4.
    Q = Q + 1: sSaham(Q) = "MAHATMYA"
    dPlt1 = dPNY: dPlt2 = dPlt(4): Call Saham_Help(dPlt1, dPlt2): dMHT = dSahamTmp
    '5.
    Q = Q + 1: sSaham(Q) = "ASHA"
    dPlt1 = dPlt(8): dPlt2 = dPlt(7): Call Saham_Help(dPlt1, dPlt2): sASH = "XX"      'E$ ???
    '6.
    Q = Q + 1: sSaham(Q) = "BHRATRI"
    dPlt1 = dPlt(6): dPlt2 = dPlt(8)
    If sNightBirth = "YES" Then
        dX = dPlt1: dY = dPlt2
        dPlt1 = dY: dPlt2 = dX
    End If
    Call Saham_Help(dPlt1, dPlt2)
    dBHR = dSahamTmp
    '7.
    Q = Q + 1: sSaham(Q) = "PITRI"
    dPlt1 = dPlt(8): dPlt2 = dPlt(2): Call Saham_Help(dPlt1, dPlt2): dPTR = dSahamTmp
    '8.
    Q = Q + 1: sSaham(Q) = "MATRI"
    dPlt1 = dPlt(3): dPlt2 = dPlt(7): Call Saham_Help(dPlt1, dPlt2): dMTR = dSahamTmp
    '9.
    Q = Q + 1: sSaham(Q) = "PUTAR"
    dPlt1 = dPlt(6): dPlt2 = dPlt(3): Call Saham_Help(dPlt1, dPlt2): dPTR = dSahamTmp
    '10.
    Q = Q + 1: sSaham(Q) = "JEEVA"
    dPlt1 = dPlt(8): dPlt2 = dPlt(6): Call Saham_Help(dPlt1, dPlt2): dJIV = dSahamTmp
    '11.
    Q = Q + 1: sSaham(Q) = "KARMA"
    dPlt1 = dPlt(4): dPlt2 = dPlt(5): Call Saham_Help(dPlt1, dPlt2): dKRM = dSahamTmp
    '12.
    Q = Q + 1: sSaham(Q) = "ROG"
    dPlt1 = dPlt(1): dPlt2 = dPlt(3): Call Saham_Help(dPlt1, dPlt2): dROG = dSahamTmp
    '13.
    Q = Q + 1: sSaham(Q) = "KALAH"
    dPlt1 = dPlt(6): dPlt2 = dPlt(4): Call Saham_Help(dPlt1, dPlt2): dKLH = dSahamTmp
    '14.
    Q = Q + 1: sSaham(Q) = "BANDHU"
    dPlt1 = dPlt(5): dPlt2 = dPlt(3): Call Saham_Help(dPlt1, dPlt2): dBND = dSahamTmp
    '15.
    Q = Q + 1: sSaham(Q) = "VANIK"
    dPlt1 = dPlt(3): dPlt2 = dPlt(5): Call Saham_Help(dPlt1, dPlt2): dVNK1 = dSahamTmp
    '16.
    Q = Q + 1: sSaham(Q) = "VIVAH"
    dPlt1 = dPlt(7): dPlt2 = dPlt(8): Call Saham_Help(dPlt1, dPlt2): dVIV = dSahamTmp
    '17.
    Q = Q + 1: sSaham(Q) = "SHRADHA"
    dPlt1 = dPlt(6): dPlt2 = dPlt(4): Call Saham_Help(dPlt1, dPlt2): dSRD = dSahamTmp
    '18.
    Q = Q + 1: sSaham(Q) = "VYAPAR"
    dPlt1 = dPlt(4): dPlt2 = dPlt(5)
    If sNightBirth = "YES" Then
        dX = dPlt1: dY = dPlt2
        dPlt1 = dY: dPlt2 = dX
    End If
    Call Saham_Help(dPlt1, dPlt2): dVPR = dSahamTmp
    '19.
    Q = Q + 1: sSaham(Q) = "SHATRU"
    dPlt1 = dPlt(4): dPlt2 = dPlt(8): Call Saham_Help(dPlt1, dPlt2): dSTRU = dSahamTmp
    '========================================================================
    'PRINTING OF VARSH PHAL STARTS FROM HERE
    Tx = Space(5) & sCompanyName
    Txt = "VARSH PHAL OF " & sNativeName
    tt (Space(45 - Len(Txt) / 2) & Txt)
    Txt = "(For year of age = " & Trim(CStr(iCompleted_Yrs + 1)) & ")"
    tt (Space(45 - Len(Txt) / 2) & Txt)
    iLen = Len(sBirthPlace): iLen = 45 - (iLen + 25 + 11 + 8) / 2
    tt (Space(iLen) & "Dt of birth : " & sBirthDt & " (" & Trim(sBirthTime) & ")" & "  Place : " & sBirthPlace)
    iLen = 40 - (Len("NAKSHATRA  (Janam/Varsh) = ") + Len(sNakNam_Birth) + 3 + Len(sNakNam_Vrs)) / 2
    tt (Space(iLen) & "NAKSHATRA  (Janam/Varsh) = " & sNakNam_Birth & " / " & sNakNam_Vrs)
    tt (Space(iSp) & "  GRAHA SPASTA       VARSHA DASA                    SAHAMS                    ")
    tt (Space(iSp) & "----------------  ----------------  ------------------------------------------")
    '----------------------------------------
    'To Calculate Muntha
    iMuntha = iFNR(iCompleted_Yrs + FNTGR(dPltS_Birth(1)) + 1, 12)
    If iMuntha = 0 Then iMuntha = 12
    iMuntha = iMuntha - 1
    sMunth = RAKV(dPltS_Birth(1))
    sMunth = Right("0" & CStr(iMuntha), 2) & Right(sMunth, 9)
    '----------------------------------------
    'Printing of Graha-Spasta, Mudda-Dasha, Sahams
    For iPlt = 1 To 9
        sPltNam(iPlt) = CStr(Choose(iPlt, "ASC", "SUN", "MON", "MAR", "MER", "JUP", "VEN", "SAT", "RAH", "KET"))
        If iPlt = 1 Then tt (Space(iLM) & "MUN" & Space(2) & sMunth & vbCrLf)
        Tx = Tx & Space(iLM) & sPltNam(iPlt) & Space(2) & RAKV(dPltS_Vrs(iPlt)) 'tt() undesirable here due to inbuilt-Newline i.e. chr(12)
        Tx = Tx & Space(2) & sDasa_End(iPlt) 'Mudda Dasha
        Tx = Tx & Space(2) & sSaham(iPlt * 2 - 1) & Space(2) & sSaham(iPlt * 2) & vbCrLf  'Sahams
    Next iPlt
    '----------------------------------------
    'TRIPATAKA VEDHA CHAKRA
    'Tajik Neelkanthi Triptaki (Teen Jhande i.e. 3 flags) Chakra, Page 439
    'Gat Varas sankhya men 1 jod kar 9 se bhag dene par shesh tulya rashi par janam kundali ke Chandrma ko
    'is sankhya tulya ki aage ki rashi men rakhna chahiye
    iAddNum2BirthRsi = (iCompleted_Yrs + 1) Mod 9
    If iAddNum2BirthRsi = 0 Then iAddNum2BirthRsi = 0 Else iAddNum2BirthRsi = iAddNum2BirthRsi - 1
    iRsi_in3Pataka(1) = FNTGR(dPltS_Birth(3) + 1 + iAddNum2BirthRsi) Mod 12
    If iRsi_in3Pataka(1) = 0 Then iRsi_in3Pataka(1) = 12
    'Gat varas sankhya men 1 jodne se usmen 4 ka bhag dene se jo shesh ho janam kundali ke grah rashiyon
    'ko us shesh sankhya tulya agrim rashi men Surya, Mangal, Budh, Guyru, Shukar aur Shani grahon ko
    'ukat triptaki chakar men sathan dena chahiye.
    'Janam ke vakri grah ko Tripataki chakar men shesh tulya prishath rashi men rakhna chahiye.
    iAddNum2BirthRsi = (iCompleted_Yrs + 1) Mod 4
    If iAddNum2BirthRsi = 0 Then iAddNum2BirthRsi = 0 Else iAddNum2BirthRsi = iAddNum2BirthRsi - 1
    For Z = 2 To 10
        iRsi_in3Pataka(Z) = FNTGR(dPltS_Birth(Z) + 1 + iAddNum2BirthRsi) Mod 12
        If iRsi_in3Pataka(Z) = 0 Then iRsi_in3Pataka(Z) = 12
    Next Z
    'Vedh is being counted Treating Lagan as Moon Rashi
    Lag = FNTGR(dPltS_Birth(1)) + 1
    iRsi_in3Pataka(3) = iRsi_in3Pataka(1)
'    For Z = 2 To 10
'        TPR(Z) = iRsi_in3Pataka(Z) 'Not to mix with iRsi_in3Pataka(z)
'    Next Z
'
'    For Z = 2 To 10
'        iRsi_in3Pataka(Z) = iFNR(TPR(Z) - FNTGR(dPltS_Birth(1)), 12)
'        If iRsi_in3Pataka(Z) = 0 Then iRsi_in3Pataka(Z) = 12
'    Next Z
'    '--------
    Sun = iRsi_in3Pataka(2): Mon = iRsi_in3Pataka(3): Mar = iRsi_in3Pataka(4): Mer = iRsi_in3Pataka(5): Jup = iRsi_in3Pataka(6)
    'Printing of Tri-Pataka Chakar
    iMonLgn_or_Lgn = Mon: Call TRI_PATAKA_VEDH          'To list planets making Vedha with Moon
    Txt = Space(10) & "In TRIPTAKA CHAKAR, Chander is having VEDHA with " & sTxt1 & vbCrLf
    iMonLgn_or_Lgn = 1: Call TRI_PATAKA_VEDH           'To list planets making Vedha with Lagan.
    'Txt = Txt & "                              Lagan is having VEDHA with " & sTxt1 & vbCrLf
    iMonLgn_or_Lgn = Mon: Call Tri_Pataka_Vedh_Mon_Lgn    'To list planets having conjunction with Moon
    Txt = Txt & "                              Chander is having conjunction with " & sTxt1 & vbCrLf
    iMonLgn_or_Lgn = 1: Call Tri_Pataka_Vedh_Mon_Lgn    'To list planets making conjunction with Lagan.
    'Txt = Txt & "                              Lagan is having conjunction with " & sTxt1 ' & vbCrLf
    Tx = Tx & Txt
    '---------------------------------------------------------------
    'Display of JANAM KUNDALI
    tt ("JANAM KUNDLI")
    'For use in Printing of Kundali
    Lag = iBirthRsi(1): Sun = iBirthRsi(2): Mon = iBirthRsi(3): Mar = iBirthRsi(4): Mer = iBirthRsi(5)
    Jup = iBirthRsi(6): Ven = iBirthRsi(7): Sat = iBirthRsi(8): Rah = iBirthRsi(9): Ket = iBirthRsi(10)
    tt (Print_Kundli_Sng)
    '---------------------------------------------------------------
    'Display of VARSHA KUNDALI
    tt ("VARSH KUNDLI")
    Lag = iVarshRsi(1): Sun = iVarshRsi(2): Mon = iVarshRsi(3): Mar = iVarshRsi(4): Mer = iVarshRsi(5)
    Jup = iVarshRsi(6): Ven = iVarshRsi(7): Sat = iVarshRsi(8): Rah = iVarshRsi(9): Ket = iVarshRsi(10)
    tt (Print_Kundli_Sng)
    '-------------------------------------------------------------------------
    'Calculation and printing of Harsh Bal etc (Tajak Neelkanthi, Page-158)
    '----Swoch Bal-----(Varsh Planet in own sign/sign of exaltation)
    For Z = 2 To 8
        Select Case Z
            Case 2: If iVarshRsi(2) = 1 Or iVarshRsi(2) = 5 Then SWB(Z) = 5
            Case 3: If iVarshRsi(3) = 2 Or iVarshRsi(3) = 4 Then SWB(Z) = 5
            Case 4: If iVarshRsi(4) = 1 Or iVarshRsi(4) = 8 Or iVarshRsi(4) = 10 Then SWB(Z) = 5
            Case 5: If iVarshRsi(5) = 3 Or iVarshRsi(5) = 6 Then SWB(Z) = 5
            Case 6: If iVarshRsi(6) = 4 Or iVarshRsi(6) = 9 Or iVarshRsi(6) = 12 Then SWB(Z) = 5
            Case 7: If iVarshRsi(7) = 2 Or iVarshRsi(7) = 7 Or iVarshRsi(7) = 12 Then SWB(Z) = 5
            Case 8: If iVarshRsi(8) = 7 Or iVarshRsi(8) = 10 Or iVarshRsi(8) = 11 Then SWB(Z) = 5
        End Select
    Next Z
    '---------Harsha Bala-- (If varsh planets placed in certain houses i.e.
    '                        Sun in 9, Mon in 3 and so on, it gets 5 marks)
    For Z = 2 To 8
        Select Case Z
            Case 2: If iHsOfPltVrs(Z) = 9 Then HB(Z) = 5
            Case 3: If iHsOfPltVrs(Z) = 3 Then HB(Z) = 5
            Case 4: If iHsOfPltVrs(Z) = 6 Then HB(Z) = 5
            Case 5: If iHsOfPltVrs(Z) = 1 Then HB(Z) = 5
            Case 6: If iHsOfPltVrs(Z) = 11 Then HB(Z) = 5
            Case 7: If iHsOfPltVrs(Z) = 5 Then HB(Z) = 5
            Case 8: If iHsOfPltVrs(Z) = 12 Then HB(Z) = 5
        End Select
    Next Z
    '--- Purush-Istri Bal
    For Z = 2 To 8
        If (Z = 2 Or Z = 4 Or Z = 6) And (iHsOfPltVrs(Z) = 4 Or iHsOfPltVrs(Z) = 5 Or iHsOfPltVrs(Z) = 6 Or iHsOfPltVrs(Z) = 10 Or iHsOfPltVrs(Z) = 11 Or iHsOfPltVrs(Z) = 12) Then PIB(Z) = 5
        If (Z = 3 Or Z = 5 Or Z = 7 Or Z = 8) And (iHsOfPltVrs(Z) = 1 Or iHsOfPltVrs(Z) = 2 Or iHsOfPltVrs(Z) = 3 Or iHsOfPltVrs(Z) = 7 Or iHsOfPltVrs(Z) = 8 Or iHsOfPltVrs(Z) = 9) Then PIB(Z) = 5
    Next Z
    '---------------Diwa Ratri Bal--- (If birth during day/night time. Not of Varsh)
    If FNR((dPlt_Birth(2) - dPlt_Birth(1)), 360) < 180 Then sNightBirth = "YES"
    For Z = 2 To 8
        If sNightBirth = "NO" And (Z = 2 Or Z = 4 Or Z = 6) Then DRB(Z) = 5
        If sNightBirth = "YES" And (Z = 3 Or Z = 5 Or Z = 7 Or Z = 8) Then DRB(Z) = 5
    Next Z
    '--- TOTAL BAL -----------
    For Z = 2 To 8
        B(Z) = HB(Z) + SWB(Z) + PIB(Z) + DRB(Z)
    Next Z
    '----------------------------------------
    'FIVE LORDS AND THEIR BAL/DRISTI
    'TRI_RASHIPATI:
    If sNightBirth = "YES" Then
        'IF VARSH LAGAN FALLS DURING NIGHT
        iTriRsiPati = CInt(Choose(iVarshRsi(1), 6, 3, 5, 4, 2, 7, 8, 7, 8, 4, 6, 3))
    Else
        'IF VARSH LAGAN FALLS DURING DAY
        iTriRsiPati = CInt(Choose(iVarshRsi(1), 2, 7, 8, 7, 6, 3, 5, 4, 8, 4, 6, 3))
    End If
    '========================================
    '-------Panch-Adhikari calculation
    RL(1) = 4: RL(2) = 7: RL(3) = 5: RL(4) = 3: RL(5) = 2
    RL(6) = 5: RL(7) = 7: RL(8) = 4: RL(9) = 6: RL(10) = 8
    RL(11) = 8: RL(12) = 6
    If sNightBirth = "YES" Then iSamayPati = 3 Else iSamayPati = 2 'Samaya-Pati
    iJanamLgnPati = FNTGR(iBirthRsi(1)) + 1
    If iJanamLgnPati = 13 Then iJanamLgnPati = iJanamLgnPati - 12
    iJanamLgnPati = RL(iJanamLgnPati) 'Janam-Lagan-Pati
    iVarshLgnPati = RL(iVarshRsi(1)) 'Varsh-Lagan-Pati
    iMunthaPati = RL(iMuntha) 'Muntha-Pati
    '----------------------------------------
    'DRISTI ON LAGAN
    For Z = 2 To 8
        If iHsOfPltVrs(Z) = 1 Or iHsOfPltVrs(Z) = 7 Then
            D7(Z) = 60
        ElseIf iHsOfPltVrs(Z) = 3 Then
            D7(Z) = 40
        ElseIf iHsOfPltVrs(Z) = 11 Then
            D7(Z) = 10
        ElseIf iHsOfPltVrs(Z) = 4 Or iHsOfPltVrs(Z) = 10 Then
            D7(Z) = 15
        ElseIf iHsOfPltVrs(Z) = 5 Or iHsOfPltVrs(Z) = 9 Then
            D7(Z) = 45
        Else
            D7(Z) = 0
        End If
    Next Z
    '========================================
    iLM = 5: I = 4
    iSp = 5
    'Printing OF BALAs
    tt (Space(iSp + 12) & "BAL SADHAN" & Space(33) & "PANCH-ADHIKARI")
    'tt (Space(iSp) & StrDup(36, "-") & Space(4) & StrDup(43, "-"))
    tt (Space(iSp + 8) & "SUR CHA MAN BUD GUR SHU SAN" & Space(8) & "Janam  Varash Muntha-  Trira-  Samyesh")
    tt (Space(iLM) & "Harash " & Qi(CStr(HB(2)), I) & Qi(CStr(HB(3)), I) & Qi(CStr(HB(4)), I) & Qi(CStr(HB(5)), I) & Qi(CStr(HB(6)), I) & Qi(CStr(HB(7)), I) & Qi(CStr(HB(8)), I) & Space(8) & "L.Pati L.pati thesh    sipati         ")
    tt (Space(iLM) & "Sawoch " & Qi(CStr(SWB(2)), I) & Qi(CStr(SWB(3)), I) & Qi(CStr(SWB(4)), I) & Qi(CStr(SWB(5)), I) & Qi(CStr(SWB(6)), I) & Qi(CStr(SWB(7)), I) & Qi(CStr(SWB(8)), I))
    Tx = Tx & "     " & StrDup(43, "-") & Chr(13)
    Tx = Tx & Space(iLM) & "Pur.Ist" & Qi(CStr(PIB(2)), I) & Qi(CStr(PIB(3)), I) & Qi(CStr(PIB(4)), I) & Qi(CStr(PIB(5)), I) & Qi(CStr(PIB(6)), I) & Qi(CStr(PIB(7)), I) & Qi(CStr(PIB(8)), I)
    Tx = Tx & "    " & Qi(sPltNam(iJanamLgnPati), I + 4) & Qi(sPltNam(iVarshLgnPati), I + 4) & Qi(sPltNam(iMunthaPati), I + 4) & Qi(sPltNam(iTriRsiPati), I + 4) & Qi(sPltNam(iSamayPati), I + 4) '& Qi(PIB(7), I) & Qi(PIB(8), I)
    tt (Space(iLM) & "Din-Rat" & Qi(CStr(DRB(2)), I) & Qi(CStr(DRB(3)), I) & Qi(CStr(DRB(4)), I) & Qi(CStr(DRB(5)), I) & Qi(CStr(DRB(6)), I) & Qi(CStr(DRB(7)), I) & Qi(CStr(DRB(8)), I))
    I = 4
    Tx = Tx & "    Bal " & Qi(CStr(B(iJanamLgnPati)), I) & Qi(CStr(B(iVarshLgnPati)), I + 4) & Qi(CStr(B(iMunthaPati)), I + 4) & Qi(CStr(B(iTriRsiPati)), I + 4) & Qi(CStr(B(iSp)), I + 4)
    tt(Space(iLM + 9) & StrDup(27, "-") & Chr(13))
    Tx = Tx & Space(iLM) & "Bal Yog" & Qi(CStr(B(2)), I) & Qi(CStr(B(3)), I) & Qi(CStr(B(4)), I) & Qi(CStr(B(5)), I) & Qi(CStr(B(6)), I) & Qi(CStr(B(7)), I) & Qi(CStr(B(8)), I)
    Tx = Tx & " Dristi " & Qi(CStr(D7(iJanamLgnPati)), I) & Qi(CStr(D7(iVarshLgnPati)), I + 4) & Qi(CStr(D7(iMunthaPati)), I + 4) & Qi(CStr(D7(iTriRsiPati)), I + 4) & Qi(CStr(D7(iSp)), I + 4)
    'tt (Space(iSp) & StrDup(36, "-") & Space(4) & StrDup(43, "-"))
    '========================================
    'End of 1st Page indicating Mathematical Part of Varsh Phal
    Call Print_NewPage
    tt ("...") 'Code to be searched for Change of font
    '========================================
    'Assignments for PHALADESH:
    iLM = 10  'Formatting of Text : Font size 10
    '-----------------------------------------------------------------------
    sDt_From = Format(dtVrsParves, "dd.MM.yyyy")
    'In the beginning 'From dt' will be Varsh_Date
    tt ("")
    'Preparing Varsh-Phal in Hindi, Punjabi or English font
        'Setting of default language as Hindi.
        If sFontName = "" Then sFontName = "Hindi"
        If sFontName = "Kundli" Then
            sDirectory = sFilePath & "\Text_H\Gochar\"
        ElseIf sFontName = "Asees" Then
            sDirectory = sFilePath & "\Text_P\Gochar\"
        ElseIf sFontName = "Courier New" Then
            sDirectory = sFilePath & "\Text_E\Gochar\"
        End If
    'Periodicity of Mudda Dasha for Dashapaties has been calculated above
    'It is displayed hereunder
    '@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@
    For iMudDasa = 1 To 9
        iDasaCount = iVrs_DasaLrd_Num + iMudDasa - 1
        If iDasaCount > 9 Then iDasaCount = iDasaCount - 9
        iDasaCount = iDasaLrdYr(iDasaCount)
        sDt_Upto = Right(sDasa_End(iMudDasa), 10)
        sDasaPati = Left(sDasa_End(iMudDasa), 3)
        'Tx = Tx & vbCrLf
        sTo = Right(sDasa_End(iMudDasa), 10)
        sMuddaDasha = Left(sDasa_End(iMudDasa), 3)
        '----------------------------------------------------------------------------
        'Conversion from English to Hindi or Punjabi
        If sFontName = "Kundli" Then
            sDt_From = Replace(sDt_From, ".", "-") & " ls " 'Falan Tithi Se
            sTo = Replace(sTo, ".", "-")
            sTo = sTo & " rd % o" & Chr(34) & "kZ n'kk " 'Falan Tithi Tak: Varsh Dasha '
            sMuddaDasha = English2Hindi(sMuddaDasha)
            '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
        ElseIf sFontName = "Asees" Then
            sDt_From = Replace(sDt_From, ".", "^") & " s'A "
            sTo = Replace(sTo, ".", "^")
            sTo = sTo & " se L toP dPk " 'Tak: Varsh Dasha '
            sMuddaDasha = English2Punjabi(sMuddaDasha)
        End If
        '----------------------------------------------------------------------------
        tt (sDt_From & sTo & sMuddaDasha)
        sDt_From = Right(sDasa_End(iMudDasa), 10) 'Extract from basic variable of English font
'        Txt = "SUR1SRCHN2CNMAN3MGBUD4BDGUR5GRSUK6SKSAN7SNRAH8RHKET9KT" '1 should mean 2 i.e. Sun, so added '+1' below
        Txt = "SUR1SUNCHN2MONMAN3MARBUD4MERGUR5JUPSUK6VENSAN7SATRAH8RAHKET9KET"
        iX = InStr(Txt, sDasaPati) 'SUR1SR, 1SR will be 2SR
        sFileName = Mid(Txt, iX + 4, 3) 'SR, CN etc.
        iY = CInt(Mid(Txt, iX + 3, 1)) + 1 'Planet Number 2 thru 10
        Txt = Trim(CStr(iHsOfPltVrs(iY))) 'House occupied by planet
        sFileName = sFileName & "-" & Txt
        '---------------------------------------------------------------
        If EntryForm().Opt_Font_E.Checked Then
            sCol = "Gochar_Read_E"
        ElseIf EntryForm().Opt_Font_H.Checked Then
            sCol = "Gochar_Read_H"
        ElseIf EntryForm().Opt_Font_P.Checked Then
            sCol = "Gochar_Read_P"
        End If
        '---------------------------------------------------------------
'        sFileName = sFileName & Mid(Txt, iX + 4, 2) & "-" & Txt '& ".Txt" 'Name of Text file e.g. SR1......KT12
'            Gochar_Read_E
        sSqlQuery = "Select * from Plt9xHs12_Reading  where Plt_Hs_Num ='" & sFileName & "'"
        rsPlaceSub.OpenQ(sSqlQuery)
        tt (rsPlaceSub.Field(sCol))
        rsPlaceSub.Close()
        tt ("")
    Next iMudDasa
    '@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@
End Sub
Private Sub Saham_Help(dX1, dY1)
    'This is supporting program for calculating SAHAMs (suffixed by "+Lagan"  only.)
    Dim iAA As Integer
    If sNightBirth = "YES" Then
        dX = dX1
        dY = dY1
        dX1 = dY
        dY1 = dX
    End If
    If FNR(dX1 - dY1, 360) < FNR(dX1 - dPlt_Vrs(1), 360) Then iAA = 30 Else iAA = 0
    dSahamTmp = FNR(dX1 - dY1 + dPlt_Vrs(1) + iAA, 360)
    sSaham(Q) = Left(sSaham(Q) & Space(8), 8) 'To Form a one-line string for printing
    sSaham(Q) = sSaham(Q) & " " & RAKV(FNQ(dSahamTmp))
End Sub
Private Sub TRI_PATAKA_VEDH()
    Dim iC As Integer, iPlt As Integer
    iC = 0
    For iPlt = 2 To 10
        If iPlt = 3 Then GoTo Read_Next_Rec
            Select Case iMonLgn_or_Lgn
                Case 1: If iRsi_in3Pataka(iPlt) = 4 Or iRsi_in3Pataka(iPlt) = 7 Or iRsi_in3Pataka(iPlt) = 10 Then iC = iC + 1: sTxt1 = sPltNam(iPlt) + " "
                Case 2: If iRsi_in3Pataka(iPlt) = 3 Or iRsi_in3Pataka(iPlt) = 6 Or iRsi_in3Pataka(iPlt) = 9 Then iC = iC + 1: sTxt1 = sPltNam(iPlt) + " "
                Case 3: If iRsi_in3Pataka(iPlt) = 2 Or iRsi_in3Pataka(iPlt) = 8 Or iRsi_in3Pataka(iPlt) = 11 Then iC = iC + 1: sTxt1 = sPltNam(iPlt) + " "
                Case 4: If iRsi_in3Pataka(iPlt) = 1 Or iRsi_in3Pataka(iPlt) = 7 Or iRsi_in3Pataka(iPlt) = 10 Then iC = iC + 1: sTxt1 = sPltNam(iPlt) + " "
                Case 5: If iRsi_in3Pataka(iPlt) = 6 Or iRsi_in3Pataka(iPlt) = 9 Or iRsi_in3Pataka(iPlt) = 12 Then iC = iC + 1: sTxt1 = sPltNam(iPlt) + " "
                Case 6: If iRsi_in3Pataka(iPlt) = 2 Or iRsi_in3Pataka(iPlt) = 5 Or iRsi_in3Pataka(iPlt) = 11 Then iC = iC + 1: sTxt1 = sPltNam(iPlt) + " "
                Case 7: If iRsi_in3Pataka(iPlt) = 1 Or iRsi_in3Pataka(iPlt) = 4 Or iRsi_in3Pataka(iPlt) = 10 Then iC = iC + 1: sTxt1 = sPltNam(iPlt) + " "
                Case 8: If iRsi_in3Pataka(iPlt) = 3 Or iRsi_in3Pataka(iPlt) = 9 Or iRsi_in3Pataka(iPlt) = 12 Then iC = iC + 1: sTxt1 = sPltNam(iPlt) + " "
                Case 9: If iRsi_in3Pataka(iPlt) = 2 Or iRsi_in3Pataka(iPlt) = 5 Or iRsi_in3Pataka(iPlt) = 8 Then iC = iC + 1: sTxt1 = sPltNam(iPlt) + " "
                Case 10: If iRsi_in3Pataka(iPlt) = 1 Or iRsi_in3Pataka(iPlt) = 4 Or iRsi_in3Pataka(iPlt) = 7 Then iC = iC + 1: sTxt1 = sPltNam(iPlt) + " "
                Case 11: If iRsi_in3Pataka(iPlt) = 3 Or iRsi_in3Pataka(iPlt) = 6 Or iRsi_in3Pataka(iPlt) = 12 Then iC = iC + 1: sTxt1 = sPltNam(iPlt) + " "
                Case 12: If iRsi_in3Pataka(iPlt) = 5 Or iRsi_in3Pataka(iPlt) = 8 Or iRsi_in3Pataka(iPlt) = 11 Then iC = iC + 1: sTxt1 = sPltNam(iPlt) + " "
            End Select
Read_Next_Rec:
    Next iPlt
'    For iPlt = 2 To 10
'        If iPlt = 3 Then GoTo Read_Next_Rec
'            If iMonLgn_or_Lgn = 1 And (iRsi_in3Pataka(iPlt) = 4 Or iRsi_in3Pataka(iPlt) = 7 Or iRsi_in3Pataka(iPlt) = 10) Then iC = iC + 1: sTxt1 = sPltNam(iPlt) + " "
'            If iMonLgn_or_Lgn = 2 And (iRsi_in3Pataka(iPlt) = 3 Or iRsi_in3Pataka(iPlt) = 6 Or iRsi_in3Pataka(iPlt) = 9) Then iC = iC + 1: sTxt1 = sPltNam(iPlt) + " "
'            If iMonLgn_or_Lgn = 3 And (iRsi_in3Pataka(iPlt) = 2 Or iRsi_in3Pataka(iPlt) = 8 Or iRsi_in3Pataka(iPlt) = 11) Then iC = iC + 1: sTxt1 = sPltNam(iPlt) + " "
'            If iMonLgn_or_Lgn = 4 And (iRsi_in3Pataka(iPlt) = 1 Or iRsi_in3Pataka(iPlt) = 7 Or iRsi_in3Pataka(iPlt) = 10) Then iC = iC + 1: sTxt1 = sPltNam(iPlt) + " "
'            If iMonLgn_or_Lgn = 5 And (iRsi_in3Pataka(iPlt) = 6 Or iRsi_in3Pataka(iPlt) = 9 Or iRsi_in3Pataka(iPlt) = 12) Then iC = iC + 1: sTxt1 = sPltNam(iPlt) + " "
'            If iMonLgn_or_Lgn = 6 And (iRsi_in3Pataka(iPlt) = 2 Or iRsi_in3Pataka(iPlt) = 5 Or iRsi_in3Pataka(iPlt) = 11) Then iC = iC + 1: sTxt1 = sPltNam(iPlt) + " "
'            If iMonLgn_or_Lgn = 7 And (iRsi_in3Pataka(iPlt) = 1 Or iRsi_in3Pataka(iPlt) = 4 Or iRsi_in3Pataka(iPlt) = 10) Then iC = iC + 1: sTxt1 = sPltNam(iPlt) + " "
'            If iMonLgn_or_Lgn = 8 And (iRsi_in3Pataka(iPlt) = 3 Or iRsi_in3Pataka(iPlt) = 9 Or iRsi_in3Pataka(iPlt) = 12) Then iC = iC + 1: sTxt1 = sPltNam(iPlt) + " "
'            If iMonLgn_or_Lgn = 9 And (iRsi_in3Pataka(iPlt) = 2 Or iRsi_in3Pataka(iPlt) = 5 Or iRsi_in3Pataka(iPlt) = 8) Then iC = iC + 1: sTxt1 = sPltNam(iPlt) + " "
'            If iMonLgn_or_Lgn = 10 And (iRsi_in3Pataka(iPlt) = 1 Or iRsi_in3Pataka(iPlt) = 4 Or iRsi_in3Pataka(iPlt) = 7) Then iC = iC + 1: sTxt1 = sPltNam(iPlt) + " "
'            If iMonLgn_or_Lgn = 11 And (iRsi_in3Pataka(iPlt) = 3 Or iRsi_in3Pataka(iPlt) = 6 Or iRsi_in3Pataka(iPlt) = 12) Then iC = iC + 1: sTxt1 = sPltNam(iPlt) + " "
'            If iMonLgn_or_Lgn = 12 And (iRsi_in3Pataka(iPlt) = 5 Or iRsi_in3Pataka(iPlt) = 8 Or iRsi_in3Pataka(iPlt) = 11) Then iC = iC + 1: sTxt1 = sPltNam(iPlt) + " "
'Read_Next_Rec:
'    Next iPlt
    If iC = 0 Then sTxt1 = "NO PLANET."
End Sub
Private Sub Tri_Pataka_Vedh_Mon_Lgn()
    'YUTI WITH CHANDER/LAGAN ---------------
    Dim Y As Integer, C As Integer, iMonLgn_or_Lgn As Integer, iRsi_in3Pataka(10) As Integer
    C = 0
    For Y = 2 To 10
        If Y <> 3 Then
            If iMonLgn_or_Lgn = 1 And iRsi_in3Pataka(Y) = 1 Then C = C + 1: sTxt1 = sPltNam(Y) + " "
            If iMonLgn_or_Lgn = 2 And iRsi_in3Pataka(Y) = 2 Then C = C + 1: sTxt1 = sPltNam(Y) + " "
            If iMonLgn_or_Lgn = 3 And iRsi_in3Pataka(Y) = 3 Then C = C + 1: sTxt1 = sPltNam(Y) + " "
            If iMonLgn_or_Lgn = 4 And iRsi_in3Pataka(Y) = 4 Then C = C + 1: sTxt1 = sPltNam(Y) + " "
            If iMonLgn_or_Lgn = 5 And iRsi_in3Pataka(Y) = 5 Then C = C + 1: sTxt1 = sPltNam(Y) + " "
            If iMonLgn_or_Lgn = 6 And iRsi_in3Pataka(Y) = 6 Then C = C + 1: sTxt1 = sPltNam(Y) + " "
            If iMonLgn_or_Lgn = 7 And iRsi_in3Pataka(Y) = 7 Then C = C + 1: sTxt1 = sPltNam(Y) + " "
            If iMonLgn_or_Lgn = 8 And iRsi_in3Pataka(Y) = 8 Then C = C + 1: sTxt1 = sPltNam(Y) + " "
            If iMonLgn_or_Lgn = 9 And iRsi_in3Pataka(Y) = 9 Then C = C + 1: sTxt1 = sPltNam(Y) + " "
            If iMonLgn_or_Lgn = 10 And iRsi_in3Pataka(Y) = 10 Then C = C + 1: sTxt1 = sPltNam(Y) + " "
            If iMonLgn_or_Lgn = 11 And iRsi_in3Pataka(Y) = 11 Then C = C + 1: sTxt1 = sPltNam(Y) + " "
            If iMonLgn_or_Lgn = 12 And iRsi_in3Pataka(Y) = 12 Then C = C + 1: sTxt1 = sPltNam(Y) + " "
        End If
    Next Y
    If C = 0 Then sTxt1 = "NO PLANET."
End Sub
Private Function English2Hindi(ByVal sTxt As String) As String
    Select Case sTxt
        Case "KET": sTxt = "dsrq"
        Case "SUK": sTxt = "'kqØ"
        Case "SUR": sTxt = "lw;Z"
        Case "CHN": sTxt = "paæek"
        Case "MAN": sTxt = "eaxy"
        Case "RAH": sTxt = "jkgq"
        Case "GUR": sTxt = "xq#"
        Case "SAN": sTxt = "'kfu"
        Case "BUD": sTxt = "cq/k"
    End Select
    English2Hindi = sTxt
End Function
Private Function English2Punjabi(ByVal sTxt As String) As String
    Select Case sTxt
        Case "KET": sTxt = "e/s{"
        Case "SUK": sTxt = "P[Zeo"
        Case "SUR": sTxt = ";{oi"
        Case "CHN": sTxt = "uzdowk"
        Case "MAN": sTxt = "wzrb"
        Case "RAH": sTxt = "okj{"
        Case "GUR": sTxt = "fpqj;gsh"
        Case "SAN": sTxt = "PBh"
        Case "BUD": sTxt = "p[ZX"
    End Select
    English2Punjabi = sTxt
End Function
Function Qi(ByVal Txt As String, ByVal Times As Integer) As String
    'Equal Spacing of items/strings to print a Table using Strings.
    Qi = Right(Space(Times) & Txt, Times)
End Function
    Private Function EntryForm() As aData_Entry
        Return Application.OpenForms.OfType(Of aData_Entry)().FirstOrDefault()
    End Function
End Module
