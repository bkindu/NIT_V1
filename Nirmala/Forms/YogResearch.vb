' VB6: YogResearch. Yoga research over Record_F_Natives.

Partial Public Class YogResearch
    Private SrNum As Integer
    Private iCount As Integer
    Private sAddress As String = ""
    Private xT As String = ""
    Private sRemarks As String = ""
    Private Y As Integer
    Private Z As Integer
    Private U(10) As Integer, N(10) As Integer, O(10) As Integer, M(10) As Integer, S(10) As Integer
    Private O1(10) As Integer, M1(10) As Integer, S1(10) As Integer
    Private M2(10) As Integer, S2(10) As Integer
    Private M3(10) As Integer, M4(10) As Integer, S3(10) As Integer, S4(10) As Integer
    Private RU(10) As Integer, RN(10) As Integer, RA(10) As Integer, RSM(10) As Integer, RM(10) As Integer, RS(10) As Integer
    Private RL(24) As Integer, PGRAH(10) As Integer, LG As Integer, iHsOfPlt(10) As Integer
    Private R(10) As Integer, HL(12) As Integer, PH(12) As Integer
    Private GrTkGrSeGhr(10, 10) As Integer, DH(12, 12) As Integer, BSD(12) As Integer
    Private DG(10, 10) As Integer, SDH(12) As Integer, PDH(12) As Integer, PV(12, 12) As Integer
    Private SDG(10) As Integer, PDG(10) As Integer
    Private SK(10) As Integer, sT(10) As Integer, SP(10) As Integer, SU(10) As Integer
    Private GrhInBhav(12) As Integer, HO As Integer, GrhRKYInBhav(12) As Integer, HOR As Integer
    Private GrhBal As Integer, GB_T(12) As Integer, GB(8) As Integer, iPlt As Integer
    Private BP(13) As Integer, BP_7(13) As Integer, BS(13) As Integer, DISP(12) As Integer
    Private RsiWiseGrhBal As Integer, HBR(12) As Integer
    Private B_PapSubYukt As Integer, HBPS(12) As Integer
    Private BhvBalOcupdLrdWise As Integer, HBL(12) As Integer
    Private HsSeenBySP_Bal As Integer, HBD(12) As Integer
    Private B_SwamiYktDrst As Integer, HBBV(12) As Integer
    Private HBK(12) As Integer, HB_T(12) As Integer, iHs As Integer
    Private BR As Integer
    Private iGBPerc(8) As Double
    Private iHsBalPerc(12) As Double

    ''' <summary>Runs the existing yoga scan.</summary>
    Friend Sub RunYogasFromShell()
        cmd_Display_Yogas_Click()
    End Sub

    ''' <summary>Runs the existing life-script scan.</summary>
    Friend Sub RunLifeFromShell()
        cmdSearchOptedKundalies_Click()
    End Sub

    Public Sub New()
        InitializeComponent()
        Dim host = Application.OpenForms.OfType(Of mdi_Nirmala)().FirstOrDefault()
        If host IsNot Nothing Then MdiParent = host
    End Sub
    ' VB6: chkWriteDirectQuerry_Click
    Private Sub chkWriteDirectQuerry_Click() Handles chkWriteDirectQuerry.Click
    If chkWriteDirectQuerry.Checked Then
        tbSearchWordingDirect.Text = ""
        tbSearchWordingDirect.Visible = True
    Else
        tbSearchWordingDirect.Text = ""
        tbSearchWordingDirect.Visible = False
    End If
End Sub


    ' VB6: cmd_Display_Yogas_Click
    Private Sub cmd_Display_Yogas_Click() Handles cmd_Display_Yogas.Click
    'RESEARCH MODULE
    'Edited during March, 2013
    '--------------------------------------------
    
    'Default Settings
    'On clicking 'OK button', user feels that his click is accepted & Computer is under Process
    'because Caption has turned 'WAIT' and backcolour of Form turns greenish.
    
    'Command1.Caption = "Wait..."
    'Me.BackColor = &HC0FFC0
    '----------------------------------------------------------------------------------------------
    
    sPltNam(1) = "LAG": sPltNam(2) = "SUR": sPltNam(3) = "CHN": sPltNam(4) = "MGL": sPltNam(5) = "BUD": sPltNam(6) = "GUR": sPltNam(7) = "SUK": sPltNam(8) = "SAN": sPltNam(9) = "RAH": sPltNam(10) = "KET"
    '
    'Ucha, neech, mitar, satru, apani, sama rasi  *********************
    'RU(2)=1 means that planet No.2 (i.e.Suraj) is in its Uchha Rasi.
    'RN(x)=1 means Rasi Neech, RA(x)=Apani Rasi, RM(x)=Mitar Rasi, RS(x)=Satru
    'RSM(x)=1 means Sam Rasi (where x is planet number)
    U(2) = 1: U(3) = 2: U(4) = 10: U(5) = 6: U(6) = 4: U(7) = 12: U(8) = 7
    N(2) = 7: N(3) = 8: N(4) = 4: N(5) = 12: N(6) = 10: N(7) = 6: N(8) = 1
    O(2) = 5: O(3) = 4: O(4) = 1: O1(4) = 8: O(5) = 3: O1(5) = 6: O(6) = 9: O1(6) = 12: O(7) = 2: O1(7) = 7: O(8) = 10: O1(8) = 11
    M(2) = 1: M1(2) = 4: M2(2) = 8: M3(2) = 9: M4(2) = 12: M(3) = 3: M1(3) = 5: M2(3) = 6: M(4) = 4: M1(4) = 5: M2(4) = 9: M2(4) = 12: M(5) = 2: M1(5) = 5: M2(5) = 7: M(6) = 1: M1(6) = 4: M2(6) = 5: M3(6) = 8: M(7) = 3: M1(7) = 6: M2(7) = 10: M3(7) = 11: M(8) = 2: M1(8) = 3: M2(8) = 6: M4(8) = 7
    S(2) = 2: S1(2) = 7: S2(2) = 10: S3(2) = 11: S(4) = 3: S1(4) = 6: S(5) = 4: S(6) = 2: S1(3) = 4: S2(6) = 6: S3(6) = 7: S(7) = 4: S1(7) = 5: S(8) = 1: S1(8) = 4: S2(8) = 5: S4(8) = 8
    '
    'RL(8)=4  means that lord of 8th rasi (Vrischik) is 4th planet (Mangal)
    RL(1) = 4: RL(2) = 7: RL(3) = 5: RL(4) = 3: RL(5) = 2: RL(6) = 5: RL(7) = 7: RL(8) = 4: RL(9) = 6: RL(10) = 8: RL(11) = 8: RL(12) = 6
    RL(13) = 4: RL(14) = 7: RL(15) = 5: RL(16) = 3: RL(17) = 2: RL(18) = 5: RL(19) = 7: RL(20) = 4: RL(21) = 6: RL(22) = 8: RL(23) = 8: RL(24) = 6
    '
    '3. TO CHECK IF PLANET IN CONSIDERATION IS PAAP OR SHUBH GRAHA
    'If PGRAH(z)=1 then process in Code : means that in any for-next loop of 2-8, pgrah(z) will check
    For Z = 2 To 10
        If Z = 2 Or Z = 4 Or Z = 8 Or Z = 9 Or Z = 10 Then PGRAH(Z) = 1
    Next Z
    '----------------------------------------------------------------------------------------------

    Try
        FileClose(1)
    Catch
    End Try
    FileOpen(1, ".\Text_Ganit.Txt", OpenMode.Output)
    Dim table = modDB.ExecuteQuery("SELECT * FROM Record_F_Natives")
    Dim iRow As Integer = 0
    
    bNow = False 'In case, there is fault in input data, program closes.
    '@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@
    Do While iRow < table.Rows.Count
        Dim row = table.Rows(iRow)
        sAddress = ""
        sRemarks = ""
        SrNum = row("SN")
        sNativeName = row("Native_Name")
        sGender = row("Gender")
        sBirthDt = row("sBirth_Dt")
        sBirthTime = row("sBirth_Time")
        sBirthPlace = row("Birth_Place")
        sCountry = row("Country")

        If Not row.IsNull("Addresses") Then
            sAddress = row("Addresses")
        End If
        
        If Not row.IsNull("Remarks") Then
            sRemarks = row("Remarks")
        End If
        
        Lag = row("Asc")

        iHsOfPlt(2) = row("Sun")
        iHsOfPlt(3) = row("Mon")
        iHsOfPlt(4) = row("Mar")
        iHsOfPlt(5) = row("Mer")
        iHsOfPlt(6) = row("Jup")
        iHsOfPlt(7) = row("Ven")
        iHsOfPlt(8) = row("Sat")
        iHsOfPlt(9) = row("Rah")
        iHsOfPlt(10) = row("Ket")
        
        iVM(4) = row("VM4")
        iVM(5) = row("VM5")
        iVM(6) = row("VM6")
        iVM(7) = row("VM7")
        iVM(8) = row("VM8")
        
        iUA(4) = row("UA4")
        iUA(5) = row("UA5")
        iUA(6) = row("UA6")
        iUA(7) = row("UA7")
        iUA(8) = row("UA8")
        
        iRow += 1
    
        Call ConvertData_GotFrom_DataFile

        Call Astrology_Math
        
        Call TryYog4Experiment
        
        If bNow = True Then Exit Sub 'If there is any fault
    Loop
    '@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@
        
    
    Try
        FileClose(1)
    Catch
    End Try
    
    RichTextBox1.Visible = True
    RichTextBox1_Default_Settings_and_Display
    
    Me.BackColor = Theme.Bg
    
End Sub
  

    ' VB6: TryYog4Experiment
