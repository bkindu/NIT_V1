Imports System.Text.Json

''' <summary>Titles and meanings loaded from StrengthText.json so the wording can be translated later.</summary>
Public NotInheritable Class StrengthCatalog
    Public Class HouseLine
        Public Property No As Integer
        Public Property Title As String = ""
        Public Property Description As String = ""
    End Class

    Public Class PlanetLine
        Public Property Index As Integer
        Public Property Code As String = ""
        Public Property Name As String = ""
        Public Property Description As String = ""
    End Class

    Public Property Houses As New List(Of HouseLine)
    Public Property Planets As New List(Of PlanetLine)

    Public Shared Function Load() As StrengthCatalog
        Dim asm = GetType(StrengthCatalog).Assembly
        Using stream = asm.GetManifestResourceStream("Nirmala.StrengthText.json")
            If stream Is Nothing Then Throw New InvalidOperationException("StrengthText.json is not embedded.")
            Using reader As New IO.StreamReader(stream)
                Dim catalog = JsonSerializer.Deserialize(Of StrengthCatalog)(reader.ReadToEnd(), New JsonSerializerOptions With {.PropertyNameCaseInsensitive = True})
                If catalog Is Nothing Then Throw New InvalidOperationException("StrengthText.json is empty.")
                Return catalog
            End Using
        End Using
    End Function
End Class

''' <summary>Reads iHsBalPerc and iGBPerc. It does not recompute the bala formula.</summary>
Public NotInheritable Class EngineScoreSource
    Private Sub New()
    End Sub

    Public Shared Function Capture() As ScoreSnapshot
        Dim shot As New ScoreSnapshot()
        Dim i As Integer
        For i = 1 To 12
            shot.HousePercent(i) = VerdictClassifier.Clamp(CInt(iHsBalPerc(i)))
        Next
        For i = 2 To 8
            shot.PlanetPercent(i) = VerdictClassifier.Clamp(CInt(iGBPerc(i)))
        Next
        Return shot
    End Function

    ''' <summary>The numbers from the sample report page. Labelled sample, not a calculation.</summary>
    Public Shared Function Sample() As ScoreSnapshot
        Dim shot As New ScoreSnapshot With {.FromSample = True}
        Dim houses() As Integer = {0, 55, 15, 60, 60, 40, 40, 50, 45, 60, 40, 15, 75}
        Dim planets() As Integer = {0, 0, 55, 45, 60, 55, 15, 60, 55}
        Dim i As Integer
        For i = 1 To 12
            shot.HousePercent(i) = houses(i)
        Next
        For i = 2 To 8
            shot.PlanetPercent(i) = planets(i)
        Next
        Return shot
    End Function
End Class

Public Interface IHouseStrengthCalculator
    Function Calculate(shot As ScoreSnapshot, catalog As StrengthCatalog, token As Threading.CancellationToken) As IList(Of LifeAreaScore)
End Interface

Public Interface IPlanetStrengthCalculator
    Function Calculate(shot As ScoreSnapshot, catalog As StrengthCatalog, token As Threading.CancellationToken) As IList(Of PlanetStrength)
End Interface

''' <summary>Turns a percentage snapshot into rows. The snapshot must already hold the engine scores.</summary>
Public Class SnapshotStrengthCalculator
    Implements IHouseStrengthCalculator
    Implements IPlanetStrengthCalculator

    Public Function Calculate(shot As ScoreSnapshot, catalog As StrengthCatalog, token As Threading.CancellationToken) As IList(Of LifeAreaScore) Implements IHouseStrengthCalculator.Calculate
        Dim rows As New List(Of LifeAreaScore)
        If shot Is Nothing OrElse catalog Is Nothing Then Return rows
        Dim line As StrengthCatalog.HouseLine
        For Each line In catalog.Houses
            token.ThrowIfCancellationRequested()
            Dim percent = 0
            If line.No >= 1 AndAlso line.No <= 12 Then percent = shot.HousePercent(line.No)
            rows.Add(New LifeAreaScore With {
                .HouseNo = line.No,
                .Title = line.Title,
                .Description = line.Description,
                .Percent = percent,
                .Verdict = VerdictClassifier.Classify(percent)
            })
        Next
        Return rows
    End Function

    Public Function CalculatePlanets(shot As ScoreSnapshot, catalog As StrengthCatalog, token As Threading.CancellationToken) As IList(Of PlanetStrength) Implements IPlanetStrengthCalculator.Calculate
        Dim rows As New List(Of PlanetStrength)
        If shot Is Nothing OrElse catalog Is Nothing Then Return rows
        Dim line As StrengthCatalog.PlanetLine
        For Each line In catalog.Planets
            token.ThrowIfCancellationRequested()
            Dim percent = 0
            If line.Index >= 2 AndAlso line.Index <= 8 Then percent = shot.PlanetPercent(line.Index)
            rows.Add(New PlanetStrength With {
                .PlanetIndex = line.Index,
                .PlanetCode = line.Code,
                .Name = line.Name,
                .Description = line.Description,
                .Percent = percent,
                .Verdict = VerdictClassifier.Classify(percent)
            })
        Next
        Return rows
    End Function
End Class
