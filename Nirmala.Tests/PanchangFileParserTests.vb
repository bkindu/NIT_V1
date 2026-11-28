Imports System
Imports System.Linq
Imports Nirmala.Ui
Imports Xunit

Public Class PanchangFileParserTests

    <Fact>
    Public Sub Detail_October31_HasTwoTithisAndStarOnTheNextDay()
        Dim text = "October 31, 2026:" & vbLf &
            "    Saturday, Krishna Shashthi till 7:28, Krishna Sapthami till 5:22*," & vbLf &
            "    Punarvasu till 20:08, Siddha yoga till 7:57, Sadhya yoga till 5:05*," & vbLf &
            "    Vanija karana till 7:28, Vishti karana till 18:22, Bava karana till 5:22*," & vbLf &
            "    RahuK: 9:57 - 11:13," & vbLf &
            "    Sunrise at 7:23, Sunset at 17:37," & vbLf &
            "    Moonrise at 22:52, Moonset at 13:11, Moon in Mith till 14:29"
        Dim preview = ImportParsers.Parse(ImportParsers.DetailKind, text, "dd.mm.yyyy", "auto")
        Assert.False(preview.Blocked)
        Dim day = preview.ParsedDays(0)
        Assert.Equal(New Date(2026, 10, 31), day.Date)
        Assert.Equal(2, day.Tithis.Count)
        Assert.Equal(2, day.Yogas.Count)
        Assert.Equal(3, day.Karanas.Count)
        Assert.Equal(New Date(2026, 11, 1, 5, 22, 0), day.Tithis(1).End)
        Assert.Equal(New Date(2026, 11, 1, 5, 5, 0), day.Yogas(1).End)
        Assert.DoesNotContain("dd.MM", day.Message)
    End Sub

    <Fact>
    Public Sub Sunrise_SingleDigitDay_AndTithiAfterMidnight()
        Dim preview = ImportParsers.Parse("", SunriseHeader() & vbLf & Sunrise24(), "dd.mm.yyyy", "auto")
        Assert.False(preview.Blocked)
        Dim day = preview.ParsedDays(0)
        Assert.Equal(New Date(2026, 10, 24), day.Date)
        Assert.Equal(New Date(2026, 10, 25, 2, 27, 0), day.Tithis(0).End)
        Assert.Contains(day.Planets, Function(planet) planet.Planet = "Mars" AndAlso planet.RashiNo = 4)
        Assert.Contains(day.Planets, Function(planet) planet.Planet = "Jup" AndAlso planet.RashiNo = 4)
        Assert.Contains(day.Planets, Function(planet) planet.Planet = "Ket" AndAlso planet.RashiNo = 5)
        Assert.Contains(day.Planets, Function(planet) planet.Planet = "Rah" AndAlso planet.RashiNo = 11)
        Assert.Contains(day.Planets, Function(planet) planet.Planet = "Moon" AndAlso planet.RashiNo = 12)
        Assert.Contains(day.Planets, Function(planet) planet.Planet = "Sat" AndAlso planet.RashiNo = 12)
    End Sub

    <Fact>
    Public Sub Sunrise_UnpaddedMarchDate_IsNotAFormatError()
        Dim day As Date
        Assert.True(PanchangFileParser.TryFileDate("1-03-2026", day))
        Assert.Equal(New Date(2026, 3, 1), day)
        Assert.True(PanchangFileParser.TryFileDate("24-10-2026", day))
        Assert.Equal(New Date(2026, 10, 24), day)
        Assert.True(PanchangFileParser.TryFileDate("October 31, 2026:", day))
        Assert.Equal(New Date(2026, 10, 31), day)
        Assert.False(MuhuratDate.TryParse("1-03-2026", "dd.mm.yyyy", day))
    End Sub

    <Fact>
    Public Sub Vriddhi_SharesTheLastRowsEnd()
        Dim header = "Gregorian Date" & vbTab & "Year" & vbTab & "Month" & vbTab & "FullDate" & vbTab & "YearName" & vbTab & "Ayana" & vbTab & "Ritu" & vbTab & "SidSolarMonth" & vbTab & "LunarMonth" & vbTab & "Paksha" & vbTab & "Tithi" & vbTab & "TithiEndTime" & vbTab & "RahuKala" & vbTab & "Day" & vbTab & "Nakshatra" & vbTab & "NakshatraEndTime" & vbTab & "Yoga" & vbTab & "Karana" & vbTab & "Sunrise" & vbTab & "Sunset"
        Dim row11 = "11-11-2026" & vbTab & "2026" & vbTab & "November" & vbTab & "11" & vbTab & "Parabhava" & vbTab & "Dakshinayana" & vbTab & "Sharad" & vbTab & "Tula" & vbTab & "Karthika" & vbTab & "Sukla" & vbTab & "Tritiya" & vbTab & "8:40" & vbTab & "12:31 - 13:44" & vbTab & "Wednesday" & vbTab & "Jye" & vbTab & "4:47" & vbTab & "Atiganda" & vbTab & "Taitula" & vbTab & "7:37" & vbTab & "17:24"
        Dim row12 = "12-11-2026" & vbTab & "2026" & vbTab & "November" & vbTab & "12" & vbTab & "Parabhava" & vbTab & "Dakshinayana" & vbTab & "Sharad" & vbTab & "Tula" & vbTab & "Karthika" & vbTab & "Sukla" & vbTab & "Tritiya" & vbTab & "8:40" & vbTab & "13:44 - 14:57" & vbTab & "Thursday" & vbTab & "Mool" & vbTab & "7:45" & vbTab & "Sukarman" & vbTab & "Garija" & vbTab & "7:38" & vbTab & "17:23"
        Dim row13 = "13-11-2026" & vbTab & "2026" & vbTab & "November" & vbTab & "13" & vbTab & "Parabhava" & vbTab & "Dakshinayana" & vbTab & "Sharad" & vbTab & "Tula" & vbTab & "Karthika" & vbTab & "Sukla" & vbTab & "Chaturthi" & vbTab & "11:14" & vbTab & "11:18 - 12:31" & vbTab & "Friday" & vbTab & "Mool" & vbTab & "7:45" & vbTab & "Dhriti" & vbTab & "Vishti" & vbTab & "7:40" & vbTab & "17:22"
        Dim preview = PanchangFileParser.Read(header & vbLf & row11 & vbLf & row12 & vbLf & row13)
        Assert.Equal(New Date(2026, 11, 12, 8, 40, 0), preview.ParsedDays(0).Tithis(0).End)
        Assert.Equal(preview.ParsedDays(0).Tithis(0).End, preview.ParsedDays(1).Tithis(0).End)
        Assert.Equal(New Date(2026, 11, 13, 7, 45, 0), preview.ParsedDays(1).Nakshatras(0).End)
        Assert.Equal(preview.ParsedDays(1).Nakshatras(0).End, preview.ParsedDays(2).Nakshatras(0).End)
    End Sub

    <Fact>
    Public Sub WholeDay_EndsAtTheNextSunrise()
        Dim text = "October 24, 2026:" & vbLf &
            "    Saturday, Sukla Trayodasi till 11:07," & vbLf &
            "    Sravanam (whole day), Harshana yoga till 12:41," & vbLf &
            "    Sunrise at 8:32, Sunset at 17:32," & vbLf &
            "    Moon in Meen (whole day)" & vbLf &
            "October 25, 2026:" & vbLf &
            "    Sunday, Sukla Chaturdasi till 9:27," & vbLf &
            "    Revati till 16:50, Siddha yoga till 9:00," & vbLf &
            "    Sunrise at 8:34, Sunset at 17:29,"
        Dim preview = PanchangFileParser.Read(text)
        Dim first = preview.ParsedDays(0)
        Assert.Equal(New Date(2026, 10, 25, 8, 34, 0), first.Nakshatras(0).End)
        Assert.Equal(New Date(2026, 10, 25, 8, 34, 0), first.MoonEnd)
        Assert.Equal(12, first.MoonRashi)
    End Sub

    <Fact>
    Public Sub DuplicateVarjya_IsStoredOnce()
        Dim text = "October 28, 2026:" & vbLf &
            "    Wednesday, Krishna Tritiya till 22:37," & vbLf &
            "    Varjya: 6:46* - 8:14*," & vbLf &
            "    Sunrise at 8:43, Sunset at 17:20," & vbLf &
            "October 29, 2026:" & vbLf &
            "    Thursday, Krishna Chaturthi till 19:41," & vbLf &
            "    Varjya: 6:46 - 8:14," & vbLf &
            "    Sunrise at 8:45, Sunset at 17:17,"
        Dim preview = PanchangFileParser.Read(text)
        Dim periods = preview.ParsedDays.SelectMany(Function(day) day.Periods).Where(Function(period) period.Kind = "VARJYA").ToList()
        Assert.Single(periods)
        Assert.Equal(New Date(2026, 10, 29, 6, 46, 0), periods(0).FromAt)
        Assert.Contains("already stored", preview.ParsedDays(1).Message)
    End Sub

    <Fact>
    Public Sub Overlap_OneMinute_IsInfo_AndReparseDoesNotAddADay()
        Assert.Equal("Info", PanchangFileParser.OverlapNote(New Date(2026, 10, 26, 21, 32, 0), New Date(2026, 10, 26, 21, 33, 0)))
        Assert.Equal("Warning", PanchangFileParser.OverlapNote(New Date(2026, 10, 26, 21, 32, 0), New Date(2026, 10, 26, 21, 40, 0)))
        Dim text = "October 31, 2026:" & vbLf & "    Saturday, Krishna Shashthi till 7:28," & vbLf & "    Sunrise at 7:23, Sunset at 17:37,"
        Dim first = PanchangFileParser.Read(text)
        Dim second = PanchangFileParser.Read(text)
        Assert.Equal(first.ParsedDays.Count, second.ParsedDays.Count)
        Assert.Equal(first.ParsedDays(0).Tithis(0).End, second.ParsedDays(0).Tithis(0).End)
    End Sub

    <Fact>
    Public Sub UploadedFiles_DoNotFailTheOldDateFormat()
        Dim detailPath = "C:\Users\Mhandev\Desktop\DETAIL_TXT.txt"
        Dim sunrisePath = "C:\Users\Mhandev\Desktop\SUNRISE_TSV.txt"
        If Not System.IO.File.Exists(detailPath) OrElse Not System.IO.File.Exists(sunrisePath) Then Return
        Dim detail = ImportParsers.Parse(ImportParsers.PanchangKind, System.IO.File.ReadAllText(detailPath), "dd.mm.yyyy", "auto")
        Dim sunrise = ImportParsers.Parse(ImportParsers.PanchangKind, System.IO.File.ReadAllText(sunrisePath), "dd.mm.yyyy", "auto")
        Assert.DoesNotContain(detail.Lines, Function(line) line.Message.Contains("dd.MM"))
        Assert.DoesNotContain(sunrise.Lines, Function(line) line.Message.Contains("dd.MM"))
        Assert.True(detail.Importable() > 0, FirstProblem(detail))
        Assert.True(sunrise.Importable() > 0, FirstProblem(sunrise))
    End Sub

    Private Shared Function FirstProblem(preview As ImportPreview) As String
        For Each line In preview.Lines
            If line.Status = "Error" Then Return line.Message
        Next
        Return preview.BlockReason
    End Function

    Private Shared Function SunriseHeader() As String
        Return "Gregorian Date" & vbTab & "Year" & vbTab & "Month" & vbTab & "FullDate" & vbTab & "YearName" & vbTab & "Ayana" & vbTab & "Ritu" & vbTab & "SidSolarMonth" & vbTab & "LunarMonth" & vbTab & "Paksha" & vbTab & "Tithi" & vbTab & "TithiEndTime" & vbTab & "RahuKala" & vbTab & "Day" & vbTab & "Nakshatra" & vbTab & "NakshatraEndTime" & vbTab & "Yoga" & vbTab & "Karana" & vbTab & "Varjya1Start" & vbTab & "Varjya1End" & vbTab & "Varjya2Start" & vbTab & "Varjya2End" & vbTab & "DurMuhurta1Start" & vbTab & "DurMuhurta1End" & vbTab & "DurMuhurta2Start" & vbTab & "DurMuhurta2End" & vbTab & "Sunrise" & vbTab & "Sunset" & vbTab & "1_Mesham" & vbTab & "2_Vrushabham" & vbTab & "3_Mithunam" & vbTab & "4_Karkatakam" & vbTab & "5_Simham" & vbTab & "6_Kanya" & vbTab & "7_Tula" & vbTab & "8_Vruschikam" & vbTab & "9_Dhanur" & vbTab & "10_Makaram" & vbTab & "11_Kumbham" & vbTab & "12_Meenam"
    End Function

    Private Shared Function Sunrise24() As String
        Dim cells(42) As String
        cells(0) = "24-10-2026"
        cells(4) = "Parabhava"
        cells(5) = "Dakshinayana"
        cells(6) = "Sharad"
        cells(7) = "Tula"
        cells(8) = "Aswayuja"
        cells(9) = "Sukla"
        cells(10) = "Chaturdasi"
        cells(11) = "2:27"
        cells(12) = "9:53 - 11:12"
        cells(13) = "Saturday"
        cells(14) = "UBha"
        cells(15) = "11:00"
        cells(16) = "Vyaghata"
        cells(17) = "Garija"
        cells(26) = "7:15"
        cells(27) = "17:46"
        cells(31) = "Mars, Jup"
        cells(32) = "Ket"
        cells(34) = "Sun, Merc, Ven"
        cells(38) = "Rah"
        cells(39) = "Moon, Sat"
        Return String.Join(vbTab, cells)
    End Function
End Class
