Imports System.Collections.Generic

''' <summary>One label and the value already produced by the calculation.</summary>
Public Class BoardPair
    Public Property Label As String = ""
    Public Property Value As String = ""
End Class

''' <summary>Report shown after Kundli or Prashan Generate. Values come from that calculation.</summary>
Public Class HoroscopeBoard
    Public Property Title As String = "Kundli"
    Public Property Kind As String = ""
    Public Property Subtitle As String = ""
    Public Property Footer As String = ""
    Public Property Graha As New List(Of String())()
    Public Property HouseSigns As New List(Of String)()
    Public Property HouseLabels As New List(Of String)()
    Public Property Life As New List(Of String())()
    Public Property Strength As New List(Of String())()
    Public Property Birth As New List(Of BoardPair)()
    Public Property Calendar As New List(Of BoardPair)()
    Public Property Sunrise As New List(Of BoardPair)()
    Public Property Current As New List(Of BoardPair)()
    Public Property Hora As New List(Of BoardPair)()
    Public Property Ghat As New List(Of BoardPair)()
    Public Property Mapping As New List(Of BoardPair)()
    Public Property Misc As New List(Of BoardPair)()
End Class