Private Sub TryYog4Experiment()
    
    bNow = False
    '---------------------------------------------------------------------------
    '1.
    'Any planet (out of 9 planets),
    'Placed in any house (out of 1-12 houses).
    'Alone in a house or in conjunction with one or more planets.
    'Located in Rashi (out of 1-12)
    
    'Initial two conditions are essential. Last two are optional.
    If OptYog1.Checked = True Then
        If Cmb_House.Text <> "HOUSE NO." Then 'If only Text available
        
        Y = Val(Cmb_Planet.Text): Z = Val(Cmb_House.Text)
            If iHsOfPlt(Y) = Z Then
                If Cmb_Mode.Text = "ALONE" And GrhRKYInBhav(Z) = 1 Then
                        If Val(Cmb_Grh_Rsi.Text) > 0 Then X = 1
                        If Val(Cmb_Grh_Rsi.Text) <> R(Y) Then Exit Sub 'Rashi condition
                    Call Print_Report
                ElseIf Cmb_Mode.Text <> "ALONE" Then
                        If Val(Cmb_Grh_Rsi.Text) > 0 Then X = 1
                        If Val(Cmb_Grh_Rsi.Text) <> R(Y) Then Exit Sub 'Rashi condition
                    Call Print_Report
                End If
            End If
        Else
            MsgBox ("Fill House Number. It is not optional")
            bNow = True
            Exit Sub
        End If
    
        Exit Sub
    End If
    '----------------------------------------------------------------------
    
    '2. If Pravarjya Yog forms in any house of the kundli
    If OptYog2.Checked = True Then
        If GrhInBhav(1) > 3 Or GrhInBhav(2) > 3 Or GrhInBhav(3) > 3 Or GrhInBhav(4) > 3 Or GrhInBhav(5) > 3 Or GrhInBhav(6) > 3 Or GrhInBhav(7) > 3 Or GrhInBhav(8) > 3 Or GrhInBhav(9) > 3 Or GrhInBhav(10) > 3 Or GrhInBhav(11) > 3 Or GrhInBhav(12) > 3 Then
            Call Print_Report
        End If
        Exit Sub
    End If
    '----------------------------------------------------------------------
    
    '3. If GRAHAN YOG FORMS (Chander and Rahu conjoins in a house).
    
    If OptYog3.Checked = True Then
        If (iHsOfPlt(3) = iHsOfPlt(9)) Or (iHsOfPlt(3) = iHsOfPlt(10)) Then
            Call Print_Report
        End If
    
    Exit Sub
    End If
    '----------------------------------------------------------------------
    
    '4. Panch Mahapurush Yogas (Mangal,Budh,Guru,Shukar,Shani)
    
    If OptYog4.Checked = True Then
        If Cmb_5MahaPurush.Text = "RUCHAKA" Then
        'If (SK(4) = 1 And (RU(4) = 1 Or RA(4) = 1)) Or (SK(5) = 1 And (RU(5) = 1 Or RA(5) = 1)) Or (SK(6) = 1 And (RU(6) = 1 Or RA(6) = 1)) Or (SK(7) = 1 And (RU(7) = 1 Or RA(7) = 1)) Or (SK(8) = 1 And (RU(8) = 1 Or RA(8) = 1)) Then
            If (SK(4) = 1 And (RU(4) = 1 Or RA(4) = 1)) Then
            Call Print_Report
            End If
        ElseIf Cmb_5MahaPurush.Text = "BHADRA" Then
            If (SK(5) = 1 And (RU(5) = 1 Or RA(5) = 1)) Then
            Call Print_Report
            End If
        ElseIf Cmb_5MahaPurush.Text = "HANSA" Then
            If (SK(6) = 1 And (RU(6) = 1 Or RA(6) = 1)) Then
            Call Print_Report
            End If
        ElseIf Cmb_5MahaPurush.Text = "MALAVYA" Then
            If (SK(7) = 1 And (RU(7) = 1 Or RA(7) = 1)) Then
            Call Print_Report
            End If
        ElseIf Cmb_5MahaPurush.Text = "SHAHA" Then
            If (SK(8) = 1 And (RU(8) = 1 Or RA(8) = 1)) Then
            Call Print_Report
            End If
        End If
    
    Exit Sub
    End If
    '----------------------------------------------------------------------
    
    '5. Conjunction of 2 planets
    
    If OptYog5.Checked = True Then
    'Practically this gives no effect. It should be supported by any/many one-sided effect (Shubh or Paap)
    'So, I have put conditions. Ideally, a Yuti should be alone. Or should be Shubh Yut-Drist-strong for good results and
    'Paap Yut-Drist-weak for evil results.
     
    If Cmb_Conjunction.Text = "PLANETS" Or Cmb_Yuti_Mode.Text = "MODE" Then
        MsgBox ("You have not filled YUTI or MODE input.")
        bNow = True
        Exit Sub
    End If
     
     Select Case Cmb_Conjunction.Text
        Case "SUN-MON"
            If (iHsOfPlt(2) = iHsOfPlt(3)) Then
                If Cmb_Yuti_Mode.Text <> "ALONE_OR_MORE" And GrhRKYInBhav(iHsOfPlt(2)) <> 2 Then Exit Sub
                If Cmb_Yuti_House.Text <> "HOUSE NO." Then
                    If Val(Cmb_Yuti_House.Text) <> iHsOfPlt(2) Then Exit Sub
                End If
                Call Print_Report
            End If
        Case "SUN-MAR"
            If (iHsOfPlt(2) = iHsOfPlt(4)) Then
                If Cmb_Yuti_Mode.Text <> "ALONE_OR_MORE" And GrhRKYInBhav(iHsOfPlt(2)) <> 2 Then Exit Sub
                If Cmb_Yuti_House.Text <> "HOUSE NO." Then
                    If Val(Cmb_Yuti_House.Text) <> iHsOfPlt(2) Then Exit Sub
                End If
                Call Print_Report
            End If
        Case "SUN-MER"
            If (iHsOfPlt(2) = iHsOfPlt(5)) Then
                If Cmb_Yuti_Mode.Text <> "ALONE_OR_MORE" And GrhRKYInBhav(iHsOfPlt(2)) <> 2 Then Exit Sub
                If Cmb_Yuti_House.Text <> "HOUSE NO." Then
                    If Val(Cmb_Yuti_House.Text) <> iHsOfPlt(2) Then Exit Sub
                End If
                Call Print_Report
            End If
        Case "SUN-JUP"
            If (iHsOfPlt(2) = iHsOfPlt(6)) Then
                If Cmb_Yuti_Mode.Text <> "ALONE_OR_MORE" And GrhRKYInBhav(iHsOfPlt(2)) <> 2 Then Exit Sub
                If Cmb_Yuti_House.Text <> "HOUSE NO." Then
                    If Val(Cmb_Yuti_House.Text) <> iHsOfPlt(2) Then Exit Sub
                End If
                Call Print_Report
            End If
        Case "SUN-VEN"
            If (iHsOfPlt(2) = iHsOfPlt(7)) Then
                If Cmb_Yuti_Mode.Text <> "ALONE_OR_MORE" And GrhRKYInBhav(iHsOfPlt(2)) <> 2 Then Exit Sub
                If Cmb_Yuti_House.Text <> "HOUSE NO." Then
                    If Val(Cmb_Yuti_House.Text) <> iHsOfPlt(2) Then Exit Sub
                End If
                Call Print_Report
            End If
        Case "SUN-SAT"
            If (iHsOfPlt(2) = iHsOfPlt(8)) Then
                If Cmb_Yuti_Mode.Text <> "ALONE_OR_MORE" And GrhRKYInBhav(iHsOfPlt(2)) <> 2 Then Exit Sub
                If Cmb_Yuti_House.Text <> "HOUSE NO." Then
                    If Val(Cmb_Yuti_House.Text) <> iHsOfPlt(2) Then Exit Sub
                End If
                Call Print_Report
            End If
        Case "SUN-RAH"
            If (iHsOfPlt(2) = iHsOfPlt(9)) Then
                If Cmb_Yuti_Mode.Text <> "ALONE_OR_MORE" And GrhRKYInBhav(iHsOfPlt(2)) <> 2 Then Exit Sub
                If Cmb_Yuti_House.Text <> "HOUSE NO." Then
                    If Val(Cmb_Yuti_House.Text) <> iHsOfPlt(2) Then Exit Sub
                End If
                Call Print_Report
            End If
        Case "SUN-KET"
            If (iHsOfPlt(2) = iHsOfPlt(10)) Then
                If Cmb_Yuti_Mode.Text <> "ALONE_OR_MORE" And GrhRKYInBhav(iHsOfPlt(2)) <> 2 Then Exit Sub
                If Cmb_Yuti_House.Text <> "HOUSE NO." Then
                    If Val(Cmb_Yuti_House.Text) <> iHsOfPlt(2) Then Exit Sub
                End If
                Call Print_Report
            End If
        Case "MON-MAR"
            If (iHsOfPlt(3) = iHsOfPlt(4)) Then
                If Cmb_Yuti_Mode.Text <> "ALONE_OR_MORE" And GrhRKYInBhav(iHsOfPlt(3)) <> 2 Then Exit Sub
                If Cmb_Yuti_House.Text <> "HOUSE NO." Then
                    If Val(Cmb_Yuti_House.Text) <> iHsOfPlt(3) Then Exit Sub
                End If
                 Call Print_Report
            End If
        Case "MON-MER"
            If (iHsOfPlt(3) = iHsOfPlt(5)) Then
                If Cmb_Yuti_Mode.Text <> "ALONE_OR_MORE" And GrhRKYInBhav(iHsOfPlt(3)) <> 2 Then Exit Sub
                If Cmb_Yuti_House.Text <> "HOUSE NO." Then
                    If Val(Cmb_Yuti_House.Text) <> iHsOfPlt(3) Then Exit Sub
                End If
                Call Print_Report
            End If
        Case "MON-JUP"
            If (iHsOfPlt(3) = iHsOfPlt(6)) Then
                If Cmb_Yuti_Mode.Text <> "ALONE_OR_MORE" And GrhRKYInBhav(iHsOfPlt(3)) <> 2 Then Exit Sub
                If Cmb_Yuti_House.Text <> "HOUSE NO." Then
                    If Val(Cmb_Yuti_House.Text) <> iHsOfPlt(3) Then Exit Sub
                End If
                Call Print_Report
            End If
        Case "MON-VEN"
            If (iHsOfPlt(3) = iHsOfPlt(7)) Then
                If Cmb_Yuti_Mode.Text <> "ALONE_OR_MORE" And GrhRKYInBhav(iHsOfPlt(3)) <> 2 Then Exit Sub
                If Cmb_Yuti_House.Text <> "HOUSE NO." Then
                    If Val(Cmb_Yuti_House.Text) <> iHsOfPlt(3) Then Exit Sub
                End If
                Call Print_Report
            End If
        Case "MON-SAT"
            If (iHsOfPlt(3) = iHsOfPlt(8)) Then
                If Cmb_Yuti_Mode.Text <> "ALONE_OR_MORE" And GrhRKYInBhav(iHsOfPlt(3)) <> 2 Then Exit Sub
                If Cmb_Yuti_House.Text <> "HOUSE NO." Then
                    If Val(Cmb_Yuti_House.Text) <> iHsOfPlt(3) Then Exit Sub
                End If
                Call Print_Report
            End If
        Case "MON-RAH"
            If (iHsOfPlt(3) = iHsOfPlt(9)) Then
                If Cmb_Yuti_Mode.Text <> "ALONE_OR_MORE" And GrhRKYInBhav(iHsOfPlt(3)) <> 2 Then Exit Sub
                If Cmb_Yuti_House.Text <> "HOUSE NO." Then
                    If Val(Cmb_Yuti_House.Text) <> iHsOfPlt(3) Then Exit Sub
                End If
                Call Print_Report
            End If
        Case "MON-KET"
            If (iHsOfPlt(3) = iHsOfPlt(10)) Then
                If Cmb_Yuti_Mode.Text <> "ALONE_OR_MORE" And GrhRKYInBhav(iHsOfPlt(3)) <> 2 Then Exit Sub
                If Cmb_Yuti_House.Text <> "HOUSE NO." Then
                    If Val(Cmb_Yuti_House.Text) <> iHsOfPlt(3) Then Exit Sub
                End If
                Call Print_Report
            End If
        Case "MAR-MER"
            If (iHsOfPlt(4) = iHsOfPlt(5)) Then
                If Cmb_Yuti_Mode.Text <> "ALONE_OR_MORE" And GrhRKYInBhav(iHsOfPlt(4)) <> 2 Then Exit Sub
                If Cmb_Yuti_House.Text <> "HOUSE NO." Then
                    If Val(Cmb_Yuti_House.Text) <> iHsOfPlt(4) Then Exit Sub
                End If
                Call Print_Report
            End If
        Case "MAR-JUP"
            If (iHsOfPlt(4) = iHsOfPlt(6)) Then
                If Cmb_Yuti_Mode.Text <> "ALONE_OR_MORE" And GrhRKYInBhav(iHsOfPlt(4)) <> 2 Then Exit Sub
                If Cmb_Yuti_House.Text <> "HOUSE NO." Then
                    If Val(Cmb_Yuti_House.Text) <> iHsOfPlt(4) Then Exit Sub
                End If
                Call Print_Report
            End If
        Case "MAR-VEN"
            If (iHsOfPlt(4) = iHsOfPlt(7)) Then
                If Cmb_Yuti_Mode.Text <> "ALONE_OR_MORE" And GrhRKYInBhav(iHsOfPlt(4)) <> 2 Then Exit Sub
                If Cmb_Yuti_House.Text <> "HOUSE NO." Then
                    If Val(Cmb_Yuti_House.Text) <> iHsOfPlt(4) Then Exit Sub
                End If
                Call Print_Report
            End If
        Case "MAR-SAT"
            If (iHsOfPlt(4) = iHsOfPlt(8)) Then
                If Cmb_Yuti_Mode.Text <> "ALONE_OR_MORE" And GrhRKYInBhav(iHsOfPlt(4)) <> 2 Then Exit Sub
                If Cmb_Yuti_House.Text <> "HOUSE NO." Then
                    If Val(Cmb_Yuti_House.Text) <> iHsOfPlt(4) Then Exit Sub
                End If
                Call Print_Report
            End If
        Case "MAR-RAH"
            If (iHsOfPlt(4) = iHsOfPlt(9)) Then
                If Cmb_Yuti_Mode.Text <> "ALONE_OR_MORE" And GrhRKYInBhav(iHsOfPlt(4)) <> 2 Then Exit Sub
                If Cmb_Yuti_House.Text <> "HOUSE NO." Then
                    If Val(Cmb_Yuti_House.Text) <> iHsOfPlt(4) Then Exit Sub
                End If
                Call Print_Report
            End If
        Case "MAR-KET"
            If (iHsOfPlt(4) = iHsOfPlt(10)) Then
                If Cmb_Yuti_Mode.Text <> "ALONE_OR_MORE" And GrhRKYInBhav(iHsOfPlt(4)) <> 2 Then Exit Sub
                If Cmb_Yuti_House.Text <> "HOUSE NO." Then
                    If Val(Cmb_Yuti_House.Text) <> iHsOfPlt(4) Then Exit Sub
                End If
                Call Print_Report
            End If
        Case "MER-JUP"
            If (iHsOfPlt(5) = iHsOfPlt(6)) Then
                If Cmb_Yuti_Mode.Text <> "ALONE_OR_MORE" And GrhRKYInBhav(iHsOfPlt(5)) <> 2 Then Exit Sub
                If Cmb_Yuti_House.Text <> "HOUSE NO." Then
                    If Val(Cmb_Yuti_House.Text) <> iHsOfPlt(5) Then Exit Sub
                End If
                Call Print_Report
            End If
        Case "JUP-VEN"
            If (iHsOfPlt(6) = iHsOfPlt(7)) Then
                If Cmb_Yuti_Mode.Text <> "ALONE_OR_MORE" And GrhRKYInBhav(iHsOfPlt(6)) <> 2 Then Exit Sub
                If Cmb_Yuti_House.Text <> "HOUSE NO." Then
                    If Val(Cmb_Yuti_House.Text) <> iHsOfPlt(6) Then Exit Sub
                End If
                Call Print_Report
            End If
        Case "JUP-SAT"
            If (iHsOfPlt(6) = iHsOfPlt(8)) Then
                If Cmb_Yuti_Mode.Text <> "ALONE_OR_MORE" And GrhRKYInBhav(iHsOfPlt(6)) <> 2 Then Exit Sub
                If Cmb_Yuti_House.Text <> "HOUSE NO." Then
                    If Val(Cmb_Yuti_House.Text) <> iHsOfPlt(6) Then Exit Sub
                End If
                Call Print_Report
            End If
        Case "JUP-RAH"
            If (iHsOfPlt(6) = iHsOfPlt(9)) Then
                If Cmb_Yuti_Mode.Text <> "ALONE_OR_MORE" And GrhRKYInBhav(iHsOfPlt(6)) <> 2 Then Exit Sub
                If Cmb_Yuti_House.Text <> "HOUSE NO." Then
                    If Val(Cmb_Yuti_House.Text) <> iHsOfPlt(6) Then Exit Sub
                End If
                Call Print_Report
            End If
        Case "JUP-KET"
            If (iHsOfPlt(6) = iHsOfPlt(10)) Then
                If Cmb_Yuti_Mode.Text <> "ALONE_OR_MORE" And GrhRKYInBhav(iHsOfPlt(6)) <> 2 Then Exit Sub
                If Cmb_Yuti_House.Text <> "HOUSE NO." Then
                    If Val(Cmb_Yuti_House.Text) <> iHsOfPlt(6) Then Exit Sub
                End If
                Call Print_Report
            End If
        Case "VEN-SAT"
            If (iHsOfPlt(7) = iHsOfPlt(8)) Then
                If Cmb_Yuti_Mode.Text <> "ALONE_OR_MORE" And GrhRKYInBhav(iHsOfPlt(7)) <> 2 Then Exit Sub
                If Cmb_Yuti_House.Text <> "HOUSE NO." Then
                    If Val(Cmb_Yuti_House.Text) <> iHsOfPlt(7) Then Exit Sub
                End If
                Call Print_Report
            End If
        Case "VEN-RAH"
            If (iHsOfPlt(7) = iHsOfPlt(9)) Then
                If Cmb_Yuti_Mode.Text <> "ALONE_OR_MORE" And GrhRKYInBhav(iHsOfPlt(7)) <> 2 Then Exit Sub
                If Cmb_Yuti_House.Text <> "HOUSE NO." Then
                    If Val(Cmb_Yuti_House.Text) <> iHsOfPlt(7) Then Exit Sub
                End If
                Call Print_Report
            End If
        Case "VEN-KET"
            If (iHsOfPlt(7) = iHsOfPlt(10)) Then
                If Cmb_Yuti_Mode.Text <> "ALONE_OR_MORE" And GrhRKYInBhav(iHsOfPlt(7)) <> 2 Then Exit Sub
                If Cmb_Yuti_House.Text <> "HOUSE NO." Then
                    If Val(Cmb_Yuti_House.Text) <> iHsOfPlt(7) Then Exit Sub
                End If
                Call Print_Report
            End If
        Case "SAT-RAH"
            If (iHsOfPlt(8) = iHsOfPlt(9)) Then
                If Cmb_Yuti_Mode.Text <> "ALONE_OR_MORE" And GrhRKYInBhav(iHsOfPlt(8)) <> 2 Then Exit Sub
                If Cmb_Yuti_House.Text <> "HOUSE NO." Then
                    If Val(Cmb_Yuti_House.Text) <> iHsOfPlt(8) Then Exit Sub
                End If
                Call Print_Report
            End If
        Case "SAT-KET"
            If (iHsOfPlt(8) = iHsOfPlt(10)) Then
                If Cmb_Yuti_Mode.Text <> "ALONE_OR_MORE" And GrhRKYInBhav(iHsOfPlt(8)) <> 2 Then Exit Sub
                If Cmb_Yuti_House.Text <> "HOUSE NO." Then
                    If Val(Cmb_Yuti_House.Text) <> iHsOfPlt(8) Then Exit Sub
                End If
                Call Print_Report
            End If
     End Select
    
    Exit Sub
    End If
    '***********************************************************************************
    
    '6. Miscellaneous combinations in one Option button.
        'Any Specific Querry to be put here
        
        If OptYog6.Checked = False Then GoTo ExitOptYog6
        '(I could used 'Exit Sub' because Sr.No.6 is last of procedure
        'but any querry added later on would have never been unexecuted.)
        iX = Val(Cmb_Specific_Querry.Text)
        
        'If InStr(sNativeName, "GANGA SETH") > 0 Then Stop
    Select Case iX
        Case 1: If LG <> 11 Then Exit Sub Else Call Print_Report '1-12: If Lagan is Kumbha (or 1-12) then process else exit.
        Case 2: If iHsOfPlt(2) <> 11 Then Exit Sub Else Call Print_Report '1-12: If House of Grah No.2 (Sun) is 11th then process else exit.
        Case 3: If R(2) <> 11 Then Exit Sub Else Call Print_Report '1-12: If Rashi of Grah-2(Sun) is Kumbha then process else exit.
        Case 4: If RU(2) = 0 Then Exit Sub Else Call Print_Report '0 or 1: If Rashi of Grah-2(Sun) is UCHHA  then process else exit.
        Case 5: If RN(2) = 0 Then Exit Sub Else Call Print_Report '0 or 1:If Rashi of Grah-2(Sun) is NEECH  then process else exit.
        Case 6: If RA(2) = 0 Then Exit Sub Else Call Print_Report  '0 or 1:If Rashi of Grah-2(Sun) is APANI  then process else exit.
        Case 7: If RM(2) = 0 Then Exit Sub Else Call Print_Report  '0 or 1:If Rashi of Grah-2(Sun) is MITTAR then process else exit.
        Case 8: If RS(2) = 0 Then Exit Sub Else Call Print_Report  '0 or 1:If Rashi of Grah-2(Sun) is SHATRU then process else exit.
        Case 9: If RSM(2) = 0 Then Exit Sub Else Call Print_Report '0 or 1:If Rashi of Grah-2(Sun) is SAM    then process else exit.
        Case 10: If sUdayAsta(4) <> "Astha" Then Exit Sub Else Call Print_Report 'Uday' 'Astha' "Poornima" If Grah-4 (Mangal) is ASTHA then process else exit.
        Case 11: If iVM(4) <> 1 Then Exit Sub Else Call Print_Report '0 or 1: If Grah-4 (Mangal) is Vakri then process else exit.
        Case 12: If HL(11) <> 2 Then Exit Sub Else Call Print_Report '1-12: If Lord of 11th house is SUN then process else exit.
        Case 13: If PH(HL(11)) <> 11 Then Exit Sub Else Call Print_Report '1-12: If Lord of 11th house is placed in 11th house then process else exit.
        Case 14: If GrTkGrSeGhr(6, 4) <> 8 Then Exit Sub Else Call Print_Report '1-12: If 6th planet(GURU)is placed in 8th house from 4th planet (MGL) then process else exit.
        Case 15: If DG(6, 4) <> 1 Then Exit Sub Else Call Print_Report '1-12: If planet No.6 (Guru) is aspected by planet no.4 (MGL) then process else exit.
        Case 16: If PDH(8) < 3 Then Exit Sub Else Call Print_Report '0-8: If House No.8 is aspected by 3 or more than 3 Paap Grahas then process else exit.
        Case 17: If SDH(8) < 3 Then Exit Sub Else Call Print_Report '0-8: If House No.8 is aspected by 3 or more than 3 Shubh Grahas then process else exit.
        Case 18: If PV(1, 5) <> 1 Then Exit Sub Else Call Print_Report '12,12: If there is Exchange Yog between the lords of 1st & 5th houses then process else exit.
        Case 19: If PDG(6) < 1 Then Exit Sub Else Call Print_Report '0 or 1+1..... : If Planet No.6 (Guru) is Paap Drishat then process else exit.
        Case 20: If SDG(6) < 1 Then Exit Sub Else Call Print_Report '0 or 1+1..... : If Planet No.6 (Guru) is Shubh Drishat then process else exit.
        Case 21: If SK(4) <> 1 Then Exit Sub Else Call Print_Report '0 or 1 : If Planet No.4 (Mangal) is placed in KENDER then process else exit.
        Case 22: If sT(4) <> 1 Then Exit Sub Else Call Print_Report '0 or 1 : If Planet No.4 (Mangal) is placed in TRINE then process else exit.
        Case 23: If SP(6) <> 1 Then Exit Sub Else Call Print_Report '0 or 1 : If Planet No.6 ( Guru ) is placed in TRIK-BHAV then process else exit.
        Case 24: If SU(7) = 0 Then Exit Sub Else Call Print_Report '0 or 1 : If Planet No.7 (Shukar) is placed in UPCHAY-BHAV then process else exit.
        Case 25: If GrhInBhav(1) <> 2 Then Exit Sub Else Call Print_Report 'If there are 2 planets (out of 7) in Bhav No.1 then process else exit.
        Case 26: If GrhRKYInBhav(1) <> 4 Then Exit Sub 'If there are 4 planets (out of 9) in Bhav No.1 then process else exit.
        Case 27: If HO <> 3 Then Exit Sub Else Call Print_Report 'If 5 houses are occupied (7 vacant, without Rah/Ket) then process else exit.
        Case 28: If HOR <> 3 Then Exit Sub Else Call Print_Report 'If 5 houses are occupied (7 vacant, with Rah/Ket) then process else exit.
        Case 29: If GB_T(6) < 1 Then Exit Sub Else Call Print_Report 'If Planet No.6 (Guru)is strong then process else exit.
        
        '(B) GRAMMAR OF BHAVAS
        Case 30: If BS(8) <> 1 Then Exit Sub Else Call Print_Report 'If 8th house contains 1 Shubh Graha then process else exit.
        Case 31: If BP(8) <> 1 Then Exit Sub Else Call Print_Report 'If 8th house contains 1 Paap  Graha then process else exit.
        Case 32: If DISP(2) <> 1 Then Exit Sub Else Call Print_Report 'If Dispositor of 2nd house is placed in 1st house then process else exit.
        Case 33: If BSD(2) <> 1 Then Exit Sub Else Call Print_Report 'If 2nd Bhava is Swami Drist then process else exit.
        Case 34: If HB_T(1) < 3 Then Exit Sub Else Call Print_Report 'If (HB=Bal of House) House No.1 is strong by securing more then 2 marks then process else exit.
        '----------------------------------------------------------------------
        
        Case 35
        'If only Paap planets occupy 2nd & 8th houses.
        If BP(2) > 0 And BP(8) > 0 And BS(2) = 0 And BS(8) = 0 Then
            Call Print_Report
        End If
        
