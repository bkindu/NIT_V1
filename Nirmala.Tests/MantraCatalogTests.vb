Imports System
Imports System.IO
Imports System.Linq
Imports Nirmala.Ui
Imports Xunit

Public Class MantraCatalogTests

    Private Shared Function RepoFile() As String
        Dim folder = New DirectoryInfo(AppContext.BaseDirectory)
        While folder IsNot Nothing
            Dim candidate = Path.Combine(folder.FullName, "Nirmala.Ui", "Data", "mantras.json")
            If File.Exists(candidate) Then Return candidate
            folder = folder.Parent
        End While
        Throw New FileNotFoundException("Nirmala.Ui\Data\mantras.json")
    End Function

    <Fact>
    Public Sub File_LoadsNineMantras()
        Dim catalog = MantraCatalog.Load(RepoFile())
        Assert.Equal("", catalog.LoadProblem)
        Assert.Equal(9, catalog.Items.Count)
        Assert.Equal(Enumerable.Range(1, 9), catalog.Items.Select(Function(m) m.Id))
        Assert.All(catalog.Items, Sub(m)
                                      Assert.False(String.IsNullOrWhiteSpace(m.Sanskrit))
                                      Assert.Equal(108, m.Count)
                                  End Sub)
    End Sub

    <Theory>
    <InlineData(DayOfWeek.Sunday, 1)>
    <InlineData(DayOfWeek.Monday, 2)>
    <InlineData(DayOfWeek.Wednesday, 4)>
    <InlineData(DayOfWeek.Saturday, 7)>
    Public Sub ForDay_PicksTheWeekdayMantra(day As DayOfWeek, id As Integer)
        Dim catalog = MantraCatalog.Load(RepoFile())
        Assert.Equal(id, catalog.ForDay(day).Id)
    End Sub

    <Fact>
    Public Sub NextAndPrevious_WrapAround()
        Dim catalog = MantraCatalog.Load(RepoFile())
        Dim last = catalog.Items.Last()
        Assert.Equal(1, catalog.NextOf(last).Id)
        Assert.Equal(9, catalog.PreviousOf(catalog.Items.First()).Id)
        Assert.Equal(3, catalog.NextOf(catalog.Items(1)).Id)
    End Sub

    <Fact>
    Public Sub Random_GivesAnotherMantra()
        Dim catalog = MantraCatalog.Load(RepoFile())
        Dim current = catalog.Items(0)
        For attempt = 1 To 20
            Assert.NotSame(current, catalog.RandomOf(current))
        Next
    End Sub

    <Fact>
    Public Sub MissingFile_GivesEmptyCatalogWithNote()
        Dim catalog = MantraCatalog.Load(Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"), "mantras.json"))
        Assert.Empty(catalog.Items)
        Assert.Equal("Mantra file not found: Data\mantras.json", catalog.LoadProblem)
        Assert.Null(catalog.ForDay(DayOfWeek.Sunday))
        Assert.Null(catalog.NextOf(Nothing))
    End Sub

    <Fact>
    Public Sub NoAudio_GivesNoPath()
        Dim catalog = MantraCatalog.Load(RepoFile())
        Assert.Equal("", catalog.AudioPath(catalog.Items(0)))
    End Sub

    <Fact>
    Public Sub Rashi_MoonHouseAndNotes()
        Assert.Equal(12, RashiCatalog.All().Count)
        Assert.Equal(1, RashiCatalog.MoonHouse(5, 5))
        Assert.Equal(8, RashiCatalog.MoonHouse(1, 8))
        Assert.Equal(3, RashiCatalog.MoonHouse(12, 2))
        Assert.Contains("Chandrashtama", RashiCatalog.TodayNote(1, 8))
        Assert.Contains("favourable", RashiCatalog.TodayNote(1, 11))
        Assert.Equal("", RashiCatalog.TodayNote(1, 0))
    End Sub

    <Fact>
    Public Sub UiPrefs_RoundTripsTheSidebarFlag()
        Dim saved = UiPrefs.FilePath
        Try
            UiPrefs.FilePath = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"), "ui-prefs.txt")
            Assert.False(UiPrefs.GetFlag(UiPrefs.SidebarCollapsedKey, False))
            UiPrefs.SetFlag(UiPrefs.SidebarCollapsedKey, True)
            Assert.True(UiPrefs.GetFlag(UiPrefs.SidebarCollapsedKey, False))
            UiPrefs.SetFlag(UiPrefs.SidebarCollapsedKey, False)
            Assert.False(UiPrefs.GetFlag(UiPrefs.SidebarCollapsedKey, True))
        Finally
            UiPrefs.FilePath = saved
        End Try
    End Sub
End Class
