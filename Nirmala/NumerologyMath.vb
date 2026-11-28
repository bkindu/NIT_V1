Imports System.Collections.Generic
Imports System.Globalization
Imports Nirmala.Ui

''' <summary>Same numerology figures as pNumerology. Paragraphs are the legacy sentences.</summary>
Public Module NumerologyMath
    Private Const Letters As String = "ABCDEFGHIJKLMNOPQRSTUVWXYZ"
    Private Const Digits As String = "12345835112345781234666517"
    Private ReadOnly Vowels As String = "AEIOU"

    ''' <summary>Empty when the name and date can be calculated.</summary>
    Public Function RejectReason(name As String, birthDate As String, specialNumber As Boolean) As String
        Return NumerologyCheck.Reject(name, birthDate, specialNumber)
    End Function

    ''' <summary>Figures for one name and birth date. Does not write the print file.</summary>
    Public Function Calculate(name As String, birthDate As String) As NumerologyResult
        Dim result As New NumerologyResult()
        Dim parsed As Date
        TryDate(birthDate, parsed)
        Dim full = If(name, "").Trim().ToUpperInvariant()
        result.FullName = full
        result.BirthDay = parsed.Day
        result.BirthNumber = FnCalcRootNum(parsed.Day)
        result.BirthDayText = BirthParagraph(result.BirthNumber)
        result.BirthAdvice = BirthAdviceText(result.BirthNumber)
        result.LifePathNumber = FnCalcRootNum(parsed.Day + parsed.Month + parsed.Year)
        result.MasterText = MasterSentence(parsed)
        If full = "" Then Return result

        Dim joined = ""
        Dim numbers = ""
        Dim vowelLetters = ""
        Dim consonantLetters = ""
        Dim index As Integer
        For index = 0 To full.Length - 1
            Dim character = full.Substring(index, 1)
            If character = " " OrElse character = "." Then Continue For
            Dim place = Letters.IndexOf(character, StringComparison.Ordinal) + 1
            If place < 1 Then Continue For
            Dim number = CInt(Digits.Substring(place - 1, 1))
            Dim vowel = Vowels.Contains(character, StringComparison.Ordinal)
            result.LetterValues.Add(New LetterValue With {.Letter = character, .Number = number, .IsVowel = vowel})
            joined &= character
            numbers &= number.ToString()
            If vowel Then
                vowelLetters &= character
            Else
                consonantLetters &= character
            End If
        Next
        result.JoinedName = joined
        result.NumberString = numbers
        result.Vowels = vowelLetters
        result.VowelCount = vowelLetters.Length
        result.Consonants = consonantLetters
        result.ConsonantCount = consonantLetters.Length
        result.SoulUrgeNumber = NameRoot(vowelLetters)
        result.VowelText = VowelParagraph(result.SoulUrgeNumber)
        result.ConsonantText = ConsonantParagraph(NameRoot(consonantLetters))
        Dim pair = FnCalcNameNumber(full)
        Dim comma = pair.IndexOf(","c)
        result.CompoundNumber = CInt(pair.Substring(0, comma))
        result.NameNumber = CInt(pair.Substring(comma + 1))
        result.PyramidRows = Pyramid(numbers)
        If result.PyramidRows.Count > 0 Then
            Dim last = result.PyramidRows(result.PyramidRows.Count - 1)
            If last.Length > 0 Then result.PyramidNumber = last(0)
        End If
        CountNumbers(numbers, result)
        result.ControllingText = ControllingParagraph(result.HighestCountNumber)
        result.PlaneText = PlaneSentence(full)
        Return result
    End Function

    ''' <summary>Splits the legacy print into headings and the lines under them.</summary>
    Public Sub ReadPrint(result As NumerologyResult, printed As String)
        If result Is Nothing Then Return
        result.FullText = If(printed, "")
        result.Sections.Clear()
        Dim current As ReadingSection = Nothing
        Dim line As String
        For Each line In result.FullText.Replace(vbLf, "").Split(ChrW(13))
            If line.Length = 0 Then Continue For
            If line(0) <> " "c Then
                current = New ReadingSection With {.Heading = line.Trim()}
                result.Sections.Add(current)
            ElseIf current IsNot Nothing Then
                Dim body = line.TrimStart(" "c)
                If current.Body.Length = 0 Then
                    current.Body = body
                Else
                    current.Body &= vbCrLf & body
                End If
            End If
        Next
    End Sub

    Private Function NameRoot(letters As String) As Integer
        If letters = "" Then Return 0
        Dim pair = FnCalcNameNumber(letters)
        Return CInt(pair.Substring(pair.IndexOf(","c) + 1))
    End Function

    Private Function Pyramid(numbers As String) As List(Of Integer())
        Dim rows As New List(Of Integer())()
        Dim current = numbers
        If current = "" Then Return rows
        rows.Add(ToDigits(current))
        Do While current.Length > 1
            Dim nextRow = ""
            Dim index As Integer
            For index = 1 To current.Length - 1
                Dim sum = CInt(current.Substring(index - 1, 1)) + CInt(current.Substring(index, 1))
                If sum.ToString().Length = 2 Then sum = FnCalcRootNum(sum)
                nextRow &= sum.ToString()
            Next
            current = nextRow
            rows.Add(ToDigits(current))
        Loop
        Return rows
    End Function

    Private Function ToDigits(text As String) As Integer()
        Dim values(text.Length - 1) As Integer
        Dim index As Integer
        For index = 0 To text.Length - 1
            values(index) = CInt(text.Substring(index, 1))
        Next
        Return values
    End Function

    Private Sub CountNumbers(numbers As String, result As NumerologyResult)
        Dim counts(9) As Integer
        Dim index As Integer
        For index = 0 To numbers.Length - 1
            Dim number = CInt(numbers.Substring(index, 1))
            If number >= 1 AndAlso number <= 9 Then counts(number) += 1
        Next
        Dim highest = 0
        Dim which = 0
        For index = 1 To 9
            result.NumberCounts(index - 1) = counts(index)
            If counts(index) = 0 Then result.MissingNumbers.Add(index)
            If counts(index) > highest Then
                highest = counts(index)
                which = index
            End If
        Next
        result.HighestCountNumber = which
        result.HighestCountTimes = highest
        For index = 1 To 9
            If counts(index) = highest AndAlso highest > 0 Then result.TiedNumbers.Add(index)
        Next
    End Sub

    Private Function MasterSentence(born As Date) As String
        Dim total = (born.Day + born.Month + born.Year).ToString()
        If total.Length < 4 Then Return ""
        Dim folded = CInt(total.Substring(0, 1)) + CInt(total.Substring(1, 1)) + CInt(total.Substring(2, 1)) + CInt(total.Substring(3, 1))
        If folded > 9 AndAlso folded < 100 Then
            If folded Mod 11 = 0 Then
                Return "Your Master Number is " & folded.ToString() & " which is higher octave of root number " & FnCalcRootNum(folded).ToString()
            End If
            Return "There is no Master Number for your date of birth."
        End If
        Return ""
    End Function

    ''' <summary>Same plane test as Planes_of_Expression, including the letter T comparison written as the word sT.</summary>
    Private Function PlaneSentence(name As String) As String
        Dim element(4) As Integer
        Dim index As Integer
        For index = 0 To name.Length - 1
            Dim letter = name.Substring(index, 1)
            If letter = "A" OrElse letter = "H" OrElse letter = "J" OrElse letter = "N" OrElse letter = "P" OrElse letter = "G" OrElse letter = "L" Then
                element(1) += 1
            ElseIf letter = "E" OrElse letter = "W" OrElse letter = "D" OrElse letter = "M" Then
                element(2) += 1
            ElseIf letter = "O" OrElse letter = "R" OrElse letter = "I" OrElse letter = "Z" OrElse letter = "B" OrElse letter = "S" OrElse letter = "sT" OrElse letter = "X" Then
                element(3) += 1
            ElseIf letter = "K" OrElse letter = "F" OrElse letter = "Q" OrElse letter = "U" OrElse letter = "Y" OrElse letter = "C" OrElse letter = "V" Then
                element(4) += 1
            End If
        Next
        Dim highest = 0
        For index = 1 To 4
            If element(index) > highest Then highest = element(index)
        Next
        Select Case highest
            Case 1 : Return "You belong to mental plane of expression. You predominantly rely heavily on mind, on reasoning, and using facts to make decisions."
            Case 2 : Return "You belong to physical plane of expression. It suggests the systemic behaviour of the disciplined, the practical, the builder, using energies on the here and how."
            Case 3 : Return "You belong to emotional plane of expression. It develop qualities of imagination, orginality and inspiration guided by emotions and sentiment"
            Case 4 : Return "You belong to intuitive plane of expression. This promote inspiration, idea development, spiritual inclinatiion, and what you might call that sixth sense"
        End Select
        Return ""
    End Function

    Private Function BirthAdviceText(root As Integer) As String
        If root = 4 Then
            Return "Your birth number is '4'. It is written in ancient books" & " not to extend its power as from a worldly standpoint, this number" & " is not a lucky one. It indicates that the native will have to face up" & " and downs, treacheries, mysterious problems in the run of their lives" & " besides heavy responsibility. If wealthy then without happiness,if" & " in love, called on to pay too high a price. You are  advised to use" & " 1,10,19,28 dates of every month for your important works.Instead, use" & " golden brown and yellow colours, Sunday and Monday, diamond or topaz."
        End If
        If root = 8 Then
            Return "Your birth number is '8'. It is advised in ancient books not" & " to increase its power because from a worldly standpoint, this number" & " is not a lucky one. It is indicates that the  native seldom get the" & " reward that they are entitled to. It is related with sacrifices,grave" & " responsibility, anxiety and care, if wealthy then without happiness," & " if successful  in love, called on to pay too high a price. So, you may" & " use 5,14,23 dates, Wednesdays & fridays,light grey white &, glistening" & " materials, or mixed shades (but light),diamond, platinum or silver" & " for favourable results."
        End If
        Return ""
    End Function

    Private Function VowelParagraph(root As Integer) As String
        Select Case root
            Case 1 : Return "With a 1 Soul Urge, you achieve a sense of contentment when you succeed in any type of competition. You need to have the sense that you are a winner at doing what you do. Winning makes you feel accepted and appreciated and these are keys to being fulfilled."
            Case 2 : Return "With a 2 Soul Urge, you have a deep inner need for love and harmony in your life. Resolving problems using mediation and diplomacy produces a warm sense of achievement. When you avoid the pain of stress and conflict, you are well on the road to feeling fulfilled."
            Case 3 : Return "With a 3 Soul Urge, you gain a sense of contentment when you engage in creative endeavors. Exercising your verbal or writing talents to gain status in your environment makes you feel good about yoursel Social interaction and just having a good time produces a sense of fulfillment."
            Case 4 : Return "With a 4 Soul Urge, there is an ever-present need to feel secure in a financial and in a professional sense. You gain happiness in the knowledge your debts are gone and your home environment is solid. When others show appreciation for your knowledge and expertise, you achieve a sense of fulfillment."
            Case 5 : Return "With a 5 Soul Urge, the desire to have complete freedom to be in control of your affairs is paramount in your makeup. Happiness is having the latitude to go where you want to go and do what you want to do. Tasting life in an unrestrained fashion produces a sense of fulfillment."
            Case 6 : Return "With a 6 Soul Urge, having a sense of being needed and appreciated is an always present pressure. You have a strong need for acknowledgment. Fulfillment comes when you are looked up to by your family, friends, or coworkers for the efforts you expend on their behal"
            Case 7 : Return "With a 7 Soul Urge, you have a strong inner need to gain a spiritual sense about the world around you. You have an inborn appreciation for nature and the wonders of the world around you. Fulfillment comes with being able to spend time in solitude and in seeking wisdom."
            Case 8 : Return "With an 8 Soul Urge, you harbor a focused drive to achieve in a material sense and to gain a position of authority and power. Happiness is financial freedom, a well established business or, at least, a very secure job. Status in your environment produces fulfillment."
            Case 9 : Return "With a 9 Soul Urge, you are happiest when you can do something to benefit humanity. You have a strong desire to make a difference in the world. Living life fully and helping where you can produces a sense of fulfillment."
        End Select
        Return ""
    End Function

    Private Function ConsonantParagraph(root As Integer) As String
        Select Case root
            Case 1 : Return "You dream of being a leader and one who is in charge. You want to be known for your courage, daring, and original ideas. You seek unconquered heights. People may get a first impression that you are very aggressive and sure of yoursel"
            Case 2 : Return "You dream of close and meaningful relationships, cooperation with those around you; family and friends. You want to be a peacemaker and mediator. You present an image that you are a very pliable and easygoing person who would be very easy to get along with."
            Case 3 : Return "You dream of artistic expression; writing, painting, music. You would seek to more freely express your inner feeling and obtain more enjoyment from life. You also dream of being more popular, likable, and appreciated."
            Case 4 : Return "You dream of being a very solid citizen that people can depend upon. You strive for organization and predictable order. You want to be recognized as a person with a plan and the discipline to make that plan work like clockwork."
            Case 5 : Return "You dream of being totally free and unrestrained by responsibility. You see yourself conversing and mingling with the natives in many nations, living for adventure and life experiences. You imagine what you might accomplished."
            Case 6 : Return "You dream of guiding and fostering the perfect family in the perfect home. You crave the devotion from offspring and a loving spouse. You picture yourself in the center of a successful domestic unit."
            Case 7 : Return "You dream of having the opportunity to read, study, and shut yourself off from worldly distractions. You can see yourself as a teacher, mystic, or ecclesiastic, spending your life in the pursuit of knowledge and learning."
            Case 8 : Return "You dream of success in the business or political world, of power and control of large material endeavors. You crave authority and recognition of executive skills. Your secret self may have very strong desire to become an entrepreneur."
            Case 9 : Return "You dream of being creative, intellectual, and universal; the selfless humanitarian. You understand the needy and what to help them. You would love to be a person people count on for support and advice."
        End Select
        Return ""
    End Function

    Private Function ControllingParagraph(number As Integer) As String
        Select Case number
            Case 1 : Return "With more than the expected number of ones in your name, you may be very headstrong and even overly assertive in your will to lead. Avoid being too quick to demand your own way."
            Case 2 : Return "You're very considerate of others and have a flair for compromise. Harmony and agreement making may be a major career advantage. You are faithful and adaptable, even to the extent of giving too much. You have a significant appreciate of the arts."
            Case 3 : Return "You have more than your fair share of creative talent. You have the kind of imagination that makes you special in music, painting, writing, design, or other artistic endeavors. Indeed, you may tend to scatter yourself a bit at times. You have a 'gift for gab' and express yourself well."
            Case 4 : Return "If you have more than the average of one 4 in your name, your ability to engage yourself in concrete plans will be a strong trait. You know the value of things and have the willingness to work toward long range goals. You understand details and respect law and order. You may tend to become too rigid and narrow in your thinking."
            Case 5 : Return "With 5 or more 5s, you may have a very restless nature needing much stimulation. It may be hard to apply yourself to any one project because you tend to get too many things going on at the same time. If this number become too heavy in a name, there is a lessening of attention to detail and less respect for law and order. Properly channeled, this excess of 5s aids salesmanship and promotion."
            Case 6 : Return "A more than average number of 6s in the name produces strongly possessed beliefs and emotions. Ideals are strongly held and seldom surrendered. Your humanitarian spirit and sense of generosity may be outstanding traits in your nature. But your leadership and parenting may be too strict and unyielding sometimes. Loyalty is often consider an absolute necessity. Traditions are strong."
            Case 7 : Return "If you are that rare individual who has many 7s in your name, it may be said that you 'dance to a different drummer.' Your mind is highly scientific and proof oriented. You take nothing on faith. Many of your ideas will be considered odd and out of step with most of the world around you. Emotions are very controlled."
            Case 8 : Return "With 2 or more 8s you may have an intensity in your nature that drives toward power and control of others. You have a strong drive to accomplish, work, guide and command. Life may hold many tests and be frustrating at times, but the rewards can be high. Be aware of the stress in your life."
            Case 9 : Return "With many 9s in your name you may be overly sensitive to the world and become an idealist in some aspect of society. You may be generous to a fault. You may take such issues as religion or philosophy to an extreme."
        End Select
        Return ""
    End Function

    Private Function BirthParagraph(root As Integer) As String
        Select Case root
            Case 8 : Return "Born on the 8th day of the month, you have a special gift for business, as you can conceive and plan on a grand scale. You have good executive skills and you're a good judge of values. You should try to own your own business, because you have such a strong desire to be in control. You are generally reliable when it comes to handling money; you can be trusted in this regard. Idealistic by nature, you are never too busy to spend some time on worthwhile causes, especially if managerial support are needed. There is much potential for material success associated with this number. "
        End Select
        Return ""
    End Function

    Private Function TryDate(text As String, ByRef parsed As Date) As Boolean
        parsed = Date.MinValue
        If text Is Nothing OrElse text.Length < 10 Then Return False
        Dim dayText = text.Substring(0, 2)
        Dim monthText = text.Substring(3, 2)
        Dim yearText = text.Substring(text.Length - 4, 4)
        Dim day As Integer
        Dim month As Integer
        Dim year As Integer
        If Not Integer.TryParse(dayText, day) OrElse Not Integer.TryParse(monthText, month) OrElse Not Integer.TryParse(yearText, year) Then Return False
        Try
            parsed = New Date(year, month, day)
        Catch
            Return False
        End Try
        Return True
    End Function
End Module
