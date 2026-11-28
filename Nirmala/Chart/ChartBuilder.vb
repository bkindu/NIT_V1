Imports System.ComponentModel

''' <summary>Builds houses from planet rows. Does not recompute longitudes.</summary>
Public NotInheritable Class ChartBuilder
    Private Sub New()
    End Sub

    Private Shared ReadOnly FullNames() As String = {
        "", "Lagna", "Surya", "Chandra", "Mangla", "Budha", "Guru", "Sukra", "Sani", "Rahu", "Ketu"}

    ''' <summary>Deity names printed beside NakNumber. Same list as the graha-spasta page.</summary>
    Private Shared ReadOnly Devta() As String = {
        "", "Aswini", "Yam", "Agani", "Brahma", "Chandra", "Shiv", "Aditi", "Guru", "Sarpa", "Pitar", "Bhag",
        "Aryama", "Surya", "Tvasta", "Vayu", "Indragni", "Mitar", "Inder", "Rakshas", "Jal", "Visvedev", "Vishnu",
        "Dasu", "Varun", "Ajpad", "Ahirbudhany", "Poosha"}

    ''' <summary>Nakshatra lord abbreviations printed beside NakNumber.</summary>
    Private Shared ReadOnly Lords() As String = {
        "", "Ket", "Suk", "Sur", "Cha", "Man", "Rah", "Gur", "San", "Bud", "Ket", "Suk", "Sur", "Cha", "Man", "Rah",
        "Gur", "San", "Bud", "Ket", "Suk", "Sur", "Cha", "Man", "Rah", "Gur", "San", "Bud"}

    ''' <summary>Reads the arrays already filled by the horoscope calculation.</summary>
    Public Shared Function FromEngine() As ChartDocument
        Dim doc As New ChartDocument()
        doc.Info.Name = Nz(sNativeName)
        doc.Info.Gender = Nz(sGender)
        doc.Info.DateOfBirth = Nz(sBirthDt)
        doc.Info.Time = Nz(sBirthTime)
        doc.Info.Place = Nz(sBirthPlace)
        doc.Info.Age = Nz(sAge)
        If iRasi(1) < 1 OrElse iRasi(1) > 12 Then Return doc

        Dim rows As New List(Of PlanetPosition)
        Dim i As Integer
        For i = 1 To 10
            rows.Add(FromBody(i))
        Next
        Return Assemble(doc, rows)
    End Function

    ''' <summary>Parses graha lines out of a printed report. Used when the engine arrays are empty.</summary>
    Public Shared Function FromReport(report As String) As ChartDocument
        Dim doc As New ChartDocument()
        Dim rows As New List(Of PlanetPosition)
        If report Is Nothing Then Return doc
        Dim line As String
        For Each line In report.Split({ChrW(13), ChrW(10)}, StringSplitOptions.RemoveEmptyEntries)
            Dim planet = GrahaSpastaParser.TryParse(line)
            If planet IsNot Nothing Then rows.Add(planet)
        Next
        If rows.Count = 0 Then Return doc
        Return Assemble(doc, rows)
    End Function

    ''' <summary>House 1 holds the first row's sign (the lagna). Later rows with the same sign share that house.</summary>
    Public Shared Function Assemble(doc As ChartDocument, rows As IList(Of PlanetPosition)) As ChartDocument
        If doc Is Nothing Then doc = New ChartDocument()
        doc.Planets = New BindingList(Of PlanetPosition)()
        doc.Houses = New List(Of HouseData)
        If rows Is Nothing OrElse rows.Count = 0 Then Return doc

        Dim lagna = rows(0).SignNo
        Dim h As Integer
        For h = 1 To 12
            doc.Houses.Add(New HouseData With {
                .HouseNo = h,
                .SignNo = HouseMath.SignInHouse(lagna, h)
            })
        Next
        Dim planet As PlanetPosition
        For Each planet In rows
            doc.Planets.Add(planet)
            If planet.SignNo < 1 OrElse planet.SignNo > 12 Then Continue For
            Dim houseNo = HouseMath.HouseOf(planet.SignNo, lagna)
            doc.Houses(houseNo - 1).Planets.Add(planet)
        Next
        Return doc
    End Function

    Private Shared Function FromBody(index As Integer) As PlanetPosition
        Dim packed = Format_RAKV(FNQ(dPlt(index))).Trim()
        Dim parts = packed.Split(":"c)
        Dim signIndex = 0
        Dim deg = 0
        Dim min = 0
        Dim sec = 0
        If parts.Length >= 4 Then
            Integer.TryParse(parts(0), signIndex)
            Integer.TryParse(parts(1), deg)
            Integer.TryParse(parts(2), min)
            Integer.TryParse(parts(3), sec)
        ElseIf iRasi(index) >= 1 AndAlso iRasi(index) <= 12 Then
            signIndex = iRasi(index) - 1
        End If
        DegreeText.Normalise(signIndex, deg, min, sec)

        Dim nakDec = 60.0R * dPlt(index) / 800.0R
        Dim nakNo = CInt(FNTGR(nakDec) + 1)
        Dim pada = CInt(FNTGR(FNFR(nakDec) * 4) + 1)

        Dim speed = ""
        If index = 1 Then
            speed = ""
        ElseIf index = 9 OrElse index = 10 Then
            speed = "3:11"
        Else
            speed = Kala(dGati(index)).Trim()
        End If

        Return New PlanetPosition With {
            .Name = FullNames(index),
            .ShortCode = ChartGlyph.ForIndex(index),
            .SignIndex = signIndex,
            .Degree = deg,
            .Minute = min,
            .Second = sec,
            .SpeedText = speed,
            .Motion = Blank(sVakMar(index)),
            .RiseSet = Blank(sUdayAsta(index)),
            .Nakshatra = NakshatraNames.At(nakNo),
            .Pada = pada,
            .NakLordGraha = LordAt(nakNo),
            .NakLordDevta = DevtaAt(nakNo),
            .Dignity = Blank(sUchhadi_Avstha(index))
        }
    End Function

    Private Shared Function LordAt(nakNo As Integer) As String
        If nakNo < 1 OrElse nakNo > 27 Then Return ""
        Return Lords(nakNo)
    End Function

    Private Shared Function DevtaAt(nakNo As Integer) As String
        If nakNo < 1 OrElse nakNo > 27 Then Return ""
        Return Devta(nakNo)
    End Function

    Private Shared Function Blank(value As String) As String
        If value Is Nothing Then Return ""
        Dim text = value.Trim()
        If text = "-" Then Return ""
        Return text
    End Function

    Private Shared Function Nz(value As String) As String
        If value Is Nothing Then Return ""
        Return value.Trim()
    End Function
End Class
