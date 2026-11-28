Imports System.Text.RegularExpressions

''' <summary>
''' Fallback reader for one Graha Spasta line. Prefer <see cref="ChartBuilder.FromEngine"/> when the calculation has already run.
''' A "-" motion, rise, or dignity becomes an empty string.
''' </summary>
Public NotInheritable Class GrahaSpastaParser
    Private Sub New()
    End Sub

    Private Shared ReadOnly LinePattern As New Regex(
        "(?<name>[A-Za-z]+)\s+\((?<code>[A-Za-z]+)\)\s+(?<sign>\d+):(?<deg>\d+):(?<min>\d+):(?<sec>\d+)\s+(?<rest>.+)$",
        RegexOptions.Compiled)

    ''' <summary>Parses one row. Returns Nothing when the line is not a graha row.</summary>
    Public Shared Function TryParse(line As String) As PlanetPosition
        If line Is Nothing Then Return Nothing
        Dim match = LinePattern.Match(line.Trim())
        If Not match.Success Then Return Nothing

        Dim signIndex = Integer.Parse(match.Groups("sign").Value)
        Dim deg = Integer.Parse(match.Groups("deg").Value)
        Dim min = Integer.Parse(match.Groups("min").Value)
        Dim sec = Integer.Parse(match.Groups("sec").Value)
        DegreeText.Normalise(signIndex, deg, min, sec)

        Dim rest = match.Groups("rest").Value.Trim()
        Dim tokens = rest.Split(New Char() {" "c, ChrW(9)}, StringSplitOptions.RemoveEmptyEntries)
        Dim planet As New PlanetPosition With {
            .Name = match.Groups("name").Value,
            .ShortCode = ChartGlyph.ForCode(match.Groups("code").Value),
            .SignIndex = signIndex,
            .Degree = deg,
            .Minute = min,
            .Second = sec
        }
        If tokens.Length = 0 Then Return planet

        planet.SpeedText = Blank(tokens(0))
        If tokens.Length > 1 Then planet.Motion = Blank(tokens(1))
        If tokens.Length > 2 Then planet.RiseSet = Blank(tokens(2))

        Dim nakAt = -1
        Dim i As Integer
        For i = 3 To tokens.Length - 1
            If tokens(i).IndexOf("/"c) > 0 Then
                nakAt = i
                Exit For
            End If
        Next
        If nakAt < 0 Then Return planet

        Dim nakParts = tokens(nakAt).Split("/"c)
        Dim pada = 0
        Integer.TryParse(nakParts(nakParts.Length - 1), pada)
        Dim nakNo = 0
        Integer.TryParse(nakParts(0), nakNo)
        planet.Pada = pada
        planet.Nakshatra = NakshatraNames.At(nakNo)
        If planet.Nakshatra = "" Then planet.Nakshatra = tokens(nakAt)

        If nakAt + 1 < tokens.Length Then planet.NakLordGraha = tokens(nakAt + 1)
        If tokens.Length > nakAt + 2 Then
            planet.Dignity = Blank(tokens(tokens.Length - 1))
            If tokens.Length > nakAt + 3 Then
                planet.NakLordDevta = String.Join(" ", tokens, nakAt + 2, tokens.Length - (nakAt + 2) - 1)
            Else
                planet.NakLordDevta = tokens(nakAt + 2)
                planet.Dignity = ""
            End If
        End If
        Return planet
    End Function

    Private Shared Function Blank(token As String) As String
        If token = "-" Then Return ""
        Return token
    End Function
End Class

''' <summary>Nakshatra names in the same order as NakNumber (1 = Aswini).</summary>
Public NotInheritable Class NakshatraNames
    Private Sub New()
    End Sub

    Private Shared ReadOnly Names() As String = {
        "", "Aswini", "Bharani", "Krittika", "Rohini", "Mrigashira", "Ardra", "Punarvasu", "Pushya", "Ashlesha",
        "Magha", "P.Phalguni", "U.Phalguni", "Hasta", "Chitra", "Swati", "Vishakha", "Anuradha", "Jyeshtha", "Mula",
        "P.Ashadha", "U.Ashadha", "Shravana", "Dhanishta", "Shatabhisha", "P.Bhadrapada", "U.Bhadrapada", "Revati"}

    Public Shared Function At(number As Integer) As String
        If number < 1 OrElse number > 27 Then Return ""
        Return Names(number)
    End Function
End Class

''' <summary>Short labels drawn in the chart.</summary>
Public NotInheritable Class ChartGlyph
    Private Sub New()
    End Sub

    Public Shared Function ForCode(code As String) As String
        Select Case code.ToUpperInvariant()
            Case "ASC" : Return "Asc"
            Case "SUN" : Return "Su"
            Case "MON" : Return "Mo"
            Case "MAR" : Return "Ma"
            Case "MER" : Return "Me"
            Case "JUP" : Return "Ju"
            Case "VEN" : Return "Ve"
            Case "SAT" : Return "Sa"
            Case "RAH" : Return "Ra"
            Case "KET" : Return "Ke"
            Case Else : Return code
        End Select
    End Function

    Public Shared Function ForIndex(index As Integer) As String
        Select Case index
            Case 1 : Return "Asc"
            Case 2 : Return "Su"
            Case 3 : Return "Mo"
            Case 4 : Return "Ma"
            Case 5 : Return "Me"
            Case 6 : Return "Ju"
            Case 7 : Return "Ve"
            Case 8 : Return "Sa"
            Case 9 : Return "Ra"
            Case 10 : Return "Ke"
            Case Else : Return ""
        End Select
    End Function
End Class
