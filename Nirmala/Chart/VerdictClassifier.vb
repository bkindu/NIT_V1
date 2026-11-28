''' <summary>
''' Same bands as Percent2Word in oYogasWithGrammar.
''' Below 33 is Not Good, below 50 is Average, 50 and above is Good.
''' The VB6 Case ">= 75" -> "V.Good" never runs, because Case ">= 50" already matched.
''' </summary>
Public NotInheritable Class VerdictClassifier
    Private Sub New()
    End Sub

    Public Const NotGoodBelow As Integer = 33
    Public Const AverageBelow As Integer = 50
    Public Const MinPercent As Integer = 0
    Public Const MaxPercent As Integer = 100

    Public Shared Function Clamp(percent As Integer) As Integer
        If percent < MinPercent Then Return MinPercent
        If percent > MaxPercent Then Return MaxPercent
        Return percent
    End Function

    Public Shared Function Classify(percent As Integer) As StrengthVerdict
        Dim value = Clamp(percent)
        If value < NotGoodBelow Then Return StrengthVerdict.NotGood
        If value < AverageBelow Then Return StrengthVerdict.Average
        Return StrengthVerdict.Good
    End Function

    Public Shared Function Word(verdict As StrengthVerdict) As String
        Select Case verdict
            Case StrengthVerdict.NotGood : Return "Not Good"
            Case StrengthVerdict.Average : Return "Average"
            Case Else : Return "Good"
        End Select
    End Function
End Class
