' VB6: a2Functions_Antronomy. Rest of the module.

Partial Public Module a2Functions_Antronomy
' VB6: FNC
Public Function FNC(ByVal dX As Double) As Double
    'Conversion of number (appears tobe in decimal form,
    'in fact a string) from Rasi-Ansh-Kala-Vikala to real form of decimal number
    'Moon's longitude in Rasi-Ansh-Kala-Vikala 11.071001 is converted into
    'decimal form as 11.071001
    FNC = (25000 * dX - 6300 * Int(dX) - 60 * Int(100 * dX) _
           - Int(10000 * dX)) / 90
End Function

' VB6: FNACS
Public Function FNACS(ByVal dX As Double) As Double
    'Inverse Cos of a given number
    FNACS = 57.2957795 * Math.Atan(dX / Math.Sqrt(1 - dX * dX) / dX)
End Function

' VB6: FNRAD
Public Function FNRAD(ByVal dX As Double) As Double
    'Conversion from Degrees to Radians
    FNRAD = dX * 0.01745329252
End Function

' VB6: FNC2
Public Function FNC2(ByVal dX As Double, ByVal dY As Double) As Double
    'This function is used in calculation of 16-Varga-Kundlies
    'Dasvarga etc. i.e. 10th, 24th, 40th & 45th Division.
    FNC2 = dX * FNR(dY, 30) / 30
End Function

' VB6: FNC3
Public Function FNC3(ByVal dY As Double) As Double
    'This function is used in calculation of 16-Varga-Kundlies
    'Dasvarga etc. i.e. 10th, 24th, 40th Division.
    FNC3 = Int(FNR(dY, 60) / 30)
End Function

' VB6: PksBalEtc
Public Function PksBalEtc(ByVal dX As Double, ByVal dY As Double) As Double
    'To calculate Paksha Bal, X=Mon-Sun:If X>180 then X=360-X: X =X/3
    'To find Ucha Bal, X=Long.of Plt, Y=Neechansh
    dX = Math.Abs(dX - dY)
    If dX > 180 Then dX = 360 - dX
    PksBalEtc = dX / 3
End Function

' VB6: FNUNW
Public Function FNUNW(ByVal dX As Double) As Double
    'This function is used in Calc.of perturbations.
    dX = dX - Int(dX / 6.2831853072) * 6.2831853072
    FNUNW = dX
End Function

' VB6: Correction_Delta_T
Public Function Correction_Delta_T(ByVal dJDFx As Double) As Double
    
    Dim Y, T As Integer
    Dim dDeltaT As Double
    
    Y = CInt(Right(JD2DT(dJDFx), 4))

    Select Case Y
        Case Is >= 2050
            Correction_Delta_T = 0
            Exit Function
        Case Is >= 2005
            T = Y - 2000
            dDeltaT = 62.92 + 0.32217 * T + 0.005589 * T ^ 2
        
        Case Is >= 1986
            T = Y - 2000
            dDeltaT = 63.86 + 0.3345 * T - 0.060374 * T ^ 2 + 0.0017275 * T ^ 3 + 0.000651814 * T ^ 4 + 0.00002373599 * T ^ 5

        Case Is >= 1961
            T = Y - 1975
            dDeltaT = 45.45 + 1.067 * T - T ^ 2 / 260 - T ^ 3 / 718
        Case Is >= 1941
            T = Y - 1950
            dDeltaT = 29.07 + 0.407 * T - T ^ 2 / 233 + T ^ 3 / 2547
        
        Case Is >= 1920
            T = Y - 1920
            dDeltaT = 21.2 + 0.84493 * T - 0.0761 * T ^ 2 + 0.0020936 * T ^ 3
    End Select

    Correction_Delta_T = dJDFx + dDeltaT / (CDbl(3600) * 24) * -1
End Function

' VB6: VaarAnkHindu
Public Function VaarAnkHindu(ByVal dJDFx As Double, _
                             ByVal dZSTime As Double, _
                             ByVal dLong As Double, _
                             ByVal dLatt As Double, _
                             ByVal dTimeZone As Double, _
                             ByVal sSummerTime As String) As Integer
                            
    'Hindu Vaar Ank
    'Determined by comparising Lagana Degree minus SunSynDegree
    
    iVaarAnkHindu = Int(dJDFx + dTimeZone / 24) Mod 7 + 1
    
    
    'Current Long.of Sayan Sun
    bCalcSunMonOnly = True
        Call PlanetsLongLattDeclRet(dJDFx)
    bCalcSunMonOnly = False
    '(Required outcome is Niryana dPlt(2))
    
    Call ST_Lagn_Dasam(dJDFx, dLatt, dLong)
    '(Required outcome is Niryana dPlt(1))

    If dZSTime < 12 And FNR(dPlt(2) - dPlt(1), 360) < 180 Then
        iVaarAnkHindu = iFNR(iVaarAnkHindu - 1, 7)
    End If
    
    VaarAnkHindu = iVaarAnkHindu
End Function

' VB6: DT2JDF
Public Function DT2JDF(ByVal dtDate As Date, _
                    ByVal dTime As Double, _
                    ByVal dTimeZone As Double, _
                    ByVal sCountry As String, _
                    ByVal sSummerTime As String) As Double
    
    'NOTE:
    'The Central European Summer Time (CEST) begins on the last Sunday in March, at 2 o'clock Central European Time.
    'In 2004, this date was March 28. On this day at 2 o'clock, clocks will be set forward one hour, to 3 o'clock.
    'The better use of daylight hours has been the aim of the introduction of Summer Time (also called Daylight
    'Savings Time).
    'Exception: 6-Apr-1980 (1st Sunday of Apr) was date when Summer Time began during 1980 (instead of last Sunday in March).
    'Summer Time ended on 28-Sep-1980. Since 1981, Summer Time's beginning day is last Sunday in March. But ending
    'time was set as first Sunday of Oct upto last Sunday in September every year but since 1996 and onwards it is last
    'Sunday in October.
    
    'The Central European Summer Time (CEST) always ends on the last Sunday in October, at 3 o'clock Central European
    'Summer Time. On this day, the time will be rolled back one hour, from 3 o'clock to 2 o'clock. This hour therefore
    'appears twice, and for identification purposes the first one is referred to as 2A and the second one as 2B.
    
    'There may be countries where ST has been applied or discontinued for some periods
    'User is required to check from Internet Library and write 'Y' or 'N' as the case may be.
    'I have put condition for checking ST periodicity by way of comparing birth date
    'falling between >April and <November.
    'But dates are decided by different countries which may vary 20th March to 1Apr. Ending dates may vary likewise.
    'Accurate dates are tobe checked from the Internet
    
    'This function was especially for ASP.net
    'Now used in VB6(version2013)
    
    Dim dT As Date, dtBeg_ST As Date, dtEnd_ST As Date
    'Number of days elapsed after 31-Dec-1899 (called Julian days)
    'i.e.00h.00m GMT, Jan 1, 1900
    'Dt = #12/31/1899.0 'This format does not give correct result.
    
    dT = CDate("31-Dec-1899")
    dX = DateDiff("d", dT, dtDate)

    DT2JDF = dX + (dTime - dTimeZone) / 24
    '------------------------------------------------------------------
    
    'CHECK AND APPLY SUMMER TIME CORRECTION
    If sCountry = "INDIA" And (DT2JDF > 15583 And DT2JDF < 16724) Then '1Beg
        'India observed Summer Time for some time
        DT2JDF = DT2JDF - 1 / 24
    ElseIf sSummerTime = "Y" Then '1
        '??? Newzeland and what else
        '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
        If sCountry = "AUSTRALIA" Or Math.Sign(dLong) = -1 Then 'South Hemisphere
            If DateAndTime.Month(dtDate) < 5 Or DateAndTime.Month(dtDate) > 9 Then '2Beg
                dtBeg_ST = FirstDayOfMonth("SUN", DateSerial(DateAndTime.Year(dtDate), 10, 1)) 'Birth year's first Sunday of October
                dtEnd_ST = FirstDayOfMonth("SUN", DateSerial(DateAndTime.Year(dtDate), 4, 1)) 'Birth year's first Sunday of April
                
                If dtDate > dtBeg_ST And dtDate < dtEnd_ST Then
                    DT2JDF = DT2JDF - 1 / 24
                End If
        '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    '        ElseIf sCountry = "GERMANY" Then
    '                If DateAndTime.Month(dtDate) > 2 And DateAndTime.Month(dtDate) < 11 Then
    '                    dtBeg_ST = LastDayOfMonth("SUN", DateSerial(DateAndTime.Year(dtDate), 3, 1)) 'Birth year's Last Sunday of March
    '                    dtEnd_ST = LastDayOfMonth("SUN", DateSerial(DateAndTime.Year(dtDate), 9, 1)) 'Birth year's Last Sunday of September
    '
    '                    If dtDate > dtBeg_ST And dtDate < dtEnd_ST Then
    '                        DT2JDF = DT2JDF - 1 / 24
    '                    End If
    '                End If
    '        '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
            Else 'For Europe  1
                'DateAndTime.Year(dtDate)???, should be Year (i.e. capital Y)
                If DateAndTime.Month(dtDate) > 2 And DateAndTime.Month(dtDate) < 11 Then
                    dtBeg_ST = LastDayOfMonth("SUN", DateSerial(DateAndTime.Year(dtDate), 3, 1)) 'Birth year's Last Sun of March
                    dtEnd_ST = LastDayOfMonth("SUN", DateSerial(DateAndTime.Year(dtDate), 9, 1)) 'Birth year's Last Sun of September
                    
                        If dtDate > dtBeg_ST And dtDate < dtEnd_ST Then
                            DT2JDF = DT2JDF - 1 / 24
                        End If
            End If
        End If
    End If '2End
        '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    End If  '1End
    '------------------------------------------------------------------
End Function

' VB6: LastDayOfMonth
Function LastDayOfMonth(Which_Day As String, Which_Date As Date) As Date
    'Find Last Day of Month
    'Last Sunday of March and Last Sunday of September for Summer Time
    
    Dim I As Integer
    Dim iDay As Integer
    Dim iDaysInMonth As Integer
    Dim FullDateNew As Date
    
    Which_Date = Which_Date
    LastDayOfMonth = Date.FromOADate(0)
            Select Case UCase(Which_Day)
                Case "SUN": iDay = 1
                Case "MON": iDay = 2
                Case "TUE": iDay = 3
                Case "WED": iDay = 4
                Case "THU": iDay = 5
                Case "FRI": iDay = 6
                Case "SAT": iDay = 7
            End Select
    
    iDaysInMonth = DateAndTime.Day(DateAdd("d", -1, DateSerial(DateAndTime.Year(Which_Date), DateAndTime.Month(Which_Date) + 1, 1)))

    FullDateNew = DateSerial(DateAndTime.Year(Which_Date), DateAndTime.Month(Which_Date), iDaysInMonth)

    
    For I = 0 To iDaysInMonth
        If Weekday(FullDateNew.AddDays(-I)) = iDay Then
            LastDayOfMonth = FullDateNew.AddDays(-I)
            Exit For
        End If
    Next I
    
End Function

' VB6: FirstDayOfMonth
Function FirstDayOfMonth(Which_Day As String, Which_Date As Date) As Date
    'First Sunday of April and First Sunday of October for Summer Time in Australia
    
    Dim I As Integer
    Dim iDay As Integer
    Dim iDaysInMonth As Integer
    Dim dt1OfMonth As Date
    
    Which_Date = Which_Date
    FirstDayOfMonth = Date.FromOADate(0)
            Select Case UCase(Which_Day)
                Case "SUN": iDay = 1
                Case "MON": iDay = 2
                Case "TUE": iDay = 3
                Case "WED": iDay = 4
                Case "THU": iDay = 5
                Case "FRI": iDay = 6
                Case "SAT": iDay = 7
            End Select
    
    iDaysInMonth = DateAndTime.Day(DateAdd("d", -1, DateSerial(DateAndTime.Year(Which_Date), DateAndTime.Month(Which_Date) + 1, 1)))

    dt1OfMonth = DateSerial(DateAndTime.Year(Which_Date), DateAndTime.Month(Which_Date), 1)

    
    For I = 0 To iDaysInMonth
        If Weekday(Which_Date.AddDays(I)) = iDay Then
            FirstDayOfMonth = dt1OfMonth.AddDays(I)
            Exit For
        End If
    Next I
    
End Function

' VB6: JD2DT
Public Function JD2DT(ByVal dX As Double) As String
    'This is one of calendar's basic math formula.
    'Accepts JD & converts into equivalent Date string
    Dim G, Q, R, S, T, U, V, D, M, Y, JDZ As Long

    JDZ = CLng(Int(dX) + 2415020)
    G = 1
    Q = CLng(G * Int((JDZ / 36524.25) - 51.12264))
    R = CLng(JDZ + G + Q - Int(Q / 4))
    S = R + 1524
    T = CLng(Int((S / 365.25) - 0.3343))
    U = CLng(Int(T * 365.25))
    V = CLng(Int((S - U) / 30.61))
    D = CLng(S - U - Int(V * 30.61))  'DATE
    If V > 13.5 Then
        M = V - 13
    Else
        M = V - 1               'MONTH
    End If
    If M > 2.5 Then
        Y = T - 4716
    Else
        Y = T - 4715            'YEAR
    End If
    sTxt = Right("00" & Trim(Str(D)), 2)
    sTxt1 = Right("00" & Trim(Str(M)), 2)
    sTxt2 = Right(Trim(Str(Y)), 4)
    JD2DT = Trim(sTxt & "." & sTxt1 & "." & sTxt2)
End Function

' VB6: ST_Lagn_Dasam
Public Function ST_Lagn_Dasam(ByVal dJDFx As Double, _
       ByVal dLatt As Double, ByVal dLong As Double) As String

    'LAGAN, DASHAM BHAVA SPASTA
    'dNutationObliquity is to be called from Kepler for applying in ST. ???JS
    
    'Dependency: dJDFx, dTime, dLong, dLatt, dAyanamsa
    '            FNDG(), FNDM(), FNR(), FNTN(), FNCS(), FNAT()
    '            Function named 'Ayanamsa_Calc(dJDFx)'
    'Output: dSiderealTimHMS, Lagan, Dasham Lagan,
    '        These elements are stored in array variables dSiderealTime,dPltD(1),dPltD(11)
    '        as Sun through Ketu are stored in dPltD(2-10)
    
    Dim dSiderealTimHMS, dOblqty As Double
    Dim dCentury, dAyanamsa As Double 'Conversion of Julian Days to Centuries.
    
    dAyanamsa = Ayanamsa_Calc(dJDFx)
    
    'SIDEREAL TIME
    dSiderealTime = FNR(99.195 + 360 * (FNFR(dJDFx)) + dLong + dJDFx * 0.98564735, 360)
    dSiderealTime = dSiderealTime + dNutationObliquity / 3600
    dSiderealTimHMS = FNDM(dSiderealTime / 15)
    
    'ASCENDANT (Lagna) and MC (Medium Coeli or Tenth House/ Dasham Bhava)
    '---------------------------------------------
    
    'Nutation in ST is different from Nutation in Ayanamsa
    dCentury = (dJDFx - 36525) / 36525
    dOblqty = 23.439291111 - 46.815 / 3600 * dCentury - 0.00059 / 3600 * dCentury * dCentury + 0.001813 / 3600 * dCentury * dCentury * dCentury
    dOblqty = dOblqty + dNutationObliquity / 3600
    '---------------------------------------------
    
    dPlt(1) = FNAT(FNCS(dOblqty) * FNTN(dSiderealTime) + _
       FNSN(dOblqty) * FNTN(dLatt) / FNCS(dSiderealTime)) + _
       90 + dSiderealTime - FNAT(FNTN(dSiderealTime))
    
    dPlt(1) = FNR(dPlt(1) - dAyanamsa, 360) 'Nirayana Lagna Spasta
    
    dPlt(11) = FNAT(1.09 * FNTN(dSiderealTime)) + _
                dSiderealTime - FNAT(FNTN(dSiderealTime)) '1.09 = 1/0.9174. See note for 0.9174
    
    dPlt(11) = FNR(dPlt(11) - dAyanamsa, 360) 'Nirayana Dasham Bhava Spasta
    
    dPltS(1) = FNQ(dPlt(1))
    dPltS(11) = FNQ(dPlt(11))
    
    dData(0) = dSiderealTime
    dData(1) = dPlt(1)
    dData(2) = dPlt(11)
    
    'ST_Lagn_Dasam = dData
    ST_Lagn_Dasam = Str(dSiderealTime) & "," & Str(dPlt(1)) & "," & Str(dPlt(11))