'        'If Shukar in 1st and Chander in 7th house.
'        If iHsOfPlt(7) = 4 And iHsOfPlt(3) = 4 Then
'            Call Print_Report
'        End If
        '----------------------------------------------------------------------

        Case 36
        'Trines occupied by one planet or a particular group of planets
        'ST(2)=Sthan Trine of Sun=Lagan Bhav:  Here, Sun and Saturn are only placed in Trines.
        
'        If sT(4) = 1 And (GrhRKYInBhav(1) + GrhRKYInBhav(5) + GrhRKYInBhav(9) = 1) Then
'            Call Print_Report
'        End If
        
        If sT(5) = 1 And sT(9) = 1 And (GrhRKYInBhav(1) + GrhRKYInBhav(5) + GrhRKYInBhav(9) = 2) Then
            Call Print_Report
        End If
        
'        If sT(7) = 1 And (GrhRKYInBhav(1) + GrhRKYInBhav(5) + GrhRKYInBhav(9) = 1) Then
'            Call Print_Report
'        End If

        '----------------------------------------------------------------------
       
        Case 37
        'Three Planets in Neech Rashis
        X = 0
        For Z = 2 To 8
            If RN(Z) = 1 Then X = X + 1
        Next Z
        If X >= 3 Then Call Print_Report
        '----------------------------------------------------------------------
       
        Case 38
        'Chandrma forming Paap Kartari yoga
        X = 0
        For Z = 2 To 8
            If BP_7(iHsOfPlt(3) - 1) > 0 And BP_7(iHsOfPlt(3) + 1) > 0 And BS(iHsOfPlt(3) - 1) = 0 And BS(iHsOfPlt(3) + 1) = 0 Then X = X + 1
        Next Z
        If X >= 3 Then Call Print_Report
        '----------------------------------------------------------------------
    
        Case 39
        'PRINT ALL KUNDALIES, WITHOUT ANY CONDITION
        Call Print_Report
    End Select

