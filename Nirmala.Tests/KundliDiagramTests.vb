Imports Nirmala.Ui
Imports Xunit

Public Class KundliDiagramTests

    <Fact>
    Public Sub Read_PutsPlanetsInThePrintedHouses()
        Dim middle = "#" & " " & "SUR" & " " & "   " & " " & "   " & " " & "###" &
            New String(" "c, 6) & "CHA" & " " & "   " & " " & "   " & " " & "   " &
            New String(" "c, 6) & "###" & " " & "MGL" & " " & "   " & " " & "   " & " #"
        Dim signs = "#" & " " & " 7" & New String(" "c, 4) & "###" & New String(" "c, 9) & "###" &
            New String(" "c, 6) & " 3" & New String(" "c, 7) & "###" & New String(" "c, 9) & "###" &
            " " & "   " & "11" & " #"
        Dim text = New String("#"c, 61) & vbLf & BlankContent(4) & middle & vbLf & BlankContent(1) & signs
        Dim diagram = KundliDiagram.Read(text)
        Assert.True(diagram.Found)
        Assert.Equal("SUR", diagram.Labels(2))
        Assert.Equal("CHA", diagram.Labels(0))
        Assert.Equal("MGL", diagram.Labels(10))
        Assert.Equal("7", diagram.Signs(2))
        Assert.Equal("3", diagram.Signs(0))
        Assert.Equal("11", diagram.Signs(10))
        Assert.DoesNotContain("CHA", diagram.Labels(2))
    End Sub

    <Fact>
    Public Sub Read_LeavesANoteWhenTheChartIsMissing()
        Dim diagram = KundliDiagram.Read("JANAM KUNDLI" & vbLf & "no diamond here")
        Assert.False(diagram.Found)
        Assert.Equal("", diagram.Labels(0))
        Assert.Equal("", diagram.Signs(0))
    End Sub

    <Fact>
    Public Sub GrahaMark_UsesThePrintedCodes()
        Assert.Equal("Su", GrahaMark.Find("SUR").ShortName)
        Assert.Equal("Mg", GrahaMark.Find("MGL").ShortName)
        Assert.Equal("Bd", GrahaMark.Find("BUD").ShortName)
        Assert.Equal("Sk", GrahaMark.Find("SUK").ShortName)
        Assert.Null(GrahaMark.Find("LAG"))
    End Sub

    Private Shared Function BlankContent(count As Integer) As String
        Dim text = ""
        Dim index As Integer
        For index = 1 To count
            text &= "#x" & New String(" "c, 18) & "###" & New String(" "c, 10) & "###" & New String(" "c, 10) & "#" & vbLf
        Next
        Return text
    End Function

End Class
