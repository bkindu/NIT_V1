''' <summary>Sign names and degree carry. The printed graha field is sign:deg:min:sec with a zero-based sign.</summary>
Public NotInheritable Class DegreeText
    Private Sub New()
    End Sub

    Public Const SignsInCircle As Integer = 12
    Public Const DegreesInSign As Integer = 30
    Public Const MinutesInDegree As Integer = 60
    Public Const SecondsInMinute As Integer = 60

    Private Shared ReadOnly Names() As String = {
        "", "Aries", "Taurus", "Gemini", "Cancer", "Leo", "Virgo",
        "Libra", "Scorpio", "Sagittarius", "Capricorn", "Aquarius", "Pisces"}

    ''' <summary>1 = Aries. Returns "" outside 1..12.</summary>
    Public Shared Function SignName(signNo As Integer) As String
        If signNo < 1 OrElse signNo > SignsInCircle Then Return ""
        Return Names(signNo)
    End Function

    ''' <summary>
    ''' Carries seconds of 60 into minutes, minutes of 60 into degrees, and degrees of 30 into the next sign.
    ''' signIndex is zero-based and is wrapped into 0..11.
    ''' </summary>
    Public Shared Sub Normalise(ByRef signIndex As Integer, ByRef deg As Integer, ByRef min As Integer, ByRef sec As Integer)
        If sec < 0 Then sec = 0
        If min < 0 Then min = 0
        If deg < 0 Then deg = 0
        min += sec \ SecondsInMinute
        sec = sec Mod SecondsInMinute
        deg += min \ MinutesInDegree
        min = min Mod MinutesInDegree
        Dim signs = deg \ DegreesInSign
        deg = deg Mod DegreesInSign
        signIndex = ((signIndex + signs) Mod SignsInCircle + SignsInCircle) Mod SignsInCircle
    End Sub

    Public Shared Function FormatDms(deg As Integer, min As Integer, sec As Integer) As String
        Return deg.ToString("00") & ChrW(&HB0) & min.ToString("00") & ChrW(&H2032) & sec.ToString("00") & ChrW(&H2033)
    End Function
End Class

''' <summary>House number from the lagna sign. Both signs are 1..12. House 1 is the lagna sign.</summary>
Public NotInheritable Class HouseMath
    Private Sub New()
    End Sub

    ''' <summary>((planet - lagna + 12) mod 12) + 1. The next sign is house 2.</summary>
    Public Shared Function HouseOf(planetSign As Integer, lagnaSign As Integer) As Integer
        Dim delta = planetSign - lagnaSign
        delta = ((delta Mod DegreeText.SignsInCircle) + DegreeText.SignsInCircle) Mod DegreeText.SignsInCircle
        Return delta + 1
    End Function

    ''' <summary>Sign number (1..12) that sits in a house when house 1 holds the lagna sign.</summary>
    Public Shared Function SignInHouse(lagnaSign As Integer, houseNo As Integer) As Integer
        Return ((lagnaSign - 1 + (houseNo - 1)) Mod DegreeText.SignsInCircle) + 1
    End Function
End Class
