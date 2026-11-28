Imports Xunit

''' <summary>House walk, degree carry, and the graha-line fallback.</summary>
Public Class ChartTests
    <Fact>
    Public Sub HouseOf_PutsNextSignOnHouse2()
        Assert.Equal(1, HouseMath.HouseOf(11, 11))
        Assert.Equal(2, HouseMath.HouseOf(12, 11))
        Assert.Equal(12, HouseMath.HouseOf(10, 11))
        Assert.Equal(12, HouseMath.SignInHouse(11, 2))
        Assert.Equal(10, HouseMath.SignInHouse(11, 12))
    End Sub

    <Fact>
    Public Sub Normalise_CarriesSixtySeconds()
        Dim sign = 5
        Dim deg = 15
        Dim min = 49
        Dim sec = 60
        DegreeText.Normalise(sign, deg, min, sec)
        Assert.Equal(5, sign)
        Assert.Equal(15, deg)
        Assert.Equal(50, min)
        Assert.Equal(0, sec)
    End Sub

    <Fact>
    Public Sub Normalise_CarriesThirtyDegreesIntoTheNextSign()
        Dim sign = 10
        Dim deg = 29
        Dim min = 59
        Dim sec = 60
        DegreeText.Normalise(sign, deg, min, sec)
        Assert.Equal(11, sign)
        Assert.Equal(0, deg)
        Assert.Equal(0, min)
        Assert.Equal(0, sec)
    End Sub

    <Fact>
    Public Sub Parser_ReadsTheSampleLagnaAndSaturnLines()
        Dim lagna = GrahaSpastaParser.TryParse("Lagna   (ASC) 10:06:13:46  -      -       -       23/4 Man Dasu        -")
        Assert.NotNull(lagna)
        Assert.Equal("Asc", lagna.ShortCode)
        Assert.Equal(10, lagna.SignIndex)
        Assert.Equal(6, lagna.Degree)
        Assert.Equal(13, lagna.Minute)
        Assert.Equal(46, lagna.Second)
        Assert.Equal("", lagna.Motion)
        Assert.Equal("Dhanishta", lagna.Nakshatra)
        Assert.Equal(4, lagna.Pada)
        Assert.Equal("Man", lagna.NakLordGraha)
        Assert.Equal("Dasu", lagna.NakLordDevta)
        Assert.Equal("", lagna.Dignity)

        Dim saturn = GrahaSpastaParser.TryParse("Sani    (SAT) 05:15:49:60   2:06  Vakri   Uday    13/2 Cha Surya       Mitra")
        Assert.NotNull(saturn)
        Assert.Equal(15, saturn.Degree)
        Assert.Equal(50, saturn.Minute)
        Assert.Equal(0, saturn.Second)
        Assert.True(saturn.IsRetrograde)
        Assert.Equal("Hasta", saturn.Nakshatra)
        Assert.Equal("Mitra", saturn.Dignity)
    End Sub

    <Fact>
    Public Sub Assemble_MatchesTheSampleHouses()
        Dim rows As New List(Of PlanetPosition) From {
            Row("Lagna", "Asc", 10),
            Row("Mangla", "Ma", 10),
            Row("Budha", "Me", 10),
            Row("Chandra", "Mo", 11),
            Row("Sukra", "Ve", 9),
            Row("Surya", "Su", 9),
            Row("Ketu", "Ke", 9),
            Row("Rahu", "Ra", 3),
            Row("Guru", "Ju", 5),
            Row("Sani", "Sa", 5)
        }
        Dim doc = ChartBuilder.Assemble(New ChartDocument(), rows)
        Assert.Equal(11, doc.Houses(0).SignNo)
        Assert.Equal(3, doc.Houses(0).Planets.Count)
        Assert.Equal(12, doc.Houses(1).SignNo)
        Assert.Equal("Mo", doc.Houses(1).Planets(0).ShortCode)
        Assert.Equal(10, doc.Houses(11).SignNo)
        Assert.Equal(3, doc.Houses(11).Planets.Count)
        Assert.Equal(4, doc.Houses(5).SignNo)
        Assert.Equal("Ra", doc.Houses(5).Planets(0).ShortCode)
        Assert.Equal(6, doc.Houses(7).SignNo)
        Assert.Equal("Ju", doc.Houses(7).Planets(0).ShortCode)
    End Sub

    Private Shared Function Row(name As String, code As String, signIndex As Integer) As PlanetPosition
        Return New PlanetPosition With {.Name = name, .ShortCode = code, .SignIndex = signIndex}
    End Function
End Class
