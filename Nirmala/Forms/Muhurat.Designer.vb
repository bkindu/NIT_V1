<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Muhurat
    Inherits ThemedForm

    Friend WithEvents Cmd_Print As Button
    Friend WithEvents cmd_Kaal_Shudhi As Button
    Friend WithEvents cmbKaalShudhiSub As ComboBox
    Friend WithEvents cmbKaalShudhiMain As ComboBox
    Friend WithEvents Fra_Muhurat As GroupBox
    Friend WithEvents Opt_Pusya As RadioButton
    Friend WithEvents Opt_ChaturGhatika As RadioButton
    Friend WithEvents Opt_Abhijit As RadioButton
    Friend WithEvents Opt_General As RadioButton
    Friend WithEvents Opt_Det_Marriage_Muhurat As RadioButton
    Friend WithEvents Opt_Shop As RadioButton
    Friend WithEvents OptRahuKaal As RadioButton
    Friend WithEvents Opt_GrihArambh As RadioButton
    Friend WithEvents Opt_OldGrihParvesha As RadioButton
    Friend WithEvents Opt_NewGrihParvesha As RadioButton
    Friend WithEvents chkSunRiseTimeMuh As CheckBox
    Friend WithEvents Txt_TimeForMuhurat As TextBox
    Friend WithEvents Cmd_OK As Button
    Friend WithEvents Cmb_Place As ComboBox
    Friend WithEvents Txt_DtFromOnMuhurat As TextBox
    Friend WithEvents Cmd_Cancel As Button
    Friend WithEvents Txt_9PltFileTo As TextBox
    Friend WithEvents Txt_9PltFileFrom As TextBox
    Friend WithEvents Txt_YearForGrhSpst As TextBox
    Friend WithEvents Cmd_LongOfPlanets As Button
    Friend WithEvents Cmd_Gochar_DataFile_Preparation As Button
    Friend WithEvents RichTextBox1 As RichTextBox
    Friend WithEvents Lbl_TimeForMuhurat As Label
    Friend WithEvents Lbl_Place As Label
    Friend WithEvents Label1 As Label

    Private Sub InitializeComponent()
        Me.Cmd_Print = New Button()
        Me.cmd_Kaal_Shudhi = New Button()
        Me.cmbKaalShudhiSub = New ComboBox()
        Me.cmbKaalShudhiMain = New ComboBox()
        Me.Fra_Muhurat = New GroupBox()
        Me.Opt_Pusya = New RadioButton()
        Me.Opt_ChaturGhatika = New RadioButton()
        Me.Opt_Abhijit = New RadioButton()
        Me.Opt_General = New RadioButton()
        Me.Opt_Det_Marriage_Muhurat = New RadioButton()
        Me.Opt_Shop = New RadioButton()
        Me.OptRahuKaal = New RadioButton()
        Me.Opt_GrihArambh = New RadioButton()
        Me.Opt_OldGrihParvesha = New RadioButton()
        Me.Opt_NewGrihParvesha = New RadioButton()
        Me.chkSunRiseTimeMuh = New CheckBox()
        Me.Txt_TimeForMuhurat = New TextBox()
        Me.Cmd_OK = New Button()
        Me.Cmb_Place = New ComboBox()
        Me.Txt_DtFromOnMuhurat = New TextBox()
        Me.Cmd_Cancel = New Button()
        Me.Txt_9PltFileTo = New TextBox()
        Me.Txt_9PltFileFrom = New TextBox()
        Me.Txt_YearForGrhSpst = New TextBox()
        Me.Cmd_LongOfPlanets = New Button()
        Me.Cmd_Gochar_DataFile_Preparation = New Button()
        Me.RichTextBox1 = New RichTextBox()
        Me.Lbl_TimeForMuhurat = New Label()
        Me.Lbl_Place = New Label()
        Me.Label1 = New Label()
        Me.Fra_Muhurat.SuspendLayout()
        Me.SuspendLayout()

        Me.Text = "Usable Muhuratas and Kaal Shudhi by Nirmala Astrology"
        Me.ClientSize = New Size(782, 517)
        Me.AutoScaleMode = AutoScaleMode.None
        Me.AcceptButton = Me.Cmd_Print

        Me.Cmd_Print.Text = "Prn"
        Me.Cmd_Print.TabIndex = 29
        Me.Cmd_Print.SetBounds(16, 16, 33, 29)
        Me.cmd_Kaal_Shudhi.Text = "&Kaal Shudhi"
        Me.cmd_Kaal_Shudhi.TabIndex = 28
        Me.cmd_Kaal_Shudhi.SetBounds(288, 488, 73, 25)
        Me.cmbKaalShudhiSub.Text = "KAAL SHUDHI SUB ITEMS OF ABOVE SELECTED MAIN"
        Me.cmbKaalShudhiSub.TabIndex = 27
        Me.cmbKaalShudhiSub.SetBounds(0, 464, 361, 19)
        Me.cmbKaalShudhiMain.Text = "KAAL SHUDHI MAIN SUBJECT"
        Me.cmbKaalShudhiMain.TabIndex = 26
        Me.cmbKaalShudhiMain.SetBounds(0, 432, 361, 19)

        Me.Fra_Muhurat.Text = "All Purpose Auspicious Muhurat"
        Me.Fra_Muhurat.TabIndex = 15
        Me.Fra_Muhurat.SetBounds(64, 16, 337, 318)
        AddOpt(Me.Opt_Pusya, "All Purpose Pusya Muhurat", 16, 209, True)
        AddOpt(Me.Opt_Abhijit, "All Purpose Abhijit Muhurat", 40, 209, True)
        AddOpt(Me.Opt_ChaturGhatika, "All Purpose Chatur-Ghatika Muhurat", 64, 249, True)
        AddOpt(Me.Opt_General, "All Purpose Auspicious Muhurat", 88, 209, True)
        AddOpt(Me.Opt_Det_Marriage_Muhurat, "Max. Marriage Muhurats (Tick for Rashi in Match-Matching))", 112, 313, False)
        AddOpt(Me.OptRahuKaal, "Rahu Kal", 136, 209, False)
        AddOpt(Me.Opt_GrihArambh, "Grih Arambha Muhurat", 160, 209, False)
        AddOpt(Me.Opt_NewGrihParvesha, "New Grih Parvesh Muhurat", 184, 209, False)
        AddOpt(Me.Opt_OldGrihParvesha, "Old Grih Parvesh Muhurat", 208, 209, False)
        AddOpt(Me.Opt_Shop, "Shop Muhurat", 232, 209, False)
        Me.Opt_Abhijit.Checked = True
        Me.Fra_Muhurat.Controls.AddRange(New Control() {
            Me.Opt_Pusya, Me.Opt_Abhijit, Me.Opt_ChaturGhatika, Me.Opt_General, Me.Opt_Det_Marriage_Muhurat,
            Me.OptRahuKaal, Me.Opt_GrihArambh, Me.Opt_NewGrihParvesha, Me.Opt_OldGrihParvesha, Me.Opt_Shop
        })

        Me.chkSunRiseTimeMuh.Text = "Sun Rise Time Muhurat"
        Me.chkSunRiseTimeMuh.Checked = True
        Me.chkSunRiseTimeMuh.TabIndex = 14
        Me.chkSunRiseTimeMuh.SetBounds(624, 88, 137, 13)
        Me.Txt_TimeForMuhurat.Text = "08.00"
        Me.Txt_TimeForMuhurat.TabIndex = 13
        Me.Txt_TimeForMuhurat.SetBounds(692, 56, 61, 19)
        Me.Cmd_OK.Text = "&Get Muhurat"
        Me.Cmd_OK.TabIndex = 9
        Me.Cmd_OK.SetBounds(480, 488, 73, 25)
        Me.Cmb_Place.DropDownStyle = ComboBoxStyle.Simple
        Me.Cmb_Place.IntegralHeight = False
        Me.Cmb_Place.Text = "PATIALA,INDIA,30.19,76.25,5.30,N"
        Me.Cmb_Place.TabIndex = 8
        Me.Cmb_Place.SetBounds(445, 136, 308, 103)
        Me.Txt_DtFromOnMuhurat.Text = "01.04.2004"
        Me.Txt_DtFromOnMuhurat.TabIndex = 7
        Me.Txt_DtFromOnMuhurat.SetBounds(693, 23, 60, 19)
        Me.Cmd_Cancel.Text = "&Exit"
        Me.Cmd_Cancel.TabIndex = 6
        Me.Cmd_Cancel.SetBounds(392, 488, 73, 25)
        Me.Txt_9PltFileTo.Text = "01.01.2050"
        Me.Txt_9PltFileTo.TabIndex = 5
        Me.Txt_9PltFileTo.SetBounds(697, 459, 65, 19)
        Me.Txt_9PltFileFrom.Text = "01.01.1950"
        Me.Txt_9PltFileFrom.TabIndex = 4
        Me.Txt_9PltFileFrom.SetBounds(697, 434, 65, 19)
        Me.Txt_YearForGrhSpst.Text = "2007"
        Me.Txt_YearForGrhSpst.TextAlign = HorizontalAlignment.Center
        Me.Txt_YearForGrhSpst.TabIndex = 3
        Me.Txt_YearForGrhSpst.SetBounds(697, 398, 65, 20)
        Me.Cmd_LongOfPlanets.Text = "Longitudes of Planets for the year:"
        Me.Cmd_LongOfPlanets.TabIndex = 2
        Me.Cmd_LongOfPlanets.SetBounds(533, 398, 129, 33)
        Me.Cmd_Gochar_DataFile_Preparation.Text = "Gochar Data File Creation (9 plts : Give 2 dates ( From and To)"
        Me.Cmd_Gochar_DataFile_Preparation.TabIndex = 1
        Me.Cmd_Gochar_DataFile_Preparation.SetBounds(533, 435, 129, 43)
        Me.RichTextBox1.BorderStyle = BorderStyle.None
        Me.RichTextBox1.ScrollBars = RichTextBoxScrollBars.Both
        Me.RichTextBox1.Font = New Font("Courier New", 8.25!)
        Me.RichTextBox1.TabIndex = 0
        Me.RichTextBox1.SetBounds(664, 469, 9, 9)
        Me.Lbl_TimeForMuhurat.Text = "Muhurat tobe searched at Sun Rise Time or other Time:"
        Me.Lbl_TimeForMuhurat.TabIndex = 12
        Me.Lbl_TimeForMuhurat.SetBounds(408, 55, 276, 18)
        Me.Lbl_Place.Text = "Place"
        Me.Lbl_Place.TabIndex = 11
        Me.Lbl_Place.SetBounds(409, 138, 44, 17)
        Me.Label1.Text = "Date from/on which Muhurat is required to be searched :"
        Me.Label1.TabIndex = 10
        Me.Label1.SetBounds(408, 24, 267, 17)

        Me.Controls.AddRange(New Control() {
            Me.Cmd_Print, Me.Fra_Muhurat, Me.Label1, Me.Lbl_TimeForMuhurat, Me.Txt_TimeForMuhurat, Me.chkSunRiseTimeMuh,
            Me.Lbl_Place, Me.Cmb_Place, Me.Txt_DtFromOnMuhurat, Me.cmbKaalShudhiMain, Me.cmbKaalShudhiSub,
            Me.Cmd_LongOfPlanets, Me.Txt_YearForGrhSpst, Me.Cmd_Gochar_DataFile_Preparation, Me.Txt_9PltFileFrom, Me.Txt_9PltFileTo,
            Me.RichTextBox1, Me.cmd_Kaal_Shudhi, Me.Cmd_Cancel, Me.Cmd_OK
        })
        Me.Fra_Muhurat.ResumeLayout(False)
        Me.ResumeLayout(False)
        Me.PerformLayout()
    End Sub

    Private Sub AddOpt(opt As RadioButton, caption As String, y As Integer, w As Integer, large As Boolean)
        opt.Text = caption
        opt.TabStop = True
        If large Then opt.Font = New Font("Microsoft Sans Serif", 9.75!)
        opt.SetBounds(8, y, w, 33)
    End Sub
End Class
