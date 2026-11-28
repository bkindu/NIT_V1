' VB6: rLalKitab.bas
Public Module rLalKitab
Dim iLagan As Integer, iRow_of_AgeYr As Integer
Dim HsOfGrV(12) As Integer
Public Sub Lal_Kitab()
    'Jyotish Ki Lal Kitab  "UPAYLK      Originally coded around 26.8.96
    'Revision of Code - 30.9.2001
    '2nd Revision for conversion into VB.Net May-2011.
    'Converted into ASP.net 26-Jan-12
    'Edited during Apr-2013
    '----------------------------------------
    Dim HsOfGrV(12) As Integer, iBirthRsi(10) As Integer, iHsOfPltJnm(12) As Integer, iHsOfPltVP(12) As Integer
    Dim iVarshRsi(10) As Integer
    '-----------------------------------------------------------------
    'Settings
    iLM = 10 'Default value, reiterated to be safe
    iSp = 7
    iLnl = 80 'Default value
    Tx = "": sTxt = ""
    '--------------------------------------------------
    'Planets at Birth time
    iLagan = FNTGR(FNQ(dPlt(1))) + 1   'Lagan
    For Z = 1 To 10
        dPltS(Z) = FNQ(dPlt(Z))
        iBirthRsi(Z) = FNTGR((dPlt(Z)) / 30) + 1   'Rasi of planet
        iHsOfPlt(Z) = iFNR(iBirthRsi(Z) - iLagan, 12) + 1 'House of planet
        iHsOfPltJnm(Z) = iHsOfPlt(Z)
    Next Z
    '--------------------------------------------------
    iRow_of_AgeYr = year(Now) - year(dtBirth)
    '--------------------------------------------------
    sConnectionString = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" & sFilePath & "\Indu.mdb;Persist Security Info=False"
    rsPlaceSub = New AdoRs()
    sSqlQuery = "Select * from Lal_Kitab_Digits  where ID =" & iRow_of_AgeYr
    rsPlaceSub.OpenQ(sSqlQuery)
    ' VB6: recordset EOF was not checked. Lal_Kitab_Digits holds years 1 to 110, so year of age 0 (birth year) has no row.
    If rsPlaceSub.IsEOF Then
        Tx = "Lal Kitab has no digit row for year of age " & Trim(CStr(iRow_of_AgeYr)) & ". The table covers years 1 to 110."
        rsPlaceSub.Close()
        Exit Sub
    End If
        HsOfGrV(1) = rsPlaceSub.Field("Field1")
        HsOfGrV(2) = rsPlaceSub.Field("Field2")
        HsOfGrV(3) = rsPlaceSub.Field("Field3")
        HsOfGrV(4) = rsPlaceSub.Field("Field4")
        HsOfGrV(5) = rsPlaceSub.Field("Field5")
        HsOfGrV(6) = rsPlaceSub.Field("Field6")
        HsOfGrV(7) = rsPlaceSub.Field("Field7")
        HsOfGrV(8) = rsPlaceSub.Field("Field8")
        HsOfGrV(9) = rsPlaceSub.Field("Field9")
        HsOfGrV(10) = rsPlaceSub.Field("Field10")
        HsOfGrV(11) = rsPlaceSub.Field("Field11")
        HsOfGrV(12) = rsPlaceSub.Field("Field12")
    rsPlaceSub.Close()
    'HOUSES OF PLANETS FOR VARSH-KUNDLI
    '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    'TO CALCULATE VARSH PLANETS
    'To find House Number from a given data of Lal-Kitab's datafile.
    'DataFile has 100 years of life and against years there are
    '12 houses in whole table. Against each year and below each house,
    'a number, 1 thru 12, is given which indicates that a planet
    'located in 1st house of Janam-Kundli will be placed in given
    'number of house.
    For Z = 2 To 10
        For Y = 1 To 12
            If iHsOfPlt(Z) = Y Then
                iHsOfPlt(Z) = HsOfGrV(Y)
                iHsOfPltVP(Z) = HsOfGrV(Y)
                Exit For
            End If
        Next Y
    Next Z
    '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    For Z = 2 To 10
        iVarshRsi(Z) = iFNR(iHsOfPlt(Z) + iLagan - 1, 12)
        If iVarshRsi(Z) = 0 Then iVarshRsi(Z) = 12
    Next Z
    '=============================================================================
    'PRINTING STARTS FROM HERE
    Tx = Space(5) & sCompanyName
    tt ("")
    Txt = "VARSH PHAL OF " & sNativeName
    tt (Space(45 - Len(Txt) / 2) & Txt)
    Txt = "(For year of age = " & Trim(CStr(iRow_of_AgeYr)) & ") AS PER 'JYOTISH KI LAL-KITAB'"
    tt (Space(45 - Len(Txt) / 2) & Txt)
    iLen = Len(sBirthPlace): iLen = 45 - (iLen + 25 + 11 + 8) / 2
    tt (Space(iLen) & "Dt of birth : " & sBirthDt & " (" & Trim(sBirthTime) & ")" & "  Place : " & sBirthPlace)
    tt ("")
    'Printing of JANAM KUNDALI
    Txt = "JANAM KUNDLI"
    iLen = 47 - Len(Txt) / 2
    tt (Space(iLen) & Txt)
    'For use in Printing of Kundali
    Lag = iBirthRsi(1): Sun = iBirthRsi(2): Mon = iBirthRsi(3): Mar = iBirthRsi(4): Mer = iBirthRsi(5)
    Jup = iBirthRsi(6): Ven = iBirthRsi(7): Sat = iBirthRsi(8): Rah = iBirthRsi(9): Ket = iBirthRsi(10)
    tt (Print_Kundli_Sng)
    '---------------------------------------------------------------
    'Printing of VARSHA KUNDALI
    tt ("")
    Txt = "VARSH KUNDLI"
    iLen = 47 - Len(Txt) / 2
    tt (Space(iLen) & Txt)
    'LAG = iVarshRsi(1):
    Sun = iVarshRsi(2): Mon = iVarshRsi(3): Mar = iVarshRsi(4): Mer = iVarshRsi(5)
    Jup = iVarshRsi(6): Ven = iVarshRsi(7): Sat = iVarshRsi(8): Rah = iVarshRsi(9): Ket = iVarshRsi(10)
    tt (Print_Kundli_Sng)
    '=============================================================================
    'There are two options for Lal-Kitab Phaladesh
    '(i)  Remedies as per Janam-Kundli and
    '(ii) as per Varsh Kundli.
    'Janam-Kundli or Varsh-Kundli Remedies are selected here.
    '---------------------------------------------------------------
    If EntryForm().Opt_LalKitabJanam.Checked Then
        tt ("")
        tt (Space(iLM) & StrDup(iLnl, ("-")))
        Txt = "REMEDIES ARE GIVEN FOR JANAM KUNDALI (VARSH-KUNDALI REMEDIES ARE GIVEN SEPARATELY)"
        tt (Space(50 - Len(Txt) / 2) & Txt)
        For Y = 2 To 9: iHsOfPlt(Y) = iHsOfPltJnm(Y): Next Y
    Else
        tt ("")
        tt (Space(iLM) & StrDup(iLnl, ("-")))
        Txt = "REMEDIES ARE GIVEN FOR VARSH KUNDALI (JANAM-KUNDALI REMEDIES ARE GIVEN SEPARATELY)"
        tt (Space(50 - Len(Txt) / 2) & Txt)
        For Z = 2 To 10
            iHsOfPlt(Z) = iHsOfPltVP(Z)
        Next Z
    End If
    '---------------------------------------------------------------
    Call Print_NewPage
    tt ("...") 'Code to find the point upto which text will be converted into English. In case, Reading is required in Punjabi..
    '---------------------------------------------------------------
    If EntryForm().Opt_Font_E.Checked Then
        sCol = "Lal_Kitab_E"
    ElseIf EntryForm().Opt_Font_H.Checked Then
        sCol = "Lal_Kitab_E"
        MsgBox("Phaladesh in Hindi not available")
        Exit Sub
    ElseIf EntryForm().Opt_Font_P.Checked Then
        sCol = "Lal_Kitab_P"
        sSqlQuery = "Select * from Plt9xHs12_Reading  where ID = 109"
        rsPlaceSub.OpenQ(sSqlQuery)
        If Not rsPlaceSub.IsEOF Then tt (rsPlaceSub.Field(sCol))
        rsPlaceSub.Close()
    End If
    '---------------------------------------------------------------
    '@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@
    For Y = 1 To 9
        For Z = 1 To 12
                If iHsOfPlt(Y + 1) = Z Then
                    sFileName = "SUNMONMARMERJUPVENSATRAHKET"
                    X = Y * 3 - 2
                        sFileName = Mid(sFileName, X, 3) & "-" & Trim(CStr(Z))
                        sSqlQuery = "Select * from Plt9xHs12_Reading  where Plt_Hs_Num ='" & sFileName & "'"
                        rsPlaceSub.OpenQ(sSqlQuery)
                        If Not rsPlaceSub.IsEOF Then tt (rsPlaceSub.Field(sCol))
                        rsPlaceSub.Close()
                End If
        Next Z
    Next Y
    '@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@
End Sub
    Private Function EntryForm() As aData_Entry
        Return Application.OpenForms.OfType(Of aData_Entry)().FirstOrDefault()
    End Function
End Module
