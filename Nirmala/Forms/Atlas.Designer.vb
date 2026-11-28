<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Atlas
    Inherits ThemedForm

    Friend WithEvents cmdDelete As Button
    Friend WithEvents cmdSave As Button
    Friend WithEvents cmdUpdate As Button
    Friend WithEvents cmdEdit As Button
    Friend WithEvents Cmb_Place As ComboBox
    Friend WithEvents tb_Latt As TextBox
    Friend WithEvents tb_Place As TextBox
    Friend WithEvents tb_Long As TextBox
    Friend WithEvents tb_Country As TextBox
    Friend WithEvents tb_TimeZone As TextBox
    Friend WithEvents cb_SumTime As CheckBox
    Friend WithEvents cmdCancel As Button
    Friend WithEvents cmdAddPlace As Button
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents Lbl_Place As Label
    Friend WithEvents Lbl_Latt As Label
    Friend WithEvents Lbl_Long As Label
    Friend WithEvents lbl_TimeZone As Label

    Private Sub InitializeComponent()
        Me.cmdDelete = New Button()
        Me.cmdSave = New Button()
        Me.cmdUpdate = New Button()
        Me.cmdEdit = New Button()
        Me.Cmb_Place = New ComboBox()
        Me.tb_Latt = New TextBox()
        Me.tb_Place = New TextBox()
        Me.tb_Long = New TextBox()
        Me.tb_Country = New TextBox()
        Me.tb_TimeZone = New TextBox()
        Me.cb_SumTime = New CheckBox()
        Me.cmdCancel = New Button()
        Me.cmdAddPlace = New Button()
        Me.Label2 = New Label()
        Me.Label1 = New Label()
        Me.Lbl_Place = New Label()
        Me.Lbl_Latt = New Label()
        Me.Lbl_Long = New Label()
        Me.lbl_TimeZone = New Label()
        Me.SuspendLayout()

        Me.Text = "Latt, Long etc. of Birth Place"
        Me.FormBorderStyle = FormBorderStyle.FixedDialog
        Me.MinimizeBox = False
        Me.MaximizeBox = False
        Me.ShowInTaskbar = False
        Me.ClientSize = New Size(422, 344)
        Me.StartPosition = FormStartPosition.WindowsDefaultLocation

        Me.cmdDelete.Text = "Delete"
        Me.cmdDelete.SetBounds(336, 224, 81, 25)
        Me.cmdSave.Text = "Save New Place"
        Me.cmdSave.SetBounds(288, 312, 129, 25)
        Me.cmdUpdate.Text = "Update Edited Record"
        Me.cmdUpdate.SetBounds(136, 312, 145, 25)
        Me.cmdEdit.Text = "Edit Place"
        Me.cmdEdit.SetBounds(336, 192, 81, 25)

        Me.Cmb_Place.Sorted = True
        Me.Cmb_Place.DropDownStyle = ComboBoxStyle.DropDown
        Me.Cmb_Place.DropDownHeight = 103
        Me.Cmb_Place.Text = "PATIALA,INDIA,30.19,76.24,5.30,N"
        Me.Cmb_Place.SetBounds(88, 16, 324, 24)

        Me.tb_Latt.Text = "30.19"
        Me.tb_Latt.SetBounds(88, 192, 73, 20)
        Me.tb_Place.Text = "PATIALA"
        Me.tb_Place.SetBounds(88, 160, 118, 24)
        Me.tb_Long.Text = "76.24"
        Me.tb_Long.SetBounds(88, 219, 73, 20)
        Me.tb_Country.Text = "INDIA"
        Me.tb_Country.SetBounds(213, 160, 118, 24)
        Me.tb_TimeZone.Text = "00.00"
        Me.tb_TimeZone.SetBounds(88, 248, 73, 20)
        Me.cb_SumTime.Text = "Summer Time"
        Me.cb_SumTime.SetBounds(88, 272, 120, 20)
        Me.cmdCancel.Text = "Cancel"
        Me.cmdCancel.SetBounds(336, 256, 81, 25)
        Me.cmdAddPlace.Text = "Add Place"
        Me.cmdAddPlace.SetBounds(336, 160, 81, 25)

        Me.Label2.Text = "Write minus sign for South Latt. or West Long."
        Me.Label2.BackColor = Color.FromArgb(255, 192, 192)
        Me.Label2.SetBounds(168, 192, 81, 49)
        Me.Label1.Text = "Place"
        Me.Label1.SetBounds(16, 16, 73, 16)
        Me.Lbl_Place.Text = "Place"
        Me.Lbl_Place.SetBounds(8, 165, 73, 17)
        Me.Lbl_Latt.Text = "Latitude"
        Me.Lbl_Latt.SetBounds(8, 194, 73, 17)
        Me.Lbl_Long.Text = "Longitude"
        Me.Lbl_Long.SetBounds(8, 221, 73, 17)
        Me.lbl_TimeZone.Text = "Time Zone"
        Me.lbl_TimeZone.SetBounds(8, 248, 73, 17)

        Me.Controls.AddRange(New Control() {
            Me.Label1, Me.Cmb_Place, Me.cmdAddPlace, Me.Lbl_Place, Me.tb_Place, Me.tb_Country,
            Me.cmdEdit, Me.Lbl_Latt, Me.tb_Latt, Me.Label2, Me.cmdDelete, Me.Lbl_Long, Me.tb_Long,
            Me.lbl_TimeZone, Me.tb_TimeZone, Me.cb_SumTime, Me.cmdCancel, Me.cmdUpdate, Me.cmdSave
        })
        Me.ResumeLayout(False)
        Me.PerformLayout()
    End Sub
End Class
