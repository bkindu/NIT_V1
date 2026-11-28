Imports System.Collections.Generic
Imports System.Globalization

''' <summary>One letter of the name and the number the legacy table gives it.</summary>
Public NotInheritable Class LetterValue
    Public Property Letter As String = ""
    Public Property Number As Integer
    Public Property IsVowel As Boolean
End Class

''' <summary>One heading and the paragraph the numerology print wrote under it.</summary>
Public NotInheritable Class ReadingSection
    Public Property Heading As String = ""
    Public Property Body As String = ""
End Class

''' <summary>Numerology figures and the legacy paragraphs for one name and date.</summary>
Public NotInheritable Class NumerologyResult
    Public Property FullName As String = ""
    Public Property JoinedName As String = ""
    Public Property LetterValues As New List(Of LetterValue)()
    Public Property NumberString As String = ""
    Public Property Vowels As String = ""
    Public Property VowelCount As Integer
    Public Property SoulUrgeNumber As Integer
    Public Property VowelText As String = ""
    Public Property Consonants As String = ""
    Public Property ConsonantCount As Integer
    Public Property ConsonantText As String = ""
    Public Property NumberCounts As Integer() = New Integer(8) {}
    Public Property MissingNumbers As New List(Of Integer)()
    Public Property HighestCountNumber As Integer
    Public Property HighestCountTimes As Integer
    Public Property TiedNumbers As New List(Of Integer)()
    Public Property ControllingText As String = ""
    Public Property BirthDay As Integer
    Public Property BirthNumber As Integer
    Public Property BirthDayText As String = ""
    Public Property BirthAdvice As String = ""
    Public Property CompoundNumber As Integer
    Public Property NameNumber As Integer
    Public Property PyramidRows As New List(Of Integer())()
    Public Property PyramidNumber As Integer
    Public Property LifePathNumber As Integer
    Public Property PlaneText As String = ""
    Public Property MasterText As String = ""
    Public Property FullText As String = ""
    Public Property Notice As String = ""
    Public Property Sections As New List(Of ReadingSection)()
End Class

''' <summary>Entry checks for numerology. The calculation stays in the numerology routine.</summary>
Public Module NumerologyCheck
    ''' <summary>Empty when name and date can be sent to the calculator.</summary>
    Public Function Reject(name As String, birthDate As String, specialNumber As Boolean) As String
        If String.IsNullOrWhiteSpace(birthDate) OrElse Not DateFits(birthDate) Then
            Return "Run from Main-Menu. Inputs are Date of birth, Name(optional)"
        End If
        If String.IsNullOrWhiteSpace(name) Then Return "Name is required."
        If specialNumber Then Return ""
        Dim character As Char
        For Each character In name
            Dim upper = Char.ToUpper(character, CultureInfo.InvariantCulture)
            Dim letter = upper >= "A"c AndAlso upper <= "Z"c
            If Not letter AndAlso character <> " "c AndAlso character <> "."c Then
                Return "Name can contain letters, spaces and dots only."
            End If
        Next
        Return ""
    End Function

    Private Function DateFits(text As String) As Boolean
        If text Is Nothing OrElse text.Length < 10 Then Return False
        Dim day As Integer
        Dim month As Integer
        Dim year As Integer
        If Not Integer.TryParse(text.Substring(0, 2), day) Then Return False
        If Not Integer.TryParse(text.Substring(3, 2), month) Then Return False
        If Not Integer.TryParse(text.Substring(text.Length - 4, 4), year) Then Return False
        Try
            Dim parsed = New Date(year, month, day)
            Return parsed.Year = year
        Catch
            Return False
        End Try
    End Function
End Module
