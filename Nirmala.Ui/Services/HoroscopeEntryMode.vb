''' <summary>Which controls belong to each report on the shared entry form. Keys match the side menu.</summary>
Public NotInheritable Class HoroscopeEntryMode
    Private Sub New()
    End Sub

    ''' <summary>Calculation kind sent to the existing form.</summary>
    Public Shared Function KindOf(mode As String) As String
        Select Case mode
            Case AppMenus.KundliKey
                Return "KUNDALI"
            Case AppMenus.MediumKey
                Return "MEDIUM"
            Case AppMenus.DetailedKey
                Return "DETAILED"
            Case AppMenus.MatchKey
                Return "MATCH_MAKING"
            Case AppMenus.VarshKey
                Return "VARSH"
            Case AppMenus.LalKey
                Return "LALKITAB"
            Case Else
                Return "DETAILED"
        End Select
    End Function

    ''' <summary>Father's name is on Medium and Detailed only.</summary>
    Public Shared Function ShowsFather(mode As String) As Boolean
        Return mode = AppMenus.MediumKey OrElse mode = AppMenus.DetailedKey
    End Function

    ''' <summary>Include Prashan Kundli is the Kundli checkbox.</summary>
    Public Shared Function ShowsPrashan(mode As String) As Boolean
        Return mode = AppMenus.KundliKey
    End Function

    ''' <summary>Life topics, save, serial, and reference belong to Detailed.</summary>
    Public Shared Function ShowsDetailedExtras(mode As String) As Boolean
        Return mode = AppMenus.DetailedKey
    End Function

    ''' <summary>Female fields and female save belong to Match Making.</summary>
    Public Shared Function ShowsFemale(mode As String) As Boolean
        Return mode = AppMenus.MatchKey
    End Function

    ''' <summary>The Year box belongs to Varsh Phal.</summary>
    Public Shared Function ShowsYear(mode As String) As Boolean
        Return mode = AppMenus.VarshKey
    End Function

    ''' <summary>Hindi, Punjabi, and English are on Varsh Phal and Lal Kitab.</summary>
    Public Shared Function ShowsLanguage(mode As String) As Boolean
        Return mode = AppMenus.VarshKey OrElse mode = AppMenus.LalKey
    End Function

    ''' <summary>Janam Kundli and Varsh Kundli are the Lal Kitab choice.</summary>
    Public Shared Function ShowsLalChoice(mode As String) As Boolean
        Return mode = AppMenus.LalKey
    End Function
End Class
