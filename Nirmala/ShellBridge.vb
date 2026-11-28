Imports System.Windows.Forms
Imports Nirmala.Ui

''' <summary>Fills the existing forms from the new screens and runs their clicks.</summary>
Friend Class ShellBridge
    Private _entry As aData_Entry

    ''' <summary>KUNDALI or PRASHAN after that calculation finishes. Empty otherwise.</summary>
    Friend LastKind As String = ""

    ''' <summary>Message from the last numerology run. Empty when that run finished.</summary>
    Friend LastError As String = ""

    ''' <summary>Palm reading from the last OK. Nothing after Refill.</summary>
    Friend PalmDraft As PalmDraft

    ''' <summary>Printed Muhurat text from the last Find. Empty until that run finishes.</summary>
    Friend LastMuhuratText As String = ""

    Friend Sub Run(request As RunRequest)
        LastKind = ""
        LastMuhuratText = ""
        If request Is Nothing Then Return
        Select Case request.Kind
            Case "ATLAS"
                Dim atlas = Application.OpenForms.OfType(Of Atlas)().FirstOrDefault()
                If atlas Is Nothing Then atlas = New Atlas()
                atlas.Show()
                atlas.BringToFront()
            Case "MUHURAT"
                RunMuhurat(request)
            Case "RESEARCH"
                RunResearch(request, False)
            Case "RESEARCH_LIFE"
                RunResearch(request, True)
            Case "PALMISTRY"
                RunPalm(request, False)
            Case "PALM_REFILL"
                RunPalm(request, True)
            Case "NUMEROLOGY"
                RunNumerology(request)
            Case Else
                RunEntry(request)
        End Select
    End Sub

    Private Function Entry() As aData_Entry
        If _entry Is Nothing OrElse _entry.IsDisposed Then
            _entry = New aData_Entry()
            _entry.ShowInTaskbar = False
            _entry.Opacity = 0
            _entry.Show()
        End If
        Return _entry
    End Function

    Private Sub RunEntry(request As RunRequest)
        Dim form = Entry()
        Select Case request.Kind
            Case "MEDIUM"
                form.Opt_Medium.Checked = True
            Case "KUNDALI"
                form.Opt_Kundli.Checked = True
            Case "VARSH"
                form.Opt_Varsh.Checked = True
            Case "MATCH_MAKING"
                form.Opt_Male.Checked = request.Male
                form.Opt_Female.Checked = Not request.Male
                form.Opt_Match.Checked = True
            Case "PRASHAN"
                form.Opt_Prashan_Kundli.Checked = True
            Case "NUMEROLOGY"
                form.Opt_Numerology.Checked = True
            Case "LALKITAB"
                form.Opt_LalKitab.Checked = True
            Case "BIORHYTHMS"
                form.Opt_BioRhythms.Checked = True
            Case "GRAPHOLOGY"
                form.Opt_Graphology.Checked = True
            Case Else
                form.Opt_Detailed.Checked = True
        End Select
        form.Txt_Name.Text = request.Name
        If request.Kind = "VARSH" Then
            Dim yearText = request.Nick.Trim()
            If yearText = "" Then yearText = CStr(Year(Today))
            form.Txt_NickName.Text = yearText
        Else
            form.Txt_NickName.Text = request.Nick
        End If
        form.Txt_FatherName.Text = request.Father
        form.Txt_Dt.Text = request.BirthDate
        form.Txt_Time_Hr.Text = request.BirthTime
        form.Opt_AM.Checked = request.Morning
        form.Opt_PM.Checked = Not request.Morning
        form.Opt_Male.Checked = request.Male
        form.Opt_Female.Checked = Not request.Male
        form.Cmb_Place.Text = request.Place
        form.Txt_Remarks.Text = request.Remarks
        form.Txt_Reference.Text = request.Reference
        form.Txt_SN.Text = request.Serial
        form.chkPrintCompanyNameOrNot.Checked = request.ShowTitle
        form.Chk_Prashan_Kundli.Checked = request.SpecialNo
        form.Opt_Font_H.Checked = request.Language = 0
        form.Opt_Font_P.Checked = request.Language = 1
        form.Opt_Font_E.Checked = request.Language = 2
        form.cbTemp_Rec.Checked = request.Temp
        form.Opt_SaveY.Checked = request.Kind = "DETAILED" AndAlso request.SaveRecord
        form.Opt_SaveN.Checked = Not form.Opt_SaveY.Checked
        If request.Kind = "LALKITAB" Then
            form.Opt_LalKitabJanam.Checked = request.LalJanam
            form.Opt_LalKitabVarsh.Checked = Not request.LalJanam
        End If
        If request.Kind = "MATCH_MAKING" Then
            form.Txt_Name_F.Text = request.GirlName
            form.Txt_Dt_F.Text = request.GirlDate
            form.Txt_Time_Hr_F.Text = request.GirlTime
            form.Opt_AM_F.Checked = request.GirlMorning
            form.Opt_PM_F.Checked = Not request.GirlMorning
            form.cmb_Place_F.Text = request.GirlPlace
            If request.Rashiwise Then
                form.cbMuhuratRsiwise.Checked = True
            ElseIf request.WithoutRashi Then
                form.cbMuhuratNoRsi.Checked = True
            Else
                form.cbMuhuratRsiwise.Checked = False
                form.cbMuhuratNoRsi.Checked = False
            End If
        End If
        form.RunFromShell()
        If sLastPanel = "KUNDALI" OrElse sLastPanel = "PRASHAN" OrElse sLastPanel = "LALKITAB" Then LastKind = sLastPanel
    End Sub

    ''' <summary>Loads this screen's stored Text Ganit file and shows it. Print uses the legacy full-text print.</summary>
    Friend Sub ShowBoundReport(kind As String, doPrint As Boolean)
        Dim held = ReportShelf.Find(kind)
        If held Is Nothing OrElse held.Bytes Is Nothing OrElse held.Bytes.Length = 0 Then Return
        sChoice = kind
        If held.FontName <> "" Then sFontName = held.FontName
        Try
            IO.File.WriteAllBytes(".\Text_Ganit.Txt", held.Bytes)
        Catch
            Return
        End Try
        Dim ganit = Application.OpenForms.OfType(Of Text_Ganit)().FirstOrDefault()
        Dim fresh = ganit Is Nothing OrElse ganit.IsDisposed
        If fresh Then ganit = New Text_Ganit()
        If ganit.WindowState = FormWindowState.Minimized Then ganit.WindowState = FormWindowState.Normal
        ganit.Show()
        ganit.BringToFront()
        ganit.Cmd_OK_Click()
        If doPrint Then ganit.Cmd_Print_Click()
    End Sub

    ''' <summary>Hides Text Ganit when the open screen has no report of its own.</summary>
    Friend Sub HideGanit()
        Dim ganit = Application.OpenForms.OfType(Of Text_Ganit)().FirstOrDefault()
        If ganit Is Nothing OrElse ganit.IsDisposed Then Return
        ganit.Hide()
    End Sub

    Private Sub RunNumerology(request As RunRequest)
        LastError = ""
        Dim form = Entry()
        form.Opt_Numerology.Checked = True
        form.Txt_Name.Text = request.Name
        form.Txt_NickName.Text = request.Nick
        form.Txt_Dt.Text = request.BirthDate
        form.Chk_Prashan_Kundli.Checked = request.SpecialNo
        sNativeName = Trim(UCase(request.Name))
        sNickName = UCase(If(request.Nick, ""))
        sBirthDt = request.BirthDate
        dtBirth = DateSerial(CInt(Strings.Right(sBirthDt, 4)), CInt(Mid(sBirthDt, 4, 2)), CInt(Strings.Left(sBirthDt, 2)))
        sChoice = "NUMEROLOGY"
        sCompanyName = "NIRMALA ASTROLOGY, 58-A/3, SIDHU COL, BHADSON RD, PTA, Ph:2361787, 9855110123"
        NumerologyQuiet = True
        Try
            Numerology()
            LastKind = "NUMEROLOGY"
        Catch ex As Exception
            LastError = ex.Message
            LastKind = "NUMEROLOGY"
        Finally
            NumerologyQuiet = False
            Try
                FileClose(1)
            Catch
            End Try
        End Try
    End Sub

    Private Sub RunMuhurat(request As RunRequest)
        Dim form = Application.OpenForms.OfType(Of Muhurat)().FirstOrDefault()
        If form Is Nothing Then form = New Muhurat()
        form.ShellHosted = True
        form.ShowInTaskbar = False
        form.Opacity = 0
        form.Opt_ChaturGhatika.Checked = False
        form.Opt_Abhijit.Checked = False
        form.OptRahuKaal.Checked = False
        form.Opt_Pusya.Checked = False
        form.Opt_General.Checked = False
        form.Opt_GrihArambh.Checked = False
        form.Opt_NewGrihParvesha.Checked = False
        form.Opt_OldGrihParvesha.Checked = False
        form.Opt_Shop.Checked = False
        form.Opt_Det_Marriage_Muhurat.Checked = False
        Select Case request.EventType
            Case "Abhijit"
                form.Opt_Abhijit.Checked = True
            Case "Chatur Ghatika"
                form.Opt_ChaturGhatika.Checked = True
            Case "Rahu Kaal"
                form.OptRahuKaal.Checked = True
            Case "Pusya"
                form.Opt_Pusya.Checked = True
            Case "Sarvarth Sidhi"
                form.Opt_General.Checked = True
            Case "Grih Arambha"
                form.Opt_GrihArambh.Checked = True
            Case "New Griha Parvesha"
                form.Opt_NewGrihParvesha.Checked = True
            Case "Old Griha Parvesha"
                form.Opt_OldGrihParvesha.Checked = True
            Case "Shop"
                form.Opt_Shop.Checked = True
            Case Else
                form.Opt_Det_Marriage_Muhurat.Checked = True
        End Select
        form.Txt_DtFromOnMuhurat.Text = request.BirthDate
        form.Cmb_Place.Text = request.Place
        form.chkSunRiseTimeMuh.Checked = request.UseSunrise
        If Not request.UseSunrise AndAlso form.Txt_TimeForMuhurat.Text = "" Then form.Txt_TimeForMuhurat.Text = "8.00"
        form.RunFromShell()
        LastMuhuratText = form.RichTextBox1.Text
        form.Hide()
    End Sub

    Private Sub RunResearch(request As RunRequest, life As Boolean)
        Entry()
        Dim form = Application.OpenForms.OfType(Of YogResearch)().FirstOrDefault()
        If form Is Nothing Then form = New YogResearch()
        form.Show()
        form.OptYog1.Checked = request.Yog = 1
        form.OptYog2.Checked = request.Yog = 2
        form.OptYog3.Checked = request.Yog = 3
        form.OptYog4.Checked = request.Yog = 4
        form.OptYog5.Checked = request.Yog = 5
        form.OptYog6.Checked = request.Yog = 6
        form.Cmb_Planet.Text = request.Planet
        form.Cmb_House.Text = request.House
        form.Cmb_Mode.Text = request.Mode
        form.Cmb_Grh_Rsi.Text = request.Rashi
        form.Cmb_5MahaPurush.Text = request.Maha
        form.Cmb_Conjunction.Text = request.Pair
        form.Cmb_Yuti_House.Text = If(request.YutiHouse = "", "HOUSE NO.", request.YutiHouse)
        form.Cmb_Yuti_Mode.Text = request.YutiMode
        form.Cmb_Specific_Querry.Text = request.Query
        form.chkWriteDirectQuerry.Checked = request.RemarksOn
        form.tbSearchWordingDirect.Text = request.RemarksWord
        Entry().chkPrintCompanyNameOrNot.Checked = request.ShowTitle
        If life Then
            Dim list = form.lst_Major_Spheres_of_Life
            Dim found = -1
            Dim index As Integer
            For index = 0 To list.Items.Count - 1
                If CStr(list.Items(index)).IndexOf(request.Topic, StringComparison.OrdinalIgnoreCase) >= 0 Then
                    found = index
                    Exit For
                End If
            Next
            If found < 0 Then
                list.Items.Add(request.Topic)
                found = list.Items.Count - 1
            End If
            list.SelectedIndex = found
            form.RunLifeFromShell()
        Else
            form.RunYogasFromShell()
        End If
        form.BringToFront()
    End Sub

    Private Sub RunPalm(request As RunRequest, refill As Boolean)
        PalmDraft = Nothing
        Dim form = Application.OpenForms.OfType(Of Palmistry)().FirstOrDefault()
        If form Is Nothing Then form = New Palmistry()
        form.ShowInTaskbar = False
        form.Opacity = 0
        form.Show()
        form.Hide()
        If refill Then
            form.RestoreFromShell()
            request.Lines.Clear()
            Dim index As Integer
            For index = 0 To form.lstboxPalm.Items.Count - 1
                If form.lstboxPalm.GetSelected(index) Then request.Lines.Add(CStr(form.lstboxPalm.Items(index)))
            Next
            request.PalmType = form.cmbMount.Text
            request.PalmRemedy = form.cmbRemedy.Text
            request.PalmLucky = form.cmbLucky.Text
            Return
        End If
        sNativeName = request.Name
        form.Opt_Langu_H.Checked = request.Language = 0
        form.Opt_Langu_P.Checked = request.Language = 1
        form.Opt_Langu_E.Checked = request.Language = 2
        form.cmbMount.Text = If(request.PalmType = "", "Mount", request.PalmType)
        form.cmbRemedy.Text = If(request.PalmRemedy = "", "Remedy", request.PalmRemedy)
        form.cmbLucky.Text = If(request.PalmLucky = "", "Lucky", request.PalmLucky)
        Dim row As Integer
        For row = 0 To form.lstboxPalm.Items.Count - 1
            form.lstboxPalm.SetSelected(row, request.Lines.Contains(CStr(form.lstboxPalm.Items(row))))
        Next
        form.RunFromShell()
        form.Hide()
        Dim draft As New PalmDraft With {
            .Name = request.Name,
            .Language = request.Language,
            .Mount = form.cmbMount.Text,
            .Remedy = form.cmbRemedy.Text,
            .Lucky = form.cmbLucky.Text,
            .Report = form.ReportText(),
            .FontName = sFontName
        }
        Dim picked As String
        For Each picked In request.Lines
            draft.Lines.Add(picked)
            Dim code = PalmCatalog.CodeOf(picked)
            If code = "" Then Continue For
            draft.Pieces.Add(New PalmPiece With {.Line = picked, .Code = code, .Text = form.Piece(code), .Kind = "Feature"})
        Next
        If form.cmbMount.Text <> "Mount" Then draft.Pieces.Add(New PalmPiece With {.Line = form.cmbMount.Text, .Code = form.cmbMount.Text, .Text = form.MountText(), .Kind = "Parvat"})
        If form.cmbRemedy.Text <> "Remedy" Then draft.Pieces.Add(New PalmPiece With {.Line = form.cmbRemedy.Text, .Code = form.cmbRemedy.Text, .Text = form.RemedyText(), .Kind = "Upay"})
        If form.cmbLucky.Text <> "Lucky" Then draft.Pieces.Add(New PalmPiece With {.Line = form.cmbLucky.Text, .Code = form.cmbLucky.Text, .Text = form.LuckyText(), .Kind = "Lucky"})
        PalmDraft = draft
    End Sub
End Class
