Imports System
Imports System.Collections.Generic

''' <summary>One panchang day for the dashboard. Values come from panchang_daily or from FnPanchang.</summary>
Public Class PanchangSnapshot
    Public Property [Error] As String = ""
    Public Property FromTable As Boolean
    Public Property [Date] As Date
    Public Property PlaceLine As String = ""
    Public Property PlaceKey As String = ""
    Public Property Vaar As Integer
    Public Property Tithi As String = ""
    Public Property TithiEnd As String = ""
    Public Property Nakshatra As String = ""
    Public Property NakshatraEnd As String = ""
    Public Property Yoga As String = ""
    Public Property YogaEnd As String = ""
    Public Property Karan As String = ""
    Public Property KaranEnd As String = ""
    Public Property Paksha As String = ""
    Public Property Rashi As String = ""
    Public Property Sunrise As String = ""
    Public Property Sunset As String = ""
    Public Property SunriseValue As Double
    Public Property SunsetValue As Double
    Public Property Abhijit As String = ""
    Public Property RahuKaal As String = ""
    Public Property Dinman As String = ""
    Public Property Ishatkal As String = ""
    Public Property Samvat As String = ""
    Public Property Saka As String = ""
    Public Property Ayan As String = ""
    Public Property Gola As String = ""
    Public Property Ritu As String = ""
    Public Property SaurMaas As String = ""
    Public Property ChandraMasa As String = ""
    Public Property Source As String = ""
    Public Property Parts As New List(Of PanchangPart)()
    Public Property TithiSpan As New PanchangSpan()
    Public Property NakshatraSpan As New PanchangSpan()
    Public Property YogaSpan As New PanchangSpan()
    Public Property Karanas As New List(Of PanchangSpan)()
    Public Property TithiStart As String = ""
    Public Property NakshatraStart As String = ""
    Public Property YogaStart As String = ""
    Public Property NakshatraPada As Integer
    Public Property NakshatraLord As String = ""
    Public Property VaarLord As String = ""
    Public Property SunSign As String = ""
    ''' <summary>Rashi number 1..12 of the Moon at sunrise. 0 when not calculated.</summary>
    Public Property MoonSignNo As Integer
    ''' <summary>Rashi number 1..12 of the Sun at sunrise. 0 when not calculated.</summary>
    Public Property SunSignNo As Integer
    Public Property Moonrise As String = ""
    Public Property Moonset As String = ""
    Public Property MoonriseAt As Date?
    Public Property MoonsetAt As Date?
    Public Property RahuKaalExact As String = ""
    Public Property Gulika As String = ""
    Public Property Yamaganda As String = ""
    Public Property RahuKaalSpan As New PanchangSpan()
    Public Property GulikaSpan As New PanchangSpan()
    Public Property YamagandaSpan As New PanchangSpan()
    Public Property AbhijitSpan As New PanchangSpan()

    ''' <summary>True when the start/end times were calculated for this day.</summary>
    Public ReadOnly Property HasTimes As Boolean
        Get
            Return TithiSpan IsNot Nothing AndAlso TithiSpan.Start.HasValue
        End Get
    End Property

    ''' <summary>Copies the calculated start/end, moon and kaal values from another snapshot of the same day.</summary>
    Public Sub CopyTimesFrom(other As PanchangSnapshot)
        If other Is Nothing OrElse Not other.HasTimes Then Return
        TithiSpan = other.TithiSpan
        NakshatraSpan = other.NakshatraSpan
        YogaSpan = other.YogaSpan
        Karanas = other.Karanas
        TithiStart = other.TithiStart
        NakshatraStart = other.NakshatraStart
        YogaStart = other.YogaStart
        NakshatraPada = other.NakshatraPada
        NakshatraLord = other.NakshatraLord
        VaarLord = other.VaarLord
        SunSign = other.SunSign
        MoonSignNo = other.MoonSignNo
        SunSignNo = other.SunSignNo
        Moonrise = other.Moonrise
        Moonset = other.Moonset
        MoonriseAt = other.MoonriseAt
        MoonsetAt = other.MoonsetAt
        RahuKaalExact = other.RahuKaalExact
        Gulika = other.Gulika
        Yamaganda = other.Yamaganda
        RahuKaalSpan = other.RahuKaalSpan
        GulikaSpan = other.GulikaSpan
        YamagandaSpan = other.YamagandaSpan
        AbhijitSpan = other.AbhijitSpan
    End Sub
End Class

''' <summary>A named period with local start and end. Empty times mean "not calculated".</summary>
Public Class PanchangSpan
    Public Property Name As String = ""
    Public Property Start As Date?
    Public Property [End] As Date?

    ''' <summary>True when the moment falls inside the period.</summary>
    Public Function Contains(moment As Date) As Boolean
        Return Start.HasValue AndAlso [End].HasValue AndAlso moment >= Start.Value AndAlso moment < [End].Value
    End Function

    ''' <summary>"dd.mm, hh:mm" of the start, or empty.</summary>
    Public ReadOnly Property StartText As String
        Get
            Return PanchangClock.Stamp(Start)
        End Get
    End Property

    ''' <summary>"dd.mm, hh:mm" of the end, or empty.</summary>
    Public ReadOnly Property EndText As String
        Get
            Return PanchangClock.Stamp([End])
        End Get
    End Property

    ''' <summary>"hh:mm to hh:mm", or empty.</summary>
    Public ReadOnly Property ClockText As String
        Get
            If Not Start.HasValue OrElse Not [End].HasValue Then Return ""
            Return PanchangClock.Time(Start) & " to " & PanchangClock.Time([End])
        End Get
    End Property
