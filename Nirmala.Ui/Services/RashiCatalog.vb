Imports System.Collections.Generic

''' <summary>One rashi (sidereal sign) for the Home zodiac strip.</summary>
Public NotInheritable Class RashiInfo
    Public Property Number As Integer
    Public Property Name As String = ""
    Public Property Devanagari As String = ""
    Public Property English As String = ""
    Public Property Element As String = ""
    Public Property Lord As String = ""
    ''' <summary>Approximate sidereal Sun dates.</summary>
    Public Property SunDates As String = ""
End Class

''' <summary>The 12 rashis and the one-line "today" note from Chandra gochar.</summary>
Public NotInheritable Class RashiCatalog
    Private Sub New()
    End Sub

    Private Shared ReadOnly Items As RashiInfo() = {
        Make(1, "Mesha", "मेष", "Aries", "Fire", "Mars", "14 Apr - 14 May"),
        Make(2, "Vrishabha", "वृषभ", "Taurus", "Earth", "Venus", "15 May - 14 Jun"),
        Make(3, "Mithuna", "मिथुन", "Gemini", "Air", "Mercury", "15 Jun - 16 Jul"),
        Make(4, "Karka", "कर्क", "Cancer", "Water", "Moon", "17 Jul - 16 Aug"),
        Make(5, "Simha", "सिंह", "Leo", "Fire", "Sun", "17 Aug - 16 Sep"),
        Make(6, "Kanya", "कन्या", "Virgo", "Earth", "Mercury", "17 Sep - 16 Oct"),
        Make(7, "Tula", "तुला", "Libra", "Air", "Venus", "17 Oct - 15 Nov"),
        Make(8, "Vrischika", "वृश्चिक", "Scorpio", "Water", "Mars", "16 Nov - 15 Dec"),
        Make(9, "Dhanu", "धनु", "Sagittarius", "Fire", "Jupiter", "16 Dec - 13 Jan"),
        Make(10, "Makara", "मकर", "Capricorn", "Earth", "Saturn", "14 Jan - 12 Feb"),
        Make(11, "Kumbha", "कुम्भ", "Aquarius", "Air", "Saturn", "13 Feb - 13 Mar"),
        Make(12, "Meena", "मीन", "Pisces", "Water", "Jupiter", "14 Mar - 13 Apr")
    }

    ''' <summary>All 12 rashis, Mesha first.</summary>
    Public Shared Function All() As IReadOnlyList(Of RashiInfo)
        Return Items
    End Function

    ''' <summary>House of today's Moon counted from this rashi (1..12). 0 when the Moon sign is unknown.</summary>
    Public Shared Function MoonHouse(rashi As Integer, moonSign As Integer) As Integer
        If rashi < 1 OrElse rashi > 12 OrElse moonSign < 1 OrElse moonSign > 12 Then Return 0
        Return ((moonSign - rashi + 12) Mod 12) + 1
    End Function

    ''' <summary>Chandra gochar: Moon in the 1st, 3rd, 6th, 7th, 10th or 11th house is favourable.</summary>
    Public Shared Function IsFavourable(house As Integer) As Boolean
        Return house = 1 OrElse house = 3 OrElse house = 6 OrElse house = 7 OrElse house = 10 OrElse house = 11
    End Function

    ''' <summary>Short note that fits the card. Empty when the Moon sign is unknown.</summary>
    Public Shared Function TodayNote(rashi As Integer, moonSign As Integer) As String
        Dim house = MoonHouse(rashi, moonSign)
        If house = 0 Then Return ""
        Dim where = "Moon " & Ordinal(house)
        If house = 8 Then Return where & ": Chandrashtama"
        If IsFavourable(house) Then Return where & ": favourable"
        Return where & ": go steady"
    End Function

    ''' <summary>Full sentence for the tooltip. Empty when the Moon sign is unknown.</summary>
    Public Shared Function TodayDetail(rashi As Integer, moonSign As Integer) As String
        Dim house = MoonHouse(rashi, moonSign)
        If house = 0 Then Return ""
        Dim where = "Moon in the " & Ordinal(house) & " house from this rashi"
        If house = 8 Then Return where & ": Chandrashtama, avoid new starts"
        If IsFavourable(house) Then Return where & ": favourable day"
        Return where & ": go steady"
    End Function

    Private Shared Function Ordinal(value As Integer) As String
        Select Case value
            Case 1 : Return "1st"
            Case 2 : Return "2nd"
            Case 3 : Return "3rd"
            Case Else : Return value.ToString() & "th"
        End Select
    End Function

    Private Shared Function Make(number As Integer, name As String, devanagari As String, english As String, element As String, lord As String, dates As String) As RashiInfo
        Return New RashiInfo With {.Number = number, .Name = name, .Devanagari = devanagari, .English = english, .Element = element, .Lord = lord, .SunDates = dates}
    End Function
End Class
