' VB6: zVariables. Declarations only. NakNumber is Object because VB6 typed only the last name in that Dim.

Public Module zVariables
    Public Const dRCN As Double = 57.2957795

    Public sConnectionString As String
    Public rsPlaceSub As New AdoRs
    Public rsPlaceSub1 As New AdoRs
    Public sSqlQuery As String
    Public sSqlQuery1 As String
    Public sCol As String
    Public sRow As String

    Public bCalcSunMonOnly As Boolean
    Public bNow As Boolean

    Public dX As Double
    Public dY As Double
    Public dData(30) As Double
    Public dAry(20) As Double

    Public iAry(20) As Integer
    Public iLen As Integer
    Public iTb As Integer
    Public iX As Integer
    Public iY As Integer
    Public iZ As Integer
    Public X As Integer
    Public Y As Integer
    Public Z As Integer

    Public Txt As String
    Public Txt1 As String
    Public Txt2 As String
    Public Txt3 As String
    Public sTxt As String
    Public sTxt1 As String
    Public sTxt2 As String
    Public sX As String
    Public sY As String
    Public sZ As String
    Public Tx As String
    Public sResult As String
    Public sData() As String
    Public sAry(20) As String
    Public sCompanyName As String

    Public sFault As String
    Public sFilePath As String
    Public sFileName As String
    Public sDirectory As String
    Public sChoice As String
    Public sDisplayMode As String

    Public sFontName As String
    Public ibkNewPage As Integer
    Public iLM As Integer
    Public iDescM As Integer
    Public iLnl As Integer
    Public iSp As Integer
    Public iSp1 As Integer
    Public iSp2 As Integer
    Public iSp3 As Integer
    Public iSp4 As Integer

    Public dtDate As Date
    Public dtBirth As Date
    Public dBirthTime As Double
    Public dTimeZone As Double
    Public dLong As Double
    Public dLatt As Double
    Public dSummerTime As Double
    Public sNativeName As String
    Public sGender As String
    Public sNickName As String
    Public sFatherName As String
    Public sBirthDt As String
    Public sPresentDate As String
    Public sBirthTime As String
    Public sBirthPlace As String
    Public sCountry As String
    Public sSummerTime As String
    Public sWarTimeCorr As String
    Public iRasiNum_M As Integer
    Public iRasiNum_F As Integer
    Public sNativeName_M As String
    Public sNativeName_F As String
    Public sBirthTime24Hr As String
    Public sRef As String
    Public sEngDayOfWeek As String

    Public dJD As Double
    Public dJDF As Double
    Public dJDsr As Double
    Public dSiderealTime As Double
    Public dDinmaan As Double
    Public dBirthIstKalGp As Double
    Public dPlt(12) As Double
    Public dPltS(12) As Double
    Public dAyanamsa As Double
    Public dRahuTrue As Double
    Public dGati(10) As Double
    Public dMeanPlanet(9) As Double
    Public dShighroch(8) As Double
    Public iVM(11) As Integer
    Public iUA(10) As Integer
    Public Pages_Reqd As Integer
    Public sPltNam(12) As String
    Public sPltNamFulHin(12) As String
    Public sVakMar(11) As String
    Public sUdayAsta(11) As String
    Public sSunRiseTime As String
    Public sSunSetTime As String
    Public dSunRiseTime As Double
    Public dSunSetTime As Double
    Public dJDFsr As Double
    Public dJDFss As Double

    Public iRasi(10) As Integer
    Public iRsi(10) As Integer
    Public iSodasV As Integer
    Public iSodsVrg(16, 10) As Integer
    Public dBhavSpasta(27) As Double
    Public dDCL(10) As Double
    Public dLTP(10) As Double
    Public iHsBalPerc(12) As Double
    Public iGBPerc(8) As Double
    Public iHsOfPlt(10) As Double
    Public HL(12) As Integer
    Public sPanchMatri(8, 8) As String
    Public sSodsVrgNam(16) As String

    Public iBirthNakNum As Integer
    Public iBirthNakCharan As Integer
    Public iVaarAnkHindu As Integer
    Public iBirthTitNum As Integer
    Public sRashiNameFrom As String
    Public sNameLetter As String
    Public sBirthNakNam As String
    Public sPayaNam As String
    Public sAyanNam As String
    Public sGolaName As String
    Public sRituName As String
    Public sPakshName As String
    Public sVaarHindu As String
    Public sYoni As String
    Public sGana As String
    Public sNadi As String
    Public sYunja As String
    Public sVrn As String
    Public sVsy As String
    Public sHnsk As String
    Public sVrgNam As String
    Public sBirthYogNam As String
    Public sBirthTitNam As String
    Public sBirthKrnNam As String
    Public sSaurMonthName As String
    Public iBirthYogNum As Integer

    Public sRashiName As String
    Public sSunSignName As String
    Public sUchhadi_Avstha(10) As String
    Public sDashaString(9, 9) As String
    Public iPrabhavadiSamvatsarNum As Integer
    Public sPrabhavadiSamvatsarNam As String
    Public sBrg As String
    Public sYog_Forms(999) As String

    Public dBhavLgn As Double
    Public dHoraLgn As Double
    Public dGhatiLgn As Double
    Public dVrndLgn As Double
    Public dPranPadIshat As Double
    Public dPranPadLgn As Double
    Public iKundaliTabSetting As Integer

    Public Lag As Integer
    Public Sun As Integer
    Public Mon As Integer
    Public Mar As Integer
    Public Mer As Integer
    Public Jup As Integer
    Public Ven As Integer
    Public Sat As Integer
    Public Rah As Integer
    Public Ket As Integer

    Public Lag1 As Integer
    Public Sun1 As Integer
    Public Mon1 As Integer
    Public Mar1 As Integer
    Public Mer1 As Integer
    Public Jup1 As Integer
    Public Ven1 As Integer
    Public Sat1 As Integer
    Public Rah1 As Integer
    Public Ket1 As Integer

    Public dNakshatarDecimal As Double
    Public NakNumber(10) As Object
    Public NakCharan(10) As Integer
    Public sAge As String
End Module
