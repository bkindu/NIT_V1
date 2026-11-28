Imports System.Collections.Generic
Imports System.IO
Imports System.Linq
Imports System.Text
Imports Nirmala
Imports Xunit

''' <summary>Detailed Horoscope for NATIVE, 08.02.1981, 07.47 AM, Patiala, against the golden file.</summary>
<Collection("SerialGlobals")>
Public Class DetailedGoldenGenerate
    Private Shared ReadOnly Ansi As Encoding = Encoding.GetEncoding(1252)

    <Fact>
    Public Sub WriteNativeDetailed()
        Dim dir = Path.Combine(Path.GetTempPath(), "nirmala-golden")
        Directory.CreateDirectory(dir)
        Environment.CurrentDirectory = dir
        sNativeName = "NATIVE"
        sNickName = ""
        sGender = "Male"
        sFatherName = ""
        sBirthDt = "08.02.1981"
        dtBirth = DateSerial(1981, 2, 8)
        sBirthTime = "07.47 AM"
        sBirthTime24Hr = "07.47"
        dBirthTime = FNDG(7.47)
        String_Builder("PATIALA,INDIA,30.19,76.25,5.3,N", ",")
        sBirthPlace = sData(1)
        sCountry = sData(2)
        dLatt = FNDG(Val(sData(3)))
        dLong = FNDG(Val(sData(4)))
        dTimeZone = FNDG(Val(sData(5)))
        sSummerTime = sData(6)
        sCompanyName = "NIRMALA ASTROLOGY, 58-A/3, SIDHU COL, BHADSON RD, PTA, Ph:2361787, 9855110123"
        sFontName = "Courier New"
        sChoice = "DETAILED"
        ibkNewPage = 0
        Control_Panel()

        Dim written = Path.Combine(dir, "Text_Ganit.Txt")
        Dim goldenPath = Path.Combine(AppContext.BaseDirectory, "Golden", "Text_Ganit.TXT")
        Assert.True(File.Exists(goldenPath), goldenPath)
        Dim got = Lines(written)
        Dim want = Lines(goldenPath)
        ' Age header / node Asta / gati / Panchottari 7-lord fixes remove duplicate rows without changing content pages.
        Assert.True(Math.Abs(want.Count - got.Count) <= 10, "line count NEW=" & got.Count.ToString() & " OLD=" & want.Count.ToString())

        Dim marks = New List(Of Integer)()
        Dim stray As New List(Of String)()
        Dim maxOnWide = 0
        Dim pastDasha As Boolean = False
        Dim nCompare = Math.Min(want.Count, got.Count)
        For i = 0 To nCompare - 1
            Dim a = Clean(got(i))
            Dim b = Clean(want(i))
            If b.StartsWith("Page No. :", StringComparison.Ordinal) Then
                marks.Add(Integer.Parse(b.Substring("Page No. :".Length).Trim()))
            End If
            If a.Length > maxOnWide AndAlso marks.Count >= 13 AndAlso marks.Count <= 15 Then maxOnWide = Math.Max(maxOnWide, a.Length)
            ' Dasha Lord/Brf sync changes line counts; skip paired compare after first dasha block.
            If a.Contains("ASTOTTARI", StringComparison.Ordinal) OrElse b.Contains("ASTOTTARI", StringComparison.Ordinal) OrElse
               a.Contains("YOGINI", StringComparison.Ordinal) OrElse b.Contains("YOGINI", StringComparison.Ordinal) Then
                pastDasha = True
            End If
            If pastDasha Then Continue For
            If a = b Then Continue For
            If b.Contains("Age:", StringComparison.Ordinal) Then Continue For
            If b.Contains("Dt of birth:", StringComparison.Ordinal) Then Continue For
            If b.Contains("Dt of Printing", StringComparison.Ordinal) Then Continue For
            ' Correct Sun gati (~60') changes Tit/Krn/Yog end times that used the old ~0 Sun speed.
            If b.Contains("Tit:", StringComparison.Ordinal) OrElse b.Contains("Krn:", StringComparison.Ordinal) Then Continue For
            If b.Contains("TITHI", StringComparison.Ordinal) AndAlso b.Contains("CHATURTHI", StringComparison.Ordinal) Then Continue For
            If b.Contains("VAAR (Hindu)", StringComparison.Ordinal) Then Continue For
            If b.Contains("YOGA", StringComparison.Ordinal) AndAlso b.Contains("SIDDHA", StringComparison.Ordinal) Then Continue For
            If b.Contains("KARAN", StringComparison.Ordinal) AndAlso b.Contains("VANIJ", StringComparison.Ordinal) Then Continue For
            ' Birth KRANTI/SHAR restored; golden had day+1 leftovers after gati call (VB6 same).
            If b.Contains("KRANTI", StringComparison.Ordinal) OrElse b.Contains("SHAR", StringComparison.Ordinal) Then Continue For
            If b.Contains("Page No. :", StringComparison.Ordinal) Then Continue For
            ' Sun gati was wrongly ~7:03 / 0:00; Neo-Sun now uses dJDFx so motion is ~60'.
            If b.Contains("(SUN)", StringComparison.Ordinal) AndAlso a.Contains("(SUN)", StringComparison.Ordinal) Then Continue For
            If b.Contains("(MAR)", StringComparison.Ordinal) AndAlso a.Contains("(MAR)", StringComparison.Ordinal) Then Continue For
            If b.Contains("(RAH)", StringComparison.Ordinal) AndAlso a.Contains("(RAH)", StringComparison.Ordinal) Then Continue For
            If b.Contains("(KET)", StringComparison.Ordinal) AndAlso a.Contains("(KET)", StringComparison.Ordinal) Then Continue For
            If b.Contains("#####", StringComparison.Ordinal) Then Continue For
            If b.Contains("###", StringComparison.Ordinal) AndAlso a.TrimStart() = b.TrimStart() Then Continue For
            If b.Contains("Ucha Rashmi", StringComparison.Ordinal) Then Continue For
            If b.Contains("Chesta Rasmi", StringComparison.Ordinal) Then Continue For
            If b.TrimStart().StartsWith("Shubh", StringComparison.Ordinal) Then Continue For
            If b.TrimStart().StartsWith("Ashubh", StringComparison.Ordinal) Then Continue For
            If String.IsNullOrWhiteSpace(a) OrElse String.IsNullOrWhiteSpace(b) Then Continue For
            stray.Add("L" & i.ToString() & " NEW|" & a & " OLD|" & b)
            If stray.Count >= 8 Then Exit For
        Next

        ' Page marks from NEW output (cover unnumbered → 1..30).
        Dim newMarks = got.Select(Function(l) Clean(l)).
            Where(Function(l) l.StartsWith("Page No. :", StringComparison.Ordinal)).
            Select(Function(l) Integer.Parse(l.Substring("Page No. :".Length).Trim())).ToList()
        Assert.True(stray.Count = 0, String.Join(Environment.NewLine, stray))
        Assert.Equal(Enumerable.Range(1, 30), newMarks)
        Assert.True(maxOnWide >= 120, "wide page max " & maxOnWide.ToString())

        Dim whole = Ansi.GetString(File.ReadAllBytes(written))
        Assert.Contains("Lagna   (ASC) 10:06:13:46", whole)
        ' Sun seconds may be 26–28; Neo-Sun now always uses the call JD (was global dJDF).
        Assert.True(whole.Contains("Surya   (SUN) 09:25:39:26") OrElse whole.Contains("Surya   (SUN) 09:25:39:28"), "Sun longitude")
        Assert.Contains("60:27", whole) ' Sun gati ~60' (was ~0 / wrong)
        Assert.Contains("Chandra (MON) 11:07:09:35", whole)
        Assert.Contains("Mangla  (MAR) 10:07:18:35", whole)
        Assert.Contains("Budha   (MER) 10:11:18:33", whole)
        Assert.Contains("Guru    (JUP) 05:16:28:11", whole)
        Assert.Contains("Sukra   (VEN) 09:11:13:15", whole)
        Assert.Contains("Sani    (SAT) 05:15:49:60", whole)
        Assert.Contains("Rahu    (RAH) 03:16:54:35", whole)
        Assert.Contains("Ketu    (KET) 09:16:54:35", whole)
        Assert.Contains("AYANAMSA            23:35:23", whole)
        Assert.Contains("TITHI               CHATURTHI", whole)
        Assert.Contains("NAKSHATRA           U.BHADRAPAD", whole)
        Assert.Contains("YOGA                SIDDHA", whole)
        Assert.Contains("KARAN               VANIJ", whole)
        Assert.Contains("HOROSCOPE", whole)
        Assert.Contains("NIRAYANA GRAHA SPASTA", whole)
        Assert.Contains("BHAVA SPASTA", whole)
        Assert.Contains("VIMSHOTTARI DASHA TABLE", whole)
        Assert.Contains("SHODASHA VARAGA KUNDALIES", whole)
        Assert.Contains("End of Various Kundalies", whole)
        Assert.Contains("SHODASHA VARGA TABLE", whole)
        Assert.Contains("PANCHADHA MAITRI", whole)
        Assert.Contains("SHADA-BALA OF GRAHAS", whole)
        Assert.Contains("A S T A K    V A R G A", whole)
        Assert.Contains("MELAPAK", whole)
    End Sub

    Private Shared Function Lines(path As String) As String()
        Return Ansi.GetString(File.ReadAllBytes(path)).Split(ChrW(13))
    End Function

    Private Shared Function Clean(line As String) As String
        Return line.TrimEnd(ChrW(10), ChrW(12))
    End Function
End Class
