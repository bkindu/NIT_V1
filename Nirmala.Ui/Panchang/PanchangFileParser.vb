Imports System
Imports System.Collections.Generic
Imports System.Globalization
Imports System.Text.RegularExpressions

''' <summary>One named span from a detail or sunrise file.</summary>
Public Class ParsedSpan
    Public Property Element As String = ""
    Public Property Name As String = ""
    Public Property Number As Integer?
    Public Property [End] As Date
End Class

''' <summary>One Rahu, Varjya, or Durmuhurta interval.</summary>
Public Class ParsedPeriod
    Public Property Kind As String = ""
    Public Property FromAt As Date
    Public Property ToAt As Date
    Public Property Seq As Integer
End Class

''' <summary>One planet standing in a rashi at sunrise.</summary>
Public Class ParsedPlanet
    Public Property Planet As String = ""
    Public Property RashiNo As Integer
End Class

''' <summary>One day read from DETAIL_TXT or SUNRISE_TSV.</summary>
Public Class ParsedPanchangDay
    Public Property [Date] As Date
    Public Property Source As String = ""
    Public Property Status As String = "OK"
    Public Property Message As String = ""
    Public Property CanImport As Boolean = True
    Public Property Vaar As Integer
    Public Property Sunrise As Date
    Public Property Sunset As Date
    Public Property HasSun As Boolean
    Public Property Paksha As String = ""
    Public Property ChandraMasa As String = ""
    Public Property SaurMasa As String = ""
    Public Property Ritu As String = ""
    Public Property Ayana As String = ""
    Public Property YearName As String = ""
    Public Property MoonRashi As Integer
    Public Property MoonEnd As Date
    Public Property HasMoon As Boolean
    Public Property Tithis As New List(Of ParsedSpan)()
    Public Property Nakshatras As New List(Of ParsedSpan)()
    Public Property Yogas As New List(Of ParsedSpan)()
    Public Property Karanas As New List(Of ParsedSpan)()
    Public Property Periods As New List(Of ParsedPeriod)()
    Public Property Planets As New List(Of ParsedPlanet)()
End Class

