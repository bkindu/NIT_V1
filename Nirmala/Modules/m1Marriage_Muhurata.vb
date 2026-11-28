' VB6: m1Marriage_Muhurata. Vivah muhurta dates, lagna, Surya/Guru shuddhi.
Imports Microsoft.Data.SqlClient

Public Module m1Marriage_Muhurata

    Private iRasi_M(10) As Integer, iRasi_F(10) As Integer, iSaahaSurajRasi As Integer
    Private sSurPuja As String, sGurPuja As String

    ' VB6: Marriage_Muhuratas
    Public Sub Marriage_Muhuratas(ByVal iRasiNum_M As Integer, ByVal iRasiNum_F As Integer, ByVal sNativeName_M As String, ByVal sNativeName_F As String)
        Dim dtHindu As Date
        Dim dLgnBegTime As Double, dLgnEndTime As Double
        Dim iVivLgnNum As Integer
        Dim sSurajGuru_Shudhi As String = ""
        Dim sRemark As String = ""
        Dim sMarriage_Dt_Puja As String = ""
        Dim sOptedMonthYear As String = ""
        Dim entry = Application.OpenForms.OfType(Of aData_Entry)().FirstOrDefault()
        Dim rsiWise As Boolean = entry IsNot Nothing AndAlso entry.cbMuhuratRsiwise.Checked
        Dim noRsi As Boolean = entry IsNot Nothing AndAlso entry.cbMuhuratNoRsi.Checked

        If Not rsiWise Then
            iRasiNum_F = 13
            iRasiNum_M = 13
        End If

        tt("")
        tt("")
        tt(StrDup(76, "="))
        tt("ALL THE MARRIAGE MUHURATS FOR PLACE: " & UCase(sBirthPlace))
        tt("NOTE: Indian astrology considers Vaar (day of week) from Sunrise to the next Sunrise. Therefore, for the sake of exact calculation If time of marriage lagan is between midnight to next sunrise, " &
           "i.e. from 00.00 hours (midnight) to about 06.00 hours (next Sunrise), it should be treated as the time of next date, e.g., 25:33hr is 01:33hr of the next English date. Out of given Muhuratas, selected" &
           "Muhuratas are tobe corrected for +-5 minutes by astrologer. These are directly usable for North India. For other place, displays approximation.")
        tt("")

        If rsiWise Then
            tt("(Considering Janam Rashi of Boy and Girl)")
            tt(" Janam Rashi of the Boy  : " & RsiNum2RsiName(iRasiNum_M))
            tt(" Janam Rashi of the Girl : " & RsiNum2RsiName(iRasiNum_F))
        Else
            tt("(Observing all essential Muhurta-Precautions but without Considering Janam Rashi of the Boy and the Girl)")
        End If

        Dim rs_M = modDB.ExecuteQuery("SELECT * FROM VivahMuhurtaDates WHERE ID = @ID", New SqlParameter("@ID", iRasiNum_M))
        Dim rs_F = modDB.ExecuteQuery("SELECT * FROM VivahMuhurtaDates WHERE ID = @ID", New SqlParameter("@ID", iRasiNum_F + 12))
        If rs_M.Rows.Count > 0 AndAlso rs_F.Rows.Count > 0 Then
        Dim rowM = rs_M.Rows(0)
        Dim rowF = rs_F.Rows(0)

        For iCol = 1 To rs_F.Columns.Count - 1
            Dim girlVal = rowF(iCol)
            If IsDBNull(girlVal) Then GoTo ReadNxtRec
            dtHindu = CDate(girlVal)

            Dim boyVal = rowM(iCol)
            If IsDBNull(boyVal) OrElse CStr(boyVal) = "" OrElse CStr(girlVal) = "" Then
                If Not noRsi Then GoTo ReadNxtRec
            End If

            If dtHindu < Today.AddDays(15) Then GoTo ReadNxtRec

            Dim puja = modDB.ExecuteQuery("SELECT * FROM VivahMuhurtaPuja WHERE Muhurta_Dt = @dt", New SqlParameter("@dt", dtHindu))
            If puja.Rows.Count = 0 Then
                MsgBox("Marriage Muhurata date " & dtHindu & " not found in VivahMuhurtaPuja")
                GoTo ReadNxtRec
            End If
            Dim pujaRow = puja.Rows(0)

            For iC_Lgn = 0 To puja.Columns.Count - 1
                sRemark = ""
                If iC_Lgn = 0 Then
                    dtHindu = CDate(pujaRow(iC_Lgn))
                    Dim shown = Format(dtHindu, "dd-mmm-yy")
                    Txt1 = Chr(13) & shown
                    dJDF = DT2JDF(CDate(shown), 10, dTimeZone, sCountry, sSummerTime)
                    iX = CInt(Int(dJDF) Mod 7 + 1)
                    sX = " " & CStr(Choose(iX, "Sun", "Mon", "Tue", "Wed", "Thu", "Fri", "Sat"))
                    Txt1 = Txt1 & sX & ":"
                Else
                    If Not IsDBNull(pujaRow(iC_Lgn)) Then
                        If iC_Lgn = 1 Or iC_Lgn = 3 Or iC_Lgn = 5 Or iC_Lgn = 7 Or iC_Lgn = 9 Or iC_Lgn = 11 Then
                            iVivLgnNum = CInt(pujaRow(iC_Lgn))
                            If Not IsDBNull(pujaRow(iC_Lgn + 1)) Then
                                sRemark = CStr(pujaRow(iC_Lgn + 1))
                            End If
                            If iVivLgnNum = 13 Then
                                Txt1 = Txt1 & " " & Godhuli_LagnaTimeZST(dtHindu, dLong, dLatt, dTimeZone, sSummerTime) & ","
                            Else
                                sSurajGuru_Shudhi = SUR_GUR_Shudhi(dtHindu, dJDF, Z)
                                Txt1 = Txt1 & " " & RsiNum2RsiName(iVivLgnNum)
                                iX = iVivLgnNum * 30 - 30
                                iY = iX + 30
                                If iY > 360 Then iY = 30
                                dJD = DT2JD(dtHindu)
                                dLgnBegTime = Lagnodya_Kaal_ZST(dJD, dLong, dLatt, iX, dTimeZone, sSummerTime)
                                dLgnEndTime = Lagnodya_Kaal_ZST(dJD, dLong, dLatt, iY, dTimeZone, sSummerTime)
                                Txt1 = Txt1 & " {" & Trim(Kla(FNDM(dLgnBegTime))) & " to " & Trim(Kla(FNDM(dLgnEndTime))) & "hr} "
                                If Trim(sRemark) <> "" Then
                                    Txt1 = Txt1 & " " & sRemark & "."
                                Else
                                    Txt1 = RTrim(Txt1) & "."
                                End If
                            End If
                        End If
                    End If
                End If
            Next iC_Lgn

            If Not rsiWise Then
                sMarriage_Dt_Puja = sMarriage_Dt_Puja & vbCrLf & Txt1
            Else
                sMarriage_Dt_Puja = sMarriage_Dt_Puja & vbCrLf & Txt1 & " " & sSurajGuru_Shudhi
            End If
