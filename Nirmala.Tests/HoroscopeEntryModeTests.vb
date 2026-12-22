Imports System.Linq
Imports Nirmala.Ui
Imports Xunit

Public Class HoroscopeEntryModeTests

    <Fact>
    Public Sub Kundli_ShowsOnlyItsOwnExtras()
        Assert.Equal("KUNDALI", HoroscopeEntryMode.KindOf(AppMenus.KundliKey))
        Assert.True(HoroscopeEntryMode.ShowsPrashan(AppMenus.KundliKey))
        Assert.False(HoroscopeEntryMode.ShowsFather(AppMenus.KundliKey))
        Assert.False(HoroscopeEntryMode.ShowsFemale(AppMenus.KundliKey))
        Assert.False(HoroscopeEntryMode.ShowsDetailedExtras(AppMenus.KundliKey))
        Assert.False(HoroscopeEntryMode.ShowsYear(AppMenus.KundliKey))
        Assert.False(HoroscopeEntryMode.ShowsLalChoice(AppMenus.KundliKey))
    End Sub

    <Fact>
    Public Sub EachMode_KeepsItsOwnSection()
        Assert.True(HoroscopeEntryMode.ShowsFather(AppMenus.MediumKey))
        Assert.True(HoroscopeEntryMode.ShowsDetailedExtras(AppMenus.DetailedKey))
        Assert.True(HoroscopeEntryMode.ShowsFemale(AppMenus.MatchKey))
        Assert.False(HoroscopeEntryMode.ShowsFemale(AppMenus.DetailedKey))
        Assert.True(HoroscopeEntryMode.ShowsYear(AppMenus.VarshKey))
        Assert.False(HoroscopeEntryMode.ShowsYear(AppMenus.LalKey))
        Assert.True(HoroscopeEntryMode.ShowsLanguage(AppMenus.VarshKey))
        Assert.True(HoroscopeEntryMode.ShowsLanguage(AppMenus.LalKey))
        Assert.True(HoroscopeEntryMode.ShowsLalChoice(AppMenus.LalKey))
        Assert.False(HoroscopeEntryMode.ShowsLalChoice(AppMenus.VarshKey))
        Assert.Equal("MATCH_MAKING", HoroscopeEntryMode.KindOf(AppMenus.MatchKey))
        Assert.Equal("LALKITAB", HoroscopeEntryMode.KindOf(AppMenus.LalKey))
    End Sub

    <Fact>
    Public Sub EntryRail_MatchesTheTopStrip()
        Dim rail = AppMenus.EntryRail().Select(Function(item) item.Key).ToList()
        Dim top = AppMenus.TopOrder().Select(Function(item) item.Key).ToList()
        Assert.Equal(top, rail)
        Assert.Equal(16, rail.Count)
        Assert.Equal(AppMenus.HomeKey, rail(0))
        Assert.Equal(AppMenus.DetailedKey, rail(1))
        Assert.Contains(AppMenus.KundliKey, rail)
        Assert.Contains(AppMenus.NumerologyKey, rail)
        Assert.Contains(AppMenus.PalmistryKey, rail)
        Assert.Contains(AppMenus.MuhuratKey, rail)
    End Sub

End Class
