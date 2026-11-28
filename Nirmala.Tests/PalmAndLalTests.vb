Imports System.Collections.Generic
Imports System.IO
Imports System.Linq
Imports Nirmala.Ui
Imports Xunit

Public Class PalmAndLalTests

    <Fact>
    Public Sub Catalog_KeepsDistinctCodesAndTheLinesAfterC1()
        Dim text = File.ReadAllText("d:\NirmlaV2\PalmIndex.txt")
        Dim groups = PalmCatalog.Parse(text)
        Dim codes As New List(Of String)()
        Dim group As PalmGroup
        For Each group In groups
            Dim line As PalmLine
            For Each line In group.Lines
                If line.Code <> "" Then codes.Add(line.Code)
            Next
        Next
        Assert.Contains("F7", codes)
        Assert.Contains("H4", codes)
        Assert.Contains("HL4", codes)
        Assert.Contains("HE", codes)
        Assert.Contains("C1", codes)
        Assert.Contains("C2", codes)
        Assert.Contains("Q2", codes)
        Assert.Equal(codes.Count, codes.Distinct().Count())
        Assert.True(codes.IndexOf("C2") > codes.IndexOf("C1"))
        Dim h4 = codes.Find(Function(code) code = "H4")
        Assert.Equal("H4", h4)
        Assert.DoesNotContain(groups, Function(item) item.Title = "")
    End Sub

    <Fact>
    Public Sub Catalog_DoesNotTreatAHeadingAsAFeature()
        Dim groups = PalmCatalog.Parse("TYPE OF PALM" & vbLf & "1.Positive Palm (P1)" & vbLf & "GIRDLE OF VENUS" & vbLf & "Tracings of Girdle of Venus on Palm (GV)")
        Assert.Equal(2, groups.Count)
        Assert.True(groups(0).Lines(0).IsHeading)
        Assert.Equal("", groups(0).Lines(0).Code)
        Assert.Equal("P1", groups(0).Lines(1).Code)
        Assert.Equal("GV", groups(1).Lines(1).Code)
        Assert.Equal("More", groups(1).Tab)
    End Sub

    <Fact>
    Public Sub LalKitab_SplitsTheTwoChartsAndKeepsTheRemedyNote()
        Dim text = "NIRMALA ASTROLOGY, 58-A/3" & vbCr &
            "VARSH PHAL OF NATIVE" & vbCr &
            "(For year of age = 45) AS PER 'JYOTISH KI LAL-KITAB'" & vbCr &
            "Dt of birth : 08.02.1981 (07.47 AM)  Place : PATIALA" & vbCr &
            "JANAM KUNDLI" & vbCr & "JANAM-LINE" & vbCr &
            "VARSH KUNDLI" & vbCr & "VARSH-LINE" & vbCr &
            "REMEDIES ARE GIVEN FOR JANAM KUNDALI (VARSH-KUNDALI REMEDIES ARE GIVEN SEPARATELY)" & vbCr &
            "REMEDY-BODY"
        Dim sheet = LalKitabReport.Read(text)
        Assert.True(sheet.SplitOk)
        Assert.Equal("45", sheet.YearOfAge)
        Assert.Equal("08.02.1981", sheet.BirthDate)
        Assert.Equal("07.47 AM", sheet.BirthTime)
        Assert.Equal("PATIALA", sheet.Place)
        Assert.Equal("JYOTISH KI LAL-KITAB", sheet.SystemName)
        Assert.Contains("JANAM-LINE", sheet.JanamChart)
        Assert.DoesNotContain("VARSH-LINE", sheet.JanamChart)
        Assert.Contains("VARSH-LINE", sheet.VarshChart)
        Assert.DoesNotContain("JANAM-LINE", sheet.VarshChart)
        Assert.StartsWith("REMEDIES ARE GIVEN FOR JANAM KUNDALI", sheet.RemedyNote)
        Assert.Contains("REMEDY-BODY", sheet.Remainder)
        Assert.DoesNotContain("REMEDY-BODY", sheet.JanamChart)
    End Sub

    <Fact>
    Public Sub LalKitab_LeavesChartsUnsplitWhenTheTitlesAreMissing()
        Dim sheet = LalKitabReport.Read("no charts here")
        Assert.False(sheet.SplitOk)
        Assert.Equal("", sheet.JanamChart)
        Assert.Equal("", sheet.VarshChart)
        Assert.Equal("", sheet.YearOfAge)
        Assert.Equal("no charts here", sheet.Remainder)
    End Sub

End Class
