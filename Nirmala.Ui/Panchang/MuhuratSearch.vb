Imports System
Imports System.Collections.Generic
Imports System.Globalization

''' <summary>Chooses special rows or the existing rule. Does not invent a muhurat.</summary>
Public NotInheritable Class MuhuratSearch
    Private Sub New()
    End Sub

    Public Shared Function CountsAsSpecial(row As SpecialMuhurat) As Boolean
        If row Is Nothing Then Return False
        If String.Equals(row.Mode, "ALL_DAY", StringComparison.OrdinalIgnoreCase) AndAlso Not row.FromTime.HasValue AndAlso Not row.ToTime.HasValue Then Return False
        Return row.FromTime.HasValue OrElse row.ToTime.HasValue
    End Function

    Public Shared Function Clock(row As SpecialMuhurat) As String
        If row Is Nothing Then Return ""
        If String.Equals(row.Mode, "UPTO", StringComparison.OrdinalIgnoreCase) AndAlso row.FromTime.HasValue Then Return "Upto " & row.FromTime.Value.ToString("hh\:mm", CultureInfo.InvariantCulture)
        If String.Equals(row.Mode, "AFTER", StringComparison.OrdinalIgnoreCase) AndAlso row.FromTime.HasValue Then Return "After " & row.FromTime.Value.ToString("hh\:mm", CultureInfo.InvariantCulture)
        If row.FromTime.HasValue AndAlso row.ToTime.HasValue Then Return row.FromTime.Value.ToString("hh\:mm", CultureInfo.InvariantCulture) & " – " & row.ToTime.Value.ToString("hh\:mm", CultureInfo.InvariantCulture)
        If row.FromTime.HasValue Then Return row.FromTime.Value.ToString("hh\:mm", CultureInfo.InvariantCulture)
        Return ""
    End Function

    Public Shared Function SpecialOrRule(kind As MuhuratKind, start As Date, specials As IList(Of SpecialMuhurat), vaarOf As Func(Of Date, String), doshaOf As Func(Of Date, String), ruleOf As Func(Of Date, Boolean, String)) As List(Of MuhuratHit)
        Dim hits As New List(Of MuhuratHit)()
        Dim days = If(kind Is Nothing, 1, Math.Max(1, kind.Days))
        Dim covered As New HashSet(Of Date)()
        If specials IsNot Nothing Then
            For Each row In specials
                If row Is Nothing OrElse row.Date < start.Date OrElse row.Date > start.Date.AddDays(days - 1) Then Continue For
                If Not CountsAsSpecial(row) Then Continue For
                covered.Add(row.Date)
                hits.Add(Hit(row.Date, vaarOf, doshaOf, Clock(row), MuhuratPriority.SourceOf(True), row.Remark))
            Next
        End If
        If ruleOf Is Nothing Then Return hits
        For offset = 0 To days - 1
            Dim day = start.Date.AddDays(offset)
            If covered.Contains(day) Then Continue For
            Dim text = ruleOf(day, offset = 0)
            If text Is Nothing OrElse text.Trim() = "" Then Continue For
            hits.Add(Hit(day, vaarOf, doshaOf, "", MuhuratPriority.SourceOf(False), text.Trim()))
        Next
        Return hits
    End Function

    Public Shared Function FromSnapshot(day As Date, vaar As String, clock As String, details As String, dosha As String) As MuhuratHit
        Return New MuhuratHit With {
            .Date = day.Date,
            .Vaar = If(vaar, ""),
            .Time = If(clock, ""),
            .Source = MuhuratPriority.SourceOf(False),
            .Dosha = If(dosha, "—"),
            .Details = If(details, "")
        }
    End Function

    Public Shared Function Rahu(start As Date, vaarNumber As Func(Of Date, Integer), doshaOf As Func(Of Date, String)) As List(Of MuhuratHit)
        Dim hits As New List(Of MuhuratHit)()
        For offset = 0 To 364
            Dim day = start.Date.AddDays(offset)
            Dim vaar = If(vaarNumber Is Nothing, 0, vaarNumber(day))
            Dim clock = RahuKaalTable.Clock(vaar)
            If clock = "" Then Continue For
            hits.Add(Hit(day, Function(value) HinduVaar.Name(vaar), doshaOf, clock, "Rule", ""))
        Next
        Return hits
    End Function

    Public Shared Function Marriage(rows As IList(Of VivahDateRow), skipEarly As Boolean, today As Date, vaarOf As Func(Of Date, String), doshaOf As Func(Of Date, String), detailOf As Func(Of Date, String)) As List(Of MuhuratHit)
        Dim hits As New List(Of MuhuratHit)()
        If rows Is Nothing Then Return hits
        Dim earliest = today.Date.AddDays(15)
        For Each row In rows
            If skipEarly AndAlso row.Date < earliest Then Continue For
            Dim detail = If(detailOf Is Nothing, "", detailOf(row.Date))
            hits.Add(Hit(row.Date, vaarOf, doshaOf, "", "Rule", detail))
        Next
        Return hits
    End Function

    Private Shared Function Hit(day As Date, vaarOf As Func(Of Date, String), doshaOf As Func(Of Date, String), clock As String, source As String, details As String) As MuhuratHit
        Dim dosha = "—"
        If doshaOf IsNot Nothing Then
            Dim text = doshaOf(day)
            If text <> "" Then dosha = text
        End If
        Dim vaar = ""
        If vaarOf IsNot Nothing Then vaar = vaarOf(day)
        Return New MuhuratHit With {.Date = day, .Vaar = vaar, .Time = clock, .Source = source, .Dosha = dosha, .Details = details}
    End Function
End Class
