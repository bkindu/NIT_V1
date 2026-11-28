Imports System.Data
Imports System.Drawing.Printing
Imports Microsoft.Data.SqlClient

' VB6: Text_Phalit. Phalit text. SQL through modDB.

Partial Public Class Text_Phalit
    Private Const adStateClosed As Integer = 0
    Private rsPlaceSub As New RsCursor()
    Private rsPlaceSub1 As New RsCursor()
    Public HouseP(12) As CheckBox
    Public HouseN(12) As CheckBox
    Private printRest As String

    Public Sub New()
        InitializeComponent()
        Dim pLeft = {0, 2070, 2850, 3615, 4395, 5160, 5940, 6720, 7485, 8265, 9030, 9810, 10620}
        Dim nLeft = {0, 2070, 2850, 3615, 4395, 5160, 5940, 6720, 7485, 8265, 9030, 9810, 10605}
        For i = 1 To 12
            HouseP(i) = New CheckBox() With {.Text = "H+" & i, .Left = pLeft(i) \ 15, .Top = 24, .Width = 48, .Height = 18}
            HouseN(i) = New CheckBox() With {.Text = "H-" & i, .Left = nLeft(i) \ 15, .Top = 56, .Width = 48, .Height = 18}
            Controls.Add(HouseP(i))
            Controls.Add(HouseN(i))
        Next
    End Sub

    Private Sub SetRtfFont(Optional name As String = Nothing, Optional size As Single = -1)
        Dim n = If(name, RichTextBox1.Font.Name)
        Dim s = If(size < 0, RichTextBox1.Font.Size, size)
        RichTextBox1.Font = New Font(n, s, RichTextBox1.Font.Style)
    End Sub

    Private Sub SetSelFont(Optional name As String = Nothing, Optional size As Single = -1)
        Dim base = If(RichTextBox1.SelectionFont, RichTextBox1.Font)
        Dim n = If(name, base.Name)
        Dim s = If(size < 0, base.Size, size)
        RichTextBox1.SelectionFont = New Font(n, s, base.Style)
    End Sub

    Private Sub ShowDataEntry()
        Dim entry = Application.OpenForms.OfType(Of aData_Entry)().FirstOrDefault()
        If entry Is Nothing Then
            entry = New aData_Entry()
            entry.MdiParent = Me.MdiParent
        End If
        entry.Show()
    End Sub

    ' VB6: Cmd_Print used SelPrint of the current selection.
    Private Sub PrintRtf()
        Nirmala.Ui.PhalitPrintHelper.Print(RichTextBox1.Text, RichTextBox1.Font)
    End Sub

    Private Class RsCursor
        Private table As DataTable
        Private row As Integer
        Public State As Integer
        Public Sub OpenQ(sql As String, ParamArray p() As SqlParameter)
            table = modDB.ExecuteQuery(sql, p)
            row = 0
            State = 1
        End Sub
        Public Sub Close()
            table = Nothing
            row = 0
            State = 0
        End Sub
        Public ReadOnly Property IsEOF As Boolean
            Get
                Return table Is Nothing OrElse row >= table.Rows.Count
            End Get
        End Property
        Public ReadOnly Property RecordCount As Integer
            Get
                If table Is Nothing Then Return 0
                Return table.Rows.Count
            End Get
        End Property
        Public Function Field(name As String) As Object
            If table Is Nothing OrElse row >= table.Rows.Count Then Return ""
            Dim value = table.Rows(row)(name)
            If IsDBNull(value) Then Return ""
            Return value
        End Function
        Public Sub MoveNext()
            row += 1
        End Sub
    End Class
    'General
    Private iPM As Integer 'Paragraph margin
    Private iRow As Integer, iHs As Integer, iPlt As Integer, iLoop As Integer
    Private TxtH As String, TxtP  As String, TxtE  As String
    Private sTitle As String, sTitleMain As String, sTitleSub As String
    
    Private sFile As String, sFileName As String
    Private sStarLine, sAuto_Manual, sDir As String
    
    'Astro-Grammer
    Private iNak108Num As Integer
    Private sRsiNamHPEfont(12) As String, sPltNamHPEfont(10) As String
    Private sBhavFal As String, sBhavKark As String, sGrhInBhv_Bhves As String, sBhav_Karktav_GrhInBhv_Bhves As String
    Private sGrhInBhavFal As String, sBhvesFal As String, sSubjectsOfHsHPE(12) As String
    Private sRowNum_Lrd As String
    
    'Gochar
    Private dtRsiEntry As Date, dtRsiExit As Date
    Private iLagan As Integer, iRas As Integer
    Private sRsi_Entry_Dt As String, sRsi_Entry_Tm As String, sRsi_Exit_Dt As String, sRsi_Exit_Tm As String
    Private sPlt2Find As String, sPltFromDatFile As String


' VB6: cmd_Prediction_Click
Private Sub cmd_Prediction_Click(sender As Object, e As EventArgs) Handles cmd_Prediction.Click
    
    'Call Granths_Softw_Web
    'Call Gochar_Kundhi

    '-----------------------------------------------------------------------
    'Conversion of 'inverted commas' i.e. '"' is  & chr(34) &
    '-----------------------------------------------------------------------
    
    Dim sFontNamTmp As String
    
    'General Assignments
    iPM = 5 'Paragraph margin
    iRasi(1) = FNTGR((dPlt(Z)) / 30) + 1
    'NOTE: The statement "sFilePath = sFilePath" is written in Data-Entry-File. sFilePath is global variable.
    '-----------------------------------------------------------------------
    
    'Selection of Language for RichTextBox1 box
    'The default font for this RichTextBox1 box stand selected in Data_Entry_Form
    'however, in subsequent executions, it is made vacant (sFontName = "") for
    'opting any language in RichTextBox1 Box handling procedure.
    
    If sFontName = "" Then
        If Opt_Langu_H.Checked = True Then
            sFontName = "Kundli"
            SetRtfFont(size:=18)
            sStarLine = StrDup(57 + 17, "¹")
            Opt_Langu_H.Checked = True
        ElseIf Opt_Langu_P.Checked = True Then
            sFontName = "Asees"
            SetRtfFont(size:=14)
            sStarLine = StrDup(57 + 17, "!")
            Opt_Langu_P.Checked = True
        ElseIf Opt_Langu_E.Checked = True Then
            sFontName = "Courier New"
            SetRtfFont(size:=10)
            sStarLine = StrDup(70, "*")
            Opt_Langu_E.Checked = True
        End If
    End If

    SetRtfFont(sFontName)
    '-----------------------------------------------------------------------

    'Various variables corresponding to selected font
    If sFontName = "Kundli" Then
        SetRtfFont(size:=18)
        sStarLine = StrDup(57 + 17, "¹")
        Opt_Langu_H.Checked = True
            
            For iLoop = 1 To 12
                'Hindi Font Name of 12 Rashis
                sRsiNamHPEfont(iLoop) = Choose(iLoop, "es" & Chr(34) & "k", "o`" & Chr(34) & "kHk", "feFkqu", "ddZ", "flag", "dU;k", "rqyk", "o`f'pd", "/ku", "edj", "dqaHk", "ehu")
                                
                If iLoop <= 10 Then sPltNamHPEfont(iLoop) = Choose(iLoop, "yXu", "lw;Z", "panz", "eaxy", "cq/k", "xq#", "'kqØ", "'kfu", "jkgq", "dsrq") 'Hindi language: Lagan,Surya,Chandra,Mangal,Budh,Guru,Shukar,Shani,Rahu,Ketu"
                '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
                Select Case iLoop 'Hindi font: Dvadasha Bhavon se vicharneey Vishay or Padaarth
                    'Pratham bhav se ....... ki vichar kiya jata hai. etc. etc. up to 12th house
                    Case 1: sSubjectsOfHsHPE(iLoop) = "çFke Hkko ls viuh nsg] LoHkko] O;fDrRo vkfn dk fopkj gksrk gSA"
                    Case 2: sSubjectsOfHsHPE(iLoop) = "f}rh; Hkko ls dqVqac] /ku] ok.kh vkfn dk fopkj gksrk gSA"
                    Case 3: sSubjectsOfHsHPE(iLoop) = "r`rh; Hkko ls Hkzkrk] ijkØe] xyk&QsQM+s vkfn dk fopkj gksrk gSA"
                    Case 4: sSubjectsOfHsHPE(iLoop) = "prqFkZ Hkko ls ekrk] nqfu;koh lq[k&lqfo/kk,a] 'kkafr] fo|k] fny] Nkrh]  vkfn dk fopkj gksrk gSA"
                    Case 5: sSubjectsOfHsHPE(iLoop) = "iape Hkko ls larku] cqfð] isV vkfn dk fopkj gksrk gSA"
                    Case 6: sSubjectsOfHsHPE(iLoop) = "NVs Hkko ls ukuds] 'k=q&eqdn~nek] jksx] xqykeh] dtkZ vkfn dk fopkj gksrk gSA"
                    Case 7: sSubjectsOfHsHPE(iLoop) = "lIre Hkko ls thou&lkFkh] oSokfgd thou] xqnkZ] fctul ikVZuj@ daihVhVj vkfn dk fopkj gksrk gSA"
                    Case 8: sSubjectsOfHsHPE(iLoop) = "vkBosa Hkko ls vk;q] chek&olh;r] O;kdqyrk] iSa'ku vkfn dk fopkj gksrk gSA"
                    Case 9: sSubjectsOfHsHPE(iLoop) = "uoe Hkko ls xq#] /keZ] HkkX;] fons'k ;k=k vkfn dk fopkj gksrk gSA"
                    Case 10: sSubjectsOfHsHPE(iLoop) = "n'ke Hkko ls firk] vkthfodk] jktnjckj] LVsVl vkfn dk fopkj gksrk gSA"
                    Case 11: sSubjectsOfHsHPE(iLoop) = ",dkn'k Hkko ls vkenu ds lk/ku] fxQV] ykHk vkfn dk fopkj gksrk gSA"
                    Case 12: sSubjectsOfHsHPE(iLoop) = "}kn'k Hkko ls [kpsZ] gkfu] xqIr 'k=q@fpark vkfn dk fopkj gksrk gSA"
                End Select
                '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
                
            Next iLoop
            
    ElseIf sFontName = "Asees" Then
        SetRtfFont(size:=14)
        sStarLine = StrDup(57 + 17, "!")
        Opt_Langu_P.Checked = True
            For iLoop = 1 To 12
                'Punjabi font Name of 12 Rashis
                sRsiNamHPEfont(iLoop) = Choose(iLoop, "w/y", "fpqy", "fwEB", "eoe", "f;zx", "ezfBnk", "s[bk", "fpqPfue", "XB", "weo", "e[zG", "whB")
                'Punjabi font Name of 9 Grahas
                If iLoop <= 10 Then sPltNamHPEfont(iLoop) = Choose(iLoop, "brB", ";{oi", "uzdo", "wzrb", "p[ZX", "r[o{", "P[Zeo", "PBh", "okj{", "e/s{") 'Punjabi language: Lagan,Surya,Chandra,Mangal,Budh,Guru,Shukar,Shani,Rahu,Ketu"
                    '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
                    Select Case iLoop 'Punjabi font: Dvadasha Bhavon se vicharneey Vishay
                        'Pratham bhav se ....... ki vichar kiya jata hai. etc. etc. up to 12th house
                        Case 1: sSubjectsOfHsHPE(iLoop) = "gfjb/ xo s'A nkgDh d/j, ;[Gkn, PyPhns nkfd dk ftuko j[zdk j?."
                        Case 2: sSubjectsOfHsHPE(iLoop) = "d[Zi/ xo s'A eNz[p, XB, tkDh nkfd dk ftuko j[zdk j?."
                        Case 3: sSubjectsOfHsHPE(iLoop) = "shi/ xo s'A Gok, ;Zih pKj, gokeqw, rbk, c/cV/ nkfd dk ftuko j[zdk j?."
                        Case 4: sSubjectsOfHsHPE(iLoop) = "xo Bzpo uko s'A wksk, d[fBnkth ;[y ;[ftXktK, xo iwhB, PKsh, fdb Sksh nkfd dk ftuko ehsk iKdk j?."
                        Case 5: sSubjectsOfHsHPE(iLoop) = "gzit/A xo s'A ;zskB, ftfdnk, p[ZXh, g/N, bkNoh nkfd dk ftuko j[zdk j?."
                        Case 6: sSubjectsOfHsHPE(iLoop) = "S/t/A xo s'A BkBe/, d[PwB w[eZdwk, o'r, r[bkwh, eoik nkfd dk ftuko j[zdk j?."
                        Case 7: sSubjectsOfHsHPE(iLoop) = ";Zst/A xo s'A ihtB ;kEh, t?tkfje ;[y, r[odk, fpiB; gkoNBo ezghNhNo nkfd dk ftuko j[zdk j?."
                        Case 8: sSubjectsOfHsHPE(iLoop) = "nZmt/A xo s'A T[wo, phwk t;hns, ftnke[bsk, g?ABPB nkfd dk ftuko j[zdk j?."
                        Case 9: sSubjectsOfHsHPE(iLoop) = "B" & Chr(34) & "t/A xo s'A r[o{, Xow, fe;ws, ftd/P :ksok nkfd dk ftuko eoBk j[zdk j?."
                        Case 10: sSubjectsOfHsHPE(iLoop) = "d;t/A xo s'A fgsk, o'irko, oki dopko, ;N/N; nkfd dk ftuko ehsk iKdk j?."
                        Case 11: sSubjectsOfHsHPE(iLoop) = "frnkot/A xo s'A nkwdB d/ ;kXB, frcN, soQK soQK d/ bkG nkfd dk ftuko j[zdk j?."
                        Case 12: sSubjectsOfHsHPE(iLoop) = "pkoQt/A xo s'A you/, B[e;kB, r[gs fuzsk, r[gs PZso{ nkfd dk ftuko j[zdk j?."
                    End Select
                    '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
            Next iLoop
    
    ElseIf sFontName = "Courier New" Then
        SetRtfFont(size:=10)
        sStarLine = StrDup(70, "*")
        Opt_Langu_E.Checked = True
            
            For iLoop = 1 To 12
                'English font Name of 12 Rashis
                sRsiNamHPEfont(iLoop) = Choose(iLoop, "Mesha", "Vrisha", "Mithuna", "Karka", "Simha", "Kanya", "Tula", "Vrischika", "Dhanu", "Makara", "Kumbha", "Meena")
                'English font Name of Lagna + 9 Grahas + 2 blanks "" to fill index of 12 in For-Next loop.
                If iLoop <= 10 Then sPltNamHPEfont(iLoop) = Choose(iLoop, "Lagan", "Surya", "Chandra", "Mangla", "Budha", "Guru", "Shukar", "Shani", "Rahu", "Ketu")
                    '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
                    Select Case iLoop 'English font: Dvadasha Bhavon se vicharneey Vishay
                        'Pratham bhav se ....... ki vichar kiya jata hai. etc. etc. up to 12th house
