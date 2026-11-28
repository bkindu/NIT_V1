Imports System.Collections.Generic
Imports System.Drawing
Imports System.IO
Imports System.Threading
Imports System.Windows.Forms
Imports Nirmala.Ui
Imports Xunit

Public Class TextGanitPreviewTests

    <Fact>
    Public Sub PageRange_ParsesSingleListRangeSpacesAndReverse()
        Dim pages As IReadOnlyList(Of Integer) = Nothing
        Dim message = ""
        Assert.True(PageRangeParser.TryParse("1", 10, pages, message))
        Assert.Equal(New Integer() {1}, pages)
        Assert.True(PageRangeParser.TryParse("1,3,5-7", 10, pages, message))
        Assert.Equal(New Integer() {1, 3, 5, 6, 7}, pages)
        Assert.True(PageRangeParser.TryParse(" 1, 3, 5 - 7 ", 10, pages, message))
        Assert.Equal(New Integer() {1, 3, 5, 6, 7}, pages)
        Assert.True(PageRangeParser.TryParse("7-5", 10, pages, message))
        Assert.Equal(New Integer() {5, 6, 7}, pages)
    End Sub

    <Fact>
    Public Sub PageRange_RejectsOutOfRange()
        Dim pages As IReadOnlyList(Of Integer) = Nothing
        Dim message = ""
        Assert.False(PageRangeParser.TryParse("1,12", 10, pages, message))
        Assert.Contains("outside", message)
    End Sub

    <Fact>
    Public Sub Margins_ClampToZeroAndFifty()
        Assert.Equal(0, PrintSettings.ClampMargin(-4))
        Assert.Equal(50, PrintSettings.ClampMargin(80))
        Assert.Equal(15, PrintSettings.ClampMargin(15))
    End Sub

    <Fact>
    Public Sub FitSize_ShrinksWhenTheLineIsWiderThanThePaper()
        Dim wide = New String("W"c, 400)
        Dim settings As New PrintSettings()
        Dim fitted = ReportPageRenderer.FitSize(New String() {wide}, settings)
        Dim roomy = ReportPageRenderer.FitSize(New String() {"W"}, settings)
        Assert.True(fitted < roomy)
        Assert.InRange(fitted, 5.0F, 20.0F)
    End Sub

    <Fact>
    Public Sub TallSheet_ShrinksVerticallySoFooterNeverClips()
        Dim lines As New List(Of String)()
        For i = 1 To 113
            lines.Add("Row " & i.ToString("000") & "  " & New String("-"c, 60))
        Next
        lines.Add("End of Various Kundalies")
        lines.Add("Page No. :17")
        Dim page = String.Join(vbLf, lines)
        Dim settings As New PrintSettings()
        Using bitmap As New Drawing.Bitmap(794, 1123)
            bitmap.SetResolution(96.0F, 96.0F)
            Using g = Drawing.Graphics.FromImage(bitmap)
                Dim renderer As New ReportPageRenderer()
                Dim paper = New Drawing.RectangleF(0, 0, bitmap.Width, bitmap.Height)
                renderer.Draw(g, page, settings, paper, 6.5F, Nothing)
                Assert.Equal(lines.Count, renderer.DrawnLines.Count)
                Assert.Equal("Page No. :17", renderer.DrawnLines(renderer.DrawnLines.Count - 1))
                Dim usedPt = renderer.DrawnPoints(0)
                Dim contentH = paper.Height - (settings.TopPt() + settings.BottomPt()) * 96.0F / 72.0F
                Dim totalH = lines.Count * PrintSettings.LinePitchPt(usedPt) * 96.0F / 72.0F
                Assert.True(usedPt < 6.5F, "Expected vertical shrink below 6.5 pt, got " & usedPt)
                Assert.True(totalH <= contentH, "Rendered height " & totalH & " exceeded content height " & contentH)
            End Using
        End Using
    End Sub

    <Fact>
    Public Sub MatchMaking_PaginateWrapsLongProse_SoAllProsePagesKeepUniform8Pt()
        Dim longProse = "     Further, it is worth consideration as to which caste, native belongs to. " &
            "If the boy belong to BRAHMIN, KSATRIYA, VAISYA or SOODRA caste because NADI Dosha is inauspicious " &
            "for BRAHMINs, VARAN for KSATRIYAs, GANA for VAISAYAs and YONI for SOODRAs as per Salok:-"
        Dim raw = "GUNA MATCHING" & vbLf & longProse & vbLf & "Normal line of match text."
        Dim settings As New PrintSettings With {.ReportKind = "MATCH_MAKING"}
        Dim pages = ReportPageRenderer.Paginate(New String() {raw}, settings)
        Assert.True(pages.Count >= 1)
        For Each l In LegacyPages.LinesOf(pages(0))
            Assert.True(l.Length <= 90, "Unwrapped prose line length=" & l.Length)
        Next
        Using bitmap As New Drawing.Bitmap(794, 1123)
            bitmap.SetResolution(96.0F, 96.0F)
            Using g = Drawing.Graphics.FromImage(bitmap)
                Dim renderer As New ReportPageRenderer()
                Dim paper = New Drawing.RectangleF(0, 0, bitmap.Width, bitmap.Height)
                Dim pt = ReportPageRenderer.PaperPoint(pages(0), "MATCH_MAKING")
                renderer.Draw(g, pages(0), settings, paper, pt, Nothing)
                Assert.Equal(8.0F, renderer.DrawnPoints(0))
                Assert.False(renderer.LastGraphRendered)
            End Using
        End Using
    End Sub

    <Fact>
    Public Sub MatchGraph_ParsesAshtakoota_AndColorsGreenOrRedByResult()
        Dim goodTable = String.Join(vbLf, {
            "                                   ASATA KOOT MILAN",
            "                                   ================",
            "VARAN         Kshatriya  Vaishya      1              1              1    No        Work",
            "VASAYA        Manav      Manav        2              2              2    No        Dominance",
            "TARA          Sampat     Sadhak       3              3              3    No        Destiny",
            "YONI          Ashwa      Gaja         2              2              4    No        Mentality",
            "RASHIS MAITRI Guru       Surya        5              5              5    No        Compatibility",
            "GANA          Dev        Rakshas      0              0              6    Yes       Gun Level",
            "BHAKOOT       2-12       2-12         7              7              7    No        Love",
            "NADI          Adi        Madhya       8              8              8    No        Health",
            "                         GUN YOGA:   28.0           28.0           36"
        })
        Dim good = MatchGraphRenderer.TryParse(goodTable)
        Assert.NotNull(good)
        Assert.Equal(8, good.Items.Count)
        Assert.True(good.IsOverallGood)
        Assert.Equal("EXCELLENT MATCH", good.VerdictText)
        Assert.Equal(Nirmala.Ui.Theme.Success, MatchGraphRenderer.LineInk("                         GUN YOGA:   28.0           28.0           36", good).Value)
        Assert.Equal(Nirmala.Ui.Theme.Success, MatchGraphRenderer.LineInk("NADI          Adi        Madhya       8              8              8    No        Health", good).Value)
        Assert.Equal(Nirmala.Ui.Theme.Error, MatchGraphRenderer.LineInk("GANA          Dev        Rakshas      0              0              6    Yes       Gun Level", good).Value)

        Dim lowTable = goodTable.Replace("28.0", "13.5").Replace("8              8              8    No", "0              0              8    Yes")
        Dim low = MatchGraphRenderer.TryParse(lowTable)
        Assert.NotNull(low)
        Assert.False(low.IsOverallGood)
        Assert.Equal("NOT SUITABLE", low.VerdictText)
        Assert.Equal(Nirmala.Ui.Theme.Error, MatchGraphRenderer.LineInk("                         GUN YOGA:   13.5           13.5           36", low).Value)

        Dim settings As New PrintSettings With {.ReportKind = "MATCH_MAKING"}
        Using bitmap As New Drawing.Bitmap(794, 1123)
            bitmap.SetResolution(96.0F, 96.0F)
            Using g = Drawing.Graphics.FromImage(bitmap)
                Dim renderer As New ReportPageRenderer()
                renderer.Draw(g, goodTable, settings, New Drawing.RectangleF(0, 0, bitmap.Width, bitmap.Height), 8.0F, Nothing)
                Assert.True(renderer.LastGraphRendered)
            End Using
        End Using
    End Sub

    <Fact>
    Public Sub Numerology_PaginateWrapsLongParagraphs_SoAllPagesKeepUniform9Pt()
        Dim longPara = "       Your birth number is '4'. It is written in ancient books not to extend its power as from a worldly standpoint, this number is not a lucky one. It indicates that the native will have to face up and downs, treacheries, mysterious problems in the run of their lives besides heavy responsibility. If wealthy then without happiness, if in love, called on to pay too high a price."
        Dim raw = "L I F E   R E A D I N G  -  N U M E R O L O G Y" & vbLf & longPara & vbLf & "YOUR NAME NUMBER IS 5"
        Dim settings As New PrintSettings With {.ReportKind = "NUMEROLOGY"}
        Dim pages = ReportPageRenderer.Paginate(New String() {raw}, settings)
        Assert.True(pages.Count >= 1)
        For Each l In LegacyPages.LinesOf(pages(0))
            Assert.True(l.Length <= 86, "Unwrapped Numerology line length=" & l.Length)
        Next
        Using bitmap As New Drawing.Bitmap(794, 1123)
            bitmap.SetResolution(96.0F, 96.0F)
            Using g = Drawing.Graphics.FromImage(bitmap)
                Dim renderer As New ReportPageRenderer()
                Dim paper = New Drawing.RectangleF(0, 0, bitmap.Width, bitmap.Height)
                renderer.Draw(g, pages(0), settings, paper, ReportPageRenderer.PaperPoint(pages(0), "NUMEROLOGY"), Nothing)
                Assert.Equal(9.0F, renderer.DrawnPoints(0))
            End Using
        End Using
    End Sub

    <Fact>
    Public Sub VarshPhal_FirstPageUsesCourierNewAndUniform8Pt_MatchingPhaladeshPages()
        Dim mathPage = String.Join(vbLf, {
            "               VARSH PHAL OF SURINDER KUMAR",
            "     GRAHA SPASTA       VARSHA DASA                    SAHAMS",
            "     ----------------  ----------------  ------------------------------------------",
            "JANAM KUNDLI",
            "     BAL SADHAN                                 PANCH-ADHIKARI"
        })
        Dim readingPage = "..." & vbLf & "03.02.2026 - 05.05.2026 SUR" & vbLf &
            "During this period the native gets good progress in business, support from elders, travel for auspicious ceremonies, gains through government contacts and improvement in overall health and family peace."

        Dim hindiSettings As New PrintSettings With {.ReportKind = "VARSH", .FaceName = "Kundli"}
        Assert.Equal(PrintSettings.ReportFontName, ReportPageRenderer.FaceForSheet(hindiSettings, mathPage))
        Assert.Equal("Kundli", ReportPageRenderer.FaceForSheet(hindiSettings, readingPage))

        Dim engSettings As New PrintSettings With {.ReportKind = "VARSH"}
        Dim pages = ReportPageRenderer.Paginate(New String() {mathPage, readingPage}, engSettings)
        Assert.Equal(2, pages.Count)
        Using bitmap As New Drawing.Bitmap(794, 1123)
            bitmap.SetResolution(96.0F, 96.0F)
            Using g = Drawing.Graphics.FromImage(bitmap)
                Dim paper = New Drawing.RectangleF(0, 0, bitmap.Width, bitmap.Height)
                Dim r1 As New ReportPageRenderer()
                r1.Draw(g, pages(0), engSettings, paper, ReportPageRenderer.PaperPoint(pages(0), "VARSH"), Nothing)
                Dim r2 As New ReportPageRenderer()
                r2.Draw(g, pages(1), engSettings, paper, ReportPageRenderer.PaperPoint(pages(1), "VARSH"), Nothing)
                Assert.Equal(8.0F, r1.DrawnPoints(0))
                Assert.Equal(8.0F, r2.DrawnPoints(0))
            End Using
        End Using
    End Sub

    <Fact>
    Public Sub PhalitPrint_DropsEmptyFormFeedSections_NeverEmitsBlankPages()
        Dim raw = vbCrLf & ChrW(12) & vbCrLf &
            "LIFE READING OF SURINDER KUMAR" & vbCrLf & "Section 1 content." & vbCrLf &
            ChrW(12) & vbCrLf & "   " & vbCrLf &
            ChrW(12) & vbCrLf &
            "Section 2 Dasha Phal content." & vbCrLf &
            ChrW(12) & vbCrLf & vbCrLf
        Dim sections = PhalitPrintHelper.SplitNonEmptySections(raw)
        Assert.Equal(2, sections.Count)
        Assert.Contains("Section 1 content.", sections(0))
        Assert.Equal("Section 2 Dasha Phal content.", sections(1))

        Using bitmap As New Drawing.Bitmap(794, 1123)
            bitmap.SetResolution(96.0F, 96.0F)
            Using g = Drawing.Graphics.FromImage(bitmap)
                Dim pages = PhalitPrintHelper.Paginate(g, raw, Nirmala.Ui.Theme.Mono, New Drawing.RectangleF(50, 50, 694, 1023))
                Assert.Equal(2, pages.Count)
                For Each p In pages
                    Assert.False(String.IsNullOrWhiteSpace(p))
                Next
            End Using
        End Using
    End Sub

    <Fact>
    Public Sub DrawnText_MatchesTheBuilderCharacterForCharacter()
        Dim report = "Sani row stays" & vbLf & "Page No. :1" & ChrW(12) & "Next sheet" & vbLf & "Page No. :2"
        Dim builder As New StoredReportBuilder("Horoscope", report)
        Dim pages = LegacyPages.Split(builder.Build())
        Assert.Equal(2, pages.Count)
        Dim settings As New PrintSettings()
        Dim size = ReportPageRenderer.FitSize(pages, settings)
        Dim index = 0
        For Each page In pages
            Using bitmap As New Drawing.Bitmap(794, 1123)
                Using g = Drawing.Graphics.FromImage(bitmap)
                    Dim renderer As New ReportPageRenderer()
                    renderer.Draw(g, page, settings, New Drawing.RectangleF(0, 0, bitmap.Width, bitmap.Height), size, Nothing)
                    Assert.Equal(LegacyPages.LinesOf(page), renderer.DrawnLines)
                End Using
            End Using
            index += 1
        Next
        Assert.Equal("Page No. :1", LegacyPages.LinesOf(pages(0))(1))
        Assert.Equal("Next sheet", LegacyPages.LinesOf(pages(1))(0))
    End Sub

    <Fact>
    Public Sub Search_NextAndPreviousStayInsideTheReport()
        Dim job As New PrintJobContext With {.Horoscope = New StoredReportBuilder("Horoscope", "alpha" & vbLf & "Page No. :1" & ChrW(12) & "alpha beta")}
        Dim model As New TextGanitViewModel(job, New FileSettingsStore(Path.GetTempFileName()))
        model.SearchText = "alpha"
        model.SearchAgain()
        Assert.Equal("1 of 2", model.SearchHint)
        Assert.Equal(0, model.PageIndex)
        model.NextMatch()
        Assert.Equal(1, model.PageIndex)
        Assert.Equal("2 of 2", model.SearchHint)
        model.NextMatch()
        Assert.Equal(0, model.PageIndex)
        model.PreviousMatch()
        Assert.Equal(1, model.PageIndex)
    End Sub

    <Fact>
    Public Sub Navigation_StopsAtTheEnds()
        Dim job As New PrintJobContext With {.Horoscope = New StoredReportBuilder("Horoscope", "a" & vbLf & "Page No. :1" & ChrW(12) & "b" & vbLf & "Page No. :2")}
        Dim model As New TextGanitViewModel(job, New FileSettingsStore(Path.GetTempFileName()))
        Assert.False(model.CanGoBack)
        model.PreviousPage()
        Assert.Equal(0, model.PageIndex)
        model.NextPage()
        Assert.Equal(1, model.PageIndex)
        Assert.False(model.CanGoForward)
        model.NextPage()
        Assert.Equal(1, model.PageIndex)
        model.ShowPage(99)
        Assert.Equal(1, model.PageIndex)
        model.ShowPage(0)
        Assert.Equal(0, model.PageIndex)
    End Sub

    <Fact>
    Public Sub Settings_DefaultAndRoundTrip()
        Dim fresh As New PrintSettings()
        Assert.Equal("A4 (210 x 297 mm)", fresh.Paper)
        Assert.False(fresh.Landscape)
        Assert.True(fresh.Bold)
        Assert.Equal("Black", fresh.ColorName)
        Assert.Equal(PrintSettings.PtToMm(PrintSettings.MarginLeftPt), fresh.MarginLeft)
        Assert.Equal(PrintSettings.PtToMm(PrintSettings.MarginRightPt), fresh.MarginRight)
        Assert.Equal(9.0F, ReportPageRenderer.PaperPoint("line" & vbLf & "Page No. :1", "DETAILED"))
        Dim wideChart = New String("#"c, 118)
        Assert.Equal(6.5F, ReportPageRenderer.PaperPoint(wideChart & vbLf & "Page No. :15", "DETAILED"))
        Assert.Equal(6.5F, ReportPageRenderer.PaperPoint(wideChart & vbLf & "Page No. :10", "MEDIUM"))
        Assert.Equal(9.0F, ReportPageRenderer.PaperPoint("SASHATHIHAYANI DASHA OF PLANETS" & vbLf & "Page No. :14", "DETAILED"))
        Assert.Equal(9.0F, ReportPageRenderer.PaperPoint(wideChart & vbLf & "Page No. :14", "KUNDALI"))
        Assert.Equal(8.0F, ReportPageRenderer.PaperPoint("GUNA", "MATCH_MAKING"))
        Assert.Equal(8.0F, ReportPageRenderer.BodyPoint("VARSH"))
        Assert.True(PrintSettings.LinesPerPage(fresh.ContentHeightPt(), PrintSettings.BodyPitchPt) >= 58)
        Assert.True(PrintSettings.CharsPerLine(fresh.ContentWidthPt(), PrintSettings.PaperPoint) >= 80)
        Dim filePath = Path.GetTempFileName()
        Dim store As New FileSettingsStore(filePath)
        fresh.Landscape = True
        fresh.ColorName = "Blue"
        fresh.MarginTop = 80
        store.Save(fresh)
        Dim loaded = store.Load()
        Assert.True(loaded.Landscape)
        Assert.Equal("Blue", loaded.ColorName)
        Assert.Equal(50, loaded.MarginTop)
    End Sub

    <Fact>
    Public Sub CurrentPage_IsDisabledForASingleSheet()
        Dim job As New PrintJobContext With {.Horoscope = New StoredReportBuilder("Horoscope", "only" & vbLf & "Page No. :1")}
        Dim model As New TextGanitViewModel(job, New FileSettingsStore(Path.GetTempFileName()))
        Assert.False(model.CurrentPageEnabled)
        model.RangeMode = "Current"
        model.Refresh()
        Assert.Equal("All", model.RangeMode)
    End Sub

    <Fact>
    Public Sub MatchReport_ContinuesOnTheNextA4Sheet()
        Dim lines As New List(Of String)()
        Dim row = 0
        While row < 90
            lines.Add("GUNA " & row.ToString("00"))
            row += 1
        End While
        Dim settings As New PrintSettings With {.ReportKind = "MATCH_MAKING"}
        Dim pages = ReportPageRenderer.Paginate(LegacyPages.Split(String.Join(vbLf, lines)), settings)
        Assert.True(pages.Count >= 2)
        Assert.Equal("GUNA 00", LegacyPages.LinesOf(pages(0))(0))
        Assert.DoesNotContain("GUNA 00", pages(1))
        Dim sheet As String
        For Each sheet In pages
            Assert.True(LegacyPages.HasContent(sheet))
        Next
    End Sub

    <Fact>
    Public Sub TrailingBlankLines_DoNotBecomeABlankSheet()
        Dim body = "GUNA 01" & vbLf & "GUNA 02" & vbLf & vbLf & vbLf & vbLf & vbLf & vbLf & vbLf
        Dim settings As New PrintSettings With {.ReportKind = "MATCH_MAKING"}
        Dim pages = ReportPageRenderer.Paginate(LegacyPages.Split(body), settings)
        Assert.Equal(1, pages.Count)
        Assert.True(LegacyPages.HasContent(pages(0)))
        Assert.Equal(2, LegacyPages.LinesOf(pages(0)).Count)
    End Sub

    <Fact>
    Public Sub TrailingBlanksAfterPageNo_DoNotBecomeABlankSheet()
        Dim text = "LINE 00" & vbLf & "Page No. :1" & vbLf & vbLf & vbLf & vbLf & vbLf & vbLf
        Dim settings As New PrintSettings With {.ReportKind = "KUNDALI"}
        Dim pages = ReportPageRenderer.Paginate(LegacyPages.Split(text), settings)
        Assert.Equal(1, pages.Count)
        Assert.Contains("Page No. :1", pages(0))
        Assert.True(LegacyPages.HasContent(pages(0)))
    End Sub

    <Fact>
    Public Sub HoroscopeSheets_StayAsWritten()
        Dim lines As New List(Of String)()
        Dim row = 0
        While row < 90
            lines.Add("LINE " & row.ToString("00"))
            row += 1
        End While
        lines.Add("Page No. :1")
        Dim settings As New PrintSettings With {.ReportKind = "KUNDALI"}
        Dim pages = ReportPageRenderer.Paginate(LegacyPages.Split(String.Join(vbLf, lines)), settings)
        Assert.Equal(1, pages.Count)
    End Sub

    <Fact>
    Public Sub WideLines_StayOnTheSameSheet()
        Dim lines As New List(Of String)()
        Dim row = 0
        While row < 20
            lines.Add(New String("W"c, 120))
            row += 1
        End While
        Dim settings As New PrintSettings With {.ReportKind = "NUMEROLOGY"}
        Dim pages = ReportPageRenderer.Paginate(LegacyPages.Split(String.Join(vbLf, lines)), settings)
        Assert.Equal(1, pages.Count)
        Assert.Equal(20, LegacyPages.LinesOf(pages(0)).Count)
    End Sub

    <Fact>
    Public Sub DotsLine_StartsTheNextSheet()
        Dim text = "Palm line one" & vbLf & "..." & vbLf & "Palm line two"
        Dim settings As New PrintSettings With {.ReportKind = "PALMISTRY"}
        Dim pages = ReportPageRenderer.Paginate(LegacyPages.Split(text), settings)
        Assert.Equal(2, pages.Count)
        Assert.Equal("...", LegacyPages.LinesOf(pages(1))(0))
    End Sub

    <Fact>
    Public Sub WideChartLine_StaysWholeOnTheSheet()
        Dim line = New String("#"c, 124)
        Dim page = line & vbLf & "Page No. :14"
        Dim settings As New PrintSettings With {.ReportKind = "DETAILED"}
        Dim width = CInt(210 / 25.4F * 96)
        Dim height = CInt(297 / 25.4F * 96)
        Using bitmap As New Bitmap(width, height)
            Using g = Graphics.FromImage(bitmap)
                g.PageUnit = GraphicsUnit.Pixel
                Dim renderer As New ReportPageRenderer()
                renderer.Draw(g, page, settings, New RectangleF(0, 0, bitmap.Width, bitmap.Height), ReportPageRenderer.PaperPoint(page, "DETAILED"), Nothing)
                Assert.Equal(line, renderer.DrawnLines(0))
                Assert.True(renderer.DrawnPoints(0) <= PrintSettings.NarrowPoint + 0.01F)
                Assert.True(renderer.DrawnPoints(0) >= 4.0F)
            End Using
        End Using
    End Sub

    <Fact>
    Public Sub MatchMaking_HashSheetUsesNarrowPoint()
        Assert.Equal(PrintSettings.NarrowPoint, ReportPageRenderer.LinePoint("### CHA ###", "unused", "MATCH_MAKING"))
        Assert.Equal(8.0F, ReportPageRenderer.LinePoint("PARTICULAR", "unused", "MATCH_MAKING"))
        Dim withChart = "PARTICULAR" & vbLf & New String("#"c, 80) & vbLf & "GUNA MATCHING"
        Dim plain = "PARTICULAR" & vbLf & "GUNA MATCHING"
        Assert.Equal(PrintSettings.NarrowPoint, ReportPageRenderer.PaperPoint(withChart, "MATCH_MAKING"))
        Assert.Equal(8.0F, ReportPageRenderer.PaperPoint(plain, "MATCH_MAKING"))
        Dim settings As New PrintSettings With {.ReportKind = "MATCH_MAKING"}
        Dim width = CInt(210 / 25.4F * 96)
        Dim height = CInt(297 / 25.4F * 96)
        Using bitmap As New Bitmap(width, height)
            Using g = Graphics.FromImage(bitmap)
                g.PageUnit = GraphicsUnit.Pixel
                Dim renderer As New ReportPageRenderer()
                renderer.Draw(g, withChart, settings, New RectangleF(0, 0, bitmap.Width, bitmap.Height), ReportPageRenderer.PaperPoint(withChart, "MATCH_MAKING"), Nothing)
                Assert.True(renderer.DrawnPoints(0) <= PrintSettings.NarrowPoint + 0.01F)
                Assert.True(renderer.DrawnPoints(0) >= 4.0F)
            End Using
        End Using
    End Sub

    <Fact>
    Public Sub Draw_ShrinksWideLinesSoTheyStayInsideRightMargin()
        ' About 110 Courier characters — wider than A4 content at 9 pt, still fits after shrink on kundli sheets.
        Dim line = New String("W"c, 110)
        Dim page = line & vbLf & "Page No. :1"
        Dim settings As New PrintSettings With {.ReportKind = "KUNDALI"}
        Dim width = CInt(210 / 25.4F * 96)
        Dim height = CInt(297 / 25.4F * 96)
        Dim authored = ReportPageRenderer.PaperPoint(page, "KUNDALI")
        Using bitmap As New Bitmap(width, height)
            Using g = Graphics.FromImage(bitmap)
                g.PageUnit = GraphicsUnit.Pixel
                Dim paper As New RectangleF(0, 0, bitmap.Width, bitmap.Height)
                Dim renderer As New ReportPageRenderer()
                renderer.Draw(g, page, settings, paper, authored, Nothing)
                Assert.True(renderer.DrawnPoints(0) < authored)
                Assert.Equal(line, renderer.DrawnLines(0))
                Using font As New System.Drawing.Font(PrintSettings.ReportFontName, renderer.DrawnPoints(0), FontStyle.Bold, GraphicsUnit.Point)
                    Using format As New StringFormat(StringFormat.GenericTypographic)
                        format.FormatFlags = StringFormatFlags.MeasureTrailingSpaces Or StringFormatFlags.NoWrap
                        Dim contentW = paper.Width - settings.LeftPt() / 72.0F * 96.0F - settings.RightPt() / 72.0F * 96.0F - 2.0F
                        Assert.True(g.MeasureString(line, font, Integer.MaxValue, format).Width <= contentW)
                    End Using
                End Using
            End Using
        End Using
    End Sub

    <Fact>
    Public Sub MatchProse_ShrinksNotWrapsInsideMargins()
        ' ~130 Courier chars: wider than A4 content at 8 pt bold, still one line after shrink.
        Dim longLine = New String("W"c, 130)
        Dim page = longLine
        Dim settings As New PrintSettings With {.ReportKind = "MATCH_MAKING"}
        Dim width = CInt(210 / 25.4F * 96)
        Dim height = CInt(297 / 25.4F * 96)
        Using bitmap As New Bitmap(width, height)
            Using g = Graphics.FromImage(bitmap)
                g.PageUnit = GraphicsUnit.Pixel
                Dim paper As New RectangleF(0, 0, bitmap.Width, bitmap.Height)
                Dim renderer As New ReportPageRenderer()
                renderer.Draw(g, page, settings, paper, 8.0F, Nothing)
                Assert.Equal(1, renderer.DrawnLines.Count)
                Assert.Equal(longLine, renderer.DrawnLines(0))
                Assert.True(renderer.DrawnPoints(0) < 8.0F)
                Dim dpi = If(g.DpiX > 0, g.DpiX, 96.0F)
                Using font As New System.Drawing.Font(PrintSettings.ReportFontName, renderer.DrawnPoints(0), FontStyle.Bold, GraphicsUnit.Point)
                    Using format As New StringFormat(StringFormat.GenericTypographic)
                        format.FormatFlags = StringFormatFlags.MeasureTrailingSpaces Or StringFormatFlags.NoWrap
                        Dim contentW = paper.Width - settings.LeftPt() / 72.0F * dpi - settings.RightPt() / 72.0F * dpi - 2.0F
                        Assert.True(g.MeasureString(longLine, font, Integer.MaxValue, format).Width <= contentW + 1.0F)
                    End Using
                End Using
            End Using
        End Using
    End Sub

    <Fact>
    Public Sub ExpandTabs_ReplacesTabsWithSpaces()
        Assert.Equal("ABCD    EFGH", ReportPageRenderer.ExpandTabs("ABCD" & ControlChars.Tab & "EFGH"))
        Assert.Equal("HELLO   X", ReportPageRenderer.ExpandTabs("HELLO" & ControlChars.Tab & "X"))
    End Sub

    <Fact>
    Public Sub Preview_DrawsAtThreeSizes()
        Dim errorText = ""
        Dim worker As New Thread(Sub() errorText = DrawPreview())
        worker.SetApartmentState(ApartmentState.STA)
        worker.Start()
        worker.Join()
        Assert.Equal("", errorText)
    End Sub

    Private Shared Function DrawPreview() As String
        Try
            Dim lines As New List(Of String)()
            Dim row = 0
            While row < 28
                lines.Add("LINE " & row.ToString("00") & "  " & New String("."c, 40))
                row += 1
            End While
            lines.Add("Page No. :1")
            Dim job As New PrintJobContext With {.Horoscope = New StoredReportBuilder("Horoscope", String.Join(vbLf, lines))}
            Dim sizes = New Size() {New Size(1100, 650), New Size(1366, 768), New Size(1920, 1080)}
            Dim folder = Path.Combine(Path.GetTempPath(), "nirmala-preview")
            Directory.CreateDirectory(folder)
            Dim size As Size
            For Each size In sizes
                Using dialog As New TextGanitPreviewForm(job)
                    dialog.ShowInTaskbar = False
                    dialog.StartPosition = FormStartPosition.Manual
                    dialog.Left = -4000
                    dialog.Top = -4000
                    dialog.Size = size
                    dialog.Show()
                    Application.DoEvents()
                    Using bitmap As New Bitmap(dialog.Width, dialog.Height)
                        dialog.DrawToBitmap(bitmap, New Rectangle(0, 0, dialog.Width, dialog.Height))
                        bitmap.Save(Path.Combine(folder, "preview-" & size.Width.ToString() & "x" & size.Height.ToString() & ".png"))
                    End Using
                    dialog.Close()
                End Using
            Next
            Return ""
        Catch ex As Exception
            Return ex.ToString()
        End Try
    End Function

End Class