ExitOptYog6:
    '***********************************************************************************

End Sub


    ' VB6: Print_Report
Private Sub Print_Report()
    'NOTE: I tried to use one variable named 'xT' instead of Data-File #1
    'It consumes manifold time in comparison to File usage. So abandoned.
    
    sX = "."
    sX = sX & Chr(13) & Trim(CStr(SrNum)) & ": " & sNativeName & ", " & sGender & ", " & sBirthDt & ", " & sBirthTime & ", " & sBirthPlace

    If Len(sAddress) < 100 Then sAddress = sAddress & StrDup(100, " ")
    sX = sX & Chr(13) & Strings.Left(sAddress, 100)

    
    'At the time of giving demonstration or research in the presence of other person,
    'secrets of my clients are not required to be disclosed
    If Application.OpenForms.OfType(Of aData_Entry)().First().chkPrintCompanyNameOrNot.Checked Then
        sRemarks = Strings.Left(sRemarks & StrDup(700, " "), 700)
    Else
        sRemarks = Strings.Left("" & StrDup(700, " "), 700)
    End If
    
'    iC = 100
'    sX = sX & Chr(13) & Strings.Left(sRemarks, iC)
'    sX = sX & Chr(13) & Mid(sRemarks, iC + 1, 100): iC = iC + 100
'    sX = sX & Chr(13) & Mid(sRemarks, iC, 100): iC = iC + 100
'    sX = sX & Chr(13) & Mid(sRemarks, iC, 100): iC = iC + 100
'    sX = sX & Chr(13) & Mid(sRemarks, iC, 100): iC = iC + 100
'    sX = sX & Chr(13) & Mid(sRemarks, iC, 100): iC = iC + 100
'    sX = sX & Chr(13) & Mid(sRemarks, iC, 100): iC = iC + 100
'    sX = sX & Chr(13) & Mid(sRemarks, iC, 100): iC = iC + 100


    sX = sX & Chr(13) & sRemarks
    sX = sX & Chr(13) & Print_Kundli_Sng
    'For iX = 1 To 6: sX = sX & Chr(13): Next iX
    
    iCount = iCount + 1
    If iCount Mod 2 = 0 Then
        sX = sX & Chr(12)
    Else
        sX = sX & Chr(13) & Chr(13)
    End If
    
    PrintLine(1, sX)

End Sub


    ' VB6: RichTextBox1_Default_Settings_and_Display
Public Sub RichTextBox1_Default_Settings_and_Display()
    
    RichTextBox1.LoadFile(".\Text_Ganit.TXT", RichTextBoxStreamType.PlainText)
    RichTextBox1.SetBounds(600 \ 15, 120 \ 15, 10995 \ 15, 7400 \ 15)
    RichTextBox1.Font = New Font("Courier New", 8.0F)
    RichTextBox1.Select(0, 0)
    Dim dotAt = RichTextBox1.Find(".", 0, RichTextBoxFinds.None)
    If dotAt > 0 Then RichTextBox1.Select(0, dotAt)
    RichTextBox1.Focus()
    '------------------------
    
    Me.Show()
End Sub


    ' VB6: ConvertData_GotFrom_DataFile
Private Sub ConvertData_GotFrom_DataFile()
    'Data given in Main Data File require to be transformed
    'from Houses of Planets into Rashies of Planets
    
    'Rashis of Planets (from Houses of Planets)  : Needless to set to zero
    For Z = 2 To 10
        R(Z) = CSng(FNR(Lag + iHsOfPlt(Z) - 1, 12))
        If R(Z) = 0 Then R(Z) = 12
    Next Z
    
    LG = Lag 'Additional variable which is used many times in Research Program
    Sun = R(2): Mon = R(3): Mar = R(4): Mer = R(5)
    Jup = R(6): Ven = R(7): Sat = R(8): Rah = R(9): Ket = R(10)
End Sub


    ' VB6: Cmd_Cancel_Click
    Private Sub Cmd_Cancel_Click() Handles Cmd_Cancel.Click
    Me.Close()
End Sub

    ' VB6: Cmb_Planet_GotFocus
Private Sub Cmb_Planet_GotFocus() Handles Cmb_Planet.GotFocus
    OptYog1.Checked = True
End Sub

    ' VB6: Cmb_5MahaPurush_GotFocus
Private Sub Cmb_5MahaPurush_GotFocus() Handles Cmb_5MahaPurush.GotFocus
    OptYog4.Checked = True
End Sub

    ' VB6: Cmb_Conjunction_GotFocus
Private Sub Cmb_Conjunction_GotFocus() Handles Cmb_Conjunction.GotFocus
    OptYog5.Checked = True
End Sub

    ' VB6: Cmb_Specific_Querry_GotFocus
Private Sub Cmb_Specific_Querry_GotFocus() Handles Cmb_Specific_Querry.GotFocus
    OptYog6.Checked = True
End Sub


    ' VB6: Astrology_Math
Private Sub Astrology_Math()
    '--------------------------------------------------------------------------------------------------------------------
    
    'PURPOSE: Used in casting Janam-Kundali for Yoga's list.
    '       2.Used in Yog-Research procedure.
    'INPUT: LaganRashi, HouseNumb of 9 Planets,Vakri,Uday
    '       LG,        iHsOfPlt(10), iVM(10),iUA(10)
    'DEPENDENCY OF PROGRAMS: -No-
    '----------------------------------------

    'GRAMMAR_OF_Kundali - VOCABULARY DEVELOPED BY ME.
    '(iA)
    'Variables or Codes utilised exclusively in my Grammmar are as under:-
    '   2=Suraj, 3=Chander, 4=Mangal, 5=Budh, 6=Guru, 7=Shukar, 8=Shani, 9=Rahu, 10=Ketu
    '1. LG=11       means that Rashi No. of lagan is 11 (i.e. Kumbha)
    '   iHsOfPlt(Z)=  House of planet number 'Z' (2 to 10 as explained in above line).
    '2. R(2)=10     means that Rashi of planet no.2 (Suraj) is Rashi no.10 (i.e.Makar)
    '4. RU(Z),RN(Z),RA(Z),RM(Z),RS(Z),RSM(Z)=Z No. Grah ki Rashi Uchh, Neech,Apani,Mitar, Satru ya Sam hona.
    '5. sUdayAsta(3)="Astha" or "Uday".
    '6. VM(4)=1     means that Mangal is Vakri. 0 means Margi
    '7. HL(2)=6     means that lord of 2nd house is 6th planet (Guru)
    '8. PH(HL(2))=8 means that lord of 2nd house is placed in 8th house. Usage PH(Z)=8
    '9. GrTkGrSeGhr(6,4)=8 means that 6th planet (i.e. Guru) is placed in 8th house from 4th planet (i.e. Mangal). TIP, "Graha tak graha se Ghar (i.e.fasla.)"
    '10. DH(3,8)=1   means that planet no.3 (i.e.moon) is aspecting house no.8
    '11. DG(6,4)=1  means that planet no.6 (Guru) is aspected by planet no.4 (MGL): TIP = "Drishat Grah, Greh se"
    '    BSD(1)=1   means that 1st Bhav is Swami Drist
    '12. PDH(8)=1   means that house no.8 is Paap Drishat (Paap Drishat House)
    '    SDH(8)=1   means that house no.8 is Shubh Drishat (Shubh Drishat House)
    '13. PV(2,3)=1  means that there is Sathan Privartan Yog between the lords of 4th & 5th house (i.e. Sun & Mon are placed in Cancer & Leo respectively)
    '14. PDG(6)=1   means that planet no.6 (Guru) is Paap Drishat
    '    SDG(2)=1   means that planet no.2 (Suraj) is Shubh Drishat
    '15. SK(4)=1    means that 4th planet (i.e.Mangal) is placed in Kender Sthan
    '    ST(4)=1    means that 4th planet (i.e.Mangal) is placed in Trikone Sthan
    '    SP(6)=1    means that 6th planet (i.e.Guru) is placed in Paap Sthan
    '    SU(7)=1    means that 7th planet (i.e.Shukar) is placed in Upchay Sthan
    '16. GrhInBhav(1)=2  means that Bhav No.1 contains 2 no.planets therein (7 planets)
    '16a GrhRKYInBhav(1)=2 means that Bhav No.1 contains 2 No. planets (9 planets, including Rah/Ketu)
    '16b HO  =      No.of houses occupied in Kundali (excluding Rahu and Ketu, 7 plts)
    '16c HOR =      No.of houses occupied in Kundali (including Rahu, Ketu also, 9 plts)
    '17. GB_T(2-8)  - Bala of Grah No.2 to 8. Value is -10 to +10 approx.
    '----------------------------------------

    '(iB)
    '1. BS(8)=1    means that 8th house contains 1 Shubh planet
    '   BP(8)=1    means that 8th house contains 1 Paap planet
    '2. DISP(2)=1  means that in Kumbha Lagan Kundali, lord of 2nd house is placed
    '   in 8th (in virgo) whose lord (Mer) is placed in house no.1
    '4. PGRAH(z)=1 means that in any for-next loop of 2-8, pgrah(z) will check
    '              the condition whether coming z is paap grah or not.
    '5. HB_T(1-12) - Bala of House No. 1 to 12. Value is -10 to +10 approx.
    '-----------------------------------------------------------------

    'Exalted, Debilitated, friendly, inimical, own or in neutral sign.
    '(Ucha, neech, mitar, satru, apani, sama Rashi)

    'RU(2)=1 means that planet No.2 (i.e.Suraj) is in its Uchha Rashi.
    'RN(x)=1 means Rashi Neech, RA(x)=Apani Rashi, RM(x)=Mitar Rashi, RS(x)=Satru
    'RSM(x)=1 means Sam Rashi (where x is planet number)
