<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Palmistry
    Inherits ThemedForm

    Friend WithEvents cmdRefill_PrvSelectedListItems As Button
    Friend WithEvents Frame1 As GroupBox
    Friend WithEvents Opt_Langu_H As RadioButton
    Friend WithEvents Opt_Langu_P As RadioButton
    Friend WithEvents Opt_Langu_E As RadioButton
    Friend WithEvents RichTextBox1 As RichTextBox
    Friend WithEvents cmbLucky As ComboBox
    Friend WithEvents cmbRemedy As ComboBox
    Friend WithEvents cmbMount As ComboBox
    Friend WithEvents Cmd_Print As Button
    Friend WithEvents Cmd_OK As Button
    Friend WithEvents Cmd_Cancel As Button
    Friend WithEvents lstboxPalm As ListBox
    Friend WithEvents Label1 As Label

    Private Sub InitializeComponent()
        Me.cmdRefill_PrvSelectedListItems = New Button()
        Me.Frame1 = New GroupBox()
        Me.Opt_Langu_H = New RadioButton()
        Me.Opt_Langu_P = New RadioButton()
        Me.Opt_Langu_E = New RadioButton()
        Me.RichTextBox1 = New RichTextBox()
        Me.cmbLucky = New ComboBox()
        Me.cmbRemedy = New ComboBox()
        Me.cmbMount = New ComboBox()
        Me.Cmd_Print = New Button()
        Me.Cmd_OK = New Button()
        Me.Cmd_Cancel = New Button()
        Me.lstboxPalm = New ListBox()
        Me.Label1 = New Label()
        Me.Frame1.SuspendLayout()
        Me.SuspendLayout()

        Me.Text = "Palmistry (Hindi & Punjabi)"
        Me.ClientSize = New Size(1294, 664)
        Me.WindowState = FormWindowState.Maximized
        Me.AutoScaleMode = AutoScaleMode.None

        Me.cmdRefill_PrvSelectedListItems.Text = "&Refill Prev.items"
        Me.cmdRefill_PrvSelectedListItems.TabIndex = 13
        Me.cmdRefill_PrvSelectedListItems.SetBounds(8, 392, 41, 49)

        Me.Frame1.Text = "Language"
        Me.Frame1.Font = New Font("Arial Narrow", 8.25!)
        Me.Frame1.TabIndex = 9
        Me.Frame1.SetBounds(0, 32, 53, 97)
        Me.Opt_Langu_H.Text = "Hindi"
        Me.Opt_Langu_H.Font = New Font("Arial Narrow", 8.25!)
        Me.Opt_Langu_H.TabIndex = 12
        Me.Opt_Langu_H.SetBounds(2, 24, 49, 15)
        Me.Opt_Langu_P.Text = "Punjabi"
        Me.Opt_Langu_P.Font = New Font("Arial Narrow", 8.25!)
        Me.Opt_Langu_P.TabIndex = 11
        Me.Opt_Langu_P.SetBounds(2, 48, 49, 17)
        Me.Opt_Langu_E.Text = "English"
        Me.Opt_Langu_E.Font = New Font("Arial Narrow", 8.25!)
        Me.Opt_Langu_E.TabIndex = 10
        Me.Opt_Langu_E.SetBounds(2, 72, 49, 17)
        Me.Frame1.Controls.AddRange(New Control() {Me.Opt_Langu_H, Me.Opt_Langu_P, Me.Opt_Langu_E})

        Me.RichTextBox1.Font = New Font("Courier New", 8.25!)
        Me.RichTextBox1.BorderStyle = BorderStyle.None
        Me.RichTextBox1.ScrollBars = RichTextBoxScrollBars.Both
        Me.RichTextBox1.TabIndex = 8
        Me.RichTextBox1.SetBounds(64, 0, 9, 9)

        Me.cmbLucky.Text = "Lucky"
        Me.cmbLucky.TabIndex = 7
        Me.cmbLucky.SetBounds(0, 328, 57, 21)
        Me.cmbRemedy.Text = "Remedy"
        Me.cmbRemedy.TabIndex = 6
        Me.cmbRemedy.SetBounds(0, 304, 57, 21)
        Me.cmbMount.Text = "Mount"
        Me.cmbMount.TabIndex = 5
        Me.cmbMount.SetBounds(0, 272, 57, 21)
        Me.Cmd_Print.Text = "Prn"
        Me.Cmd_Print.TabIndex = 4
        Me.Cmd_Print.SetBounds(0, 0, 26, 21)
        Me.Cmd_OK.Text = "O&K"
        Me.Cmd_OK.TabIndex = 2
        Me.Cmd_OK.SetBounds(0, 480, 49, 25)
        Me.Cmd_Cancel.Text = "&Cancel"
        Me.Cmd_Cancel.TabIndex = 1
        Me.Cmd_Cancel.SetBounds(8, 448, 41, 25)

        Me.lstboxPalm.Font = New Font("Arial", 9.75!, FontStyle.Bold)
        Me.lstboxPalm.SelectionMode = SelectionMode.MultiSimple
        Me.lstboxPalm.MultiColumn = True
        Me.lstboxPalm.ColumnWidth = 408
        Me.lstboxPalm.TabIndex = 0
        Me.lstboxPalm.SetBounds(64, 8, 1225, 644)

        Me.Label1.Text = "Parvat Upay  Lucky"
        Me.Label1.AutoSize = False
        Me.Label1.TabIndex = 3
        Me.Label1.SetBounds(0, 224, 33, 41)

        Me.Controls.AddRange(New Control() {
            Me.Cmd_Print, Me.Frame1, Me.Label1, Me.cmbMount, Me.cmbRemedy, Me.cmbLucky,
            Me.cmdRefill_PrvSelectedListItems, Me.Cmd_Cancel, Me.Cmd_OK, Me.lstboxPalm, Me.RichTextBox1
        })
        Me.Frame1.ResumeLayout(False)
        Me.ResumeLayout(False)
        Me.PerformLayout()
    End Sub
End Class