End Class

''' <summary>Display formats for panchang times.</summary>
Public NotInheritable Class PanchangClock
    Private Sub New()
    End Sub

    ''' <summary>"dd.mm, hh:mm" (24-hour), or empty.</summary>
    Public Shared Function Stamp(value As Date?) As String
        If Not value.HasValue Then Return ""
        Return value.Value.ToString("dd.MM, HH:mm", Globalization.CultureInfo.InvariantCulture)
    End Function

    ''' <summary>"hh:mm" (24-hour), or empty.</summary>
    Public Shared Function Time(value As Date?) As String
        If Not value.HasValue Then Return ""
        Return value.Value.ToString("HH:mm", Globalization.CultureInfo.InvariantCulture)
    End Function
End Class

''' <summary>One Chatur-Ghatika day part.</summary>
Public Class PanchangPart
    Public Property Name As String = ""
    Public Property Clock As String = ""
    Public Property Effect As String = ""
End Class

''' <summary>One imported special muhurat row.</summary>
Public Class SpecialMuhurat
    Public Property TypeCode As String = ""
    Public Property [Date] As Date
    Public Property FromTime As TimeSpan?
    Public Property ToTime As TimeSpan?
    Public Property Mode As String = ""
    Public Property Remark As String = ""
End Class

''' <summary>One dosha period.</summary>
Public Class DoshaSpan
    Public Property Code As String = ""
    Public Property Note As String = ""
    Public Property FromDate As Date
    Public Property ToDate As Date
End Class

''' <summary>One finder result row.</summary>
Public Class MuhuratHit
    Public Property [Date] As Date
    Public Property Vaar As String = ""
    Public Property Time As String = ""
    Public Property Source As String = ""
    Public Property Dosha As String = ""
    Public Property Details As String = ""
End Class

''' <summary>Finder type and how many days it searches.</summary>
Public Class MuhuratKind
    Public Property Code As String = ""
    Public Property Title As String = ""
    Public Property Days As Integer
    Public Property UsesSpecial As Boolean

    Public Shared Function All() As IReadOnlyList(Of MuhuratKind)
        Return New MuhuratKind() {
            Make("PUSYA", "Pusya", 30, False),
            Make("ABHIJIT", "Abhijit", 1, False),
            Make("CHATUR", "Chatur-Ghatika", 1, False),
            Make("ALL_PURPOSE", "All Purpose", 30, False),
            Make("VIVAH", "Marriage", 30, False),
            Make("RAHU", "Rahu Kaal", 365, False),
            Make("GRIH_ARAMBH", "Grih Arambh", 30, True),
            Make("NEW_PARVESH", "New Griha Parvesh", 30, True),
            Make("OLD_PARVESH", "Old Griha Parvesh", 30, True),
            Make("SHOP", "Shop", 30, True)
        }
    End Function

    Private Shared Function Make(code As String, title As String, days As Integer, special As Boolean) As MuhuratKind
        Return New MuhuratKind With {.Code = code, .Title = title, .Days = days, .UsesSpecial = special}
    End Function