''' <summary>Reads the two panchang files. Dates are Month d, yyyy and d-MM-yyyy, not the dd.mm.yyyy box.</summary>
Public NotInheritable Class PanchangFileParser
    Public Const DetailSource As String = "DETAIL_TXT"
    Public Const SunriseSource As String = "SUNRISE_TSV"

    Private Shared ReadOnly MonthHeader As New Regex("^(January|February|March|April|May|June|July|August|September|October|November|December)\s+(\d{1,2}),\s+(\d{4}):\s*$", RegexOptions.IgnoreCase Or RegexOptions.CultureInvariant)
    Private Shared ReadOnly TillItem As New Regex("^(.+?)\s+till\s+(\d{1,2}:\d{2})(\*)?$", RegexOptions.IgnoreCase Or RegexOptions.CultureInvariant)
    Private Shared ReadOnly WholeItem As New Regex("^(.+?)\s+\(whole day\)$", RegexOptions.IgnoreCase Or RegexOptions.CultureInvariant)
    Private Shared ReadOnly RangeItem As New Regex("^(\d{1,2}:\d{2})(\*)?\s*-\s*(\d{1,2}:\d{2})(\*)?$", RegexOptions.CultureInvariant)
    Private Shared ReadOnly ClockItem As New Regex("^(\d{1,2}):(\d{2})(\*)?$", RegexOptions.CultureInvariant)

    Private Sub New()
    End Sub

    ''' <summary>DETAIL_TXT, SUNRISE_TSV, or blank when the text is another import.</summary>
    Public Shared Function Detect(text As String) As String
        Dim lines = NonEmpty(text)
        If lines.Count = 0 Then Return ""
        Dim first = lines(0).Trim().Trim(ChrW(65279))
        If first.StartsWith("Gregorian Date", StringComparison.OrdinalIgnoreCase) AndAlso first.Contains(ChrW(9)) Then Return SunriseSource
        If MonthHeader.IsMatch(first) Then Return DetailSource
        Return ""
    End Function

    Public Shared Function Read(text As String) As ImportPreview
        Dim kind = Detect(text)
        Dim preview As New ImportPreview With {.Kind = kind}
        If kind = "" Then
            preview.Blocked = True
            preview.BlockReason = "The date lines are not Month d, yyyy or d-mm-yyyy."
            Return preview
        End If
        Dim days = If(kind = SunriseSource, ReadSunrise(text), ReadDetail(text))
        preview.ParsedDays = days
        Dim index = 0
        For Each rowDay In days
            index += 1
            Dim prefix = If(rowDay.Date = Date.MinValue, "", rowDay.Date.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture) & "  ")
            Dim line As New ImportLine With {
                .LineNumber = index,
                .Status = rowDay.Status,
                .Message = prefix & rowDay.Message,
                .CanImport = rowDay.CanImport
            }
            line.Cells("date") = rowDay.Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)
            line.Cells("source") = rowDay.Source
            preview.Lines.Add(line)
        Next
        Return preview
    End Function

    ''' <summary>1 or 2 minutes is an info note. More than 2 minutes is a warning. The caller keeps the winning time.</summary>
    Public Shared Function OverlapNote(winner As Date, other As Date) As String
        Dim minutes = Math.Abs((winner - other).TotalMinutes)
        If minutes = 0 Then Return ""
        If minutes <= 2 Then Return "Info"
        Return "Warning"
    End Function

    Private Shared Function ReadDetail(text As String) As List(Of ParsedPanchangDay)
        Dim lines = AllLines(text)
        Dim days As New List(Of ParsedPanchangDay)()
        Dim body As New List(Of String)()
        Dim header As Date
        Dim open = False
        For Each raw In lines
            Dim match = MonthHeader.Match(raw.Trim())
            If match.Success Then
                If open Then days.Add(ParseDetailBlock(header, body))
                header = New Date(Integer.Parse(match.Groups(3).Value, CultureInfo.InvariantCulture), MonthNumber(match.Groups(1).Value), Integer.Parse(match.Groups(2).Value, CultureInfo.InvariantCulture))
                body.Clear()
                open = True
            ElseIf open Then
                body.Add(raw)
            End If
        Next
        If open Then days.Add(ParseDetailBlock(header, body))
        ApplyWholeDays(days)
        DedupPeriods(days)
        Return days
    End Function

    Private Shared Function ParseDetailBlock(day As Date, body As List(Of String)) As ParsedPanchangDay
        Dim parsed As New ParsedPanchangDay With {.Date = day, .Source = DetailSource, .Message = "Detail"}
        Dim items = SplitItems(String.Join(" ", body))
        Dim periodKind = ""
        Dim seq = 0
        For Each item In items
            Dim text = item.Trim()
            If text = "" Then Continue For
            If TrySunMoon(parsed, day, text) Then Continue For
            Dim labeled = LabeledKind(text)
            If labeled <> "" Then
                periodKind = labeled
                text = text.Substring(text.IndexOf(":"c) + 1).Trim()
            End If
            Dim range = RangeItem.Match(text)
            If range.Success AndAlso periodKind <> "" Then
                seq += 1
                parsed.Periods.Add(MakeRange(day, periodKind, seq, range))
                Continue For
            End If
            periodKind = ""
            Dim whole = WholeItem.Match(text)
            If whole.Success Then
                AddNamed(parsed, day, whole.Groups(1).Value.Trim(), Nothing, True)
                Continue For
            End If
            Dim till = TillItem.Match(text)
            If till.Success Then
                Dim clock = ClockOf(till.Groups(2).Value, till.Groups(3).Value = "*")
                AddNamed(parsed, day, till.Groups(1).Value.Trim(), clock, False)
                Continue For
            End If
            Dim vaar = VaarOf(text.TrimEnd(","c))
            If vaar > 0 AndAlso parsed.Vaar = 0 Then
                parsed.Vaar = vaar
                Continue For
            End If
            FailName(parsed, text)
        Next
        CheckSun(parsed)
        Return parsed
    End Function

    Private Shared Function ReadSunrise(text As String) As List(Of ParsedPanchangDay)
        Dim lines = AllLines(text)
        Dim days As New List(Of ParsedPanchangDay)()
        If lines.Count = 0 Then Return days
        Dim header = lines(0).Split(ChrW(9))
        Dim columns As New Dictionary(Of String, Integer)(StringComparer.OrdinalIgnoreCase)
        Dim col = 0
        While col < header.Length
            columns(header(col).Trim()) = col
            col += 1
        End While
        Dim pending As New List(Of ParsedPanchangDay)()
        Dim rowIndex = 1
        While rowIndex < lines.Count
            Dim cells = lines(rowIndex).Split(ChrW(9))
            rowIndex += 1
            If cells.Length < 2 OrElse String.Join("", cells).Trim() = "" Then Continue While
            Dim parsed = ParseSunriseRow(columns, cells)
            pending.Add(parsed)
        End While
        ApplyVriddhi(pending, Function(day) day.Tithis)
        ApplyVriddhi(pending, Function(day) day.Nakshatras)
        FlagLengths(pending)
        DedupPeriods(pending)
        days.AddRange(pending)
        Return days
    End Function

    Private Shared Function ParseSunriseRow(columns As Dictionary(Of String, Integer), cells As String()) As ParsedPanchangDay
        Dim parsed As New ParsedPanchangDay With {.Source = SunriseSource}
        Dim dateText = Field(columns, cells, "Gregorian Date")
        Dim day As Date
        If Not TryFileDate(dateText, day) Then
            parsed.Status = "Error"
            parsed.CanImport = False
            parsed.Message = "Date '" & dateText & "' is not d-mm-yyyy."
            Return parsed
        End If
        parsed.Date = day
        parsed.Message = "Sunrise table"
        parsed.YearName = Field(columns, cells, "YearName")
        parsed.Ayana = Field(columns, cells, "Ayana")
        parsed.Ritu = Field(columns, cells, "Ritu")
        parsed.SaurMasa = Field(columns, cells, "SidSolarMonth")
        parsed.ChandraMasa = Field(columns, cells, "LunarMonth")
        parsed.Paksha = Field(columns, cells, "Paksha")
        parsed.Vaar = VaarOf(Field(columns, cells, "Day"))
        Dim sunrise = ClockOf(Field(columns, cells, "Sunrise"), False)
        Dim sunset = ClockOf(Field(columns, cells, "Sunset"), False)
        If sunrise Is Nothing OrElse sunset Is Nothing Then
            Fail(parsed, "Sunrise or sunset is missing.")
            Return parsed
        End If
        parsed.Sunrise = day.Add(sunrise.Value)
        parsed.Sunset = day.Add(sunset.Value)
        parsed.HasSun = True
        CheckSun(parsed)
        AddClockSpan(parsed, parsed.Tithis, "TITHI", Field(columns, cells, "Tithi"), parsed.Paksha, parsed.Sunrise, Field(columns, cells, "TithiEndTime"))
        AddClockSpan(parsed, parsed.Nakshatras, "NAKSHATRA", Field(columns, cells, "Nakshatra"), "", parsed.Sunrise, Field(columns, cells, "NakshatraEndTime"))
        AddClockSpan(parsed, parsed.Yogas, "YOGA", Field(columns, cells, "Yoga"), "", parsed.Sunrise, Field(columns, cells, "YogaEndTime"))
        AddClockSpan(parsed, parsed.Karanas, "KARANA", Field(columns, cells, "Karana"), "", parsed.Sunrise, Field(columns, cells, "KaranaEndTime"))
        AddSameDay(parsed, "RAHU", Field(columns, cells, "RahuKala"), 1)
        AddOffsetPeriod(parsed, "VARJYA", Field(columns, cells, "Varjya1Start"), Field(columns, cells, "Varjya1End"), 1)
        AddOffsetPeriod(parsed, "VARJYA", Field(columns, cells, "Varjya2Start"), Field(columns, cells, "Varjya2End"), 2)
        AddOffsetPeriod(parsed, "DURMUHURTA", Field(columns, cells, "DurMuhurta1Start"), Field(columns, cells, "DurMuhurta1End"), 1)
        AddOffsetPeriod(parsed, "DURMUHURTA", Field(columns, cells, "DurMuhurta2Start"), Field(columns, cells, "DurMuhurta2End"), 2)
        AddLagnas(parsed, columns, cells)
        AddPlanets(parsed, columns, cells)
        If parsed.Status = "OK" AndAlso parsed.Message = "Sunrise table" Then parsed.Message = "Sunrise table"
        Return parsed
    End Function

    Private Shared Sub AddClockSpan(parsed As ParsedPanchangDay, list As List(Of ParsedSpan), element As String, rawName As String, paksha As String, sunrise As Date, endText As String)
        If rawName = "" OrElse endText = "" Then Return
        Dim resolved = ResolveName(element, rawName, paksha)
        If resolved Is Nothing Then
            FailName(parsed, rawName)
            Return
        End If
        Dim clock = ClockOf(endText, False)
        If clock Is Nothing Then
            Fail(parsed, "Time '" & endText & "' is not h:mm.")
            Return
        End If
        list.Add(New ParsedSpan With {.Element = element, .Name = resolved.Item1, .Number = resolved.Item2, .End = AfterSunrise(sunrise, clock.Value)})
    End Sub

    Private Shared Sub AddNamed(parsed As ParsedPanchangDay, day As Date, rawName As String, clock As TimeSpan?, whole As Boolean)
        Dim element = ElementOf(rawName)
        Dim label = StripKind(rawName, element)
        Dim paksha = ""
        If element = "TITHI" Then paksha = PakshaOf(label)
        Dim resolved = ResolveName(element, label, paksha)
        If resolved Is Nothing Then
            FailName(parsed, rawName)
            Return
        End If
        Dim ending = day
        If whole Then
            ending = Date.MinValue
        ElseIf clock IsNot Nothing Then
            ending = day.Add(clock.Value)
        End If
        Dim span As New ParsedSpan With {.Element = element, .Name = resolved.Item1, .Number = resolved.Item2, .End = ending}
        If element = "TITHI" Then
            If paksha <> "" Then parsed.Paksha = paksha
            parsed.Tithis.Add(span)
        ElseIf element = "NAKSHATRA" Then
            parsed.Nakshatras.Add(span)
        ElseIf element = "YOGA" Then
            parsed.Yogas.Add(span)
        Else
            parsed.Karanas.Add(span)
        End If
    End Sub

    Private Shared Function TrySunMoon(parsed As ParsedPanchangDay, day As Date, text As String) As Boolean
        Dim lower = text.ToLowerInvariant()
        If lower.StartsWith("sunrise at", StringComparison.Ordinal) Then
            Dim clock = ClockOf(text.Substring(10).Trim(), False)
            If clock Is Nothing Then Return True
            parsed.Sunrise = day.Add(clock.Value)
            parsed.HasSun = True
            Return True
        End If
        If lower.StartsWith("sunset at", StringComparison.Ordinal) Then
            Dim clock = ClockOf(text.Substring(9).Trim(), False)
            If clock Is Nothing Then Return True
            parsed.Sunset = day.Add(clock.Value)
            Return True
        End If
        If lower.StartsWith("moonrise at", StringComparison.Ordinal) OrElse lower.StartsWith("moonset at", StringComparison.Ordinal) Then Return True
        If lower.StartsWith("moon in", StringComparison.Ordinal) Then
            Dim rest = text.Substring(7).Trim()
            Dim till = TillItem.Match("Moon " & rest)
            Dim whole = rest.EndsWith("(whole day)", StringComparison.OrdinalIgnoreCase)
            Dim rashiName = rest
            Dim ending = Date.MinValue
            If whole Then
                rashiName = rest.Replace("(whole day)", "").Trim()
            Else
                Dim mark = ClockItem.Match(rest.Substring(rest.LastIndexOf(" "c) + 1))
                If mark.Success Then
                    rashiName = rest.Substring(0, rest.LastIndexOf(" "c)).Replace("till", "").Trim()
                    Dim clock = ClockOf(mark.Groups(1).Value & ":" & mark.Groups(2).Value, mark.Groups(3).Value = "*")
                    If clock IsNot Nothing Then ending = day.Add(clock.Value)
                End If
            End If
            Dim resolved = ResolveName("RASHI", rashiName, "")
            If resolved Is Nothing OrElse Not resolved.Item2.HasValue Then
                FailName(parsed, text)
                Return True
            End If
            parsed.MoonRashi = resolved.Item2.Value
            parsed.MoonEnd = ending
            parsed.HasMoon = True
            Return True
        End If
        Return False
    End Function

    Private Shared Sub ApplyWholeDays(days As List(Of ParsedPanchangDay))
        Dim index = 0
        While index < days.Count
            Dim day = days(index)
            Dim nextRise = day.Sunrise.AddDays(1)
            If index + 1 < days.Count AndAlso days(index + 1).HasSun Then nextRise = days(index + 1).Sunrise
            FillOpen(day.Tithis, nextRise)
            FillOpen(day.Nakshatras, nextRise)
            FillOpen(day.Yogas, nextRise)
            FillOpen(day.Karanas, nextRise)
            If day.HasMoon AndAlso day.MoonEnd = Date.MinValue Then day.MoonEnd = nextRise
            index += 1
        End While
    End Sub

    Private Shared Sub FillOpen(list As List(Of ParsedSpan), ending As Date)
        For Each span In list
            If span.End = Date.MinValue Then span.End = ending
        Next
    End Sub

    Private Shared Sub ApplyVriddhi(days As List(Of ParsedPanchangDay), pick As Func(Of ParsedPanchangDay, List(Of ParsedSpan)))
        Dim index = 0
        While index < days.Count
            Dim list = pick(days(index))
            If list.Count = 0 Then
                index += 1
                Continue While
            End If
            Dim label = list(0).Name
            Dim last = index
            While last + 1 < days.Count
                Dim nextList = pick(days(last + 1))
                If nextList.Count = 0 OrElse Not String.Equals(nextList(0).Name, label, StringComparison.OrdinalIgnoreCase) Then Exit While
                last += 1
            End While
            Dim ending = pick(days(last))(0).End
            Dim cursor = index
            While cursor <= last
                pick(days(cursor))(0).End = ending
                cursor += 1
            End While
            index = last + 1
        End While
    End Sub

    Private Shared Sub FlagLengths(days As List(Of ParsedPanchangDay))
        FlagElement(days, Function(day) day.Tithis)
        FlagElement(days, Function(day) day.Nakshatras)
        FlagElement(days, Function(day) day.Yogas)
    End Sub

    Private Shared Sub FlagElement(days As List(Of ParsedPanchangDay), pick As Func(Of ParsedPanchangDay, List(Of ParsedSpan)))
        Dim previous As Date = Date.MinValue
        Dim previousName = ""
        For Each rowDay In days
            Dim list = pick(rowDay)
            If list.Count = 0 Then Continue For
            Dim span = list(0)
            If previousName <> "" AndAlso Not String.Equals(previousName, span.Name, StringComparison.OrdinalIgnoreCase) Then
                Dim hours = (span.End - previous).TotalHours
                If hours < 18 OrElse hours > 28 Then Note(rowDay, "Warning", span.Name & " length is " & hours.ToString("0.0", CultureInfo.InvariantCulture) & " hours.")
            End If
            previous = span.End
            previousName = span.Name
        Next
    End Sub

    Private Shared Sub DedupPeriods(days As List(Of ParsedPanchangDay))
        Dim seen As New HashSet(Of String)(StringComparer.Ordinal)
        For Each rowDay In days
            Dim kept As New List(Of ParsedPeriod)()
            For Each period In rowDay.Periods
                Dim key = period.Kind & "|" & period.FromAt.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture) & "|" & period.ToAt.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture)
                If seen.Add(key) Then
                    kept.Add(period)
                Else
                    Note(rowDay, "Info", period.Kind & " already stored.")
                End If
            Next
            rowDay.Periods = kept
        Next
    End Sub

    Private Shared Sub AddSameDay(parsed As ParsedPanchangDay, kind As String, text As String, seq As Integer)
        If text = "" Then Return
        Dim range = RangeItem.Match(text.Trim())
        If Not range.Success Then Return
        Dim fromClock = ClockOf(range.Groups(1).Value, False)
        Dim toClock = ClockOf(range.Groups(3).Value, False)
        If fromClock Is Nothing OrElse toClock Is Nothing Then Return
        parsed.Periods.Add(New ParsedPeriod With {
            .Kind = kind,
            .Seq = seq,
            .FromAt = parsed.Date.Add(fromClock.Value),
            .ToAt = parsed.Date.Add(toClock.Value)
        })
    End Sub

    Private Shared Sub AddOffsetPeriod(parsed As ParsedPanchangDay, kind As String, startText As String, endText As String, seq As Integer)
        If startText = "" OrElse endText = "" Then Return
        Dim startClock = ClockOf(startText, False)
        Dim endClock = ClockOf(endText, False)
        If startClock Is Nothing OrElse endClock Is Nothing OrElse Not parsed.HasSun Then Return
        Dim fromAt = AtOrAfter(parsed.Sunrise, startClock.Value)
        Dim gap = endClock.Value - startClock.Value
        If gap < TimeSpan.Zero Then gap = gap.Add(TimeSpan.FromDays(1))
        parsed.Periods.Add(New ParsedPeriod With {.Kind = kind, .Seq = seq, .FromAt = fromAt, .ToAt = fromAt.Add(gap)})
    End Sub

    Private Shared Sub AddLagnas(parsed As ParsedPanchangDay, columns As Dictionary(Of String, Integer), cells As String())
        Dim previous As Date = Date.MinValue
        Dim seq = 1
        While seq <= 12
            Dim rashiName = Field(columns, cells, "R" & seq.ToString(CultureInfo.InvariantCulture))
            Dim endText = Field(columns, cells, "L" & seq.ToString(CultureInfo.InvariantCulture))
            seq += 1
            If rashiName = "" OrElse endText = "" Then Continue While
            Dim clock = ClockOf(endText, False)
            If clock Is Nothing Then Continue While
            Dim ending = parsed.Date.Add(clock.Value)
            If previous <> Date.MinValue AndAlso ending <= previous Then ending = ending.AddDays(1)
            previous = ending
        End While
    End Sub

    Private Shared Sub AddPlanets(parsed As ParsedPanchangDay, columns As Dictionary(Of String, Integer), cells As String())
        Dim headers = New String() {"1_Mesham", "2_Vrushabham", "3_Mithunam", "4_Karkatakam", "5_Simham", "6_Kanya", "7_Tula", "8_Vruschikam", "9_Dhanur", "10_Makaram", "11_Kumbham", "12_Meenam"}
        Dim rashi = 1
        While rashi <= headers.Length
            Dim text = Field(columns, cells, headers(rashi - 1))
            If text <> "" Then
                For Each part In text.Split(","c)
                    Dim planet = part.Trim()
                    If planet <> "" Then parsed.Planets.Add(New ParsedPlanet With {.Planet = planet, .RashiNo = rashi})
                Next
            End If
            rashi += 1
        End While
    End Sub

    Private Shared Function MakeRange(day As Date, kind As String, seq As Integer, range As Match) As ParsedPeriod
        Dim fromClock = ClockOf(range.Groups(1).Value, range.Groups(2).Value = "*")
        Dim toClock = ClockOf(range.Groups(3).Value, range.Groups(4).Value = "*")
        Dim fromAt = day
        Dim toAt = day
        If fromClock IsNot Nothing Then fromAt = day.Add(fromClock.Value)
        If toClock IsNot Nothing Then toAt = day.Add(toClock.Value)
        If range.Groups(2).Value <> "*" AndAlso range.Groups(4).Value <> "*" AndAlso toAt <= fromAt Then toAt = toAt.AddDays(1)
        If range.Groups(2).Value = "*" AndAlso range.Groups(4).Value = "" AndAlso toAt <= fromAt Then toAt = toAt.AddDays(1)
        Return New ParsedPeriod With {.Kind = kind, .Seq = seq, .FromAt = fromAt, .ToAt = toAt}
    End Function

    Private Shared Function AfterSunrise(sunrise As Date, clock As TimeSpan) As Date
        Dim candidate = sunrise.Date.Add(clock)
        If candidate <= sunrise Then candidate = candidate.AddDays(1)
        Return candidate
    End Function

    Private Shared Function AtOrAfter(sunrise As Date, clock As TimeSpan) As Date
        Dim candidate = sunrise.Date.Add(clock)
        If candidate < sunrise Then candidate = candidate.AddDays(1)
        Return candidate
    End Function

    Private Shared Function ClockOf(text As String, nextDay As Boolean) As TimeSpan?
        Dim match = ClockItem.Match(If(text, "").Trim())
        If Not match.Success Then Return Nothing
        Dim clock = New TimeSpan(Integer.Parse(match.Groups(1).Value, CultureInfo.InvariantCulture), Integer.Parse(match.Groups(2).Value, CultureInfo.InvariantCulture), 0)
        If nextDay OrElse match.Groups(3).Value = "*" Then clock = clock.Add(TimeSpan.FromDays(1))
        Return clock
    End Function

    Public Shared Function TryFileDate(text As String, ByRef day As Date) As Boolean
        day = Date.MinValue
        Dim value = If(text, "").Trim().TrimEnd(":"c).Trim()
        Dim formats = New String() {"d-MM-yyyy", "dd-MM-yyyy", "d-M-yyyy", "MMMM d, yyyy", "MMM d, yyyy"}
        Dim parsed As Date
        For Each pattern In formats
            If Date.TryParseExact(value, pattern, CultureInfo.GetCultureInfo("en-US"), DateTimeStyles.None, parsed) Then
                day = parsed.Date
                Return True
            End If
        Next
        Return False
    End Function

    Private Shared Function ElementOf(rawName As String) As String
        Dim lower = rawName.ToLowerInvariant()
        If lower.Contains(" yoga") OrElse lower.EndsWith("yoga", StringComparison.Ordinal) Then Return "YOGA"
        If lower.Contains(" karana") OrElse lower.EndsWith("karana", StringComparison.Ordinal) Then Return "KARANA"
        Dim label = StripKind(rawName, "TITHI")
        If ResolveName("TITHI", label, PakshaOf(label)) IsNot Nothing Then Return "TITHI"
        Return "NAKSHATRA"
    End Function

    Private Shared Function StripKind(rawName As String, element As String) As String
        Dim text = rawName.Trim()
        If element = "YOGA" AndAlso text.EndsWith(" yoga", StringComparison.OrdinalIgnoreCase) Then text = text.Substring(0, text.Length - 5).Trim()
        If element = "KARANA" AndAlso text.EndsWith(" karana", StringComparison.OrdinalIgnoreCase) Then text = text.Substring(0, text.Length - 7).Trim()
        Return text
    End Function

    Private Shared Function PakshaOf(label As String) As String
        Dim lower = label.ToLowerInvariant()
        If lower.StartsWith("krishna", StringComparison.Ordinal) OrElse lower.StartsWith("krishna ", StringComparison.Ordinal) Then Return "Krishna"
        If lower.StartsWith("sukla", StringComparison.Ordinal) OrElse lower.StartsWith("shukla", StringComparison.Ordinal) Then Return "Shukla"
        Return ""
    End Function

    Private Shared Function ResolveName(element As String, rawName As String, paksha As String) As Tuple(Of String, Integer?)
        Dim key = rawName.Trim().ToLowerInvariant()
        If key.StartsWith("krishna ", StringComparison.Ordinal) Then key = key.Substring(8).Trim()
        If key.StartsWith("sukla ", StringComparison.Ordinal) OrElse key.StartsWith("shukla ", StringComparison.Ordinal) Then key = key.Substring(key.IndexOf(" "c) + 1).Trim()
        If element = "TITHI" Then
            If key = "pournimasya" OrElse key = "pournima" OrElse key = "purnima" Then Return Tuple.Create("Pournima", CType(15, Integer?))
            If key = "amavasya" Then Return Tuple.Create("Amavasya", CType(30, Integer?))
            Dim number As Integer
            If Not TithiNo.TryGetValue(key, number) Then Return Nothing
            If String.Equals(paksha, "Krishna", StringComparison.OrdinalIgnoreCase) Then number += 15
            Return Tuple.Create(TithiName(number), CType(number, Integer?))
        End If
        If element = "NAKSHATRA" Then
            Dim number As Integer
            If Not NakshatraNo.TryGetValue(key, number) Then Return Nothing
            Return Tuple.Create(NakshatraName(number), CType(number, Integer?))
        End If
        If element = "YOGA" Then
            Dim number As Integer
            If Not YogaNo.TryGetValue(key, number) Then Return Nothing
            Return Tuple.Create(key, CType(number, Integer?))
        End If
        If element = "KARANA" Then
            If Not KaranaNames.Contains(key) Then Return Nothing
            Return Tuple.Create(key, CType(Nothing, Integer?))
        End If
        If element = "RASHI" Then
            Dim number As Integer
            If Not RashiNo.TryGetValue(key, number) Then Return Nothing
            Return Tuple.Create(key, CType(number, Integer?))
        End If
        Return Nothing
    End Function

    Private Shared Function TithiName(number As Integer) As String
        Dim names = New String() {"", "Pratipat", "Dwitiya", "Tritiya", "Chaturthi", "Panchami", "Shashthi", "Saptami", "Ashtami", "Navami", "Dashami", "Ekadasi", "Dwadasi", "Trayodasi", "Chaturdasi", "Pournima"}
        If number >= 16 AndAlso number <= 29 Then Return names(number - 15)
        If number = 30 Then Return "Amavasya"
        If number >= 1 AndAlso number <= 15 Then Return names(number)
        Return number.ToString(CultureInfo.InvariantCulture)
    End Function

    Private Shared Function NakshatraName(number As Integer) As String
        Dim names = New String() {"", "Ashwini", "Bharani", "Krittika", "Rohini", "Mrigashira", "Ardra", "Punarvasu", "Pushya", "Ashlesha", "Magha", "Purva Phalguni", "Uttara Phalguni", "Hasta", "Chitra", "Swati", "Vishakha", "Anuradha", "Jyeshtha", "Moola", "Purva Ashadha", "Uttara Ashadha", "Shravana", "Dhanishta", "Shatabhisha", "Purva Bhadrapada", "Uttara Bhadrapada", "Revati"}
        If number >= 1 AndAlso number <= 27 Then Return names(number)
        Return ""
    End Function

    Private Shared Function LabeledKind(text As String) As String
        Dim lower = text.ToLowerInvariant()
        If lower.StartsWith("rahuk", StringComparison.Ordinal) Then Return "RAHU"
        If lower.StartsWith("gulikak", StringComparison.Ordinal) Then Return "GULIKA"
        If lower.StartsWith("yamag", StringComparison.Ordinal) Then Return "YAMAGANDA"
        If lower.StartsWith("varjya", StringComparison.Ordinal) Then Return "VARJYA"
        If lower.StartsWith("durmuhurta", StringComparison.Ordinal) Then Return "DURMUHURTA"
        Return ""
    End Function

    Private Shared Function VaarOf(text As String) As Integer
        Dim key = If(text, "").Trim().ToLowerInvariant()
        If key.StartsWith("sun", StringComparison.Ordinal) Then Return 1
        If key.StartsWith("mon", StringComparison.Ordinal) Then Return 2
        If key.StartsWith("tue", StringComparison.Ordinal) Then Return 3
        If key.StartsWith("wed", StringComparison.Ordinal) Then Return 4
        If key.StartsWith("thu", StringComparison.Ordinal) Then Return 5
        If key.StartsWith("fri", StringComparison.Ordinal) Then Return 6
        If key.StartsWith("sat", StringComparison.Ordinal) Then Return 7
        Return 0
    End Function

    Private Shared Function MonthNumber(name As String) As Integer
        Return Date.ParseExact(name & " 1, 2000", "MMMM d, yyyy", CultureInfo.GetCultureInfo("en-US")).Month
    End Function

    Private Shared Sub CheckSun(parsed As ParsedPanchangDay)
        If Not parsed.HasSun Then Return
        If parsed.Sunset <> Date.MinValue AndAlso parsed.Sunset <= parsed.Sunrise Then Fail(parsed, "Sunrise is not before sunset.")
    End Sub

    Private Shared Sub FailName(parsed As ParsedPanchangDay, text As String)
        Fail(parsed, "Unknown name '" & text & "'. Add alias.")
    End Sub

    Private Shared Sub Fail(parsed As ParsedPanchangDay, message As String)
        parsed.Status = "Error"
        parsed.CanImport = False
        parsed.Message = message
    End Sub

    Private Shared Sub Note(parsed As ParsedPanchangDay, status As String, message As String)
        If parsed.Status = "Error" Then Return
        If parsed.Status <> "Warning" Then parsed.Status = status
        If parsed.Message = "Detail" OrElse parsed.Message = "Sunrise table" Then
            parsed.Message = message
        Else
            parsed.Message &= " " & message
        End If
    End Sub

    Private Shared Function Field(columns As Dictionary(Of String, Integer), cells As String(), column As String) As String
        Dim index As Integer
        If Not columns.TryGetValue(column, index) Then Return ""
        If index < 0 OrElse index >= cells.Length Then Return ""
        Return cells(index).Trim()
    End Function

    Private Shared Function SplitItems(text As String) As String()
        Return text.Split(","c)
    End Function

    Private Shared Function AllLines(text As String) As List(Of String)
        Dim list As New List(Of String)()
        If text Is Nothing Then Return list
        For Each raw In text.Replace(vbCrLf, vbLf).Replace(ChrW(13), ChrW(10)).Split(ChrW(10))
            list.Add(raw)
        Next
        Return list
    End Function

    Private Shared Function NonEmpty(text As String) As List(Of String)
        Dim list As New List(Of String)()
        For Each raw In AllLines(text)
            If raw.Trim() <> "" Then list.Add(raw.Trim())
        Next
        Return list
    End Function

    Private Shared ReadOnly TithiNo As New Dictionary(Of String, Integer)(StringComparer.OrdinalIgnoreCase) From {
        {"pratipat", 1}, {"dwitiya", 2}, {"tritiya", 3}, {"chaturthi", 4}, {"panchami", 5},
        {"shashthi", 6}, {"shashti", 6}, {"sapthami", 7}, {"saptami", 7}, {"ashtami", 8},
        {"navami", 9}, {"dasami", 10}, {"dashami", 10}, {"ekadasi", 11}, {"dwadasi", 12},
        {"trayodasi", 13}, {"chaturdasi", 14}
    }

    Private Shared ReadOnly NakshatraNo As New Dictionary(Of String, Integer)(StringComparer.OrdinalIgnoreCase) From {
        {"aswi", 1}, {"aswini", 1}, {"ashwini", 1}, {"bhar", 2}, {"bharani", 2},
        {"krit", 3}, {"krittika", 3}, {"rohi", 4}, {"rohini", 4}, {"mrig", 5}, {"mrigasira", 5}, {"mrigashira", 5},
        {"ardr", 6}, {"aardra", 6}, {"ardra", 6}, {"puna", 7}, {"punarvasu", 7}, {"push", 8}, {"pushya", 8}, {"pushyami", 8},
        {"asre", 9}, {"aasresha", 9}, {"ashlesha", 9}, {"magh", 10}, {"magha", 10},
        {"ppha", 11}, {"poorva phalguni", 11}, {"purva phalguni", 11}, {"upha", 12}, {"uttara phalguni", 12},
        {"hast", 13}, {"hastha", 13}, {"hasta", 13}, {"chit", 14}, {"chitra", 14}, {"swat", 15}, {"swaati", 15}, {"swati", 15},
        {"visa", 16}, {"visakha", 16}, {"vishakha", 16}, {"anu", 17}, {"anuradha", 17}, {"jye", 18}, {"jyeshtha", 18},
        {"mool", 19}, {"moola", 19}, {"psha", 20}, {"usha", 21}, {"srav", 22}, {"sravanam", 22}, {"shravana", 22},
        {"dhan", 23}, {"dhanishta", 23}, {"sata", 24}, {"shatabhisha", 24}, {"pbha", 25}, {"ubha", 26}, {"uttarabhadra", 26}, {"uttara bhadrapada", 26},
        {"reva", 27}, {"revati", 27}
    }

    Private Shared ReadOnly YogaNo As New Dictionary(Of String, Integer)(StringComparer.OrdinalIgnoreCase) From {
        {"vishkambha", 1}, {"priti", 2}, {"ayushman", 3}, {"saubhagya", 4}, {"sobhana", 5}, {"shobhana", 5},
        {"atiganda", 6}, {"sukarman", 7}, {"sukarma", 7}, {"dhriti", 8}, {"soola", 9}, {"shoola", 9},
        {"ganda", 10}, {"vriddhi", 11}, {"dhruva", 12}, {"vyaghata", 13}, {"harshana", 14}, {"vajra", 15},
        {"siddhi", 16}, {"vyatipata", 17}, {"variyan", 18}, {"parigha", 19}, {"siva", 20}, {"shiva", 20},
        {"siddha", 21}, {"sadhya", 22}, {"shubha", 23}, {"shukla", 24}, {"brahma", 25}, {"indra", 26}, {"vaidhriti", 27}
    }

    Private Shared ReadOnly KaranaNames As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase) From {
        "bava", "balava", "kaulava", "taitula", "garija", "vanija", "vishti", "sakuna", "chatushpada", "naga", "kimstughna"
    }

    Private Shared ReadOnly RashiNo As New Dictionary(Of String, Integer)(StringComparer.OrdinalIgnoreCase) From {
        {"mesh", 1}, {"mesham", 1}, {"aries", 1}, {"vrish", 2}, {"vrushabham", 2}, {"taurus", 2},
        {"mith", 3}, {"mithun", 3}, {"mithunam", 3}, {"gemini", 3}, {"kark", 4}, {"karka", 4}, {"karkatakam", 4}, {"cancer", 4},
        {"simh", 5}, {"simham", 5}, {"leo", 5}, {"kanya", 6}, {"virgo", 6}, {"tula", 7}, {"libra", 7},
        {"vrisch", 8}, {"vruschikam", 8}, {"scorpio", 8}, {"dhanu", 9}, {"dhanur", 9}, {"sagittarius", 9},
        {"makar", 10}, {"makaram", 10}, {"capricorn", 10}, {"kumbh", 11}, {"kumbham", 11}, {"aquarius", 11},
        {"meen", 12}, {"meenam", 12}, {"pisces", 12}
    }
End Class