End Function


' VB6: MoonBriefSyn
Public Function MoonBriefSyn(ByVal dJD As Double) As Double  'dJD is dJDF or any value
    Dim dblTmoon As Double, dblMmoon As Double
    Dim dblRmoon As Double, dblQmoon As Double, dblLmoon As Double

    dblTmoon = FNFR(0.957339194 + dJD / 29.5305888) * 360
    dblMmoon = FNFR(0.8043461 + dJD / 27.55455) * 360
    dblRmoon = FNFR(0.0128784 + dJD / 27.212221) * 360
    dblQmoon = FNFR(0.9943973 + dJD / 365.25964) * 360
    dblLmoon = FNFR(0.732905462 + dJD / 27.32158222) * 360
    '
    dX = dblLmoon * 60 + 377.3 * FNSN(dblMmoon) + 12.8 * FNSN(2 * dblMmoon) + 0.6 * FNSN(3 * dblMmoon) _
    + 76.4 * FNSN(2 * dblTmoon - dblMmoon) + 0.5 * FNSN(4 * dblTmoon - 2 * dblMmoon) - 2.1 * FNSN(dblTmoon) _
    + 39.5 * FNSN(2 * dblTmoon) + 0.2 * FNSN(4 * dblTmoon) - 11.1 * FNSN(dblQmoon) - 0.1 _
    * FNSN(2 * dblQmoon) - 6.9 * FNSN(2 * dblRmoon)
    '
    dX = dX + 3.5 * FNSN(2 * dblTmoon - 2 * dblMmoon) + 3.4 * FNSN(2 * dblTmoon - dblMmoon - dblQmoon) _
    + 3.2 * FNSN(2 * dblTmoon + dblMmoon) + 2.8 * FNSN(2 * dblTmoon - dblQmoon) + 2.5 * FNSN(dblMmoon - dblQmoon) _
    - 1.8 * FNSN(dblMmoon + dblQmoon)
    '
    dX = dX + 59 / 60 * FNSN(2 * dblTmoon - 2 * dblRmoon) + 39 / 60 * FNSN(4 * dblTmoon - dblMmoon) _
    - 85 / 60 * FNSN(2 * dblRmoon - dblMmoon)
    '
    dX = dX / 60
    dX = FNR(dX, 360)
    MoonBriefSyn = dX
End Function


' VB6: IshatKaalGPdec
Public Function IshatKaalGPdec(ByVal dJD As Double, ByVal dLatt As Double, ByVal dLong As Double) As Double
    'PURPOSE: For more accurate Ishat Kaal, this is to be used???MR.
    'Dependency upon SunBriefSyn(dJD)
    'Returns Ishat Kaal in Ghatis and decimals
    Dim dAYx As Double, dBY As Double
    Dim dOA As Double, dST1 As Double
    Dim dblIshatKalDeg As Double

    dY = SunBriefSyn(dJD) 'Longitude of Sayan Sun

    'Oblique Ascension
    dAYx = FNAT(0.9174 * FNTN(dY)) + dY - FNAT(FNTN(dY))
    dBY = FNASN(FNTN(dLatt) * FNSN(dAYx) * 0.4338)
    dOA = dAYx - dBY - 90

    'Sidereal Time equivalent to.....
    dST1 = 16.6981583332 + 15 * (FNFR(dJD) * 24 + 5.5) _
    + dLong + dJD * 0.985647335386 + dJD * dJD / 3446481700000.0
    dST1 = FNR(dST1, 360)

    'Ishat Kal
    dblIshatKalDeg = FNR(dST1 - dOA, 360)

    If dblIshatKalDeg = 360 Then dblIshatKalDeg = 0
    IshatKaalGPdec = dblIshatKalDeg / 6 'Ishat Kaal in Ghati-Decimals
End Function

' VB6: Uchadi_Avasthas
Public Function Uchadi_Avasthas() As String
    'INPUT: Longitude of 9 planets. (Nav Graha-Spasta)
    'Or iRasi(9) i.e. Rashi Number occupied by each planet
    'OUTPUT: sUchhadi_Avstha(10)

    Dim Z As Integer
    Dim iUch(10), iNeech(10), iMitra(10), iMitra1(10), iMitra2(10), iMitra3(10), iMitra4(10) As Integer
    Dim iSatru(10), iSatru1(10), iSatru2(10), iSatru3(10) As Integer
    Dim iSwa(10), iSwa1(10) As Integer
    '----------------------------------------

    'Ucha Rasi
    iUch(2) = 1: iUch(3) = 2: iUch(4) = 10: iUch(5) = 6: iUch(6) = 4: iUch(7) = 12: iUch(8) = 7
    
    'Neecha Rasi
    iNeech(2) = 7: iNeech(3) = 8: iNeech(4) = 4: iNeech(5) = 12: iNeech(6) = 10: iNeech(7) = 6: iNeech(8) = 1

    '1st Swaya Rashi (Own sign) and 2nd Swaya Rashi
    iSwa(2) = 5: iSwa(3) = 4: iSwa(4) = 1: iSwa1(4) = 8: iSwa(5) = 3: iSwa1(5) = 6: iSwa(6) = 9
    iSwa1(6) = 12: iSwa(7) = 2: iSwa1(7) = 7: iSwa(8) = 10: iSwa1(8) = 11

    '1st Mitra Rashi and 2nd Mitra Rashi & 3rd Mitra Rashi
    iMitra(2) = 1: iMitra1(2) = 4: iMitra2(2) = 8: iMitra3(2) = 9: iMitra4(2) = 12     'Sun
    iMitra(3) = 3: iMitra1(3) = 5: iMitra2(3) = 6   'Mon
    iMitra(4) = 4: iMitra1(4) = 5: iMitra2(4) = 9: iMitra3(4) = 12    'Mar
    iMitra(5) = 2: iMitra1(5) = 5: iMitra2(5) = 7   'Mer
    iMitra(6) = 1: iMitra1(6) = 4: iMitra2(6) = 5: iMitra3(6) = 8    'Jup
    iMitra(7) = 3: iMitra1(7) = 6: iMitra2(7) = 10: iMitra3(7) = 11    'Ven
    iMitra(8) = 2: iMitra1(8) = 3: iMitra2(8) = 6: iMitra3(8) = 7    'Sat

    '1st Shatru Rashi and 2nd Shatru Rashi
    iSatru(2) = 2: iSatru1(2) = 7: iSatru2(2) = 10: iSatru3(2) = 11     'Sun
    iSatru(4) = 3: iSatru1(4) = 6  'Mar
    iSatru(5) = 4 'Mer
    iSatru(6) = 2: iSatru1(6) = 3: iSatru2(6) = 6: iSatru3(6) = 7    'Jup
    iSatru(7) = 4: iSatru1(7) = 5  'Ven
    iSatru(8) = 1: iSatru1(8) = 4: iSatru2(8) = 5: iSatru3(8) = 8    'Sat
    '----------------------------------------

    '@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@
    For Z = 2 To 9
        If iRasi(Z) = iUch(Z) Then
            sUchhadi_Avstha(Z) = "Ucha"
        ElseIf iRasi(Z) = iNeech(Z) Then
            sUchhadi_Avstha(Z) = "Neecha"
        ElseIf iRasi(Z) = iSwa(Z) Or iRasi(Z) = iSwa1(Z) Then
            sUchhadi_Avstha(Z) = "Swa"
        ElseIf iRasi(Z) = iMitra(Z) Or iRasi(Z) = iMitra1(Z) Or _
               iRasi(Z) = iMitra2(Z) Or iRasi(Z) = iMitra3(Z) Or _
               iRasi(Z) = iMitra4(Z) Then
            sUchhadi_Avstha(Z) = "Mitra"
        ElseIf iRasi(Z) = iSatru(Z) Or iRasi(Z) = iSatru1(Z) Or _
               iRasi(Z) = iSatru2(Z) Or iRasi(Z) = iSatru3(Z) Then
            sUchhadi_Avstha(Z) = "Satru"
        Else
            sUchhadi_Avstha(Z) = "Sama"
        End If
    Next Z
    '@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@

    Uchadi_Avasthas = "Result stored in array variable sUchhadi_Avastha(10)"
End Function


' VB6: Lagnodya_Kaal_ZST
Public Function Lagnodya_Kaal_ZST(ByVal dJD As Double, _
                            ByVal dLong As Double, _
                            ByVal dLatt As Double, _
                            ByVal Lag_deg As Double, _
                            ByVal dTimeZone As Double, _
                            ByVal sSummerTime As String) As Double

    'PURPOSE: Calculates Ending Zonal Standard Time of required Lagana-degree
    'similarly as we find ending watch-time of required Lagan in Lagan-Sarani of a Panchang.
    
    'Here dJD is for required Date only i.e. without addition of time of day

    Dim dAYx As Double, dBY As Double
    Dim dOA As Double
    
    dY = Lag_deg + Ayanamsa_Calc(dJD)

    'Oblique Ascension
    dAYx = FNAT(0.9174 * FNTN(dY)) + dY - FNAT(FNTN(dY))
    dBY = FNASN(FNTN(dLatt) * FNSN(dAYx) * 0.4338)
    dOA = FNR(dAYx - dBY - 90, 360)

    dX = FNR((36000 + dOA - dLong - 0.98564735 * Int(dJD) - 99.195), 360) / 360.98564735 * 24
    
    
    If sSummerTime = "Y" Then
        dtDate = JD2DT(dJD)
        If DateAndTime.Month(dtDate) > 4 And DateAndTime.Month(dtDate) < 11 Then dSummerTime = -1 Else dSummerTime = 0
    End If
    
    Lagnodya_Kaal_ZST = FNR(dX + dTimeZone + dSummerTime, 24)
    
End Function


' VB6: Godhuli_LagnaTimeZST
Public Function Godhuli_LagnaTimeZST(ByVal dt2Check As Date, _
                            ByVal dLong As Double, _
                            ByVal dLatt As Double, _
                            ByVal dTimeZone As Double, _
                            ByVal sSummerTime As String) As String
    
    'PURPOSE: Calculation of Godhuli Lagna (Muhurta Ganpati, Page 173)
    
    dJD = DT2JDF(dt2Check, 10, dTimeZone, sCountry, sSummerTime) 'Check Time has been taken by me as 10hours throughout Muhurtas.
    
    Call SunRiseSetTimeZST(dJD, dLatt, dLong, dTimeZone, sSummerTime)
    'dSunRiseTime = dData(0)
    'dSunSetTime = dData(1)
    'dJDFsr = dData(2)
    
    'Muhurta Ganpati states in Ch.Vivah-Prakrana, Saloka-253, Page 173. It cancels many ashubh effects but not all.
    '+/- 0.5 ghaties before & after sun's semi-disc appearance.
    'Other view - only 2 ghaties after disappearance of sun's whole disc. While another view says:-
    'In summer after sun's semi-disc appearance, in rainy season after sun's whole disc appearance
    'in winter on start of twilight.
    'I have taken the longest duration i.e. 0.5 ghati before sunset and 2 ghati after sunset
    'Aadhar: Gay ke khuron ki dhooli charon ore vyapat ho jane se kutsit yog nashat ho jate hain
    'Kaya dhooli kuchh rokne ka kaam karti hai?
    
    dX = dSunSetTime - (dSunSetTime - dSunRiseTime) / 30 / 2 'Half ghati
    dY = dSunSetTime + (dSunSetTime - dSunRiseTime) / 30 * 2 '2 ghati
    
    If sSummerTime = "Y" Then
        If DateAndTime.Month(dt2Check) > 4 And DateAndTime.Month(dt2Check) < 11 Then dSummerTime = -1 Else dSummerTime = 0
    End If
    
    'Godhuli lagna time is ZST because Sunrise time/sunset times are in ZST
    Godhuli_LagnaTimeZST = "Godhuli " & Trim(Kla(FNDM(dX))) & " to " & Trim(Kla(FNDM(dY)))
End Function



' VB6: RsiNum2RsiName
Public Function RsiNum2RsiName(ByVal RsiNum As Integer) As String
    RsiNum2RsiName = CStr(Choose(RsiNum, "Mesha", "Vrisha", "Mithuna", "Karka", "Simha", "Kanya", "Tula", "Vrischika", "Dhanu", "Makra", "Kumbha", "Meena"))
End Function



