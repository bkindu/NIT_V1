<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Record
    Inherits ThemedForm

    Friend WithEvents cmdExit As Button
    Friend WithEvents Txt_SrNo As TextBox
    Friend WithEvents cmd_OK As Button
    Friend WithEvents cmd_Exit As Button
    Friend WithEvents cmdDelete As Button
    Friend WithEvents Txt_Remarks As TextBox
    Friend WithEvents Txt_Address As TextBox
    Friend WithEvents Txt_DOB As TextBox
    Friend WithEvents Txt_Place As TextBox
    Friend WithEvents Txt_Name As TextBox
    Friend WithEvents Cmb_Record As ComboBox
    Friend WithEvents Lbl_Remarks As Label
    Friend WithEvents Lbl_SrNo As Label
    Friend WithEvents Lbl_Address As Label
    Friend WithEvents Lbl_DOB As Label
    Friend WithEvents Lbl_Place As Label
    Friend WithEvents Lbl_Name As Label

    Private Sub InitializeComponent()
        Me.cmdExit = New Button()
        Me.Txt_SrNo = New TextBox()
        Me.cmd_OK = New Button()
        Me.cmd_Exit = New Button()
        Me.cmdDelete = New Button()
        Me.Txt_Remarks = New TextBox()
        Me.Txt_Address = New TextBox()
        Me.Txt_DOB = New TextBox()
        Me.Txt_Place = New TextBox()
        Me.Txt_Name = New TextBox()
        Me.Cmb_Record = New ComboBox()
        Me.Lbl_Remarks = New Label()
        Me.Lbl_SrNo = New Label()
        Me.Lbl_Address = New Label()
        Me.Lbl_DOB = New Label()
        Me.Lbl_Place = New Label()
        Me.Lbl_Name = New Label()
        Me.SuspendLayout()

        Me.Text = "Search of Record"
        Me.ClientSize = New Size(1307, 518)
        Me.StartPosition = FormStartPosition.WindowsDefaultLocation

        Me.cmdExit.Text = "&Exit"
        Me.cmdExit.SetBounds(664, 96, 64, 33)
        Me.Txt_SrNo.BorderStyle = BorderStyle.None
        Me.Txt_SrNo.SetBounds(121, 115, 145, 19)
        Me.cmd_OK.Text = "&Search"
        Me.cmd_OK.SetBounds(384, 92, 64, 33)
        Me.cmd_Exit.Text = "Send selected &Record"
        Me.cmd_Exit.SetBounds(289, 92, 88, 33)
        Me.cmdDelete.Text = "&Delete Record"
        Me.cmdDelete.SetBounds(456, 92, 80, 33)
        Me.Txt_Remarks.BorderStyle = BorderStyle.None
        Me.Txt_Remarks.SetBounds(121, 93, 145, 19)
        Me.Txt_Address.BorderStyle = BorderStyle.None
        Me.Txt_Address.SetBounds(121, 72, 145, 19)
        Me.Txt_DOB.BorderStyle = BorderStyle.None
        Me.Txt_DOB.SetBounds(121, 3, 145, 19)
        Me.Txt_Place.BorderStyle = BorderStyle.None
        Me.Txt_Place.SetBounds(120, 50, 145, 19)
        Me.Txt_Name.BorderStyle = BorderStyle.None
        Me.Txt_Name.SetBounds(120, 26, 145, 19)
        Me.Cmb_Record.DropDownStyle = ComboBoxStyle.Simple
        Me.Cmb_Record.Text = "RECORDS"
        Me.Cmb_Record.SetBounds(8, 136, 1289, 350)
        Me.Lbl_Remarks.Text = "History/Remarks"
        Me.Lbl_Remarks.SetBounds(17, 90, 93, 17)
        Me.Lbl_SrNo.Text = "Serial No. of Record"
        Me.Lbl_SrNo.SetBounds(17, 108, 93, 33)
        Me.Lbl_Address.Text = "Ref./Address"
        Me.Lbl_Address.SetBounds(17, 70, 93, 17)
        Me.Lbl_DOB.Text = "Date"
        Me.Lbl_DOB.SetBounds(17, 3, 93, 17)
        Me.Lbl_Place.Text = "Place"
        Me.Lbl_Place.SetBounds(17, 50, 93, 17)
        Me.Lbl_Name.Text = "Name"
        Me.Lbl_Name.SetBounds(17, 26, 93, 17)

        Me.Controls.AddRange(New Control() {
            Me.Lbl_DOB, Me.Txt_DOB, Me.Lbl_Name, Me.Txt_Name, Me.Lbl_Place, Me.Txt_Place,
            Me.Lbl_Address, Me.Txt_Address, Me.Lbl_Remarks, Me.Txt_Remarks, Me.Lbl_SrNo, Me.Txt_SrNo,
            Me.cmd_Exit, Me.cmd_OK, Me.cmdDelete, Me.cmdExit, Me.Cmb_Record
        })
        Me.ResumeLayout(False)
        Me.PerformLayout()
    End Sub
End Class
