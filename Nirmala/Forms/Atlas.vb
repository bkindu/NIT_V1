Imports Microsoft.Data.SqlClient

' VB6: Atlas. MDI child. Place editor.

Partial Public Class Atlas
    Private cCtrl As Control
    Private sLatt As String
    Private sLong As String
    Private loading As Boolean

    Public Sub New()
        InitializeComponent()
    End Sub

    ' VB6: FillTextBoxes
    Public Sub FillTextBoxes()
        Dim asPlace() As String = Split(Cmb_Place.Text, ",")
        tb_Place.Text = asPlace(0)
        tb_Country.Text = asPlace(1)
        tb_Latt.Text = asPlace(2)
        tb_Long.Text = asPlace(3)
        tb_TimeZone.Text = asPlace(4)
        If asPlace(5) = "N" Then
            cb_SumTime.Checked = False
        Else
            cb_SumTime.Checked = True
        End If
    End Sub

    ' VB6: cmdCancel_Click
    Private Sub cmdCancel_Click(sender As Object, e As EventArgs) Handles cmdCancel.Click
        Me.Close()
    End Sub

    ' VB6: cmdDelete_Click. Deletes every Place row with this name.
    Private Sub cmdDelete_Click(sender As Object, e As EventArgs) Handles cmdDelete.Click
        Dim iResult As Integer
        iResult = MsgBox("Are you sure to delete this record", vbYesNo + vbExclamation)
        If iResult = 6 Then
        ElseIf iResult = 7 Then
            Exit Sub
        End If
        modDB.ExecuteNonQuery(
            "DELETE FROM Place WHERE Place = @Place",
            New SqlParameter("@Place", tb_Place.Text))
        FillPlacesInCombo("Atlas")
        FillTextBoxes()
    End Sub

    ' VB6: cmdEdit_Click
    Private Sub cmdEdit_Click(sender As Object, e As EventArgs) Handles cmdEdit.Click
        EnableEditors(Theme.Surface)
        cmdUpdate.Visible = True
        cmdSave.Visible = False
    End Sub

    ' VB6: cmdAddPlace_Click
    Private Sub cmdAddPlace_Click(sender As Object, e As EventArgs) Handles cmdAddPlace.Click
        EnableEditors(Theme.Surface)
        cmdSave.Visible = True
        cmdUpdate.Visible = False
    End Sub

    ' VB6: cmdSave_Click. sSummerTime is assigned twice; the second assignment wins.
    Private Sub cmdSave_Click(sender As Object, e As EventArgs) Handles cmdSave.Click
        If cb_SumTime.Checked = True Then
            sSummerTime = "Y"
        Else
            sSummerTime = "N"
        End If
        If cb_SumTime.Checked = False Then
            sSummerTime = "N"
        Else
            sSummerTime = "Y"
        End If
        modDB.ExecuteNonQuery(
            "INSERT INTO Place ([Place], [Country], [Latt], [Long], [TimeZone], [SMTCorr]) " &
            "VALUES (@Place, @Country, @Latt, @Long, @TimeZone, @SMTCorr)",
            New SqlParameter("@Place", tb_Place.Text),
            New SqlParameter("@Country", tb_Country.Text),
            New SqlParameter("@Latt", CDbl(tb_Latt.Text)),
            New SqlParameter("@Long", CDbl(tb_Long.Text)),
            New SqlParameter("@TimeZone", tb_TimeZone.Text),
            New SqlParameter("@SMTCorr", sSummerTime))
        FillPlacesInCombo("Atlas")
        cmdAddPlace.Visible = True
        cmdSave.Visible = False
        FillTextBoxes()
    End Sub

    ' VB6: cmdUpdate_Click. WHERE uses the text box, so renaming the place updates zero rows.
    Private Sub cmdUpdate_Click(sender As Object, e As EventArgs) Handles cmdUpdate.Click
        Dim strSQL As String
        If cb_SumTime.Checked Then
            sSummerTime = "Y"
        Else
            sSummerTime = "N"
        End If
        strSQL = "UPDATE Place SET Place = @Place, Country = @Country, Latt = @Latt, [Long] = @Long, TimeZone = @TimeZone, SMTCorr = @SMTCorr WHERE Place = @Place"
        modDB.ExecuteNonQuery(strSQL,
            New SqlParameter("@Place", tb_Place.Text),
            New SqlParameter("@Country", tb_Country.Text),
            New SqlParameter("@Latt", CDbl(tb_Latt.Text)),
            New SqlParameter("@Long", CDbl(tb_Long.Text)),
            New SqlParameter("@TimeZone", tb_TimeZone.Text),
            New SqlParameter("@SMTCorr", sSummerTime))
        FillPlacesInCombo("Atlas")
        FillTextBoxes()
    End Sub

    ' VB6: tb_Place_GotFocus
    Private Sub tb_Place_GotFocus(sender As Object, e As EventArgs) Handles tb_Place.GotFocus
        tb_Place.SelectionStart = 0
        tb_Place.SelectionLength = Len(tb_Place.Text)
    End Sub

    ' VB6: tb_Country_GotFocus
    Private Sub tb_Country_GotFocus(sender As Object, e As EventArgs) Handles tb_Country.GotFocus
        tb_Country.SelectionStart = 0
        tb_Country.SelectionLength = Len(tb_Country.Text)
    End Sub

    ' VB6: tb_Latt_GotFocus
    Private Sub tb_Latt_GotFocus(sender As Object, e As EventArgs) Handles tb_Latt.GotFocus
        tb_Latt.SelectionStart = 0
        tb_Latt.SelectionLength = Len(tb_Latt.Text)
    End Sub

    ' VB6: tb_Long_GotFocus
    Private Sub tb_Long_GotFocus(sender As Object, e As EventArgs) Handles tb_Long.GotFocus
        tb_Long.SelectionStart = 0
        tb_Long.SelectionLength = Len(tb_Long.Text)
    End Sub

    ' VB6: tb_Long_LostFocus
    Private Sub tb_Long_LostFocus(sender As Object, e As EventArgs) Handles tb_Long.LostFocus
        dLong = CDbl(tb_Long.Text)
        dX = Int(Math.Abs(dLong) / 15 + 0.5)
        If dLong < 0 Then dX = dX * -1
        MsgBox("Approximate Time Zone is " & Format_RA(FNDM(dX)))
    End Sub

    ' VB6: tb_TimeZone_GotFocus
    Private Sub tb_TimeZone_GotFocus(sender As Object, e As EventArgs) Handles tb_TimeZone.GotFocus
        tb_TimeZone.SelectionStart = 0
        tb_TimeZone.SelectionLength = Len(tb_TimeZone.Text)
    End Sub

    ' VB6: CancelButton_Click. No CancelButton control exists on the form.
    Private Sub CancelButton_Click()
        Me.Close()
    End Sub

    ' VB6: Cmb_Place_Click
    Private Sub Cmb_Place_SelectedIndexChanged(sender As Object, e As EventArgs) Handles Cmb_Place.SelectedIndexChanged
        If loading Then Exit Sub
        FillTextBoxes()
    End Sub

    ' VB6: Form_Load
    Private Sub Atlas_Load(sender As Object, e As EventArgs) Handles Me.Load
        loading = True
        modTheme.ApplyTheme(Me)
        cmdSave.Visible = False
        cmdUpdate.Visible = False
        FillPlacesInCombo("Atlas")
        PageShell.EachControl(Me, AddressOf LockEditor)
        tb_Latt.Text = "30.19"
        tb_Long.Text = "76.25"
        tb_TimeZone.Text = "5.3"
        cb_SumTime.Checked = False
        Dim iC As Integer = 1
        tb_Place.TabIndex = iC : iC += 1
        tb_Country.TabIndex = iC : iC += 1
        tb_Latt.TabIndex = iC : iC += 1
        tb_Long.TabIndex = iC : iC += 1
        tb_TimeZone.TabIndex = iC : iC += 1
        cb_SumTime.TabIndex = iC
        loading = False
        ArrangeUi()
    End Sub

    Private Sub LockEditor(c As Control)
        If TypeOf c Is TextBox OrElse TypeOf c Is RadioButton OrElse TypeOf c Is CheckBox Then
            c.BackColor = Theme.Line
            c.Enabled = False
        End If
    End Sub

    Private Sub ArrangeUi()
        Dim stack = PageShell.Mount(Me, "Places", "Add, edit or delete a place used for birth charts.")
        Dim place = PageShell.CardGrid("Place")
        PageShell.Span(place, Cmb_Place)
        PageShell.Field(place, Lbl_Place, tb_Place)
        PageShell.Field(place, Label1, tb_Country)
        PageShell.Field(place, Lbl_Latt, tb_Latt)
        PageShell.Field(place, Lbl_Long, tb_Long)
        PageShell.Field(place, lbl_TimeZone, tb_TimeZone)
        PageShell.Span(place, cb_SumTime)
        PageShell.AddCard(stack, place)
        cmdAddPlace.Text = "Add"
        cmdEdit.Text = "Edit"
        cmdSave.Text = "Save"
        cmdUpdate.Text = "Update"
        cmdDelete.Text = "Delete"
        cmdCancel.Text = "Close"
        PageShell.Buttons(Me, cmdSave, New Button() {cmdAddPlace, cmdEdit, cmdUpdate, cmdDelete, cmdCancel})
        PageShell.PaintDanger(cmdDelete)
        Me.CancelButton = cmdCancel
    End Sub

    Private Sub EnableEditors(back As Color)
        PageShell.EachControl(Me, Sub(c As Control)
                                       If TypeOf c Is TextBox OrElse TypeOf c Is RadioButton OrElse TypeOf c Is CheckBox Then
                                           c.BackColor = back
                                           c.Enabled = True
                                       End If
                                   End Sub)
    End Sub
End Class