' VB6: PlanetsLongLattDeclRet
Public Function PlanetsLongLattDeclRet(ByVal dJDFx As Double) As Object
    'Dependency dJDFX
    'note: While converting to vb.net, replace Sqr to sqrt
    
    Dim dAry(36) As Double
    Dim dNutationAyan As Double
    Dim dPerihelion(8), dHelioPlt(8) As Double
    '-------------------------------------------
    'Review about DHL and DHL_d???
    
    'Variables - Perturbations of planets
    Dim T, A, J1, J2, J3, J4, J5, J6, J7, J8, PLAN, SA, CA As Double
    Dim SJ3, SJ5, SJ6, SJ7 As Double
    Dim S2J3, S3J8, S2J5, S2J7, S3J7, S4J7, S2J8 As Double
    Dim S3J3, S4J3, S5J7 As Double
    Dim CJ5, CJ3, C2J3, CJ7, C2J7, C3J7, C4J7, C5J7, C4J3, C2J5, C3J3, C2J8, C3J8 As Double
    Dim DML_per, DM_per, DL_per, DR_per, DS_per, DP_per, DA_per As Double
    Dim dR, MAS, DHL_per, DHL As Double 'To review ???
    
    Dim Panchgrahi, Y, Z As Integer
    
    Dim Y_d, YQQ_d, M_d, X_d, XX_d, R_d, H_d, J_d As Double 'Sun
    Dim MM_d, YY_d, dJuliYrNum As Double
    Dim V_d, U_d, WW_d, W_d, TS_d As Double
    Dim dJuliYr, MSNQQ_d, MSAQQ_d, RHUQQ_d, ABBQQ_d, NUTQQ_d, MQQ_d As Double
    Dim XQQ_d, XLQQ_d, MMQQ_d, XXQQ_d, DLQQ_d As Double
    Dim PSLQQ_d, VQQ_d, QVQQ_d, PSVQQ_d, QJQQ_d, PSJQQ_d, QMQQ_d, PSMQQ_d, QCQQ_d, PSCQQ_d As Double
    Dim DRVQQ_d, DRJQQ_d, DRCQQ_d, DRQQ_d As Double
    
    Dim M1X_d(8), dM1X(8), MAP(8) As Double, TPI As Double
    
    'Elements of Planets
    Dim M1_d, M2_d, M3_d As Double
    Dim P_d, P1_d, P2_d, P3_d As Double
    Dim K_d, K1_d, K2_d, K3_d As Double
    Dim L_d, L1_d, L2_d, L3_d As Double
    Dim N_d, N1_d, N2_d, N3_d As Double
    Dim Q_d, O_d As Double
    
    Dim dRahuMean As Double
    '--------------------------------
    
    'GENERAL ASSIGNMENTS
    For Z = 1 To 10
        sPltNam(Z) = CStr(Choose(Z, "ASC", "SUN", "MON", "MAR", "MER", "JUP", "VEN", "SAT", "RAH", "KET"))
    Next Z
    '-------------------------------------------
    
    'Correction of Delta-T in Time
    dJDFx = Correction_Delta_T(dJDFx)
    '-------------------------------------------
    
    'KEPLER:
    'Dependency: dJDFx
    
    'Longitude of Rahu(Accurate Mean Rahu is re-calculated at the end of 7 planets)
    dRahuMean = FNR((259.2097527 - 1934.138634 * dJDFx / 36525!), 360) + 7.48 / 3600 * (dJDFx / 36525) ^ 2
    
    dAyanamsa = 22.462056 + dJDFx / 26163.259 - 17.23 / 3600 * FNSN(dRahuMean) + _
                0.21 / 3600 * FNSN(2 * dRahuMean) - 3.142 / 3600
    '===================================================================================
    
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
    '??? There is an error worth consideration in function named FNTGR (which is used by FNDG). If we write as:-
    'Public Function FNTGR(ByVal dX As Double) As Integer, it gives error being more than integer value i.e. >32727...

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

    '===================================================================================

    'Mean anamoly of Sun
    M_d = FNFR(2.994397 + dJDFx / 365.25964) * 360
    MM_d = M_d   'Sun's Mean anomaly

    'Process of Geocentric Sun's true long.
    X_d = 1.9142998 * FNSN(M_d) + FNSN(2 * M_d) / 50.0290666 + FNSN(3 * M_d) / 3455.396
    XX_d = X_d    'Sayan Sun's True longitude
    'Above values are used in calculation of Panch-Grahi
    dPlt(2) = FNR(Y_d, 360)
    '===================================================================================
    
    'Complete CALCULATION OF SUN using code of Neo-Ephemeris
    ' MUST use dJDFx (the argument), not global dJDF — otherwise Sun gati is always ~0
    ' when PlanetsLongLattDeclRet is called for jd±1 / jd±0.5 (daily motion).
    sX = LBR_For_Earth_or_Sun(dJDFx + 2415019.5R, "S")
    dPlt(2) = Mid(sX, 1, InStr(sX, "|") - 1)
    '-----------------------------------------------------------------------------------

    
    'CALCULATION OF MOON
    'Uses dJDFX, ABBQQ_d, NUTQQ_d and outputs Moon's Long.
    Dim T_mn, DJD_mn, T2_mn, M1_mn, M2_mn, M3_mn, M4_mn, M5_mn, M6_mn As Double
    Dim LD_mn, MS_mn, MD_mn, DE_mn, F_mn, N_mn, A_mn, SA_mn, SN_mn As Double
    Dim B_mn, SB_mn, C_mn, SC_mn, E_mn, E2_mn As Double
    Dim L_mn, LAM_mn, TPI_mn As Double
    
    T_mn = (dJDFx - 0.5) / 36525 'T is Julian Days in Years. -0.5 for Duffet & Nautical Panchang.
    DJD_mn = dJDFx - 0.5
    T2_mn = T_mn * T_mn
    
    M1_mn = 27.32158213
    M2_mn = 365.2596407
    M3_mn = 27.55455094
    M4_mn = 29.53058868
    M5_mn = 27.21222039
    M6_mn = 6798.363307
    
    M1_mn = DJD_mn / M1_mn
    M2_mn = DJD_mn / M2_mn
    M3_mn = DJD_mn / M3_mn
    M4_mn = DJD_mn / M4_mn
    M5_mn = DJD_mn / M5_mn
    M6_mn = DJD_mn / M6_mn
    
    M1_mn = 360 * (M1_mn - Int(M1_mn))
    M2_mn = 360 * (M2_mn - Int(M2_mn))
    M3_mn = 360 * (M3_mn - Int(M3_mn))
    M4_mn = 360 * (M4_mn - Int(M4_mn))
    M5_mn = 360 * (M5_mn - Int(M5_mn))
    M6_mn = 360 * (M6_mn - Int(M6_mn))
    
    LD_mn = 270.434164 + M1_mn - (0.001133 - 0.0000019 * T_mn) * T2_mn
    MS_mn = 358.475833 + M2_mn - (0.00015 + 0.0000033 * T_mn) * T2_mn
    MD_mn = 296.104608 + M3_mn + (0.009192 + 0.0000144 * T_mn) * T2_mn
    DE_mn = 350.737486 + M4_mn - (0.001436 - 0.0000019 * T_mn) * T2_mn
    F_mn = 11.250889 + M5_mn - (0.003211 + 0.0000003 * T_mn) * T2_mn
    N_mn = 259.183275 - M6_mn + (0.002078 + 0.000022 * T_mn) * T2_mn
    A_mn = FNRAD(51.2 + 20.2 * T_mn)
    SA_mn = Math.Sin(A_mn)
    SN_mn = Math.Sin(FNRAD(N_mn))
    
    B_mn = 346.56 + (132.87 - 0.0091731 * T_mn) * T_mn
    SB_mn = 0.003964 * Math.Sin(FNRAD(B_mn))
    C_mn = FNRAD(N_mn + 275.05 - 2.3 * T_mn)
    SC_mn = Math.Sin(C_mn)
    LD_mn = LD_mn + 0.000233 * SA_mn + SB_mn + 0.001964 * SN_mn
    MS_mn = MS_mn - 0.001778 * SA_mn
    MD_mn = MD_mn + 0.000817 * SA_mn + SB_mn + 0.002541 * SN_mn
    F_mn = F_mn + SB_mn - 0.024691 * SN_mn - 0.004328 * SC_mn
    DE_mn = DE_mn + 0.002011 * SA_mn + SB_mn + 0.001964 * SN_mn
    E_mn = 1 - (0.002495 + 0.00000752 * T_mn) * T_mn
    E2_mn = E_mn * E_mn
    LD_mn = FNRAD(LD_mn)
    MS_mn = FNRAD(MS_mn)
    N_mn = FNRAD(N_mn)
    DE_mn = FNRAD(DE_mn)
    F_mn = FNRAD(F_mn)
    MD_mn = FNRAD(MD_mn)
    
    L_mn = 6.28875 * Math.Sin(MD_mn)
    L_mn = L_mn + 1.274018 * Math.Sin(2 * DE_mn - MD_mn)
    L_mn = L_mn + 0.658309 * Math.Sin(2 * DE_mn)
    L_mn = L_mn + 0.213616 * Math.Sin(2 * MD_mn) - E_mn * 0.185596 * Math.Sin(MS_mn)
    L_mn = L_mn - 0.114336 * Math.Sin(2 * F_mn)
    L_mn = L_mn + 0.058793 * Math.Sin(2 * (DE_mn - MD_mn))
    L_mn = L_mn + 0.057212 * E_mn * Math.Sin(2 * DE_mn - MS_mn - MD_mn)
    L_mn = L_mn + 0.05332 * Math.Sin(2 * DE_mn + MD_mn)
    L_mn = L_mn + 0.045874 * E_mn * Math.Sin(2 * DE_mn - MS_mn)
    L_mn = L_mn + 0.041024 * E_mn * Math.Sin(MD_mn - MS_mn)
    L_mn = L_mn - 0.034718 * Math.Sin(DE_mn)
    L_mn = L_mn - E_mn * 0.030465 * Math.Sin(MS_mn + MD_mn)
    L_mn = L_mn + 0.015326 * Math.Sin(2 * (DE_mn - F_mn))
    L_mn = L_mn - 0.012528 * Math.Sin(2 * F_mn + MD_mn)
    L_mn = L_mn - 0.01098 * Math.Sin(F_mn - MD_mn)
    L_mn = L_mn + 0.010674 * Math.Sin(4 * DE_mn - MD_mn)
    L_mn = L_mn + 0.010034 * Math.Sin(3 * MD_mn)
    L_mn = L_mn + 0.008548 * Math.Sin(4 * DE_mn - 2 * MD_mn)
    L_mn = L_mn - E_mn * 0.00791 * Math.Sin(MS_mn - MD_mn + 2 * DE_mn)
    L_mn = L_mn - E_mn * 0.006783 * Math.Sin(2 * DE_mn + MS_mn)
    L_mn = L_mn + 0.005162 * Math.Sin(MD_mn - DE_mn) + E_mn * 0.005 * Math.Sin(MS_mn + DE_mn)
    L_mn = L_mn + 0.003862 * Math.Sin(4 * DE_mn)
    L_mn = L_mn + E_mn * 0.004049 * Math.Sin(MD_mn - MS_mn + 2 * DE_mn)
    L_mn = L_mn + 0.003996 * Math.Sin(2 * (MD_mn + DE_mn))
    L_mn = L_mn + 0.003665 * Math.Sin(2 * DE_mn - 3 * MD_mn)
    L_mn = L_mn + E_mn * 0.002695 * Math.Sin(2 * MD_mn - MS_mn)
    L_mn = L_mn + 0.002602 * Math.Sin(MD_mn - 2 * (F_mn + DE_mn))
    L_mn = L_mn + E_mn * 0.002396 * Math.Sin(2 * (DE_mn - MD_mn) - MS_mn)
    L_mn = L_mn - 0.002349 * Math.Sin(MD_mn + DE_mn)
    L_mn = L_mn + E2_mn * 0.002249 * Math.Sin(2 * (DE_mn - MS_mn))
    L_mn = L_mn - E_mn * 0.002125 * Math.Sin(2 * MD_mn + MS_mn)
    L_mn = L_mn - E2_mn * 0.002079 * Math.Sin(2 * MS_mn) + E2_mn * 0.002059 * Math.Sin(2 * (DE_mn - MS_mn) - MD_mn)
    L_mn = L_mn - 0.001773 * Math.Sin(MD_mn + 2 * (DE_mn - F_mn))
    L_mn = L_mn - 0.001595 * Math.Sin(2 * (F_mn + DE_mn))
    L_mn = L_mn + E_mn * 0.00122 * Math.Sin(4 * DE_mn - MS_mn - MD_mn)
    L_mn = L_mn - 0.00111 * Math.Sin(2 * (MD_mn + F_mn))
    L_mn = L_mn + 0.000892 * Math.Sin(MD_mn - 3 * DE_mn)
    L_mn = L_mn - E_mn * 0.000811 * Math.Sin(MS_mn + MD_mn + 2 * DE_mn)
    L_mn = L_mn + E_mn * 0.000761 * Math.Sin(4 * DE_mn - MS_mn - 2 * MD_mn)
    L_mn = L_mn + E2_mn * 0.000704 * Math.Sin(MD_mn - 2 * (MS_mn + DE_mn))
    L_mn = L_mn + E_mn * 0.000693 * Math.Sin(MS_mn - 2 * (MD_mn - DE_mn))
    L_mn = L_mn + E_mn * 0.000598 * Math.Sin(2 * (DE_mn - F_mn) - MS_mn)
    L_mn = L_mn + 0.00055 * Math.Sin(MD_mn + 4 * DE_mn)
    L_mn = L_mn + 0.000538 * Math.Sin(4 * MD_mn)
    L_mn = L_mn + E_mn * 0.000521 * Math.Sin(4 * DE_mn - MS_mn)
    L_mn = L_mn + 0.000486 * Math.Sin(2 * MD_mn - DE_mn)
    L_mn = L_mn + E2_mn * 0.000717 * Math.Sin(MD_mn - 2 * MS_mn)
    
    LAM_mn = LD_mn + FNRAD(L_mn)
    TPI_mn = 6.283185308
    
    Do While LAM_mn < 0
        LAM_mn = LAM_mn + TPI_mn
    Loop
    
    Do While LAM_mn > TPI_mn
        LAM_mn = LAM_mn - TPI_mn
    Loop
    
    dPlt(3) = FNR(LAM_mn * 360 / TPI_mn + ABBQQ_d + NUTQQ_d, 360)
    dPlt(3) = FNR(dPlt(3), 360) 'Longitude of Sayan Moon
    '-------------------End of Moon Calculation---------------------------
    
    'For Panchang etc., longitude of only Sun and/or Moon is required.
    If bCalcSunMonOnly = True Then
        dPlt(2) = FNR(dPlt(2) - dAyanamsa, 360)
        dPlt(3) = FNR(dPlt(3) - dAyanamsa, 360)
        
        GoTo CalcSunMonOnly
    End If
    '===================================================================================
    
    'KEY ELEMENTS TO CALCULATE PANCH-GRAHI
    'Sun Earth distance in Au units.
    R_d = 0.99972091 / (1 + 0.016706 * FNCS(MM_d + XX_d)) + DRQQ_d
    
    H_d = Y_d
    J_d = R_d
    
    'dJD in centuries
    dJuliYrNum = (dJDFx - 0.5) / 36525
    '(dJDFx converted for use of Peter Duffett Smith instead of Nautical almanac)
    
    '@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@
    For Panchgrahi = 1 To 5
    
        Select Case Panchgrahi
            'Processing Elements of Panch-Grahi
            Case 1 'Mars
                'THESE EXPRESSIONS ARE:-
                '1.M_d=Mean Anomaly of planet i.e. Mean Planet (-) Mean Perihelion
                M_d = 293.737334: M1_d = 53.17137642: M2_d = 0.0003107: M3_d = 0
                '2.P_d=Longitude of Perihelion (Perigee in case of Moon) or Shighroch
                P_d = 334.218203: P1_d = 1.8407584: P2_d = 0.0001299: P3_d = -0.00000119
                '3.K_d=Eccentricity of orbit
                K_d = 0.0933129: K1_d = 0.000092064: K2_d = 0.000000077: K3_d = 0
                '4.L_d=Inclination of Orbit
                L_d = 1.850333: L1_d = -0.000675: L2_d = 0.0000126: L3_d = 0
                '5.N_d=Longitude of ascending node of orbit
                N_d = 48.786442: N1_d = 0.7709917: N2_d = -0.0000014: N3_d = -0.00000533
                '6.Q_d=mean distance from the Sun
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
                L_d = 2.4938056: L1_d = -0.0039189: L2_d = -0.00001549: L3_d = 0.00000004
                N_d = 112.790414: N1_d = 0.8731951: N2_d = -0.00015218: N3_d = -0.00000531
                Q_d = 9.554747: sTxt = "Saturn"
        End Select
    
        'M_d = Mean Heliocentric planet (-) Mean Perihelion
        M_d = (M_d - P_d) + dJuliYrNum * (360 * M1_d - P1_d) + dJuliYrNum * dJuliYrNum * (M2_d - P2_d) + dJuliYrNum * dJuliYrNum * dJuliYrNum * (M3_d - P3_d)
        M1X_d(Panchgrahi) = M_d
        '-----------------------------------------------------
    
        'This is Mean Helio Planet (-) Mean Node
        P_d = (P_d - N_d) + dJuliYrNum * (P1_d - N1_d) + dJuliYrNum * dJuliYrNum * (P2_d - N2_d) + dJuliYrNum * dJuliYrNum * dJuliYrNum * (P3_d - N3_d)
        '-----------------------------------------------------
    
        'Longitude of ascending node of orbit
        N_d = N_d + N1_d * dJuliYrNum + N2_d * dJuliYrNum * dJuliYrNum + N3_d * dJuliYrNum * dJuliYrNum * dJuliYrNum
        '=============================================================
        '???JS
        'Heliocentric Mean longitudes of planets (P_d + N_d)
        dHelioPlt(Panchgrahi + 3) = FNQ(FNR(P_d + N_d - dAyanamsa, 360))
        'Comparison with Lahiri Ephemeris 1.1.1997,5.29/Page44
    
        'Mean Perihelion = P_d + N_d - M_d
        dPerihelion(Panchgrahi + 3) = FNQ(FNR(P_d + N_d - M_d - dAyanamsa, 360))
    
        'Longitude of Mean Planets. Almost tallies with Lahiri Ephemeris 1997
        dMeanPlanet(Panchgrahi + 3) = FNQ(FNR(M_d + P_d + N_d - dAyanamsa, 360))
        '=============================================================
    
        'Eccentricity of planets. Almost tallies with Lahiri Ephemeris 1997
        K_d = K_d + K1_d * dJuliYrNum + K2_d * dJuliYrNum * dJuliYrNum + K3_d * dJuliYrNum * dJuliYrNum * dJuliYrNum
    
        'Inclination of Orbit. Almost tallies with Lahiri Ephemeris 1997
        L_d = L_d + L1_d * dJuliYrNum + L2_d * dJuliYrNum * dJuliYrNum + L3_d * dJuliYrNum * dJuliYrNum * dJuliYrNum
        '-----------------------------------------------------
    
        MAP(1) = M1X_d(2)
        MAP(2) = M1X_d(4)
        MAP(3) = M1X_d(1)
        MAP(4) = M1X_d(3)
        MAP(5) = M1X_d(5)
        '===================================================================================
    
        'PERTURBATIONS
        DL_per = 0
        DML_per = 0
        DM_per = 0
        DHL_per = 0
        DA_per = 0
        DR_per = 0
        DS_per = 0
        '--------------------------------
    
        'PERTURBATIONS FOR PANCH-GRAHI.
        Select Case Panchgrahi
            Case 1 'Mars
                'Perturbations for Mars
                A = 3 * MAP(4) - 8 * MAP(3) + 4 * MAS
                SA = Math.Sin(A): CA = Math.Cos(A)
                DML_per = -1 * (0.01133 * SA + 0.00933 * CA)
                DML_per = FNRAD(DML_per)
                DM_per = DML_per
    
                DL_per = 0.00705 * Math.Cos(MAP(4) - MAP(3) - 0.85448)
                DL_per = DL_per + 0.00607 * Math.Cos(2 * MAP(4) - MAP(3) - 3.2873)
                DL_per = DL_per + 0.00445 * Math.Cos(2 * MAP(4) - 2 * MAP(3) - 3.3492)
                DL_per = DL_per + 0.00388 * Math.Cos(MAS - 2 * MAP(3) + 0.35771)
                DL_per = DL_per + 0.00238 * Math.Cos(MAS - MAP(3) + 0.61256)
                DL_per = DL_per + 0.00204 * Math.Cos(2 * MAS - 3 * MAP(3) + 2.7688)
                DL_per = DL_per + 0.00177 * Math.Cos(3 * MAP(3) - MAP(2) - 1.0053)
                DL_per = DL_per + 0.00136 * Math.Cos(2 * MAS - 4 * MAP(3) + 2.6894)
                DL_per = DL_per + 0.00104 * Math.Cos(MAP(4) + 0.30749)
    
                DR_per = 0.000053227 * Math.Cos(MAP(4) - MAP(3) + 0.771864)
                DR_per = DR_per + 0.000050989 * Math.Cos(2 * MAP(4) - 2 * MAP(3) - 1.77997)
                DR_per = DR_per + 0.000038278 * Math.Cos(2 * MAP(4) - MAP(3) - 1.71617)
                DR_per = DR_per + 0.000015996 * Math.Cos(MAS - MAP(3) - 0.969618)
                DR_per = DR_per + 0.000014764 * Math.Cos(2 * MAS - 3 * MAP(3) + 1.16768)
                DR_per = DR_per + 0.000008966 * Math.Cos(MAP(4) - 2 * MAP(3) + 0.761225)
                DR_per = DR_per + 0.000007914 * Math.Cos(3 * MAP(4) - 2 * MAP(3) - 2.43887)
                DR_per = DR_per + 0.000007004 * Math.Cos(2 * MAP(4) - 3 * MAP(3) - 1.79573)
                DR_per = DR_per + 0.00000662 * Math.Cos(MAS - 2 * MAP(3) + 1.97575)
                DR_per = DR_per + 0.00000493 * Math.Cos(3 * MAP(4) - 3 * MAP(3) - 1.33069)
                DR_per = DR_per + 0.000004693 * Math.Cos(3 * MAS - 5 * MAP(3) + 3.32665)
                DR_per = DR_per + 0.000004571 * Math.Cos(2 * MAS - 4 * MAP(3) + 4.27086)
                DR_per = DR_per + 0.000004409 * Math.Cos(3 * MAP(4) - MAP(3) - 2.02158)
    
            Case 2 'Mercury
    
                'Perturbations FOR MERCURY
                DL_per = 0.00204 * Math.Cos(5 * MAP(2) - 2 * MAP(1) + 0.21328)
                DL_per = DL_per + 0.00103 * Math.Cos(2 * MAP(2) - MAP(1) - 2.8046)
                DL_per = DL_per + 0.00091 * Math.Cos(2 * MAP(4) - MAP(1) - 0.64582)
                DL_per = DL_per + 0.00078 * Math.Cos(5 * MAP(2) - 3 * MAP(1) + 0.17692)
    
                DR_per = 0.000007525 * Math.Cos(2 * MAP(4) - MAP(1) + 0.925251)
                DR_per = DR_per + 0.000006802 * Math.Cos(5 * MAP(2) - 3 * MAP(1) - 4.53642)
                DR_per = DR_per + 0.000005457 * Math.Cos(2 * MAP(2) - 2 * MAP(1) - 1.24246)
                DR_per = DR_per + 0.000003569 * Math.Cos(5 * MAP(2) - MAP(1) - 1.35699)
                'compared
    
            Case 3 'Jupiter
                'Perturbations for Jupiter ----------------------------
    
                '------------------------ Guru and Shani ----------------------------
                'Common Code starts which is used to Calculate Jupiter and Shani
                T = dJDFx / 36525
                PLAN = ((-0.0000000017 * T - 0.0000004676) * T + 0.00016418) * T + 0.04833475
                TPI = 6.2831853072
    
                J1 = T / 5 + 0.1
                J2 = FNUNW(4.14473 + 52.9691 * T)
                J3 = FNUNW(4.641118 + 21.32991 * T)
                J4 = FNUNW(4.250177 + 7.478172 * T)
                J5 = 5 * J3 - 2 * J2
                J6 = 2 * J2 - 6 * J3 + 3 * J4
                J7 = J3 - J2
    
                SJ3 = Math.Sin(J3)
                CJ3 = Math.Cos(J3)
                S2J3 = Math.Sin(2 * J3)
                C2J3 = Math.Cos(2 * J3)
                SJ5 = Math.Sin(J5)
                CJ5 = Math.Cos(J5)
                S2J5 = Math.Sin(2 * J5)
                SJ6 = Math.Sin(J6)
                SJ7 = Math.Sin(J7)
                CJ7 = Math.Cos(J7)
                S2J7 = Math.Sin(2 * J7)
                C2J7 = Math.Cos(2 * J7)
                S3J7 = Math.Sin(3 * J7)
                C3J7 = Math.Cos(3 * J7)
                S4J7 = Math.Sin(4 * J7)
                C4J7 = Math.Cos(4 * J7)
                C5J7 = Math.Cos(5 * J7)
                'Common Code ends which is used to Calculate Jupiter and Shani
    
                DML_per = (0.331364 - (0.010281 + 0.004692 * J1) * J1) * SJ5
                DML_per = DML_per + (0.003228 - (0.064436 - 0.002075 * J1) * J1) * CJ5
                DML_per = DML_per - (0.003083 + (0.000275 - 0.000489 * J1) * J1) * S2J5
                DML_per = DML_per + 0.002472 * SJ6 + 0.013619 * SJ7
                DML_per = DML_per + 0.018472 * S2J7 + 0.006717 * S3J7
                DML_per = DML_per + 0.002775 * S4J7 + 0.006417 * S2J7 * SJ3
                DML_per = DML_per + (0.007275 - 0.001253 * J1) * SJ7 * SJ3
                DML_per = DML_per + 0.002439 * S3J7 * SJ3
                DML_per = DML_per - (0.035681 + 0.001208 * J1) * SJ7 * CJ3
                DML_per = DML_per - 0.003767 * C2J7 * SJ3
                DML_per = DML_per - (0.033839 + 0.001125 * J1) * CJ7 * SJ3
                DML_per = DML_per - 0.004261 * S2J7 * CJ3
                DML_per = DML_per + (0.001161 * J1 - 0.006333) * CJ7 * CJ3
                DML_per = DML_per + 0.002178 * CJ3 - 0.006675 * C2J7 * CJ3
                DML_per = DML_per - 0.002664 * C3J7 * CJ3 - 0.002572 * SJ7 * S2J3
                DML_per = DML_per - 0.003567 * S2J7 * S2J3 + 0.002094 * CJ7 * C2J3
                DML_per = DML_per + 0.003342 * C2J7 * C2J3
                DML_per = FNRAD(DML_per)
    
                DS_per = (3606 + (130 - 43 * J1) * J1) * SJ5
                DS_per = DS_per + (1289 - 580 * J1) * CJ5 - 6764 * SJ7 * SJ3
                DS_per = DS_per - 1110 * S2J7 * SJ3 - 224 * S3J7 - SJ3 - 204 * SJ3
                DS_per = DS_per + (1284 + 116 * J1) * CJ7 * SJ3 + 188 * C2J7 * SJ3
                DS_per = DS_per + (1460 + 130 * J1) * SJ7 * CJ3 + 224 * S2J7 * CJ3
                DS_per = DS_per - 817 * CJ3 + 6074 * CJ3 * CJ7 + 992 * C2J7 * CJ3
                DS_per = DS_per + 508 * C3J7 * CJ3 + 230 * C4J7 * CJ3 + 108 * C5J7 * CJ3
                DS_per = DS_per - (956 + 73 * J1) * SJ7 * S2J3 + 448 * S2J7 * S2J3
                DS_per = DS_per + 137 * S3J7 * S2J3 + (108 * J1 - 997) * CJ7 * S2J3
                DS_per = DS_per + 480 * C2J7 * S2J3 + 148 * C3J7 * S2J3
                DS_per = DS_per + (99 * J1 - 956) * SJ7 * C2J3 + 490 * S2J7 * C2J3
                DS_per = DS_per + 158 * S3J7 * C2J3 + 179 * C2J3
                DS_per = DS_per + (1024 + 75 * J1) * CJ7 * C2J3 - 437 * C2J7 * C2J3
                DS_per = DS_per - 132 * C3J7 * C2J3
                DS_per = DS_per * 0.0000001
    
                DP_per = (0.007192 - 0.003147 * J1) * SJ5
                DP_per = DP_per - 0.004344 * SJ3
                DP_per = DP_per + (J1 * (0.000197 * J1 - 0.000675) - 0.020428) * CJ5
                DP_per = DP_per + 0.034036 * CJ7 * SJ3
                DP_per = DP_per + (0.007269 + 0.000672 * J1) * SJ7 * SJ3
                DP_per = DP_per + 0.005614 * C2J7 * SJ3 + 0.002964 * C3J7 * SJ3
                DP_per = DP_per + 0.037761 * SJ7 * CJ3 + 0.006158 * S2J7 * CJ3
                DP_per = DP_per - 0.006603 * CJ7 * CJ3 - 0.005356 * SJ7 * S2J3
                DP_per = DP_per + 0.002722 * S2J7 * S2J3 + 0.004483 * CJ7 * S2J3
                DP_per = DP_per - 0.002642 * C2J7 * S2J3 + 0.004403 * SJ7 * C2J3
                DP_per = DP_per - 0.002536 * S2J7 * C2J3 + 0.005547 * CJ7 * C2J3
                DP_per = DP_per - 0.002689 * C2J7 * C2J3
    
                DM_per = DML_per - FNRAD(DP_per) / PLAN
                DA_per = 205 * CJ7 - 263 * CJ5 + 693 * C2J7 + 312 * C3J7
                DA_per = DA_per + 147 * C4J7 + 299 * SJ7 * SJ3 + 181 * C2J7 * SJ3
                DA_per = DA_per + 204 * S2J7 * CJ3 + 111 * S3J7 * CJ3 - 337 * CJ7 * CJ3
                DA_per = DA_per - 111 * C2J7 * CJ3
                DA_per = DA_per * 0.000001
    
            Case 4 'Venus
    
                'Perturbations of VENUS
                DML_per = 0.00077 * Math.Sin(4.1406 + T * 2.6227) 'T=jd in centuries.
                DML_per = FNRAD(DML_per)
                DM_per = DML_per
    
                DL_per = 0.00313 * Math.Cos(2 * MAS - 2 * MAP(2) - 2.587)
                DL_per = DL_per + 0.00198 * Math.Cos(3 * MAS - 3 * MAP(2) + 0.044768)
                DL_per = DL_per + 0.00136 * Math.Cos(MAS - MAP(2) - 2.0788)
                DL_per = DL_per + 0.00096 * Math.Cos(3 * MAS - 2 * MAP(2) - 2.3721)
                DL_per = DL_per + 0.00082 * Math.Cos(MAP(4) - MAP(2) - 3.6318)
    
                DR_per = 0.000022501 * Math.Cos(2 * MAS - 2 * MAP(2) - 1.01592)
                DR_per = DR_per + 0.000019045 * Math.Cos(3 * MAS - 3 * MAP(2) + 1.61577)
                DR_per = DR_per + 0.000006887 * Math.Cos(MAP(4) - MAP(2) - 2.06106)
                DR_per = DR_per + 0.000005172 * Math.Cos(MAS - MAP(2) - 0.508065)
                DR_per = DR_per + 0.00000362 * Math.Cos(5 * MAS - 4 * MAP(2) - 1.81877)
                DR_per = DR_per + 0.000003283 * Math.Cos(4 * MAS - 4 * MAP(2) + 1.10851)
                DR_per = DR_per + 0.000003074 * Math.Cos(2 * MAP(4) - 2 * MAP(2) - 0.962846)
    
            Case 5 'Saturn
    
                'Common Code for Jupiter & Saturn starts from here.
                T = dJDFx / 36525
                TPI = 6.2831853072
    
                J1 = T / 5 + 0.1
                J2 = FNUNW(4.14473 + 52.9691 * T)
                J3 = FNUNW(4.641118 + 21.32991 * T)
                J4 = FNUNW(4.250177 + 7.478172 * T)
                J5 = 5 * J3 - 2 * J2
                J6 = 2 * J2 - 6 * J3 + 3 * J4
                J7 = J3 - J2
    
                SJ3 = Math.Sin(J3)
                CJ3 = Math.Cos(J3)
                S2J3 = Math.Sin(2 * J3)
                C2J3 = Math.Cos(2 * J3)
                SJ5 = Math.Sin(J5)
                CJ5 = Math.Cos(J5)
                S2J5 = Math.Sin(2 * J5)
                SJ6 = Math.Sin(J6)
                SJ7 = Math.Sin(J7)
                CJ7 = Math.Cos(J7)
                S2J7 = Math.Sin(2 * J7)
                C2J7 = Math.Cos(2 * J7)
                S3J7 = Math.Sin(3 * J7)
                C3J7 = Math.Cos(3 * J7)
                S4J7 = Math.Sin(4 * J7)
                C4J7 = Math.Cos(4 * J7)
                C5J7 = Math.Cos(5 * J7)
                'Common Code ends which is used to Calculate Jupiter and Shani
    
                PLAN = ((0.00000000074 * T - 0.000000728) * T - 0.0003455) * T + 0.05589232
    
                S3J3 = Math.Sin(3 * J3)
                C3J3 = Math.Cos(3 * J3)
                S4J3 = Math.Sin(4 * J3)
                C4J3 = Math.Cos(4 * J3)
                C2J5 = Math.Cos(2 * J5)
                S5J7 = Math.Sin(5 * J7)
                J8 = J4 - J3
                S2J8 = Math.Sin(2 * J8)
                C2J8 = Math.Cos(2 * J8)
                S3J8 = Math.Sin(3 * J8)
                C3J8 = Math.Cos(3 * J8)
    
                DML_per = 0.007581 * S2J5 - 0.007986 * SJ6
                DML_per = DML_per - 0.148811 * SJ7 - 0.040786 * S2J7
                DML_per = DML_per - (0.814181 - (0.01815 - 0.016714 * J1) * J1) * SJ5
                DML_per = DML_per - (0.010497 - (0.160906 - 0.0041 * J1) * J1) * CJ5 - 0.015208 * S3J7 - 0.006339 * S4J7
                'DML_per = DML_per * CJ5 - 0.015208 * S3J7 - 0.006339 * S4J7
                DML_per = DML_per - 0.006244 * SJ3 - 0.0165 * S2J7 * SJ3
                DML_per = DML_per + (0.008931 + 0.002728 * J1) * SJ7 * SJ3
                DML_per = DML_per - 0.005775 * S3J7 * SJ3
                DML_per = DML_per + (0.081344 + 0.003206 * J1) * CJ7 * SJ3
                DML_per = DML_per + 0.015019 * C2J7 * SJ3
                DML_per = DML_per + (0.085581 + 0.002494 * J1) * SJ7 * CJ3
                DML_per = DML_per + 0.014394 * C2J7 * CJ3
                DML_per = DML_per + (0.025328 - 0.003117 * J1) * CJ7 * CJ3
                DML_per = DML_per + 0.006319 * C3J7 * CJ3 + 0.006369 * SJ7 * S2J3
                DML_per = DML_per + 0.009156 * S2J7 * S2J3 + 0.007525 * S3J8 * S2J3
                DML_per = DML_per - 0.005236 * CJ7 * C2J3 - 0.007736 * C2J7 * C2J3
                DML_per = DML_per - 0.007528 * C3J8 * C2J3
                DML_per = FNRAD(DML_per)
    
                DS_per = (-7927 + (2548 + 91 * J1) * J1) * SJ5
                DS_per = DS_per + (13381 + (1226 - 253 * J1) * J1) * CJ5
                DS_per = DS_per + (248 - 121 * J1) * S2J5
                DS_per = DS_per - (305 + 91 * J1) * C2J5 + 412 * S2J7
                DS_per = DS_per + 12415 * SJ3 + (390 - 617 * J1) * SJ7 * SJ3
                DS_per = DS_per + (165 - 204 * J1) * S2J7 * SJ3
                DS_per = DS_per + 26599 * CJ7 * SJ3 - 4687 * C2J7 * SJ3
                DS_per = DS_per - 1870 * C3J7 * SJ3 - 821 * C4J7 * SJ3
                DS_per = DS_per - 377 * C5J7 * SJ3 + 497 * C2J8 * SJ3
                DS_per = DS_per + (163 - 611 * J1) * CJ3 - 12696 * SJ7 * CJ3
                DS_per = DS_per - 4200 * S2J7 * CJ3 - 1503 * S3J7 * CJ3
                DS_per = DS_per - 619 * S4J7 * CJ3 - 268 * S5J7 * CJ3
                DS_per = DS_per - (282 + 1306 * J1) * CJ7 * CJ3
                DS_per = DS_per + (-86 + 230 * J1) * C2J7 * CJ3
                DS_per = DS_per + 461 * S2J8 + CJ3 - 350 * S2J3
                DS_per = DS_per + (2211 - 286 * J1) * SJ7 * S2J3
                DS_per = DS_per - 2208 * S2J7 * S2J3 - 568 * S3J7 * S2J3
                DS_per = DS_per - 346 * S4J7 * S2J3 - (2780 + 222 * J1) * CJ7 * S2J3
                DS_per = DS_per + (2022 + 263 * J1) * C2J7 * S2J3 + 248 * C3J7 * S2J3
                DS_per = DS_per + 242 * S3J8 * S2J3 + 467 * C3J8 * S2J3 - 490 * C2J3
                DS_per = DS_per - (2842 - 279 * J1) * SJ7 * C2J3
                DS_per = DS_per + (128 + 226 * J1) * S2J7 * C2J3 + 224 * S3J7 * C2J3
                DS_per = DS_per + (-1594 + 282 * J1) * CJ7 * C2J3
                DS_per = DS_per + (2162 - 207 * J1) * C2J7 * C2J3
                DS_per = DS_per + 561 * C3J7 * C2J3 + 343 * C4J7 * C2J3
                DS_per = DS_per + 469 * S3J8 * C2J3 - 242 * C3J8 * C2J3
                DS_per = DS_per - 205 * SJ7 * S3J3 + 262 * S3J7 * S3J3 + 208 * CJ7 * C3J3
                DS_per = DS_per - 271 * C3J7 * C3J3 - 382 * C3J7 * S4J3 - 376 * S3J7 * C4J3
                DS_per = DS_per * 0.0000001
    
                DA_per = 572 * SJ5 - 1590 * S2J7 * CJ3 + 2933 * CJ5
                DA_per = DA_per - 647 * S3J7 * CJ3 + 33629! * CJ7 - 344 * S4J7 * CJ3
                DA_per = DA_per - 3081 * C2J7 + 2885 * CJ7 * CJ3 - 1423 * C3J7
                DA_per = DA_per + (2172 + 102 * J1) * C2J7 * CJ3 - 671 * C4J7
                DA_per = DA_per + 296 * C3J7 * CJ3 - 320 * C5J7 - 267 * S2J7 * S2J3
                DA_per = DA_per + 1098 * SJ3 - 778 * CJ7 * S2J3 - 2812 * SJ7 * SJ3
                DA_per = DA_per + 495 * C2J7 * S2J3 + 688 * S2J7 * SJ3
                DA_per = DA_per + 250 * C3J7 * S2J3 - 393 * S3J7 * SJ3
                DA_per = DA_per - 856 * SJ7 * C2J3 - 228 * S4J7 * SJ3 + 441 * S2J7 * C2J3
                DA_per = DA_per + 2138 * CJ7 * SJ3 + 296 * C2J7 * C2J3 - 999 * C2J7 * SJ3
                DA_per = DA_per + 211 * C3J7 * C2J3 - 642 * C3J7 * SJ3 - 427 * SJ7 * S3J3
                DA_per = DA_per - 325 * C4J7 * SJ3 + 398 * S3J7 * S3J3 - 890 * CJ3
                DA_per = DA_per + 344 * CJ7 * C3J3 + 2206 * SJ7 * CJ3 - 427 * C3J7 * C3J3
                DA_per = DA_per * 0.000001
                ' At page 159 of Duffet Smith's book DP is before Code of DA
    
                DP_per = (0.07710801 + (0.007186 - 0.001533 * J1) * J1)
                DP_per = DP_per * SJ5 - 0.007075 * SJ7
                DP_per = DP_per + (0.045803 - (0.014766 + 0.000536 * J1) * J1)
                DP_per = DP_per * CJ5 - 0.072586 * CJ3
                DP_per = DP_per - 0.075825 * SJ7 * SJ3 - 0.024839 * S2J7 * SJ3
                DP_per = DP_per - 0.008631 * S3J7 * SJ3 - 0.150383 * CJ7 * CJ3
                DP_per = DP_per + 0.026897 * C2J7 * CJ3 + 0.010053 * C3J7 * CJ3
                DP_per = DP_per - (0.013597 + 0.001719 * J1) * SJ7 * S2J3
                DP_per = DP_per + 0.011981 * S2J7 * C2J3
                DP_per = DP_per - (0.007742 - 0.001517 * J1) * CJ7 * S2J3
                DP_per = DP_per + (0.013586 - 0.001375 * J1) * C2J7 * C2J3
                DP_per = DP_per - (0.013667 - 0.001239 * J1) * SJ7 * C2J3
                DP_per = DP_per + (0.014861 + 0.001136 * J1) * CJ7 * C2J3
                DP_per = DP_per - (0.013064 + 0.001628 * J1) * C2J7 * C2J3
    
                DM_per = DML_per - FNRAD(DP_per) / PLAN
    
                DHL_per = 0.000747 * CJ7 * SJ3 + 0.001069 * CJ7 * CJ3
                DHL_per = DHL_per + 0.002108 * S2J7 * S2J3 + 0.001261 * C2J7 * S2J3
                DHL_per = DHL_per + 0.001236 * S2J7 * C2J3 - 0.002075 * C2J7 * C2J3
                DHL_per = FNRAD(DHL_per)
        End Select
        'END OF PERTURBATIONS
        '===================================================================================
    
        M_d = M_d + DM_per * dRCN
        P_d = P_d + (DML_per - DM_per) * dRCN
        K_d = K_d + DS_per
        Q_d = Q_d + DA_per
        O_d = 0
        '===================================================================================
    
        '--------- Heliocentric to Geocentric Conversion -----------------------
        For Y = 1 To 6
            O_d = M_d + K_d * FNSN(O_d) * dRCN
        Next Y
    
        V_d = 2 * FNAT(Math.Sqrt((1 + K_d) / (1 - K_d)) * FNTN(O_d / 2)) + P_d
        U_d = FNAT(FNTN(V_d) * FNCS(L_d)) + DL_per
        U_d = FNFR(U_d / 360 + 100) * 360
    
        YY_d = Math.Abs(FNFR((U_d - V_d) / 360) - 0.5)
    
        If YY_d <= 0.25 Then
            U_d = U_d + 180
        End If
    
        U_d = U_d + N_d 'U_d is True Helio-Centric position of planet. It is not calculated Mean.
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
            sVakMar(Panchgrahi + 3) = "Margi"
        Else
            dPlt(Panchgrahi + 3) = FNR(FNQ(X_d), 12)
            iVM(Panchgrahi + 3) = 1
            sVakMar(Panchgrahi + 3) = "Vakri"
        End If
    
        dPlt(Panchgrahi + 3) = FNR(X_d, 360)
        '===================================================================================
        
        'Latitude of Panch Grahi (except Moon)
        dLTP(Panchgrahi + 3) = FNAT(FNSN(U_d - N_d) * FNTN(L_d) * FNSN(X_d - H_d) / FNSN(U_d - H_d))
    Next Panchgrahi
    '@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@
    
    '----------------------------
    'True Ayanamsa by applying Nutation value for Ayanamsa
    dAyanamsa = dAyanamsa - dNutationAyan / 3600
    '----------------------------
    
    'TRUE RAHU, LATITUDE AND DECLINATION OF PLANETS----------------------
    dPlt(9) = dRahuMean 'Mean Rahu (Calculated in the beginning)
    dPlt(10) = FNR(dPlt(9) + 180, 360)
    
    'True Nirayana Rahu
    dRahuTrue = 1.63 * FNSN(2 * (Y_d - dRahuMean)) - 0.15 * FNSN(MM_d) + dRahuMean
    dRahuTrue = FNR(dRahuTrue - dAyanamsa, 360)  'Converted to Nirayan True Rahu as it is just to display.
    '                                       Remaining planets will be converted later on.
    '----------------------------
    dNutationObliquity = 9.203 * FNCS(dRahuTrue)
    
    'Formula relating to Calculate True Rahu
    'Nutation in obilicuty = +9.203*Math.Cos(Rahu)-.09*Math.Cos(2*Rahu)
    '                        +.574*Math.Cos(2*(F-TithiMean+Rahu))
    '                        + .098*Math.Cos(2*(F+Rahu))
    'where F=MeanMoon-MeanRahu.
    'Nutation in Longitude (For Aynamsa)=-17.2*Math.Sin(Rahu) + .206*Math.Sin(@*Rahu)
    '                                    +0.143*Math.Sin(Anomany of Sun)-1.319 *
    'Math.Sin(2*(F-TithiMean+Rahu))-.227*Math.Sin(2*(F+Rahu))'Both Nutations in Seconds of Arc
    
    
    'Latitude of Moon (which is not calculated in above code)
    dLTP(3) = FNAT(FNTN(5.15) * FNSN(dPlt(3) - dPlt(9)))
    '---------------------------
    
    'Decl. of planets Sun to Saturn
    For Z = 2 To 8
        dDCL(Z) = FNASN(0.398 * FNSN(dPlt(Z)) * FNCS(dLTP(Z)) + 0.9174 * FNSN(dLTP(Z)))
    Next Z
    '----------------------------
    
    'SAYAN TO NIRAYAN CONVERSION
    For Z = 2 To 10
        dPlt(Z) = FNR(dPlt(Z) - dAyanamsa, 360)            'In Deg.Decimals form
    
        dPltS(Z) = FNQ(dPlt(Z) + 0.0000005)                'In Ras Ans Kal form
    Next Z
    'End of Graha-Spasta, Kranti, Shar, Ayanamsa, Madhyam Rahu, Spast Rahu
    '=========================================
    
    'CONCATENATION OF RESULTs
    Txt = ",": sTxt = ","
    
    'sResult = "0," & CStr(dAyanamsa) & "|" '1.Ayanamsa
    dAry(1) = dAyanamsa
    '------------------------------------------------
    ' sResult = sResult & "0,"
    For Z = 2 To 10
        If Int(dPlt(Z)) >= 360 Then dPlt(Z) = dPlt(Z) - 360: Stop  'Check whether used any time.
        'Correction by Mangat Ram. Above line added.
        'sResult = sResult & "," & CStr(dPlt(Z)) '2.Planets(2-10)
        dAry(Z) = dPlt(Z)
        If Z >= 4 And Z <= 8 Then dAry(Z + 7) = iVM(Z)
        'Txt = Txt & "," & CStr(dLTP(Z)) '5.Latitude of Planets(2-10)
        dAry(Z + 16) = dLTP(Z)
        dAry(Z + 26) = dDCL(Z)
        'sTxt = sTxt & "," & CStr(dDCL(Z)) '6.Declination of planets(2-10)
    Next Z
    '------------------------------------------------
    
    'sResult = sResult & "|" & CStr(dRahuTrue) '3.Rahu True
    dAry(36) = dRahuTrue
    'sResult = sResult & "|" & "," & "," & "," & "," & CStr(iiVM(4)) & "," & CStr(iiVM(5)) & _
    '    "," & CStr(iiVM(6)) & "," & CStr(iiVM(7)) & "," & CStr(iiVM(8)) '4.Vakri-Margi
    'sResult = sResult & "|" & Txt & "|" & sTxt 'Latt & Dec joined at the end.
    '=========================================
    'IN DEGREES
    'MsgBox(sPltNam(2) & "  " & dPlt(2) & vbCrLf & sPltNam(3) & "  " & dPlt(3) & vbCrLf & sPltNam(4) & "  " & dPlt(4) & vbCrLf & sPltNam(5) & "  " & dPlt(5) & vbCrLf & sPltNam(6) & "  " & dPlt(6) & vbCrLf & sPltNam(7) & "  " & dPlt(7) & vbCrLf & sPltNam(8) & "  " & dPlt(8) & vbCrLf & sPltNam(9) & "  " & dPlt(9))
    
    'MsgBox("MEAN PLANETS direct from Main Prg" & Chr(13) & _
    '        sPltNam(4) & "  " & RAKV(FNQ(dMeanPlanet(4))) & vbCrLf & _
    '        sPltNam(5) & "  " & RAKV(FNQ(dMeanPlanet(5))) & vbCrLf & _
    '        sPltNam(6) & "  " & RAKV(FNQ(dMeanPlanet(6))) & vbCrLf & _
    '        sPltNam(7) & "  " & RAKV(FNQ(dMeanPlanet(7))) & vbCrLf & _
    '        sPltNam(8) & "  " & RAKV(FNQ(dMeanPlanet(8))))
    
    'IN RASHI-ANSH-KALA-VIKALA
    
