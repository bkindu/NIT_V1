' VB6: aPanchanga. Sunrise and birth panchang, then the first horoscope page.

Public Module aPanchanga
    Private T As Integer, T1 As Integer, T2 As Integer
    Private sSrTithiName As String, sSrKrnNam As String, sSrYogNam As String, sSrNakNam As String
    Private dSrTitBukGP As Double, dSrTitBogGP As Double, dSrTitKulGP As Double
    Private dSrKrnBukGP As Double, dSrKrnBogGP As Double, dSrKrnKulGP As Double
    Private dSrYogBukGP As Double, dSrYogBogGP As Double, dSrYogKulGP As Double
    Private dSrNakBukGP As Double, dSrNakBogGP As Double, dSrNakKulGP As Double
    Private dBirthTitBukGP As Double, dBirthTitBogGP As Double, dBirthTitKulGP As Double
    Private dBirthKrnBukGP As Double, dBirthKrnBogGP As Double, dBirthKrnKulGP As Double
    Private dBirthYogBukGP As Double, dBirthYogBogGP As Double, dBirthYogKulGP As Double
    Private dBirthNakBukGP As Double, dBirthNakBogGP As Double, dBirthNakKulGP As Double
    Private dBirthNakBukKla As Double, dBirthNakBogKla As Double
    Private dSunSyn As Double, dMeanSun As Double, dEarthInclination As Double, dDecOfSun As Double
    Private dMeanAnomalySun As Double, dEquationOfTime As Double, dChar_Pal As Double
    Private dLMTC As Double, dLMT As Double, dGMT As Double, dRatriMaan As Double, dArdhRatri As Double
    Private dApparentNoon As Double, dPalbha As Double
    Private iSrTitNum As Integer, iSrKrnNum As Integer, iSrYogNum As Integer, iSrNakNum As Integer, iBirthKrnNum As Integer
    Private iSunSynNum As Integer, iSaurMonthNum As Integer
    Private iVikramSamvat As Integer, iSakaSamvat As Integer
    Private iNak108Num As Integer, iRsiNum As Integer, iPayaNum As Integer
    Private sTitEndingTm As String, sKrnEndingTm As String, sYogEndingTm As String, sNakEndingTm As String
    Private sDecOfSunNS As String, sEquationOfTimePN As String, sChar_Pal_PN As String
    Private sNakNam As String, sRashiName As String, sRashiPati As String, sRashiNameFrom As String, sNameLetter As String
    Private sGhatMas As String, sGhatTit As String, sGhatVar As String, sGhatNak As String
    Private sGhatYog As String, sGhatKrn As String, sGhatPrhr As String, sGhatLgn As String
    Private sDate As String

    ' VB6: Panchang_Calc_and_Print
    Public Sub Panchang_Calc_and_Print()
        Call SunRiseSetTimeZST(dJDF, dLatt, dLong, dTimeZone, sSummerTime)
        sSunRiseTime = Format_RAK(FNDM(dSunRiseTime))
        sSunSetTime = Format_RAK(FNDM(dSunSetTime))

        iVaarAnkHindu = VaarAnkHindu(dJDF, dBirthTime, dLong, dLatt, dTimeZone, sSummerTime)
        If iVaarAnkHindu = 0 Then iVaarAnkHindu = 7
        iX = Weekday(dtBirth)
        sEngDayOfWeek = Choose(iX, "SUN", "MON", "TUES", "WEDNES", "THURS", "FRI", "SATUR") & "DAY"

        dBirthIstKalGp = IshatKaalGPdec(dJDF, dLatt, dLong)

        Call FnPanchang(dJDFsr, 10, dLong, dLatt, dTimeZone, sSummerTime)
        dJDFsr = CDbl(sData(22))

        sSrTithiName = sData(0)
        iSrTitNum = CInt(sData(1))
        dSrTitBukGP = CDbl(sData(2))
        dX = (dJDFsr + 5.5 / 24) - dSrTitBukGP / (2.5 * 24)
        sTitEndingTm = JD2DT(dX) & " " & Kla(FNDM(FNFR(dX) * 24))
        dSrTitBogGP = CDbl(sData(3))
        dX = dSrTitBogGP / (2.5 * 24) + dJDFsr + 5.5 / 24
        sTitEndingTm = sTitEndingTm & " to " & JD2DT(dX) & " " & Kla(FNDM(FNFR(dX) * 24)) & " hours."
        dSrTitKulGP = dSrTitBukGP + dSrTitBogGP

        sSrKrnNam = sData(4)
        iSrKrnNum = CInt(sData(5))
        dSrKrnBukGP = CDbl(sData(6))
        dX = (dJDFsr + 5.5 / 24) - dSrKrnBukGP / (2.5 * 24)
        sKrnEndingTm = JD2DT(dX) & " " & Kla(FNDM(FNFR(dX) * 24))
        dSrKrnBogGP = CDbl(sData(7))
        dX = dSrKrnBogGP / (2.5 * 24) + dJDFsr + 5.5 / 24
        sKrnEndingTm = sKrnEndingTm & " to " & JD2DT(dX) & " " & Kla(FNDM(FNFR(dX) * 24)) & " hours."
        dSrKrnKulGP = dSrKrnBukGP + dSrKrnBogGP

        sSrYogNam = sData(8)
        iSrYogNum = CInt(sData(9))
        dSrYogBukGP = CDbl(sData(10))
        dX = dSrYogBukGP / (2.5 * 24) + dJDFsr + 5.5 / 24
        sYogEndingTm = JD2DT(dX) & " " & Kla(FNDM(FNFR(dX) * 24)) & " hours."
        dX = (dJDFsr + 5.5 / 24) - dSrYogBukGP / (2.5 * 24)
        sYogEndingTm = JD2DT(dX) & " " & Kla(FNDM(FNFR(dX) * 24))
        dSrYogBogGP = CDbl(sData(11))
        dX = dSrYogBogGP / (2.5 * 24) + dJDFsr + 5.5 / 24
        sYogEndingTm = sYogEndingTm & " to " & JD2DT(dX) & " " & Kla(FNDM(FNFR(dX) * 24)) & " hours."
        dSrYogKulGP = dSrYogBukGP + dSrYogBogGP

        sSrNakNam = sData(12)
        iSrNakNum = CInt(sData(13))
        dSrNakBukGP = CDbl(sData(14))
        dX = (dJDFsr + 5.5 / 24) - dSrNakBukGP / (2.5 * 24)
        sNakEndingTm = JD2DT(dX) & " " & Kla(FNDM(FNFR(dX) * 24))
        dSrNakBogGP = CDbl(sData(15))
        dX = dSrNakBogGP / (2.5 * 24) + dJDFsr + 5.5 / 24
        sNakEndingTm = sNakEndingTm & " to " & JD2DT(dX) & " " & Kla(FNDM(FNFR(dX) * 24)) & " hours."
        dSrNakKulGP = dSrNakBukGP + dSrNakBogGP

        Call FnPanchang(dJDF, dBirthTime, dLong, dLatt, dTimeZone, sSummerTime)

        sBirthTitNam = sData(0)
        iBirthTitNum = CInt(sData(1))
        dBirthTitBukGP = CDbl(sData(2))
        dBirthTitBogGP = CDbl(sData(3))
        dBirthTitKulGP = dBirthTitBukGP + dBirthTitBogGP

        sBirthKrnNam = sData(4)
        iBirthKrnNum = CInt(sData(5))
        dBirthKrnBukGP = CDbl(sData(6))
        dBirthKrnBogGP = CDbl(sData(7))
        dBirthKrnKulGP = dBirthKrnBukGP + dBirthKrnBogGP

        sBirthYogNam = sData(8)
        iBirthYogNum = CInt(sData(9))
        dBirthYogBukGP = CDbl(sData(10))
        dBirthYogBogGP = CDbl(sData(11))
        dBirthYogKulGP = dBirthYogBukGP + dBirthYogBogGP

        sBirthNakNam = sData(12)
        iBirthNakNum = CInt(sData(13))
        dBirthNakBukGP = CDbl(sData(14))
        dBirthNakBogGP = CDbl(sData(15))
        dX = dBirthNakBogGP / (2.5 * 24) + dJDFsr + 5.5 / 24
        Txt = JD2DT(dX) & " upto " & Kla(FNDM(FNFR(dX) * 24)) & " hours."
        dBirthNakKulGP = dBirthNakBukGP + dBirthNakBogGP
        dBirthNakBukKla = CDbl(sData(16))
        dBirthNakBogKla = CDbl(sData(17))
        iBirthNakCharan = CInt(sData(18))

        iVaarAnkHindu = CInt(sData(19))
        dSunRiseTime = CDbl(sData(20))
        dSunSetTime = CDbl(sData(21))
        dJDFsr = CDbl(sData(22))
        dJDFss = CDbl(sData(23))
        sPakshName = sData(24)
        sRashiName = sData(25)
        iSaurMonthNum = CInt(sData(29))
        iSunSynNum = CInt(sData(30))
        sSaurMonthName = sData(31)
        sGolaName = sData(32)
        sAyanNam = sData(33)
        sRituName = sData(34)
        iPrabhavadiSamvatsarNum = sData(35)
        sPrabhavadiSamvatsarNam = sData(36)
        iVikramSamvat = CInt(sData(37))
        iSakaSamvat = CInt(sData(38))

        dBirthIstKalGp = IshatKaalGPdec(dJDF, dLatt, dLong)

        iX = Weekday(dtBirth)
        sEngDayOfWeek = Choose(iX, "SUN", "MON", "TUES", "WEDNES", "THURS", "FRI", "SATUR") & "DAY"
        If iVaarAnkHindu = 0 Then iVaarAnkHindu = 7
        sVaarHindu = CStr(Choose(iVaarAnkHindu, "RAVI", "SOM", "MANGAL", "BUDH", "GURU", "SHUKAR", "SHANI")) & "VAAR"

        iNak108Num = (iBirthNakNum - 1) * 4 + iBirthNakCharan
        iRsiNum = CInt(FNTGR(dPltS(3)) + 1)
        iX = CInt(FNTGR(dPltS(1)) + 1)
        iPayaNum = iFNR(iRsiNum - iX, 12) + 1
        sPayaNam = CStr(Choose(iPayaNum, "SVARN", "RAJAT", "TAMAR", "LAUH", "RAJAT",
            "SVARN", "TAMAR", "LAUH", "RAJAT", "TAMAR", "SVARN", "LAUH"))
        sSunSignName = CStr(Choose(iSunSynNum, "ARIES", "TAURUS",
            "GEMINI", "CANCER", "LEO", "VIRGO", "LIBRA", "SCORPIO", "SAGITTARIUS",
            "CAPRICORN", "AQUARIUS", "PISCES"))

        dMeanSun = FNFR((279.205588 + dJDF * 0.98564735) / 360 + 100) * 360
        dEarthInclination = 23.4523 - 0.46845 / 3600 * dJDF / 36525.0F + 9.21 / 3600 *
            FNCS(FNR((259.211362 - 1934.138634 * dJDF), 360))
        dDecOfSun = FNASN(FNSN(dSunSyn) * FNSN(dEarthInclination))
        If dDecOfSun < 0 Then
            sDecOfSunNS = Format_RA(FNDM(Math.Abs(dDecOfSun))) & " SOUTH"
        Else
            sDecOfSunNS = Format_RA(FNDM(Math.Abs(dDecOfSun))) & " NORTH"
        End If

        dMeanAnomalySun = FNFR(2.994397 + dJDF / 365.25964) * 360
        dEquationOfTime = FNDG(9.520001) * FNSN(2 * dMeanSun) - FNDG(7.4) * FNSN(dMeanAnomalySun) _
            - FNDG(0.05) * FNSN(2 * dMeanAnomalySun) - FNDG(0.13) * FNSN(4 * dMeanSun)
        If dEquationOfTime < 0 Then sEquationOfTimePN = Format_RA(FNDM(Math.Abs(dEquationOfTime))) & "(-)" Else sEquationOfTimePN = Format_RA(FNDM(Math.Abs(dEquationOfTime))) & "(+)"

        dChar_Pal = (FNASN(FNTN(dLatt) * FNTN(dDecOfSun)) * 4)
        If dChar_Pal < 0 Then sChar_Pal_PN = Format_RA(Math.Abs(dChar_Pal)) & "(-)m" Else sChar_Pal_PN = Format_RA(Math.Abs(dChar_Pal)) & "(+)m"

        dLMTC = (82.5 - dLong) * 4
        dLMT = FNDM(FNR(dBirthTime - dLMTC / 60, 24) + 0.00005)
        dGMT = FNR(dBirthTime - dTimeZone, 24)

        dDinmaan = (dSunSetTime - dSunRiseTime) * 2.5
        dRatriMaan = 60 - dDinmaan
        dArdhRatri = dDinmaan + dRatriMaan / 2
        dApparentNoon = (dSunSetTime - dSunRiseTime) / 2 + dSunRiseTime
        dPalbha = 12 * (FNTN(dLatt))

        Txt = Hora_Sangya(dPlt(3))
        sNakNam = sAry(0)
        sYoni = sAry(1)
        sGana = sAry(2)
        sNadi = sAry(3)
        sYunja = sAry(4)
        sRashiName = sAry(5)
        sRashiPati = sAry(6)
        sVrn = sAry(7)
        sVsy = sAry(8)
        sHnsk = sAry(9)
        sRashiNameFrom = sAry(10)
        sNameLetter = sAry(11)
        sVrgNam = sAry(12)
        sGhatMas = sAry(13)
        sGhatTit = sAry(14)
        sGhatVar = sAry(15)
        sGhatNak = sAry(16)
        sGhatYog = sAry(17)
        sGhatKrn = sAry(18)
        sGhatPrhr = sAry(19)
        sGhatLgn = sAry(20)

        Call Prn_HoroPanchang()
    End Sub

    ' VB6: Prn_HoroPanchang
    Private Sub Prn_HoroPanchang()
        T = 7
        T1 = 15
        T2 = 20
        iLnl = 80
        Txt = ""

        tt("")
        tt("")
        tt("")
        tt("")
        tt(Space(50 - Len("HOROSCOPE") / 2) & "HOROSCOPE")
        tt(Space(50 - Len(sNativeName) / 2) & sNativeName)
        tt("")

        If sGender = "Male" Then sX = "S/o " Else sX = "D/o "
        tt(Space(T1) & Ql("Gender", T2) & Ql(sGender, T2) & sX & sFatherName)
        tt("")
        tt(Space(T) & "BIRTH DATA")
        tt(Space(T) & "----------")
        tt(Space(T1) & Ql("DATE OF BIRTH", T2) & Ql(sBirthDt, T2) & Ql("BIRTH TIME", T2) & Ql(sBirthTime, T2))

        Call LinePrnInCol("DAY (Eng)", sEngDayOfWeek, "BIRTH PLACE", sBirthPlace)
        If dLong < 0 Then Txt = " WEST" Else Txt = " EAST"
        If dLatt < 0 Then Txt1 = " SOUTH" Else Txt1 = " NORTH"
        Call LinePrnInCol("LONGITUDE", Format(FNDM(dLong), "##0.00") & Txt, "LATITUDE", Format(FNDM(dLatt), "##0.00") & Txt1)
        tt("")

        tt(Space(T) & "CALENDARICAL TERMS (NORTH INDIAN)")
        tt(Space(T) & StrDup(35, "-"))
        Call LinePrnInCol("SAMVATSAR", sPrabhavadiSamvatsarNam, "VIKRAMI SAMVAT", Trim(Str(iVikramSamvat)))
        Call LinePrnInCol("SAKA SAMVAT", Trim(Str(iSakaSamvat)), "AYAN", sAyanNam)
        Call LinePrnInCol("GOLA", sGolaName, "RITU", sRituName)
        Call LinePrnInCol("SAUR MAAS", sSaurMonthName, "PAKSHA", sPakshName)
        tt("")

        tt(Space(T) & "SURYODYA KAALIK PANCHANG")
        If sCountry = "INDIA" Then
            Txt = " AM"
            Txt1 = " PM"
        Else
            Txt = " AM (LMT)"
            Txt1 = " PM (LMT)"
        End If

        Call LinePrnInCol("TITHI", sSrTithiName, "SUN RISE", Format_RAK(FNDM(dSunRiseTime)))
        Call LinePrnInCol("NAKSHATRA", sSrNakNam, "SUN SET", Format_RAK(FNDM(dSunSetTime - 12)))
        Call LinePrnInCol("YOGA", sSrYogNam, "ISHATKAL", Format_RAK(FNDM(dBirthIstKalGp)) & " Ghatyadi")
        Call LinePrnInCol("KARAN", sSrKrnNam, "DINMAN", Format_RAK(FNDM(dDinmaan)) & " Ghatyadi")

        If sCountry = "INDIA" Then
            tt(Space(T) & "Tit:" & Replace(sTitEndingTm, "  ", " ") & " Var:" & Format_RAK(FNDM(dSunRiseTime)) & " to next sunrise")
            tt(Space(T) & "Krn:" & Replace(sKrnEndingTm, "  ", " ") & "Yog:" & Replace(sYogEndingTm, "  ", " "))
            tt(Space(T) & "Nak:" & sNakEndingTm)
        End If

        tt(Space(T) & "TAATKALIK PANCHANG (CURRENT)")
        tt(Space(T) & StrDup(28, "-") & Space(20) & "Ghati-Platamak Bhukat/Bhogya")
        Call LinePrnInCol("", "", "Bhukat", "Bhogya")
        Call LinePrnInCol("TITHI", sBirthTitNam, Format_RA(FNDM(dBirthTitBukGP)), Format_RA(FNDM(dBirthTitBogGP)))
        Call LinePrnInCol("VAAR (Hindu)", sVaarHindu, Format_RA(FNDM(dBirthTitBukGP)), Format_RA(FNDM(dBirthTitBogGP)))
        Call LinePrnInCol("YOGA", sBirthYogNam, Format_RA(FNDM(dBirthYogBukGP)), Format_RA(FNDM(dBirthYogBogGP)))
        Call LinePrnInCol("KARAN", sBirthKrnNam, Format_RA(FNDM(dBirthKrnBukGP)), Format_RA(FNDM(dBirthKrnBogGP)))
        Call LinePrnInCol("NAKSHATRA", sBirthNakNam, Format_RA(FNDM(dBirthNakBukGP)), Format_RA(FNDM(dBirthNakBogGP)))
        Call LinePrnInCol("CHARAN", Trim(Str(iBirthNakCharan)), "BHUKAT", Format(dBirthNakBukKla + 0.000000005, "00000") & " Vikala")
        Call LinePrnInCol("BHABHOG", "48000 Vikalas", "BHOGYA", Format(dBirthNakBogKla + 0.000000005, "00000") & " Vikala")
        tt("")
        tt(Space(T) & "HORA CHAKRAM")

        Call LinePrnInCol("RASHI", sRashiName, "RASHIPATI", sRashiPati)
        Call LinePrnInCol("VARAN", sVrn, "VASHYA", sVsy)
        Call LinePrnInCol("HANSAK", sHnsk, "RASHI NAME", sRashiNameFrom)
        Call LinePrnInCol("YONI", sYoni, "GANA", sGana)
        Call LinePrnInCol("NADI", sNadi, "YUNJA", sYunja)
        Call LinePrnInCol("NAME LETTER", sNameLetter, "VARAG", sVrgNam)
        Call LinePrnInCol("PAYA", sPayaNam, "SUN SIGN", sSunSignName)

        tt(Space(T) & "GHAT CHAKRAM")
        Call LinePrnInCol("MAAS", sGhatMas, "TITHIES", sGhatTit)
        Call LinePrnInCol("VAAR", sGhatVar, "NAKSHATAR", sGhatNak)
        Call LinePrnInCol("YOG", sGhatYog, "KARAN", sGhatKrn)
        Call LinePrnInCol("PRAHAR", sGhatPrhr, "LAGAN", sGhatLgn)

        Select Case iRsiNum
            Case 1: sAry(2) = "04": sAry(3) = "01": sAry(4) = "05": sAry(5) = "02": sAry(6) = "06": sAry(7) = "07": sAry(8) = "03": sAry(9) = "08": sAry(10) = "08": sAry(11) = "MANGAL ": sAry(12) = "PI.": sAry(13) = "KSHATRIYA": sAry(14) = "NAR  ": sAry(15) = "KARUR ": sAry(16) = "CHAR      ": sAry(17) = "RAKAT    "
            Case 2: sAry(2) = "08": sAry(3) = "05": sAry(4) = "09": sAry(5) = "06": sAry(6) = "10": sAry(7) = "10": sAry(8) = "07": sAry(9) = "07": sAry(10) = "07": sAry(11) = "SHUKAR ": sAry(12) = "VA.": sAry(13) = "VAISYA   ": sAry(14) = "ISTRI": sAry(15) = "SAUMYA": sAry(16) = "SATHIR    ": sAry(17) = "SHWET    "
            Case 3: sAry(2) = "12": sAry(3) = "09": sAry(4) = "01": sAry(5) = "10": sAry(6) = "02": sAry(7) = "03": sAry(8) = "11": sAry(9) = "06": sAry(10) = "10": sAry(11) = "BUDH   ": sAry(12) = "SA.": sAry(13) = "SHOODRA  ": sAry(14) = "NAR  ": sAry(15) = "KARUR ": sAry(16) = "DVISWABHAV": sAry(17) = "HARIT    "
            Case 4: sAry(2) = "07": sAry(3) = "02": sAry(4) = "06": sAry(5) = "03": sAry(6) = "07": sAry(7) = "08": sAry(8) = "04": sAry(9) = "04": sAry(10) = "01": sAry(11) = "CHANDRA": sAry(12) = "KA.": sAry(13) = "VIPRA    ": sAry(14) = "ISTRI": sAry(15) = "SAUMYA": sAry(16) = "CHAR      ": sAry(17) = "PANDU    "
            Case 5: sAry(2) = "09": sAry(3) = "06": sAry(4) = "10": sAry(5) = "07": sAry(6) = "11": sAry(7) = "12": sAry(8) = "08": sAry(9) = "05": sAry(10) = "11": sAry(11) = "SURYA  ": sAry(12) = "PI.": sAry(13) = "KSHATRIYA": sAry(14) = "NAR  ": sAry(15) = "KARUR ": sAry(16) = "SATHIR    ": sAry(17) = "DHOOMRA  "
            Case 6: sAry(2) = "01": sAry(3) = "10": sAry(4) = "02": sAry(5) = "11": sAry(6) = "03": sAry(7) = "04": sAry(8) = "12": sAry(9) = "10": sAry(10) = "05": sAry(11) = "BUDH   ": sAry(12) = "VA.": sAry(13) = "VAISYA   ": sAry(14) = "ISTRI": sAry(15) = "SAUMYA": sAry(16) = "DVISWABHAV": sAry(17) = "CHITKABRA"
            Case 7: sAry(2) = "06": sAry(3) = "03": sAry(4) = "07": sAry(5) = "04": sAry(6) = "08": sAry(7) = "09": sAry(8) = "05": sAry(9) = "12": sAry(10) = "06": sAry(11) = "SHUKAR ": sAry(12) = "SA.": sAry(13) = "SHOODRA  ": sAry(14) = "NAR  ": sAry(15) = "KARUR ": sAry(16) = "CHAR      ": sAry(17) = "KRISHNA  "
            Case 8: sAry(2) = "10": sAry(3) = "07": sAry(4) = "01": sAry(5) = "08": sAry(6) = "12": sAry(7) = "01": sAry(8) = "09": sAry(9) = "01": sAry(10) = "04": sAry(11) = "MANGAL ": sAry(12) = "KA.": sAry(13) = "VIPRA    ": sAry(14) = "ISTRI": sAry(15) = "SAUMYA": sAry(16) = "SATHIR    ": sAry(17) = "LAK.     "
            Case 9: sAry(2) = "07": sAry(3) = "04": sAry(4) = "08": sAry(5) = "05": sAry(6) = "09": sAry(7) = "10": sAry(8) = "06": sAry(9) = "02": sAry(10) = "02": sAry(11) = "GURU   ": sAry(12) = "PI.": sAry(13) = "KSHATRIYA": sAry(14) = "NAR  ": sAry(15) = "KARUR ": sAry(16) = "DVISWABHAV": sAry(17) = "PEET     "
            Case 10: sAry(2) = "11": sAry(3) = "08": sAry(4) = "12": sAry(5) = "09": sAry(6) = "01": sAry(7) = "02": sAry(8) = "10": sAry(9) = "09": sAry(10) = "03": sAry(11) = "SHANI  ": sAry(12) = "VA.": sAry(13) = "VAISYA   ": sAry(14) = "ISTRI": sAry(15) = "SAUMYA": sAry(16) = "CHAR      ": sAry(17) = "KRISHNA  "
            Case 11: sAry(2) = "02": sAry(3) = "11": sAry(4) = "03": sAry(5) = "12": sAry(6) = "04": sAry(7) = "05": sAry(8) = "01": sAry(9) = "11": sAry(10) = "12": sAry(11) = "SHANI  ": sAry(12) = "SA.": sAry(13) = "SHOODRA  ": sAry(14) = "NAR  ": sAry(15) = "KARUR ": sAry(16) = "SATHIR    ": sAry(17) = "DHOOMRA  "
            Case 12: sAry(2) = "03": sAry(3) = "12": sAry(4) = "04": sAry(5) = "01": sAry(6) = "05": sAry(7) = "06": sAry(8) = "02": sAry(9) = "03": sAry(10) = "09": sAry(11) = "GURU   ": sAry(12) = "KA.": sAry(13) = "VIPRA    ": sAry(14) = "ISTRI": sAry(15) = "SAUMYA": sAry(16) = "DVISWABHAV": sAry(17) = "SHAWET   "
        End Select

        If sGender = "Female" Then
            sAry(1) = CStr(Choose(iRsiNum, 1, 8, 7, 9, 4, 3, 6, 2, 10, 11, 5, 12))
        End If

        tt(Space(T) & "Surya=" & CStr(CInt(sAry(2))) & " Chander=" & CStr(CInt(sAry(3))) & " Mangal=" & CStr(CInt(sAry(4))) & " Budha=" & CStr(CInt(sAry(5))) & " Guru=" & CStr(CInt(sAry(6))) & " Sukar=" & CStr(CInt(sAry(7))) & " Shani=" & CStr(CInt(sAry(8))) & " Rahu=" & CStr(CInt(sAry(9))) & " Ketu=" & CStr(CInt(sAry(10))) & " Grah=" & sAry(11))
        tt(Space(T) & "Dhanya=" & Trim(sAry(12)) & " Jati=" & Trim(sAry(13)) & " Gender=" & Trim(sAry(14)) & " Karuradi=" & Trim(sAry(15)) & " Charadi=" & Trim(sAry(16)) & " Varna=" & Trim(sAry(17)))

        tt(Space(T) & "MISCELLANEOUS DATA")
        Call LinePrnInCol("APPARENT NOON", Format_RAK(CDbl(Str(FNDM(dApparentNoon)))), "G.M.T.", Format_RAK(CDbl(Str(FNDM(dGMT)))))
        Call LinePrnInCol("LOCAL MEAN TIME", Format_RAK(CDbl(Str(FNDM(dLMT)))), "DECLINATION OF SUN", sDecOfSunNS)
        Call LinePrnInCol("SIDEREAL TIME", Format_RAK(CDbl(Str(FNDM(dSiderealTime / 15)))), "AYANAMSA", Format_RAK(CDbl(Str(FNDM(dAyanamsa)))))
        Call LinePrnInCol("VELANTAR", sEquationOfTimePN, "CHARA PAL", sChar_Pal_PN)
        Call LinePrnInCol("PALBHA", Format_RAK(CDbl(Str(FNDM(dPalbha)))) & " Anguladi", "MEAN SUN", Format_RAKV(FNQ(FNR(dMeanSun - dAyanamsa, 360))))
        Call LinePrnInCol("WAR TIME CORR.", sWarTimeCorr, "TRUE RAHU", Format_RAKV(CDbl(Str(FNQ(dRahuTrue)))))
        tt("")

        sDate = DateAndTime.Day(Now) & "." & DateAndTime.Month(Now) & "." & DateAndTime.Year(Now)
        tt(Space(T) & "Ref: " & sRef & " (Dt of Printing : " & sDate & ")")
        tt(Space(T) & StrDup(iLnl, "-"))
        tt(Space(T) & sCompanyName)
        Call Print_NewPage()
    End Sub

    ''' <summary>Copies the lines Prn_HoroPanchang just printed. Same fields, no new calculation.</summary>
    Public Sub ApplyTo(board As Nirmala.Ui.HoroscopeBoard)
        If board Is Nothing Then Return
        Dim child = If(sGender = "Male", "S/o", "D/o")
        Dim east = If(dLong < 0, " WEST", " EAST")
        Dim north = If(dLatt < 0, " SOUTH", " NORTH")
        board.Birth.Clear()
        board.Calendar.Clear()
        board.Sunrise.Clear()
        board.Current.Clear()
        board.Hora.Clear()
        board.Ghat.Clear()
        board.Mapping.Clear()
        board.Misc.Clear()
        board.Birth.Add(Line("Gender", sGender))
        board.Birth.Add(Line(child, sFatherName))
        board.Birth.Add(Line("Date of Birth", sBirthDt))
        board.Birth.Add(Line("Birth Time", sBirthTime))
        board.Birth.Add(Line("Day (Eng)", sEngDayOfWeek))
        board.Birth.Add(Line("Birth Place", sBirthPlace))
        board.Birth.Add(Line("Longitude", Format(FNDM(dLong), "##0.00") & east))
        board.Birth.Add(Line("Latitude", Format(FNDM(dLatt), "##0.00") & north))
        board.Calendar.Add(Line("Samvatsar", sPrabhavadiSamvatsarNam))
        board.Calendar.Add(Line("Vikrami Samvat", Trim(Str(iVikramSamvat))))
        board.Calendar.Add(Line("Saka Samvat", Trim(Str(iSakaSamvat))))
        board.Calendar.Add(Line("Ayan", sAyanNam))
        board.Calendar.Add(Line("Gola", sGolaName))
        board.Calendar.Add(Line("Ritu", sRituName))
        board.Calendar.Add(Line("Saur Maas", sSaurMonthName))
        board.Calendar.Add(Line("Paksha", sPakshName))
        board.Sunrise.Add(Line("Tithi", sSrTithiName))
        board.Sunrise.Add(Line("Nakshatra", sSrNakNam))
        board.Sunrise.Add(Line("Yoga", sSrYogNam))
        board.Sunrise.Add(Line("Karan", sSrKrnNam))
        board.Sunrise.Add(Line("Sun Rise", Format_RAK(FNDM(dSunRiseTime))))
        board.Sunrise.Add(Line("Sun Set", Format_RAK(FNDM(dSunSetTime - 12))))
        board.Sunrise.Add(Line("Ishatkal", Format_RAK(FNDM(dBirthIstKalGp)) & " Ghatyadi"))
        board.Sunrise.Add(Line("Dinman", Format_RAK(FNDM(dDinmaan)) & " Ghatyadi"))
        board.Sunrise.Add(Line("Tit", Replace(sTitEndingTm, "  ", " ")))
        board.Sunrise.Add(Line("Var", Format_RAK(FNDM(dSunRiseTime)) & " to next sunrise"))
        board.Sunrise.Add(Line("Krn", Replace(sKrnEndingTm, "  ", " ")))
        board.Sunrise.Add(Line("Yog", Replace(sYogEndingTm, "  ", " ")))
        board.Sunrise.Add(Line("Nak", sNakEndingTm))
        board.Current.Add(Line("Tithi", sBirthTitNam & "  —  " & Format_RA(FNDM(dBirthTitBukGP)) & " / " & Format_RA(FNDM(dBirthTitBogGP))))
        board.Current.Add(Line("Vaar (Hindu)", sVaarHindu & "  —  " & Format_RA(FNDM(dBirthTitBukGP)) & " / " & Format_RA(FNDM(dBirthTitBogGP))))
        board.Current.Add(Line("Yoga", sBirthYogNam & "  —  " & Format_RA(FNDM(dBirthYogBukGP)) & " / " & Format_RA(FNDM(dBirthYogBogGP))))
        board.Current.Add(Line("Karan", sBirthKrnNam & "  —  " & Format_RA(FNDM(dBirthKrnBukGP)) & " / " & Format_RA(FNDM(dBirthKrnBogGP))))
        board.Current.Add(Line("Nakshatra", sBirthNakNam & "  —  " & Format_RA(FNDM(dBirthNakBukGP)) & " / " & Format_RA(FNDM(dBirthNakBogGP))))
        board.Current.Add(Line("Charan / Bhukat", Trim(Str(iBirthNakCharan)) & " / " & Format(dBirthNakBukKla + 0.000000005, "00000") & " Vikala"))
        board.Current.Add(Line("Bhabhog / Bhogya", "48000 Vikalas / " & Format(dBirthNakBogKla + 0.000000005, "00000") & " Vikala"))
        board.Hora.Add(Line("Rashi", sRashiName))
        board.Hora.Add(Line("Rashipati", sRashiPati))
        board.Hora.Add(Line("Varan", sVrn))
        board.Hora.Add(Line("Vashya", sVsy))
        board.Hora.Add(Line("Hansak", sHnsk))
        board.Hora.Add(Line("Rashi Name", sRashiNameFrom))
        board.Hora.Add(Line("Yoni", sYoni))
        board.Hora.Add(Line("Gana", sGana))
        board.Hora.Add(Line("Nadi", sNadi))
        board.Hora.Add(Line("Yunja", sYunja))
        board.Hora.Add(Line("Name Letter", sNameLetter))
        board.Hora.Add(Line("Varag", sVrgNam))
        board.Hora.Add(Line("Paya", sPayaNam))
        board.Hora.Add(Line("Sun Sign", sSunSignName))
        board.Ghat.Add(Line("Maas", sGhatMas))
        board.Ghat.Add(Line("Tithies", sGhatTit))
        board.Ghat.Add(Line("Vaar", sGhatVar))
        board.Ghat.Add(Line("Nakshatar", sGhatNak))
        board.Ghat.Add(Line("Yog", sGhatYog))
        board.Ghat.Add(Line("Karan", sGhatKrn))
        board.Ghat.Add(Line("Prahar", sGhatPrhr))
        board.Ghat.Add(Line("Lagan", sGhatLgn))
        board.Mapping.Add(Line("Surya", Num(sAry(2))))
        board.Mapping.Add(Line("Chander", Num(sAry(3))))
        board.Mapping.Add(Line("Mangal", Num(sAry(4))))
        board.Mapping.Add(Line("Budha", Num(sAry(5))))
        board.Mapping.Add(Line("Guru", Num(sAry(6))))
        board.Mapping.Add(Line("Sukar", Num(sAry(7))))
        board.Mapping.Add(Line("Shani", Num(sAry(8))))
        board.Mapping.Add(Line("Rahu", Num(sAry(9))))
        board.Mapping.Add(Line("Ketu", Num(sAry(10))))
        board.Mapping.Add(Line("Grah", Trim(sAry(11))))
        board.Mapping.Add(Line("Dhanya / Jati", Trim(sAry(12)) & " / " & Trim(sAry(13))))
        board.Mapping.Add(Line("Gender / Karuradi", Trim(sAry(14)) & " / " & Trim(sAry(15))))
        board.Mapping.Add(Line("Charadi / Varna", Trim(sAry(16)) & " / " & Trim(sAry(17))))
        board.Misc.Add(Line("Apparent Noon", Format_RAK(CDbl(Str(FNDM(dApparentNoon))))))
        board.Misc.Add(Line("G.M.T.", Format_RAK(CDbl(Str(FNDM(dGMT))))))
        board.Misc.Add(Line("Local Mean Time", Format_RAK(CDbl(Str(FNDM(dLMT))))))
        board.Misc.Add(Line("Declination of Sun", sDecOfSunNS))
        board.Misc.Add(Line("Sidereal Time", Format_RAK(CDbl(Str(FNDM(dSiderealTime / 15))))))
        board.Misc.Add(Line("Ayanamsa", Format_RAK(CDbl(Str(FNDM(dAyanamsa))))))
        board.Misc.Add(Line("Velantar", sEquationOfTimePN))
        board.Misc.Add(Line("Chara Pal", sChar_Pal_PN))
        board.Misc.Add(Line("Palbha", Format_RAK(CDbl(Str(FNDM(dPalbha)))) & " Anguladi"))
        board.Misc.Add(Line("Mean Sun", Format_RAKV(FNQ(FNR(dMeanSun - dAyanamsa, 360)))))
        board.Misc.Add(Line("War Time Corr.", sWarTimeCorr))
        board.Misc.Add(Line("True Rahu", Format_RAKV(CDbl(Str(FNQ(dRahuTrue))))))
        board.Footer = "Dt of Printing " & DateAndTime.Day(Now) & "." & DateAndTime.Month(Now) & "." & DateAndTime.Year(Now) & "  ·  " & If(sCompanyName, "").Trim()
    End Sub

    Private Function Line(label As String, value As String) As Nirmala.Ui.BoardPair
        Return New Nirmala.Ui.BoardPair With {.Label = label, .Value = If(value, "").Trim()}
    End Function

    Private Function Num(value As String) As String
        If value Is Nothing OrElse value.Trim() = "" Then Return ""
        Return CStr(CInt(Val(value)))
    End Function

    ' VB6: LinePrnInCol
    Private Sub LinePrnInCol(Txt1 As String, Txt2 As String, Txt3 As String, Txt4 As String)
        T2 = 20
        tt(Space(T1) & Ql(Txt1, T2) & Ql(Txt2, T2) & Ql(Txt3, T2) & Ql(Txt4, T2))
    End Sub
End Module
