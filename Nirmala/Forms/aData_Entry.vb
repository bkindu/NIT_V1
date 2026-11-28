Imports System.Data
Imports Microsoft.Data.SqlClient
Imports Microsoft.VisualBasic.FileSystem

' VB6: aData_Entry. Startup form. MDI child.
' Scale in the .frm is user units that match twips. Control moves in Form_Load divide by 15.

Partial Public Class aData_Entry
    Private dTime As Double
    Private sTime As String
    Private sAMPM As String
    Private iSz As Integer
    Private iSz1 As Integer
    Private iSz2 As Integer
    Private iSz3 As Integer
    Private iSz4 As Integer
    Private iSN As Integer
    Private dtBirth_F As Date
    Private dBirthTime_F As Double
    Private sRemarks As String
    Private sNativeName_F As String
    Private sBirthDt_M As String
    Private sBirthTime_M As String
    Private sBirthPlace_M As String
    Private sBirthDt_F As String
    Private sBirthTime_F As String
    Private sBirthPlace_F As String

    Public Sub New()
        InitializeComponent()
    End Sub

    Private Function Tw(v As Double) As Integer
        Return CInt(v / 15.0R)
    End Function

    ' VB6: chkPrintCompanyNameOrNot_Click
    Private Sub chkPrintCompanyNameOrNot_Click(sender As Object, e As EventArgs) Handles chkPrintCompanyNameOrNot.Click
        If chkPrintCompanyNameOrNot.Checked = False Then
            lbl_SN.Visible = False
            Txt_SN.Visible = False
            Txt_Remarks.Visible = False
            Lbl_Remarks.Visible = False
            Lbl_Reference.Visible = False
            Txt_Reference.Visible = False
        Else
            lbl_SN.Visible = True
            Txt_SN.Visible = True
            Txt_Remarks.Visible = True
            Lbl_Remarks.Visible = True
            Lbl_Reference.Visible = True
            Txt_Reference.Visible = True
        End If
    End Sub

    ' VB6: Cmd_AddPlace_Click
    Private Sub Cmd_AddPlace_Click(sender As Object, e As EventArgs) Handles Cmd_AddPlace.Click
        Dim f = Application.OpenForms.OfType(Of Atlas)().FirstOrDefault()
        If f Is Nothing Then f = New Atlas()
        If f.MdiParent Is Nothing Then f.MdiParent = Me.MdiParent
        f.Show()
    End Sub

    ' VB6: Cmd_OK_Click
    Private Sub Cmd_OK_Click(sender As Object, e As EventArgs) Handles Cmd_OK.Click
        Dim bTemp_Rec As Boolean
        sNativeName = Trim(UCase(Txt_Name.Text))
        sNickName = UCase(Txt_NickName.Text)
        sX = ""
        If Opt_Male.Checked = True Then
            sGender = "Male"
            sX = "Y"
        ElseIf Opt_Female.Checked = True Then
            sGender = "Female"
            sX = "Y"
        End If
        If Opt_Detailed.Checked = True And sX = "" Then
            MsgBox("Select Gender and redo")
            Exit Sub
        End If
        sX = ""
        sFatherName = UCase(Txt_FatherName.Text)
        sBirthDt = Txt_Dt.Text
        dtBirth = DateSerial(CInt(Strings.Right(sBirthDt, 4)), CInt(Mid(sBirthDt, 4, 2)), CInt(Strings.Left(sBirthDt, 2)))
        If Opt_AM.Checked = True Then
            sAMPM = "AM"
        ElseIf Opt_PM.Checked = True Then
            sAMPM = "PM"
        End If
        sX = Time_Handler(Txt_Time_Hr.Text, sAMPM)
        String_Builder(sX, ",")
        sBirthTime = sData(1)
        sBirthTime24Hr = sData(2)
        dBirthTime = CDbl(sData(3))
        sTxt = Cmb_Place.Text
        If sTxt = "" Or InStr(sTxt, ",") = 0 Then
            MsgBox("Please Select Place of Birth from drop down list")
            ApplyChoiceCaption()
            Exit Sub
        End If
        String_Builder(sTxt, ",")
        sBirthPlace = sData(1)
        sCountry = sData(2)
        dLatt = FNDG(Val(sData(3)))
        dLong = FNDG(Val(sData(4)))
        dTimeZone = FNDG(Val(sData(5)))
        sSummerTime = sData(6)
        sRemarks = Txt_Remarks.Text
        sRef = Txt_Reference.Text
        sPresentDate = Txt_NickName.Text
        If chkPrintCompanyNameOrNot.Checked = False Then
            sCompanyName = Space(77)
        Else
            sCompanyName = "NIRMALA ASTROLOGY, 58-A/3, SIDHU COL, BHADSON RD, PTA, Ph:2361787, 9855110123"
        End If
        If Opt_Font_H.Checked = True Then
            sFontName = "Kundli"
        ElseIf Opt_Font_P.Checked = True Then
            sFontName = "Asees"
        ElseIf Opt_Font_E.Checked = True Then
            sFontName = "Courier New"
        Else
            sFontName = "Kundli"
        End If

        Try
            FileClose(1)
        Catch
        End Try
        FileOpen(1, ".\Refill_Horo.Txt", OpenMode.Output)
        WriteLine(1, Txt_Name.Text, Opt_Male.Checked, Txt_FatherName.Text, Txt_Dt.Text, Txt_Time_Hr.Text,
                  Opt_AM.Checked, sBirthPlace, Opt_Detailed.Checked, Opt_Kundli.Checked, Txt_Reference.Text)
        FileClose(1)

        If Opt_Detailed.Checked Then
            sChoice = "DETAILED"
            Control_Panel()
        ElseIf Opt_Medium.Checked Then
            sChoice = "MEDIUM"
            Control_Panel()
        ElseIf Opt_Kundli.Checked Then
            sChoice = "KUNDALI"
            Control_Panel()
        ElseIf Opt_Varsh.Checked Then
            sChoice = "VARSH"
            Control_Panel()
        ElseIf Opt_Match.Checked Then
            sChoice = "MATCH_MAKING"
            Data_Female_4Match_Making()
            Control_Panel()
        ElseIf Opt_Prashan_Kundli.Checked Then
            sChoice = "PRASHAN"
            Control_Panel()
        ElseIf Opt_Numerology.Checked Then
            Chk_Prashan_Kundli.Visible = True
            sChoice = "NUMEROLOGY"
            Numerology()
        ElseIf Opt_Palmistry.Checked Then
            sChoice = "PALMISTRY"
            Dim palm = Application.OpenForms.OfType(Of Palmistry)().FirstOrDefault()
            If palm Is Nothing Then palm = New Palmistry()
            palm.Show()
        ElseIf Opt_LalKitab.Checked Then
            sChoice = "LALKITAB"
            Control_Panel()
        ElseIf Opt_BioRhythms.Checked Then
            sChoice = "BIORHYTHMS"
            BioRhythms()
        ElseIf Opt_Graphology.Checked Then
            sChoice = "GRAPHOLOGY"
            Dim graph = Application.OpenForms.OfType(Of Graphology)().FirstOrDefault()
            If graph Is Nothing Then graph = New Graphology()
            graph.Show()
        ElseIf Opt_Muhurat.Checked Then
            sChoice = "MUHURAT"
            Control_Panel()
        Else
            MsgBox("Selection any option to process")
        End If

        If Opt_Detailed.Checked = False Then Exit Sub

        If Opt_SaveY.Checked = True Then
            Dim found = modDB.ExecuteQuery(
                "SELECT SN, Native_Name, sBirth_Dt, sBirth_Time, Birth_Place, Addresses, Remarks FROM Record_F_Natives WHERE sBirth_Dt = @sBirth_Dt",
                New SqlParameter("@sBirth_Dt", sBirthDt))
            sX = ""
            For Each row As DataRow In found.Rows
                sData(1) = Cell(row, "Native_Name")
                sData(2) = Cell(row, "sBirth_Dt")
                sData(3) = Cell(row, "sBirth_Time")
                sData(4) = Cell(row, "Birth_Place")
                If Not IsDBNull(row("Addresses")) Then sData(5) = CStr(row("Addresses")) Else sData(5) = "NIL"
                If Not IsDBNull(row("Remarks")) Then sData(6) = CStr(row("Remarks")) Else sData(6) = "NIL"
                sX = sX & vbCrLf & vbCrLf &
                    row("SN").ToString() & ", " & sData(1) & ", " & sData(2) & ", " & sData(3) & ", " & sData(4) & ", Ref:" & sData(5) & ", Remarks:" & sData(6)
            Next
            iSN = CInt(modDB.ExecuteScalar("SELECT ISNULL(MAX(SN), 0) + 1 FROM Record_F_Natives"))
            If sX <> "" Then
                iX = MsgBox(sX & vbCrLf & vbCrLf & "Similar Record already exists, do you want to save it?", vbYesNo)
                If iX <> 6 Then Exit Sub
            End If
            If Txt_Reference.Text = "" Then Txt_Reference.Text = "NIL"
            If sRemarks = "" Then sRemarks = "NIL"
            If InStr(Txt_Reference.Text, "'") > 0 Then Txt_Reference.Text = Replace(Txt_Reference.Text, "'", "z")
            If InStr(sRemarks, "'") > 0 Then sRemarks = Replace(sRemarks, "'", "z")
            If cbTemp_Rec.Checked Then bTemp_Rec = True Else bTemp_Rec = False

            ' VB6 insert lists UA4-UA8 then VM4-VM8, but the values are iVM then iUA.
            modDB.ExecuteNonQuery(
                "INSERT INTO Record_F_Natives (SN, Native_Name, Gender, sBirth_Dt, Birth_Place, sBirth_Time, Country, Addresses, Remarks, " &
                "[Asc],[Sun],[Mon],[Mar],[Mer],[Jup],[Ven],[Sat],[Rah],[Ket],[UA4],[UA5],[UA6],[UA7],[UA8],[VM4],[VM5],[VM6],[VM7],[VM8],Temp_Rec) " &
                "VALUES (@SN,@Native_Name,@Gender,@sBirth_Dt,@Birth_Place,@sBirth_Time,@Country,@Addresses,@Remarks," &
                "@Asc,@Sun,@Mon,@Mar,@Mer,@Jup,@Ven,@Sat,@Rah,@Ket,@UA4,@UA5,@UA6,@UA7,@UA8,@VM4,@VM5,@VM6,@VM7,@VM8,@Temp_Rec)",
                P("@SN", CStr(iSN)), P("@Native_Name", sNativeName), P("@Gender", Strings.Left(sGender, 1)), P("@sBirth_Dt", sBirthDt),
                P("@Birth_Place", sBirthPlace), P("@sBirth_Time", sBirthTime24Hr), P("@Country", sCountry),
                P("@Addresses", Txt_Reference.Text), P("@Remarks", sRemarks),
                P("@Asc", CStr(Lag)), P("@Sun", CStr(iHsOfPlt(2))), P("@Mon", CStr(iHsOfPlt(3))),
                P("@Mar", CStr(iHsOfPlt(4))), P("@Mer", CStr(iHsOfPlt(5))), P("@Jup", CStr(iHsOfPlt(6))),
                P("@Ven", CStr(iHsOfPlt(7))), P("@Sat", CStr(iHsOfPlt(8))), P("@Rah", CStr(iHsOfPlt(9))),
                P("@Ket", CStr(iHsOfPlt(10))),
                P("@UA4", CStr(iVM(4))), P("@UA5", CStr(iVM(5))), P("@UA6", CStr(iVM(6))), P("@UA7", CStr(iVM(7))), P("@UA8", CStr(iVM(8))),
                P("@VM4", CStr(iUA(4))), P("@VM5", CStr(iUA(5))), P("@VM6", CStr(iUA(6))), P("@VM7", CStr(iUA(7))), P("@VM8", CStr(iUA(8))),
                New SqlParameter("@Temp_Rec", bTemp_Rec))
            MsgBox("New Record Saved")
        End If

        If chkUpdt_Whole_Rec.Checked Then
            modDB.ExecuteNonQuery(
                "UPDATE Record_F_Natives SET Addresses=@Addresses, Remarks=@Remarks, Gender=@Gender, Native_Name=@Native_Name, " &
                "sBirth_Dt=@sBirth_Dt, sBirth_Time=@sBirth_Time, Birth_Place=@Birth_Place, Country=@Country, " &
                "[Asc]=@Asc,[Sun]=@Sun,[Mon]=@Mon,[Mar]=@Mar,[Mer]=@Mer,[Jup]=@Jup,[Ven]=@Ven,[Sat]=@Sat,[Rah]=@Rah,[Ket]=@Ket," &
                "[UA4]=@UA4,[UA5]=@UA5,[UA6]=@UA6,[UA7]=@UA7,[UA8]=@UA8,[VM4]=@VM4,[VM5]=@VM5,[VM6]=@VM6,[VM7]=@VM7,[VM8]=@VM8 " &
                "WHERE [SN]=@SN",
                P("@Addresses", Txt_Reference.Text), P("@Remarks", sRemarks), P("@Gender", Strings.Left(sGender, 1)),
                P("@Native_Name", Txt_Name.Text), P("@sBirth_Dt", sBirthDt), P("@sBirth_Time", sBirthTime24Hr),
                P("@Birth_Place", sBirthPlace), P("@Country", sCountry),
                P("@Asc", CStr(Lag)), P("@Sun", CStr(iHsOfPlt(2))), P("@Mon", CStr(iHsOfPlt(3))),
                P("@Mar", CStr(iHsOfPlt(4))), P("@Mer", CStr(iHsOfPlt(5))), P("@Jup", CStr(iHsOfPlt(6))),
                P("@Ven", CStr(iHsOfPlt(7))), P("@Sat", CStr(iHsOfPlt(8))), P("@Rah", CStr(iHsOfPlt(9))),
                P("@Ket", CStr(iHsOfPlt(10))),
                P("@UA4", CStr(iUA(4))), P("@UA5", CStr(iUA(5))), P("@UA6", CStr(iUA(6))), P("@UA7", CStr(iUA(7))), P("@UA8", CStr(iUA(8))),
                P("@VM4", CStr(iVM(4))), P("@VM5", CStr(iVM(5))), P("@VM6", CStr(iVM(6))), P("@VM7", CStr(iVM(7))), P("@VM8", CStr(iVM(8))),
                P("@SN", Txt_SN.Text))
            MsgBox("Complete Record updated")
            chkUpdt_Whole_Rec.Checked = False
        End If
    End Sub

    ' VB6: cmdUpdt_withoutKundli_Click
    Private Sub cmdUpdt_withoutKundli_Click(sender As Object, e As EventArgs) Handles cmdUpdt_withoutKundli.Click
        If Opt_Male.Checked = True Then sX = "M" Else sX = "F"
        sRemarks = Txt_Remarks.Text
        modDB.ExecuteNonQuery(
            "UPDATE Record_F_Natives SET Addresses=@Addresses, Remarks=@Remarks, Gender=@Gender, Native_Name=@Native_Name WHERE [SN]=@SN",
            P("@Addresses", Txt_Reference.Text), P("@Remarks", sRemarks), P("@Gender", sX),
            P("@Native_Name", Txt_Name.Text), P("@SN", Txt_SN.Text))
        MsgBox("Remarks etc. of Record updated")
    End Sub

    ' VB6: Opt_IshtKal2IST_Click
    Private Sub Opt_IshtKal2IST_Click(sender As Object, e As EventArgs) Handles Opt_IshtKal2IST.Click
        MsgBox("This button deleted")
    End Sub

    ' VB6: Txt_Name_GotFocus
    Private Sub Txt_Name_GotFocus(sender As Object, e As EventArgs) Handles Txt_Name.GotFocus
        Txt_Name.SelectionStart = 0
        Txt_Name.SelectionLength = Len(Txt_Name.Text)
    End Sub

    ' VB6: Txt_Name_F_GotFocus
    Private Sub Txt_Name_F_GotFocus(sender As Object, e As EventArgs) Handles Txt_Name_F.GotFocus
        Txt_Name_F.SelectionStart = 0
        Txt_Name_F.SelectionLength = Len(Txt_Name_F.Text)
    End Sub

    ' VB6: Txt_FatherName_GotFocus
    Private Sub Txt_FatherName_GotFocus(sender As Object, e As EventArgs) Handles Txt_FatherName.GotFocus
        Txt_FatherName.SelectionStart = 0
        Txt_FatherName.SelectionLength = Len(Txt_FatherName.Text)
    End Sub

    ' VB6: Txt_Dt_GotFocus
    Private Sub Txt_Dt_GotFocus(sender As Object, e As EventArgs) Handles Txt_Dt.GotFocus
        Txt_Dt.SelectionStart = 0
        Txt_Dt.SelectionLength = Len(Txt_Dt.Text)
    End Sub

    ' VB6: Txt_Dt_F_GotFocus
    Private Sub Txt_Dt_F_GotFocus(sender As Object, e As EventArgs) Handles Txt_Dt_F.GotFocus
        Txt_Dt_F.SelectionStart = 0
        Txt_Dt_F.SelectionLength = Len(Txt_Dt_F.Text)
    End Sub

    ' VB6: Txt_NickName_GotFocus
    Private Sub Txt_NickName_GotFocus(sender As Object, e As EventArgs) Handles Txt_NickName.GotFocus
        Txt_NickName.SelectionStart = 0
        Txt_NickName.SelectionLength = Len(Txt_NickName.Text)
    End Sub

    ' VB6: Txt_Time_Hr_GotFocus
    Private Sub Txt_Time_Hr_GotFocus(sender As Object, e As EventArgs) Handles Txt_Time_Hr.GotFocus
        Txt_Time_Hr.SelectionStart = 0
        Txt_Time_Hr.SelectionLength = Len(Txt_Time_Hr.Text)
    End Sub

    ' VB6: Txt_Time_Hr_F_GotFocus
    Private Sub Txt_Time_Hr_F_GotFocus(sender As Object, e As EventArgs) Handles Txt_Time_Hr_F.GotFocus
        Txt_Time_Hr_F.SelectionStart = 0
        Txt_Time_Hr_F.SelectionLength = Len(Txt_Time_Hr_F.Text)
    End Sub

    ' VB6: Txt_Reference_GotFocus
    Private Sub Txt_Reference_GotFocus(sender As Object, e As EventArgs) Handles Txt_Reference.GotFocus
        Txt_Reference.SelectionStart = 0
        Txt_Reference.SelectionLength = Len(Txt_Reference.Text)
    End Sub

    ' VB6: Txt_Remarks_GotFocus
    Private Sub Txt_Remarks_GotFocus(sender As Object, e As EventArgs) Handles Txt_Remarks.GotFocus
        Concatenate_SelectedText_in_Remarks()
        Txt_Remarks.SelectionStart = 0
    End Sub

    ' VB6: Concatenate_SelectedText_in_Remarks
    Private Sub Concatenate_SelectedText_in_Remarks()
        Try
            sRemarks = ""
            sRemarks = CStr(lst_Sepecific_Sphere_of_Life.Items(lst_Sepecific_Sphere_of_Life.Items.Count - 1))
            If InStr(sRemarks, "|+") > 0 Or InStr(sRemarks, "|-") > 0 Then
                sRemarks = "|" & Mid(sRemarks, 3)
            End If
            For Z = 0 To lst_Sepecific_Sphere_of_Life.Items.Count - 1
                If lst_Sepecific_Sphere_of_Life.GetSelected(Z) Then
                    If Strings.Right(sRemarks, 1) = ":" Then
                        sRemarks = sRemarks & " " & CStr(lst_Sepecific_Sphere_of_Life.Items(Z))
                    Else
                        sRemarks = sRemarks & ", " & CStr(lst_Sepecific_Sphere_of_Life.Items(Z))
                    End If
                End If
            Next
            If Strings.Right(sRemarks, 1) = ":" Then Exit Sub
            If Txt_Remarks.Text <> "" Then
                Txt_Remarks.Text = Txt_Remarks.Text & " " & sRemarks
            Else
                Txt_Remarks.Text = sRemarks
            End If
        Catch
        End Try
    End Sub

    ' VB6: Txt_Dt_LostFocus
    Private Sub Txt_Dt_LostFocus(sender As Object, e As EventArgs) Handles Txt_Dt.LostFocus
        If Mid(Txt_Dt.Text, 3, 1) = "-" Or Mid(Txt_Dt.Text, 6, 1) = "-" Then
            Txt_Dt.Text = Replace(Txt_Dt.Text, "-", ".", 1, 2)
        ElseIf Mid(Txt_Dt.Text, 3, 1) = "/" Or Mid(Txt_Dt.Text, 6, 1) = "/" Then
            Txt_Dt.Text = Replace(Txt_Dt.Text, "/", ".", 1, 2)
        End If
        Txt = Chk_Validity_Dt(Txt_Dt.Text)
        If Txt <> "" Then
            Txt_Dt.Focus()
            sFault = ""
            ApplyChoiceCaption()
            Exit Sub
        End If
    End Sub

    ' VB6: Txt_Dt_F_LostFocus. The "-" branch replaces Txt_Dt, not Txt_Dt_F. Kept.
    Private Sub Txt_Dt_F_LostFocus(sender As Object, e As EventArgs) Handles Txt_Dt_F.LostFocus
        If Mid(Txt_Dt_F.Text, 3, 1) = "-" Or Mid(Txt_Dt_F.Text, 6, 1) = "-" Then
            Txt_Dt_F.Text = Replace(Txt_Dt.Text, "-", ".", 1, 2)
        ElseIf Mid(Txt_Dt_F.Text, 3, 1) = "/" Or Mid(Txt_Dt_F.Text, 6, 1) = "/" Then
            Txt_Dt_F.Text = Replace(Txt_Dt_F.Text, "/", ".", 1, 2)
        End If
        Txt = Chk_Validity_Dt(Txt_Dt_F.Text)
        If Txt <> "" Then
            Txt_Dt_F.Focus()
            sFault = ""
            ApplyChoiceCaption()
            Exit Sub
        End If
    End Sub

    ' VB6: Txt_Time_Hr_LostFocus
    Private Sub Txt_Time_Hr_LostFocus(sender As Object, e As EventArgs) Handles Txt_Time_Hr.LostFocus
        If Len(Txt_Time_Hr.Text) <> 5 Or Mid(Txt_Time_Hr.Text, 3, 1) <> "." Then
            MsgBox("Enter time in proper format as  '07.47'  and not as " & Txt_Time_Hr.Text)
            ApplyChoiceCaption()
            Txt_Time_Hr.Focus()
        End If
        dBirthTime = Val(Txt_Time_Hr.Text)
        If (dBirthTime <> 12) And (dBirthTime > 12 And dBirthTime < 13) Then
            MsgBox("If birth is at Noon then OK. If birth happened to be after midnight 12 enter '00.XX'")
            Opt_PM.Checked = True
        End If
        If dBirthTime >= 0 And dBirthTime < 12 Then
            Opt_AM.Checked = True
        ElseIf dBirthTime >= 13 And dBirthTime <> 24 Then
            Opt_PM.Checked = True
        ElseIf dBirthTime = 24 Then
            MsgBox("Please enter correct Time of Birth, not 24 Hours")
            Exit Sub
        ElseIf dBirthTime = 12 Then
            MsgBox("12 O'clock has been considered of Noon" & vbCrLf & "and Enter '0' if birth time is at midnight 12")
            Opt_PM.Checked = True
        End If
    End Sub

    ' VB6: Txt_Time_Hr_F_LostFocus
    Private Sub Txt_Time_Hr_F_LostFocus(sender As Object, e As EventArgs) Handles Txt_Time_Hr_F.LostFocus
        If Cmb_Hr.Text <> "Hr" And Cmb_Min.Text <> "Min" Then Exit Sub
        If Len(Txt_Time_Hr_F.Text) <> 5 Or Mid(Txt_Time_Hr_F.Text, 3, 1) <> "." Then
            MsgBox("Enter time in proper format as  '07.47'  and not as " & Txt_Time_Hr_F.Text)
            ApplyChoiceCaption()
            Txt_Time_Hr_F.Focus()
        End If
        dBirthTime = Val(Txt_Time_Hr_F.Text)
        If (dBirthTime <> 12) And (dBirthTime > 12 And dBirthTime < 13) Then
            MsgBox("If birth is at Noon then OK. If birth happened to be after midnight 12 enter '00.XX'")
            Opt_PM_F.Checked = True
        End If
        If dBirthTime >= 0 And dBirthTime < 12 Then
            Opt_AM_F.Checked = True
        ElseIf dBirthTime >= 13 And dBirthTime <> 24 Then
            Opt_PM_F.Checked = True
        ElseIf dBirthTime = 24 Then
            MsgBox("Please enter correct Time of Birth, not 24 Hours")
            Exit Sub
        ElseIf dBirthTime = 12 Then
            MsgBox("12 O'clock has been considered of Noon" & vbCrLf & "and Enter '0' if birth time is at midnight 12")
            Opt_PM_F.Checked = True
        End If
    End Sub

    ' VB6: Cmb_Hr_LostFocus
    Private Sub Cmb_Hr_LostFocus(sender As Object, e As EventArgs) Handles Cmb_Hr.LostFocus
        If Cmb_Hr.Text = "Hr" Then Exit Sub
        If Cmb_Min.Text = "Min" Then Cmb_Min.Text = "0"
        If Val(Cmb_Hr.Text) < 10 Then Txt = "0" & Cmb_Hr.Text Else Txt = Cmb_Hr.Text
        If Val(Cmb_Min.Text) < 10 Then
            Txt = Txt & "." & "0" & Cmb_Min.Text
        Else
            Txt = Txt & "." & Cmb_Min.Text
        End If
        Txt_Time_Hr.Text = Txt
        Txt_Time_Hr_LostFocus(Txt_Time_Hr, EventArgs.Empty)
    End Sub

    ' VB6: Cmb_Min_LostFocus
    Private Sub Cmb_Min_LostFocus(sender As Object, e As EventArgs) Handles Cmb_Min.LostFocus
        If Cmb_Min.Text = "Min" Then Exit Sub
        If Val(Cmb_Hr.Text) < 10 Then Txt = "0" & Cmb_Hr.Text Else Txt = Cmb_Hr.Text
        If Val(Cmb_Min.Text) < 10 Then
            Txt = Txt & "." & "0" & Cmb_Min.Text
        Else
            Txt = Txt & "." & Cmb_Min.Text
        End If
        Txt_Time_Hr.Text = Txt
    End Sub

    ' VB6: Opt_Detailed_Click
    Private Sub Opt_Detailed_Click(sender As Object, e As EventArgs) Handles Opt_Detailed.Click
        OpeningScreenDefaultSetting()
        Opt_Detailed.BackColor = Color.Red
        Fra_Sex.Visible = True
        Opt_Male.Visible = True
        Opt_Female.Visible = True
        Lbl_FatherName.Visible = True
        Txt_FatherName.Visible = True
        Lbl_DtOfBirth.Visible = True
        Txt_Dt.Visible = True
        Lbl_Time.Visible = True
        Fra_Time.Visible = True
        Txt_Time_Hr.Visible = True
        Opt_AM.Visible = True
        Opt_PM.Visible = True
        Cmb_Hr.Visible = True
        Cmb_Min.Visible = True
        Lbl_Place.Visible = True
        Cmb_Place.Visible = True
        Lbl_Reference.Visible = True
        Txt_Reference.Visible = True
        Lbl_Remarks.Visible = True
        Txt_Remarks.Visible = True
        lbl_SN.Visible = True
        Txt_SN.Visible = True
        lst_Sepecific_Sphere_of_Life.Visible = True
        lst_Major_Spheres_of_Life.Visible = True
        Fra_SaveBirth.Visible = True
        Opt_SaveY.Visible = True
        Opt_SaveN.Visible = True
        cbTemp_Rec.Visible = True
        Cmd_AddPlace.Visible = True
        If Txt_SN.Text <> "" Then
            cmdUpdt_withoutKundli.Visible = True
            chkUpdt_Whole_Rec.Visible = True
        End If
        chkPrintCompanyNameOrNot_Click(chkPrintCompanyNameOrNot, EventArgs.Empty)
    End Sub

    ' VB6: Opt_Medium_Click
    Private Sub Opt_Medium_Click(sender As Object, e As EventArgs) Handles Opt_Medium.Click
        OpeningScreenDefaultSetting()
        Opt_Medium.BackColor = Color.Red
        Fra_Sex.Visible = True
        Opt_Male.Visible = True
        Opt_Female.Visible = True
        Lbl_FatherName.Visible = True
        Txt_FatherName.Visible = True
        Lbl_DtOfBirth.Visible = True
        Txt_Dt.Visible = True
        Lbl_Time.Visible = True
        Fra_Time.Visible = True
        Txt_Time_Hr.Visible = True
        Opt_AM.Visible = True
        Opt_PM.Visible = True
        Cmb_Hr.Visible = True
        Cmb_Min.Visible = True
        Lbl_Place.Visible = True
        Cmb_Place.Visible = True
        Cmd_AddPlace.Visible = True
    End Sub

    ' VB6: Opt_Kundli_Click
    Private Sub Opt_Kundli_Click(sender As Object, e As EventArgs) Handles Opt_Kundli.Click
        OpeningScreenDefaultSetting()
        Chk_Prashan_Kundli.Visible = True
        Chk_Prashan_Kundli.Text = "Include Prashan Kundli"
        Opt_Kundli.BackColor = Color.Red
        Fra_Sex.Visible = True
        Opt_Male.Visible = True
        Opt_Female.Visible = True
        Lbl_Time.Visible = True
        Fra_Time.Visible = True
        Txt_Time_Hr.Visible = True
        Opt_AM.Visible = True
        Opt_PM.Visible = True
        Cmb_Hr.Visible = True
        Cmb_Min.Visible = True
        Lbl_Place.Visible = True
        Cmb_Place.Visible = True
        Cmd_AddPlace.Visible = True
    End Sub

    ' VB6: Opt_Varsh_Click
    Private Sub Opt_Varsh_Click(sender As Object, e As EventArgs) Handles Opt_Varsh.Click
        OpeningScreenDefaultSetting()
        Opt_Varsh.BackColor = Color.Red
        Lbl_NickName.Visible = True
        Lbl_NickName.Text = "Year"
        Txt_NickName.Visible = True
        Txt_NickName.Text = CStr(Year(Today))
        Txt_NickName.TextAlign = HorizontalAlignment.Center
        Fra_Sex.Visible = True
        Opt_Male.Visible = True
        Opt_Female.Visible = True
        Lbl_DtOfBirth.Visible = True
        Txt_Dt.Visible = True
        Lbl_Time.Visible = True
        Fra_Time.Visible = True
        Txt_Time_Hr.Visible = True
        Opt_AM.Visible = True
        Opt_PM.Visible = True
        Cmb_Hr.Visible = True
        Cmb_Min.Visible = True
        Lbl_Place.Visible = True
        Cmb_Place.Visible = True
        Cmd_AddPlace.Visible = True
        Fra_Pred_Language.Visible = True
        Opt_Font_H.Visible = True
        Opt_Font_P.Visible = True
        Opt_Font_E.Visible = True
    End Sub

    ' VB6: Opt_Match_Click
    Private Sub Opt_Match_Click(sender As Object, e As EventArgs) Handles Opt_Match.Click
        If Opt_Female.Checked = True Then
            Txt_Name_F.Text = Txt_Name.Text
            Txt_Dt_F.Text = Txt_Dt.Text
            Txt_Time_Hr_F.Text = Txt_Time_Hr.Text
            Opt_AM_F.Checked = Opt_AM.Checked
            Opt_PM_F.Checked = Opt_PM.Checked
            cmb_Place_F.Text = Cmb_Place.Text
        End If
        OpeningScreenDefaultSetting()
        Opt_Match.BackColor = Color.Red
        Fra_Sex.Visible = True
        Opt_Male.Visible = True
        Opt_Female.Visible = True
        Lbl_Time.Visible = True
        Fra_Time.Visible = True
        Txt_Time_Hr.Visible = True
        Opt_AM.Visible = True
        Opt_PM.Visible = True
        Cmb_Hr.Visible = True
        Cmb_Min.Visible = True
        Lbl_Place.Visible = True
        Cmb_Place.Visible = True
        Cmd_AddPlace.Visible = True
        lblFemaleBirthData.Visible = True
        Txt_Name_F.Visible = True
        Txt_Dt_F.Visible = True
        Txt_Time_Hr_F.Visible = True
        cmb_Place_F.Visible = True
        cmbMalesRec.Visible = True
        cmbFemalesRec.Visible = True
        chk_SaveRecMale.Visible = True
        chk_SaveRecFemale.Visible = True
        fraAMPM_F.Visible = True
        cmd_Edit_MatchMales.Visible = True
        cmd_Edit_MatchFemales.Visible = True
        cbMuhuratNoRsi.Visible = True
        cbMuhuratRsiwise.Visible = True
        cmbMalesRec.Items.Clear()
        cmbFemalesRec.Items.Clear()
        cmbMalesRec.Text = "Birth Record of Boys"
        cmbFemalesRec.Text = "Birth Record of Girls"
        Refill_Match_BothCombos()
        PageShell.Refit(Me)
    End Sub

    ' VB6: Opt_Gochar_Click
    Private Sub Opt_Gochar_Click(sender As Object, e As EventArgs) Handles Opt_Gochar.Click
        MsgBox("Gochar button deleted")
    End Sub

    ' VB6: Opt_Prashan_Kundli_Click
    Private Sub Opt_Prashan_Kundli_Click(sender As Object, e As EventArgs) Handles Opt_Prashan_Kundli.Click
        OpeningScreenDefaultSetting()
        Opt_Prashan_Kundli.BackColor = Color.Red
        Lbl_Time.Visible = True
        Fra_Time.Visible = True
        Txt_Time_Hr.Visible = True
        Opt_AM.Visible = True
        Opt_PM.Visible = True
        Lbl_Place.Visible = True
        Cmb_Place.Visible = True
        Cmd_AddPlace.Visible = True
        Txt_Name.Text = "Prasan Lagan"
        Txt_FatherName.Text = ""
        Cmb_Place.Text = "PATIALA,INDIA,30.19,76.24,5.30,N"
        Txt_Reference.Text = ""
        Txt_Remarks.Text = ""
        Txt_SN.Text = ""
        Txt_Dt.Text = Mid(DateString, 4, 2) & "." & Strings.Left(DateString, 2) & "." & Strings.Right(DateString, 4)
        Txt_Time_Hr.Text = Strings.Left(TimeString, 2) & "." & Mid(TimeString, 4, 2)
        If Int(Val(Txt_Time_Hr.Text)) >= 12 Then Opt_PM.Checked = True
    End Sub

    ' VB6: Opt_Panchang_Click
    Private Sub Opt_Panchang_Click(sender As Object, e As EventArgs) Handles Opt_Panchang.Click
        MsgBox("Panchang form deleted")
    End Sub

    ' VB6: Opt_Library_Click
    Private Sub Opt_Library_Click(sender As Object, e As EventArgs) Handles Opt_Library.Click
        MsgBox("Library button deleted")
    End Sub

    ' VB6: Opt_Muhurat_Click
    Private Sub Opt_Muhurat_Click(sender As Object, e As EventArgs) Handles Opt_Muhurat.Click
        Dim f = Application.OpenForms.OfType(Of Muhurat)().FirstOrDefault()
        If f Is Nothing Then f = New Muhurat()
        f.Show()
    End Sub

    ' VB6: Opt_Numerology_Click
    Private Sub Opt_Numerology_Click(sender As Object, e As EventArgs) Handles Opt_Numerology.Click
        OpeningScreenDefaultSetting()
        Opt_Numerology.BackColor = Color.Red
        Lbl_NickName.Visible = True
        Lbl_NickName.Text = "Nick name"
        Txt_NickName.Visible = True
        Chk_Prashan_Kundli.Visible = True
        Chk_Prashan_Kundli.Text = "Check Special No."
        Lbl_Name.Text = "Name or number"
    End Sub

    ' VB6: Opt_Palmistry_Click
    Private Sub Opt_Palmistry_Click(sender As Object, e As EventArgs) Handles Opt_Palmistry.Click
        OpeningScreenDefaultSetting()
        Opt_Palmistry.BackColor = Color.Red
        Lbl_DtOfBirth.Visible = False
        Txt_Dt.Visible = False
        Cmb_Hr.Visible = False
        Cmb_Min.Visible = False
        Fra_Pred_Language.Visible = True
        Opt_Font_H.Visible = True
        Opt_Font_P.Visible = True
        Opt_Font_E.Visible = True
    End Sub

    ' VB6: Opt_Research_Click
    Private Sub Opt_Research_Click(sender As Object, e As EventArgs) Handles Opt_Research.Click
        OpeningScreenDefaultSetting()
        Opt_Research.BackColor = Color.Red
        Dim f = Application.OpenForms.OfType(Of YogResearch)().FirstOrDefault()
        If f Is Nothing Then f = New YogResearch()
        f.Show()
    End Sub

    ' VB6: Opt_LalKitab_Click
    Private Sub Opt_LalKitab_Click(sender As Object, e As EventArgs) Handles Opt_LalKitab.Click
        OpeningScreenDefaultSetting()
        Opt_LalKitab.BackColor = Color.Red
        Lbl_NickName.Visible = False
        Txt_NickName.Visible = False
        Fra_LalKitab.Visible = True
        Opt_LalKitabJanam.Visible = True
        Opt_LalKitabVarsh.Visible = True
        Opt_LalKitabJanam.Checked = True
        Fra_LalKitab.Left = Tw(1800)
        Fra_LalKitab.Width = Tw(3400)
        Fra_LalKitab.Top = Tw(1975)
        Fra_LalKitab.Height = Tw(450)
        Fra_Sex.Visible = True
        Opt_Male.Visible = True
        Opt_Female.Visible = True
        Lbl_Time.Visible = True
        Fra_Time.Visible = True
        Txt_Time_Hr.Visible = True
        Opt_AM.Visible = True
        Opt_PM.Visible = True
        Lbl_Place.Visible = True
        Cmb_Place.Visible = True
        Cmd_AddPlace.Visible = True
        Fra_Pred_Language.Visible = True
        Opt_Font_H.Visible = True
        Opt_Font_P.Visible = True
        Opt_Font_E.Visible = True
    End Sub

    ' VB6: Opt_BioRhythms_Click
    Private Sub Opt_BioRhythms_Click(sender As Object, e As EventArgs) Handles Opt_BioRhythms.Click
        OpeningScreenDefaultSetting()
        Opt_BioRhythms.BackColor = Color.Red
        Lbl_NickName.Visible = True
        Lbl_NickName.Text = "Present date"
        Txt_NickName.Visible = True
        Txt_NickName.Text = Mid(DateString, 4, 2) & "." & Strings.Left(DateString, 2) & "." & Strings.Right(DateString, 4)
        Txt_NickName.TextAlign = HorizontalAlignment.Left
    End Sub

    ' VB6: Opt_Graphology_Click
    Private Sub Opt_Graphology_Click(sender As Object, e As EventArgs) Handles Opt_Graphology.Click
        OpeningScreenDefaultSetting()
        Opt_Graphology.BackColor = Color.Red
        Lbl_DtOfBirth.Visible = False
        Txt_Dt.Visible = False
    End Sub

    ' VB6: Opt_Future_Click
    Private Sub Opt_Future_Click(sender As Object, e As EventArgs) Handles Opt_Future.Click
        OpeningScreenDefaultSetting()
        Opt_Future.BackColor = Color.Red
    End Sub

    ' VB6: Opt_Spare1_Click
    Private Sub Opt_Spare1_Click(sender As Object, e As EventArgs) Handles Opt_Spare1.Click
        OpeningScreenDefaultSetting()
    End Sub

    ' VB6: Opt_Search_Click
    Private Sub Opt_Search_Click(sender As Object, e As EventArgs) Handles Opt_Search.Click
        OpeningScreenDefaultSetting()
        Opt_Search.BackColor = Color.Red
        sChoice = "RECORD"
        Dim f = Application.OpenForms.OfType(Of Record)().FirstOrDefault()
        If f Is Nothing Then f = New Record()
        If f.MdiParent Is Nothing Then f.MdiParent = Me.MdiParent
        f.Show()
    End Sub

    ' VB6: Cmd_Refill_Click
    Private Sub Cmd_Refill_Click(sender As Object, e As EventArgs) Handles Cmd_Refill.Click
        Dim Txt_Name1 As String = ""
        Dim Txt_FatherName1 As String = ""
        Dim Opt_MaleValue As Boolean
        Dim Txt_Dt1 As String = ""
        Dim Txt_Time_Hr1 As String = ""
        Dim Opt_AMValue As Boolean
        Dim sBirth_Place1 As String = ""
        Dim Opt_DetailedValue As Boolean
        Dim Opt_KundaliValue As Boolean
        Dim Txt_Reference1 As String = ""
        Dim Txt_Remarks1 As String = ""
        Dim xsNativeName As String = ""
        Dim xsDtBirth As String = ""
        Dim xsBirthTime As String = ""
        Dim xsBirthPlace As String = ""

        FileOpen(1, ".\Refill_Horo.Txt", OpenMode.Input)
        Input(1, Txt_Name1)
        Input(1, Opt_MaleValue)
        Input(1, Txt_FatherName1)
        Input(1, Txt_Dt1)
        Input(1, Txt_Time_Hr1)
        Input(1, Opt_AMValue)
        Input(1, sBirth_Place1)
        Input(1, Opt_DetailedValue)
        Input(1, Opt_KundaliValue)
        Input(1, Txt_Reference1)
        FileClose(1)

        Txt_Name.Text = Txt_Name1
        Opt_Male.Checked = Opt_MaleValue
        If Opt_Male.Checked = False Then Opt_Female.Checked = True
        Txt_FatherName.Text = Txt_FatherName1
        Txt_Dt.Text = Txt_Dt1
        Txt_Time_Hr.Text = Txt_Time_Hr1
        Opt_AM.Checked = Opt_AMValue
        If Opt_AM.Checked = False Then Opt_PM.Checked = True
        Cmb_Place.Text = Place_LaustFocus(sBirth_Place1)
        Txt_Reference.Text = Txt_Reference1
        Txt_Remarks.Text = Txt_Remarks1
        Opt_Detailed.Checked = Opt_DetailedValue
        Opt_Kundli.Checked = Opt_KundaliValue

        FileOpen(1, ".\Refill_Match.Txt", OpenMode.Input)
        Input(1, sNativeName_F)
        Input(1, sBirthDt_F)
        Input(1, dtBirth_F)
        Input(1, sBirthTime_F)
        Input(1, sBirthTime24Hr)
        Input(1, sBirthPlace_F)
        Input(1, xsNativeName)
        Input(1, xsDtBirth)
        Input(1, xsBirthTime)
        Input(1, xsBirthPlace)
        FileClose(1)
        Txt_Name_F.Text = sNativeName_F
        Txt_Dt_F.Text = sBirthDt_F
        Txt_Time_Hr_F.Text = Strings.Left(sBirthTime_F, 5)
        sAMPM = Strings.Right(sBirthTime_F, 2)
        If sAMPM = "AM" Then Opt_AM_F.Checked = True Else Opt_PM_F.Checked = True
        cmb_Place_F.Text = Place_LaustFocus(sBirthPlace_F)
    End Sub

    ' VB6: cmbMalesRec_Click
    Private Sub cmbMalesRec_Click(sender As Object, e As EventArgs) Handles cmbMalesRec.SelectedIndexChanged
        Txt = cmbMalesRec.Text
        String_Builder(Txt, ",")
        Txt_Name.Text = sData(1)
        Txt_Dt.Text = sData(2)
        sAMPM = Strings.Right(sData(3), 2)
        Txt_Time_Hr.Text = Strings.Left(sData(3), 5)
        If sAMPM = "AM" Then Opt_AM.Checked = True Else Opt_AM.Checked = False
        If Opt_AM.Checked = False Then Opt_PM.Checked = True Else Opt_PM.Checked = False
        Cmb_Place.Text = Place_LaustFocus(sData(4))
        Txt_Name.Focus()
    End Sub

    ' VB6: cmbFemalesRec_Click
    Private Sub cmbFemalesRec_Click(sender As Object, e As EventArgs) Handles cmbFemalesRec.SelectedIndexChanged
        Txt = cmbFemalesRec.Text
        String_Builder(Txt, ",")
        Txt_Name_F.Text = sData(1)
        Txt_Dt_F.Text = sData(2)
        sAMPM = Strings.Right(sData(3), 2)
        Txt_Time_Hr_F.Text = Strings.Left(sData(3), 5)
        If sAMPM = "AM" Then Opt_AM_F.Checked = True Else Opt_AM_F.Checked = False
        If Opt_AM_F.Checked = False Then Opt_PM_F.Checked = True Else Opt_PM_F.Checked = False
        cmb_Place_F.Text = Place_LaustFocus(sData(4))
        Txt_Name_F.Focus()
    End Sub

    ' VB6: cmd_Edit_MatchMales_Click
    Private Sub cmd_Edit_MatchMales_Click(sender As Object, e As EventArgs) Handles cmd_Edit_MatchMales.Click
        Process.Start(New ProcessStartInfo("notepad.exe", "MatchRecMale.Txt") With {.WorkingDirectory = Environment.CurrentDirectory, .WindowStyle = ProcessWindowStyle.Maximized})
    End Sub

    ' VB6: cmd_Edit_MatchFemales_Click
    Private Sub cmd_Edit_MatchFemales_Click(sender As Object, e As EventArgs) Handles cmd_Edit_MatchFemales.Click
        Process.Start(New ProcessStartInfo("notepad.exe", "MatchRecFemale.Txt") With {.WorkingDirectory = Environment.CurrentDirectory, .WindowStyle = ProcessWindowStyle.Maximized})
    End Sub

    ' VB6: Cmd_Cancel_Click. End stops the process. It does not go through Form_QueryUnload.
    Private Sub Cmd_Cancel_Click(sender As Object, e As EventArgs) Handles Cmd_Cancel.Click
        End
    End Sub

    ' VB6: Time_Handler. Strings.Left(sTm, 2) + 12 is numeric addition in VB6. Val() keeps that.
    Private Function Time_Handler(ByVal sTm As String, ByVal sAMPM As String) As String
        If sTm = "00.00" Then
            sTm = "12.00"
            sAMPM = "AM"
        End If
        If CDbl(sTm) > 12.59 Then sAMPM = "PM"
        If sAMPM = "AM" Then
            Opt_AM.Checked = True
            If sTm = "00.00" Then sTm = "12.00"
            If sTm = "12.00" Then
                dTime = 0
                sTime = sTm & " AM"
                sBirthTime24Hr = "00.00"
            ElseIf InStr(sTm, "12.") > 0 Then
                sX = Mid(sTm, InStr(sTm, "."))
                sTime = "12" & Mid(sX, InStr(sX, ".")) & " AM"
                sBirthTime24Hr = "0" & sX
                dTime = FNDG(CDbl(sX))
            Else
                sTime = sTm & " AM"
                sBirthTime24Hr = sTm
                dTime = FNDG(CDbl(sTm))
            End If
        ElseIf sAMPM = "PM" Then
            Opt_PM.Checked = True
            If Strings.Left(sTm, 3) = "12." Then
                sTime = sTm & " PM"
                sBirthTime24Hr = sTm
                dTime = FNDG(CDbl(sTm))
            Else
                If CDbl(sTm) < 13 Then
                    sX = CStr(Val(Strings.Left(sTm, 2)) + 12) & Strings.Right(sTm, 3)
                    sTime = sTm & " PM"
                    dTime = FNDG(CDbl(sX))
                    sBirthTime24Hr = CStr(Val(Strings.Left(sTm, 2)) + 12) & Strings.Right(sTm, 3)
                Else
                    sTime = Strings.Right("00" & CStr(Val(Strings.Left(sTm, 2)) - 12) & Strings.Right(sTm, 3), 5) & " PM"
                    sBirthTime24Hr = sTm
                    dTime = FNDG(CDbl(sBirthTime24Hr))
                End If
            End If
        End If
        Time_Handler = sTime & "," & sBirthTime24Hr & "," & CStr(dTime)
    End Function

    ' VB6: Data_Female_4Match_Making
    Private Sub Data_Female_4Match_Making()
        sNativeName_F = Trim(UCase(Txt_Name_F.Text))
        sBirthDt_F = Txt_Dt_F.Text
        Chk_Validity_Dt(sBirthDt_F)
        If sFault <> "" Then
            Txt_Dt_F.Focus()
            sFault = ""
            ApplyChoiceCaption()
            Exit Sub
        End If
        dtBirth_F = DateSerial(CInt(Strings.Right(sBirthDt_F, 4)), CInt(Mid(sBirthDt_F, 4, 2)), CInt(Strings.Left(sBirthDt_F, 2)))
        If Opt_AM_F.Checked = True Then
            sAMPM = "AM"
        ElseIf Opt_PM_F.Checked = True Then
            sAMPM = "PM"
        End If
        sX = Time_Handler(Txt_Time_Hr_F.Text, sAMPM)
        String_Builder(sX, ",")
        sBirthTime_F = sData(1)
        sBirthTime24Hr = sData(2)
        dBirthTime_F = CDbl(sData(3))
        sTxt = cmb_Place_F.Text
        If sTxt = "" Or InStr(sTxt, ",") = 0 Then
            MsgBox("Please Select Place of Birth from drop down list")
            ApplyChoiceCaption()
            Exit Sub
        End If
        sBirthPlace_F = Strings.Left(sTxt, InStr(sTxt, ",") - 1)
        FileClose(1)
        FileOpen(1, ".\Refill_Match.Txt", OpenMode.Output)
        WriteLine(1, sNativeName_F, sBirthDt_F, dtBirth_F, sBirthTime_F, sBirthTime24Hr, sBirthPlace_F)
        WriteLine(1, sNativeName, sBirthDt, sBirthTime, sBirthPlace)
        FileClose(1)
    End Sub

    ' VB6: Form_Click
    Private Sub aData_Entry_Click(sender As Object, e As EventArgs) Handles Me.Click
        Cmb_Hr.Text = "Hr"
        Cmb_Min.Text = "Min"
        sFontName = ""
        Opt_Font_H.Checked = False
        Opt_Font_P.Checked = False
        Opt_Font_E.Checked = False
    End Sub

    ' VB6: cbMuhuratNoRsi_Click
    Private Sub cbMuhuratNoRsi_Click(sender As Object, e As EventArgs) Handles cbMuhuratNoRsi.Click
        cbMuhuratRsiwise.Checked = False
    End Sub

    ' VB6: cbMuhuratRsiwise_Click
    Private Sub cbMuhuratRsiwise_Click(sender As Object, e As EventArgs) Handles cbMuhuratRsiwise.Click
        cbMuhuratNoRsi.Checked = False
    End Sub

    ' VB6: Form_QueryUnload. Cancel = True blocks Unload. Exit is Cmd_Cancel -> End.
    Private Sub aData_Entry_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        If e.CloseReason = CloseReason.FormOwnerClosing OrElse e.CloseReason = CloseReason.ApplicationExitCall OrElse e.CloseReason = CloseReason.WindowsShutDown Then Return
        e.Cancel = True
    End Sub

    ''' <summary>Runs the existing OK click after the shell has filled the controls.</summary>
    Friend Sub RunFromShell()
        Cmd_OK_Click(Me, EventArgs.Empty)
    End Sub

    ' VB6: OpeningScreenDefaultSetting
    Private Sub OpeningScreenDefaultSetting()
        Lbl_Choice.Visible = True
        Lbl_Name.Text = "Name"
        Chk_Prashan_Kundli.Text = "Include Prashan Kundli"
        Chk_Prashan_Kundli.Visible = False
        Chk_Prashan_Kundli.Checked = False
        Dim face = SystemColors.Control
        Opt_Detailed.BackColor = face
        Opt_Medium.BackColor = face
        Opt_Kundli.BackColor = face
        Opt_Varsh.BackColor = face
        Opt_Match.BackColor = face
        Opt_Gochar.BackColor = face
        Opt_Prashan_Kundli.BackColor = face
        Opt_Panchang.BackColor = face
        Opt_Library.BackColor = face
        Opt_Muhurat.BackColor = face
        Opt_Numerology.BackColor = face
        Opt_Palmistry.BackColor = face
        Opt_Research.BackColor = face
        Opt_IshtKal2IST.BackColor = face
        Opt_LalKitab.BackColor = face
        Opt_BioRhythms.BackColor = face
        Opt_Graphology.BackColor = face
        Opt_Future.BackColor = face
        Opt_Spare1.BackColor = face
        Opt_Search.BackColor = face
        Lbl_NickName.Visible = False
        Txt_NickName.Visible = False
        Fra_LalKitab.Visible = False
        Opt_LalKitabJanam.Visible = False
        Opt_LalKitabVarsh.Visible = False
        Lbl_Name.Visible = True
        Txt_Name.Visible = True
        Fra_Sex.Visible = False
        Opt_Male.Visible = False
        Opt_Female.Visible = False
        Lbl_FatherName.Visible = False
        Txt_FatherName.Visible = False
        Lbl_DtOfBirth.Visible = True
        Txt_Dt.Visible = True
        Lbl_Time.Visible = False
        Fra_Time.Visible = False
        Txt_Time_Hr.Visible = False
        Opt_AM.Visible = False
        Opt_PM.Visible = False
        Cmb_Hr.Visible = False
        Cmb_Min.Visible = False
        Lbl_Place.Visible = False
        Cmb_Place.Visible = False
        lbl_SN.Visible = False
        Txt_SN.Visible = False
        Lbl_Reference.Visible = False
        Txt_Reference.Visible = False
        Lbl_Remarks.Visible = False
        Txt_Remarks.Visible = False
        lst_Sepecific_Sphere_of_Life.Visible = False
        lst_Major_Spheres_of_Life.Visible = False
        lst_Sepecific_Sphere_of_Life.Items.Clear()
        Fra_SaveBirth.Visible = False
        Opt_SaveY.Visible = False
        Opt_SaveN.Visible = False
        Opt_SaveY.Checked = False
        cbTemp_Rec.Visible = False
        Cmd_Refill.Visible = True
        Cmd_AddPlace.Visible = False
        cmdUpdt_withoutKundli.Visible = False
        cbMuhuratNoRsi.Visible = False
        cbMuhuratRsiwise.Visible = False
        lblFemaleBirthData.Visible = False
        Txt_Name_F.Visible = False
        Txt_Dt_F.Visible = False
        Txt_Time_Hr_F.Visible = False
        cmb_Place_F.Visible = False
        cmbMalesRec.Visible = False
        cmbFemalesRec.Visible = False
        chk_SaveRecMale.Visible = False
        chk_SaveRecFemale.Visible = False
        fraAMPM_F.Visible = False
        cmd_Edit_MatchMales.Visible = False
        cmd_Edit_MatchFemales.Visible = False
        ApplyChoiceCaption()
    End Sub

    ' VB6: Cmd_Refresh_Click
    Private Sub Cmd_Refresh_Click(sender As Object, e As EventArgs) Handles Cmd_Refresh.Click
        Txt_Name.Text = "Native"
        Txt_NickName.Text = ""
        Chk_Prashan_Kundli.Checked = False
        Opt_AM.Checked = True
        Opt_Male.Checked = True
        Opt_Female.Checked = False
        Txt_FatherName.Text = ""
        Txt_Dt.Text = "08.02.1981"
        Txt_Time_Hr.Text = "07.47"
        Cmb_Place.Text = "PATIALA,INDIA,30.19,76.24,5.30,N"
        Cmb_Hr.Visible = True
        Cmb_Min.Visible = True
        Txt_Remarks.Text = ""
        Opt_SaveY.Checked = False
        Txt_Reference.Text = ""
        Opt_Kundli.Checked = True
        lblFemaleBirthData.Visible = False
        Txt_Name_F.Visible = False
        Txt_Dt_F.Visible = False
        Txt_Time_Hr_F.Visible = False
        cmb_Place_F.Visible = False
        cmbMalesRec.Visible = False
        cmbFemalesRec.Visible = False
        chk_SaveRecMale.Visible = False
        chk_SaveRecFemale.Visible = False
        fraAMPM_F.Visible = False
        cmd_Edit_MatchMales.Visible = False
        cmd_Edit_MatchFemales.Visible = False
        cmdUpdt_withoutKundli.Visible = False
        chkUpdt_Whole_Rec.Visible = False
        Txt_SN.Text = ""
        Txt_Name_F.Text = "Girl"
        Txt_Dt_F.Text = "23.06.1981"
        Txt_Time_Hr_F.Text = "09.15"
        cmb_Place_F.Text = "PATIALA,INDIA,30.19,76.24,5.30,N"
        cmbMalesRec.Text = "Birth Record of Boys"
        cmbFemalesRec.Text = "Birth Record of Girls"
    End Sub

    Private kundliDefaultApplied As Boolean

    ' VB6: Form_Activate. The Kundli reset runs once. Later activates must not undo the sidebar choice.
    Private Sub aData_Entry_Activated(sender As Object, e As EventArgs) Handles Me.Activated
        ibkNewPage = 0
        FileClose()
        If kundliDefaultApplied Then Return
        kundliDefaultApplied = True
        Opt_Kundli.Checked = True
        Lbl_NickName.Visible = False
        Txt_NickName.Visible = False
        ApplyChoiceCaption()
        Me.BackColor = Theme.Bg
        Cmb_Hr.Text = "Hr"
        Cmb_Min.Text = "Min"
        Lbl_Name.Text = "Name"
        Chk_Prashan_Kundli.Text = "Include Prashan Kundli"
        lblFemaleBirthData.Visible = False
        Txt_Name_F.Visible = False
        Txt_Dt_F.Visible = False
        Txt_Time_Hr_F.Visible = False
        cmb_Place_F.Visible = False
        cmbMalesRec.Visible = False
        cmbFemalesRec.Visible = False
        chk_SaveRecMale.Visible = False
        chk_SaveRecFemale.Visible = False
        fraAMPM_F.Visible = False
        cmd_Edit_MatchMales.Visible = False
        cmd_Edit_MatchFemales.Visible = False
        cbMuhuratNoRsi.Visible = False
        cbMuhuratRsiwise.Visible = False
    End Sub

    ' VB6: lst_Major_Spheres_of_Life_Click
    Private Sub lst_Major_Spheres_of_Life_Click(sender As Object, e As EventArgs) Handles lst_Major_Spheres_of_Life.SelectedIndexChanged
        Dim sTxt2Find As String = lst_Major_Spheres_of_Life.Text
        lst_Sepecific_Sphere_of_Life.Items.Clear()
        lst_Sepecific_Sphere_of_Life.Text = "DISPLAY KUNDALIES:-"
        If sTxt2Find = "NOTHING" Then Exit Sub
        Dim table = modDB.ExecuteQuery("SELECT LifeSpheres FROM Record_F_Natives WHERE LifeSpheres IS NOT NULL")
        For Each row As DataRow In table.Rows
            sRemarks = Cell(row, "LifeSpheres") & ","
            If InStr(sRemarks, sTxt2Find) > 0 Then
                String_Builder(sRemarks, ",")
                SortArray(sData)
                For iX = 2 To UBound(sData)
                    If sData(iX) = "" Then Exit For
                    lst_Sepecific_Sphere_of_Life.Items.Add(sData(iX))
                Next
                Exit For
            End If
        Next
    End Sub

    ' VB6: Refill_Match_BothCombos
    Private Sub Refill_Match_BothCombos()
        ReadMatchFile("MatchRecMale.Txt", True)
        ReadMatchFile("MatchRecFemale.Txt", False)
    End Sub

    Private Sub ReadMatchFile(fileName As String, male As Boolean)
        Dim path = ResolveMatchFile(fileName)
        If path = "" Then Exit Sub
        Try
            FileOpen(1, path, OpenMode.Input)
            Do While Not EOF(1)
                If male Then
                    Input(1, sNativeName_M)
                    Input(1, sBirthDt_M)
                    Input(1, sBirthTime_M)
                    Input(1, sBirthPlace_M)
                    cmbMalesRec.Items.Add(sNativeName_M & "," & sBirthDt_M & "," & sBirthTime_M & "," & sBirthPlace_M)
                Else
                    Input(1, sNativeName_F)
                    Input(1, sBirthDt_F)
                    Input(1, sBirthTime_F)
                    Input(1, sBirthPlace_F)
                    cmbFemalesRec.Items.Add(sNativeName_F & "," & sBirthDt_F & "," & sBirthTime_F & "," & sBirthPlace_F)
                End If
            Loop
        Catch
        Finally
            Try
                FileClose(1)
            Catch
            End Try
        End Try
    End Sub

    Private Function ResolveMatchFile(fileName As String) As String
        Dim here = IO.Path.Combine(Environment.CurrentDirectory, fileName)
        If IO.File.Exists(here) AndAlso New IO.FileInfo(here).Length > 0 Then Return here
        Dim legacy = IO.Path.Combine("d:\NirmlaV2", fileName)
        If Not IO.File.Exists(legacy) AndAlso fileName = "MatchRecMale.Txt" Then
            legacy = "d:\NirmlaV2\MatchRecMale.TXT"
        End If
        If IO.File.Exists(legacy) AndAlso New IO.FileInfo(legacy).Length > 0 Then
            IO.File.Copy(legacy, here, True)
            Return here
        End If
        Dim beside = IO.Path.Combine(Application.StartupPath, fileName)
        If IO.File.Exists(beside) AndAlso New IO.FileInfo(beside).Length > 0 Then Return beside
        If IO.File.Exists(here) Then Return here
        Return ""
    End Function

    ' VB6: Temp. Not called. Updates every row's SN, once per loop, with no WHERE.
    Private Sub Temp()
        For iX = 1 To 1369
            modDB.ExecuteNonQuery("UPDATE Record_F_Natives SET [SN] = @SN", New SqlParameter("@SN", iX))
        Next
        MsgBox("Record updated")
    End Sub

    ' VB6: Form_Load
    Private Sub aData_Entry_Load(sender As Object, e As EventArgs) Handles Me.Load
        modTheme.ApplyTheme(Me)
        sCompanyName = "NIRMALA ASTROLOGY, 58-A/3, SIDHU COLONY, BHADSON RD, PTA,Ph:2361787, 9855110123"
        Dim iTbIndex As Integer = 0
        For Z = 0 To 59
            If Z <= 23 Then Cmb_Hr.Items.Add(Z)
            Cmb_Min.Items.Add(Z)
        Next
        Txt_Dt_F.Text = "19.02.1985"
        Txt_Time_Hr_F.Text = "15.45"
        sFilePath = Application.StartupPath
        Opt_Kundli.Checked = True
        Cmb_Hr.Visible = True
        Cmb_Min.Visible = True
        Opt_Male.Checked = True
        Txt_SN.Enabled = False
        Txt_Name.Text = "Native"
        Txt_Dt.Text = "08.02.1981"
        Txt_Time_Hr.Text = "07.47"
        Opt_AM.Checked = True
        cmb_Place_F.Text = "ROPAR,INDIA,30.57,76.32,5.3,N"
        lblFemaleBirthData.Visible = False
        Txt_Name_F.Visible = False
        Txt_Dt_F.Visible = False
        Txt_Time_Hr_F.Visible = False
        cmb_Place_F.Visible = False
        cmbMalesRec.Visible = False
        cmbFemalesRec.Visible = False
        chk_SaveRecMale.Visible = False
        chk_SaveRecFemale.Visible = False
        fraAMPM_F.Visible = False
        cmd_Edit_MatchMales.Visible = False
        cmd_Edit_MatchFemales.Visible = False
        cbMuhuratNoRsi.Visible = False
        cbMuhuratRsiwise.Visible = False
        cmdUpdt_withoutKundli.Visible = False
        chkUpdt_Whole_Rec.Visible = False

        iTbIndex = 1
        Chk_Prashan_Kundli.TabIndex = iTbIndex
        iTbIndex += 1 : Txt_Name.TabIndex = iTbIndex
        iTbIndex += 1 : Opt_Male.TabIndex = iTbIndex
        iTbIndex += 1 : Opt_Female.TabIndex = iTbIndex
        iTbIndex += 1 : Txt_FatherName.TabIndex = iTbIndex
        iTbIndex += 1 : Txt_Dt.TabIndex = iTbIndex
        iTbIndex += 1 : Txt_Time_Hr.TabIndex = iTbIndex
        iTbIndex += 1 : Opt_AM.TabIndex = iTbIndex
        iTbIndex += 1 : Opt_PM.TabIndex = iTbIndex
        iTbIndex += 1 : Cmb_Place.TabIndex = iTbIndex
        iTbIndex += 1 : Cmd_AddPlace.TabIndex = iTbIndex
        Txt_SN.TabStop = False
        iTbIndex += 1 : Opt_Font_H.TabIndex = iTbIndex
        iTbIndex += 1 : Opt_Font_P.TabIndex = iTbIndex
        iTbIndex += 1 : Opt_Font_E.TabIndex = iTbIndex
        iTbIndex += 1 : cbTemp_Rec.TabIndex = iTbIndex
        iTbIndex += 1 : Opt_SaveY.TabIndex = iTbIndex
        iTbIndex += 1 : Opt_SaveN.TabIndex = iTbIndex
        iTbIndex += 1 : Cmd_Refill.TabIndex = iTbIndex
        iTbIndex += 1 : Cmd_Refresh.TabIndex = iTbIndex
        iTbIndex += 1 : Txt_Reference.TabIndex = iTbIndex
        iTbIndex += 1 : Txt_Remarks.TabIndex = iTbIndex
        iTbIndex += 1 : Chk_DataFile.TabIndex = iTbIndex
        iTbIndex += 1 : Cmd_OK.TabIndex = iTbIndex
        iTbIndex += 1 : Cmd_Cancel.TabIndex = iTbIndex
        iTbIndex += 1 : Txt_Name_F.TabIndex = iTbIndex
        iTbIndex += 1 : Txt_Dt_F.TabIndex = iTbIndex
        iTbIndex += 1 : Txt_Time_Hr_F.TabIndex = iTbIndex
        iTbIndex += 1 : Opt_AM_F.TabIndex = iTbIndex
        iTbIndex += 1 : Opt_PM_F.TabIndex = iTbIndex
        iTbIndex += 1 : cmb_Place_F.TabIndex = iTbIndex
        iTbIndex += 1 : cmbMalesRec.TabIndex = iTbIndex
        iTbIndex += 1 : cmd_Edit_MatchMales.TabIndex = iTbIndex
        iTbIndex += 1 : chk_SaveRecMale.TabIndex = iTbIndex
        iTbIndex += 1 : cmbFemalesRec.TabIndex = iTbIndex
        iTbIndex += 1 : cmd_Edit_MatchFemales.TabIndex = iTbIndex
        iTbIndex += 1 : chk_SaveRecFemale.TabIndex = iTbIndex
        iTbIndex += 1 : Chk_DataFile.TabIndex = iTbIndex
        iTbIndex += 1 : chkPrintCompanyNameOrNot.TabIndex = iTbIndex
        iTbIndex += 1 : chkPrintCompanyNameOrNot.TabIndex = iTbIndex
        iTbIndex += 1 : cbMuhuratRsiwise.TabIndex = iTbIndex
        iTbIndex += 1 : cbMuhuratNoRsi.TabIndex = iTbIndex
        iTbIndex += 1 : Opt_Detailed.TabIndex = iTbIndex
        iTbIndex += 1 : Opt_Medium.TabIndex = iTbIndex
        iTbIndex += 1 : Opt_Kundli.TabIndex = iTbIndex
        iTbIndex += 1 : Opt_Varsh.TabIndex = iTbIndex
        iTbIndex += 1 : Opt_Match.TabIndex = iTbIndex
        iTbIndex += 1 : Opt_Gochar.TabIndex = iTbIndex
        iTbIndex += 1 : Opt_Prashan_Kundli.TabIndex = iTbIndex
        iTbIndex += 1 : Opt_Panchang.TabIndex = iTbIndex
        iTbIndex += 1 : Opt_Muhurat.TabIndex = iTbIndex
        iTbIndex += 1 : Opt_Numerology.TabIndex = iTbIndex
        iTbIndex += 1 : Opt_Palmistry.TabIndex = iTbIndex
        iTbIndex += 1 : Opt_Research.TabIndex = iTbIndex
        iTbIndex += 1 : Opt_IshtKal2IST.TabIndex = iTbIndex
        iTbIndex += 1 : Opt_LalKitab.TabIndex = iTbIndex
        iTbIndex += 1 : Opt_BioRhythms.TabIndex = iTbIndex
        iTbIndex += 1 : Opt_Graphology.TabIndex = iTbIndex
        iTbIndex += 1 : Opt_Search.TabIndex = iTbIndex

        iSz1 = 1800 : iSz2 = 3400 : iSz3 = 100 : iSz4 = 200
        Fra_Choice.Left = Tw(1325)
        Fra_Choice.Width = Tw(9950)
        Fra_Choice.Top = Tw(75)
        Fra_Choice.Height = Tw(1150)
        Txt_NickName.Left = Tw(iSz1)
        Txt_NickName.Width = Tw(1600)
        Txt_NickName.Height = Tw(300)
        Txt_NickName.Top = Tw(2100)
        Txt_Name.Left = Tw(iSz1)
        Txt_Name.Width = Tw(iSz2)
        iSz3 = iSz3 + iSz4 + 2200
        Txt_Name.Top = Tw(iSz3)
        Txt_Name.Height = Tw(iSz4)
        Fra_Sex.Left = Tw(iSz1)
        Fra_Sex.Width = Tw(iSz2 - 1800)
        iSz3 = iSz3 + iSz4 + 210
        Fra_Sex.Top = Tw(iSz3)
        iSz = iSz4 + 200
        Fra_Sex.Height = Tw(iSz)
        Txt_FatherName.Left = Tw(iSz1)
        Txt_FatherName.Width = Tw(iSz2)
        iSz3 = iSz3 + iSz
        Txt_FatherName.Top = Tw(iSz3)
        Txt_FatherName.Height = Tw(iSz4)
        Txt_Dt.Left = Tw(iSz1)
        Txt_Dt.Width = Tw(1600)
        iSz3 = iSz3 + iSz4 + 250
        Txt_Dt.Top = Tw(iSz3)
        Txt_Dt.Height = Tw(iSz4)
        Txt_Time_Hr.Left = Tw(iSz1)
        Txt_Time_Hr.Width = Tw(900)
        iSz3 = iSz3 + iSz4 + 250
        Txt_Time_Hr.Top = Tw(iSz3)
        Txt_Time_Hr.Height = Tw(iSz4)
        Fra_Time.Left = Tw(910 + iSz1)
        Fra_Time.Width = Tw(iSz2 - 900)
        iSz3 = iSz3 - 75
        Fra_Time.Top = Tw(iSz3)
        iSz = iSz4 + 300
        Fra_Time.Height = Tw(iSz)
        Txt_Reference.Left = Tw(iSz1)
        Txt_Reference.Width = Tw(12247)
        iSz3 = iSz3 + iSz4 + 2390
        Txt_Reference.Top = Tw(iSz3)
        Txt_Reference.Height = Tw(iSz4)
        Txt_Remarks.Left = Tw(250)
        Txt_Remarks.Width = Tw(12247 + 1500)
        iSz3 = iSz3 + iSz - 185
        Txt_Remarks.Top = Tw(iSz3)
        Txt_Remarks.Height = Tw(3000)
        Cmd_Cancel.Left = Tw(14160)
        Cmd_Cancel.Width = Tw(500)
        Cmd_Cancel.Top = Tw(7210)
        Cmd_Cancel.Height = Tw(375)
        Cmd_OK.Left = Tw(15000)
        Cmd_OK.Width = Tw(500)
        Cmd_OK.Top = Tw(7210)
        Cmd_OK.Height = Tw(375)
        cmdUpdt_withoutKundli.Left = Tw(13700)
        cmdUpdt_withoutKundli.Width = Tw(1800)
        cmdUpdt_withoutKundli.Top = Tw(6730)
        cmdUpdt_withoutKundli.Height = Tw(375)

        iSz1 = 250 : iSz2 = 1700 : iSz3 = 325 : iSz4 = 250
        Lbl_Choice.Left = Tw(iSz1)
        Lbl_Choice.Width = Tw(iSz2 / 2)
        Lbl_Choice.Top = Tw(iSz3)
        iSz = iSz4 + iSz4
        Lbl_Choice.Height = Tw(iSz)
        Lbl_Choice.Font = New Font(Lbl_Choice.Font, FontStyle.Bold)
        Lbl_NickName.Left = Tw(iSz1)
        Lbl_NickName.Width = Tw(iSz2)
        iSz3 = iSz3 + iSz + 1400
        Lbl_NickName.Top = Tw(iSz3 - 100)
        Lbl_NickName.Height = Tw(iSz4)
        Lbl_Name.Left = Tw(iSz1)
        Lbl_Name.Width = Tw(iSz2)
        iSz3 = iSz3 + iSz4 + 150
        Lbl_Name.Top = Tw(iSz3)
        Lbl_Name.Height = Tw(iSz4)
        Lbl_FatherName.Left = Tw(iSz1)
        Lbl_FatherName.Width = Tw(iSz2)
        iSz3 = iSz3 + iSz4 + 575
        Lbl_FatherName.Top = Tw(iSz3)
        Lbl_FatherName.Height = Tw(iSz4)
        Lbl_DtOfBirth.Left = Tw(iSz1)
        Lbl_DtOfBirth.Width = Tw(iSz2)
        iSz3 = iSz3 + iSz4 + 175
        Lbl_DtOfBirth.Top = Tw(iSz3 - 150)
        Lbl_DtOfBirth.Height = Tw(iSz4 + 150)
        Lbl_Time.Left = Tw(iSz1)
        Lbl_Time.Width = Tw(iSz2)
        iSz3 = iSz3 + iSz4 + 175
        Lbl_Time.Top = Tw(iSz3)
        Lbl_Time.Height = Tw(iSz4)
        Lbl_Place.Left = Tw(iSz1)
        Lbl_Place.Width = Tw(iSz2)
        iSz3 = iSz3 + iSz4 + 175
        Lbl_Place.Top = Tw(iSz3)
        Lbl_Place.Height = Tw(iSz4)
        Lbl_Reference.Left = Tw(iSz1)
        Lbl_Reference.Width = Tw(iSz2)
        iSz3 = iSz3 + iSz4 + 1790
        Lbl_Reference.Top = Tw(iSz3)
        Lbl_Reference.Height = Tw(iSz4)
        Lbl_Remarks.Left = Tw(iSz1)
        Lbl_Remarks.Width = Tw(iSz2)
        iSz3 = iSz3 + iSz4 + 65
        Lbl_Remarks.Top = Tw(iSz3)
        Lbl_Remarks.Height = Tw(iSz4)
        lst_Major_Spheres_of_Life.SetBounds(Tw(9730.28), Tw(1080.76), Tw(5173.021), Tw(5328.76))
        lst_Sepecific_Sphere_of_Life.SetBounds(Tw(7437.155), Tw(1200.849), Tw(2294.122), Tw(5328.76))

        iSz1 = 5725 : iSz2 = 1700 : iSz3 = 2400 : iSz4 = 500
        Fra_SaveBirth.SetBounds(Tw(5725), Tw(2400), Tw(1700), Tw(500))
        Cmd_Refill.Left = Tw(iSz1)
        Cmd_Refill.Width = Tw(iSz2)
        iSz3 = iSz3 + iSz4
        Cmd_Refill.Top = Tw(iSz3)
        Cmd_Refill.Height = Tw(iSz4)
        Cmd_Refresh.Left = Tw(iSz1)
        Cmd_Refresh.Width = Tw(iSz2)
        iSz3 = iSz3 + iSz4
        Cmd_Refresh.Top = Tw(iSz3)
        Cmd_Refresh.Height = Tw(iSz4)
        Cmd_AddPlace.SetBounds(Tw(1260), Tw(5100), Tw(600), Tw(850))

        lst_Sepecific_Sphere_of_Life.Text = "DISPLAY KUNDALIES:-"
        lst_Major_Spheres_of_Life.Visible = False
        ArrangeUi()
    End Sub

    Private Sub ArrangeUi()
        Dim stack = PageShell.Mount(Me, "Birth Details", "Accurate Data for Deeper Insights")
        Dim split = PageShell.Split(stack)
        Dim left = split.Controls("PageLeft")
        Dim right = split.Controls("PageRight")

        Dim person = PageShell.CardGrid("")
        Dim mainCaption As New Label() With {.Name = "MainCaption", .AutoSize = True, .ForeColor = Theme.Muted, .Font = Theme.Small}
        PageShell.Span(person, mainCaption)
        PageShell.Beside(person, New Label() With {.Text = "Kundli"}, Fra_LalKitab)
        Txt_NickName.Width = 180
        PageShell.Beside(person, Lbl_NickName, Txt_NickName)
        Txt_Name.Width = 340
        PageShell.Beside(person, Lbl_Name, Txt_Name)
        PageShell.Beside(person, New Label() With {.Text = "Gender"}, Fra_Sex)
        Txt_FatherName.Width = 340
        PageShell.Beside(person, Lbl_FatherName, Txt_FatherName)
        Txt_Dt.Width = 160
        Dim dateHint As New Label() With {.Text = "dd.mm.yyyy", .AutoSize = True, .ForeColor = Theme.Muted, .Font = Theme.Body}
        PageShell.Beside(person, Lbl_DtOfBirth, Txt_Dt, dateHint)
        AddHandler Txt_Dt.VisibleChanged, Sub() dateHint.Visible = Txt_Dt.Visible
        dateHint.Visible = Txt_Dt.Visible
        Txt_Time_Hr.Width = 88
        PageShell.Beside(person, Lbl_Time, Txt_Time_Hr, Fra_Time)
        Cmb_Place.Width = 400
        Cmb_Place.Height = 168
        PageShell.Beside(person, Lbl_Place, Cmb_Place, Cmd_AddPlace)
        PageShell.Span(person, Chk_Prashan_Kundli)
        Txt_Reference.Width = 340
        PageShell.Beside(person, Lbl_Reference, Txt_Reference)
        Txt_Remarks.Width = 340
        PageShell.Beside(person, Lbl_Remarks, Txt_Remarks)
        Txt_SN.Width = 120
        PageShell.Beside(person, lbl_SN, Txt_SN)
        PageShell.Beside(person, New Label() With {.Text = "Save birth data"}, Fra_SaveBirth)
        PageShell.Span(person, cbTemp_Rec)
        PageShell.Span(person, cmdUpdt_withoutKundli)
        PageShell.Span(person, chkUpdt_Whole_Rec)
        Dim tools As New FlowLayoutPanel() With {.AutoSize = True, .WrapContents = False, .BackColor = Theme.Surface}
        tools.Controls.Add(Cmd_Refill)
        tools.Controls.Add(Cmd_Refresh)
        PageShell.Span(person, tools)
        Track(tools)
        PageShell.AddCard(left, person)

        Dim options = PageShell.CardGrid("OPTIONS")
        PageShell.Span(options, Chk_DataFile)
        PageShell.Span(options, chkPrintCompanyNameOrNot)
        PageShell.AddCard(right, options)

        Dim lists = PageShell.CardGrid("LIFE SCRIPT TOPICS")
        lst_Major_Spheres_of_Life.Height = 220
        lst_Sepecific_Sphere_of_Life.Height = 120
        PageShell.Span(lists, lst_Major_Spheres_of_Life)
        PageShell.Span(lists, lst_Sepecific_Sphere_of_Life)
        PageShell.AddCard(right, lists)

        Dim girl = PageShell.CardGrid("")
        lblFemaleBirthData.Text = "FEMALE BIRTH DATA"
        lblFemaleBirthData.ForeColor = Theme.Muted
        lblFemaleBirthData.Font = Theme.Small
        PageShell.Span(girl, lblFemaleBirthData)
        Txt_Name_F.Width = 280
        PageShell.Beside(girl, New Label() With {.Text = "Name"}, Txt_Name_F)
        Txt_Dt_F.Width = 160
        PageShell.Beside(girl, New Label() With {.Text = "Date of birth"}, Txt_Dt_F)
        Txt_Time_Hr_F.Width = 88
        PageShell.Beside(girl, New Label() With {.Text = "Time"}, Txt_Time_Hr_F, fraAMPM_F)
        cmb_Place_F.Width = 280
        cmb_Place_F.Height = 150
        PageShell.Beside(girl, New Label() With {.Text = "Place"}, cmb_Place_F)
        Dim boys As New FlowLayoutPanel() With {.AutoSize = True, .WrapContents = False, .BackColor = Theme.Surface}
        boys.Controls.Add(cmbMalesRec)
        boys.Controls.Add(cmd_Edit_MatchMales)
        PageShell.Span(person, boys)
        Track(boys)
        Dim girls As New FlowLayoutPanel() With {.AutoSize = True, .WrapContents = False, .BackColor = Theme.Surface}
        girls.Controls.Add(cmbFemalesRec)
        girls.Controls.Add(cmd_Edit_MatchFemales)
        PageShell.Span(girl, girls)
        Track(girls)
        PageShell.Span(person, chk_SaveRecMale)
        PageShell.Span(girl, chk_SaveRecFemale)
        PageShell.Span(girl, cbMuhuratRsiwise)
        PageShell.Span(girl, cbMuhuratNoRsi)
        PageShell.AddCard(right, girl)

        Cmd_Refresh.Text = "Refresh"
        Cmd_Refill.Text = "Refill Previous Data"
        Cmd_Cancel.Text = "Exit"
        Cmd_AddPlace.Text = "Add / Edit Place"
        Chk_DataFile.Text = "Data File"
        chkPrintCompanyNameOrNot.Text = "Show Title etc."
        PageShell.PaintSecondary(Cmd_Refill)
        PageShell.PaintSecondary(Cmd_Refresh)
        PageShell.PaintSecondary(Cmd_AddPlace)
        PageShell.Buttons(Me, Cmd_OK, New Button() {Cmd_Cancel}, True)
        Me.CancelButton = Cmd_Cancel
        Fra_Choice.Location = New Point(-4000, -4000)
        Fra_Choice.Visible = True
        Cmb_Hr.Location = New Point(-4000, -4000)
        Cmb_Min.Location = New Point(-4000, -4000)
        Opt_Future.Visible = False
        Opt_Library.Visible = False
        Opt_Spare1.Visible = False
        Lbl_Choice.Visible = False
        LayInline(Fra_Time)
        LayInline(Fra_Sex)
        LayInline(fraAMPM_F)
        LayInline(Fra_SaveBirth)
        LayInline(Fra_LalKitab)
        PlaceLanguage()
        PageShell.StyleChoices(Me)
        ApplyChoiceCaption()
    End Sub

    Private Sub LayChoices(frame As GroupBox)
        Dim x = 10
        For Each c As Control In frame.Controls
            Dim w = Math.Max(72, TextRenderer.MeasureText(c.Text, c.Font).Width + 28)
            c.SetBounds(x, 22, w, 24)
            x += w + 8
        Next
        frame.Height = 58
    End Sub

    Private Sub Track(flow As FlowLayoutPanel)
        Dim sync =
            Sub()
                Dim any = False
                For Each item As Control In flow.Controls
                    Dim getState = GetType(Control).GetMethod("GetState", Reflection.BindingFlags.Instance Or Reflection.BindingFlags.NonPublic)
                    If CBool(getState.Invoke(item, New Object() {2})) Then any = True
                Next
                If flow.Visible <> any Then flow.Visible = any
            End Sub
        For Each item As Control In flow.Controls
            AddHandler item.VisibleChanged, Sub() sync()
        Next
        sync()
    End Sub

    Private Sub LayInline(frame As GroupBox)
        frame.Text = ""
        frame.BackColor = Theme.Surface
        Dim x = 4
        For Each c As Control In frame.Controls
            Dim w = Math.Max(64, TextRenderer.MeasureText(c.Text, c.Font).Width + 28)
            c.SetBounds(x, 4, w, 26)
            x += w
        Next
        frame.Width = Math.Max(120, x + 6)
        frame.Height = 34
    End Sub

    Private Sub PaintLanguage(radio As RadioButton)
        If radio.Checked Then
            radio.BackColor = Color.White
            radio.ForeColor = Theme.Text
        Else
            radio.BackColor = Theme.SideHover
            radio.ForeColor = Theme.Muted
        End If
    End Sub

    Private Sub PlaceLanguage()
        Dim found = Me.Controls.Find("PageHeader", True)
        If found.Length = 0 Then Return
        Dim header = found(0)
        Fra_Pred_Language.Parent = header
        Fra_Pred_Language.Text = ""
        Fra_Pred_Language.BackColor = Theme.SideHover
        Dim x = 4
        For Each c As Control In Fra_Pred_Language.Controls
            Dim radio = TryCast(c, RadioButton)
            If radio IsNot Nothing Then
                radio.Appearance = Appearance.Button
                radio.FlatStyle = FlatStyle.Flat
                radio.FlatAppearance.BorderSize = 0
                radio.TextAlign = ContentAlignment.MiddleCenter
                AddHandler radio.CheckedChanged, Sub() PaintLanguage(radio)
                PaintLanguage(radio)
            End If
            Dim w = Math.Max(52, TextRenderer.MeasureText(c.Text, c.Font).Width + 22)
            c.SetBounds(x, 4, w, 26)
            x += w
        Next
        Fra_Pred_Language.Size = New Size(x + 8, 36)
        Fra_Pred_Language.Location = New Point(Math.Max(280, header.Width - Fra_Pred_Language.Width - 24), 22)
        Fra_Pred_Language.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        Fra_Pred_Language.BringToFront()
    End Sub

    Private Sub ApplyChoiceCaption()
        Dim pageTitle = "Kundli – Data Entry"
        If Opt_Match.Checked Then
            Cmd_OK.Text = "Generate"
            pageTitle = "Match Making"
        ElseIf Opt_Detailed.Checked Then
            Cmd_OK.Text = "Generate"
            pageTitle = "Detailed Horoscope – Data Entry"
        ElseIf Opt_Medium.Checked Then
            Cmd_OK.Text = "Generate"
            pageTitle = "Medium Horoscope – Data Entry"
        ElseIf Opt_Varsh.Checked Then
            Cmd_OK.Text = "Generate"
            pageTitle = "Varsh Phal – Annual Chart"
        ElseIf Opt_Prashan_Kundli.Checked Then
            Cmd_OK.Text = "Generate"
            pageTitle = "Prashan Kundli – Horary Chart"
        ElseIf Opt_Numerology.Checked Then
            Cmd_OK.Text = "Generate"
            pageTitle = "Numerology"
        ElseIf Opt_Palmistry.Checked Then
            Cmd_OK.Text = "Generate"
            pageTitle = "Palmistry"
        ElseIf Opt_LalKitab.Checked Then
            Cmd_OK.Text = "Generate"
            pageTitle = "Lal Kitab"
        ElseIf Opt_BioRhythms.Checked Then
            Cmd_OK.Text = "Generate"
            pageTitle = "Bio-Rhythms"
        ElseIf Opt_Graphology.Checked Then
            Cmd_OK.Text = "Generate"
            pageTitle = "Graphology"
        ElseIf Opt_Muhurat.Checked Then
            Cmd_OK.Text = "Get Muhurat"
            pageTitle = "Muhurat & Kaal Shudhi"
        ElseIf Opt_Search.Checked Then
            Cmd_OK.Text = "Search"
            pageTitle = "Search of Record"
        ElseIf Opt_Research.Checked Then
            Cmd_OK.Text = "Display Kundalis"
            pageTitle = "Research Tool – Yog Experiment"
        Else
            Cmd_OK.Text = "Generate"
        End If
        Dim caps = Me.Controls.Find("MainCaption", True)
        If caps.Length > 0 Then
            caps(0).Text = If(Opt_Match.Checked, "MALE BIRTH DATA", "")
            caps(0).Visible = Opt_Match.Checked
        End If
        If Opt_Kundli.Checked OrElse Opt_Match.Checked Then
            Cmb_Place.Height = 168
        Else
            Cmb_Place.Height = 36
        End If
        Chk_DataFile.Visible = Not Opt_Match.Checked
        chkPrintCompanyNameOrNot.Visible = Not Opt_Match.Checked
        Lbl_DtOfBirth.Text = "Date of birth"
        Lbl_Time.Text = "Time"
        Lbl_Place.Text = "Place"
        Lbl_FatherName.Text = "Father's name"
        Dim titles = Me.Controls.Find("PageTitle", True)
        If titles.Length > 0 Then titles(0).Text = pageTitle
        PageShell.Refit(Me)
    End Sub

    Private Function P(name As String, value As String) As SqlParameter
        Return New SqlParameter(name, If(value, ""))
    End Function

    Private Function Cell(row As DataRow, name As String) As String
        If IsDBNull(row(name)) Then Return ""
        Dim v = row(name)
        If TypeOf v Is Double OrElse TypeOf v Is Single OrElse TypeOf v Is Decimal Then
            Return Convert.ToString(v, Globalization.CultureInfo.InvariantCulture)
        End If
        Return CStr(v)
    End Function
End Class
