' VB6: sBioRhythms.bas
Public Module sBioRhythms
Dim sPageTitle As String = ""
Dim dJD_Current As Double, lJD As Double, lDIF As Double
Dim dPhysical_Cycle As Double, dEmotional_Cycle As Double, dIntellectual_Cycle As Double
Dim sAsc As String = "", sDes As String = "", Tx_Asc As String = "", Tx_Des As String = ""
Dim sEmoCyDt As String = "", sIntCyDt As String = "", sPhyCyDt As String = ""
Public Sub BioRhythms()
    'BIORHYTHMS
    'PURPOSE: Calculate & Display Bio-Rhythms
    'INPUT: Date of birth (as dJDF)
    'Note: See page 64-68 of Martand Panchang 1999-2000
    '(Originally coded around 10.11.1997  07:00 HRS)
    '                Converted from GWBASIC to VB6
    '                Updated in VB.net on 11-May-2011, 1300 hours.
    'Converted into ASP.net 25-Jan-2012, 8-Mar-2012
    'Logic: 16 cycles calculated & printed using Loop
    'Again Edited into VB6 during Mar-2013
    '----------------------------------------
    Try : FileClose(1) : Catch : End Try
    FileOpen(1, ".\Text_Ganit.Txt", OpenMode.Output)
    'dtBirth = #3/5/1945# 'Solved example at Page 66 in Martand Panchang 1999-2000
    dJDF = DT2JD(dtBirth)
    dJDF = DT2JD(dtBirth)
    dJD_Current = DT2JD(Now)
    lJD = CLng(Math.Round(DT2JD(Now) - 1, 0))
    lDIF = CLng(Math.Round(dJD_Current - dJDF, 0))   'made lJD=0 for math purposes
    dPhysical_Cycle = lDIF Mod 23
    dPhysical_Cycle = dJD_Current + (23 - dPhysical_Cycle)
    dEmotional_Cycle = lDIF Mod 28
    dEmotional_Cycle = dJD_Current + (28 - dEmotional_Cycle)
    dIntellectual_Cycle = lDIF Mod 33
    dIntellectual_Cycle = dJD_Current + (33 - dIntellectual_Cycle)
    '-------------------------------------------------------------------------
    iDescM = 16: iSp = 18: iLnl = 80
    sAsc = "Asc. "
    sDes = "Desc."
    Tx = "": Tx_Asc = ""
    Tx = Print_Page_Title("PHYSICAL CYCLE")
    '---------------------------------------
    For Z = 1 To 16
        dPhysical_Cycle = dPhysical_Cycle + 1
        lJD = dPhysical_Cycle
        sPhyCyDt = JD2DT(dPhysical_Cycle)
        Tx_Asc = Tx_Asc & Qr(sPhyCyDt, iSp)
        dPhysical_Cycle = dPhysical_Cycle + 9
        lJD = dPhysical_Cycle
        Tx_Asc = Tx_Asc & Qr(sPhyCyDt, iSp)
        dPhysical_Cycle = dPhysical_Cycle + 1
        lJD = dPhysical_Cycle
        sPhyCyDt = JD2DT(dPhysical_Cycle)
        Tx_Asc = Tx_Asc & Qr(sPhyCyDt, iSp)
        dPhysical_Cycle = dPhysical_Cycle + 1
        lJD = dPhysical_Cycle
        sPhyCyDt = JD2DT(dPhysical_Cycle)
        Tx_Asc = Tx_Asc & Qr(sPhyCyDt, iSp)
        'Des.
        dPhysical_Cycle = dPhysical_Cycle + 1
        lJD = dPhysical_Cycle
        sPhyCyDt = JD2DT(dPhysical_Cycle)
        Tx_Des = Qr(sPhyCyDt, iSp)
        dPhysical_Cycle = dPhysical_Cycle + 9
        lJD = dPhysical_Cycle
        sPhyCyDt = JD2DT(dPhysical_Cycle)
        Tx_Des = Tx_Des & Qr(sPhyCyDt, iSp)
        dPhysical_Cycle = dPhysical_Cycle + 1
        lJD = dPhysical_Cycle
        sPhyCyDt = JD2DT(dPhysical_Cycle)
        Tx_Des = Tx_Des & Qr(sPhyCyDt, iSp)
        Tx = Tx & vbCrLf & Ql(sAsc, iSp - 10) & Tx_Asc & vbCrLf
        Tx = Tx & vbCrLf & Ql(sDes, iSp - 10) & Tx_Des & vbCrLf
        Tx_Des = "": Tx_Asc = ""
    Next Z
    Tx = Tx & Chr(12)
    '---------------------------------------------------------
    Call Print_Page_Title("EMOTIONAL CYCLE")
    '---------------------------------------
    Tx_Asc = ""
    For Z = 1 To 12
        dEmotional_Cycle = dEmotional_Cycle + 1
        lJD = dEmotional_Cycle
        sEmoCyDt = JD2DT(dEmotional_Cycle)
        Tx_Asc = Qr(sEmoCyDt, iSp)
        dEmotional_Cycle = dEmotional_Cycle + 9
        lJD = dEmotional_Cycle: sEmoCyDt = JD2DT(dEmotional_Cycle)
        Tx_Asc = Tx_Asc & Qr(sEmoCyDt, iSp)
        dEmotional_Cycle = dEmotional_Cycle + 1
        lJD = dEmotional_Cycle
        sEmoCyDt = JD2DT(dEmotional_Cycle)
        Tx_Asc = Tx_Asc & Qr(sEmoCyDt, iSp)
        dEmotional_Cycle = dEmotional_Cycle + 1
        lJD = dEmotional_Cycle
        sEmoCyDt = JD2DT(dEmotional_Cycle)
        Tx_Asc = Tx_Asc & Qr(sEmoCyDt, iSp)
        dEmotional_Cycle = dEmotional_Cycle + 1
        lJD = dEmotional_Cycle
        sEmoCyDt = JD2DT(dEmotional_Cycle)
        Tx_Des = Qr(sEmoCyDt, iSp)
        dEmotional_Cycle = dEmotional_Cycle + 9
        lJD = dEmotional_Cycle
        sEmoCyDt = JD2DT(dEmotional_Cycle)
        Tx_Des = Tx_Des & Qr(sEmoCyDt, iSp)
        dEmotional_Cycle = dEmotional_Cycle + 1
        lJD = dEmotional_Cycle
        sEmoCyDt = JD2DT(dEmotional_Cycle)
        Tx_Des = Tx_Des & Qr(sEmoCyDt, iSp)
        Tx = Tx & vbCrLf & Ql(sAsc, iSp - 10) & Tx_Asc & vbCrLf
        Tx = Tx & vbCrLf & Ql(sDes, iSp - 10) & Tx_Des & vbCrLf
        Tx_Des = "": Tx_Asc = ""
    Next Z
    For Z = 1 To 15
        Tx = Tx & Chr(13)
    Next Z
    Tx = Tx & Chr(12)
    '--------------------------------------------------------------------------
    Call Print_Page_Title("INTELLECTUAL CYCLE")
    '---------------------------------------
    For Z = 1 To 12
        dIntellectual_Cycle = dIntellectual_Cycle + 1
        lJD = dIntellectual_Cycle
        sIntCyDt = JD2DT(dIntellectual_Cycle)
        Tx_Asc = Qr(sIntCyDt, iSp)
        dIntellectual_Cycle = dIntellectual_Cycle + 9
        lJD = dIntellectual_Cycle
        sIntCyDt = JD2DT(dIntellectual_Cycle)
        Tx_Asc = Tx_Asc & Qr(sIntCyDt, iSp)
        dIntellectual_Cycle = dIntellectual_Cycle + 1
        lJD = dIntellectual_Cycle
        sIntCyDt = JD2DT(dIntellectual_Cycle)
        Tx_Asc = Tx_Asc & Qr(sIntCyDt, iSp)
        dIntellectual_Cycle = dIntellectual_Cycle + 1
        lJD = dIntellectual_Cycle
        sIntCyDt = JD2DT(dIntellectual_Cycle)
        Tx_Asc = Tx_Asc & Qr(sIntCyDt, iSp)
        dIntellectual_Cycle = dIntellectual_Cycle + 1
        lJD = dIntellectual_Cycle
        sIntCyDt = JD2DT(dIntellectual_Cycle)
        Tx_Des = Qr(sIntCyDt, iSp)
        dIntellectual_Cycle = dIntellectual_Cycle + 9
        lJD = dIntellectual_Cycle
        sIntCyDt = JD2DT(dIntellectual_Cycle)
        Tx_Des = Tx_Des & Qr(sIntCyDt, iSp)
        dIntellectual_Cycle = dIntellectual_Cycle + 1
        lJD = dIntellectual_Cycle
        sIntCyDt = JD2DT(dIntellectual_Cycle)
        Tx_Des = Tx_Des & Qr(sIntCyDt, iSp)
        Tx = Tx & vbCrLf & Ql(sAsc, iSp - 10) & Tx_Asc & vbCrLf
        Tx = Tx & vbCrLf & Ql(sDes, iSp - 10) & Tx_Des & vbCrLf
        Tx_Des = "": Tx_Asc = ""
    Next Z
    '==============================================================================================
    'FINAL DISPLAY OF THIS MODULE
    PrintLine(1, Tx)
    Try : FileClose(1) : Catch : End Try
    Dim ganit = Application.OpenForms.OfType(Of Text_Ganit)().FirstOrDefault()
        If ganit Is Nothing Then
            ganit = New Text_Ganit()
            Dim host = Application.OpenForms.OfType(Of mdi_Nirmala)().FirstOrDefault()
            If host IsNot Nothing Then ganit.MdiParent = host
        End If
        ganit.Show()
