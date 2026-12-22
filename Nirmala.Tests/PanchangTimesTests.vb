Imports System.Globalization
Imports System.Text.RegularExpressions
Imports Nirmala
Imports Xunit
Imports Xunit.Abstractions

<Collection("SerialGlobals")>
Public Class PanchangTimesTests
    Private Const Patiala As String = "PATIALA,INDIA,30.19,76.25,5.3,N"
    Private ReadOnly _out As ITestOutputHelper

    Public Sub New(output As ITestOutputHelper)
        _out = output
    End Sub

    <Theory>
    <InlineData(2026, 11, 29)>
    <InlineData(2026, 3, 14)>
    <InlineData(2025, 7, 1)>
    Public Sub LimbEnds_MatchLegacyEndsAndStartBeforeEnd(y As Integer, m As Integer, d As Integer)
        Dim day = New Date(y, m, d)
        Dim snap = PanchangBridge.Read(day, Patiala)
        Assert.Equal("", snap.Error)
        Assert.True(snap.HasTimes)
        _out.WriteLine("Tithi " & snap.Tithi & " " & snap.TithiSpan.StartText & " -> " & snap.TithiSpan.EndText & " legacy " & snap.TithiEnd)
        _out.WriteLine("Nak " & snap.Nakshatra & " " & snap.NakshatraSpan.StartText & " -> " & snap.NakshatraSpan.EndText & " legacy " & snap.NakshatraEnd)
        _out.WriteLine("Yoga " & snap.Yoga & " " & snap.YogaSpan.StartText & " -> " & snap.YogaSpan.EndText & " legacy " & snap.YogaEnd)
        _out.WriteLine("Moon " & snap.Moonrise & " / " & snap.Moonset & "  Sun " & snap.Sunrise & " / " & snap.Sunset)
        For Each span In {snap.TithiSpan, snap.NakshatraSpan, snap.YogaSpan}
            Assert.True(span.Start.Value < span.End.Value)
            Assert.True(span.End.Value - span.Start.Value < TimeSpan.FromHours(30))
        Next
        AssertNear(snap.TithiSpan.End.Value, Legacy(snap.TithiEnd, day), 5)
        AssertNear(snap.NakshatraSpan.End.Value, Legacy(snap.NakshatraEnd, day), 5)
        AssertNear(snap.YogaSpan.End.Value, Legacy(snap.YogaEnd, day), 5)
    End Sub

    <Fact>
    Public Sub LimbStart_EqualsPreviousDayEnd_WhenSameLimbContinues()
        Dim day = New Date(2026, 11, 29)
        Dim today = PanchangBridge.Read(day, Patiala)
        Dim before = PanchangBridge.Read(day.AddDays(-1), Patiala)
        If before.Tithi <> today.Tithi Then AssertNear(today.TithiSpan.Start.Value, before.TithiSpan.End.Value, 1)
        If before.Nakshatra <> today.Nakshatra Then AssertNear(today.NakshatraSpan.Start.Value, before.NakshatraSpan.End.Value, 1)
        If before.Yoga <> today.Yoga Then AssertNear(today.YogaSpan.Start.Value, before.YogaSpan.End.Value, 1)
    End Sub

    <Fact>
    Public Sub Karanas_CoverTheDayInOrder()
        For offset = 0 To 14
            Dim snap = PanchangBridge.Read(New Date(2026, 11, 1).AddDays(offset), Patiala)
            Assert.InRange(snap.Karanas.Count, 2, 4)
            For i = 1 To snap.Karanas.Count - 1
                AssertNear(snap.Karanas(i).Start.Value, snap.Karanas(i - 1).End.Value, 1)
                Assert.NotEqual(snap.Karanas(i).Name, "")
            Next
            Assert.Equal(snap.Karan, snap.Karanas(0).Name)
        Next
    End Sub

    <Fact>
    Public Sub MoonRiseSet_PresentOrExplained()
        Dim missing = 0
        For offset = 0 To 29
            Dim snap = PanchangBridge.Read(New Date(2026, 11, 1).AddDays(offset), Patiala)
            Assert.True(snap.MoonriseAt.HasValue OrElse snap.Moonrise = "No moonrise today")
            Assert.True(snap.MoonsetAt.HasValue OrElse snap.Moonset = "No moonset today")
            If Not snap.MoonriseAt.HasValue Then missing += 1
            If snap.MoonriseAt.HasValue Then Assert.Equal(snap.Date, snap.MoonriseAt.Value.Date)
        Next
        Assert.InRange(missing, 0, 2)
    End Sub

    <Fact>
    Public Sub MoonRise_NearFullMoon_IsNearSunset()
        ' 24.11.2026 is Purnima-adjacent; full moon rises close to sunset.
        Dim snap = PanchangBridge.Read(New Date(2026, 11, 24), Patiala)
        _out.WriteLine(snap.Tithi & " moonrise " & snap.Moonrise & " sunset " & snap.Sunset)
        Assert.True(snap.MoonriseAt.HasValue)
        Assert.InRange(snap.MoonriseAt.Value.Hour, 14, 19)
    End Sub

    <Theory>
    <InlineData(2026, 11, 29, 7)>
    <InlineData(2026, 11, 30, 6)>
    <InlineData(2026, 12, 5, 1)>
    Public Sub Gulika_UsesWeekdayEighth(y As Integer, m As Integer, d As Integer, part As Integer)
        Dim snap = PanchangBridge.Read(New Date(y, m, d), Patiala)
        Dim rise = snap.Date.AddHours(snap.SunriseValue)
        Dim eighth = (snap.SunsetValue - snap.SunriseValue) / 8.0R
        AssertNear(snap.GulikaSpan.Start.Value, rise.AddHours(eighth * (part - 1)), 1)
        Assert.Equal(snap.GulikaSpan.ClockText, snap.Gulika)
        Assert.NotEqual("", snap.Yamaganda)
        Assert.NotEqual("", snap.RahuKaalExact)
    End Sub

    <Fact>
    Public Sub PadaAndLords_AreFilled()
        Dim snap = PanchangBridge.Read(New Date(2026, 11, 29), Patiala)
        Assert.InRange(snap.NakshatraPada, 1, 4)
        Assert.NotEqual("", snap.NakshatraLord)
        Assert.Equal("Sun", snap.VaarLord)
        Assert.InRange(snap.MoonSignNo, 1, 12)
        Assert.Equal(8, snap.SunSignNo)
        Assert.NotEqual("", snap.SunSign)
    End Sub

    Private Shared Sub AssertNear(actual As Date, expected As Date, minutes As Integer)
        Dim diff = Math.Abs((actual - expected).TotalMinutes)
        Assert.True(diff <= minutes, "Expected " & expected.ToString("dd.MM HH:mm", CultureInfo.InvariantCulture) & " got " & actual.ToString("dd.MM HH:mm", CultureInfo.InvariantCulture) & " (" & diff.ToString("0.0", CultureInfo.InvariantCulture) & " min)")
    End Sub

    ' Legacy end label: "dd.MM h:mm" or "dd.MM h.mm".
    Private Shared Function Legacy(label As String, day As Date) As Date
        Dim match = Regex.Match(label, "(\d{2})\.(\d{2})\s+(\d{1,2})[:.](\d{2})")
        Assert.True(match.Success, "Unexpected legacy end label: " & label)
        Dim dd = Integer.Parse(match.Groups(1).Value, CultureInfo.InvariantCulture)
        Dim mm = Integer.Parse(match.Groups(2).Value, CultureInfo.InvariantCulture)
        Dim year = If(mm < day.Month AndAlso day.Month = 12, day.Year + 1, day.Year)
        Return New Date(year, mm, dd, Integer.Parse(match.Groups(3).Value, CultureInfo.InvariantCulture), Integer.Parse(match.Groups(4).Value, CultureInfo.InvariantCulture), 0)
    End Function
End Class
