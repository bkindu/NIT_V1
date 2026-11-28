' VB6: aBasic_Astronomy. Birth chart setup: Julian day, combustion, longitudes, lagna, daily motion.

Public Module aBasic_Astronomy
    ' VB6: Basic_Astronomy_Calc
    Public Sub Basic_Astronomy_Calc()
        'INPUTS: Name, Sex, DOB, TOB, POB

        Dim birthLon(10) As Double
        Dim nextLon(10) As Double
        Dim birthDcl(10) As Double
        Dim birthLtp(10) As Double
        Dim birthVak(10) As String
        Dim birthUday(10) As String
        Dim ayanBirth As Double
        Dim z As Integer

        dJDF = DT2JDF(dtBirth, dBirthTime, dTimeZone, sCountry, sSummerTime)

        Uday_Astha(dJDF)

        Call PlanetsLongLattDeclRet(dJDF)
        Call ST_Lagn_Dasam(dJDF, dLatt, dLong)

        ayanBirth = dAyanamsa
        For z = 1 To 10
            birthLon(z) = dPlt(z)
            birthDcl(z) = dDCL(z)
            birthLtp(z) = dLTP(z)
            birthVak(z) = sVakMar(z)
            birthUday(z) = sUdayAsta(z)
        Next z

        ' Daily motion over one civil day (legacy window). Sun now moves because
        ' PlanetsLongLattDeclRet uses dJDFx in LBR_For_Earth_or_Sun (was wrongly dJDF).
        Call PlanetsLongLattDeclRet(dJDF + 1.0R)
        For z = 1 To 10
            nextLon(z) = dPlt(z)
        Next z

        dAyanamsa = ayanBirth
        dPlt(0) = dAyanamsa
        For z = 1 To 10
            dPlt(z) = birthLon(z)
            dPltS(z) = FNQ(dPlt(z))
            dDCL(z) = birthDcl(z)
            dLTP(z) = birthLtp(z)
            sVakMar(z) = birthVak(z)
            sUdayAsta(z) = birthUday(z)
        Next z

        For z = 2 To 8
            Dim delta = Norm180(nextLon(z) - birthLon(z))
            Dim arcMin = Math.Abs(delta) * 60.0R
            ' Moon: do not wrap with FNR(...,360) — arc-minutes can exceed 360.
            If z = 3 Then
                dGati(z) = FNDM(arcMin)
            Else
                dGati(z) = FNDM(FNR(arcMin, 360.0R))
            End If
            ApplyMotionLabel(z, delta, arcMin)
        Next z

        ' Nodes: always Vakri; never combust — Asta column is "-".
        sVakMar(1) = "-"
        sVakMar(9) = "Vakri"
        sVakMar(10) = "Vakri"
        sUdayAsta(1) = "-"
        sUdayAsta(9) = "-"
        sUdayAsta(10) = "-"
        dGati(9) = 0
        dGati(10) = 0

        Dim iX = Weekday(dtBirth)
        sEngDayOfWeek = Choose(iX, "SUN", "MON", "TUES", "WEDNES", "THURS", "FRI", "SATUR") & "DAY"
    End Sub

    ''' <summary>Delta degrees folded into (-180, 180].</summary>
    Private Function Norm180(value As Double) As Double
        Dim x = value Mod 360.0R
        If x > 180.0R Then x -= 360.0R
        If x <= -180.0R Then x += 360.0R
        Return x
    End Function

    ''' <summary>
    ''' Sun/Moon: Sighar/Mand vs mean daily motion. Tara-grahas: keep PlanetsLong
    ''' Margi/Vakri (TS_d); only force Vakri when the day-delta is retrograde.
    ''' </summary>
    Private Sub ApplyMotionLabel(planet As Integer, deltaDeg As Double, arcMin As Double)
        If deltaDeg < 0 Then
            sVakMar(planet) = "Vakri"
            Return
        End If
        ' Sun / Moon only — do not overwrite Tara-graha Margi with Sighar.
        If planet = 2 OrElse planet = 3 Then
            Dim mean = If(planet = 2, 59.13666667R, 790.5833333R)
            sVakMar(planet) = If(arcMin >= mean, "Sighar", "Mand")
        End If
    End Sub
End Module
