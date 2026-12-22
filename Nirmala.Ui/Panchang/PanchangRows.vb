Imports System
Imports System.Collections.Generic
Imports System.Drawing

''' <summary>Table rows shared by Home and the Panchang page: limbs with start/end, Sun and Moon, kaal periods.</summary>
Public NotInheritable Class PanchangRows
    Public Shared ReadOnly LimbColumns As String() = {"Element", "Name", "Starts", "Ends"}
    Public Shared ReadOnly KaalColumns As String() = {"Period", "Time", "Use"}

    Private Sub New()
    End Sub

    ''' <summary>Tithi, Vaar, Nakshatra, Yoga and one row per karana. The row running at <paramref name="now"/> is highlighted.</summary>
    Public Shared Function Limbs(snap As PanchangSnapshot, day As Date, now As Date) As List(Of ReportRow)
        Dim rows As New List(Of ReportRow)()
        If snap Is Nothing Then Return rows
        Dim tithiName = snap.Tithi & If(snap.Paksha = "" OrElse snap.Tithi = "", "", " (" & snap.Paksha & ")")
        rows.Add(SpanRow("Tithi", tithiName, snap.TithiSpan, snap.TithiStart, snap.TithiEnd, now))
        Dim vaarName = HinduVaar.Name(snap.Vaar)
        Dim vaarHint = ""
        If vaarName = "" Then
            vaarName = day.ToString("dddd", Globalization.CultureInfo.InvariantCulture)
            vaarHint = "Derived from the date"
        End If
        If snap.VaarLord <> "" Then vaarName &= " (lord " & snap.VaarLord & ")"
        Dim vaar = Row("Vaar", vaarName, If(snap.Sunrise = "", "", "Sunrise " & snap.Sunrise), "Next sunrise", False)
        vaar.Hint = vaarHint
        rows.Add(vaar)
        Dim star = snap.Nakshatra
        If star <> "" AndAlso snap.NakshatraPada > 0 Then star &= " pada " & snap.NakshatraPada.ToString()
        If star <> "" AndAlso snap.NakshatraLord <> "" Then star &= ", lord " & snap.NakshatraLord
        rows.Add(SpanRow("Nakshatra", star, snap.NakshatraSpan, snap.NakshatraStart, snap.NakshatraEnd, now))
        rows.Add(SpanRow("Yoga", snap.Yoga, snap.YogaSpan, snap.YogaStart, snap.YogaEnd, now))
        If snap.Karanas IsNot Nothing AndAlso snap.Karanas.Count > 0 Then
            For Each karan In snap.Karanas
                rows.Add(SpanRow("Karan", karan.Name, karan, "", "", now))
            Next
        Else
            rows.Add(Row("Karan", snap.Karan, "", snap.KaranEnd, False))
        End If
        Return rows
    End Function

    ''' <summary>Sunrise, sunset, moonrise, moonset, day length and signs.</summary>
    Public Shared Function SunMoon(snap As PanchangSnapshot) As List(Of KeyValuePair(Of String, String))
        Dim pairs As New List(Of KeyValuePair(Of String, String))()
        If snap Is Nothing Then Return pairs
        pairs.Add(Pair("Sunrise", snap.Sunrise))
        pairs.Add(Pair("Sunset", snap.Sunset))
        pairs.Add(Pair("Moonrise", snap.Moonrise))
        pairs.Add(Pair("Moonset", snap.Moonset))
        pairs.Add(Pair("Dinman", snap.Dinman))
        pairs.Add(Pair("Sun sign", snap.SunSign))
        pairs.Add(Pair("Moon sign", snap.Rashi))
        Return pairs
    End Function

    ''' <summary>Rahu Kaal, Gulika, Yamaganda (avoid) and Abhijit (good). The running period is highlighted.</summary>
    Public Shared Function Kaal(snap As PanchangSnapshot, now As Date) As List(Of ReportRow)
        Dim rows As New List(Of ReportRow)()
        If snap Is Nothing Then Return rows
        rows.Add(KaalRow("Rahu Kaal", snap.RahuKaalSpan, If(snap.RahuKaalExact <> "", snap.RahuKaalExact, snap.RahuKaal), "Avoid new work", False, now))
        rows.Add(KaalRow("Gulika Kaal", snap.GulikaSpan, snap.Gulika, "Avoid new work", False, now))
        rows.Add(KaalRow("Yamaganda", snap.YamagandaSpan, snap.Yamaganda, "Avoid travel and new work", False, now))
        Dim abhijit = If(snap.AbhijitSpan IsNot Nothing AndAlso snap.AbhijitSpan.Start.HasValue, snap.AbhijitSpan.ClockText, snap.Abhijit)
        If abhijit = "" AndAlso snap.Vaar = 4 Then abhijit = "Not observed on Wednesday"
        rows.Add(KaalRow("Abhijit", snap.AbhijitSpan, abhijit, "Good for any work", True, now))
        Return rows
    End Function

    Private Shared Function SpanRow(element As String, name As String, span As PanchangSpan, startText As String, endText As String, now As Date) As ReportRow
        Dim starts = If(span IsNot Nothing AndAlso span.Start.HasValue, span.StartText, startText)
        Dim ends = If(span IsNot Nothing AndAlso span.End.HasValue, span.EndText, endText)
        Dim current = span IsNot Nothing AndAlso span.Contains(now)
        Return Row(element, name, starts, ends, current)
    End Function

    Private Shared Function Row(element As String, name As String, starts As String, ends As String, current As Boolean) As ReportRow
        Dim item As New ReportRow With {
            .Cells = New String() {element, If(name, ""), If(starts, ""), If(ends, "")},
            .HintColumn = 1,
            .RightAlign = New Boolean() {False, False, True, True},
            .ShowMissing = True
        }
        If current Then
            item.RowBack = Theme.ActiveFill
            item.Hint = "Running now"
        End If
        Return item
    End Function

    Private Shared Function KaalRow(period As String, span As PanchangSpan, text As String, use As String, good As Boolean, now As Date) As ReportRow
        Dim item As New ReportRow With {
            .Cells = New String() {period, If(text, ""), use},
            .HintColumn = 1,
            .RightAlign = New Boolean() {False, False, False},
            .CellInk = New Color() {Color.Empty, Color.Empty, If(good, Theme.Success, Theme.WarningText)},
            .ShowMissing = True
        }
        If span IsNot Nothing AndAlso span.Contains(now) Then
            item.RowBack = Theme.ActiveFill
            item.Hint = "Running now"
        End If
        Return item
    End Function

    Private Shared Function Pair(label As String, value As String) As KeyValuePair(Of String, String)
        Return New KeyValuePair(Of String, String)(label, If(value, ""))
    End Function
End Class
