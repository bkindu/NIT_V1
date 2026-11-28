Imports System.Collections.Generic
Imports System.Drawing
Imports System.IO
Imports System.Threading
Imports System.Windows.Forms
Imports Nirmala.Ui
Imports Xunit

Public Class NumerologyTests
    <Fact>
    Public Sub Native_LettersPyramidAndCounts()
        Dim sheet = NumerologyMath.Calculate("NATIVE", "08.02.1981")
        Assert.Equal("NATIVE", sheet.JoinedName)
        Assert.Equal("514165", sheet.NumberString)
        Assert.Equal(New Integer() {5, 1, 4, 1, 6, 5}, Values(sheet))
        Assert.Equal("AIE", sheet.Vowels)
        Assert.Equal(3, sheet.VowelCount)
        Assert.Equal(7, sheet.SoulUrgeNumber)
        Assert.Equal("NTV", sheet.Consonants)
        Assert.Equal(3, sheet.ConsonantCount)
        Assert.Equal(New Integer() {2, 3, 7, 8, 9}, sheet.MissingNumbers)
        Assert.Equal(2, sheet.NumberCounts(0))
        Assert.Equal(1, sheet.NumberCounts(3))
        Assert.Equal(2, sheet.NumberCounts(4))
        Assert.Equal(1, sheet.NumberCounts(5))
        Assert.Equal(1, sheet.HighestCountNumber)
        Assert.Equal(2, sheet.HighestCountTimes)
        Assert.Equal(New Integer() {1, 5}, sheet.TiedNumbers)
        Assert.Equal(8, sheet.BirthDay)
        Assert.Equal(8, sheet.BirthNumber)
        Assert.Equal(22, sheet.CompoundNumber)
        Assert.Equal(4, sheet.NameNumber)
        Assert.Equal(5, sheet.PyramidNumber)
        Assert.Equal("77", RowText(sheet.PyramidRows(sheet.PyramidRows.Count - 2)))
        Assert.Equal("5", RowText(sheet.PyramidRows(sheet.PyramidRows.Count - 1)))
        Assert.Equal("514165", RowText(sheet.PyramidRows(0)))
        Assert.StartsWith("With a 7 Soul Urge", sheet.VowelText)
        Assert.StartsWith("You dream of guiding and fostering the perfect family", sheet.ConsonantText)
        Assert.StartsWith("With more than the expected number of ones", sheet.ControllingText)
        Assert.Contains("Born on the 8th day of the month", sheet.BirthDayText)
        Assert.Contains("Your birth number is '8'", sheet.BirthAdvice)
    End Sub

    <Fact>
    Public Sub LowercaseSpacesAndDots_MatchNative()
        Dim plain = NumerologyMath.Calculate("NATIVE", "08.02.1981")
        Dim shaped = NumerologyMath.Calculate("na tive.", "08.02.1981")
        Assert.Equal(plain.NumberString, shaped.NumberString)
        Assert.Equal(plain.JoinedName, shaped.JoinedName)
    End Sub

    <Fact>
    Public Sub SingleLetter_AndNameWithoutVowels()
        Dim one = NumerologyMath.Calculate("A", "08.02.1981")
        Assert.Equal("A", one.Vowels)
        Assert.Equal(1, one.SoulUrgeNumber)
        Assert.Equal("", one.Consonants)
        Dim consonants = NumerologyMath.Calculate("NTV", "08.02.1981")
        Assert.Equal(0, consonants.VowelCount)
        Assert.Equal("", consonants.VowelText)
    End Sub

    <Fact>
    Public Sub LegacyTableHasNoNine()
        Dim sheet = NumerologyMath.Calculate("ABCDEFGHIJKLMNOPQRSTUVWXYZ", "08.02.1981")
        Assert.Contains(9, sheet.MissingNumbers)
    End Sub

    <Fact>
    Public Sub EmptyNameAndHyphen_AreRejected()
        Assert.Equal("Name is required.", NumerologyMath.RejectReason("", "08.02.1981", False))
        Assert.Equal("Name can contain letters, spaces and dots only.", NumerologyMath.RejectReason("NA-TIVE", "08.02.1981", False))
        Assert.Equal("", NumerologyMath.RejectReason("NA-TIVE", "08.02.1981", True))
        Assert.Equal("Run from Main-Menu. Inputs are Date of birth, Name(optional)", NumerologyMath.RejectReason("NATIVE", "", False))
    End Sub

    <Fact>
    Public Sub GoldenFile_StaysPendingUntilSupplied()
        Dim filePath = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "tests", "Golden", "Numerology.Ganit.txt"))
        If Not File.Exists(filePath) Then Return
        Dim expected = File.ReadAllText(filePath)
        Dim sheet = NumerologyMath.Calculate("NATIVE", "08.02.1981")
        Assert.Equal(expected, sheet.FullText)
    End Sub

    <Fact>
    Public Sub Dashboard_BuildsAtThreeWidths()
        Dim errorText = ""
        Dim worker As New Thread(Sub() errorText = DrawBoards())
        worker.SetApartmentState(ApartmentState.STA)
        worker.Start()
        worker.Join()
        Assert.Equal("", errorText)
    End Sub

    Private Shared Function DrawBoards() As String
        Try
            Dim sheet = NumerologyMath.Calculate("NATIVE", "08.02.1981")
            Dim folder = Path.Combine(Path.GetTempPath(), "nirmala-numerology")
            Directory.CreateDirectory(folder)
            Dim widths = New Integer() {1280, 1366, 1920}
            Dim width As Integer
            For Each width In widths
                Using host As New Form()
                    host.ShowInTaskbar = False
                    host.StartPosition = FormStartPosition.Manual
                    host.Location = New Point(-4000, -4000)
                    host.ClientSize = New Size(width, 768)
                    Dim view As New NumerologyDashboardView(sheet) With {.Dock = DockStyle.Fill}
                    host.Controls.Add(view)
                    host.Show()
                    Application.DoEvents()
                    Using bitmap As New Bitmap(view.Width, view.Height)
                        view.DrawToBitmap(bitmap, New Rectangle(0, 0, view.Width, view.Height))
                        bitmap.Save(Path.Combine(folder, "numerology-" & width.ToString() & ".png"))
                    End Using
                    Assert.IsType(Of NumerologyDashboardView)(host.Controls(0))
                End Using
            Next
            Return ""
        Catch ex As Exception
            Return ex.ToString()
        End Try
    End Function

    Private Shared Function Values(sheet As NumerologyResult) As Integer()
        Dim list As New List(Of Integer)()
        Dim item As LetterValue
        For Each item In sheet.LetterValues
            list.Add(item.Number)
        Next
        Return list.ToArray()
    End Function

    Private Shared Function RowText(row As Integer()) As String
        Dim text = ""
        Dim digit As Integer
        For Each digit In row
            text &= digit.ToString()
        Next
        Return text
    End Function
End Class
