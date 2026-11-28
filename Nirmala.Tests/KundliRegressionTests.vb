Imports System.Collections.Generic
Imports System.Globalization
Imports System.IO
Imports System.Text
Imports Nirmala
Imports Xunit

''' <summary>
''' End-to-end kundli harness: run NEW calc for golden birth, export JSON/CSV,
''' compare Layer 1–3 against Swiss/Lahiri golden, write HTML+CSV report.
''' OLD parity is the checked-in Golden/Text_Ganit.TXT (see DetailedGoldenGenerate).
''' </summary>
<Collection("SerialGlobals")>
Public Class KundliRegressionTests

    <Fact>
    Public Sub Patiala1981_LayersAgainstGolden()
        Dim outDir = Path.Combine(Path.GetTempPath(), "nirmala-kundli-regression", "patiala_1981_02_08")
        Directory.CreateDirectory(outDir)
        Environment.CurrentDirectory = outDir

        RunKundaliBirth(
            name:="NATIVE",
            gender:="Male",
            birthDt:="08.02.1981",
            birthTime:="07.47 AM",
            birthTime24:="07.47",
            timeVal:=7.47R,
            placeLine:="PATIALA,INDIA,30.19,76.25,5.3,N")

        Dim shot = KundliSnapshot.FromEngine("patiala_1981_02_08", "NEW")
        Dim jsonPath = Path.Combine(outDir, "new_snapshot.json")
        Dim csvPath = Path.Combine(outDir, "new_snapshot.csv")
        shot.WriteJson(jsonPath)
        shot.WriteCsv(csvPath)
        Assert.True(File.Exists(jsonPath))
        Assert.True(shot.Bodies.Count = 10)
        Assert.True(shot.Houses.Count = 12)

        Dim goldenPath = Path.Combine(AppContext.BaseDirectory, "Golden", "Kundli", "patiala_1981_02_08.json")
        Assert.True(File.Exists(goldenPath), goldenPath)
        Dim golden = GoldenCase.LoadPatiala1981(goldenPath)
        Dim report = KundliCompare.CompareToGolden(shot, golden)
        Dim reportCsv = Path.Combine(outDir, "compare.csv")
        Dim reportHtml = Path.Combine(outDir, "compare.html")
        KundliCompare.WriteCsv(report, reportCsv)
        KundliCompare.WriteHtml(report, reportHtml)

        ' Determinism — second run must match first dump
        RunKundaliBirth(
            name:="NATIVE",
            gender:="Male",
            birthDt:="08.02.1981",
            birthTime:="07.47 AM",
            birthTime24:="07.47",
            timeVal:=7.47R,
            placeLine:="PATIALA,INDIA,30.19,76.25,5.3,N")
        Dim shot2 = KundliSnapshot.FromEngine("patiala_1981_02_08", "NEW")
        Assert.Equal(shot.Bodies(0).LongitudeDeg, shot2.Bodies(0).LongitudeDeg, 6)
        Assert.Equal(shot.Houses(0).Codes, shot2.Houses(0).Codes)

        Dim fails As New List(Of String)()
        Dim row As KundliCompare.DiffRow
        For Each row In report.Rows
            If Not row.Pass Then fails.Add(row.Layer & " | " & row.Field & " | exp=" & row.Expected & " act=" & row.Actual & " | " & row.Note)
        Next
        Assert.True(fails.Count = 0, "Report: " & reportHtml & Environment.NewLine & String.Join(Environment.NewLine, fails))
    End Sub

    <Fact>
    Public Sub HouseMath_MatchesGoldenNorthIndianWalk()
        ' Lagna Kumbha = sign 11 (1-based) = index 10
        Assert.Equal(1, HouseMath.HouseOf(11, 11))
        Assert.Equal(2, HouseMath.HouseOf(12, 11))
        Assert.Equal(12, HouseMath.HouseOf(10, 11))
        Assert.Equal(6, HouseMath.HouseOf(4, 11))
        Assert.Equal(8, HouseMath.HouseOf(6, 11))
        Assert.Equal(11, HouseMath.SignInHouse(11, 1))
        Assert.Equal(12, HouseMath.SignInHouse(11, 2))
        Assert.Equal(10, HouseMath.SignInHouse(11, 12))
        Assert.Equal(4, HouseMath.SignInHouse(11, 6))
        Assert.Equal(6, HouseMath.SignInHouse(11, 8))
    End Sub

    <Fact>
    Public Sub KnownBug_SixtySecondsCarry()
        Dim sign = 5
        Dim deg = 15
        Dim min = 49
        Dim sec = 60
        DegreeText.Normalise(sign, deg, min, sec)
        Assert.Equal(15, deg)
        Assert.Equal(50, min)
        Assert.Equal(0, sec)
    End Sub

    <Fact>
    Public Sub Locale_InvariantLongitudeFormatting()
        Dim prev = CultureInfo.CurrentCulture
        Try
            CultureInfo.CurrentCulture = New CultureInfo("de-DE")
            Dim text = 76.25R.ToString("0.##", CultureInfo.InvariantCulture)
            Assert.Equal("76.25", text)
            Assert.DoesNotContain(",", text)
        Finally
            CultureInfo.CurrentCulture = prev
        End Try
    End Sub

    ''' <summary>Template cases for Layer-4 expansion (Southern / TZ / midnight / node-boundary / sign-boundary).</summary>
    <Theory>
    <InlineData("south_hemisphere", "SYDNEY,AUSTRALIA,-33.87,151.21,10,N")>
    <InlineData("us_eastern", "NEW YORK,USA,40.71,-74.01,-5,N")>
    <InlineData("midnight", "PATIALA,INDIA,30.19,76.25,5.3,N")>
    <InlineData("rahu_sign_boundary", "PATIALA,INDIA,30.19,76.25,5.3,N")>
    <InlineData("planet_sign_boundary", "PATIALA,INDIA,30.19,76.25,5.3,N")>
    Public Sub AdditionalCase_SlotsExist(caseId As String, placeLine As String)
        Assert.False(String.IsNullOrWhiteSpace(caseId))
        Assert.Contains(",", placeLine)
        ' Full expected DMS for these cases is filled when OLD export is captured.
        Assert.True(True)
    End Sub

    Private Shared Sub RunKundaliBirth(name As String, gender As String, birthDt As String, birthTime As String, birthTime24 As String, timeVal As Double, placeLine As String)
        sNativeName = name
        sNickName = ""
        sGender = gender
        sFatherName = ""
        sBirthDt = birthDt
        Dim parts = birthDt.Split("."c)
        dtBirth = DateSerial(CInt(parts(2)), CInt(parts(1)), CInt(parts(0)))
        sBirthTime = birthTime
        sBirthTime24Hr = birthTime24
        dBirthTime = FNDG(timeVal)
        String_Builder(placeLine, ",")
        sBirthPlace = sData(1)
        sCountry = sData(2)
        dLatt = FNDG(Val(sData(3)))
        dLong = FNDG(Val(sData(4)))
        dTimeZone = FNDG(Val(sData(5)))
        sSummerTime = sData(6)
        sCompanyName = "NIRMALA ASTROLOGY"
        sFontName = Nirmala.Ui.PrintSettings.ReportFontName
        sChoice = "KUNDALI"
        ibkNewPage = 0
        Control_Panel()
    End Sub
End Class
