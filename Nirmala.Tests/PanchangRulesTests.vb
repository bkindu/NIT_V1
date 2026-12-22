Imports System
Imports System.Linq
Imports Nirmala.Ui
Imports Xunit

Public Class PanchangRulesTests

    <Fact>
    Public Sub Menu_StartsWithHomeThenDetailed()
        Assert.Equal(AppMenus.HomeKey, AppMenus.TopOrder()(0).Key)
        Assert.Equal(AppMenus.DetailedKey, AppMenus.TopOrder()(1).Key)
        Assert.Contains(AppMenus.PanchangKey, AppMenus.TopOrder().Select(Function(item) item.Key))
    End Sub

    <Fact>
    Public Sub Parser_AcceptsAGoodSpecialRow()
        Dim text = "type_code;muhurat_date;from_time;to_time;mode;remark" & vbLf & "SHOP;20.07.2016;09:15;10:30;RANGE;Opening"
        Dim preview = ImportParsers.Parse(ImportParsers.SpecialKind, text, "dd.mm.yyyy", ";")
        Assert.False(preview.Blocked)
        Assert.Equal(1, preview.Importable())
        Assert.Equal("OK", preview.Lines(0).Status)
    End Sub

    <Fact>
    Public Sub Parser_RejectsABadDate()
        Dim text = "SHOP;32.13.2016;09:15;10:30;RANGE;Opening"
        Dim preview = ImportParsers.Parse(ImportParsers.SpecialKind, text, "dd.mm.yyyy", ";")
        Assert.Equal("Error", preview.Lines(0).Status)
        Assert.Equal(0, preview.Importable())
    End Sub

    <Fact>
    Public Sub Parser_FlagsUptoAndAfterAsConflict()
        Dim text = "SHOP;20.07.2016;11:30;;UPTO;Morning" & vbLf & "SHOP;20.07.2016;11:30;;AFTER;Afternoon"
        Dim preview = ImportParsers.Parse(ImportParsers.SpecialKind, text, "dd.mm.yyyy", ";")
        Assert.Equal("Conflict", preview.Lines(0).Status)
        Assert.Equal("Conflict", preview.Lines(1).Status)
        Assert.Equal(0, preview.Importable())
    End Sub

    <Fact>
    Public Sub Parser_BlankTimeIsAWarningAndCanImport()
        Dim text = "SHOP;20.07.2016;;;ALL_DAY;No clock"
        Dim preview = ImportParsers.Parse(ImportParsers.SpecialKind, text, "dd.mm.yyyy", ";")
        Assert.Equal("Warning", preview.Lines(0).Status)
        Assert.True(preview.Lines(0).CanImport)
    End Sub

    <Fact>
    Public Sub Parser_YearFileMustHave365Or366Rows()
        Dim text = "date;tithi_name;nakshatra_name;yoga_name;karan_name" & vbLf & "01.01.2024;Pratipada;Ashwini;Vishkambha;Bava"
        Dim preview = ImportParsers.Parse(ImportParsers.PanchangKind, text, "dd.mm.yyyy", ";")
        Assert.True(preview.Blocked)
    End Sub

    <Fact>
    Public Sub SpecialRow_WinsOverTheRule()
        Dim specials = {New SpecialMuhurat With {.Date = New Date(2016, 7, 20), .Mode = "RANGE", .FromTime = TimeSpan.FromHours(9), .ToTime = TimeSpan.FromHours(10), .Remark = "Opening"}}
        Dim kind = MuhuratKind.All().First(Function(item) item.Code = "SHOP")
        Dim hits = MuhuratSearch.SpecialOrRule(kind, New Date(2016, 7, 20), specials, Function(day) "Wednesday", Function(day) "", Function(day, first) "rule text")
        Assert.Equal("Special", hits(0).Source)
        Assert.DoesNotContain(hits, Function(hit) hit.Source = "Rule" AndAlso hit.Date = New Date(2016, 7, 20))
    End Sub

    <Fact>
    Public Sub BlankSpecial_DoesNotBlockTheRule()
        Dim specials = {New SpecialMuhurat With {.Date = New Date(2016, 7, 20), .Mode = "ALL_DAY"}}
        Dim kind = MuhuratKind.All().First(Function(item) item.Code = "SHOP")
        Dim hits = MuhuratSearch.SpecialOrRule(kind, New Date(2016, 7, 20), specials, Function(day) "Wednesday", Function(day) "", Function(day, first) If(day = New Date(2016, 7, 20), "rule text", ""))
        Assert.Contains(hits, Function(hit) hit.Source = "Rule" AndAlso hit.Date = New Date(2016, 7, 20))
    End Sub

    <Fact>
    Public Sub RahuKaal_SaturdayIsMorning()
        Assert.Equal("09.00 am to 10.30 am", RahuKaalTable.Clock(7))
        Assert.Equal("04.30 pm to 06.00 pm", RahuKaalTable.Clock(1))
        Assert.Equal("", RahuKaalTable.Clock(0))
    End Sub

    <Fact>
    Public Sub ChaturGhatika_SundayHasEightDayParts()
        Dim names = ChaturGhatika.DayNames(1)
        Assert.Equal(New String() {"UDVEGA", "CHARA", "LABHA", "AMRITA", "KAAL", "SHUBHA", "ROGA", "UDVEGA"}, names)
        Assert.Equal(7.0R, ChaturGhatika.PartStart(7.0R, 18.0R, 1))
        Assert.Equal(7.0R + 11.0R / 8.0R, ChaturGhatika.PartStart(7.0R, 18.0R, 2))
        Assert.Equal("Source of worry", ChaturGhatika.Effect("UDVEGA"))
    End Sub

    <Fact>
    Public Sub HinduVaar_OneIsSunday()
        Assert.Equal("Ravivaar Sunday", HinduVaar.Name(1))
        Assert.Equal("Shanivaar Saturday", HinduVaar.Name(7))
        Assert.Equal("", HinduVaar.Name(0))
    End Sub

    <Fact>
    Public Sub DateParser_RejectsAnImpossibleDay()
        Dim day As Date
        Assert.False(MuhuratDate.TryParse("32.13.2016", "dd.mm.yyyy", day))
        Assert.True(MuhuratDate.TryParse("20.07.2016", "dd.mm.yyyy", day))
        Assert.Equal(New Date(2016, 7, 20), day)
    End Sub
End Class
