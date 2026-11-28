Imports System.Collections.Generic

''' <summary>Values applied on load and on Refresh. Refill still replaces them.</summary>
Public NotInheritable Class FormDefaults
    Private Sub New()
    End Sub

    ''' <summary>Today as dd.MM.yyyy.</summary>
    Public Shared Function Today() As String
        Return Date.Today.ToString("dd.MM.yyyy")
    End Function

    ''' <summary>Patiala from the loaded place lines. Empty when that line is not in the list.</summary>
    Public Shared Function Patiala(lines As IEnumerable(Of String)) As String
        If lines Is Nothing Then Return ""
        Dim line As String
        For Each line In lines
            If line IsNot Nothing AndAlso line.StartsWith("PATIALA,", StringComparison.OrdinalIgnoreCase) Then Return line
        Next
        Return ""
    End Function

    ''' <summary>Current clock as hour 1-12, minute, and morning.</summary>
    Public Shared Sub Clock(ByRef hour As Integer, ByRef minute As Integer, ByRef morning As Boolean)
        Dim now = Date.Now
        morning = now.Hour < 12
        hour = now.Hour Mod 12
        If hour = 0 Then hour = 12
        minute = now.Minute
    End Sub

    ''' <summary>Current time as hh.mm.</summary>
    Public Shared Function TimeText() As String
        Dim hour As Integer
        Dim minute As Integer
        Dim morning As Boolean
        Clock(hour, minute, morning)
        Return hour.ToString("00") & "." & minute.ToString("00")
    End Function
End Class