End Sub
Function Print_Page_Title(ByVal sPageTitle As String) As String
    Tx = Tx & Space(5) & sCompanyName
    Tx = Tx & vbCrLf
    Tx = Tx & vbCrLf
    Txt = "CRITICAL DATES FOR " & UCase(sNativeName) & " AS PER BIORYTHMS THEORY"
    Tx = Tx & vbCrLf & Space(40 - Len(Txt) / 2) & Txt
    Tx = Tx & vbCrLf & Space(40 - Len(sPageTitle) / 2) & sPageTitle '& vbCrLf
    Tx = Tx & vbCrLf
    Tx = Tx & vbCrLf
    Tx = Tx & vbCrLf
    Tx = Tx & vbCrLf & StrDup(iLnl, "-") & Chr(13)
    '-------------------------------------------------------------------------
    Tx = Tx & Ql("Ascending/", iDescM) & Ql("Half-critical", iSp) & Ql("Half-critical", iSp) & Ql("Critical", iSp) & Ql("Critical", iSp)
    Tx = Tx & vbCrLf & Ql("Des.Curve", iDescM) & Ql("dates", iSp) & Ql("dates", iSp) & Ql("dates", iSp) & Ql("dates", iSp)
     Tx = Tx & vbCrLf & StrDup(iLnl, "-")
    Print_Page_Title = Tx
End Function
End Module