'        MsgBox (sPltNam(2) & "  " & RAKV(FNQ(dPlt(2))) & vbCrLf & _
'                sPltNam(3) & "  " & RAKV(FNQ(dPlt(3))) & vbCrLf & _
'                sPltNam(4) & "  " & RAKV(FNQ(dPlt(4))) & vbCrLf & _
'                sPltNam(5) & "  " & RAKV(FNQ(dPlt(5))) & vbCrLf & _
'                sPltNam(6) & "  " & RAKV(FNQ(dPlt(6))) & vbCrLf & _
'                sPltNam(7) & "  " & RAKV(FNQ(dPlt(7))) & vbCrLf & _
'                sPltNam(8) & "  " & RAKV(FNQ(dPlt(8))) & vbCrLf & _
'                sPltNam(9) & "  " & RAKV(FNQ(dPlt(9))))
    
CalcSunMonOnly:
    PlanetsLongLattDeclRet = dAry

End Function

' VB6: FnPanchang
Public Function FnPanchang(ByVal dJDFx As Double, _
                            ByVal dTime As Double, _
                            ByVal dLong As Double, _
                            ByVal dLatt As Double, _
                            ByVal dTimeZone As Double, _
                            ByVal sSummerTime As String) As String

    'PURPOSE: Five elements of Panchang - Tithi, Vaar, Nakshatar, Yoga, Karna are calculated
    'Though Time can be ascertained through JDF but for my convenience to find Hindu Vaar, it is called as a parameter.
    
    'INPUTS: 1.dSunNrn, 2.dMonSyn, 3.dGati(2), 4.dGati(3)
    '        i.e. Sun Sayan, Moon Sayan. Daily motions of Sun & Moon
    
    'DEPENDENCY: TO NOTE: Date of birth as dtBirth.
    
    Dim dSunSyn As Double
    Dim iSaurMonthNum As Integer
    Dim iSunSynNum As Integer
    Dim iEngYear As Integer, iVikramSamvat As Integer, iSakaSamvat As Integer
    Dim iEngMonthNum As Integer
    Dim sRituName As String, sAyanNam As String, sGolaName As String
    'Dim sSaurMonthName As String
    
    Dim dTitKulGP As Double, dTitBukGP As Double, dTitBogGP As Double
    Dim iTitNum As Integer

    Dim dSunNrn, dMonNrn, dGati(10) As Double
    Dim dGatyantarKala, dTit As Double
    Dim dNak, dNakBukKla, dNakBogKla, dNakBukGP, dNakBogGP As Double
    Dim dGatiYog, dYog, dYogBukKla, dYogBogGP, dYogBukGP, dYogKulGP As Double
    Dim dTitBukKla As Double
    Dim dKrnBukGP, dKrnKulGP, dKrnBogGP As Double
    Dim dPlt2(3), dPlt1(3) As Double
    
    Dim iRsiNum, iNakNum, iNakCharan, iYogNum As Integer
    
    Dim iTitCurNum As Integer
    Dim iPksNum, iKrnNum As Integer
    Dim sRashiName, sNakNam, sYogNam As String
    Dim sPakshName, sKrnNam, sTitNam As String
    '----------------------------------------------------------------------------------
    
    'Hindu Day of week (Hindu Vaar-Ank)
    iVaarAnkHindu = VaarAnkHindu(dJDFx, dTime, dLong, dLatt, dTimeZone, sSummerTime)
    '-----------------------------------------------------------------

    'Value of dPlt(2) & dPlt(3) will change, so their values stored
    'for restoring default values at the end of snippet.
    dSunNrn = dPlt(2)
    dMonNrn = dPlt(3)
    
    '~~~~~~~~~~~~~~~~~~
    bCalcSunMonOnly = True 'Global variable used here to avoid calc.of all planets
    Call PlanetsLongLattDeclRet(dJDFx)
    
    dPlt2(2) = dPlt(2)
    dPlt2(3) = dPlt(3)
    
    Call PlanetsLongLattDeclRet(dJDFx + 1) 'Next day's Longitude of planets for getting Gati.
    dPlt1(2) = dPlt(2)
    dPlt1(3) = dPlt(3)
    bCalcSunMonOnly = False
    '~~~~~~~~~~~~~~~~~~
    
    
    'Gati
    For Z = 2 To 3
        dGati(Z) = dPlt1(Z) - dPlt2(Z)
        If dGati(Z) > 30 Then dPlt1(Z) = dPlt1(Z) + 360
        If dGati(Z) < -30 Then dPlt(Z) = dPlt(Z) + 360
        If (dPlt2(Z) - dPlt1(Z)) > 30 Then dPlt1(Z) = dPlt1(Z) + 360
        dGati(Z) = FNR(Math.Abs(dPlt2(Z) - dPlt1(Z)) * 60, 360)
        If Z = 3 Then dGati(Z) = Math.Abs(dPlt2(Z) - dPlt1(Z)) * 60
    Next Z
    
    'Restoring default value of Sun & Moon
    dPlt(2) = dSunNrn
    dPlt(3) = dMonNrn
    
    'Assigning Panchang Time values of Sun and Moon (It may be taatkalik or Sunrise time or any other Muhurat time)
    dSunNrn = dPlt2(2)
    dMonNrn = dPlt2(3)
    '-----------------------------------------------------------------
    
    'TITHI
    'Inputs: Same as above i.e. dSunNrn, dMonNrn, dGati(2), dGati(3)
    dGatyantarKala = (dGati(3) - dGati(2))
    dTit = FNR(dMonNrn - dSunNrn, 360) * 60 / 720
    'Tithi in Decimals of fraction
    
    iTitCurNum = FNTGR(dTit) + 1
    '
    dTitBukKla = FNFR(dTit) * 720 * 60
    '
    dTitKulGP = 720 / dGatyantarKala * 60
    '(12x60=720 i.e. length of a Tithi 12 Degrees made Minutes of arc.)
    
    dTitBukGP = dTitBukKla / dGatyantarKala
    dTitBogGP = dTitKulGP - dTitBukGP
    '
    sTitNam = CStr(Choose(iTitCurNum, "PRATIPADA", "DVITIYA", "TRITIYA", "CHATURTHI", "PANCHAMI", _
    "SASTHI", "SAPTAMI", "ASTAMI", "NAVAMI", "DASAMI", "EKADASI", "DVADASI", "TRAYODASI", _
    "CHATURDASI", "PURNIMA", "PRATIPADA", "DVITIYA", "TRITIYA", "CHATURTHI", "PANCHAMI", _
    "SASTHI", "SAPTAMI", "ASTAMI", "NAVAMI", "DASAMI", "EKADASI", "DVADASI", "TRAYODASI", _
    "CHATURDASI", "AMAVASYA"))
    
    iTitNum = (iTitCurNum - 1) Mod 15 + 1
    iPksNum = FNTGR(iTitCurNum / 15) + 1: If iPksNum = 3 Then iPksNum = 2 '???Verify
    sPakshName = CStr(Choose(CDbl(iPksNum), "SHUKLA", "KRISHAN"))
    '----------------------------------------
    
    'KARAN
    iKrnNum = FNTGR(dTit * 2) + 1
    
    sKrnNam = CStr(Choose(iKrnNum, "KINTUGHAN", _
    "BAVA", "BALAVA", "KAULAVA", "TAITALA", "GARA", "VANIJ", "VISHTI", _
    "BAVA", "BALAVA", "KAULAVA", "TAITALA", "GARA", "VANIJ", "VISHTI", _
    "BAVA", "BALAVA", "KAULAVA", "TAITALA", "GARA", "VANIJ", "VISHTI", _
    "BAVA", "BALAVA", "KAULAVA", "TAITALA", "GARA", "VANIJ", "VISHTI", _
    "BAVA", "BALAVA", "KAULAVA", "TAITALA", "GARA", "VANIJ", "VISHTI", _
    "BAVA", "BALAVA", "KAULAVA", "TAITALA", "GARA", "VANIJ", "VISHTI", _
    "BAVA", "BALAVA", "KAULAVA", "TAITALA", "GARA", "VANIJ", "VISHTI", _
    "BAVA", "BALAVA", "KAULAVA", "TAITALA", "GARA", "VANIJ", "VISHTI", _
    "SHAKUNI", "CHATUSPAD", "NAG"))
    '
    If dTitBukGP > dTitKulGP / 2 Then
        dKrnBukGP = dTitBukGP - dTitKulGP / 2
    Else
        dKrnBukGP = dTitBukGP
    End If
    
    dKrnKulGP = dTitKulGP / 2
    dKrnBogGP = dKrnKulGP - dKrnBukGP
    'MsgBox "Testing of Krn_nam  = " & Krn_Nam
    '----------------------------------------
    
    'Rashi
    dX = FNQ(dMonNrn)
    iRsiNum = FNTGR(dX) + 1
    sRashiName = CStr(Choose(iRsiNum, "Mesha", "Vrisha", "Mithuna", "Kark", "Simha", _
    "Kanya", "Tula", "Vrischik", "Dhan", "Makar", "Kumbha", "Meen"))
    '----------------------------------------
    
    'NAKSHATAR & allied terms i.e.
    'NakshatarNumber, Nakshatar_Name, NakshatarBukKla , NakshatarBogKla
    'iNakCharan, NakshatarBukGP , NakshatarBogGP , NakshatarKulMan
    
    dNak = 60 * dMonNrn / 800
    'Duration of Nakshatar is 800 minutes of arc
    
    iNakNum = FNTGR(dNak) + 1
    
    dNakBukKla = FNFR(dNak) * 48000!
    dNakBogKla = 48000 - dNakBukKla
    
    iNakCharan = FNTGR(dNakBukKla / 12000) + 1
    'Each Charan is of 200 Kalas (or 200x60 =12000 Viklas)
    
    '-------- Nak in Ghatyadi ----
    dNak = dMonNrn * 60 / 800
    dX = FNFR(dNak) * 800
    dNakBukGP = dX * 60 / dGati(3)
    dNakBogGP = (800 - dX) * 60 / dGati(3)
    
    sNakNam = CStr(Choose(iNakNum, "ASHWINI", "BHARANI", "KRITIKA", _
    "ROHINI", "MRIGSHIRA", "ARDRA", "PUNARVASU", "PUSHYA", "ASHLESHA", _
    "MAGHA", "P.PHALGUNI", "U.PHALGUNI", "HASTA", "CHITRA", "SWATI", "VISAKHA", _
    "ANURADHA", "JYESTHA", "MOOLA", "P.SHADA", "U.SHADA", "SHARAWAN", _
    "DHANISTHA", "SHATBHISHA", "P.BHADRAPAD", "U.BHADRAPAD", "REVATI"))
    '----------------------------------------
    
    'YOGA
    'Inputs: Sayan Sun and Sayan Moon, Daily motions of Sun & Moon
    dGatiYog = (dGati(2) + dGati(3)) * 60
    dYog = FNR(dMonNrn + dSunNrn, 360) * 60 / 800
    
    iYogNum = FNTGR(dYog) + 1
    
    dYogBukKla = FNFR(dYog) * 800
    
    dYogBogGP = (800 - dYogBukKla) * 60 / (dGatiYog / 60)
    dYogBukGP = dYogBukKla * 60 / (dGatiYog / 60)
    dYogKulGP = dYogBukGP + dYogBogGP
    
    sYogNam = CStr(Choose(iYogNum, "VISKAMBHA", "PREETI", "AYUSMAN", "SAUBHAGYA", "SHOBHANA", _
    "ATIGANDA", "SUKARMA", "DHRITI", "SHOOLA", "GANDA", "VRIDHI", "DHRUVA", "VYAGHATA", _
    "HARSHANA", "VAJRA", "SIDDHI", "VYATIPAT", "VARIYAN", "PARIGHA", "SHIVA", "SIDDHA", _
    "SADHYA", "SHUBHA", "SHUKLA", "BRAHMA", "INDRA", "VAIDHRITI"))
    '----------------------------------------
    '###################
    

    'Saur Maas (NORTH INDIAN SOLAR MONTHS)
    'iSaurMonthNum = FNTGR(dPltS(2)) + 1
    iSaurMonthNum = FNTGR(FNQ(dSunNrn)) + 1
    
    sSaurMonthName = CStr(Choose(iSaurMonthNum, "VAISAKHA", "JYAISTHA", _
                    "ASADHA", "SRAVANA", "BHADRAPAD", "ASVINA", "KARTIKA", "MARGSHIRSA", _
                    "PAUSA", "MAGHA", "PHALGUNA", "CHAITRA"))
    '----------------------------------------

    'Sayan Surya Rashi
    dSunSyn = FNR(dSunNrn + dAyanamsa, 360)
    iSunSynNum = FNTGR(dSunSyn / 30) + 1
    '----------------------------------------
    
    'Vikram Samvat (Vikrami Era)
    sX = JD2DT(dJDFx)
    iEngYear = Right(sX, 4)
    If iSaurMonthNum < 10 Then  'Nirayan Saur Maas already calculated.
        iVikramSamvat = iEngYear + 57
    Else
        iVikramSamvat = iEngYear + 56
    End If

    iEngMonthNum = DateAndTime.Month(dtBirth)
    If iSaurMonthNum = 9 And iEngMonthNum = 1 Then
        iVikramSamvat = iVikramSamvat - 1
    End If
    '----------------------------------------

    'Saka Samvat (Saka Era)
    If iSunSynNum < 11 Then  'Sayan Solar Month already calculated.
        iSakaSamvat = iEngYear - 78
    Else
        iSakaSamvat = iEngYear - 79
    End If

    If iSunSynNum = 10 And iEngMonthNum = 1 Then
        iSakaSamvat = iSakaSamvat - 1
    End If
    '----------------------------------------
    
    'Ayan Nam
    If iSunSynNum > 0 And iSunSynNum < 7 Then _
       sGolaName = "UTTAR" Else sGolaName = "DAKSHIN"

    'Gola Nam
    If iSunSynNum > 3 And iSunSynNum < 10 Then _
       sAyanNam = "DAKSHIN" Else sAyanNam = "UTTAR"
    '----------------------------------------
    
    
    'Ritu Name (Season out of 6 seasons)
    sRituName = ""
    If iSunSynNum = 12 Or iSunSynNum = 1 Then
        sRituName = "VASANT"
    ElseIf iSunSynNum = 2 Or iSunSynNum = 3 Then
        sRituName = "GRISHAM"
    ElseIf iSunSynNum = 4 Or iSunSynNum = 5 Then
        sRituName = "VARSHA"
    ElseIf iSunSynNum = 6 Or iSunSynNum = 7 Then
        sRituName = "SHARAD"
    ElseIf iSunSynNum = 8 Or iSunSynNum = 9 Then
        sRituName = "HEMANT"
    ElseIf iSunSynNum = 10 Or iSunSynNum = 11 Then
        sRituName = "SHISHIR"
    End If
    '----------------------------------------
    
    'Prabhavadi Samvatsar
    'Agani Purana, Chapter-140, Page-299
    'INPUT: dJDFx
    dX = (225.28676 + 3034.692024 * dJDFx / 36525.0) / 30 + 39
    dY = FNTGR(FNR(dX, 60))
    If dY = 0 Then dY = 60
    iPrabhavadiSamvatsarNum = FNTGR(dY)
    
    sPrabhavadiSamvatsarNam = CStr(Choose(iPrabhavadiSamvatsarNum, "PRABHAVA", _
    "VIBHAVA", "SUKLA", "PRAMODA", "PRAJAPATI", "ANGIRAS", "SRIMUKHA", "BHAVA", _
    "YUVAN", "DHATRI", "ISVARA", "BAHUDHANYA", "PRAMATHIN", "VIKRAMA", "VRISHA", _
    "CHITRABHANU", "SUBHANU", "TARANA", "PARTHIVA", "VYAYA", "SARVAJIT", _
    "SARVADHARIN", "VIRODHIN", "VIKRITA", "KHARA", "NANDANA", "VIJAYA", "JAYA", _
    "MANMATHA", "DURMUKHA", "HEMALAMBA", "VILAMBA", "VIKARIN", "SARVARI", "PLAVA", _
    "SUBHAKRIT", "SOBHANA", "KRODHIN", "VISVAVASU", "PARABHAVA", "PLAVANGA", _
    "KEELAKA", "SAUMYA", "SADHARANA", "VIRODHAKRIT", "PARIDHAVIN", "PRAMADIN", "ANANDA", _
    "RAKSHASA", "ANALA", "PINGALA", "KALAYUKTA", "SIDHHARTHIN", "RAUDRA", "DURMATI", _
    "DUNDUBHI", "RUDIRODGARI", "RAKTAKSHA", "KRODHANA", "KSHAYA"))
    '======================================================

    If sData Is Nothing Then ReDim sData(40) Else ReDim Preserve sData(40)
    
    sData(0) = CStr(sTitNam): sData(1) = CStr(iTitNum): sData(2) = CStr(dTitBukGP): sData(3) = CStr(dTitBogGP)
    sData(4) = sKrnNam: sData(5) = CStr(iKrnNum): sData(6) = CStr(dKrnBukGP): sData(7) = CStr(dKrnBogGP)
    sData(8) = sYogNam: sData(9) = CStr(iYogNum): sData(10) = CStr(dYogBukGP): sData(11) = CStr(dYogBogGP)
    
    sData(12) = sNakNam: sData(13) = CStr(iNakNum): sData(14) = CStr(dNakBukGP): sData(15) = CStr(dNakBogGP)
    sData(16) = CStr(dNakBukKla): sData(17) = CStr(dNakBogKla): sData(18) = CStr(iNakCharan): sData(19) = CStr(iVaarAnkHindu)
    sData(20) = CStr(dSunRiseTime): sData(21) = CStr(dSunSetTime): sData(22) = CStr(dJDFsr): sData(23) = CStr(dJDFss)
    sData(24) = sPakshName: sData(25) = sRashiName
    sData(26) = CStr(dTit): sData(27) = CStr(dNak): sData(28) = CStr(dYog)
    
    sData(29) = CStr(iSaurMonthNum)
    sData(30) = CStr(iSunSynNum)
    sData(31) = sSaurMonthName
    sData(32) = sGolaName
    sData(33) = sAyanNam
    sData(34) = sRituName
    sData(35) = iPrabhavadiSamvatsarNum
    sData(36) = sPrabhavadiSamvatsarNam
    sData(37) = CStr(iVikramSamvat)
    sData(38) = CStr(iSakaSamvat)
    
