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
