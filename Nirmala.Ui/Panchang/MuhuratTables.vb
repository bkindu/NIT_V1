Imports System
Imports System.Collections.Generic
Imports System.Globalization

''' <summary>Weekday tables copied from Muhurat.vb. Saturday Rahu Kaal is 09.00 am to 10.30 am.</summary>
Public NotInheritable Class RahuKaalTable
    Private Sub New()
    End Sub

    ''' <summary>Clock text for vaar 1 (Sunday) through 7 (Saturday).</summary>
    Public Shared Function Clock(vaar As Integer) As String
        Select Case vaar
            Case 1 : Return "04.30 pm to 06.00 pm"
            Case 2 : Return "07.30 am to 09.00 am"
            Case 3 : Return "03.00 pm to 04.30 pm"
            Case 4 : Return "12.00 Nn to 01.30 pm"
            Case 5 : Return "01.30 pm to 03.00 pm"
            Case 6 : Return "10.30 am to 12.00 Nn"
            Case 7 : Return "09.00 am to 10.30 am"
            Case Else : Return ""
        End Select
    End Function
End Class

''' <summary>Hindu vaar names. 1 is Sunday, the same numbering as VaarAnkHindu.</summary>
Public NotInheritable Class HinduVaar
    Private Sub New()
    End Sub

    Public Shared Function Name(vaar As Integer) As String
        Select Case vaar
            Case 1 : Return "Ravivaar Sunday"
            Case 2 : Return "Somvaar Monday"
            Case 3 : Return "Mangalvaar Tuesday"
            Case 4 : Return "Budhvaar Wednesday"
            Case 5 : Return "Guruvaar Thursday"
            Case 6 : Return "Shukravaar Friday"
            Case 7 : Return "Shanivaar Saturday"
            Case Else : Return ""
        End Select
    End Function
End Class

''' <summary>Eight day parts of Chatur-Ghatika. Names match Muhurat.vb. The split is dinman / 8.</summary>
Public NotInheritable Class ChaturGhatika
    Private Sub New()
    End Sub

    ''' <summary>Day-part names for vaar 1 through 7. Eight names, sunrise onward.</summary>
    Public Shared Function DayNames(vaar As Integer) As IReadOnlyList(Of String)
        Dim names As String()
        Select Case vaar
            Case 1 : names = {"UDVEGA", "CHARA", "LABHA", "AMRITA", "KAAL", "SHUBHA", "ROGA", "UDVEGA"}
            Case 2 : names = {"AMRITA", "KAAL", "SHUBHA", "ROGA", "UDVEGA", "CHARA", "LABHA", "AMRITA"}
            Case 3 : names = {"ROGA", "UDVEGA", "CHARA", "LABHA", "AMRITA", "KAAL", "SHUBHA", "ROGA"}
            Case 4 : names = {"LABHA", "AMRITA", "KAAL", "SHUBHA", "ROGA", "UDVEGA", "CHARA", "LABHA"}
            Case 5 : names = {"SHUBHA", "ROGA", "UDVEGA", "CHARA", "LABHA", "AMRITA", "KAAL", "SHUBHA"}
            Case 6 : names = {"CHARA", "LABHA", "AMRITA", "KAAL", "SHUBHA", "ROGA", "UDVEGA", "CHARA"}
            Case 7 : names = {"KAAL", "SHUBHA", "ROGA", "UDVEGA", "CHARA", "LABHA", "AMRITA", "KAAL"}
            Case Else : names = Array.Empty(Of String)()
        End Select
        Return names
    End Function

    ''' <summary>Start of day part 1..8. Same split as Chatur_Ghatika_Muhurata: sunrise + (sunset - sunrise) / 8 * (index - 1).</summary>
    Public Shared Function PartStart(sunrise As Double, sunset As Double, index As Integer) As Double
        Dim dinman = sunset - sunrise
        Return sunrise + dinman / 8.0R * (index - 1)
    End Function

    ''' <summary>Short tag for the name. The words are the effect text already printed by Muhurat.vb.</summary>
    Public Shared Function Effect(name As String) As String
        Select Case If(name, "").ToUpperInvariant()
            Case "UDVEGA" : Return "Source of worry"
            Case "CHARA" : Return "Good for travel"
            Case "LABHA" : Return "Gains and profit"
            Case "AMRITA" : Return "Good for health"
            Case "KAAL" : Return "Problems likely"
            Case "SHUBHA" : Return "Auspicious"
            Case "ROGA" : Return "Disease risk"
            Case Else : Return ""
        End Select
    End Function
End Class

''' <summary>Special-table rows win over the rule check for the same type and date.</summary>
Public NotInheritable Class MuhuratPriority
    Private Sub New()
    End Sub

    Public Shared Function SourceOf(hasSpecial As Boolean) As String
        If hasSpecial Then Return "Special"
        Return "Rule"
    End Function
End Class

''' <summary>dd.mm.yyyy and the other date formats used by import.</summary>
Public NotInheritable Class MuhuratDate
    Private Sub New()
    End Sub

    Public Shared Function NormalizeFormat(format As String) As String
        Dim text = If(format, "").Trim()
        If text = "" Then Return "dd.MM.yyyy"
        text = text.Replace("YYYY", "yyyy").Replace("YY", "yy").Replace("DD", "dd")
        If text.IndexOf("yyyy", StringComparison.OrdinalIgnoreCase) >= 0 AndAlso text.Contains("mm") AndAlso Not text.Contains("MM") Then
            text = text.Replace("mm", "MM")
        End If
        Return text
    End Function

    Public Shared Function TryParse(text As String, format As String, ByRef value As Date) As Boolean
        value = Date.MinValue
        Dim pattern = NormalizeFormat(format)
        Dim parsed As Date
        If Date.TryParseExact(If(text, "").Trim(), pattern, CultureInfo.InvariantCulture, DateTimeStyles.None, parsed) Then
            value = parsed.Date
            Return True
        End If
        Return False
    End Function
End Class