FnPanchang = _
  sTitNam & "," & CStr(iTitNum) & "," & CStr(dTitBukGP) & "," & CStr(dTitBogGP) & "," & _
  sKrnNam & "," & CStr(iKrnNum) & "," & CStr(dKrnBukGP) & "," & CStr(dKrnBogGP) & "," & _
  sYogNam & "," & CStr(iYogNum) & "," & CStr(dYogBukGP) & "," & CStr(dYogBogGP) & "," & _
  sNakNam & "," & CStr(iNakNum) & "," & CStr(dNakBukGP) & "," & CStr(dNakBogGP) & "," & _
  CStr(dNakBukKla) & "," & CStr(dNakBogKla) & "," & CStr(iNakCharan) & "," & CStr(iVaarAnkHindu) & "," & _
  CStr(dSunRiseTime) & "," & CStr(dSunSetTime) & "," & CStr(dJDFsr) & "," & CStr(dJDFss) & "," & _
  sPakshName & "," & sRashiName & "," & CStr(dTit) & "," & CStr(dNak) & "," & CStr(dYog) & "," & _
  CStr(iSaurMonthNum) & "," & _
  sSaurMonthName & "," & _
  sGolaName & "," & _
  sAyanNam & "," & _
  sRituName & "," & _
  CStr(iPrabhavadiSamvatsarNum) & "," & sPrabhavadiSamvatsarNam & "," & _
  CStr(iVikramSamvat) & "," & CStr(iSakaSamvat)