'    U(2) = 1: U(3) = 2: U(4) = 10: U(5) = 6: U(6) = 4: U(7) = 12: U(8) = 7
'    N(2) = 7: N(3) = 8: N(4) = 4: N(5) = 12: N(6) = 10: N(7) = 6: N(8) = 1
'    O(2) = 5: O(3) = 4: O(4) = 1: O1(4) = 8: O(5) = 3: O1(5) = 6: O(6) = 9: O1(6) = 12: O(7) = 2: O1(7) = 7: O(8) = 10: O1(8) = 11
'    M(2) = 1: M1(2) = 4: M2(2) = 8: M3(2) = 9: M4(2) = 12: M(3) = 3: M1(3) = 5: M2(3) = 6: M(4) = 4: M1(4) = 5: M2(4) = 9: M2(4) = 12: M(5) = 2: M1(5) = 5: M2(5) = 7: M(6) = 1: M1(6) = 4: M2(6) = 5: M3(6) = 8: M(7) = 3: M1(7) = 6: M2(7) = 10: M3(7) = 11: M(8) = 2: M1(8) = 3: M2(8) = 6: M4(8) = 7
'    S(2) = 2: S1(2) = 7: S2(2) = 10: S3(2) = 11: S(4) = 3: S1(4) = 6: S(5) = 4: S(6) = 2: S1(3) = 4: S2(6) = 6: S3(6) = 7: S(7) = 4: S1(7) = 5: S(8) = 1: S1(8) = 4: S2(8) = 5: S4(8) = 8
'    '
'    'RL(8)=4  means that lord of 8th Rashi (Vrischik) is 4th planet (Mangal)
'    RL(1) = 4: RL(2) = 7: RL(3) = 5: RL(4) = 3: RL(5) = 2: RL(6) = 5: RL(7) = 7: RL(8) = 4: RL(9) = 6: RL(10) = 8: RL(11) = 8: RL(12) = 6
'    RL(13) = 4: RL(14) = 7: RL(15) = 5: RL(16) = 3: RL(17) = 2: RL(18) = 5: RL(19) = 7: RL(20) = 4: RL(21) = 6: RL(22) = 8: RL(23) = 8: RL(24) = 6
    '
    '3. TO CHECK IF PLANET IN CONSIDERATION IS PAAP OR SHUBH GRAHA
    For Z = 2 To 10
        If Z = 2 Or Z = 4 Or Z = 8 Or Z = 9 Or Z = 10 Then PGRAH(Z) = 1
    Next Z
    '--------------------------------------------------
   
    Dim iTithi_Num As Integer, iDrist As Integer, iDrsta As Integer, iH As Integer, iA As Integer, iHsBal As Integer, iB As Integer
    
    'Basic Astro_Grammar_for_mathematics of GRAHAS

    'Initialization to zero
    For Z = 1 To 10
        RU(Z) = 0
        RA(Z) = 0
        SDG(Z) = 0
        PDG(Z) = 0
        RN(Z) = 0
        RM(Z) = 0
        RS(Z) = 0
        RSM(Z) = 0
    Next Z
    
    For Z = 1 To 12
        GrhInBhav(Z) = 0
        GrhRKYInBhav(Z) = 0
    Next Z
    '----------------------------------------

    'GRAMMAR OF PLANETS (A) AND HOUSES (B) BEGINS FROM HERE

    '(A): GRAMMAR OF PLANETS

    'Relationship of Planets with occupied Rashi's swami.
    'Ucha, neech, mitar, satru, apani, sama Rashi.
    'RU(2)=1 means that planet No.2 (i.e.Suraj) is in its Uchha Rashi.
    'RN(x)=1 means Rashi Neech, RA(x)=Apani Rashi, RM(x)=Mitar Rashi, RS(x)=Satru
    'RSM(x)=1 means Sam Rashi (where x is planet number)

    For Z = 2 To 9
        If R(Z) = U(Z) Then
            RU(Z) = 1
        ElseIf R(Z) = N(Z) Then
            RN(Z) = 1
        ElseIf R(Z) = O(Z) Or R(Z) = O1(Z) Then
            RA(Z) = 1
        ElseIf R(Z) = M(Z) Or R(Z) = M1(Z) Or R(Z) = M2(Z) Or R(Z) = M3(Z) Or R(Z) = M4(Z) Then
            RM(Z) = 1
        ElseIf R(Z) = S(Z) Or R(Z) = S1(Z) Or R(Z) = S2(Z) Or R(Z) = S3(Z) Then
            RS(Z) = 1
        Else
            RSM(Z) = 1
        End If
    Next Z
    '----------------------------------------

    'UDAY ASTHA OF MOON
    'Moon is Uday for 29 days, hence declared Uday.On Amavasya it is Astha.
    iUA(3) = 0
    iTithi_Num = FNTGR(FNR(dPlt(3) - dPlt(2), 360) / 12 + 1)
    If iTithi_Num > 29 And iTithi_Num < 2 Then '???JS
        iUA(3) = 1
    ElseIf iTithi_Num > 14 And iTithi_Num < 16 Then
        'iUA(3) = 2 'Created for symmetry but used nowhere.
        'sUdayAsta(3) = "Poornima"
        'POORNMASI calculated. For future use in any yoga.
    End If
    '----------------------------------------

    'LORDS OF 12 HOUSEs
    'HL(2)=6 means that lord of 2nd house is 6th planet (Guru)
    For Z = 1 To 12
        HL(Z) = RL(LG + Z - 1)
    Next Z
    '----------------------------------------

    'HOUSEWISE DIFFERENCE BETWEEN TWO PLANETS
    'GrTkGrSeGhr(6,4)=8 means that 6th planet (i.e. Guru) is placed in 8th house from 4th planet (i.e. Mangal).
    'GrTkGrSeGhr(Z, Y)="Z Graha Tak, Y Graha Se Fasla."
    For Z = 2 To 10
        For Y = 2 To 10
            GrTkGrSeGhr(Z, Y) = 0 'Set to zero
            If Y <> Z Then 'i.e. If Z=sun and Y=sun then calculation not required.
                GrTkGrSeGhr(Z, Y) = iFNR(R(Z) - R(Y) + 12, 12) + 1
            End If
        Next Y
    Next Z
    '----------------------------------------

    'ASPECT OF PLANETS ON HOUSES
    'DH=DRISTI on HOUSE : (Z,HN) = GRAH DEKHE BHAV KO
    '    DH(3,8)=1 means that planet No.3 (i.e. Moon) is aspecting house No.8
    '    Value in variable is 1 or 0: True or False

    For iHs = 1 To 12 'House No. 1 to 12
        BSD(iHs) = 0 'Set to zero :BSD=BHAV SWAMI DRIST : Hs=VICHARNEEYA BHAV
        For iPlt = 2 To 10 'Planet No. 2 to 10 i.e. Sun to Ketu
            DH(iPlt, iHs) = 0  'Initialisation to zero.  Here outer loop is 1-12 and inner loop is 2-10. In General initialisation, loops are riverse.

            If (iFNR(iHs + 13 - iHsOfPlt(iPlt), 12) = 7) And _
                (iPlt <> 9 Or iPlt <> 10) Then
                DH(iPlt, iHs) = 1 'All planets aspect 7th house
            End If

            If iPlt = 4 Then
                If iFNR(iHs + 13 - iHsOfPlt(iPlt), 12) = 4 Or _
                   iFNR(iHs + 13 - iHsOfPlt(iPlt), 12) = 8 Then
                    DH(iPlt, iHs) = 1 'Mangal aspects 4th & 8th.
                End If
            ElseIf iPlt = 6 Or iPlt = 9 Or iPlt = 10 Then
                If iFNR(iHs + 13 - iHsOfPlt(iPlt), 12) = 5 Or _
                   iFNR(iHs + 13 - iHsOfPlt(iPlt), 12) = 9 Then
                    DH(iPlt, iHs) = 1 'Guru, Rahu & Ketu aspects 5th & 9th.
                End If
            ElseIf iPlt = 8 Then
                If iFNR(iHs + 13 - iHsOfPlt(iPlt), 12) = 3 Or _
                   iFNR(iHs + 13 - iHsOfPlt(iPlt), 12) = 10 Then

                    DH(iPlt, iHs) = 1 'Shani aspects 3rd & 10th.
                End If
            End If

            If DH(iPlt, iHs) > 0 And HL(iHs) = iPlt Then BSD(iHs) = 1 'BSD=BHAV SWAMI DRIST : HOUSE ASPECTED BY OWN LORD
        Next iPlt
    Next iHs
    '----------------------------------------

    'ASPECT OF PLANETS ON OTHER PLANETS
    '    (PLANET ASPECTED BY PLANET)
    '    DG(6,4)=1 means that planet No.6 (Guru) is aspected by planet No.4 (MGL)
    '    TIP = "Drishti Grah par, Greh se"

    For iDrist = 2 To 10
        For iDrsta = 2 To 10
            DG(iDrist, iDrsta) = 0 'Set to zero
            If GrTkGrSeGhr(iDrsta, iDrist) = 7 Then DG(iDrist, iDrsta) = 1
            'Mangal, Guru, Shani, Rahu, Ketu ki Vishesh Dristi
            If GrTkGrSeGhr(iDrist, 4) = 4 Or GrTkGrSeGhr(iDrist, 4) = 8 Then DG(iDrist, 4) = 1
            If GrTkGrSeGhr(iDrist, 6) = 5 Or GrTkGrSeGhr(iDrist, 6) = 9 Then DG(iDrist, 6) = 1
            If GrTkGrSeGhr(iDrist, 8) = 3 Or GrTkGrSeGhr(iDrist, 8) = 10 Then DG(iDrist, 8) = 1
            If GrTkGrSeGhr(iDrist, 9) = 5 Or GrTkGrSeGhr(iDrist, 9) = 9 Then DG(iDrist, 9) = 1
            If GrTkGrSeGhr(iDrist, 10) = 5 Or GrTkGrSeGhr(iDrist, 10) = 9 Then DG(iDrist, 10) = 1
        Next iDrsta
    Next iDrist
    '----------------------------------------

    'WHETHER iA HOUSE IS PAAP/SHUBH/PAAPSHUBH DRISHT/ADRISHT
    ' SDH(8)=1 means that house No.8 is Shubh Drishat by 1 planet
    ' PDH(8)=1 means that house No.8 is Paap Drishat by 1 planet
    'Ref:DH(3,8)=1 means that planet No.3 (i.e. Moon) is aspecting house No.8
    '    Value in variable is 1 or 0: True or False
    For iHs = 1 To 12
        SDH(iHs) = 0 'Initialisation to zero.
        PDH(iHs) = 0
        For iPlt = 2 To 10
            If iPlt = 3 Or iPlt = 5 Or iPlt = 6 Or iPlt = 7 Then    'If Mon, Mer, Jup, Ven
                If DH(iPlt, iHs) = 1 Then SDH(iHs) = SDH(iHs) + 1
            Else                                        'Otherwise Sun, Mar, Sat, Rah, Ket
                If DH(iPlt, iHs) = 1 Then PDH(iHs) = PDH(iHs) + 1
            End If
        Next iPlt
    Next iHs
    '----------------------------------------==

    'EXCHANGE OF HOUSE LORDS (and not of Rashi Lords)
    'PV(4,5)=1 means that there is Sthan Privartan Yog between the lords of 4th &
    '5th house (And not of Rashis)
    'Note : In BK's Kundali, there is exchange of lords of 1st & 8th houses

    For X = 1 To 12
        For Y = 1 To 12
            PV(X, Y) = 0 'Initialised to zero
            If Y > X Then '1st house need not be compared with 1st. To avoid repetition Y<X is used.
                If Y = iHsOfPlt(HL(X)) And X = iHsOfPlt(HL(Y)) Then PV(X, Y) = 1
            End If
        Next Y
    Next X
    '----------------------------------------==

    'WHETHER iA PLANET IS SHUBH DRISHAT OR PAAP DRISHAT
    ' PDG(6)>0 means that planet No.6 (Guru) is Paap Drishat
    ' SDG(2)>0 means that planet No.2 (Suraj) is Shubh Drishat
    For iDrist = 2 To 10
        For iDrsta = 2 To 10
            If iDrist <> iDrsta Then 'i.e. If Sun=Sun then do not process
                If iDrsta = 3 Or iDrsta = 5 Or _
                   iDrsta = 6 Or iDrsta = 7 Then  'Mon, Mer, Jup, Ven

                    If DG(iDrist, iDrsta) = 1 Then SDG(iDrist) = SDG(iDrist) + 1
                Else
                    If DG(iDrist, iDrsta) = 1 Then PDG(iDrist) = PDG(iDrist) + 1
                End If
            End If
        Next iDrsta
    Next iDrist
    '----------------------------------------==

    'WHETHER iA PLANET IS PLACED IN KENDER, TRINE, PAAPSTHAN, UPCHAY HOUSES ===
    ' SK(4)=1 means that 4th planet (i.e.Mangal) is placed in Kender Sthan
    ' ST(4)=1 means that 4th planet (i.e.Mangal) is placed in Trikone Sthan
    ' SP(6)=1 means that 6th planet (i.e.Guru) is placed in Paap Sthan
    ' SU(7)=1 means that 7th planet (i.e.Shukar) is placed in Upchay Sthan
    '
    For iPlt = 2 To 10
        SK(iPlt) = 0: sT(iPlt) = 0: SP(iPlt) = 0: SU(iPlt) = 0    'SET TO ZERO

        If iHsOfPlt(iPlt) = 1 Or iHsOfPlt(iPlt) = 4 Or _
           iHsOfPlt(iPlt) = 7 Or iHsOfPlt(iPlt) = 10 Then SK(iPlt) = 1

        If iHsOfPlt(iPlt) = 1 Or iHsOfPlt(iPlt) = 5 Or _
           iHsOfPlt(iPlt) = 9 Then sT(iPlt) = 1

        If iHsOfPlt(iPlt) = 6 Or iHsOfPlt(iPlt) = 8 Or _
           iHsOfPlt(iPlt) = 12 Then SP(iPlt) = 1

        If iHsOfPlt(iPlt) = 3 Or iHsOfPlt(iPlt) = 6 Or _
           iHsOfPlt(iPlt) = 10 Or iHsOfPlt(iPlt) = 11 Then SU(iPlt) = 1
    Next iPlt
    '----------------------------------------==


    'If InStr(sNativeName, "GANGA SETH") > 0 Then Stop
    'GrhInBhav(1)=2 means that Bhav No.1 contains 2 No.planets in it.
    'This excludes Rahu & Ketu
    For iPlt = 2 To 8
        For iHs = 1 To 12
            If iHsOfPlt(iPlt) = iHs Then GrhInBhav(iHs) = GrhInBhav(iHs) + 1
        Next iHs
    Next iPlt

    '----
    HO = 0 'Set to zero
    For iH = 1 To 12
        If GrhInBhav(iH) > 0 Then HO = HO + 1
        'Number of HOUSES OCCUPIED (which are not vacant, excluding Rah/Ket)
    Next iH
    '----------------------------------------==

    'COUNTING INCLUDING RAHU/KETU
    '(a) GrhRKYInBhav(1)=2 means that Bhav No.1 contains 2 No.planets therein including Rahu & Ketu

    'Set to zero in upper Lines : For iH = 1 To 12: GrhInBhav(iH) = 0: GrhRKYInBhav(iH) = 0: Next iH
    For iPlt = 2 To 10
        For iHs = 1 To 12
            If iHsOfPlt(iPlt) = iHs Then GrhRKYInBhav(iHs) = GrhRKYInBhav(iHs) + 1
        Next iHs
    Next iPlt

    HOR = 0 'Set to zero
    For iH = 1 To 12
        If GrhRKYInBhav(iH) > 0 Then HOR = HOR + 1 'PRINT GrhRKYInBhav(iH)
        'HOR=Houses Occupied including Rah/Ket
        'Number of houses occupied (which are not vacant, including Rah/Ket)
    Next iH
    '----------------------------------------==

    'BRG
    iA = 0
    iA = GrhRKYInBhav(1) + GrhRKYInBhav(5) + GrhRKYInBhav(9)
    Txt = ">>>SRCNMGBDGRSKSNRHKT"

    If iA = 1 Then
        'If only one planet available in Trine.

        For Z = 2 To 10
            If sT(Z) = 1 Then
                sBrg = Mid(Txt, Z * 2, 2)
                Exit For
            End If
        Next Z

    ElseIf iA = 2 Then
        'If only two planets available in Trine.
        For Z = 2 To 9 '10
            For Y = Z + 1 To 10
                If sT(Z) = 1 And sT(Y) = 1 Then
                    sBrg = Mid(Txt, Z * 2, 2) & Mid(Txt, Y * 2, 2)
                    GoTo OutOfLupBrg
                End If
            Next Y
        Next Z
