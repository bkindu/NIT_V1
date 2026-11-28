Imports System.Collections.Generic

''' <summary>Values the shell sends to the existing calculation forms.</summary>
Public Class RunRequest
    Public Property Kind As String = ""
    Public Property Name As String = ""
    Public Property Nick As String = ""
    Public Property Father As String = ""
    Public Property BirthDate As String = ""
    Public Property BirthTime As String = ""
    Public Property Morning As Boolean = True
    Public Property Male As Boolean = True
    Public Property Place As String = ""
    Public Property Remarks As String = ""
    Public Property Reference As String = ""
    Public Property Serial As String = ""
    Public Property SaveRecord As Boolean
    Public Property ShowTitle As Boolean = True
    Public Property Temp As Boolean
    Public Property SpecialNo As Boolean
    Public Property Language As Integer = 2
    Public Property GirlName As String = ""
    Public Property GirlDate As String = ""
    Public Property GirlTime As String = ""
    Public Property GirlMorning As Boolean = True
    Public Property GirlPlace As String = ""
    Public Property Rashiwise As Boolean
    Public Property WithoutRashi As Boolean
    Public Property EventType As String = ""
    Public Property UseSunrise As Boolean
    Public Property Yog As Integer = 1
    Public Property Planet As String = ""
    Public Property House As String = ""
    Public Property Mode As String = ""
    Public Property Rashi As String = ""
    Public Property Maha As String = ""
    Public Property Pair As String = ""
    Public Property YutiHouse As String = ""
    Public Property YutiMode As String = ""
    Public Property Query As String = ""
    Public Property RemarksOn As Boolean
    Public Property RemarksWord As String = ""
    Public Property Topic As String = ""
    Public Property PalmType As String = ""
    ''' <summary>True when Lal Kitab remedies follow the birth chart. False follows the varsh chart.</summary>
    Public Property LalJanam As Boolean = True
    Public Property PalmRemedy As String = ""
    Public Property PalmLucky As String = ""
    Public Property Lines As New List(Of String)()
End Class