End Function

' VB6: Hora_Sangya
Public Function Hora_Sangya(ByVal dMonNrn As Double) As String
    'HORA CHAKRAM
    'NOTE: There are two options either to write down Rasi-Sangya and
    'Ghat-Sangya in each place (Horoscope-Panchang, Match-Making) or
    'to make one function from where these can be obtained.
    
    'Avakhoda
    Dim iRsiNum As Integer, iNakNum As Integer, iNakCharan As Integer, iNak108Num As Integer
    Dim sRashiName As String, sRashiPati As String, sVrn As String, sVsy As String, sHnsk As String, sRashiNameFrom As String
    Dim sNameLetter As String
    Dim sNakNam  As String, sYoni  As String, sGana  As String, sNadi  As String, sYunja As String
    
    Dim sGhatMas  As String, sGhatTit  As String, sGhatVar  As String, sGhatNak  As String, sGhatYog As String
    Dim sGhatKrn  As String, sGhatPrhr  As String, sGhatLgn As String
    
    sRashiName = "": sRashiPati = "": sVrn = "": sVsy = "": sHnsk = "": sRashiNameFrom = ""
    sNakNam = "": sYoni = "": sGana = "": sNadi = "": sYunja = ""
    
    'Calculation of Nakshatra & its Charana
    Txt = Cal_Nak_N_Charan(dMonNrn)
    iNakNum = iAry(0)
    iNakCharan = iAry(1)
    
    'Current Navamsa out of 108 Navamsas
    iNak108Num = (iNakNum - 1) * 4 + iNakCharan
    
    iRsiNum = FNTGR(FNQ(dMonNrn)) + 1
    
    Select Case iNakNum
        Case 1
            sNakNam = "ASHWINI"
            sYoni = "ASHAV"
            sGana = "DEV"
            sNadi = "ADI"
            sYunja = "POORVA"
    
        Case 2
            sNakNam = "BHARANI"
            sYoni = "GAJ"
            sGana = "NAR"
            sNadi = "MADHYA"
            sYunja = "POORVA"
    
        Case 3
            sNakNam = "KRITIKA"
            sYoni = "MESH"
            sGana = "RAKSHAS"
            sNadi = "ANTYA"
            sYunja = "POORVA"
    
        Case 4
            sNakNam = "ROHINI"
            sYoni = "SARAP"
            sGana = "NAR"
            sNadi = "ANTYA"
            sYunja = "POORVA"
    
        Case 5
            sNakNam = "MRIGSHIRA"
            sYoni = "SARAP"
            sGana = "DEV"
            sNadi = "MADHYA"
            sYunja = "POORVA"
    
        Case 6
            sNakNam = "ARDRA"
            sYoni = "SHWAN"
            sGana = "NAR"
            sNadi = "ADI"
            sYunja = "MADHYA"
    
        Case 7
            sNakNam = "PUNARVASU"
            sYoni = "MARJAR"
            sGana = "DEV"
            sNadi = "ADI"
            sYunja = "MADHYA"
    
        Case 8
            sNakNam = "PUSHYA"
            sYoni = "MESH"
            sGana = "DEV"
            sNadi = "MADHYA"
            sYunja = "MADHYA"
    
        Case 9
            sNakNam = "ASHLESHA"
            sYoni = "MARJAR"
            sGana = "RAKSHAS"
            sNadi = "ANTYA"
            sYunja = "MADHYA"
    
        Case 10
            sNakNam = "MAGHA"
            sYoni = "MUSHAK"
            sGana = "RAKSHAS"
            sNadi = "ANTYA"
            sYunja = "MADHYA"
    
        Case 11
            sNakNam = "P.PHALGUNI"
            sYoni = "MUSHAK"
            sGana = "NAR"
            sNadi = "MADHYA"
            sYunja = "MADHYA"
    
        Case 12
            sNakNam = "U.PHALGUNI"
            sYoni = "GAU"
            sGana = "DEV"
            sNadi = "ADI"
            sYunja = "MADHYA"
    
        Case 13
            sNakNam = "HAST"
            sYoni = "MAHIS"
            sGana = "RAKSHAS"
            sNadi = "ADI"
            sYunja = "MADHYA"
    
        Case 14
            sNakNam = "CHITRA"
            sYoni = "VYAGHAR"
            sGana = "DEV"
            sNadi = "MADHYA"
            sYunja = "MADHYA"
    
        Case 15
            sNakNam = "SWATI"
            sYoni = "MAHIS"
            sGana = "RAKSHAS"
            sNadi = "ANTYA"
            sYunja = "MADHYA"
    
        Case 16
            sNakNam = "VISHAKHA"
            sYoni = "VYAGHAR"
            sGana = "DEV"
            sNadi = "ANTYA"
            sYunja = "MADHYA"
    
        Case 17
            sNakNam = "ANURADHA"
            sYoni = "MRIG"
            sGana = "RAKSHAS"
            sNadi = "ANTYA"
            sYunja = "ANTYA"
    
        Case 18
            sNakNam = "JYESTHA"
            sYoni = "MRIG"
            sGana = "DEV"
            sNadi = "ADI"
            sYunja = "ANTYA"
    
        Case 19
            sNakNam = "MOOLA"
            sYoni = "SHWAN"
            sGana = "RAKSHAS"
            sNadi = "ADI"
            sYunja = "ANTYA"
    
        Case 20
            sNakNam = "P.SHADA"
            sYoni = "VANAR"
            sGana = "RAKSHAS"
            sNadi = "MADHYA"
            sYunja = "ANTYA"
    
        Case 21
            sNakNam = "U.SHADA"
            sYoni = "NAKUL"
            sGana = "NAR"
            sNadi = "ANTYA"
            sYunja = "ANTYA"
    
        Case 22
            sNakNam = "SHRAWAN"
            sYoni = "VANAR"
            sGana = "DEV"
            sNadi = "ANTYA"
            sYunja = "ANTYA"
    
        Case 23
            sNakNam = "DHANISTHA"
            sYoni = "SIMHA"
            sGana = "RAKSHAS"
            sNadi = "MADHYA"
            sYunja = "ANTYA"
    
        Case 24
            sNakNam = "SHATBHISHA"
            sYoni = "ASHAV"
            sGana = "RAKSHAS"
            sNadi = "ADI"
            sYunja = "ANTYA"
    
        Case 25
            sNakNam = "P.BHADRAPAD"
            sYoni = "SIMHA"
            sGana = "NAR"
            sNadi = "ADI"
            sYunja = "ANTYA"
    
        Case 26
            sNakNam = "U.BHADRAPAD"
            sYoni = "GAU"
            sGana = "NAR"
            sNadi = "MADHYA"
            sYunja = "ANTYA"
    
        Case 27
            sNakNam = "REVATI"
            sYoni = "GAJ"
            sGana = "RAKSHAS"
            sNadi = "ANTYA"
            sYunja = "POORVA"
    End Select
    '------------------------------------------------------------------------
    sGhatMas = "": sGhatTit = "": sGhatVar = "": sGhatNak = ""
    sGhatYog = "": sGhatKrn = "": sGhatPrhr = "": sGhatLgn = ""
    
    'Rashi Sangya
    Select Case iRsiNum
        Case 1
            sRashiName = "MESHA"
            sRashiPati = "MANGAL"
            sVrn = "KSATRIYA"
            sVsy = "CHATUSPAD"
            sHnsk = "AGANI"
            sRashiNameFrom = "L, A"
    
            sGhatMas = "KARTIKA"
            sGhatTit = "1,6,11"
            sGhatVar = "RAVI"
            sGhatNak = "MAGHA"
            sGhatYog = "VISHKAMBHA"
            sGhatKrn = "BAVA"
            sGhatPrhr = "FIRST"
            sGhatLgn = "MESHA"
    
        Case 2
            sRashiName = "VRISHABHA"
            sRashiPati = "SUKRA"
            sVrn = "VAISHYA"
            sVsy = "CHATUSPAD"
            sHnsk = "PRITHAVI"
            sRashiNameFrom = "V,O,I,U"
    
            sGhatMas = "MARGSIRSA"
            sGhatTit = "5,10,15"
            sGhatVar = "SANI"
            sGhatNak = "HASTA"
            sGhatYog = "SUKLA"
            sGhatKrn = "SAKUNI"
            sGhatPrhr = "FOURTH"
            sGhatLgn = "MITHUNA"
    
        Case 3
            sRashiName = "MITHUNA"
            sRashiPati = "BUDHA"
            sVrn = "SOODRA"
            sVsy = "DVIPADA"
            sHnsk = "VAYU"
            sRashiNameFrom = "K, HA"
    
            sGhatMas = "ASAD"
            sGhatTit = "2,7,12"
            sGhatVar = "SOM"
            sGhatNak = "SVATI"
            sGhatYog = "PARIGHA"
            sGhatKrn = "KAULVA"
            sGhatPrhr = "THIRD"
            sGhatLgn = "KANYA"
    
        Case 4
            sRashiName = "KARKA"
            sRashiPati = "CHANDRA"
            sVrn = "VIPRA"
            sVsy = "JALACHARA"
            sHnsk = "JALA"
            sRashiNameFrom = "D,HI,HE"
    
            sGhatMas = "PAUSA"
            sGhatTit = "2,7,12"
            sGhatVar = "BUDHA"
            sGhatNak = "ANURADHA"
            sGhatYog = "VYAGHAT"
            sGhatKrn = "NAAG"
            sGhatPrhr = "FIRST"
            sGhatLgn = "MAKAR"
    
        Case 5
            sRashiName = "SIMHA"
            sRashiPati = "SURYA"
            sVrn = "KSHATRIYA"
            sVsy = "CHATUSPAD"
            sHnsk = "AGANI"
            sRashiNameFrom = "M, T"
    
            sGhatMas = "JYESTHA"
            sGhatTit = "3,8,13"
            sGhatVar = "SANI"
            sGhatNak = "MULA"
            sGhatYog = "DHARITI"
            sGhatKrn = "BAVA"
            sGhatPrhr = "FIRST"
            sGhatLgn = "MESHA"
    
        Case 6
            sRashiName = "KANYA"
            sRashiPati = "BUDHA"
            sVrn = "VAISHYA"
            sVsy = "DVIPADA"
            sHnsk = "PRITHAVI"
            sRashiNameFrom = "P, TE"
    
            sGhatMas = "BHADRAPAD"
            sGhatTit = "5,10,15"
            sGhatVar = "SHANI"
            sGhatNak = "SHRAWAN"
            sGhatYog = "SUKLA"
            sGhatKrn = "KAULAV"
            sGhatPrhr = "FIRST"
            sGhatLgn = "SIMHA"
    
        Case 7
            sRashiName = "TULA"
            sRashiPati = "SUKRA"
            sVrn = "SOODRA"
            sVsy = "DVIPADA"
            sHnsk = "VAYU"
            sRashiNameFrom = "R, TTA"
    
            sGhatMas = "MAGHA"
            sGhatTit = "4,9,14"
            sGhatVar = "GURU"
            sGhatNak = "SATBHISA"
            sGhatYog = "SUKLA"
            sGhatKrn = "TAITILA"
            sGhatPrhr = "FOURTH"
            sGhatLgn = "MEENA"
    
        Case 8
            sRashiName = "VRISCHIKA"
            sRashiPati = "MANGALA"
            sVrn = "VIPRA"
            sVsy = "KEETA"
            sHnsk = "JALA"
            sRashiNameFrom = "N, Y"
    
            sGhatMas = "ASVINA"
            sGhatTit = "1,6,11"
            sGhatVar = "SUKRA"
            sGhatNak = "REVATI"
            sGhatYog = "VYATIPAT"
            sGhatKrn = "GARA"
            sGhatPrhr = "FIRST"
            sGhatLgn = "MITHUNA"
    
        Case 9
            sRashiName = "DHANU"
            sRashiPati = "GURU"
            sVrn = "KSHATRIYA"
            sVsy = "DVIPADA"
            sHnsk = "AGANI"
            sRashiNameFrom = "BH,DH,YO,F"
    
            sGhatMas = "SRAVANA"
            sGhatTit = "3,8,13"
            sGhatVar = "SUKRA"
            sGhatNak = "BHARANI"
            sGhatYog = "VAJRA"
            sGhatKrn = "TAITILA"
            sGhatPrhr = "FIRST"
            sGhatLgn = "SIMHA"
    
        Case 10
            sRashiName = "MAKAR"
            sRashiPati = "SANI"
            sVrn = "VAISHYA"
            sVsy = "JALCHARA"
            sHnsk = "PRITHAVI"
            sRashiNameFrom = "J,GA,GI,,BHO"
    
            sGhatMas = "VAISAKHA"
            sGhatTit = "4,9,14"
            sGhatVar = "MANGALA"
            sGhatNak = "ROHINI"
            sGhatYog = "VAIDHARITI"
            sGhatKrn = "SAKUNI"
            sGhatPrhr = "FOURTH"
            sGhatLgn = "VRISCHIK"
    
        Case 11
            sRashiName = "KUMBHA"
            sRashiPati = "SANI"
            sVrn = "SOODRA"
            sVsy = "MANAVA"
            sHnsk = "VAYU"
            sRashiNameFrom = "S,GU,GE,GO"
    
            sGhatMas = "CHAITRA"
            sGhatTit = "3,8,13"
            sGhatVar = "GURU"
            sGhatNak = "GURU"
            sGhatYog = "GANDA"
            sGhatKrn = "KINSTUGHAN"
            sGhatPrhr = "THIRD"
            sGhatLgn = "MESHA"
    
        Case 12
            sRashiName = "MEENA"
            sRashiPati = "GURU"
            sVrn = "VIPRA"
            sVsy = "JALACHARA"
            sHnsk = "JALA"
            sRashiNameFrom = "CHA,CHI,D"
    
            sGhatMas = "PHALGUNA"
            sGhatTit = "5,10,15"
            sGhatVar = "SUKRA"
            sGhatNak = "ASHLESA"
            sGhatYog = "VAJRA"
            sGhatKrn = "CHATUSPAD"
            sGhatPrhr = "FOURTH"
            sGhatLgn = "SIMHA"
    End Select

    sNameLetter = CStr(Choose(iNak108Num, "CHU", "CHE", "CHO", "LA", _
    "LEE", "LU", "LE", "LO", "AA", "EE", "OO", "AEY", "O", "VA", "VEE", "VU", _
    "VEY", "VO", "KAA", "KEE", "KOO", "GHA", "ANJAY", "CHH", "KEY", "KO", "HAA", _
    "HEE", "HOO", "HEY", "HO", "DAA", "DEE", "DOO", "DEY", "DO", "MAA", "MEE", _
    "MOO", "MEY", "MO", "TAA", "TEE", "TOO", "TEY", "TO", "PAA", "PEE", "PU", _
    "SHA", "ANA", "THH", "PEY", "PO", "RA", "REE", "ROO", "REY", "RO", "TA(TA)", _
    "TEE(T)", "TOO", "TEY", "TO", "NAA", "NEE", "NU", "NEY", "NO", "YAA", "YEE", _
    "YOO", "YEY", "YO", "BHA", "BHEE", "BHOO", "DHA", "FA", "DHH", "BHEY", "BHO", _
    "JAA", "JEE", "KHEE", "KHOO", "KHEY", "KHOY", "GAA", "GEE", "GOO", "GEY", _
    "GO", "SAA", "SEE", "SOO", "SEY", "SO", "DAA(DA)", "DEE(D)", "DOO", "THA", _
    "JHAA", "ANJA", "DEY(D)", "DO(D)", "CHAA", "CHEE"))
    '----------------------------------------
    
    sVrgNam = CStr(Choose(iNak108Num, "SIMHA", "SIMHA", "SIMHA", "MRIG", "MRIG", "MRIG", "MRIG", "MRIG", _
    "GARUDA", "GARUDA", "GARUDA", "GARUDA", "GARUDA", "MRIG", "MRIG", "MRIG", "MRIG", "MRIG", "MARJAR", "MARJAR", "MARJAR", "MARJAR", "MARJAR", "SIMHA", "MARJAR", "MARJAR", "MENDHA", "MENDHA", "MENDHA", "MENDHA", "MENDHA", "SWAN", "SWAN", "SWAN", "SWAN", "SWAN", _
    "MUSAK", "MUSAK", "MUSAK", "MUSAK", "MUSAK", "SWAN", "SWAN", "SWAN", "SWAN", "SWAN", "MUSAK", "MUSAK", "MUSAK", "MENDHA", "SWAN", "SWAN", "MUSAK", "MUSAK", "MRIG", "MRIG", "MRIG", "MRIG", "MRIG", "SARPA", "SARPA", "SARPA", "SARPA", "SARPA", "SARPA", "SARPA", "SARPA", "SARPA", "SARPA", "MRIG", "MRIG", "MRIG", _
    "MRIG", "MRIG", "MUSAK", "MUSAK", "MUSAK", "SARPA", "MUSAK", "SWAN", "MUSAK", "MUSAK", "SIMHA", "SIMHA", "MARJAR", "MARJAR", "MARJAR", "MARJAR", "MARJAR", "MARJAR", "MARJAR", "MARJAR", "MARJAR", "MENDHA", "MENDHA", "MENDHA", "MENDHA", "MENDHA", "SARPA", "SARPA", "SARPA", "SARPA", "SIMHA", "SIMHA", "SARPA", "SARPA", "SIMHA", "SIMHA"))
    '----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
    
    sAry(0) = sNakNam: sAry(1) = sYoni: sAry(2) = sGana: sAry(3) = sNadi
    sAry(4) = sYunja: sAry(5) = sRashiName: sAry(6) = sRashiPati: sAry(7) = sVrn
    sAry(8) = sVsy: sAry(9) = sHnsk: sAry(10) = sRashiNameFrom: sAry(11) = sNameLetter
    
    sAry(12) = sVrgNam:: sAry(13) = sGhatMas: sAry(14) = sGhatTit: sAry(15) = sGhatVar
    sAry(16) = sGhatNak: sAry(17) = sGhatYog: sAry(18) = sGhatKrn: sAry(19) = sGhatPrhr
    sAry(20) = sGhatLgn

