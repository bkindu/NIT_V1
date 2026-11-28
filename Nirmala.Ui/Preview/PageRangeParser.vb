Imports System.Collections.Generic

''' <summary>Reads a page list such as 1,3,5-7.</summary>
Public NotInheritable Class PageRangeParser
    Private Sub New()
    End Sub

    ''' <summary>Expands the text into page numbers. Reversed ranges are swapped. A number outside 1..pageCount fails.</summary>
    Public Shared Function TryParse(text As String, pageCount As Integer, ByRef pages As IReadOnlyList(Of Integer), ByRef message As String) As Boolean
        pages = Array.Empty(Of Integer)()
        message = ""
        Dim source = If(text, "").Trim()
        If source.Length = 0 Then
            message = "Enter pages such as 1,3,5-7."
            Return False
        End If
        Dim found As New List(Of Integer)()
        Dim token As String
        For Each token In source.Split(","c)
            Dim part = token.Trim()
            If part.Length = 0 Then
                message = "Enter pages such as 1,3,5-7."
                Return False
            End If
            Dim dash = part.IndexOf("-"c)
            Dim first As Integer
            Dim last As Integer
            If dash < 0 Then
                If Not Integer.TryParse(part, first) Then
                    message = "Enter pages such as 1,3,5-7."
                    Return False
                End If
                last = first
            Else
                If Not Integer.TryParse(part.Substring(0, dash).Trim(), first) OrElse Not Integer.TryParse(part.Substring(dash + 1).Trim(), last) Then
                    message = "Enter pages such as 1,3,5-7."
                    Return False
                End If
                If last < first Then
                    Dim swap = first
                    first = last
                    last = swap
                End If
            End If
            Dim number = first
            While number <= last
                If number < 1 OrElse number > pageCount Then
                    message = "A page is outside this report."
                    Return False
                End If
                If Not found.Contains(number) Then found.Add(number)
                number += 1
            End While
        Next
        If found.Count = 0 Then
            message = "Enter pages such as 1,3,5-7."
            Return False
        End If
        pages = found
        Return True
    End Function
End Class
