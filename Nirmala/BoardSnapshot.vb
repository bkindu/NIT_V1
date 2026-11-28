Imports Nirmala.Ui

''' <summary>Copies the values the calculation already stored. It does not compute a new chart.</summary>
Friend NotInheritable Class BoardSnapshot
    Private Sub New()
    End Sub

    Private Shared ReadOnly GrahaNames() As String = {
        "", "Lagna (ASC)", "Surya (SUN)", "Chandra (MON)", "Mangla (MAR)", "Budha (MER)",
        "Guru (JUP)", "Sukra (VEN)", "Sani (SAT)", "Rahu (RAH)", "Ketu (KET)"}

    Private Shared ReadOnly ChartCodes() As String = {
        "", "LAG", "SUR", "CHA", "MGL", "BUD", "GUR", "SUK", "SAN", "RAH", "KET"}

    Private Shared ReadOnly LifeAreas() As String = {
        "",
        "Self, Health, Body, Nature, Personality...",
        "Money, Family (KUTUMB), Speech (VANI), Food (KHAN-PAN)",
        "Brother-sister, Courage, Communication, Throat/Lungs/Ear...",
        "Home, Property, Mother, Comfort, Vehicle, Education, Heart/Chest",
        "Children, Intelligence, hobby/Creativity, Love, Stomach",
        "Enemy, Debt, Disease, NANAKE, NAUKAR, GULAMI, Court-case",
        "Married life, Partners, Kidney...",
        "Legacy, Pension, Insurance, KLANK/KHOON-KHARABA/MRITYU-TULYA KASHT",
        "Luck, Beliefs/Religion/GURU-KRIPA, VIDESH-YATRA...",
        "Career, Father, Social-Status, Fame...",
        "Gains (LABH), Friends, Desires/Ambitions...",
        "Expenditure, Losses, DADAKE, GUPT-SHATRU/CHINTA, Jail, Eye..."}

    Private Shared ReadOnly PlanetLines() As String = {
        "", "",
        "Suraj|Father, king, power, vitality, heart",
        "Chandrma|Mother, mind/inner-self, chest, travels, liquids",
        "Mangal|Brother, energy, enemy, land, surgery (RAKT-PAAT)",
        "Budh|Mama, VIDYA-VANI-PADHAI-LIKHAI-CHHAPAI, business, nerves",
        "Guru|Children, finance, Guru, wisdom, luck, cough",
        "Shukar|Wife/husband, luxury, art/music/beauty, kidney",
        "Shani|Aged persons, GULAMI, sorrows, joints/bones/chronic"}

    Friend Shared Function Capture(kind As String) As HoroscopeBoard
        Dim board As New HoroscopeBoard()
        board.Title = If(kind = "PRASHAN", "Prashan Kundli", If(kind = "LALKITAB", "Lal Kitab", "Kundli"))
        board.Kind = kind
        Dim who = Nz(sNativeName)
        board.Subtitle = who & "  ·  " & Nz(sBirthDt) & "  ·  " & Nz(sBirthTime) & "  ·  " & Nz(sBirthPlace)
        board.Footer = Nz(sCompanyName)
        ApplyTo(board)
        FillGraha(board)
        Try
            Astrology_Math()
        Catch
        End Try
        FillScores(board)
        Return board
    End Function

    Private Shared Sub FillGraha(board As HoroscopeBoard)
        Dim doc = ChartBuilder.FromEngine()
        Dim index As Integer
        For index = 1 To 10
            Dim body As PlanetPosition = Nothing
            If doc.Planets.Count >= index Then body = doc.Planets(index - 1)
            Dim position = "-"
            Dim gati = "-"
            Dim motion = "-"
            Dim rise = "-"
            Dim nak = "-"
            Dim lord = "-"
            Dim devta = "-"
            Dim dignity = "-"
            If body IsNot Nothing Then
                position = body.SignIndex.ToString("00") & ":" & body.Degree.ToString("00") & ":" & body.Minute.ToString("00") & ":" & body.Second.ToString("00")
                gati = Dash(body.SpeedText)
                motion = Dash(body.Motion)
                rise = Dash(body.RiseSet)
                lord = Dash(body.NakLordGraha)
                devta = Dash(body.NakLordDevta)
                dignity = Dash(body.Dignity)
                nak = NakPada(index, body.Pada)
            End If
            board.Graha.Add(New String() {GrahaNames(index), position, gati, motion, rise, nak, lord, devta, dignity})
        Next
        Dim houseNo As Integer
        For houseNo = 1 To 12
            board.HouseSigns.Add("")
            board.HouseLabels.Add("")
        Next
        Dim house As HouseData
        For Each house In doc.Houses
            If house.HouseNo < 1 OrElse house.HouseNo > 12 Then Continue For
            board.HouseSigns(house.HouseNo - 1) = house.SignNo.ToString()
            Dim labels As New List(Of String)()
            Dim planet As PlanetPosition
            For Each planet In house.Planets
                Dim code = ""
                Dim found As Integer
                For found = 1 To 10
                    If doc.Planets.Count >= found AndAlso planet Is doc.Planets(found - 1) Then code = ChartCodes(found)
                Next
                If code = "" Then code = planet.ShortCode
                labels.Add(code)
            Next
            board.HouseLabels(house.HouseNo - 1) = String.Join(" ", labels)
        Next
    End Sub

    Private Shared Function NakPada(index As Integer, pada As Integer) As String
        If index < 1 OrElse index > 10 Then Return "-"
        Dim nakDec = 60.0R * dPlt(index) / 800.0R
        Dim nakNo = CInt(FNTGR(nakDec) + 1)
        If pada < 1 Then pada = CInt(FNTGR(FNFR(nakDec) * 4) + 1)
        Return nakNo.ToString() & "/" & pada.ToString()
    End Function

    Private Shared Sub FillScores(board As HoroscopeBoard)
        Dim shot = EngineScoreSource.Capture()
        Dim scored = shot.HasScores()
        Dim house As Integer
        For house = 1 To 12
            Dim percent = ""
            Dim word = ""
            If scored Then
                percent = shot.HousePercent(house).ToString() & "%"
                word = VerdictClassifier.Word(VerdictClassifier.Classify(shot.HousePercent(house)))
            End If
            board.Life.Add(New String() {house.ToString(), LifeAreas(house), percent, word})
        Next
        Dim planet As Integer
        For planet = 2 To 8
            Dim parts = PlanetLines(planet).Split("|"c)
            Dim percent = ""
            Dim word = ""
            If scored Then
                percent = shot.PlanetPercent(planet).ToString() & "%"
                word = VerdictClassifier.Word(VerdictClassifier.Classify(shot.PlanetPercent(planet)))
            End If
            board.Strength.Add(New String() {parts(0), parts(1), percent, word})
        Next
    End Sub

    Private Shared Function Nz(value As String) As String
        If value Is Nothing Then Return ""
        Return value.Trim()
    End Function

    Private Shared Function Dash(value As String) As String
        Dim text = Nz(value)
        If text = "" OrElse text = "-" Then Return "-"
        Return text
    End Function
End Class
