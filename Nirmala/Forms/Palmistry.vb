Imports Microsoft.Data.SqlClient

' VB6: Palmistry. Palm reading. SQL through modDB.

Partial Public Class Palmistry
    Private sDir As String
    Private aslstboxPalm() As String

    Public Sub New()
        InitializeComponent()
        Dim host = Application.OpenForms.OfType(Of mdi_Nirmala)().FirstOrDefault()
        If host IsNot Nothing Then MdiParent = host
    End Sub

    ' VB6: Cmd_OK_Click
    Private Sub Cmd_OK_Click() Handles Cmd_OK.Click
        If Opt_Langu_H.Checked Or Opt_Langu_P.Checked Or Opt_Langu_E.Checked Then
            If Opt_Langu_H.Checked Then
                sFontName = "Kundli"
                sCol = "Reading_H"
            ElseIf Opt_Langu_P.Checked Then
                sFontName = "Asees"
                sCol = "Reading_P"
            ElseIf Opt_Langu_E.Checked Then
                sFontName = "Courier New"
                sCol = "Reading_E"
            End If
        End If
        If sFontName = "Kundli" Then
            sCol = "Reading_H"
        ElseIf sFontName = "Asees" Then
            sCol = "Reading_P"
        ElseIf sFontName = "Courier New" Then
            sCol = "Reading_E"
        Else
            sCol = "Reading_H"
        End If
        SetBoxFont()
        sTxt = ""
        Tx = ""
        iLM = 13
        Tx = Space(iLM) & "******************************************************************"
        tt(Space(iLM) & "*              A TO Z OF ASTROLOGY  UNDER ONE ROOF               *")
        tt(Space(iLM) & "*  NIRMALA ASTROLOGY, 58A, ST-3, SIDHU COLONY, BHADSON ROAD      *")
        tt(Space(iLM) & "*          PATIALA (Ph. 0175-2361787, Cell: 98-55110123)         *")
        tt(Space(iLM) & "*(Get any type of hand-written or computerised horoscope cast. Or*")
        tt(Space(iLM) & "* learn Astrology, Development of Astro-Software.  If birth time *")
        tt(Space(iLM) & "*            unavailable, get life-reading from palm)            *")
        tt(Space(iLM) & "******************************************************************")
        sTxt = "PALM READING OF " & sNativeName & "~"
        tt(Space(CInt(40 - Len(sTxt) / 2)) & sTxt)
        sSqlQuery = "SELECT * FROM Palmistry WHERE Palm_ID = @id"
        tt(Field(sSqlQuery, New SqlParameter("@id", "Intro_Palm")))
        Concatenate_Palm_Reading()
        DevelopedMountLuckyGemRemedy()
        RichTextBox1.Text = Tx
        RichTextBox1.SetBounds(1500 \ 15, 500 \ 15, 11600 \ 15, 6800 \ 15)
        If sFontName = "Courier New" Then
            RichTextBox1.Font = New Font("Courier New", 10.0F)
            sDir = sFilePath & "\Palmistry\English\"
        ElseIf sFontName = "Kundli" Then
            RichTextBox1.Font = New Font("Kundli", 18.0F)
        ElseIf sFontName = "Asees" Then
            RichTextBox1.Font = New Font("Asees", 14.0F)
            sDir = sFilePath & "\Palmistry\Punjabi\"
        End If
        SafeFileClose(1)
        lstboxPalm.Visible = False
        RichTextBox1.Visible = True
        Dim iTotLen4Eng = RichTextBox1.Find("~") + 1
        If iTotLen4Eng < 0 Then iTotLen4Eng = 0
        If iTotLen4Eng > RichTextBox1.TextLength Then iTotLen4Eng = RichTextBox1.TextLength
        RichTextBox1.Select(0, iTotLen4Eng)
        RichTextBox1.SelectionFont = New Font("Courier New", 8.0F, FontStyle.Bold)
        If sFontName <> "Courier New" Then
            Dim rest = RichTextBox1.TextLength - iTotLen4Eng
            If rest < 0 Then rest = 0
            RichTextBox1.Select(iTotLen4Eng, rest)
            RichTextBox1.SelectionIndent = 1250 \ 15
            RichTextBox1.SelectionRightIndent = 1250 \ 15
        End If
        RichTextBox1.Select(0, 0)
        SafeFileClose(1)
        cmbMount.Visible = False
        cmbRemedy.Visible = False
        cmbLucky.Visible = False
        Label1.Visible = False
    End Sub

    ''' <summary>Runs the existing Show reading click.</summary>
    Friend Sub RunFromShell()
        Cmd_OK_Click()
    End Sub

    ''' <summary>Runs the existing Restore list click.</summary>
    Friend Sub RestoreFromShell()
        cmdRefill_PrvSelectedListItems_Click()
    End Sub

    ''' <summary>The reading the last Show reading wrote.</summary>
    Friend Function ReportText() As String
        Return RichTextBox1.Text
    End Function

    ''' <summary>One Palmistry row in the language chosen for the last Show reading.</summary>
    Friend Function Piece(code As String) As String
        If code = "" Then Return ""
        Dim reading = ""
        If TryField("SELECT * FROM Palmistry WHERE Palm_ID = @id", reading, New SqlParameter("@id", code)) Then Return reading
        Return ""
    End Function

    ''' <summary>Mount text from Brg_Reading. Empty when the box is still Mount.</summary>
    Friend Function MountText() As String
        If cmbMount.Text = "" OrElse cmbMount.Text = "Mount" Then Return ""
        Dim reading = ""
        If TryField("SELECT * FROM Brg_Reading WHERE Brg_Name = @name", reading, New SqlParameter("@name", UCase(cmbMount.Text))) Then Return reading
        Return ""
    End Function

    ''' <summary>Remedy text from Upay. Empty when the box is still Remedy.</summary>
    Friend Function RemedyText() As String
        If cmbRemedy.Text = "" OrElse cmbRemedy.Text = "Remedy" Then Return ""
        Dim reading = ""
        If TryField("SELECT * FROM Upay WHERE Upay = @upay", reading, New SqlParameter("@upay", UCase(cmbRemedy.Text))) Then Return reading
        Return ""
    End Function

    ''' <summary>Lucky text from Numerology_Reading. Empty when the box is still Lucky.</summary>
    Friend Function LuckyText() As String
        If cmbLucky.Text = "" OrElse cmbLucky.Text = "Lucky" Then Return ""
        Dim number = CInt(Val(Mid(UCase(cmbLucky.Text), 2)))
        If number = 0 Then Return ""
        Dim reading = ""
        If TryField("SELECT * FROM Numerology_Reading WHERE Num = @num", reading, New SqlParameter("@num", number)) Then Return reading
        Return ""
    End Function

    ' VB6: Concatenate_Palm_Reading
    Public Sub Concatenate_Palm_Reading()
        Dim iX As Integer
        Dim sPaalm As String
        For Z = 0 To lstboxPalm.Items.Count - 1
            sPaalm = CStr(lstboxPalm.Items(Z))
            If lstboxPalm.GetSelected(Z) Then
                Try
                    StorePalm(Z, sPaalm)
                    iX = InStr(sPaalm, "(") + 1
                    iY = InStr(sPaalm, ")")
                    sFileName = Mid(sPaalm, iX, iY - iX)
                    sSqlQuery = "SELECT * FROM Palmistry WHERE Palm_ID = @id"
                    Dim reading = ""
                    If TryField(sSqlQuery, reading, New SqlParameter("@id", sFileName)) Then tt(reading)
                Catch
                End Try
            End If
        Next
        StorePalm(Z, cmbMount.Text)
        StorePalm(Z + 1, cmbRemedy.Text)
        StorePalm(Z + 2, cmbLucky.Text)
    End Sub

    ' VB6: cmdRefill_PrvSelectedListItems_Click
    Private Sub cmdRefill_PrvSelectedListItems_Click() Handles cmdRefill_PrvSelectedListItems.Click
        RichTextBox1.Visible = False
        RichTextBox1.Text = ""
        lstboxPalm.Visible = True
        cmbMount.Visible = True
        cmbRemedy.Visible = True
        cmbLucky.Visible = True
        Label1.Visible = True
        For Z = 0 To lstboxPalm.Items.Count - 1
            If aslstboxPalm(Z) <> "" And aslstboxPalm(Z) = CStr(lstboxPalm.Items(Z)) Then
                lstboxPalm.SetSelected(Z, True)
            End If
        Next
        cmbMount.Text = aslstboxPalm(Z)
        cmbRemedy.Text = aslstboxPalm(Z + 1)
        cmbLucky.Text = aslstboxPalm(Z + 2)
    End Sub

    ' VB6: DevelopedMountLuckyGemRemedy
    Private Sub DevelopedMountLuckyGemRemedy()
        If cmbMount.Text <> "Mount" Then
            sFileName = UCase(cmbMount.Text)
            sSqlQuery = "SELECT * FROM Brg_Reading WHERE Brg_Name = @name"
            tt(Field(sSqlQuery, New SqlParameter("@name", sFileName)))
        End If
        If cmbLucky.Text <> "Lucky" Then
            sFileName = UCase(cmbLucky.Text)
            sFileName = Mid(sFileName, 2)
            sSqlQuery = "SELECT * FROM Numerology_Reading WHERE Num = @num"
            tt(Field(sSqlQuery, New SqlParameter("@num", CInt(Val(sFileName)))))
        End If
        If cmbRemedy.Text <> "Remedy" Then
            sFileName = UCase(cmbRemedy.Text)
            sSqlQuery = "SELECT * FROM Upay WHERE Upay = @upay"
            tt(Field(sSqlQuery, New SqlParameter("@upay", sFileName)))
        End If
    End Sub

    ' VB6: Cmd_Print_Click
    Public Sub Cmd_Print_Click() Handles Cmd_Print.Click
        PrintRTFWithMargins(RichTextBox1, 1, 1, 1, 1)
    End Sub

    ' VB6: Cmd_Cancel_Click
    Public Sub Cmd_Cancel_Click() Handles Cmd_Cancel.Click
        ShowDataEntry()
        Me.Close()
    End Sub

    ' VB6: Form_Load
    Public Sub Form_Load() Handles Me.Load
        modTheme.ApplyTheme(Me)
        For Z = 1 To 56
            Txt = CStr(Choose(Z, "SR", "CN", "MG", "BD", "GR", "SK", "SN", "RH", "KT", "SRCN", "SRMG", "SRBD", "SRGR", "SRSK", "SKSN", "SRRH", "SRKT", "CNMG", "CNBD", "CNGR", "CNSK", "CNSN", "CNRH", "CNKT", "MGBD", "MGGR", "MGSK", "MGSN", "MGRH", "MGKT", "BDGR", "BDSK", "BDSN", "BDRH", "BDKT", "GRSK", "GRSN", "GRRH", "GRKT", "SKSN", "SKRH", "SKKT", "SNRH", "SNKT", "R1", "R2", "R3", "R4", "R5", "R6", "R7", "R8", "R9", "R10", "R11", "R12"))
            cmbMount.Items.Add(Txt)
            If Z <= 9 Then
                Txt = CStr(Choose(Z, "SRU", "CNU", "MGU", "BDU", "GRU", "SKU", "SNU", "RHU", "KTU"))
                cmbRemedy.Items.Add(Txt)
                Txt = CStr(Choose(Z, "N1", "N2", "N3", "N4", "N5", "N6", "N7", "N8", "N9"))
                cmbLucky.Items.Add(Txt)
            End If
        Next
        SafeFileClose(1)
        Dim indexPath = ".\PalmIndex.Txt"
        If Not IO.File.Exists(indexPath) Then indexPath = "d:\NirmlaV2\PalmIndex.Txt"
        If IO.File.Exists(indexPath) Then
            FileOpen(1, indexPath, OpenMode.Input)
            Do While Not EOF(1)
                Txt = LineInput(1)
                lstboxPalm.Items.Add(Txt)
            Loop
            FileClose(1)
        End If
        RichTextBox1.Visible = False
        RichTextBox1.Text = ""
        Txt = ""
        ArrangeUi()
    End Sub

    Private Sub ArrangeUi()
        Dim stack = PageShell.Mount(Me, "Palmistry", "Pick a line from the list, then show the reading.")
        Dim pick = PageShell.CardGrid("Hand")
        lstboxPalm.Height = 160
        PageShell.Span(pick, lstboxPalm)
        PageShell.Span(pick, cmbMount)
        PageShell.Span(pick, cmbRemedy)
        PageShell.Span(pick, cmbLucky)
        PageShell.Span(pick, Frame1)
        PageShell.AddCard(stack, pick)
        Dim reading = PageShell.CardGrid("Reading")
        PageShell.Reading(reading, RichTextBox1)
        PageShell.AddCard(stack, reading)
        Cmd_OK.Text = "Show reading"
        cmdRefill_PrvSelectedListItems.Text = "Restore list"
        Cmd_Print.Text = "Print"
        Cmd_Cancel.Text = "Close"
        PageShell.Buttons(Me, Cmd_OK, New Button() {cmdRefill_PrvSelectedListItems, Cmd_Print, Cmd_Cancel})
        Me.CancelButton = Cmd_Cancel
    End Sub

    Private Sub SetBoxFont()
        Dim size As Single = 8.25F
        If sFontName = "Kundli" Then
            size = 18
        ElseIf sFontName = "Asees" Then
            size = 14
        ElseIf sFontName = "Courier New" Then
            size = 10
        End If
        If sFontName <> "" Then RichTextBox1.Font = New Font(sFontName, size)
    End Sub

    Private Function SafeCol() As String
        If sCol = "Reading_P" Or sCol = "Reading_E" Then Return sCol
        Return "Reading_H"
    End Function

    Private Function Field(sql As String, p As SqlParameter) As String
        Dim table = modDB.ExecuteQuery(sql, p)
        Dim value = table.Rows(0)(SafeCol())
        If IsDBNull(value) Then Return ""
        Return CStr(value)
    End Function

    Private Function TryField(sql As String, ByRef text As String, p As SqlParameter) As Boolean
        Try
            text = Field(sql, p)
            Return True
        Catch
            Return False
        End Try
    End Function

    Private Sub StorePalm(index As Integer, value As String)
        If aslstboxPalm Is Nothing Then
            ReDim aslstboxPalm(index)
        ElseIf index > UBound(aslstboxPalm) Then
            ReDim Preserve aslstboxPalm(index)
        End If
        aslstboxPalm(index) = value
    End Sub

    Private Sub ShowDataEntry()
        Dim entry = Application.OpenForms.OfType(Of aData_Entry)().FirstOrDefault()
        If entry Is Nothing Then
            entry = New aData_Entry()
            entry.MdiParent = Me.MdiParent
        End If
        entry.Show()
    End Sub

    Private Sub SafeFileClose(n As Integer)
        Try
            FileClose(n)
        Catch
        End Try
    End Sub
End Class
