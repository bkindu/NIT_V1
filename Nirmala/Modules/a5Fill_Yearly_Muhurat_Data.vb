' VB6: a5Fill_Yearly_Muhurat_Data. Yearly chandra masa, dosha, and muhurta dates.

Public Module a5Fill_Yearly_Muhurat_Data
    ' VB6: Chandra_Masa_Dates. Martand lunar months, updated 1-May-2016.
    Public Function Chandra_Masa_Dates(ByVal dt2Check As Date) As String
        If dt2Check > #3/17/2018# Then
            MsgBox("Next year's data not entered")
            Chandra_Masa_Dates = ""
            Exit Function
        ElseIf dt2Check >= #3/17/2018# Then
            Txt = "Chaitra"
        ElseIf dt2Check >= #3/1/2018# Then
            Txt = "Phalguna"
        ElseIf dt2Check >= #1/31/2018# Then
            Txt = "Magha"
        ElseIf dt2Check >= #1/2/2018# Then
            Txt = "Pausa"
        ElseIf dt2Check >= #12/3/2017# Then
            Txt = "Margsirsa"
        ElseIf dt2Check >= #11/4/2017# Then
            Txt = "Kartika"
        ElseIf dt2Check >= #10/5/2017# Then
            Txt = "Ashwina"
        ElseIf dt2Check >= #9/6/2017# Then
            Txt = "Bhadrapada"
        ElseIf dt2Check >= #8/7/2017# Then
            Txt = "Shravana"
        ElseIf dt2Check >= #7/9/2017# Then
            Txt = "Ashada"
        ElseIf dt2Check >= #6/9/2017# Then
            Txt = "Jyestha"
        ElseIf dt2Check >= #5/10/2017# Then
            Txt = "Vaisakha"
        ElseIf dt2Check >= #4/11/2017# Then
            Txt = "Chaitra"
        ElseIf dt2Check >= #3/28/2017# Then
            Txt = "Chaitra"
        ElseIf dt2Check >= #2/12/2017# Then
            Txt = "Phalguna"
        End If
        Chandra_Masa_Dates = Txt
    End Function

    ' VB6: Muhurat_Dosha_Manual. Yearly jantri doshas, updated 24-Feb-2017.
    Public Function Muhurat_Dosha_Manual(ByVal dt2Check As Date) As String
        Dim sDosha As String = ""
        If dt2Check >= #3/5/2017# And dt2Check <= #3/12/2017# Then sDosha = sDosha & "   *" & "Hola-Astaka (mainly applicable for places around rivers Sutlej, Vyasa and Ravi, MC/Page 45)"
        If dt2Check >= #2/23/2018# And dt2Check <= #3/1/2018# Then sDosha = sDosha & "   *" & "Hola-Astaka (mainly applicable for places around rivers Sutlej, Vyasa and Ravi, MC/Page 45)"
        If dt2Check >= #9/6/2017# And dt2Check <= #9/20/2017# Then sDosha = sDosha & "   *" & "Shradha-Paksha "
        If (dt2Check >= #10/31/2017# And dt2Check <= #11/4/2017#) Then sDosha = sDosha & "   *" & "Bhishma-Panchaka "
        If (dt2Check >= #10/9/2017# And dt2Check <= #11/9/2017#) Then sDosha = sDosha & "   *" & "Tara-Astha(Guru) "
        If (dt2Check >= #11/13/2017# And dt2Check <= #2/4/2018#) Then sDosha = sDosha & "   *" & "Tara-Astha(Shukar) "
        If (dt2Check >= #8/6/2017# And dt2Check <= #8/10/2017#) Then sDosha = sDosha & "   *" & "Chandra-Grahana "
        If (dt2Check >= #10/12/2018# And dt2Check <= #4/14/2022#) Then sDosha = sDosha & "   *" & "Samvatsar Dosha "
        If (dt2Check >= #2/6/2018# And dt2Check <= #6/9/2018#) Then sDosha = sDosha & "   *" & "Guru Vakri Dosha" : GoTo OutOfVakriGuru
        If (dt2Check >= #3/9/2018# And dt2Check <= #7/11/2018#) Then sDosha = sDosha & "   *" & "Guru Vakri Dosha" : GoTo OutOfVakriGuru
        If (dt2Check >= #4/10/2019# And dt2Check <= #8/11/2019#) Then sDosha = sDosha & "   *" & "Guru Vakri Dosha" : GoTo OutOfVakriGuru
        If (dt2Check >= #5/14/2020# And dt2Check <= #9/13/2020#) Then sDosha = sDosha & "   *" & "Guru Vakri Dosha" : GoTo OutOfVakriGuru
        If (dt2Check >= #6/20/2021# And dt2Check <= #10/18/2021#) Then sDosha = sDosha & "   *" & "Guru Vakri Dosha" : GoTo OutOfVakriGuru
        ' The next line repeats the 2021 interval. The 2022 Guru Vakri dates are not in the source, so they are not guessed here. The new screens read dosha_period.
        If (dt2Check >= #6/20/2021# And dt2Check <= #10/18/2021#) Then sDosha = sDosha & "   *" & "Guru Vakri Dosha"
OutOfVakriGuru:
        Muhurat_Dosha_Manual = sDosha
    End Function

    ' VB6: Muhurta_Data. Martand dates for grih and shop.
    Public Function Muhurta_Data(ByVal dt2Check As Date, ByVal sOptMuh As String) As String
        Dim sT As String = ""
        If sOptMuh = "Grih Arambha Muhurata" Or sOptMuh = "New Griha Parvesha Muhurata" Or
            sOptMuh = "Old Griha Parvesha Muhurata" Or sOptMuh = "Shop Muhurata" Then
        Else
            MsgBox("Correct Spellings of Muhurat required")
            Muhurta_Data = ""
            Exit Function
        End If
        Select Case sOptMuh
            Case "Grih Arambha Muhurata"
                Select Case dt2Check
                    Case #7/20/2016# : sT = "After 16:04hr"
                    Case #7/29/2016# : sT = "After 10:40hr"
                    Case #8/8/2016# : sT = "After 9hr"
                    Case #10/27/2016# : sT = ""
                    Case #11/2/2016# : sT = ""
                    Case #11/11/2016# : sT = "After 9:10hr"
                    Case #11/16/2016# : sT = ""
                    ' Case #11/16/2016# : sT = "Upto 15hr"  ' second label, dead in VB6
                    Case #11/23/2016# : sT = "Upto 16:30hr"
                    Case #11/24/2016# : sT = ""
                    Case #11/25/2016# : sT = ""
                    Case #12/10/2016# : sT = "Upto 8:30hr"
                    Case #1/18/2017# : sT = "Upto 12:50hr"
                    Case #1/19/2017# : sT = "Shukar daan"
                    Case #1/23/2017# : sT = "Upto 13:55hr"
                    Case #2/2/2017# : sT = ""
                    ' Case #2/2/2017# : sT = "Upto 14:50hr"  ' second label, dead in VB6
                    Case #3/1/2017# : sT = ""
                    Case Else : sT = ""
                End Select
            Case "New Griha Parvesha Muhurata"
                Select Case dt2Check
                    Case #1/23/2017# : sT = "Upto 13:55hr"
                    Case #2/2/2017# : sT = ""
                    Case #2/6/2017# : sT = "Upto 14hr"
                    Case #2/13/2017# : sT = "9 to 17hr"
                    Case #2/15/2017# : sT = "11:30 to 18:45hr"
                    Case #2/16/2017# : sT = "Upto 13:40hr"
                    Case #2/18/2017# : sT = "After 19:10hr"
                    Case #2/23/2017# : sT = "After 22:05hr"
                    Case #3/1/2017# : sT = "Upto 15:15hr"
                    Case Else : sT = ""
                End Select
            Case "Old Griha Parvesha Muhurata"
                Select Case dt2Check
                    Case #4/23/2016# : sT = "Upto 10:15hr"
                    Case #4/29/2016# : sT = "After 9:05hr"
                    Case #5/2/2016# : sT = "Upto 8:30hr"
                    Case #5/9/2016# : sT = "Upto 14:50hr"
                    Case #5/12/2016# : sT = ""
                    Case #5/16/2016# : sT = ""
                    Case #5/26/2016# : sT = "After 7:20hr"
                    Case #5/28/2016# : sT = "18:45 to 21:25hr"
                    Case #6/1/2016# : sT = ""
                    Case #6/6/2016# : sT = "Upto 10:30hr"
                    Case #6/9/2016# : sT = "Upto 7:20"
                    Case #6/16/2016# : sT = "Upto 23:15hr"
                    Case #6/18/2016# : sT = "Upto 14hr"
                    Case #7/20/2016# : sT = "Upto 16:5hr"
                    Case #7/21/2016# : sT = "After 15:55hr"
                    Case #7/22/2016# : sT = "Upto 13:55hr"
                    Case #7/25/2016# : sT = ""
                    Case #7/29/2016# : sT = "After 10:45hr"
                    Case #7/30/2016# : sT = "Upto 10:50hr"
                    Case #8/8/2016# : sT = "After 9hr"
                    Case #8/10/2016# : sT = "Upto 10:40hr"
                    Case #8/12/2016# : sT = "15hr to 20:15hr"
                    Case #8/18/2016# : sT = ""
                    Case #10/19/2016# : sT = "19:30 to 24hr"
                    Case #10/20/2016# : sT = "Upto 16:40hr"
                    Case #10/27/2016# : sT = "Upto 19:50hr"
                    Case #10/31/2016# : sT = "Upto 12hr"
                    Case #11/2/2016# : sT = "Upto 18hr"
                    Case #11/9/2016# : sT = "12:45 to 21:50hr"
                    Case #11/11/2016# : sT = "9:15 to 25hr"
                    Case #11/12/2016# : sT = ""
                    Case #11/16/2016# : sT = "Upto 10:15hr"
                    Case #11/19/2016# : sT = ""
                    Case #11/23/2016# : sT = "Upto 16:30hr"
                    Case #11/25/2016# : sT = "After 12:05hr"
                    Case #11/26/2016# : sT = "Upto 15:05hr"
                    Case #12/5/2016# : sT = "After 10:30hr"
                    Case #12/10/2016# : sT = "Upto 8:30hr"
                    Case #1/19/2017# : sT = ""
                    Case #1/20/2017# : sT = "Upto 12:35hr"
                    Case #1/23/2017# : sT = "Upto 13:55hr"
                    Case #1/30/2017# : sT = "Upto 13:55hr"
                    Case #2/1/2017# : sT = ""
                    Case #2/2/2017# : sT = ""
                    Case #2/6/2017# : sT = "Upto 14:55hr"
                    Case #2/13/2017# : sT = "9hr to 16:50hr"
                    Case #2/15/2017# : sT = "11:30 to 18:55hr"
                    Case #2/16/2017# : sT = "Upto 13:40hr"
                    Case #2/17/2017# : sT = "Upto 9:25hr"
                    Case #2/23/2017# : sT = "After 23:2hr"
                    Case #3/1/2017# : sT = "Upto 15:15hr"
                    Case #3/9/2017# : sT = "9 to 11:25hr"
                    Case Else : sT = ""
                End Select
            Case "Shop Muhurata"
                Select Case dt2Check
                    Case #7/20/2016# : sT = "Upto 16:05hr"
                    Case #7/24/2016# : sT = "After 13:40hr"
                    Case #7/25/2016# : sT = "12:30 to 19:45hr"
                    Case #7/27/2016# : sT = "Upto 6:40hr"
                    Case #8/7/2016# : sT = ""
                    Case #8/8/2016# : sT = ""
                    Case #8/22/2016# : sT = "Upto 17hr"
                    Case #8/25/2016# : sT = "12:05 to 20:10hr"
                    Case #8/29/2016# : sT = "After 9:05hr"
                    Case #9/2/2016# : sT = "After 12:25hr"
                    Case #9/3/2016# : sT = ""
                    Case #9/4/2016# : sT = "Upto 16:55hr"
                    Case #10/20/2016# : sT = "After 16:37hr"
                    Case #10/23/2016# : sT = "Upto 12:30hr"
                    Case #10/27/2016# : sT = ""
                    Case #11/2/2016# : sT = "Upto 18hr"
                    Case #11/11/2016# : sT = "9:15 to 16:10hr"
                    Case #11/12/2016# : sT = ""
                    Case #11/16/2016# : sT = ""
                    Case #11/19/2016# : sT = ""
                    Case #11/23/2016# : sT = "Upto 16:30hr"
                    Case #11/24/2016# : sT = ""
                    Case #11/25/2016# : sT = ""
                    Case #11/27/2016# : sT = "Upto 15hr"
                    Case #12/4/2016# : sT = "Upto 9:05hr"
                    Case #12/10/2016# : sT = "Upto 8:30hr"
                    Case #1/18/2017# : sT = "Upto 12:50hr"
                    Case #1/19/2017# : sT = ""
                    Case #1/23/2017# : sT = ""
                    Case #2/2/2017# : sT = ""
                    Case #2/3/2017# : sT = ""
                    Case #2/6/2017# : sT = "Upto 14:55hr"
                    Case #2/13/2017# : sT = "9 to 16:50hr"
                    Case #2/15/2017# : sT = "Upto 11:30hr"
                    ' Case #2/15/2017# : sT = "After 11:30hr"  ' second label, dead in VB6
                    Case #2/16/2017# : sT = "Upto 13:40hr"
                    Case #2/19/2017# : sT = ""
                    Case #3/1/2017# : sT = ""
                    Case #3/2/2017# : sT = "After 14:45hr"
                    Case Else : sT = ""
                End Select
        End Select
        If sT <> "" Then sT = sT & " hrs (Special Muhurta, in IST)"
        Muhurta_Data = sT
    End Function
End Module
