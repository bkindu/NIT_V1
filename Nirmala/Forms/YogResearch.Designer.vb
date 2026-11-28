<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class YogResearch
    Inherits ThemedForm

    Friend WithEvents cmdSearchOptedKundalies As Button
    Friend WithEvents RichTextBox1 As RichTextBox
    Friend WithEvents Cmd_Cancel As Button
    Friend WithEvents Frame1 As GroupBox
    Friend WithEvents lst_Major_Spheres_of_Life As ListBox
    Friend WithEvents tbSearchWordingDirect As TextBox
    Friend WithEvents lst_Sepecific_Sphere_of_Life As ListBox
    Friend WithEvents chkWriteDirectQuerry As CheckBox
    Friend WithEvents cmb_Sepecific_Sphere_of_Life As ComboBox
    Friend WithEvents Cmb_Specific_Querry As ComboBox
    Friend WithEvents OptYog6 As RadioButton
    Friend WithEvents Cmb_Grh_Rsi As ComboBox
    Friend WithEvents Cmb_Yuti_House As ComboBox
    Friend WithEvents Cmb_Planet As ComboBox
    Friend WithEvents Cmb_House As ComboBox
    Friend WithEvents Cmb_Mode As ComboBox
    Friend WithEvents Cmb_Conjunction As ComboBox
    Friend WithEvents Cmb_Yuti_Mode As ComboBox
    Friend WithEvents OptYog5 As RadioButton
    Friend WithEvents Cmb_5MahaPurush As ComboBox
    Friend WithEvents OptYog4 As RadioButton
    Friend WithEvents OptYog3 As RadioButton
    Friend WithEvents OptYog2 As RadioButton
    Friend WithEvents OptYog1 As RadioButton
    Friend WithEvents cmd_Display_Yogas As Button

    Private Sub InitializeComponent()
        Dim tip As New ToolTip()
        Me.cmdSearchOptedKundalies = New Button()
        Me.RichTextBox1 = New RichTextBox()
        Me.Cmd_Cancel = New Button()
        Me.Frame1 = New GroupBox()
        Me.lst_Major_Spheres_of_Life = New ListBox()
        Me.tbSearchWordingDirect = New TextBox()
        Me.lst_Sepecific_Sphere_of_Life = New ListBox()
        Me.chkWriteDirectQuerry = New CheckBox()
        Me.cmb_Sepecific_Sphere_of_Life = New ComboBox()
        Me.Cmb_Specific_Querry = New ComboBox()
        Me.OptYog6 = New RadioButton()
        Me.Cmb_Grh_Rsi = New ComboBox()
        Me.Cmb_Yuti_House = New ComboBox()
        Me.Cmb_Planet = New ComboBox()
        Me.Cmb_House = New ComboBox()
        Me.Cmb_Mode = New ComboBox()
        Me.Cmb_Conjunction = New ComboBox()
        Me.Cmb_Yuti_Mode = New ComboBox()
        Me.OptYog5 = New RadioButton()
        Me.Cmb_5MahaPurush = New ComboBox()
        Me.OptYog4 = New RadioButton()
        Me.OptYog3 = New RadioButton()
        Me.OptYog2 = New RadioButton()
        Me.OptYog1 = New RadioButton()
        Me.cmd_Display_Yogas = New Button()
        Me.Frame1.SuspendLayout()
        Me.SuspendLayout()

        Me.Text = "Research Tool"
        Me.ClientSize = New Size(1038, 549)
        Me.WindowState = FormWindowState.Maximized
        Me.AutoScaleMode = AutoScaleMode.None

        Me.cmdSearchOptedKundalies.Text = "Display Kundalies with opted Life Script"
        Me.cmdSearchOptedKundalies.TabIndex = 19
        Me.cmdSearchOptedKundalies.SetBounds(792, 520, 105, 41)
        Me.Cmd_Cancel.Text = "E&xit"
        Me.Cmd_Cancel.TabIndex = 8
        Me.Cmd_Cancel.SetBounds(408, 520, 81, 26)
        Me.cmd_Display_Yogas.Text = "Display Kundalies with above Yogas"
        Me.cmd_Display_Yogas.TabIndex = 0
        Me.cmd_Display_Yogas.SetBounds(16, 520, 105, 49)

        Me.RichTextBox1.Font = New Font("Courier New", 8.25!)
        Me.RichTextBox1.ScrollBars = RichTextBoxScrollBars.Both
        Me.RichTextBox1.RightMargin = 1
        Me.RichTextBox1.TabIndex = 1
        Me.RichTextBox1.SetBounds(40, 0, 109, 25)

        Me.Frame1.Text = "YOG  FOR  EXPERIMENT"
        Me.Frame1.Font = New Font("Arial", 9.0!)
        Me.Frame1.TabIndex = 2
        Me.Frame1.SetBounds(8, 8, 1009, 505)

        AddLst(Me.lst_Major_Spheres_of_Life, 736, 8, 265, 459, 24)
        AddLst(Me.lst_Sepecific_Sphere_of_Life, 480, 8, 241, 459, 22)
        Me.tbSearchWordingDirect.Text = "Write Wording to Search unconditionally"
        Me.tbSearchWordingDirect.TabIndex = 23
        Me.tbSearchWordingDirect.SetBounds(24, 472, 337, 25)
        Me.chkWriteDirectQuerry.Text = "Write any word(s) available in Remarks to Search Unconditionally"
        Me.chkWriteDirectQuerry.TabIndex = 21
        Me.chkWriteDirectQuerry.SetBounds(24, 440, 337, 25)
        AddCmb(Me.cmb_Sepecific_Sphere_of_Life, "", 144, 88, 337, 20)
        AddCmb(Me.Cmb_Specific_Querry, "", 16, 232, 417, 18)
        AddOpt(Me.OptYog6, "6. SPECIFIC QUERRY :", 16, 208, 146, 17)
        AddCmb(Me.Cmb_Grh_Rsi, "In Rasi No.", 331, 38, 84, 16)
        tip.SetToolTip(Me.Cmb_Grh_Rsi, "May or may not select")
        AddCmb(Me.Cmb_Yuti_House, "HOUSE NO.", 120, 171, 84, 15)
        AddCmb(Me.Cmb_Planet, "PLANET", 36, 41, 74, 14)
        AddCmb(Me.Cmb_House, "HOUSE NO.", 119, 40, 84, 13)
        tip.SetToolTip(Me.Cmb_House, "You must select House")
        AddCmb(Me.Cmb_Mode, "MODE", 212, 39, 112, 12)
        tip.SetToolTip(Me.Cmb_Mode, "May or may not select")
        AddCmb(Me.Cmb_Conjunction, "PLANETS", 36, 171, 74, 11)
        AddCmb(Me.Cmb_Yuti_Mode, "MODE", 214, 170, 112, 10)
        AddOpt(Me.OptYog5, "5. CONJUNCTION OF  2 PLANETS", 16, 154, 225, 17)
        AddCmb(Me.Cmb_5MahaPurush, "OPTION", 240, 125, 81, 7)
        AddOpt(Me.OptYog4, "4. Panch MahaPurush Yog (Ruchak etc)", 16, 126, 217, 17)
        AddOpt(Me.OptYog3, "3. Grahan Yog", 16, 94, 209, 17)
        AddOpt(Me.OptYog2, "2. Parvrajaya Yog", 16, 66, 209, 17)
        AddOpt(Me.OptYog1, "1. A PLANET IN A HOUSE", 16, 24, 225, 17)

        Me.Frame1.Controls.AddRange(New Control() {
            Me.lst_Major_Spheres_of_Life, Me.lst_Sepecific_Sphere_of_Life, Me.tbSearchWordingDirect,
            Me.chkWriteDirectQuerry, Me.cmb_Sepecific_Sphere_of_Life, Me.Cmb_Specific_Querry, Me.OptYog6,
            Me.Cmb_Grh_Rsi, Me.Cmb_Yuti_House, Me.Cmb_Planet, Me.Cmb_House, Me.Cmb_Mode, Me.Cmb_Conjunction,
            Me.Cmb_Yuti_Mode, Me.OptYog5, Me.Cmb_5MahaPurush, Me.OptYog4, Me.OptYog3, Me.OptYog2, Me.OptYog1
        })
        Me.Controls.Add(Me.Frame1)
        Me.Controls.Add(Me.cmd_Display_Yogas)
        Me.Controls.Add(Me.Cmd_Cancel)
        Me.Controls.Add(Me.cmdSearchOptedKundalies)
        Me.Controls.Add(Me.RichTextBox1)
        Me.Frame1.ResumeLayout(False)
        Me.Frame1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()
    End Sub

    Private Sub AddCmb(cmb As ComboBox, caption As String, x As Integer, y As Integer, w As Integer, tab As Integer)
        cmb.Text = caption
        cmb.TabIndex = tab
        cmb.SetBounds(x, y, w, 21)
    End Sub

    Private Sub AddOpt(opt As RadioButton, caption As String, x As Integer, y As Integer, w As Integer, h As Integer)
        opt.Text = caption
        opt.AutoSize = False
        opt.SetBounds(x, y, w, h)
    End Sub

    Private Sub AddLst(lst As ListBox, x As Integer, y As Integer, w As Integer, h As Integer, tab As Integer)
        lst.IntegralHeight = False
        lst.TabIndex = tab
        lst.SetBounds(x, y, w, h)
    End Sub
End Class
