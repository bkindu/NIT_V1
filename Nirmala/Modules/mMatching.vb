' VB6: mMatching. 36-part rashi/nakshatra melapak from MatchDet.
Imports Microsoft.Data.SqlClient

Public Module mMatching

    Private sRsiNak36(36) As String, sPercent As String
    Private sDosh As String
    ' Shadows the global iSp. Ql does not read this copy.
    Private iSp As Integer

    ' VB6: Matching_for_27Nak
    Public Sub Matching_for_27Nak()
        Dim sNatives36thPart As Integer, iPartnerz36thPart As Integer
        Dim sGunStr As String
        Dim iDosNumber As Integer
        Dim sTxt As String

        iLM = 10
        iDescM = 12
        iSp = 10
        iLnl = 80

        iRasi(3) = CInt(FNTGR(dPltS(3)) + 1)

        PrintTopMargin6Rows()
        PrintTxtCentered50(sCompanyName)
        PrintTxtCentered50("MELAPAK SARANI")

        tt("")
        tt(Space(iLM) & StrDup(iLnl, "-"))
        tt(Space(iLM) & Space(4) & Ql("Rasi of", 13) & Ql("Nakshatar", 13) & Ql("Matching", 10) & Ql("Dosha", 10) & Ql("Remarks", 16) & Ql("Percentage", 10))
        tt(Space(iLM) & Space(4) & Ql("partner", 13) & Ql("of partner", 13) & "guna")
        tt(Space(iLM) & StrDup(iLnl, "-"))

        sRsiNak36(1) = "1.  Mesha        Aswini  "
        sRsiNak36(2) = "      ''         Bharani "
        sRsiNak36(3) = "      ''         Kritika "
        sRsiNak36(4) = "2.  Vrisha       Kritika "
        sRsiNak36(5) = "      ''         Rohini  "
        sRsiNak36(6) = "      ''         Mrigsira"
        sRsiNak36(7) = "3.  Mithuna      Mrigsira"
        sRsiNak36(8) = "      ''         Ardra   "
        sRsiNak36(9) = "      ''         Punarvasu"
        sRsiNak36(10) = "4.  Karka        Punarvasu"
        sRsiNak36(11) = "      ''         Pusya"
        sRsiNak36(12) = "      ''         Aslesha"
        sRsiNak36(13) = "5.  Simha        Magha  "
        sRsiNak36(14) = "      ''         P.Phalg."
        sRsiNak36(15) = "      ''         U.Phalg."
        sRsiNak36(16) = "6.  Kanya        U.Phalg."
        sRsiNak36(17) = "      ''         Hasta   "
        sRsiNak36(18) = "      ''         Chitra  "
        sRsiNak36(19) = "7.  Tula         Chitra  "
        sRsiNak36(20) = "      ''         Swati   "
        sRsiNak36(21) = "      ''         Vishakha"
        sRsiNak36(22) = "8.  Vrischika    Vishakha"
        sRsiNak36(23) = "      ''         Anuradha"
        sRsiNak36(24) = "      ''         Jyestha "
        sRsiNak36(25) = "9.  Dhanu        Moola   "
        sRsiNak36(26) = "      ''         P.Sadha "
        sRsiNak36(27) = "      ''         U.Sadha "
        sRsiNak36(28) = "10. Makar        U.Sadha "
        sRsiNak36(29) = "      ''         Sravana "
        sRsiNak36(30) = "      ''         Dhanistha"
        sRsiNak36(31) = "11. Kumbha       Dhanistha"
        sRsiNak36(32) = "      ''         Satbhisaj"
        sRsiNak36(33) = "      ''         P.Bhadra "
        sRsiNak36(34) = "12. Meena        P.Bhadra "
        sRsiNak36(35) = "     ''          U.Bhadra "
        sRsiNak36(36) = "     ''          Revati   "

        iX = 1
        If iRasi(3) > 4 Then iX = 2
        If iRasi(3) > 8 Then iX = 3
        sNatives36thPart = iRasi(3) + iBirthNakNum - iX

        iX = 0

        For iPartnerz36thPart = 1 To 36
            sTxt = "Field" & sNatives36thPart
            If sGender = "Female" Then
                Dim rsF = modDB.ExecuteQuery("SELECT * FROM MatchDet WHERE ID = @ID", New SqlParameter("@ID", sNatives36thPart))
                sTxt = "Field" & iPartnerz36thPart
                sGunStr = CStr(rsF.Rows(0)(sTxt))
            Else
                Dim rsM = modDB.ExecuteQuery("SELECT [" & sTxt & "] FROM MatchDet WHERE ID = @ID", New SqlParameter("@ID", iPartnerz36thPart))
                sGunStr = CStr(rsM.Rows(0)(sTxt))
            End If

            dX = 0
            dY = 0
            For iZ = 1 To 8
                Txt = Mid(sGunStr, iZ, 1)
                If Txt = "A" Then
                    dX = 0.5
                ElseIf Txt = "9" Then
                    dX = 1.5
                Else
                    dX = CDbl(Txt)
                End If
                dY = dY + dX
            Next iZ

            If dY < 15 Then
                sResult = "UNSUITABLE"
            ElseIf dY > 15 And dY < 18 Then
                sResult = "MARGINAL"
            ElseIf dY >= 18 And dY < 30 Then
                sResult = "SUITABLE"
            ElseIf dY >= 30 Then
                sResult = "VERY GOOD"
            End If

            dX = Math.Round(dY / 36 * 100, 2)
            sPercent = Format(dX, "00.00") & " %"

            iDosNumber = 0
            Txt = Mid(sGunStr, 10)
            For Z = 1 To Len(Txt)
                iDosNumber = iDosNumber + 1
                If Z = 1 Then sDosh = Left(Txt, 1)
                If Z > 1 Then sDosh = sDosh & ", " & Mid(Txt, iDosNumber, 1)
            Next Z

            tt(Space(iLM) &
                Ql(sRsiNak36(iPartnerz36thPart), 30) &
                Ql(Format(dY, "00.00"), 10) &
                Ql(sDosh, 10) &
                Ql(sResult, 15) &
                sPercent)
        Next iPartnerz36thPart

        tt(Space(iLM) & StrDup(iLnl, "-"))
        tt(Space(iLM) & "Dosh number '0' means that no DOSH (fault) is present in matching.")
        tt(Space(iLM) & "  ''    ''  '1' means that GAN DOSH  ''    ''   ''     ''   ")
        tt(Space(iLM) & "  ''    ''  '2' means that YONI DOSH ''    ''   ''     ''   ")
        tt(Space(iLM) & "  ''    ''  '3' means that NADI DOSH ''    ''   ''     ''   ")
        tt(Space(iLM) & "  ''    ''  '4' means that BHAKUT (6-8)    ''   ''     ''   ")
        tt(Space(iLM) & "  ''    ''  '5' means that BHAKUT (9-5)    ''   ''     ''   ")
        tt(Space(iLM) & "  ''    ''  '6' means that BHAKUT (2-12)   ''   ''     ''   ")
        tt(Space(iLM) & "  ''    ''  '7' is meant for FEMALE KUNDALI only")
        tt(Space(iLM) & "             (means that nakshatar of KANYA comes before VAR's naksatar")
        tt(Space(iLM) & "IN CASE OF 'MARGINAL' MATCHING IN ABOVE TABLE OR  FOR MATCHING WITH")
        tt(Space(iLM) & "A SELECTED PARTNER, YOU MAY CONTACT US FOR DEEPER MATCHING.")

        Print_NewPage()
    End Sub
End Module
