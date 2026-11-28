Imports System.Collections.Generic
Imports System.Globalization
Imports System.IO
Imports System.Text

''' <summary>
''' Machine-readable chart dump for OLD/NEW regression.
''' Filled from engine arrays after Control_Panel / Basic_Astronomy_Calc — does not recompute.
''' </summary>
Public NotInheritable Class KundliSnapshot
    Public Property CaseId As String = ""
    Public Property Source As String = "NEW"
    Public Property CapturedUtc As String = ""
    Public Property Name As String = ""
    Public Property Gender As String = ""
    Public Property BirthDate As String = ""
    Public Property BirthTime As String = ""
    Public Property Place As String = ""
    Public Property Latitude As Double
    Public Property Longitude As Double
    Public Property TimeZoneHours As Double
    Public Property AyanamsaDms As String = ""
    Public Property AyanamsaDeg As Double
    Public Property Bodies As New List(Of BodyRow)()
    Public Property Houses As New List(Of HouseRow)()
    Public Property AsciiChart As String = ""

    Public NotInheritable Class BodyRow
        Public Property Key As String = ""
        Public Property Code As String = ""
        Public Property SignIndex0 As Integer
        Public Property SignNo1 As Integer
        Public Property Degree As Integer
        Public Property Minute As Integer
        Public Property Second As Integer
        Public Property LongitudeDeg As Double
        Public Property HouseNo As Integer
        Public Property Nakshatra As String = ""
        Public Property Pada As Integer
        Public Property Retrograde As Boolean
        Public Property CombustOrSet As Boolean
        Public Property Motion As String = ""
        Public Property RiseSet As String = ""
    End Class

    Public NotInheritable Class HouseRow
        Public Property HouseNo As Integer
        Public Property SignNo As Integer
        Public Property Codes As String = ""
    End Class

    Private Shared ReadOnly BodyKeys() As String = {
        "", "Lagna", "Sun", "Moon", "Mars", "Mercury", "Jupiter", "Venus", "Saturn", "Rahu", "Ketu"}
    Private Shared ReadOnly BodyCodes() As String = {
        "", "LAG", "SUR", "CHA", "MGL", "BUD", "GUR", "SUK", "SAN", "RAH", "KET"}

    ''' <summary>Builds a snapshot from the globals the calculation already filled.</summary>
    Public Shared Function FromEngine(Optional caseId As String = "", Optional source As String = "NEW") As KundliSnapshot
        Dim shot As New KundliSnapshot With {
            .CaseId = caseId,
            .Source = source,
            .CapturedUtc = DateTime.UtcNow.ToString("o", CultureInfo.InvariantCulture),
            .Name = Nz(sNativeName),
            .Gender = Nz(sGender),
            .BirthDate = Nz(sBirthDt),
            .BirthTime = Nz(sBirthTime),
            .Place = Nz(sBirthPlace),
            .Latitude = dLatt,
            .Longitude = dLong,
            .TimeZoneHours = dTimeZone,
            .AyanamsaDeg = dAyanamsa,
            .AyanamsaDms = Format_RAKV(FNQ(dAyanamsa)).Trim()
        }
        Dim doc = ChartBuilder.FromEngine()
        Dim lagnaSign = If(doc.Planets.Count > 0, doc.Planets(0).SignNo, 0)
        Dim i As Integer
        For i = 1 To 10
            Dim body = If(doc.Planets.Count >= i, doc.Planets(i - 1), Nothing)
            Dim row As New BodyRow With {
                .Key = BodyKeys(i),
                .Code = BodyCodes(i),
                .LongitudeDeg = dPlt(i)
            }
            If body IsNot Nothing Then
                row.SignIndex0 = body.SignIndex
                row.SignNo1 = body.SignNo
                row.Degree = body.Degree
                row.Minute = body.Minute
                row.Second = body.Second
                row.Nakshatra = body.Nakshatra
                row.Pada = body.Pada
                row.Retrograde = body.IsRetrograde
                row.CombustOrSet = body.IsSet OrElse String.Equals(body.RiseSet, "Astha", StringComparison.OrdinalIgnoreCase)
                row.Motion = body.Motion
                row.RiseSet = body.RiseSet
                If lagnaSign >= 1 Then row.HouseNo = HouseMath.HouseOf(body.SignNo, lagnaSign)
            End If
            shot.Bodies.Add(row)
        Next
        Dim house As HouseData
        For Each house In doc.Houses
            Dim cellCodes As New List(Of String)()
            Dim planet As PlanetPosition
            For Each planet In house.Planets
                Dim code = ""
                Dim pi As Integer
                For pi = 0 To doc.Planets.Count - 1
                    If Object.ReferenceEquals(doc.Planets(pi), planet) Then
                        code = BodyCodes(pi + 1)
                        Exit For
                    End If
                Next
                If code = "" Then code = LegacyCodeFromGlyph(planet.ShortCode)
                cellCodes.Add(code)
            Next
            shot.Houses.Add(New HouseRow With {
                .HouseNo = house.HouseNo,
                .SignNo = house.SignNo,
                .Codes = String.Join(" ", cellCodes)
            })
        Next
        Try
            shot.AsciiChart = Print_Kundli_Sng()
        Catch
            shot.AsciiChart = ""
        End Try
        Return shot
    End Function

    ''' <summary>Writes one JSON object (no external JSON library).</summary>
    Public Sub WriteJson(path As String)
        Dim sb As New StringBuilder()
        sb.AppendLine("{")
        Append(sb, "caseId", CaseId, True)
        Append(sb, "source", Source, True)
        Append(sb, "capturedUtc", CapturedUtc, True)
        Append(sb, "name", Name, True)
        Append(sb, "gender", Gender, True)
        Append(sb, "birthDate", BirthDate, True)
        Append(sb, "birthTime", BirthTime, True)
        Append(sb, "place", Place, True)
        sb.AppendLine("  ""latitude"": " & Latitude.ToString("0.######", CultureInfo.InvariantCulture) & ",")
        sb.AppendLine("  ""longitude"": " & Longitude.ToString("0.######", CultureInfo.InvariantCulture) & ",")
        sb.AppendLine("  ""timeZoneHours"": " & TimeZoneHours.ToString("0.###", CultureInfo.InvariantCulture) & ",")
        Append(sb, "ayanamsaDms", AyanamsaDms, True)
        sb.AppendLine("  ""ayanamsaDeg"": " & AyanamsaDeg.ToString("0.######", CultureInfo.InvariantCulture) & ",")
        sb.AppendLine("  ""bodies"": [")
        Dim bi As Integer
        For bi = 0 To Bodies.Count - 1
            Dim b = Bodies(bi)
            sb.Append("    {")
            sb.Append("""key"":").Append(Q(b.Key)).Append(",")
            sb.Append("""code"":").Append(Q(b.Code)).Append(",")
            sb.Append("""signIndex0"":").Append(b.SignIndex0).Append(",")
            sb.Append("""signNo1"":").Append(b.SignNo1).Append(",")
            sb.Append("""degree"":").Append(b.Degree).Append(",")
            sb.Append("""minute"":").Append(b.Minute).Append(",")
            sb.Append("""second"":").Append(b.Second).Append(",")
            sb.Append("""longitudeDeg"":").Append(b.LongitudeDeg.ToString("0.######", CultureInfo.InvariantCulture)).Append(",")
            sb.Append("""houseNo"":").Append(b.HouseNo).Append(",")
            sb.Append("""nakshatra"":").Append(Q(b.Nakshatra)).Append(",")
            sb.Append("""pada"":").Append(b.Pada).Append(",")
            sb.Append("""retrograde"":").Append(If(b.Retrograde, "true", "false")).Append(",")
            sb.Append("""combustOrSet"":").Append(If(b.CombustOrSet, "true", "false")).Append(",")
            sb.Append("""motion"":").Append(Q(b.Motion)).Append(",")
            sb.Append("""riseSet"":").Append(Q(b.RiseSet))
            sb.Append("}")
            If bi < Bodies.Count - 1 Then sb.Append(","c)
            sb.AppendLine()
        Next
        sb.AppendLine("  ],")
        sb.AppendLine("  ""houses"": [")
        Dim hi As Integer
        For hi = 0 To Houses.Count - 1
            Dim h = Houses(hi)
            sb.Append("    {""houseNo"":").Append(h.HouseNo).Append(",""signNo"":").Append(h.SignNo).Append(",""codes"":").Append(Q(h.Codes)).Append("}")
            If hi < Houses.Count - 1 Then sb.Append(","c)
            sb.AppendLine()
        Next
        sb.AppendLine("  ],")
        Append(sb, "asciiChart", AsciiChart, False)
        sb.AppendLine()
        sb.AppendLine("}")
        Dim folder = IO.Path.GetDirectoryName(path)
        If folder <> "" AndAlso Not Directory.Exists(folder) Then Directory.CreateDirectory(folder)
        File.WriteAllText(path, sb.ToString(), New UTF8Encoding(False))
    End Sub

    ''' <summary>Flat CSV: one row per body + house summary rows.</summary>
    Public Sub WriteCsv(path As String)
        Dim sb As New StringBuilder()
        sb.AppendLine("section,key,code,signIndex0,signNo1,deg,min,sec,longitudeDeg,houseNo,nakshatra,pada,retrograde,combustOrSet,motion,riseSet,signInHouse,codes")
        Dim b As BodyRow
        For Each b In Bodies
            sb.Append("body,").Append(Csv(b.Key)).Append(","c).Append(Csv(b.Code)).Append(","c)
            sb.Append(b.SignIndex0).Append(","c).Append(b.SignNo1).Append(","c)
            sb.Append(b.Degree).Append(","c).Append(b.Minute).Append(","c).Append(b.Second).Append(","c)
            sb.Append(b.LongitudeDeg.ToString("0.######", CultureInfo.InvariantCulture)).Append(","c)
            sb.Append(b.HouseNo).Append(","c).Append(Csv(b.Nakshatra)).Append(","c).Append(b.Pada).Append(","c)
            sb.Append(If(b.Retrograde, "1", "0")).Append(","c).Append(If(b.CombustOrSet, "1", "0")).Append(","c)
            sb.Append(Csv(b.Motion)).Append(","c).Append(Csv(b.RiseSet)).Append(",,")
            sb.AppendLine()
        Next
        Dim h As HouseRow
        For Each h In Houses
            sb.Append("house,H").Append(h.HouseNo).Append(",,,,,,,").Append(h.HouseNo).Append(",,,,,,")
            sb.Append(h.SignNo).Append(","c).Append(Csv(h.Codes))
            sb.AppendLine()
        Next
        Dim folder = IO.Path.GetDirectoryName(path)
        If folder <> "" AndAlso Not Directory.Exists(folder) Then Directory.CreateDirectory(folder)
        File.WriteAllText(path, sb.ToString(), New UTF8Encoding(False))
    End Sub

    Private Shared Sub Append(sb As StringBuilder, name As String, value As String, comma As Boolean)
        sb.Append("  """).Append(name).Append(""": ").Append(Q(value))
        If comma Then sb.Append(","c)
        sb.AppendLine()
    End Sub

    Private Shared Function Q(value As String) As String
        If value Is Nothing Then value = ""
        Return """" & value.Replace("\", "\\").Replace("""", "\""").Replace(vbCr, "\r").Replace(vbLf, "\n") & """"
    End Function

    Private Shared Function Csv(value As String) As String
        If value Is Nothing Then value = ""
        If value.IndexOfAny({","c, """"c, ChrW(10), ChrW(13)}) >= 0 Then Return """" & value.Replace("""", """""") & """"
        Return value
    End Function

    Private Shared Function Nz(value As String) As String
        If value Is Nothing Then Return ""
        Return value.Trim()
    End Function

    ''' <summary>Map ChartGlyph (Asc/Su/…) to legacy three-letter board codes (LAG/SUR/…).</summary>
    Private Shared Function LegacyCodeFromGlyph(glyph As String) As String
        If glyph Is Nothing Then Return ""
        Select Case glyph.Trim().ToUpperInvariant()
            Case "ASC", "LAG" : Return "LAG"
            Case "SU", "SUR", "SUN" : Return "SUR"
            Case "MO", "CHA", "MON" : Return "CHA"
            Case "MA", "MGL", "MAR" : Return "MGL"
            Case "ME", "BUD", "MER" : Return "BUD"
            Case "JU", "GUR", "JUP" : Return "GUR"
            Case "VE", "SUK", "VEN" : Return "SUK"
            Case "SA", "SAN", "SAT" : Return "SAN"
            Case "RA", "RAH" : Return "RAH"
            Case "KE", "KET" : Return "KET"
            Case Else : Return glyph.Trim().ToUpperInvariant()
        End Select
    End Function
End Class
