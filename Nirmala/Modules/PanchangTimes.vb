Imports System.Collections.Generic

' New (no VB6 original): start and end of the panchang limbs, the karanas of the day,
' nakshatra pada and lord, moonrise and moonset, and Rahu / Gulika / Yamaganda kaal.
' Day numbers follow DT2JDF: days after 31-Dec-1899 0h UT. Sun and Moon come from
' PlanetsLongLattDeclRet in sun/moon-only mode (nirayana, same as FnPanchang).
Public Module PanchangTimes
    Private Const KaranArc As Double = 6.0R
    Private Const TithiArc As Double = 12.0R
    Private Const StarArc As Double = 360.0R / 27.0R
    Private Const J2000 As Double = 36525.5R
    Private Const MoonHorizon As Double = 0.125R

    Private ReadOnly Epoch As New Date(1899, 12, 31)
    Private ReadOnly KaranCycle As String() = {"BAVA", "BALAVA", "KAULAVA", "TAITALA", "GARA", "VANIJ", "VISHTI"}
    Private ReadOnly StarLords As String() = {"Ketu", "Venus", "Sun", "Moon", "Mars", "Rahu", "Jupiter", "Saturn", "Mercury"}
    Private ReadOnly VaarLords As String() = {"Sun", "Moon", "Mars", "Mercury", "Jupiter", "Venus", "Saturn"}
    ' One-eighth part of the day (sunrise to sunset), Sunday first.
    Private ReadOnly RahuPart As Integer() = {8, 2, 7, 5, 6, 4, 3}
    Private ReadOnly YamagandaPart As Integer() = {5, 4, 3, 2, 1, 7, 6}
    Private ReadOnly GulikaPart As Integer() = {7, 6, 5, 4, 3, 2, 1}

    Public Enum LimbKind
        Tithi
        Karan
        Nakshatra
        Yoga
    End Enum

    ''' <summary>Fills the start/end, moon and kaal fields of a snapshot already filled by FnPanchang.</summary>
    Public Sub FillTimes(snap As Nirmala.Ui.PanchangSnapshot, day As Date, sunriseJd As Double, riseHour As Double, setHour As Double, latt As Double, lon As Double, zone As Double)
        If snap Is Nothing Then Return
        snap.TithiSpan = LimbSpan(LimbKind.Tithi, snap.Tithi, sunriseJd, zone)
        snap.NakshatraSpan = LimbSpan(LimbKind.Nakshatra, snap.Nakshatra, sunriseJd, zone)
        snap.YogaSpan = LimbSpan(LimbKind.Yoga, snap.Yoga, sunriseJd, zone)
        snap.TithiStart = snap.TithiSpan.StartText
        snap.NakshatraStart = snap.NakshatraSpan.StartText
        snap.YogaStart = snap.YogaSpan.StartText
        snap.Karanas = KaranasOfDay(sunriseJd, zone)

        Dim sun As Double, moon As Double
        SunMoon(sunriseJd, sun, moon)
        snap.NakshatraPada = CInt(Math.Floor(FNR(moon, StarArc) / (StarArc / 4.0R))) + 1
        snap.NakshatraLord = StarLords(CInt(Math.Floor(moon / StarArc)) Mod 9)
        snap.SunSignNo = CInt(Math.Floor(sun / 30.0R)) + 1
        snap.MoonSignNo = CInt(Math.Floor(moon / 30.0R)) + 1
        snap.SunSign = RsiNum2RsiName(snap.SunSignNo)

        Dim vaar = If(snap.Vaar >= 1 AndAlso snap.Vaar <= 7, snap.Vaar, CInt(day.DayOfWeek) + 1)
        snap.VaarLord = VaarLords(vaar - 1)
        snap.RahuKaalSpan = DayPart("Rahu Kaal", day, riseHour, setHour, RahuPart(vaar - 1))
        snap.GulikaSpan = DayPart("Gulika", day, riseHour, setHour, GulikaPart(vaar - 1))
        snap.YamagandaSpan = DayPart("Yamaganda", day, riseHour, setHour, YamagandaPart(vaar - 1))
        snap.RahuKaalExact = snap.RahuKaalSpan.ClockText
        snap.Gulika = snap.GulikaSpan.ClockText
        snap.Yamaganda = snap.YamagandaSpan.ClockText
        If vaar <> 4 Then
            Dim mid = (setHour - riseHour) / 2.0R + riseHour
            Dim part = (setHour - riseHour) / 15.0R
            snap.AbhijitSpan = New Nirmala.Ui.PanchangSpan With {.Name = "Abhijit", .Start = AtHour(day, mid - part / 2.0R), .End = AtHour(day, mid + part / 2.0R)}
        End If

        Dim rise As Date? = Nothing
        Dim down As Date? = Nothing
        MoonEvents(day, latt, lon, zone, rise, down)
        snap.MoonriseAt = rise
        snap.MoonsetAt = down
        snap.Moonrise = If(rise.HasValue, Nirmala.Ui.PanchangClock.Time(rise), "No moonrise today")
        snap.Moonset = If(down.HasValue, Nirmala.Ui.PanchangClock.Time(down), "No moonset today")
    End Sub

    ''' <summary>The limb running at fromJd, with the moments it began and ends (local time).</summary>
    Public Function LimbSpan(kind As LimbKind, name As String, fromJd As Double, zone As Double) As Nirmala.Ui.PanchangSpan
        Dim arc = ArcOf(kind)
        Dim index = Math.Floor(Angle(kind, fromJd) / arc)
        Dim startJd = Crossing(kind, index * arc, fromJd, -1)
        Dim endJd = Crossing(kind, (index + 1) * arc, fromJd, 1)
        Return New Nirmala.Ui.PanchangSpan With {.Name = If(name, ""), .Start = LocalOf(startJd, zone), .End = LocalOf(endJd, zone)}
    End Function

    ''' <summary>Every karana that runs between this sunrise and the next one.</summary>
    Public Function KaranasOfDay(sunriseJd As Double, zone As Double) As List(Of Nirmala.Ui.PanchangSpan)
        Dim list As New List(Of Nirmala.Ui.PanchangSpan)()
        Dim at = sunriseJd
        Dim guard = 0
        Do While at < sunriseJd + 1.0R AndAlso guard < 6
            Dim index = CInt(Math.Floor(Angle(LimbKind.Karan, at) / KaranArc))
            Dim startJd = Crossing(LimbKind.Karan, index * KaranArc, at, -1)
            Dim endJd = Crossing(LimbKind.Karan, (index + 1) * KaranArc, at, 1)
            list.Add(New Nirmala.Ui.PanchangSpan With {.Name = KaranName(index), .Start = LocalOf(startJd, zone), .End = LocalOf(endJd, zone)})
            at = endJd + 1.0R / 1440.0R
            guard += 1
        Loop
        Return list
    End Function

    ''' <summary>Legacy karana name for index 0..59 (same list as FnPanchang).</summary>
    Public Function KaranName(index As Integer) As String
        Dim i = ((index Mod 60) + 60) Mod 60
        If i = 0 Then Return "KINTUGHAN"
        If i = 57 Then Return "SHAKUNI"
        If i = 58 Then Return "CHATUSPAD"
        If i = 59 Then Return "NAG"
        Return KaranCycle((i - 1) Mod 7)
    End Function

    ''' <summary>Local clock of a day number.</summary>
    Public Function LocalOf(jd As Double, zone As Double) As Date
        Return Epoch.AddMinutes(Math.Round((jd + zone / 24.0R) * 1440.0R))
    End Function

    ''' <summary>Rise and set of the Moon on this local date. Nothing when it does not rise or set that day.</summary>
    Public Sub MoonEvents(day As Date, latt As Double, lon As Double, zone As Double, ByRef rise As Date?, ByRef down As Date?)
        rise = Nothing
        down = Nothing
        Dim startJd = (day.Date - Epoch).TotalDays - zone / 24.0R
        Dim stepDays = 10.0R / 1440.0R
        Dim prevJd = startJd
        Dim prev = MoonHeight(prevJd, latt, lon)
        For i = 1 To 144
            Dim jd = startJd + i * stepDays
            Dim h = MoonHeight(jd, latt, lon)
            If Not rise.HasValue AndAlso prev < 0 AndAlso h >= 0 Then rise = LocalOf(HeightCrossing(prevJd, jd, latt, lon, True), zone)
            If Not down.HasValue AndAlso prev >= 0 AndAlso h < 0 Then down = LocalOf(HeightCrossing(prevJd, jd, latt, lon, False), zone)
            prevJd = jd
            prev = h
        Next
    End Sub

    ''' <summary>Altitude of the Moon above the rise/set horizon (+0.125 degrees), in degrees.</summary>
    Public Function MoonHeight(jd As Double, latt As Double, lon As Double) As Double
        Dim sun As Double, moon As Double
        SunMoon(jd, sun, moon)
        Dim t = (jd - J2000) / 36525.0R
        Dim lam = Rad(FNR(moon + Ayanamsa_Calc(jd), 360))
        Dim f = Rad(93.272095R + 483202.0175233R * t)
        Dim mp = Rad(134.9633964R + 477198.8675055R * t)
        Dim d = Rad(297.8501921R + 445267.1114034R * t)
        Dim beta = Rad(5.128122R * Math.Sin(f) + 0.280602R * Math.Sin(mp + f) + 0.277693R * Math.Sin(mp - f) + 0.173237R * Math.Sin(2.0R * d - f))
        Dim eps = Rad(23.439291R - 0.0130042R * t)
        Dim ra = Math.Atan2(Math.Sin(lam) * Math.Cos(eps) - Math.Tan(beta) * Math.Sin(eps), Math.Cos(lam))
        Dim dec = Math.Asin(Math.Sin(beta) * Math.Cos(eps) + Math.Cos(beta) * Math.Sin(eps) * Math.Sin(lam))
        Dim gmst = FNR(280.46061837R + 360.98564736629R * (jd - J2000), 360)
        Dim ha = Rad(gmst + lon) - ra
        Dim phi = Rad(latt)
        Dim alt = Math.Asin(Math.Sin(phi) * Math.Sin(dec) + Math.Cos(phi) * Math.Cos(dec) * Math.Cos(ha))
        Return alt * 180.0R / Math.PI - MoonHorizon
    End Function

    ''' <summary>One-eighth part (1..8) of the day between sunrise and sunset hours.</summary>
    Public Function DayPart(name As String, day As Date, riseHour As Double, setHour As Double, part As Integer) As Nirmala.Ui.PanchangSpan
        Dim eighth = (setHour - riseHour) / 8.0R
        Dim startHour = riseHour + eighth * (part - 1)
        Return New Nirmala.Ui.PanchangSpan With {.Name = name, .Start = AtHour(day, startHour), .End = AtHour(day, startHour + eighth)}
    End Function

    ''' <summary>Nirayana Sun and Moon longitudes. dPlt(2), dPlt(3), dAyanamsa and the sun/moon flag are left as found.</summary>
    Public Sub SunMoon(jd As Double, ByRef sun As Double, ByRef moon As Double)
        Dim keepFlag = bCalcSunMonOnly
        Dim keepSun = dPlt(2)
        Dim keepMoon = dPlt(3)
        Dim keepAyan = dAyanamsa
        Try
            bCalcSunMonOnly = True
            PlanetsLongLattDeclRet(jd)
            sun = dPlt(2)
            moon = dPlt(3)
        Finally
            bCalcSunMonOnly = keepFlag
            dPlt(2) = keepSun
            dPlt(3) = keepMoon
            dAyanamsa = keepAyan
        End Try
    End Sub

    Private Function AtHour(day As Date, hour As Double) As Date
        Return day.Date.AddMinutes(Math.Round(hour * 60.0R))
    End Function

    Private Function ArcOf(kind As LimbKind) As Double
        Select Case kind
            Case LimbKind.Tithi : Return TithiArc
            Case LimbKind.Karan : Return KaranArc
            Case Else : Return StarArc
        End Select
    End Function

    Private Function Angle(kind As LimbKind, jd As Double) As Double
        Dim sun As Double, moon As Double
        SunMoon(jd, sun, moon)
        Select Case kind
            Case LimbKind.Tithi, LimbKind.Karan : Return FNR(moon - sun, 360)
            Case LimbKind.Nakshatra : Return FNR(moon, 360)
            Case Else : Return FNR(moon + sun, 360)
        End Select
    End Function

    ' Signed distance (-180..180) of the limb angle past the boundary.
    Private Function Gap(kind As LimbKind, jd As Double, target As Double) As Double
        Return FNR(Angle(kind, jd) - target + 180.0R, 360) - 180.0R
    End Function

    ' Moment the limb angle crosses the boundary, searching forward (1) or backward (-1) from fromJd.
    Private Function Crossing(kind As LimbKind, boundary As Double, fromJd As Double, direction As Integer) As Double
        Dim target = FNR(boundary, 360)
        Dim stepDays = 0.25R * direction
        Dim a = fromJd
        Dim da = Gap(kind, a, target)
        For i = 1 To 24
            Dim b = a + stepDays
            Dim db = Gap(kind, b, target)
            If direction > 0 AndAlso da < 0 AndAlso db >= 0 Then Return Bisect(kind, target, a, b)
            If direction < 0 AndAlso da >= 0 AndAlso db < 0 Then Return Bisect(kind, target, b, a)
            a = b
            da = db
        Next
        Return fromJd
    End Function

    ' lo is before the boundary (gap < 0), hi is at or after it.
    Private Function Bisect(kind As LimbKind, target As Double, lo As Double, hi As Double) As Double
        For i = 1 To 24
            Dim mid = (lo + hi) / 2.0R
            If Gap(kind, mid, target) < 0 Then lo = mid Else hi = mid
        Next
        Return hi
    End Function

    Private Function HeightCrossing(lo As Double, hi As Double, latt As Double, lon As Double, rising As Boolean) As Double
        For i = 1 To 20
            Dim mid = (lo + hi) / 2.0R
            Dim above = MoonHeight(mid, latt, lon) >= 0
            If above = rising Then hi = mid Else lo = mid
        Next
        Return hi
    End Function

    Private Function Rad(degrees As Double) As Double
        Return degrees * Math.PI / 180.0R
    End Function
End Module