OutOfLupBrg:
    End If

    '(B): GRAMMAR OF HOUSES

    '18. HOW MANY PLANETS ARE OCCUPYING ANY HOUSE, ARE THEY SHUBH OR PAAP?
    ' BS(8)=1 means that 8th house contains 1 Shubh planet
    ' BP(8)=1 means that 8th house contains 1 Paap planet
    ' For Paap-Kartari Yoga, Rahu-Ketu are not to be considered, hence BP_7(iH) has been created.
    ' BP_7 means 7 planets. Shubh Grahas remain the same.

    For iPlt = 2 To 10
        For iH = 1 To 12
            If iPlt = 3 Or iPlt = 5 Or iPlt = 6 Or iPlt = 7 Then 'Benefic planets
                If iHsOfPlt(iPlt) = iH Then
                    BS(iH) = BS(iH) + 1
                End If
            Else 'Benefic planets
                If iHsOfPlt(iPlt) = iH Then
                    If iPlt <= 8 Then BP_7(iH) = BP_7(iH) + 1
                    BP(iH) = BP(iH) + 1
                End If
            End If
        Next iH
    Next iPlt
    '----------------------------------------=

    'IN WHICH HOUSE DOES THE ADHISHTHATA (dispositor) OF iA HOUSE LORD LIE?
    'DISP(2)=1 means that in Kumbha Lagan Kundali, lord of 2nd house is placed
    'in 8th (in virgo) whose lord (Mer) is placed in house No.1

    For iHs = 1 To 12
        DISP(iHs) = 0
        DISP(iHs) = iHsOfPlt(HL(iHsOfPlt(HL(iHs))))
    Next iHs
    '====================Grammar Ends here =============================

    '30-Apr-2015, Mangat_Vivek's Joint Exercise
    'PURPOSE: Below given (upto end) of program is independent code that
    'calculates Grah-bal and Bhav-Bal ACCORDING TO MY FORMULA
    '2=Sun, 3=Mon 4=Mar, 5=Mer, 6=Jup, 7=Ven, 8=Sat, 9=Rah, 10=Ket
    'GB_T(2 to 10) i.e. Total Grah-Bal of planet No. 2 to 10
    
    '7 planets are to considered. On an aver, 6 houses are +, 3 houses are (-) while 3 are neutral. Thus
    'Probability of result being on positive side is there which is faulty. As advised by JS follow Texts.
    'This rule applies to whole %age system.
    
    'BALA OF GRAHAS ACCORDING TO MY FORMULA
    'GRAH IS WEAK,STRONG
    ' GB_T(6)<1 means that Grah No 6 (i.e.Guru) is Weak. This is not 0 and 1 only
    ' GB_T(6)>0 means that Grah No.6 (i.e.Guspru) is Strong.

    '*******************************************************************
    'Large For-Next Loop begings from here to calculate Graha Bala
    For Z = 2 To 8

        'UCHA=3, NEECH=-3, SWAI=2, SATRU=-1, MITAR=1, RASHI SANDHI=-1
        GrhBal = 0
        GB_T(Z) = 0

        If RU(Z) = 1 Then
            GrhBal = GrhBal + 3
        ElseIf RN(Z) = 1 Then
            GrhBal = GrhBal - 3
        ElseIf RA(Z) = 1 Then
            GrhBal = GrhBal + 2
        ElseIf RM(Z) = 1 Then
            GrhBal = GrhBal + 1
        ElseIf RS(Z) = 1 Then
            GrhBal = GrhBal - 1
        End If
        '---------------------------------------------

        'Planet in Rashi Sandhi
        dX = FNR(dPlt(Z), 30)
        If dX > 29 And dX < 1 Then
            GrhBal = GrhBal - 1
        End If
        '---------------------------------------------

        ' TRIKON or KENDER=1, TRIK=-1
        '(Planet in Evil or auspicious house)
        
        If SP(Z) = 1 Then
            GrhBal = GrhBal - 1
        ElseIf sT(Z) = 1 Then
            GrhBal = GrhBal + 1
        ElseIf SK(Z) = 1 Then
            GrhBal = GrhBal + 1
        End If
        '--------------------------------------------

        'UDAY=Normal state, ASTHA=-1,  VAKRI=-1, MARGI=Normal state
        'Normal state change to +1 by Vivek
        
        If Z >= 4 And Z <= 8 Then
            If iUA(Z) = 1 Then
                GrhBal = GrhBal - 1
            Else
                GrhBal = GrhBal + 1
            End If

            'If iVM(Z) = 1 Then
            '    GrhBal = GrhBal - 1
            'End If
        End If
        '--------------------------------------------

        'SHUBH OR PAAP DRISHT-YUKAT
        'DRISTI: DG(Z,2)=1 means that Dekhe Grah No. Z ko Grah No.2
        'YUTI  : GrTkGrSeGhr(Z, 2) = 1 means that Grah Tak Grah Se Gharon ka Fasla. 1=Usi Ghar Men YUTI
        'Shubh Grah ki Dristi/Yuti Ka +1/+2 Aur Paap Grah ki Dristi/Yuti ka -1/-2 Ank honge.
        'Yahan 'Z' Vicharneey Grah hai. 'G' Se 9 Grahon ke liye 9 Chakkar Lagaye Jayenge.
        'Z' DRISHAT GRAH hai aur 2,3,4... aadi DRASHTA GRAH HAIN.

        If (Z <> 2) And ((DG(Z, 2) = 1) Or (GrTkGrSeGhr(Z, 2) = 1)) Then GrhBal = GrhBal - 1
        If (Z <> 3) And ((DG(Z, 3) = 1) Or (GrTkGrSeGhr(Z, 3) = 1)) Then GrhBal = GrhBal + 1
        If (Z <> 4) And ((DG(Z, 4) = 1) Or (GrTkGrSeGhr(Z, 4) = 1)) Then GrhBal = GrhBal - 2
        If (Z <> 5) And ((DG(Z, 5) = 1) Or (GrTkGrSeGhr(Z, 5) = 1)) Then GrhBal = GrhBal + 1
        If (Z <> 6) And ((DG(Z, 6) = 1) Or (GrTkGrSeGhr(Z, 6) = 1)) Then GrhBal = GrhBal + 3
        If (Z <> 7) And ((DG(Z, 7) = 1) Or (GrTkGrSeGhr(Z, 7) = 1)) Then GrhBal = GrhBal + 2
        If (Z <> 8) And ((DG(Z, 8) = 1) Or (GrTkGrSeGhr(Z, 8) = 1)) Then GrhBal = GrhBal - 3
        If (Z <> 9) And ((DG(Z, 9) = 1) Or (GrTkGrSeGhr(Z, 9) = 1)) Then GrhBal = GrhBal - 1
        If (Z <> 10) And ((DG(Z, 10) = 1) Or (GrTkGrSeGhr(Z, 10) = 1)) Then GrhBal = GrhBal - 1
        'Note: by vivek Rah and Ket can give only one time -1 to a planet or a house
        '-------------------------------------------------------------

        'If Suraj, Mangal, Shani, Rahu or Ketu are placed in 6th house, these are favourable?
        'But in cases where Suraj is causing malefic effect being afflicted in 6th, how will it be judged?
        'So I am not including this effect.

        '-------------------------------------------------------------
        'dX = (GrhBal + 15) * 100 / 29
        'See logical formula in Excel File Grh_BhavMyBal.xls

        dX = (GrhBal + 10) * 100 / 20 'Last version's formula
        If dX > 95 Then iGBPerc(Z) = 95 Else If dX < 5 Then iGBPerc(Z) = 5

        iGBPerc(Z) = FNTGR(dX)
        GB_T(Z) = GrhBal 'Storing in Array variable for use in House-Bal
        '-------------------------------------------------------------
    Next Z
    '******************************************************************************************

    'TO FIND STRENGTH OF A HOUSE

    'To calculate BALA for Bhavastha graha(s).
    '@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@
    'Large For-Next Loop of 12 Houses
    For iHs = 1 To 12
        iHsBal = 0

        'RASHI-WISE strength of the planet located in a House
        '++++++++++++++++++++++
        If GrhRKYInBhav(iHs) > 0 Then
            '(If House is empty then do not enter in this code)

            ' Rashiwise Bal of the Grah which is Placed in a House.
            For iPlt = 2 To 8
                If iHsOfPlt(iPlt) = iHs Then 'If Planet 'iPlt' is in House No. 'iHs' only then process
                    If RU(iPlt) = 1 Then
                        iHsBal = iHsBal + 3
                    ElseIf RN(iPlt) = 1 Then
                        iHsBal = iHsBal - 3
                    ElseIf RA(iPlt) = 1 Then
                        iHsBal = iHsBal + 2
                    ElseIf RM(iPlt) = 1 Then
                        iHsBal = iHsBal + 1
                    ElseIf RS(iPlt) = 1 Then
                        iHsBal = iHsBal - 1
                    End If 'If Planet 'iPlt' is in House No. 'iHs' only then process
                End If
            Next iPlt 'Rashiwise Grah Bal
            '-----------------------------------------------

            ' iHsBal means Bhav Paap or Shubh Grah Yukat
            ' (Whether planet placed in a House is Shubh or Paap)
            For iPlt = 2 To 10
                If iHsOfPlt(iPlt) = iHs Then
                    '(Process only if 'iPlt' is placed in House No.'iHs')
                    'iHsBal = iHsBal + CType(Choose(iPlt, 0, -1, 1, -2, 1, 3, 2, -3, -1, -1), Double)

                    iHsBal = iHsBal + CDbl(Choose(iPlt, 0, -1, 1, -2, 1, 3, 2, -3, -1, -1))

                End If  'If any planet is occupying House No.'iHs', only then process.
            Next iPlt

        End If 'Process not required if Bhav was empty
        '-----------------------------------------------
        '++++++++++++++++++++++ House vacant of any planet or not.

        '(3) IS PLANET LOCATED IN A HOUSE IS LORD OF SHUBH OR PAAP HOUSE?
        For iPlt = 2 To 8
            If HL(iHs) <> iPlt Then
                'Lord occupying own house is not bad, so do not process
                'House lord placed in own house is dealt separately

                If iHsOfPlt(iPlt) = iHs Then
                    'House is empty then don't process
                    iA = 0
                    iB = 0
                    If iPlt = HL(6) Or iPlt = HL(8) Or iPlt = HL(12) Then iA = 1
                    If iPlt = HL(1) Or iPlt = HL(4) Or iPlt = HL(7) Or iPlt = HL(10) _
                       Or iPlt = HL(5) Or iPlt = HL(9) Then iB = 1

                    'Yadi Bhavasth Grah Trik aur Kender/Trikon Donon ka Swami ho.
                    If iA = 1 And iB = 1 Then iHsBal = iHsBal + 0
                    'Yadi Trik Ka hi Swami ho. Ya/aur Sam bhav ka swami ho
                    If iA = 1 And iB = 0 Then iHsBal = iHsBal - 1
                    'Yadi Kender/Trikon ka Swami ho. Ya/Aur Sam bhav ka swami ho.
                    If iA = 0 And iB = 1 Then iHsBal = iHsBal + 1
                End If
                '(House is empty)
            End If
            '(Lord occupying own house is not processed)
        Next iPlt
        '------------------------------------------------

        ' House aspected by Shubh or Paap planet
        For iPlt = 2 To 10
            Select Case iPlt
                Case 2: If DH(2, iHs) = 1 Then iHsBal = iHsBal - 1
                Case 3: If DH(3, iHs) = 1 Then iHsBal = iHsBal + 1
                Case 4: If DH(4, iHs) = 1 Then iHsBal = iHsBal - 2
                Case 5: If DH(5, iHs) = 1 Then iHsBal = iHsBal + 1
                Case 6: If DH(6, iHs) = 1 Then iHsBal = iHsBal + 3
                Case 7: If DH(7, iHs) = 1 Then iHsBal = iHsBal + 2
                Case 8: If DH(8, iHs) = 1 Then iHsBal = iHsBal - 3
                Case 9: If DH(9, iHs) = 1 Then iHsBal = iHsBal - 1
                Case 10: If DH(10, iHs) = 1 Then iHsBal = iHsBal - 1
            End Select
        Next iPlt
        '------------------------------------------------

        ' House Lord aspecting own house OR placed in own house
        If iHsOfPlt(HL(iHs)) = iHs Then
            'Placed in own house
            iHsBal = iHsBal + 1
            GoTo OutIf_HsBal2
            'If in own house, can't aspect own house
        End If

        'Aspects own house
        For iPlt = 2 To 8
            If DH(iPlt, iHs) > 0 And HL(iHs) = iPlt Then
                iHsBal = iHsBal + 1
            End If
        Next iPlt
