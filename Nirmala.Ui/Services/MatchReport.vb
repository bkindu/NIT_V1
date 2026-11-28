Imports System.Collections.Generic
Imports System.Text

''' <summary>One Ashta Koot row copied from the stored Match Making report.</summary>
Public Class MatchKoot
    Public Property Name As String = ""
    Public Property Male As String = ""
    Public Property Female As String = ""
    Public Property General As String = ""
    Public Property Considering As String = ""
    Public Property DoshaGun As String = ""
    Public Property Dosha As String = ""
    Public Property Area As String = ""
End Class

''' <summary>One particular copied from the stored Match Making report. Male and female stay on their own sides.</summary>
Public Class MatchFact
    Public Property Label As String = ""
    Public Property Male As String = ""
    Public Property Female As String = ""
End Class

''' <summary>One final-report pair copied from the stored Match Making report.</summary>
Public Class MatchFinding
    Public Property Label As String = ""
    Public Property Value As String = ""
End Class

''' <summary>Facts read from the Match Making text. Empty fields were not in that text.</summary>
Public Class MatchSheet
    Public Property MaleName As String = ""
    Public Property FemaleName As String = ""
    Public Property MaleDate As String = ""
    Public Property FemaleDate As String = ""
    Public Property MaleTime As String = ""
    Public Property FemaleTime As String = ""
    Public Property MalePlace As String = ""
    Public Property FemalePlace As String = ""
    Public Property GunGeneral As String = ""
    Public Property GunCancelled As String = ""
    Public Property GunScale As String = ""
    Public Property Summary As String = ""
    Public Property BoyChart As String = ""
    Public Property GirlChart As String = ""
    Public Property SplitOk As Boolean
    Public ReadOnly Property Koots As New List(Of MatchKoot)()
    Public ReadOnly Property Facts As New List(Of MatchFact)()
    Public ReadOnly Property Findings As New List(Of MatchFinding)()

    ''' <summary>The printed particular for this label, or nothing when that line is absent.</summary>
    Public Function Fact(label As String) As MatchFact
        Dim item As MatchFact
        For Each item In Facts
            If item.Label = label Then Return item
        Next
        Return Nothing
    End Function

    ''' <summary>The Manglik match wording from the final report, when that line is present.</summary>
    Public Function Finding(label As String) As String
        Dim item As MatchFinding
        For Each item In Findings
            If item.Label = label Then Return item.Value
        Next
        Return ""
    End Function
End Class

