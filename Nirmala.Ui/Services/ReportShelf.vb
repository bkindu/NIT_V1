Imports System.Collections.Generic
Imports System.IO
Imports System.Text

''' <summary>One screen's Text Ganit file, kept so another calculation cannot replace it.</summary>
Public NotInheritable Class HeldReport
    Public Property Bytes As Byte()
    Public Property Key As String = ""
    Public Property FontName As String = ""
End Class

''' <summary>Holds the last full Text Ganit file for each report screen.</summary>
Public NotInheritable Class ReportShelf
    Private Sub New()
    End Sub

    Private Shared ReadOnly Items As New Dictionary(Of String, HeldReport)()

    ''' <summary>Stores report text that was not written to Text_Ganit.Txt.</summary>
    Public Shared Sub Store(kind As String, key As String, fontName As String, text As String)
        If kind = "" OrElse text Is Nothing OrElse text = "" Then Return
        Items(kind) = New HeldReport With {
            .Bytes = Encoding.Default.GetBytes(text),
            .Key = If(key, ""),
            .FontName = If(fontName, "")
        }
    End Sub

    ''' <summary>Identity of one palm reading.</summary>
    Public Shared Function PalmKey(draft As PalmDraft) As String
        If draft Is Nothing Then Return ""
        Return String.Join("|", draft.Language.ToString(), draft.Name.Trim().ToUpperInvariant(), draft.Mount, draft.Remedy, draft.Lucky, String.Join(",", draft.Lines))
    End Function

    ''' <summary>Copies .\Text_Ganit.Txt for this screen. An empty file is not stored.</summary>
    Public Shared Sub Keep(kind As String, key As String, fontName As String)
        If kind = "" Then Return
        Dim path = ".\Text_Ganit.Txt"
        If Not File.Exists(path) Then Return
        Dim bytes = File.ReadAllBytes(path)
        If bytes Is Nothing OrElse bytes.Length = 0 Then Return
        Items(kind) = New HeldReport With {
            .Bytes = bytes,
            .Key = If(key, ""),
            .FontName = If(fontName, "")
        }
    End Sub

    ''' <summary>The stored file for this screen, or nothing when that screen has no report yet.</summary>
    Public Shared Function Find(kind As String) As HeldReport
        Dim held As HeldReport = Nothing
        If kind <> "" AndAlso Items.TryGetValue(kind, held) Then Return held
        Return Nothing
    End Function

    ''' <summary>True when this screen has a stored report.</summary>
    Public Shared Function HasText(kind As String) As Boolean
        Dim held = Find(kind)
        Return held IsNot Nothing AndAlso held.Bytes IsNot Nothing AndAlso held.Bytes.Length > 0
    End Function

    ''' <summary>True when the stored report belongs to these inputs.</summary>
    Public Shared Function Ready(kind As String, key As String) As Boolean
        Dim held = Find(kind)
        Return held IsNot Nothing AndAlso held.Bytes IsNot Nothing AndAlso held.Bytes.Length > 0 AndAlso held.Key = key
    End Function

    ''' <summary>Identity of one numerology reading.</summary>
    Public Shared Function NumerologyKey(name As String, birthDate As String, nick As String, special As Boolean) As String
        Return String.Join("|", (If(name, "")).Trim().ToUpperInvariant(), (If(birthDate, "")).Trim(), (If(nick, "")).Trim().ToUpperInvariant(), If(special, "1", "0"))
    End Function

    ''' <summary>Identity of one Match Making reading. Male fields stay before female fields.</summary>
    Public Shared Function MatchKey(maleName As String, maleDate As String, maleTime As String, maleMorning As Boolean, malePlace As String, femaleName As String, femaleDate As String, femaleTime As String, femaleMorning As Boolean, femalePlace As String) As String
        Return String.Join("|",
            Clean(maleName), Clean(maleDate), Clean(maleTime), If(maleMorning, "AM", "PM"), Clean(malePlace),
            Clean(femaleName), Clean(femaleDate), Clean(femaleTime), If(femaleMorning, "AM", "PM"), Clean(femalePlace))
    End Function

    Private Shared Function Clean(value As String) As String
        Return (If(value, "")).Trim().ToUpperInvariant()
    End Function

    ''' <summary>Identity of one Varsh Phal reading. A blank year means this calendar year.</summary>
    Public Shared Function VarshKey(name As String, birthDate As String, birthTime As String, morning As Boolean, male As Boolean, place As String, yearText As String, language As Integer) As String
        Dim year = (If(yearText, "")).Trim()
        Dim parsed As Integer
        If year.Length <> 4 OrElse Not Integer.TryParse(year, parsed) Then year = Date.Today.Year.ToString()
        Return String.Join("|",
            (If(name, "")).Trim().ToUpperInvariant(),
            (If(birthDate, "")).Trim(),
            (If(birthTime, "")).Trim(),
            If(morning, "AM", "PM"),
            If(male, "M", "F"),
            (If(place, "")).Trim().ToUpperInvariant(),
            year,
            language.ToString())
    End Function
End Class