OutIf_HsBal2:
        '------------------------------------------------

        ' A House hemmed in between 2 benefics or 2 malefics
        ' (Paap Kartari or Shubh Kartari Yoga)
        BS(0) = BS(12): BS(13) = BS(1)
        BP_7(0) = BP_7(12): BP_7(13) = BP_7(1)

        If BS(iHs - 1) > 0 And _
           BS(iHs + 1) > 0 And _
           BP_7(iHs - 1) = 0 And _
           BP_7(iHs + 1) = 0 Then

            iHsBal = iHsBal + 1
        End If

        If BP_7(iHs - 1) > 0 And _
           BP_7(iHs + 1) > 0 And _
           BS(iHs - 1) = 0 And _
           BS(iHs + 1) = 0 Then

            iHsBal = iHsBal - 1
        End If
        '------------------------------------------------

        'Bhavesh Bal
        iHsBal = iHsBal + GB_T(HL(iHs))
        HB_T(iHs) = iHsBal

        'Bala of each Bhava in Percentage
        'dX = HB_T(iHs) + 33 'Maximum of negative marking
        '             and 34 maximum of positive marking
        '             Totalling to 67. See Excel File Grh_BhavMyBal.xls

        dX = HB_T(iHs) + 10 'Last version's figure
        dX = dX * 100 / 20 '67
        If dX > 95 Then dX = 95 Else If dX < 5 Then dX = 5

        iHsBalPerc(iHs) = CInt(dX)
        '------------------------------------------------
    Next iHs
    '@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@

End Sub




    ' VB6: lst_Major_Spheres_of_Life_Click
    Private Sub lst_Major_Spheres_of_Life_Click() Handles lst_Major_Spheres_of_Life.SelectedIndexChanged

    'SOUND SPOKEN: Polli gall na karn wala, Thos baat karna
    'SELF RESTRAINED: Jitendriya
    'INTELLIGENT: Capacity for thought and reasoning
    'GENIUS: Kisi ek ya adhik field men excellence
    'PERFECTIONIST: Jo bhi kaam karega, bareek jhaarna lagayega
    'Wise = having or showing experience, knowledge, learned, and good judgement, enlightened
    'SENSITIVE (AURON KE JAJBAT KO IJJAT DE AUR UNSUKHAVIN BAAT SE JALDI UPSET HO)
    'EMOTIONAL (FILM DEKH KAR JALDI RONE YA HANSNE WALA)
    'HOBBY: ASTROLOGY, OCCULT
    'ANNOYANCE: The psychological state of being irritated or annoyed
    'UNWORTHY = NALAYAK, WORTHY=LAYAK
    'SMART = PHYSICALLY, MENTALLY, BEHAVIOUR WISE- ALL.  ACTIVE=PHYSICALLY
    'SMART: Marked by smartness in dress and manners, mental alertness and calculation and resourcefulness
    'ESTEEMED:  being honored (respected or well regarded)
    'NOTE FOR RESEARCH
    'If father/mother is full of wealth/property/assets, native is fortunate. So, FORTUNE will be checked for research, not father.
    'Code can be written for pin-pointing each & everything, but I have limited it. For research, when he shall find
    'any word, it can be available/ displayed in more than real kundalies, researcher is required to verify manually/by reading
    'the whole Remark. e.g. for |-Father, |-Mother, same wording is given.
    
    'Only the positives or the negatives have been researched, because rest is average/mixed/neutral itself.
    
    'In my research, I have made three categories- positive, negative and mixed all around but
    'in this case, word 'Both' is used instead of mixed because Sonia had Ashubh first marriage but
    'second marriage is Shubh. +- or -+ has not been further categorised as it creates mess.
    
    'Shrewd=Meesna,  In negative sense- practical hardheaded intelligence, conniving, scheming, self-interest in dealing with others
    'Clever=Chalaak, In plain sense- quick to understand, learn, and devise or apply ideas; intelligent, bright, smart, brilliant
    'PEACE LOVING=  CONTENTED, FORGIVING, KIND HEARTED, BENEVOLENT,
    'Debauchee's antonym is chaste
    'ORTHODOX= I use it as conveying Reeti-Riwazon ko maanne wala
    'Superstitious = I use it as Be-Sir-Pair-ke pakhand, karm-kand karne wala. Yaani jo baaten kisi granth men nahin likhi, yaa unke parents ke riwaz nahin hain
    'Similar words of STRUGGLER=AMBITIOUS, PUSHING, TAKING INITIATIVE, ENTHUSIASTIC, ENTERPRENEURSHIP
    
    
    Dim sTxt2Find As String
    
    sTxt2Find = lst_Major_Spheres_of_Life.Text
    
    lst_Sepecific_Sphere_of_Life.Items.Clear()
    lst_Sepecific_Sphere_of_Life.Text = "DISPLAY KUNDALIES:-"
    
    Dim table = modDB.ExecuteQuery("SELECT * FROM Record_F_Natives WHERE LifeSpheres IS NOT NULL")
    Dim iRow As Integer = 0
    
    Do While iRow < table.Rows.Count
        Dim row = table.Rows(iRow)
        sRemarks = CStr(row("LifeSpheres"))
            If InStr(sRemarks, sTxt2Find) > 0 Then
                
                    Call String_Builder(sRemarks, ",")
                    Call String_Builder(sRemarks, ",")
                    Call SortArray(sData)
                    
                    For iX = 1 To UBound(sData)
                        If sData(iX) = "" Then Exit Do
                        lst_Sepecific_Sphere_of_Life.Items.Add(sData(iX))
                    Next iX

                    Exit Do
            End If
        iRow += 1
    Loop
    
