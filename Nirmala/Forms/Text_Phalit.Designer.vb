<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Text_Phalit
    Inherits ThemedForm

    Friend WithEvents Txt_Kundhi_From As TextBox
    Friend WithEvents Txt_Kundhi_To As TextBox
    Friend WithEvents cmd_Prediction As Button
    Friend WithEvents Frame2 As GroupBox
    Friend WithEvents opt_Gems As RadioButton
    Friend WithEvents opt_Kundali As RadioButton
    Friend WithEvents opt_YogPhal As RadioButton
    Friend WithEvents opt_SadeSati As RadioButton
    Friend WithEvents Opt_GocharMoon As RadioButton
    Friend WithEvents opt_NakPhal As RadioButton
    Friend WithEvents opt_PastBirth As RadioButton
    Friend WithEvents opt_GocharPhal As RadioButton
    Friend WithEvents opt_GocharKundhi As RadioButton
    Friend WithEvents opt_DashaPhal As RadioButton
    Friend WithEvents opt_Remedy As RadioButton
    Friend WithEvents opt_Numerology As RadioButton
    Friend WithEvents opt_BhavPhal As RadioButton
    Friend WithEvents opt_Reading As RadioButton
    Friend WithEvents opt_Sketch As RadioButton
    Friend WithEvents opt_Rashi As RadioButton
    Friend WithEvents Frame1 As GroupBox
    Friend WithEvents Opt_Langu_E As RadioButton
    Friend WithEvents Opt_Langu_P As RadioButton
    Friend WithEvents Opt_Langu_H As RadioButton
    Friend WithEvents Txt_RashiPhal As TextBox
    Friend WithEvents Chk_Max_Phaladesh As CheckBox
    Friend WithEvents RichTextBox1 As RichTextBox
    Friend WithEvents Cmd_Cancel As Button
    Friend WithEvents Cmd_Print As Button
    Friend WithEvents lbl_GocharKundhi As Label
    Friend WithEvents Lbl_Rashi As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents MnuPrint As ToolStripMenuItem

    Private Sub InitializeComponent()
        Me.Txt_Kundhi_From = New TextBox()
        Me.Txt_Kundhi_To = New TextBox()
        Me.cmd_Prediction = New Button()
        Me.Frame2 = New GroupBox()
        Me.opt_Gems = New RadioButton()
        Me.opt_Kundali = New RadioButton()
        Me.opt_YogPhal = New RadioButton()
        Me.opt_SadeSati = New RadioButton()
        Me.Opt_GocharMoon = New RadioButton()
        Me.opt_NakPhal = New RadioButton()
        Me.opt_PastBirth = New RadioButton()
        Me.opt_GocharPhal = New RadioButton()
        Me.opt_GocharKundhi = New RadioButton()
        Me.opt_DashaPhal = New RadioButton()
        Me.opt_Remedy = New RadioButton()
        Me.opt_Numerology = New RadioButton()
        Me.opt_BhavPhal = New RadioButton()
        Me.opt_Reading = New RadioButton()
        Me.opt_Sketch = New RadioButton()
        Me.opt_Rashi = New RadioButton()
        Me.Frame1 = New GroupBox()
        Me.Opt_Langu_E = New RadioButton()
        Me.Opt_Langu_P = New RadioButton()
        Me.Opt_Langu_H = New RadioButton()
        Me.Txt_RashiPhal = New TextBox()
        Me.Chk_Max_Phaladesh = New CheckBox()
        Me.RichTextBox1 = New RichTextBox()
        Me.Cmd_Cancel = New Button()
        Me.Cmd_Print = New Button()
        Me.lbl_GocharKundhi = New Label()
        Me.Lbl_Rashi = New Label()
        Me.Label3 = New Label()
        Me.Label4 = New Label()
        Me.Label2 = New Label()
        Me.Label1 = New Label()
        Me.MnuPrint = New ToolStripMenuItem()
        Dim menu As New MenuStrip()
        Me.Frame2.SuspendLayout()
        Me.Frame1.SuspendLayout()
        Me.SuspendLayout()

        Me.Text = "Text Phalit"
        Me.Font = New Font("Courier New", 8.25!)
        Me.ClientSize = New Size(792, 519)
        Me.WindowState = FormWindowState.Maximized

        Me.Txt_Kundhi_From.TextAlign = HorizontalAlignment.Center
        Me.Txt_Kundhi_From.Text = "1990"
        Me.Txt_Kundhi_From.SetBounds(672, 88, 37, 19)
        Me.Txt_Kundhi_To.TextAlign = HorizontalAlignment.Center
        Me.Txt_Kundhi_To.Text = "2060"
        Me.Txt_Kundhi_To.SetBounds(712, 88, 37, 19)
        Me.cmd_Prediction.Text = "P&rediction"
        Me.cmd_Prediction.Font = New Font("Arial", 8.25!)
        Me.cmd_Prediction.SetBounds(752, 384, 40, 33)
        Me.Cmd_Cancel.Text = "E&xit"
        Me.Cmd_Cancel.Font = New Font("Arial", 8.25!)
        Me.Cmd_Cancel.SetBounds(752, 432, 40, 25)
        Me.Cmd_Print.SetBounds(15, 3, 26, 21)
        Me.Cmd_Print.Text = "Prn"

        Me.Frame2.SetBounds(8, 456, 779, 60)
        AddOpt(Me.opt_Kundali, "Janam Kundali", 40, 8)
        AddOpt(Me.opt_Rashi, "Rashi Name", 144, 8)
        AddOpt(Me.opt_Sketch, "Life Script", 232, 8)
        AddOpt(Me.opt_Reading, "Life Reading", 320, 8)
        AddOpt(Me.opt_BhavPhal, "Bhav Phal", 408, 8)
        AddOpt(Me.opt_Numerology, "Numerology", 496, 8)
        AddOpt(Me.opt_Remedy, "Remedy", 584, 8)
        AddOpt(Me.opt_DashaPhal, "Dasha Phal", 672, 8)
        AddOpt(Me.opt_Gems, "Gems", 40, 30)
        AddOpt(Me.opt_YogPhal, "Yog Phal", 144, 30)
        AddOpt(Me.opt_SadeSati, "Sade-Sati", 232, 30)
        AddOpt(Me.Opt_GocharMoon, "Gochar Moon", 320, 30)
        AddOpt(Me.opt_NakPhal, "Nak Phal", 408, 30)
        AddOpt(Me.opt_PastBirth, "Past Birth", 496, 30)
        AddOpt(Me.opt_GocharPhal, "Gochar Phal", 584, 30)
        AddOpt(Me.opt_GocharKundhi, "Gochar Kundhi", 672, 30)
        Me.Frame2.Controls.AddRange(New Control() {
            Me.opt_Kundali, Me.opt_Rashi, Me.opt_Sketch, Me.opt_Reading, Me.opt_BhavPhal,
            Me.opt_Numerology, Me.opt_Remedy, Me.opt_DashaPhal, Me.opt_Gems, Me.opt_YogPhal,
            Me.opt_SadeSati, Me.Opt_GocharMoon, Me.opt_NakPhal, Me.opt_PastBirth,
            Me.opt_GocharPhal, Me.opt_GocharKundhi
        })

        Me.Frame1.Text = "Language"
        Me.Frame1.SetBounds(0, 24, 53, 97)
        Me.Opt_Langu_H.Text = "Hindi"
        Me.Opt_Langu_H.Checked = True
        Me.Opt_Langu_H.SetBounds(2, 24, 49, 15)
        Me.Opt_Langu_P.Text = "Punjabi"
        Me.Opt_Langu_P.SetBounds(2, 48, 49, 17)
        Me.Opt_Langu_E.Text = "English"
        Me.Opt_Langu_E.SetBounds(2, 72, 49, 17)
        Me.Frame1.Controls.AddRange(New Control() {Me.Opt_Langu_H, Me.Opt_Langu_P, Me.Opt_Langu_E})

        Me.Txt_RashiPhal.TextAlign = HorizontalAlignment.Center
        Me.Txt_RashiPhal.SetBounds(293, 90, 65, 21)
        Me.Chk_Max_Phaladesh.SetBounds(241, 96, 16, 18)
        Me.RichTextBox1.BorderStyle = BorderStyle.None
        Me.RichTextBox1.ScrollBars = RichTextBoxScrollBars.Both
        Me.RichTextBox1.SetBounds(48, 120, 705, 337)
        Me.lbl_GocharKundhi.Text = "Gochar Kundhi From-To"
        Me.lbl_GocharKundhi.TextAlign = ContentAlignment.MiddleCenter
        Me.lbl_GocharKundhi.SetBounds(544, 88, 121, 21)
        Me.Lbl_Rashi.Text = "Code"
        Me.Lbl_Rashi.TextAlign = ContentAlignment.MiddleCenter
        Me.Lbl_Rashi.SetBounds(57, 90, 65, 21)
        Me.Label3.Text = "(+)"
        Me.Label3.TextAlign = ContentAlignment.MiddleCenter
        Me.Label3.SetBounds(57, 25, 65, 21)
        Me.Label4.Text = "(-)"
        Me.Label4.TextAlign = ContentAlignment.MiddleCenter
        Me.Label4.SetBounds(57, 58, 65, 21)
        Me.Label2.Text = "Max Results"
        Me.Label2.TextAlign = ContentAlignment.MiddleCenter
        Me.Label2.SetBounds(138, 90, 65, 21)
        Me.Label1.Text = "JUDGEMENT OF HOROSCOPE"
        Me.Label1.Font = New Font("Arial", 12.0!, FontStyle.Bold)
        Me.Label1.SetBounds(304, 0, 241, 25)
        Me.MnuPrint.Text = "Print following Text"
        menu.Items.Add(Me.MnuPrint)

        Me.Controls.AddRange(New Control() {
            Me.Label1, Me.Cmd_Print, Me.Frame1, Me.Label3, Me.Label4, Me.Label2, Me.Lbl_Rashi,
            Me.Chk_Max_Phaladesh, Me.Txt_RashiPhal, Me.lbl_GocharKundhi, Me.Txt_Kundhi_From, Me.Txt_Kundhi_To,
            Me.RichTextBox1, Me.cmd_Prediction, Me.Cmd_Cancel, Me.Frame2, menu
        })
        Me.MainMenuStrip = menu
        Me.Frame2.ResumeLayout(False)
        Me.Frame1.ResumeLayout(False)
        Me.ResumeLayout(False)
        Me.PerformLayout()
    End Sub

    Private Sub AddOpt(opt As RadioButton, caption As String, x As Integer, y As Integer)
        opt.Text = caption
        opt.Font = New Font("Arial Narrow", 8.25!)
        opt.SetBounds(x, y, 81, 25)
    End Sub
End Class
