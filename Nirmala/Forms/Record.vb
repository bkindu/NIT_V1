Imports System.Data
Imports Microsoft.Data.SqlClient

' VB6: Record. Search Record_F_Natives and copy one row onto aData_Entry.

Partial Public Class Record
    Private SrNum As Integer
    Private sAddress As String
    Private sRemarks As String
    Private sRecFound As String

    Public Sub New()
        InitializeComponent()
    End Sub

    ' VB6: Cmd_OK_Click. First non-empty box wins: Name, Place, DOB, Address, Remarks, SN.
    Public Sub Cmd_OK_Click(sender As Object, e As EventArgs) Handles cmd_OK.Click
        Dim sBtPlace As String = ""
        Dim sBtDate As String = ""
        Dim sRemarks As String = ""
        Dim sAddress As String = ""
        Dim sBirthTime As String = ""
        Dim sCountry As String = ""
        Cmb_Record.Items.Clear()
        sRecFound = "No"
        If Txt_Name.Text = "" And Txt_Place.Text = "" And Txt_DOB.Text = "" And Txt_Address.Text = "" And Txt_Remarks.Text = "" And Txt_SrNo.Text = "" Then
            MsgBox("Type any information to be searched and redo")
            Exit Sub
        End If

        Dim table As DataTable
        If UCase(Txt_Name.Text) <> "" Then
            sSqlQuery = "SELECT * FROM Record_F_Natives WHERE Native_Name LIKE @q"
            table = modDB.ExecuteQuery(sSqlQuery, New SqlParameter("@q", "%" & UCase(Txt_Name.Text) & "%"))
        ElseIf UCase(Txt_Place.Text) <> "" Then
            sSqlQuery = "SELECT * FROM Record_F_Natives WHERE Birth_Place LIKE @q"
            table = modDB.ExecuteQuery(sSqlQuery, New SqlParameter("@q", "%" & UCase(Txt_Place.Text) & "%"))
        ElseIf Txt_DOB.Text <> "" Then
            sSqlQuery = "SELECT * FROM Record_F_Natives WHERE sBirth_Dt = @q"
            table = modDB.ExecuteQuery(sSqlQuery, New SqlParameter("@q", Txt_DOB.Text))
        ElseIf UCase(Txt_Address.Text) <> "" Then
            sSqlQuery = "SELECT * FROM Record_F_Natives WHERE Addresses LIKE @q"
            table = modDB.ExecuteQuery(sSqlQuery, New SqlParameter("@q", "%" & UCase(Txt_Address.Text) & "%"))
        ElseIf UCase(Txt_Remarks.Text) <> "" Then
            sSqlQuery = "SELECT * FROM Record_F_Natives WHERE Remarks LIKE @q"
            table = modDB.ExecuteQuery(sSqlQuery, New SqlParameter("@q", "%" & UCase(Txt_Remarks.Text) & "%"))
        Else
            sSqlQuery = "SELECT * FROM Record_F_Natives WHERE SN = @q"
            table = modDB.ExecuteQuery(sSqlQuery, New SqlParameter("@q", CInt(Txt_SrNo.Text)))
        End If

        If table.Rows.Count = 0 Then
            sRecFound = "Yes"
            Cmb_Record.Items.Add("There is no such record.")
            Exit Sub
        End If

        For Each row As DataRow In table.Rows
            sNativeName = Nz(row, "Native_Name")
            sBtDate = Nz(row, "sBirth_Dt")
            sBirthTime = Nz(row, "sBirth_Time")
            sBtPlace = Nz(row, "Birth_Place")
            If Not IsDBNull(row("Addresses")) Then sAddress = CStr(row("Addresses"))
            If Not IsDBNull(row("Remarks")) Then sRemarks = CStr(row("Remarks"))
            sCountry = Nz(row, "Country")
            Cmb_Record.Items.Add(row("SN").ToString() & "," & sNativeName & "," & sBtDate & "," & sBirthTime & "," & sBtPlace & "," & sAddress & "," & sRemarks)
        Next
    End Sub

    ' VB6: Cmb_Record_Click. Copies the selected native onto the open aData_Entry form.
    Private Sub Cmb_Record_Click(sender As Object, e As EventArgs) Handles Cmb_Record.SelectionChangeCommitted
        If InStr(Cmb_Record.Text, ",") = 0 Then Exit Sub
        Txt_SrNo.Text = Strings.Left(Cmb_Record.Text, InStr(Cmb_Record.Text, ",") - 1)
        Dim table = modDB.ExecuteQuery(
            "SELECT * FROM Record_F_Natives WHERE SN = @SN",
            New SqlParameter("@SN", CInt(Txt_SrNo.Text)))
        Dim row = table.Rows(0)
        Dim entry = Application.OpenForms.OfType(Of aData_Entry)().First()
        entry.Txt_Name.Text = Nz(row, "Native_Name")
        entry.Txt_FatherName.Text = ""
        sGender = Nz(row, "Gender")
        If sGender = "M" Then
            entry.Opt_Male.Checked = True
        Else
            entry.Opt_Female.Checked = True
        End If
        entry.Txt_Dt.Text = Nz(row, "sBirth_Dt")
        sBirthTime = Nz(row, "sBirth_Time")
        dBirthTime = Val(Strings.Left(sBirthTime, 5))
        sX = Strings.Right(sBirthTime, 2)
        If sX = "PM" Then dBirthTime = dBirthTime + 12
        If dBirthTime >= 12 Then
            entry.Opt_PM.Checked = True
            If Int(dBirthTime) = 12 Then dBirthTime = dBirthTime Else dBirthTime = dBirthTime - 12
            If Int(dBirthTime) = dBirthTime Then Txt = Trim(Str(dBirthTime)) & ".00" Else Txt = Trim(Str(dBirthTime))
            Txt = "00" & Txt & "00"
            Txt = Mid(Txt, InStr(Txt, ".") - 2, 5)
            entry.Txt_Time_Hr.Text = Txt
        Else
            entry.Opt_AM.Checked = True
            If Int(dBirthTime) = 0 Then dBirthTime = dBirthTime + 12
            If Int(dBirthTime) = dBirthTime Then Txt = Trim(Str(dBirthTime)) & ".00" Else Txt = Trim(Str(dBirthTime))
            Txt = "00" & Txt & "00"
            Txt = Mid(Txt, InStr(Txt, ".") - 2, 5)
            entry.Txt_Time_Hr.Text = Txt
        End If
        entry.Txt_SN.Text = Nz(row, "SN")
        entry.Cmb_Place.Text = Place_LaustFocus(Nz(row, "Birth_Place"))
        If Not IsDBNull(row("Addresses")) Then entry.Txt_Reference.Text = CStr(row("Addresses"))
        If Not IsDBNull(row("Remarks")) Then entry.Txt_Remarks.Text = CStr(row("Remarks"))
        cmd_Exit.Visible = True
        cmd_OK.Visible = False
        cmdDelete.Visible = True
    End Sub

    ' VB6: cmdDelete_Click
    Private Sub cmdDelete_Click(sender As Object, e As EventArgs) Handles cmdDelete.Click
        sSqlQuery = "DELETE FROM Record_F_Natives WHERE SN = @SN"
        modDB.ExecuteNonQuery(sSqlQuery, New SqlParameter("@SN", CInt(Txt_SrNo.Text)))
    End Sub

    ' VB6: cmdExit_Click
    Private Sub cmdExit_Click(sender As Object, e As EventArgs) Handles cmdExit.Click
        Me.Close()
    End Sub

    ' VB6: Txt_Name_GotFocus
    Private Sub Txt_Name_GotFocus(sender As Object, e As EventArgs) Handles Txt_Name.GotFocus
        Clear_All_Boxes()
    End Sub

    ' VB6: Txt_Place_GotFocus
    Private Sub Txt_Place_GotFocus(sender As Object, e As EventArgs) Handles Txt_Place.GotFocus
        Clear_All_Boxes()
    End Sub

    ' VB6: Txt_DOB_GotFocus
    Private Sub Txt_DOB_GotFocus(sender As Object, e As EventArgs) Handles Txt_DOB.GotFocus
        Clear_All_Boxes()
    End Sub

    ' VB6: Txt_SrNo_GotFocus
    Private Sub Txt_SrNo_GotFocus(sender As Object, e As EventArgs) Handles Txt_SrNo.GotFocus
        Clear_All_Boxes()
    End Sub

    ' VB6: Txt_Address_GotFocus
    Private Sub Txt_Address_GotFocus(sender As Object, e As EventArgs) Handles Txt_Address.GotFocus
        Clear_All_Boxes()
    End Sub

    ' VB6: Txt_Remarks_GotFocus
    Private Sub Txt_Remarks_GotFocus(sender As Object, e As EventArgs) Handles Txt_Remarks.GotFocus
        Clear_All_Boxes()
    End Sub

    ' VB6: Clear_All_Boxes
    Private Sub Clear_All_Boxes()
        Cmb_Record.Items.Clear()
        Cmb_Record.Text = ""
        cmd_OK.Visible = True
        cmd_Exit.Visible = False
        cmdDelete.Visible = False
        Txt_Name.Text = ""
        Txt_Place.Text = ""
        Txt_DOB.Text = ""
        Txt_Address.Text = ""
        Txt_Remarks.Text = ""
        Txt_SrNo.Text = ""
    End Sub

    ' VB6: cmd_Exit_Click. Unload Me was written twice.
    Private Sub cmd_Exit_Click(sender As Object, e As EventArgs) Handles cmd_Exit.Click
        Me.Close()
    End Sub

    ' VB6: Form_Load
    Private Sub Record_Load(sender As Object, e As EventArgs) Handles Me.Load
        modTheme.ApplyTheme(Me)
        Dim iC As Integer = 0
        Txt_Name.TabIndex = iC : iC += 1
        Txt_DOB.TabIndex = iC : iC += 1
        Txt_Place.TabIndex = iC : iC += 1
        Txt_Address.TabIndex = iC : iC += 1
        Txt_Remarks.TabIndex = iC : iC += 1
        Txt_SrNo.TabIndex = iC : iC += 1
        cmd_OK.TabIndex = iC : iC += 1
        Cmb_Record.TabIndex = iC
        cmd_Exit.Visible = False
        cmdDelete.Visible = False
        Txt_Name.BorderStyle = BorderStyle.None
        Txt_Place.BorderStyle = BorderStyle.None
        Txt_DOB.BorderStyle = BorderStyle.None
        Txt_Address.BorderStyle = BorderStyle.None
        Txt_Remarks.BorderStyle = BorderStyle.None
        Txt_SrNo.BorderStyle = BorderStyle.None
        ArrangeUi()
    End Sub

    Private Sub ArrangeUi()
        Dim stack = PageShell.Mount(Me, "Search of Record", "Enter one or more criteria to search your astrology records.")
        Dim split = PageShell.Split(stack)
        Dim left = split.Controls("PageLeft")
        Dim right = split.Controls("PageRight")
        Dim find = PageShell.CardGrid("")
        Lbl_DOB.Text = "Date"
        Lbl_Address.Text = "Ref. / Address"
        Lbl_Remarks.Text = "History / Remarks"
        Lbl_SrNo.Text = "Serial no."
        Txt_DOB.Width = 320
        Txt_Name.Width = 320
        Txt_Place.Width = 320
        Txt_Address.Width = 320
        Txt_Remarks.Width = 320
        Txt_SrNo.Width = 320
        PageShell.Beside(find, Lbl_DOB, Txt_DOB)
        PageShell.Beside(find, Lbl_Name, Txt_Name)
        PageShell.Beside(find, Lbl_Place, Txt_Place)
        PageShell.Beside(find, Lbl_Address, Txt_Address)
        PageShell.Beside(find, Lbl_Remarks, Txt_Remarks)
        PageShell.Beside(find, Lbl_SrNo, Txt_SrNo)
        PageShell.AddCard(left, find)
        Dim hits = PageShell.CardGrid("")
        Dim hint As New Label() With {.Text = "Results appear here", .ForeColor = Theme.Muted, .AutoSize = True}
        PageShell.Span(hits, hint)
        Cmb_Record.Height = 360
        PageShell.Span(hits, Cmb_Record)
        PageShell.AddCard(right, hits)
        cmd_OK.Text = "Search"
        cmdDelete.Text = "Delete"
        cmdExit.Text = "Exit"
        PageShell.Buttons(Me, cmd_OK, New Button() {cmdDelete, cmdExit}, True)
        PageShell.PaintDanger(cmdDelete)
        Me.CancelButton = cmdExit
    End Sub

    Private Function Nz(row As DataRow, name As String) As String
        If IsDBNull(row(name)) Then Return ""
        Return CStr(row(name))
    End Function
End Class