'                        Case 1: sSubjectsOfHsHPE(iLoop) = "gfjb/ xo s'A nkgDh d/j, ;[Gkn, PyPhns nkfd dk ftuko j[zdk j?."
'                        Case 2: sSubjectsOfHsHPE(iLoop) = "d[Zi/ xo s'A eNz[p, XB, tkDh nkfd dk ftuko j[zdk j?."
'                        Case 3: sSubjectsOfHsHPE(iLoop) = "shi/ xo s'A Gok, ;Zih pKj, gokeqw, rbk^c/cV/ nkfd dk ftuko j[zdk j?."
'                        Case 4: sSubjectsOfHsHPE(iLoop) = "u" & Chr(34) & "E/ xo s'A wksk, d[fBnkth ;[y^;[ftXktK, xo^iwhB, PKsh, fdb^Sksh nkfd dk ftuko ehsk iKdk j?."
'                        Case 5: sSubjectsOfHsHPE(iLoop) = "gzit/A xo s'A ;zskB, ftfdnk, p[ZXh, g/N, bkNoh nkfd dk ftuko j[zdk j?."
'                        Case 6: sSubjectsOfHsHPE(iLoop) = "S/t/A xo s'A BkBe/, d[PwB^w[eZdwk, o'r, r[bkwh, eoik nkfd dk ftuko j[zdk j?."
'                        Case 7: sSubjectsOfHsHPE(iLoop) = ";Zst/A xo s'A ihtB^;kEh, t?tkfje ;[y, r[odk, fpiB; gkoNBo^ezghNhNo nkfd dk ftuko j[zdk j?."
'                        Case 8: sSubjectsOfHsHPE(iLoop) = "nZmt/A xo s'A T[wo, phwk^t;hns, ftnke[bsk, g?ABPB nkfd dk ftuko j[zdk j?."
'                        Case 9: sSubjectsOfHsHPE(iLoop) = "B" & Chr(34) & "t/A xo s'A r[o{, Xow, fe;ws, ftd/P :ksok nkfd dk ftuko eoBk j[zdk j?."
'                        Case 10: sSubjectsOfHsHPE(iLoop) = "d;t/A xo s'A fgsk, o'irko, oki dopko, ;N/N; nkfd dk ftuko ehsk iKdk j?."
'                        Case 11: sSubjectsOfHsHPE(iLoop) = "frnkot/A xo s'A nkwdB d/ ;kXB, frcN, soQK^soQK d/ bkG nkfd dk ftuko j[zdk j?."
'                        Case 12: sSubjectsOfHsHPE(iLoop) = "pkoQt/A xo s'A you/, B[e;kB, r[gs fuzsk, r[gs PZso{ nkfd dk ftuko j[zdk j?."
                    End Select
                    '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
            Next iLoop
    End If
    '-----------------------------------------------------------------------

'    FileClose(1)
'    FileOpen(1, ".\Phaladesh.Txt", OpenMode.Output)
'    '-----------------------------------------------------------------------

    Tx = "LIFE READING OF " & UCase(sNativeName)
    '(Name of native is printed in English language.)
    '-----------------------------------------------------------------------

    '??????????????????????????????????????????????????????????????????????????????????????????????????
    If opt_Kundali.Checked = True Or opt_Rashi.Checked = True Or opt_Sketch.Checked = True Or opt_Reading.Checked = True Or opt_BhavPhal.Checked = True Or opt_Remedy.Checked = True Or opt_DashaPhal.Checked = True Or opt_NakPhal.Checked = True Or opt_Gems.Checked = True Or opt_YogPhal.Checked = True Or opt_SadeSati.Checked = True Or opt_GocharPhal.Checked = True Or Opt_GocharMoon.Checked = True Or opt_PastBirth.Checked = True Or opt_GocharKundhi.Checked = True Or opt_Numerology.Checked = True Then
        'This condition will be executed in case any option available on the Phalit-Form is selected by the user
        'otherwise whole of the prediction-procedures will be executed, by default.
        If opt_Kundali.Checked = True Then
            Call Janam_Lagan_Kundali 'This is without Bhumika. Hence distinct logic deviced than Gochar below.
            Exit Sub
        ElseIf opt_Rashi.Checked = True Then
            Call Rashi_Name_etc
        ElseIf opt_Sketch.Checked = True Then
            Call BhriguPhal
        ElseIf opt_Reading.Checked = True Then
            Call RashiPhal
        ElseIf opt_BhavPhal.Checked = True Then
            Call Bhav_N_Bhavesh_Phal
        ElseIf opt_Numerology.Checked = True Then
            Call Numerology_1Page
        ElseIf opt_Remedy.Checked = True Then
            Call Remedy
        ElseIf opt_DashaPhal.Checked = True Then
            Call Dasha_Phal
        ElseIf opt_Gems.Checked = True Then
            Call Gem_Prescription
        ElseIf opt_YogPhal.Checked = True Then
            Call YogPhal
        ElseIf opt_SadeSati.Checked = True Then
            Call Sade_Sati
        ElseIf opt_GocharPhal.Checked = True Then
            Call Gochar_Phal
        ElseIf Opt_GocharMoon.Checked = True Then
            sFontNamTmp = sFontName
            sFontName = "Courier New" 'sFontName being used in If-conditions
            SetRtfFont("Courier New")
            SetRtfFont(size:=10)
            Call Gochar_Moon
            Call Display_Life_Reading_in_RichTextBox
            sFontName = sFontNamTmp
            Exit Sub
        ElseIf opt_NakPhal.Checked = True Then
            Call Granths_Softw_Web
        ElseIf opt_PastBirth.Checked = True Then
            Call Past_Birth
        ElseIf opt_GocharKundhi.Checked = True Then
            sFontNamTmp = sFontName
            sFontName = "Courier New" 'sFontName being used in If-conditions
            SetRtfFont("Courier New")
            SetRtfFont(size:=10)
            Call Gochar_Kundhi
'            Call Display_Life_Reading_in_RichTextBox
            sFontName = sFontNamTmp
'            Exit Sub
        End If
        
        Call Display_Life_Reading_in_RichTextBox
        Exit Sub
    End If
    '??????????????????????????????????????????????????????????????????????????????????????????????????

    'In case no option button, available on the Phalit-Form, is selected by the user
    'whole of the prediction-procedures will be executed, by default
    
    'Prediction is compiled through 15 sub-procedures
    'e.g. Rashi_Name_etc, Bhav-Phal, Rashi Phal, Dasha, Numerology etc.
    
'1 Rashi Name, Sun sign, Astha, Vakri, Paya, Manglik
Call Rashi_Name_etc
'-----------------------------------------------------------------------

'Checking, if manual Bhav-Phal or computerised Bhav-Phal.
'If all the +12 houses, -12 houses and Txt_RashiPhal are blank, then Prediction is made Automatically by the program
    X = 0
    Y = 0
    For Z = 1 To 12
        If HouseP(Z).Checked Then X = X + 1
    Next Z
    
    For Z = 1 To 12
        If HouseN(Z).Checked Then Y = Y + 1
    Next Z
    'If (X = 0 And Y = 0 And Txt_RashiPhal.Text = "") Then sAuto_Manual = "AUTO" Else sAuto_Manual = "MANUAL"
    If X = 0 And Y = 0 Then sAuto_Manual = "AUTO" Else sAuto_Manual = "MANUAL"
'----------------------------------------------------

'2  Rashi Phal or any other sign phal.
'   If Rashi is not filled, Moon-sign will be taken in procedure - RashiPhal
    If Txt_RashiPhal.Text <> "" Then
        If Asc(Strings.Left(Txt_RashiPhal.Text, 1)) >= 65 And Asc(Strings.Left(Txt_RashiPhal.Text, 1)) <= 122 Then
            Call BhriguPhal
        Else
            Call RashiPhal
        End If
    Else
        Call RashiPhal
    End If
    '--------------------------------------------------------------------------------

    Call Bhav_N_Bhavesh_Phal    '3 Bhav Phal
    Call Dasha_Phal             '4 Dasha Phal
    Call Numerology_1Page       '5 Numerology basic text only, extending to about 1 page.
    Call Sade_Sati              '6 Sade Sati Vichar
    Call YogPhal                '7 Phaladesh of various Yogas
    Call Remedy                 '8 Remedy of weak planets.

    If Chk_Max_Phaladesh.Checked Then
        Call Past_Birth
        Call YUTI_PHAL
        Call Granths_Softw_Web  '9. Past Life & Nakshatar Phaladesh from other softwares.
        Call Gochar_Phal        '10. Gochar Phal
        Call Gochar_Moon        '11. On 1 page for 1 year.  It changes the whole font size to 8. So abandoned
        Call Gem_Prescription   '12. Gem_Prescription
    End If

    Call Display_Life_Reading_in_RichTextBox

End Sub


' VB6: Display_Life_Reading_in_RichTextBox
Private Sub Display_Life_Reading_in_RichTextBox()
    'Creating RTF file for any future use and
    'Handling of Text in Rich Text Format Box
    
    RichTextBox1.Text = Tx
    
    Dim rtfSize As Single = If(sFontName = "Kundli", 18.0F, If(sFontName = "Courier New", 10.0F, 14.0F))
    SetRtfFont(sFontName, rtfSize)

    RichTextBox1.SelectionStart = 0
    RichTextBox1.SelectionLength = Len("LIFE READING OF " & sNativeName)
    SetSelFont("Arial")

    SetSelFont(size:=10)
    RichTextBox1.SelectionStart = Len("LIFE READING OF " & sNativeName) + 1
    RichTextBox1.SelectionLength = Len(RichTextBox1.Text)
    SetSelFont(sFontName, rtfSize)
    
    RichTextBox1.SelectionStart = 0
    FileClose(1)
    sFontName = "" 'In default (1st cycle), font will be as selected in Data_Entry_Form
    '               In subsequent clicks, User may select any Font
End Sub



' VB6: Rashi_Name_etc
Private Sub Rashi_Name_etc()
    'PURPOSE: Rashi name etc - Preliminary Astro-Definitions
    '         Manglik Yog forms or not.
    'INPUTS: Longitudes of Asc/9-Planets
    
    Dim Z As Integer, iSunSignNum As Integer, iPayaNum As Integer, iPayaNumNak As Integer
    Dim sPayaNam  As String, sManglik_Yog_Forms As String
    Dim sBali As String, sMadhyamBali As String, sNirbal As String, sKarktav(8) As String
    Dim sGandMool As String, sPayaNamNak As String
    Dim sAstPltListHPE As String = "", sVkrPltListHPE As String = "", sRasiSandhiGrhs As String = ""
    sPayaNam = ""
    sPayaNamNak = ""
    '--------------------------------------------------------------------------------------------------

    'To find birth-letter equivalent to 108th Charana of janma-Nakshatra
    iNak108Num = (iBirthNakNum - 1) * 4 + iBirthNakCharan
    '--------------------------------------------------------------------------------------------------

    'Whether Gandmool born or not
    sGandMool = "NO"
    iX = iBirthNakNum
    If iX = 1 Or iX = 9 Or iX = 10 Or iX = 18 Or iX = 19 Or iX = 27 Then sGandMool = "YES"
    '--------------------------------------------------------------------------------------------------
    
    'Manglik Yog forms or not.
    sManglik_Yog_Forms = ""
    
    If iHsOfPlt(4) <> 1 And iHsOfPlt(4) <> 4 And _
       iHsOfPlt(4) <> 7 And iHsOfPlt(4) <> 8 And _
       iHsOfPlt(4) <> 12 Then

        sManglik_Yog_Forms = "NO"
    Else
        sManglik_Yog_Forms = "YES"
    End If
    '--------------------------------------------------------------------------------------------------
    
    'Paya: Rashi-wise
    iPayaNum = iFNR(iRasi(3) - iRasi(1), 12) + 1
    sPayaNam = Choose(iPayaNum, "SVARN", "RAJAT", "TAMAR", "LAUH", "RAJAT", _
                               "SVARN", "TAMAR", "LAUH", "RAJAT", "TAMAR", "SVARN", "LAUH")
    '--------------------------------------------------------------------------------------------------
    
    'Paya: Nakshatra-wise
    If iBirthNakNum >= 6 And iBirthNakNum <= 12 Then
        iPayaNumNak = 1
        sPayaNamNak = "Rajat"
    ElseIf iBirthNakNum >= 18 And iBirthNakNum <= 24 Then
        iPayaNumNak = 2
        sPayaNamNak = "Svaran"
    ElseIf (iBirthNakNum >= 25 And iBirthNakNum <= 27) Or (iBirthNakNum >= 1 And iBirthNakNum <= 2) Then
        iPayaNumNak = 3
        sPayaNamNak = "Tamar"
    ElseIf iBirthNakNum >= 3 And iBirthNakNum <= 5 Then
        iPayaNumNak = 4
        sPayaNamNak = "Lauh"
    End If
    '----------------------------------------
    
    iSunSignNum = FNR(FNTGR(FNQ(dPlt(2) + dAyanamsa)), 12) + 1
    '----------------------------------------

    'Uday Astha and Vakra of Grahas (Combustion & Retrogression of Planets)
    Txt = "": sTxt1 = ""
    For Z = 4 To 8
        If iUA(Z) = 1 Then
            sAstPltListHPE = sAstPltListHPE & sPltNamHPEfont(Z) & " "
        End If
        
        Txt = "": Txt1 = ""
        If iVM(Z) = 1 Then
            sVkrPltListHPE = sVkrPltListHPE & sPltNamHPEfont(Z) & " "
        End If
    Next Z

'==================================================================================================

    'IN ENGLISH LANGUAGE: All text i.e. Rashi name etc - Preliminary Astro-Definitions, Manglik etc.
    Select Case sFontName
    
    Case "Courier New"
        'The 12 Rashies
        TxtE = (Space(iPM) & "Birth Rashi of this native is " & _
                            sRsiNamHPEfont(iRasi(3)) & ".") 'Birth Rashi of this native is Meena.
        '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
        
        'To find birth-letter equivalent to 108th Charana of janma-Nakshatra
        Txt = Choose(iNak108Num, "CHU", "CHE", "CHO", "LA", "LEE", "LU", "LE", "LO", "AA", _
            "EE", "OO", "AEY", "O", "VA", "VEE", "VU", "VEY", "VO", _
            "KAA", "KEE", "KOO", "GHA", "ANJAY", "CHH", "KEY", "KO", "HAA", _
            "HEE", "HOO", "HEY", "HO", "DAA", "DEE", "DOO", "DEY", "DO", _
            "MAA", "MEE", "MEE", "MEY", "MO", "TAA", "TEE", "TOO", "TEY", _
            "TO", "PAA", "PEE", "PU", "SHA", "ANA", "THH", "PEY", "PO", _
            "RA", "REE", "ROO", "REY", "RO", "TA(TA)", "TEE(T)", "TOO", "TEY", _
            "TO", "NAA", "NEE", "NU", "NEY", "NO", "YAA", "YEE", "YOO", _
            "YEY", "YO", "BHA", "BHEE", "BHOO", "DHA", "FA", "DHH", "BHEY", _
            "BHO", "JAA", "JEE", "KHEE", "KHOO", "KHEY", "KHOY", "GAA", "GEE", _
            "GOO", "GEY", "GO", "SAA", "SEE", "SOO", "SEY", "SO", "DAA(DA)", "DEE(D)", _
            "DOO", "THA", "JHAA", "ANJA", "DEY(D)", "DO(D)", "CHAA", "CHEE")
            
        'In next line " Birth" has been prefixed with a blank space because this sentence
        'is to be joined with previous sentence (without making new para)
        TxtE = TxtE & " Birth letter of Hindi-alphabet is " & Txt
        '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
        
        Select Case iRasi(3)
            Case 1: Txt = "CHU, CHE, CHO, LA, LEE, LU, LE, LO, AA"
            Case 2: Txt = "EE, OO, AEY, O, VA, VEE, VU, VEY, VO"
            Case 3: Txt = "KAA, KEE, KOO, GHA, ANJAY, CHH, KEY, KO, HAA"
            Case 4: Txt = "HEE, HOO, HEY, HO, DAA, DEE, DOO, DEY, DO"
            Case 5: Txt = "MAA, MEE, MEE, MEY, MO, TAA, TEE, TOO, TEY"
            Case 6: Txt = "TO, PAA, PEE, PU, SHA, ANA, THH, PEY, PO"
            Case 7: Txt = "RA, REE, ROO, REY, RO, TA(TA), TEE(T), TOO, TEY"
            Case 8: Txt = "TO, NAA, NEE, NU, NEY, NO, YAA, YEE, YOO"
            Case 9: Txt = "YEY, YO, BHA, BHEE, BHOO, DHA, FA, DHH, BHEY"
            Case 10: Txt = "BHO, JAA, JEE, KHEE, KHOO, KHEY, KHOY, GAA, GEE"
            Case 11: Txt = "GOO, GEY, GO, SAA, SEE, SOO, SEY, SO, DAA(DA), DEE(D)"
            Case 12: Txt = "DOO, THA, JHAA, ANJA, DEY(D), DO(D), CHAA, CHEE"
        End Select
        
        TxtE = TxtE & " For more name-letters, name can also start from " & Txt
        '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

        'Janma Nakshatra, its charan and status of Gandmoola
        Call NewParaWithIndent4HinPunEng

        Txt = Choose(iBirthNakNum, "ASHWINI", "BHARANI", "KRITIKA", "ROHINI", "MRIGSHIRA", _
            "ARDRA", "PUNARVASU", "PUSHYA", "ASHLESHA", "MAGHA", _
            "P.PHALGUNI", "U.PHALGUNI", "HAST", "CHITRA", "SWATI", _
            "VISHAKHA", "ANURADHA", "JYESTHA", "MOOLA", "P.SHADA", _
            "U.SHADA", "SHRAWAN", "DHANISTHA", "SHATBHISHA", "P.BHADRAPAD", _
            "U.BHADRAPAD", "REVATI")
            
        Txt1 = Choose(iBirthNakCharan, "first", "second", "third", "fourth")

        TxtE = TxtE & "You are born in constellation named " & Txt & " (and in " & Txt1 & " quarter " & _
            "of this constellation),"
        
        If sGandMool = "NO" Then
            TxtE = TxtE & " therefore you are NOT GANDMOOL BORN."
        Else
            TxtE = TxtE & " therefore you are GANDMOOL BORN."
        End If
        '~~~~~~~~~~~~~~~~~~~~~~~
        
        'Paya Vichar (Lagna-Chandra-Difference and Nakshatra-wise)
        Call NewParaWithIndent4HinPunEng
        
        Select Case sPayaNam
            '???MR Verification
            Case "SVARN": Txt = "As per Shastras, your Paya is " & sPayaNam & _
                ". To take birth in this 'Savarna Pada' is a little 'Ashubha'." & _
                "This calculation of Paya has been done Rashi-wise but some Shastras " & _
                "advise to consider Nakshatra-wise.  This way, your Paya is " & sPayaNamNak
            Case "RAJAT": Txt = "As per Shastras, your Paya is " & sPayaNam & _
                ". To take birth in this 'Rajata Pada is to some extent good." & _
                "This calculation of Paya has been done Rashi-wise but some Shastras " & _
                "advise to consider Nakshatra-wise.  This way, your Paya is " & sPayaNamNak
            Case "TAMAR": Txt = "As per Shastras, your Paya is " & sPayaNam & _
                ". To take birth in this 'Tamar Pada' is very good." & _
                "This calculation of Paya has been done Rashi-wise but some Shastras " & _
                "advise to consider Nakshatra-wise.  This way, your Paya is " & sPayaNamNak
            Case "LAUH": Txt = "As per Shastras, your Paya is " & sPayaNam & _
                ". To take birth in Lauh Pada is not so good." & _
                "This calculation of Paya has been done Rashi-wise but some Shastras " & _
                "advise to consider Nakshatra-wise.  This way, your Paya is " & sPayaNamNak
        End Select
        
    TxtE = TxtE & Txt
    '----------------------------------------

    'What is name of Sun sign of the native
    Call NewParaWithIndent4HinPunEng
    
    Txt = CStr(Choose(iSunSignNum, "Aries", "Taurus", "Gemini", _
        "Cancer", "Leo", "Virgo", "Libra", "Scorpio", _
        "Sagittarius", "Capricorn", "Aquarius", "Pisces"))
    
    TxtE = TxtE & "Your sunsign is " & Txt
    '----------------------------------------

    'Uday-Astha of Grahas (Combustion and Retrogression of planets)
    Call NewParaWithIndent4HinPunEng
    
    If sAstPltListHPE = "" Then
        TxtE = TxtE & "At your birth time, no planet is Astha (combust)."
    Else
        TxtE = TxtE & sAstPltListHPE & "planet(s) is/are Astha (combust) at your birth time."
    End If
    '----------------------------------------
    
    'Retrogression of planets (Vakri Margi Graha): English Language
    Call NewParaWithIndent4HinPunEng
    
    If sVkrPltListHPE = "" Then
        TxtE = TxtE & "At your birth time, no planet is Vakri(in retrograde motion)."
    Else
        TxtE = TxtE & "At your birth time, planet(s) " & sVkrPltListHPE & "is/are Vakri(in retrograde motion)."
    End If
    '----------------------------------------
    
    'ENGLISH: Manglik Yog display
    Call NewParaWithIndent4HinPunEng
'    Call Manglik_Yoga
    If sManglik_Yog_Forms = "YES" Then
        TxtE = TxtE & "Manglik Yoga forms in this Janam-Kundali. This is generalised statement for Manglik Yoga. Detail may be discussed with me in person."
    Else
        TxtE = TxtE & "Manglik Yoga does not form in this Janam-Kundali."
    End If
    '----------------------------------------
    
    'ENGLISH: Planets on Rashi Sandhi
    Call NewParaWithIndent4HinPunEng
    
    For Z = 1 To 10
        dX = CInt(Strings.Mid(Format_RAKV(FNQ(dPlt(Z))), 4, 2)) 'Only Ans of Lagan or of any Planet
        
        If dX = 29 Or dX = 0 Then
            sRasiSandhiGrhs = sRasiSandhiGrhs & sPltNamHPEfont(Z) & " "
        End If
    Next Z

    If sRasiSandhiGrhs = "" Then
        TxtE = TxtE & "No planet is at Rashi-Sandhi (conjunction of a sign) in this Horoscope."
    Else
        TxtE = TxtE & "Planet at Rashi-Sandhi in this Horoscope: " & sRasiSandhiGrhs
    End If
    '----------------------------------------
    
    'ENGLISH: Subject of planets (Karkatav of planets.) and
    'Whether planet is Strong, Weak or Mediocre in strength)
    Call NewParaWithIndent4HinPunEng

    sBali = "This planet is strong in your horoscope. So, auspicious results are destined to be realised in these matters." 'Grah Bali Hai
    sMadhyamBali = "This planet is mediocre. So, average results are expected to be realised in related matters." 'Grah Madhyam Hai
    sNirbal = "This planet is weak in the horoscope. So, below average results may be there in some of its matters." 'Grah Nirbal Hai

    sKarktav(2) = "Sun deals .....things" 'Karkatav of Sun
    sKarktav(3) = Space(iPM) & "Moon deals .....things" 'Karkatav of Moon
    sKarktav(4) = Space(iPM) & "Mars deals .....things" 'Karkatav of Mars
    sKarktav(5) = Space(iPM) & "Mercury deals .....things" 'Karkatav of Budh
    sKarktav(6) = Space(iPM) & "Jupiter deals .....things" 'Karkatav of Guru"
    sKarktav(7) = Space(iPM) & "Venus deals .....things" 'Karkatav of Shukar
    sKarktav(8) = Space(iPM) & "Saturn deals .....things" 'Karkatav of Shani
    '----------------------------------------

    Txt = ""
    For Z = 2 To 8
        If iGBPerc(Z) <= 30 Then
            Txt = Txt & sKarktav(Z) & sNirbal
        ElseIf iGBPerc(Z) <= 66 Then
            Txt = Txt & sKarktav(Z) & sMadhyamBali
        Else
            Txt = Txt & sKarktav(Z) & sBali
        End If

        If Z < 8 Then
            Txt = Txt & vbCrLf 'To avoid One unwanted row before starred line.
        End If
    Next Z

    TxtE = TxtE & Txt
    '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    
    tt (TxtE)
'==================================================================================================

'HINDI: All text i.e. Rashi name etc - Preliminary Astro-Definitions, Manglik etc.
   Case "Kundli"
        '----------------------------------------------------------------
       
        'The 12 Rashies for displaying Janam Rashi.
        'Txt = Choose(iRasi(3), "es" & Chr(34) & "k", "o`" & Chr(34) & "k", "feFkqu", "dZd", "flag", "dU;k", "rqyk", "o`f'pd", "/kuq", "edj", "dqEHk", "ehu")
        TxtH = (Space(iPM) & "bl çk.kh dh tUe jkf'k " & _
                sRsiNamHPEfont(iRasi(3)) & " gSA")  'Is prani ki janam rashi Meen hai.
        '----------------------------------------------------------------
    
        '108 name letters for pin-pointing Janam-Nam Akshar
        Txt = Choose(iNak108Num, "pw", "ps", "pks", "yk", "yh", "yw", "ys", "yks", "v", _
           "b", "m", Chr(39), "vks", "ok", "oh", "ow", "os", "oks", _
           "d", "dh", "dq", "?k", "³", "N", "ds", "dks", "g", _
           "gh", "gw", "gs", "gks", "Mk", "Mh", "M", "Ms", "Mks", _
           "ek", "eh", "ew", "es", "eks", "Vk", "Vh", "Vw", "Vs", _
           "Vks", "ik", "ih", "iw", Chr(34) & "k", ".k", "B", "is", "iks", _
           "jk", "jh", "#", "js", "jks", "rk", "rh", "rw", "rs", _
           "rks", "u", "uh", "uw", "us", "uks", ";", ";h", ";w", _
           ";s", ";ks", "Hkk", "Hkh", "Hkw", "/k", "Q", "B", "Hks", _
           "Hkks", "t", "th", "[kh", "[kw", "[ks", "[kks", "xk", "xh", _
           "xw", "xs", "xks", "l", "lh", "lw", "ls", "lks", "n", _
           "nh", "nw", "Fk", ">", "´", "ns", "nks", "pk", "ph")
    
        TxtH = TxtH & " tUe uke eq[;r% ß" & Txt & "Þ v{kj ls 'kq# gksuk pkfg,A "
        '----------------------------------------------------------------

        'Many name-letters from Rashi
        Select Case iRasi(3)
            Case 1: Txt = "ßpw   ps   pks   yk   yh   yw   ys   yks   vÞ"
            Case 2: Txt = "ßb   m   ,   vks   ok   oh   ow   os   oksÞ"
            Case 3: Txt = "ßd   dh   dq   ?k   ³   N  ds   dks  gÞ"
            Case 4: Txt = "ßgh   gw   gs   gks   Mk   Mh   M   Ms   MksÞ"
            Case 5: Txt = "ßek   eh   ew   es   eks   Vk   Vh   Vw   VsÞ"
            Case 6: Txt = "ßVks   ik   ih   iw   " & Chr(34) & "k   .k   B   is   iksÞ"
            Case 7: Txt = "ßjk   jh   #   js   jks   rk   rh   rw   rsÞ"
            Case 8: Txt = "ßrks   u   uh   uw   us   uks   ;   ;h   ;wÞ"
            Case 9: Txt = "ß;s   ;ks   Hkk   Hkh   Hkw   /k   Q   B   HksÞ"
            Case 10: Txt = "ßHkks   t   th   [kh   [kw   [ks   [kks   xk   xhÞ"
            Case 11: Txt = "ßxw   xs   xks   l   lh   lw   ls   lks   nÞ"
            Case 12: Txt = "ßnh   nw   Fk   >   ´   ns   nks   pk   phÞ"
        End Select

        TxtH = TxtH & " oSls " & Txt & " bu v{kjksa ls Hkh uke 'kq# fd;k tk ldrk gSA"
        'Vaise ....... in aksron se bhi nam suru kiya ja sakta hai
        '----------------------------------------------------------------

        'Janam-Nakshatar and status of Gandmool Dosha
        NewParaWithIndent4HinPunEng
        Txt = Choose(iBirthNakNum, "vf'ouh", "Hkj.kh", "d`fÙkdk", "jksfg.kh", "e`xf'kjk", "vknzkZ", "iquoZlq", "i" & Chr(34) & "q;", "vk" & Chr(34) & "ys" & Chr(34) & "kk", "e?kk", "iwokZ QkYxquh", "mÙkjk QkYxquh", "gLr", "fp=k", "Lokrh", "fo'kk[kk", "vuqjk/kk", "T;s" & Chr(34) & "Bk", "ewyk", "iwokZ" & Chr(34) & "kk<+k", "mÙkjk" & Chr(34) & "kk<+k", "Jo.k", "/kfu" & Chr(34) & "Bk", "'krfHk" & Chr(34) & "kk", "iwokZ Hkknzin", "mÙkjk Hkknzin", "jsorh")
        Txt1 = Choose(iBirthNakCharan, "igys", "nwljs", "rhljs", "pkSFks")
        TxtH = TxtH & "tUe u{k= " & Txt & " gSA " & Txt1 & " pj.k dk tUe gSA"
        '~~~~~~~~~~~~~~~~~~~~~~~
        If sGandMool = "NO" Then
            TxtH = TxtH & " tUe xaMewy u{k= esa ugha gqvk gS] bl fopkj ls 'kqð tUe gSA"
        Else
            TxtH = TxtH & " xaMewy u{k= esa tUe gqvk gSA 'kkL= ds vuqlkj fof/kiwoZd mik; gksuk curk gSA"
        End If
        '----------------------------------------------------------------

        'Name of Paya: Hindi Language
        NewParaWithIndent4HinPunEng
        
        Select Case sPayaNam
            Case "SVARN": Txt = "tUe lksus ds ik, esa gqvk gSA" & _
                " bl ik;k esa tUe gksuk dqN v'kqHk gksrk gSA"
            Case "RAJAT": Txt = _
                "tUe pkanh ds ik, esa gqvk gSA" & _
                " bl ik;k esa tUe gksuk dqN 'kqHk gksrk gSA"
            Case "TAMAR": Txt = _
                "tUe rkacs ds ik, esa gqvk gSA" & _
                " bl ik;k esa tUe gksuk cgqr 'kqHk gksrk gSA"
            Case "LAUH": Txt = _
                "tUe yksgs ds ik, esa gqvk gSA" & _
                " bl ik;k esa tUe gksuk vf/kd 'kqHk ugha gksrk gSA"
        End Select
        
        TxtH = TxtH & Txt
        '----------------------------------------------------------------

        'Name of Sun Sign: Hindi Language
        NewParaWithIndent4HinPunEng
        Txt = Choose(iSunSignNum, ",jht", "Vkjl", "tSfeuh", "dSalj", "yhvks", "fojxks", "fycjk", "LdkfiZ;k", "lSfxVsfj;l", "dSifjdkuZ", ",sDosfj;l", "ihlt")
        TxtH = TxtH & "lulkbu " & Txt & " gSA" 'Sun sign Mesh hai.
        '----------------------------------------------------------------

        'Uday-Astha of Grahas (Combustion and Retrogression of planets): HINDI LANGUAGE
        Call NewParaWithIndent4HinPunEng
        
        If sAstPltListHPE = "" Then
            TxtH = TxtH & "eaxy] cq/k] c`gLifr] 'kqØ] 'kfu esa ls dksbZ Hkh vLr ugha gSA"
        Else
            TxtH = TxtH & "bl tUe dqaMyh esa " & sAstPltListHPE & "xzg vLr gSaA"
        End If
        '----------------------------------------
        
        'Retrogression of planets (Vakri Margi Graha): HINDI LANGUAGE
        'Call NewParaWithIndent4HinPunEng
        
        If sVkrPltListHPE = "" Then
            TxtH = TxtH & " eaxy] cq/k] c`gLifr] 'kqØ] 'kfu esa ls dksbZ Hkh xzg oØh ugha gSA"
        Else
            TxtH = TxtH & " bl tUe dqaMyh esa " & sVkrPltListHPE & "xzg oØh gSA"
        End If
        '----------------------------------------
    
        'Manglik Yog display: HINDI Language
        Call NewParaWithIndent4HinPunEng
        If sManglik_Yog_Forms = "YES" Then
            TxtH = TxtH & "tUe dqaMyh esa eaxyhd ;ksx curk gSA ;g lk/kkj.k fopkj gSA lw{erk esa le>us vkSj mik; ds fy, esjs dk;kZy; esa eq>s futh rkSj ls feysaA"
        Else
            TxtH = TxtH & "tUe dqaMyh esa eaxyhd ;ksx ugha curk gSA"
        End If
        '----------------------------------------
        
        'HINDI: Planets on Rashi Sandhi
        Call NewParaWithIndent4HinPunEng
        
        sRasiSandhiGrhs = ""
        For Z = 1 To 10
            dX = CInt(Strings.Mid(Format_RAKV(FNQ(dPlt(Z))), 4, 2)) 'Only Ans of Lagan or of any Planet
            
            If dX = 29 Or dX = 0 Then
                sRasiSandhiGrhs = sRasiSandhiGrhs & sPltNamHPEfont(Z) & " "
            End If
        Next Z

        If sRasiSandhiGrhs = "" Then
            TxtH = TxtH & "yXu] lw;Z] panz] eaxy] cq/k] c`gLifr] 'kqØ] 'kfu esa ls dksbZ Hkh jkf'k laf/k ij ugha gSA " & _
            "jkf'k laf/k ij fLFkr xzg dk Qykns'k [kkl rtcsZ ls gksrk gS] lh/kk daI;wVjkbtM ugha gks ldrkA"
        Else
            TxtH = TxtH & "bl tUe dqaMyh esa jkf'k laf/k ij fLFkr xzg % " & sRasiSandhiGrhs & "A " & _
            "jkf'k laf/k ij fLFkr xzg dk Qykns'k [kkl rtcsZ ls gksrk gS] lh/kk daI;wVjkbtM ugha gks ldrkA"
        End If
        '----------------------------------------
        
        'HINDI: Subject of planets (Karkatav of planets.) and
        'Whether planet is Strong, Weak or Mediocre in strength)
        Call NewParaWithIndent4HinPunEng

        sBali = "bl tUe dqaMyh esa ;g xzg [kwc cyoku gksdj iM+k gSA bu ckrksa esa fo'ks" & Chr(34) & "k 'kqHkrk jgsxhA" 'Grah Bali Hai
        sMadhyamBali = "bl tUe dqaMyh esa ;g xzg lk/kkj.k cyh gSA bu ckrksa esa Bhd Qy feysxkA" 'Grah Madhyam Hai
        sNirbal = "bl tUe dqaMyh esa ;g xzg detksj gksdj iM+k gSA bu ckrksa esa 'kqHkrk de jgsxhA" 'Grah Nirbal Hai
    
        sKarktav(2) = "lw;Z ls firk] jktnjckj&ljdkj] gdwerh 'kfDr&lÙkk] psgjs dk ri&rst] thou 'kfDr&uhjksxrk [kkldj fny dh uhjksxrk vkfn dk fopkj gksrk gSA " 'Karkatar of Sun
        sKarktav(3) = Space(iPM) & "panzek ls ekrk] eu] Nkrh] ;k=k] rjy inkFkZ vkfn dk fopkj gksrk gSA panz ds lwpd 'kCn gSa & izR;qÙkj ¼jSlikSal½] cnyko ¼QYdpq,'u½A " 'Karkatav of Moon
        sKarktav(4) = Space(iPM) & "eaxy ls Hkzkrk] 'k=q] Hkwfe] nsg&'kfDr] ijkØe] jDrfodkj] ltZjh vkfn dk fopkj gksrk gSA eaxy ds lwpd 'kCn gSa & ,suthZ] xeZtks'kh] lfØ;rk ¼,sfDVos'ku½A " 'Karkatav of Mars
        sKarktav(5) = Space(iPM) & "cq/k ls ukuds] fo|k] O;kikj] lapkj] ok.kh vkfn dk fopkj gksrk gSA cq/k ds lwpd 'kCn gSa & oSpkfjd ;k HkkSfrd lapkj ¼dkSE;qfuds'ku½A " 'Karkatav of Budh
        sKarktav(6) = Space(iPM) & "c`gLifr ls larku] xq#] /ku] HkkX;] cqfð vkfn dk fopkj gksrk gSA c`gLifr ds lwpd 'kCn gSa & o`fð] laHkkyA " 'Karkatav of Guru
        sKarktav(7) = Space(iPM) & "'kqØ ls ifr&iRuh] lq[k&vkjke&foykflrk] dyk&laxhr&lqanjrk vkfn dk fopkj gksrk gSA 'kqØ ds lwpd 'kCn gSa & rkyesy@lqjrky] tqM+ko ¼fjysVMuSl½A " 'Karkatav of Shukar
        sKarktav(8) = Space(iPM) & "'kfu ls cqtqxZ] e/;e ;k ghu ukSdjh] nq[k% vkfn dk fopkj gksrk gSA 'kfu ds lwpd 'kCn gSa & lhek&ca/ku ¼fyfeVs'ku½] :[kkiuA " 'Karkatav of Shani
        
        Txt = ""
        For Z = 2 To 8
            If iGBPerc(Z) <= 30 Then
                Txt = Txt & sKarktav(Z) & sNirbal
            ElseIf iGBPerc(Z) <= 66 Then
                Txt = Txt & sKarktav(Z) & sMadhyamBali
            Else
                Txt = Txt & sKarktav(Z) & sBali
            End If
    
            If Z < 8 Then
                Txt = Txt & vbCrLf 'To avoid One unwanted row before starred line.
            End If
        Next Z
    
        TxtH = TxtH & Txt
        '----------------------------------------
        tt (TxtH)
'==================================================================================================

'IN PUNJABI LANGUAGE: All text i.e. Rashi name etc - Preliminary Astro-Definitions, Manglik etc.
    Case "Asees"
        'PUNJABI: The 12 Rashies & display of Rashi Name
        'Txt = Choose(iRasi(3), "w/y", "fpqy", "fwEB", "eoe", "f;zx", "ezfBnk", "s[bk", "fpqPfue", "XB", "weo", "e[zG", "whB")
        TxtP = Space(iPM) & "fJ; gqkDh dh fJ; iBw e[zvbh ftZu iBw okPh " & _
                            sRsiNamHPEfont(iRasi(3)) & " j?. " 'Is prani di janam rashi Meen hai.
        '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

        'PUNJABI: To find birth-letter equivalent to 108th Charana of janma-Nakshatra
        Txt = Choose(iNak108Num, "whB", "u/", "u'", "bk", "bh", "b{", "b/", "b'", "n", "J", "T{", "0J/", "U", "tk", "th", "t{", "t/", "t'", "e", "e", "e{", "x", "C", "S", "e/", "e'", "j", "fj", "j[", "j/", "j'", "vk", "vh", "v", "v/", "v'", "wk", "wh", "w{", "w/", "w'", "Nk", "Nh", "N{", "N/", "N'", "gk", "gh", "g{", "P", "D", "m", "g/", "g'", "ok", "oh", "o{", "o/", "o'", "sk", "sh", "s{", "s/", "s'", "Bk", "Bh", "B{", "B/", "B'", ":", ":h", ":{", ":/", ":'", "Gk", "Gh", "G{", "X", "c", "m", "G/", "G'", "ik", "ih", "yh", "y{", "y/", "y'", "rk", "rh", "r{", "r/", "r'", ";k", ";h", ";{", ";/", ";'", "dk", "dh", "d{", "E", "M", "C", "d/", "d'", "uk", "uh")
        TxtP = TxtP & " iBw dk Bkw " & ChrW(&H2018) & "" & Txt & "" & ChrW(&H2019) & " nZyo s'A fBebdk j?."
        '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
        
        'PUNJABI: Nine Letters of a Rashi for birth name
        Select Case iRasi(3)
            Case 1: Txt = "" & ChrW(&H201C) & "u{   u/   u'   bk   bh   b{   b/   b'   n" & ChrW(&H201D) & "" 'Mesh
            Case 2: Txt = "" & ChrW(&H201C) & "Jh  T{   J/   U    tk   th   t{   t/   t'" & ChrW(&H201D) & "" 'Vrish
            Case 3: Txt = "" & ChrW(&H201C) & "e   eh   e{   x   C   S   e/   e'   j" & ChrW(&H201D) & "" 'Mithun
            Case 4: Txt = "" & ChrW(&H201C) & "fj   j[   j/   j'   vk   vh   v   v/   v'" & ChrW(&H201D) & "" ' Kark
            Case 5: Txt = "" & ChrW(&H201C) & "wk   wh   w{   w/   w'   Nk   Nh   N{   N/" & ChrW(&H201D) & "" 'Simha
            Case 6: Txt = "" & ChrW(&H201C) & "N'   gk   gh   g{   P   D   m   g/   g'" & ChrW(&H201D) & "" 'Kanya
            Case 7: Txt = "" & ChrW(&H201C) & "ok   oh   o{   o/   o'   sk   sh   s{   s/" & ChrW(&H201D) & "" 'Tula
            Case 8: Txt = "" & ChrW(&H201C) & "s'   Bk   Bh   B{   B/   B'   :   :h   :{" & ChrW(&H201D) & "" 'Vrischik
            Case 9: Txt = "" & ChrW(&H201C) & ":/   :'   Gk   Gh   G{   X   c   m   G/" & ChrW(&H201D) & "" 'Dhan
            Case 10: Txt = "" & ChrW(&H201C) & "G'   ik   ih   yh   y{   y/   y'   rk   rh" & ChrW(&H201D) & "" 'Makar
            Case 11: Txt = "" & ChrW(&H201C) & "r{   r/   r'   ;k   ;h   ;{   ;/   ;'   dk" & ChrW(&H201D) & "" 'Kumbh
            Case 12: Txt = "" & ChrW(&H201C) & "dh   d{   E   M   C   d/   d'   uk   uh" & ChrW(&H201D) & "" 'Meen
        End Select
        
        TxtP = TxtP & " i/eo fJ; nZyo s'A Bkw oZyD ftZu fdZes nkT[Adh j't/ sK iBw dk Bkw " & Txt & " nZyoK s'A th oZfynk ik ;edk j?."
        'Jekar janam dk nam rakhan vich dikat oundi hove tan ...... eenah akharan ton vi rakhia ja sakada hai
        '--------------------------------------------------------------------------------------

        'PUNJABI: Janma Nakshatra, its charan and status of Gandmoola
        Call NewParaWithIndent4HinPunEng

        Txt = Choose(iBirthNakNum, "nPtBh", "GoDh", "efosek", "o'jDh", "wforfPok", "nkodok", "g[Bot;{", "g[Zy", "nkyb/Pk", "wyk", "g{otk ckbr[Dh", "T[~sok ckbr[Dh ", "j;s", "fuZsok", ";tksh", "ftPkyk", "nB[okXk", "i/Pmk", "w{bk", "g{otk ykVk", "T[~sok ykVk", "PotD", "XfBPmk", "PsfGyk", "g{otk Gkdogd", "T[~sok Gkdogd", "o/tsh")
        Txt1 = Choose(iBirthNakCharan, "gfjb", "d[Zi/", "shi", "u" & Chr(34) & "E/")
        
        TxtP = TxtP & "iBw dk BSZso " & Txt & " j? ns/ " & Txt1 & " uoD dk iBw j?."
        '~~~~~~~~~~~~~~~~~~~~~~~
        
        If sGandMool = "NO" Then
            TxtP = TxtP & " iBw rzvw{b BSZso ftZu BjhA j'fJnk j?. fJ; fbjki Bkb P[ZX iBw j?."
        Else
            TxtP = TxtP & " rzvw{b BSZso ftZu iBw j'fJnk j?. PkPso w[skpe ftXhg{ote T[gkn j'Dk pDdk j?."
        End If
        '--------------------------------------------------------------------------------------
        
        'PUNJABI: Paya Vichar (Lagna-Chandra-Difference and Nakshatra-wise)
        Call NewParaWithIndent4HinPunEng
        
        Select Case sPayaNam
            Case "SVARN": Txt = _
                "iBw ;'B/ d/ gkt/ ftZu j'fJnk j?. fJ; ftuko nB[;ko iBw P[G j?."
            Case "RAJAT": Txt = _
                "iBw uKdh d/ gkt/ ftZu j'fJnk j?. fJ; ftuko nB[;ko iBw mhe j?."
            Case "TAMAR": Txt = _
                "iBw sKp/ d/ gkt/ ftZu j'fJnk j?. fJ; ftuko nB[;ko iBw pj[s P[G j?."
            Case "LAUH": Txt = "iBw b'j/ d/ gkt/ ftZu j'fJnk j?. fJ; ftuko nB[;ko iBw ;XkoD j?."
        End Select
        
        TxtP = TxtP & Txt
        '----------------------------------------

        'PUNJABI: What is name of Sun sign of the native
        Call NewParaWithIndent4HinPunEng
        
        Txt = Choose(iSunSignNum, "J/ohia", "Nko;", "i?fwBh", "e?A;o", "bhU", "ftor'", "fbpok", ";ekofgU", ";?frN/ohn;", "e?gfoe" & Chr(34) & "oB", "n?et/ohn;", "gh;ia")
        
        TxtP = TxtP & "iBw dk ;B;kJhB " & Txt & " j?."
        '----------------------------------------

        'PUNJABI: Uday-Astha of Grahas (Combustion and Retrogression of planets)
        Call NewParaWithIndent4HinPunEng
        
        If sAstPltListHPE = "" Then
            TxtP = TxtP & "wzrb, p[ZX, fpqj;gsh, P[Zeo ns/ PBh ftZu'A e'Jh th frqj n;s BjhA j?."
        Else
            TxtP = TxtP & "iBw ;w/A n;s frqj L " & sAstPltListHPE
        End If
        '----------------------------------------
    
        'PUNJABI: Retrogression of planets (Vakri Margi Graha): English Language
        Call NewParaWithIndent4HinPunEng
        
        If sVkrPltListHPE = "" Then
            TxtP = TxtP & "brB, ;{oi, uzdo, wzrb, p[ZX, fpqj;gsh, P[Zeo ns/ PBh ftZu'A e'Jh th tZeoh BjhA j?."
        Else
            TxtP = TxtP & "iBw ;w/A tZeoh frqj L " & sVkrPltListHPE
        End If
        '----------------------------------------
    
        'PUNJABI: Manglik Yog display
        Call NewParaWithIndent4HinPunEng
        
        If sManglik_Yog_Forms = "YES" Then
            TxtP = TxtP & "fJ; e[zvbh ftZu wzrbhe :'r pDdk j?. fJj ;XkoD ftuko Bkb j?. pkohe ftuko bJh ns/ T[gkn bJh w/o/ fmekD/ d/ fBih o{g ftZu ;zgoe eo'."
        Else
            TxtP = TxtP & "e[zvbh ftZu wzrbhe :'r BjhA pD fojk j?."
        End If
        '----------------------------------------
    
        'PUNJABI: Planets on Rashi Sandhi
        Call NewParaWithIndent4HinPunEng
        
        For Z = 1 To 10
            dX = CInt(Strings.Mid(Format_RAKV(FNQ(dPlt(Z))), 4, 2)) 'Only Ans of Lagan or of any Planet
            
            If dX = 29 Or dX = 0 Then
                sRasiSandhiGrhs = sRasiSandhiGrhs & sPltNamHPEfont(Z) & " "
            End If
        Next Z

        If sRasiSandhiGrhs = "" Then
            TxtP = TxtP & "brB, ;{oi, uzdo, wzrb, p[ZX, fpqj;gsh, P[Zeo ns/ PBh ftZu'A e'Jh th okPh ;zXh T[~go BjhA j?. " & _
            "okPh ;zXh tkb/ frqj dk cbkd/P yk; siop/ okjhA j[zdk j?, f;ZXk ezfgT{NokJhia BjhA j' ;edk."
        Else
            TxtP = TxtP & "fJ; ez[vbh ftZu okPh ;zXh T[~go gJ/ frqj L " & sRasiSandhiGrhs & ". " & _
            "okPh ;zXh tkb/ frqj dk cbkd/P yk; siop/ okjhA j[zdk j?, f;ZXk ezfgT{NokJhia BjhA j' ;edk."
        End If
        '----------------------------------------
    
    'PUNJABI: Subject of planets (Karkatav of planets.) and
    'Whether planet is Strong, Weak or Mediocre in strength)
    Call NewParaWithIndent4HinPunEng

    sBali = "iBw e[zvbh ftZu fJj frqj ekch pbtkB j' e/ fgnk j?. fJBQK rZbK ftZu ftP/P P[G cb oj/rk." 'Grah Bali Hai
    sMadhyamBali = "iBw e[zvbh ftZu fJj frqj ;XkoD pbh j?. fJBQK rZbK ftZu mhe cb fwb/rk." 'Grah is mediocre in Bal
    sNirbal = "e[zvbh ftZu fJj frqj ewi'o fgnk j?. fJBQK rZbK ;pzXh P[G cb xZN fwb/rk."  'Grah Kamjor Hai.

    sKarktav(2) = ";{oi s'A fgsk, oki dopko, je{wsh skes, fdb, d/j dk tZXDk^c[ZbDk nkfd dk ftuko j[zdk j?. " 'Karkatar of Sun
    sKarktav(3) = Space(iPM) & "uzdowk s'A wksk, wB, Sksh, :ksok, sob gdkoE nkfd dk ftuko j[zdk j?. " 'Karkatav of Moon
    sKarktav(4) = Space(iPM) & "wzrb s'A Gok, d[PwB, iwhB, d/j dh skes, gokeqw, y{B dh yokph, ;oioh nkfd dk ftuko j[zdk j?. " 'Karkatav of Mars
    sKarktav(5) = Space(iPM) & "p[ZX s'A BkBe/, ftfdnk, tgko, ;zuko, nkdkB^gqdkB, ;gbkJh, tkDh nkfd dk ftuko j[zdk j?. " 'Karkatav of Budh
    sKarktav(6) = Space(iPM) & "fpqj;gsh frqj s'A ;zskB, r[o{, XB, fe;ws, p[ZXh nkfd dk ftuko j[zdk j?. " 'Karkatav of Guru
    sKarktav(7) = Space(iPM) & "P[Zeo s'A gsh^gsBh, ;[y^nkokw^ftbk;sk, ebk^;[zdosk^;zrhs, :P nkfd dk ftuko j[zdk j?. " 'Karkatav of Shukar
    sKarktav(8) = Space(iPM) & "PBh s'A pi[orh, wZXw iK BhthA B" & Chr(34) & "eoh, sgZf;nk, :'r^nk;B, d[Zy nkfd dk ftuko ehsk iKdk j?. " 'Karkatav of Shani
    '----------------------------------------

    Txt = ""
    For Z = 2 To 8
        If iGBPerc(Z) <= 30 Then
            Txt = Txt & sKarktav(Z) & sNirbal
        ElseIf iGBPerc(Z) <= 66 Then
            Txt = Txt & sKarktav(Z) & sMadhyamBali
        Else
            Txt = Txt & sKarktav(Z) & sBali
        End If

        If Z < 8 Then
            Txt = Txt & vbCrLf 'To avoid One unwanted row before starred line.
        End If
    Next Z

    TxtP = TxtP & Txt
    '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    
    tt (TxtP)
    'Function tt(Txt) is meant for storing text material in variable named Tx. It adds line break also.
 End Select
 '==================================================================================================
    
    'Horoscope Reading (Rashi name and general definitions) in Hindi, Punjabi and English languages ends here.
End Sub


' VB6: RashiPhal
Private Sub RashiPhal()
    '"RASIP               RASI PHAL     (Originally coded : 18.10.95)
    'Programmed in Hindi and Punjabi during Dec,2007
    'Fine editing during March-2013
    '-------------------------------------------------
    
    'If number 1 through 12 is written in Textbox then this will be taken as Rashi-number otherwise
    'this will be SRMG etc.of YUTI-PHAL.
    
    If Val(Txt_RashiPhal.Text) > 0 And Val(Txt_RashiPhal.Text) < 13 Then
        iX = CInt(Txt_RashiPhal.Text)
    Else
        iX = iRasi(3) 'Program takes itself Rashi Number of Moon for automatic prediction.
    End If
    
    Txt = Trim(CStr(iX))      'Rashi Number for string forming of File Name
    sRow = Trim(CStr(iX))
    sFileName = "R" & Txt '& ".Txt" 'File of Rashi eg 'R1.Txt...R12.Txt'
    '--------------------------------------------------
    
    'tt (sStarLine)
    tt (Chr(12)) 'Start new page from here
    
    
    If sFontName = "Courier New" Then
        sCol = "Rsi_Reading_E"
    ElseIf sFontName = "Kundli" Then
        sCol = "Rsi_Reading_H"
    Else
        sCol = "Rsi_Reading_P"
    End If
    
    Select Case sFontName
        'Case "Kundli": tt ("Qykns'k %") ' Phaladesh  (in Hindi)
        Case "Kundli": Tx = Tx & "Qykns'k %" ' Phaladesh  (in Hindi)
        'Case "Asees": tt ("cbkd/P L")   ' Phaladesh  (in Punjabi)
        Case "Asees": Tx = Tx & "cbkd/P L" ' Phaladesh  (in Punjabi)
        'Case "Courier New": tt ("LIFE READING")
        Case "Courier New": Tx = Tx & "LIFE READING"
    End Select
    '--------------------------------------------------
        
        sSqlQuery = "select * from Sign_Reading where ID =" & sRow
        rsPlaceSub.OpenQ(sSqlQuery)
        tt (rsPlaceSub.Field(sCol))
        SetRtfFont(sFontName)

    '(In function tt(Txt), the whole of text is stored for display to user)
End Sub


' VB6: BhriguPhal
Private Sub BhriguPhal()
    '"BRIGV               (Originally coded on 18.8.95)
    '                     Upgraded in VB on 3.10.2006
    '                     In Hindi and Punjabi Dec,2007
    'Edited during March-2013
    '--------------------------------------------------
    
    If Txt_RashiPhal.Text = "" Then Exit Sub

    'tt (sStarLine) & vbCrLf
    tt (Chr(12)) 'Start new page from here
    
    Select Case sFontName
        'Case "Kundli": tt ("ftUnxh :ih fQYe dh lfØIV %") & Chr(13) ' Jeewan Rupi Film ki script (in Hindi)
        Case "Kundli": Tx = Tx & "ftUnxh :ih fQYe dh lfØIV %" & Chr(13) ' Jeewan Rupi Film ki script (in Hindi)
        'Case "Asees": tt ("fizdrh o{gh fcbw dh ;feqgN") & Chr(13)   ' Zindgi di script (in Punjabi)
        Case "Asees": Tx = Tx & "fizdrh o{gh fcbw dh ;feqgN" & Chr(13) ' Zindgi di script (in Punjabi)
        'Case "Courier New": tt ("LIFE SCRIPT")
        Case "Courier New": Tx = Tx & "LIFE SCRIPT"
    End Select
    
    
        'Text matter regarding Grahas (9 basic and 35 Combinations = 44 files)
        If Txt_RashiPhal.Text = "" Then
            Exit Sub
        Else
            sRow = Trim(UCase(Txt_RashiPhal.Text))
        End If
    
    
        If sFontName = "Courier New" Then
            sCol = "Reading_E" 'Field of Table in Database
        ElseIf sFontName = "Kundli" Then
            sCol = "Reading_H"
        Else
            sCol = "Reading_P"
        End If
        '-----------------------------------------
                           
        sSqlQuery = "select " & sCol & _
            " from Brg_Reading where Brg_Name='" & sRow & "'"
        
        rsPlaceSub.OpenQ(sSqlQuery)
        Tx = Tx & rsPlaceSub.Field(sCol)

End Sub


' VB6: Bhav_N_Bhavesh_Phal
Private Sub Bhav_N_Bhavesh_Phal()
    'Bhav Phal and Bhavesh (in 12 houses) Phal

    '"HOSP  (Originally coded on 18.10.95, now upgraded on 3.10.2006. In Hindi & Pbi Dec,2007)
    'again on 1-May-2011 in VB.Net
    '-------------------------------------------------------------------------------------

    'Inputting random data for testing purpose.
    'Testing of availability of Inputs used in this Module
    'iX = HouseP(1): iY = HouseN(1): iZ = iHsBalPerc(1): Txt = Txt_RashiPhal.Text: Stop
    '-------------------------------------------------------------------------------------
        
                    
        
        
      
    If sFontName = "Courier New" Then Exit Sub
    
    Txt = ""
    Txt1 = ""
    Txt2 = ""
    
    'tt (sStarLine)
    'Start Dasha Phal from new page
    tt (Chr(12))
    '---------------------------------------------------
    
    'Introductory para for Bhav phal, Bhavesh phal.
    Select Case sFontName
        Case "Kundli"
        'Tx = Tx & Chr(13)
        Tx = Tx & "tUe dq.Myh ds }kn'k Hkkoksa dk Qykns'k" & Chr(13) 'Janam Kundali ke bhavon ka phaladesh
        Tx = Tx & "¼tks fdlh dEi;wVj tUe i=h esa ugha feyrk½" & Chr(13) 'Jo kisi kamputer janam patri men nahin milta
        Tx = Tx & "tUe dqaMyh ds 12 Hkko gksrs gSaA çR;sd Hkko dk fopkj uhps Øe'k% fd;k tk jgk gS%&"
        '(Janam kundali ke 12 bhav hote hain. Partyek bhav ka vichar neeche kramasa diya jo raha hai:-)
    Case "Asees"
        'Tx = Tx & Chr(13)
        Tx = Tx & "iBw e[zvbh ftZu xoK dk cb L" & Chr(13)   'Janam Kundali de bhavan da phaladesh
        Tx = Tx & "(i' fe;/ th ezfgT{No iBw gZsoh ftZu BjhA fwbdk)" & Chr(13)  'Jehda kise kamputer janam patri wich nahin milda
        Tx = Tx & "iBw e[zvbh d/ 12 xo j[zd/ jB. jo fJZe dk ftuko j/mK ehsk frnk j?L^"
    Case "Courier New"
        'For English reading in future
    End Select
    
        If sFontName = "Courier New" Then
            sCol = "HReading_E"
        ElseIf sFontName = "Kundli" Then
            sCol = "HReading_H"
        Else
            sCol = "HReading_P"
        End If
        
        Tx = Tx & Space(iPM)
    '-------------------------------------------------------------------------------------
    '
    '????????????????????????????????????????
    If rsPlaceSub.State = True Then rsPlaceSub.Close
        
    If sAuto_Manual = "MANUAL" Then
        '@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@
        For iHs = 1 To 12
            '-----------------------------------
            
            If sFontName = "Courier New" Then
                sCol = "HReading_E"
            ElseIf sFontName = "Kundli" Then
                sCol = "HReading_H"
            Else
                sCol = "HReading_P"
            End If

            
            If HouseP(iHs).Checked Then
                    'Positive Phal of 12 Bhavas
                    sRow = "H" & Trim(Str(iHs))
                ElseIf HouseN(iHs).Checked Then
                    'Negative Phal of 12 Bhavas
                    sRow = "H-" & Trim(Str(iHs))
                Else
                    'Mixed Phal of 12 Bhavas
                    sRow = "H_" & Trim(CStr(iHs))
                End If
                    
                sSqlQuery = "select * from House_Reading where House_Type='" & sRow & "'"
                rsPlaceSub.OpenQ(sSqlQuery)
                
                'Dvadash Bhavon ka bali, madhyam athva nirbal hone ka phal.
                sBhavFal = rsPlaceSub.Field(sCol)
                rsPlaceSub.Close
            '-----------------------------------
            
            Call Bhav_Karktav_etc(iHs)
               
        Next iHs
        '@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@
        
    ElseIf sAuto_Manual = "AUTO" Then
        '@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@
        For iHs = 1 To 12
            '-----------------------------------
            
            If sFontName = "Courier New" Then
                sCol = "HReading_E"
            ElseIf sFontName = "Kundli" Then
                sCol = "HReading_H"
            Else
                sCol = "HReading_P"
            End If
            
            
            If iHsBalPerc(iHs) >= 50 Then 'As Prediction is Yes.  Yes means automatic. (Other is Manual)
                'Positive Phal of 12 Bhavas
                sFileName = "H" & Trim(Str(iHs))
            ElseIf iHsBalPerc(iHs) <= 30 Then
                'Negative Phal of 12 Bhavas
                sFileName = "H-" & Trim(Str(iHs))
            Else
                'Mixed Phal of 12 Bhavas
                sFileName = "H_" & Trim(Str(iHs))
            End If

            'Dvadash Bhavon ka bali, madhyam athva nirbal hone ka phal.
                sSqlQuery = "select * from House_Reading where House_Type='" & sFileName & "'"
                rsPlaceSub.OpenQ(sSqlQuery)
                
                sBhavFal = rsPlaceSub.Field(sCol)
                rsPlaceSub.Close
            
            Call Bhav_Karktav_etc(iHs)
            
        Next iHs
        '@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@
    End If
    '????????????????????????????????????????

End Sub


' VB6: Grah_In_Bhav_N_Lord_in_Bhav_Phal
Private Function Grah_In_Bhav_N_Lord_in_Bhav_Phal(ByVal iHs As Integer) As String
    Grah_In_Bhav_N_Lord_in_Bhav_Phal = ""
    'DEPENDANCY:Bhav_Karktav_GrhInBhv_Bhves
    '           Bhav_Karktav_GrhInBhv_Bhves depends upon Bhav_N_Bhavesh_Phal
    'HL(12) is a global variable, value is obtained from Grammar-module
     
    
    If sFontName = "Courier New" Then
           sCol = "Birth_Read_E" 'Field of Table in Database
    ElseIf sFontName = "Kundli" Then
           sCol = "Birth_Read_H"
    Else
           sCol = "Birth_Read_P"
    End If
    Txt = ""

    '-------------------------------------------
    
    'Effect of a planets in 12 houses
    For Z = 1 To 9
            
            If iHsOfPlt(Z + 1) = iHs Then
                sRowNum_Lrd = CStr(Choose(Z, "SUN", "MON", "MAR", "MER", "JUP", "VEN", "SAT", "RAH", "KET"))
                '-----------------------------------------
                sRowNum_Lrd = sRowNum_Lrd & "-" & Trim(iHs)

                sSqlQuery = "select " & sCol & " from Plt9xHs12_Reading where Plt_Hs_Num='" & sRowNum_Lrd & "'"
                rsPlaceSub.OpenQ(sSqlQuery)
                Tx = Tx & vbCrLf & "    " & rsPlaceSub.Field(sCol)
                rsPlaceSub.Close
            
            End If
    Next Z
    '-------------------------------------------
    
    'Effect of House Load in 12 houses
    If sFontName = "Courier New" Then
        sCol = "LrdxHs_E" 'Field of Table in Database
    ElseIf sFontName = "Kundli" Then
        sCol = "LrdxHs_H"
    Else
        sCol = "LrdxHs_P"
    End If
    Txt = ""

    For Y = 1 To 12  '12 Houses of Kundli
        iX = iHsOfPlt(HL(iHs))  'Placement-House of Lord of House No.iHs

        Txt = "0" & Trim(CStr(iHs))
        sRow = "L" & Strings.Right(Txt, 2)  'Lord of house No. eg 'L01'

        Txt = "0" & Trim(CStr(iX))
    
        sRow = sRow & Strings.Right(Txt, 2) 'Lord of house No. eg 'L0108'
        '-----------------------------------------
        
        If sRow <> "L0100" Then
            Txt = ""
            sSqlQuery = "select " & sCol & _
                " from Lrd12xHs12_Reading where trim(Lrd_in_Hs)='" & sRow & "'"
            rsPlaceSub.OpenQ(sSqlQuery)
            Txt = rsPlaceSub.Field(sCol)
            rsPlaceSub.Close
        End If
        
        If Txt <> "" Then
            tt (Space(iPM) & Txt)
            Txt = ""
            Exit Function
        End If
        '-----------------------------------
    Next Y
    Grah_In_Bhav_N_Lord_in_Bhav_Phal = ""
End Function


' VB6: Dasha_Phal
Private Sub Dasha_Phal()
        'DEPENDENCY : sDashaString(9, 9) - a public array variable
        
        Dim dtFrom As Date, dtTo As Date
        Dim DasaTxtAll As String
        Dim iAge, iDoPrnFrAge, iAgeOfDasaDt As Integer 'Filter for printable Dasas
        Dim sMDasa, sADasa As String
        Dim iBrakt1, iBrakt2 As Integer
        Dim sDtCurE_Fr, sDtCurE_To As String
        Dim Phaladesh_ToDt As Boolean
        '----------------------------------------
        
        
        DasaTxtAll = ""
        Phaladesh_ToDt = True 'Todate should fall within From-To periodicity of
        '                      1st Dasha-Phaladesh of adult

        '@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@
        iAge = Year(Now) - Year(dtBirth) 'Age of native
        sTxt = ""
        For Z = 1 To 9
            For Y = 1 To 9

                Txt = sDashaString(Z, Y)
                If Z = 1 And Y = 1 Then Exit For 'sDashaString(1,1) is incomplete.
                If Txt <> "" Then
                    'Txt = "28.11.1994 to 25.04.1997 (Surya - Surya)"
                    'sDashaString(0, 0)="", sDashaString(1, 0)="" etc.
                    'I did not use 0-8 because while imagining Mahadasa-Antardasa 9x9
                    'is difficult instead of using 0-8 x 0-8

                    'To find relevant Line Number in DataFile of Dasha-Phal
                    'containing 81+81+81=243 rows of data i.e. Hin,Pbi,Eng
                    iBrakt1 = InStr(Txt, "(") + 1
                    iBrakt2 = InStr(Txt, "-") - 1
                    iX = iBrakt2 - iBrakt1 'For past Mahadasha Name
                    iY = Len(Txt) - iBrakt2 'For Antardasha Name

                    sMDasa = Strings.Mid(Txt, iBrakt1, iX)
                    sADasa = Strings.Mid(Txt, iBrakt2 + 3, iY - 3)

                    'Translation of Dt from English to Hindi language
                    sDtCurE_Fr = Strings.Mid(Txt, 1, 10) 'Dasha-Start dt
                    sDtCurE_To = Strings.Mid(Txt, 15, 10) 'Dasha-end dt
                    '----------------------------

                    'Todate should fall within From-To periodicity of
                    '1st Dasha-Phaladesh of adult
                    If Phaladesh_ToDt = True Then
                    
                        dtFrom = DateSerial(Strings.Right(sDtCurE_Fr, 4), Strings.Mid(sDtCurE_Fr, 4, 2), Strings.Left(sDtCurE_Fr, 2))
                        dtTo = DateSerial(Strings.Right(sDtCurE_To, 4), Strings.Mid(sDtCurE_To, 4, 2), Strings.Left(sDtCurE_To, 2))

                        If dtFrom < Today And dtTo > Today Then
                            If (iAgeOfDasaDt > 0 And iDoPrnFrAge > 0) Then 'Modified & is under verification ???MR
                                GoTo PHALADESH_OF_TODATE
                                Phaladesh_ToDt = False
                            End If
                        End If
                    End If
                    '----------------------------

                    'Age of Dasha dt as per each array stored in Main DashaModule.
                    iAgeOfDasaDt = Year(dtTo) - Year(dtBirth)

                    'Phaladesh for all 81 dasha-Andarsha's is not desirable.
                    'If age<20, dashaphal is given 20yr to 50years.
                    'If age>=20, dashaphal is given from Dasha-Printing dt onwards added with 30 years.

                    If iAge < 20 Then
                        iDoPrnFrAge = 20
                    Else
                        iDoPrnFrAge = iAge
                    End If

                    If (iAgeOfDasaDt > iDoPrnFrAge And iAgeOfDasaDt <= iDoPrnFrAge + 50) Then
PHALADESH_OF_TODATE:
                    
                    
                        If sFontName = "Kundli" Then
                            'Forming string as "08-02-1981 to 08-02-1982 (Budh - Ketu)"
                            'Dts converted "08-02-1981 = 08^02^1981"

                            DasaTxtAll = DasaTxtAll & _
                            Replace(sDtCurE_Fr, ".", "-") & " ls " & _
                            Replace(sDtCurE_To, ".", "-") & " rd ¼" & _
                                         English2Hindi(sMDasa) & " esa " & _
                                         English2Hindi(sADasa) & "½" & _
                                         vbCrLf
                            '-----------------------------------------
                            
                            
                            sSqlQuery = "select DasaPhal_H from Dasa_Reading where DasaLord_E='" & "(" & sMDasa & "-" & sADasa & ")'"
                            rsPlaceSub.OpenQ(sSqlQuery)
                            
                            DasaTxtAll = DasaTxtAll & _
                                         Space(iPM) & rsPlaceSub.Field("DasaPhal_H") & _
                                         vbCrLf
                            '-------------------------------------------
                        
                        ElseIf sFontName = "Asees" Then
                            
                            DasaTxtAll = DasaTxtAll & _
                            Replace(sDtCurE_Fr, ".", "^") & " s'A " & _
                            Replace(sDtCurE_To, ".", "^") & " se (" & _
                                         English2Punjabi(sMDasa) & " ftZu " & _
                                         English2Punjabi(sADasa) & ")" & _
                                         vbCrLf

                           sSqlQuery = "select * from Dasa_Reading where DasaLord_E='" & "(" & sMDasa & "-" & sADasa & ")'"
                            rsPlaceSub.OpenQ(sSqlQuery)

                            DasaTxtAll = DasaTxtAll & _
                                         Space(iPM) & CStr(rsPlaceSub.Field("DasaPhal_P")) & _
                                         vbCrLf
                            '-------------------------------------------

                        ElseIf sFontName = "Courier New" Then
                            DasaTxtAll = DasaTxtAll & vbCrLf & _
                            sDtCurE_Fr & " to " & sDtCurE_To & " (" & _
                            sMDasa & " - " & sADasa & ")" & _
                            vbCrLf
                            '-------------------------------------------

                            'Handling of Database.
                            'Appending Dasha-Phal to dt-Maha-Antar-string for printing
                            sSqlQuery = "select DasaPhal_E from Dasa_Reading where DasaLord_E='" & "(" & sMDasa & "-" & sADasa & ")'"
                            rsPlaceSub.OpenQ(sSqlQuery)

                            DasaTxtAll = DasaTxtAll & _
                                         Space(iPM) & CStr(rsPlaceSub.Field("DasaPhal_E")) & _
                                         vbCrLf

                            '-------------------------------------------
'                            iDataSet.Clear()
                        End If

                    End If
                End If
            Next
        Next
        '@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@
        '---------------------------------------------------------------------------

        'PRINTING OF DASHA - HINDI, PUNJABI AND ENGLISH
        'Heading and Introductory of Dasha in Hindi, Punjabi and English
        '-----------------------------------------------------------------------
        
        'Start Dasha Phal from new page
        tt (Chr(12))

        'Bhumika - Introduction (Hindi, Punjabi, English)
        If sFontName = "Kundli" Then
            sX = "DasaPhal_H"
        ElseIf sFontName = "Asees" Then
            sX = "DasaPhal_P"
        ElseIf sFontName = "Courier New" Then
            sX = "DasaPhal_E"
        End If
        
        rsPlaceSub.Close
        sSqlQuery = "select * from Dasa_Reading where ID = 94"
        rsPlaceSub.OpenQ(sSqlQuery)
        'tt (rsPlaceSub.Field(sX))
        Tx = Tx & rsPlaceSub.Field(sX)
        '-----------------------------------------------------------------------
            
        tt (DasaTxtAll) 'Complete applicable Dasha Phal
        '-----------------------------------------------------------------------
        
        'Start new page from here
        tt (Chr(12))

        '"Rasiwise_RajyogKarkaMarak_H" (Hindi, Punjabi, English)
        If sFontName = "Kundli" Then
            sX = "Rasiwise_RajyogKarkaMarak_H"
        ElseIf sFontName = "Asees" Then
            sX = "Rasiwise_RajyogKarkaMarak_P"
        ElseIf sFontName = "Courier New" Then
            sX = "DasaPhal_E"
            'Rasiwise_RajyogKarkaMarak_E not provided in Database
            Exit Sub
        End If
        
        'Bhumika of "Rasiwise_RajyogKarkaMarak_H_P" (Hindi, Punjabi only)
        rsPlaceSub.Close
        sSqlQuery = "select * from Sign_Reading where ID = 13"
        rsPlaceSub.OpenQ(sSqlQuery)
            
        'tt (Space(iPM) & rsPlaceSub.Field(sX) & vbCrLf)
        Tx = Tx & Space(iPM) & rsPlaceSub.Field(sX) & vbCrLf
        rsPlaceSub.Close
        
        
        'Phaladesh of "Rasiwise_RajyogKarkaMarak_H_P" (Hindi, Punjabi only)
        sSqlQuery = "select * from Sign_Reading where ID = " & iRasi(1)
        rsPlaceSub.OpenQ(sSqlQuery)
        
        tt (Space(iPM) & rsPlaceSub.Field(sX) & vbCrLf)
        rsPlaceSub.Close

   End Sub


' VB6: English2Hindi
Private Function English2Hindi(ByVal sTxt As String) As String
    Select Case sTxt
        Case "Ketu": sTxt = "dsrq"
        Case "Sukra": sTxt = "'kqØ"
        Case "Surya": sTxt = "lw;Z"
        Case "Chandra": sTxt = "paæek"
        Case "Mangla": sTxt = "eaxy"
        Case "Rahu": sTxt = "jkgq"
        Case "Guru": sTxt = "xq#"
        Case "Sani": sTxt = "'kfu"
        Case "Budha": sTxt = "cq/k"
    End Select
    English2Hindi = sTxt
End Function


' VB6: English2Punjabi
Private Function English2Punjabi(ByVal sTxt As String) As String

    Select Case sTxt
        Case "Ketu": sTxt = "e/s{"
        Case "Sukra": sTxt = "P[Zeo"
        Case "Surya": sTxt = ";{oi"
        Case "Chandra": sTxt = "uzdowk"
        Case "Mangla": sTxt = "wzrb"
        Case "Rahu": sTxt = "okj{"
        Case "Guru": sTxt = "fpqj;gsh"
        Case "Sani": sTxt = "PBh"
        Case "Budha": sTxt = "p[ZX"
    End Select
    
    English2Punjabi = sTxt
End Function


' VB6: Yuti_Phal_English
Private Sub Yuti_Phal_English()
    'This procedure is other than 'Brg'
    'In real sense, Yuti means conjunction of only 2 planets
    '(not a Yuti available in tri-grahi, chaturgrahi, panch-grahi & so on)
    'Code will be developed in due course of time. ???MR
    'Edited during March-2013

    Exit Sub 'Though Files copied to relevant directory but not practicable
    
    'If sFontName <> "Courier New" Then Exit Sub
    
    'Text matter regarding Grahas (35 Combinations)
    sFileName = sBrg
    '--------------------------------------------------

    'tt (sStarLine)
    'Start Dasha Phal from new page
    tt (Chr(12))

    Tx = Tx & "COMBINATION OF ANY TWO PLANETS IN THE KUNDALI"
    
    
    ' VB6: Print Tx drew on the form. The text is already in Tx.
End Sub


' VB6: YUTI_PHAL
Private Sub YUTI_PHAL()
    'Text matter regarding Grahas (35 Combinations)
    'A compilation from other Softwares.
    'Txt available in Engligh only.
    'TODO : This module inputs SRCN etc. yuties. How to automate?
        
    Exit Sub
    
    Dim FileNam As String, sItemTitle As String
    
                
    If Opt_Langu_E.Checked <> True Then
        Exit Sub
    End If

    FileNam = UCase(Txt_RashiPhal.Text)

    If FileNam = "" Then
        'MsgBox("Fill combination of two planets (YUTI) as SRCN... in relevant box.)")
        Exit Sub
    End If

    sItemTitle = "COMBINATION OF ANY TWO PLANETS IN THE KUNDLI"
    '-----------------------------------------

    sCol = "Reading_E_Granth_Soft_Web" 'Field of Table in Database

    sSqlQuery = "select Reading_E_Granth_Soft_Web " & _
        " from Brg_Reading where Brg_Name ='" & sRow & "'"
    rsPlaceSub.OpenQ(sSqlQuery)
   
    tt (Space(iPM) & CStr(rsPlaceSub.Field("Reading_E_Granth_Soft_Web")))

End Sub


' VB6: Numerology_1Page
Private Sub Numerology_1Page()
   'Numerology as explained by Cheiro (Originally coded around 21.10.95)
   'Input  :1.Date of Birth as: Birth_Date$ (as 08.02.1981),
   'Output :1.Detailed description of root no. (One page)

   Dim iDyOfMon, iRoot_Number As Integer
   
   '--------------------------------------------------------------------------
   'Calculation of Root Number from 10 digit date
   iDyOfMon = DateAndTime.Day(dtBirth) 'Date Number

   If iDyOfMon <= 9 Then
       iRoot_Number = iDyOfMon  'Root Number
   Else
       iRoot_Number = CInt(Val(Strings.Mid(Str(iDyOfMon), 2, 1)) + Val(Strings.Mid(Str(iDyOfMon), 3, 1)))
       If iRoot_Number > 9 Then iRoot_Number = CInt(Val(Strings.Mid(Str(iRoot_Number), 2, 1)) + Val(Strings.Mid(Str(iRoot_Number), 3, 1)))
   End If
   '-----------------------------------------------------------
   
   If sFontName = "Courier New" Then
       sCol = "Reading_E"
   ElseIf sFontName = "Kundli" Then
       sCol = "Reading_H"
   Else
       sCol = "Reading_P"
   End If
   
   'Root Number for string formation of File Name
   sRow = Trim(CStr(iRoot_Number)) 'Field Name i.e. N1...N9

   sSqlQuery = "select " & sCol & _
       " from Numerology_Reading where Num=" & CInt(iRoot_Number)  ' Num is SMALLINT in SQL Server (Access had text)
   rsPlaceSub.OpenQ(sSqlQuery)
   
   tt (Chr(12)) 'Start from new page
   'tt (rsPlaceSub.Field(sCol))
   Tx = Tx & rsPlaceSub.Field(sCol)
   '--------------------------------------------------------------------------
   sTitle = ""

End Sub


' VB6: Remedy
Private Sub Remedy()
    'Remedy of weak planets
    'Txt available in Hindi & Punjabi, not in English .
    
    
    'Start Dasha Phal from new page
    tt (Chr(12))
    
    
    If sFontName = "Courier New" Then
        Exit Sub
    End If

    Dim Lowest As Integer

    iX = 100

    For Z = 2 To 8
        If iGBPerc(Z) < iX Then
            Lowest = Z
            iX = iGBPerc(Z)
        End If
    Next Z

    sRow = CStr(Choose _
        (Lowest - 1, "SRU", "CNU", "MGU", "BDU", "GRU", "SKU", "SNU"))
    '-----------------------------------------

    If sFontName = "Courier New" Then
        sCol = "Reading_E" 'Field of Table in Database
    ElseIf sFontName = "Kundli" Then
        sCol = "Reading_H"
    Else
        sCol = "Reading_P"
    End If

    sSqlQuery = "select " & sCol & _
        " from Upay where trim(Upay)='" & sRow & "'"

    rsPlaceSub.OpenQ(sSqlQuery)
    
    
    'tt (sStarLine)
    'tt (rsPlaceSub.Field(sCol))
    Tx = Tx & rsPlaceSub.Field(sCol)
    '-----------------------------------------
End Sub


' VB6: Gem_Prescription
Private Sub Gem_Prescription()
    'PURPOSE: Prescription of a gem for the native out of various methodologies
            
    Dim dSunDegSyn As Double
    Dim iWeakestHouse  As Integer, iWeakestRashi  As Integer, iWeakestPlanet As Integer
    Dim iStrongestPlanet As Integer, iBirthDyRutNum As Integer
    Dim sGem As String, sGem4RasiHPE(12) As String, sGem4PltHPE(10) As String
    Dim iSunSgnNum As Integer
    '-------------------------------------------------
    
                
    iLagan = FNTGR((dPlt(Z)) / 30) + 1
    
    'Storing names of Gems for corresponding planet numbers as well as Rashi numbers in Array variables
    'sGem4RasiHPE means Gem for Rashi in Hindi, Punjabi and English font
    

    For iZ = 1 To 12
        Select Case sFontName
            '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
            Case "Courier New"
                sGem4RasiHPE(iZ) = Choose(iZ, "Moonga", "Heera", "Panna", "Moti", "Manak", "Panna", "Heera", "Moonga", "Pukhraj", "Neelam", "Neelam", "Pukhraj")
                If iZ <= 10 Then sGem4PltHPE(iZ) = Choose(iZ, "", "Manak", "Moti", "Moonga", "Panna", "Pukhraj", "Heera", "Neelam", "Gomed", "Lasania")
            '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
            Case "Kundli"
                'Gems for 12 Rashies Hindi :   Moonga   Heera   Panna   Moti     Manak    Panna   Heera   Moonga   Pukhraj     Neelam  Neelam  Pukhraj
                sGem4RasiHPE(iZ) = Choose(iZ, "ewaxk", "ghjk", "iUuk", "eksrh", "ek.kd", "iUuk", "ghjk", "ewaxk", "iq[kjkt", "uhye", "uhye", "iq[kjkt")
                If iZ <= 10 Then sGem4PltHPE(iZ) = Choose(iZ, "", "ek.kd", "eksrh", "ew¡xk", "iUuk", "iq[kjkt", "ghjk", "uhye", "xksesn", "ylfu;k")
            '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
            Case "Asees"
                '(Gems of 12 Rasis Pbi: Moonga   Heera   Panna   Moti    Manak   Panna   Heera   Moonga   Pukhraj   Neelam  Neelam  Pukhraj)
                sGem4RasiHPE(iZ) = Choose(iZ, "ewaxk", "ghjk", "iUuk", "eksrh", "ek.kd", "iUuk", "ghjk", "ewaxk", "iq[kjkt", "uhye", "uhye", "iq[kjkt")
                If iZ <= 10 Then sGem4PltHPE(iZ) = Choose(iZ, "", "wkDe", "w'sh", "w{zrk", "gzBk", "g[yoki", "jhok", "Bhbw", "r'w/d", "b;Dhnk")
        End Select
    Next iZ
    '-------------------------------------------------
    
    'The weakest House in Janam-Kundali
    iX = 100
    For Z = 1 To 12
        If iHsBalPerc(Z) < iX Then
            iWeakestHouse = Z
            iX = iHsBalPerc(Z)
        End If
    Next Z
    
    iX = 100
    For Z = 2 To 8
        If iGBPerc(Z) < iX Then
            iWeakestPlanet = Z
            iX = iGBPerc(Z)
        End If
    Next Z
    
    iX = 0
    For Z = 2 To 8
        If iGBPerc(Z) > iX Then
            iStrongestPlanet = Z
            iX = iGBPerc(Z)
        End If
    Next Z
    'iStrongestPlanet
    '===================================================
    
    'SELECTION OF GEM AS PER DIFFERENT SYSTEMS OF GEM-THERAPY
    '----------------------------------------
    
    'Start Dasha Phal from new page
    tt (Chr(12))
            
    '1. Gemstone for the Lord of the ibid weakest house.
    Select Case sFontName
        Case "Courier New"
            'tt (sStarLine)
            
            'Introductory Paras for Gem Prescription
            '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
            sSqlQuery = "select * from Misc where Description ='Gem_Folk1'"
            rsPlaceSub.OpenQ(sSqlQuery)
            
            tt (rsPlaceSub.Field("Reading_E"))
            
            rsPlaceSub.Close
            
            tt (Space(iPM) & "Since house number " & Trim(CStr(HL(iWeakestHouse))) & _
                " is the weakest in your Janam-Kundali, keeping in view this concept, you are required to wear gem " & _
                sGem4PltHPE(HL(iWeakestHouse)))
            'tt (Space(iPM) & sSubjectsOfHsHPE(iWeakestHouse)) '??? Not translated so far.
            tt (Space(iPM) & "Some astrologers opine that wearing of gemstone for an inauspicious house" & _
                            " increases malefic effect. For example, if one wears gemstone for the lord of" & _
                            " 12th house, expenses will increase and loss of wealth will be realised like" & _
                            " feeding milk to a snake and wishing that he will not bite.")
            '----------------------------------------
            tt (Space(iPM) & "Some wise persons opine and prescribe gem for the weakest planet in the Janam-Kundali. Wearing of such gemstone makes the balance of Kundali and mitigates many evils of the Kundali.")
            tt (Space(iPM) & "In your Janam Kundali, planet named " & sPltNamHPEfont(iWeakestPlanet) & " is the weakest, so gemstone " & sGem4PltHPE(iWeakestPlanet) & " may be advised keeping in view this methodology.")
            tt (Space(iPM) & "On the contrary, planet " & sPltNamHPEfont(iStrongestPlanet) & " is the strongest, gemstone " & sGem4PltHPE(iStrongestPlanet) & " can also be suggested opining that it is luckystone for the native.")
        
        Case "Kundli"
            '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
            'tt (sStarLine)
            'Introductory Para for Gem Prescription
            
            sSqlQuery = "select * from Misc where Description ='Gem_Folk1'"
            rsPlaceSub.OpenQ(sSqlQuery)
            
            'tt (rsPlaceSub.Field("Reading_H"))
            Tx = Tx & rsPlaceSub.Field("Reading_H")
            
            rsPlaceSub.Close
            
            '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
            'Apki Kundli men yah bhav nirbal hone se iske swami ka ratan dharan kiya ja sakta hai
            tt (Space(iPM) & "vkidh tUe dqaMyh esa Hkko uacj " & iWeakestHouse & " fucZy gksus ls blds Lokeh dk jRu /kkj.k fd;k tk ldrk gSA")
            'Bhavon ke vishay e.g. Kundali ke pratham bhav se deh, swabhaav aadi ki vichar hota hai....
            tt (Space(iPM) & sSubjectsOfHsHPE(iWeakestHouse))
            '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
            'Kayonki is bhav ka swami _____________ grh hai. Is sidhant se apko _____ ratan pahnana banta hai.
            tt (Space(iPM) & "D;ksafd bl Hkko dk Lokeh " & sPltNamHPEfont(HL(iWeakestHouse)) & " gS] bl flðakr ls vkidks " & sGem4PltHPE(HL(iWeakestHouse)) & " iguuk curk gSA")
            'Samp ko doodh pilane se....
            tt (Space(iPM) & "mijksDr /kkj.kk ij dqN T;ksfrf" & Chr(34) & "k;ksa dh ekU;rk gS fd v'kqHk Hkkos'k dk jRu /kkj.k djokus ls /kkjd ij v'kqHk çHkko gh c<+sxkA vFkkZr }kn'ks'k dk jRu /kkj.k fd;k tk, rks [kpkZ c<+sxk] /ku gkfu gksxh] vkfnA ijarq vU;ksa dh ekU;rk gS fd }kn'ks'k dk jRu /kkj.k djus ls /ku gkfu ls cpko gksxk] vkfnA bl ekU;rk ds vuqlkj lkai dks nw/k fiykus ls og {kek ugha djsxk] cfYd vkSj tgjhyk gksdj Mad ekjsxkA")
            '----------------------------------------
            'Kundali men sabse kamzor grah ko balwan karne ds liye us grah ka ratan dharan karne ls kundali men jaan pad jati hai, is vichar se ratan dharan karne ki prampara hai
            tt (Space(iPM) & "dqaMyh esa lcls detksj xzg dks cyoku djus ds fy, ml xzg dk jRu /kkj.k djus ls dqaMyh esa tku iM+ tkrh gS] bl fopkj ls Hkh jRu /kkj.k djus dh ijaijk gSA")
            'Aapki kundali men _____ grah kamzor hone se, _____ ratan ....
            tt (Space(iPM) & "vkidh dqaMyh esa lcls fucZy xzg " & sPltNamHPEfont(iWeakestPlanet) & " gS] bl fy, dqN fo}ku vkidks " & sGem4PltHPE(iWeakestPlanet) & " jRu fu/kkZfjr dj ldrs gSaA")
            'iske vipreet aapka sabse balwan grah _______ hai. Is lihaj se kuchh jyotirvid aapko _______ ratan pahanva sakte hain. Unke vichar se yah luckystone hai.
            tt (Space(iPM) & "blds foijhr lcls cyoku xzg " & sPltNamHPEfont(iStrongestPlanet) & " gS] bl fygkt ls dqN T;ksfrfoZn vkidks " & sGem4PltHPE(iStrongestPlanet) & " jRu iguok ldrs gSaA muds fopkj ls ;g yDdh LVksu gSA")
        
        Case "Asees"
            '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
            'tt (sStarLine)
            'Introductory Paras for Gem Prescription
            
            sSqlQuery = "select * from Misc where Description ='Gem_Folk1'"
            rsPlaceSub.OpenQ(sSqlQuery)
            
            'tt (rsPlaceSub.Field("Reading_P"))
            Tx = Tx & rsPlaceSub.Field("Reading_P")
            
            rsPlaceSub.Close
            
            '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
            'Apki Kundli men yah bhav nirbal hone se iske swaki ka ratan dharan kiya ja sakta hai
            tt ("1      s[jkvh iBw ez[vbh ftZu xo Bzpo " & iWeakestHouse & " ewi'o j'D eoe/ fJ; xo d/ ;tkwh dk osB XkoD ehsk ik ;edk j?.")
            'Bhavon ke vishay e.g. Kundali ke pratham bhav se deh, swabhaav aadi ki vichar hota hai....
            tt (Space(iPM) & sSubjectsOfHsHPE(iWeakestHouse))
            'Kayonki is bhav da swami    _____________          grah hai. Is sidhant anusar tuhanu _____ ratan pahnana banda hai
            tt (Space(iPM) & "feT[Afe fJ; xo dk ;tkwh " & sPltNamHPEfont(HL(iWeakestHouse)) & " frqj j?, fJ; f;XKs nB[;ko s[jkBz{ " & sGem4PltHPE(HL(iWeakestHouse)) & " Br gfjBDk pDdk j?.")
            'Sapp noo doodh pilaun naal....
            tt (Space(iPM) & "T[go'es XkoDk s/ e[M i'sPhnK dk wkBsk j? fe nP[G Gkt/P dk osB XkoD eotkT[D Bkb Xkoe s/ nP[G n;o jh tX/rk. Gkt fe dtkdP/P dk osB XkoD ehsk ikt/ sK youk tX/rk, XB jkBh j't/rh, nkfd. gozs{ j'oBK dh wkBsk j? fe dtkdP/P dk osB XkoD eoB Bkb XB jkBh s'A pukn j't/rk, nkfd. fJ; fto'Xh wkBsk nB[;ko ;Zg Bz{ d[ZX fgbkT[D Bkb T[j wkc BjhA eo/rk, ;r'A j'o skesto j'e/ vzr/rk.")
            '----------------------------------------
            'Kundali men sabse kamzor grah ko balwan karne ds liye us grah ka ratan dharan karne ls kundali men jaan pad jati hai, is vichar se ratan dharan karne ki prampara hai
            tt (Space(iPM) & "e[zvbh ftZu ;G s'A ewi'o frqj Bz{ pbtkB eoB bJh T[; frqj dk Br XkoD eoB Bkb ez[vbh ftZu ikB g? iKdh j?, fJ; ftuko s'A th Br XkoD eoB dk fotki j?.")
            'Aapki kundali men _____ grah kamzor hone se, _____ ratan ....
            tt (Space(iPM) & "s[jkvh e[zvbh ftZu ;G s'A ewi'o frqj " & sPltNamHPEfont(iWeakestPlanet) & " j?, fJ; bJh e[M ftdtkB s[jkBz{ " & sGem4PltHPE(iWeakestPlanet) & " Br fBoXkos eotk ;ed/ jB.")
            'iske vipreet aapka sabse balwan grah _______ hai. Is lihaj se kuchh jyotirvid aapko _______ ratan pahanva sakte hain. Unke vichar se yah luckystone hai.
            tt (Space(iPM) & "fJ;s'A T[bN ;G s'A pbtkB frqj " & sPltNamHPEfont(iStrongestPlanet) & " j?, fJ; fbjki Bkb e[M i'sPh s[jkBz{ " & sGem4PltHPE(iStrongestPlanet) & " osB gfjBtk ;ed/ jB. T[BQK d/ ftuko Bkb fJj s[jkvk bZeh;N'B j?.")
    End Select
    '--------------------------------------------------

    '2. Chander Rashish Ka Ratan Dharan Karna
    Select Case sFontName
        Case "Courier New"
            tt ("2.     Principle of wearing of gemstone for native's Janam-Rashi is widely followed by the astrologers." & _
                " Following this principle, astrologers opine that in case lord of Chander Rashi is strengthened, overall life of the native will become auspicious.")
            tt (Space(iPM) & "Since your Janam-Rashi (Indian) is  " & _
            Txt & _
            ", as per this system you are required to wear the gemstone " & _
            sGem4RasiHPE(iRasi(3)))
        '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
        Case "Kundli"
            tt ("2      jkf'k dk ux /kkj.k djuk ¼panz jk'kh'k cyoku gks rks dqaMyh cyoku gksxh] bl /kkj.kk ls panz jk'kh'k dk jRu /kkj.k djok;k tkrk gS½")
            tt (Space(iPM) & "vkidh Hkkjrh; tUe jkf'k " & sRsiNamHPEfont(iRasi(3)) & " gS] blfy, vkidks " & sGem4RasiHPE(iRasi(3)) & " iguuk curk gSA")
        '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
        Case "Asees"
            tt ("2H  okPh dk Br XkoD eoBk (uzdo okPh dk ;tkwh pbtkB j't/ sK e[zvbh P[G cb d/t/rh, fJ; XkoDk Bkb uzdo okPh d/ ;tkwh dk osB XkoD eotkfJnk iKdk j?.")
            tt (Space(iPM) & "s[jkvh uzdo okPh " & sRsiNamHPEfont(iRasi(3)) & " j?, fJ; bJh s[jkBz{ " & sGem4RasiHPE(iRasi(3)) & " gfjBDk pDdk j?.")
    End Select
    '--------------------------------------------------

    '3. Sun Sign Ka Ratan Dharan Karna
    dSunDegSyn = FNR(dPlt(2) + dAyanamsa, 360)
    iSunSgnNum = FNTGR(dSunDegSyn / 30) + 1
    
    Select Case sFontName
        Case "Courier New"
            Txt = Choose(iSunSgnNum, "Aries", "Taurus", "Gemini", "Cancer", "Leo", "Virgo'", "Libra", "Scorpio", "Sagittarius", "Capricorn", "Aquarious", "Pisces")
            sGem = Choose(iSunSgnNum, "Ruby , Garnet", "Emerald, Turquoise, Lapis Lazuli", "Cornelian, Diamond", "Pearl, Diamond, Opal, Crystal", "Topaz,  Amber, Ruby", "Emerald, Diamond, Pearl", "Opal, Pearl", "Turquoise, Ruby", "Amethyst, Sapphire", "Pearl, Amethyst, Moonstone", "Sapphire, Pink Topaz, Moonstone", "Agate stone, Sapphire, Amethyst")
            
            tt ("3      Wearing of Gem in accordance with your Sun Sign is suggested in European Texts. Moreso, this principle is also in vogue even in the present era.")
            tt (Space(iPM) & "Since your Sun Sign is " & Txt & " as per European texts, you are suggested to wear " & sGem & " .")
        Case "Kundli"
            'Names of 12 Sun signs in Hindi font
            Txt = Choose(iSunSgnNum, ",jht", "Vkjl", "tSfeuh", "dSalj", "yhvks", "fojxks", "fycjk", "LdkfiZ;k", "lSfxVsfj;l", "dSifjdkuZ", ",sDosfj;l", "ihlt")
            'Names of corresponding Gems for 12 Sun signs in Hindi font
            sGem = Choose(iSunSgnNum, ":ch] xkjuSV", ",sejkYM] VjDok;t] ykfil yktqyh ", "dkuZsfy;u] ghjk", "eksrh] ghjk] vksiy] fØLVy", "Vksikt] vEcj] :ch", "iUuk] ghjk] eksrh", "vksiy] eksrh", " VjDok;t] :ch", ",SekFkhLV] lSQk;j", "eksrh] ,SekFkhLV] ewuLVksu", "lSQk;j] fiad Vksikt] ewuLVksu", ",sxsV] lSQk;j] ,SekFkhLV")
            
            tt ("3      lulkbu dk ux /kkj.k djuk ¼tUe dqaMyh ls jRu /kkj.k djus ds fy, ;wjksi ds çkphu xzUFkksa esa o.kZu gS] vkSj vktdy çSfDVdy esa Hkh] bl /kkj.kk ls jRu /kkj.k djok;k tkrk gS½")
            tt (Space(iPM) & "vkidk lulkbu " & Txt & " gS] blfy, vkidks " & sGem & " iguuk curk gSA")
        Case "Asees"
            'Names of 12 Sun signs in Punjabi font
            Txt = Choose(iSunSgnNum, "J/ohi", "Nko;", "i?fwBh", "e?A;o", "bhU", "ftor'", "fbpok", ";ekofgU", ";?frN/ohn;", "e?gohekoB", "n?et/ohn;", "gh;hia")
            'Names of Gems for 12 Signs in Punjabi font
            sGem = Choose(iSunSgnNum, "o{ph, rkoBN ", "n?wobv, NoekfJia, bkfg; bki{bh", "ekoB/bhnB, vkfJwzv ", "gob, vkfJwzv, feqPNb ", "N'gkia, nzpo, o{ph ", "n?wobv, vkfJwzv, gob ", "Ugb, gob ", "NoekfJia, o{ph ", "n?wkEh;N, ;?ckfJo ", " gob n?wkEh;N, w{B;N'B ", ";?ckfJo, fgze N'gkia, w{N;N'B ", " nr/N ;N'B, ;?ckfJo, n?wkEh;N ")
            
            tt ("3H  ;B;kJhB dk Br XkoD eoBk (iBw e[zvbh s'A osB XkoD eoB bJh :{o'g d/ gqkuhB rqzEK ftZu t/otk j?, ns/ nZieZb gq?eNheb ftZu th, fJ; XkoDk okjhA osB XkoD eotkfJnk iKdk j?).")
            tt (Space(iPM) & "s[jkvk ;B;kJhB " & Txt & " fJ; bJh s[jkBz{ " & sGem & " gfjBDk pDdk j?.")
    End Select
    '--------------------------------------------------

    '4. Lagnesh Ka Ratan Dharan Karna
    iPlt = HL(1) 'House Lord of 1st house i.e. Lagnesh
    Select Case sFontName
        '~~~~~~~~~~~~~~~~~~~~~~~
        Case "Courier New"
            tt ("4.     If Lagna lord is empowered, the whole of Janama-Kundali bestows upon the native auspicious results. " & _
                "Taking into account this concept, corresponding Gem for Lagna lord is prescribed.")
            tt (Space(iPM) & "Since your Lagna lord is " & sPltNamHPEfont(iPlt) & " you are suggested to wear gem named " & sGem4PltHPE(iPlt))
        '~~~~~~~~~~~~~~~~~~~~~~~
        Case "Kundli"
            tt ("4      yXus'k cyoku gks rks leLr dqaMyh 'kqHk Qy nsxh] bl /kkj.kk ls yXus'k dk jRu /kkj.k djok;k tkrk gSA")
            tt (Space(iPM) & "vkidk yXus'k " & sPltNamHPEfont(iPlt) & " gS] blfy, vkidks " & sGem4PltHPE(iPlt) & " iguuk curk gSA")
        '~~~~~~~~~~~~~~~~~~~~~~~
        Case "Asees"
            tt ("4      brB/P pbtkB j't/ sK ;koh iBw ez[vbh P[G cb d/t/rh, fJ; XkoDk nB[;ko brB/P dk osB XkoD eotkfJnk iKdk j?.")
            tt (Space(iPM) & "s[jkvk brB/P " & sPltNamHPEfont(iPlt) & "  j?, fJ; bJh s[jkBz{ " & sGem4PltHPE(iPlt) & " gfjBDk pDdk j?.")
        '~~~~~~~~~~~~~~~~~~~~~~~
    End Select
    '--------------------------------------------------

    '5. Bhagyesh Ka Ratan Dharan Karna
    iPlt = HL(9) 'House Lord of 9th house
    Select Case sFontName
        '~~~~~~~~~~~~~~~~~~~~~~~
        Case "Courier New"
            tt ("5.     If lord of fortune is empowered, the whole of Janama-Kundali bestows upon the native auspicious results. " & _
                "Taking into account this principle, corresponding Gem for lord of 9th house is prescribed.")
            tt (Space(iPM) & "Lord of house of fortune in your Janam-Kundali is " & sPltNamHPEfont(iPlt) & ", so you are advised to wear the gem named " & sGem4PltHPE(iPlt))
        '~~~~~~~~~~~~~~~~~~~~~~~
        Case "Kundli"
            tt ("5      tUe dqaMyh dk uoe Hkko vFkkZr HkkX; LFkku ds Lokeh dk jRu /kkj.k djokus ls HkkX; o`fð gksxh] bl /kkj.kk ls uoes'k dk jRu /kkj.k djok;k tkrk gSA")
            tt (Space(iPM) & "vkidk HkkX;s'k " & sPltNamHPEfont(iPlt) & " gS] blfy, vkidks " & sGem4PltHPE(iPlt) & " iguuk curk gSA")
        '~~~~~~~~~~~~~~~~~~~~~~~
        Case "Asees"
            tt ("5      iBw ez[vbh dk Btw xo fi; s'A fe;ws d/yh iKdh j?, T[; xo d/ ;tkwh dk osB XkoD eotkT[D Bkb fe;ws tXdh^c[Zbdh j?, fJ; f;XKs nB[;ko Btw//P dk osB XkoD eotkfJnk iKdk j?.")
            tt (Space(iPM) & "s[jkvk Btw/P " & sPltNamHPEfont(iPlt) & " frqj j?, fJ; bJh s[jkBz{ " & sGem4PltHPE(iPlt) & " gfjBDk pDdk j?.")
    End Select
    '--------------------------------------------------

    '6. Rashiyon Se sambandhit deh ke angon ki beemari ke niwaran ke liye Ratan Dharan Karna
    '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    'Just to ascertain the iWeakestRashi to display. Gem already calculated in weakest house '???JS
    iWeakestRashi = iFNR(iLagan + iWeakestHouse, 12) - 1
    If iWeakestRashi = 0 Then
        iWeakestRashi = 12
    ElseIf iWeakestRashi = -1 Then
        iWeakestRashi = 11
    End If


    Select Case sFontName
        Case "Courier New"
            '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
            'The iWeakestHouse has been calculated above.
            'I consider that the Rashi occupied by the weakest house is the weakest Rashi
            'Gemstone has been chosen in Sr.No.1 above which is reproduced in next statement.
            Txt = Choose(iWeakestRashi, "Body, Forehead", "Face", "Chest", "Heart", "Stomach", "Waist", "PEDU", "Private Parts", "Thighs", "Knees", "Legs", "Feet")
            'Parts of body :               1                   2       3        4       5         6        7          8              9         10      11      12
            tt ("6.     The weakest Rashi in your Kundali is " & sRsiNamHPEfont(iWeakestRashi) & ". This Rashi represents " & _
                Txt & _
                " of the body. So, there is likelihood of ailment relating to this part of body. In this way, you may wear the gem " & _
                sGem4RasiHPE(iWeakestRashi) & ".")
            '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
        Case "Kundli"
            'Rashiyon se sambandhit Deh ke Ang
            Txt = Choose(iWeakestRashi, "eLrd] nsg", "eq[k", "Nkrh", "fny", "isV", "ukfHk", "isMw", "xqIrkax", "tka?k", "?kqVus", "fiaMfy;ka", "iSj")
            '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
            tt ("6      ckjg jkf'k;ksa esa ls vkidh tUe dqaMyh esa lcls fucZy " & sRsiNamHPEfont(iWeakestRashi) & " gSA ;g jkf'k 'kjhj ds vaxksa esa ls " & _
                Txt & " ij fu;a=.k djrh gSA vkidh nsg ds bl vax esa jksx vkfn dh laHkkouk gks ldrh gSaA bl fopkj ls dksbZ vkidks " & _
                sGem4RasiHPE(iWeakestRashi) & " jRu /kkj.kk Hkh crk ldrk gSA")
        '~~~~~~~~~~~~~~~~~~~~~~~
        Case "Asees"
            'Rashiyon se sambandhit Deh ke Ang
            Txt = Choose(iWeakestRashi, "w;se, d/j", "wz[j", "Sksh", "fdb", "g/N", "X[zBh", "g/v{", "r[gs nzr", "iKx", "r'v/", "fgzvbhnK", "g?o")
            '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
            tt ("6      pkoQK okPhnK ftZu'A s[jkvh iBw ez[vbh ftZu ;G s'A ewi'o okPh " & sRsiNamHPEfont(iWeakestRashi) & " j?. fJj okPh Poho d/ nzrK ftZu'A " & _
                Txt & " nzr s/ ezNo'b eodh j?. fJ; ftuko Bkb e'Jh i'sPh s[jkBz{ " & _
                sGem4RasiHPE(iWeakestRashi) & " th fBoXkos eo ;edk j?.")
        '~~~~~~~~~~~~~~~~~~~~~~~
    End Select
    '--------------------------------------------------

    '7. Ank Vidya Ka Ratan Dharan Karna
    'Calculation of Root Number from 10 digit date
    
    iX = DateAndTime.Day(dtBirth)  'Date Number
    iBirthDyRutNum = iX 'In case date is less than 10, it is stored as default.
    
    Do While iBirthDyRutNum > 9
        iY = CInt(Strings.Left(CStr(iBirthDyRutNum), 1))
        iZ = CInt(Strings.Right(CStr(iBirthDyRutNum), 1))
        iBirthDyRutNum = iY + iZ
    Loop
    
    Select Case sFontName
        Case "Courier New"
            tt ("7.     Above deliberation has been done on Janam-Kundali only.  Apart from this, there is also trend of wearing Gemstone based on Numerology.")
            sGem = Choose(iBirthDyRutNum, "Topaz, Amber, Yellow Diamond", "Jade, Pearl, Moonstone", "Amethyst", "Blue Sapphire", "Diamond", "Turquoise", " Pearl, Cat's eye, Mass ", " Amethyst, Sapphire", " Ruby, Garnet")
            tt (Space(iPM) & "According to Numerology, your birth root number is " & CStr(iBirthDyRutNum) & " you are required to wear the gemstone " & sGem & ".")
        Case "Kundli"
            tt ("7    mijksDr fopkj dsoy tUe dqaMyh ij fd;k x;k gSA tUe dqaMyh ds vfrfjDr vad fo|k ds vk/kkj ij Hkh jRu fu/kkZfjr fd;k tkrk gSA")
            sGem = Choose(iBirthDyRutNum, "Vksikt] vEcj] ihyk ghjk", "tsM] eksrh] ewuLVksu", ",sekFkhLV", "uhyk lSQk;j", "ghjk", "fQjkstk", "eksrh] ylfu;k] ekSl", ",sekFkhLV] lSQk;j", ":ch] xkjuSV")
            tt (Space(iPM) & "vad fo|k vuqlkj vkidk ewykad " & iBirthDyRutNum & " gS] blfy, vkidks " & sGem & " iguuk curk gSA")
        Case "Asees"
            tt ("7      T[go'es ftuko e/tb iBw e[zvbh s/ jh ehsk frnk j?. iBw ez[vbh s'A fJbktk nze ftfdnk d/ nXko s/ th osB fBoXkos ehsk iKdk j?.")
            sGem = Choose(iBirthDyRutNum, " N'gkia, nzpo, ghbk vkfJwzv ", " i/v, gob, w{B;N'B", "n?wkEh;N", "pb{ ;?ckfJo", "vkfJwzv", "Noe[nkfJia", "w'sh, e?N; nkJh, wk;", "n?wkEh;N, ;?ckfJo", "o{ph, rkoB?N")
            tt (Space(iPM) & "nze ftfdnk nB[;ko s[jkvk iBw dk w{b nze " & iBirthDyRutNum & " j?, fJ; bJh s[jkBz{ " & sGem & " gfjBDk pDdk j?.")
    End Select
    '===================================================
    
    'Concluding Paras for Gem Prescription
    Select Case sFontName
        Case "Kundli":  sSqlQuery = "select * from Misc where Description ='Gem_Folk2'"
                        rsPlaceSub.OpenQ(sSqlQuery)
                        tt (rsPlaceSub.Field("Reading_H"))
                        rsPlaceSub.Close
        
        Case "Arial":   sSqlQuery = "select * from Misc where Description ='Gem_Folk2'"
                        rsPlaceSub.OpenQ(sSqlQuery)
                        tt (rsPlaceSub.Field("Reading_H"))
                        rsPlaceSub.Close
        
        Case "Asees":   sSqlQuery = "select * from Misc where Description ='Gem_Folk2'"
                        rsPlaceSub.OpenQ(sSqlQuery)
                        tt (rsPlaceSub.Field("Reading_p"))
                        rsPlaceSub.Close
    End Select
End Sub


' VB6: Granths_Softw_Web
Private Sub Granths_Softw_Web()
    'Edited during March-2013
    'Not mine, FROM GRANTHS, BOOKS, SOFTWARES
    '1. Nakshatar Phal extracted from other softwares (Hindi-English ParasarLite-KundaliLite)
    '2. Rashi Phal from other softwares (Hindi-English : ParasarLite, KundaliLite, Computer Pundit, Nakshatra, Astro22)
    'PHALADESH OF 9 GRAHAs IN 12 RASHIS (Phaladesh from Granths, Books or other Softwares)
    'PHALADESH OF GRAH IN 12 HOUSES
    '=======================================================================================
    
    Dim R(10) As Integer, NakNum As Integer, iNakCharan As Integer
    Dim TableNam As String

                    
    
            Txt = Cal_Nak_N_Charan(dPlt(3))
            NakNum = CInt(Strings.Mid(Txt, 1, InStr(Txt, ",") - 1))
            iNakCharan = CInt(Strings.Mid(Txt, InStr(Txt, ",") + 1))
            '------------------------------------
    
    '??????????????????????????????????????????????????????????????????????????????????????????????
    
    'Start Dasha Phal from new page
    tt (Chr(12))
            
    If sFontName = "Kundli" Then
        '---------------------------------------------------------------------------------------

        'Hindi: Reading of Birth Prabhavadi Samvatsar Phal from Granths/Softwares/Web etc.
        TableNam = "Misc"
        sCol = "Description"
        
        For iX = 1 To 15
            Select Case iX
                Case 1: sRow = "Smtsr_" & sPrabhavadiSamvatsarNam 'e.g. Smtsr_PRABHAVA
                Case 2: sRow = "Ayan_" & sAyanNam 'e.g. Ayan_Uttar
                Case 3: sRow = "Gola_" & sGolaName 'i.e. Gola_Uttar
                Case 4: sRow = "Ritu_" & sRituName
                Case 5: sRow = "Maas_" & sSaurMonthName
                Case 6: sRow = "Paksh_" & sPakshName 'i.e. Paksh_SHUKLA
                Case 7: sRow = sVaarHindu & "_Phal" 'i.e. "Ravivaar_Phal"
                Case 8: sRow = "Tithi_" & Strings.Right("0" & CStr(iBirthTitNum), 2) 'i.e. Tithi_01
                Case 9: sRow = "VishKambAdi_Yog_" & Strings.Right("0" & CStr(iBirthYogNum), 2) 'i.e. VishKambAdi_Yog_01
                Case 10: sRow = "Karan_" & sBirthKrnNam 'i.e. Karan_BAVA
                Case 11: sRow = "Gana_" & sGana 'i.e. Gana_DEV
                Case 12: sRow = "Yoni_" & sYoni 'i.e. Yoni_ASHAV
                Case 13: sRow = "Varn_" & sVrn 'i.e. Varn_KSATRIYA
                Case 14: sRow = "Vrg_" & sVrgNam 'i.e. Vrg_GARUDA
                Case 15: sRow = "Vsya_" & sVsy 'i.e. Vsya_CHATUSPAD
            End Select
                
            sSqlQuery = "select " & "Reading_H" & _
                " from " & TableNam & " where Description ='" & sRow & "'"
                
            rsPlaceSub.OpenQ(sSqlQuery)
    
            If iX = 1 Then
                Tx = Tx & rsPlaceSub.Field("Reading_H")
            Else
                tt (rsPlaceSub.Field("Reading_H"))
            End If
            
            rsPlaceSub.Close
        Next iX
        '---------------------------------------------------------------------------------------
        
        'Nakshatar Phal from Softwares (Parasar Lite & Kundali)
        sRow = Strings.Right("0" & CStr(iBirthNakNum), 2) & "_" & sBirthNakNam
        sCol = "NakPhal_H"
        sSqlQuery = "select NakPhal_H from Nak27_Reading where Nak_Name='" & sRow & "'"
        rsPlaceSub.OpenQ(sSqlQuery)
        tt (rsPlaceSub.Field(sCol))
        rsPlaceSub.Close
        '================================================================

        'Hindi: Reading of 12 Signs of Zodiac from Granths/Softwares/Web etc.
        TableNam = "Sign_Reading"
        sRow = CStr(Choose(iRasi(3), "Aries", "Taurus", "Gemini", "Cancer", "Leo", "Virgo", "Libra", "Scorpio", "Sagittarius", _
                       "Capricorn", "Aquarius", "Pisces"))
        sCol = "Rsi_Reading_Granth_Soft_Web_H" 'Required field of Table in Database.

        sSqlQuery = "select " & sCol & _
            " from " & TableNam & " where trim(Rsi_Nam)='" _
            & sRow & "'"
            
        rsPlaceSub.OpenQ(sSqlQuery)

        tt (rsPlaceSub.Field(sCol))

        rsPlaceSub.Close

        '---------------------------------------------------------------------------------------

        'Hindi: Reading of 9 Planets in 12 Rashis
        TableNam = "Plt9xSign12_Reading"
        sCol = "Granth_Soft_Web_Plt9xSign12"

        For Z = 2 To 10
            sRow = CStr(Choose(Z - 1, "SUN", "MON", "MAR", "MER", "JUP", "VEN", "SAT", "RAH", "KET"))

            iRasi(Z) = CInt(CSng(FNTGR((dPlt(Z)) / 30) + 1))  'Rasi of planet
            sRow = sRow & "-" & CStr(Choose(iRasi(Z), "Aries", "Taurus", "Gemini", "Cancer", "Leo", "Virgo", "Libra", "Scorpio", "Sagittarius", _
               "Capricorn", "Aquarius", "Pisces"))

            sSqlQuery = "select " & sCol & _
                    " from " & TableNam & " where trim(Plt_in_Sign)='" & sRow & "'"
            rsPlaceSub.OpenQ(sSqlQuery)

            tt (rsPlaceSub.Field(sCol))

            rsPlaceSub.Close
        Next Z
        '---------------------------------------------------------------------------------------

        'Hindi: READING OF 9 PLANETS IN 12 HOUSES from Granths/Softwares/Web etc.
        TableNam = "Plt9xHs12_Reading"
        sCol = "Granth_Soft_Web_Plt9xHs12"

        For Z = 2 To 10
            sRow = CStr(Choose(Z - 1, "SUN", "MON", "MAR", "MER", "JUP", "VEN", "SAT", "RAH", "KET"))

            sSqlQuery = "select " & sCol & _
                    " from " & TableNam & " where trim(Plt_Hs_Num)='" & sRow & "'"
            rsPlaceSub.OpenQ(sSqlQuery)

            tt (rsPlaceSub.Field(sCol))
            
            rsPlaceSub.Close
            '-------------------------------------------
        
        Next Z
        '=========================================================================================

        'PHALADESH OF BHAVESH IN 12 HOUSES from Granths/Softwares/Web etc.
        For Y = 1 To 12  '12 Houses of Kundli
            iX = iHsOfPlt(HL(Y))  'Placement-House of Lord of House No.Y
            
            Txt = "0" & Trim(CStr(Y))
            sRow = "L" & Strings.Right(Txt, 2)  'Lord of hou+se No. eg 'L01'

            Txt = "0" & Trim(CStr(iX))
            sRow = sRow & Strings.Right(Txt, 2)
            '-----------------------------------------
            
            sCol = "Granth_Soft_Web_LrdxHs_H"
            Txt = ""
            sSqlQuery = "select " & sCol & _
                    " from Lrd12xHs12_Reading where trim(Lrd_in_Hs)='" & sRow & "'"

            rsPlaceSub.OpenQ(sSqlQuery)

            tt (Space(iPM) & rsPlaceSub.Field(sCol))
            
            rsPlaceSub.Close
            '-------------------------------------------
        Next Y
    
    '==============================================================================================
    ElseIf sFontName = "Courier New" Then
'    Case "Courier New"
        'In English font, I have only collection of Rashi-Phal
        'Besides this, I do have Combination of 2's (e.g. Sun-Mon), but I will make code for it in Grammar
        'sDir = sFilePath & "\Text_E\Soft_N_Misc\"
        
            sRow = CStr(Choose(iRasi(3), "Aries", "Taurus", "Gemini", "Cancer", "Leo", "Virgo", "Libra", "Scorpio", "Sagittarius", _
               "Capricorn", "Aquarius", "Pisces"))

        'tt (sStarLine)
        sCol = "Rsi_Reading_Granth_Soft_Web_E"
        Txt = ""
'        sSqlQuery = "select * from Sign_Reading where Rsi_Nam ='" & sRow & "'"
        sSqlQuery = "select * from Sign_Reading where ID = " & iRasi(3)
    
        rsPlaceSub.OpenQ(sSqlQuery)
    
        Txt = rsPlaceSub.Field(sCol)
        
        rsPlaceSub.Close
    '==============================================================================================

    ElseIf sFontName = "Asees" Then
        'There is no Punjabi Software to copy
        Exit Sub
    End If
    '??????????????????????????????????????????????????????????????????????????????????????????????
    
End Sub


' VB6: Past_Birth
Private Sub Past_Birth()
    'Past Life from Karam Vipak Samhita (Hindi)
    'Edited during March-2013
    '

    If sFontName <> "Kundli" Then Exit Sub
    
    ''tt (sStarLine)
    'Start new page from here
    tt (Chr(12))
    
    sRow = Strings.Right("0" & CStr(iBirthNakNum), 2) & "_" & sBirthNakNam
    
    'Bhumika
    sSqlQuery = "select PastBirth_H_Q1 from Nak27_Reading where ID=28"
    sCol = "PastBirth_H_Q1"  'e.g. PastBirth_H_Q1. Iski 28veen Row men Bhumika likhi hai
    
    rsPlaceSub.OpenQ(sSqlQuery)
    
    'tt (rsPlaceSub.Field(sCol))
    Tx = Tx & rsPlaceSub.Field(sCol)
    
    rsPlaceSub.Close
    
    'Pichhale Janam ka Phal
    sSqlQuery = "select NakPhal_H from Nak27_Reading where Nak_Name='" & sRow & "'"
    sCol = "PastBirth_H_Q" & CStr(iBirthNakCharan) 'e.g. PastBirth_H_Q1
    sSqlQuery = "select " & sCol & " from Nak27_Reading where Nak_Name='" & sRow & "'"
    
    rsPlaceSub.OpenQ(sSqlQuery)
        
    Txt = ""
    
    'tt (rsPlaceSub.Field(sCol))
    Tx = Tx & rsPlaceSub.Field(sCol)
    rsPlaceSub.Close
    
End Sub




' VB6: Gochar_Phal
Public Sub Gochar_Phal()
    'EDITED DURING MARCH-2013
    
    Dim dtBeg As Date, dtEnd As Date
    Dim iHinPunGrhNam As Integer, iHouseNum As Integer
    Dim sFrom As String = "", sTo As String = "", sBrktClose As String = ""
    sTxt = ""
    dtBeg = Today
    dtEnd = Today.AddDays(365)
    
                       
                    
    'Janam-Kaalik Lagan
    iLagan = FNTGR(dPltS(1) + 1)
    '------------------------------------

    'tt (sStarLine)
    'Start Dasha Phal from new page
    tt (Chr(12))
            
    Select Case sFontName
        Case "Kundli": sTitleMain = "lHkh xzgksa dk xkspj Qy ¼panzek dk vyx fn;k gS½"
        Case "Asees": sTitleMain = ";ko/ frqjK dk r'uo cb (uzdowk dk tZyok fdZsk frnk j?)"
    End Select
            
    'tt (Space(15) & sTitleMain) 'janam lagan se grahon ka gochar phal (Chandar alag diya hai)
    Tx = Tx & Space(15) & sTitleMain
    

    'sSqlQuery = "SELECT Planet,Sign, Entry_Dt, Exit_Dt FROM RasPrves9plts1950_2100 WHERE (Planet Planet<>'MON')"
    ' AND (Entry_Dt >#date# AND Exit_Dt <#date#)
   
    '(Moon not taken being very frequent changing)
    'If Gochar of Moon is required, change iPlt = 1 to 9
    
    '@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@
    For iPlt = 1 To 8  '9  'To find Gochar of 8 planets
    
        'Trick for Hindi/Punjabi Graha Names Spells
        iHinPunGrhNam = CInt(Val(Strings.Mid("789531642", iPlt, 1)) + 1)
        sPlt2Find = Strings.Mid("SATRAHKETJUPMARSUNVENMERMON", iPlt * 3 - 2, 3)
        If sPlt2Find = "KET" Then GoTo Read_Next_Planet
        '-------------------------------------------------------------------------
        
        tt ("")
        tt (Space(30) & sPltNamHPEfont(iHinPunGrhNam) & sTitleSub) 'Phalane Grah & "ka Gochar"
        tt ("")

        If rsPlaceSub.State <> adStateClosed Then rsPlaceSub.Close

        'sSqlQuery = "SELECT Planet,Sign, Entry_Dt, Entry_Tm, Exit_Dt,Exit_Tm FROM RasPrves9plts1950_2100 WHERE Planet ='" & sPlt2Find & "'"
        
        'dtBeg se 500 din pahle aur dtEnd ke 500 din baad tak Record read kiye
        sSqlQuery = "SELECT Planet, Sign, Entry_Dt, Entry_Tm, Exit_Dt, Exit_Tm FROM RasPrves9plts1950_2100 WHERE Planet = @plt AND Entry_Dt > @fromDt AND Exit_Dt < @toDt"
        rsPlaceSub.OpenQ(sSqlQuery, New SqlParameter("@plt", sPlt2Find), New SqlParameter("@fromDt", dtBeg.AddDays(-500)), New SqlParameter("@toDt", dtEnd.AddDays(500)))
         
        '@@@@@@@@@@@@@@@@@@
        Do While Not rsPlaceSub.IsEOF

            sPltFromDatFile = rsPlaceSub.Field("Planet")
            iRas = rsPlaceSub.Field("Sign")
            dtRsiEntry = rsPlaceSub.Field("Entry_Dt")
            sRsi_Entry_Tm = rsPlaceSub.Field("Entry_Tm")
            dtRsiExit = rsPlaceSub.Field("Exit_Dt")
            sRsi_Exit_Tm = rsPlaceSub.Field("Exit_Tm")
        
            If dtRsiExit < dtBeg Then GoTo Read_Next_Record
            'Prashan Date se pahle, Grah vartmaan rasi se bahar nikal chuka hai. So Agla record dekhe.

            If dtRsiEntry > dtEnd Then Exit Do 'GoTo Before_Z
            'Is Rashi men Grah Parvesh Prashan Date se 1 saal ke baad (yaani dtEnd ke baad) ka hai. So record na pade.

            '----------------------------------------------------------
            iHouseNum = iFNR(iRas - iLagan, 12) + 1
            
            'Convert to date variable
            sRsi_Entry_Dt = Format(dtRsiEntry, "dd.MM.yyyy")
            sRsi_Exit_Dt = Format(dtRsiExit, "dd.MM.yyyy")
            '----------------------------------------------------------

            'Code for Vakri planets (same results as in previous to previous para)
            
            '----------------------------------------------------------
            
            'MAKING VARIABLES FOR DISPLAY
            'Inputs:  iHouseNum=House of Planet :  sPlanet = SAT: sPlanet_FN="SN" etc.
            Select Case sFontName
            Case "Kundli"
                    'Engligh font text converted into Hindi font
                    'In English, we write From 8.2.1981 7:47am to 9.3.1982 8:50pm (Mesha) 'Omitted the word 'From'
                    'But in Hin, we write 8.2.1981 7:47 se 9.3.1982 8:50pm tak (Mesha)
                    sRsi_Entry_Dt = Replace(sRsi_Entry_Dt, ".", "-")
                    sRsi_Exit_Dt = Replace(sRsi_Exit_Dt, ".", "-")
                    sFrom = " ls "
                    sTo = " rd ¼"
                    sBrktClose = "½"
                    'Display of Result after converting into Hindi font
                    sRsi_Entry_Tm = Replace(sRsi_Entry_Tm, ":", "%")
                    sRsi_Exit_Tm = Replace(sRsi_Entry_Tm, ":", "%")
                    sRsi_Entry_Tm = Replace(sRsi_Entry_Tm, "am", " ,Û,seÛ")
                    sRsi_Exit_Tm = Replace(sRsi_Entry_Tm, "am", " ,Û,seÛ")
                    sRsi_Entry_Tm = Replace(sRsi_Entry_Tm, "pm", " ihÛ,seÛ")
                    sRsi_Exit_Tm = Replace(sRsi_Entry_Tm, "pm", " ihÛ,seÛ")
            
                    tt (sRsi_Entry_Dt & " " & _
                        sRsi_Entry_Tm & _
                        sFrom & sRsi_Exit_Dt & _
                        " " & sRsi_Exit_Tm & sTo & _
                        sRsiNamHPEfont(iRas) & " esa " & _
                        sPltNamHPEfont(iHinPunGrhNam) & sBrktClose)
            Case "Asees"
                    'Engligh font text converted into Punjabi font
                    sRsi_Entry_Dt = Replace(sRsi_Entry_Dt, ".", "H")
                    sRsi_Exit_Dt = Replace(sRsi_Exit_Dt, ".", "H")
                    sFrom = " s'A "
                    sTo = " se ("
                    sBrktClose = ")"
                    
                    sRsi_Entry_Tm = Replace(sRsi_Entry_Tm, ":", "L")
                    sRsi_Exit_Tm = Replace(sRsi_Entry_Tm, ":", "L")
                    sRsi_Entry_Tm = Replace(sRsi_Entry_Tm, "am", " J/Hn?wH")
                    sRsi_Exit_Tm = Replace(sRsi_Entry_Tm, "am", " J/Hn?wH")
                    sRsi_Entry_Tm = Replace(sRsi_Entry_Tm, "pm", " ghHn?wH")
                    sRsi_Exit_Tm = Replace(sRsi_Entry_Tm, "pm", " ghHn?wH")
                    
                    'Display of Result after converting into Punjabi font
                    tt (sRsi_Entry_Dt & " " & _
                        sRsi_Entry_Tm & _
                        sFrom & sRsi_Exit_Dt & _
                        " " & sRsi_Exit_Tm & sTo & _
                        sRsiNamHPEfont(iRas) & " ftZu " & _
                        sPltNamHPEfont(iHinPunGrhNam) & sBrktClose)
            
            Case "Courier New"
                    'Display of Result
                    tt (sRsi_Entry_Dt & " " & _
                        sRsi_Entry_Tm & " to " & _
                        sFrom & sRsi_Exit_Dt & _
                        " " & sRsi_Exit_Tm & _
                        " (" & sPltNamHPEfont(iHinPunGrhNam) & " in " & _
                        sRsiNamHPEfont(iRas) & ")")
            End Select
            '----------------------------------------------------------
            
            If sFontName = "Courier New" Then
                sRow = sPlt2Find & "-" & iHouseNum
                sCol = "Gochar_Read_E"
            ElseIf sFontName = "Kundli" Then
                sRow = sPlt2Find & "-" & iHouseNum
                sCol = "Gochar_Read_H"
            Else
                sRow = sPlt2Find & "-" & iHouseNum
                sCol = "Gochar_Read_P"
            End If
            
            
            'Text being Read from Text File and assigned to main variable named 'Tx' using function tt(Txt)
            sSqlQuery1 = "select * from Plt9xHs12_Reading where Plt_Hs_Num ='" & sRow & "'"
            rsPlaceSub1.OpenQ(sSqlQuery1)
            tt (Space(iPM) & rsPlaceSub1.Field(sCol))   '& vbCrLf)
            rsPlaceSub1.Close
            
        
Read_Next_Record:
            rsPlaceSub.MoveNext
        Loop
        '@@@@@@@@@@@@@@@@@@@@@@
Read_Next_Planet:
            
        Next iPlt
        '@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@
End Sub


' VB6: Gochar_Moon
Private Sub Gochar_Moon()
    'TABLE SHOWING ENTRANCE DATES OF MOON INTO 12 HOUSES (Originally coded around 25.2.98)
    'DEPENDENCY: Rasi, Lagan, RasPrves9plts1950-2100.Txt database
    'EDITED DURING MARCH-2013
    
    Dim dtBeg As Date, dtEnd As Date
    Dim iCC As Integer
    Dim sHouse As String, sTime As String
    
    dtBeg = Today
    dtEnd = Today.AddDays(365)
    
    
    
    If sFontName <> "Courier New" Then Exit Sub
    Opt_Langu_E.Checked = True
    
    SetRtfFont(size:=8)
    '-----------------------------------------------
    
    'GOCHAR OF MOON THROUGH 12 HOUSES
    iPM = 15
    tt (StrDup(85, "="))
    tt (Space(iPM) & "     ENTRANCE OF MOON IN TO 12 HOUSES OF YOUR JANAM-KUNDALI")
    tt (Space(iPM) & "                (FROM " & dtBeg & " TO " & dtBeg.AddDays(365) & ")")
    tt (Space(iPM) & "MOON IS FAVOURABLE IN 1ST, 3RD, 6TH, 7TH, 10TH AND 11TH HOUSES")
    tt (Space(iPM) & "DATES AND TIMES OF ENTRANCE OF MOON IN HOUSES ARE GIVEN BELOW.")
    tt (Space(iPM) & "YOU SHOULD INITIATE IMPORTANT MATTERS DURING FAVOURABLE PERIODS")
    tt (Space(iPM) & "                   FOR BETTER RESULTS.")
    tt (StrDup(85, "="))
    
    tt ("DATE        TIME     HOUSE   DATE        TIME     HOUSE   DATE        TIME     HOUSE")
    '    123456789A123456789B123456789C123456789D123456789E123456789F123456789G123456789H1234567890
    '            10        20         30        40       50         60       70        80
    '----------------------------------------

    'dtBeg se 2 din pahle aur dtEnd ke 2 din baad tak Record read kiye
    sSqlQuery = "SELECT Planet, Sign, Entry_Dt, Entry_Tm, Exit_Dt, Exit_Tm FROM RasPrves9plts1950_2100 WHERE Planet = 'MON' AND Entry_Dt > @fromDt AND Exit_Dt < @toDt"
    rsPlaceSub.OpenQ(sSqlQuery, New SqlParameter("@fromDt", dtBeg.AddDays(-5)), New SqlParameter("@toDt", dtEnd.AddDays(5)))
    '-------------------------------------------------------------------------
    
    Txt = ""
    Txt1 = ""
    '@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@
    Do While Not rsPlaceSub.IsEOF
        
        iRas = rsPlaceSub.Field("Sign")
        dtRsiEntry = rsPlaceSub.Field("Entry_Dt")
        sRsi_Entry_Tm = CStr(rsPlaceSub.Field("Entry_Tm"))
        dtRsiExit = rsPlaceSub.Field("Exit_Dt")
        sRsi_Exit_Tm = CStr(rsPlaceSub.Field("Exit_Tm"))
        
        
        If dtRsiEntry < dtBeg Then GoTo Read_Next_Rec
        
        If dtRsiExit < dtBeg Then GoTo Read_Next_Rec
        'Prashan Date se pahle, Grah Mauke ki rasi se bahar nikal chuka hai. So Agla record dekhe.
        
        If dtRsiEntry > dtBeg.AddDays(365) Then Exit Do
        'Is Rashi men Grah Parvesh Prashan Date se 1 saal ke baad ka hai. So record na padhe.
        '----------------------------------------------------------
       
        iHs = iFNR(iRas - iRasi(3), 12) + 1
        
        'Convert to date variable
        sRsi_Entry_Dt = Format(dtRsiEntry, "dd.MM.yyyy")
        sRsi_Exit_Dt = Format(dtRsiExit, "dd.MM.yyyy")
        '----------------------------------------------------------
        
        If iHs < 10 Then sHouse = " " & Trim(CStr(iHs)) Else sHouse = Trim(CStr(iHs))
        '1st, 2nd, 3rd or th for 4 etc. : Grammar setting.
        
        Select Case iHs
            Case 1: sHouse = sHouse + "st"
            Case 2: sHouse = sHouse + "nd"
            Case 3: sHouse = sHouse + "rd"
            Case Else: sHouse = sHouse + "th"
        End Select
        
        'Device to display in 3 columns
        iCC = iCC + 1
        iCC = iCC Mod 3
        If iCC = 0 Then iCC = 3
    
        'Formatting of Time
        If InStr(1, sRsi_Entry_Tm, ":") = 2 Then sTime = "0" & sRsi_Entry_Tm Else sTime = sRsi_Entry_Tm
        
        Txt = sRsi_Entry_Dt & Space(2) & sTime & Space(2) & sHouse
            If iCC < 3 Then
                Txt = Txt & Space(3) & "|" '& Space(3)
                Txt1 = Txt1 & Txt
            ElseIf iCC = 3 Then
                Txt1 = Txt1 & Txt & Chr(13)
            End If
    
Read_Next_Rec:
        rsPlaceSub.MoveNext
    Loop
    '@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@
    
    tt (Txt1)
    
    'DataFile #1 is closed and opened for extracting all text data from it
    'in procedure named "Display_Life_Reading_in_RichTextBox"
End Sub


' VB6: Sade_Sati
Private Sub Sade_Sati()
    'PURPOSE: To calculate Sadhe Sati periods starting from Birth to 100 years of age
    
    If sFontName = "Courier New" Then Exit Sub
    
    
    Dim iBirthYear As Integer, iBirthYearPlus100 As Integer
    Dim iDiff_of_Houses As Integer
    
    Dim sSani_Result_Hs12 As String = "", sSani_Result_Hs1 As String = "", sSani_Result_Hs2 As String = "", sSani_Result_Hs4_8 As String = ""
    Dim sFrom As String = "", sTo As String = ""
    '------------------------------------------------
    
    'Start new page from here
    tt (Chr(12))
    
    
    iRasi(3) = FNTGR(dPltS(3)) + 1
    iBirthYear = Year(dtBirth)
    iBirthYearPlus100 = iBirthYear + 100
    
    
    '------------------------------------------------
    
    Select Case sFontName
        Case "Kundli"
            'tt ("bl dqaMyh esa 'kfu dh lk<+s lkrh dk fopkj") 'Title : Is Kundli men Sade Sati Ka Vichar
            Tx = Tx & "bl dqaMyh esa 'kfu dh lk<+s lkrh dk fopkj"
            
            tt ("bl dqaMyh esa 'kfu dh lk<+s lkrh vkSj <S;~;k pyus ds le; uhps fn, tk jgs gSa")
               'Is Kundli men ......Effect are as under:
            sSani_Result_Hs12 = " bl le; p<+rh gqbZ lk<+s lkrh gSA" 'Chadati hui Sadesati hai.
            sSani_Result_Hs1 = " ;g iw.kZ lk<+s lkrh dk le; gSA" 'Puran  Sadesati hai.
            sSani_Result_Hs2 = " bl le; mrjrh gqbZ lk<+s lkrh gSA" 'Utarti hui Sadesati hai.
            sSani_Result_Hs4_8 = " ;g <S;~;k dk le; gSA" 'Dhaiya hai
            sFrom = " ls "
            sTo = " rd %"
        Case "Asees"
            'tt ("fJ; e[zvbh ftZu PBh dh ;kY/ ;ksh dk ftuko") 'Title : Is Kundli men Sade Sati Ka Vichar
            Tx = Tx & "fJ; e[zvbh ftZu PBh dh ;kY/ ;ksh dk ftuko"
            
            tt ("fJ; e[zvbh ftZu PBh dh ;kY/ ;ksh ns/ YfJnk d/ n;o d/ ;w/A j/mK dZ;/ ik oj/ jB")
            sSani_Result_Hs12 = " fJ; ;w/A T[sodh j'Jh ;kY/ ;ksh j?."
            sSani_Result_Hs1 = " fJj g{oD ;kY/ ;ksh dk ;wK j?."
            sSani_Result_Hs2 = " fJ; ;w/A uVQdh j'Jh ;kY/ ;ksh j?."
            sSani_Result_Hs4_8 = " fJ; ;w/A YfJnk ub fojk j?."
            sFrom = " s'A "
            sTo = " se L"
    End Select
    '-------------------------------------------------------------------------

    sSqlQuery = "SELECT Planet, Sign, Entry_Dt, Entry_Tm, Exit_Dt, Exit_Tm FROM RasPrves9plts1950_2100 WHERE Planet = 'SAT' AND Entry_Dt > @fromDt"
    rsPlaceSub.OpenQ(sSqlQuery, New SqlParameter("@fromDt", dtBirth))
    '-------------------------------------------------------------------------
    
    '@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@
    Do While Not rsPlaceSub.IsEOF
         
        iRas = CStr(rsPlaceSub.Field("Sign"))
        dtRsiEntry = rsPlaceSub.Field("Entry_Dt")
        dtRsiExit = rsPlaceSub.Field("Exit_Dt")
        
        If (iBirthYearPlus100 < Year(dtRsiEntry)) Or (Year(dtRsiEntry) > 2100) Then Exit Do
        '---------------------------------------------------------------------------
        
        'Conversion of English Date to Hindi or Punjabi Date
        sTxt = Format(dtRsiEntry, "dd.MM.yyyy")
        sTxt1 = Format(dtRsiExit, "dd.MM.yyyy")
        
        Select Case sFontName
            Case "Kundli": sRsi_Entry_Dt = Replace(sTxt, ".", "&")
                           sRsi_Exit_Dt = Replace(sTxt1, ".", "&")
            Case "Asees": sRsi_Entry_Dt = Replace(sTxt, ".", "^")
                          sRsi_Exit_Dt = Replace(sTxt1, ".", "^")
        End Select
        '---------------------------------------------------------------------------
        
        'Transitting Saturn over radical Moon
        iDiff_of_Houses = 0
        iDiff_of_Houses = iFNR(iRas - iRasi(3), 12) + 1 'Difference of houses between Gochar_Shani & Janam_Moon
        
        '---------------------------------------------------------------------------
            If iDiff_of_Houses = 12 Then
                tt (sRsi_Entry_Dt & sFrom & sRsi_Exit_Dt & sTo & sSani_Result_Hs12)
            ElseIf iDiff_of_Houses = 1 Then
                tt (sRsi_Entry_Dt & sFrom & sRsi_Exit_Dt & sTo & sSani_Result_Hs1)
            ElseIf iDiff_of_Houses = 2 Then
                tt (sRsi_Entry_Dt & sFrom & sRsi_Exit_Dt & sTo & sSani_Result_Hs2)
            ElseIf iDiff_of_Houses = 4 Or iDiff_of_Houses = 8 Then
                tt (sRsi_Entry_Dt & sFrom & sRsi_Exit_Dt & sTo & sSani_Result_Hs4_8)
            End If
        '-------------------------------------------------------------------------------
Read_Next_Rec:
           rsPlaceSub.MoveNext
    Loop
    '@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@
    '====================================================================
    
    'Shabad Jaal for Sade Sati
    If sFontName = "Courier New" Then
            sCol = "Reading_E" 'Field of Table in Database
        ElseIf sFontName = "Kundli" Then
            sCol = "Reading_H"
        Else
            sCol = "Reading_P"
    End If
    
    rsPlaceSub.Close
    
    sSqlQuery = "select " & sCol & " from Misc where Description='SadeSati'"

    rsPlaceSub.OpenQ(sSqlQuery)
    
    tt (CStr(rsPlaceSub.Field(sCol)))

End Sub



' VB6: Gochar_Kundhi
Private Sub Gochar_Kundhi()
    'Edited during March-2013

    Dim dtBeg As Date, dtEnd As Date
    Dim iDiff_of_Houses As Integer

    If sFontName <> "Courier New" Then Exit Sub

    dtBeg = CDate("01/01/" & Txt_Kundhi_From.Text)    'Trine-Conjunction tobe checked FROM the YEAR
    dtEnd = CDate("01/01/" & Txt_Kundhi_To.Text)     'Trine-Conjunction tobe checked UPTO the YEAR
    '??? There may be validation of 2 textboxes
    '----------------------------------------------------------------------------------------------

    'Display
    Txt = DateAndTime.Day(Now) & "." & DateAndTime.Month(Now) & "." & DateAndTime.Year(Now)
    tt ("SHEET FOR RESEARCH BY NIRMALA ASTROLOGY (Printed on " & Txt)
    sTxt = ""
    '----------------------------------------------------------------------------------------------

    
    ' Old Access date filter for JUP/SAT. Replaced by the parameterized query below.
    sSqlQuery = "SELECT Planet, Sign, Entry_Dt, Exit_Dt FROM RasPrves9plts1950_2100 WHERE Planet IN ('JUP', 'SAT') AND Entry_Dt > @fromDt AND Exit_Dt < @toDt"
    rsPlaceSub.OpenQ(sSqlQuery, New SqlParameter("@fromDt", dtBeg), New SqlParameter("@toDt", dtEnd))
    
    '@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@
    For iX = 0 To rsPlaceSub.RecordCount - 1
        sPltFromDatFile = rsPlaceSub.Field("Planet")
        iRas = rsPlaceSub.Field("Sign")
        sRsi_Entry_Dt = Format(rsPlaceSub.Field("Entry_Dt"), "dd.MM.yyyy")
        sRsi_Exit_Dt = Format(rsPlaceSub.Field("Exit_Dt"), "dd.MM.yyyy")
        
     Select Case sPltFromDatFile
        Case "JUP"
            
            'Difference of Rashies between Gochar_Guru & Janam_Guru
            iDiff_of_Houses = iFNR(iRasi(6) - iRas, 12) + 1

            'Transitting Jupiter in Trine to Radical Guru
            If iDiff_of_Houses = 1 Or iDiff_of_Houses = 5 Or iDiff_of_Houses = 9 Then
                tt (sRsi_Entry_Dt & " to " & _
                    sRsi_Exit_Dt & " (" & _
                    sPltFromDatFile & " Rashi=" & _
                    Strings.Right(" " & CStr(iRas), 2) & _
                    ")" & _
                    Space(iPM) & "Jupiter in trine to radical Guru")
            End If
            
            'Difference of Rashies between Gochar_Guru & Janam_Shani
            iDiff_of_Houses = 0
            iDiff_of_Houses = iFNR(iRasi(8) - iRas, 12) + 1

            If iDiff_of_Houses = 1 Then
                tt (sRsi_Entry_Dt & " to " & _
                    sRsi_Exit_Dt & " (" & _
                    sPltFromDatFile & " Rashi=" & _
                    Strings.Right(" " & CStr(iRas), 2) & _
                    ")" & _
                    Space(iPM) & "Jupiter over radical Shani.")
            End If
            
        Case "SAT"
            iDiff_of_Houses = 0
            'Difference of houses between Gochar Shani & Janam Guru
            iDiff_of_Houses = iFNR(iRasi(6) - iRas, 12) + 1
                If iDiff_of_Houses = 1 Then
                tt (sRsi_Entry_Dt & " to " & _
                    sRsi_Exit_Dt & " (" & _
                    sPltFromDatFile & " Rashi=" & _
                    Strings.Right(" " & CStr(iRas), 2) & _
                    ")" & _
                        Space(iPM) & "Saturn over radical Guru.")
                End If

            iDiff_of_Houses = 0
            'Difference of houses between Gochar Shani & Janam Mangal
            iDiff_of_Houses = iFNR(iRasi(4) - iRas, 12) + 1
                If iDiff_of_Houses = 1 Then
                tt (sRsi_Entry_Dt & " to " & _
                    sRsi_Exit_Dt & " (" & _
                    sPltFromDatFile & " Rashi=" & _
                    Strings.Right(" " & CStr(iRas), 2) & _
                    ")" & _
                        Space(iPM) & "Saturn over radical Mangal")
                End If
            End Select
            rsPlaceSub.MoveNext
    Next iX
    '@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@


End Sub


' VB6: YogPhal
Private Sub YogPhal()
    'DEPENDENCY: Public variable sYogforms(1-3) are created/assigned value in Yog File.
    'Edited during Mar-2013
    '----------------------------------------------
    
    Dim TxtNoYog As String = ""
    Dim sYogName As String, sYogPhal As String
    
                
    If sFontName = "Courier New" Or sFontName = "Asees" Then Exit Sub
    
    tt (Chr(12))
    '----------------------------------------------

    'Printing that no yoga forms in this horoscope
    'If iX = 0 Then tt (TxtNoYog): Exit Sub 'No yog forms in the Kundali
    If iX = 0 Then Tx = Tx & TxtNoYog: Exit Sub 'No yog forms in the Kundali
    
    '----------------------------------------------
    
    'Printing of Phaladesh of available Yogas
    'Logic: Sr.No. of Yogas is not continous, so program will find 001 to 999 i.e. max.yogas
    
    sYog_Forms(0) = "Y" '0=Introductory
    
    For Z = 0 To 999  'More than Max. Yogas processed by Mgt
        If rsPlaceSub.State <> adStateClosed Then rsPlaceSub.Close
        
        If sYog_Forms(Z) = "Y" Then
            
            sSqlQuery = "select * from Yogas where ID=" & CStr(Z)
            
            rsPlaceSub.OpenQ(sSqlQuery)
    
            sYogName = rsPlaceSub.Field("Yoga_Name")
            sYogPhal = rsPlaceSub.Field("Reading_H")
            'If Z = 6 Then Stop
            If sYogPhal <> "[kkyh" Then ' If word<>'Khali'
                If Z = 0 Then
                    Tx = Tx & Trim(sYogName) '0 stands for Bhumika of Yogas
                Else
                    tt (Trim(sYogName))
                End If
                
                tt (Space(5) & Trim(sYogPhal))
            End If
            
        End If
    Next Z
End Sub



' VB6: Janam_Lagan_Kundali
Private Sub Janam_Lagan_Kundali()

    Dim iYear As Integer, iAge As Integer
    
    RichTextBox1.Text = ""
    SetRtfFont("Courier New")
    SetRtfFont(size:=8)
    
    FileClose(2) 'To close all open files, write 'Close'
    FileOpen(1, ".\Phaladesh.Txt", OpenMode.Output)
        Lag1 = FNTGR(dPltS(1)) + 1 'Janam Lagan
        Sun1 = iRasi(2): Mon1 = iRasi(3): Mar1 = iRasi(4): Mer1 = iRasi(5)
        Jup1 = iRasi(6): Ven1 = iRasi(7): Sat1 = iRasi(8): Rah1 = iRasi(9)
        Ket1 = iRasi(10)
        
        iYear = Val(Strings.Right(sBirthDt, 4))  'Year of Birth
        iAge = Year(Today) - iYear        'Age of native
        
        PrintLine(1, "JANAM LAGAN KUNDALI (Dt of birth : " & sBirthDt & " : Age " & iAge & " yrs)")
        PrintLine(1, Print_Kundli_Sng)
    FileClose(1)
    
    FileOpen(1, ".\Phaladesh.Txt", OpenMode.Input)
    RichTextBox1.Text = InputString(1, LOF(1))
    FileClose(1)
    '------------------------------
    
    RichTextBox1.SelectionStart = 0
    RichTextBox1.SelectionLength = 10000
    SetSelFont("Courier New")
    '------------------------------
    
End Sub



' VB6: Bhav_Karktav_etc
Public Sub Bhav_Karktav_etc(ByVal iZ As Integer)
    'BHAV_KARKATAV_ETC:
    '12 Bhavon ki Karkatav Ki Cheejen.
    Txt = "HsK" & Trim(Str(iZ))

    Select Case Txt
        Case "HsK1"
            If sFontName = "Kundli" Then
                tt (Space(iPM) & "çFke Hkko ls viuh nsg] LoHkko] O;fDrRo vkfn dk fopkj gksrk gSA")
                'Pratham bhav se apni deh, swabhav, vyaktitav adi ka vichar hota hai
            ElseIf sFontName = "Asees" Then  'sFont_Nam = "Asees" Then
                tt (Space(iPM) & "gfjb/ xo s'A nkgDh d/j, ;[Gkn, PyPhns nkfd dk ftuko j[zdk j?.")
            End If

        Case "HsK2"
            If sFontName = "Kundli" Then
                'If sFont_Nam = "Kundli" Then
                tt (Space(iPM) & "f}rh; Hkko ls dqVqac] /ku] ok.kh vkfn dk fopkj gksrk gSA")
            ElseIf sFontName = "Asees" Then 'sFont_Nam = "Asees" Then
                'ElseIf sFont_Nam = "Asees" Then
                tt (Space(iPM) & "d[Zi/ xo s'A eNz[p, XB, tkDh nkfd dk ftuko j[zdk j?.")
            End If

        Case "HsK3"
            If sFontName = "Kundli" Then  'sFont_Nam = "Asees" Then
                tt (Space(iPM) & "r`rh; Hkko ls Hkzkrk] ijkØe] xyk&QsQM+s vkfn dk fopkj gksrk gSA")
            ElseIf sFontName = "Asees" Then 'sFont_Nam = "Asees" Then
                tt (Space(iPM) & "shi/ xo s'A Gok, ;Zih pKj, gokeqw, rbk c/cV/ nkfd dk ftuko j[zdk j?.")
            End If

        Case "HsK4"
            If sFontName = "Kundli" Then
                tt (Space(iPM) & "prqFkZ Hkko ls ekrk] nqfu;koh lq[k&lqfo/kk,a] 'kkafr] fo|k] fny] Nkrh]  vkfn dk fopkj gksrk gSA")
            ElseIf sFontName = "Asees" Then
                tt (Space(iPM) & "xo Bzpo uko s'A wksk, d[fBnkth ;[y ;[ftXktK, xo iwhB, PKsh, fdb Sksh nkfd dk ftuko ehsk iKdk j?.")
            End If

        Case "HsK5"
            If sFontName = "Kundli" Then
                tt (Space(iPM) & "iape Hkko ls larku] cqfð] isV vkfn dk fopkj gksrk gSA")
            ElseIf Opt_Langu_P.Checked = True Then
                tt (Space(iPM) & "gzit/A xo s'A ;zskB, ftfdnk, p[ZXh, g/N, bkNoh nkfd dk ftuko j[zdk j?.")
            End If

        Case "HsK6"
            If sFontName = "Kundli" Then
                tt (Space(iPM) & "NVs Hkko ls ukuds] 'k=q&eqdn~nek] jksx] xqykeh] dtkZ vkfn dk fopkj gksrk gSA")
            ElseIf sFontName = "Asees" Then
                tt (Space(iPM) & "S/t/A xo s'A BkBe/, d[PwB, w[eZdwk, o'r, r[bkwh, eoik nkfd dk ftuko j[zdk j?.")
            End If

        Case "HsK7"
            If sFontName = "Kundli" Then
                tt (Space(iPM) & "lIre Hkko ls thou&lkFkh] oSokfgd thou] xqnkZ] fctul ikVZuj@ daihVhVj vkfn dk fopkj gksrk gSA")
            ElseIf sFontName = "Asees" Then
                tt (Space(iPM) & ";Zst/A xo s'A ihtB ;kEh, t?tkfje ;[y, r[odk, fpiB; gkoNBo ezghNhNo nkfd dk ftuko j[zdk j?.")
            End If

        Case "HsK8"
            If sFontName = "Kundli" Then
                tt (Space(iPM) & "vkBosa Hkko ls vk;q] chek&olh;r] O;kdqyrk] iSa'ku vkfn dk fopkj gksrk gSA")
            ElseIf sFontName = "Asees" Then
                tt (Space(iPM) & "nZmt/A xo s'A T[wo, phwk t;hns, ftnke[bsk, g?ABPB nkfd dk ftuko j[zdk j?.")
            End If

        Case "HsK9"
            If sFontName = "Kundli" Then
                tt (Space(iPM) & "uoe Hkko ls xq#] /keZ] HkkX;] fons'k ;k=k vkfn dk fopkj gksrk gSA")
            ElseIf sFontName = "Asees" Then
                tt (Space(iPM) & "B" & Chr(34) & "t/A xo s'A r[o{, Xow, fe;ws, ftd/P :ksok nkfd dk ftuko eoBk j[zdk j?.")
            End If

        Case "HsK10"
            If sFontName = "Kundli" Then
                tt (Space(iPM) & "n'ke Hkko ls firk] vkthfodk] jktnjckj] LVsVl vkfn dk fopkj gksrk gSA")
            ElseIf sFontName = "Asees" Then
                tt (Space(iPM) & "d;t/A xo s'A fgsk, o'irko, oki dopko, ;N/N; nkfd dk ftuko ehsk iKdk j?.")
            End If

        Case "HsK11"
            If sFontName = "Kundli" Then
                tt (Space(iPM) & ",dkn'k Hkko ls vkenu ds lk/ku] fxQV] ykHk vkfn dk fopkj gksrk gSA")
            ElseIf sFontName = "Asees" Then

                tt (Space(iPM) & "frnkot/A xo s'A nkwdB d/ ;kXB, frcN, soQK soQK d/ bkG nkfd dk ftuko j[zdk j?.")
            End If

        Case "HsK12"
            If sFontName = "Kundli" Then
                tt (Space(iPM) & "}kn'k Hkko ls [kpsZ] gkfu] xqIr 'k=q@fpark vkfn dk fopkj gksrk gSA")
            ElseIf sFontName = "Asees" Then

                tt (Space(iPM) & "pkoQt/A xo s'A you/, B[e;kB, r[gs fuzsk, r[gs PZso{ nkfd dk ftuko j[zdk j?.")
            End If
    End Select
   '=======================================================================================
    
    tt (Space(iPM) & sBhavFal)
    
    Call Grah_In_Bhav_N_Lord_in_Bhav_Phal(iZ)
           
End Sub


' VB6: Cmd_Cancel_Click
Private Sub Cmd_Cancel_Click(sender As Object, e As EventArgs) Handles Cmd_Cancel.Click
    FileClose()
    iSodasV = 0
    sChoice = "" 'When inadvertantly I executed sChoice="DETAILED". Then ran Milan, there was problem
    'Unload Palmistry
    'Unload Record
    Dim ganit = Application.OpenForms.Cast(Of Form)().FirstOrDefault(Function(f) f.Name = "Text_Ganit") : If ganit IsNot Nothing Then ganit.Close()
    Me.Close()
    ShowDataEntry()
End Sub


' VB6: Cmd_Print_Click
Private Sub Cmd_Print_Click(sender As Object, e As EventArgs) Handles Cmd_Print.Click
    PrintRtf()
End Sub


' VB6: Form_Click
Private Sub Form_Click(sender As Object, e As EventArgs) Handles Me.Click
    Txt_RashiPhal.Text = ""
End Sub


' VB6: NewParaWithIndent4HinPunEng
Private Sub NewParaWithIndent4HinPunEng()
    If sFontName = "Kundli" Then
        TxtH = TxtH & Chr(13) & Space(iPM)
    ElseIf sFontName = "Asees" Then
        TxtP = TxtP & Chr(13) & Space(iPM)
    Else
        TxtE = TxtE & Chr(13) & Space(iPM)
    End If
End Sub


' VB6: Print_Centre_Phalit
Public Sub Print_Centre_Phalit(ByVal sTxt As String)
    'Purpose: Align the text in centre of Line when displayed (taking 100 ch length)
    'Note: Character length is 100 for Phalit whereas it differs in Maths Printing etc.
    
    Tx = Tx & vbCrLf & Space(CInt(35 - Len(sTxt) / 2)) & sTxt
End Sub


' VB6: Form_Load
Private Sub Form_Load(sender As Object, e As EventArgs) Handles Me.Load
    modTheme.ApplyTheme(Me)
    RichTextBox1.Text = ""
    RichTextBox1.BorderStyle = BorderStyle.None
    ArrangeUi()

    cmd_Prediction.PerformClick()

    If sFontName = "Kundli" Then
        Opt_Langu_H.Checked = True
    ElseIf sFontName = "Asees" Then
        Opt_Langu_P.Checked = True
    ElseIf sFontName = "Courier New" Then
        Opt_Langu_E.Checked = True
    End If

    FileOpen(2, ".\Phaladesh.Txt", OpenMode.Output)

    Txt_Kundhi_From.Text = CStr(Year(dtBirth))
    Txt_Kundhi_To.Text = "2060"
End Sub

Private Sub ArrangeUi()
    Text = "Niraml V2 — Text Print"
    If Nirmala.Ui.BrandMark.AppIcon IsNot Nothing Then Icon = Nirmala.Ui.BrandMark.AppIcon
    BackColor = Theme.Bg
    MinimumSize = New Size(1100, 700)
    If WindowState <> FormWindowState.Maximized Then Size = New Size(1280, 800)
    cmd_Prediction.Text = "Prediction"
    Cmd_Cancel.Text = "Exit"
    Cmd_Print.Text = "Print"
    CancelButton = Cmd_Cancel

    Dim root As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 1, .RowCount = 5, .BackColor = Theme.Bg, .Padding = New Padding(12, 4, 12, 8)}
    root.RowStyles.Add(New RowStyle(SizeType.Absolute, 64))
    root.RowStyles.Add(New RowStyle(SizeType.Absolute, 108))
    root.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
    root.RowStyles.Add(New RowStyle(SizeType.Absolute, 48))
    root.RowStyles.Add(New RowStyle(SizeType.Absolute, 96))
    root.Controls.Add(Heading(), 0, 0)
    root.Controls.Add(Filters(), 0, 1)
    root.Controls.Add(ReportHost(), 0, 2)
    root.Controls.Add(Actions(), 0, 3)
    root.Controls.Add(ReportTypes(), 0, 4)
    Controls.Add(root)
End Sub

Private Function Heading() As Control
    Dim row As New Panel With {.Dock = DockStyle.Fill, .BackColor = Theme.Bg}
    Dim mark As New PictureBox With {.SizeMode = PictureBoxSizeMode.Zoom, .Size = New Size(52, 52), .Location = New Point(0, 4), .BackColor = Theme.Bg}
    If Nirmala.Ui.BrandMark.Logo IsNot Nothing Then mark.Image = Nirmala.Ui.BrandMark.Logo
    Label1.Text = "JUDGEMENT OF HOROSCOPE"
    Label1.Font = New Font("Segoe UI", 16, FontStyle.Bold)
    Label1.ForeColor = Theme.Text
    Label1.AutoSize = True
    Label1.Anchor = AnchorStyles.None
    row.Controls.Add(mark)
    row.Controls.Add(Label1)
    AddHandler row.Resize, Sub()
                                Label1.Location = New Point(Math.Max(60, (row.Width - Label1.Width) \ 2), 16)
                            End Sub
    Return row
End Function

Private Function Filters() As Control
    Dim grid As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 2, .RowCount = 2, .BackColor = Theme.Bg}
    grid.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 62))
    grid.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 38))
    grid.RowStyles.Add(New RowStyle(SizeType.Absolute, 40))
    grid.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
    Frame1.Text = "Language"
    Frame1.Dock = DockStyle.Fill
    For Each opt As RadioButton In New RadioButton() {Opt_Langu_H, Opt_Langu_P, Opt_Langu_E}
        opt.AutoSize = True
    Next
    Dim languages As New FlowLayoutPanel With {.Dock = DockStyle.Fill, .WrapContents = False, .BackColor = Theme.Surface}
    languages.Controls.Add(Opt_Langu_H)
    languages.Controls.Add(Opt_Langu_P)
    languages.Controls.Add(Opt_Langu_E)
    Frame1.Controls.Add(languages)
    grid.Controls.Add(Frame1, 0, 0)
    grid.Controls.Add(Limits(), 1, 0)
    Dim houses = HouseRow()
    grid.Controls.Add(houses, 0, 1)
    grid.SetColumnSpan(houses, 2)
    Return grid
End Function

Private Function Limits() As Control
    Dim row As New FlowLayoutPanel With {.Dock = DockStyle.Fill, .WrapContents = False, .FlowDirection = FlowDirection.LeftToRight, .BackColor = Theme.Bg}
    Lbl_Rashi.Text = "Code"
    Lbl_Rashi.AutoSize = True
    Lbl_Rashi.Margin = New Padding(0, 8, 4, 0)
    Txt_RashiPhal.Width = 72
    Label2.Text = "Max Results"
    Label2.AutoSize = True
    Label2.Margin = New Padding(12, 8, 4, 0)
    Chk_Max_Phaladesh.AutoSize = True
    Chk_Max_Phaladesh.Text = ""
    Chk_Max_Phaladesh.Margin = New Padding(0, 6, 0, 0)
    lbl_GocharKundhi.Text = "Gochar Kundhi From–To"
    lbl_GocharKundhi.AutoSize = True
    lbl_GocharKundhi.Margin = New Padding(12, 8, 4, 0)
    Txt_Kundhi_From.Width = 56
    Txt_Kundhi_To.Width = 56
    row.Controls.Add(Lbl_Rashi)
    row.Controls.Add(Txt_RashiPhal)
    row.Controls.Add(Label2)
    row.Controls.Add(Chk_Max_Phaladesh)
    row.Controls.Add(lbl_GocharKundhi)
    row.Controls.Add(Txt_Kundhi_From)
    row.Controls.Add(Txt_Kundhi_To)
    Return row
End Function

Private Function HouseRow() As Control
    Dim row As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 1, .RowCount = 2, .BackColor = Theme.Bg}
    row.RowStyles.Add(New RowStyle(SizeType.Percent, 50))
    row.RowStyles.Add(New RowStyle(SizeType.Percent, 50))
    row.Controls.Add(HouseLine(HouseP, "H+"), 0, 0)
    row.Controls.Add(HouseLine(HouseN, "H-"), 0, 1)
    Return row
End Function

Private Function HouseLine(boxes As CheckBox(), caption As String) As Control
    Dim line As New FlowLayoutPanel With {.Dock = DockStyle.Fill, .WrapContents = True, .BackColor = Theme.Surface, .Padding = New Padding(4, 0, 4, 0)}
    Dim label As New Label With {.Text = caption, .AutoSize = True, .Font = New Font("Segoe UI", 9, FontStyle.Bold), .ForeColor = Theme.Text, .Margin = New Padding(0, 4, 8, 0)}
    line.Controls.Add(label)
    For i = 1 To 12
        boxes(i).AutoSize = True
        boxes(i).Margin = New Padding(2, 2, 8, 2)
        boxes(i).Font = New Font("Segoe UI", 9)
        line.Controls.Add(boxes(i))
    Next
    Return line
End Function

Private Function ReportHost() As Control
    Dim card As New Panel With {.Dock = DockStyle.Fill, .BackColor = Theme.Surface, .Padding = New Padding(8)}
    RichTextBox1.Dock = DockStyle.Fill
    RichTextBox1.BorderStyle = BorderStyle.None
    RichTextBox1.ScrollBars = RichTextBoxScrollBars.Both
    RichTextBox1.WordWrap = False
    card.Controls.Add(RichTextBox1)
    Return card
End Function

Private Function Actions() As Control
    Dim row As New FlowLayoutPanel With {.Dock = DockStyle.Fill, .FlowDirection = FlowDirection.RightToLeft, .WrapContents = False, .BackColor = Theme.Bg, .Padding = New Padding(0, 6, 0, 0)}
    For Each button As Button In New Button() {cmd_Prediction, Cmd_Print, Cmd_Cancel}
        button.AutoSize = False
        button.Width = 120
        button.Height = 34
        button.Margin = New Padding(8, 0, 0, 0)
    Next
    row.Controls.Add(cmd_Prediction)
    row.Controls.Add(Cmd_Print)
    row.Controls.Add(Cmd_Cancel)
    Return row
End Function

Private Function ReportTypes() As Control
    Frame2.Text = "Horoscope report type"
    Frame2.Dock = DockStyle.Fill
    Dim flow As New FlowLayoutPanel With {.Dock = DockStyle.Fill, .WrapContents = True, .AutoScroll = True, .BackColor = Theme.Surface}
    For Each opt As RadioButton In New RadioButton() {opt_Kundali, opt_Rashi, opt_Sketch, opt_Reading, opt_BhavPhal, opt_Numerology, opt_Remedy, opt_DashaPhal, opt_Gems, opt_YogPhal, opt_SadeSati, Opt_GocharMoon, opt_NakPhal, opt_PastBirth, opt_GocharPhal, opt_GocharKundhi}
        opt.AutoSize = True
        opt.Margin = New Padding(8, 4, 8, 4)
        flow.Controls.Add(opt)
    Next
    Frame2.Controls.Add(flow)
    Return Frame2
End Function


End Class