End Sub


    ' VB6: cmdSearchOptedKundalies_Click
    Private Sub cmdSearchOptedKundalies_Click() Handles cmdSearchOptedKundalies.Click
    
    Dim sTxt2Find As String, sMajorSphereOfLife As String
    Dim bTemp_Rec As Boolean
    sMajorSphereOfLife = "|" & Mid(lst_Major_Spheres_of_Life.Text, 3)

    sTxt2Find = lst_Sepecific_Sphere_of_Life.Text
    
    Try
        FileClose(1)
    Catch
    End Try
    FileOpen(1, ".\Text_Ganit.Txt", OpenMode.Output)
    Dim table = modDB.ExecuteQuery("SELECT * FROM Record_F_Natives")
    Dim iRow As Integer = 0
    
    bNow = False 'In case, there is fault in input data, program closes.
    
    '@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@
    Do While iRow < table.Rows.Count
        Dim row = table.Rows(iRow)
        sAddress = ""
        sRemarks = ""
        
        SrNum = row("SN")
        sNativeName = row("Native_Name")
        sBirthDt = row("sBirth_Dt")
        sBirthTime = row("sBirth_Time")
        sBirthPlace = row("Birth_Place")
        sCountry = row("Country")
        bTemp_Rec = row("Temp_Rec")
        
        If bTemp_Rec = True Then
            iRow += 1
            GoTo Read_Nxt_Rec
        End If
        
        
        If Not row.IsNull("Addresses") Then
            sAddress = row("Addresses")
        End If
        
        If Not row.IsNull("Remarks") Then
            sRemarks = row("Remarks")
        End If
        
        Lag = row("Asc")

        iHsOfPlt(2) = row("Sun")
        iHsOfPlt(3) = row("Mon")
        iHsOfPlt(4) = row("Mar")
        iHsOfPlt(5) = row("Mer")
        iHsOfPlt(6) = row("Jup")
        iHsOfPlt(7) = row("Ven")
        iHsOfPlt(8) = row("Sat")
        iHsOfPlt(9) = row("Rah")
        iHsOfPlt(10) = row("Ket")
        
        iVM(4) = row("VM4")
        iVM(5) = row("VM5")
        iVM(6) = row("VM6")
        iVM(7) = row("VM7")
        iVM(8) = row("VM8")
        
        iUA(4) = row("UA4")
        iUA(5) = row("UA5")
        iUA(6) = row("UA6")
        iUA(7) = row("UA7")
        iUA(8) = row("UA8")
        
        iRow += 1
    
        Call ConvertData_GotFrom_DataFile

        
        '??????????????????????????????????????????????
        'Search word(s)from whole remarks, unconditionally
        If chkWriteDirectQuerry.Checked Then
            If InStr(sRemarks, tbSearchWordingDirect.Text) > 0 Then Call Print_Report
            GoTo Read_Nxt_Rec
        End If
        '~~~~~~~~~~~~~~~~~~~~~
                
        'If sNativeName = "SAHIL CHAWLA" Then Stop
        If InStr(sRemarks, sMajorSphereOfLife) > 0 Then
            
            iX = InStr(sRemarks, sMajorSphereOfLife) 'Location of '|' (pipe) in question
            iY = InStr(iX + 1, sRemarks, "|")        'Location of subsequent '|'
            
            If iY > 0 Then
                sX = Mid(sRemarks, iX, iY - iX)
            Else
                sX = Mid(sRemarks, iX) 'If there is no subsequent '|'
            End If
                
            If InStr(sX, sTxt2Find) > 0 Then
                Call Print_Report
            End If
        End If
        '??????????????????????????????????????????????
    
Read_Nxt_Rec:
        If bNow = True Then Exit Sub 'If there is any fault got error handler'??? display message
    Loop
    '@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@
        
    
    Try
        FileClose(1)
    Catch
    End Try
    
    RichTextBox1.Visible = True
    RichTextBox1_Default_Settings_and_Display
    
End Sub


    ' VB6: Form_Load
Private Sub Form_Load() Handles Me.Load
    modTheme.ApplyTheme(Me)
    '--------------------------------------------------------------------------------------------------------------------
    ClearResearchArrays()
    '--------------------------------------------------------------------------------------------------------------------
    
    For Z = 1 To 12
        Cmb_House.Items.Add(Str(Z))
    Next Z
    
    With Cmb_Planet
        .Items.Add(" 2.SUN")
        .Items.Add(" 3.MON")
        .Items.Add(" 4.MAR")
        .Items.Add(" 5.MER")
        .Items.Add(" 6.JUP")
        .Items.Add(" 7.VEN")
        .Items.Add(" 8.SAT")
        .Items.Add(" 9.RAH")
        .Items.Add("10.KET")
    End With
    
    Cmb_Mode.Items.Add("ALONE")
    Cmb_Mode.Items.Add("ALONE_OR_MORE")
    
    For Z = 1 To 12
        Cmb_Grh_Rsi.Items.Add(Str(Z))
    Next Z
    
    Cmb_5MahaPurush.Items.Add("RUCHAKA")
    Cmb_5MahaPurush.Items.Add("BHADRA")
    Cmb_5MahaPurush.Items.Add("HANSA")
    Cmb_5MahaPurush.Items.Add("MALAVYA")
    Cmb_5MahaPurush.Items.Add("SHASHA")
    
    '==========================================
    
    With Cmb_Conjunction
        .Items.Add("SUN-MON")
        .Items.Add("SUN-MAR")
        .Items.Add("SUN-MER")
        .Items.Add("SUN-JUP")
        .Items.Add("SUN-VEN")
        .Items.Add("SUN-SAT")
        .Items.Add("SUN-RAH")
        .Items.Add("SUN-KET")
        .Items.Add("MON-MAR")
        .Items.Add("MON-MER")
        .Items.Add("MON-JUP")
        .Items.Add("MON-VEN")
        .Items.Add("MON-SAT")
        .Items.Add("MON-RAH")
        .Items.Add("MON-KET")
        .Items.Add("MAR-MER")
        .Items.Add("MAR-JUP")
        .Items.Add("MAR-VEN")
        .Items.Add("MAR-SAT")
        .Items.Add("MAR-RAH")
        .Items.Add("MAR-KET")
        .Items.Add("MER-JUP")
        .Items.Add("MER-VEN")
        .Items.Add("MER-SAT")
        .Items.Add("MER-RAH")
        .Items.Add("MER-KET")
        .Items.Add("JUP-VEN")
        .Items.Add("JUP-SAT")
        .Items.Add("JUP-RAH")
        .Items.Add("JUP-KET")
        .Items.Add("VEN-SAT")
        .Items.Add("VEN-RAH")
        .Items.Add("VEN-KET")
        .Items.Add("SAT-RAH")
        .Items.Add("SAT-KET")
    End With
    
    Cmb_Yuti_Mode.Items.Add("ALONE")
    Cmb_Yuti_Mode.Items.Add("ALONE_OR_MORE")
    
    With Cmb_Yuti_House
        .Items.Add("1")
        .Items.Add("2")
        .Items.Add("3")
        .Items.Add("4")
        .Items.Add("5")
        .Items.Add("6")
        .Items.Add("7")
        .Items.Add("8")
        .Items.Add("9")
        .Items.Add("10")
        .Items.Add("11")
        .Items.Add("12")
    End With
    '-------------------------------------
    
    With Cmb_Specific_Querry
        .Text = "DISPLAY ALL KUNDALIES FULFILING THE SELECTED CONDITION AS UNDER:-"
        .Items.Add(" 1. Kumbha Lagna")
        .Items.Add(" 2. Sun in 11th House")
        .Items.Add(" 3. Sun in Kumbha")
        .Items.Add(" 4. Sun in Uchha Rashi")
        .Items.Add(" 5. Sun in Neecha Rashi")
        .Items.Add(" 6. Sun in Swai Rashi")
        .Items.Add(" 7. Sun in Mitra Rashi")
        .Items.Add(" 8. Sun in Satru Rashi")
        .Items.Add(" 9. Sun in Sama Rashi")
        .Items.Add("10. Mangal is Astha")
        .Items.Add("11. Mangal is Vakri")
        .Items.Add("12. Lord of 11th House is Sun")
        .Items.Add("13. Lord of 11th House is Placed in 11th House")
        .Items.Add("14. Guru is Located in 8th House from Mangal.")
        .Items.Add("15. Guru is aspected by Mangal.")
        .Items.Add("16. Eighth House is aspected by more than 2 Paap Grahas.")
        .Items.Add("17. Eighth House is aspected by more than 2 Shubh Grahas.")
        .Items.Add("18. Exchange Yoga between the lords of 1st house and 5th house.")
        .Items.Add("19. Guru is Paap Drishat.")
        .Items.Add("20. Guru is Shubh Drishat.")
        .Items.Add("21. Mangal is placed in any Kender Bhava.")
        .Items.Add("22. Mangal is placed in any Trikona Bhava.")
        .Items.Add("23. Guru placed in any Trik Bhava.")
        .Items.Add("24. Shukar placed in any Upchaya Bhava.")
        .Items.Add("25. Availability of 2 planets (out of 7) in 1st House.")
        .Items.Add("26. Availability of 4 planets (out of 9) in 1st House.")
        .Items.Add("27. Out of 12 Houses of Kundli, 5 Houses are occupied (7 vacant, without Rah/Ket)")
        .Items.Add("28. Out of 12 Houses of Kundli, 5 Houses are occupied (7 vacant, with Rah/Ket)")
        .Items.Add("29. Guru is Strong in Kundli.")
        .Items.Add("30. There is 1 Shubh Graha in 8th House.")
        .Items.Add("31. There is 1 Paap  Graha in 8th House.")
        .Items.Add("32. Dispositor of 2nd House is Located in 1st House.")
        .Items.Add("33. Second House is aspected by its own Lord (Swami-Drishat)")
        .Items.Add("34. First House is strong by securing ... Bal Anks.")
        .Items.Add("35. If only Paap planets occupy 2nd & 8th houses.")
        .Items.Add("36. Planets occupying Kender-Trikona Houses.")
        .Items.Add("37. Three Planets in Neech Rashis")
        .Items.Add("38. Paap Kartari Yoga (any house/houses)")
        .Items.Add("39. Print All Kundalies, without any condition")

    End With
    '--------------------------------------

    'Supporting tool to fill Remarks of native. List of Major Spheres of Life i.e. Health, Nature etc.
    
    Dim table = modDB.ExecuteQuery("SELECT * FROM Record_F_Natives WHERE LifeSpheres IS NOT NULL")
    Dim iRow As Integer = 0

    Do While iRow < table.Rows.Count
        Dim row = table.Rows(iRow)
        sX = CStr(row("LifeSpheres"))
        sX = Mid(sX, 1, InStr(sX, ":") - 1)
        lst_Major_Spheres_of_Life.Items.Add(sX)
        iRow += 1
    Loop

    lst_Major_Spheres_of_Life.Text = "DISPLAY KUNDALIES:-"
    '--------------------------------------
    
    lst_Sepecific_Sphere_of_Life.Text = "DISPLAY KUNDALIES:-"
    '------------------------------------------------------
    
    RichTextBox1.Visible = False
    tbSearchWordingDirect.Visible = False
    lst_Sepecific_Sphere_of_Life.Items.Clear()
    ArrangeUi()
End Sub

Private Sub ArrangeUi()
    Dim stack = PageShell.Mount(Me, "Research", "Search records and try a yoga rule.")
    Dim split = PageShell.Split(stack)
    Dim left = split.Controls("PageLeft")
    Dim right = split.Controls("PageRight")
    Dim yog = PageShell.CardGrid("YOG FOR EXPERIMENT")
    Frame1.Text = ""
    PageShell.Span(yog, Frame1)
    PageShell.Span(yog, chkWriteDirectQuerry)
    PageShell.Span(yog, tbSearchWordingDirect)
    PageShell.AddCard(left, yog)
    Dim topics = PageShell.CardGrid("LIFE SCRIPT TOPICS")
    lst_Major_Spheres_of_Life.Height = 220
    lst_Sepecific_Sphere_of_Life.Height = 120
    PageShell.Span(topics, lst_Major_Spheres_of_Life)
    PageShell.Span(topics, lst_Sepecific_Sphere_of_Life)
    PageShell.AddCard(right, topics)
    Dim result = PageShell.CardGrid("Result")
    RichTextBox1.RightMargin = 0
    PageShell.Reading(result, RichTextBox1)
    PageShell.AddCard(stack, result)
    cmd_Display_Yogas.Text = "Display Kundalis"
    cmdSearchOptedKundalies.Text = "Search charts"
    Cmd_Cancel.Text = "Exit"
    chkWriteDirectQuerry.Text = "Search remarks unconditionally"
    PageShell.Buttons(Me, cmd_Display_Yogas, New Button() {cmdSearchOptedKundalies, Cmd_Cancel}, True)
    PageShell.StyleChoices(Me)
    Me.CancelButton = Cmd_Cancel
End Sub

    ' VB6: Erase on the fixed arrays. VB.NET Erase would drop the array.
    Private Sub ClearResearchArrays()
        For Each a As Array In New Array() {
            R, RL, HL, PH, GrhInBhav, iHsOfPlt, GrhRKYInBhav, DH, PDH, SDH, BSD, PV, GB_T, GB, HB_T, BP, BS, DISP,
            GrTkGrSeGhr, DG, PDG, SDG, SK, sT, SP, SU, HBR, HBPS, HBD, HBBV, HBK, HBL, iGBPerc, iHsBalPerc,
            U, N, O, M, S, O1, M1, S1, M2, S2, M3, M4, S3, S4, RU, RN, RA, RSM, RM, RS, PGRAH}
            Array.Clear(a, 0, a.Length)
        Next
    End Sub
End Class