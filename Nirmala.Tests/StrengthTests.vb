Imports System.Drawing
Imports Xunit

''' <summary>Verdict bands from Percent2Word, clamping, row counts, and a draw smoke test.</summary>
Public Class StrengthTests
    <Fact>
    Public Sub Classifier_UsesTheReportBands()
        Assert.Equal(StrengthVerdict.NotGood, VerdictClassifier.Classify(0))
        Assert.Equal(StrengthVerdict.NotGood, VerdictClassifier.Classify(14))
        Assert.Equal(StrengthVerdict.NotGood, VerdictClassifier.Classify(15))
        Assert.Equal(StrengthVerdict.NotGood, VerdictClassifier.Classify(32))
        Assert.Equal(StrengthVerdict.Average, VerdictClassifier.Classify(33))
        Assert.Equal(StrengthVerdict.Average, VerdictClassifier.Classify(39))
        Assert.Equal(StrengthVerdict.Average, VerdictClassifier.Classify(40))
        Assert.Equal(StrengthVerdict.Average, VerdictClassifier.Classify(45))
        Assert.Equal(StrengthVerdict.Average, VerdictClassifier.Classify(46))
        Assert.Equal(StrengthVerdict.Average, VerdictClassifier.Classify(49))
        Assert.Equal(StrengthVerdict.Good, VerdictClassifier.Classify(50))
        Assert.Equal(StrengthVerdict.Good, VerdictClassifier.Classify(75))
        Assert.Equal(StrengthVerdict.Good, VerdictClassifier.Classify(100))
    End Sub

    <Fact>
    Public Sub Clamp_StaysInsideZeroToOneHundred()
        Assert.Equal(0, VerdictClassifier.Clamp(-4))
        Assert.Equal(0, VerdictClassifier.Clamp(0))
        Assert.Equal(100, VerdictClassifier.Clamp(100))
        Assert.Equal(100, VerdictClassifier.Clamp(140))
    End Sub

    <Fact>
    Public Sub Sample_ReturnsTwelveHousesAndSevenPlanets()
        Dim shot = EngineScoreSource.Sample()
        Dim catalog = StrengthCatalog.Load()
        Dim calc As New SnapshotStrengthCalculator()
        Dim life = calc.Calculate(shot, catalog, Threading.CancellationToken.None)
        Dim planets = calc.CalculatePlanets(shot, catalog, Threading.CancellationToken.None)
        Assert.Equal(12, life.Count)
        Assert.Equal(7, planets.Count)
        Assert.Equal(15, life(1).Percent)
        Assert.Equal(StrengthVerdict.NotGood, life(1).Verdict)
        Assert.Equal(75, life(11).Percent)
        Assert.Equal(StrengthVerdict.Good, life(11).Verdict)
        Assert.Equal("GUR", planets(4).PlanetCode)
        Assert.Equal(StrengthVerdict.NotGood, planets(4).Verdict)
    End Sub

    <Fact>
    Public Sub Bars_DrawSomethingOtherThanTheTrack()
        Dim items As New List(Of BarItem) From {
            New BarItem With {.Key = "1", .Title = "Self", .Percent = 55, .Verdict = StrengthVerdict.Good, .VerdictText = "Good"}
        }
        Dim shown As New List(Of Single) From {55.0F}
        Using bmp As New Bitmap(640, 80)
            Using g = Graphics.FromImage(bmp)
                g.Clear(Color.White)
                PercentBarPainter.Draw(g, New Rectangle(0, 0, 640, 80), "Life Areas", items, shown)
            End Using
            Assert.True(HasInk(bmp))
        End Using
    End Sub

    Private Shared Function HasInk(bmp As Bitmap) As Boolean
        Dim x As Integer
        Dim y As Integer
        For y = 0 To bmp.Height - 1 Step 3
            For x = 0 To bmp.Width - 1 Step 3
                Dim pixel = bmp.GetPixel(x, y)
                If pixel.R < 250 OrElse pixel.G < 250 OrElse pixel.B < 250 Then Return True
            Next
        Next
        Return False
    End Function
End Class
