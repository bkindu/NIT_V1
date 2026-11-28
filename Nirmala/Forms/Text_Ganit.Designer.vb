<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Text_Ganit
    Inherits ThemedForm

    Friend WithEvents Frame1 As GroupBox
    Friend WithEvents opt_Black As RadioButton
    Friend WithEvents opt_Megenta As RadioButton
    Friend WithEvents opt_Blue As RadioButton
    Friend WithEvents opt_Red As RadioButton
    Friend WithEvents cmdPrnHoroscope As Button
    Friend WithEvents Cmd_OK As Button
    Friend WithEvents cmd_Prediction As Button
    Friend WithEvents Chk_BoldorNormalPrinting As CheckBox
    Friend WithEvents Cmd_Cancel As Button
    Friend WithEvents cmd_Print As Button
    Friend WithEvents RichTextBox1 As RichTextBox
    Friend WithEvents PrintMatchOnPaper As ToolStripMenuItem
    Friend WithEvents mnuPrnMatch1page As ToolStripMenuItem
    Friend WithEvents PercentPage As ToolStripMenuItem

    Private Sub InitializeComponent()
        Me.Frame1 = New GroupBox()
        Me.opt_Black = New RadioButton()
        Me.opt_Megenta = New RadioButton()
        Me.opt_Blue = New RadioButton()
        Me.opt_Red = New RadioButton()
        Me.cmdPrnHoroscope = New Button()
        Me.Cmd_OK = New Button()
        Me.cmd_Prediction = New Button()
        Me.Chk_BoldorNormalPrinting = New CheckBox()
        Me.Cmd_Cancel = New Button()
        Me.cmd_Print = New Button()
        Me.RichTextBox1 = New RichTextBox()
        Me.PrintMatchOnPaper = New ToolStripMenuItem()
        Me.mnuPrnMatch1page = New ToolStripMenuItem()
        Me.PercentPage = New ToolStripMenuItem()
        Dim menu As New MenuStrip()
        Me.Frame1.SuspendLayout()
        Me.SuspendLayout()

        Me.Text = "Text Ganit"
        Me.Font = New Font("Courier New", 8.25!)
        Me.ClientSize = New Size(1073, 550)
        Me.WindowState = FormWindowState.Maximized
        Me.AutoScaleMode = AutoScaleMode.None

        Me.Frame1.Text = "Font Color"
        Me.Frame1.Font = New Font("Courier New", 8.25!)
        Me.Frame1.TabIndex = 7
        Me.Frame1.SetBounds(224, 500, 297, 49)
        Me.opt_Black.Text = "Black"
        Me.opt_Black.Font = New Font("Courier New", 8.25!)
        Me.opt_Black.TabIndex = 11
        Me.opt_Black.SetBounds(208, 24, 81, 16)
        Me.opt_Megenta.Text = "Magenta"
        Me.opt_Megenta.Font = New Font("Courier New", 8.25!)
        Me.opt_Megenta.TabIndex = 10
        Me.opt_Megenta.SetBounds(120, 25, 81, 16)
        Me.opt_Blue.Text = "Blue"
        Me.opt_Blue.Font = New Font("Courier New", 8.25!)
        Me.opt_Blue.TabIndex = 9
        Me.opt_Blue.SetBounds(64, 21, 57, 22)
        Me.opt_Red.Text = "Red"
        Me.opt_Red.Font = New Font("Courier New", 8.25!)
        Me.opt_Red.TabIndex = 8
        Me.opt_Red.SetBounds(16, 24, 57, 17)
        Me.Frame1.Controls.AddRange(New Control() {Me.opt_Black, Me.opt_Megenta, Me.opt_Blue, Me.opt_Red})

        Me.cmdPrnHoroscope.Text = "Print Horoscope on Paper"
        Me.cmdPrnHoroscope.Font = New Font("Courier New", 8.25!)
        Me.cmdPrnHoroscope.TabIndex = 5
        Me.cmdPrnHoroscope.SetBounds(136, 493, 81, 48)
        Me.Cmd_OK.Text = "&OK"
        Me.Cmd_OK.Font = New Font("Microsoft Sans Serif", 8.25!)
        Me.Cmd_OK.TabIndex = 4
        Me.Cmd_OK.Visible = False
        Me.Cmd_OK.SetBounds(576, 501, 80, 33)
        Me.cmd_Prediction.Text = "&Prediction"
        Me.cmd_Prediction.Font = New Font("Microsoft Sans Serif", 8.25!)
        Me.cmd_Prediction.TabIndex = 3
        Me.cmd_Prediction.SetBounds(752, 500, 80, 33)
        Me.Chk_BoldorNormalPrinting.Text = "Bold"
        Me.Chk_BoldorNormalPrinting.Font = New Font("Courier New", 8.25!)
        Me.Chk_BoldorNormalPrinting.TabIndex = 2
        Me.Chk_BoldorNormalPrinting.SetBounds(40, 508, 57, 25)
        Me.Cmd_Cancel.Text = "E&xit"
        Me.Cmd_Cancel.Font = New Font("Courier New", 8.25!)
        Me.Cmd_Cancel.TabIndex = 0
        Me.Cmd_Cancel.SetBounds(664, 500, 80, 33)
        Me.cmd_Print.Text = "Gen"
        Me.cmd_Print.Font = New Font("Courier New", 8.25!)
        Me.cmd_Print.TabIndex = 1
        Me.cmd_Print.SetBounds(0, 36, 41, 37)

        Me.RichTextBox1.Font = New Font("Courier New", 8.25!)
        Me.RichTextBox1.BorderStyle = BorderStyle.None
        Me.RichTextBox1.ScrollBars = RichTextBoxScrollBars.Both
        Me.RichTextBox1.DetectUrls = False
        Me.RichTextBox1.RightMargin = 1
        Me.RichTextBox1.TabIndex = 6
        Me.RichTextBox1.SetBounds(48, 36, 1005, 449)

        Me.PrintMatchOnPaper.Text = "Print_Match_Making"
        Me.mnuPrnMatch1page.Text = "Print_Match_1_Page"
        Me.PercentPage.Text = "Print_%_Page"
        menu.Items.AddRange(New ToolStripItem() {Me.PrintMatchOnPaper, Me.mnuPrnMatch1page, Me.PercentPage})

        Me.Controls.AddRange(New Control() {
            menu, Me.cmd_Print, Me.RichTextBox1, Me.Chk_BoldorNormalPrinting, Me.cmdPrnHoroscope,
            Me.Frame1, Me.Cmd_OK, Me.Cmd_Cancel, Me.cmd_Prediction
        })
        Me.MainMenuStrip = menu
        Me.Frame1.ResumeLayout(False)
        Me.ResumeLayout(False)
        Me.PerformLayout()
    End Sub
End Class
