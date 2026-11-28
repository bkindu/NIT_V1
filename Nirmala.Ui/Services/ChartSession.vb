''' <summary>Birth values entered once and reused by the open module.</summary>
Public NotInheritable Class ChartSession
    Private Sub New()
    End Sub

    ''' <summary>The session for this process.</summary>
    Public Shared ReadOnly Current As New SessionData()

    ''' <summary>Values kept while the program is open.</summary>
    Public NotInheritable Class SessionData
        Public Property Name As String = ""
        Public Property BirthDate As String = ""
        Public Property Nick As String = ""
        Public Property Numerology As NumerologyResult
        ''' <summary>Last palm selection and the reading it produced.</summary>
        Public Property Palm As PalmDraft
    End Class
End Class
