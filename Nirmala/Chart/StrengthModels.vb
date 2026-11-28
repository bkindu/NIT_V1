''' <summary>Verdict words printed by Percent2Word. Bands are the VB6 cut-offs, not a guess.</summary>
Public Enum StrengthVerdict
    NotGood = 0
    Average = 1
    Good = 2
End Enum

''' <summary>One of the twelve life areas. Percent comes from iHsBalPerc.</summary>
Public Class LifeAreaScore
    Public Property HouseNo As Integer
    Public Property Title As String = ""
    Public Property Description As String = ""
    Public Property Percent As Integer
    Public Property Verdict As StrengthVerdict

    Public ReadOnly Property VerdictText As String
        Get
            Return VerdictClassifier.Word(Verdict)
        End Get
    End Property
End Class

''' <summary>One of the seven grahas. Percent comes from iGBPerc. Rahu and Ketu are not scored.</summary>
Public Class PlanetStrength
    Public Property PlanetIndex As Integer
    Public Property PlanetCode As String = ""
    Public Property Name As String = ""
    Public Property Description As String = ""
    Public Property Percent As Integer
    Public Property Verdict As StrengthVerdict

    Public ReadOnly Property VerdictText As String
        Get
            Return VerdictClassifier.Word(Verdict)
        End Get
    End Property
End Class

''' <summary>Copy of the percentages already stored by Grah_and_Bhav_Bal_Percent.</summary>
Public Class ScoreSnapshot
    Public Property HousePercent As Integer()
    Public Property PlanetPercent As Integer()
    Public Property FromSample As Boolean

    Public Sub New()
        HousePercent = New Integer(12) {}
        PlanetPercent = New Integer(8) {}
    End Sub

    Public Function HasScores() As Boolean
        Dim i As Integer
        For i = 1 To 12
            If HousePercent(i) <> 0 Then Return True
        Next
        For i = 2 To 8
            If PlanetPercent(i) <> 0 Then Return True
        Next
        Return False
    End Function
End Class
