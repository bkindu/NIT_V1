Imports System.Collections.Generic
Imports Nirmala.Ui
Imports Xunit

''' <summary>Verifies the common print contract, preview toolbar visibility, and MainShell routing across modules.</summary>
<Collection("SerialGlobals")>
Public Class CommonPrintTests

    <Theory>
    <InlineData("DETAILED", "Detailed Horoscope", "Detailed Horoscope.pdf")>
    <InlineData("MEDIUM", "Medium Horoscope", "Medium Horoscope.pdf")>
    <InlineData("KUNDALI", "Kundli", "Kundli.pdf")>
    <InlineData("MATCH_MAKING", "Match Making", "Match Making.pdf")>
    <InlineData("VARSH", "Varsh Phal", "Varsh Phal.pdf")>
    <InlineData("LALKITAB", "Lal Kitab", "Lal Kitab.pdf")>
    <InlineData("PRASHAN", "Prashan Kundli", "Prashan Kundli.pdf")>
    <InlineData("MUHURAT", "Muhurat", "Muhurat.pdf")>
    <InlineData("PANCHANG", "Panchang", "Panchang.pdf")>
    <InlineData("NUMEROLOGY", "Numerology", "Numerology.pdf")>
    <InlineData("PALMISTRY", "Palmistry", "Palmistry.pdf")>
    <InlineData("RESEARCH", "Research", "Research.pdf")>
    <InlineData("BIORHYTHMS", "Bio-Rhythms", "Bio-Rhythms.pdf")>
    <InlineData("GRAPHOLOGY", "Graphology", "Graphology.pdf")>
    Public Sub PrintJobContext_ResolvesFriendlyTitleAndPdfName(kind As String, expectedTitle As String, expectedPdf As String)
        Assert.Equal(expectedTitle, PrintJobContext.TitleForKind(kind))
        Assert.Equal(expectedPdf, PrintJobContext.FileNameForKind(kind))
    End Sub

    <Fact>
    Public Sub PreviewToolbar_HidesMatchButtonsForNonMatchModules()
        Dim job As New PrintJobContext With {
            .Kind = "VARSH",
            .Title = PrintJobContext.TitleForKind("VARSH"),
            .DefaultFileName = PrintJobContext.FileNameForKind("VARSH"),
            .HasSecondaryChart = False,
            .Horoscope = New StoredReportBuilder("VARSH", "Sample Varsh Phal report")
        }
        Assert.False(job.ShowMatchButtons)
        Using preview As New TextGanitPreviewForm(job)
            Assert.False(preview.MatchToolbarVisible)
            Assert.Contains("Varsh Phal", preview.Caption)
        End Using
    End Sub

    <Fact>
    Public Sub PreviewToolbar_ShowsMatchButtonsForMatchMaking()
        Dim job As New PrintJobContext With {
            .Kind = "MATCH_MAKING",
            .Title = PrintJobContext.TitleForKind("MATCH_MAKING"),
            .DefaultFileName = PrintJobContext.FileNameForKind("MATCH_MAKING"),
            .HasSecondaryChart = True,
            .Horoscope = New StoredReportBuilder("MATCH_MAKING", "Sample Match Making report"),
            .MatchMaking = New StoredReportBuilder("MatchMaking", "Sample Match Making report")
        }
        Assert.True(job.ShowMatchButtons)
        Using preview As New TextGanitPreviewForm(job)
            Assert.True(preview.MatchToolbarVisible)
            Assert.Contains("Match Making", preview.Caption)
        End Using
    End Sub

    <Fact>
    Public Sub PrintableViews_ReturnStoredKindWhenReportExists()
        ReportShelf.Store("VARSH", "K", "", "Varsh text")
        ReportShelf.Store("LALKITAB", "K", "", "Lal Kitab text")
        ReportShelf.Store("MUHURAT", "K", "", "Muhurat text")
        ReportShelf.Store("PRASHAN", "K", "", "Prashan text")
        ReportShelf.Store("RESEARCH", "K", "", "Research text")
        ReportShelf.Store("PALMISTRY", "K", "", "Palmistry text")

        Using v1 As New VarshPhalDashboardView("Varsh text")
            Assert.Equal("VARSH", DirectCast(v1, IPrintableView).PreparePrintKind())
        End Using
        Using v2 As New LalKitabVarshView("Lal Kitab text")
            Assert.Equal("LALKITAB", DirectCast(v2, IPrintableView).PreparePrintKind())
        End Using
        Using v3 As New MuhuratView(New List(Of String)())
            Assert.Equal("MUHURAT", DirectCast(v3, IPrintableView).PreparePrintKind())
        End Using
        Using v4 As New PrashanKundliView(New List(Of String)())
            Assert.Equal("PRASHAN", DirectCast(v4, IPrintableView).PreparePrintKind())
        End Using
        Using v5 As New ResearchToolView()
            Assert.Equal("RESEARCH", DirectCast(v5, IPrintableView).PreparePrintKind())
        End Using
        Using v6 As New PalmistryView()
            Assert.Equal("PALMISTRY", DirectCast(v6, IPrintableView).PreparePrintKind())
        End Using
    End Sub

    <Fact>
    Public Sub MainShell_TriggerPrint_RoutesDashboardsToPrintAndPdf()
        ReportShelf.Store("VARSH", "K", "", "Varsh text")
        Dim printed As String = ""
        Dim exported As String = ""
        Using shell As New MainShell()
            AddHandler shell.PrintRequested, Sub(k As String) printed = k
            AddHandler shell.ExportPdfRequested, Sub(k As String) exported = k
            shell.ShowVarsh("Varsh text")
            Assert.True(shell.TriggerPrint(False))
            Assert.Equal("VARSH", printed)
            Assert.True(shell.TriggerPrint(True))
            Assert.Equal("VARSH", exported)
        End Using
    End Sub

    <Fact>
    Public Sub Extractors_MatchOnePage_And_PercentPage_MatchLegacyBoundaries()
        Dim matchSample = "HEADER" & vbCrLf & "                PARTICULAR  BOY  GIRL" & vbCrLf & "Row 1" & vbCrLf & "GUNA MATCHING" & vbCrLf & "TAIL"
        Dim onePage = PrintJobContext.ExtractMatchOnePage(matchSample)
        Assert.Contains("PARTICULAR", onePage)
        Assert.Contains("Row 1", onePage)
        Assert.DoesNotContain("GUNA MATCHING", onePage)

        Dim lines As New List(Of String)()
        lines.Add("Page No. :29")
        For i = 1 To 8
            lines.Add("hdr" & i.ToString())
        Next
        lines.Add("       #Percent 82%#")
        lines.Add("Page No. :30")
        Dim pct = PrintJobContext.ExtractPercentPage(String.Join(vbCrLf, lines))
        Assert.Equal(" Percent 82%", pct)
    End Sub

    <Fact>
    Public Sub MainShell_RunWithLoader_ShowsAndHidesAroundWork()
        Using shell As New MainShell()
            Assert.False(shell.IsLoading)
            Dim sawLoader As Boolean = False
            shell.RunWithLoader("Loading test...", Sub() sawLoader = shell.IsLoading)
            Assert.True(sawLoader)
            Assert.False(shell.IsLoading)
        End Using
    End Sub
End Class
