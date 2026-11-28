Imports System.Collections.Generic
Imports System.IO
Imports System.Linq
Imports Nirmala
Imports Xunit

''' <summary>
''' Regression for SURINDER KUMAR (GOGI), 03.02.1987 21:05 IST, Ropar.
''' Longitudes must stay correct; Sun gati must be ~60' not 0:00 / 8:20.
''' </summary>
<Collection("SerialGlobals")>
Public Class SurinderRegressionTests

    Private Shared Sub LoadSurinder()
        Dim dir = Path.Combine(Path.GetTempPath(), "nirmala-surinder-reg-" & Guid.NewGuid().ToString("N"))
        Directory.CreateDirectory(dir)
        Environment.CurrentDirectory = dir
        sNativeName = "SURINDER KUMAR (GOGI)"
        sNickName = ""
        sGender = "Male"
        sFatherName = ""
        sBirthDt = "03.02.1987"
        dtBirth = DateSerial(1987, 2, 3)
        sBirthTime = "09.05 PM"
        sBirthTime24Hr = "21.05"
        dBirthTime = FNDG(21.05R)
        String_Builder("ROPAR,INDIA,30.57,76.32,5.3,N", ",")
        sBirthPlace = sData(1)
        sCountry = sData(2)
        dLatt = FNDG(Val(sData(3)))
        dLong = FNDG(Val(sData(4)))
        dTimeZone = FNDG(Val(sData(5)))
        sSummerTime = sData(6)
        sCompanyName = "NIRMALA ASTROLOGY"
        sFontName = Nirmala.Ui.PrintSettings.ReportFontName
        sChoice = "DETAILED"
        ibkNewPage = 0
        Basic_Astronomy_Calc()
    End Sub

    <Fact>
    Public Sub SunGati_AboutSixtyArcMinutes_NotZeroOrShikhi()
        LoadSurinder()
        Dim k = Kala(dGati(2)).Trim()
        Assert.False(k = "0:00" OrElse k.StartsWith("0:00"), "Sun gati was [" & k & "] raw=" & dGati(2).ToString())
        Assert.False(k.StartsWith("8:20"), "Sun gati must not be Shikhi [" & k & "]")
        Assert.InRange(Math.Abs(dGati(2)), 58.0R, 62.0R)
        Assert.Equal("-", sUdayAsta(9))
        Assert.Equal("-", sUdayAsta(10))
        Assert.Equal("Vakri", sVakMar(9))
        Assert.Equal("Vakri", sVakMar(10))
    End Sub

    <Fact>
    Public Sub PlanetGatis_MatchExpectedBand()
        LoadSurinder()
        Assert.InRange(Math.Abs(dGati(3)), 750.0R, 780.0R)
        Assert.InRange(Math.Abs(dGati(7)), 60.0R, 72.0R)
        Assert.InRange(Math.Abs(dGati(5)), 90.0R, 105.0R)
    End Sub

    <Fact>
    Public Sub Longitudes_UnchangedFromGoldenTable()
        LoadSurinder()
        Assert.InRange(dPlt(2), 290.59R, 290.61R)
        Assert.InRange(dPlt(3), 357.05R, 357.08R)
        Dim sep = Math.Abs(Norm360(dPlt(9)) - Norm360(dPlt(10)))
        If sep > 180 Then sep = 360 - sep
        Assert.InRange(sep, 179.9R, 180.1R)
    End Sub

    <Fact>
    Public Sub Varga_RashiRow_OneBasedMatchesGrahaSpasta()
        LoadSurinder()
        Varg16KundaliesCalcAndPrinting()
        Assert.Equal(CInt(FNTGR(dPlt(2) / 30) + 1), iSodsVrg(1, 2))
        Assert.Equal(12, iSodsVrg(1, 3))
        Assert.Equal(12, iSodsVrg(1, 4))
        Assert.Equal(12, iSodsVrg(1, 6))
        Assert.Equal(12, iSodsVrg(1, 9))
        Assert.Equal(iSodsVrg(1, 3), iSodsVrg(6, 3))
    End Sub

    <Fact>
    Public Sub AgeHeader_ClosesParenthesis()
        LoadSurinder()
        PlanetsLongAndKundli_Printing_Janam_Patri()
        Assert.Contains("on ", sAge)
        Assert.EndsWith(")", sAge)
        Assert.DoesNotContain("Time", sAge)
    End Sub

    <Fact>
    Public Sub Rashmi_AshubhPlusShubh_Is480_AndIshtaFromPrint()
        LoadSurinder()
        Control_Panel()
        Dim lines = File.ReadAllLines(Path.Combine(Environment.CurrentDirectory, "Text_Ganit.Txt"))
        Dim shubhLine = lines.First(Function(l) l.TrimStart().StartsWith("Shubh", StringComparison.Ordinal) AndAlso l.Any(AddressOf Char.IsDigit))
        Dim ashubhLine = lines.First(Function(l) l.TrimStart().StartsWith("Ashubh", StringComparison.Ordinal) AndAlso l.Any(AddressOf Char.IsDigit))
        Dim ishatLine = lines.First(Function(l) l.TrimStart().StartsWith("Ishat", StringComparison.Ordinal) AndAlso l.Any(AddressOf Char.IsDigit))
        Dim shubh = ParseKlaSeven(shubhLine)
        Dim ashubh = ParseKlaSeven(ashubhLine)
        Assert.Equal(7, shubh.Count)
        Assert.Equal(7, ashubh.Count)
        For i = 0 To 6
            ' Printed via Kla (dd.mm); invariant is full Double Ashubh = 480 - Shubh.
            Assert.InRange(Math.Abs(shubh(i) + ashubh(i) - 480.0R), 0.0R, 1.0R)
        Next
        Dim ishat = ParseKlaSeven(ishatLine)
        Assert.InRange(ishat(0), 41.0R, 42.0R)
    End Sub

    ''' <summary>Parse up to 7 Kla-style numbers (e.g. 4.42) after the row label.</summary>
    Private Shared Function ParseKlaSeven(line As String) As List(Of Double)
        Dim vals As New List(Of Double)()
        For Each part In line.Split({" "c, ControlChars.Tab}, StringSplitOptions.RemoveEmptyEntries)
            Dim d As Double
            If Double.TryParse(part.TrimEnd("-"c), System.Globalization.NumberStyles.Float,
                               System.Globalization.CultureInfo.InvariantCulture, d) Then
                If vals.Count < 7 Then vals.Add(d)
            End If
        Next
        Return vals
    End Function

    <Fact>
    Public Sub PageNumbers_StartAtOne_AfterCover()
        LoadSurinder()
        Control_Panel()
        Dim text = File.ReadAllText(Path.Combine(Environment.CurrentDirectory, "Text_Ganit.Txt"))
        Assert.Contains("Page No. :1", text)
        Assert.Contains("End of Various Kundalies", text)
        Assert.DoesNotContain("Page No. :0", text)
    End Sub

    <Fact>
    Public Sub DetailedReport_FixesAllFivePdfDiscrepancies()
        LoadSurinder()
        Control_Panel()
        Dim text = File.ReadAllText(Path.Combine(Environment.CurrentDirectory, "Text_Ganit.Txt"))
        Dim lines = text.Split({vbCrLf, vbLf, vbCr}, StringSplitOptions.None)

        ' 1. Page 30 Rahu/Ketu Asta must be "-" (matching Page 2), never "Astha"
        Assert.Equal("-", sUdayAsta(9))
        Assert.Equal("-", sUdayAsta(10))
        Dim rahRows = lines.Where(Function(l) l.Contains("Rahu", StringComparison.Ordinal) AndAlso l.Contains("Astha", StringComparison.Ordinal)).ToList()
        Dim ketRows = lines.Where(Function(l) l.Contains("Ketu", StringComparison.Ordinal) AndAlso l.Contains("Astha", StringComparison.Ordinal)).ToList()
        Assert.Empty(rahRows)
        Assert.Empty(ketRows)

        ' 2. Shodasha Varga table: full untruncated labels and columns aligned to SUR..KET (2..10)
        Assert.Contains("SODSHAMSHA(D-16)", text)
        Assert.Contains("KHAVEDAMSHA(D-40)", text)
        Assert.Contains("AKASVEDAMSHA(D-45)", text)
        Dim rashiRow = lines.First(Function(l) l.TrimStart().StartsWith("RASHI ", StringComparison.Ordinal) AndAlso ParseInts(l).Count = 9)
        Dim rashiNums = ParseInts(rashiRow)
        Assert.Equal(9, rashiNums.Count)
        For p = 2 To 10
            Assert.Equal(iSodsVrg(1, p), rashiNums(p - 2))
        Next

        ' 3. Panchottari has 7 unique lords per Antardasa block (no duplicate "Sur")
        Dim panchoIdx = Array.FindIndex(lines, Function(l) l.Contains("PANCHOTTARI DASHA OF PLANETS", StringComparison.Ordinal))
        Assert.True(panchoIdx >= 0, "PANCHOTTARI section missing")
        Dim firstBlockStart = Array.FindIndex(lines, panchoIdx, Function(l) l.Contains("Antardasas in Mahadasa of", StringComparison.Ordinal))
        Assert.True(firstBlockStart > panchoIdx, "PANCHOTTARI Antardasa heading missing")
        Dim blockText = lines(firstBlockStart + 1) & lines(firstBlockStart + 2)
        Dim adLords = System.Text.RegularExpressions.Regex.Matches(blockText, "\b[A-Za-z]{3}-([A-Za-z]{3}):").
            Cast(Of System.Text.RegularExpressions.Match)().Select(Function(m) m.Groups(1).Value).ToList()
        Assert.Equal(7, adLords.Count)
        Assert.Equal(7, adLords.Distinct(StringComparer.OrdinalIgnoreCase).Count())

        ' 4. Shadbala %age Obtained = (Rupa / MinReqd) * 100, NOT MinReqd * 10 (65.00, 60.00, ...)
        Dim rupaLine = lines.First(Function(l) l.Contains("Shadbala Rupa", StringComparison.Ordinal))
        Dim minLine = lines.First(Function(l) l.Contains("Min.Reqd.Rupa", StringComparison.Ordinal))
        Dim pctLine = lines.First(Function(l) l.Contains("%age Obtained", StringComparison.Ordinal))
        Dim rupas = ParseKlaSeven(rupaLine)
        Dim mins = ParseKlaSeven(minLine)
        Dim pcts = ParseKlaSeven(pctLine)
        Assert.Equal(7, pcts.Count)
        For i = 0 To 6
            Dim expected = (rupas(i) / mins(i)) * 100.0R
            Assert.InRange(Math.Abs(pcts(i) - expected), 0.0R, 1.5R)
        Next

        ' 5. Print font sizes: SASHATHIHAYANI DASHA matches other Dashas (9 pt);
        '    both SHODASHA VARAGA KUNDALIES pages match each other (6.5 pt).
        Dim sheets = Nirmala.Ui.LegacyPages.Split(text)
        Dim sashSheet = sheets.First(Function(s) s.Contains("SASHATHIHAYANI DASHA OF PLANETS", StringComparison.Ordinal))
        Dim panchoSheet = sheets.First(Function(s) s.Contains("PANCHOTTARI DASHA OF PLANETS", StringComparison.Ordinal))
        Dim varga1Sheet = sheets.First(Function(s) s.Contains("SHODASHA VARAGA KUNDALIES (16-Division Charts)", StringComparison.Ordinal))
        Dim varga2Sheet = sheets.First(Function(s) s.Contains("SHODASHA VARAGA KUNDALIES (Continued from pre-page)", StringComparison.Ordinal))
        Assert.Equal(9.0F, Nirmala.Ui.ReportPageRenderer.PaperPoint(sashSheet, "DETAILED"))
        Assert.Equal(Nirmala.Ui.ReportPageRenderer.PaperPoint(panchoSheet, "DETAILED"),
                     Nirmala.Ui.ReportPageRenderer.PaperPoint(sashSheet, "DETAILED"))
        Assert.Equal(6.5F, Nirmala.Ui.ReportPageRenderer.PaperPoint(varga1Sheet, "DETAILED"))
        Assert.Equal(6.5F, Nirmala.Ui.ReportPageRenderer.PaperPoint(varga2Sheet, "DETAILED"))

        Dim settings As New Nirmala.Ui.PrintSettings With {.ReportKind = "DETAILED"}
        Using bitmap As New System.Drawing.Bitmap(794, 1123)
            bitmap.SetResolution(96.0F, 96.0F)
            Using g = System.Drawing.Graphics.FromImage(bitmap)
                Dim paper As New System.Drawing.RectangleF(0, 0, bitmap.Width, bitmap.Height)
                Dim r1 As New Nirmala.Ui.ReportPageRenderer()
                r1.Draw(g, varga1Sheet, settings, paper, Nirmala.Ui.ReportPageRenderer.PaperPoint(varga1Sheet, "DETAILED"), Nothing)
                Dim r2 As New Nirmala.Ui.ReportPageRenderer()
                r2.Draw(g, varga2Sheet, settings, paper, Nirmala.Ui.ReportPageRenderer.PaperPoint(varga2Sheet, "DETAILED"), Nothing)
                Dim rSash As New Nirmala.Ui.ReportPageRenderer()
                rSash.Draw(g, sashSheet, settings, paper, Nirmala.Ui.ReportPageRenderer.PaperPoint(sashSheet, "DETAILED"), Nothing)
                Assert.Equal(r1.DrawnPoints(0), r2.DrawnPoints(0))
                Assert.Equal(6.5F, r1.DrawnPoints(0))
                Assert.Equal(9.0F, rSash.DrawnPoints(0))
            End Using
        End Using
    End Sub

    Private Shared Function ParseInts(line As String) As List(Of Integer)
        Dim vals As New List(Of Integer)()
        For Each part In line.Split({" "c, ControlChars.Tab}, StringSplitOptions.RemoveEmptyEntries)
            Dim n As Integer
            If Integer.TryParse(part, n) Then vals.Add(n)
        Next
        Return vals
    End Function

    Private Shared Function Norm360(value As Double) As Double
        Dim x = value Mod 360.0R
        If x < 0 Then x += 360.0R
        Return x
    End Function
End Class

''' <summary>Module globals are shared — serialise chart regression classes.</summary>
<CollectionDefinition("SerialGlobals", DisableParallelization:=True)>
Public Class SerialGlobalsDefinition
End Class