''' <summary>Reads the Match Making report the calculation already printed. It does not score a chart.</summary>
Public NotInheritable Class MatchReport
    Private Sub New()
    End Sub

    Private Shared ReadOnly KootNames As String() = {"RASHIS MAITRI", "BHAKOOT", "VASAYA", "VARAN", "TARA", "YONI", "GANA", "NADI"}
    Private Shared ReadOnly FactLabels As String() = {
        "DATE OF BIRTH", "TIME OF BIRTH", "PLACE OF BIRTH", "RASHIPATI", "NAKSHATARA",
        "RASHI", "VARNA", "VASYA", "HANSAK", "VARGA", "CHARAN", "YONI", "GANA", "NADI", "YUNJA"}
    Private Shared ReadOnly PairLabels As String() = {
        "ISTRI-DEERAGH match", "MAHENDRA match", "MANGLIK match", "NAKSATRA match",
        "GUN match", "DIN match", "RAJJU match", "VARGA match", "YUNJA match",
        "VIHAGA match", "HANSAK match", "GENDER match"
    }

    ''' <summary>Splits the stored report on the headings and fixed columns the printer writes.</summary>
    Public Shared Function Read(text As String) As MatchSheet
        Dim sheet As New MatchSheet()
        If text Is Nothing OrElse text = "" Then Return sheet
        Dim lines = text.Replace(vbCrLf, vbCr).Replace(vbLf, vbCr).Split(Chr(13))
        Dim inChart = False
        Dim inKoots = False
        Dim inFinal = False
        Dim boy As New StringBuilder()
        Dim girl As New StringBuilder()
        Dim line As String
        For Each line In lines
            If line.IndexOf("BOYs JANAM KUNDALI", StringComparison.Ordinal) >= 0 Then
                inChart = True
                Continue For
            End If
            If inChart Then
                If line.Trim() = "" OrElse line.IndexOf("ASATA KOOT MILAN", StringComparison.Ordinal) >= 0 Then
                    inChart = False
                Else
                    AppendChart(line, boy, girl)
                    Continue For
                End If
            End If
            If line.IndexOf("PARTICULAR", StringComparison.Ordinal) >= 0 Then
                sheet.MaleName = After(line, "PARTICULAR", 20, 0)
                sheet.FemaleName = After(line, "PARTICULAR", 20, 1)
            End If
            If line.IndexOf("DATE OF BIRTH", StringComparison.Ordinal) >= 0 Then
                sheet.MaleDate = After(line, "DATE OF BIRTH", 20, 0)
                sheet.FemaleDate = After(line, "DATE OF BIRTH", 20, 1)
            End If
            If line.IndexOf("TIME OF BIRTH", StringComparison.Ordinal) >= 0 Then
                sheet.MaleTime = After(line, "TIME OF BIRTH", 20, 0)
                sheet.FemaleTime = After(line, "TIME OF BIRTH", 20, 1)
            End If
            If line.IndexOf("PLACE OF BIRTH", StringComparison.Ordinal) >= 0 Then
                sheet.MalePlace = After(line, "PLACE OF BIRTH", 20, 0)
                sheet.FemalePlace = After(line, "PLACE OF BIRTH", 20, 1)
            End If
            If Not inChart AndAlso Not inKoots AndAlso Not inFinal Then
                Dim fact = ReadFact(line)
                If fact IsNot Nothing AndAlso sheet.Fact(fact.Label) Is Nothing Then sheet.Facts.Add(fact)
            End If
            If line.IndexOf("ASATA KOOT MILAN", StringComparison.Ordinal) >= 0 Then inKoots = True
            If inKoots Then
                Dim koot = ReadKoot(line)
                If koot IsNot Nothing Then sheet.Koots.Add(koot)
            End If
            If line.IndexOf("GUN YOGA:", StringComparison.Ordinal) >= 0 Then
                inKoots = False
                ReadYoga(sheet, line)
            End If
            If line.IndexOf("gunas are", StringComparison.Ordinal) >= 0 AndAlso line.IndexOf("match is", StringComparison.Ordinal) >= 0 Then
                sheet.Summary = line.Trim()
            End If
            If line.IndexOf("FINAL REPORT", StringComparison.Ordinal) >= 0 Then inFinal = True
            If inFinal Then ReadFindings(sheet, line)
        Next
        sheet.BoyChart = boy.ToString().TrimEnd()
        sheet.GirlChart = girl.ToString().TrimEnd()
        sheet.SplitOk = sheet.BoyChart <> "" AndAlso sheet.GirlChart <> ""
        Return sheet
    End Function

    Private Shared Function After(line As String, label As String, width As Integer, field As Integer) As String
        Dim at = line.IndexOf(label, StringComparison.Ordinal)
        If at < 0 Then Return ""
        Return Slice(line, at + width + (field * width), width)
    End Function

    Private Shared Function ReadFact(line As String) As MatchFact
        Dim label As String
        For Each label In FactLabels
            Dim at = line.IndexOf(label, StringComparison.Ordinal)
            If at < 0 Then Continue For
            If Slice(line, at, 20) <> label Then Continue For
            Return New MatchFact With {
                .Label = label,
                .Male = Slice(line, at + 20, 20),
                .Female = Slice(line, at + 40, 20)
            }
        Next
        Return Nothing
    End Function

    Private Shared Function ReadKoot(line As String) As MatchKoot
        Dim name As String
        For Each name In KootNames
            If line.StartsWith(name, StringComparison.Ordinal) Then
                Return New MatchKoot With {
                    .Name = Slice(line, 0, 14),
                    .Male = Slice(line, 14, 11),
                    .Female = Slice(line, 25, 11),
                    .General = Slice(line, 36, 7),
                    .Considering = Slice(line, 43, 15),
                    .DoshaGun = Slice(line, 58, 10),
                    .Dosha = Slice(line, 68, 10),
                    .Area = Slice(line, 78, 13)
                }
            End If
        Next
        Return Nothing
    End Function

    Private Shared Sub ReadYoga(sheet As MatchSheet, line As String)
        Dim marker = "GUN YOGA:"
        Dim at = line.IndexOf(marker, StringComparison.Ordinal)
        Dim parts = line.Substring(at + marker.Length).Split({" "c}, StringSplitOptions.RemoveEmptyEntries)
        If parts.Length > 0 Then sheet.GunGeneral = parts(0)
        If parts.Length > 1 Then sheet.GunCancelled = parts(1)
        If parts.Length > 2 Then sheet.GunScale = parts(2)
    End Sub

    Private Shared Sub ReadFindings(sheet As MatchSheet, line As String)
        Dim rest = line
        Do
            Dim bestAt = -1
            Dim bestLabel = ""
            Dim label As String
            For Each label In PairLabels
                Dim at = rest.IndexOf(label, StringComparison.Ordinal)
                If at >= 0 AndAlso (bestAt < 0 OrElse at < bestAt) Then
                    bestAt = at
                    bestLabel = label
                End If
            Next
            If bestAt < 0 Then Exit Do
            Dim valueStart = bestAt + bestLabel.Length
            Dim nextAt = rest.Length
            For Each label In PairLabels
                Dim at = rest.IndexOf(label, valueStart, StringComparison.Ordinal)
                If at >= 0 AndAlso at < nextAt Then nextAt = at
            Next
            Dim value = rest.Substring(valueStart, nextAt - valueStart).Trim()
            If value <> "" Then sheet.Findings.Add(New MatchFinding With {.Label = bestLabel, .Value = value})
            If nextAt >= rest.Length Then Exit Do
            rest = rest.Substring(nextAt)
        Loop
    End Sub

    Private Shared Sub AppendChart(line As String, boy As StringBuilder, girl As StringBuilder)
        If line.Length >= 124 Then
            boy.AppendLine(line.Substring(0, 61))
            girl.AppendLine(line.Substring(63))
        Else
            boy.AppendLine(line)
        End If
    End Sub

    Private Shared Function Slice(line As String, start As Integer, length As Integer) As String
        If line Is Nothing OrElse start >= line.Length OrElse length <= 0 Then Return ""
        Dim take = Math.Min(length, line.Length - start)
        Return line.Substring(start, take).Trim()
    End Function
End Class
