' VB6: tTodayzKaalShudhi.bas
Public Module tTodayzKaalShudhi
    'Gen variables
    Dim dW As Double, dZ As Double
    Dim iW As Integer, iData(10) As Integer
    Dim sData1(12) As String, sData2(12) As String
    Dim sResult As String = ""
    'Basic Dt-Time-Place variables
    Dim dtMuhurtaDate As Date
    Dim dMuhurtaTime As Double
    Dim sSunRise_Or_GivenTime As String = ""
    'Muhurat related variables
    Dim sMuhuratDoshaManual As String = ""
    Dim sDishaShoolV As String = "" 'Disha Shool for Vaar
    Dim sKalaVaasV As String = "" 'Kaal Vaas for Vaar
    Dim sDohadV As String = "" 'Vara Dohad
    Dim sDohadT As String = "" 'Tithi Dohad
    Dim sDohadN As String = "" 'Nakshatra Dohad
    Dim sYatraMuhT As String = "" 'Yatra Muhuhurat Tithi
    Dim sYatraAshubhGhatiN As String = "" 'Yatra Ashubh Ghati for Nakshatar
    Dim sYatraAshubhKaalN As String = "" 'Yatra AshubhKaal for Nakshatar
    Dim sYatraDigDwarN As String = "" 'Yatra DigDwar for Nakshatar
    Dim sDishaShoolN As String = "" 'Disha Shool of Nakshatra
    Dim iDagdhLgn1T As Integer 'Dagdh Lagan Tithi - 1st    As per Muhurta Chintamani/Page-24
    Dim iDagdhLgn2T As Integer 'Dagdh Lagan Tithi - 2nd
    Dim sDagdhaMT As String = "" ' Dagdh Tithi for months
    Dim sYoginiVasaT As String = "" 'Yogini Vaas for Tithi
    Dim iVisGhatiN As Integer 'Vish Ghati for Nakshatar
    Dim sShunyaRashi As String = ""
    'Astronomical variables
    Dim dJDF_C  As Double, dJDF1  As Double
    Dim dPlt_C(12)  As Double, dAyanamsa1 As Double
    Dim dPlt_B(12) As Double 'Longitudes of planets at time of Birth
    Dim dLTP_C(10) As Double, dDCL_C(10) As Double
    Dim iVM_C(8) As Integer, iUA_C(8) As Integer
    Dim dSunNrn, dMonNrn As Double
    Dim dPlt1(3), dPlt2(3) As Double
    Dim iHsOfPlt(10) As Integer
    Dim dTit, dNak, dYog, dTitBukKla, dNakBukKla, dYogBukKla As Double
    Dim iRsi_B(10) As Integer, iRsi_C(10) As Integer
    'Sunrise Time Panchang variables
    Dim dSunRiseTimeNxt As Double, dJDFsrNxt As Double
    Dim dDinmaan As Double, dRatriMaan As Double, dArdhRatri As Double
    Dim dSunSyn As Double, dMonSyn As Double
    Dim d8thPartOfDay As Double, d8thPartOfNgt As Double
    'Measurement of Time (Year, Half-year, 2-months, month, fortnight)
    Dim iSaurMonthNum As Integer, iSunSynNum As Integer, iEngMonthNum As Integer
    Dim iVikramSamvat As Integer, iSakaSamvat As Integer, iEngYear As Integer
    Dim sGolaNam As String = "", sAyanNam As String = "", sRituNam As String = "", sPksNam As String = ""
    Dim sChanderMonthName As String = ""
    'Tithi
    Dim dTitBukGP As Double, dTitBogGP As Double, dTitKulGP As Double
    Dim iTithiNum As Integer, iTit16 As Integer
    Dim sTithiNam As String = ""
    'Nakshatra
    Dim dNakBukGP As Double, dNakBogGP As Double, dNakKulGP As Double
    Dim iNakNum As Integer
    Dim iNakExcAbhijit(10) As Integer, iNakIncAbhijit(10) As Integer
    Dim iNakExcAbhijit_B(10) As Integer, iNakIncAbhijit_B(10) As Integer
    Dim sNakNam As String = ""
    'Yoga (Moon+Sun)
    Dim dYogBukGP As Double, dYogBogGP As Double, dYogKulGP As Double
    Dim iYogNum As Integer
    Dim sYogNam As String = ""
    'Karan
    Dim dKrnBukGP As Double, dKrnBogGP As Double, dKrnKulGP As Double
    Dim iKrnNum As Integer
    Dim sKrnNam As String = ""
    'Misc
    Dim sTitFromToTm As String = "", sNakFromToTm As String = "", sYogFromToTm As String = "", sKrnFromToTm As String = "", sDosha As String = ""
Public Sub TodayzKaalShudhiMain(ByVal sOptionMain As String, ByVal sOptionSub As String)
    'Attempt is made to cover all Muhurtas given in available Hindu Texts (Granthas)
    'Muhurta Chintamani & Muhurta Ganpati are base Granthas.
    'Items found in Martand Panchang, Devi Dyalu Panchang are also taken.
    'Original coded in GWBASIC around 1995. Converted in to VB6
    'Major part coded in May-2012.  Previous converted/modifed in Mar-2012
    'Converted into VB6 during March, 2013
    'PURPOSE:Janam Kundali ke anusaar koi muhurat nikalana (Janam ke grah spasat aur nakshatar alag store kar liye gaye hain)
    '        Iske ilaava kisi din vishesh ki Panchang Shudhi nikalana aur
    '        kisi vishesh karya ke liye shubh muhurat nikalana
    'INPUT:  Native's birth data i.e. dLatt, dLong, dTimeZone, Summer Time, Country
    'TODO YEARLY: On availability of New-year's Panchang, required data is to be entered (up to Dec. of every calendar year). ???MR
    Dim sTimeForMuhurat As String = ""
    '-----------------------------------------------------------------
    'Default Settings
    iSp = 7
    iLM = 15
    iLnl = 64 'Line Length achieved as per hit and trial method
    Tx = ""
    '================================================================
    'PROCESSING OF BIRTH TIME OBJECTS
    '(Janam ke grah spasat aur nakshatar alag store kar liye gaye hain.
    ' Gender and other elements are not required)
    'Storing Birth Data obtained from module named aBasic_Astronomy.
    For Z = 1 To 12
        dPlt_B(Z) = dPlt(Z)
    Next Z
    '0=Ayanamsa, 1=Lagna, 2-10=Sun to Sat, 11=MC, 12=True Rahu
    'Below data need not be stored
    'dLatt, dLong, dTimeZone, sCountry, sSummerTime
    '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    'Calculation of Birth Time Nakshatras of 9 planets
    'As 27 Nakshatras and also as 28 Nakshatras
    For Z = 1 To 10
        sPltNam(Z) = CStr(Choose(Z, "Lagna", "Suraj", "Chandra", "Mangla", "Budha", "Guru", "Shukra", "Shani", "Rahu", "Ketu"))
        'Number of Nakshatra occupied by each planet, excluding ABHIJIT
        Txt = Cal_Nak_N_Charan(dPlt_B(Z)) '"23,4"
        iNakExcAbhijit_B(Z) = Left(Txt, InStr(Txt, ",") - 1)
        'Number of Nakshatra occupied by each planet, including ABHIJIT
        If iNakExcAbhijit_B(Z) >= 22 Then
            iNakIncAbhijit_B(Z) = iNakExcAbhijit_B(Z) + 1
        Else
            iNakIncAbhijit_B(Z) = iNakExcAbhijit_B(Z)
        End If
        If dPlt_B(Z) >= 276 And dPlt_B(Z) <= 280.8888889 Then
            iNakIncAbhijit_B(Z) = 22
        End If
        'Rashi Number of birth Lagna & planets
        iRsi_B(Z) = FNTGR(FNQ(dPlt_B(Z))) + 1
    Next Z
    'Storage of Birth objects ends here
    '================================================================
    'PROCESSING OF CURRENT PANCHANG-OBJECTS
    'BY DEFAULT, Date has been taken as System-Date (Current Date)
    'BY CHOICE, date for next 60 days can be selected because
    'some data i.e. Ashubh periods are to be entered from New Year Panchang which is upto March-next year.
    '--------------------------------------------------------
    'CALCULATION OF INDISPENSABLE TODAY'S SUNRISE TIME PANCHANG
    'PLACE HANDLING BEGINS (Especially required for Sunrise Time Panchang)
    Txt = MuhForm().Cmb_Place.Text
    If Txt = "" Or InStr(Txt, ",") = 0 Then
        MsgBox ("Please click 'Place' from drop down List")
        Exit Sub
        MuhForm().Show()
    End If
    ReDim Preserve sData(6)
    Call String_Builder(Txt, ",")
    sBirthPlace = sData(1)
    sCountry = sData(2)
    dLatt = FNDG(Val(sData(3)))
    dLong = FNDG(Val(sData(4)))
    dTimeZone = FNDG(Val(sData(5)))
    sSummerTime = sData(6)
    If sCountry <> "INDIA" Then
        MsgBox ("Not valid for Places outside India, Calculate manually")
        MuhForm().Show()
        Exit Sub
    End If
    '-----------------------------------------------------------------
    'TODAY'S DATE AND DUMMY TIME AS '10' FOR OBTAINING SUNRISE TIME (Globally sunrise is before 10 am)
    'dtMuhurtaDate = Date
    Txt = MuhForm().Txt_DtFromOnMuhurat.Text
    dtMuhurtaDate = DateSerial(Right(Txt, 4), Mid(Txt, 4, 2), Left(Txt, 2))
    dtBirth = dtMuhurtaDate 'For use in FnPanchang
    'To Calculate Julian Days with fraction of day
    dJDF_C = DT2JDF(dtMuhurtaDate, 10, dTimeZone, sCountry, sSummerTime)
    '(Dummy figure '10 hours' for dTimeMuhurat has been written to get Sunrise
    'as globally sunrise is before 10 am. SUNRISE TIME PANCHANG/MUHURATA is tobe obtained.)
    '-----------------------------------------------------------------
    'Calculation of next day's Sunrise Time
    Call SunRiseSetTimeZST(dJDF_C + 1, dLatt, dLong, dTimeZone, sSummerTime)
    dSunRiseTimeNxt = dData(0)
    dJDFsrNxt = dData(2)
    '-----------------------------------------------------------------
    'Sun Rise Time & Sunrise time JD with Fraction of time for use of SUNRISE TIME PANCHANG
    Call SunRiseSetTimeZST(dJDF_C, dLatt, dLong, dTimeZone, sSummerTime)
    dSunRiseTime = dData(0)
    dSunSetTime = dData(1)
    dJDFsr = dData(2)
    dJDFss = dData(3)
    dDinmaan = dSunSetTime - dSunRiseTime
    dRatriMaan = 24 - dDinmaan
    d8thPartOfDay = dDinmaan / 8
    d8thPartOfNgt = dRatriMaan / 8
    sSunRiseTime = Kla(FNDM(dSunRiseTime))
    sSunSetTime = Kla(FNDM(dSunSetTime))
    dMuhurtaTime = dSunRiseTime
    Call Todayz_Panchang(dJDFsr, 10, dLong, dLatt, dTimeZone, sSummerTime)
    '-----------------------------------------------------------------
    'Hindu Vara
    iVaarAnkHindu = dJDFsr Mod 7 + 1
    sVaarHindu = Choose(iVaarAnkHindu, "Ravi", "Som", "Mangal", "Budh", "Guru", "Shukar", "Shani") & "vaar"
    'All Doshas entered from Yearly-Panchang in Function named 'Muhurat_Dosha_Manual(Date)
    'It is to be displayed at the end of every sub option when called separately.
    '-----------------------------------------------------------------
    'DISPLAY OF PANCHANG OBJECTS (originally created for Webpage)
    tt ("HINDU DRIK PANCHANG FOR " & dtMuhurtaDate & " FOR " & sBirthPlace & " (" & sCountry & ")")
    tt ("")
    tt (Ql("Shaka    Samvat", iLM) & CStr(iSakaSamvat))
    tt (Ql("Saur Vikram "" ", iLM) & CStr(iVikramSamvat))
    If sChanderMonthName <> "" Then 'In case, yearly Panchang is not copied manually
        tt (Ql("Chander Maas", iLM) & sChanderMonthName)
    Else
        tt (Ql("Saur Maas", iLM) & sSaurMonthName)
    End If
    tt (Ql("Pakash", iLM) & sPksNam)
    tt (Ql("Drik Ayan", iLM) & sAyanNam)
    tt (Ql("Drik Gola", iLM) & sGolaNam)
    tt (Ql("Drik Ritu", iLM) & sRituNam)
    tt (Ql("Date", iLM) & Format(dtMuhurtaDate, "ddddd"))
    tt (Ql("Tithi", iLM) & sTithiNam & " (" & sTitFromToTm & ")")
    tt (Ql("Hindu Vaar", iLM) & Choose(iVaarAnkHindu, "Ravi", "Som", "Mangal", "Budh", "Guru", "Shukar", "Shani") & "vaar")
    tt (Ql("Hindu rise/set: ", iLM) & "Sun Rise: " & Trim(sSunRiseTime) & " Hr., " & "Sun Set: " & Trim(sSunSetTime) & " Hr.")
    tt (Ql("Nakshatar", iLM) & sNakNam & " (" & sNakFromToTm & ")")
    tt (Ql("Yoga", iLM) & sYogNam & " (" & sYogFromToTm & ")")
    tt (Ql("Karan", iLM) & sKrnNam & " (" & sKrnFromToTm & ")")
    '=====================================================================================
    'Required Date and Time for Selection of Muhurat (Default is Today's date)
    Txt = MuhForm().Txt_DtFromOnMuhurat.Text
    dtMuhurtaDate = DateSerial(Right(Txt, 4), Mid(Txt, 4, 2), Left(Txt, 2))
    'dtBirth = dtMuhurtaDate 'Perhaps duplicacy, ??? MR
    '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    'JULIAN DAYS WITH FRACTION OF TIME
    'Muhuratas to be searched at Sun Rise Time or at Time required by user
    If MuhForm().chkSunRiseTimeMuh.Checked Then
        dMuhurtaTime = dSunRiseTime 'Default time was set at 10AM
    Else
        sTimeForMuhurat = MuhForm().Txt_TimeForMuhurat.Text
        dMuhurtaTime = FNDG(sTimeForMuhurat)
    End If
    dJDF_C = DT2JDF(dtMuhurtaDate, dMuhurtaTime, dTimeZone, sCountry, sSummerTime)
    '-----------------------------------------------------------------
    'Current/Required day's Longitudes etc. of Planets
    Call PlanetsLongLattDeclRet(dJDF_C)
    For Z = 1 To 10
        dPlt_C(Z) = dPlt(Z)
        If Z >= 4 And Z <= 8 Then iVM_C(Z) = iVM(Z)
        dLTP_C(Z) = dLTP(Z)
        dDCL_C(Z) = dDCL(Z)
        'Number of Nakshatra occupied by each planet, excluding ABHIJIT
        Txt = Cal_Nak_N_Charan(dPlt_C(Z)) '"23,4"
        iNakExcAbhijit(Z) = Left(Txt, InStr(Txt, ",") - 1)
        'Number of Nakshatra occupied by each planet, including ABHIJIT
        If iNakExcAbhijit(Z) >= 22 Then
            iNakIncAbhijit(Z) = iNakExcAbhijit(Z) + 1
        Else
            iNakIncAbhijit(Z) = iNakExcAbhijit(Z)
        End If
        If dPlt_C(Z) >= 276 And dPlt_C(Z) <= 280.8888889 Then
            iNakIncAbhijit(Z) = 22
        End If
        iRsi_C(Z) = FNTGR(FNQ(dPlt_C(Z))) + 1 'Rashi of current Planets
        iHsOfPlt(Z) = iFNR(iRsi_C(Z) - iRsi_C(1), 12) + 1 'House of planet
    Next Z
    iRsi_C(3) = FNTGR(FNQ(dPlt_C(3))) + 1 'Shorten the Code
    '------------------------------------------------------------
    'SIDEREAL TIME, ASCENDANT AND MC (Medium Coeli OR mid-heaven)
    '(Sampatik Kaal, Lagan spasta & Dasham Bhav Spasta)
    Call ST_Lagn_Dasam(dJDF_C, dLatt, dLong)
    dSiderealTime = dData(0)
    dPlt_C(1) = dData(1)
    iRsi_C(1) = FNTGR(FNQ(dPlt_C(1))) + 1 'Rashi of current Planets
'    '-----------------------------------------------------------------
'
'    'CURRENT UDAY-ASTHA OF PLANETS ???MR
'    If dtMuhurtaDate < #1/1/1950# Then
'        MsgBox ("Permission not granted before 1-Jan-1950")
'    Else
'        iUA_C = Uday_Astha(dJDF_C, dPlt_C)
'    End If
'    '=================================================================
    Dim sVakriMargiNames As String = ""
    Dim sUdayAsthaNames As String = ""
    'Filling text-values of Vakri-Margi & Uday-Astha Labels.
'    '@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@
'    For Z = 4 To 8
'        Txt = CStr(Choose(Z, "", "", "", " Mar", " Mer", " Jup", " Ven", " Sat"))
'        If iVM_C(Z) = 1 Then sVakriMargiNames = sVakriMargiNames & Txt
'        If iUA_C(Z) = 1 Then sUdayAsthaNames = sUdayAsthaNames & Txt
'    Next Z
'    '@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@
'
'    If sVakriMargiNames <> "" Then
'        lblVakriMargi.Text = sVakriMargiNames
'    Else
'        lblVakriMargi.Text = "No planet is Vakri"
'    End If
'
'    If sUdayAsthaNames <> "" Then
'        lblUdayAstha.Text = sUdayAsthaNames
'    Else
'        lblUdayAstha.Text = "No planet is Astha"
'    End If
'    '--------------------------------------------------------
'
'    'GOCHAR KUNDLI
'    Txt1 = Format(dtMuhurtaDate, "dd-MMM-yyyy") & " " & Format(dtMuhurtaDate, "ddddd")
'
'    If sSunRise_Or_GivenTime = "SunRiseTimePanchang" Then
'        Txt = "GOCHAR KUNDLI (" & Txt1 & " at Sun Rise Time: " & Kla(FNDM(dMuhurtaTime)) & " hours)"
'    Else
'        Txt = "GOCHAR KUNDLI (" & Txt1 & " at required Time: " & Kla(FNDM(dMuhurtaTime)) & " hours)"
'    End If
'
'    Data4Kundli_sng = Txt & "," & iRsi_C(1) & '      "," & iRsi_C(2) & "," & iRsi_C(3) & "," & iRsi_C(4) & '      "," & iRsi_C(5) & "," & iRsi_C(6) & "," & iRsi_C(7) & '      "," & iRsi_C(8) & "," & iRsi_C(9) & "," & iRsi_C(10)
'    Session("Data4Kundli_sng") = Data4Kundli_sng
'    '--------------------------------------------------------
    'Two Options are selected by the User in form-Muhurat
    'namely, sOptionMain and sOptionSub which are executed as under:
    Select Case sOptionMain
        Case "Suksam5Ang"
            Call Suksam5Ang(sOptionSub)
        Case "Kaal_Shudhi"
            Call Kaal_Shudhi(sOptionSub)
        Case "Vivah_Muhurta_10Dosh_Vichar"
            Call Vivah_Muhurta_10Dosh_Vichar(sOptionSub)
        Case "Vara_Vibhajan"
            Call Vara_Vibhajan(sOptionSub)
        Case "Yatra_Muhurta_Vichar_Todayz"
            Yatra_Muhurta_Vichar_Todayz (sOptionSub)
        Case "Muhurta_Lagna_and_Kundli_Vichar"
            Muhurta_Lagna_and_Kundli_Vichar (sOptionSub)
        Case "Misc_Muhurta_Yogas"
            Call Misc_Muhurta_Yogas(sOptionSub)
        Case "Kaal_Shudhi"
            Call Kaal_Shudhi(sOptionSub)
        Case "Max_Report"
            Call Kaal_Shudhi(sOptionSub)
            Call Vivah_Muhurta_10Dosh_Vichar(sOptionSub)
            Call Suksam5Ang(sOptionSub)
            Call Vara_Vibhajan(sOptionSub)
            Call Yatra_Muhurta_Vichar_Todayz(sOptionSub)
            Call Muhurta_Lagna_and_Kundli_Vichar(sOptionSub)
            Call Misc_Muhurta_Yogas(sOptionSub)
    End Select
    '-----------------------------------------------------------------
    'DOSHAS PREVAILING TODAY
    tt ("OTHER DOSHAS PREVAILING TODAY:")
    sMuhuratDoshaManual = Muhurat_Dosha_Manual_and_Auto(dtMuhurtaDate, dPlt(2), iYogNum, sKrnNam)
    tt (sMuhuratDoshaManual)
    '-----------------------------------------------------------------
    rtb_Default_Settings_and_Display
 End Sub
Private Sub Todayz_Panchang(ByVal dJDF_C As Double, ByVal dTime As Double, ByVal dLong As Double, ByVal dLatt As Double, ByVal dTimeZone As Double, ByVal sSummerTime As String)
    'To find Tithi, Vaar, Nakshatra, Yog and Karan
    sResult = FnPanchang(dJDF_C, dTime, dLong, dLatt, dTimeZone, sSummerTime)
    '------------------------------------------------------------------------
    sTithiNam = sData(0)
    iTithiNum = CInt(sData(1))
    dTitBukGP = CDbl(sData(2))
    dX = (dJDF_C + dTimeZone / 24) - dTitBukGP / (2.5 * 24)
    sTitFromToTm = JD2DT(dX) & Kla(FNDM(FNFR(dX) * 24))
    dTitBogGP = CDbl(sData(3))
    dX = dTitBogGP / (2.5 * 24) + dJDF_C + dTimeZone / 24 'dSunRiseTime
    sTitFromToTm = sTitFromToTm & " to " & JD2DT(dX) & " " & Kla(FNDM(FNFR(dX) * 24)) & " Hr."
    dTitKulGP = dTitBukGP + dTitBogGP
    sKrnNam = sData(4)
    iKrnNum = CInt(sData(5))
    dKrnBukGP = CDbl(sData(6))
    dX = (dJDF_C + dTimeZone / 24) - dKrnBukGP / (2.5 * 24) 'Prior to dSunRiseTime
    sKrnFromToTm = JD2DT(dX) & " " & Kla(FNDM(FNFR(dX) * 24))
    dKrnBogGP = CDbl(sData(7))
    dX = dKrnBogGP / (2.5 * 24) + dJDF_C + dTimeZone / 24 'dSunRiseTime
    sKrnFromToTm = sKrnFromToTm & " to " & JD2DT(dX) & " " & Kla(FNDM(FNFR(dX) * 24)) & " Hr."
    dKrnKulGP = dKrnBukGP + dKrnBogGP
    sYogNam = sData(8)
    iYogNum = CInt(sData(9))
    dYogBukGP = CDbl(sData(10))
    dX = dYogBukGP / (2.5 * 24) + dJDF_C + dTimeZone / 24 'dSunRiseTime
    sYogFromToTm = JD2DT(dX) & " " & Kla(FNDM(FNFR(dX) * 24)) & " Hr."
    dX = (dJDF_C + dTimeZone / 24) - dYogBukGP / (2.5 * 24) 'Prior to dSunRiseTime
    sYogFromToTm = JD2DT(dX) & " " & Kla(FNDM(FNFR(dX) * 24))
    dYogBogGP = CDbl(sData(11))
    dX = dYogBogGP / (2.5 * 24) + dJDF_C + dTimeZone / 24 'dSunRiseTime
    sYogFromToTm = sYogFromToTm & " to " & JD2DT(dX) & " " & Kla(FNDM(FNFR(dX) * 24)) & " Hr."
    dYogKulGP = dYogBukGP + dYogBogGP
    sNakNam = sData(12)
    iNakNum = CInt(sData(13))
    dNakBukGP = CDbl(sData(14))
    dX = (dJDF_C + dTimeZone / 24) - dNakBukGP / (2.5 * 24) 'Prior to dSunRiseTime
    sNakFromToTm = JD2DT(dX) & " " & Kla(FNDM(FNFR(dX) * 24))
    dNakBogGP = CDbl(sData(15))
    dX = dNakBogGP / (2.5 * 24) + dJDF_C + dTimeZone / 24 'dSunRiseTime
    sNakFromToTm = sNakFromToTm & " to " & JD2DT(dX) & " " & Kla(FNDM(FNFR(dX) * 24)) & " Hr."
    dNakKulGP = dNakBukGP + dNakBogGP
    iVaarAnkHindu = sData(19)
    sPksNam = sData(24)
    sRashiName = sData(25)
    dTit = CDbl(sData(26)) 'to check Vish-Ghati etc
    dNak = CDbl(sData(27))
    dYog = CDbl(sData(28))
    iSaurMonthNum = CInt(sData(29))
    iSunSynNum = CInt(sData(30))
    sSaurMonthName = sData(31)
    sGolaNam = sData(32)
    sAyanNam = sData(33)
    sRituNam = sData(34)
    iPrabhavadiSamvatsarNum = CInt(sData(35))
    sPrabhavadiSamvatsarNam = sData(36)
    iVikramSamvat = CInt(sData(37))
    iSakaSamvat = CInt(sData(38))
    '=====================================================================================
    bCalcSunMonOnly = True 'Special variable for calculating only Sun & Moon (abandoning other 7 planets)
    Call PlanetsLongLattDeclRet(dJDF_C)
    dPlt_C(2) = dPlt(2)
    bCalcSunMonOnly = False
    'Chandra Masa (Amavasaya-adi Chandra Masa, (Lunar Month commencing from New Moon) in vogue in NORTH INDIA)
    sChanderMonthName = Chandra_Masa_Dates(dtMuhurtaDate)
End Sub
Private Sub Vara_Vibhajan(ByVal sOptionSub As String)
    'PURPOSE: This module calculates:-
    'Chatur_Ghatika_Muhurata
    'Morning_Evening_Sandhya
    'Astha_Prahras
    'Sangav_Adi_5Bhag
    'Muhurat30_Ahoratra
    'Abhijit_Muhurata
    'Kulika_Adi_UpGrahas
    'Vela16inVara
    'Kala_Vela
    'Yaama_Ardha
    'Panch_Bhoot_Uday
    'Rahu_Kala
    Dim s4G(16) As String 'Chatur-Ghatika Muhurta Names
    Dim Ghati4MuhDayTm(8) As Double, Ghati4MuhNgtTm(16) As Double
    Dim dHora(24) As Double 'Hora Muhurta
    Dim sHora(24) As String, sHora1(24) As String
    Dim dDiva15thPart As Double, dRatri15thPart As Double, d30M(30) As Double
    Dim s30M(30) As String, s30M1(30) As String  '30 Muhurats' names
    Dim iMuhurata As Integer, iVaarAnk As Integer
    '(for Kulika-adi, iVaarAnk is intermediate variable, other than iVaarAnkHindu)
    '(In variables like iVAKalaVela, VA means Vaar-Ank)
    Dim iVAKulik As Integer, iVAKala As Integer, iVAYamGhant As Integer, iVAKantak As Integer, iVAArdhPrahaar As Integer
    Dim iVAMrityu As Integer, iVAParidhi As Integer
    Dim dDiva5thPart As Double, d5Part(5) As Double  'Sangav-adi 5 parts of DateAndTime.Day(not ahoratra)
    Dim sDin5Ang(5) As String
    dDiva5thPart = 0: dDiva15thPart = 0: dRatri15thPart = 0: iVAParidhi = 0
    Dim dDiva4thPart As Double, dRatri4thPart As Double, d4Prhr(8) As Double   '8 Praharas of Ahoratra
    dDiva4thPart = 0: dRatri4thPart = 0
    '-----------------------------------------------------------------
    'Settings & Initialisation
    iX = 0
    iY = 0
    '--------------------------------------------------------
    Select Case sOptionSub
        Case "Chatur_Ghatika_Muhurata"
            GoTo Chatur_Ghatika_Muhurata
        Case "Morning_Evening_Sandhya"
            GoTo Morning_Evening_Sandhya
        Case "Astha_Prahras"
            GoTo Astha_Prahras
        Case "Sangav_Adi_5Bhag"
            GoTo Sangav_Adi_5Bhag
        Case "Muhurat30_Ahoratra"
            GoTo Muhurat30_Ahoratra
        Case "Abhijit_Muhurata"
            GoTo Abhijit_Muhurata
        Case "Kulika_Adi_UpGrahas"
            GoTo Kulika_Adi_UpGrahas
        Case "Vela16inVara"
            GoTo Vela16inVara
        Case "Vaar_Vela"
            GoTo Vaar_Vela
        Case "Yaama_Ardha"
            GoTo Yaama_Ardha
        Case "Panch_Bhoot_Uday"
            GoTo Panch_Bhoot_Uday
        Case "Rahu_Kala"
            GoTo Rahu_Kala
    End Select
Chatur_Ghatika_Muhurata:
    '3820:   REM ****** CHATUR-GHATIKA MUHURAT ***********In GWBASIC around 1995
    Ghati4MuhDayTm(0) = FNDM(dSunRiseTime)
    Ghati4MuhNgtTm(8) = FNDM(dSunSetTime)
    For Z = 1 To 8
        Ghati4MuhDayTm(Z) = FNDM(dSunRiseTime + (d8thPartOfDay * (Z)))
        Ghati4MuhNgtTm(Z + 8) = FNDM(dSunSetTime + (d8thPartOfNgt * (Z)))
    Next Z
    '-----------------------------------------------------------------
    Select Case iVaarAnkHindu
        Case 1 'Sunday
            'Day Time Chatur-Ghatika Muhurats
            s4G(1) = "UDVEGA": s4G(2) = "CHARA": s4G(3) = "LABHA": s4G(4) = "AMRITA": s4G(5) = "KALA": s4G(6) = "SHUBHA": s4G(7) = "ROGA": s4G(8) = "UDVEGA"
            'Night Time Chatur-Ghatika Muhurats
            s4G(9) = "SHUBHA": s4G(10) = "AMRITA": s4G(11) = "CHARA": s4G(12) = "ROGA": s4G(13) = "KALA": s4G(14) = "LABHA": s4G(15) = "UDVEGA": s4G(16) = "SHUBHA"
        Case 2 'Monday
            s4G(1) = "AMRITA": s4G(2) = "KALA": s4G(3) = "SHUBHA": s4G(4) = "ROGA": s4G(5) = "UDVEGA": s4G(6) = "CHARA": s4G(7) = "LABHA": s4G(8) = "AMRITA"
            s4G(9) = "CHARA": s4G(10) = "ROGA": s4G(11) = "KALA": s4G(12) = "LABHA": s4G(13) = "UDVEGA": s4G(14) = "SHUBHA": s4G(15) = "AMRITA": s4G(16) = "CHARA"
        Case 3 'Tuesday
            s4G(1) = "ROGA": s4G(2) = "UDVEGA": s4G(3) = "CHARA": s4G(4) = "LABHA": s4G(5) = "AMRITA": s4G(6) = "KALA": s4G(7) = "SHUBHA": s4G(8) = "ROGA"
            s4G(9) = "KALA": s4G(10) = "LABHA": s4G(11) = "UDVEGA": s4G(12) = "SHUBHA": s4G(13) = "AMRITA": s4G(14) = "CHARA": s4G(15) = "ROGA": s4G(16) = "KALA"
        Case 4 'Wednesday
            s4G(1) = "LABHA": s4G(2) = "AMRITA": s4G(3) = "KALA": s4G(4) = "SHUBHA": s4G(5) = "ROGA": s4G(6) = "UDVEGA": s4G(7) = "CHARA": s4G(8) = "LABHA"
            s4G(9) = "UDVEGA": s4G(10) = "SHUBHA": s4G(11) = "AMRITA": s4G(12) = "CHARA": s4G(13) = "ROGA": s4G(14) = "KALA": s4G(15) = "LABHA": s4G(16) = "UDVEGA"
        Case 5 'Thursday
            s4G(1) = "SHUBHA": s4G(2) = "ROGA": s4G(3) = "UDVEGA": s4G(4) = "CHARA": s4G(5) = "LABHA": s4G(6) = "AMRITA": s4G(7) = "KALA": s4G(8) = "SHUBHA"
            s4G(9) = "AMRITA": s4G(10) = "CHARA": s4G(11) = "ROGA": s4G(12) = "KALA": s4G(13) = "LABHA": s4G(14) = "UDVEGA": s4G(15) = "SHUBHA": s4G(16) = "AMRITA"
        Case 6 'Friday
            s4G(1) = "CHARA": s4G(2) = "LABHA": s4G(3) = "AMRITA": s4G(4) = "KALA": s4G(5) = "SHUBHA": s4G(6) = "ROGA": s4G(7) = "UDVEGA": s4G(8) = "CHARA"
            s4G(9) = "ROGA": s4G(10) = "KALA": s4G(11) = "LABHA": s4G(12) = "UDVEGA": s4G(13) = "SHUBHA": s4G(14) = "AMRITA": s4G(15) = "CHARA": s4G(16) = "ROGA"
        Case 7 'Saturday
            s4G(1) = "KALA": s4G(2) = "SHUBHA": s4G(3) = "ROGA": s4G(4) = "UDVEGA": s4G(5) = "CHARA": s4G(6) = "LABHA": s4G(7) = "AMRITA": s4G(8) = "KALA"
            s4G(9) = "LABHA": s4G(10) = "UDVEGA": s4G(11) = "SHUBHA": s4G(12) = "AMRITA": s4G(13) = "CHARA": s4G(14) = "ROGA": s4G(15) = "KALA": s4G(16) = "LABHA"
    End Select
    Txt = ""
    tt (Replicate("-", iLnl))
    tt ("VARIOUS DIVISIONS OF A AHORATRA (DAY AND NIGHT)")
    tt ("")
    tt ("Seven Days of week signify seven major planets. Their effect was studied and narrated by the Rishies.")
    tt ("Commencing from Sunrise, an Ahoratra (day & night) is divided (and named) into several below noted parts.")
    tt ("When a Vara is divided in 30 parts, each part is called 30-Muhurtas. Each part is called 'Prahras' when divided in 8 parts.")
    tt ("3 parts of a day are forenoon, noon and afternoon. 5 parts are morning, forenoon, noon, afternoon and evening. There are two Sandhyas (twilight - dawn & dusk). ")
    tt ("Certain time spans of a Ahoratra are governed by the 7 planets - by dividing a day in 15 parts or in 8 parts, called Kulika-Adi Muhurtas.")
    tt ("Other portions are like Rahu-Kala. These divisions of Ahoratra are different from Sooksama Panchanga.")
    tt ("")
    tt ("CHATUR-GHATIKA MUHURATA OF DATED " & UCase(CStr(dtMuhurtaDate)))
    tt ("")
    tt ("A day of 30 ghaties (12 hours in modern unit of time) is divided into 8 equal parts (4 ghaties), " & "so called Chatur-Ghatika or Chau-Ghadia. As name of each Chatur-Ghatika implies, " & "'Udvega' means activities initiated during this period will be source of worry, 'Chara' means this time span is " & "auspicious for moveable jobs i.e. activities involving travelling " & "'Labha' means Profits, 'Amrita' means Panacea, 'Kala' means Death inflicting, " & "'Shubha' means Auspicious and 'Roga' means Disease.")
    tt ("")
    tt ("CHATUR-GHATIKA " & "WATCH TIME (in running hours i.e. 0-24 Hours)")
    For Z = 1 To 16
        If Z <= 8 Then
            'Day Time Chatur-Ghatika Muhurats
            tt (Ql(CStr(Z) & ". ", 3) & Ql(s4G(Z), iLM) & " : " & Qr(Kla(Ghati4MuhDayTm(Z - 1)), iSp) & " to " & Qr(Kla(Ghati4MuhDayTm(Z)), iSp))
        Else
            'Night Time Chatur-Ghatika Muhurats
            tt (Ql(CStr(Z) & ". ", 3) & Ql(s4G(Z), iLM) & " : " & Qr(Kla(Ghati4MuhNgtTm(Z - 1)), iSp) & " to " & Qr(Kla(Ghati4MuhNgtTm(Z)), iSp))
        End If
    Next Z
    tt (Txt)
    'If sOptionSub <> "Max_Report" Then Exit Sub
    '=================================================================
Morning_Evening_Sandhya:
    tt (Replicate("-", iLnl))
    tt ("MORNING OR EVENING SANDHYA")
    tt ("This is specific period before Sun rise and after Sun set. This time is around twilight or is called dawn & dusk")
    tt ("As per Shastras, Sandhya gives better results for spiritual activities.")
    tt ("")
    'PRATAH-SANDHYA, SAYAM SANDHYA
    dX = dSunRiseTime - (dRatriMaan / 10)
    dY = dSunSetTime + (dRatriMaan / 10)
    tt ("SANDHYA          " & "WATCH TIME (in running hours i.e. 0-24 Hours)")
    tt ("PRATAH-SANDHYA : " & Qr(Kla(FNDM(dX)), iSp) & " to " & Qr(Kla(FNDM(dSunRiseTime)), iSp))
    tt ("SAYAM -SANDHYA : " & Qr(Kla(FNDM(dSunSetTime)), iSp) & " to " & Qr(Kla(FNDM(dY)), iSp))
    tt (Txt)
    'If sOptionSub <> "Max_Report" Then Exit Sub
    '=================================================================
Astha_Prahras:
    'Starting & Ending Times of 4 Praharas of day & 4 of night.
    dDiva4thPart = dDinmaan / 4
    dRatri4thPart = (24 - dDinmaan) / 4
    d4Prhr(0) = dSunRiseTime
    tt (Replicate("-", iLnl))
    tt ("EIGHT PRAHRAS OF AHORATRA")
    tt ("There are 4 Prahras in a day and 4 Prahras in a night i.e. " & "daytime is divided in 4 equal parts and night is separately divided in 4 equal parts. " & "Different Prahras are assigned for performing specific jobs.")
    tt ("")
    tt ("PRAHARA          " & "WATCH TIME (in running hours i.e. 0-24 Hours)")
    For Z = 1 To 8
        If Z <= 4 Then
            'Day time 4 prahars
            d4Prhr(Z) = dSunRiseTime + dDiva4thPart * Z
        Else
            'Night time 4 prahars
            d4Prhr(Z) = dSunSetTime + dRatri4thPart * (Z - 4)
        End If
        If d4Prhr(Z) >= 24 Then d4Prhr(Z) = d4Prhr(Z) - 24
        tt (Ql("Prahara No." & CStr(Z), iLM) & " : " & Qr(Kla(FNDM(d4Prhr(Z - 1))), iSp) & " to " & Qr(Kla(FNDM(d4Prhr(Z))), iSp))
    Next Z
    tt (Txt)
    'If sOptionSub <> "Max_Report" Then Exit Sub
    '=================================================================
Sangav_Adi_5Bhag:
    'Five standard Divisions of Day time
    '"Pratah", "Sangav", "Madhyanh", "Apranh", "Sayam"
    dDiva5thPart = dDinmaan / 5
    d5Part(0) = dSunRiseTime
    tt (Replicate("-", iLnl))
    tt ("FIVE DIVISIONS OF DAY-TIME (PERIOD FROM SUNRISE TO SUNSET)")
    tt ("(Certain jobs are to be accomplished in certain divisions of a day")
    tt ("as 'Nitya-Kriya' in the morning, 'Pitri-Karya' in the 'Apranh' and so on.)")
    tt ("")
    tt ("DIVISION OF DAY  " & "WATCH TIME (in running hours i.e. 0-24 Hours)")
    For Z = 1 To 5
        Txt = Choose(Z, "Pratah (Morning)", "Sangav(Before noon)", "Madhyanh (Noon)", "Apranh (Afternoon)", "Sayam (Evening)")
        d5Part(Z) = dSunRiseTime + dDiva5thPart * Z
        tt (Ql(CStr(Z) & ". ", 3) & Ql(Txt, iLM + 7) & " : " & Qr(Kla(FNDM(d5Part(Z - 1))), iSp) & " to " & Qr(Kla(FNDM(d5Part(Z))), iSp))
    Next Z
    'If sOptionSub <> "Max_Report" Then Exit Sub
    '=================================================================
Muhurat30_Ahoratra:
    '15-Diva and 15-Ratri Muhurtas in an Ahoratra
    'Lists preserved for future use, if any.
    '"Mahadev","Bhujag","Mitra","Pitra","Vasu","Jambu","Visvadev","Abhijit","Vidhata","Indra","Indranal","Nikriti","Varun","Aryama","Bhag","Shiv","Ajekpad","Ahirbudan","Poosha","Aswini","Yam","Agani","Brahma","Som","Aditi","Jeeva","Vishnu","Surya","Visvakarm","Pawan"
    's30M(Z) = CType(Choose(Z, "Mahadev", "Bhujag", "Mitra", "Pitra", "Vasu", "Jambu", "Visvadev", "Abhijit", "Vidhata", "Indra", "Indranal", "Nikriti", "Varun", "Aryama", "Bhag", "Shiv", "Ajekpad", "Ahirbudan", "Poosha", "Aswini", "Yam", "Agani", "Brahma", "Som", "Aditi", "Jeeva", "Vishnu", "Surya", "Visvakarm", "Pawan"), String) 'Without Sr.No.
    d30M(0) = FNDM(dSunRiseTime)
    dDiva15thPart = dDinmaan / 15
    dRatri15thPart = (24 - dDinmaan) / 15
    tt (Replicate("-", iLnl))
    tt ("30 SHIV-DVI-GHATIKA MUHURATAS OF DATED " & UCase(CStr(dtMuhurtaDate)))
    tt ("Word 'Muhurta' is a unit of time in astrology.")
    tt ("There are 30 Muhurtas in an Ahoratra (from today's Sunrise to next sunrise).")
    tt ("Specific activities are to be accomplished in a particular Muhurta")
    tt ("")
    tt ("(Grantha 'Muhurta-Chintamani' and 'Muhurta Ganpati' etc. list following " & "description of 15 Muhurtas of day & 15 of night. " & "Text given within brackets against each Muhurta, is as per Agani-Purana/Chapter-123/Page-270 " & "which narrates 15 Muhurtas for day only. The same 15 are repeated in the night  " & "according to Agani-Purana. On an average, duration of 30 ghaties of day " & "divided by 15 Muhurtas gives 2 ghaties covered by each. So these are called 'Dvi-Ghatika Muhurtas")
    tt ("")
    Txt1 = " should be undertaken during this time.)"
    For Z = 1 To 30
        Select Case Z
            Case 1: Txt = "1.  Mahadeva (Raudra - Horrible activities" & Txt1
            Case 2: Txt = "2.  Bhujaga (Shaveta - jobs like taking bath" & Txt1
            Case 3: Txt = "3.  Mitra (Mitra - Marriage of daughter" & Txt1
            Case 4: Txt = "4.  Pitra (Saarbhata - All auspicious deeds" & Txt1
            Case 5: Txt = "5.  Vasu (Saavitra - Installation of god/goddess idol" & Txt1
            Case 6: Txt = "6.  Jambu (Virochana - Matters relating to Government" & Txt1
            Case 7: Txt = "7.  Visvadeva (Jayadeva - Jobs relating to war)" & Txt1
            Case 8: Txt = "8.  ABHIJIT - called Auspicious VIJAY Muhurta"
            Case 9: Txt = "9.  Vidhata (Raavana)"
            Case 10: Txt = "10. Indra (Vijay - Agriculture & commerce related jobs" & Txt1
            Case 11: Txt = "11. Indranal (Nandi - Shat-Karma)" & Txt1
            Case 12: Txt = "12. Nikriti (Varuna - Water related jobs like Digging/Construction of pond/ well etc)" & Txt1
            Case 13: Txt = "13. Varuna (Yama - Jobs relating to destruction)" & Txt1
            Case 14: Txt = "14. Aryama (Saumya - Jobs of soft nature" & Txt1
            Case 15: Txt = "15. Bhag (Bhava - All auspicious jobs)"
            Case 16: Txt = "16. Shiva -PARDOSH Kala"
            Case 17: Txt = "17. Ajekpada - This period is PARDOSH Kala"
            Case 18: Txt = "18. Ahirbudan - This period is PARDOSH Kala"
            Case 19: Txt = "19. Poosha - This period is NISHEETH Kala"
            Case 20: Txt = "20. Aswini - This period is NISHEETH Kala"
            Case 21: Txt = "21. Yama - This period is NISHEETH Kala"
            Case 22: Txt = "22. Agani - This period is MAHA-NISHEETH Kala"
            Case 23: Txt = "23. BRAHMA - This period is auspicious MAHA-NISHEETH Kala"
            Case 24: Txt = "24. Soma - This period is MAHA NISHEETH Kala"
            Case 25: Txt = "25. Aditi"
            Case 26: Txt = "26. Jeeva"
            Case 27: Txt = "27. Vishnu"
            Case 28: Txt = "28. Surya"
            Case 29: Txt = "29. Visvakarma"
            Case 30: Txt = "30. Pawan"
        End Select
        s30M(Z) = Txt
    Next Z
    d30M(0) = dSunRiseTime
    'tt("30-MUHURATAS     " & "WATCH TIME (in running hours i.e. 0-24 Hours)")
    'Nishidh Muhurats according to weekday
    'Vaar sambandh se nidhidh muhurat - 'Muhurta Chintamani' Vivah-Prakarn, S-54, Page-375) have been given in Select Case Vara
    'Txt1 = CStr(Choose(iVaarAnk, "Aryama", "Brahma, Raksha", "Banhi, Pitri", "Abhijit", "Toya, Raksa", "Brahma, Pitri", "Isha, Sharpa"))
    For Z = 1 To 30
        If Z <= 15 Then
            d30M(Z) = dSunRiseTime + dDiva15thPart * Z
        Else
            d30M(Z) = dSunSetTime + dRatri15thPart * (Z - 15)
        End If
        If d30M(Z) >= 24 Then d30M(Z) = d30M(Z) - 24
        tt (s30M(Z) & ":" & Qr(Kla(FNDM(d30M(Z - 1))), iSp) & "hrs. to" & Qr(Kla(FNDM(d30M(Z))), iSp) & "hrs" & Chr(13))
    Next Z
    'If sOptionSub <> "Max_Report" Then Exit Sub
    '=================================================================
Abhijit_Muhurata:
    tt (Replicate("-", iLnl))
    tt ("ABHIJIT MUHURATA")
    tt ("Abhijit spans 24 minutes before and 24 minutes after the apparent mid-noon, " & "i.e. approximately 48 minutes are alloted for 1 Muhurta. " & "Exact mathematical calculation of almost all Muhurtas is calculated here.")
    tt ("This is one of the above stated '30-Dvi-Ghatika Muhurtas' and is omnipotent Muhurta, " & "also called 'Vijaya Muhurta' (means victory).")
    tt ("Any job initiated or performed during this period will be accomplished without any " & "obstructions. So, any job can be performed during this period except southward journey.")
    tt ("")
    If iVaarAnkHindu = 4 Then
        tt ("ABHIJIT MUHURATA IS INAUSPICIOUS TODAY BEING WEDNESDAY as Dur-Muhurta prevails in it.")
        tt ("(Shastra Vakya, Kuyoge Suyoge........parvartate, is ineffective here.")
    Else
        tt ("WATCH TIME (in running hours i.e. 0-24 Hours)")
        dX = (dSunSetTime - dSunRiseTime) / 2 + dSunRiseTime
        dDiva15thPart = dX / 15
        dY = dX - (dDiva15thPart / 2)
        dZ = dX + (dDiva15thPart / 2)
        tt (Qr(Kla(FNDM(dY)), iSp) & " hours to " & Qr(Kla(FNDM(dZ)), iSp) & " hours")
        'Period of 2 minute before and 2 minutes after Apparent Noon (Spasta Madhyanah) is inauspicious.
        'dY = dX - 2 / 60
        'dZ = dY + 4 / 60
        dY = (2 / 60) / 12 * (dSunSetTime - dSunRiseTime) 'Equivalent exact value to approximate 2 minutes
        tt ("")
        tt ("(For selecting indepth Abhijit Muhurta in minute detail, below mentioned " & "period of about 4 minutes may be abandoned, if desirable.")
        tt ("")
        tt (Qr(Kla(FNDM(dX - dY)), iSp) & " hours to " & Qr(Kla(FNDM(dX - dY + dY * 2)), iSp) & " hours")
    End If
    'If sOptionSub <> "Max_Report" Then Exit Sub
    '=================================================================================
Vela16inVara:
    tt (Replicate("-", iLnl))
    tt ("VELA (16 Divisions of Day-Night i.e. 16 'Ardha-Praharas'")
    tt ("")
    tt ("Vaidyanath in 'JATAK-PARIJATA'/Mandyadiphaladhyay-11/S-124-125/Page-687," & "has mentioned existence of 3 'Velas' namely Tamasik, Satvik and Rajsik.")
    tt ("At Sunday sunrise time 'Tamasik' Vela prevails which last upto Half-Prahra. And")
    tt ("on Mon-Satvik, Tue-Rajsik, Wed-Tamsik, Thu-Satvik, Fri-Rajsik, Sat-Tamsik.")
    tt ("There will be 5 repetitions 3x5=15 plus next one for 16th segment/Vela. Commencement scheme is:-")
    tt ("Effect is self-explanatory as per names either in Muhurta or in birth.")
    tt ("")
    tt ("This 'Vela' is different from 'Vara-Vela' Dosha which resides " & "from Sunday to Saturday in 4th & 5th Ardhprahra, 7/2, 6/2, 5/3, " & "7/8, 4/3, 1/6/8 respectively. (Quote in comment JP/Page-686)")
    tt ("")
    tt ("DAY TIME VALA")
    For Z = 1 To 16
        If Z <= 8 Then
            dX = dSunRiseTime + (d8thPartOfDay * (Z - 1))
            dY = dSunRiseTime + (d8thPartOfDay * Z)
        Else
            If Z = 9 Then tt (""): tt ("NIGHT TIME VALA")
            dX = dSunSetTime + (d8thPartOfNgt * (Z - 9))
            dY = dSunSetTime + (d8thPartOfNgt * (Z - 8))
        End If
        If dX > 24 Then dX = dX - 24
        If dY > 24 Then dY = dY - 24
        Txt1 = Kla(FNDM(dX)) & " to " & Kla(FNDM(dY))
        iY = CInt(Choose(iVaarAnkHindu, 1, 2, 3, 1, 2, 3, 1))
        iX = (iY + Z - 1) Mod 3: If iX = 0 Then iX = 3
        Txt = CStr(Choose(iX, "Tamsika", "Satvika", "Rajsika"))
        tt (Ql(Txt, iLM) & " : " & Qr(Txt1, iSp + 20))
    Next Z
    'If sOptionSub <> "Max_Report" Then Exit Sub
    '=================================================================================
Rahu_Kala:
    '****** RAHU KALA *******  26.02.2008
    'Rahu Kalam is a 1/8th portion of the DateAndTime.Day(or night), a particular segment.
    'On Sunday, it fall in 8th portion from the sun rise. Mon-2nd, Tue-7th, Wed-5th, Thu-6th, Fri-4th, Sat-3rd
    tt (Replicate("-", iLnl))
    tt ("RAHU KALA")
    tt ("This is inauspicious time-segment in each Hindu Vara")
    tt ("Rahu Kalam is a particular 1/8th portion of Hindu Vara, e.g. ")
    tt ("On Sunday, it fall in 8th portion from the sun rise. (On Mon-2nd, Tue-7th, Wed-5th, Thu-6th, Fri-4th, Sat-3rd)")
    tt ("Rahu Kala is nowhere discussed in any basic North Indian Grantha of Astrology. But as per convention,")
    tt ("Sun rise time has been taken as 6 hours IST and Sunset time as 18 hours ")
    tt ("i.e. for equator as some Acharyas take Sunrise time from equator.")
    tt ("")
    iVaarAnk = CInt(Choose(iVaarAnkHindu, 8, 2, 7, 5, 6, 4, 3))
    dX = dSunRiseTime + (d8thPartOfDay * (iVaarAnk - 1))
    dY = dSunRiseTime + (d8thPartOfDay * (iVaarAnk))
    Txt1 = Kla(FNDM(dX)) & " to " & Kla(FNDM(dY))
    Txt = "Rahu-Kala"
    tt ("WATCH TIME FOR TODAY'S VARA (Topocentric) i.e. " & sVaarHindu & Chr(13))
    tt (Ql(Txt, iLM) & " : " & Qr(Txt1, iSp + 10))
    tt ("")
    Txt1 = CStr(Choose(iVaarAnkHindu, "16:30 to 18:00 hour", " 7:30 to  9.00 hour", "15:00 to 16.30 hour", "12:00 to 13.30 hour", "13:30 to 15.00 hour", "10:30 to 12.00 hour", " 9:00 to 10.30 hour"))
    tt ("WATCH TIME FOR TODAY'S VARA (commencing at equatorial time) i.e. " & sVaarHindu & Chr(13))
    tt (Ql(Txt, iLM) & " : " & Qr(Txt1, iSp + 15))
    tt ("")
    'If sOptionSub <> "Max_Report" Then Exit Sub
    '=================================================================================
Kulika_Adi_UpGrahas:
    'KULIK adi sangyak Muhuraton ka samay nikalna.
    tt (Replicate("-", iLnl))
    tt ("UNFAVOURABLE PERIODS OF KULIKA ETC. 7 UPGRAHAS ASSOCIATED WITH 7 GRAHAS.")
    tt ("(Also called Aprakashita Grahas i.e. not-illuminated, Chhaya Grahas i.e. Shadowy planets, sub-planets, satellites, objects or mathematical points)")
    tt ("Twelve upgrahas have been defined by Rishi Parasara namely " & "1.Dhoom (Sun), 2.Vyatipata(Sun), 3.Parivesha (Sun), 4.Indrachapa (Sun), 5.Upketu (Sun), ")
    tt ("6.Kala (Sun), 7.Paridhi (Chandra) 8.Mrityu (Mangal), 9.Ardha-Prahara (Budha), 10.Yama-Ghantaka (Guru), 11.Kantaka (Shukra) 12.Gulika or Maandi (Shani)")
    tt ("")
    tt ("They do not exist in physical bodies like Moon etc." & "From Sage Parasara's definition, they appear to be some significant mathematical points. These " & "are categories in below given two groups.")
    tt ("")
    tt ("Five of above stated Upgrahas are based solely on longitude of Sun, namely Dhoom, Vyatipata, Parivesha, Indrachapa and Upketu.")
    tt ("These are calculated in 'Horoscope Section' of this site which are meant for Jataka-Astrology (Natal-Horoscopy).")
    tt ("")
    tt ("Remaining seven fall in this category which are called 'Kulika-Adi' i.e. 'Kulika etc.'. Kulika is associated with Shani, so may be the most dreadful or number one.")
    tt ("Some texts call these Upgrahas as 'Kalavelas'. It creates confusion as 'Kalavela' is itself a specific Upgrahas (Muhurta Chintamani/Page-44).")
    tt ("")
    tt ("In modern science, a day starts at midnight and spans upto coming midnight " & "i.e. when Mean Sun crosses the lower meridian of the place, day begins and ends on completing one cycle at the same point. " & "In this way, as long as Mean Sun is before Upper Meridian of the place, time is called AM (ante-meridian) else PM." & "But in Hindu Astrology, Vara begins with Sun rise and spans upto next Sun rise (Centre of True Sun's disc at eastern horizon). " & "If one goes at more depth, 'VARAH PRAVRITI MUNYO-VADANTI, SURYODYAT RAVANRAJDHANYAM' Saloka of 'Surya-Sidhanta' is also there tobe deliberated." & "For critical analysis, astronomical points are there - whether True Sunrise or Apparent Sunrise, Centre of Disk tobe taken, " & "Upper or Lower Limb to be taken as Sunrise.")
    tt ("Anyhow, Earth-Sun cycle has been the base of modern clock/watch time system. As motion of earth is slowing down at a very slow rate, " & "this time-system can not be accurate for some inter-planetary calculations which are not slowing down. " & "Ephemeris Time/Delta Time has been devised and used for that purpose that is not merely 'Earth-Sun' cycle.")
    tt ("")
    tt ("For practical purposes, unit of 'A Day' was taken through five major cycles by the Rishies. " & "These are 'Tithi', 'Vara', 'Nakshatra', 'Yoga' and 'Karna (half day)'" & "Compilation of these 5 units is called 'Panchanga'. 'Vara' (Weekday) is one of such 5 units using Earth-Sun cycle. " & "How Monday (Moon's day) takes place after Sunday (Sun's day) and so on - is described in Grantha, 'Surya Sidhanta'/Ch-12/S-78)/SV/P36:-")
    tt ("'Mandadadhah kramena sayuschaturtha divsaadhipah'.")
    tt ("So is the day.")
    tt ("Depending on whether Muhurta is tobe choosen during the day or the night, " & "we divide the length of the day/night into 8 equal segments. On an average, it is 12/8=1hr.30min.")
    tt ("For Day-time : The first part is ruled by the lord of weekday and then we cover  planets in the order of weekdays. The part after the one ruled by Saturn is lord-less.  After that, Sun’s part comes. For example, the first 1/8th  of the daytime on a Thursday is ruled by Jupiter. Next part is ruled by Venus. The 3rd  part is ruled by  Saturn. The 4th  part is lord-less. The 5th  part is ruled by Sun. The 6th  part is ruled by  Moon. The 7th  planet is ruled by Mars. The 8th  part is ruled by Mercury.")
    tt ("For Night-time : The first part is ruled by the 5th planet from the lord of weekday and then we cover planets in the order of weekdays. For example, the first 1/8th  of a  Thursday night is ruled by the 5th  planet from Jupiter,  i.e. Moon (Jupiter, Venus,  Saturn, Sun, Moon – that’s the 5th  one). Next part is ruled by Mars. The 3rd  part is  ruled by Mercury. The 4th  part is ruled by Jupiter. The 5th  part is ruled by Venus. The  6th  part is ruled by Saturn. The 7th  planet is lord-less. The 8th  part is ruled by Sun.")
    tt ("These Kulika-etc. Upgrahas are also called 'Ardha-Prahras' meaning that each Upgraha is of Half-Prahra's duration.)" & "Day-time when divided in 4 equal divisions, each segment is called a 'Prahra'. " & "All the 4 segments ranging about 3 hours each are made 8 of about 1hr.30min. so called Ardh-Prahra (Half-Prahra). " & "As explained, the 7 planets become lord of these 7 parts of the day, 8th part is without any lord.")
    tt ("(Agani-Purana/Page-277 takes Rahu as lord of un-utilized 8th part but this view has not been adopted by majority of other Granthas.) " & "All Granths are unanimous in saying that Kulika is to be avoided in all auspicious activities.")
    tt ("'Dushta-Kshanas' or 'Dur-Muhurtas' as referred in Granthas are Kulik, Kantak, Kalavela, Ardhyama, Yamghanta (Muhurta Chintamani/Page-45)")
    tt ("Muhurta Ganpati/Page-51 refers them by 'Dushit Kshana', 'Dushit-Muhurta', 'Tyajya-Kshan'")
    tt ("")
    tt ("Unit of a Muhurta in average daytime of 30 ghaties divided by 15, gives 2 ghaties. Measure of Kulika-adi object is 2 Muhurtas of time i.e. 4 ghaties each." & "In other layman's unit of Ardh-Prahra, measure is (30/4)/2=4 ghati approximately. To avoid confusion, it is tobe understood that this is not simply Muhurta's time span.")
    tt ("'Kulikadi' & 'Chatur-Ghatika' Muhurta both span up to 4 Ghaties and are commencing from Sunrise. Thus, in some cases effect (Phala) may clash.")
    'GRANTHA REFERENCES
    tt ("")
    tt ("Vaidyanath in 'JATAK-PARIJATA'/Graha-Swarup-Guna-Adhyaya-2/S-5/Page-123," & "has mentioned names & effects of 9 upgrahas associated with 9 Grahas. But calculation method is not given.")
    tt ("According to BRIHAT-PARASAR-HORA/Lagna-Adhyaya/Sh-4/Page-20, these are at some variance as under:-")
    tt ("")
    tt ("   SURYA CHANDRA MANGAL BUDHA      GURU     SHUKRA SHANI  RAHU KETU  ")
    tt ("   ------------------------------------------------------------------")
    tt ("BP Kala,    -    Mrityu ArdhPrahra Yamghant    -   Gulika   -     -  ")
    tt ("JP Kala, Paridhi Dhoom  Ardhyama   Yamghant Kodand Gulika Pata Upketu")
    tt ("PD Kala     -      -    ArdhPrahaarYamkantak   -   Maandi   -     -  ")
    tt ("MC  -       -    Kantak Kalavela   Yamghant    -   Kulika   -     -  ")
    tt ("MG  -       -    Kantak Kalavela   Yamghant    -   Kulika   -     -  ")
    tt ("   ------------------------------------------------------------------")
    tt ("BP='JATAK-PARIJATA', JP=BRIHAT-PARASAR-HORA, MC=Muhurta-Chintamani,  " & "MG=Muhurta-Chintamani, PD=Phal-Deepika (Ch-25/Saloka 1-5/Page-600),  ")
    tt ("PD used better  name 'Ardh-Prahaar' for 'Ardh-Prahra' which confused ")
    tt ("Upgraha of Budha with same name. PD further explained that Yamghant's")
    tt ("period will confer with betterment. Ardh-Prahaar is Upgraha of  Budha")
    tt ("and 'Kala' is associated with Rahu.On the same analogy, Paridhi,Ardh-")
    tt ("yama (ArdhPrahaar or Kalavela) &  Kodand representing benefit planets")
    tt ("should not be inauspicious.")
    tt ("Shukra's Upgraha Kodand is also called Chaap, Karmuk and " & "Shani's Upgraha has synonyms as Gulika (Page-44), Maandi, Mand-Aatmaj (JP/Page-123). " & "In Agani-Purana/Page-277, it is also called VARA-VELA)")
    tt ("")
    tt ("There is confusion of nomenclature as discussed above but, simply, ")
    tt ("these are 7 Upgrahas for 8 slots of time-blocks where any 1 slot remains without lord in each day")
    tt ("")
    tt ("All these time spans of Kulika-Adi Upgrahas are to be avoided in auspicious jobs. (Muhurta Chintamani/Page-42,45)")
    tt ("Vashistha opines that these Kulika-Adi Muhurtas are not effective during night time. (Muhurta Chintamani/P43)")
    tt ("Garga says that these are applicable only for places falling between the Himalaya and the Vindhya Parvtas (Muhurta Chintamani/P43)")
    tt ("Yamghant applicable for Magadha, Anga, Andhra and Matasya States. Kulika applicable in Kashmir and Ardhyama everywhere (M.Ganpati/Page-51))")
    tt ("")
    tt ("One may get rid of evil effect of these Upgrahas by avoiding use of following periods " & "while initiating an auspicious job (Maanglik Karaya).")
    tt ("")
    'Kshana means ???MR
    'Yah Grahon ke PARBHAV-BINDU hain.
    'Yavan-Jyotish (Arabic-Astrology) men Yavan-Acharyon ne SAHAMON se
    'Parbhav Bindu nikalne ka yatan kiya hai (Tajik NeelKanthi).
    'Pashchatya Jyotish men (Western Astrology) vidvanon ne MC, Nadir,
    'FORTUNA, various Progressions  adinikal kar yatan kiya hai.
    'Anay lagan bhi Parbhav-Bindu hi hain. Jatak-Paarijat-kaar ne Granth-Arambh men
    'isi parkar vibhin Grah-Spaston ko jod-ghata kar alag se Parbhav
    'Bindu nikale hain.
    'In Modern science, there is 'HARMONIC THEORY' similar to this effect. (Jasdeep)
    '------------------------------------------------------------------
    Txt = "": Txt1 = ""
    iLM = 25: iSp = 25
    tt ("KULIKA ETC. UPGRAHAS (MEASUREMENT UNIT TAKEN AS 'ARDHA-PRAHARA'")
    tt ("As per Mantreshwara's 'Muhurta-Chintamani' Shubhashubh/Saloka 37-39/Page-45)")
    tt ("")
    tt (Space(29) & "WATCH TIME (in running hours i.e. 0-24 Hours)")
    'Day/8: Dinmaan is divided into 8 equal parts
    iVAKala = CInt(Choose(iVaarAnkHindu, 1, 8, 7, 6, 5, 4, 3)) 'Surya
    iVAParidhi = CInt(Choose(iVaarAnkHindu, 2, 1, 8, 7, 6, 5, 4)) 'Chandra
    iVAMrityu = CInt(Choose(iVaarAnkHindu, 3, 2, 1, 8, 7, 6, 5)) 'Mangla
    iVAArdhPrahaar = CInt(Choose(iVaarAnkHindu, 4, 3, 2, 1, 8, 7, 6)) 'Budha
    iVAYamGhant = CInt(Choose(iVaarAnkHindu, 5, 4, 3, 2, 1, 8, 7)) 'Guru
    iVAKantak = CInt(Choose(iVaarAnkHindu, 6, 5, 4, 3, 2, 1, 8)) 'Shukra
    iVAKulik = CInt(Choose(iVaarAnkHindu, 7, 6, 5, 4, 3, 2, 1)) 'Shani, Gulik Day. 7 is last in Day/8 & 14 in last Day/15
    '@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@
    For Z = 1 To 2 'Day and Night Objects
        If Z = 1 Then
            tt (""): tt ("UPGRAHAS FOR DAY TIME")
        Else
            tt (""): tt ("UPGRAHAS FOR NIGHT TIME")
        End If
        For iMuhurata = 1 To 7
            iVaarAnk = CInt(Choose(iMuhurata, iVAKala, iVAParidhi, iVAMrityu, iVAArdhPrahaar, iVAYamGhant, iVAKantak, iVAKulik))
            If Z = 1 Then 'Day time Objects
                dX = FNDM(dSunRiseTime + (d8thPartOfDay * (iVaarAnk - 1)))
                dY = FNDM(dSunRiseTime + (d8thPartOfDay * (iVaarAnk)))
            Else 'Night time Objects
                iVaarAnk = FNR(iVaarAnk + 4, 8): If iVaarAnk = 0 Then iVaarAnk = 8
                dX = FNDM(dSunSetTime + (d8thPartOfNgt * (iVaarAnk - 1)))
                dY = FNDM(dSunSetTime + (d8thPartOfNgt * (iVaarAnk)))
                If dX > 24 Then dX = dX - 24
                If dY > 24 Then dY = dY - 24
            End If
            Txt1 = RAK(FNDM(dX)) & " to " & RAK(FNDM(dY))
            Txt = Choose(iMuhurata, "1. Kala (Surya)", "2. Paridhi (Chandra)", "3. Mrityu (Mangal)", "4. Ardha-Prahra (Budh)", "5. Yama-Ghanta (Guru)", "6. Kantaka (Shukra)", "7. Kulika (Shani)")
            tt (Ql(Txt, iLM) & " : " & Qr(Txt1, iSp + 20))
        Next iMuhurata
    Next Z
    '@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@
    ''===============================================================
    'tt("")
    'tt("MAANDI ETC. UPGRAHAS (MEASUREMENT UNIT TAKEN AS 'MUHURTA'")
    'tt("As per Mantreshwara's 'Phal-Deepika' Ch-25/Saloka 1-5/Page-600)")
    'tt("")
    'tt("Daytime (Dinmaan) is divided into 15 equal parts. Thus '15 Shiv-Dvi-Ghatika-Muhurtas for day' are available for daytime.")
    'tt("Every 'Even-Muhurta' i.e. 2, 4, 6, 8, 10, 12 & 14th Muhurta is assigned to Surya to Shani.")
    'tt("Kulika-etc Upgrahas are calculated separately for day time and night time.")
    'tt("Maandi begins at 2 Ghati after Sun rise on Sunday.")
    'tt("It means that beginning 2 Ghaties from Sunrise are not availing lordship of any planet. And So on.")
    'tt("")
    'tt(Space(13) & "WATCH TIME (in running hours i.e. 0-24 Hours)")
    ''iVAKala = Cint(Choose(iVaarAnkHindu, 26, 22, 18, 14, 10, 6, 4), Integer) 'MAANDI'S Ghati for Day. Treating Dinmana as 30 Ghaties.
    ''iVAKala = Cint(Choose(iVaarAnkHindu, 2, 14, 12, 10, 8, 6, 4), Integer) 'MAANDI's converted into corresponding Muhurta Number for Day.
    ''PD/Ch-25/S1-5/Page-600
    ''iVAKala = Cint(Choose(iVaarAnkHindu, 10, 6, 2, 26, 22, 18, 14), Integer) 'NIGHT Ghati for Day. Treating Ratrunaba as 30 Ghaties.
    ''iVAKala = Cint(Choose(iVaarAnkHindu, 6,  4, 2, 14, 12, 10,  8), Integer) 'NIGHT. Converted into corresponding Muhurta Number for Day.
    ''@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@
    'For Z = 1 To 2 'For displaying Title 'Day..' or 'Night...' for Day and Night Objects
    '    If Z = 1 Then
    '        tt("") : tt("UPGRAHAS FOR DAY TIME")
    '        iVAKala = Cint(Choose(iVaarAnkHindu, 2, 14, 12, 10, 8, 6, 4), Integer) 'Rahu. Ghaties converted into corresponding Muhurta Number for relevant Day.
    '        iVAParidhi = Cint(Choose(iVaarAnkHindu, 4, 2, 14, 12, 10, 8, 6), Integer) 'Chandra. See conversion at Muhurta Chintamani/Page-42.
    '        iVAMrityu = Cint(Choose(iVaarAnkHindu, 6, 4, 2, 14, 12, 10, 8), Integer) 'Mangla
    '        iVAArdhPrahaar = Cint(Choose(iVaarAnkHindu, 8, 6, 4, 2, 14, 12, 10), Integer) 'Budha
    '        iVAYamGhant = Cint(Choose(iVaarAnkHindu, 10, 8, 6, 4, 2, 14, 12), Integer) 'Guru
    '        iVAKantak = Cint(Choose(iVaarAnkHindu, 12, 10, 8, 6, 4, 2, 14), Integer) 'Shukra
    '        iVAMandi = Cint(Choose(iVaarAnkHindu, 14, 12, 10, 8, 6, 4, 2), Integer) 'Shani
    '    Else
    '        tt("") : tt("UPGRAHAS FOR NIGHT TIME") '???JS
    '        iVAKala = Cint(Choose(iVaarAnkHindu, 8, 6, 4, 2, 14, 12, 10), Integer) 'Rahu
    '        iVAParidhi = Cint(Choose(iVaarAnkHindu, 10, 8, 6, 4, 2, 14, 12), Integer) 'Chandra
    '        iVAMrityu = Cint(Choose(iVaarAnkHindu, 12, 10, 8, 6, 4, 2, 14), Integer) 'Mangla
    '        iVAArdhPrahaar = Cint(Choose(iVaarAnkHindu, 14, 12, 10, 8, 6, 4, 2), Integer) 'Budha
    '        iVAYamGhant = Cint(Choose(iVaarAnkHindu, 2, 14, 12, 10, 8, 6, 4), Integer) 'Guru
    '        iVAKantak = Cint(Choose(iVaarAnkHindu, 4, 2, 14, 12, 10, 8, 6), Integer) 'Shukra
    '        'iVAMandi = Cint(Choose(iVaarAnkHindu, 6, 4, 2, 14, 12, 10, 8), Integer) 'Shani
    '        iVAMandi = Cint(Choose(iVaarAnkHindu, 13, 11, 9, 7, 5, 3, 1), Integer) 'Shani 'Muhurta Chintamani/Page-388
    '        'iVAMandi = Cint(Choose(iVaarAnkHindu, 10, 6, 2, 26, 22, 18, 14), Integer) 'Shani 'Phaldeepika/Page-601
    '    End If
    '    For iMuhurata = 1 To 7
    '        iVaarAnk = Cint(Choose(iMuhurata, iVAKala, iVAParidhi, '                       iVAMrityu, iVAArdhPrahaar, iVAYamGhant, iVAKantak, iVAMandi), Integer)
    '        If Z = 1 Then 'Day time Objects
    '            dX = dSunRiseTime + dDiva15thPart * (iVaarAnk - 1)
    '            dY = dSunRiseTime + dDiva15thPart * iVaarAnk
    '        Else 'Night time Objects
    '            'iVaarAnk = FNR(iVaarAnk + 4, 8) : If iVaarAnk = 0 Then iVaarAnk = 8
    '            dX = FNDM(dSunSetTime + (d8thPartOfNgt * (iVaarAnk - 1)))
    '            dY = FNDM(dSunSetTime + (d8thPartOfNgt * (iVaarAnk)))
    '            If dX > 24 Then dX = dX - 24
    '            If dY > 24 Then dY = dY - 24
    '        End If
    '        Txt1 = RAK(FNDM(dX)) & " to " & RAK(FNDM(dY))
    '        Txt = Cint(Choose(iMuhurata, "1. Kala (Rahu)", "2. Paridhi (Chandra)", "3. Mrityu (Mangal)", "4. Ardha-Prahaar (Budh)", '            "5. Yama-Ghanta (Guru)", "6. Kantaka (Shukra)", "7. Maandi (Shani)"), String)
    '        tt(ql(Txt, iLM) & " : " & '               qr(Txt1, iSp + 20))
    '    Next iMuhurata
    'Next Z
    ''@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@
    ''===============================================================
    tt (Replicate("-", iLnl))
Vaar_Vela:
    tt ("")
    tt ("'VARA-VELA' (A Time-Span of Half-Prahra")
    tt ("('Yaam' is synonym of 'Prahra')")
    tt ("")
    tt ("RAVOU VARJYAM CHATUH PANCHA SOME SAPTAA DVAYAM TATHA")
    tt ("KUJE   SASTHAM   CHAIV   BUDHE   PANCHA   DVITIYAKAM")
    tt ("GUROU   SAPTASTAKAM  CHAIV   SHUKRE   VED-TRITIYAKAM")
    tt ("SHANADYANTA  SASTHA-PANCHA  VARA - VELA - ATININDITA (Rein JP/Ch-10/S-125/Quote at Page-686)")
    tt ("")
    'Dinmana is divided into 8 equal parts.
    For iMuhurata = 1 To 3
        'Vaar_Vela occurs 3 times in a DateAndTime.Day(There is no mention of night time in Saloka).
        '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
        If iMuhurata = 1 Then
            '1st occurrence in an Ahoratra
            iVaarAnk = CInt(Choose(iVaarAnkHindu, 4, 2, 2, 3, 7, 3, 1))
        ElseIf iMuhurata = 2 Then
            '2nd occurrence in the Ahoratra
            iVaarAnk = CInt(Choose(iVaarAnkHindu, 5, 7, 6, 5, 8, 4, 6))
        ElseIf iMuhurata = 3 Then
            '3rd occurrence in the Ahoratra
            iVaarAnk = 8
        End If
        '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
        Txt = CStr(Choose(iMuhurata, "1st Occurrence", "2nd Occurrence", "3rd Occurrence"))
        dX = dSunRiseTime + dDiva15thPart * (iVaarAnk - 1)
        dY = dSunRiseTime + dDiva15thPart * iVaarAnk
        Txt1 = RAK(FNDM(dX)) & " to " & RAK(FNDM(dY))
        tt (Ql(Txt, iLM) & " : " & Qr(Txt1, iSp + 20))
        'Next iMuhurata
        '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    Next iMuhurata
    '@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@
    'If sOptionSub <> "Max_Report" Then Exit Sub
    '=================================================================
Yaama_Ardha:
    'Yaama-Ardha' is equivalent to 'Ardh-Prahra'
    tt (Replicate("-", iLnl))
    tt ("")
    tt ("'YAAMA-ARDHA' (A Time-Span of Half-Prahra")
    tt ("(Muhurta Ganpati/Shubhashubh/S37/Page-50)")
    tt ("'Yaam' is synonym of 'Ardh-Prahra' i.e. 1/8th part of Dinmana, Prasnamarg/Ch16/S31/P399 - YAAMAH SYAT-DIVASA ASTA BHAG...")
    'Eight Prahras of a Day are dealt jointly. Half of 4th prahra on Sunday,
    'Mon=7,Tue=2,Wed=5,Thu=8,Fri=3,Sat=6
    'As guided by Jasdeep elsewhere, 'Even Halves' have been taken.
    iVaarAnk = CInt(Choose(iVaarAnkHindu, 4, 7, 2, 5, 8, 3, 6))
    If iVaarAnk <= 4 Then
        'Day
        dX = dSunRiseTime + d8thPartOfDay * (iVaarAnk * 2 - 1)
        dY = dSunRiseTime + d8thPartOfDay * iVaarAnk * 2
    Else
        'Night
        dX = dSunRiseTime + d8thPartOfNgt * (iVaarAnk * 2 - 1)
        dY = dSunRiseTime + d8thPartOfNgt * iVaarAnk * 2
    End If
    Txt1 = RAK(FNDM(dX)) & " to " & RAK(FNDM(dY))
    tt (Ql("Yaama-Ardha", iLM) & " : " & Qr(Txt1, iSp + 20))
    'If sOptionSub <> "Max_Report" Then Exit Sub
    '=================================================================
Panch_Bhoot_Uday:
    'Bhoot-Udaya - Prasnamarg/Ch16/S31/P399
    tt (Replicate("-", iLnl))
    tt ("")
    tt ("LORDSHIP OF 'PANCH BHOOT-UDAYA' IN A AHORATRA")
    tt ("(As given below, 5 Elements i.e. Sky, Air, Fire, Water & Earth govern specific portions of a Ahoratra - Prasnamarg/Ch16/S31/P399")
    tt ("")
    'dZ = dDinmaan / 120 'The smallest number to be added is 15 Pala out of 30x60=1800, 1800/15=120 Palas
    'For Aakash=15 Pala(6min), Vaayu=30(12min), Agani=45(18min), Jala=60(24min), Prithvi=75 Palas(30min).  15 Pala/2.5 = 6 minutes
    'OR 12x60=720minutes standard dinmana. 720/6=120th part of Dinmana of of Aakash. Twice is Vaayu, Thrice of Agani.....
    For X = 1 To 2
        If X = 1 Then 'Daytime
            dX = dSunRiseTime: dZ = dDinmaan / 120
        Else 'Night time
            dX = dSunSetTime: dZ = dRatriMaan / 120
        End If
        For Z = 1 To 8 'For 8 Ardh-Prahras of Dinmana
            For Y = 1 To 5  'Panch-Maha-Bhoot
                If Z Mod 2 = 0 Then
                    dY = dX + dZ * Y
                    Txt1 = RAK(FNDM(dX)) & " to " & RAK(FNDM(dY))
                    dX = dY
                    Txt = CStr(Choose(Y, "Aakash", "Vaayu", "Agani", "Jala", "Prithvi"))
                    tt (Ql(Txt, iLM) & " : " & Qr(Txt1, iSp + 20))
                Else
                    iX = CInt(Choose(Y, 5, 4, 3, 2, 1))
                    dY = dX + dZ * iX
                    Txt1 = RAK(FNDM(dX)) & " to " & RAK(FNDM(dY))
                    dX = dY
                    Txt = CStr(Choose(iX, "Aakash", "Vaayu", "Agani", "Jala", "Prithvi"))
                    tt (Ql(Txt, iLM) & " : " & Qr(Txt1, iSp + 20))
                End If
            Next Y
        Next Z
    Next X
    'If sOptionSub <> "Max_Report" Then Exit Sub
    '=================================================================
Before_End:
    MuhForm().RichTextBox1.Text = Tx
    iLM = 12
    iSp = 7
End Sub
Private Sub Kaal_Shudhi(ByVal sOptionSub As String)
    Dim sShunyaNak As String = ""
    Dim sShunyaTithi As String = ""
    Dim sNindyaTithiTN As String = ""
    Dim sDvipushkarVTN As String = ""
    Dim sTripushkarVTN As String = ""
    'Phaladesh of Panchang objects is given in this module.
    'Calculations are made in Todayz_Panchang
    Select Case sOptionSub
        Case "Introductory_4KaalShudhi": GoTo Introductory_4KaalShudhi
        Case "Samvatsra_Shudhi": GoTo Samvatsra_Shudhi
        Case "Ayan_Shudhi": GoTo Ayan_Shudhi
        Case "Saur_Maas_Shudhi": GoTo Saur_Maas_Shudhi
        Case "Chandra_Masa_Shudhi": GoTo Chandra_Maas_Shudhi
        Case "Paksha_Shudhi": GoTo Paksha_Shudhi
        Case "Vaar_Shudhi": GoTo Vaar_Shudhi
        Case "AnandAdi27Yog": GoTo AnandAdi27Yog
        Case "Tithi_Shudhi": GoTo Tithi_Shudhi
        Case "Nakshatra_Shudhi": GoTo Nakshatra_Shudhi
        Case "Yoga_Shudhi": GoTo Yoga_Shudhi
        Case "Karna_Shudhi": GoTo Karna_Shudhi
        Case "Taara_Shudhi": GoTo Taara_Shudhi
    End Select
Introductory_4KaalShudhi:
    tt (Replicate("-", iLnl))
    tt ("")
    tt ("INTRODUCTION OF KAAL SHUDHI:")
    tt ("(Abandonment of Inauspicious Time for undertaking an auspicious Job)")
    tt ("")
    tt ("As per 'Shruties (Vedas)' and 'Samrities' (as Manu-Samriti), there are 16 ceremonies (Samskaras) in Hindu life style. Namely - ")
    tt ("1.Garbhadhaana 2.Punsvana 3.Seemanta 4.Jaatkarma 5.Namkarma, 6.Nishkraman 7.Ann-Praashana 8. Vapana " & "9. Karna-Vedha 10.Vrata-Adesh 11.Veda-Arambh 12.Keshant 13.Vidya-Sanaan, Vrat-Sanaan 14.Vivaah " & "15.Agani-Priprah 16. Treta-Agni Sangrha. Though in older days, there were 48 ceremonies. " & "Common man is informed of few of these 16 ceremonies - 'Funeral ceremony " & "(in Punjab it is called simply 'Samskar'), 'Vivah Samskar', 'Mundan Samskar' etc.")
    tt ("Above 16 Samskaras are called 'Guru-Mangla Karyas' (Main auspicious jobs) and other activities are known as 'Laghu Mangla Karyas' (Sub auspicious jobs).")
    tt ("")
    tt ("According to Shastras, Year as a unit of time is calculated in five " & "different ways based on Brihaspati, Sun, Moon-Sun, Nakshatra and Sunrise. " & "These five types of years are known as Barhaspatya, Solar, Luni-Solar, Nakshtrik and Sawan.")
    tt ("")
    tt ("Researches were carried out by our sages to perform each ceremony in such a Muhurta so that particular " & "activity is best performed without obstruction and prove most fruitful in life.")
    tt ("")
    '----------------------------------------------------------------------
    tt ("Following are some Doshas (impurities in time) which are to be observed in the Year, Month, day and time " & "for a Muhurta (Auspicious time for undertaking a required job):- ")
    tt ("")
    tt ("*   SAMVATSRA SHUDHI (Year) & RELATED CONDITIONS: Purity of Samvatsra such as 'Lupta-Samvatsra' by motion of mean Guru. " & "It implies that motion of Guru is required regular and normal. Its motion should not " & "be at accelerated (Atichara) rate or slow or Retrograde (Vakri).")
    tt ("    Guru should not be in Simha or Makra Rashi.")
    tt ("    Guru should not be joining Sun in a Rashi.")
    tt ("    Guru should not be at a distance of 180 degrees from Shukra (in 7th house to each other)")
    tt ("")
    tt ("*   AYANA-SHUDHI (Half-year): Northward or Southward journey of Sun in the sky is " & "called Uttra or Dakshin Ayana of Sun: Period of Uttra Ayana (21st December to 20th June) " & "is prescribed for undertaking auspicious jobs.")
    tt ("")
    tt ("*   MASA-SHUDHI (Month): A Chandra-Masa having 2 Sankranties (Vridh Masa) is to be abandoned for Shubh-Karyas. " & "Similarly, a Chandra-Masa having no Sankranties (Kshay Masa) also requires to be abandoned.")
    tt ("    Saur-Months named 'Paus' (15 Dec-12 Jan) and 'Phalgun' (12 Feb-13 Mar) " & "i.e. when Sun is in Dhanu or Meen Rashi) are prescribed to be abandoned.")
    tt ("")
    tt ("*   PAKSHA-SHUDHI (Lunar Fortnight): A fortnight (bright-half or dark-half of Chandra-Masa) having 13 days is to be abandoned for Shubh-Karyas. ")
    'tt("MASA-SHOONYA TITHIES ARE APPLICABLE FOR MADHYA DESH (MADHYA PRADESH) ONLY. Muhurta Chintamani/PAGE-25")
    tt ("")
    tt ("*   PANCHANG SHUDHI: All the five objects of Panchang i.e. Tithi, Vara, Nakshatra, Yoga and Karna " & "should be pure as under:-") '. Kshay/Vridhi Paksha/Tithi is to be avoided.")
    tt ("*   a) TITHI (Lunar day): The Tithi which is too small in length that it does not encounter " & "any Sunrise is called 'Kshay' Tithi. On the contrary, a Tithi encountering two Sunrises is " & "called 'Vridh-Tithi'. 'Kshay' and 'Vridh' Tithis are invalid for Shubh-Karyas. " & "This is due to diminished or accelerated motion of Moon. Motion of Moon is required to be almost regular.")
    tt ("    Randhra, Parva, Manu, Yug-Adi, Adhama, Dagdha, Masa-Shoonya, Bhadrapad Poornima, Krishnanang-Chaturdin Tithies are invalid. " & "    Vish-Ghaties of Tithies and Tithi-Gandata is to be observed.")
    tt ("")
    tt ("*   b) VARA (Hindu Day of week): Sunday, Tuesday or Saturday is not prescribed for Shubh-Karyas.")
    tt ("    24 hours of Aho-ratra (Current Sun rise to coming Sun rise) of different Varas are divided in several " & "parts and given specific names - called Shiv-Dvi-Ghati-Muhurta if divided in 30 parts. " & "24 parts are called Hora, 8 parts Chaturghatika, again 8 parts Kulika-Adi, 5 parts Sangva-Adi nomenclature. " & "Other parts are Sandhya (twilight), Rahu-Kala etc. Sanctity of various segments of Vara is to be observed.")
    tt ("    10 pala (4 minutes) before and after Mid-Noon and Mid-Night are to be avoided. Muhurta Chintamani/Page-35")
    tt ("")
    tt ("*   c) NAKSHATRA: Nakshatra Gandata, Nakshatra Vish-Ghaties are to be observed.")
    tt ("")
    tt ("*   d) VISKAMBH-ADI YOGA : Specific portions of Vishkambh, Vajra, Atiganda, Ganda, " & "Shoola, Vyaghat, Parigha yogas is to be abandoned. Whole of Vyatipata, Vaidhriti yogas are abandonable.")
    tt ("")
    tt ("*   e) KARNA: The Karna named 'Bhadra' is required to be abandoned.")
    tt ("")
    tt ("*   TAARA-SHUDHI is to be observed.")
    tt ("")
    tt ("*   GURU OR SHUKRA ASTHA (Combustion of Guru or Shukra or Taara Doobna): " & "Planets Guru or Shukra should not be invisible in the sky. When a planet comes nearer to the Sun, " & "it disappears due to strong light of Sun. Conjunction of Guru and Sun (Aditya) is also called Gurvaditya Yoga.")
    tt ("")
    tt ("*   Combinations forming by Masa with/without Tithi, Vara (Day of week) and Nakshatra.")
    tt ("*   Combinations forming by Tithi with Nakshtra or Vara (Day of week).")
    tt ("*   Combinations forming by Vara with Nakshtra:  In addition to usual yogas, out of Anand-Adi 27 yogas, malefic yogas are to be rejected.")
    'tt("ALL YOGAS FORMING WITH COMBINATION OF 'TITHI, VARA AND NAKSHATRA' ARE APPLICABLE FOR HOONA, BANGA AND KHASA PLACES.")
    'tt("Banga is Bengal, Khasa is mountaneous populable areas of Himalayas and Hoona is around North Mangolia etc. Muhurta Chintamani/P32)")
    tt ("")
    tt ("*   VIDHHA NAKSHATRA: Panch-Shalaka, Sapta Shalaka Vedh of Nakshatra is to be observed.")
    tt ("")
    tt ("*   KRANTI-SAAMYA DOSHA (Parallels of Declinations of Sun and Moon)")
    tt ("")
    tt ("*   SANKRANTI-JANYA-DOSHA: When any planet enters a new Rashi, the phenomenon " & "is called 'Sankranti' of that planet. Sages advise to abandon Sankranties of all the seven planet " & "especially of the Sun. The day previous to Surya-Sankranti is also required to be abandoned.")
    tt ("")
    tt ("*   TRIVIDH-GANDATA: (Three Varieties of Gandata)")
    tt ("    During its course of journey in 27 Nakshatras, when Chandra moves " & "from Jyestha to Moola, from Revati to Ashwini and from Aslesha to Magha, it is called Nakshatra Gandata. ")
    tt ("    Ending 2 Ghaties of Jyestha and beginning 2 Ghaties of Moola are inauspicious.")
    tt ("")
    tt ("    Ending half Ghati of Karka Rashi and beginning half Ghati of Simha is " & "called Rashi-Gandata, which is inauspicious. Similarly there is Rashi Gandata between Vrischika-Dhanu and Meena-Mesha.")
    tt ("")
    tt ("    There are 3 cycles of Nanda, Bhadra, Jaya, Rikta & Poorna.")
    tt ("    Ending 1 Ghati Panchami and beginning 1 Ghati of Sasthi is called Tithi-Gandata which is inauspicious. " & "Similarly there is Tithi-Gandata between Poornima-Pratipada and Dasami-Ekadashi.")
    tt ("")
    tt ("*    Similarly when Sun changes AYANA (i.e. when Sun enters Karka or Makra on Sankranti) " & "or GOLA (i.e. when Sun enters Mesha or Tula), 3 days are to be observed " & "as inauspicious i.e. current, previous and the next day.")
    tt ("")
    tt ("*   Around 4 minutes at midnoon (i.e. 2 minutes before & 2 minutes after midnoon) " & "are required to be abandoned. Similarly 4 minutes around midnight are inauspicious.")
    tt ("")
    tt ("*   On an average, Sun travels at the rate of 1 degree per day. " & "When Sun is at specific degrees of a Rashi, it exerts certain type of effect. " & "Thus, a particular yoga forms like 'Baana Panchaka' or 'Sleep of Earth' etc.")
    tt ("")
    tt ("*   FOR A PARTICULAR NATIVE:")
    tt ("    Birth Chandra-Masa, birth Tithi and birth Nakshatra of the native as well as " & "of his parents and brother(s) is barred for Shubh-Karyas. This is applicable " & "in case of a native born of first pregnancy.")
    tt ("    Chandra-Masa, Tithi, Nakshatra of the native as well " & "as of parents and brother is barred for Shubh-Karyas for all the natives. (Muhurta Chintamani/P38).")
    tt ("    Shradh Tithi of both the parents is invalid.")
    tt ("    For determining Marriage Muhurtas, Chandra Masa named 'Jyestha' is invalid for native born of first pregnancy.")
    tt ("    If native is going to be married to a girl born in 'Jyestha Masa', Muhurta is very inauspicious.")
    tt ("    SOOTAK (JANAN-ASHOUCH, birth of child in family/families of same Gotra): Shubh Karyas are required to be undertaken after the expiry of Sootak period.")
    tt ("    PAATAK (MRIT-ASHOUCH or PRATIKOOLTA DOSH, death of someone in family/families of same Gotra): Shubh Karyas are required to be undertaken after the expiry of Paatak period.")
    tt ("")
    tt ("*   THREE TYPES OF UTPAATA: (Unnatural Phemonenon):")
    tt ("    There are three types of Utpata i.e. (1) Divya Utpat is Puchhal Tara Darshan (Ketu Udaya) etc, " & "(2) Antrikash Utpata is eclipse, sighting Inder Dhanus etc. (3) Bhaum Utpata i.e. earthquake, " & "Ulka-Pata (fall of meteor on earth), period of flood (Ati-Vrishti) or no-rains (Akaal-Vristi)")
    tt ("    The days when any of the above phenomenon takes place are required to be abandoned.")
    tt ("    (Muhurta Ganpati/P-58, Muhurta Chintamani/P36/S32)")
    tt ("")
    tt ("ABANDONABLE OBJECTS as per Muhurta Ganpati/Page-58) & other Granthas are:-")
    tt ("")
    tt ("Birth Masa, Nakshatra, Tithi of native (according to some Acharyas - of parents & brother also.")
    tt ("Muhurta Rashi/Lagna should not be 8th to Janma Rashi/Lagna. Janama-Lagnesh should not be weak during transit at Muhurta time.")
    tt ("Mala-Masa, Paksha of 13-days, Kshay or Vridh Tithi, Guru-Shukra Astha")
    tt ("All malefic yogas arising out of combination of Tithi, Nakshatra & Vara")
    tt ("A Nakshatra afflicted by any means - either through Yuti/Vedha dosha or by " & "placement of Sun/Moon on the event of Solar/Lunar eclipse.")
    tt ("Vyatipata-Adi malefic yogas, Ananda-Adi yogas (Duryogas). Bhadra, Amavasya, Surya-Sankranti")
    tt ("Three types of Gandatas. Moon in no way should be weak (in Navamsa also)")
    tt ("Dooshit Kshana/Muhurta i.e. Various inauspicious portions of a day, " & "Tithi, Nakshatra  - Yaama-Ardh, Kulika-adi;  Vish Ghati; 10 Palas of mid noon and night each; ")
    tt ("Lata, Paata, Ekargala, Kranti-Saamya etc. 10 Doshas especially observed during marriage Muhurta.")
    tt (Replicate("-", iLnl))
    tt ("")
    tt ("LAGNA-SHUDHI (Cancellation by use of Electional Chart):")
    tt ("Some Rashies are 'Shoonya Rashies' during specific months. Some are 'Badhir', 'Kana', 'Andha' etc. during certain period segments of a Aho-ratra")
    tt ("If Muhurta is to be elected during daytime avoid Kumbha lagna as it is Pangu (handicapped), avoid Tula & " & "Vrischika as these are Badhira (deaf), avoid Mesha, Vrisha & Simha as these are Andh (blind) during daytime.")
    tt ("If Muhurta is searched during night time avoid Meena as it is handicapped, avoid Dhanu & " & "Makara as these are deaf, avoid Mithuna, Karka & Kanya as these are blind during night time.")
    tt ("If Muhurta is required during Sandhi-Kala (twilight) avoid Makara, Kumbha & Meena lagnas as these are Kubja (hunch-backed).")
    tt ("Again, there is cancellation for Shoonya, Pangu, Badhir, Andh, Kubja. These are applicable for Malva and Gauda areas of India. (Muhurta Ganpati/Page-166)")
    tt ("")
    tt ("Muhurta lagna should not be 8th or 12th from one's Janma-lagna rather should be 3rd, 6th, 10th or 11th from Janma Lagna.")
    tt ("8th & 12th Houses from Muhurta lagna should be devoid of any benefic or malefic planet. Benefic planets should be placed in Kendra or Trikona Houses.")
    tt ("")
    tt ("Electional chart (Specific Kundli as prescribed for a particular type of Muhurta, " & "should be searched for proper time. For example, no planet should be placed in 7th house for marriage Muhurta. " & "This is panacea for almost all Doshas for selecting any kind of Muhurta.")
    tt ("")
    tt ("As a general rule, majority of Granthas advise to search Kundli at such a time when Guru, " & "Shukra or Budha is/are placed either in Kendra or Trikona Bhavas. (Peeyush-kaar in Muhurta Chintamani/Ch-6/Saloka-90/Page-409)")
    tt ("If Guru, Shukra and Budh all these three planets are placed either in Kendra or Trikona, " & "this combination cancels Doshas relating to - Samvatsar, Ayana, Ritu, Masa, Paksha, " & "Tithi, Nakshatra, Badhir-adi/Papa-yukta/Chandra-Yukta lagna, Lagna-Navamsha, Astha and Vakra of planets, Utpata etc.")
    tt ("")
    tt ("If Chandra is placed in Upchaya Bhavas i.e. 3/6/10/11, it cancels majority of Doshas.")
    tt ("Malefic planets should be posited in 3rd, 6th or 11th house")
    tt ("")
    tt ("REMEDY FOR PANCHANGA DOSHA: Inauspicious effect on account of any of the five components of Panchang i.e. Tithi, Vara, Nakshatra, Yoga & Karna can be propitiated as follows:-")
    tt ("In dire necessity, one can undertake required job even when inauspicious Tithi, Vara, Nakshatra, Yoga or Karna prevails. " & "by donating rice for Tithi Dosha, any gem for Vara, cow for Nakshatra, gold for Yoga, grains for Karna.")
    tt ("")
    tt ("CANCELLATION OF ASHUBH-YOGA BY FORMATION OF SHUBHA-YOGA: If an auspicious yoga as well as an inauspicious yogas, both fall on the same day, malefic effect cease to exist and benefic effect prevails. (Muhurta Ganpati/Page-54))")
    tt ("")
    tt ("MISCELLANEOUS EXPLANATION:")
    tt ("Parav Dina (Festival Days) are prohibited for shubh karyas :")
    tt ("Parva days are Krishan-Chaturdashi, Ashtami, Amavasya, Purnima and Surya Sankranti (Muhurta Chintamani/P19/S7) " & "But Poornima and Ashtami are prescribed in many Muhurtas. Therefore this rule is not considered in this software, " & "while abandonement of Krishan-Chaturdashi, Amavasya and Surya Sankranti has already been adopted.")
    'If sOptionSub <> "Max_Report" Then Exit Sub
    '=======================================================================================================
Samvatsra_Shudhi:
    'Prabhavadi Samvatsra Vichar
    'Lupata Samvatsra' or 'Atichara' state of Guru has been recorded for about 10 years i.e. Shubh-Ashubh Samvatsra Nirnay
    tt (Replicate("-", iLnl))
    tt ("CURRENT SAMVATSAR: (BARHASPATYA VARSHA, PRABHAVA-ADI SAMVATSAR OR JOVIAN YEAR OF NORTH INDIA):")
    tt ("As a general unit of time, 30 days make one month, 12 months make one Year. " & "Earth completes one circle around the Sun in 365.25636 days, this is Earth-Sun year. " & "Similarly, Barhaspatya years are determined by the entrance of Guru by mean motion into different Rashis " & "beginning from Kumbha Rashi. Guru takes about 11 months to travel one Rashi. " & "Thus, enters Kumbha again after about 11 years and thus 'Barshaspatya Year' commences. " & "That is why Holy 'Kumbha-Shnaan' takes place after 11 years.")
    tt ("")
    tt ("In certain Barhaspatya years, true Jupiter does not enter any Rashi in direct " & "motion, this year is 'Adhika Varsha' (Excess year).")
    tt ("When True Jupiter enters 2 subsequent Rashies in one Barhaspatya year, in direct motion and does " & "not return in previous Rashi by becoming retrograde," & "it is called 'Lupta Varsha (Disappeared year)' or Guru's 'Atichara' or called 'Maha-Atichara' (excess motion).")
    tt ("Both of these Barhaspatya years are inauspicious for Shubh-Muhurtas. ")
    tt ("There is another situation of True Jupiter's entrance of 2 Rashies in one " & "Barhaspatya year, when it returns in previous Rashi by becoming retrograde. " & "This is called Guru's 'Laghu-Atichara' (minor excess motion). If there is dire necessity to perform a job, " & "initial 28 days are to be abandoned of Mean Jupiter's Year i.e. Barhaspatya year. " & "In Jupiter's Lupta Varsha, 45 days are to be abandoned likewise.")
    tt ("Some South Indian Granths take Solar year instead of Mean Jupiter's year. " & "All Muhurtas are considered from it. There are others who use Luni-Solar year. (Brihad Jyotish Sara/Kalamana/S27-29/Page-5)")
    tt ("")
    tt ("Below noted other information about Barhaspatya year relates to 'Samhita Phal'")
    tt ("Varah Mihir's definition of Barhaspatya year is different from all of the above. " & "The Nakshatra in which Guru rises after combustion or when it sets, were " & "taken for nomenclature. This principle is not in vogue. (Brihad Samhita/Ch-8/S-1/P125 onwards)")
    tt ("")
    'tt("For certain astrological /astronomical use, a group comprising of such 60 Barhaspatya years has been made. Out of this group:-")
    'tt("")
    'tt("Number of current Samvatsra is " & CStr(iPrabhavadiSamvatsarNum) & '   " and its name is " & sPrabhavadiSamvatsarNam & ".")
    tt ("")
    Txt = sMuhuratDoshaManual
    If InStr(Txt, "Samvatsar Dosha") > 0 Then
        tt ("Current Samvatsar is not auspicious as True Jupiter does not enter " & "one Rashi in Mean Year of Jupiter by direct motion.")
    Else
        tt ("Current Samvatsar is auspicious as True Jupiter enters one Rashi " & "in Mean Year of Jupiter by direct motion.")
        tt ("In dire necessity to perform Shubh Karyas, 'Lagna Shudhi' may be explored.")
    End If
    tt ("")
    tt ("Prabhavadi Samvatsra gives its effect as per meaning of its name which will be translated/discussed later on " & "as Muhurta Branch of Astrology is being dealt here, meaning of Mundane Astrology (Medini Jyotisha) is made clear.")
    tt ("Planetary effects on certain parts of earth like floods, no-rains, Bhukamp are assessed through Mundane Astrology. Major wars " & "among various kings, revolutions by public, peace or restlessness among society. Financial status in " & "market, increase/decrease in rates of certain substances are also foreseen.")
    tt ("Fast or slow motion of Jupiter is considered in Muhurta consideration. Other points mainly relate to Mundane Astrology.")
    'Agani-Purana Some of these are given. ???MR, To find and write page number
    tt ("N.D. Shrimali (though unauthentic writer) writes:-")
    iX = (iPrabhavadiSamvatsarNum * 2 - 3) Mod 7: If iX = 0 Then iX = 7
    Txt = CStr(Choose(iX, "Peeda (Painful)", "Durbhiksa (unfavourable)", "Subhiksa (favourable)", "Madhyam(Average)", "Durbhiksa (unfavourable)", "Subhiksa (favourable)", "Madhyam (Average)"))
    tt ("")
    tt ("According to some sages, effect of this Samvatsra is " & Txt)
    tt ("")
    'Samvatron ki Yugaadi Sangya va Devata Gyan. Ganpati-Muhurta, Samvatsraadi-prakaran, Saloka18-20, Page 4
    'In 60 Samvatsras, there are 12 Yugas. Each Yug is a group of 5 Samvatsras
    iX = iPrabhavadiSamvatsarNum \ 12
    Txt = CStr(Choose(iX, "Agani", "Jeeva", "Indra", "Pavaka", "Tvastra", "Ahirbudhnya", "Pitra", "Visvedeva", "Nishakara", "Indragni", "Ashwinikumara", "Bhaga"))
    tt ("Out of 60 Samvatsras, number of current Yug is " & CStr(iX) & " and its lord is " & Txt)
    tt ("These yugas are different from Satyug, Treta, Dwapar & Kaliyug, their lords being lord Shiva, Vishnu, Brahma, Pitra respectively.")
    tt ("")
    iY = iPrabhavadiSamvatsarNum Mod 5: If iY = 0 Then iY = 5
    Txt = CStr(Choose(iY, "Samvatsra, lord - Ananta", "Privatsara, lord - Bhanu", "Idavatsra, lord - Soma", "Anuvatsra, lord - Prajapati", "Idvatsra, lord - Gauri"))
    tt ("")
    tt ("There are 5 Samvatsras in a Yug. Number of current Samvatsra out of a group of 5 is " & CStr(iY) & " and its lord is " & Txt)
    'If sOptionSub <> "Max_Report" Then Exit Sub
    '=======================================================================================================
Ayan_Shudhi:
    'AYAN VICHAR: The Two Ayanas - Uttra and Dakshin Ayanas
    'Ganpati-Muhurta, Samvatsraadi-prakaran, Saloka 22-35, Page 5-6
    tt (""): tt ("UTTRA-AYANA OR DAKSHINA-AYANA:")
    tt ("In geocentric system, Sun's northward journey commencing on December-21 in the sky is called Uttra-Ayana " & "which is of 6 months (Winter, Spring and Summer) and southward journey commencing on June-21 Dakshin-Ayana. ")
    tt ("Thus, there are 2 Ayans, Uttrayan and Dakshinayan. Uttrayan is day of Devtas and Dakshinayan is night of Devtas.")
    tt ("")
    If sAyanNam = "DAKSHIN" Then
        tt ("Current Ayana is auspicious for undertaking any Shubh Muhurta named " & sAyanNam)
        tt ("All auspicious activities (Maanglik Karyas) should be initiated during Uttrayan.")
    Else
        tt ("Current Ayana is inauspicious named " & sAyanNam)
        tt ("Dev-Pratistha of Taamas Devas like Bhairav can also be performed during Dakshin-Ayan.")
        tt ("All deeds related with Pitras (expired parents or forefathers), cruel nature " & "(Karura Karyas) and Dev-Pratistha of Taamas Devas like Bhairav should be performed in Dakshinayan.")
        tt ("In dire necessity to perform Shubh Karyas, 'Lagna Shudhi' may be explored.")
    End If
    'If sOptionSub <> "Max_Report" Then Exit Sub
    '=======================================================================================================
Saur_Maas_Shudhi:
    'Saur Masa Vichar:  Month-Numbers are unintelligible to me, so names used.
    tt ("")
    tt ("SAUR-MASA (SOLAR MONTH):")
    tt ("As a general unit, 30 days make one Month. In calculation, month is 12th part of a year, " & "may be equal to, more than or less than 30 days. The year, as a basic unit of time, refers to the " & "Earth-Sun cycle. The next basic unit of time refers to the Moon-Sun cycle. " & "Both are in vogue and are used by layman and in astrology.")
    tt ("Apart from above 2 systems of month, others are: (3) a month is composed of 30 sunrises called '30 Sawan Days', " & "(4) Moon covers 1/27th part of 360 degrees (called a Nakshatra) in 27 days. It is Nakshatrik Masa. (Muhurta Ganpati/Page-5)")
    tt ("Earth-Sun cycle takes 365.25636 days. Sun enters in Mesha Rashi on April 13-14 when cycle starts, Solar year begins " & "1st Solar Month also begins. When Sun covers 1/12th part of circle i.e. 30 degrees (called a Rashi), it enters in to " & "2nd Rashi, then 2nd Solar months begins and hence 12 months form.")
    tt ("")
    tt ("SAUR-MASA (SOLAR MONTH):")
    tt ("Current North Indian Saur Maas is " & sSaurMonthName)
    If iSaurMonthNum = 9 Or iSaurMonthNum = 12 Then
        tt ("Current Solar month is unsuitable, especially for marriage Muhurta")
        tt ("as per Guru Vakya: 'Gurukshetrgato Bhanuh Bhanukshetrgato Guruh, Gurvaditya sa vigyeyo garhitah sarvakarmasu'")
        tt ("Lagna-Shudhi may be explored in dire necessity.")
        '???MR 28 days or 45 days are to be abandoned. Coding of this.
    Else
        tt ("Current Solar month is not unsuitable for Muhurtas as Surya is not in Dhanu or Meena.")
    End If
    'Select Case sSaurMonthName
    '    Case "Chaitra"
    '    Case "Vaisakha"
    '    Case "Jyestha"
    '    Case "Asadha"
    '    Case "Shravana"
    '    Case "Bhadrapada"
    '    Case "Ashwina"
    '    Case "Kartika"
    '    Case "Margsirsa"
    '    Case "Pausa"
    '    Case "Magha"
    '    Case "Phalguna"
    'End Select
    '~~~~~~~~~~~~~~~~~~~~~~~~~
    'If sOptionSub <> "Max_Report" Then Exit Sub
    '=======================================================================================================
Chandra_Maas_Shudhi:
    'Chandra Masa Vichar:
    'Kshay or Adhik Maas is dealt separately in Muhurta_Dosha_Manual Module.
    Dim sManuYugAdiTithi As String = ""
    tt ("")
    tt ("CHAANDRA-MAAS (LUNAR MONTH):")
    tt ("Earth-Moon year cycle takes about 354 days. The Lunar Month is the time-span from completion of Amavasya (New-Moon) " & "to the end of next Amavasya used in North India." & "There is a 2nd method of Lunar Month also according to which Month begins from completeion of Poornima to Poornima." & "Grantha advises to prefer Amavasya to Amavasya Month for Pirti-Karyas and 2nd for Deva-Karyas. (Muhurta Ganpati/Page-6)")
    tt ("")
    tt ("Name of each Masa is based on the name of Nakshatra occupied by Chandra " & "during Poornima. In Kartika Masa, Chandra lies in Kritika or Rohini Nakshatras " & "on Poornima, in Margsirsa - Mrigsira/Ardra, Pausa - Punarvasu/Pusya, " & "Magh - Aslesha/Magha, Phalguna - P.Phal/U.Phal/Hasta, Chaitra - Chitra/Svati, " & "Vaisakha - Vishakha/Anuradha, Jyestha - Jyestha/Moola, Asadha - P.Sada/U.Sada, " & "Sravan - Sravan/Dhanistha, Bhadrapad - Shat/P.Bhad/U.Bhad, Ashvina - Revati/Ashwini/Bharani") '???JS
    tt ("")
    tt ("Current Chandra-Maas is " & sChanderMonthName)
    '"Mal-Maas "
    Txt = sMuhuratDoshaManual
    If InStr(Txt, "Mal-Maas") > 0 Then
        tt ("Current Chandra-Maas is not auspicious being 'Mal-Maas'.")
        tt ("In dire necessity to perform Shubh Karyas, 'Lagna Shudhi' may be explored.")
    Else
        tt ("Current Chandra-Maas is auspicious (i.e. not 'Mal-Maas').")
    End If
    'Select Case sChanderMonthName
    '    Case "Chaitra"
    '    Case "Vaisakha"
    '    Case "Jyestha"
    '    Case "Asadha"
    '    Case "Shravana"
    '    Case "Bhadrapada"
    '    Case "Ashwina"
    '    Case "Kartika"
    '    Case "Margsirsa"
    '    Case "Pausa"
    '    Case "Magha"
    '    Case "Phalguna"
    'End Select
    '~~~~~~~~~~~~~~~~~~~~~~~~~
    'If sOptionSub <> "Max_Report" Then Exit Sub
    '----------------------------------------------------------------------
Paksha_Shudhi:
    'Paksha: Shukla and Krishna Paksha
    tt (""): tt ("SHUKLA OR KRISHNA PAKSHA (Bright or Dark Fortnight):")
    tt ("There are 2 Pakshas, Shukla and Krishna Paksha. " & "All auspicious occasions should be celebrated in Shukla Paksha " & "while in Krishna Paksha, jobs related with " & "Pitras (expired parents or fore-fathers) and activities of cruel " & "nature (Karura Karyas) should be performed.")
    tt ("")
    tt ("Current Paksha is " & sPksNam)
    Txt = sMuhuratDoshaManual
    If InStr(Txt, "13-days-Pakash") > 0 Then
        tt ("Current Paksha is inauspicious being of 13-days.")
        tt ("In dire necessity to perform Shubh Karyas, 'Lagna Shudhi' may be explored.")
    Else
        If sPksNam = "Shukla" Then
            tt ("Current Paksha is auspicious (being not of 13-days).")
        Else
            tt ("Current Paksha is less auspicious.")
            tt ("In dire necessity to perform Shubh Karyas, 'Lagna Shudhi' may be explored.")
        End If
    End If
    'If sOptionSub <> "Max_Report" Then Exit Sub
    '=======================================================================================================
Vaar_Shudhi:
    'VARA VICHARA:  Muhurta Ganpati, Page 45-48
    'To avoid ambiguity: Any yoga/ Muhurta Sathiti relating to Vara that can occur with relation to other panchang objects
    'invariably be dealt with under Vara section. And so on.
    Dim sLordV As String = ""
    Dim sInvalidMuhu30V As String = ""
    Dim iVisGhatiV As Integer
    Dim sAmritYogVT As String = ""
    Dim sHutasanYogVT As String = ""
    Dim sDagdhaYogVT As String = ""
    Dim sVishYogaVT As String = ""
    Dim sAdhamYogVT As String = ""
    Dim sYamghantYogVN As String = ""
    Dim sMrityuYogVN As String = ""
    Dim sUtpatYogVN As String = ""
    Dim sKanaYogVN As String = ""
    Dim sDagdhaNakVN As String = ""
    Dim sAnandAdiYogVN As String = "" 'Vara+Nak
    'Dvipushkar / Tripushkar declared at procedure start so a GoTo cannot skip them.
    Dim sSarvarthSidhiYogVTN As String = ""
    Dim sSidhiYogVTN As String = "" '(Vara+Tithi yoga, Muhurta Chintamani/P16)"
    '~~~~~~~~~~~~~~~~~~~~~~~~~~
    'Tithi made within 15 for general purpose to shorten the code
    iTit16 = iTithiNum: If iTit16 > 15 Then iTit16 = iTit16 - 15  'Make within 15
    If iTithiNum = 30 Then iTit16 = 16 'Amavasya
    '~~~~~~~~~~~~~~~~~~~~~~~~~~
    tt (Replicate("-", iLnl))
    tt (""): tt ("HINDU VARA (HINDU DAY OF WEEK):")
    Select Case iVaarAnkHindu
        Case 1 'Ravivaar
            sLordV = "Mahadev"
            iVisGhatiV = 20: sInvalidMuhu30V = "Aryama"
            'Objects defined here are displayed in 'Yatra Section' of this Module.
            sDishaShoolV = "Journey of west & South-West direction is inauspicious (Disha shool), as a remedy eat Ghee (or Paan) before start. Journey preferable at sunrise time."
            sKalaVaasV = "North": sDohadV = "Shikhrini (Khand, Dahi, Marich, Kapoor, Ela-Mishrit)"
            '~~~~~~~~~~~~~~~~~~~~~~~~~~~~
            'Vara+Tithi Janya Yoga
            If iTit16 = 1 Or iTit16 = 6 Or iTit16 = 11 Then sAmritYogVT = "Sunday and Nanda Tithi(1/6/11)"
            If iTit16 = 4 Then sVishYogaVT = "Sunday and Chaturthi"
            If iTit16 = 7 Then sAdhamYogVT = "Sunday and Saptami (also called Krakach-Yoga being Sunday and Saptami - Muhurta Chintamani/Page-17)" 'MG
            If iTit16 = 12 Then
                sHutasanYogVT = "Sunday and Dvadasi" 'Muhurta Chintamani/Page-21
                sDagdhaYogVT = "Sunday and Dvadasi"
                sAdhamYogVT = "Sunday and Dvadasi (also called Krakach-Yoga being Sunday+Dvadasi - Muhurta Chintamani/Page-17)"
                'Hutasan, Dagdha and one of AdhamYoga are same on Sunday+Dvadasi
            End If
            '~~~~~~~~~~~~~~~~~~~~~~~~~~~~
            'Vara+Nakshatra Janya Yoga
            'Sarvarth Sidhi Yoga (Vara+Nak)
            If iNakNum = 1 Or iNakNum = 13 Or iNakNum = 19 Or iNakNum = 8 Or iNakNum = 12 Or iNakNum = 21 Or iNakNum = 26 Then sSarvarthSidhiYogVTN = "Sunday and Nakshatra No.1/8/12/13/16/19/21/26"
            If iNakNum = 2 Then sDagdhaNakVN = "Sunday and Bharani" 'Muhurta Chintamani/Page-16
            If iNakNum = 10 Then sYamghantYogVN = "Sunday and Magha (avoid initial 8 ghaties, in dire necessity)" '8ghaties are from formation of Yoga i.e. sunrise-I think. Muhurta Chintamani/Page-21
            If iNakNum = 16 Then sUtpatYogVN = "Sunday and Vishakha"
            If iNakNum = 17 Then sMrityuYogVN = "Sunday and Anuradha (Avoid initial 12 Ghaties, in dire necessity)"
            If iNakNum = 18 Then sKanaYogVN = "Sunday and Jyestha"
            If iNakNum = 19 Then sSidhiYogVTN = "Sunday and Moola"
            '-------
            'Vara+Tithi+Nakshatra Janya Yoga
            '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
            'Dvipuskar, Tripuskar: Bhadra Tithies+Ravi/Mangal/Shani+Dvipuskar Nakshatras(which have 2 charans in a rashi
            'Those having 3 charans in a rashi are called Tri-Pushkar Nakshatras (Muhurta Chintamani/Page-116)
            If (iTit16 = 2 Or iTit16 = 7 Or iTit16 = 12) Then
                If iNakNum = 5 Or iNakNum = 14 Or iNakNum = 23 Then
                    sDvipushkarVTN = "There is combination of Sunday/Tuesday/Saturday, Bhadra Tithi (2/7/12) & Dvipuskar Nakshatra(5/14/23). So, Dvipuskar Yoga occurs. (Muhurta Chintamani/Page-116)"
                ElseIf iNakNum = 3 Or iNakNum = 7 Or iNakNum = 12 Or iNakNum = 16 Or iNakNum = 21 Or iNakNum = 26 Then
                    sTripushkarVTN = "There is combination of Sunday/Tuesday/Saturday, Bhadra Tithi (2/7/12) & Tripuskar Nakshatra(5/14/23). So, Dvipuskar Yoga occurs. (Muhurta Chintamani/Page-116)"
                End If
            End If
            '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
        Case 2 'Somvaar
            sLordV = "Durga"
            iVisGhatiV = 2: sInvalidMuhu30V = "Braham"
            sDishaShoolV = "Journey of east & South-East direction is inauspicious (Disha shool), as a remedy drink milk (or Chandan) before start."
            sKalaVaasV = "North-West": sDohadV = "Kheer"
            '~~~~~~~~~~~~~~~~~~~~~~~~~~~~
            If iTit16 = 2 Or iTit16 = 7 Or iTit16 = 12 Then sAmritYogVT = "Monday and Bhadra Tithi (2/7/12)"
            If iTit16 = 6 Then
                sHutasanYogVT = "Monday and Sasthi"
                sVishYogaVT = "Monday and Sasthi"
            End If
            If iTit16 = 11 Then
                sDagdhaYogVT = "Monday and Ekadasi"
                sAdhamYogVT = "Monday and Ekadasi"
            End If
            '~~~~~~~~~~~~~~~~~~~~~~~~~~~~
            If iNakNum = 4 Or iNakNum = 22 Or iNakNum = 5 Or iNakNum = 8 Or iNakNum = 17 Then sSarvarthSidhiYogVTN = "Monday and Nakshatra No. 4/5/8/17/22"
            If iNakNum = 14 Then sDagdhaNakVN = "Monday and Chitra"
            If iNakNum = 16 Then sYamghantYogVN = "Monday and Vishakha (avoid initial 8 ghaties)"
            If iNakNum = 20 Then sUtpatYogVN = "Monday and P.Sadha"
            If iNakNum = 21 Then sMrityuYogVN = "Monday and U.Sadha (Avoid initial 12 Ghaties)"
            If iNakIncAbhijit(3) = 22 Then sKanaYogVN = "Monday and Abhijit"
            If iNakNum = 22 Then sSidhiYogVTN = "Monday and Sravana"
            'Vara+Tithi+Nakshatra Janya Yoga
            '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
            'Dvipuskar, Tripuskar: Bhadra Tithies+Ravi/Mangal/Shani+Dvipuskar Nakshatras(which have 2 charans in a rashi
            'Those having 3 charans in a rashi are called Tri-Pushkar Nakshatras (Muhurta Chintamani/Page-116)
            If (iTit16 = 2 Or iTit16 = 7 Or iTit16 = 12) Then
                If iNakNum = 5 Or iNakNum = 14 Or iNakNum = 23 Then
                    sDvipushkarVTN = "There is combination of Sunday/Tuesday/Saturday, Bhadra Tithi (2/7/12) & Dvipuskar Nakshatra(5/14/23). So, Dvipuskar Yoga occurs. (Muhurta Chintamani/Page-116)"
                ElseIf iNakNum = 3 Or iNakNum = 7 Or iNakNum = 12 Or iNakNum = 16 Or iNakNum = 21 Or iNakNum = 26 Then
                    sTripushkarVTN = "There is combination of Sunday/Tuesday/Saturday, Bhadra Tithi (2/7/12) & Tripuskar Nakshatra(5/14/23). So, Dvipuskar Yoga occurs. (Muhurta Chintamani/Page-116)"
                End If
            End If
            '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
        Case 3 'Mangalvaar
            sLordV = "Kartikey"
            iVisGhatiV = 12: sInvalidMuhu30V = "Vanhi-Pitri"
            sDishaShoolV = "Journey of north & North-West direction is inauspicious (Disha shool), as a remedy eat Gud (Jaggery) (or soil) before start. Journey preferable after taking food."
            sKalaVaasV = "West": sDohadV = "Kaanji"
            '~~~~~~~~~~~~~~~~~~~~~~~~~~~~
            If iTit16 = 1 Or iTit16 = 6 Or iTit16 = 11 Then sAmritYogVT = "Tuesday and Nanda Tithi (1/6/11)"
            If iTit16 = 5 Then sDagdhaYogVT = "Tuesday and Panchami"
            If iTit16 = 7 Then
                sHutasanYogVT = "Tuesday and Saptami"
                sVishYogaVT = "Tuesday and Saptami"
            End If
            If iTit16 = 10 Then sAdhamYogVT = "Tuesday and Dasami"
            '~~~~~~~~~~~~~~~~~~~~~~~~~~~~
            If iNakNum = 1 Or iNakNum = 26 Or iNakNum = 3 Or iNakNum = 9 Then sSarvarthSidhiYogVTN = "Tuesday and Nakshatra No. 1/3/9/26"
            If iNakNum = 6 Then sYamghantYogVN = "Tuesday and Ardra (avoid initial 8 ghaties)"
            If iNakNum = 21 Then sDagdhaNakVN = "Tuesday and U.Shadha"
            If iNakNum = 23 Then sUtpatYogVN = "Tuesday and Dhanistha"
            If iNakNum = 24 Then sMrityuYogVN = "Tuesday and Shatbhisa"
            If iNakNum = 25 Then sKanaYogVN = "Tuesday and P.Bhadrapada"
            If iNakNum = 26 Then sSidhiYogVTN = "Tuesday and U.Bhadrapada"
            'Misc
            If iNakNum = 1 Then tt ("Today's Vara is Tuesday and Nakshatra is Ashwini, so this is inauspicious for Entrance in New House Muhurta (Muhurta Chintamani/Page-27).")
        Case 4 'Budhvaar
            sLordV = "Vishnu"
            iVisGhatiV = 10: sInvalidMuhu30V = "Abhijit"
            sDishaShoolV = "Journey of north (Ishaan & South-East) direction is inauspicious (Disha shool), as a remedy eat Til (or flower) before start."
            sDohadV = "Outaya Dhoodh (milk)"
            '~~~~~~~~~~~~~~~~~~~~~~~~~~~~
            If iTit16 = 3 Or iTit16 = 8 Or iTit16 = 13 Then sAmritYogVT = "Wednesday and Jaya Tithi (3/8/13)"
            If iTit16 = 8 Then sHutasanYogVT = "Wednesday and Ashtami"
            If iTit16 = 3 Then sDagdhaYogVT = "Wednesday and Tritiya"
            If iTit16 = 2 Then sVishYogaVT = "Wednesday and Dvitiya"
            If iTit16 = 9 Then sAdhamYogVT = "Wednesday and Navami"
            If iTit16 = 1 Then sAdhamYogVT = "Wednesday and Pratipada (called Samvartak-Yoga being Wednesday+Pratipada specific - Muhurta Chintamani/Page-17)"
            '~~~~~~~~~~~~~~~~~~~~~~~~~~~~
            If iNakNum = 4 Or iNakNum = 17 Or iNakNum = 13 Or iNakNum = 3 Or iNakNum = 5 Then sSarvarthSidhiYogVTN = "Wednesday and Nakshatra No.3/4/5/13/17"
            If iNakNum = 19 Then sYamghantYogVN = "Wednesday and Moola (avoid initial 8 ghaties)"
            If iNakNum = 23 Then sDagdhaNakVN = "Wednesday and Dhanistha"
            If iNakNum = 27 Then sUtpatYogVN = "Sunday and Revati"
            If iNakNum = 1 Then sMrityuYogVN = "Wednesday and Ashwini (Avoid initial 12 Ghaties)"
            If iNakNum = 2 Then sKanaYogVN = "Sunday and Bharani"
            If iNakNum = 3 Then sSidhiYogVTN = "Tuesday and Kritika"
        Case 5 'Guruvara
            sLordV = "Brahma"
            iVisGhatiV = 7: sInvalidMuhu30V = "Toy-Raksha"
            sDishaShoolV = "Journey of south & South-East direction is inauspicious (Disha shool), as a remedy eat Dahi (curd) before start."
            sKalaVaasV = "south": sDohadV = "Dahi"
            '~~~~~~~~~~~~~~~~~~~~~~~~~~~~
            If iTit16 = 4 Or iTit16 = 9 Or iTit16 = 14 Then sAmritYogVT = "Thursday and Rikta Tithi (4/9/14)"
            If iTit16 = 9 Then sHutasanYogVT = "Thursday and Navami"
            If iTit16 = 6 Then sDagdhaYogVT = "Thursday and Sasthi"
            If iTit16 = 8 Then
                sVishYogaVT = "Thursday and Astami"
                sAdhamYogVT = "Thursday and Astami"
            End If
            '~~~~~~~~~~~~~~~~~~~~~~~~~~~~
            If iNakNum = 1 Or iNakNum = 27 Or iNakNum = 17 Or iNakNum = 7 Or iNakNum = 8 Then sSarvarthSidhiYogVTN = "Thursday and Nakshatra No.1/7/8/17/27"
            If iNakNum = 3 Then sYamghantYogVN = "Thursday and Kritika (avoid initial 8 ghaties)"
            If iNakNum = 12 Then sDagdhaNakVN = "Thursday and U.Phalguni"
            'Being a group of Fours, so not disturbed
            If iNakNum = 4 Then sUtpatYogVN = "Thursday and Rohini"
            If iNakNum = 5 Then sMrityuYogVN = "Thursday and Mrigshira (Avoid initial 12 Ghaties)"
            If iNakNum = 6 Then sKanaYogVN = "Thursday and Ardra"
            If iNakNum = 7 Then sSidhiYogVTN = "Thursday and Punarvasu"
            'Misc
            If iNakNum = 8 Then tt ("Current Vara is Thursday and Nakshatra is Pushya, so this combination is inauspicious for Marriage Muhurta (Muhurta Chintamani/Page-27).")
        Case 6 'Shukarvara
            sLordV = "Indra"
            iVisGhatiV = 5: sInvalidMuhu30V = "Vanhi-Pitri"
            sDishaShoolV = "Journey of West & South-West direction is inauspicious (Disha shool), as a remedy eat Joun (or Ghee) before start."
            sKalaVaasV = "South-East": sDohadV = "Katcha Dhoodh (milk)"
            '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
            If iTit16 = 2 Or iTit16 = 7 Or iTit16 = 12 Then sAmritYogVT = "Friday and Bhadra Tithi (2/7/12)"
            If iTit16 = 7 Then sAdhamYogVT = "Friday and Saptami"
            If iTit16 = 8 Then sDagdhaYogVT = "Friday and Astami"
            If iTit16 = 9 Then sVishYogaVT = "Friday and Navami"
            If iTit16 = 10 Then sHutasanYogVT = "Friday and Dasami"
            '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
            If iNakNum = 1 Or iNakNum = 27 Or iNakNum = 17 Or iNakNum = 7 Or iNakNum = 22 Then sSarvarthSidhiYogVTN = "Friday and Nakshatra No.1/7/17/22/27"
            If iNakNum = 4 Then sYamghantYogVN = "Friday and Rohini (avoid initial 8 ghaties)"
            If iNakNum = 18 Then sDagdhaNakVN = "Friday and Jyestha"
            'Being a group of Fours, so not disturbed
            If iNakNum = 8 Then sUtpatYogVN = "Friday and Pusya"
            If iNakNum = 9 Then sMrityuYogVN = "Friday and Ashlesha (Avoid initial 12 Ghaties)"
            If iNakNum = 10 Then sKanaYogVN = "Friday and Magha"
            If iNakNum = 11 Then sSidhiYogVTN = "Friday and P.Phalguni"
        Case 7 'Shanivaar
            sLordV = "Kala"
            iVisGhatiV = 25: sInvalidMuhu30V = "Eesh-Saarp"
            sDishaShoolV = "Journey of east & Ishaan direction is inauspicious (Disha shool), as a remedy eat Urad (or Til) before start. Journey preferable in twilight time."
            sDohadV = "Til and Rice"
            '~~~~~~~~~~~~~~~~~~~~~~~~~~~~
            If iTit16 = 5 Or iTit16 = 10 Or iTit16 = 15 Then sAmritYogVT = "Saturday and Poorna Tithi (5/10/15)"
            If iTit16 = 6 Then sAdhamYogVT = "Saturday and Sasthi"
            If iTit16 = 7 Then sVishYogaVT = "Saturday and Saptami"
            If iTit16 = 9 Then sDagdhaYogVT = "Saturday and Navami"
            If iTit16 = 11 Then sHutasanYogVT = "Saturday and Ekadashi"
            '~~~~~~~~~~~~~~~~~~~~~~~~~~~~
            If iNakNum = 4 Or iNakNum = 22 Or iNakNum = 15 Then sSarvarthSidhiYogVTN = "Saturday and Nakshatra No.4/15/22"
            If iNakNum = 13 Then
                sYamghantYogVN = "Saturday and Hasta (avoid initial 8 ghaties)"
            End If
            If iNakNum = 27 Then sDagdhaNakVN = "Saturday and Revati"
            'Being a group of Fours, so not disturbed
            If iNakNum = 12 Then sUtpatYogVN = "Saturday and P.Phalguni"
            If iNakNum = 13 Then sMrityuYogVN = "Saturday and Hasta"
            If iNakNum = 14 Then sKanaYogVN = "Saturday and Chitra"
            If iNakNum = 15 Then sSidhiYogVTN = "Saturday and Svati"
            'Vara+Tithi+Nakshatra Janya Yoga
            '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
            'Dvipuskar, Tripuskar: Bhadra Tithies+Ravi/Mangal/Shani+Dvipuskar Nakshatras(which have 2 charans in a rashi
            'Those having 3 charans in a rashi are called Tri-Pushkar Nakshatras (Muhurta Chintamani/Page-116)
            If (iTit16 = 2 Or iTit16 = 7 Or iTit16 = 12) Then
                If iNakNum = 5 Or iNakNum = 14 Or iNakNum = 23 Then
                    sDvipushkarVTN = ""
                ElseIf iNakNum = 3 Or iNakNum = 7 Or iNakNum = 12 Or iNakNum = 16 Or iNakNum = 21 Or iNakNum = 26 Then
                    sTripushkarVTN = "There is combination of Sunday/Tuesday/Saturday, Bhadra Tithi (2/7/12) & Tripuskar Nakshatra(5/14/23). So, Dvipuskar Yoga occurs. (Muhurta Chintamani/Page-116)"
                End If
            End If
            '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
            'Misc
            If iNakNum = 4 Then tt ("Today's Vara is Saturday and Nakshatra is Rohini, so this is inauspicious for journey Muhurta.")
    End Select
    '-----------------------------------------------------------
    tt (""): tt ("NAME OF CURRENT HINDU VARA:")
    tt ("Today's weekday as per Hindu astrology is " & sVaarHindu)
    '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    'Lord of Vaar
    tt (""): tt ("LORD OF VARA:")
    tt ("Lord of this Vara is " & sLordV)
    '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    'Vish-Ghaties of Vara (fixed 4 Ghaties starting from above given Ghati)
    tt (""): tt ("VISH-GHATIES OF VARA:")
    'dX = CInt(iVisGhatiV)
    tt ("Current Vara's inauspicious Vish-Ghati time is from " & Kla(FNDM(dSunRiseTime + iVisGhatiV / 2.5)) & " hrs. to " & Kla(FNDM(dSunRiseTime + (iVisGhatiV + 4) / 2.5)) & " hrs.")
    '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    tt (""): tt ("PROHIBITED MUHURTA OUT OF 30-SHIV-DVI-GHATIKA-MUHURTAS:")
    tt ("On this Vara, use of " & sInvalidMuhu30V & ", out of 30-Shiv-Dvi-Ghatika-Muhurtas, is inauspicious")
    '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    'Amrit Yoga (Vara+Tithi)
    tt (""): tt ("AMRIT YOGA:")
    If sAmritYogVT = "" Then
        tt ("Auspicious Amrit Yoga does not occur presently. (Vara+Tithi yoga, Muhurta Chintamani/P16)")
    Else
        'Sunday or Tuesday +Nanda(1,6,11), Monday or Friday + Bhadra(2,7,12),  Wednesday + Jaya(3,8,13, 'Thursday + Rikta(4,9,14), Saturday + Poorna(5,10,15)
        tt ("Auspicious Amrit Yoga is taking place currently as there is combination of " & sAmritYogVT)
        tt ("Almost any job can be initiated/performed during this auspicious Muhurta. (Muhurta Chintamani/Page-16)")
    End If
    If sAmritYogVT <> "" And sSidhiYogVTN <> "" Then
        tt ("Amrit Sidhi Yog and Sidhi Yog fall on same day, it is Vish Yog (poisonous) " & "instead of Amrit, so avoid this Muhurata for auspicious activities")
        tt (" AMRIT SIDHI YOGASCH YADYEKDINE BHAVET, TADINANTU BHAVENASTAM MADHU SARAP VISH  TATHA.")
    End If
    '--------------------------------------------------------------
    'Hutasana Yoga (Var+Tithi)
    tt (""): tt ("HUTASHAN YOGA:")
    If sHutasanYogVT = "" Then
        tt ("Inauspicious Hutasana Yoga is not occurrring presently. (Muhurta Chintamani/Page-21)")
    Else
        tt ("Inauspicious Hutasana Yoga occurs today as there is combination of " & sHutasanYogVT & " (Muhurta Chintamani/Page-21)")
        tt ("This is applicable only for places falling between the Himalayas and Vindhyachala mountains - Garga says.")
        tt ("In dire necessity, perform required activity by abandoning initial 8 Ghaties (Brihad Jyotish Sara/Nak.P./Page-29)")
    End If
    '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    'Dagdha Tithi Yoga (Vara+Tithi)  Muhurta Ganpati/Page-47, Muhurta Chintamani/Page-21
    tt (""): tt ("DAGDHA YOGA:")
    If sDagdhaYogVT = "" Then
        tt ("Inauspicious Dagdha Yoga (Vara+Tithi) does not fall at present (Muhurta Ganpati/Page-47, Muhurta Chintamani/Page-21)")
    Else
        'Dagdha and Hutashan yoga fall on same Vara+Tithi
        tt ("Inauspicious Dagdha Tithi Yoga (Vara+Tithi) falls at present  as there is combination of " & sDagdhaYogVT)
        tt ("This is applicable only for places falling between the Himalayas and Vindhyachala mountains - Garga says.")
        tt ("In dire necessity, perform required activity by abandoning initial 8 Ghaties (Brihad Jyotish Sara/Nak.P./Page-29)")
    End If
    '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    'Vish Yoga of Tithies (Vara+Tithi)
    tt (""): tt ("VISH YOGA:")
    If sVishYogaVT = "" Then
        tt ("Inauspicious Vish Yoga (specific Vara+Tithi) does not fall at present (MG/Page 47, Muhurta Chintamani/Page-21)")
    Else
        tt ("Inauspicious Vish Yoga (specific Vara+Tithi) falls at present (MG Page 47, Muhurta Chintamani/Page-21)")
        tt ("This is applicable only for places falling between the Himalayas and Vindhyachala mountains - Garga says.")
        tt ("In dire necessity, perform required activity by abandoning initial 8 Ghaties (Brihad Jyotish Sara/Nak.P./Page-29)")
    End If
    '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    'Adham Yoga (Vara+Tithi)
    tt (""): tt ("ADHAM YOGA:")
    If sAdhamYogVT = "" Then
        tt ("Inauspicious Adham Yoga (specific Vara+Tithi) does not fall at present (MG Page 47, Muhurta Chintamani/Page-21)")
    Else
        tt ("Inauspicious Adham Yoga falls at present as there is combination of " & sAdhamYogVT & "(MG Page 47, Muhurta Chintamani/Page-17)")
        tt ("In dire necessity, perform required activity by abandoning initial 8 Ghaties (Brihad Jyotish Sara/Nak.P./Page-29)")
    End If
    tt ("There is confusion in nomenclature of this Yoga. As per Peeyushdhara commentary, general name is 'Adham Yoga', specific day+Tithi is 'Krakach' or 'Samvartak'.")
    '--------------------------------------------------------------
    'Sarvartha Sidhi Yoga (Vara+Nakshatra)
    tt (""): tt ("SARVARTHA SIDHI YOGA:")
    If sSarvarthSidhiYogVTN = "" Then
        tt ("Auspicious Sarvarth Sidhi Yoga is not occurring currently. (Muhurta Chintamani/P16)")
    Else
        tt ("Auspicious Sarvarth Sidhi Yoga is occurring currently as there is combination of " & sSarvarthSidhiYogVTN & " (Muhurta Chintamani/P16)")
    End If
    '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    'Utpata Yoga (Vara+Nakshatra)
    tt (""): tt ("UTPAAT YOGA:")
    If sUtpatYogVN = "" Then
        tt ("Utpata Yoga is not occurring currently (Muhurta Chintamani/Page-31).")
    Else
        tt ("Utpata Yoga is occurring currently as there is combination of " & sUtpatYogVN & " (Muhurta Chintamani/Page-31)")
    End If
    '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    'Mrityu Yoga (Vara+Nakshatra)
    tt (""): tt ("MRITYU YOGA:")
    If sMrityuYogVN = "" Then
        tt ("Inauspicious Mrityu Yoga (Vara+Nakshatra) does not fall at present (MG Page-47, Muhurta Chintamani/Page-31)")
    Else
        tt ("Inauspicious Mrityu-Yoga occurs presently as there is combination of " & sMrityuYogVN & " (MG Page-47, Muhurta Chintamani/Page-21)")
    End If
    '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    'Kana Yoga (Vara+Nakshatra)
    tt (""): tt ("KAAN YOGA:")
    If sKanaYogVN = "" Then
        tt ("Inauspicious Kana Yoga is not occurring currently (Muhurta Chintamani/Page-31).")
    Else
        tt ("Inauspicious Kana Yoga is occurring currently as there is combination of " & sKanaYogVN & " (Muhurta Chintamani/Page-31)")
    End If
    '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    'Sidhi Yoga (Vara+Nakshatra)
    tt (""): tt ("SIDHI YOGA:")
    If sSidhiYogVTN = "" Then
        tt ("Sidhi Yoga is not occurring currently (Muhurta Chintamani/Page-31).")
    Else
        tt ("Sidhi Yoga is occurring currently as there is combination of " & sSidhiYogVTN & " (Muhurta Chintamani/Page-31)")
        tt ("It is desirable Muhurta to initiate/perform any Shubh Karya")
    End If
    '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    'Yamghanta Yoga (Vara+Nakshatra)
    tt (""): tt ("YAMGHANT YOGA:")
    If sYamghantYogVN = "" Then
        tt ("Inauspicious Yamghanta Yoga (Vara+Nakshatra) does not fall at present (Muhurta Ganpati/Page-47)")
    Else
        tt ("Inauspicious Yamghanta-Yoga occurs currently as there is combination of " & sYamghantYogVN & " (Muhurta Chintamani/Page-21)")
        tt ("This is applicable only for places falling between the Himalayas and Vindhyachala mountains - Garga says.")
        tt ("In dire necessity, perform required activity by abandoning initial 8 Ghaties (Brihad Jyotish Sara/Nak.P./Page-29)")
    End If
    '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    'Dagdha Nakshatra (Vara+Nakshatra)
    tt (""): tt ("DAGDHA NAKSHATRA YOGA:")
    If sDagdhaNakVN = "" Then
        tt ("Inauspicious Dagdha Yoga (Vara+Nakshatra) does not fall at present (Muhurta Ganpati, Page 49).")
    Else
        tt ("Inauspicious Dagdha-Nakshatra falls presently as there is combination of " & sDagdhaNakVN & " (Muhurta Chintamani/Page-16, MG Page-47)")
        tt ("This is applicable only for places falling between the Himalayas and Vindhyachala mountains - Garga says.")
    End If
    '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
AnandAdi27Yog:
    'Anand-Adi 27 Yogas (Vara+Nakshatra)
    tt (""): tt ("ANAND-ADI 27-YOGA:")
    Call AnandAdi27Yog
    'Display has been made in called module.
    'If sOptionSub <> "Max_Report" Then Exit Sub
    '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    'Dvipushkara Yoga (Vara+Tithi+Nakshatra)
    tt (""): tt ("DVI-PUSHKARA YOGA")
    If sDvipushkarVTN = "" Then
        tt ("Dvi-Pushkara Yoga is unavailable presently. (Muhurta Chintamani/Page-116)")
    Else
        tt ("There is combination of Sunday/Tuesday/Saturday, Bhadra Tithi (2/7/12) & Dvipuskar Nakshatra(5/14/23). So, Dvipuskar Yoga occurs. (Muhurta Chintamani/Page-116)")
        tt ("Tri-Pushkara Nakshatras are those which have 3 Charnas (quarters) in a Rashi.")
        tt ("If some event takes place in Tripuskar Yog, it is two times more. May it be positive or may it be negative. (Muhurta Chintamani/P116)")
    End If
    'Tripushkara Yoga(Vara+Tithi+Nakshatra)
    tt (""): tt ("TRI-PUSHKARA YOGA")
    If sTripushkarVTN = "" Then
        tt ("Tri-Pushkara Yoga is unavailable presently. (Muhurta Chintamani/Page-116)")
    Else
        tt ("There is combination of Sunday/Tuesday/Saturday, Bhadra Tithi (2/7/12) & Dvipuskar Nakshatra(5/14/23). So, Dvipuskar Yoga occurs. (Muhurta Chintamani/Page-116)")
        tt ("Tri-Pushkara Nakshatras are those which have 3 Charnas (quarters) in a Rashi.")
        tt ("If some event takes place in Tripuskar Yog, it is two times more. May it be positive or may it be negative. (Muhurta Chintamani/P116)")
    End If
    '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    'Cancellation of Vara through Edibles (Vara Dosha Parihara):
    tt ("CANCELLATION OF VARA DOSHA:") '???MR what is Srikhand
    Txt = CStr(Choose(iVaarAnkHindu, "donate Tambool (Paan)", "donate Srikhand", "donate food", "offer flowers", "namaskara to Brahma & Vishnu", "donate beautiful cloth", "massage with oil"))
    tt ("")
    tt ("1. To get rid of evil effect of any kind of current Vara, " & Txt & " (Samhita Pradeep/MC/P-218)") 'Muhurta Chintamani/Page-218
    tt ("")
    tt ("2. As a remedial measure of any kind of Vara-Dosha, one may give in charity golden ornament filled with gems.")
    tt ("Charity may be given to king. (Muhurta Ganpati/P44)")
    tt ("")
    tt ("3. All Yogas forming through any combination of 'Tithi and Vara' or 'Tithi and Nakshatra' or 'Vara and Nakshatra' or 'Tithi, Vara and Nakshatra' are applicable for " & "Banga (Bengal), Khasa (mountaneous polulated areas of the Himalayas) and Hoona - around North Mangolia, Muhurta Chintamani/P32)")
    tt ("4. These Yogas have negligible effect in night, says Vashistha).")
    tt ("5. Some say these are Shubha in the afternoon while others say after expiry of one Prahra.)")
    'If sOptionSub <> "Max_Report" Then Exit Sub
    '=======================================================================================================
Tithi_Shudhi:
    'Tithi Vichar:
    Dim iRandhraTithi As Integer
    Dim iVisGhatiT As Integer
    Dim sLordT As String = ""
    Dim sGandatT As String = ""
    sGandatT = "Inauspicious Tithi Gandata is not occurring today" 'Muhurta Ganpati, Page 49
    Dim sYugAdiTithi As String = ""
    Dim sManuAdiTithi As String = ""
    Dim sKalpAdiTithi As String = ""
    tt (""): tt ("CHANDRA TITHI (LUNAR DAY):")
    tt ("Tithi is a Lunar day. This is very important concept in Hindu Astrology. " & "As seen from earth, Sun and Moon revolves around the earth. When fast moving Moon touches the Sun, it is Amavasya. " & "Due to fast speed, Moon moves forward, the 1st Tithi forms and lasts as long as Moon does not cover 12 degrees from Sun. " & "When the difference of the Moon gains exactly 12 degrees or its multiple on that of the Sun and " & "as such there are 30 Tithies in a lunar month. A difference of 12 degrees indicates the ending of the 1st Tithi, " & "24 that of the 2nd Tithi and so on. ")
    tt ("When Moon is within 180 degrees from Sun, this time period is called 'Shukla Paksha' (Bright half) when nights are illuminated else 'Krishna Paksha' (dark half)")
    tt ("Tithies are known from Shukla 1 to Shukla 15 (Poornima) " & "and again from Krishna 14 and then Krishna 30 (Amavasya or New Moon)")
    tt ("There are 30 Tithies in a month, 15 Tithies in Shukla Paksha and 15 in Krishna Paksha. " & "Moon is full on Poornima and is powerful but on Amavasya Moon disappears and is weak. So, Amavasya, one day before & after Amavasya  are bad tithis for auspicious deeds. Consider other Tithies likewise." & "Further, as a general rule, tithi number 2, 3, 5, 7, 10, 11, 13, 14 are auspicious." & "Tithi number 4, 6, 8, 9, 12, 14 are called 'Paksha-Randhra-Tithies' and are inauspicious. In dire need, these inauspicious " & "tithies can be used by abandoning beginning 3 hours 12 minutes(8 ghaties) for tithi number 4 (3h12m=4). " & "Similarly 3h36m=6, 5h36m=8, 10h=9, 4hr=12, 2hr=14 be abandoned to perform required task.")
    tt ("")
    'Yug-Adi, Manu-Adi, Kalpa-Adi Tithies
    'Only 'Akshay Tritiya' is best Muhurta, all other Yuga-adi and Manu-adi tithies are to be abandoned in auspicious activities.
    tt ("Tithies of Commencement of Kalpa, Manvantra and Yuga")
    tt ("There are 4 Yugas namely Satyuga, Dvapra, Treta and Kaliyuga. Kali-Yuga commenced on Asvina Krishna Trayodasi, (about 5113 years ago as on 2012) " & "Dwapra yuga commenced on Phalguna Amavasya (5113+432000x2), Treta began on Vaisakh Shukla Tritiya (5113+432000x2 + 432000x3 years ago) " & "and Satyuga began on Kartika Sukla Navami (5113+432000x2 + 432000x3 + 432000x4 years ago). " & "These tithies are to be abandoned to initiate any auspicious activity excepting " & "Treta's commencement. Dana-dharma (donation-religion) etc. done on these 3 tithies gives many-fold 'Punya' to the doer." & "Treta's beginning tithi called 'Akshay Tritiya', is one of the most auspicious Muhurtas for any activity to be undertaken.")
    tt ("A Mahayuga is total of Kaliyuga+Treta+Dvapra+Satyuga. Such 71 Mahayugas compose 1 Manvantra (Manu). " & "Such 14 Manus compose 1 Kalpa.  All auspicious activities are not to be initiated on beginning Tithies " & "of Manvantras and Kalpas. Dana-Dharma (donation & religious activities) done on these tithies " & "give many-fold 'Punya' to the doer. Manu-Adi Tithies of these 14 Manus are " & "1=Ashwin Shukla Navami, 2=Magh Shukla Saptami, 3=Bhadrapad Shukla Tritiya, 4=Chaitra Shukla Tritiya, 5=Kartika Shukla Dwadasi" & "6=Asada S10, 7=Jyestha Poornima, 8=Asadha Poornima, 9=Phalguna Poornima, 10=Chaitra Poornima, 11=Kartika Poornima, " & "12=Bhadrapad Kishna-8, 13=Pausa Shukla 11, 14=Bhadrapad Amavasya")
    tt ("Kalpa-Adi Tithies are Koorma - 1=Chaitra Shukla 1,  2=Parthiva - Vaisakha Shukla 3, " & " 3=Savitar - Kartika Shukla 8,  4=Pralaya - Mrigsirsa Shukla 9,  5=Vaarah - Magh Shukla 13, " & " 6=Braham - Phalgun Krishna 9. Use of beginning Tithi of Kalpa is not prescribed in Major Granthas. So, given for knowledge sake.")
    '------------------------------------------------------------------------------------------------------------------
    Select Case iTit16 'iTithiNum
        Case 1 'Pratipada
            sLordT = "Agani"
            iVisGhatiT = 15: iDagdhLgn1T = 7: iDagdhLgn2T = 10: sGandatT = "Beginning 24 minutes"
            sYoginiVasaT = "East": sDohadT = "Aak-Patra": sYatraMuhT = "is unfavourable": If iTithiNum = 16 Then sYatraMuhT = "is Outstanding"
            If sChanderMonthName = "Bhadrapada" Then sShunyaTithi = "Current Tithi is Shoonya Tithi being Bhadrapada and Pratipada." 'Muhurta Chintamani/Page-22
            If sChanderMonthName = "Chaitra" And iTithiNum = 1 Then sKalpAdiTithi = "Koorma Kalpa commenced on current Chaitra Shukla Pratipada, inauspicious."
        Case 2 'Dvitiya
            sLordT = "Brahma"
            sYoginiVasaT = "North": iVisGhatiT = 5: sYatraMuhT = "leads to success": sDohadT = "Mahda"
            If iSaurMonthNum = 9 Or iSaurMonthNum = 12 Then sDagdhaMT = sSaurMonthName & " & Dvitiya Tithi forms Dagdha Tithi yog." 'Muhurta Ganpati/Page-161
            If sChanderMonthName = "Vaisakha" Or sChanderMonthName = "Shravana" Or sChanderMonthName = "Bhadrapada" Then sShunyaTithi = "Current Tithi is Shoonya Tithi being " & sChanderMonthName & " and Dvitiya."
        Case 3 'Tritiya
            sLordT = "Parvati"
            iVisGhatiT = 8: iDagdhLgn1T = 5: iDagdhLgn2T = 10 'iDagdhLgn1T = "Simha & Makara" '??? MR
            sYoginiVasaT = "South-East": sYatraMuhT = "favours lands, property and auspiciousness.": sDohadT = "Ghee"
            If sChanderMonthName = "Shravana" Then sShunyaTithi = "Current Tithi is Shoonya Tithi being Shravana and Tritiya."
            If sChanderMonthName = "Phalguna" And iTithiNum = 3 Then sShunyaTithi = "Current Tithi is Shoonya Tithi being Phalguna and Shukla-Tritiya."
            If iTithiNum = 3 And sChanderMonthName = "Vaisakha" Then sYugAdiTithi = "'Treta Yuga' commenced on current Vaisakha Shukla Tritiya. This is one of the best Muhurta of the year (called 'Anpuchh Muhurta' in Punjabi)"
            If sChanderMonthName = "Bhadrapada" And iTithiNum = 3 Then sManuAdiTithi = "3rd Manvantar commenced on current Bhadrapad Shukla Tritiya, so inauspicious."
            If sChanderMonthName = "Chaitra" And iTithiNum = 3 Then sManuAdiTithi = "4th Manvantar commenced on current Chaitra Shukla Tritiya, so inauspicious."
            If sChanderMonthName = "Vaisakha" And iTithiNum = 3 Then sKalpAdiTithi = "Parthiva Kalpa commenced on current Vaisakha Shukla Tritiya, so inauspicious."
        Case 4 'Chaturthi
            sLordT = "Ganesha"
            iRandhraTithi = 8: iVisGhatiT = 15
            sYatraMuhT = "creates quarrels.": sYoginiVasaT = "South-West": sDohadT = "Imali"
            If iSaurMonthNum = 2 Or iSaurMonthNum = 11 Then sDagdhaMT = sSaurMonthName & " & Chaturthi Tithi forms Dagdha Tithi yog."
            If sChanderMonthName = "Pausa" Then sShunyaTithi = "Current Tithi is Shoonya Tithi being Pausa and Chaturthi."
            If sChanderMonthName = "Kartika" And iTithiNum = 14 Then sShunyaTithi = "Current Tithi is Shoonya Tithi being Kartika and Shukla-Chaturthi."
            If sChanderMonthName = "Jyestha" Or sChanderMonthName = "Phalguna" And iTithiNum = 29 Then sShunyaTithi = "Current Tithi is Shoonya Tithi being " & sChanderMonthName & " and Krishna-Chaturthi."
        Case 5 'Panchami
            sLordT = "Sarpa"
            iVisGhatiT = 7: iDagdhLgn1T = 3: iDagdhLgn2T = 6: sGandatT = "Ending 24 minutes"
            sYatraMuhT = "is beneficial.": sYoginiVasaT = "South": sDohadT = "Moong Daal"
            If sChanderMonthName = "Pausa" Then sShunyaTithi = "Current Tithi is Shoonya Tithi being Pausa and Panchami."
            If sChanderMonthName = "Kartika" Or sChanderMonthName = "Magha" And iTithiNum = 20 Then sShunyaTithi = "Current Tithi is Shoonya Tithi being " & sChanderMonthName & " and Krishna Panchami."
        Case 6 'Shasthi
            sLordT = "Kartikeya"
            iVisGhatiT = 5: iRandhraTithi = 9: sGandatT = "Beginning 24 minutes"
            sYatraMuhT = "creates diseases and gives grief": sYoginiVasaT = "West": sDohadT = "Suvarna Prakshalit Jal (water)"
            If iSaurMonthNum = 1 Or iSaurMonthNum = 4 Then sDagdhaMT = sSaurMonthName & " & Sasthi Tithi forms Dagdha Tithi yog."
            If sChanderMonthName = "Asadha" And iTithiNum = 21 Then sShunyaTithi = "Current Tithi is Shoonya Tithi being Asadha and Krishna-Sasthi."
            If sChanderMonthName = "Magha" And iTithiNum = 6 Then sShunyaTithi = "Current Tithi is Shoonya Tithi being Magha and Shukla-Sasthi."
        Case 7 'Saptami
            sLordT = "Surya"
            iVisGhatiT = 4: iDagdhLgn1T = 9: iDagdhLgn2T = 4
            sYatraMuhT = "favours dainty food and luxuries": sYoginiVasaT = "North-West": sDohadT = "Maal-Pua"
            If sChanderMonthName = "Margsirsa" Then sShunyaTithi = "Current Tithi is Shoonya Tithi being Margsirsa and Saptami."
            If sChanderMonthName = "Asadha" And iTithiNum = 7 Then sShunyaTithi = "Current Tithi is Shoonya Tithi being Asadha and Shukla-Saptami."
            If sChanderMonthName = "Magha" And iTithiNum = 7 Then sManuAdiTithi = "2nd Manvantar commenced on current Magha Shukla Saptami, so inauspicious."
        Case 8 'Ashtami
            sLordT = "Shankar"
            iVisGhatiT = 8: iRandhraTithi = 14
            sYatraMuhT = "may cause many diseases": sYoginiVasaT = "North-East": sDohadT = "Bijoura"
            If iSaurMonthNum = 3 Or iSaurMonthNum = 6 Then sDagdhaMT = sSaurMonthName & " & Astami Tithi forms Dagdha Tithi yog."
            If sChanderMonthName = "Chaitra" Or sChanderMonthName = "Margsirsa" Then sShunyaTithi = "Current Tithi is Shoonya Tithi being " & sChanderMonthName & " and Ashtami."
            If sChanderMonthName = "Bhadrapad" And iTithiNum = 23 Then sManuAdiTithi = "12th Manvantar commenced on current Bhadrapad Krishna Astami,"
            If sChanderMonthName = "Kartika" And iTithiNum = 8 Then sKalpAdiTithi = "Savitar Kalpa commenced on current Kartika Shukla Astami, so inauspicious."
        Case 9 'Navami
            sLordT = "Jagdamba"
            iVisGhatiT = 7: iRandhraTithi = 25: iDagdhLgn1T = 4: iDagdhLgn2T = 5
            sYatraMuhT = "may cause severe ill health.": sYoginiVasaT = "East": sDohadT = "Water"
            If sChanderMonthName = "Chaitra" Then sShunyaTithi = "Current Tithi is Shoonya Tithi being Chaitra and Navami."
            If iTithiNum = 9 And sChanderMonthName = "Kartika" Then sYugAdiTithi = "Satyuga commenced on current Kartika Shukla Navami, so inauspicious."
            If iTithiNum = 9 And sChanderMonthName = "Ashwina" Then sManuAdiTithi = "1st Manvantar commenced on current Ashwina Shukla Navami, so inauspicious."
            If sChanderMonthName = "Margsirsa" And iTithiNum = 9 Then sKalpAdiTithi = "Pralaya Kalpa commenced on current Margsirsa Shukla Navami, so inauspicious."
            If sChanderMonthName = "Phalguna" And iTithiNum = 24 Then sKalpAdiTithi = "Braham Kalpa commenced on current Phalguna Krishna Navami, so inauspicious."
        Case 10 'Dashami
            sLordT = "Yama Raj"
            iVisGhatiT = 10: sGandatT = "Ending 24 minutes"
            sYatraMuhT = "favours many things": sYoginiVasaT = "North": sDohadT = "Gau-Mootra"
            If iSaurMonthNum = 5 Or iSaurMonthNum = 8 Then sDagdhaMT = sSaurMonthName & " & Dashmi Tithi forms Dagdha Tithi yog."
            If sChanderMonthName = "Ashwina" Then sShunyaTithi = "Current Tithi is Shoonya Tithi being Ashwina and Dashami."
            If sChanderMonthName = "Asadha" And iTithiNum = 10 Then sManuAdiTithi = "6th Manvantar commenced on current Asadha Shukla Dasami, so inauspicious."
        Case 11 'Ekadashi
            sLordT = "Visve Dev"
            iVisGhatiT = 3: iDagdhLgn1T = 9: iDagdhLgn2T = 12: sGandatT = "Beginning 24 minutes"
            sYatraMuhT = "brings wealth.": sYoginiVasaT = "South-East": sDohadT = "Jou"
            If sChanderMonthName = "Ashwina" Then sShunyaTithi = "Current Tithi is Shoonya Tithi being Ashwina and Ekadashi."
            If sChanderMonthName = "Pausa" And iTithiNum = 11 Then sManuAdiTithi = "13th Manvantar commenced on current Pausa Shukla Ekadasi, so inauspicious."
        Case 12 'Dvadashi
            sLordT = "Vishnu"
            iVisGhatiT = 13: iRandhraTithi = 10
            sYatraMuhT = "may cause severe ill health.": sYoginiVasaT = "South-West": sDohadT = "Kheer"
            If iSaurMonthNum = 7 Or iSaurMonthNum = 10 Then sDagdhaMT = sSaurMonthName & " & Dvadashi Tithi forms Dagdha Tithi yog."
            If sChanderMonthName = "Vaisakha" Then sShunyaTithi = "Current Tithi is Shoonya Tithi being Vaisakha and Dwadashi."
            If sChanderMonthName = "Kartika" And iTithiNum = 12 Then sManuAdiTithi = "5th Manvantar commenced on current Kartika Shukla Dwadasi, so inauspicious."
        Case 13 'Tryodashi
            sLordT = "Kama Dev"
            iVisGhatiT = 14: iDagdhLgn1T = 8: iDagdhLgn2T = 12
            sYatraMuhT = "confers all SIDHIES": sYoginiVasaT = "South": sDohadT = "Gud"
            If sChanderMonthName = "Jyestha" And iTithiNum = 13 Then sShunyaTithi = "Current Tithi is Shoonya Tithi being Jyestha and Shukla Tryodashi."
            If iTithiNum = 28 And sChanderMonthName = "Ashwina" Then sYugAdiTithi = "Kaliyuga commenced on current Kartika Krishna Trayodasi, so inauspicious."
            If sChanderMonthName = "Magha" And iTithiNum = 13 Then sKalpAdiTithi = "Vaarah Kalpa commenced on current Magha Shukla Tryodashi, so inauspicious."
        Case 14 'Chaturdashi
            sLordT = "Shankar"
            iVisGhatiT = 7: iRandhraTithi = 5
            sYatraMuhT = "is quite inauspicious.": sYoginiVasaT = "West": sDohadT = "Blood"
        Case 15 'Purnima
            sLordT = "Chander"
            iVisGhatiT = 8: sGandatT = "Ending 24 minutes"
            sYatraMuhT = "is average.": sYoginiVasaT = "West": sDohadT = "Moong Daal"
            If sChanderMonthName = "Chaitra" And iTithiNum = 15 Then sManuAdiTithi = "10th Manvantar commenced on today being Chaitra Poornima. So, inauspicious."
            If sChanderMonthName = "Jyestha" And iTithiNum = 15 Then sManuAdiTithi = "7th Manvantar commenced on current Jyestha Poornima, so inauspcious."
            If sChanderMonthName = "Asadha" And iTithiNum = 15 Then sManuAdiTithi = "8th Manvantar commenced on current Asadha Poornima, so inauspcious."
            If sChanderMonthName = "Kartika" And iTithiNum = 15 Then sManuAdiTithi = "11th Manvantar commenced on current Kartika Poornima, so inauspicious."
            If sChanderMonthName = "Phalguna" And iTithiNum = 15 Then sManuYugAdiTithi = "9th Manvantar commenced on current Phalguna Poornima, so inauspicious."
        Case 16 'Amavasya
            sLordT = "Chander & Pitra"
            iVisGhatiT = 8
            sYatraMuhT = "is tobe abandoned.": sYoginiVasaT = "North-East": sDohadT = "Moong Daal"
            If sChanderMonthName = "Phalguna" And iTithiNum = 30 Then sYugAdiTithi = "Dvapar Yuga commenced on current Phalguna Amavasya, so inauspicious."
            If sChanderMonthName = "Bhadrapada" And iTithiNum = 30 Then sManuYugAdiTithi = "14th Manvantar commenced on current Bhadrapad Amavasya, so inauspicious."
    End Select
    '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    'Nanda-adi sangya, Muhurta Ganpati, Page 7
    iTit16 = iTithiNum Mod 5: If iTit16 = 0 Then iTit16 = 5
    Txt = CStr(Choose(iTit16, "Nanda (Marriage, journey, Upnayan, Partistha, Seemant, Chaul, Vastu. Lord is Shukra)", "Bhadra(Journey, marriage, ornaments, music, education, Shilp-karam, Ubtan lagana. Lord is Budha)", "Jaya (Journey, marriage, ornaments, music, education, Shilp-karam, Ubtan lagana. Lord is Mangala)", "Rikta (Electrical job, to slain, jobs - confinement, to harm, poison, fire, weapon). Lord is Shani)", "Poorna (Journey, marriage, ornaments, music, education, Shilp-karam, Ubtan lagana. Lord is Guru)"))
    tt (Txt & " - Muhurta Ganpati/Page-45")
    '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    tt (""): tt ("NAME OF CURRENT TITHI:")
    tt ("Name of Current Tithi is " & sTithiNam & ". Period of this Tithi is from " & sTitFromToTm)
    '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    tt (""): tt ("LORD OF TITHI:")
    tt ("Its lord is " & sLordT)
    '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    'Krishnanang Chaturdin - Chandra is weak from Krishan-13 to Shukla-1.
    tt (""): tt ("KRISHNANG CHATURDIN:")
    If iTithiNum >= 13 And iTithiNum <= 16 Then
        tt ("'Krishnanang Chaturdin' are going on as Tithi>12 and Tithi<17, Chandra is weak on this account.")
    Else
        tt ("'Krishnanang Chaturdin' are not going on as Tithi<13 or Tithi>16, Chandra is not weak on this account.")
    End If
    '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    'PERIOD OF VISH-GHATI IN CURRENT TITHI: There are 4 Vish-ghaties in each Tithi beginning from different Ghaties.
    tt (""): tt ("PERIOD OF VISH-GHATI IN CURRENT NAKSHATRA:")
    dX = FNFR(dTit) * 60 'Tithi Bhukat Kala (these are same are Ghaties)'???JS
    If dX >= iVisGhatiV And dX <= iVisGhatiV + 4 Then
        tt ("Inauspicious Vish-Ghati of current Tithi prevails at this time.")
    Else
        tt ("Inauspicious Vish-Ghati of current Tithi does not prevail at this time.")
    End If
    '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    tt (""): tt ("TITHI GANDAAT:")
    If sGandatT = "" Then
        tt ("There is no Tithi Gandaata currently.")
    Else
        tt ("Period of the Tithi Gandaata (treating tithi of 60 Ghati-duration) " & sGandatT & ". This time span is to be avoided for Shubh-Karyas.")
    End If
    '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    tt (""): tt ("RANDHRA TITHI:")
    If iRandhraTithi = 0 Then
        tt ("There is no Paksha Randhra Tithi currently (Muhurta Chintamani/Page-41).")
    Else
        tt ("Currently, Paksha Randhra Tithi is in opertion, avoid use of first " & iRandhraTithi & " Ghaties (treating tithi of 60 Ghati-duration)  This time span is to be avoided for Shubh-Karyas (Muhurta Chintamani/Page-41).")
    End If
    '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    'tt("") : tt("DAGDHA LAGNA:")
    'If iDagdhLgn1T = "" Then
    '    tt("No Lagna is Dagdha during this Tithi, so not inauspicious on this account. (Muhurta Chintamani/Page-24)")
    'Else
    '    tt("Dagdha Lagna during this Tithi is " & iDagdhLgn1T & ". This Lagna is to be avoided for Shubh-Karyas (Muhurta Chintamani/Page-24).")
    '    tt("Dagdha lagna is applicable for Madhyadesh (Madhya Pradesh) - Vaarahi Samhita, Muhurta Chintamani/Page-25")
    '    tt("In dire necessity, Lagna Shudhi may be explored.")
    'End If
    ''~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    tt (""): tt ("SHOONYA TITHI:")
    If sShunyaTithi = "" Then
        tt ("Current Tithi is not Maas Shoonya Tithi, so not inauspicious on this account. (Muhurta Chintamani/P22/S10)")
    Else
        tt (sShunyaTithi & " (Muhurta Chintamani/P22/S10)")
        tt ("Maas Shoonya Tithi is applicable for Madhyadesh (Madhya Pradesh) - (Peeyush-Vaarahi/Muhurta Chintamani/Page-25, Muhurta Ganpati/Page-58)")
        tt ("In dire necessity, Lagna Shudhi may be explored.")
    End If
    '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    tt (""): tt ("YUG-ADI TITHI:")
    Txt = " it is invalid Muhurta to initiate any auspicious activity." & "But an excellent Muhurta for performing 'Shradha' (offering food/Pind to expired father/grandfather/forefathers.....)" & "especially on 'Tirtha' places - Gaya, Prayag, Ganga, Kurukshetra, Narmada, Sriparvat, Prabhas, Shaligram, " & "Kashi, Godavari or 'Sripurushotam Kshetra'. First part of this Tithi will be more favourable."
    If sYugAdiTithi = "" Then
        tt ("Current Tithi is not Yug-Adi-Tithi, so not inauspicious on this account. (Muhurta Ganpati/Page-13)")
    Else
        tt (sYugAdiTithi & " (Muhurta Ganpati/Page-13)")
        tt (Txt)
        tt ("In dire necessity, Lagna Shudhi may be explored.")
    End If
    '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    tt (""): tt ("MANU-ADI TITHI:")
    If sManuAdiTithi = "" Then
        tt ("Current Tithi is not Manu-Adi-Tithi, so not inauspicious on this account. (Muhurta Ganpati/Page-14)")
    Else
        tt (sManuAdiTithi & " (Agani Purana/Ch-117/Page-254,Muhurta Ganpati/Page-14)")
        tt (Txt)
        tt ("In dire necessity, Lagna Shudhi may be explored.")
    End If
    '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    tt (""): tt ("KALPA-ADI TITHI:")
    If sKalpAdiTithi = "" Then
        tt ("Current Tithi is not Kalpa-Adi-Tithi, so not inauspicious on this account.")
    Else
        tt (sKalpAdiTithi)
        tt (Txt)
        tt ("In dire necessity, Lagna Shudhi may be explored.")
    End If
    Txt = ""
    '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    'REMEDY OF TITHI DOSHA
    tt (""): tt ("REMEDY OF TITHI DOSHA:")
    tt ("")
    tt ("1. As a remedial measure of any kind of Tithi-Dosha, one may give in charity rice.")
    tt ("")
    'TITHI+VAAR+NAKSHATRA DOSHA PARIHAAR:
    tt ("2. All Yogas forming through any combination of 'Tithi and Vara' or 'Tithi and Nakshatra' or 'Vara and Nakshatra' or 'Tithi, Vara and Nakshatra' are applicable for " & "Banga (Bengal), Khasa (mountaneous polulated areas of the Himalayas) and Hoona - around North Mangolia, Muhurta Chintamani/P32)")
    tt ("3. These Yogas have negligible effect in night, says Vashistha).")
    tt ("4. Some say these are Shubha in the afternoon while others say after expiry of one Prahra.)")
    'If sOptionSub <> "Max_Report" Then Exit Sub
    '=======================================================================================================
Nakshatra_Shudhi:
    'Nakshatra Vichar
    Dim sLordN As String = ""
    Dim sGandatN As String = "" 'Muhurta Ganpati, Page 49, Agani-Purana/P279.
    Dim sDhruvAdiDefN As String = ""
    Dim UrdhavAdiDefN As String = ""
    tt (""): tt ("NAKSHATRA (CONSTELLATION):")
    tt ("As measuring tool of length, 'Foot-Rule' has 12 inches printed on it. " & "Divide the same length of 12 inches into 27 equal parts. 12 inches are 12 Rashies " & "and number 27 corresponds to 27 Nakshatras. (A circle of 360 divided by 27 gives " & "13deg. 20minutes of arc). 1st Nakshatra forms by the entry of Moon in 1st part and " & "lasts up to its stay in this part.")
    tt ("In other words, A Nakshatra is completed when the longitude of Moon attains a value of " & "13degree 20 minutes or a multiple thereo When the longitude is 13-20, the 1st Nakshatra ends, " & "the same is 26-40, the 2nd Nakshatra ends and so on. " & "There are thus 27 Nakshatras which completed the circle of 360 degrees.")
    tt ("")
    tt ("NADI NAKSHATRAS: The Nakshatra in which one took birth is called 'Janam', 10th from  " & "Janam is 'Karma', 16th 'Saanghatik', 18th 'Saamudayik', 21st 'Aadhan' and " & "23rd 'Vinaash'. These 6 Nadi Nakshatras are for common person. For king, there are three " & "more, namely 'Jaati', 'Desh', 'Abhishek'. Vedha in 1.Janma Nadi causes Death, 2. Karma - Inconvenience, " & "3.Aadhan-Loss of wisdom, 4.Vinaash-Quarrel among relations, 5.Saamudayik-Inconvenience 6.Saanghatik-Loss " & "7.Jaati-Kula Nasha (Loss of joint family/caste people) 8.Desh-Loss of area " & "9.Abhishek-Imprisonment (Bandhan)- (Manasagari/Ch-4/Sh 1-2/Page-313)")
    tt ("Definition from Phaldeepika: (Ch-26/S28/Page-643) 'Aadhan' is 19th from Janam Nakshatra, Karma-10th, Vipat-3rd, Vinaash-22nd, Prayatri-5th, Vadha-7th")
    tt ("If Janam Nakshatra and above 6 Nakshatras are under Vedha will cause death. This series is different from nine 'Taara' used in Kundli-Milaan.")
    '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    'Gochar Phal for Janam Nakshatra
    tt (""): tt ("VEDHA DOSHA FOR JANAM NAKSHATRA ETC. - Phaldeepika/Ch26/S25/Page-643)")
    tt ("(This is different from PANCH OR SAPATA SHLAKA VEDH and stand calculated under this section")
    tt ("This page is being processed for 'Today's Panchang'. " & "So, Name Rashi, Shakuna Vichar etc. have not been taken into account.")
    'Swastik' or SARVTO-BHADRA' means of same style from all directions.
    'A house having 4 gates in 4 directions is called 'Sarvto Bhadra' Aakar ka Ghar PD/Page-656
    tt ("Therefore, various Chakras like 'SARVTO BHADRA', " & "'SHAT-PAD' etc. (Manasagari/Ch-4/Page303-312) " & "requiring Name-Rashi have not been considered.")
    '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    Select Case iNakNum
        Case 1 'Ashwini
            sLordN = "Ashwini Kumar, (Naastya)": sDhruvAdiDefN = "Kshipar": UrdhavAdiDefN = "Triyak-Mukh"
            iVisGhatiN = 50: sGandatN = "initial 2 ghaties"
            sYatraAshubhKaalN = "before mid-night": sYatraDigDwarN = "Ashwini": sDohadN = "Urad, Jou"
            'sShunyaNak
            If sChanderMonthName = "Chaitra" Or sChanderMonthName = "Pausa" Then sShunyaNak = "Current Nakshatra is Shoonya Nakshatra being " & sChanderMonthName & " and Ashwini."
        Case 2 'Bharani
            sLordN = "Yama (Antak)": sDhruvAdiDefN = "Ugra": UrdhavAdiDefN = "Adho-Mukh"
            iVisGhatiN = 24
            sYatraAshubhKaalN = "mid-night": sYatraAshubhGhatiN = "7": sDohadN = "Til"
            'sShunyaNak
            If sChanderMonthName = "Chaitra" Or sChanderMonthName = "Phalguna" Then sShunyaNak = "Current Nakshatra is Shoonya Nakshatra being " & sChanderMonthName & " and Bharani."
        Case 3 'Kritika
            sLordN = "Agani": sDhruvAdiDefN = "Misra": UrdhavAdiDefN = "Adho-Mukh"
            iVisGhatiN = 30: sNindyaTithiTN = "Dasami"
            sYatraAshubhKaalN = "at noon": sYatraAshubhGhatiN = "21": sDohadN = "Urad"
            'sShunyaNak
            If sChanderMonthName = "Kartika" Then sShunyaNak = "Current Nakshatra is Shoonya Nakshatra being " & sChanderMonthName & " and Kritika."
        Case 4 'Rohini
            sLordN = "Brahma (Dhaata)": sDhruvAdiDefN = "Dhruva": UrdhavAdiDefN = "Oordhav-Mukh"
            iVisGhatiN = 40
            sNindyaTithiTN = "Ekadasi & Sasthi": sYatraAshubhKaalN = "Poorvanha(Before noon)": sDishaShoolN = "West": sDohadN = "Dahi prepared from cow's milk"
        Case 5 'Mrigshira
            sLordN = "Chandra (Shash-Bhrit)": sDhruvAdiDefN = "Maridu": UrdhavAdiDefN = "Triyak-Mukh"
            iVisGhatiN = 14: sDohadN = "Ghee prepared from cow's milk"
        Case 6 'Ardra
            sLordN = "Mahadev (Rudra)": sDhruvAdiDefN = "Teekshna": UrdhavAdiDefN = "Oordhav-Mukh"
            iVisGhatiN = 21: sYatraAshubhKaalN = "after noon": sDohadN = "Cow's milk"
            'sShunyaNak
            If sChanderMonthName = "Pausa" Then sShunyaNak = "Current Nakshatra is Shoonya Nakshatra being " & sChanderMonthName & " and Ardra."
        Case 7 'Punarvasu
            sLordN = "Aditi (Dev-Maata)": sDhruvAdiDefN = "Chara": UrdhavAdiDefN = "Triyak-Mukh"
            iVisGhatiN = 30: sYatraAshubhKaalN = "after mid-night": sDohadN = "Flesh of deer"
        Case 8 'Pushya
            sLordN = "Brihaspati (Ijaya)": sDhruvAdiDefN = "Kshipar": UrdhavAdiDefN = "Oordhav-Mukh"
            iVisGhatiN = 20: sYatraDigDwarN = "Pusya": sDohadN = "Blood of deer"
            'sShunyaNak
            If sChanderMonthName = "Jyestha" Then sShunyaNak = "Current Nakshatra is Shoonya Nakshatra being " & sChanderMonthName & " and Pushya."
        Case 9 'Ashlesha
            sLordN = "Sarap (Urag)": sDhruvAdiDefN = "Teekshna": UrdhavAdiDefN = "Adho-Mukh"
            iVisGhatiN = 32: sNindyaTithiTN = "Dvadashi": sGandatN = "Last 2 ghaties"
            sYatraAshubhGhatiN = "14": sYatraAshubhKaalN = "after noon": sDohadN = "Kheer"
        Case 10 'Magha
            sLordN = "Pitra": sDhruvAdiDefN = "Ugra": UrdhavAdiDefN = "Adho-Mukh"
            iVisGhatiN = 30: sNindyaTithiTN = "Panchami": sGandatN = "initial 2 ghaties"
            sYatraAshubhGhatiN = "11": sYatraAshubhKaalN = "mid-night": sDohadN = "Flesh of Papeeha"
        Case 11 'P.Phal
            sLordN = "Bhag (Surya-Vishesh)": sDhruvAdiDefN = "Ugra": UrdhavAdiDefN = "Adho-Mukh"
            iVisGhatiN = 20
            sYatraAshubhKaalN = "mid-night": sYatraAshubhGhatiN = "16": sDohadN = "Flesh of deer"
        Case 12 'U.Phal
            sLordN = "Aryama (Surya-Vishesh)": sDhruvAdiDefN = "Dhruva": UrdhavAdiDefN = "Oordhav-Mukh"
            iVisGhatiN = 18: sNindyaTithiTN = "Tritiya"
            sYatraAshubhKaalN = "at noon": sDishaShoolN = "North": sDohadN = "Flesh of rabit"
        Case 13 'Hasta
            sLordN = "Surya": sDhruvAdiDefN = "Kshipar": UrdhavAdiDefN = "Triyak-Mukh"
            iVisGhatiN = 21: sNindyaTithiTN = "Saptami"
            sYatraDigDwarN = "Hasta": sDohadN = "Rice (Sasthika Sathi chawal)"
            'sShunyaNak
            If sChanderMonthName = "Pausa" Then sShunyaNak = "Current Nakshatra is Shoonya Nakshatra being " & sChanderMonthName & " and Hasta."
        Case 14 'Chitra
            sLordN = "Tvasta": sDhruvAdiDefN = "Maridu": UrdhavAdiDefN = "Triyak-Mukh"
            iVisGhatiN = 20: sNindyaTithiTN = "Trayodashi"
            sYatraAshubhKaalN = "before mid-night": sDohadN = "Maal Kangani"
            'sShunyaNak
            If sChanderMonthName = "Vaisakha" Or sChanderMonthName = "Margsirsa" Then sShunyaNak = "Current Nakshatra is Shoonya Nakshatra being " & sChanderMonthName & " and Vaisakha."
        Case 15 'Svati
            sLordN = "Vaayu": sDhruvAdiDefN = "Chara": UrdhavAdiDefN = "Triyak-Mukh"
            iVisGhatiN = 14: sNindyaTithiTN = "Trayodashi"
            sYatraAshubhKaalN = "after mid-night": sYatraAshubhGhatiN = "14": sDohadN = "Maal-Pua"
            'sShunyaNak
            If sChanderMonthName = "Vaisakha" Then sShunyaNak = "Current Nakshatra is Shoonya Nakshatra being " & sChanderMonthName & " and Svati."
        Case 16 'Vishakha
            sLordN = "Shakra and Agani(Indra-Agni), (2 lords, so called Dvi-Eesh)": sDhruvAdiDefN = "Misra": UrdhavAdiDefN = "Adho-Mukh"
            iVisGhatiN = 14
            sYatraAshubhKaalN = "at noon": sYatraAshubhGhatiN = "14": sDohadN = "Birds of various colours"
            'sShunyaNak
            If sChanderMonthName = "Margsirsa" Then sShunyaNak = "Current Nakshatra is Shoonya Nakshatra being " & sChanderMonthName & " and Vaisakha."
        Case 17 'Anuradha
            sLordN = "Mitra (Surya-Vishesh)": sDhruvAdiDefN = "Maridu": UrdhavAdiDefN = "Triyak-Mukh"
            iVisGhatiN = 10: sNindyaTithiTN = "Dvitiya"
            sYatraAshubhKaalN = "before mid-night": sYatraDigDwarN = "Anuradha": sDohadN = "superior fruits"
        Case 18 'Jyestha
            sLordN = "Indra (Sakra)": sDhruvAdiDefN = "Teekshna": UrdhavAdiDefN = "Triyak-Mukh"
            iVisGhatiN = 10: sGandatN = "Last 2 ghaties"
            sYatraAshubhKaalN = "after noon": sDishaShoolN = "East": sYatraAshubhGhatiN = "14": sDohadN = "Flesh of tortoise"
        Case 19 'Moola
            sLordN = "Rakshasa (Nir-Riti)": sDhruvAdiDefN = "Teekshna": UrdhavAdiDefN = "Adho-Mukh"
            iVisGhatiN = 56: sNindyaTithiTN = "Saptami": sGandatN = "Initial 2 ghaties"
            sYatraAshubhKaalN = "After noon": sDohadN = "Flesh of bird named 'Saarik'"
            'sShunyaNak
            If sChanderMonthName = "Magha" Or sChanderMonthName = "Phalguna" Then sShunyaNak = "Current Nakshatra is Shoonya Nakshatra being " & sChanderMonthName & " and Moola."
        Case 20 'P.Sada
            sLordN = "Jala (Ksheer)": sDhruvAdiDefN = "Ugra": UrdhavAdiDefN = "Adho-Mukh"
            iVisGhatiN = 24
            sYatraAshubhKaalN = "mid-night": sYatraAshubhGhatiN = "16": sDohadN = "Flesh of 'Godha'"
        Case 21 'U.Sada
            sLordN = "Visvedev": sDhruvAdiDefN = "Dhruva": UrdhavAdiDefN = "Oordhav-Mukh"
            iVisGhatiN = 20
            sNindyaTithiTN = "Pratipada and Tritiya": sYatraAshubhKaalN = "at noon": sDohadN = "Flesh of 'Saahi"
            'sShunyaNak
            If sChanderMonthName = "Jyestha" Or sChanderMonthName = "Shravana" Then sShunyaNak = "Current Nakshatra is Shoonya Nakshatra being " & sChanderMonthName & " and U.Sada."
        Case 22 'Shrawan
            sLordN = "Vishnu (Govind)": sDhruvAdiDefN = "Chara": UrdhavAdiDefN = "Oordhav-Mukh"
            iVisGhatiN = 10
            sDohadN = "Khichadi"
            'sShunyaNak
            If sChanderMonthName = "Shravana" Then sShunyaNak = "Current Nakshatra is Shoonya Nakshatra being " & sChanderMonthName & " and Shrawan."
        Case 23 'Dhanishtha
            sLordN = "Vasu (8-Vasu Dev)": sDhruvAdiDefN = "Chara": UrdhavAdiDefN = "Oordhav-Mukh"
            iVisGhatiN = 10
            sYatraAshubhKaalN = "after mid-night": sDohadN = "Moong ki Daal and Bhaat"
            'sShunyaNak
            If sChanderMonthName = "Asadha" Then sShunyaNak = "Current Nakshatra is Shoonya Nakshatra being " & sChanderMonthName & " and Dhanishtha."
        Case 24 'Shatbhisha
            sLordN = "Varun (Toyap)": sDhruvAdiDefN = "Chara": UrdhavAdiDefN = "Oordhav-Mukh"
            iVisGhatiN = 18
            sYatraAshubhKaalN = "after mid-night": sDohadN = "Jou ki Peethi"
            'sShunyaNak
            If sChanderMonthName = "Bhadrapada" Then sShunyaNak = "Current Nakshatra is Shoonya Nakshatra being " & sChanderMonthName & " and Shatbhisha."
        Case 25 'P.Bhad
            sLordN = "Ajpaad or AjCharan (Surya-Vishesh)": sDhruvAdiDefN = "Ugra": UrdhavAdiDefN = "Adho-Mukh"
            iVisGhatiN = 16: sNindyaTithiTN = "Ashtami"
            sYatraAshubhKaalN = "mid-night": sDishaShoolN = "South": sYatraAshubhGhatiN = "16": sDohadN = "Machhali Bhaat"
            'sShunyaNak
            If sChanderMonthName = "Ashwina" Then sShunyaNak = "Current Nakshatra is Shoonya Nakshatra being " & sChanderMonthName & " and P.Bhad."
        Case 26 'U.Bhad
            sLordN = "Ahirbudhanya (Surya-Vishesh)": sDhruvAdiDefN = "Dhruva": UrdhavAdiDefN = "Oordhav-Mukh"
            iVisGhatiN = 24
            sNindyaTithiTN = "Tritiya": sYatraAshubhKaalN = "at noon": sDohadN = "Machhali Bhaat"
            'sShunyaNak
            If sChanderMonthName = "Asadha" Then sShunyaNak = "Current Nakshatra is Shoonya Nakshatra being " & sChanderMonthName & " and U.Bhad."
        Case 27 'Revati
            sLordN = "Poosha (Surya-Vishesh)": sDhruvAdiDefN = "Maridu": UrdhavAdiDefN = "Triyak-Mukh"
            iVisGhatiN = 30: sGandatN = "last 2 ghaties"
            sYatraAshubhKaalN = "before mid-night": sDohadN = "Dahee Bhaat"
            'sShunyaNak
            If sChanderMonthName = "Bhadrapada" Then sShunyaNak = "Current Nakshatra is Shoonya Nakshatra being " & sChanderMonthName & " and Revati."
    End Select
    'Abhijit Nakshatra
    If iNakIncAbhijit(3) = 22 Then
        'Abhijit Vichar for JOURNEY
        sDohadN = "Moong (Mudag)"
    End If
    '------------------------------------------------------------
    'Lord of Nakshatra
    tt (""): tt ("LORD OF NAKSHATRA:")
    tt ("Lord of this Nakshatra is " & sLordN)
    '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    tt (""): tt ("NAME OF CURRENT NAKSHATRA:")
    tt ("Name of current Nakshatra is " & sNakNam & ". Period of this Nakshatra is from " & sNakFromToTm)
    '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    'Panchaka Nakshatra
    tt (""): tt ("PANCHAK NAKSHATRA:")
    If dPlt_C(3) > 300 Then
        tt ("Current Nakshatra is 'PANCHAK' nakshatra, wood related activities are inauspicious. This is also called 'Bhadva'")
        tt ("In dire necessity, one may abandon initial 5 Ghaties of Dhanistha/P.Bhad, middle 5 of Shatbhisa, last 5 of U.Bhad but whole of Revati.")
        tt ("Brihad Jyotish Sara/Nakshatra P./S15/Page-27)")
    Else
        tt ("Current Nakshatra is not 'PANCHAK' nakshatra")
    End If
    '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    'Andh-Netra-adi, Muhurta Ganpati, Page-31 'Muhurta Chintamani, Page 91.
    tt (""): tt ("ANDH-NETRA-ADI NAKSHATRA:")
    iX = iNakIncAbhijit(3) Mod 4: If iX = 0 Then iX = 4
    Txt = CStr(Choose(iX, "Andh-Netra (Blind). A thing lost in this nakshatra is traced easily. Its direction is east", "Mand-Netra(very less-eyesight).  A thing lost (or person who initiated journey) in this nakshatra is traced after a short time. Its direction is South", "Madhya-Netra (less eyesight).  A thing lost in this nakshatra is traced after a long time. Its direction is West", "Sulochan (Sharp eyesight.  A thing lost or person who initiated journey in this nakshatra is difficult to be traced. Its direction is North"))
    tt ("28 Nakshatras have been divided into 7 groups of Blind, Diminished eye sight, average sight, sharp sight.")
    tt ("Current Nakshatra belongs to group named " & Txt & " (Agani-Purana, Ch-126, Page-279")
    '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    'Ghaties of Ushana Nakshatras (Prasna-Marga/Ch-2/S16-20/Page-19)
    tt (""): tt ("GHATIES OF USHANA NAKSHATRA:")
    If iNakNum = 1 Then
        Txt = "7.5 to 15"
    ElseIf iNakNum = 2 Or iNakNum = 4 Or iNakNum = 5 Or iNakNum = 7 Or iNakNum = 8 Or iNakNum = 10 Or iNakNum = 11 Or iNakNum = 13 Or iNakNum = 14 Then
        Txt = "50 to 60"
    ElseIf iNakNum = 3 Or iNakNum = 6 Or iNakNum = 9 Or iNakNum = 12 Or iNakNum = 15 Then
        Txt = "21 to 30"
    ElseIf iNakNum = 16 Then
        Txt = "1 to 15"
    ElseIf iNakNum = 19 Or iNakNum = 22 Or iNakNum = 25 Then
        Txt = "1 to 8"
    ElseIf iNakNum = 17 Or iNakNum = 20 Or iNakNum = 23 Or iNakNum = 26 Then
        Txt = "52 to 60"
    ElseIf iNakNum = 18 Or iNakNum = 24 Or iNakNum = 27 Then
        Txt = "20 to 30"
    End If
    tt ("27 Nakshatras have Ushana Ghaties.")
    tt ("Current Nakshatra has Ushana-Ghaties from " & Txt & " (Prasna-Marga/Ch-2/S16-20/Page-19)")
    '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    'Dhruva-adi definition and its phala
    tt (""): tt ("DHRUV-ADI DEFINITION OF CURRENT NAKSHATRA:")
    If sDhruvAdiDefN = "Dhruva" Then
        Txt = "It is also called Sathira (immovable). Jobs of immovable nature like House-Construction etc. are favourable."
    ElseIf sDhruvAdiDefN = "Chara" Then
        Txt = "It is also called Chala (movable). Jobs of movable nature like journey, vehicles etc. are favourable." & "Knowledge of Shastras, ornaments, music/singing/dancing etc. are also favourable."
    ElseIf sDhruvAdiDefN = "Ugra" Then
        Txt = "It is also called Karura (cruel).  Jobs like killing, poisioning, fire related, harmful deeds, activities of shrewdness etc. are favourable."
    ElseIf sDhruvAdiDefN = "Misra" Then
        Txt = "It is also called Sadharana (normal). Jobs of mixed nature (moveable, immoveable, small, soft, cruel, brutal) are favourable."
    ElseIf sDhruvAdiDefN = "Kshipar" Then
        Txt = "It is also called Laghu (small). Jobs of short duration - Journey, sale of things, knowledge of Shastras, ornaments, riding, music/singing/dancing etc. are favourable."
    ElseIf sDhruvAdiDefN = "Maridu" Then
        Txt = "It is also called Maitra (friendly). Jobs related with 'Saubhagya'(good fortune), ornaments, clothing, luxuries, taks of friend etc. are favourable."
    ElseIf sDhruvAdiDefN = "Teekshna" Then
        Txt = "It is also called Darun (risky, brutal cruelity).  Jobs of horrible nature, Bhoot Sidhi (Spirits), to creat enemity among friends, imparting training to domestic/wild animals (as also in Circus), killing in a brutal way, poisioning, fire related, activities of deep shrewdness etc. are favourable."
    End If
    Txt = Txt & " (Agani Purana, Ch-126, Page-278)"
    tt (Txt)
    '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    'Oordhava-adi definition and its phal.
    tt (""): tt ("URDHAV-ADI DEFINITION OF CURRENT NAKSHATRA:")
    If UrdhavAdiDefN = "Adho-Mukh" Then
        Txt = "Face of current Nakshatra is towards earth (seeing below direction). Jobs like digging of well, foundation of house, mining etc. are favourable."
    ElseIf UrdhavAdiDefN = "Triyak-Mukh" Then
        Txt = "This is also called 'Sam-Mukh', 'Paarshva-Mukh', 'Sameep-Mukh' (seeing front direction). " & "Face of current Nakshatra is straight (seeing front direction)." & "Construction of road, extension of machinery, Rath (conveyance), Ship (Naav), sowing of seeds in farm."
    ElseIf UrdhavAdiDefN = "Oordhav-Mukh" Then
        Txt = "Face of current Nakshatra is towards up (seeing towards sky). Prescribed jobs in these Nakshatars are construction of building, dam (Bandh-Nirman), Rajya Abhishek, unfurling the flag etc."
    End If
    Txt = Txt & " (Agani Purana, Ch-126, Page-278)"
    tt (Txt)
    '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    'IS CURRENT NAKSHATRA 'GANDMOOL' OR NOT (GANDAAT NAKSHATRA)?
    tt (""): tt ("IS CURRENT NAKSHATRA 'GANDMOOL' OR NOT (GANDAAT NAKSHATRA)?:")
    If sGandatN = "" Then
        tt ("Current Nakshatra does not indicate inauspicious Gandata or Gandmool effect which is considered Ashubh especially for child-birth. (Muhurta Chintamani/Page-23)")
    Else
        tt ("Inauspicious Gandata period of this Nakshatra is " & sGandatN & " which should be avoided in Shubh Karyas. (Muhurta Chintamani/Page-23)")
        tt ("Children born during this time-span are Gandmool born.")
    End If
    '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    'IS CURRENT NAKSHATRA MAAS SHOONYA OR NOT?:
    tt (""): tt ("IS CURRENT NAKSHATRA MAAS SHOONYA OR NOT?:")
    If sShunyaNak = "" Then
        tt ("Current Nakshatra is not Maas Shoonya Nakshatra. (Muhurta Chintamani/P23/S15)")
    Else
        tt (sShunyaNak)
        tt ("Maas Shoonya Nakshatra is applicable for Madhyadesh (Madhya Pradesh) - Vaarahi Samhita, Muhurta Chintamani/Page-25")
    End If
    '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    'PERIOD OF VISH-GHATI IN CURRENT NAKSHATRA: There are 4 Vish-ghaties in each Nakshatra beginning from different Ghaties.
    tt (""): tt ("PERIOD OF VISH-GHATI IN CURRENT NAKSHATRA:")
    dX = FNFR(dNak) * 60 'Nakshatra Bhukat Kala (these are same are Ghaties)'???JS
    If dX >= iVisGhatiN And dX <= iVisGhatiN + 4 Then
        tt ("Inauspicious Vish-Ghati of current Nakshatra prevails at this time.")
    Else
        tt ("Inauspicious Vish-Ghati of current Nakshatra does not prevail at this time.")
    End If
    '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    'NINDYA TITHI IN CURRENT NAKSHATRA:
    tt (""): tt ("NINDYA TITHI IN CURRENT NAKSHATRA:")
    If sNindyaTithiTN <> "" Then
        tt ("Nindya Tithi (Condemned Tithi) in for current Nakshatra is " & sNindyaTithiTN & " which should be avoided in Shubh Karyas. (Muhurta Chintamani/Page-23)")
    Else
        tt ("Current Tithi is not Nindya Tithi in current Nakshatra. (Muhurta Chintamani/P23/S15)")
    End If
    '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    'REMEDY OF NAKSHATRA DOSHA:
    tt ("")
    tt ("As a remedial measure of any kind of Nakshatra-Dosha, one may give in charity a cow.")
    tt ("All Yogas forming through any combination of 'Tithi and Vara' or 'Tithi and Nakshatra' or 'Vara and Nakshatra' or 'Tithi, Vara and Nakshatra' are applicable for " & "Banga (Bengal), Khasa (mountaneous polulated areas of the Himalayas) and Hoona - around North Mangolia, Muhurta Chintamani/P32)")
    tt ("These Yogas have negligible effect in night, says Vashistha).")
    tt ("Some say these are Shubha in the afternoon while others say after expiry of one Prahra.)")
    '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    'If sOptionSub <> "Max_Report" Then Exit Sub
    '=======================================================================================================
Yoga_Shudhi:
    'YOGA VICHAR: (Sun+Moon)  'Muhurta Chintamani/Page-29
    tt (""): tt ("VISHKAMBHA-ADI-YOGAS (SUN+MOON):")
    '
    tt ("Like 27 Nakshatras defined above, there are 27 Yogas. Nakshatra is formed " & "by the journey of Moon in 27 equal parts of the Circle. Only difference is that " & "in case of Yogas, a mathematical point travels in place of Moon. This point is " & "the difference between Moon and Sun.")
    tt ("In practice, out of 27 Yogas, some yogas are to be avoided in an auspicious Muhurta completely while " & "only some part is to be rejected in case of some others. Remaining are unnoticed in usual practice.")
    tt ("(Some opine that beginning one-fourth part of inauspicious Yogas should be avoided. Muhurta Ganpati/Page-33))")
    tt ("")
    tt ("Name of current Yoga is " & sYogNam & ". Period of this Yoga extends from " & sYogFromToTm)
    'Default wording, if not encountered as Tayajaya Yoga
    Txt = "Current Yoga is not inauspicious for any Muhurta."
    dX = FNFR(dYog) * 60 'Ghaties are equivalent to Kalas 'Tyajaya Ghaties'
    Select Case iYogNum
        Case 1 'Viskambh
            If dX <= 3 Then Txt = "Present time is inauspicious for any Muhurta as initial 3 Ghaties of 'Viskambha' Yoga are going on."
        Case 6 'Atiganda
            If dX <= 6 Then Txt = "Present time is inauspicious for any Muhurta as initial 6 Ghaties of 'Atiganda' Yoga are going on."
        Case 9 'Shoola
            If dX <= 5 Then Txt = "Present time is inauspicious for any Muhurta as initial 5 Ghaties of 'Shoola' Yoga are going on."
        Case 10 'Ganda
            If dX <= 6 Then Txt = "Present time is inauspicious for any Muhurta as initial 6 Ghaties of 'Ganda' Yoga are going on."
        Case 13 'Vyaghat
            If dX <= 9 Then Txt = "Present time is inauspious for any Muhurta as initial 9 Ghaties of 'Vyaghat' Yoga are going on."
        Case 15 'Vajra
            If dX >= 3 And dX <= 9 Then
                Txt = "Present time is inauspious for any Muhurta as initial 9 Ghaties of 'Vajra' Yoga are going on (Agani Purana)."
            ElseIf dX <= 3 Then
                Txt = "Present time is inauspious for any Muhurta as initial 3 Ghaties of 'Vajra' Yoga are going on."
            End If
        Case 17 'Vyatipat
            'by commentator Guruprashad Gaud of 'Prasnamarg' (Ch-2/S17/Page-20)
            If dYogBukGP > (dYogKulGP / 2) Then
                Txt = "Present time is inauspicious as 2nd half of 'Vyatipata' Yoga is going on. It is called 'SAARPA-SHIRA'."
            Else
                Txt = "Present time is not inauspicious as 1st half of current Vyatipata Yoga is going on. (in 2nd half, it was 'SAARPA-SHIRA' yoga.)"
            End If
            'Txt = "Present time is inauspicious as Whole of 'Vyatipat' Yoga is going on. " & '"It is called 'Chakra-Ardha' by translator/commentator Guruprashad Gaud of 'Prasnamarg' (Ch-2/S17/Page-20). " & '"According to others - because this falls at 17th number out of 27 Yogas, it does not make half of circle." & 'Txt
        Case 19 'Parigha
            Txt = "Present time is inauspicious for any Muhurta (as per Agani Purana, whole period of 'Parigha' yoga is to be abandoned)."
            If dX <= 30 Then
                Txt = "Present time of current Yoga is inauspicious i.e. first half of Parigha Yoga is going on."
            End If
        Case 27 'Vaidhriti
            Txt = "Present time is inauspicious for any Muhurta as 'Vaidhriti' Yoga is going on."
    End Select
    tt (Txt & " (Agani Purana/Ch-127/Page-272, Muhurta Ganpati/Page-33")
    'REMEDY OF YOGA DOSHA:
    tt ("")
    tt ("As a remedial measure or as a safeguard of any kind of Yoga-Dosha, one may give in charity gold.")
    'If sOptionSub <> "Max_Report" Then Exit Sub
    '=======================================================================================================
Karna_Shudhi:
    'KARNA VICHAR:
    tt (""): tt ("KARNA (HALF OF LUNAR DAY):")
    tt ("A Karna is simply a half portion of Tithi. Thus, in 30 Tithies, there are 60 Karnas.")
    tt ("As regards Naming convention, this is not as simple as 12 names for 12 months, " & "27 names for 27 Nakshatras/Yogas. Name of 1st half of 1st Tithi is 'Kinstughna' " & "2nd half of 29th Tithi is 'Shakuni', 1st & 2nd parts of 30th Tithi (Amavasya) are 'Chatuspada' & 'Naaga' respectively. " & "Thus, out of total 60 Karnas, 4 are covered above and the balance is 2nd to 57th Karna. " & "These seven names as '1.Bava', '2.Balava', '3.Kaulava', '4.Taitila', '5.Garaja', '6.Vanija' & '7.Vishti' are allotted " & "to them continuously repeating the same series. The repeating 7's are called Chara (moveable) while constant 4 are called fixed Karnas.")
    tt ("In usual practice, out of 60 Karnas, (or 4+7=11 Karnas), the Karna named 'Vishti' or 'Bhadra' " & "is to be avoided in an auspicious Muhurta while remaining are unnoticed. ")
    tt ("Although Shastras have also taken into consideration the effect of all the Karnas stating 'Bava' is useful for healthy (Paustika) activities, " & "'Balava' for self-constraint (Svaadhyaya, Yajya, charity), 'Kaulava' for making friendship (Maitrikarna/Istrikarna), " & "'Taitila' for activities liked by a woman blessed with living husband (Saubhagyavati ke priya karma), " & "'Garaja' for ploughing the field & sowing seeds, 'Vanija' for commerce & Vishti is useful for jobs related with " & "war, poison and cruelity, 'Shakuni' for Mantra-Saadhna, medicine related tasks, " & "'Chatuspada' for administrative jobs, 'Naaga' for jobs related with poison & chemicals " & "and lastly 'Kinstughna' is useful for all auspicious jobs. In addition to above, 'Shakuni', 'Chatuspada' and 'Naaga are useful for Pitri-Karyas.")
    tt ("")
    tt ("As per Puranas, in ancient times, once there was a war between Devas and Raksasas. To defeat Raksasas, " & "lord Shiva generated a horrible looking goddess named 'Bhadra' from his body.")
    '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    tt ("")
    tt ("Name of current Karna is " & sKrnNam & ". Period of this Karna is from " & sKrnFromToTm)
    tt (""): tt ("EXPLORING CANCELLATION OF BHADRA-KARNA (If any):")
    tt ("There are numerous cancellations of Bhadra available in various Granthas, " & "Some of them, commonly available in Granthas, have been considered.")
    '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    If sKrnNam = "VISHTI" Then
        'Chandra Rashi wise Bhadra Parihaar
        If iRsi_B(3) = 4 Or iRsi_B(3) = 5 Or iRsi_B(3) = 11 Or iRsi_B(3) = 12 Then
            tt ("Current Bhadra is in Swarga Loka, so is not inauspicious")
        ElseIf iRsi_B(3) = 6 Or iRsi_B(3) = 7 Or iRsi_B(3) = 9 Or iRsi_B(3) = 10 Then
            tt ("Current Bhadra is in Pataal Loka, so is not inauspicious")
        ElseIf iRsi_B(3) = 1 Or iRsi_B(3) = 2 Or iRsi_B(3) = 3 Or iRsi_B(3) = 8 Then
            tt ("Current Bhadra is in Bhoo Loka, so is inauspicious")
        End If
        'Tithi-wise Bhadra Parihaar
        Txt = Chr(13) & " (Granth 'Muhurta Ganpati' and 'Ratna-Kosha' (Muhurta Chintamani/P47) say that as per above given meaning of Bhadra's name, " & "one can select or de-select Bhadra's time. But as contained in Agani-Purana, Chapter-123, Page-270, " & "all auspicious activities should be avoided in this period, especially in said direction.)"
        Select Case iTit16 'Tithies are 1-30. Here 15 Tithies are used (16-30 are understood to be made 1-15)
            Case 3
                tt ("Name of current Bhadra is 'Karaali', it resides in east direction, as its name implies, it is unfavourable. " & Txt)
            Case 4
                tt ("Name of current Bhadra is 'Trisira (Ghora)', it resides in south direction, as its name implies, it is unfavourable. " & Txt) 'Not known?
            Case 7
                tt ("Name of current Bhadra is 'Vaikriti', it resides in Ishana direction, as its name implies, it is unfavourable. " & Txt)
            Case 8
                tt ("Name of current Bhadra is 'Hansi', it resides in west direction, as its name implies, it is favourable. " & Txt) 'Not known?
            Case 10
                tt ("Name of current Bhadra is 'Raudar-Mukhi', it resides in north direction, as its name implies, it is unfavourable. " & Txt)
            Case 11
                tt ("Name of current Bhadra is 'Sumukhi', it resides in south direction, as its name implies, it is favourable. " & Txt)
            Case 14
                tt ("Name of current Bhadra is 'Chatur-Mukhi', it resides in North-West-Disha, as its name implies, it is good. " & Txt) 'Not known?
            Case 15
                tt ("Name of current Bhadra is 'Vishti', it resides in South-East-Disha, as its name implies, it is good. " & Txt) 'Not known?
        End Select
    Else
        tt ("Inauspicious Bhadra does not prevail, presently")
    End If
    '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    'DIRECTION OF BHADRA (OTHER OPINION)
    tt ("")
    tt ("There is other opinion for direction of Bhadra. According to them, " & "it resides in east in 1st prahra of Chaturdashi, " & "South-East in 2nd prahra of Astami, South in 3rd of Saptami, South-West in 4th of Poornima " & "West in 5th of Chaturthi, North-West in 6th of Dasami, North in 7th of Ekadashi, North-East in 8th of Tritiya.")
    tt ("For journey, Bhadra's direction should not be front or back as it is inauspicious. (Muhurta Ganpati/Page-36)")
    '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    'Cancellation of Bhadra by way of extending it on Body Parts (Angon ke anusar Bhadra ka Parihaar)
    If sKrnNam = "VISHTI" Then
        If dKrnBukGP > 27 Then
            Txt = "Tail (Puchh). Bhadra gives victory."
        ElseIf dKrnBukGP > 21 Then
            Txt = "Waiste (Puchh). Causes any type of Quarrel."
        ElseIf dKrnBukGP > 16 Then
            Txt = "Navel (Nabhi). Development of wisdom."
        ElseIf dKrnBukGP > 6 Then
            Txt = "Heart (Hridya). Gain of wealth to the native."
        ElseIf dKrnBukGP > 5 Then
            Txt = "Throat (Kantha). It is death inflicting."
        Else
            Txt = "Mouth (Mukha). Jobs in hand are ruined."
        End If
        tt (""): tt ("BODY PART WISE CANCELLATION OF BHADRA:")
        tt ("Bhadra is residing in body part - " & Txt & " (Muhurta Ganpati/Page-35)")
    End If
    '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    'TAIL OF BHADRA
    tt ("TAIL OF BHADRA-WISE CANCELLATION OF BHADRA: (Muhurta Ganpati/Page-36)")
    tt ("Tail of Bhadra is said to be in last 3 Ghaties of 8th Prahra of Shukla Astami.")
    tt ("Again, in 6th Prahra of Shukla Ekadashi, 3rd Prahra of Poornima, ")
    tt ("7th Prahra of Krishna Tritiya, 2nd Prahra of Krishna Saptami, 5th Prahra of Krishna Dasami,")
    tt ("4th Prahra of Krishna Chaturdashi.")
    tt ("As common advise prevails, this time-period is favourable for war and war-related activities. " & "All other Shubha Karyas are to be avoided.")
    tt ("")
    '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    'DAY-NIGHT WISE CANCELLATION OF BHADRA
    tt ("")
    tt ("Bhadra prevails in 1st half of Tithi on Shukla 8/15 and Krishna 7/14. " & "And prevails in 2nd half of Tithi on Shukla 4/11 and Krishna 3/10." & "If Bhadra prevalent in 1st half of Tithi falls during night, " & "or prevalent in 2nd half falls during day, it is not so inauspicious, " & "urgent jobs can be accomplished. (Muhurta Ganpati/Page-37)")
    '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    'VRISCHIKI OR SARPINI NAMES OF BHADRA
    'In Shukla and Krishna Paksha, it is called Vrischiki and Sarpini respectively.
    tt ("")
    If sPksNam = "Shukla" Then
        tt ("Current Bhadra is named as Vrischiki (female-scorpion) as Shukla-Paksha prevails.")
    Else
        tt ("Current Bhadra is named as Sarpini (female snake) as Krishna-Paksha prevails.")
    End If
    tt ("Some learned persons opine that in day and night, it is called Vrischiki and Sarpini respectively.")
    '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    'REMEDY OF KARNA DOSHA:
    tt ("As a remedial measure or as a safeguard of any kind of Karna-Dosha, one may give in charity grains (Dhaanya).")
    'If sOptionSub <> "Max_Report" Then Exit Sub
    '=======================================================================================================
Taara_Shudhi:
    'TAARA VICHAR:
    'Number of Taara (Taara Sankhya)
    Txt1 = ""
    iX = (iFNR(iNakExcAbhijit(3) - iNakExcAbhijit_B(3), 27)) Mod 9
    If iX = 0 Then iX = 9
    Txt = CStr(Choose(iX, "JANAM (Average)", "SAMPAT (Good)", "VIPAT (Bad)", "KSHEM (Good)", "PRATYARI (Bad)", "SADHAK (Good)", "VADH (Bad)", "MAITAR (Good)", "ATIMAITAR (Good)"))
    'Number of 'Aavriti' (Aavriti Sankhya)
    dX = FNR(dPlt_C(3) - dPlt_B(3), 360) '3 Aavritties
    dY = (dX Mod 120) / 9 '9 Taaras in degrees in an Aavritti
    If dX >= 240 Then
        If iX <> 3 And iX <> 5 And iX <> 7 Then
            Txt1 = "currently, this is 1st cycle (Aavritti) of Taara and Number of Taara is not 3rd, 5th or 7th."
        End If
    ElseIf dX >= 120 Then
        '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
        'One Cycle=360/3=120, One Taara=120/9=13.33333333, One Charna=13.33333333/4=3.33333333
        'Abandon if it is 5th Taara & 4th Charna. 4*13.33333333 + 3.33333333*3
        If iX = 3 Or iX = 5 Or iX = 7 Then 'This Parihaar is valid for 3rd, 5th & 7th Taara only
            If dY > 2 * 13.33333333 And dY < 5 * 13.33333333 + 3.33333333 Then
                Txt1 = "currently, this is 2nd cycle (Aavritti) of Taara and there is 1st Charna of 3rd Taara."
            ElseIf dY > 4 * 13.33333333 + 3 * 3.33333333 And dY < 5 * 13.33333333 Then
                Txt1 = "currently, this is 2nd cycle (Aavritti) of Taara and there is 4th Charna of 5th Taara."
            ElseIf dY > 6 * 13.33333333 + 2 * 3.33333333 And dY < 6 * 13.33333333 + 3 * 3.33333333 Then
                Txt1 = "currently, this is 2nd cycle (Aavritti) of Taara and there is 3rd Charna of 7th Taara."
            End If
        End If
        '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    Else
        Txt1 = "currently, this is 3rd cycle (Aavritti) of Taara."
    End If
    'Remedy: Things for Charity to mitigate evil effect of different Taaras
    Txt2 = CStr(Choose(iX, "1", "2", "Gurh", "4", "salt", "6", "gold", "8", "9"))
    Txt2 = Txt2 & " . Donation of salt and 'Shaak' is a general remedy for Taara Dosha." 'Remedy for all the 3 Aavritties
    tt ("")
    tt ("TAARA SHUDHI:")
    tt ("(Muhurta Ganpati/Chandra Tara/S24-26/Page-42)")
    tt ("")
    tt ("Janma and Current Nakshatra indicates that name and result of Taara is " & Txt)
    If Txt1 = "" Then
        tt ("Minute check has been exercised observing the three-Cycles and " & "Quarters of Taara, there is no valid cancellation. So, In dire necessity, donate specifically " & Txt2)
    Else
        tt ("In dire necessity, one may perform required activity because " & Txt1)
        tt ("One may donate " & Txt2 & "also.")
    End If
End Sub
Private Sub Vivah_Muhurta_10Dosh_Vichar(ByVal sOptionSub As String)
    'Marriage related 10-Dosha Vichar
    'Adopted Mainly Martand-Panchang 1990-91, Page-170 (Muhurta Ganpati, Page 159)
    Select Case sOptionSub
        Case "Introductory_4Vivah"
            GoTo Introductory_4Vivah
        Case "Lata_Dosha"
            GoTo Lata_Dosha
        Case "Paata_Dosha"
            GoTo Paata_Dosha
        Case "Yuti_Dosha"
            GoTo Yuti_Dosha
        Case "Vedha_Dosha"
            GoTo Vedha_Dosha
        Case "Jaamitra_Dosha"
            GoTo Jaamitra_Dosha
        Case "Baana_Dosha"
            GoTo Baana_Dosha
        Case "Ekargal_Dosha"
            GoTo Ekargal_Dosha
        Case "Upgraha_Dosha"
            GoTo Upgraha_Dosha
        Case "Kranti_Samya_Dosha"
            GoTo Kranti_Samya_Dosha
        Case "Dagdha_Tithi_Dosha"
            GoTo Dagdha_Tithi_Dosha
        Case "Vivah_Muhurta_10Dosh_Vichar"
        'Program will execute whole of this procedure unconditionally
    End Select
Introductory_4Vivah:
    tt ("There are 21 following main checks (21 Maha-Dosha) for Marriage Muhurta which are to be exercised on the Year, Month, day and time " & "of any proposed time for Muhurta (Muhurta Ganpati, Page-162). The same are as under:- ")
    tt ("1.Panchang Shudhi 2.Sankranti-Janya-Dosha (Rashi change of all planets) 3.Kartari 4.Sangrah 5.Ku-Navamsa, " & "6.Tri-Vidh Gandata, 7.Ekargal" & "8.Dooshit Kshan 9. Vara 10.Papa Nakshatra 11.Vish-Ghati 12.Vidhh-Nakshatra 13.Kranti Saamya 14.Akaal-Vristi" & "15.Grahan or Utpaat Nak. 16.Papa Shada-Varga 17.Eigth Rashi counting from Janam Lagna " & "18.Eigth Lagna counting from Janam Lagna 19.Moon in 6th or 8th from Lagna 20.Mangla in 8th house 21.Lagna-Astha")
    tt ("Guru in Simha/ Makra")
    tt ("")
    tt ("MARRIAGE RELATED 10-DOSHA (Other faults are calculated & checked elsewhere)")
    ''If sOptionSub <> "Max_Report" Then Exit Sub
    '---------------------------------------------------------------------
Lata_Dosha:
    '1.Lata Dosha ???MR Abhijit included or not ???MR Muhurta Chintamani/Page-391, Desh-Bhed Parihar
    tt (""): tt ("LATA DOSHA (Especially for marriage)")
    tt ("(Like leg-kick of horse, a planet located in a particular " & "Nakshatra hits backward or forward to a Nakshatra which should not be used as marriage muhurata)")
    Txt = "In Current nakshatra, there is Lata Dosha of planet "
    iZ = 0 'Result as '0' shows No Dosha
    For Z = 2 To 10
        iX = iFNR(iNakNum - iNakIncAbhijit(Z), 27) + 1
        iY = iFNR(iNakIncAbhijit(Z) - iNakNum, 27) + 1
        Select Case Z
            Case 2: If iX = 12 Then tt (Txt & sPltNam(Z) & " (Hits forward: Result is loss of wealth)"): iZ = iZ + 1
            Case 3: If iTithiNum = 15 And iY = 22 Then tt (Txt & sPltNam(Z) & " (Hits backward: Result may be fear)"): iZ = iZ + 1
            Case 4: If iX = 3 Then tt (Txt & sPltNam(Z) & " (Hits forward: Severe ill health is indicated)"): iZ = iZ + 1
            Case 5: If iY = 7 Then tt (Txt & sPltNam(Z) & " (Hits backward: Fear is denoted"): iZ = iZ + 1
            Case 6: If iX = 6 Then tt (Txt & sPltNam(Z) & " (Hits forward: Death of relative is mentioned)"): iZ = iZ + 1
            Case 7: If iY = 5 Then tt (Txt & sPltNam(Z) & " (Hits backward: Loss of Job in hand is indicated)"): iZ = iZ + 1
            Case 8: If iX = 8 Then tt (Txt & sPltNam(Z) & " (Hits forward: Loss of KULA (Khaandaan) is result"): iZ = iZ + 1
            Case 9: If iY = 9 Then tt (Txt & sPltNam(Z) & " (Hits backward: Result may be severe ill health)"): iZ = iZ + 1
        End Select
    Next Z
    If iZ = 0 Then
        tt ("In Current nakshatra, there is no Lata Dosha of any planet.")
    End If
    ''If sOptionSub <> "Max_Report" Then Exit Sub
    '---------------------------------------------------------------------
Paata_Dosha:
    '2.Paata Dosha
    tt (""): tt ("PAATA DOSHA")
    tt ("The Nakshatra in which evil Yogas named Harsana, Vaidhriti, Sadhya, Vyatipata, Ganda or Shoola is ending gets " & "afflicted and cause Paata Dosha.")
    If (iYogNum = 14 Or iYogNum = 27 Or iYogNum = 22 Or iYogNum = 17 Or iYogNum = 10 Or iYogNum = 9) And (dNakBogGP > dYogBogGP) Then
        tt ("Currently, there is Paata Dosha")
    Else
        tt ("Currently, there is no Paata Dosha")
    End If
    ''If sOptionSub <> "Max_Report" Then Exit Sub
    '---------------------------------------------------------------------
Yuti_Dosha:
    '3. Yuti Dosha  ???MR Abhijit included or not
    tt (""): tt ("YUTI DOSHA")
    iX = 0
    For Z = 2 To 10
        If Z <> 3 Then
            If iNakExcAbhijit(Z) = iNakNum Then
                Txt = Txt & " " & sPltNam(Z): iX = iX + 1
            End If
        End If
    Next Z
    If iX = 0 Then
        tt ("There is No Yuti Dosha at this time.")
    Else
        tt ("There is Yuti Dosha of planet " & Txt & " in this Muhurta ")
    End If
    ''If sOptionSub <> "Max_Report" Then Exit Sub
    '---------------------------------------------------------------------
Vedha_Dosha:
    '4.Vedha Dosha (Abhijit is included)
    tt (""): tt ("VEDHA DOSHA (PANCH SHLAKA VEDH)")
    iX = 0
    Txt = ""
    For Z = 2 To 10
        If Z <> 3 Then
            Select Case iNakIncAbhijit(3) 'Case number stand for Current Muhurta Nakshatra. iNakIncAbhijit(Z) is Nak of each planet.
                Case 1: If iNakIncAbhijit(Z) = 11 Then Txt = Txt & " " & sPltNam(Z): iX = iX + 1
                Case 11: If iNakIncAbhijit(Z) = 1 Then Txt = Txt & " " & sPltNam(Z): iX = iX + 1
                Case 2: If iNakIncAbhijit(Z) = 10 Then Txt = Txt & " " & sPltNam(Z): iX = iX + 1
                Case 10: If iNakIncAbhijit(Z) = 2 Then Txt = Txt & " " & sPltNam(Z): iX = iX + 1
                Case 3: If iNakIncAbhijit(Z) = 16 Then Txt = Txt & " " & sPltNam(Z): iX = iX + 1
                Case 16: If iNakIncAbhijit(Z) = 3 Then Txt = Txt & " " & sPltNam(Z): iX = iX + 1
                Case 4: If iNakIncAbhijit(Z) = 23 Then Txt = Txt & " " & sPltNam(Z): iX = iX + 1
                Case 23: If iNakIncAbhijit(Z) = 4 Then Txt = Txt & " " & sPltNam(Z): iX = iX + 1
                Case 5: If iNakIncAbhijit(Z) = 21 Then Txt = Txt & " " & sPltNam(Z): iX = iX + 1
                Case 21: If iNakIncAbhijit(Z) = 5 Then Txt = Txt & " " & sPltNam(Z): iX = iX + 1
                Case 6: If iNakIncAbhijit(Z) = 20 Then Txt = Txt & " " & sPltNam(Z): iX = iX + 1
                Case 20: If iNakIncAbhijit(Z) = 6 Then Txt = Txt & " " & sPltNam(Z): iX = iX + 1
                Case 7: If iNakIncAbhijit(Z) = 19 Then Txt = Txt & " " & sPltNam(Z): iX = iX + 1
                Case 19: If iNakIncAbhijit(Z) = 7 Then Txt = Txt & " " & sPltNam(Z): iX = iX + 1
                Case 8: If iNakIncAbhijit(Z) = 18 Then Txt = Txt & " " & sPltNam(Z): iX = iX + 1
                Case 18: If iNakIncAbhijit(Z) = 8 Then Txt = Txt & " " & sPltNam(Z): iX = iX + 1
                Case 9: If iNakIncAbhijit(Z) = 24 Then Txt = Txt & " " & sPltNam(Z): iX = iX + 1
                Case 24: If iNakIncAbhijit(Z) = 9 Then Txt = Txt & " " & sPltNam(Z): iX = iX + 1
                Case 10: If iNakIncAbhijit(Z) = 23 Then Txt = Txt & " " & sPltNam(Z): iX = iX + 1
                Case 23: If iNakIncAbhijit(Z) = 4 Then Txt = Txt & " " & sPltNam(Z): iX = iX + 1
                Case 12: If iNakIncAbhijit(Z) = 28 Then Txt = Txt & " " & sPltNam(Z): iX = iX + 1
                Case 28: If iNakIncAbhijit(Z) = 12 Then Txt = Txt & " " & sPltNam(Z): iX = iX + 1
                Case 13: If iNakIncAbhijit(Z) = 27 Then Txt = Txt & " " & sPltNam(Z): iX = iX + 1
                Case 27: If iNakIncAbhijit(Z) = 13 Then Txt = Txt & " " & sPltNam(Z): iX = iX + 1
                Case 14: If iNakIncAbhijit(Z) = 26 Then Txt = Txt & " " & sPltNam(Z): iX = iX + 1
                Case 26: If iNakIncAbhijit(Z) = 14 Then Txt = Txt & " " & sPltNam(Z): iX = iX + 1
                Case 15: If iNakIncAbhijit(Z) = 25 Then Txt = Txt & " " & sPltNam(Z): iX = iX + 1
                Case 25: If iNakIncAbhijit(Z) = 15 Then Txt = Txt & " " & sPltNam(Z): iX = iX + 1
            End Select
        End If
    Next Z
    If iX = 0 Then
        tt ("There is no Panch-Shalaka Vedha Dosha in Current Marriage Muhurta.")
    Else
        tt ("In Panch-Shalaka Vedha Chakra, there is Vedha of planet " & Txt & " in this Muhurta ")
    End If
    '---------------------------------------------------------------------
Jaamitra_Dosha:
    '5.Jaamitra Dosha (Including Abhijit)
    'For approximation, 7th house should be devoid of any planet.
    'But for minute calculation, Nakshtra is considered.
    'For more precision, Navamsa Nakshatras are considered. MC, Page-390.
    tt (""): tt ("JAAMITRA DOSHA")
    Txt = 0: iX = 0
    For Z = 2 To 10
        iY = iNakIncAbhijit(Z) - iNakIncAbhijit(3) + 1
        If iY = 14 Then Txt = Txt & " " & sPltNam(Z): iX = iX + 1
    Next
    If iX = 0 Then
        tt ("There is no Jaamitra Dosha in Current Marriage Muhurta.")
    Else
        tt ("There is Jaamitra Dosha of planet " & Txt & " in this Muhurta.")
    End If
    ''If sOptionSub <> "Max_Report" Then Exit Sub
    '---------------------------------------------------------------------
Baana_Dosha:
    '6. Baana Vichar
    tt (""): tt ("BAANA DOSHA")
    tt ("It is also called PANCHAKA-DOSHA as there are 5 groups of specific Amshas " & "of Surya in each Rashi. This is different from 'Panchaka Nakshatras'.")
    tt ("Other view for South India: Add Lagna Number to number of past Tithies (1-30) at the " & "required time of Muhurta, obtained number is divided by 9. If remainder is 8, it is 'arrow of disease', " & "2 is arrow of fire, 4 is arrow of king, 6 is arrow of thief, 1 is arrow of death. (Muhurta Ganpati/160)")
    Txt = "There is no Baana Dosha today."
    dX = (dPlt_C(2) / 30) * 30 'Result is only Ansh-kala-vikala of Surya in a Rashi (abandoning Rashi)
    If (dX > 7 And dX < 9) Or (dX > 16 And dX < 18) Or (dX > 25 And dX < 27) Then
        Txt = "Roga Baana is occurring today, inauspicious for Vrat etc. esp. during night time on Sunday"
    ElseIf (dX > 1 And dX < 3) Or (dX > 10 And dX < 12) Or (dX > 19 And dX < 21) Or (dX > 28 And dX < 30) Then
        Txt = "Agani Baana is occurring today, inauspicious for collection of inflammable substances on Tuesday"
    ElseIf (dX > 3 And dX < 5) Or (dX > 12 And dX < 14) Or (dX > 21 And dX < 23) Then
        Txt = "Nrip Baana is occurring today, inauspicious for presence in Raj-Darbar, esp. during day time on Saturday"
    ElseIf (dX > 5 And dX < 7) Or (dX > 14 And dX < 16) Or (dX > 23 And dX < 25) Then
        Txt = "Chour Baana is occurring today, inauspicious for journey, esp. during night time, on Tuesday"
    ElseIf (dX < 2) Or (dX > 9 And dX < 11) Or (dX > 18 And dX < 20) Or (dX > 27 And dX < 29) Then
        Txt = "Mrityu Baana is occurring today, inauspicious for marriage, esp. during Sandhya times, on Wednesday"
    End If
    tt (Txt)
    ''If sOptionSub <> "Max_Report" Then Exit Sub
    '---------------------------------------------------------------------
Ekargal_Dosha:
    '7. Ekargal Vichar (Kharjurara Yoga): (Abhijit is included)
    'Vyaghat, Gand, Vyatipat, Vishkambh, Shool, Vaidhari, Vajra, Parigh, Atigand are prevailing and
    'Surya ke nakshatra se vivah nakshatar abhijit sahit ginane par visham ho to yah dosh hota hai.
    tt (""): tt ("EKARGAL DOSHA (Kharjurara Dosha)")
    Txt = "EKARGAL DOSHA is not present in Current Nakshatra."
    iX = iFNR(iNakIncAbhijit(3) - iNakIncAbhijit(2), 28) + 1
    If (iX Mod 2 = 1) And (iYogNum = 1 Or iYogNum = 6 Or iYogNum = 9 Or iYogNum = 10 Or iYogNum = 13 Or iYogNum = 15 Or iYogNum = 17 Or iYogNum = 19 Or iYogNum = 27) Then
        Txt = "EKARGALA DOSHA is present in current Nakshatra."
    End If
    tt (Txt)
    ''If sOptionSub <> "Max_Report" Then Exit Sub
    '---------------------------------------------------------------------
Upgraha_Dosha:
    '8. Upgraha Dosha (Abhijit is included)
    tt (""): tt ("UPGRAHA DOSHA (Especially for marriage)")
    Txt = "Today, there is no Upgraha Dosha"
    iX = iFNR(iNakIncAbhijit(3) - iNakIncAbhijit(2), 28) + 1
    If iX = 5 Or iX = 7 Or iX = 8 Or iX = 10 Or iX = 14 Or iX = 15 Or iX = 18 Or iX = 19 Or (iX >= 21 And iX <= 25) Then
        Txt = "Currently, Upgraha Dosha is operating"
    End If
    tt (Txt)
    ''If sOptionSub <> "Max_Report" Then Exit Sub
    '----------------------------------------------------------------
Kranti_Samya_Dosha:
    '9. Sthool Kranti Samya Dosha
    tt (""): tt ("SATHOOL KRANTI SAAMYA DOSHA")
    tt ("Exact Kranti is calculated in House Division of Horoscope Section")
    Txt = "Currently, there is no Sathool KRANTI SAAMYA DOSHA"
    iX = FNTGR(dPlt_C(2)) + 1
    iY = FNTGR(dPlt_C(3)) + 1
    If (iX = 1 And iY = 5) Or (iX = 5 And iY = 1) Or (iX = 2 And iY = 10) Or (iX = 10 And iY = 2) Or (iX = 3 And iY = 9) Or (iX = 9 And iY = 3) Or (iX = 4 And iY = 8) Or (iX = 8 And iY = 4) Or (iX = 6 And iY = 12) Or (iX = 12 And iY = 6) Or (iX = 7 And iY = 11) Or (iX = 11 And iY = 7) Then
        Txt = "Today, there is Sathool Kranti Saamya Dosha."
    End If
    tt (Txt)
    '-----------
    'Exact Kranti-Saamya Dosha '???JS
    dX = FNR(dDCL_C(3) - dDCL_C(2), 360)
    If iYogNum = 17 Or iYogNum = 27 Then
        If (dX < 0.55) Then 'i.e. 33 kala
            Txt = "Currently, there is Sookshma Kranti Saamya Dosha (Vyatipaata or Vaidhriti yoga and equality of declinations of Sun & Moon within 33 Kala)."
        End If
        Txt = "Current time is devoid of Sookshma Kranti Saamya Dosha (Vyatipaata or Vaidhriti yoga and equality of declinations of Sun & Moon within 33 Kala)."
    Else
        Txt = "Current time is devoid of Sookshma Kranti Saamya Dosha (Vyatipaata or Vaidhriti yoga and equality of declinations of Sun & Moon within 33 Kala)."
    End If
    tt (Txt & " (Muhuratganpati/Page-158, M.C.(Peeyushdhara)/Vivahprakrana/S61/Page-364)")
    ''If sOptionSub <> "Max_Report" Then Exit Sub
    '----------------------------------------------------------------
Dagdha_Tithi_Dosha:
    '10. Dagdha Tithi Dosha
    tt (""): tt ("DAGDHA TITHI DOSHA (for Marriage Muhurta)")
    If sDagdhaMT = "" Then
        tt ("Currently, there is no Dagdha Tithi Dosha (combination of Sun's Rashi i.e. Saur-Masa and Tithi)")
    Else
        tt (sDagdhaMT & ", dosha of Dagdha Tithi is present today (combination of Sun's Rashi i.e. Saur-Masa and Tithi)")
    End If
    ''If sOptionSub <> "Max_Report" Then Exit Sub
    '----------------------------------------------------------------
End Sub
Private Sub Misc_Muhurta_Yogas(ByVal sOptionSub As String)
    Select Case sOptionSub
        Case "Sapta_Shalaka_Vedh_Shudhi"
            GoTo Sapta_Shalaka_Vedh_Shudhi
        'Case "Kartari_Yoga"
            'GoTo Kartari_Yoga
        Case "Dash_Yoga_Dosha"
            GoTo Dash_Yoga_Dosha
        Case "Agani_Vasa_and_Home_Ahuti_Shudhi"
            GoTo Agani_Vasa_and_Home_Ahuti_Shudhi
        Case "Kooram_Vasa_Shudhi"
            GoTo Kooram_Vasa_Shudhi
        Case "Kalash_Chakra_Shudhi"
            GoTo Kalash_Chakra_Shudhi
    End Select
Sapta_Shalaka_Vedh_Shudhi:
    'Sapta Salaka Vedha Dosha (Abhijit is included here)
    tt (""): tt ("VEDHA DOSHA, SAPATA SHLAKA VEDH (Narada Purana, 1st Part, 2nd Qtr, Cp-56, Sh-504)")
    iX = 0
    Txt = ""
    For Z = 2 To 10
        If Z <> 3 Then
            Select Case iNakIncAbhijit(3) 'Case number stand for Current Muhurta Nakshatra. iNakIncAbhijit(Z) is Nak of each planet.
                Case 1: If iNakIncAbhijit(Z) = 11 Then Txt = Txt & " " & sPltNam(Z): iX = iX + 1
                Case 11: If iNakIncAbhijit(Z) = 1 Then Txt = Txt & " " & sPltNam(Z): iX = iX + 1
                Case 2: If iNakIncAbhijit(Z) = 10 Then Txt = Txt & " " & sPltNam(Z): iX = iX + 1
                Case 10: If iNakIncAbhijit(Z) = 2 Then Txt = Txt & " " & sPltNam(Z): iX = iX + 1
                Case 3: If iNakIncAbhijit(Z) = 23 Then Txt = Txt & " " & sPltNam(Z): iX = iX + 1
                Case 23: If iNakIncAbhijit(Z) = 3 Then Txt = Txt & " " & sPltNam(Z): iX = iX + 1
                Case 4: If iNakIncAbhijit(Z) = 22 Then Txt = Txt & " " & sPltNam(Z): iX = iX + 1
                Case 22: If iNakIncAbhijit(Z) = 4 Then Txt = Txt & " " & sPltNam(Z): iX = iX + 1
                Case 5: If iNakIncAbhijit(Z) = 21 Then Txt = Txt & " " & sPltNam(Z): iX = iX + 1
                Case 21: If iNakIncAbhijit(Z) = 5 Then Txt = Txt & " " & sPltNam(Z): iX = iX + 1
                Case 6: If iNakIncAbhijit(Z) = 20 Then Txt = Txt & " " & sPltNam(Z): iX = iX + 1
                Case 20: If iNakIncAbhijit(Z) = 6 Then Txt = Txt & " " & sPltNam(Z): iX = iX + 1
                Case 7: If iNakIncAbhijit(Z) = 19 Then Txt = Txt & " " & sPltNam(Z): iX = iX + 1
                Case 19: If iNakIncAbhijit(Z) = 7 Then Txt = Txt & " " & sPltNam(Z): iX = iX + 1
                Case 8: If iNakIncAbhijit(Z) = 18 Then Txt = Txt & " " & sPltNam(Z): iX = iX + 1
                Case 18: If iNakIncAbhijit(Z) = 8 Then Txt = Txt & " " & sPltNam(Z): iX = iX + 1
                Case 9: If iNakIncAbhijit(Z) = 17 Then Txt = Txt & " " & sPltNam(Z): iX = iX + 1
                Case 17: If iNakIncAbhijit(Z) = 9 Then Txt = Txt & " " & sPltNam(Z): iX = iX + 1
                Case 12: If iNakIncAbhijit(Z) = 28 Then Txt = Txt & " " & sPltNam(Z): iX = iX + 1
                Case 28: If iNakIncAbhijit(Z) = 12 Then Txt = Txt & " " & sPltNam(Z): iX = iX + 1
                Case 13: If iNakIncAbhijit(Z) = 27 Then Txt = Txt & " " & sPltNam(Z): iX = iX + 1
                Case 27: If iNakIncAbhijit(Z) = 13 Then Txt = Txt & " " & sPltNam(Z): iX = iX + 1
                Case 14: If iNakIncAbhijit(Z) = 26 Then Txt = Txt & " " & sPltNam(Z): iX = iX + 1
                Case 26: If iNakIncAbhijit(Z) = 14 Then Txt = Txt & " " & sPltNam(Z): iX = iX + 1
                Case 15: If iNakIncAbhijit(Z) = 25 Then Txt = Txt & " " & sPltNam(Z): iX = iX + 1
                Case 25: If iNakIncAbhijit(Z) = 15 Then Txt = Txt & " " & sPltNam(Z): iX = iX + 1
                Case 16: If iNakIncAbhijit(Z) = 24 Then Txt = Txt & " " & sPltNam(Z): iX = iX + 1
                Case 24: If iNakIncAbhijit(Z) = 16 Then Txt = Txt & " " & sPltNam(Z): iX = iX + 1
            End Select
        End If
    Next Z
    If iX = 0 Then
        tt ("There is no Sapata Shalaka Vedha in Current Marriage Muhurta.")
    Else
        tt ("In Sapata Shalaka Vedha Chakra, there is Vedha Dosha of planet " & Txt & " in this Muhurta ")
    End If
    'If sOptionSub <> "Max_Report" Then Exit Sub
    '---------------------------------------------------------------------
Dash_Yoga_Dosha:
    'DASH-YOGA DOSHA
    Txt = ""
    tt (""): tt ("DASH-YOGA DOSHA (Muhurta Chintamani/Ch-5/Sh.70-71/Page-393)")
    tt ("Add Nakshatra numbers of Surya and Chandra. Divide sum by 27. " & "Remainder may be 1 to 26. Out of these 26 remainders, below noted  " & "10 remainders are to be taken, hence named 'Dash-Yoga-Dosha'")
    tt ("0, 1, 4, 6, 10, 11, 15, 18, 19 and 20")
    tt ("")
    iX = (iNakExcAbhijit(2) + iNakExcAbhijit(3)) Mod 27
    Select Case iX
        Case 0
            Txt = "Vaayu (storm)"
        Case 1
            Txt = "Megha (clouds)"
        Case 4
            Txt = "Agani (fire)"
        Case 6
            Txt = "Raaj (king)"
        Case 10
            Txt = "Chor (thief)"
        Case 11
            Txt = "Mrityu (severe ill health or death)"
        Case 15
            Txt = "Roga (disease)"
        Case 18
            Txt = "Vajra (stone)"
        Case 19
            Txt = "Kalah (quarrel)"
        Case 20
            Txt = "Dhan-Nash (loss of wealth)"
    End Select
    If Txt = "" Then
        tt ("Currently, 'Dash-Yoga-Dosha' is unavailable " & Txt)
    Else
        tt ("Currently, 'Dash-Yoga-Dosha' is operative, it may create problem due to " & Txt)
    End If
    'If sOptionSub <> "Max_Report" Then Exit Sub
    '---------------------------------------------------------------------
Agani_Vasa_and_Home_Ahuti_Shudhi:
    tt (Replicate("-", iLnl))
    '****** AGANI_VAAS *******     27.02.2008
    'Agani-Vichar:
    tt (""): tt ("AGANI-VASA FOR PERFORMING HOLY HOMA ON " & dtMuhurtaDate)
    tt ("Muhurta Chintamani/Nak.Prakrana/Sh 35-36/Page-104)")
    iX = (iTithiNum + iVaarAnkHindu + 1) Mod 4
    If iX = 1 Then
        Txt = " the Aakash Loka (in the sky) - As a result, there may be death in the family."
    ElseIf iX = 2 Then
        Txt = " Paatal Loka (beneath the earth) - As a result loss of wealth may take place."
    ElseIf iX = 3 Or iX = 0 Then
        Txt = " Bhoo-Loka (on the Earth) - As a result, desire will be fulfilled."
    End If
    tt ("Currently, Agani-Vasa (Lord of Fire resides in " & Txt)
    '---------------------------------------------------------------------
    'Yagya agani men prathan ahuti shubh grahon ki honi chahiye.
    iX = iFNR(iNakIncAbhijit(3) - iNakIncAbhijit(2), 9) + 1
    If iX = 2 Or iX = 3 Or iX = 5 Or iX = 7 Then
        Txt = "Currently, first bite for Yagya shall be grasped in the mouth of benefic planet " & CStr(Choose(iX, "Surya", "Budha", "Shukra", "Shani", "Chandra", "Mangla", "Guru", "Rahu", "Ketu") & " This is prove auspicious.")
    Else
        Txt = "Currently, first bite for Yagya shall go grasped in the mouth of malefic planet " & CStr(Choose(iX, "Surya", "Budha", "Shukra", "Shani", "Chandra", "Mangla", "Guru", "Rahu", "Ketu") & " This will prove inauspicious.")
    End If
    tt (Txt)
    tt ("")
    'If sOptionSub <> "Max_Report" Then Exit Sub
    '---------------------------------------------------------------------
Kooram_Vasa_Shudhi:
    'Kooram_Vasa_Shudhi
    tt (""): tt ("KOORMA-VASA:")
    tt ("Uttar-Kaal-Amrit/Ch-8/Sh-14/Page-185)")
    iX = iTithiNum: If iX > 15 Then iX = iX - 15
    iX = iX * 5
    iY = iFNR(iNakExcAbhijit(3) - 2, 27)
    iX = (iX + iY + 12) Mod 9
    If iX = 1 Or iX = 4 Or iX = 7 Then
        tt ("Present time is auspicious (beneficial) for Muhurta of marriage-mandap as Koorma-vasa is in water.")
    ElseIf iX = 2 Or iX = 5 Or iX = 8 Then
        tt ("Present time is inauspicious (causes loss of wealth) for Muhurta of marriage-mandap as Koorma-vasa is on land.")
    ElseIf iX = 0 Or iX = 3 Or iX = 6 Then
        tt ("Present time is inauspicious (may cause death even) for Muhurta of marriage-mandap as Koorma-vasa is in the sky.")
    End If
    '---------------------------------------------------------------------
Kalash_Chakra_Shudhi:
    'KALASH CHAKRA, Muhurta Chintamani/Page-593
    tt (""): tt ("KALASH CHAKRA (Muhurta Chintamani/Ch13/S6/Page-593)")
    tt ("When difference of Surya from Chandra is 0 to 67 degrees or from 173 to 226, this period is inauspicious for Entry in New House.")
    tt ("")
    dX = dPlt_C(3) - dPlt_C(2)
    If dX <= 67 Or (dX >= 173 And dX <= 226) Then
        tt ("As per 'Kalash Chakra' checking for Entry in New Home (Grih-Pravesh Muhurta), current time is very inauspicious, so avoid.")
    Else
        tt ("As per 'Kalash Chakra' checking for Entry in New Home (Grih-Pravesh Muhurta), current time is auspicious.")
    End If
    tt (Replicate("-", iLnl))
    tt ("")
    'If sOptionSub <> "Max_Report" Then Exit Sub
    '---------------------------------------------------------------------
End Sub
Private Sub AnandAdi27Yog()
    'Muhurta Ganpati, Page 47
    Dim sAnandAdiYogVN As String = ""
    'Abhijit Nakshatra is included in these yogas making 28 Nakshatras.
    tt (""): tt ("ANANDA-ADI YOGA VICHAR")
    iX = iFNR((iNakIncAbhijit(3) - 4 * iVaarAnkHindu) + 4, 28)
    If iX = 0 Then iX = 28
    sAnandAdiYogVN = CStr(Choose(iX, "Anand", "Kaaldand (Avoid this whole yoga)", "Dhoomra (Avoid initial 1 ghati)", "Dhaata", "Saumaya", "Dhwansa (Avoid initial 5 ghaties)", "Ketu", "Srivatsa", "Vajra (Avoid initial 5 ghaties)", "Mudgar (Avoid initial 5 ghaties)", "Chhatra", "Mitra", "Manas", "Padam (Avoid initial 4 ghaties)", "Lambak (Avoid initial 4 ghaties)", "Utpata (Avoid this whole yoga)", "Mrityu (Avoid this whole yoga)", "Kana (Avoid initial 2 ghaties)", "Sidhi", "Shubh", "Amrita", "Musal(Avoid initial 2 ghaties)", "Gada (Avoid initial 7 ghaties)", "Matang", "Rakasa (Avoid this whole yoga)", "Chara (Avoid initial 3 ghaties)", "Susathira", "Pravardhman"))
    dX = dNakBogGP / (2.5 * 24) + dJDFsr + dTimeZone / 24 'Sun Rise Time + Bhogya ghaties of Nakshatra (As this yog is Vara+Nak)
    Txt = JD2DT(dX) & " " & Kla(FNDM(FNFR(dX) * 24)) & " Hr."
    tt ("Out of Anand-Adi-27-Yogas, name of current yoga is " & sAnandAdiYogVN & " which will last up to " & Txt)
End Sub
Private Sub Yatra_Muhurta_Vichar_Todayz(ByVal sOptionSub As String)
    'Muhurta Ganpati, Yatra Prakarana, Page 182 onwards
    'DEPENDENCY: Kaal_Shudhi module should execute to provide required variable-values.
    Dim iA As Integer, iB As Integer, iC As Integer
    Dim Txt4 As String = ""
    iA = 0: iB = 0: iC = 0
    Txt3 = ""
    '---------------------------------------------------------------------
    Select Case sOptionSub
        Case "Introductory_4Yatra"
            GoTo Introductory_4Yatra
        Case "Chandra_Rashi_4Yatra"
            GoTo Chandra_Rashi_4Yatra
        Case "Ayana_Shudhi_4Yatra"
            GoTo Ayana_Shudhi_4Yatra
        Case "Shukra_Sammukh_etc_4Yatra"
            GoTo Shukra_Sammukh_etc_4Yatra
        Case "Pathi_Rahu_4Yatra"
            GoTo Pathi_Rahu_4Yatra
        Case "Gorakh_4Yatra"
            GoTo Gorakh_4Yatra
        Case "Yudha_4Yatra"
            GoTo Yudha_4Yatra
        Case "Sarva_Ank_Yoga_4Yatra"
            GoTo Sarva_Ank_Yoga_4Yatra
        Case "Aadal_Bhrama_Dosha_4Yatra"
            GoTo Aadal_Bhrama_Dosha_4Yatra
        Case "Haiber_Yoga_4Yatra"
            GoTo Haiber_Yoga_4Yatra
        Case "Ghabad_4Yatra"
            GoTo Ghabad_4Yatra
        Case "Nakshatrik_Pind_4Yatra"
            GoTo Nakshatrik_Pind_4Yatra
        Case "Chandra_12_Avasthas_4Yatra"
            GoTo Chandra_12_Avasthas_4Yatra
        Case "Janma_Gochar_Rashis_4Yatra"
            GoTo Janma_Gochar_Rashis_4Yatra
        Case "Nakshatras_N_Southward_4Yatra"
            GoTo Nakshatras_N_Southward_4Yatra
        Case "Chandra_Vasa_4Yatra"
            GoTo Chandra_Vasa_4Yatra
        Case "Yaama_Ardh_Aatmak_Rahu_4Yatra"
            GoTo Yaama_Ardh_Aatmak_Rahu_4Yatra
        Case "Muhurta_Aatmak_Rahu_4Yatra"
            GoTo Muhurta_Aatmak_Rahu_4Yatra
        Case "Chandra_Ghaat_Dosha_4Yatra"
            GoTo Chandra_Ghaat_Dosha_4Yatra
        Case "Nakshatra_Charna_Ghaat_4Yatra"
            GoTo Nakshatra_Charna_Ghaat_4Yatra
        Case "Ghaat_Varadi_4Yatra"
            GoTo Ghaat_Varadi_4Yatra
        Case "Gaja_Chakra_4Yatra"
            GoTo Gaja_Chakra_4Yatra
        Case "Ashva_Chakra_4Yatra"
            GoTo Ashva_Chakra_4Yatra
        Case "Surya_Kaalanal_Chakra_4Yatra"
            GoTo Surya_Kaalanal_Chakra_4Yatra
        Case "Chandra_Kaalanal_Chakra_4Yatra"
            GoTo Chandra_Kaalanal_Chakra_4Yatra
        Case "Laalatik_Yoga"
            GoTo Laalatik_Yoga
        Case "Yoga_Adhiyoga_YogaAdhiyoga"
            GoTo Yoga_Adhiyoga_YogaAdhiyoga
        Case "Vakri_Graha_wise_Ashubh_Vara_4Yatra"
            GoTo Vakri_Graha_wise_Ashubh_Vara_4Yatra
    End Select
    'Kala Vaasa' and 'Kala Pasha'  Muhurta Ganpati Page-198/Ch-Yatra/S-119,  Muhurta Chintamani/Page-476,
    'Kala-Pasha resides in opposite direction to Kala-Vasa. At night, their direction is reverse
    'Any of the two, should not be in front of traveller. Should be either left or right direction.
Introductory_4Yatra:
    tt (Replicate("-", iLnl))
    tt ("JOURNEY (VEDIC YATRA MUHURTA AT CURRENT TIME):")
    tt ("GENERAL:")
    tt ("Shastra advises that Janam-Kundli (Dasha-Antardasha, Gochar) should preferably be " & "judged for Yatra Muhurta. " & "This humble attempt namely 'Panchang-Shudhi' is of secondary effect. (Muhurta Ganpati/YP/Sh-15/P182")
    '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    'Dig-Dohad Vichar (Muhurta Chintamani/Page-522)
    'Dohad' is strong longing of a pregnant lady for an edible. Tithi, Vara, Nakshatra have their 'Dohad' likewise.
    tt ("")
    tt ("DIG-DOHAD: (Cancellation of Disha-Dosha through use of prescribed Edibles)")
    tt ("As a cancellation of any inauspicious Disha Dosha for journey due to any reason, one may eat (or touch) " & "drink milk before start of journey towards North direction, eat fish for West, eat Til for South, eat Ghee for East")
    tt ("(Muhurta Chintamani/Ch-11/S86/Page-522)")
    '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    tt ("")
    tt ("HOW TO START JOURNEY:")
    tt ("Take a step ahead with right foot and walk total 32 steps ahead. " & "Then take turn towards the direction of destination and have a seat " & "in the vehicle/ ride horse etc. or simply start walking (if on foot).")
    tt ("One may worship noble Astrologer at that moment offering copper utencil full of Til, Ghee and gold.")
    tt ("(Muhurta Chintamani/Ch-11/S89/Page-524)")
    '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    tt ("")
    tt ("WHAT SHOULD BE MODE OF CONVEYANCE FOR JOURNEY:")
    tt ("One should travel by riding Elephant towards East, in Horse drawn " & "cart (Rath) towards South, by riding Horse towards West, in men-held Paalki towards East.")
    tt ("(Muhurta Chintamani/Ch-11/S90/Page-524)")
    '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    tt ("")
    tt ("WHAT TO DO IF THERE IS BAD-OMEN IN THE OUTSET OF JOURNEY:")
    tt ("Numerous bad omens are in vogue or are written in Texts. If one faces " & "any bad omen in the outset of journey, one should stand there and then, " & "inhale 11 Swasas, then proceed on. On meeting second bad omen one should " & "inhale 16 times. But on encountering third bad omen, journey must be postponed.")
    tt ("(Muhurta Chintamani/Ch-11/S109/Page-542)")
    '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    tt ("")
    tt ("RETURN FROM JOURNEY (Back to Home/Headquarter):")
    tt ("There were four kinds of entries in a Home. 1.Never-Before-Entry (Apoorva Parvesha): After constructiong of new home")
    tt ("2.Return from War (Supoorva-Parvesha) 3.Re-Entry after leaving home due to flood/ fire (Dwand-Bhaya) 4.Entry of Bride in home.")
    tt ("Specific prescriptions are there for these 4 entries.")
    tt ("(Muhurta Chintamani/Ch-11/S109/Page-544)")
    '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    'Objects defined in Kaal-Shudhi of this Module are displayed here in 'Yatra Section'
    'Kala-Vaasa and Kala-Paasha (Vara)
    tt ("")
    tt (sDishaShoolV)
    tt (""): tt ("KAAL-VAAS:")
    tt ("Kala-Vaasa is (Kala resides) in " & sKalaVaasV & " direction on this Vara. " & "Kala-Paasha resides in opposite direction to Kala-Vasa. Journey of both these directions should be avoided." & "Above is applicable for day time. If journey tobe initiated during night, direction of the above two is reversed.")
    tt (""): tt ("SHUBH-ASHUBHA TITHI FOR JOURNEY:")
    tt ("For journey Muhurta, this tithi " & sYatraMuhT & " (Muhurta Ganpati/YP/17-21/P183")
    'Cancellation of Vara-Dosha through Edibles (Vara Dosha Parihara):
    'Dohad of Nakshatra Janya Yatra Dosha Parihaar
    tt (""): tt ("VARA DOHAD (Vara Janya Yatra Dosha Parihaar)")
    tt ("")
    tt ("As a cancellation of any inauspicious Vara Dosha for journey, one may eat " & sDohadV)
    tt ("(Muhurta Chintamani/Ch-11/S87/Page-522)")
    tt ("")
    '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    'Cancellation of Tithi Dosha through Edibles (Dohad of Tithi Janya Yatra Dosha Parihaar)
    tt (""): tt ("TITHI DOHAD (Tithi Janya Yatra Dosha Parihaar)")
    tt ("")
    tt ("As a cancellation of any inauspicious Tithi Dosha for journey, one may eat " & sDohadT)
    tt ("(Muhurta Chintamani/Ch-11/S88/Page-522)")
    tt ("")
    '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    'Dohad of Nakshatra Janya Yatra Dosha Parihaar
    tt (""): tt ("NAKSHATRA DOHAD FOR JOURNEY(Nakshatra Janya Yatra Dosha Parihaar)")
    tt ("")
    tt ("As a cancellation of any inauspicious Nakshatra Dosha for journey, one may eat (or touch) " & sDohadN)
    tt ("(Muhurta Chintamani/Ch-11/S84-85/Page-521)")
    tt ("")
    '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    'DISHA SHOOL OF CURRENT NAKSHATRA FOR JOURNEY:
    tt (""): tt ("DISHA SHOOL OF CURRENT NAKSHATRA:")
    If sDishaShoolN <> "" Then
        tt ("Disha Shool of current Nakshatra lies in " & sDishaShoolN & " direction, so avoid journey in this direction. (Muhurta Chintamani/Ch-11/S-10/Page-546)")
    Else
        tt ("There is no Disha Shool for Current Nakshatra . (Muhurta Chintamani/P23/S15)")
    End If
    '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    tt (""): tt ("YOGINI-VAAS:")
    tt ("Yogini resides during this tithi in direction " & sYoginiVasaT & ". Journey towards this direction is to be avoided.")
    '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    'INAUSPICIOUS DAY-NIGHT-PERIOD FOR CURRENT NAKSHATRA FOR JOURNEY:
    tt (""): tt ("INAUSPICIOUS PERIOD OF CURRENT NAKSHATRA FOR JOURNEY:")
    If sYatraAshubhKaalN <> "" Then
        tt ("For start of journey, inauspicious part of day-night is " & sYatraAshubhKaalN & " (Kaal-shool as per Kaal-division of Ahoratra, Page-546)")
    Else
        tt ("There is no inauspicious Nakshatra Kaal in Current Nakshatra . (Muhurta Chintamani/P23/S15)")
    End If
    '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    'INAUSPICIOUS GHATIES OF CURRENT NAKSHATRA FOR JOURNEY:
    tt (""): tt ("INAUSPICIOUS GHATIES OF CURRENT NAKSHATRA FOR JOURNEY:")
    If sYatraAshubhGhatiN = "" Then
        tt ("Current Nakshatra is not prohibited for journey.")
    Else
        tt ("Current Nakshatra is prohibited for journey. In dire necessity, journey may be performed abandoning initial " & sYatraAshubhGhatiN & " Ghaties")
    End If
    '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    'DIG-DWAR NAKSHATRA FOR JOURNEY:
    tt (""): tt ("DIG-DWAR NAKSHATRA FOR JOURNEY:")
    If sYatraDigDwarN = "" Then
        tt ("Present Nakshatra is not Dig-Dwara Nakshatra. (Nakshatra Number 1, 8, 13 & 17 are Dig-Dwara Nakshatra and are auspicious for journey towards any direction that they cancel the evils of Parigha Dosha & Vaama Chandra Dosha even. Muhurta Chintamani/Ch-11/S-38/Page-483)")
    Else
        tt ("Present Nakshatra is Dig-Dwara Nakshatra. (Nakshatra Number 1, 8, 13 & 17 are auspicious for journey towards any direction that they cancel the evils of Parigha Dosha & Vaama Chandra Dosha even. Muhurta Chintamani/Ch-11/S-38/Page-483)")
    End If
    '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    If sOptionSub <> "Max_Report" Then Exit Sub
    '---------------------------------------------------------------------
Chandra_Rashi_4Yatra:
    'CHANDRA DISHA VICHAR
    tt ("CHANDRA IN FRONT OF TRAVELLER ETC. (SAM-MUKHA ADI CHANDRA VICHAR):")
    tt ("(Brihad Jyotish Sara/Abkahda/S29/Page-49)")
    Txt = CStr(Choose(iRsi_C(3), "Mesha", "Vrisha", "Mithuna", "Karka", "Simha", "Kanya", "Tula", "Vrischika", "Dhanu", "Makara", "Kumbha", "Meena"))
    If iRsi_C(3) = 1 Or iRsi_C(3) = 5 Or iRsi_C(3) = 9 Then 'East
        Txt1 = "journey towards East (front side) gives wealth, " & "South (right side) gives comforts/property, West (back side) " & "cause grief/sorrow, North (left side) causes loss of wealth." & Chr(13) & "Its colour is red and is promoter of war."
    ElseIf iRsi_C(3) = 2 Or iRsi_C(3) = 6 Or iRsi_C(3) = 10 Then 'South
        Txt1 = "journey towards South (front side) gives wealth, " & "West (right side) gives comforts/property, North (back side) " & "cause grief/sorrow, East (left side) causes loss of wealth." & Chr(13) & "Its colour is white and is prompts for accomplishment of required job."
    ElseIf iRsi_C(3) = 3 Or iRsi_C(3) = 7 Or iRsi_C(3) = 11 Then 'West
        Txt1 = "journey towards West (front side) gives wealth, North " & "(right side) gives comforts/property, East (back side) cause " & "grief/sorrow, South (left side) causes loss of wealth." & Chr(13) & "Its colour is yellow and is profiteering."
    Else 'North
        Txt1 = "journey towards North (front side) gives wealth, East " & "(right side) gives comforts/property, South (back side) cause " & "grief/sorrow, West (left side) causes loss of wealth." & Chr(13) & "Its colour is black and tends to make one fearful."
    End If
    tt ("Currently Chandra is in East direction being in " & Txt & ", " & Txt1)
    If sOptionSub <> "Max_Report" Then Exit Sub
    '---------------------------------------------------------------------
Saur_Month_4Yatra:
    tt ("")
    tt ("RESULT OF JOURNEY AS PER SAUR MONTH:")
    Select Case iSaurMonthNum
        Case 12: Txt = "Meena, lengthy "
        Case 1: Txt = "Mesha, auspicious "
        Case 2: Txt = "Vrisha, average "
        Case 3: Txt = "Mithuna, average "
        Case 4: Txt = "Karka, lengthy "
        Case 5: Txt = "Simha, auspicious"
        Case 6: Txt = "Kanya, average "
        Case 7: Txt = "Tula, average "
        Case 8: Txt = "Vrischika, lengthy "
        Case 9: Txt = "Dhanu, auspicious "
        Case 10: Txt = "Makara, average "
        Case 11: Txt = "Kumbha, average "
    End Select
    tt ("Surya is in " & Txt & " journey is indicated during this Solar Month " & sSaurMonthName & " (Approximately, 15th to 15th of English months).")
Ayana_Shudhi_4Yatra:
    'Yatra men Ayan Shudhi
    'Calc. Ayan of Chandra
    'Two Ayans of Surya and Chandra make 4 combinations -
    '1.Both north, 2.both south, 3.Sun north Mon south, 4.Sun South Mon North
    Dim sAyanMon As String = ""
    Dim sGolaSuk As String = ""
    dX = FNR(dPlt_C(3) + dAyanamsa, 360)
    iX = FNTGR(dX / 30) + 1
    If iX > 3 And iX < 10 Then sAyanMon = "DAKSHIN" Else sAyanMon = "UTTAR"
    If sAyanNam = "DAKSHIN" And sAyanMon = "DAKSHIN" Then
        Txt = "West and South direction is favourable"
    ElseIf sAyanNam = "UTTAR" And sAyanMon = "UTTAR" Then
        Txt = "East and North direction is favourable"
    ElseIf sAyanNam = "DAKSHIN" And sAyanMon = "UTTAR" Then
        Txt = "South direction is favourable during day time only."
        Txt = Txt & ", North direction is favourable during night time."
    ElseIf sAyanNam = "UTTAR" And sAyanMon = "DAKSHIN" Then
        Txt = "North direction is favourable during day time only"
        Txt = Txt & ", South direction is favourable during night time."
    End If
    tt ("")
    tt (Replicate("-", iLnl))
    tt ("AYAN CONSIDERATION IN JOURNEY")
    tt ("Surya and Chandra are in " & sAyanNam & " and " & sAyanMon & " Ayans respectively, so journey in " & Txt)
    If sOptionSub <> "Max_Report" Then Exit Sub
    '----------------------------------------
    'Uday-Astha is required only for Shukra-Sammukh.
    'Uday-Astha consumes abnormal time, so abandoned.
Shukra_Sammukh_etc_4Yatra:
    '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    'Shukar Sanmukh Dosha
    tt (""): tt ("SHUKRA SANMUKHA (OPPOSITION) DOSHA IN JOURNEY")
    tt ("(Muhurta Ganpati/Yatra P./S15/P486-488")
    tt ("")
    Txt = Muhurat_Dosha_Shukra_Sanmukh(dtMuhurtaDate)
    If Txt <> "" Then
        tt ("Journey towards " & Txt & " is inauspicious as Shukra is in front side. It arisen in this direction.")
        tt ("As Sanmukha-Shukra has been considered, Budha, Mangla and Guru can also be evaluated but from practical viewpoint, these are not required.")
    Else
        tt ("Shukra Sanmukh Dosha has been deliberated. As Shukra is not in arisen state, so not applicable in this case.")
    End If
    '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    If Txt <> "" Then
        Txt = "Presently, Shukra is Astha, so important journey should be postponed."
    Else
        Txt = "Presently, Shukra is not Astha, so important journey may not be postponed on this account."
    End If
    '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    If iVM_C(7) = 1 Then
        Txt = "Presently, Shukra is Vakri, so important journey should be postponed."
    Else
        Txt = "Presently, Shukra is not Vakri, so important journey may be initiated on this account."
    End If
    '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    'Gola of Shukra
    dX = FNR(dPlt_C(7) + dAyanamsa, 360)
    iX = FNTGR(dX / 30) + 1
    If iX > 0 And iX < 7 Then sGolaSuk = "South" Else sGolaSuk = "North"
    tt ("Journey towards " & sGolaSuk & " is inauspicious as Shukra is in front side. It is in this Gola.")
    '???MR Direction of Nakshatra
    If sOptionSub <> "Max_Report" Then Exit Sub
    '---------------------------------------------------------------------
Pathi_Rahu_4Yatra:
    tt (""): tt ("JOURNEY (PATHI RAHU):")
    tt ("Muhurta Ganpati, Page 189, Muhurat Chintamani Page 463)")
    For Z = 1 To 2
        iX = CInt(Choose(Z, iNakIncAbhijit(3), iNakIncAbhijit(2))) 'Moon's Nak searched in 1st cycle. Sun's in 2nd cycle.
        If iX = 16 Or iX = 8 Or iX = 9 Or iX = 17 Or iX = 1 Or iX = 24 Or iX = 23 Then
            Txt = "Dharam Marga Nakshatra"
        ElseIf iX = 2 Or iX = 22 Or iX = 18 Or iX = 10 Or iX = 15 Or iX = 7 Or iX = 25 Then
            Txt = "Artha (wealth) Nakshatra"
        ElseIf iX = 12 Or iX = 13 Or iX = 4 Or iX = 27 Or iX = 5 Or iX = 20 Or iX = 21 Then
            Txt = "Moksha Nakshatra"
        ElseIf iX = 14 Or iX = 6 Or iX = 3 Or iX = 19 Or iX = 11 Or iX = 28 Or iX = 26 Then
            Txt = "Kama Nakshatra"
        End If
        If Z = 1 Then Txt1 = Txt
    Next Z
    If Txt1 = "Dharam Marga Nakshatra" And (Txt = "Moksha Nakshatra" Or Txt = "Artha (wealth) Nakshatra") Then
        Txt3 = "According to Pathik-Rahu system, journey started in current Surya & Chandra nakshatras will be favourable."
    ElseIf Txt1 = "Artha (wealth) Nakshatra" And (Txt = "Moksha Nakshatra" Or Txt = "Dharam Marga Nakshatra") Then
        Txt3 = "According to Pathik-Rahu system, journey started in current Surya & Chandra nakshatras will be much favourable."
    ElseIf Txt1 = "Kama Nakshatra" And (Txt = "Moksha Nakshatra" Or Txt = "Dharam Marga Nakshatra" Or Txt = "Artha (wealth) Nakshatra") Then
        Txt3 = "According to Pathik-Rahu system, journey started in current Surya & Chandra nakshatras will be outstanding."
    ElseIf Txt1 = "Moksha Nakshatra" And (Txt = "Dharam Marga Nakshatra") Then
        Txt3 = "According to Pathik-Rahu system, journey started in current Surya & Chandra nakshatras will be as per wish of the traveller."
    End If
    tt (Txt3 & " (Muhurta Ganpati/YP/63-69/P189")
    If sOptionSub <> "Max_Report" Then Exit Sub
    '---------------------------------------------------------------------
Gorakh_4Yatra:
    'Gorakh Yatra-Vichar
    tt (""): tt ("GORAKH YATRA:")
    tt ("(Muhurta Ganpati/Ram Daivagya-Ukta/Page 189, Muhurta Chintamani/Ch-11/S-20-23/Page-465)")
    iX = iTithiNum
    If iX > 15 Then iX = iX - 15
    If iTithiNum > 12 Then iX = iX - 10
    Select Case sSaurMonthName
        Case "Chaitra"
            Txt1 = CStr(Choose(iX, "Kalah", "Maran", "Shoonya", "Sukh", "Shoonya", "Dhan Kasta", "Labh", "Preeti", "Bhaya", "Dhan", "Kasta", "Sukh"))
            Txt2 = CStr(Choose(iX, "Vyaya", "Alabh", "Sukh", "Kalesh", "Nirdhanta", "Vyatha", "Sukh", "Dhan Labh", "Labh", "Peeda", "Sukh", "Labh"))
            Txt3 = CStr(Choose(iX, "Arth Sidhi", "Dhan", "Mrityu", "Bheeti", "Dridrata", "Priyapti", "Bhadra", "Dhan", "Mrityu", "Dhan", "Kalesh", "Labh"))
            Txt4 = CStr(Choose(iX, "Dravya", "Shoonya", "Kasta", "Dhan", "Mitrata", "Dhan", "Labh", "Sukh", "Labh", "Vyatha", "Sukh", "Kasta"))
        Case "Vaisakha"
            Txt1 = CStr(Choose(iX, "Sukh", "Kalah", "Maran", "Shoonya", "Sukh", "Shoonya", "Dhan Kasta", "Labh", "Preeti", "Bhaya", "Dhan", "Kasta"))
            Txt2 = CStr(Choose(iX, "Labh", "Vyaya", "Alabh", "Sukh", "Kalesh", "Nirdhanta", "Vyatha", "Sukh", "Dhan Labh", "Labh", "Peeda", "Sukh"))
            Txt3 = CStr(Choose(iX, "Labh", "Arth Sidhi", "Dhan", "Mrityu", "Bheeti", "Dridrata", "Priyapti", "Bhadra", "Dhan", "Mrityu", "Dhan", "Kalesh"))
            Txt4 = CStr(Choose(iX, "Kasta", "Dravya", "Shoonya", "Kasta", "Dhan", "Mitrata", "Dhan", "Labh", "Sukh", "Labh", "Vyatha", "Sukh"))
        Case "Jyestha": Txt = "Mithuna, average "
            Txt1 = CStr(Choose(iX, "Kasta", "Sukh", "Kalah", "Maran", "Shoonya", "Sukh", "Shoonya", "Dhan Kasta", "Labh", "Preeti", "Bhaya", "Dhan"))
            Txt2 = CStr(Choose(iX, "Sukh", "Labh", "Vyaya", "Alabh", "Sukh", "Kalesh", "Nirdhanta", "Vyatha", "Sukh", "Dhan Labh", "Labh", "Peeda"))
            Txt3 = CStr(Choose(iX, "Kalesh", "Labh", "Arth Sidhi", "Dhan", "Mrityu", "Bheeti", "Dridrata", "Priyapti", "Bhadra", "Dhan", "Mrityu", "Dhan"))
            Txt4 = CStr(Choose(iX, "Sukh", "Kasta", "Dravya", "Shoonya", "Kasta", "Dhan", "Mitrata", "Dhan", "Labh", "Sukh", "Labh", "Vyatha"))
        Case "Asadha": Txt = "Karka, lengthy "
            Txt1 = CStr(Choose(iX, "Dhan", "Kasta", "Sukh", "Kalah", "Maran", "Shoonya", "Sukh", "Shoonya", "Dhan Kasta", "Labh", "Preeti", "Bhaya"))
            Txt2 = CStr(Choose(iX, "Peeda", "Sukh", "Labh", "Vyaya", "Alabh", "Sukh", "Kalesh", "Nirdhanta", "Vyatha", "Sukh", "Dhan Labh", "Labh"))
            Txt3 = CStr(Choose(iX, "Dhan", "Kalesh", "Labh", "Arth Sidhi", "Dhan", "Mrityu", "Bheeti", "Dridrata", "Priyapti", "Bhadra", "Dhan", "Mrityu"))
            Txt4 = CStr(Choose(iX, "Vyatha", "Sukh", "Kasta", "Dravya", "Shoonya", "Kasta", "Dhan", "Mitrata", "Dhan", "Labh", "Sukh", "Labh"))
        Case "Shravana": Txt = "Simha, auspicious"
            Txt1 = CStr(Choose(iX, "Bhaya", "Dhan", "Kasta", "Sukh", "Kalah", "Maran", "Shoonya", "Sukh", "Shoonya", "Dhan Kasta", "Labh", "Preeti"))
            Txt2 = CStr(Choose(iX, "Labh", "Peeda", "Sukh", "Labh", "Vyaya", "Alabh", "Sukh", "Kalesh", "Nirdhanta", "Vyatha", "Sukh", "Dhan Labh"))
            Txt3 = CStr(Choose(iX, "Mrityu", "Dhan", "Kalesh", "Labh", "Arth Sidhi", "Dhan", "Mrityu", "Bheeti", "Dridrata", "Priyapti", "Bhadra", "Dhan"))
            Txt4 = CStr(Choose(iX, "Labh", "Vyatha", "Sukh", "Kasta", "Dravya", "Shoonya", "Kasta", "Dhan", "Mitrata", "Dhan", "Labh", "Sukh"))
        Case "Bhadrapada": Txt = "Kanya, average "
            Txt1 = CStr(Choose(iX, "Preeti", "Bhaya", "Dhan", "Kasta", "Sukh", "Kalah", "Maran", "Shoonya", "Sukh", "Shoonya", "Dhan Kasta", "Labh"))
            Txt2 = CStr(Choose(iX, "Dhan Labh", "Labh", "Peeda", "Sukh", "Labh", "Vyaya", "Alabh", "Sukh", "Kalesh", "Nirdhanta", "Vyatha", "Sukh"))
            Txt3 = CStr(Choose(iX, "Dhan", "Mrityu", "Dhan", "Kalesh", "Labh", "Arth Sidhi", "Dhan", "Mrityu", "Bheeti", "Dridrata", "Priyapti", "Bhadra"))
            Txt4 = CStr(Choose(iX, "Sukh", "Labh", "Vyatha", "Sukh", "Kasta", "Dravya", "Shoonya", "Kasta", "Dhan", "Mitrata", "Dhan", "Labh"))
        Case "Ashwina": Txt = "Tula, average "
            Txt1 = CStr(Choose(iX, "Labh", "Preeti", "Bhaya", "Dhan", "Kasta", "Sukh", "Kalah", "Maran", "Shoonya", "Sukh", "Shoonya", "Dhan Kasta"))
            Txt2 = CStr(Choose(iX, "Sukh", "Dhan Labh", "Labh", "Peeda", "Sukh", "Labh", "Vyaya", "Alabh", "Sukh", "Kalesh", "Nirdhanta", "Vyatha"))
            Txt3 = CStr(Choose(iX, "Bhadra", "Dhan", "Mrityu", "Dhan", "Kalesh", "Labh", "Arth Sidhi", "Dhan", "Mrityu", "Bheeti", "Dridrata", "Priyapti"))
            Txt4 = CStr(Choose(iX, "Labh", "Sukh", "Labh", "Vyatha", "Sukh", "Kasta", "Dravya", "Shoonya", "Kasta", "Dhan", "Mitrata", "Dhan"))
        Case "Kartika": Txt = "Vrischika, lengthy "
            Txt1 = CStr(Choose(iX, "Dhan Kasta", "Labh", "Preeti", "Bhaya", "Dhan", "Kasta", "Sukh", "Kalah", "Maran", "Shoonya", "Sukh", "Shoonya"))
            Txt2 = CStr(Choose(iX, "Vyatha", "Sukh", "Dhan Labh", "Labh", "Peeda", "Sukh", "Labh", "Vyaya", "Alabh", "Sukh", "Kalesh", "Nirdhanta"))
            Txt3 = CStr(Choose(iX, "Priyapti", "Bhadra", "Dhan", "Mrityu", "Dhan", "Kalesh", "Labh", "Arth Sidhi", "Dhan", "Mrityu", "Bheeti", "Dridrata"))
            Txt4 = CStr(Choose(iX, "Dhan", "Labh", "Sukh", "Labh", "Vyatha", "Sukh", "Kasta", "Dravya", "Shoonya", "Kasta", "Dhan", "Mitrata"))
        Case "Margsirsa": Txt = "Dhanu, auspicious"
            Txt1 = CStr(Choose(iX, "Shoonya", "Dhan Kasta", "Labh", "Preeti", "Bhaya", "Dhan", "Kasta", "Sukh", "Kalah", "Maran", "Shoonya", "Sukh"))
            Txt2 = CStr(Choose(iX, "Nirdhanta", "Vyatha", "Sukh", "Dhan Labh", "Labh", "Peeda", "Sukh", "Labh", "Vyaya", "Alabh", "Sukh", "Kalesh"))
            Txt3 = CStr(Choose(iX, "Dridrata", "Priyapti", "Bhadra", "Dhan", "Mrityu", "Dhan", "Kalesh", "Labh", "Arth Sidhi", "Dhan", "Mrityu", "Bheeti"))
            Txt4 = CStr(Choose(iX, "Mitrata", "Dhan", "Labh", "Sukh", "Labh", "Vyatha", "Sukh", "Kasta", "Dravya", "Shoonya", "Kasta", "Dhan"))
        Case "Pausa": Txt = "Makara, average "
            Txt1 = CStr(Choose(iX, "Sukh", "Shoonya", "Dhan Kasta", "Labh", "Preeti", "Bhaya", "Dhan", "Kasta", "Sukh", "Kalah", "Maran", "Shoonya"))
            Txt2 = CStr(Choose(iX, "Kalesh", "Nirdhanta", "Vyatha", "Sukh", "Dhan Labh", "Labh", "Peeda", "Sukh", "Labh", "Vyaya", "Alabh", "Sukh"))
            Txt3 = CStr(Choose(iX, "Bheeti", "Dridrata", "Priyapti", "Bhadra", "Dhan", "Mrityu", "Dhan", "Kalesh", "Labh", "Arth Sidhi", "Dhan", "Mrityu"))
            Txt4 = CStr(Choose(iX, "Dhan", "Mitrata", "Dhan", "Labh", "Sukh", "Labh", "Vyatha", "Sukh", "Kasta", "Dravya", "Shoonya", "Kasta"))
        Case "Magha": Txt = "Kumbha, average "
            Txt1 = CStr(Choose(iX, "Shoonya", "Sukh", "Shoonya", "Dhan Kasta", "Labh", "Preeti", "Bhaya", "Dhan", "Kasta", "Sukh", "Kalah", "Maran"))
            Txt2 = CStr(Choose(iX, "Sukh", "Kalesh", "Nirdhanta", "Vyatha", "Sukh", "Dhan Labh", "Labh", "Peeda", "Sukh", "Labh", "Vyaya", "Alabh"))
            Txt3 = CStr(Choose(iX, "Mrityu", "Bheeti", "Dridrata", "Priyapti", "Bhadra", "Dhan", "Mrityu", "Dhan", "Kalesh", "Labh", "Arth Sidhi", "Dhan"))
            Txt4 = CStr(Choose(iX, "Kasta", "Dhan", "Mitrata", "Dhan", "Labh", "Sukh", "Labh", "Vyatha", "Sukh", "Kasta", "Dravya", "Shoonya"))
        Case "Phalguna": Txt = "Meena, lengthy "
            Txt1 = CStr(Choose(iX, "Maran", "Shoonya", "Sukh", "Shoonya", "Dhan Kasta", "Labh", "Preeti", "Bhaya", "Dhan", "Kasta", "Sukh", "Kalah"))
            Txt2 = CStr(Choose(iX, "Alabh", "Sukh", "Kalesh", "Nirdhanta", "Vyatha", "Sukh", "Dhan Labh", "Labh", "Peeda", "Sukh", "Labh", "Vyaya"))
            Txt3 = CStr(Choose(iX, "Dhan", "Mrityu", "Bheeti", "Dridrata", "Priyapti", "Bhadra", "Dhan", "Mrityu", "Dhan", "Kalesh", "Labh", "Arth Sidhi"))
            Txt4 = CStr(Choose(iX, "Shoonya", "Kasta", "Dhan", "Mitrata", "Dhan", "Labh", "Sukh", "Labh", "Vyatha", "Sukh", "Kasta", "Dravya"))
    End Select
    tt ("According to Gorakh system, effect of journey tobe undertaken today " & "in East: " & Txt1 & ", in South: " & Txt2 & ", West: " & Txt3 & ", result of North direction is : " & Txt4)
    If sOptionSub <> "Max_Report" Then Exit Sub
    '----------------------------------------------------------------------
Yudha_4Yatra:
    'Yudha-Yatra
    tt (""): tt ("JOURNEY FOR WAR: (YUDH YATRA): Muhurta Ganpati, Page 192, Muhurta Chintamani, Page-459")
    iX = iFNR(iNakIncAbhijit(9) - iNakIncAbhijit(3), 28) + 1 'Moon's Nak processed for 1st cycle of loop.
    For Z = 1 To 2
        If Z = 2 Then iX = iFNR(iNakIncAbhijit(9) - iNakIncAbhijit(2), 28) + 1 'Sun's Nak processed in 2nd cycle
        If iX = 1 Then
            Txt1 = "Kartari"
        ElseIf iX = 15 Then
            Txt1 = "Grasta"
        ElseIf iX < 14 Then
            Txt1 = "Jeeva"
        Else
            Txt1 = "Mrit"
        End If
        If Z = 1 Then Txt2 = Txt1
    Next Z
    If Txt1 = "Mrit" And Txt2 = "Jeeva" Then
        tt ("As per difference of Sun/Moon with Nakshatra occupied by Rahu, (Jeeva, Mrit, Kartari, Grasta)" & "victory in war is indicated result of Chandra & Surya being: " & Txt1 & ", " & Txt2)
    ElseIf Txt2 = "Mrit" And Txt1 = "Jeeva" Then
        tt ("As per difference of Sun/Moon with Nakshatra occupied by Rahu, (Jeeva, Mrit, Kartari, Grasta)" & "defeat in war is indicated result of Chandra & Surya being: " & Txt1 & ", " & Txt2)
    ElseIf Txt1 = "Jeeva" And Txt2 = "Jeeva" Then
        tt ("As per difference of Sun/Moon with Nakshatra occupied by Rahu, (Jeeva, Mrit, Kartari, Grasta)" & "auspicious in war-journey is indicated result of Chandra & Surya being: " & Txt1 & ", " & Txt2)
    ElseIf Txt1 = "Mrit" And Txt2 = "Mrit" Then
        tt ("As per difference of Sun/Moon with Nakshatra occupied by Rahu, (Jeeva, Mrit, Kartari, Grasta)" & "sufferings in war-journey is indicated result of Chandra & Surya being: " & Txt1 & ", " & Txt2)
    Else
        tt ("As per Jeeva, Mrit, Kartari, Grastha Nakshatras of Surya and Chandra for Yudh-Yatra-Vichara, " & "no specific Yoga is occurring today.")
    End If
    '----------------------------------------------------------------------
    'AKUL KULAAKUL AND KULA NAMED NAKSHATRAS (MC,Ch-YATRA/Sh-16-17/Page-462)
    tt (""): tt ("JOURNEY FOR WAR (YUDH YATRA): Muhurta Chintamani, Page-462")
    iX = iNakIncAbhijit(3)
    iY = iTithiNum: If iY > 15 Then iY = iY - 15
    Txt = "For Yudh Yatra 'Kula', 'Kulaakula' or 'Akula' Yoga are unavailable at present."
    If (iX = 15 Or iX = 2 Or iX = 9 Or iX = 24 Or iX = 28 Or iX = 13 Or iX = 17 Or iX = 7 Or iX = 4 Or iX = 12 Or iX = 21 Or iX = 27) And (iTithiNum Mod 2 = 1) And (iVaarAnkHindu = 1 Or iVaarAnkHindu = 2 Or iVaarAnkHindu = 5 Or iVaarAnkHindu = 7) Then
        'These are Akula Nakshatras, Tithies are Akula tithies and Varas are called Akula Varas.
        Txt = "For Yudh Yatra 'Akula' Yoga forming at present, native will be victorious over enemy."
    ElseIf (iX = 19 Or iX = 25 Or iX = 6 Or iX = 22) And (iTithiNum = 2 Or iTithiNum = 6 Or iTithiNum = 10) And (iVaarAnkHindu = 4) Then
        Txt = "For Yudh Yatra 'Kulaakula' Yoga forming at present indicates defeat of the native and victory of enemy."
    ElseIf (iX = 11 Or iX = 20 Or iX = 26 Or iX = 1 Or iX = 8 Or iX = 10 Or iX = 5 Or iX = 23 Or iX = 3 Or iX = 16 Or iX = 18 Or iX = 14) And (iTithiNum = 4 Or iTithiNum = 8 Or iTithiNum = 12 Or iTithiNum = 14) And (iVaarAnkHindu = 3 Or iVaarAnkHindu = 6) Then
        Txt = "For Yudh Yatra 'Kula' Yoga forming at present denotes there will be compromise between the native and enemy."
    End If
    '----------------------------------------------------------------------
    'PARIGHA DANDA  Muhurta Ganpati/Ch-Yatra/Sh-130/Page-200,  Muhurta Chintamani/Page-477
    'This appears to be belonging to Solstices '???JS Once Jasdeep had explained.
    tt (""): tt ("JOURNEY FOR WAR (YUDH YATRA): Muhurta Ganpati/Ch-Yatra/Sh-130/Page-200,  Muhurta Chintamani/Page-477")
    iX = iNakIncAbhijit(3)
    If iX >= 3 And iX <= 9 Then
        Txt = "Native should prefer to travel in South-East direction"
    ElseIf iX >= 10 And iX <= 16 Then
        Txt = "Native should prefer to travel in South-West direction"
    ElseIf iX >= 17 And iX <= 23 Then
        Txt = "Native should prefer to travel in North-West direction"
    Else 'iX >= 24 or iX<3
        Txt = "Native should prefer to travel in North-East direction"
    End If
    tt (Txt)
    If sOptionSub <> "Max_Report" Then Exit Sub
    '----------------------------------------------------------------------
Sarva_Ank_Yoga_4Yatra:
    'Yatra: Sarva-Ank-Yoga Phal
    tt (""): tt ("JOURNEY: (SARVA-ANK-YOGA")
    tt ("(Muhurta Ganpati, Page 192, Muhurta Chintamani/Ch-11/S-24/Page-467)")
    iX = iTithiNum + iVaarAnkHindu + iNakIncAbhijit(3)
    iA = iX Mod 7
    iB = iX Mod 8
    iC = iX Mod 3
    If iA = 0 And iB <> 0 And iC <> 0 Then
        Txt = "suffering (Peeda)"
    ElseIf iA <> 0 And iB = 0 And iC <> 0 Then
        Txt = "fear (Bhaya)"
    ElseIf iA <> 0 And iB <> 0 And iC = 0 Then
        Txt = "disease (Roga)"
    Else
        Txt = "severe illness"
    End If
    tt ("As per Sarva-Anka method(Tithi+Vara+Nakshatra & /7,8,3...), journey may cause " & Txt)
    If sOptionSub <> "Max_Report" Then Exit Sub
    '----------------------------------------------------------------------
Aadal_Bhrama_Dosha_4Yatra:
    'Yatra: Aadal-Bhrama Dosha Phal, MG Page 192
    tt ("")
    tt ("(Journey: AADAL-BHRAMA DOSHA (Muhurta Ganpati/Page 192, Muhurta Chintamani/Ch-11/S-25/P-468):")
    tt ("Called 'Mahaadal Dosha' in MC")
    tt ("")
    iX = iFNR(iNakIncAbhijit(3) - iNakIncAbhijit(2), 28) + 1
    iX = iX Mod 7: If iX = 0 Then iX = 7
    If iX = 2 Or iX = 7 Then 'Aadal
        tt ("As per Aadal-Bhrama yoga, journey will prove inauspicious as 'Aadal Yog' is present")
    ElseIf iX = 3 Or iX = 6 Then 'Bharama
        tt ("As per Aadal-Bhrama yoga method, journey will prove inauspicious as 'Bharam Yog' is present")
    Else
        tt ("As per Aadal-Bhram method, no evil effect on account of this is going to happen as neither 'Aadal Yog' nor 'Bharam Yog' is present")
    End If
    '----------------------------------------------------------------------
Haiber_Yoga_4Yatra:
    'Yatra: Prashasta (Very Auspicious) Haiber Yoga, MG Page 192
    tt (""): tt ("JOURNEY (EXCELLENT 'HAIBER YOGA'- Muhurta Ganpati/Page 192):")
    tt ("Called 'Mahaadal Dosha' in Muhurta Chintamani/Ch-11/S-26/Page-468")
    iX = iFNR(iNakIncAbhijit(3) - iNakIncAbhijit(2), 28) + 1
    iX = (iX + iTithiNum + iVaarAnkHindu) Mod 9
    If iX = 7 Then tt ("As per Haibar yoga method for journey, journey will prove very much auspicious as Haibar yoga is present")
    If sOptionSub <> "Max_Report" Then Exit Sub
    '----------------------------------------------------------------------
Ghabad_4Yatra:
    'Yatra: Auspicious Ghabad Yog, MG Page 192
    tt (""): tt ("JOURNEY: (AUSPICIOUS GHABAAD YOGA (Muhurta Ganpati, Page 192):")
    iX = iFNR(iNakIncAbhijit(3) - iNakIncAbhijit(2), 28) + 1
    iX = (iX * 3 + iTithiNum) Mod 7
    If iX = 3 Then
        tt ("journey will prove very auspicious as 'Ghabaad yoga' is present")
    Else
        tt ("Ghabaad Yoga does not occur presently.")
    End If
    If sOptionSub <> "Max_Report" Then Exit Sub
    '----------------------------------------------------------------------
Nakshatrik_Pind_4Yatra:
    'Yatra vichar, Nakshtrik-Pind: Agani-Purana, Ch-126, Page-277:
    'Manusya ke aakar ko banaya. Surya jis nakshatar men ho, us-se 3 Nak Aakriti ke mastak men,
    '1 mukh men, 2 Netron men, 4 hathon aur pairon men, 5 hridya men, 5 janu men rakhen.
    'Sir wala Nak men sangram (ya karya) karne se rajya ki prapti hogi,
    'Mukh wale Nak men sukh, Netar wale Nak men sunder saubhagya, Hridya men dhan-sangrah
    'Haath men chori, Pair men mrityu.
    '3+1+2+4+5+5 these are 20 Nak counting from Sun occupied Nak. Needless to think about Abhijit i.e. 27 or 28.
    tt ("NAKSHTRIK PIND FOR JOURNEY (Agani-Purana, Ch-126, Page-277)")
    iZ = iFNR(iNakExcAbhijit(3) - iNakExcAbhijit(2), 27) + 1
    If iZ <= 20 Then
        If iNakExcAbhijit(3) > iNakExcAbhijit(2) + 15 Then 'Pairon men
            Txt1 = "he may suffer from severe illness."
        ElseIf iNakExcAbhijit(3) > iNakExcAbhijit(2) + 10 Then 'Haath
            Txt1 = "he may face theft."
        ElseIf iNakExcAbhijit(3) > iNakExcAbhijit(2) + 6 Then 'Hridya
            Txt1 = "he is destined to gain wealth."
        ElseIf iNakExcAbhijit(3) > iNakExcAbhijit(2) + 4 Then 'Netar
            Txt1 = "sheer good luck is expected."
        ElseIf iNakExcAbhijit(3) >= iNakExcAbhijit(2) + 3 Then 'Mukh
            Txt1 = "comforts are indicated."
        Else 'Mastak
            Txt1 = "he is destined to gain 'Rajya'."
        End If
    End If
    Txt = "If one initiates journey or any task in current nakshatra, "
    tt (Txt & Txt1)
    If sOptionSub <> "Max_Report" Then Exit Sub
    '---------------------------------------------------------------------
Chandra_12_Avasthas_4Yatra:
    'MC Page 215
    'Twelve avasthas of Chandra (somewhat like Dvadsamsa varga)
    tt ("TWELVE AVASTHAS OF CHANDRA FOR JOURNEY (Muhurta Chintamani/Ch-4/S-15/Page-215)")
    dX = FNFR(dPlt_C(3) / 30) * 30
    iX = FNTGR(dX Mod 12) + 1 'Cint rounds the number, so gives incorrect result here.
    Txt = CStr(Choose(iX, "Pravasa (resides away from home)", "Nasha (Destruction)", "Marana (Death)", "Jaya (Victory)", "Hasya (Laughing)", "Rati (Sex)", "Kridit (pleasures?)", "Supta (Sleeping)", "Bhukta", "Javara (Feverish)", "Kampa (Shivering)", "Sathira (Immovable)"))
    '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    tt ("At this time, Avastha of planet Chandra is : " & Txt)
    tt ("If one initiates an activity, he is destined to have result as per name of above Avastha")
    If sOptionSub <> "Max_Report" Then Exit Sub
    '---------------------------------------------------------------------
Janma_Gochar_Rashis_4Yatra:
    'Brihad Jyotish Sara/Abkahda/S26/Page-48
    'Chandra Vichar
    tt ("")
    tt ("CHANDRA VICHAR FOR JOURNEY (Brihad Jyotish Sara/Abkahda/S26/Page-48)")
    iX = iFNR(iRsi_C(3) - iRsi_B(3), 12): If iX = 0 Then iX = 12
    iX = iX Mod 12: If iX = 0 Then iX = 12  'Cint rounds the number, so gives incorrect result here.
    Txt = CStr(Choose(iX, "auspicious (Shubh)", "Mental satisfaction (Manas Tusti)", "Wealth & Property (Dhan Sampati)", "Quarrel (Kalah)", "Increase in knowledge (Gyan Vridhi)", "Gain of wealth/grains (Dhan-Dhanya vridhi)", "Respect from king (Raja se samman)", "Doubt of Death (Prana sanshaya)", "Region (Dharm labh)", "Accomplishment (Sidhi)", "Victory (Jaya)", "Loss (Haani)"))
    tt (Txt)
    If sOptionSub <> "Max_Report" Then Exit Sub
    '---------------------------------------------------------------------
Nakshatras_N_Southward_4Yatra:
    tt (""): tt ("GENERAL INAUSPICIOUS PERIOD FOR JOURNEY IN SOUTH DIRECTION:")
    If iNakIncAbhijit(3) > 21 Then
        tt ("As Chandra lies in last 7 Nakshatras, journey towards South direction is inauspicious.")
    Else
        tt ("As Chandra does not fall in last 7 Nakshatras, journey towards South direction is not inauspicious on this account.")
    End If
    tt ("Muhurta Chintamani/Ch-11/S-111/Page-456)")
    If sOptionSub <> "Max_Report" Then Exit Sub
    '=========================================================
Chandra_Vasa_4Yatra:
    'CHANDRA VASA FOR JOURNEY
    If iRsi_C(3) = 1 Or iRsi_C(3) = 5 Or iRsi_C(3) = 9 Then
        Txt = "East"
    ElseIf iRsi_C(3) = 2 Or iRsi_C(3) = 6 Or iRsi_C(3) = 10 Then
        Txt = "South"
    ElseIf iRsi_C(3) = 3 Or iRsi_C(3) = 7 Or iRsi_C(3) = 11 Then
        Txt = "West"
    ElseIf iRsi_C(3) = 4 Or iRsi_C(3) = 8 Or iRsi_C(3) = 12 Then
        Txt = "North"
    End If
    tt ("")
    tt ("CHANDRA VASA FOR JOURNEY:")
    tt ("Currently, Chandra is residing in " & Txt & " direction. It should not be in backside or in left side for destined direction.")
    tt ("Chandra's Vasa in front side gives profits, right hand side comforts and property, backside death and left side may cause loss of wealth.")
    tt ("(Muhurta Ganpati/Yatra Prakarn/S105-106/Page-196)")
    'Muhurta Ganpati/Yatra Prakarn/S107-111/Page-197
    tt ("")
    tt ("'Some Acharyas opine that Chandra resides in East,South,West,North again East,South,West,North in a Rashi.")
    tt ("In dire necessity 'Shooksama Chandra Vasa' may be considered.")
    'if 17 out of 135 then out of 30 = 3.777777778
    '17 135 30  3.777777778 3.777777778
    '15 135 30  3.333333333 7.111111111
    '21 135 30  4.666666667 11.77777778
    '16 135 30  3.555555556 15.33333333
    '17 135 30  3.777777778 19.11111111
    '14 135 30  3.111111111 22.22222222
    '20 135 30  4.444444444 26.66666667
    '15 135 30  3.333333333 30
    '135       30 'Total
    Txt = ""
    dX = dPlt_B(3)
    If dX > 26.66666667 Then
        Txt = "East"
    ElseIf dX > 22.22222222 Then
        Txt = "South"
    ElseIf dX > 19.11111111 Then
        Txt = "West"
    ElseIf dX > 15.33333333 Then
        Txt = "North"
    ElseIf dX > 11.77777778 Then
        Txt = "East"
    ElseIf dX > 7.111111111 Then
        Txt = "South"
    ElseIf dX > 3.777777778 Then
        Txt = "West"
    Else
        Txt = "North"
    End If
    tt ("Currently, Sooksama Chandra Vasa is in " & Txt)
    tt ("Muhurta Ganpati/Yatra Prakarn/S107-111/Page-197)")
    If sOptionSub <> "Max_Report" Then Exit Sub
    '---------------------------------------------------------------------
Yaama_Ardh_Aatmak_Rahu_4Yatra:
    'Yaama-Ardh-Aatmak Rahu (M.Ganpati/Page 198)
    dX = dDinmaan / 8 'Duration of Ardh-Prahra during day
    dY = (24 - dDinmaan) / 8 'Duration of Ardh-Prahra during night
    tt ("")
    tt ("DIVASE/RATRI-ARDH-PRAHRA-AATMAK RAHU VASA")
    tt ("Muhurta Ganpati/Yatra Prakaran/S122-128/Page-199)")
    tt ("Ibid Rahu's Vasa in back side and right hand side is auspicious, frontside and left side should be abandoned.")
    tt ("Also called Yaama-Ardh-Aatmak Rahu as Yaam is synonym of Prahra. So, " & "Commencing from Sunrise Time, Day/Night time is divided in 8 parts as under showing direction of this Rahu:-")
    tt ("")
    For Z = 1 To 16
        If Z <= 8 Then
            dZ = dSunRiseTime + (dX * (Z))
            Txt = CStr(Choose(Z, "East", "North-East", "South", "North-East", "West", "Agney", "North", "South-West"))
            If Z = 8 Then dZ = dSunSetTime
            tt (Ql("In " & Txt, iLM) & ": Up to " & Kla(FNDM(dZ)))
        Else
            dW = dSunSetTime + (dY * (Z - 8))
            Txt = CStr(Choose(Z - 8, "West", "Agney", "North", "South-West", "East", "North-East", "South", "North-East"))
            If dW >= 24 Then dW = dW - 24
            If Z = 16 Then dW = dSunRiseTime
            tt (Ql("In " & Txt, iLM) & ": Up to " & Kla(FNDM(dW)))
        End If
    Next Z
    If sOptionSub <> "Max_Report" Then Exit Sub
    '---------------------------------------------------------------------
Muhurta_Aatmak_Rahu_4Yatra:
    'Muhurta-Aatmak Rahu (M.Ganpati/Page 199)
    tt ("")
    tt ("MUHURTA-AATMAK RAHU (Muhurta Ganpati/Yatra Prakaran/S125-127/Page-199)")
    tt ("Ibid Rahu's Vasa in back side and right hand side is auspicious, frontside and left side should be abandoned.")
    tt ("Commencing from Sunrise Time, Day/Night time is divided in 16 parts " & "(2 Ghaties on an average) as under showing direction of this kind of Rahu:-")
    For Z = 1 To 16
        If Z <= 8 Then
            dZ = dSunRiseTime + (dX * (Z))
            Txt = CStr(Choose(Z, "North-East", "South", "North-East", "East", "South-West", "North", "South-East", "West"))
            If Z = 8 Then dZ = dSunSetTime
            tt (Ql("In " & Txt, iLM) & ": Up to " & Kla(FNDM(dZ)))
        Else
            dW = dSunSetTime + (dY * (Z - 8))
            Txt = CStr(Choose(Z - 8, "North-East", "South", "North-East", "East", "South-West", "North", "South-East", "West"))
            If dW >= 24 Then dW = dW - 24
            If Z = 16 Then dW = dSunRiseTime
            tt (Ql("In " & Txt, iLM) & ": Up to " & Kla(FNDM(dW)))
        End If
    Next Z
    If sOptionSub <> "Max_Report" Then Exit Sub
    '---------------------------------------------------------------------
Chandra_Ghaat_Dosha_4Yatra:
    tt ("")
    tt ("YOUR JANMA-RASHI IS " & CStr(Choose(iRsi_B(3), "Mesha", "Vrisha", "Mithuna", "Karka", "Simha", "Kanya", "Tula", "Vrischika", "Dhanu", "Makara", "Kumbha", "Meena")) & ". For this Rashi, certain objects are unfavourable which are called 'Ghaat'. Journey etc. are prohibited. The same are as under:-")
    tt ("")
    'Chandra Ghaat Dosha
    tt (""): tt ("CHANDRA GHAAT DOSHA (Muhurta Chintamani/Ch-11/S-27/Page-469)")
    iY = CInt(Choose(iRsi_B(3), 1, 5, 9, 2, 6, 10, 3, 7, 4, 8, 11, 12))
    If FNTGR(FNQ(dPlt_C(3))) + 1 = iY Then tt ("Currently there is Chandra Ghaat Dosha, avoid journey etc. ") Else tt ("Currently there is no Chandra Ghaat Dosha for journey.")
    tt ("This is different from Ghaat Chandra for Birth Rashi.")
    If sOptionSub <> "Max_Report" Then Exit Sub
    '---------------------------------------------------------------------
Nakshatra_Charna_Ghaat_4Yatra:
    'Nakshatra Ghaat Charan Dosha
    tt (""): tt ("NAKSHATRA CHARAN GHAAT")
    tt ("(Muhurta Chintamani/Ch-11/S-29/Page-470, Muhurta Ganpati/Yatra Prakarn/S96)")
    Txt = ""
    dX = dPlt_B(3)
    If dX > 26.667 And dX < 30 Then '1.Kritika-1
        Txt = "(being Kritika-1st Qtr.))"
    ElseIf dX > 176.667 And dX < 180 Then '2.Chitra-2
        Txt = "(being Chitra-2nd Qtr.)"
    ElseIf dX > 313.337 And dX < 316.667 Then '3.Shatbhisha-3
        Txt = "(being Shatbhisha-3rd Qtr.)"
    ElseIf dX > 126.667 And dX < 130 Then '4.Magha-3
        Txt = "(being Magha-3rd Qtr.)"
    ElseIf dX > 293.337 And dX < 296.667 Then '5.Dhanistha-1
        Txt = "(being Dhanistha-1st Qtr.)"
    ElseIf dX > 73.337 And dX < 76.667 Then '6.Ardra-3
        Txt = "(being Ardra-3rd Qtr.)"
    ElseIf dX > 243.337 And dX < 246.667 Then '7.Moola-2
        Txt = "(being Moola-2nd Qtr.)"
    ElseIf dX > 50 And dX < 53.337 Then '8.Rohini-4
        Txt = "(being Rohini-4th Qtr.)"
    ElseIf dX > 326.667 And dX < 330 Then '9.P.Bhad-3
        Txt = "(being P.Bhad-3rd Qtr.)"
    ElseIf dX > 130 And dX < 133.337 Then '10.Magha-4
        Txt = "(being Magha-4th Qtr.)"
    ElseIf dX > 250 And dX < 253.337 Then '11.Moola-4
        Txt = "(being Moola-4th Qtr.)"
    ElseIf dX > 330 And dX < 333.337 Then '12.P.Bhad-4
        Txt = "(being P.Bhad-4th Qtr.)"
    End If
    If Txt = "" Then
        tt ("Currently there is no Nakshatra Ghaat Charan Dosha.")
        tt ("This is different from Ghaat Nakshatras for Birth Rashi.")
    Else
        tt ("Currently there is Nakshatra Ghaat Charan Dosha, avoid journey etc. " & Txt)
        tt ("This is different from Ghaat Nakshatras for for Janma-Rashi.")
    End If
    If sOptionSub <> "Max_Report" Then Exit Sub
    '---------------------------------------------------------------------
Ghaat_Varadi_4Yatra:
    tt (""): tt ("GHAAT MASA, TITHI, VARA, NAKSHATRA, YOGA, KARNA - CHECK FOR JOURNEY:")
    tt ("(Muhurta Chintamani/Ch-11/S-27/Page-469, Muhurta Ganpati/Yatra Prakarn/S82-104/Page-195)")
    'Ghaat Masa
    Txt = CStr(Choose(iRsi_B(3), "Kartika", "Margsirsa", "Pausa", "Magha", "Phalguna", "Chaitra", "Vaisakha", "Jyestha", "Asadha", "Shravana", "Bhadrapada", "Ashwina")) 'Hrisikesh Panchang/Page35
    If sChanderMonthName = Txt Then tt ("Current Chandra Masa is Ghaat for Janma-Rashi, avoid journey etc. ") Else tt ("Current Chandra Masa is not Ghaat for Janma-Rashi.")
    'Ghaat Tithi
    Txt = CStr(Choose(iRsi_B(3), "01,06,11", "05,10,15", "02,07,12", "02,07,12", "03,08,13", "05,10,15", "04,09,14", "01,06,11", "03,08,13", "04,09,14", "03,08,13", "05,10,15"))
    For Z = 1 To 7 Step 3
        'sData = Txt.Split(","): iY = CInt(sData(Z - 1))
        iY = CInt(Mid(Txt, Z, 2))
        If iTithiNum = iY Then tt ("Current Tithi is Ghaat for Janma-Rashi, avoid journey etc. ")
    Next Z
    tt ("In dire necessity, abandon initial 6 Ghaties of the Tithi and do required activity. (Muhurta Chintamani/Ch-11/S-30/Page 470)")
    'Ghaat Vara
    iY = CInt(Choose(iRsi_B(3), 1, 7, 2, 4, 7, 7, 5, 6, 6, 3, 5, 6))
    If iVaarAnkHindu = iY Then tt ("Current Vara is Ghaat Vara for Janma-Rashi, avoid journey etc. ") Else tt ("Current Vara is not Ghaat for Janma-Rashi.")
    tt ("(Muhurta Chintamani/Ch-11/S-31/Page 470)")
    'Ghaat Nakshatra
    iY = CInt(Choose(iRsi_B(3), 10, 13, 15, 17, 19, 22, 24, 27, 2, 4, 6, 9))
    If iNakNum = iY Then tt ("Current Nakshatra is Ghaat for Janma-Rashi, avoid journey etc. ") Else tt ("Current Nakshatra is not Ghaat for Janma-Rashi.")
    tt ("(Muhurta Chintamani/Ch-11/S-32/Page 471)")
    'Ghaat Yoga
    iY = CInt(Choose(iRsi_B(3), 1, 24, 19, 13, 8, 24, 24, 17, 15, 27, 10, 15))
    If iYogNum = iY Then tt ("Current Yoga is Ghaat for Janma-Rashi, avoid journey etc.") Else tt ("Current Yoga is not Ghaat for Janma-Rashi.")
    'Ghaat Karna
    Txt = CStr(Choose(iRsi_B(3), "BAVA", "SAKUNI", "KAULVA", "NAAG", "BAVA", "KAULAV", "TAITILA", "GARA", "TAITILA", "SAKUNI", "KINSTUGHAN", "CHATUSPAD"))
    If sKrnNam = Txt Then tt ("Current Karna is Ghat for Janma-Rashi, avoid journey etc. ") Else tt ("Current Karna is not Ghaat for Janma-Rashi.")
    'sGhatLgn has been displayed in 12 Lagna-Timings separately.
    'Ghaat Surya
    iY = CInt(Choose(iRsi_B(3), 4, 8, 12, 7, 9, 1, 6, 10, 7, 11, 2, 3)) 'Muhurta Ganpati/Yatra Prakrana/S97/Page-194
    If FNTGR(FNQ(dPlt_C(4))) + 1 = iY Then tt ("Current Surya is Ghaat for Janma-Rashi, avoid journey etc. ") Else tt ("Current Surya is not Ghaat for Janma-Rashi.")
    'Ghaat Chandra
    tt ("")
    If sGender = "Male" Then
        iY = CInt(Choose(iRsi_B(3), 1, 5, 9, 2, 6, 10, 3, 7, 4, 8, 11, 12)) 'Muhurta Ganpati/Yatra Prakrana/S97/Page-194
        If FNTGR(FNQ(dPlt_C(3))) + 1 = iY Then tt ("Current Chandra is Ghaat for Janma-Rashi, avoid journey etc. ") Else tt ("Currently Chandra is not Ghaat for Janma-Rashi.")
    Else
        iY = CInt(Choose(iRsi_B(3), 1, 8, 7, 9, 4, 3, 6, 2, 10, 11, 5, 12)) 'Hrisikesh Panchang/P35
        If FNTGR(FNQ(dPlt_C(3))) + 1 = iY Then tt ("Current Chandra is Ghaat for Janma-Rashi, avoid journey etc. ") Else tt ("Currently Chandra is not Ghaat for Janma-Rashi")
    End If
    'Ghaat Mangla
    iY = CInt(Choose(iRsi_B(3), 5, 9, 1, 6, 10, 2, 7, 1, 8, 12, 3, 4)) 'Muhurta Ganpati/Yatra Prakrana/S97/Page-194
    If FNTGR(FNQ(dPlt_C(4))) + 1 = iY Then tt ("Current Mangla is Ghaat for Janma-Rashi, avoid journey etc. ") Else tt ("Currently Mangla is not Ghaat for Janma-Rashi.")
    'Ghaat Budh
    iY = CInt(Choose(iRsi_B(3), 2, 6, 10, 3, 7, 11, 4, 8, 5, 9, 12, 1)) 'Muhurta Ganpati/Yatra Prakrana/S97/Page-194
    If FNTGR(FNQ(dPlt_C(5))) + 1 = iY Then tt ("Current Budha is Ghaat for Janma-Rashi, avoid journey etc. ") Else tt ("Currently Budha is not Ghaat for Janma-Rashi")
    'Ghaat Guru
    iY = CInt(Choose(iRsi_B(3), 6, 10, 2, 7, 11, 3, 8, 12, 9, 1, 4, 5)) 'Muhurta Ganpati/Yatra Prakrana/S97/Page-194
    If FNTGR(FNQ(dPlt_C(6))) + 1 = iY Then tt ("Current Guru is Ghaat for Janma-Rashi, avoid6 journey etc. ") Else tt ("Currently Guru is not Ghaat for Janma-Rashi")
    'Ghaat Shukar
    iY = CInt(Choose(iRsi_B(3), 7, 10, 3, 8, 12, 4, 9, 1, 10, 2, 5, 6)) 'Muhurta Ganpati/Yatra Prakrana/S97/Page-194
    If FNTGR(FNQ(dPlt_C(7))) + 1 = iY Then tt ("Current Shukra is Ghaat for Janma-Rashi, avoid journey etc. ") Else tt ("Currently Shukra is not Ghaat for Janma-Rashi")
    'Ghaat Sani
    iY = CInt(Choose(iRsi_B(3), 3, 7, 11, 4, 8, 12, 5, 9, 6, 10, 1, 2)) 'Muhurta Ganpati/Yatra Prakrana/S97/Page-194
    If FNTGR(FNQ(dPlt_C(8))) + 1 = iY Then tt ("Current Shani is Ghaat for Janma-Rashi, avoid journey etc. ") Else tt ("Currently Shani is not Ghaat for Janma-Rashi")
    'Ghaat Rahu
    iY = CInt(Choose(iRsi_B(3), 8, 7, 6, 4, 5, 10, 12, 1, 2, 9, 11, 3)) 'Hrisikesh Panchang/P35
    If FNTGR(FNQ(dPlt_C(8))) + 1 = iY Then tt ("Current Rahu is Ghaat for Janma-Rashi, avoid journey etc. ") Else tt ("Currently Rahu is not Ghaat for Janma-Rashi")
    'Ghaat Ketu
    iY = CInt(Choose(iRsi_B(3), 8, 7, 10, 1, 11, 5, 6, 4, 2, 3, 12, 9)) 'Hrisikesh Panchang/P35
    If FNTGR(FNQ(dPlt_C(8))) + 1 = iY Then tt ("Currently Ketu is Ghaat for Janma-Rashi, avoid journey etc. ") Else tt ("Currently Ketu is not Ghaat for Janma-Rashi")
    'Ghaat Grah 'Hrisikesh Panchang/P35
    Txt = CStr(Choose(iRsi_B(3), "Mangla", "Shukra", "Budha", "Chandra", "Surya", "Budha", "Shukra", "Mangla", "Guru", "Shani", "Shani", "Guru")) 'Muhurta Ganpati/Yatra Prakrana/S97/Page-194
    If FNTGR(FNQ(dPlt_C(8))) + 1 = iY Then tt ("Current " & Txt & " is Ghaat Graha for Janma-Rashi, avoid its use in Muhurta.")
    'Ghaat Prahra
    Txt1 = ""
    iX = CStr(Choose(iRsi_B(3), 1, 4, 3, 1, 1, 1, 4, 1, 1, 4, 3, 4))
    dX = dDinmaan / 4 'Duration of 4 Prahras during day
    dY = (24 - dDinmaan) / 4 'Duration of 4 Prahras during night
    tt ("Beginning of Prahras: " & Kla(FNDM(dSunRiseTime)) & " Hours.")
    For Z = 1 To 8
        If Z = iX Then Txt1 = "- Ghaat Prahra, avoid journey"
        If Z <= 4 Then
            dZ = dSunRiseTime + (dX * (Z))
            Txt = CStr(Choose(Z, "1st Prahra", "2nd Prahra", "3rd Prahra", "4th Prahra"))
            If Z = 4 Then dZ = dSunSetTime
            tt (Ql("In " & Txt, iLM) & ": Up to " & Kla(FNDM(dZ)) & Txt1)
        Else
            dW = dSunSetTime + (dY * (Z - 4))
            Txt = CStr(Choose(Z - 4, "5th Prahra", "6th Prahra", "7th Prahra", "8th Prahra"))
            If dW >= 24 Then dW = dW - 24
            If Z = 8 Then dW = dSunRiseTime
            tt (Ql("In " & Txt, iLM) & ": Up to " & Kla(FNDM(dW)) & Txt1)
        End If
        Txt1 = ""
    Next Z
    If sOptionSub <> "Max_Report" Then Exit Sub
    '=========================================================
Gaja_Chakra_4Yatra:
    tt (""): tt ("GAJA-CHAKRA:")
    tt ("Mana Sagar's 'Maan Saagari'/Ch-4/Sh3-6/Page-302)")
    'Draw a sketch of elephant. Starting from Ashwini, locate first 2 Nakshatras in trunk (Sund) - 1 in each Nastril (Ash-Bhr)'
    '2-eyes, 2-ears, 2-forehead, 2 each on four feet, 2-tail, 4-back, 4-stomach (Last will be Revati).
    'Count from Nakshatra located in 1st Nastril up to Nak. occupied by Shani. Or see sketch for easy Phala without counting.
    'In 'Gaj-Chakra', placement of Nakshatra occupied by Shani denotes is "
    'There are 2 groups in 9 Body-Parts. Positive or Negative as given hereunder. Mukh, Netar, ear,tail, stomach are GOOD.
    iX = iNakIncAbhijit(8)
    If iX >= 25 Then
        Txt = "in stomach, victory will be conferred."
    ElseIf iX >= 21 Then
        Txt = "in back, defeat from enemy and death even."
    ElseIf iX >= 19 Then
        Txt = "in Tail, defeat from enemy and death even."
    ElseIf iX >= 11 Then
        Txt = "in feet, defeat from enemy and death even."
    ElseIf iX >= 9 Then
        Txt = "in forehead, victory will be conferred."
    ElseIf iX >= 7 Then
        Txt = "in ears, defeat from enemy and death even."
    ElseIf iX >= 5 Then
        Txt = "in eyes, victory will be conferred."
    ElseIf iX >= 3 Then
        Txt = "in nastrils, defeat from enemy and death even."
    ElseIf iX < 3 Then
        Txt = "in mouth, victory will be conferred."
    End If
    ''Abhishek' is Rajya-Abhishek. 'Patt-Banch' perhaps baju-band etc of warriors ???MR
    tt ("In 'Gaj-Chakra', placement of Nakshatra occupied by Shani denotes that it is located " & Txt)
    tt ("'Journey for war, Patt-Bandh' and 'Abhishek' will also give above results, if undertaken during current time-span.")
    tt ("")
    If sOptionSub <> "Max_Report" Then Exit Sub
    '---------------------------------------------------------------------
Ashva_Chakra_4Yatra:
    tt (""): tt ("ASHVA-CHAKRA:")
    tt ("Maansagar's 'Maan Saagari'/Ch-4/Sh1-2/Page-302)")
    'Draw a sketch of HORSE. Starting from Ashwini, locate 1st 2 Nakshatras in 'Sund - 1 in each Nastril (Ash-Bhr)'
    '2-eyes, 2-ears, 2-forehead, 2-on 4 feet, 2-tail, 4-back, 4-stomach (Last will be Revati).
    'Count from Nakshatra located in 1st Nastril up to Nak. occupied by Shani. Or see sketch for easy Phala without counting.
    'In 'Gaj-Chakra', placement of Nakshatra occupied by Shani denotes is "
    'There are 2 groups in 8 Body-Parts. Positive or Negative as given hereunder. Mukh, Netar, ear, forehead are GOOD. Pet,Pair,Prist,Puchh-BAD
    iX = iNakIncAbhijit(8)
    If iX >= 25 Then
        Txt = "in stomach, result will be defeat from enemy, loss and BHRAM."
    ElseIf iX >= 20 Then
        Txt = "in back, result will be defeat from enemy, loss and BHRAM."
    ElseIf iX >= 11 Then
        Txt = "in feet, result will be defeat from enemy, loss and BHRAM."
    ElseIf iX >= 9 Then
        Txt = "in tail, result will be defeat from enemy, loss and BHRAM."
    ElseIf iX >= 7 Then
        Txt = "in forehead, result will be destruction of enemy's army and enemy will be under control."
    ElseIf iX >= 5 Then
        Txt = "in ears, result will be destruction of enemy's army and enemy will be under control."
    ElseIf iX >= 3 Then
        Txt = "in eyes, result will be destruction of enemy's army and enemy will be under control."
    ElseIf iX < 3 Then
        Txt = "in mouth, result will be destruction of enemy's army and enemy will be under control."
    End If
    tt ("In 'Ashva-Chakra', placement of Nakshatra occupied by Shani denotes that it is located " & Txt)
    tt ("")
    If sOptionSub <> "Max_Report" Then Exit Sub
    '---------------------------------------------------------------------
Surya_Kaalanal_Chakra_4Yatra:
    tt (""): tt ("SURYA KAALANAL CHAKRA:")
    tt ("Tobe considered in Disease, Quarrel, War, Journey etc.")
    tt ("('Maan Saagari'/Ch-4/Page-307)")
    'tt("This section of Computer-Program deals with Today's Panchang, hence Birth-objects are not processed here.")
    'tt("So, Prashan-Kaalik Chandra Nakshatra has been taken for check of Vedha.")
    'Draw a linear sketch for 28 Nakshatras. There are three Trishulas placed vertically which make places for 9 Nakshatras on tops.
    'On bottom side there are places 3 Nak. Draw horizontally three lines, giving place for 6 Nak. 2 diagonal lines for 6 Nak.
    'For remaining 2 Nak, make one arc (Shring, horn) covering the three Trishulas.
    'Place the Surya's Nakshatra in Central pointer of Central Trishula. Now check where does the Chandra's Birth Nakshatra falls.
    'If it falls at the bottoms of 3 Trishulas, result is Chinta, Vedh and Bandhan respectively.
    'If falls at 9 pointers of 3 Trishulas, result is Praajaya and death
    'At pointers of arc, result will be Roga
    'At all other places result will be victory, gain of wealth and fulfilment of wishes.
    '2nd Process
    'All the 9 planets are checked for Vedha to Janma-Nakshatra.
    Txt = ""
    iX = FNR(iNakIncAbhijit_B(3) - iNakIncAbhijit(2), 28) + 1
    If iX <= 5 And iX >= 25 Then
        Txt = "defeat and death even."
    ElseIf iX = 4 Or iX = 1 Or iX = 26 Then
        Txt = "obstruction in required event."
    ElseIf iX = 3 Or iX = 28 Or iX = 25 Then
        Txt = "confinement (Bandhan)."
    ElseIf iX = 6 Or iX = 24 Then '2 Horns
        Txt = "disease."
    ElseIf iX = 14 Then
        Txt = "worry."
    ElseIf iX = 15 Then
        Txt = "obstruction in required event."
    ElseIf iX = 16 Then
        Txt = "confinement (Bandhan)."
    Else
        Txt = "victory, gain of wealth, fulfilment of wishes."
    End If
    '---
    If Txt = "" Then
        tt ("In 'Surya-Kaalanal Chakra', placement of Janama-Nakshatra with reference to Surya's current Nakshatra denotes " & "that there is no Vedha. So, journey or any other event may be initiated.")
    Else
        tt ("In 'Surya-Kaalanal Chakra', placement of Janama-Nakshatra with reference to Surya's current Nakshatra denotes " & Txt)
        tt ("So, journey or any other event may not be initiated.")
    End If
    tt ("")
    iX = 0
    Txt = ""
    For Z = 2 To 10
        iY = iNakIncAbhijit(Z)
        If Z <> 3 Then
            Select Case iNakIncAbhijit_B(3) 'Case number stand for Birth Nakshatra. iY is Nak of each planet in Gochar.
                Case 1: If iY = 20 Then Txt = Txt & " " & sPltNam(Z): iX = iX + 1
                Case 2: If iY = 20 Then Txt = Txt & " " & sPltNam(Z): iX = iX + 1
                Case 3: If iY = 20 Then Txt = Txt & " " & sPltNam(Z): iX = iX + 1
                Case 20: If (iY <= 3) Then Txt = Txt & " " & sPltNam(Z): iX = iX + 1
                Case 4: If iY = 19 Then Txt = Txt & " " & sPltNam(Z): iX = iX + 1
                Case 5: If iY = 19 Then Txt = Txt & " " & sPltNam(Z): iX = iX + 1
                Case 6: If iY = 19 Then Txt = Txt & " " & sPltNam(Z): iX = iX + 1
                Case 19: If iY >= 4 And iY <= 6 Then Txt = Txt & " " & sPltNam(Z): iX = iX + 1
                Case 7: If iY = 18 Then Txt = Txt & " " & sPltNam(Z): iX = iX + 1
                Case 8: If iY = 18 Then Txt = Txt & " " & sPltNam(Z): iX = iX + 1
                Case 9: If iY = 18 Then Txt = Txt & " " & sPltNam(Z): iX = iX + 1
                Case 18: If iY >= 7 And iY <= 9 Then Txt = Txt & " " & sPltNam(Z): iX = iX + 1
                Case 10: If iY = 28 Then Txt = Txt & " " & sPltNam(Z): iX = iX + 1
                Case 28: If iY = 10 Then Txt = Txt & " " & sPltNam(Z): iX = iX + 1
                Case 11: If iY = 22 Then Txt = Txt & " " & sPltNam(Z): iX = iX + 1
                Case 22: If iY = 11 Then Txt = Txt & " " & sPltNam(Z): iX = iX + 1
                Case 12: If iY = 21 Then Txt = Txt & " " & sPltNam(Z): iX = iX + 1
                Case 21: If iY = 12 Then Txt = Txt & " " & sPltNam(Z): iX = iX + 1
                Case 13: If iY = 25 Then Txt = Txt & " " & sPltNam(Z): iX = iX + 1
                Case 25: If iY = 13 Then Txt = Txt & " " & sPltNam(Z): iX = iX + 1
                Case 14: If iY = 24 Then Txt = Txt & " " & sPltNam(Z): iX = iX + 1
                Case 24: If iY = 14 Then Txt = Txt & " " & sPltNam(Z): iX = iX + 1
                Case 15: If iY = 23 Then Txt = Txt & " " & sPltNam(Z): iX = iX + 1
                Case 23: If iY = 15 Then Txt = Txt & " " & sPltNam(Z): iX = iX + 1
                Case 16: If iY = 27 Then Txt = Txt & " " & sPltNam(Z): iX = iX + 1
                Case 27: If iY = 16 Then Txt = Txt & " " & sPltNam(Z): iX = iX + 1
                Case 17: If iY = 26 Then Txt = Txt & " " & sPltNam(Z): iX = iX + 1
                Case 26: If iY = 17 Then Txt = Txt & " " & sPltNam(Z): iX = iX + 1
            End Select
        End If
    Next Z
    If iX = 0 Then
        tt ("There is no Vedha to given Birth-Nakshatra in Surya-Kaalanal Chakra.")
    Else
        tt ("Vedha to given Birth-Nakshatra in Surya-Kaalanal Chakra is of planet " & Txt)
    End If
    If sOptionSub <> "Max_Report" Then Exit Sub
    '---------------------------------------------------------------------
Chandra_Kaalanal_Chakra_4Yatra:
    tt ("")
    tt ("CHANDRA KAALANAL CHAKRA:")
    tt ("'Maan Saagari'/Ch-4/Page-307")
    Txt = ""
    iX = FNR(iNakIncAbhijit_B(3) - iNakIncAbhijit(3), 28) + 1
    If iX = 4 Or iX = 5 Or iX = 11 Or iX = 12 Or iX = 18 Or iX = 19 Or iX = 25 Or iX = 26 Then
        Txt = "favourable result - victory, profits, long-lived, development of public"
    ElseIf iX = 1 Or iX = 2 Or iX = 28 Then
        Txt = "defeat in war, even death."
    ElseIf iX = 7 Or iX = 8 Or iX = 9 Or iX = 14 Or iX = 15 Or iX = 16 Or iX = 21 Or iX = 22 Or iX = 23 Then
        Txt = "unfavourable result."
    Else
        Txt = "medium result (mixed effect)."
    End If
    '---
    If Txt = "unfavourable result." Or Txt = "defeat in war, even death." Then
        tt ("In 'Chandra-Kaalanal Chakra', placement of Janama-Nakshatra with reference to Chandra's current Nakshatra denotes " & Txt)
        tt ("So, journey or any other event may not be initiated.")
    Else
        tt ("In 'Surya-Kaalanal Chakra', placement of Janama-Nakshatra with reference to Surya's current Nakshatra denotes " & "that there is no favourable or unfavourable combination. " & "So, journey or any other event may be initiated keeping in view other Muhurta-factors.")
    End If
    If sOptionSub <> "Max_Report" Then Exit Sub
    '---------------------------------------------------------------------
Laalatik_Yoga:
    'Laalatik Yoga, Muhurta Chintamani/Ch-11/S-51/Page-494, Muhurta Ganpati/Yatriprakarna/Sh-157/Page-204)
    Txt = ""
    tt ("")
    tt ("LAALATIK YOGA for journey")
    tt ("")
    tt ("Surya is prohibited in 1st Bhava for journey towards East, Chandra=5/6 for North-East, " & "Mangla=10th for South, Budha=4th for North, Guru=2/3 for North-East, " & "Shukra in 11th & 12th Bhava for Agani, Shani=7th for West and Rahu=8/9 for South-West.")
    tt ("Writer conveys that Disha-Lord should not be in front side for performing journey " & "(to say avoid front Disha-Lord. 'Lalaat' means forehead meaning that Disha " & "lord should not strike traveller's forehead)")
    tt ("(Muhurta Chintamani/Ch-11/S-51/Page-494, Muhurta Ganpati/Yatriprakarna/Sh-157/Page-204")
    tt ("")
    Txt = "Journey prohibited towards below given direction " & Chr(13)
    If iHsOfPlt(2) = 1 Then Txt = Txt & "East - As Surya is in Lagna Bhava." & Chr(13)
    If iHsOfPlt(3) = 5 Or iHsOfPlt(3) = 6 Then Txt = Txt & "NW - As Chandra is in (5th/6th Bhava) -" & CStr(iHsOfPlt(3)) & Chr(13)
    If iHsOfPlt(4) = 10 Then Txt = Txt & "South - As Mangla is in 10th Bhava." & Chr(13)
    If iHsOfPlt(5) = 4 Then Txt = Txt & "North - As Budha is in 4th Bhava." & Chr(13)
    If iHsOfPlt(6) = 2 Or iHsOfPlt(6) = 3 Then Txt = Txt & "NE - As Guru is in (2nd/3rd Bhava) -" & CStr(iHsOfPlt(6)) & Chr(13)
    If iHsOfPlt(7) = 11 Or iHsOfPlt(7) = 12 Then Txt = Txt & "SE - As Shukra is in (11th/12th Bhava), " & CStr(iHsOfPlt(7)) & Chr(13)
    If iHsOfPlt(8) = 7 Then Txt = Txt & "West - As Shani is in 7th Bhava." & Chr(13)
    If iHsOfPlt(9) = 8 Or iHsOfPlt(9) = 9 Then Txt = Txt & "SW - As Rahu is in (8th/9th Bhava) -" & CStr(iHsOfPlt(9)) & Chr(13)
    '-------
    If Txt = "" Then
        tt ("Laalatik yoga for journey is not operational by dint of any planet.")
    Else
        tt (Txt)
    End If
    If sOptionSub <> "Max_Report" Then Exit Sub
    '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
Yoga_Adhiyoga_YogaAdhiyoga:
    'Yatra yogas named 1.'Yoga', 2.'Adhi-Yoga' and 3.'Yoga-Adhi-Yoga',
    'Muhurta Chintamani/Ch-11/S-76/Page-514
    Txt = "": Txt1 = "": Txt2 = ""
    tt ("")
    tt ("Yatra Muhurta named 'YOGA'")
    tt ("")
    tt ("If Budha, Guru or Shukra is occupying Kendra or Trikona Bhava, " & "Yatra Muhurta named 'Yoga' forms which is auspicious for journey.")
    tt ("If any two planets out of Budha, Guru and Shukra, are occupying Kendra or Trikona Bhava, " & "'Adhi-Yoga' forms which is very auspicious for journey.")
    tt ("If all the three planets i.e. Budha, Guru and Shukra, are occupying Kendra or Trikona Bhava, " & "'Yoga-Adhi-Yoga' forms which is very-very auspicious for journey.")
    tt ("(Muhurta Chintamani/Ch-11/S-76/Page-514")
    tt ("")
    'Txt = "Journey prohibited towards below given direction " & Chr(13)
    If iHsOfPlt(5) = 1 Or iHsOfPlt(5) = 4 Or iHsOfPlt(5) = 7 Or iHsOfPlt(5) = 10 Or iHsOfPlt(5) = 5 Or iHsOfPlt(5) = 9 Then Txt = "Yes"
    If iHsOfPlt(6) = 1 Or iHsOfPlt(6) = 4 Or iHsOfPlt(6) = 7 Or iHsOfPlt(6) = 10 Or iHsOfPlt(6) = 5 Or iHsOfPlt(6) = 9 Then Txt1 = "Yes"
    If iHsOfPlt(7) = 1 Or iHsOfPlt(7) = 4 Or iHsOfPlt(7) = 7 Or iHsOfPlt(7) = 10 Or iHsOfPlt(7) = 5 Or iHsOfPlt(7) = 9 Then Txt2 = "Yes"
    If Txt2 = "Yes" And Txt1 = "Yes" And Txt = "Yes" Then
        tt ("Very very auspicious combination named 'Yoga-Adhi-Yoga' for underking journey " & "is taking place as Budha, Guru and Shukra all the three planets are located in Kendra or Trikona Bhavas.")
    ElseIf (Txt = "Yes" And Txt1 = "Yes") Or (Txt = "Yes" And Txt2 = "Yes") Or (Txt1 = "Yes" And Txt2 = "Yes") Then
        tt ("Very auspicious combination named 'Adhi-Yoga' for underking journey " & "is taking place as two planets out of Budha, Guru and Shukra are located in Kendra or Trikona Bhavas.")
    ElseIf Txt = "Yes" Or Txt1 = "Yes" Or Txt2 = "Yes" Then
        tt ("Auspicious combination named 'Yoga' for underking journey " & "is taking place as any one planet out of Budha, Guru and Shukra is located in Kendra or Trikona Bhavas.")
    Else
        tt ("No planet, out of Budha, Guru or Shukra is located either in Kendra Bhava or Trikona Bhava. " & "So, none of the ibid journey yogas is taking place at required time.")
    End If
    If sOptionSub <> "Max_Report" Then Exit Sub
    '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
Vakri_Graha_wise_Ashubh_Vara_4Yatra:
    tt ("PROHIBITED VARA ON ACCOUNT OF VAKRI GRAHA - (Muhurta Ganpati/Yatra Prakran/S133/Page-201)")
    iX = 0
    For Z = 2 To 8
        If (iHsOfPlt(Z) = 1 Or iHsOfPlt(Z) = 4 Or iHsOfPlt(Z) = 7 Or iHsOfPlt(Z) = 10) And iVM_C(Z) = 1 And iVaarAnkHindu = Z - 1 Then
            Txt = CStr(Choose(Z, "Surya", "Chandra", "Mangla", "Budha", "Guru", "Shukra", "Shani"))
            tt ("As planet " & Txt & " is Vakri, Today's Hindu Vara is inauspicious for undertaking journey.")
        Else
            iX = iX + 1
        End If
    Next Z
    If iX = 0 Then tt ("As no planet is Vakri, Today's Hindu Vara is not inauspicious for journey on this account.")
    '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    'YamDanshtra Chakra, MS/Page309 meaning 'Jaw of Yamadev' 'I could not understand, not clear.
    '---------------------------------------------------------------------
    'Sarpa-Aakar Rahu Chakra, Aganipurana/Ch-126/Page-277 'Confusing, Could not grasp.
    '---------------------------------------------------------------------
    tt ("")
    tt ("1) SARVATO-BHADRA CHAKRA, Maansagari/Page-309, Phaldeepika/Ch-26/S-48/Page-652")
    tt ("2) TRI-NADI CHAKRA: (Maansagari/Page309, also called Phaneeshwara Chakra - Aganipurana/Ch-136/Page-295, Naradpurana/Ch-56/Sh-509")
    tt ("3) KUMBHA CHAKRA: (Aganipurana/Ch-126/Page-277") 'I could not understand, not clear.
    tt ("Name of native is pre-requisite in these Chakras. " & "Name Rashi etc. are not taken in the purview of this Software.")
    '---------------------------------------------------------------------
Before_End:
    MuhForm().RichTextBox1.Text = Tx
End Sub
Private Sub Muhurta_Lagna_and_Kundli_Vichar(ByVal sOptionSub As String)
    Dim dData(13) As String
    Dim sData(13) As String
    Dim iInitMuh As Integer
    For iInitMuh = 0 To 13
        dData(iInitMuh) = "0"
        sData(iInitMuh) = ""
    Next
    'LAGNA VICHAR (Rashi Vichar)
    'Input: Birth time as well as Current Lagna, R(12), dplt_B(10), dplt_C(10), iHsOfPlt(12)
    Select Case sOptionSub
        Case "Lagnaz_Last_Navamsha"
            GoTo Lagnaz_Last_Navamsha
        Case "Badhir_Kanadi_Rashi_Shudhi"
            GoTo Badhir_Kanadi_Rashi_Shudhi
        Case "Dvadasa_Rashi_Shudhi"
            GoTo Dvadasa_Rashi_Shudhi
        Case "Electional_Kundli_Shudhi"
            GoTo Electional_Kundli_Shudhi
        Case "Lagna_and_Chandra_Kartari_Dosha"
            GoTo Lagna_and_Chandra_Kartari_Dosha
        Case "Chandra_in_Lagna_Kundli_Shudhi"
            GoTo Chandra_in_Lagna_Kundli_Shudhi
        Case "Chandra_in_6_8_12_House"
            GoTo Chandra_in_6_8_12_House
        Case "Chandra_Joining_Krura_Graha"
            GoTo Chandra_Joining_Krura_Graha
        Case "Krura_Graha_in_Lagna"
            GoTo Krura_Graha_in_Lagna
    End Select
Lagnaz_Last_Navamsha:  'Lagna_Gata_Antim_Navamsha
    tt ("")
    tt ("LAGNA's LAST NAVAMSHA:")
    'tt("Each Lagna has nine navamshas. Last navamsha is inauspicious for any Muhurta provided it is not Vargottama.")
    If dPlt_C(1) > 26.66666667 Then '>26.40
        tt ("Last navamsha of current lagna is going on, so current time-slot (each navamsha of about 15 minutes) is inauspicious for any Muhurta.")
    Else
        tt ("Current Navamsha of lagna is not the last navamsha, so current time-slot is not inauspicious for any Muhurta on this account.")
    End If
    'If sOptionSub <> "Max_Report" Then Exit Sub
    '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
Badhir_Kanadi_Rashi_Shudhi:
    tt ("")
    tt ("BADHIR-KANA-ANDHA etc RASHI SHUDHI:")
    tt ("Some Rashies are Shunya during some months. Badhir, Kana, Andha etc. during certain period spans of a Aho-ratra")
    tt ("If Muhurta is to be elected during daytime avoid Kumbha lagna as it is Pangu (handicapped), avoid Tula & " & "Vrischika as these are Badhira (deaf), avoid Mesha, Vrisha & Simha as these are Andh (blind) during daytime.")
    tt ("If Muhurta is searched during night time avoid Meena as it is handicapped, avoid Dhanu & " & "Makara as these are deaf, avoid Mithuna, Karka & Kanya as these are blind during night time.")
    tt ("If Muhurta is required during Sandhi-Kala (twilight) avoid Makara, Kumbha & Meena lagnas as these are Kubja (hunch-backed).")
    tt ("Again, there is cancellation for Shoonya, Pangu, Badhir, Andh, Kubja. These are applicable for Malva and Gauda areas of India. (Muhurta Ganpati/Page-166)")
    tt ("")
    tt ("Muhurta lagna should not be 8th or 12th from one's Janma-lagna rather should be 3rd, 6th, 10th or 11th from Janma Lagna.")
    '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    'Badhir, Kana, Andha etc.
    dX = dSunRiseTime - (dRatriMaan / 10) 'Pratah-Sandhya
    dY = dSunSetTime + (dRatriMaan / 10) 'Sayam-Sandhya
    If (dMuhurtaTime > dX And dMuhurtaTime < dSunRiseTime) Or (dMuhurtaTime > dSunSetTime And dMuhurtaTime < dY) Then
        'Sandhya time
        sData2(10) = "Kubja (hunch-backed)": sData2(11) = "Kubja (hunch-backed)": sData2(12) = "Kubja (hunch-backed)"
    ElseIf dMuhurtaTime > dSunRiseTime And dMuhurtaTime < dSunSetTime Then
        'Day time
        sData2(11) = "Pangu (handicapped)"
        sData2(7) = "Badhira (deaf)": sData2(8) = "Badhira (deaf)"
        sData2(1) = "Andha (blind)": sData2(5) = "Andha (blind)": sData2(2) = "Andha (blind)"
    Else
        'Night time
        sData2(12) = "Pangu (handicapped)"
        sData2(9) = "Badhira (deaf)": sData2(10) = "Badhira (deaf)"
        sData2(3) = "Andha (blind)": sData2(4) = "Andha (blind)": sData2(6) = "Andha (blind)"
    End If
    '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    'dData / sData declared at procedure start so a GoTo cannot skip them.
    For Z = 1 To 13 '???BK. Even now giving error
        sData(Z) = ""
        dData(Z) = 0
    Next Z
    For Z = 1 To 12
        'Degrees of beginning Points of 12 Lagnas
        dY = CDbl(Choose(Z, 0, 30, 60, 90, 120, 150, 180, 210, 240, 270, 300, 330))
        sData(Z) = CStr(Choose(Z, "Mesha", "Vrisha", "Mithuna", "Karka", "Simha", "Kanya", "Tula", "Vrischika", "Dhanu", "Makara", "Kumbha", "Meena"))
        'Dig-Dwara Lagna, Muhurta Chintamani/Ch-11/Sh47/Page-491. Fiery=East, Earthy=South, Airy=West, Watery=North
        sData1(Z) = CStr(Choose(Z, "East", "South ()", "West", "North", "East", "South", "West", "North", "East", "South", "West", "North"))
        'Call to function for Lagna-rise-time
        dData(Z) = LgnRiseTime(dtMuhurtaDate, dLong, dLatt, dY, dTimeZone) '0=Lgn_Deg As Double
    Next Z
    dData(13) = dData(1) + 4 / 60
    'If sOptionSub <> "Max_Report" Then Exit Sub
    '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
Dvadasa_Rashi_Shudhi:
    Txt = ""
    tt (Replicate("-", iLnl))
    tt ("")
    tt ("TODAY'S TIME-DURATION OF TWELVE LAGNA AT REQUIRED PLACE")
    tt ("Kumbha, Meena Lagnas are abandoned for journey. Though Navamshas " & "are also prohibited but tiny periods practically are not of much importance. ")
    tt ("Muhurta Lagna should not be 8th from Janma-Lagna for all events, including journey.")
    tt ("It should either be itself Janma-Lagna or 2nd Rashi from Surya-Occupied-Rashi.")
    tt ("Dig-Dwara Lagnas are favourable for performing journey in directions given below each Lagna.")
    tt ("(Muhurta Chintamani/Ch-11/S-47/Page-491")
    tt ("")
    '-------
    Select Case sChanderMonthName
        'Maas Shoonya Lagna. '(Muhurta Chintamani/P23/S15)
        Case "Chaitra": iZ = 11
        Case "Vaisakha": iZ = 12
        Case "Jyestha": iZ = 2
        Case "Asadha": iZ = 3
        Case "Shravana": iZ = 1
        Case "Bhadrapada": iZ = 6
        Case "Ashwina": iZ = 8
        Case "Kartika": iZ = 7
        Case "Margsirsa": iZ = 9
        Case "Pausa": iZ = 4
        Case "Magha": iZ = 10
        Case "Phalguna": iZ = 5
    End Select
    '-------
    iY = iFNR(iRsi_B(1) + 7, 12): If iY = 0 Then iY = 12  '8th Lagna from Janma Lagna
    iW = iFNR(iRsi_B(1) + 11, 12): If iY = 0 Then iY = 12  '12th lagna from Janma Lagna
    '-------
    '@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@
    For Z = 1 To 12
        'In Kumbha Lagna, journey is wasteful
        If Z = 11 Then Txt = Txt & "Journey shows wastage of wealth."
        'In Meena Lagna, it proves lengthy
        If Z = 12 Then Txt = Txt & "Journey will prove very lengthy."
        '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
        'iZ, iY, iW are calculated before this Loop.
        If Z = iZ Then Txt = Txt & "Maas Shoonya Lagna (MC/P23/S15)."
        If Z = iY Then Txt = Txt & "8th from Janma Lagna - Avoid."
        If Z = iW Then Txt = Txt & "12th from Janma Lagna-Avoid."
        'Dagdha Lagna in selected Tithies
        If Z = iDagdhLgn1T Or Z = iDagdhLgn2T Then Txt = Txt & "Dagdha Lagna-Avoid (applicable for Madhya Desh)."
        '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
        If Z = 1 Or Z = 2 Then Txt = Txt & "Pristhodya Lagna-Avoid." '???MR
        'Ghaat Lagnas from Janma Rashi. Index of Loop Z is compared with Ghaat Rashi (as per Janma-Rashi).
        If Z = CInt(Choose(FNTGR(FNQ(dPlt_B(3))) + 1, 1, 2, 4, 10, 12, 6, 7, 8, 9, 11, 3, 5)) Then
            Txt = Txt & "Ghaat Lagna-Avoid (Muhurta Chintamani/11/33/471)."
        End If
        '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
        tt (Ql(sData(Z), iLM - 3) & ": " & RAK(FNDM(dData(Z))) & " to " & RAK(FNDM(dData(Z + 1))) & ":" & Txt)
        tt (Space(iLM - 3) & "Favourable for " & sData1(Z) & ". (Opposite direction Ashubha).")
        If sData2(Z) <> "" Then tt (Space(iLM - 3) & "Avoid this " & sData2(Z) & " Lagna.")
        tt ("")
        Txt = ""
    Next Z
    '@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@
    'If sOptionSub <> "Max_Report" Then Exit Sub
    '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
Lagna_and_Chandra_Kartari_Dosha:
    'Lagna and Chandra KARTARI DOSHA
    tt (""): tt ("KARTARI DOSHA")
    Dim X As Integer
    For Y = 1 To 2
        If Y = 1 Then X = iRsi_C(1) Else X = iRsi_C(3) '1=Lagna, 2=Chandra
        iX = 0: iY = 0
        For Z = 2 To 10
            If Z = 2 Or Z = 4 Or Z = 8 Then
                If iFNR(iRsi_C(Z) - X, 12) + 1 = 1 Then iX = 1
                If iFNR(iRsi_C(Z) - X, 12) + 1 = 12 Then iY = 1
                'If Planet in 2nd is Vakri and planet in 12th is Margi then MahaKartari forms.
                If iFNR(iRsi_C(Z) - X, 12) + 1 = 1 And iVM_C(Z) = 1 Then iW = 1
                If iFNR(iRsi_C(Z) - X, 12) + 1 = 12 And iVM_C(Z) = 0 Then iZ = 1
            End If
        Next Z
        If Y = 1 Then Txt1 = " to Lagna" Else Txt1 = " to Chandra" '1=Lagna Title, 2=Chandra Title
        If iX = 1 And iY = 1 Then
            Txt = "Currently, there is Kartari Dosha" & Txt1
        Else
            Txt = "Currently, there is no Kartari Dosha" & Txt1
        End If
        tt (Txt)
        If iW = 1 And iZ = 1 Then
            Txt = "Currently, there is Maha-Kartari Dosha" & Txt1
        Else
            Txt = "Currently, there is no Maha-Kartari Dosha" & Txt1
        End If
        tt (Txt)
    Next Y
    'If sOptionSub <> "Max_Report" Then Exit Sub
    '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
Chandra_in_Lagna_Kundli_Shudhi:
    'Chandra in Lagna: makes Muhurta Lagna invalid provided it is not strong.
    'Chandra weak from Krishna-13 to Shukla-1. And strong in Mesh,Vrish,Karka,Simha,Mithuna,Kanya. (Muhurta-Gajanan/Page-11)
    If iHsOfPlt(3) = 1 Then
        If (iRsi_C(3) = 1 Or iRsi_C(3) = 2 Or iRsi_C(3) = 4 Or iRsi_C(3) = 5 Or iRsi_C(3) = 3 Or iRsi_C(3) = 6) And (iTithiNum >= 13 And iTithiNum <= 16) Then
            tt ("Chandra is placed in house No. " & CStr(iHsOfPlt(3)) & " but it is strong, so this Muhurta Lagna is auspicious.")
        Else
            tt ("Chandra is placed in house No. " & CStr(iHsOfPlt(3)) & " and is not strong, so this Muhurta Lagna is invalid.")
        End If
    Else
        tt ("Chandra is not placed either in Lagna, this Muhurta Lagna is auspicious on this account.")
    End If
    'If sOptionSub <> "Max_Report" Then Exit Sub
    '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
Chandra_in_6_8_12_House:
    'Chandra in 6th or 8th house from Lagna is Ashubha.
    If iHsOfPlt(3) = 6 Or iHsOfPlt(3) = 8 Then
        tt ("Chandra is placed in house No. " & CStr(iHsOfPlt(3)) & " so this Muhurta Lagna is inauspicious.")
    Else
        tt ("Chandra is not placed either in 6th or 8th house, therefore, this Muhurta Lagna is not inauspicious on this account.")
    End If
    'If sOptionSub <> "Max_Report" Then Exit Sub
    '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
Chandra_Joining_Krura_Graha:
    'Chandra joining Krura Grahas (Surya, Mangla and Shani). Muhurta Gajajan/Page-13
    If iRsi_C(3) = iRsi_C(2) Or iRsi_C(3) = iRsi_C(4) Or iRsi_C(3) = iRsi_C(8) Then
        tt ("Chandra is joining Papa-Graha (forming SAGRAH DOSHA), so this Muhurta Lagna is inauspicious.")
    Else
        tt ("Chandra is not joining Papa-Graha (not forming SAGRAH DOSHA), so this Muhurta Lagna is not inauspicious on this account.")
    End If
    'If sOptionSub <> "Max_Report" Then Exit Sub
    '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
Krura_Graha_in_Lagna:
    'Krura Graha(s) in Lagna (Surya, Mangla and Shani). Muhurta Gajajan/Page-13
    If iRsi_C(1) = iRsi_C(2) Or iRsi_C(1) = iRsi_C(4) Or iRsi_C(1) = iRsi_C(8) Then
        tt ("Papa-Graha is placed in Lagna, so this Muhurta Lagna is inauspicious.")
    Else
        tt ("No Papa-Graha is placed in Lagna, so this Muhurta Lagna is not inauspicious on this account.")
    End If
    'If sOptionSub <> "Max_Report" Then Exit Sub
    '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    'There are 10 directions -
    '1.North (Uttar) 2. North-West (Vaayu) 3.West (Pashchim) 4.South-West (Nairit) 5.South (Dakshin)
    '6.South-East (Agani) 7.East (Poorva) 8.North-East (Eeshan) 9. Upside(Aakash), 10.Downside(Pataal)
    'Normally, these are called 8 directions (leaving up and down). 4 are Dishas and 4 are Vi-dishas (sub-directions).
    'Lords are: Uttar=Budha, North-East=Chandra, Paschim=Shani, Nairit=Rahu, Dakshin=Mangal, Agani=Shukar, Poorva=Surya, Eeshan=Guru
    tt ("KUNDLI VICHAR (Muhurta Time Kundli):")
    tt ("There are 10 directions -")
    tt ("1.North (Uttar) 2. North-West (Vaayu) 3.West (Pashchim) 4.South-West (Nairit) 5.South (Dakshin)")
    tt ("6.South-East (Agani) 7.East (Poorva) 8.North-East (Eeshan) 9. Upside(Aakash), 10.Downside(Pataal)")
    tt ("Normally, these are called 8 directions (leaving up and down). 4 are Dishas and 4 are Vi-dishas (sub-directions).")
    tt ("Lords are: North=Budha, North-East=Chandra, Paschim=Shani, South-West=Rahu, South=Mangal, Agani=Shukar, East=Surya, North-East=Guru")
    Txt = ""
    'Lords are: North=Budha, North-East=Chandra, Paschim=Shani, Nairit=Rahu, Dakshin=Mangal, Agani=Shukar, East=Surya, North-East=Guru
    For Z = 2 To 9
        If iHsOfPlt(Z) = 1 Or iHsOfPlt(Z) = 4 Or iHsOfPlt(Z) = 7 Or iHsOfPlt(Z) = 10 Then
            Txt = CStr(Choose(Z, "", "East", "North-East", "South", "North", "North-East", "Agani", "Paschim", "South-West")) '???MR
            tt ("Journey of " & Txt & " is Shubha as lord of this direction is in Kendra-Bhava from Muhurta-Lagna.")
        End If
    Next Z
    If Txt <> "" Then
        tt ("Times of 12 Lagnas have been given above, find in which Lagna does this Prashna-Time fall. That will be full duration of Time for Muhurta.")
        tt ("(Muhurta Chintamani/Ch-11/S-50/Page-492") ' Differs: Muhurta Ganpati/Yatriprakarna/Sh-157/Page-204)")
    End If
    'If sOptionSub <> "Max_Report" Then Exit Sub
    '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
Electional_Kundli_Shudhi:
    'KUNDLI VICHAR (Muhurta Time Kundli):
    'Krura Graha in Lagna: makes Muhurta Lagna. Muhurta-Gajanan/Page-11
    If iHsOfPlt(2) = 1 Or iHsOfPlt(4) = 1 Or iHsOfPlt(8) = 1 Then
        tt ("Lagna is occupied by Papa Graha, so this Muhurta Lagna is auspicious.")
    Else
        tt ("Lagna is not occupied by Papa Graha, so this Muhurta Lagna is not inauspicious on this account.")
    End If
    'If sOptionSub <> "Max_Report" Then Exit Sub
    '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
Before_End:
    MuhForm().RichTextBox1.Text = Tx
End Sub
Private Sub Suksam5Ang(ByVal sOptionSub As String)
    'INPUTS: dLong, dLatt, dTimeZone.
    'All other inputs have been created by use of Now.date & Functions.
    '1.dSunNrn, 2.dMonSyn, 3.dGati(2), 4.dGati(3) - these 4 are INPUTs,
    'i.e. Sun Sayan, Moon Sayan. Daily motions of Sun & Moon
    Dim iTit As Integer
    Dim sVarNam As String = "", sNak As String = "", sYog As String = "", sKrn As String = ""
    Dim dSpanEachObj As Double
    sVarNam = "": sNak = "": sYog = ""
    '=================================================================
    tt (Replicate("-", iLnl))
    tt ("MINUTE PANCHANGA (SOOKSAMA PANCHANGA)")
    tt ("")
    tt ("As an astrologer knows that word 'Panchanga' is a composite-word composed of 'Pancha+Angas' " & "meaning 'Five Parts of Time'. Among these -")
    tt ("")
    tt ("1.  'Tithi' is visibility of Full Moon, part of moon or no Moon in the sky.")
    tt ("    It is visible  and  notable  even  to a common man at night. Its mighty")
    tt ("    effect moves the water of oceans on tides & falls.)")
    tt ("")
    tt ("2.  'Vara' is the period between two successive sunrises.Each Vara inherits")
    tt ("    the effect of a specific planet and is so named.")
    tt ("")
    tt ("3.  'Nakshatra' is another unit of time. Location of Moon in the sky,in its")
    tt ("    apparent path round the earth, is measured by the group of stars adjacent to it,")
    tt ("    at that time.  Thus, the time is measured by location of Moon.")
    tt ("    The word 'Nakshatra' means star. These are like milestones on the road.")
    tt ("")
    tt ("4.  'Yoga' is reverse of Tithi as Tithi forms by  subtracting planet Moon's")
    tt ("    longitude from that of Sun but Yoga forms by adding Moon's longitude to")
    tt ("    Sun's longitude")
    tt ("")
    tt ("5.  'Karna' is measured as half of a Tithi. Therefore, it has not been calculated below.")
    tt ("")
    tt ("Above five parts of time are used in two ways. Firstly, as unit of time and")
    tt ("secondly to search a favourable time span (called auspicious Muhurta) for the commencement of a required job " & "when all these 5 (Tithi, Vara, Nakshatra, Yoga & Karna) are favourable for that particular task. " & "If there is no favourable Muhurta to go for 'Interview' or to perform an indispensable task when required; " & "one can perform such activities in 'Sooksama Panchang'. Each Vara has 24 varas in it, every Nakshatra has 30 Nakshatras in it, " & "Tithi and Karna also have all tithies contained in them. " & "In this way, all types of jobs can be performed on any day using SOOKSAMA Panchang.")
    tt ("")
    tt ("Reference: Muhurta Chintamani/Shubhashubh/S-56/Page-69, Narada Purana/Page 328-329")
    Txt = ""
    Select Case sOptionSub
        Case "Vara"
            GoTo Sooksam_Vara
        Case "Tithi" 'Inclusive Karna
            GoTo Sooksam_Tithi
        Case "Nakshatra"
            GoTo Sooksam_Nakshatra
        Case "Yoga"
            GoTo Sooksam_Yoga
    End Select
Sooksam_Vara:
    'VAAR
    tt (Replicate("-", iLnl))
    tt ("SOOKSAMA VARA:")
    tt ("(Brihad-Jyotish-Saar/Vara-Prakrana/Page-31, Jatak-Parijaat/Ch-9/Sh-127/P-688)")
    tt ("")
    tt ("There are 24 minor weekdays in a normal Weekday i.e. in Current Vara - " & sVaarHindu & " extending from " & sSunRiseTime & " to next day's sunrise viz " & Kla(FNDM(dSunRiseTimeNxt)))
    tt ("")
    tt ("Its synonyms are are Kaal-Hora, Hora-Muhurta, Kaal-Hora-Muhurtas, 'Kshana Vara'.")
    tt ("In dire necessity, one can initiate any indispensable job, even in inauspicious time, " & "in this Hora-Muhurta. Sooksama Vara overpowers characteristics of normal Varas. Their usage is as under:-")
    tt ("")
    tt ("SURYA's Hora  : Beneficial for submitting Tender, applying for Govt. jobs, handling/taking over charge in official capacity and all Govt. related jobs etc.")
    tt ("")
    tt ("CHANDRA's Hora: Favourable for all activities of homely and soft nature.")
    tt ("")
    tt ("MANGLA's Hora : Useful for all legal pursuits, war/fight/quarrel/RTI/Police/Military related matters, making complaints, sale/purchase of plots- real estate, lending money etc.")
    tt ("")
    tt ("BUDHA's Hora  : Good for all matters related with education, publication, writing, reading, speech, intelligence, travel - excursions, commerce & accumulation  of wealth")
    tt ("")
    tt ("GURU's Hora   : Favours marriage related activities, to see elders, storage of any kind especially accumulation of wealth")
    tt ("")
    tt ("SHUKRA's Hora : Auspicious for any process of Ornaments, gems, precious metals, fine clothes, luxury items, auspicious activities, voyages or long journeys - residing away from home.")
    tt ("")
    tt ("SHANI's Hora  : Very much desirable Muhurta in laying foundation of buildings or machinery, iron/metal or substances of heavy weight, oily/blackish related or conspiracy related activities.")
    tt ("")
    tt (Space(13) & "WATCH TIME (in running hours i.e. 0-24 Hours)")
    dZ = dSunRiseTime
    iX = iVaarAnkHindu - 5
    '1/24th part of day is Hora
    dSpanEachObj = (24 + dSunRiseTimeNxt - dSunRiseTime) / 24
    '@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@
    For Z = 1 To 24
        iX = iFNR(iX + 5, 7): If iX = 0 Then iX = 7
        sVarNam = CStr(Choose(iX, "SURYA", "CHANDRA", "MANGLA", "BUDHA", "GURU", "SHUKRA", "SHANI"))
        dY = dSunRiseTime + dSpanEachObj * Z
        If dY > 24 Then dY = dY - 24
        tt (Ql((CStr(Z) & " " & sVarNam), iLM) & " : " & Qr(Kla(FNDM(dZ)), iSp) & " to " & Qr(Kla(FNDM(dY)), iSp))
        dZ = dY
    Next Z
    '@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@
    ''If sOptionSub <> "Max_Report" Then Exit Sub
    '=================================================================
Sooksam_Nakshatra:
    'NAKSHATRA
    tt (Replicate("-", iLnl))
    tt ("SOOKSAMA NAKSHATRA (also called 'KSHANA NAKSHATRA'")
    tt ("")
    tt ("Reference: Narada Purana/Page 328-329, Muhurta Chintamani/Shubhashubh/S-56/Page-69, Brihad Jyotish Sara/Vara/Page-39")
    tt ("")
    tt ("30 minor Nakshatras occur in a fixed series in a normal Weekday i.e. in Current Vara - " & sVaarHindu & ", extending from " & sSunRiseTime & " to " & Kla(FNDM(dSunRiseTimeNxt)))
    tt ("")
    tt (Space(13) & "WATCH TIME (in running hours i.e. 0-24 Hours)")
    'Difference between 2 Nakshatras (i.e. Current Sunrisetime & next sunrise Nakshatra)
    'is divided into 30 equal parts instead of 27 Nakshatars.
    'Usi-usi Nakshatar se prarambh karke 27 nakshatar NAHIN lene balke
    'neeche likhe sathir kram se hi 30 nakshatar lene hain.
    dZ = dSunRiseTime '1st Sooksham Nakshatra begins from Sun Rise Time
    'There is fixed series of 30 Sooksama Nakshatras
    '1/30th part of day is Nakshatra
    dSpanEachObj = (24 + dSunRiseTimeNxt - dSunRiseTime) / 30
    '@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@
    For Z = 1 To 30
        sNakNam = CStr(Choose(Z, "ARDRA", "ASHLESHA", "ANURADHA", "MAGHA", "DHANISTHA", "P.SHADA", "U.SHADA", "ABHIJIT", "ROHINI", "JYESTHA", "VISAKHA", "MOOLA", "SHATBHISHA", "U.PHALGUNI", "P.PHALGUNI", "ARDRA", "P.BHADRAPAD", "U.BHADRAPAD", "REVATI", "ASHWINI", "BHARANI", "KRITIKA", "ROHINI", "MRIGSHIRA", "PUNARVASU", "PUSHYA", "SHARAWAN", "HASTA", "CHITRA", "SWATI"))
        dY = dSunRiseTime + dSpanEachObj * Z
        If dY > 24 Then dY = dY - 24
        tt (Ql((CStr(Z) & " " & sNakNam), iLM + 3) & " : " & Qr(Kla(FNDM(dZ)), iSp) & " to " & Qr(Kla(FNDM(dY)), iSp))
        dZ = dY
    Next Z
    '@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@
    ''If sOptionSub <> "Max_Report" Then Exit Sub
    '=================================================================
Sooksam_Yoga:
    tt (Replicate("-", iLnl))
    tt ("SOOKSAMA YOGA (also called 'KSHANA YOGA'")
    tt ("")
    tt ("Reference: Narada Purana/Page 328-329, Muhurta Chintamani/Shubhashubh/S-56/Page-69, Brihad Jyotish Sara/Vara P./S18/P40")
    tt ("")
    tt ("27 minor Yogas occur in a normal Yoga i.e. in Current Yoga named - " & sYogNam & ", extending from " & sYogFromToTm)
    tt ("Calculation has been extended and displayed around sunrise of succeeding day.")
    tt ("")
    tt (Space(13) & "WATCH TIME (in running hours i.e. 0-24 Hours)")
    dZ = dY 'Beginning of 1st Sooksham Yoga is Real beginning of current Yoga
    iYogNum = iYogNum - 1 '....+Z is processed in Loop
    'This 1/27th part will be added in starting time of Yoga and incremented upto Yoga that ends at Next Sunrise.
    dY = FNDG(Mid(sYogFromToTm, InStr(sYogFromToTm, " "), 6))
    dZ = FNDG(Mid(sYogFromToTm, InStr(25, sYogFromToTm, " "), 6))
    dX = dZ - dY: If dX < 20 Then dX = dX + 24
    dSpanEachObj = dX / 27
    '@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@
    For Z = 1 To 54
        iX = iFNR(iYogNum + Z, 27): If iX = 0 Then iX = 27
        sYogNam = CStr(Choose(iX, "VISKAMBHA", "PREETI", "AYUSMAN", "SAUBHAGYA", "SHOBHANA", "ATIGANDA", "SUKARMA", "DHRITI", "SHOOLA", "GANDA", "VRIDHI", "DHRUVA", "VYAGHATA", "HARSHANA", "VAJRA", "SIDDHI", "VYATIPAT", "VARIYAN", "PARIGHA", "SHIVA", "SIDDHA", "SADHYA", "SHUBHA", "SHUKLA", "BRAHMA", "INDRA", "VAIDHRITI"))
        dX = dY + dSpanEachObj * Z
        tt (Ql((CStr(Z) & " " & sYogNam), iLM + 3) & " : " & Qr(Kla(FNDM(dZ)), iSp) & " to " & Qr(Kla(FNDM(dX)), iSp))
        dZ = dX
        If Z > 27 And (dX > dSunRiseTime + 24) Then Exit For
    Next
    '@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@
    ''If sOptionSub <> "Max_Report" Then Exit Sub
    '=================================================================
Sooksam_Tithi:
    tt (Replicate("-", iLnl))
    tt ("SOOKSAMA TITHI (also called 'KSHANA TITHI')")
    tt ("")
    tt ("Reference: Narada Purana/Page 328-329, Muhurta Chintamani/Shubhashubh/S-56/Page-69, Brihad Jyotish Sara/Vara P./S18/P40")
    tt ("")
    tt ("")
    tt ("15 minor Yogas occur in a normal Tithi i.e. in Current Tithi named - " & sTithiNam & ", extending from " & sTitFromToTm)
    tt ("Calculation has been extended and displayed upto sunrise of succeeding day.")
    tt ("")
    tt (Space(13) & "WATCH TIME (in running hours i.e. 0-24 Hours)")
    'Time span of Tithi is divided by 15
    'This 1/15th part will be added in starting time of Tithi and incremented upto Tithi that ends at Next Sunrise.
    dY = FNDG(Mid(sTitFromToTm, InStr(sTitFromToTm, " "), 6))
    dZ = FNDG(Mid(sTitFromToTm, InStr(25, sTitFromToTm, " "), 6))
    dX = dZ - dY: If dSpanEachObj < 20 Then dX = dX + 24
    dSpanEachObj = dX / 15
    '@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@
    For Z = 1 To 32 'Normally required 30, taken 32 to cover upto next sunrise.
        iTit = iFNR(iTithiNum + Z - 1, 30)
        If iTit = 0 Then iTit = 30
        sTithiNam = CStr(Choose(iTit, "PRATIPADA", "DVITIYA", "TRITIYA", "CHATURTHI", "PANCHAMI", "SASTHI", "SAPTAMI", "ASTAMI", "NAVAMI", "DASAMI", "EKADASI", "DVADASI", "TRAYODASI", "CHATURDASI", "POORNIMA", "PRATIPADA", "DVITIYA", "TRITIYA", "CHATURTHI", "PANCHAMI", "SASTHI", "SAPTAMI", "ASTAMI", "NAVAMI", "DASAMI", "EKADASI", "DVADASI", "TRAYODASI", "CHATURDASI", "AMAVASYA"))
        '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
        sKrn = CStr(Choose(iTit, "KINSTUGHNA-BAVA", "BALAVA-KAULAVA", "TAITILA-GARAJA", "VANIJA-VISHTI", "BAVA-BALAVA", "KAULAVA-TAITILA", "GARAJA-VANIJA", "VISHTI-BAVA", "BALAVA-KAULAVA", "TAITILA-GARAJA", "VANIJA-VISHTI", "BAVA-BALAVA", "KAULAVA-TAITILA", "GARAJA-VANIJA", "VISHTI-BAVA", "BALAVA-KAULAVA", "TAITILA-GARAJA", "VANIJA-VISHTI", "BAVA-BALAVA", "KAULAVA-TAITILA", "GARAJA-VANIJA", "VISHTI-BAVA", "BALAVA-KAULAVA", "TAITILA-GARAJA", "VANIJA-VISHTI", "BAVA-BALAVA", "KAULAVA-TAITILA", "GARAJA-VANIJA", "VISHTI-SHAKUNI", "CHATUSPADA-NAAGA"))
        '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
        dX = dY + dSpanEachObj * Z
        tt (Ql((CStr(Z) & " " & sTithiNam), iLM + 3) & " : " & Qr(Kla(FNDM(dZ)), iSp) & " to " & Qr(Kla(FNDM(dX)), iSp) & ": " & sKrn)
        dZ = dX
        If Z > 15 And (dX > dSunRiseTime + 24) Then Exit For 'to cover upto next sunrise.
    Next
    '@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@
    ''If sOptionSub <> "Max_Report" Then Exit Sub
    '=================================================================
Before_End:
    'MuhForm().RichTextBox1.Text = Tx
End Sub
'Notables
'1.After Amavasya when on Dvitiya Chandra appears in the sky, its arc (formation like 'C')is towards north or south. One of its pointer is upwards in the sky. This phenomenon is called 'Shring-Unnati' (development of horn) (Nardpurana/Page-241)
'Poorva=East
'Aagneya=South-East
'Dakshina=South
'Nairitya=South-West
'Pashchima=West
'Vayavya (Vaayu)=North-West
'Uttra=North
'Eeshan=North-East
'Aakash = Oordhav, Upside
'Paatal = Adhah, Below side
Public Function Muhurat_Dosha_Shukra_Sanmukh(ByVal dt2Check As Date) As String
    'Data tobe updated in each year from Annual Panchang i.e. 'Martand Panchang'
    'Dates should minimum be from 1st Jan to 31st Dec in each year.
    If dt2Check >= #4/21/2013# Then
        Txt = "West direction"
    ElseIf dt2Check >= #11/6/2012# Then
        Txt = "East direction"
    End If
    Muhurat_Dosha_Shukra_Sanmukh = Txt
End Function
Function LgnRiseTime(ByVal dt2Check As Date, ByVal Longi As Double, ByVal Latti As Double, ByVal Lgn_Deg As Double, ByVal dTimeZone As Double) As Double
    Dim yr3 As Integer, mon3 As Integer, day3 As Integer
    Dim mn_jd As Double
    yr3 = year(dt2Check)
    mon3 = month(dt2Check)
    day3 = DateAndTime.Day(dt2Check)
    mn_jd = MyJD(yr3, mon3, day3, 18, 30, 0) - 1
    LgnRiseTime = LgnIshtKala(mn_jd, Longi, Latti, Lgn_Deg, dTimeZone)
End Function
Function MyJD(ByVal year2 As Integer, ByVal mon2 As Integer, ByVal day2 As Integer, ByVal hr2 As Integer, ByVal mt2 As Integer, ByVal sec2 As Double) As Double
    MyJD = 36525.5 + day2000(year2, mon2, day2, hr2, mt2, sec2)
End Function
Function LgnIshtKala(ByVal xjd As Double, ByVal Longi As Double, ByVal latit As Double, ByVal Lag_deg As Double, ByVal dTimeZone As Double) As Double
    Dim dU As Double, d_AY As Double, d_BY As Double, d_OA As Double, sT As Double, ST1 As Double
    dU = xjd
    'diff of two JDs is 36525.5 days
    dY = Lag_deg + ayanansh(dU - 36525.5)
    d_AY = DegArctan(0.9174 * DegTan(dY)) + dY - DegArctan(DegTan(dY))
    d_BY = DegArcsin(DegTan((latit)) * DegSin(d_AY) * 0.4338)
    d_OA = d_AY - d_BY - 90
    ST1 = 16.6981583332 + 15# * ((dU - Int(dU)) * 24# + dTimeZone) + (Longi) + dU * 0.985647335386 + dU * dU / 3446481700000#
    sT = FNR(ST1, 360#)
    LgnIshtKala = FNR((d_OA - sT), 360#) / 15 / 1.0027379
End Function
Function day2000(ByVal year As Integer, ByVal month As Integer, ByVal day As Integer, ByVal hour As Integer, ByVal min As Integer, ByVal sec As Double) As Double
    '  returns days before J2000.0 given date in gregorian calender (greg=1)
    '  or julian calendar (greg = 0). If you don't provide a value for greg,
    '  then assumed Gregorian calender
    Dim A As Double
    Dim B As Integer
    Dim greg As Integer
    'if (IsMissing(greg)) Then greg = 1
    greg = 1
    A = 10000# * year + 100# * month + day
    If (month <= 2) Then
        month = month + 12
        year = year - 1
    End If
    If (greg = 0) Then
        B = FNTGR(-2 + Fix((year + 4716) / 4) - 1179)
    Else
        B = FNTGR(Fix(year / 400) - Fix(year / 100) + Fix(year / 4))
    End If
    A = 365# * year - 730548.5
    day2000 = A + B + Fix(30.6001 * (month + 1)) + day + (hour + min / 60 + sec / 3600) / 24
End Function
Function ayanansh(ByVal X As Double) As Double
    Dim dRahMean As Double, dJDFx As Double
    'ayanansh = 22.462056 + (x + 36525.5) / 26163.259
    dJDFx = X + 36525.5
    dRahMean = FNR((259.2097527 - 1934.138634 * dJDFx / 36525!), 360) + 7.48 / 3600 * (dJDFx / 36525) ^ 2
    ayanansh = 22.462056 + dJDFx / 26163.259 - 17.23 / 3600 * FNSN(dRahMean) + 0.21 / 3600 * FNSN(2 * dRahMean) - 3.142 / 3600
End Function
Function DegArctan(ByVal X As Double) As Double
 Const degs  As Double = 57.2957795130823
     DegArctan = degs * Math.Atan(X)
 End Function
 Function DegTan(ByVal X As Double) As Double
 Const rads As Double = 1.74532925199433E-02
     DegTan = Math.Tan(rads * X)
 End Function
Function DegArcsin(ByVal X As Double) As Double
Const degs  As Double = 57.2957795130823
    'DegArcsin = degs * Asin(x)  '???JS
    DegArcsin = degs * FNASN(X) 'Changed by MR
End Function
Function DegSin(ByVal X As Double) As Double
Const rads As Double = 1.74532925199433E-02
    DegSin = Math.Sin(rads * X)
End Function
Public Sub rtb_Default_Settings_and_Display()
    MuhForm().Fra_Muhurat.Visible = False
    MuhForm().chkSunRiseTimeMuh.Visible = False
    MuhForm().Cmd_Gochar_DataFile_Preparation.Visible = False
    MuhForm().Cmd_LongOfPlanets.Visible = False
    MuhForm().Lbl_Place.Visible = False
    MuhForm().Lbl_TimeForMuhurat.Visible = False
    MuhForm().Txt_9PltFileFrom.Visible = False
    MuhForm().Txt_9PltFileTo.Visible = False
    MuhForm().Txt_DtFromOnMuhurat.Visible = False
    MuhForm().Txt_YearForGrhSpst.Visible = False
    MuhForm().Txt_TimeForMuhurat.Visible = False
    MuhForm().Cmb_Place.Visible = False
    MuhForm().cmbKaalShudhiMain.Visible = False
    MuhForm().cmbKaalShudhiSub.Visible = False
    '-------------------------------------------------------------
    Tx = sCompanyName & vbCrLf & Tx
    '-------------------------------------------------------------
    MuhForm().RichTextBox1.Text = Tx
    '------------------------
    'Size of RTF box
    MuhForm().RichTextBox1.Height = 457
    MuhForm().RichTextBox1.Left = 48
    MuhForm().RichTextBox1.Top = 8
    MuhForm().RichTextBox1.Width = 705
    MuhForm().RichTextBox1.Font = New Font("Courier New", 10)
    'Left and Right Indents
    MuhForm().RichTextBox1.SelectionStart = 0
    MuhForm().RichTextBox1.SelectionLength = Len(MuhForm().RichTextBox1.Text)
    MuhForm().RichTextBox1.SelectionRightIndent = 33
    MuhForm().RichTextBox1.SelectionIndent = 33
    MuhForm().RichTextBox1.SelectionStart = 0
    '------------------------
    MuhForm().Show()
End Sub
    Private Function MuhForm() As Muhurat
        Dim f = Application.OpenForms.OfType(Of Muhurat)().FirstOrDefault()
        If f Is Nothing Then
            f = New Muhurat()
            Dim host = Application.OpenForms.OfType(Of mdi_Nirmala)().FirstOrDefault()
            If host IsNot Nothing Then f.MdiParent = host
            f.Show()
        End If
        Return f
    End Function
End Module
