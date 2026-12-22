Imports System.Globalization

''' <summary>Reads one day through the existing astronomy routines. Formulas stay in those routines.</summary>
Public NotInheritable Class PanchangBridge
    Private Shared _rules As Muhurat
    ' SunRiseSetTimeZST only steps back to the previous sunrise, so the search must start after sunrise.
    Private Const SearchHour As Double = 12.0R

    Private Sub New()
    End Sub

    Public Shared Function Read(day As Date, placeLine As String) As Nirmala.Ui.PanchangSnapshot
        Dim saved = Capture()
        Try
            Dim snap As New Nirmala.Ui.PanchangSnapshot With {.Date = day.Date, .PlaceLine = If(placeLine, "")}
            If Not ApplyPlace(placeLine, snap) Then Return snap
            dtBirth = day.Date
            Dim jd = DT2JDF(day.Date, SearchHour, dTimeZone, sCountry, sSummerTime)
            SunRiseSetTimeZST(jd, dLatt, dLong, dTimeZone, sSummerTime)
            FnPanchang(dJDFsr, dSunRiseTime, dLong, dLatt, dTimeZone, sSummerTime)
            Fill(snap, day.Date)
            Return snap
        Catch ex As Exception
            Return New Nirmala.Ui.PanchangSnapshot With {.Error = ex.Message, .Date = day.Date, .PlaceLine = If(placeLine, "")}
        Finally
            Restore(saved)
        End Try
    End Function

    Public Shared Function HinduVaar(day As Date, placeLine As String) As Integer
        Dim saved = Capture()
        Try
            Dim snap As New Nirmala.Ui.PanchangSnapshot()
            If Not ApplyPlace(placeLine, snap) Then Return 0
            dtBirth = day.Date
            Dim jd = DT2JDF(day.Date, SearchHour, dTimeZone, sCountry, sSummerTime)
            SunRiseSetTimeZST(jd, dLatt, dLong, dTimeZone, sSummerTime)
            Return VaarAnkHindu(dJDFsr, dSunRiseTime, dLong, dLatt, dTimeZone, sSummerTime)
        Catch
            Return 0
        Finally
            Restore(saved)
        End Try
    End Function

    Public Shared Function RuleText(kind As String, day As Date, placeLine As String, useSunrise As Boolean, clock As String, resetTitle As Boolean) As String
        Dim saved = Capture()
        Try
            If _rules Is Nothing OrElse _rules.IsDisposed Then _rules = New Muhurat()
            _rules.ShellHosted = True
            Return _rules.DayRule(kind, day, placeLine, useSunrise, clock, resetTitle)
        Catch ex As Exception
            Return ex.Message
        Finally
            Restore(saved)
        End Try
    End Function

    Public Shared Function LagnaText(day As Date, placeLine As String, lagnaNo As Integer) As String
        Dim saved = Capture()
        Try
            Dim snap As New Nirmala.Ui.PanchangSnapshot()
            If Not ApplyPlace(placeLine, snap) Then Return snap.Error
            If lagnaNo = 13 Then Return Godhuli_LagnaTimeZST(day.Date, dLong, dLatt, dTimeZone, sSummerTime)
            Dim startDegree = lagnaNo * 30 - 30
            Dim endDegree = startDegree + 30
            If endDegree > 360 Then endDegree = 30
            Dim jd = DT2JD(day.Date)
            Dim begins = Lagnodya_Kaal_ZST(jd, dLong, dLatt, startDegree, dTimeZone, sSummerTime)
            Dim ends = Lagnodya_Kaal_ZST(jd, dLong, dLatt, endDegree, dTimeZone, sSummerTime)
            Return Trim(Kla(FNDM(begins))) & " to " & Trim(Kla(FNDM(ends)))
        Catch ex As Exception
            Return ex.Message
        Finally
            Restore(saved)
        End Try
    End Function

    Public Shared Function PoojaText(day As Date, placeLine As String, boyRashi As Integer, girlRashi As Integer) As String
        Dim saved = Capture()
        Try
            Dim snap As New Nirmala.Ui.PanchangSnapshot()
            If Not ApplyPlace(placeLine, snap) Then Return snap.Error
            Dim jd = DT2JDF(day.Date, 10, dTimeZone, sCountry, sSummerTime)
            Return SUR_GUR_Shudhi(day.Date, jd, 2, boyRashi, girlRashi)
        Catch ex As Exception
            Return ex.Message
        Finally
            Restore(saved)
        End Try
    End Function

    Private Shared Sub Fill(snap As Nirmala.Ui.PanchangSnapshot, day As Date)
        Dim vaar = CInt(Val(sData(19)))
        snap.Vaar = vaar
        snap.Tithi = sData(0)
        snap.Nakshatra = sData(12)
        snap.Yoga = sData(8)
        snap.Karan = sData(4)
        snap.Paksha = sData(24)
        snap.Rashi = sData(25)
        snap.SaurMaas = sData(31)
        snap.Gola = sData(32)
        snap.Ayan = sData(33)
        snap.Ritu = sData(34)
        snap.Samvat = sData(37)
        snap.Saka = sData(38)
        snap.SunriseValue = dSunRiseTime
        snap.SunsetValue = dSunSetTime
        snap.Sunrise = Format_RAK(FNDM(dSunRiseTime))
        snap.Sunset = Format_RAK(FNDM(dSunSetTime - 12))
        snap.TithiEnd = EndLabel(day, CDbl(Val(sData(3))) / 2.5 + dSunRiseTime)
        snap.KaranEnd = EndLabel(day, CDbl(Val(sData(7))) / 2.5 + dSunRiseTime)
        snap.YogaEnd = EndLabel(day, CDbl(Val(sData(11))) / 2.5 + dSunRiseTime)
        snap.NakshatraEnd = EndLabel(day, CDbl(Val(sData(15))) / 2.5 + dSunRiseTime)
        Dim dinman = (dSunSetTime - dSunRiseTime) * 2.5
        snap.Dinman = Format_RAK(FNDM(dinman)) & " Ghatyadi"
        snap.Ishatkal = Format_RAK(FNDM(IshatKaalGPdec(dJDFsr, dLatt, dLong))) & " Ghatyadi"
        If vaar = 4 Then
            snap.Abhijit = "Inauspicious (Wednesday)"
        Else
            Dim mid = (dSunSetTime - dSunRiseTime) / 2 + dSunRiseTime
            Dim part = mid / 15
            snap.Abhijit = Trim(Kla(FNDM(mid - part / 2))) & " to " & Trim(Kla(FNDM(mid + part / 2)))
        End If
        snap.RahuKaal = Nirmala.Ui.RahuKaalTable.Clock(vaar)
        Dim names = Nirmala.Ui.ChaturGhatika.DayNames(vaar)
        Dim eighth = (dSunSetTime - dSunRiseTime) / 8
        For index = 1 To names.Count
            Dim part As New Nirmala.Ui.PanchangPart With {
                .Name = names(index - 1),
                .Effect = Nirmala.Ui.ChaturGhatika.Effect(names(index - 1)),
                .Clock = Trim(Kla(FNDM(dSunRiseTime + eighth * (index - 1)))) & " to " & Trim(Kla(FNDM(dSunRiseTime + eighth * index)))
            }
            snap.Parts.Add(part)
        Next
        PanchangTimes.FillTimes(snap, day, dJDFsr, dSunRiseTime, dSunSetTime, dLatt, dLong, dTimeZone)
    End Sub

    Private Shared Function EndLabel(day As Date, ending As Double) As String
        Dim shown = day
        Dim clock = ending
        If clock >= 24 Then
            shown = shown.AddDays(Int(clock / 24))
            clock = clock Mod 24
        End If
        Return shown.ToString("dd.MM", CultureInfo.InvariantCulture) & " " & Trim(Kla(FNDM(clock)))
    End Function

    Private Shared Function ApplyPlace(placeLine As String, snap As Nirmala.Ui.PanchangSnapshot) As Boolean
        If placeLine Is Nothing OrElse placeLine = "" OrElse InStr(placeLine, ",") = 0 Then
            snap.Error = "Please click 'Place' from drop down List"
            Return False
        End If
        String_Builder(placeLine, ",")
        sBirthPlace = sData(1)
        sCountry = sData(2)
        dLatt = FNDG(Val(sData(3)))
        dLong = FNDG(Val(sData(4)))
        dTimeZone = FNDG(Val(sData(5)))
        sSummerTime = sData(6)
        snap.PlaceKey = Nirmala.Ui.PlaceChoice.FromLine(placeLine).Key
        Return True
    End Function

    Private Class Globe
        Public Tx As String
        Public Data() As String
        Public Birth As Date
        Public Lat As Double
        Public Lon As Double
        Public Zone As Double
        Public Rise As Double
        Public [Set] As Double
        Public Summer As String
        Public Country As String
        Public Place As String
        Public Vaar As Integer
        Public Plt() As Double
        Public Jd As Double
    End Class

    Private Shared Function Capture() As Globe
        Dim copy(12) As Double
        For index = 0 To 12
            copy(index) = dPlt(index)
        Next
        Dim dataCopy As String() = Nothing
        If sData IsNot Nothing Then dataCopy = CType(sData.Clone(), String())
        Return New Globe With {
            .Tx = Tx,
            .Data = dataCopy,
            .Birth = dtBirth,
            .Lat = dLatt,
            .Lon = dLong,
            .Zone = dTimeZone,
            .Rise = dSunRiseTime,
            .Set = dSunSetTime,
            .Summer = sSummerTime,
            .Country = sCountry,
            .Place = sBirthPlace,
            .Vaar = iVaarAnkHindu,
            .Plt = copy,
            .Jd = dJDF
        }
    End Function

    Private Shared Sub Restore(saved As Globe)
        Tx = saved.Tx
        sData = saved.Data
        dtBirth = saved.Birth
        dLatt = saved.Lat
        dLong = saved.Lon
        dTimeZone = saved.Zone
        dSunRiseTime = saved.Rise
        dSunSetTime = saved.Set
        sSummerTime = saved.Summer
        sCountry = saved.Country
        sBirthPlace = saved.Place
        iVaarAnkHindu = saved.Vaar
        dJDF = saved.Jd
        If saved.Plt IsNot Nothing Then
            For index = 0 To 12
                dPlt(index) = saved.Plt(index)
            Next
        End If
    End Sub
End Class
