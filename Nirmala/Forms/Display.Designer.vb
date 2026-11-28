<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Display
    Inherits ThemedForm

    Friend WithEvents Command1 As Button
    Friend WithEvents Image1 As PictureBox

    Private Sub InitializeComponent()
        Me.Command1 = New Button()
        Me.Image1 = New PictureBox()
        Me.SuspendLayout()

        Me.Text = "Display"
        Me.ClientSize = New Size(850, 729)
        Me.StartPosition = FormStartPosition.WindowsDefaultLocation
        Me.AutoScaleMode = AutoScaleMode.None

        Me.Command1.Text = "Command1"
        Me.Command1.TabIndex = 0
        Me.Command1.SetBounds(80, 0, 145, 17)

        Me.Image1.SizeMode = PictureBoxSizeMode.StretchImage
        Me.Image1.TabIndex = 1
        Me.Image1.SetBounds(24, 24, 791, 107)

        Me.Controls.Add(Me.Command1)
        Me.Controls.Add(Me.Image1)
        Me.ResumeLayout(False)
    End Sub
End Class
