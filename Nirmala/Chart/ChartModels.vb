Imports System.ComponentModel

''' <summary>Birth details shown above the chart and on the printed sheet.</summary>
Public Class ChartInfo
    Public Property Name As String = ""
    Public Property Gender As String = ""
    Public Property DateOfBirth As String = ""
    Public Property Time As String = ""
    Public Property Place As String = ""
    Public Property Age As String = ""

    ''' <summary>One line for the page header.</summary>
    Public Function HeaderLine() As String
        Dim who = Name
        If Gender <> "" Then who &= " (" & Gender & ")"
        Return who & "    " & DateOfBirth & "    " & Time & "    " & Place & "    " & Age
    End Function
End Class

''' <summary>One graha row. SignIndex is zero-based, matching the printed "s:d:m:s" field (0 = Aries).</summary>
Public Class PlanetPosition
    Public Property Name As String = ""
    Public Property ShortCode As String = ""
    Public Property SignIndex As Integer
    Public Property Degree As Integer
    Public Property Minute As Integer
    Public Property Second As Integer
    Public Property SpeedText As String = ""
    ''' <summary>Margi, Vakri, or Sighar. Empty when the report printed "-".</summary>
    Public Property Motion As String = ""
    ''' <summary>Uday, Astha, or Sadodya. Empty when the report printed "-".</summary>
    Public Property RiseSet As String = ""
    Public Property Nakshatra As String = ""
    Public Property Pada As Integer
    Public Property NakLordGraha As String = ""
    Public Property NakLordDevta As String = ""
    ''' <summary>Ucha, Neecha, Mitra, Satru, Sama, or empty.</summary>
    Public Property Dignity As String = ""

    Public ReadOnly Property IsRetrograde As Boolean
        Get
            Return String.Equals(Motion, "Vakri", StringComparison.OrdinalIgnoreCase)
        End Get
    End Property

    Public ReadOnly Property IsSet As Boolean
        Get
            Return String.Equals(RiseSet, "Astha", StringComparison.OrdinalIgnoreCase)
        End Get
    End Property

    ''' <summary>Sign number printed in the chart (1 = Aries).</summary>
    Public ReadOnly Property SignNo As Integer
        Get
            Return SignIndex + 1
        End Get
    End Property

    Public ReadOnly Property SignName As String
        Get
            Return Nirmala.DegreeText.SignName(SignNo)
        End Get
    End Property

    ''' <summary>Chart sign number plus the English name, for the grid.</summary>
    Public ReadOnly Property SignLabel As String
        Get
            Return SignNo.ToString() & " " & SignName
        End Get
    End Property

    Public ReadOnly Property LongitudeText As String
        Get
            Return Nirmala.DegreeText.FormatDms(Degree, Minute, Second)
        End Get
    End Property

    Public ReadOnly Property NakshatraPada As String
        Get
            If Nakshatra = "" Then Return ""
            Return Nakshatra & " " & Pada.ToString()
        End Get
    End Property

    ''' <summary>Abbreviation drawn inside a house, with (R) and (C) markers.</summary>
    Public Function ChartLabel() As String
        Dim label = ShortCode
        If IsRetrograde Then label &= "(R)"
        If IsSet Then label &= "(C)"
        Return label
    End Function
End Class

''' <summary>One house of the North Indian chart. SignNo is 1..12.</summary>
Public Class HouseData
    Public Property HouseNo As Integer
    Public Property SignNo As Integer
    Public Property Planets As New List(Of PlanetPosition)

    Public Function SignName() As String
        Return DegreeText.SignName(SignNo)
    End Function
End Class

''' <summary>Header, graha rows, and the twelve houses derived from the lagna sign.</summary>
Public Class ChartDocument
    Public Property Info As New ChartInfo()
    Public Property Planets As New BindingList(Of PlanetPosition)
    Public Property Houses As New List(Of HouseData)
End Class

''' <summary>North Indian or South Indian drawing.</summary>
Public Enum KundaliStyle
    NorthIndian = 0
    SouthIndian = 1
End Enum