End Class

''' <summary>Calculations injected from the astronomy project. The view does not call them itself.</summary>
Public Class PanchangMath
    Public Property Day As Func(Of Date, String, PanchangSnapshot)
    Public Property HinduVaar As Func(Of Date, String, Integer)
    Public Property Rule As Func(Of String, Date, String, Boolean, String, Boolean, String)
    Public Property Lagna As Func(Of Date, String, Integer, String)
    Public Property Pooja As Func(Of Date, String, Integer, Integer, String)
End Class

''' <summary>One import preview line.</summary>
Public Class ImportLine
    Public Property LineNumber As Integer
    Public Property Status As String = ""
    Public Property Message As String = ""
    Public Property CanImport As Boolean
    Public Property Cells As New Dictionary(Of String, String)(StringComparer.OrdinalIgnoreCase)
End Class

''' <summary>Preview of one file.</summary>
Public Class ImportPreview
    Public Property Kind As String = ""
    Public Property Blocked As Boolean
    Public Property BlockReason As String = ""
    Public Property Lines As New List(Of ImportLine)()
    Public Property ParsedDays As List(Of ParsedPanchangDay)

    Public Function Importable() As Integer
        Dim count = 0
        For Each line In Lines
            If line.CanImport Then count += 1
        Next
        Return count
    End Function
End Class

''' <summary>One import history row.</summary>
Public Class ImportBatchRow
    Public Property Id As Long
    Public Property FileName As String = ""
    Public Property FileType As String = ""
    Public Property RowsOk As Integer
    Public Property RowsError As Integer
    Public Property Status As String = ""
    Public Property CreatedAt As Date
End Class

''' <summary>Marriage date row.</summary>
Public Class VivahDateRow
    Public Property [Date] As Date
    Public Property RashiNo As Integer
    Public Property Side As String = ""
End Class

''' <summary>Rows printed through the Text Ganit preview.</summary>
Public Class MuhuratReportModel
    Public Property Title As String = ""
    Public Property Place As String = ""
    Public Property Rows As New List(Of String())()

    ''' <summary>Plain report. The Text Ganit preview prints this text.</summary>
    Public Function ReportText() As String
        Dim lines As New List(Of String)()
        lines.Add("NIRMALA ASTROLOGY, 58-A/3, SIDHU COL, BHADSON RD, PTA, Ph:2361787, 9855110123")
        lines.Add(If(Title, ""))
        lines.Add(If(Place, ""))
        lines.Add("")
        If Rows.Count = 0 Then
            lines.Add("No rows.")
        Else
            Dim row As String()
            For Each row In Rows
                Dim cells = ""
                Dim index = 0
                While index < row.Length
                    If index > 0 Then cells &= "    "
                    cells &= If(row(index), "")
                    index += 1
                End While
                lines.Add(cells)
            Next
        End If
        lines.Add("")
        lines.Add("Selected muhuratas to be corrected by ±5 minutes by the astrologer.")
        Return String.Join(vbLf, lines)
    End Function
End Class

''' <summary>Marriage lagna row.</summary>
Public Class VivahLagnaRow
    Public Property [Date] As Date
    Public Property SlotNo As Integer
    Public Property LagnaNo As Integer
    Public Property Remark As String = ""
End Class