Hora_Sangya = _
  sNakNam & "," & sYoni & "," & sGana & "," & sNadi & "," & _
  sYunja & "," & sRashiName & "," & sRashiPati & "," & sVrn & "," & _
  sVsy & "," & sHnsk & "," & sRashiNameFrom & "," & sNameLetter & "," & _
  sVrgNam & "," & sGhatMas & "," & sGhatTit & "," & sGhatVar & "," & _
  sGhatNak & "," & sGhatYog & "," & sGhatKrn & "," & sGhatPrhr & "," & _
  sGhatLgn
End Function


' VB6: Mean_Planets
Public Sub Mean_Planets(ByVal dJDFx As Double)
    'Calculation of Mean Planets
    'Inputs are dMeanP=Mean Longitude
    'at epoch i.e. 1.1.1900, 0h:0m (i.e. end of 31-Dec-1899 24h.00m)
    'dP=Revolution period

    Dim Z As Integer
    Dim dMeanP, dP As Double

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
        Txt = sPltNam(Z) & "  " & RAKV(FNQ(dMeanPlanet(Z)))
        'Calculation of Moon compared with calculator, found same
        'At 5.29, it is nearer to Lahiri's figure.
    Next Z
    'MsgBox(sPltNam(2) & "  " & dPlt(2) & vbCrLf & sPltNam(3) & "  " & dPlt(3) & vbCrLf & sPltNam(4) & "  " & dPlt(4) & vbCrLf & sPltNam(5) & "  " & dPlt(5) & vbCrLf & sPltNam(6) & "  " & dPlt(6) & vbCrLf & sPltNam(7) & "  " & dPlt(7) & vbCrLf & sPltNam(8) & "  " & dPlt(8) & vbCrLf & sPltNam(9) & "  " & dPlt(9))
    '-------------------------------------------------------------------------

    Call Sheeghroch(dJDFx)

    'Call Kepler(dJDFx)
    '-------------------------------------------------------------------------

    'MsgBox(sPltNam(2) & "  " & RAKV(FNQ(dMeanPlanet(2))) & vbCrLf & _
    '        sPltNam(3) & "  " & RAKV(FNQ(dMeanPlanet(3))) & vbCrLf & _
    '        sPltNam(4) & "  " & RAKV(FNQ(dMeanPlanet(4))) & vbCrLf & _
    '        sPltNam(5) & "  " & RAKV(FNQ(dMeanPlanet(5))) & vbCrLf & _
    '        sPltNam(6) & "  " & RAKV(FNQ(dMeanPlanet(6))) & vbCrLf & _
    '        sPltNam(7) & "  " & RAKV(FNQ(dMeanPlanet(7))) & vbCrLf & _
    '        sPltNam(8) & "  " & RAKV(FNQ(dMeanPlanet(8))) & vbCrLf & _
    '        sPltNam(9) & "  " & RAKV(FNQ(dMeanPlanet(9))) & vbCrLf)
