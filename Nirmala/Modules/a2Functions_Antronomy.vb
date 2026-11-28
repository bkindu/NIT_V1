' VB6: a2Functions_Antronomy.

Partial Public Module a2Functions_Antronomy
    Public Const dCorr As Double = 0.00000001
    Public Const dCorr1 As Double = 0.00000000000001
    Private dNutationObliquity As Double
    Private iSign As Integer

    ' VB6: FNTGR. Returns the integer part. Not typed As Integer in VB6 because values exceed 32767.
    Public Function FNTGR(ByVal dX As Double) As Double
        FNTGR = Int(dX + dCorr1)
    End Function

    ' VB6: FNFR. Fractional part.
    Public Function FNFR(ByVal dX As Double) As Double
        FNFR = dX - Int(dX)
    End Function

    ' VB6: FNR. Drop whole multiples of dCY.
    Public Function FNR(ByVal dX As Double, ByVal dCY As Double) As Double
        FNR = FNFR(FNFR(dX / dCY) + 2) * dCY
    End Function

    ' VB6: iFNR. Drop whole multiples of iY.
    Public Function iFNR(ByVal iX As Integer, ByVal iY As Integer) As Integer
        iFNR = CInt(FNFR(FNFR(iX / iY) + 2) * iY)
    End Function

    ' VB6: FNQ. Degrees to the rasi-ansh-kala-vikala display number.
    Public Function FNQ(ByVal dX As Double) As Double
        FNQ = (90 * (dX + dCorr1) + 17500 * Int((dX + dCorr1) / 30) _
              + 100 * Int((dX + dCorr1)) + Int((dX + dCorr1) * 60)) / 25000
    End Function

    ' VB6: Cal_Nak_N_Charan. Nirayana moon longitude to "nak,charan". Also writes iAry(0) and iAry(1).
    Public Function Cal_Nak_N_Charan(ByVal dX As Double) As String
        Dim dNakDecimal As Double = 60 * dX / 800
        Dim iNakNum As Integer = CInt(FNTGR(dNakDecimal) + 1)
        Dim iNakCharan As Integer = CInt(FNTGR(FNFR(dNakDecimal) * 4) + 1)
        iAry(0) = iNakNum
        iAry(1) = iNakCharan
        Cal_Nak_N_Charan = CStr(iNakNum) & "," & CStr(iNakCharan)
    End Function

    ' VB6: FNDG. Degrees.minutes (or hours.minutes) to decimal. Overwrites global iX.
    Public Function FNDG(ByVal dX As Double) As Double
        If dX < 0 Then
            iX = -1
        Else
            iX = 1
        End If
        dX = Math.Abs(dX)
        FNDG = ((250 * dX + 0.00000005 - 60 * FNTGR(dX + 0.00000005) - FNTGR(100 * dX + 0.00000005)) / 90) * iX
    End Function

    ' VB6: FNDM. Decimal degrees to degrees.minutes. Overwrites module iSign.
    Public Function FNDM(ByVal dX As Double) As Double
        iSign = 1
        iSign = Math.Sign(dX)
        dX = Math.Abs(dX)
        dX = dX + dCorr
        FNDM = (90 * dX + 100 * Int(dX) + Int(60 * dX)) / 250
        FNDM = FNDM * iSign
    End Function

    ' VB6: Chk_Validity_Dt. Overwrites global iX with the 4-digit year.
    Public Function Chk_Validity_Dt(ByVal Txt As String) As String
        Dim Dey, Manth, Yeer As Integer
        Dim FAULT As String = ""

        Dey = CInt(Mid(Txt, 1, 2))
        Manth = CInt(Mid(Txt, 4, 2))
        Yeer = CInt(Mid(Txt, 9, 2))

        If Len(Txt) <> 10 Then
            FAULT = "Enter date in 10 digits (for example '08.02.1981')"
        ElseIf Manth = 2 And (Dey = 30 Or Dey = 31) Then
            FAULT = "Never 30 or 31 days in Feb"
        ElseIf Dey > 31 Then
            FAULT = "Days are never more than 31 in a month"
        ElseIf Manth = 2 And Dey = 29 And (Yeer Mod 4 <> 0) Then
            FAULT = "Feb does not have 29th date in this year"
        ElseIf (Manth = 4 Or Manth = 6 Or Manth = 9 Or Manth = 11) And Dey = 31 Then
            FAULT = "This month does not have 31st date"
        End If

        If Manth < 1 Or Manth > 12 Then
            FAULT = FAULT & "Month is <1 or >12"
        End If

        iX = CInt(Mid(Txt, 7, 4))
        If iX < 1900 Or iX > 2050 Then
            FAULT = FAULT & "Yeer is <1900 or >2050"
        End If

        If FAULT <> "" Then
            MsgBox("Please enter Correct Date of Birth, not " & Txt & vbCrLf & vbCrLf & FAULT)
        End If
        Chk_Validity_Dt = FAULT
    End Function

    ' VB6: FNSN
    Public Function FNSN(ByVal dX As Double) As Double
        FNSN = Math.Sin(dX / 57.2957795)
    End Function

    ' VB6: FNCS
    Public Function FNCS(ByVal dX As Double) As Double
        FNCS = Math.Cos(dX / 57.2957795)
    End Function

    ' VB6: FNTN
    Public Function FNTN(ByVal dX As Double) As Double
        FNTN = Math.Tan(dX / 57.2957795)
    End Function

    ' VB6: FNAT
    Public Function FNAT(ByVal dX As Double) As Double
        FNAT = Math.Atan(dX) * 57.2957795
    End Function

    ' VB6: FNASN
    Public Function FNASN(ByVal dX As Double) As Double
        FNASN = 57.2957795 * Math.Atan(dX / Math.Sqrt(1 - dX * dX))
    End Function

    ' VB6: Ayanamsa_Calc
    Public Function Ayanamsa_Calc(ByVal dJDFx As Double) As Double
        Dim dRahuMean As Double
        dRahuMean = FNR((259.2097527 - 1934.138634 * dJDFx / 36525.0F), 360) + 7.48 / 3600 * (dJDFx / 36525.0F) ^ 2
        Ayanamsa_Calc = 22.462056 + dJDFx / 26163.259 - 17.23 / 3600 * FNSN(dRahuMean) +
            0.21 / 3600 * FNSN(2 * dRahuMean) - 3.142 / 3600
    End Function

    ' VB6: DT2JD. Days after 31-Dec-1899.
    Public Function DT2JD(ByVal dtDate As Date) As Long
        DT2JD = DateDiff("d", CDate("31-Dec-1899"), dtDate)
    End Function

    ' VB6: SunBriefSyn
    Public Function SunBriefSyn(ByVal dJDFx As Double) As Double
        Dim dblM As Double
        dblM = FNFR(2.994397 + dJDFx / 365.25964) * 360
        dX = 1.9142998 * FNSN(dblM) + FNSN(2 * dblM) / 50.0290666 + FNSN(3 * dblM) / 3455.396
        dY = FNFR((279.205588 + dJDFx * 0.98564735 + dX) / 360 + 100) * 360
        SunBriefSyn = FNR(dY, 360)
    End Function

    ' VB6: SunRiseSetTimeZST. Writes dSunRiseTime, dSunSetTime, dJDFsr, dJDFss and dData(0..3).
    Public Function SunRiseSetTimeZST(ByVal dJDFx As Double, ByVal dLatt As Double, ByVal dLong As Double, ByVal dTimeZone As Double, ByVal sSummerTime As String) As String
        Dim dJDT, d_AY, dIK, dSun As Double
        Dim dST, d_BY, d_OA As Double
        Dim Z As Integer
        dJDFsr = dJDFx
        For Z = 1 To 5
            dJDT = dJDFsr - dIK / 360.98564735
            dJDFsr = dJDT
            dSun = SunBriefSyn(dJDFsr)
            d_AY = FNAT(0.9174 * FNTN(dSun)) + dSun - FNAT(FNTN(dSun))
            d_BY = FNASN(FNTN(dLatt) * FNSN(d_AY) * 0.4338)
            d_OA = d_AY - d_BY - 90
            dST = 16.6981583332 + 15 * (FNFR(dJDFsr) * 24 + 5.5) + dLong + dJDFsr * 0.985647335386 + dJDFsr * dJDFsr / 3446481700000.0
            dST = FNR(dST, 360)
            dIK = FNR(dST - d_OA, 360)
            If dIK = 360 Then dIK = 0
        Next Z
        dSunRiseTime = FNFR(dJDT + dTimeZone / 24) * 24
        sSunRiseTime = RAK(FNDM(dSunRiseTime))
        dJDFsr = dJDT
        dJDFss = dJDFsr + 1
        For Z = 1 To 5
            dJDT = dJDFss - dIK / 360.98564735
            dJDFss = dJDT
            dSun = SunBriefSyn(dJDFss)
            dSun = dSun + 180
            d_AY = FNAT(0.9174 * FNTN(dSun)) + dSun - FNAT(FNTN(dSun))
            d_BY = FNASN(FNTN(dLatt) * FNSN(d_AY) * 0.4338)
            d_OA = d_AY - d_BY - 90
            dST = 16.6981583332 + 15 * (FNFR(dJDFss) * 24 + 5.5) + dLong + dJDFss * 0.985647335386 + dJDFss * dJDFss / 3446481700000.0
            dST = FNR(dST, 360)
            dIK = FNR(dST - d_OA, 360)
            If dIK = 360 Then dIK = 0
        Next Z
        dSunSetTime = FNFR(dJDT + dTimeZone / 24) * 24
        dData(0) = dSunRiseTime
        dData(1) = dSunSetTime
        dData(2) = dJDFsr
        dData(3) = dJDFss
        SunRiseSetTimeZST = CStr(dSunRiseTime) & "," & CStr(dSunSetTime) & "," & CStr(dJDFsr) & "," & CStr(dJDFss)
    End Function
End Module
