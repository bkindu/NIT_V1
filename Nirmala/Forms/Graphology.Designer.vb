<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Graphology
    Inherits ThemedForm

    Friend WithEvents Cmd_Print As Nirmala.Ui.ModernButton
    Friend WithEvents RichTextBox1 As RichTextBox
    Friend WithEvents Cmb_ThinThickWords As ComboBox
    Friend WithEvents Cmb_TerminalOfWords As ComboBox
    Friend WithEvents Cmb_WidthWords As ComboBox
    Friend WithEvents Cmb_LinesSpace As ComboBox
    Friend WithEvents Cmb_LineDirection As ComboBox
    Friend WithEvents Cmb_Lines As ComboBox
    Friend WithEvents Cmb_ZoneDominating As ComboBox
    Friend WithEvents Cmb_Zones As ComboBox
    Friend WithEvents Cmb_Pressure As ComboBox
    Friend WithEvents Cmb_Legibility As ComboBox
    Friend WithEvents Cmb_Regularity As ComboBox
    Friend WithEvents Cmb_Slant As ComboBox
    Friend WithEvents Cmb_Size As ComboBox
    Friend WithEvents Cmb_Margins As ComboBox
    Friend WithEvents Cmd_OK As Nirmala.Ui.ModernButton
    Friend WithEvents Cmb_WidthOfLetters As ComboBox
    Friend WithEvents Cmb_JoiningLetters As ComboBox
    Friend WithEvents Cmb_FormsOfLetters As ComboBox
    Friend WithEvents Cmb_TypeOfLoops As ComboBox
    Friend WithEvents Cmb_LoopUpper As ComboBox
    Friend WithEvents Cmb_LowerLoop As ComboBox
    Friend WithEvents Cmb_Signatures As ComboBox
    Friend WithEvents Cmd_Cancel As Nirmala.Ui.ModernButton
    Friend WithEvents Lbl_Words As Label
    Friend WithEvents Lbl_Lines As Label
    Friend WithEvents Lbl_Writing_in_General As Label
    Friend WithEvents Lbl_Letters As Label
    Friend WithEvents Lbl_Loops As Label
    Friend WithEvents Lbl_Graphology As Label

    Private Sub InitializeComponent()
        Me.Cmd_Print = New Nirmala.Ui.ModernButton()
        Me.RichTextBox1 = New RichTextBox()
        Me.Cmb_ThinThickWords = New ComboBox()
        Me.Cmb_TerminalOfWords = New ComboBox()
        Me.Cmb_WidthWords = New ComboBox()
        Me.Cmb_LinesSpace = New ComboBox()
        Me.Cmb_LineDirection = New ComboBox()
        Me.Cmb_Lines = New ComboBox()
        Me.Cmb_ZoneDominating = New ComboBox()
        Me.Cmb_Zones = New ComboBox()
        Me.Cmb_Pressure = New ComboBox()
        Me.Cmb_Legibility = New ComboBox()
        Me.Cmb_Regularity = New ComboBox()
        Me.Cmb_Slant = New ComboBox()
        Me.Cmb_Size = New ComboBox()
        Me.Cmb_Margins = New ComboBox()
        Me.Cmd_OK = New Nirmala.Ui.ModernButton()
        Me.Cmb_WidthOfLetters = New ComboBox()
        Me.Cmb_JoiningLetters = New ComboBox()
        Me.Cmb_FormsOfLetters = New ComboBox()
        Me.Cmb_TypeOfLoops = New ComboBox()
        Me.Cmb_LoopUpper = New ComboBox()
        Me.Cmb_LowerLoop = New ComboBox()
        Me.Cmb_Signatures = New ComboBox()
        Me.Cmd_Cancel = New Nirmala.Ui.ModernButton()
        Me.Lbl_Words = New Label()
        Me.Lbl_Lines = New Label()
        Me.Lbl_Writing_in_General = New Label()
        Me.Lbl_Letters = New Label()
        Me.Lbl_Loops = New Label()
        Me.Lbl_Graphology = New Label()
        Me.SuspendLayout()

        Me.Text = "Graphology"
        Me.AutoScaleMode = AutoScaleMode.Dpi
        Me.WindowState = FormWindowState.Maximized

        NameCombo(Me.Cmb_Margins, "Margins on Paper while Writing", 13)
        NameCombo(Me.Cmb_Size, "Size of Writing", 14)
        NameCombo(Me.Cmb_Slant, "Slant or Slope of Writing", 15)
        NameCombo(Me.Cmb_Regularity, "Regularity in Writing", 16)
        NameCombo(Me.Cmb_Legibility, "Legibility of Writing", 17)
        NameCombo(Me.Cmb_Pressure, "Pressure while Writing", 18)
        NameCombo(Me.Cmb_Zones, "Zones of Writing", 19)
        NameCombo(Me.Cmb_ZoneDominating, "Dominating Zone", 20)
        NameCombo(Me.Cmb_Lines, "Size of text increasing/decreasing in a line", 21)
        NameCombo(Me.Cmb_LineDirection, "Downward Slope of Lines", 22)
        NameCombo(Me.Cmb_LinesSpace, "Space between Lines", 23)
        NameCombo(Me.Cmb_WidthWords, "Width in Words", 24)
        NameCombo(Me.Cmb_TerminalOfWords, "Terminal of Words", 25)
        NameCombo(Me.Cmb_ThinThickWords, "Thin or Thick Words", 26)
        NameCombo(Me.Cmb_WidthOfLetters, "Width between Letters", 8)
        NameCombo(Me.Cmb_JoiningLetters, "Joining between Letters", 7)
        NameCombo(Me.Cmb_FormsOfLetters, "Forms of Letters", 6)
        NameCombo(Me.Cmb_TypeOfLoops, "Loops  (Upper or Lower part)", 5)
        NameCombo(Me.Cmb_LoopUpper, "Types of Upper Loop", 4)
        NameCombo(Me.Cmb_LowerLoop, "Types of Lower Loop", 3)
        NameCombo(Me.Cmb_Signatures, "(F) SIGNATURES", 2)

        Me.Cmd_OK.Text = "Show reading"
        Me.Cmd_OK.TabIndex = 9
        Me.Cmd_Print.Text = "Print"
        Me.Cmd_Print.TabIndex = 30
        Me.Cmd_Cancel.Text = "Close"
        Me.Cmd_Cancel.TabIndex = 1
        Me.RichTextBox1.TabIndex = 29

        NameLabel(Me.Lbl_Graphology, "Graphology")
        NameLabel(Me.Lbl_Writing_in_General, "Writing in general")
        NameLabel(Me.Lbl_Lines, "Lines")
        NameLabel(Me.Lbl_Words, "Words")
        NameLabel(Me.Lbl_Letters, "Letters")
        NameLabel(Me.Lbl_Loops, "Loops of letters")
        Me.ResumeLayout(False)
    End Sub

    Private Sub NameCombo(cmb As ComboBox, caption As String, tab As Integer)
        cmb.Text = caption
        cmb.TabIndex = tab
    End Sub

    Private Sub NameLabel(lbl As Label, caption As String)
        lbl.Text = caption
        lbl.AutoSize = True
    End Sub
End Class