End Sub


' VB6: Sheeghroch
Public Sub Sheeghroch(ByVal dJDFx As Double)
    'PURPOSE: Coding for use of a table in book 'Bhav aur Grah Bal'
    'Its result is not of much accuracy. But tallies with output of Book.
    'This program is executed from MeanPlanets. Prog. inputs MeanSun
    'APHELION is Sheeghroch (Speed of planet is the slowest). The farthest point from Sun. Apogee is related word.
    'Periphelion is Mandoch (at fastest speed). The nearest point from Sun.Perigee is related word.

    Dim dW, dY, dZ As Double

    'Shighroch of Mangal, Guru and Shani is same as Mean long. of Sun.
    'In reality, Mean Sun is to be used for calc of Mar,Jup,Sat
    'as contained in formula of Jasdeep used in prog.

    dShighroch(4) = dMeanPlanet(2)
    dShighroch(6) = dMeanPlanet(2)
    dShighroch(8) = dMeanPlanet(2)

    'dShighroch(5) and dShighroch(6), the inner planets is to be calculated
    dX = 0
    Txt = CStr(Math.Round(dJDFx, 0))
    If Len(Txt) < 5 Then Exit Sub 'Check later on ???MR Guru Shastri ki patri nahin nikli
    For Z = 4 To 0 Step -1
        iX = CInt(Mid(Txt, Len(Txt) - Z, 1))
        If iX = 0 Then GoTo ReadNext
        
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
ReadNext:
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


' VB6: Grah9_Rasi_Pravesh_Dt_DataFile_Creation
Public Sub Grah9_Rasi_Pravesh_Dt_DataFile_Creation(ByVal sDtFrom As String, ByVal sDtUpto As String)
    'PURPOSE: Creating DATA-FILE showing ENTRANCE OF 9 PLANETS INTO RASHIS (Originally coded around 14.2.98)
    'Edited during March-2013. Edited Dec-2014
    
    Dim bPrevious_Grah_Spasta As Boolean
    Dim dGX(10) As Double, dPX(10) As Double, dJD_End As Double, dJD_Start As Double
    Dim dTime As Double
    Dim iNum As Integer
    Dim dT As Date
    Dim sGrah_Dt As String = ""
    
    For Z = 1 To 10
        sPltNamFulHin(Z) = Choose(Z, "Lagna", "Surya", "Chandra", "Mangla", "Budha", "Guru", "Sukra", "Sani", "Rahu", "Ketu")
    Next
    
    dTime = 5.3
    
    dT = Convert_DtStr10Char_to_DtType(sDtUpto)
    dJD_End = DT2JD(dT)
    
    dT = Convert_DtStr10Char_to_DtType(sDtFrom)
    dJD_Start = DT2JD(dT)
    
    FileOpen(4, "GOCHARx.Txt", OpenMode.Output)
        
    bPrevious_Grah_Spasta = False
    
    '@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@
    Do While dJD_Start < dJD_End
        
        Call PlanetsLongLattDeclRet(dJD_Start)
        '--------------------------------
      
        For Z = 2 To 9
                If bPrevious_Grah_Spasta = True Then
                    'CHECKING AS TO WHETHER ANY PLANET IS CHANGING ITS RASHI.
                    If FNTGR((dPlt(Z)) / 30) <> FNTGR(FNTGR((dGX(Z)) / 30)) Then  'If there is no change of rashi, then goto next loop
                        iNum = FNTGR((dPlt(Z)) / 30) + 1
                        If iNum = 0 Then iNum = 12
                        WriteLine(4, sPltNam(Z), iNum, sGrah_Dt)
                    End If
                End If
        Next Z
            
        For Z = 2 To 10
            dPX(Z) = dPlt(Z) 'Recording for previous Grahas
            dGX(Z) = FNQ(dPlt(Z))
        Next Z
        
        dJD_Start = dJD_Start + 1
        sGrah_Dt = JD2DT(dJD_Start)
        
        If dJD_Start > dJD_End Then Exit Do 'Re-sCycle of checking till given ending date
        
        bPrevious_Grah_Spasta = True
    Loop
    '@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@
    
    MsgBox ("Job Finished")
    FileClose(4)

End Sub


' VB6: Create_YearlyDataFile_4_Longitudes_of_9Planets
Sub Create_YearlyDataFile_4_Longitudes_of_9Planets(ByVal sYearAD As String)
    Dim dt2Calc As Date
    Dim dJDF_Start As Double, dJDF_End As Double
    For Z = 1 To 10
        sPltNam(Z) = Choose(Z, "Lag", "Sur", "Chn", "Man", "Bud", "Gur", "Suk", "San", "Rah", "Ket")
    Next
    
    'JD to take start
    sX = "01.01." & Trim(sYearAD)
    dt2Calc = Convert_DtStr10Char_to_DtType(sX)
    
    dJDF_Start = DT2JD(dt2Calc)
    dJDF_End = dJDF_Start + 367
    
    FileOpen(1, "Yearly_Grah_Spast.Txt", OpenMode.Output)
    WriteLine(1, "DATE", "SURYA", "CHANDRA", "MANGALA", "BUDHA", "GURU", "SHUKRA", "SHANI", "RAHU", "KETU")
    
    Do While dJDF_Start < dJDF_End
        Call PlanetsLongLattDeclRet(dJDF_Start)
        
        Write(1, Format(JD2DT(dJDF_Start), "dd-MM-yyyy"))
        For Z = 2 To 10
            Write(1, Format_RAKV(FNQ(dPlt(Z))))
        Next Z
        WriteLine(1)
        
        dJDF_Start = dJDF_Start + 1
    Loop
    FileClose(1)
        
    Shell("Notepad Yearly_Grah_Spast.Txt", AppWinStyle.MaximizedFocus)
End Sub

' VB6: Sun_Perturbations
Public Function Sun_Perturbations(ByVal dSun As Object) As Object
    Sun_Perturbations = Nothing
End Function

End Module
