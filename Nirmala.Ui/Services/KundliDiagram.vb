Imports System.Collections.Generic
Imports System.Text

''' <summary>Twelve houses copied from a printed North Indian chart. Empty when the text has no chart.</summary>
Public NotInheritable Class KundliDiagram
    Private Shared ReadOnly Codes As String() = {"SUR", "CHA", "MGL", "BUD", "GUR", "SUK", "SAN", "RAH", "KET"}

    Public ReadOnly Signs(11) As String
    Public ReadOnly Labels(11) As String
    Public Property Found As Boolean

    Private Sub New()
    End Sub

    ''' <summary>Reads sign numbers and planet letters from one Print_Kundli block. It does not calculate positions.</summary>
    Public Shared Function Read(chart As String) As KundliDiagram
        Dim diagram As New KundliDiagram()
        If chart Is Nothing OrElse chart = "" Then Return diagram
        Dim lines = chart.Replace(vbCrLf, vbLf).Replace(vbCr, vbLf).Split(ChrW(10))
        Dim content = 0
        Dim houses(11) As String
        Dim signsFound(11) As String
        Dim line As String
        For Each line In lines
            Dim hash = line.IndexOf("#"c)
            If hash < 0 Then Continue For
            Dim last = line.LastIndexOf("#"c)
            If last <= hash Then Continue For
            Dim body = line.Substring(hash, last - hash + 1)
            If IsBorder(body) Then Continue For
            Dim parts = body.Split(New String() {"###"}, StringSplitOptions.None)
            Dim segment As Integer
            For segment = 0 To parts.Length - 1
                Dim house = HouseOf(content, segment)
                If house < 1 Then Continue For
                Dim sign = SignIn(parts(segment))
                If sign <> "" Then signsFound(house - 1) = sign
                Dim names = CodesIn(parts(segment))
                If names <> "" Then
                    If houses(house - 1) = "" Then
                        houses(house - 1) = names
                    Else
                        houses(house - 1) &= " " & names
                    End If
                End If
            Next
            content += 1
        Next
        Dim index As Integer
        For index = 0 To 11
            diagram.Signs(index) = If(signsFound(index), "")
            diagram.Labels(index) = If(houses(index), "")
            If diagram.Signs(index) <> "" OrElse diagram.Labels(index) <> "" Then diagram.Found = True
        Next
        Return diagram
    End Function

    Private Shared Function IsBorder(body As String) As Boolean
        If body = "" Then Return False
        Dim character As Char
        For Each character In body
            If character <> "#"c Then Return False
        Next
        Return True
    End Function

    Private Shared Function HouseOf(line As Integer, segment As Integer) As Integer
        Select Case line
            Case 0, 1
                If segment = 1 Then Return 2
                If segment = 3 Then Return 12
            Case 2
                If segment = 0 Then Return 3
                If segment = 1 Then Return 2
                If segment = 3 Then Return 12
            Case 3
                If segment = 0 Then Return 3
                If segment = 4 Then Return 11
            Case 4, 5
                If segment = 0 Then Return 3
                If segment = 1 Then Return 1
                If segment = 2 Then Return 11
            Case 6
                If segment = 0 Then Return 3
                If segment = 2 Then Return 1
                If segment = 4 Then Return 11
            Case 7, 8, 10
                If segment = 1 Then Return 4
                If segment = 3 Then Return 10
            Case 9
                If segment = 0 Then Return 4
                If segment = 1 Then Return 10
            Case 11
                If segment = 2 Then Return 7
            Case 12
                If segment = 0 Then Return 5
                If segment = 4 Then Return 9
            Case 13, 14, 15
                If segment = 0 Then Return 5
                If segment = 1 Then Return 7
                If segment = 2 Then Return 9
            Case 16
                If segment = 0 Then Return 5
                If segment = 1 Then Return 6
                If segment = 3 Then Return 8
                If segment = 4 Then Return 9
            Case 17, 18
                If segment = 1 Then Return 6
                If segment = 3 Then Return 8
        End Select
        Return 0
    End Function

    Private Shared Function CodesIn(segment As String) As String
        Dim found As New StringBuilder()
        Dim at As Integer
        For at = 0 To segment.Length - 3
            Dim token = segment.Substring(at, 3)
            Dim code As String
            For Each code In Codes
                If token <> code Then Continue For
                Dim before = If(at = 0, " "c, segment(at - 1))
                Dim afterAt = at + 3
                Dim after = If(afterAt >= segment.Length, " "c, segment(afterAt))
                If Char.IsLetter(before) OrElse Char.IsLetter(after) Then Continue For
                If found.Length > 0 Then found.Append(" "c)
                found.Append(code)
            Next
        Next
        Return found.ToString()
    End Function

    Private Shared Function SignIn(segment As String) As String
        Dim at As Integer
        For at = 0 To segment.Length - 2
            Dim pair = segment.Substring(at, 2)
            If Char.IsDigit(pair(0)) AndAlso Char.IsDigit(pair(1)) Then
                Dim number = Integer.Parse(pair)
                If number >= 10 AndAlso number <= 12 Then Return number.ToString()
            ElseIf pair(0) = " "c AndAlso Char.IsDigit(pair(1)) Then
                Dim nextAt = at + 2
                If nextAt < segment.Length AndAlso Char.IsDigit(segment(nextAt)) Then Continue For
                Return pair(1).ToString()
            End If
        Next
        Return ""
    End Function
End Class
