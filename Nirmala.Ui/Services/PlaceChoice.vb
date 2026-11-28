''' <summary>One place chosen from the catalog. Text is the legacy comma line.</summary>
Public Class PlaceChoice
    ''' <summary>Place name, the first field of the line.</summary>
    Public Property Key As String = ""

    ''' <summary>Full line shown in the text box.</summary>
    Public Property Text As String = ""

    ''' <summary>Builds a choice from a catalog line.</summary>
    Public Shared Function FromLine(line As String) As PlaceChoice
        Dim text = If(line, "").Trim()
        Dim key = text
        Dim comma = text.IndexOf(","c)
        If comma > 0 Then key = text.Substring(0, comma).Trim()
        Return New PlaceChoice With {.Key = key, .Text = text}
    End Function
End Class
