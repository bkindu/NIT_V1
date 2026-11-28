Imports Nirmala.Ui
Imports Xunit

Public Class MatchReportTests

    <Fact>
    Public Sub Read_KeepsMaleAndFemaleOnTheirOwnSides()
        Dim sheet = MatchReport.Read(Sample())
        Assert.Equal("Native", sheet.MaleName)
        Assert.Equal("Girl", sheet.FemaleName)
        Assert.Equal("08.02.1981", sheet.MaleDate)
        Assert.Equal("19.02.1985", sheet.FemaleDate)
        Assert.Equal("07.47", sheet.MaleTime)
        Assert.Equal("06.10", sheet.FemaleTime)
        Assert.Equal("PATIALA", sheet.MalePlace)
        Assert.Equal("ROPAR", sheet.FemalePlace)
        Assert.Equal("MEENA", sheet.Fact("RASHI").Male)
        Assert.Equal("KUMBHA", sheet.Fact("RASHI").Female)
        Assert.Equal("GURU", sheet.Fact("RASHIPATI").Male)
        Assert.Equal("SANI", sheet.Fact("RASHIPATI").Female)
        Assert.Equal("MADHYA", sheet.Fact("NADI").Male)
        Assert.Equal("MADHYA", sheet.Fact("NADI").Female)
        Assert.Equal("0", sheet.Koots(4).General)
        Assert.Equal("0.5", sheet.Koots(4).Considering)
        Assert.Equal(8, sheet.Koots.Count)
        Assert.Equal("VARAN", sheet.Koots(0).Name)
        Assert.Equal("Brahmin", sheet.Koots(0).Male)
        Assert.Equal("Kshatriya", sheet.Koots(0).Female)
        Assert.Equal("1", sheet.Koots(0).General)
        Assert.Equal("1", sheet.Koots(0).Considering)
        Assert.Equal("No", sheet.Koots(0).Dosha)
        Assert.Equal("Work", sheet.Koots(0).Area)
        Assert.Equal("18", sheet.GunGeneral)
        Assert.Equal("20", sheet.GunCancelled)
        Assert.Equal("36", sheet.GunScale)
        Assert.Contains("suitable", sheet.Summary)
        Assert.Equal("Suitable", sheet.Finding("GUN match"))
        Assert.Equal("Unsuitable", sheet.Finding("MANGLIK match"))
        Assert.Contains("BOYMARK", sheet.BoyChart)
        Assert.Contains("GIRLMARK", sheet.GirlChart)
        Assert.DoesNotContain("GIRLMARK", sheet.BoyChart)
        Assert.DoesNotContain("BOYMARK", sheet.GirlChart)
        Assert.True(sheet.SplitOk)
    End Sub

    <Fact>
    Public Sub Read_LeavesMissingTablesEmpty()
        Dim sheet = MatchReport.Read("M A T C H     M A K I N G" & vbCr & "NADI DOSH has been cancelled")
        Assert.Equal("", sheet.MaleName)
        Assert.Equal("", sheet.FemaleName)
        Assert.Empty(sheet.Koots)
        Assert.Empty(sheet.Facts)
        Assert.Equal("", sheet.GunGeneral)
        Assert.Equal("", sheet.Summary)
        Assert.False(sheet.SplitOk)
    End Sub

    Private Shared Function Sample() As String
        Dim text = ""
        text &= Row("PARTICULAR", "Native", "Girl") & vbCr
        text &= Row("DATE OF BIRTH", "08.02.1981", "19.02.1985") & vbCr
        text &= Row("TIME OF BIRTH", "07.47", "06.10") & vbCr
        text &= Row("PLACE OF BIRTH", "PATIALA", "ROPAR") & vbCr
        text &= Row("RASHI", "MEENA", "KUMBHA") & vbCr
        text &= Row("RASHIPATI", "GURU", "SANI") & vbCr
        text &= Row("NADI", "MADHYA", "MADHYA") & vbCr
        text &= "BOYs JANAM KUNDALI                                  GIRLs JANAM KUNDALI" & vbCr
        text &= "BOYMARK".PadRight(61) & "  " & "GIRLMARK".PadRight(61) & vbCr
        text &= vbCr
        text &= "ASATA KOOT MILAN" & vbCr
        text &= Koot("VARAN", "Brahmin", "Kshatriya", "1", "1", "1", "No", "Work") & vbCr
        text &= Koot("VASAYA", "Manav", "Chatushpad", "2", "2", "2", "No", "Dominance") & vbCr
        text &= Koot("TARA", "JANAM", "SAMPAT", "3", "3", "3", "No", "Destiny") & vbCr
        text &= Koot("YONI", "Ashwa", "Gaja", "4", "4", "4", "No", "Mentality") & vbCr
        text &= Koot("RASHIS MAITRI", "Mars", "Venus", "0", "0.5", "5", "Yes", "Compatibility") & vbCr
        text &= Koot("GANA", "Manushya", "Deva", "6", "6", "6", "No", "Gun Level") & vbCr
        text &= Koot("BHAKOOT", "2/12", "2/12", "0", "0", "7", "Yes", "Love") & vbCr
        text &= Koot("NADI", "Adi", "Madhya", "0", "0", "8", "Yes", "Health") & vbCr
        text &= "                         GUN YOGA:" & New String(" "c, 3) & Qr("18", 6) & New String(" "c, 9) & Qr("20", 6) & New String(" "c, 7) & "36" & vbCr
        text &= "In this case, 18 gunas are  matching, hence this match is suitable." & vbCr
        text &= "FINAL REPORT" & vbCr
        text &= New String(" "c, 5) & Fit("GUN match", 20) & Fit("Suitable", 20) & Fit("MANGLIK match", 20) & "Unsuitable" & vbCr
        text &= "NADI DOSH has been cancelled and 4 gunas have been added" & vbCr
        Return text
    End Function

    Private Shared Function Row(label As String, male As String, female As String) As String
        Return New String(" "c, 16) & Fit(label, 20) & Fit(male, 20) & Fit(female, 20)
    End Function

    Private Shared Function Koot(name As String, male As String, female As String, general As String, cancelled As String, index As String, dosha As String, area As String) As String
        Return Fit(name, 14) & Fit(male, 11) & Fit(female, 11) & Qr(general, 7) & Qr(cancelled, 15) & Qr(index, 10) & Fit("   " & dosha, 10) & Fit(area, 13)
    End Function

    Private Shared Function Fit(text As String, width As Integer) As String
        If text.Length >= width Then Return text.Substring(0, width)
        Return text.PadRight(width)
    End Function

    Private Shared Function Qr(text As String, width As Integer) As String
        Dim padded = text.Trim() & " "
        If padded.Length >= width Then Return padded.Substring(padded.Length - width)
        Return padded.PadLeft(width)
    End Function

End Class
