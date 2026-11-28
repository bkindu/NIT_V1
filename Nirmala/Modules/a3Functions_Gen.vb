Imports System.Data
Imports Microsoft.Data.SqlClient

' VB6: a3Functions_Gen. Place lookup, kundli text, uday-astha, marriage dosha.

Public Module a3Functions_Gen
    Private heldAtlas As Atlas
    Private heldMuhurat As Muhurat

    ' VB6: SortArray. Bubble sort. Index 0 is left unused by String_Builder.
    Public Function SortArray(ByRef sData() As String) As String
        Dim Sorted As Boolean = False
        Do While Not Sorted
            Sorted = True
            For X = 1 To UBound(sData) - 1
                If sData(X) > sData(X + 1) Then
                    Dim Temp As String = sData(X + 1)
                    sData(X + 1) = sData(X)
                    sData(X) = Temp
                    Sorted = False
                End If
            Next
        Loop
        Return Nothing
    End Function

    ' VB6: FillPlacesInCombo
    Public Sub FillPlacesInCombo(sFormName As String)
        Dim table = modDB.ExecuteQuery("SELECT Place, Country, Latt, [Long], TimeZone, SMTCorr FROM Place")
        Select Case sFormName
            Case "aData_Entry"
                Dim f = Application.OpenForms.OfType(Of aData_Entry)().First()
                f.Cmb_Place.Items.Clear()
                f.cmb_Place_F.Items.Clear()
                For Each row As DataRow In table.Rows
                    Dim line = PlaceLine(row)
                    f.Cmb_Place.Items.Add(line)
                    f.cmb_Place_F.Items.Add(line)
                Next
                Dim patiala = modDB.ExecuteQuery(
                    "SELECT Place, Country, Latt, [Long], TimeZone, SMTCorr FROM Place WHERE Place = @Place",
                    New SqlParameter("@Place", "PATIALA"))
                f.Cmb_Place.Text = PlaceLine(patiala.Rows(0))
            Case "Muhurat"
                heldMuhurat = OpenOrHeld(heldMuhurat)
                FillOneCombo(heldMuhurat.Cmb_Place, table, "Patiala")
            Case "Atlas"
                heldAtlas = OpenOrHeld(heldAtlas)
                FillOneCombo(heldAtlas.Cmb_Place, table, "Patiala")
        End Select
    End Sub

    Private Function OpenOrHeld(Of T As {Form, New})(held As T) As T
        Dim open = Application.OpenForms.OfType(Of T)().FirstOrDefault()
        If open IsNot Nothing Then Return open
        If held Is Nothing OrElse held.IsDisposed Then held = New T()
        Return held
    End Function

    Private Sub FillOneCombo(combo As ComboBox, table As DataTable, placeName As String)
        combo.Items.Clear()
        For Each row As DataRow In table.Rows
            combo.Items.Add(PlaceLine(row))
        Next
        Dim one = modDB.ExecuteQuery(
            "SELECT Place, Country, Latt, [Long], TimeZone, SMTCorr FROM Place WHERE Place = @Place",
            New SqlParameter("@Place", placeName))
        combo.Text = PlaceLine(one.Rows(0))
    End Sub

    ' VB6: String_Builder. sData is 1-based. Empty input does not clear sData.
    Public Sub String_Builder(ByVal Txt As String, ByVal sDelimiter As String)
        If Txt = "" Or Trim(Txt) = sDelimiter Then Exit Sub
        Erase sData
        Dim sDat() As String = Split(Txt, sDelimiter)
        For iX = 1 To UBound(sDat) + 1
            ReDim Preserve sData(iX)
            sData(iX) = Trim(sDat(iX - 1))
        Next
    End Sub

    ' VB6: Place_LaustFocus
    Public Function Place_LaustFocus(ByVal Txt As String) As String
        Dim table = modDB.ExecuteQuery(
            "SELECT Place, Country, Latt, [Long], TimeZone, SMTCorr FROM Place WHERE Place = @Place",
            New SqlParameter("@Place", Trim(Txt)))
        If table.Rows.Count = 0 Then
            sTxt = ",,,,,"
        Else
            sTxt = PlaceLine(table.Rows(0))
        End If
        If sTxt = ",,,,," Then
            MsgBox(Txt & " is not found in List of Places. Enter place and redo.")
        End If
        Place_LaustFocus = sTxt
    End Function

    Private Function PlaceLine(row As DataRow) As String
        Return CStr(row("Place")) & "," & CStr(row("Country")) & "," &
            CStr(row("Latt")) & "," & CStr(row("Long")) & "," &
            CStr(row("TimeZone")) & "," & CStr(row("SMTCorr"))
    End Function
    ' VB6: Print_Kundli_Sng
    Public Function Print_Kundli_Sng() As String
    'INPUT: Rashi number occupied by each planet i.e. iRasi(1-10) in the form of LAG, LAG1....

    Dim iLup As Integer, iRashiNum As Integer, DH(12) As Integer, iHs As Integer
    Dim sRsiNum(12) As String, sPltPos(12, 12) As String 'sPlanetPosition(12houses,12Rashies)
    Dim xT As String
    '---------------------

    
    xT = ""
    If iKundaliTabSetting <> 0 Then
        iSp = iKundaliTabSetting
    Else
        iSp = 10
    End If
    
    '@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@
    For iHs = 1 To 12
        DH(iHs) = Lag
        If Sun = Lag Then iRashiNum = iRashiNum + 1: sPltPos(iHs, iRashiNum) = "SUR"
        If Mon = Lag Then iRashiNum = iRashiNum + 1: sPltPos(iHs, iRashiNum) = "CHA"
        If Mar = Lag Then iRashiNum = iRashiNum + 1: sPltPos(iHs, iRashiNum) = "MGL"
        If Mer = Lag Then iRashiNum = iRashiNum + 1: sPltPos(iHs, iRashiNum) = "BUD"
        If Jup = Lag Then iRashiNum = iRashiNum + 1: sPltPos(iHs, iRashiNum) = "GUR"
        If Ven = Lag Then iRashiNum = iRashiNum + 1: sPltPos(iHs, iRashiNum) = "SUK"
        If Sat = Lag Then iRashiNum = iRashiNum + 1: sPltPos(iHs, iRashiNum) = "SAN"
        If Rah = Lag Then iRashiNum = iRashiNum + 1: sPltPos(iHs, iRashiNum) = "RAH"
        If Ket = Lag Then iRashiNum = iRashiNum + 1: sPltPos(iHs, iRashiNum) = "KET"
        If Lag = 12 Then Lag = 0
        '---------------------
        
        For iLup = (iRashiNum + 1) To 9
            sPltPos(iHs, iLup) = "   "
        Next iLup
        '---------------------
        
        Lag = Lag + 1
        iRashiNum = 0
    Next iHs
    '@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@
    '---------------------
    
    For iLup = 1 To 12
        sRsiNum(iLup) = Right(Str(DH(iLup)), 2)
    Next iLup
    '---------------------

    xT = ""
    
    'LINE 1
    xT = xT & Space(iSp) & Space(5) & StrDup(61, "#")
    
    'LINE 2
    xT = xT & Chr(13) & Space(iSp) & _
    Space(5) & "#" & Space(1) & "###" & Space(3) & sPltPos(2, 8) & _
    Space(1) & sPltPos(2, 4) & Space(1) & sPltPos(2, 5) & Space(1) & sPltPos(2, 7) & _
    Space(3) & "###" & Space(3) & "###" & Space(3) & sPltPos(12, 8) & Space(1) & _
    sPltPos(12, 4) & Space(1) & sPltPos(12, 5) & Space(1) & sPltPos(12, 7) & Space(3) & "###" & Space(1) & "#"
    
    'LINE 3
    xT = xT & Chr(13) & Space(iSp) & _
    Space(5) & "#" & Space(4) & "###" & Space(2) & _
    sPltPos(2, 2) & Space(1) & sPltPos(2, 1) & Space(1) & sPltPos(2, 3) & _
    Space(2) & "###" & Space(9) & "###" & Space(2) & sPltPos(12, 2) & Space(1) & _
    sPltPos(12, 1) & Space(1) & sPltPos(12, 3) & Space(2) & "###" & Space(4) & "#"

    'LINE 4
    xT = xT & Chr(13) & Space(iSp) & _
    Space(5) & "#" & Space(1) & sPltPos(3, 8) & Space(3) & "###" & Space(1) & sPltPos(2, 6) & _
    Space(1) & sRsiNum(2) & Space(2) & "###" & Space(15) & "###" & _
    Space(2) & sRsiNum(12) & Space(1) & sPltPos(12, 6) & Space(1) & "###" & Space(7) & "#"
    
    'LINE 5
    xT = xT & Chr(13) & Space(iSp) & _
    Space(5) & "#" & Space(1) & sPltPos(3, 2) & Space(1) & _
    sPltPos(3, 6) & Space(2) & "###" & Space(3) & "###" & Space(9) & _
    "LAG" & Space(9) & "###" & Space(3) & "###" & Space(2) & sPltPos(11, 6) & _
    Space(1) & sPltPos(11, 2) & Space(1) & "#"

    'LINE 6
    xT = xT & Chr(13) & Space(iSp) & _
    Space(5) & "#" & Space(1) & sPltPos(3, 3) & Space(1) & sPltPos(3, 1) & _
    Space(1) & sPltPos(3, 7) & Space(1) & "###" & Space(6) & sPltPos(1, 5) & _
    Space(1) & sPltPos(1, 1) & Space(1) & sPltPos(1, 2) & Space(1) & sPltPos(1, 6) & _
    Space(6) & "###" & Space(1) & sPltPos(11, 5) & Space(1) & sPltPos(11, 1) & _
    Space(1) & sPltPos(11, 4) & Space(1) & "#"

    'LINE 7
    xT = xT & Chr(13) & Space(iSp) & _
    Space(5) & "#" & Space(1) & sPltPos(3, 4) & Space(1) & sPltPos(3, 5) & _
    Space(2) & "###" & Space(3) & "###" & Space(3) & sPltPos(1, 7) & _
    Space(1) & sPltPos(1, 3) & Space(1) & sPltPos(1, 4) & Space(1) & sPltPos(1, 8) & _
    Space(3) & "###" & Space(3) & "###" & Space(2) & sPltPos(11, 7) & _
    Space(1) & sPltPos(11, 3) & Space(1) & "#"

    'LINE 8
    xT = xT & Chr(13) & Space(iSp) & _
    Space(5) & "#" & Space(1) & sRsiNum(3) & Space(4) & _
    "###" & Space(9) & "###" & Space(6) & sRsiNum(1) & _
    Space(7) & "###" & Space(9) & "###" & _
    Space(1) & sPltPos(11, 8) & Space(0) & sRsiNum(11) & Space(1) & "#"

    'LINE 9
    xT = xT & Chr(13) & Space(iSp) & _
    Space(5) & "#" & Space(4) & "###" & Space(3) & sPltPos(4, 5) & _
    Space(2) & sPltPos(4, 6) & Space(4) & "###" & Space(9) & "###" & _
    Space(4) & sPltPos(10, 7) & Space(2) & sPltPos(10, 8) & Space(3) & "###" & Space(4) & "#"

    'LINE 10
    xT = xT & Chr(13) & Space(iSp) & _
    Space(5) & "#" & Space(1) & "###" & Space(6) & sPltPos(4, 2) & _
    Space(2) & sPltPos(4, 3) & Space(7) & "###" & Space(3) & "###" & _
    Space(7) & sPltPos(10, 3) & Space(2) & sPltPos(10, 4) & Space(6) & "###" & Space(1) & "#"

    'LINE 11
    xT = xT & Chr(13) & Space(iSp) & _
    Space(5) & "##" & Space(9) & sPltPos(4, 1) & Space(2) & sPltPos(4, 4) & Space(3) & sRsiNum(4) & _
    Space(5) & "###" & Space(4) & sRsiNum(10) & Space(4) & sPltPos(10, 1) & Space(2) & _
    sPltPos(10, 2) & Space(9) & "##"

    'LINE 12
    xT = xT & Chr(13) & Space(iSp) & _
     Space(5) & "#" & Space(1) & "###" & Space(6) & sPltPos(4, 7) & _
    Space(2) & sPltPos(4, 8) & Space(7) & "###" & Space(3) & _
    "###" & Space(7) & sPltPos(10, 5) & Space(2) & sPltPos(10, 6) & _
    Space(6) & "###" & Space(1) & "#"

    'LINE 13
    xT = xT & Chr(13) & Space(iSp) & _
    Space(5) & "#" & Space(4) & "###" & Space(15) & "###" & _
    Space(3) & sRsiNum(7) & Space(4) & "###" & Space(15) & "###" & Space(4) & "#"

    'LINE 14
    xT = xT & Chr(13) & Space(iSp) & _
    Space(5) & "#" & Space(1) & sRsiNum(5) & _
    Space(4) & "###" & Space(9) & "###" & Space(15) & "###" & _
    Space(9) & "###" & Space(4) & sRsiNum(9) & Space(1) & "#"

    'LINE 15
    xT = xT & Chr(13) & Space(iSp) & _
    Space(5) & "#" & Space(1) & sPltPos(5, 3) & Space(1) & sPltPos(5, 2) & _
    Space(2) & "###" & Space(3) & "###" & Space(7) & sPltPos(7, 4) & Space(1) & _
    sPltPos(7, 5) & Space(7) & "###" & Space(3) & _
    "###" & Space(2) & sPltPos(9, 3) & Space(1) & sPltPos(9, 2) & Space(1) & "#"

    'LINE 16
    xT = xT & Chr(13) & Space(iSp) & _
    Space(5) & "#" & Space(1) & sPltPos(5, 4) & Space(1) & sPltPos(5, 1) & _
    Space(1) & sPltPos(5, 7) & Space(1) & "###" & Space(6) & _
    sPltPos(7, 2) & Space(1) & sPltPos(7, 1) & Space(1) & sPltPos(7, 3) & Space(1) & sPltPos(7, 6) & Space(6) & "###" & Space(1) & _
    sPltPos(9, 4) & Space(1) & sPltPos(9, 1) & Space(1) & sPltPos(9, 5) & Space(1) & "#"

    'LINE 17
    xT = xT & Chr(13) & Space(iSp) & _
    Space(5) & "#" & Space(1) & sPltPos(5, 5) & Space(1) & sPltPos(5, 6) & _
    Space(2) & "###" & Space(3) & "###" & Space(7) & sPltPos(7, 7) & Space(1) & sPltPos(7, 8) & Space(7) & "###" & _
    Space(3) & "###" & Space(2) & sPltPos(9, 6) & Space(1) & sPltPos(9, 7) & Space(1) & "#"

    'LINE 18
    xT = xT & Chr(13) & Space(iSp) & _
    Space(5) & "#" & Space(1) & sPltPos(5, 8) & Space(3) & "###" & Space(1) & _
    sPltPos(6, 1) & Space(1) & sRsiNum(6) & Space(2) & "###" & Space(15) & "###" & _
    Space(1) & sRsiNum(8) & Space(1) & sPltPos(8, 1) & Space(2) & "###" & Space(3) & sPltPos(9, 8) & Space(1) & "#"

    'LINE 19
    xT = xT & Chr(13) & Space(iSp) & _
    Space(5) & "#" & Space(4) & "###" & Space(2) & _
    sPltPos(6, 4) & Space(1) & sPltPos(6, 2) & Space(1) & sPltPos(6, 3) & _
    Space(2) & "###" & Space(9) & "###" & Space(2) & sPltPos(8, 4) & _
    Space(1) & sPltPos(8, 2) & Space(1) & sPltPos(8, 3) & Space(2) & "###" & Space(4) & "#"

    'LINE 20
    xT = xT & Chr(13) & Space(iSp) & _
    Space(5) & "#" & Space(1) & "###" & Space(3) & sPltPos(6, 5) & _
    Space(1) & sPltPos(6, 6) & Space(1) & sPltPos(6, 7) & Space(1) & sPltPos(6, 8) & _
    Space(3) & "###" & Space(3) & "###" & Space(3) & sPltPos(8, 5) & Space(1) & _
    sPltPos(8, 6) & Space(1) & sPltPos(8, 7) & Space(1) & sPltPos(8, 8) & Space(3) & "###" & _
    Space(1) & "#"

    'LINE 21
    xT = xT & Chr(13) & Space(iSp) & _
    Space(5) & StrDup(61, "#")
    '---------------------
    
    Print_Kundli_Sng = xT
    End Function

    ' VB6: Muhurat_Dosha_Manual_and_Auto
    Public Function Muhurat_Dosha_Manual_and_Auto(ByVal dt2Check As Date, ByVal dSunNrn As Double, ByVal iMuhTmYogNum As Integer, ByVal sKaranNam As String) As String
        Dim sMuhDosha As String = ""
        Dim iRavi_Ansh As Integer = CInt(Int(FNR(dPlt(2), 30) + 0.000000002) + 1)
        If iRavi_Ansh > 29 Then sMuhDosha = sMuhDosha & "Masant  "
        If iRavi_Ansh < 2 Then sMuhDosha = sMuhDosha & "Sankranti  "
        If sKaranNam = "VISHTI" Then sMuhDosha = sMuhDosha & "KARAN  "
        If iMuhTmYogNum = 1 Or iMuhTmYogNum = 6 Or iMuhTmYogNum = 9 Or
            iMuhTmYogNum = 10 Or iMuhTmYogNum = 13 Or iMuhTmYogNum = 15 Or
            iMuhTmYogNum = 17 Or iMuhTmYogNum = 19 Or iMuhTmYogNum = 27 Then
            sX = CStr(Choose(iMuhTmYogNum, "VISKAMBHA", "PREETI", "AYUSMAN", "SAUBHAGYA", "SHOBHANA",
                "ATIGANDA", "SUKARMA", "DHRITI", "SHOOLA", "GANDA", "VRIDHI", "DHRUVA", "VYAGHATA",
                "HARSHANA", "VAJRA", "SIDDHI", "VYATIPAT", "VARIYAN", "PARIGHA", "SHIVA", "SIDDHA",
                "SADHYA", "SHUBHA", "SHUKLA", "BRAHMA", "INDRA", "VAIDHRITI")) & " Yog   "
            sMuhDosha = sMuhDosha & sX
        End If
        If sMuhDosha = "" Then sMuhDosha = "No Dosha of Bhadra, Ashubha Yoga, Sankranti or Masant."
        Txt = Muhurat_Dosha_Manual(dt2Check)
        If Txt <> "" Then
            sMuhDosha = sMuhDosha & Chr(13) & Txt
        Else
            sMuhDosha = sMuhDosha & Chr(13) & "There is no Dosha out of 21-Maha-Doshas."
        End If
        Muhurat_Dosha_Manual_and_Auto = sMuhDosha
    End Function

    ' VB6: Uday_Astha. Writes iUA(4-8) and sUdayAsta(4-8).
    Public Function Uday_Astha(ByVal dJDFx As Double) As String
        ' The two bounds cannot both be true, so this message never shows.
        If dJDFx < 18263 And dJDFx > 54787 Then
            MsgBox("Permissible granted from 1951 AD to 2049 AD")
            Uday_Astha = ""
            Exit Function
        End If

        Txt = Mid(sBirthDt, 7, 4) & Mid(sBirthDt, 4, 2) & Mid(sBirthDt, 1, 2)

        For Z = 0 To 10
            iUA(Z) = 0
        Next

        For iTaraGrah As Integer = 4 To 8
            Dim sCol1 As String
            Select Case iTaraGrah
                Case 4
                    sCol = "JDF_Mar"
                    sCol1 = "Mar_UA"
                Case 5
                    sCol = "JDF_Mer"
                    sCol1 = "Mer_UA"
                Case 6
                    sCol = "JDF_Jup"
                    sCol1 = "Jup_UA"
                Case 7
                    sCol = "JDF_Ven"
                    sCol1 = "Ven_UA"
                Case Else
                    sCol = "JDF_Sat"
                    sCol1 = "Sat_UA"
            End Select
            sSqlQuery = "SELECT * FROM Uday_Astha ORDER BY RowId"

            Dim table = modDB.ExecuteQuery(sSqlQuery)
            For Each row As DataRow In table.Rows
                Dim dJDF_UA As Double = CDbl(row(sCol))
                If dJDF_UA > dJDFx Then
                    Dim rawUa = row(sCol1)
                    Dim sUdaiAsta As String = If(rawUa Is Nothing OrElse IsDBNull(rawUa), "", CStr(rawUa))
                    If sUdaiAsta = "A" Then
                        iUA(iTaraGrah) = 0
                        sUdayAsta(iTaraGrah) = "Uday"
                    Else
                        iUA(iTaraGrah) = 1
                        sUdayAsta(iTaraGrah) = "Astha"
                    End If
                    Exit For
                End If
            Next
        Next

        Uday_Astha = "Result in iUA(4-8) and sUdayAstha(4-8)"
    End Function

    ' VB6: Print2Kundlies
    Public Function Print2Kundlies() As String
        Dim iLup As Integer, iHs As Integer, iRsi As Integer, iRsi1 As Integer
        Dim DH(12) As Integer, sPltPos(12, 12) As String
        Dim sRsiNum(12) As String, sRsiNum1(12) As String
        Dim DH1(12) As Integer, sPltPos1(12, 12) As String
        Dim xT As String

        iSp = 7
        xT = ""

        If iKundaliTabSetting = 0 Then iKundaliTabSetting = 7
        iSp = iKundaliTabSetting

        For iHs = 1 To 12
            DH(iHs) = Lag
            DH1(iHs) = Lag1
            If Sun = Lag Then iRsi = iRsi + 1: sPltPos(iHs, iRsi) = "SUR"
            If Sun1 = Lag1 Then iRsi1 = iRsi1 + 1: sPltPos1(iHs, iRsi1) = "SUR"
            If Mon = Lag Then iRsi = iRsi + 1: sPltPos(iHs, iRsi) = "CHA"
            If Mon1 = Lag1 Then iRsi1 = iRsi1 + 1: sPltPos1(iHs, iRsi1) = "CHA"
            If Mar = Lag Then iRsi = iRsi + 1: sPltPos(iHs, iRsi) = "MGL"
            If Mar1 = Lag1 Then iRsi1 = iRsi1 + 1: sPltPos1(iHs, iRsi1) = "MGL"
            If Mer = Lag Then iRsi = iRsi + 1: sPltPos(iHs, iRsi) = "BUD"
            If Mer1 = Lag1 Then iRsi1 = iRsi1 + 1: sPltPos1(iHs, iRsi1) = "BUD"
            If Jup = Lag Then iRsi = iRsi + 1: sPltPos(iHs, iRsi) = "GUR"
            If Jup1 = Lag1 Then iRsi1 = iRsi1 + 1: sPltPos1(iHs, iRsi1) = "GUR"
            If Ven = Lag Then iRsi = iRsi + 1: sPltPos(iHs, iRsi) = "SUK"
            If Ven1 = Lag1 Then iRsi1 = iRsi1 + 1: sPltPos1(iHs, iRsi1) = "SUK"
            If Sat = Lag Then iRsi = iRsi + 1: sPltPos(iHs, iRsi) = "SAN"
            If Sat1 = Lag1 Then iRsi1 = iRsi1 + 1: sPltPos1(iHs, iRsi1) = "SAN"
            If Rah = Lag Then iRsi = iRsi + 1: sPltPos(iHs, iRsi) = "RAH"
            If Rah1 = Lag1 Then iRsi1 = iRsi1 + 1: sPltPos1(iHs, iRsi1) = "RAH"
            If Ket = Lag Then iRsi = iRsi + 1: sPltPos(iHs, iRsi) = "KET"
            If Ket1 = Lag1 Then iRsi1 = iRsi1 + 1: sPltPos1(iHs, iRsi1) = "KET"
            If Lag = 12 Then Lag = 0
            If Lag1 = 12 Then Lag1 = 0

            For iLup = (iRsi + 1) To 9
                sPltPos(iHs, iLup) = "   "
            Next iLup

            For iLup = (iRsi1 + 1) To 9
                sPltPos1(iHs, iLup) = "   "
            Next iLup

            Lag = Lag + 1
            Lag1 = Lag1 + 1
            iRsi = 0
            iRsi1 = 0
        Next iHs

        For Z = 1 To 12
            sRsiNum(Z) = Right("  " & CStr(DH(Z)), 2)
            sRsiNum1(Z) = Right("  " & CStr(DH1(Z)), 2)
        Next Z
        iSp = 0

        xT = xT & StrDup(61, "#") & Space(2) & StrDup(61, "#")

        xT = xT & Chr(13) & Space(iSp) &
            "#" & Space(1) & "###" & Space(3) & sPltPos(2, 8) &
            Space(1) & sPltPos(2, 4) & Space(1) & sPltPos(2, 5) & Space(1) & sPltPos(2, 7) &
            Space(3) & "###" & Space(3) & "###" & Space(3) & sPltPos(12, 8) & Space(1) &
            sPltPos(12, 4) & Space(1) & sPltPos(12, 5) & Space(1) & sPltPos(12, 7) & Space(3) & "###" & Space(1) & "#" &
            Space(2) &
            "#" & Space(1) & "###" & Space(3) & sPltPos1(2, 8) &
            Space(1) & sPltPos1(2, 4) & Space(1) & sPltPos1(2, 5) & Space(1) & sPltPos1(2, 7) &
            Space(3) & "###" & Space(3) & "###" & Space(3) & sPltPos1(12, 8) & Space(1) &
            sPltPos1(12, 4) & Space(1) & sPltPos1(12, 5) & Space(1) & sPltPos1(12, 7) & Space(3) & "###" &
            Space(1) & "#"

        xT = xT & Chr(13) & Space(iSp) &
            "#" & Space(4) & "###" & Space(2) & sPltPos(2, 2) &
            Space(1) & sPltPos(2, 1) & Space(1) & sPltPos(2, 3) & Space(2) & "###" &
            Space(9) & "###" & Space(2) & sPltPos(12, 2) & Space(1) &
            sPltPos(12, 1) & Space(1) & sPltPos(12, 3) & Space(2) & "###" & Space(4) & "#" &
            Space(2) &
            "#" & Space(4) & "###" & Space(2) & sPltPos1(2, 2) &
            Space(1) & sPltPos1(2, 1) & Space(1) & sPltPos1(2, 3) & Space(2) & "###" &
            Space(9) & "###" & Space(2) & sPltPos1(12, 2) & Space(1) &
            sPltPos1(12, 1) & Space(1) & sPltPos1(12, 3) & Space(2) & "###" & Space(4) & "#"

        xT = xT & Chr(13) & Space(iSp) &
            "#" & Space(1) & sPltPos(3, 8) & Space(3) & "###" & Space(1) & sPltPos(2, 6) &
            Space(1) & sRsiNum(2) & Space(2) & "###" & Space(15) & "###" &
            Space(2) & sRsiNum(12) & Space(1) & sPltPos(12, 6) & Space(1) & "###" & Space(7) & "#" &
            Space(2) &
            "#" & Space(1) & sPltPos1(3, 8) & Space(3) & "###" & Space(1) & sPltPos1(2, 6) &
            Space(1) & sRsiNum1(2) & Space(2) & "###" & Space(15) & "###" &
            Space(2) & sRsiNum1(12) & Space(1) & sPltPos1(12, 6) & Space(1) & "###" & Space(7) & "#"

        xT = xT & Chr(13) & Space(iSp) &
            "#" & Space(1) & sPltPos(3, 2) & Space(1) &
            sPltPos(3, 6) & Space(2) & "###" & Space(3) & "###" & Space(9) &
            "LAG" & Space(9) & "###" & Space(3) & "###" & Space(2) & sPltPos(11, 6) &
            Space(1) & sPltPos(11, 2) & Space(1) & "#" &
            Space(2) &
            "#" & Space(1) & sPltPos1(3, 2) & Space(1) &
            sPltPos1(3, 6) & Space(2) & "###" & Space(3) & "###" & Space(9) &
            "LAG" & Space(9) & "###" & Space(3) & "###" & Space(2) & sPltPos1(11, 6) &
            Space(1) & sPltPos1(11, 2) & Space(1) & "#"

        xT = xT & Chr(13) & Space(iSp) &
            "#" & Space(1) & sPltPos(3, 3) & Space(1) & sPltPos(3, 1) &
            Space(1) & sPltPos(3, 7) & Space(1) & "###" & Space(6) & sPltPos(1, 5) &
            Space(1) & sPltPos(1, 1) & Space(1) & sPltPos(1, 2) & Space(1) & sPltPos(1, 6) &
            Space(6) & "###" & Space(1) & sPltPos(11, 5) & Space(1) & sPltPos(11, 1) &
            Space(1) & sPltPos(11, 4) & Space(1) & "#" &
            Space(2) &
            "#" & Space(1) & sPltPos1(3, 3) & Space(1) & sPltPos1(3, 1) &
            Space(1) & sPltPos1(3, 7) & Space(1) & "###" & Space(6) & sPltPos1(1, 5) &
            Space(1) & sPltPos1(1, 1) & Space(1) & sPltPos1(1, 2) & Space(1) & sPltPos1(1, 6) &
            Space(6) & "###" & Space(1) & sPltPos1(11, 5) & Space(1) & sPltPos1(11, 1) &
            Space(1) & sPltPos1(11, 4) & Space(1) & "#"

        xT = xT & Chr(13) & Space(iSp) &
            "#" & Space(1) & sPltPos(3, 4) & Space(1) & sPltPos(3, 5) &
            Space(2) & "###" & Space(3) & "###" & Space(3) & sPltPos(1, 7) &
            Space(1) & sPltPos(1, 3) & Space(1) & sPltPos(1, 4) & Space(1) & sPltPos(1, 8) &
            Space(3) & "###" & Space(3) & "###" & Space(2) & sPltPos(11, 7) &
            Space(1) & sPltPos(11, 3) & Space(1) & "#" &
            Space(2) &
            "#" & Space(1) & sPltPos1(3, 4) & Space(1) & sPltPos1(3, 5) &
            Space(2) & "###" & Space(3) & "###" & Space(3) & sPltPos1(1, 7) &
            Space(1) & sPltPos1(1, 3) & Space(1) & sPltPos1(1, 4) & Space(1) & sPltPos1(1, 8) &
            Space(3) & "###" & Space(3) & "###" & Space(2) & sPltPos1(11, 7) &
            Space(1) & sPltPos1(11, 3) & Space(1) & "#"

        xT = xT & Chr(13) & Space(iSp) &
            "#" & Space(1) & sRsiNum(3) & Space(4) &
            "###" & Space(9) & "###" & Space(6) & sRsiNum(1) &
            Space(7) & "###" & Space(9) & "###" &
            Space(1) & sPltPos(11, 8) & Space(0) & sRsiNum(11) & Space(1) & "#" &
            Space(2) &
            "#" & Space(1) & sRsiNum1(3) & Space(4) &
            "###" & Space(9) & "###" & Space(6) & sRsiNum1(1) &
            Space(7) & "###" & Space(9) & "###" &
            Space(1) & sPltPos1(11, 8) & Space(0) & sRsiNum1(11) & Space(1) & "#"

        xT = xT & Chr(13) & Space(iSp) &
            "#" & Space(4) & "###" & Space(3) & sPltPos(4, 5) &
            Space(2) & sPltPos(4, 6) & Space(4) & "###" & Space(9) & "###" &
            Space(4) & sPltPos(10, 7) & Space(2) & sPltPos(10, 8) & Space(3) & "###" & Space(4) & "#" &
            Space(2) &
            "#" & Space(4) & "###" & Space(3) & sPltPos1(4, 5) &
            Space(2) & sPltPos1(4, 6) & Space(4) & "###" & Space(9) & "###" &
            Space(4) & sPltPos1(10, 7) & Space(2) & sPltPos1(10, 8) & Space(3) & "###" & Space(4) & "#"

        xT = xT & Chr(13) & Space(iSp) &
            "#" & Space(1) & "###" & Space(6) & sPltPos(4, 2) &
            Space(2) & sPltPos(4, 3) & Space(7) & "###" & Space(3) & "###" &
            Space(7) & sPltPos(10, 3) & Space(2) & sPltPos(10, 4) & Space(6) & "###" & Space(1) & "#" &
            Space(2) &
            "#" & Space(1) & "###" & Space(6) & sPltPos1(4, 2) &
            Space(2) & sPltPos1(4, 3) & Space(7) & "###" & Space(3) & "###" &
            Space(7) & sPltPos1(10, 3) & Space(2) & sPltPos1(10, 4) & Space(6) & "###" & Space(1) & "#"

        xT = xT & Chr(13) & Space(iSp) &
            "##" & Space(9) & sPltPos(4, 1) & Space(2) & sPltPos(4, 4) & Space(3) & sRsiNum(4) & Space(5) &
            "###" & Space(4) & sRsiNum(10) & Space(4) & sPltPos(10, 1) & Space(2) &
            sPltPos(10, 2) & Space(9) & "##" &
            Space(2) &
            "##" & Space(9) & sPltPos1(4, 1) & Space(2) & sPltPos1(4, 4) & Space(3) & sRsiNum1(4) &
            Space(5) & "###" & Space(4) & sRsiNum1(10) & Space(4) & sPltPos1(10, 1) & Space(2) &
            sPltPos1(10, 2) & Space(9) & "##"

        xT = xT & Chr(13) & Space(iSp) &
            "#" & Space(1) & "###" & Space(6) & sPltPos(4, 7) &
            Space(2) & sPltPos(4, 8) & Space(7) & "###" & Space(3) &
            "###" & Space(7) & sPltPos(10, 5) & Space(2) & sPltPos(10, 6) &
            Space(6) & "###" & Space(1) & "#" &
            Space(2) &
            "#" & Space(1) & "###" & Space(6) & sPltPos1(4, 7) &
            Space(2) & sPltPos1(4, 8) & Space(7) & "###" & Space(3) &
            "###" & Space(7) & sPltPos1(10, 5) & Space(2) & sPltPos1(10, 6) &
            Space(6) & "###" & Space(1) & "#"

        xT = xT & Chr(13) & Space(iSp) &
            "#" & Space(4) & "###" & Space(15) & "###" &
            Space(3) & sRsiNum(7) & Space(4) & "###" & Space(15) & "###" & Space(4) & "#" &
            Space(2) &
            "#" & Space(4) & "###" & Space(15) & "###" &
            Space(3) & sRsiNum1(7) & Space(4) & "###" & Space(15) & "###" & Space(4) & "#"

        xT = xT & Chr(13) & Space(iSp) &
            "#" & Space(1) & sRsiNum(5) &
            Space(4) & "###" & Space(9) & "###" & Space(15) & "###" &
            Space(9) & "###" & Space(4) & sRsiNum(9) & Space(1) & "#" &
            Space(2) &
            "#" & Space(1) & sRsiNum1(5) &
            Space(4) & "###" & Space(9) & "###" & Space(15) & "###" &
            Space(9) & "###" & Space(4) & sRsiNum1(9) & Space(1) & "#"

        xT = xT & Chr(13) & Space(iSp) &
            "#" & Space(1) & sPltPos(5, 3) & Space(1) & sPltPos(5, 2) &
            Space(2) & "###" & Space(3) & "###" & Space(7) & sPltPos(7, 4) & Space(1) &
            sPltPos(7, 5) & Space(7) & "###" & Space(3) &
            "###" & Space(2) & sPltPos(9, 3) & Space(1) & sPltPos(9, 2) & Space(1) & "#" &
            Space(2) &
            "#" & Space(1) & sPltPos1(5, 3) & Space(1) & sPltPos1(5, 2) &
            Space(2) & "###" & Space(3) & "###" & Space(7) & sPltPos1(7, 4) & Space(1) &
            sPltPos1(7, 5) & Space(7) & "###" & Space(3) &
            "###" & Space(2) & sPltPos1(9, 3) & Space(1) & sPltPos1(9, 2) & Space(1) & "#"

        xT = xT & Chr(13) & Space(iSp) &
            "#" & Space(1) & sPltPos(5, 4) & Space(1) & sPltPos(5, 1) &
            Space(1) & sPltPos(5, 7) & Space(1) & "###" & Space(6) &
            sPltPos(7, 2) & Space(1) & sPltPos(7, 1) & Space(1) & sPltPos(7, 3) & Space(1) & sPltPos(7, 6) & Space(6) & "###" & Space(1) &
            sPltPos(9, 4) & Space(1) & sPltPos(9, 1) & Space(1) & sPltPos(9, 5) & Space(1) & "#" &
            Space(2) &
            "#" & Space(1) & sPltPos1(5, 4) & Space(1) & sPltPos1(5, 1) &
            Space(1) & sPltPos1(5, 7) & Space(1) & "###" & Space(6) &
            sPltPos1(7, 2) & Space(1) & sPltPos1(7, 1) & Space(1) & sPltPos1(7, 3) & Space(1) & sPltPos1(7, 6) & Space(6) & "###" & Space(1) &
            sPltPos1(9, 4) & Space(1) & sPltPos1(9, 1) & Space(1) & sPltPos1(9, 5) & Space(1) & "#"

        xT = xT & Chr(13) & Space(iSp) &
            "#" & Space(1) & sPltPos(5, 5) & Space(1) & sPltPos(5, 6) &
            Space(2) & "###" & Space(3) & "###" & Space(7) & sPltPos(7, 7) & Space(1) & sPltPos(7, 8) & Space(7) & "###" &
            Space(3) & "###" & Space(2) & sPltPos(9, 6) & Space(1) & sPltPos(9, 7) & Space(1) & "#" &
            Space(2) &
            "#" & Space(1) & sPltPos1(5, 5) & Space(1) & sPltPos1(5, 6) &
            Space(2) & "###" & Space(3) & "###" & Space(7) & sPltPos1(7, 7) & Space(1) & sPltPos1(7, 8) & Space(7) & "###" &
            Space(3) & "###" & Space(2) & sPltPos1(9, 6) & Space(1) & sPltPos1(9, 7) & Space(1) & "#"

        xT = xT & Chr(13) & Space(iSp) &
            "#" & Space(1) & sPltPos(5, 8) & Space(3) & "###" & Space(1) & sPltPos(6, 1) &
            Space(1) & sRsiNum(6) & Space(2) & "###" & Space(15) & "###" &
            Space(1) & sRsiNum(8) & Space(1) & sPltPos(8, 1) & Space(2) & "###" & Space(3) & sPltPos(9, 8) & Space(1) & "#" &
            Space(2) &
            "#" & Space(1) & sPltPos1(5, 8) & Space(3) & "###" & Space(1) & sPltPos1(6, 1) &
            Space(1) & sRsiNum1(6) & Space(2) & "###" & Space(15) & "###" &
            Space(1) & sRsiNum1(8) & Space(1) & sPltPos1(8, 1) & Space(2) & "###" & Space(3) & sPltPos1(9, 8) & Space(1) & "#"

        xT = xT & Chr(13) & Space(iSp) &
            "#" & Space(4) & "###" & Space(1) &
            sPltPos(6, 4) & Space(1) & sPltPos(6, 2) & Space(1) & sPltPos(6, 3) &
            Space(3) & "###" & Space(9) & "###" & Space(2) & sPltPos(8, 4) &
            Space(1) & sPltPos(8, 2) & Space(1) & sPltPos(8, 3) & Space(2) & "###" & Space(4) & "#" &
            Space(2) &
            "#" & Space(4) & "###" & Space(1) &
            sPltPos1(6, 4) & Space(1) & sPltPos1(6, 2) & Space(1) & sPltPos1(6, 3) &
            Space(3) & "###" & Space(9) & "###" & Space(2) & sPltPos1(8, 4) &
            Space(1) & sPltPos1(8, 2) & Space(1) & sPltPos1(8, 3) & Space(2) & "###" & Space(4) & "#"

        xT = xT & Chr(13) & Space(iSp) &
            "#" & Space(1) & "###" & Space(3) & sPltPos(6, 5) &
            Space(1) & sPltPos(6, 6) & Space(1) & sPltPos(6, 7) & Space(1) & sPltPos(6, 8) &
            Space(3) & "###" & Space(3) & "###" & Space(3) & sPltPos(8, 5) & Space(1) &
            sPltPos(8, 6) & Space(1) & sPltPos(8, 7) & Space(1) & sPltPos(8, 8) & Space(3) & "###" &
            Space(1) & "#" &
            Space(2) &
            "#" & Space(1) & "###" & Space(3) & sPltPos1(6, 5) &
            Space(1) & sPltPos1(6, 6) & Space(1) & sPltPos1(6, 7) & Space(1) & sPltPos1(6, 8) &
            Space(3) & "###" & Space(3) & "###" & Space(3) & sPltPos1(8, 5) & Space(1) &
            sPltPos1(8, 6) & Space(1) & sPltPos1(8, 7) & Space(1) & sPltPos1(8, 8) & Space(3) & "###" &
            Space(1) & "#"

        xT = xT & Chr(13) & StrDup(61, "#") & Space(2) & StrDup(61, "#")

        iSp = 5
        Print2Kundlies = xT
    End Function

    ' VB6: Convert_DtStr10Char_to_DtType
    Public Function Convert_DtStr10Char_to_DtType(ByVal Txt As String) As Date
        If Chk_Validity_Dt(Txt) <> "" Then
            Convert_DtStr10Char_to_DtType = Date.FromOADate(0)
            Exit Function
        End If
        Convert_DtStr10Char_to_DtType = DateSerial(CInt(Right(Txt, 4)), CInt(Mid(Txt, 4, 2)), CInt(Left(Txt, 2)))
    End Function

    ' VB6: Marriage_Muhurata_10Dosh
    Public Function Marriage_Muhurata_10Dosh(ByVal dtDate As Date, ByVal dTime As Double, ByVal dLatt As Double, ByVal dLong As Double, ByVal sCountry As String, ByVal dTimeZone As Double, ByVal sSummerTime As String) As String
        Dim iNakExcAbhijit(10) As Integer
        Dim iNakIncAbhijit(10) As Integer
        Dim iZ As Integer
        Dim iNum_PltNak2MuhNak As Integer
        Dim sResult As String
        Dim iTithiNum As Integer
        Dim iYogNum As Integer
        Dim dNakBogGP As Double
        Dim dYogBogGP As Double

        dJDF = DT2JDF(dtDate, dTime, dTimeZone, sCountry, sSummerTime)
        PlanetsLongLattDeclRet(dJDF)
        FnPanchang(dJDF, dTime, dLong, dLatt, dTimeZone, sSummerTime)

        iTithiNum = CInt(sData(1))
        iYogNum = CInt(sData(9))
        dYogBogGP = CDbl(sData(11))
        dNakBogGP = CDbl(sData(15))
        dSunRiseTime = CDbl(sData(20))
        dSunSetTime = CDbl(sData(21))
        dJDFsr = CDbl(sData(22))
        dJDFss = CDbl(sData(23))

        For Z = 1 To 10
            Cal_Nak_N_Charan(dPlt(Z))
            iNakExcAbhijit(Z) = iAry(0)
            If iNakExcAbhijit(Z) >= 22 Then
                iNakIncAbhijit(Z) = iNakExcAbhijit(Z) + 1
            Else
                iNakIncAbhijit(Z) = iNakExcAbhijit(Z)
            End If
            If dPlt(Z) >= 276 And dPlt(Z) <= 280.8888889 Then
                iNakIncAbhijit(Z) = 22
            End If
        Next Z

        Txt = ""
        sResult = ""
        iZ = 0
        For Z = 2 To 10
            iNum_PltNak2MuhNak = iFNR(iNakIncAbhijit(3) - iNakIncAbhijit(Z), 27) + 1
            Select Case Z
                Case 2: If iNum_PltNak2MuhNak = 12 Then iZ = iZ + 1
                Case 3: If iTithiNum = 15 And iNum_PltNak2MuhNak = 22 Then iZ = iZ + 1
                Case 4: If iNum_PltNak2MuhNak = 3 Then iZ = iZ + 1
                Case 5: If iY = 7 Then iZ = iZ + 1
                Case 6: If iNum_PltNak2MuhNak = 6 Then iZ = iZ + 1
                Case 7: If iY = 5 Then iZ = iZ + 1
                Case 8: If iNum_PltNak2MuhNak = 8 Then iZ = iZ + 1
                Case 9: If iY = 9 Then iZ = iZ + 1
            End Select
        Next Z
        If iZ > 0 Then sResult = sResult & "Latta"

        If (iYogNum = 14 Or iYogNum = 27 Or iYogNum = 22 Or iYogNum = 17 Or iYogNum = 10 Or iYogNum = 9) And
           (dNakBogGP > dYogBogGP) Then
            sResult = sResult & " Paata"
        End If

        iX = 0
        For Z = 2 To 10
            If Z <> 3 Then
                If iNakExcAbhijit(Z) = iNakExcAbhijit(3) Then Txt = Txt & " " & sPltNam(Z): iX = iX + 1
            End If
        Next Z
        If iX > 0 Then sResult = sResult & " Yuti"

        iX = 0
        Txt = ""
        For Z = 2 To 10
            If Z <> 3 Then
                Select Case iNakIncAbhijit(3)
                    Case 1: If iNakIncAbhijit(Z) = 11 Then Txt = Txt & " " & sPltNam(Z): iX = iX + 1
                    Case 11: If iNakIncAbhijit(Z) = 1 Then Txt = Txt & " " & sPltNam(Z): iX = iX + 1
                    Case 2: If iNakIncAbhijit(Z) = 10 Then Txt = Txt & " " & sPltNam(Z): iX = iX + 1
                    Case 10: If iNakIncAbhijit(Z) = 2 Then Txt = Txt & " " & sPltNam(Z): iX = iX + 1
                    Case 3: If iNakIncAbhijit(Z) = 16 Then Txt = Txt & " " & sPltNam(Z): iX = iX + 1
                    Case 16: If iNakIncAbhijit(Z) = 3 Then Txt = Txt & " " & sPltNam(Z): iX = iX + 1
                    Case 4: If iNakIncAbhijit(Z) = 23 Then Txt = Txt & " " & sPltNam(Z): iX = iX + 1
                    Case 23: If iNakIncAbhijit(Z) = 4 Then Txt = Txt & " " & sPltNam(Z): iX = iX + 1
                    Case 5: If iNakIncAbhijit(Z) = 21 Then Txt = Txt & " " & sPltNam(Z): iX = iX + 1
                    Case 21: If iNakIncAbhijit(Z) = 5 Then Txt = Txt & " " & sPltNam(Z): iX = iX + 1
                    Case 6: If iNakIncAbhijit(Z) = 20 Then Txt = Txt & " " & sPltNam(Z): iX = iX + 1
                    Case 20: If iNakIncAbhijit(Z) = 6 Then Txt = Txt & " " & sPltNam(Z): iX = iX + 1
                    Case 7: If iNakIncAbhijit(Z) = 19 Then Txt = Txt & " " & sPltNam(Z): iX = iX + 1
                    Case 19: If iNakIncAbhijit(Z) = 7 Then Txt = Txt & " " & sPltNam(Z): iX = iX + 1
                    Case 8: If iNakIncAbhijit(Z) = 18 Then Txt = Txt & " " & sPltNam(Z): iX = iX + 1
                    Case 18: If iNakIncAbhijit(Z) = 8 Then Txt = Txt & " " & sPltNam(Z): iX = iX + 1
                    Case 9: If iNakIncAbhijit(Z) = 24 Then Txt = Txt & " " & sPltNam(Z): iX = iX + 1
                    Case 24: If iNakIncAbhijit(Z) = 9 Then Txt = Txt & " " & sPltNam(Z): iX = iX + 1
                    ' Later Case 10 and Case 23 repeat earlier labels and never run.
                    Case 12: If iNakIncAbhijit(Z) = 28 Then Txt = Txt & " " & sPltNam(Z): iX = iX + 1
                    Case 28: If iNakIncAbhijit(Z) = 12 Then Txt = Txt & " " & sPltNam(Z): iX = iX + 1
                    Case 13: If iNakIncAbhijit(Z) = 27 Then Txt = Txt & " " & sPltNam(Z): iX = iX + 1
                    Case 27: If iNakIncAbhijit(Z) = 13 Then Txt = Txt & " " & sPltNam(Z): iX = iX + 1
                    Case 14: If iNakIncAbhijit(Z) = 26 Then Txt = Txt & " " & sPltNam(Z): iX = iX + 1
                    Case 26: If iNakIncAbhijit(Z) = 14 Then Txt = Txt & " " & sPltNam(Z): iX = iX + 1
                    Case 15: If iNakIncAbhijit(Z) = 25 Then Txt = Txt & " " & sPltNam(Z): iX = iX + 1
                    Case 25: If iNakIncAbhijit(Z) = 15 Then Txt = Txt & " " & sPltNam(Z): iX = iX + 1
                End Select
            End If
        Next Z
        If iX > 0 Then sResult = sResult & " Vedh"

        Txt = ""
        iX = 0
        For Z = 2 To 10
            iX = iNakIncAbhijit(Z) - iNakIncAbhijit(3) + 1
            If iX = 14 Then Txt = Txt & " " & sPltNam(Z): iX = iX + 1
        Next
        If Txt <> "" Then sResult = sResult & " Jaamitra"

        Txt = ""
        dX = FNFR((dPlt(2) / 30)) * 30
        If (dX < 2) Or (dX > 9 And dX < 11) Or (dX > 18 And dX < 20) Or (dX > 28 And dX < 29) Then
            Txt = "Baana"
        End If
        If Txt <> "" Then sResult = sResult & " Baana"

        iX = iFNR(iNakIncAbhijit(3) - iNakIncAbhijit(2), 28) + 1
        If (iX Mod 2 = 1) And
           (iYogNum = 1 Or iYogNum = 6 Or iYogNum = 9 Or iYogNum = 10 Or
            iYogNum = 13 Or iYogNum = 15 Or iYogNum = 17 Or iYogNum = 19 Or iYogNum = 27) Then
            sResult = sResult & " Ekargal"
        End If

        iX = iFNR(iNakIncAbhijit(3) - iNakIncAbhijit(2), 28) + 1
        If iX = 5 Or iX = 7 Or iX = 8 Or iX = 10 Or iX = 14 Or iX = 15 Or
           iX = 18 Or iX = 19 Or (iX >= 21 And iX <= 25) Then
            sResult = sResult & " Upgraha"
        End If

        iX = CInt(FNTGR(dPlt(2)) + 1)
        iY = CInt(FNTGR(dPlt(3)) + 1)
        If (iX = 1 And iY = 5) Or (iX = 5 And iY = 1) Or
           (iX = 2 And iY = 10) Or (iX = 10 And iY = 2) Or
           (iX = 3 And iY = 9) Or (iX = 9 And iY = 3) Or
           (iX = 4 And iY = 8) Or (iX = 8 And iY = 4) Or
           (iX = 6 And iY = 12) Or (iX = 12 And iY = 6) Or
           (iX = 7 And iY = 11) Or (iX = 11 And iY = 7) Then
            sResult = sResult & " Kranti Samya"
        End If

        If sResult = "" Then sX = "" Else sX = " dosha"
        Marriage_Muhurata_10Dosh = sResult & sX
    End Function
End Module