ReadNxtRec:
        Next iCol
        End If

        If sMarriage_Dt_Puja = "" Then
            sMarriage_Dt_Puja = vbCrLf & vbCrLf & Space(5) & StrDup(10, "-") &
                "There is no valid Marriage Muhurat available in " & sOptedMonthYear & " for the given date/time of the Boy & the Girl" &
                Space(5) & StrDup(10, "-") & vbCrLf
        End If

        Tx = Tx & Chr(13) & sMarriage_Dt_Puja
    End Sub

    ' VB6: SUR_GUR_Shudhi
    Public Function SUR_GUR_Shudhi(ByVal dt2Check As Date, ByVal julianDay As Double, ByVal sunSlot As Integer, Optional ByVal boyRashi As Integer = -1, Optional ByVal girlRashi As Integer = -1) As String
        Dim iSaahaGuruRasi As Integer, Diff As Integer
        If boyRashi >= 0 Then iRasi_M(3) = boyRashi
        If girlRashi >= 0 Then iRasi_F(3) = girlRashi

        bCalcSunMonOnly = True
        PlanetsLongLattDeclRet(julianDay)
        bCalcSunMonOnly = False

        iSaahaSurajRasi = CInt(FNTGR((dPlt(sunSlot)) / 30) + 1)

        Diff = iFNR(iSaahaSurajRasi - iRasi_M(3), 12) + 1

        sSurPuja = ""
        If Diff = 4 Or Diff = 8 Or Diff = 12 Or Diff = 1 Or Diff = 7 Or Diff = 2 Or Diff = 5 Or Diff = 9 Then
            sSurPuja = "Surya Pooja"
        End If

        sGurPuja = ""

        If dt2Check > #4/5/2021# Then
            iSaahaGuruRasi = 0
        ElseIf dt2Check >= #11/20/2020# Then
            iSaahaGuruRasi = 10
        ElseIf dt2Check >= #7/1/2020# Then
            iSaahaGuruRasi = 9
        ElseIf dt2Check >= #3/29/2020# Then
            iSaahaGuruRasi = 10
        ElseIf dt2Check >= #11/4/2019# Then
            iSaahaGuruRasi = 9
        ElseIf dt2Check >= #4/25/2019# Then
            iSaahaGuruRasi = 8
        ElseIf dt2Check >= #3/27/2019# Then
            iSaahaGuruRasi = 9
        ElseIf dt2Check >= #10/11/2018# Then
            iSaahaGuruRasi = 8
        ElseIf dt2Check >= #9/12/2017# Then
            iSaahaGuruRasi = 7
        ElseIf dt2Check >= #8/11/2016# Then
            iSaahaGuruRasi = 6
        End If

        If iSaahaGuruRasi = 0 Then
            sGurPuja = "Not checked"
        Else
            Diff = iFNR(iSaahaGuruRasi - iRasi_F(3), 12) + 1
            If Diff = 4 Or Diff = 8 Or Diff = 12 Then
                sGurPuja = "Guru Pooja (very inauspicous)"
            ElseIf Diff = 1 Or Diff = 3 Or Diff = 6 Or Diff = 10 Then
                sGurPuja = "Guru Pooja"
            End If
        End If

        SUR_GUR_Shudhi = Trim(sSurPuja & "  " & sGurPuja)
    End Function
End Module
