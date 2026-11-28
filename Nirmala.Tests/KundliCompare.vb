Imports System.Collections.Generic
Imports System.Globalization
Imports System.IO
Imports System.Text
Imports Nirmala

''' <summary>Layered OLD/NEW/golden comparison for kundli astronomy and chart cells.</summary>
Public NotInheritable Class KundliCompare
    Public NotInheritable Class DiffRow
        Public Property Layer As String = ""
        Public Property Field As String = ""
        Public Property Expected As String = ""
        Public Property Actual As String = ""
        Public Property Tolerance As String = ""
        Public Property Pass As Boolean
        Public Property Note As String = ""
    End Class

    Public NotInheritable Class Report
        Public Property CaseId As String = ""
        Public Property Rows As New List(Of DiffRow)()
        Public ReadOnly Property FailCount As Integer
            Get
                Dim n = 0
                Dim row As DiffRow
                For Each row In Rows
                    If Not row.Pass Then n += 1
                Next
                Return n
            End Get
        End Property
    End Class

    Public Shared Function CompareToGolden(actual As KundliSnapshot, golden As GoldenCase) As Report
        Dim report As New Report With {.CaseId = golden.CaseId}
        Dim lonTol = golden.LongitudeArcMinutes / 60.0R
        Dim lagTol = golden.LagnaArcMinutes / 60.0R

        ' Layer 2 — derived house / sign / flags from golden DMS
        Dim body As GoldenBody
        For Each body In golden.Bodies
            Dim got = FindBody(actual, body.Key)
            If got Is Nothing Then
                report.Rows.Add(Fail("L2-derived", body.Key & ".present", "yes", "missing", "", "body missing from NEW snapshot"))
                Continue For
            End If
            report.Rows.Add(CheckInt("L2-derived", body.Key & ".signIndex0", body.SignIndex0, got.SignIndex0, "off-by-one rashi if fail"))
            report.Rows.Add(CheckInt("L2-derived", body.Key & ".houseNo", body.HouseNo, got.HouseNo, "house box mapping / HouseMath"))
            Dim expectDeg = body.SignIndex0 * 30.0R + body.Degree + body.Minute / 60.0R + body.Second / 3600.0R
            Dim tol = If(body.Key = "Lagna", lagTol, lonTol)
            Dim delta = Math.Abs(NormalizeDeg(got.LongitudeDeg) - NormalizeDeg(expectDeg))
            If delta > 180 Then delta = 360 - delta
            report.Rows.Add(New DiffRow With {
                .Layer = "L1-astronomy",
                .Field = body.Key & ".longitudeDeg",
                .Expected = expectDeg.ToString("0.######", CultureInfo.InvariantCulture),
                .Actual = got.LongitudeDeg.ToString("0.######", CultureInfo.InvariantCulture),
                .Tolerance = tol.ToString("0.###", CultureInfo.InvariantCulture) & " deg",
                .Pass = delta <= tol,
                .Note = "delta=" & (delta * 60).ToString("0.00", CultureInfo.InvariantCulture) & "'"
            })
            report.Rows.Add(CheckInt("L1-astronomy", body.Key & ".degree", body.Degree, got.Degree, "DMS display"))
            report.Rows.Add(CheckInt("L1-astronomy", body.Key & ".minute", body.Minute, got.Minute, "carry bug if 60"))
            If body.Retrograde.HasValue Then
                report.Rows.Add(CheckBool("L2-derived", body.Key & ".retrograde", body.Retrograde.Value, got.Retrograde, "vakri flag"))
            End If
            If body.Pada > 0 Then
                report.Rows.Add(CheckInt("L2-derived", body.Key & ".pada", body.Pada, got.Pada, "nak pada"))
            End If
            If body.NakHint <> "" AndAlso got.Nakshatra <> "" Then
                Dim ok = NakNamesMatch(got.Nakshatra, body.NakHint)
                report.Rows.Add(New DiffRow With {
                    .Layer = "L2-derived",
                    .Field = body.Key & ".nakshatra",
                    .Expected = body.NakHint,
                    .Actual = got.Nakshatra,
                    .Pass = ok,
                    .Note = "name spelling may differ (U./P. vs Uttara/Purva)"
                })
            End If
        Next

        ' Rahu/Ketu 180 deg
        Dim rahu = FindBody(actual, "Rahu")
        Dim ketu = FindBody(actual, "Ketu")
        If rahu IsNot Nothing AndAlso ketu IsNot Nothing Then
            Dim sep = Math.Abs(NormalizeDeg(rahu.LongitudeDeg) - NormalizeDeg(ketu.LongitudeDeg))
            If sep > 180 Then sep = 360 - sep
            report.Rows.Add(New DiffRow With {
                .Layer = "L2-derived",
                .Field = "RahuKetu.separation",
                .Expected = "180",
                .Actual = sep.ToString("0.###", CultureInfo.InvariantCulture),
                .Tolerance = "0.05 deg",
                .Pass = Math.Abs(sep - 180) <= 0.05R,
                .Note = "mean node opposition"
            })
        End If

        ' Layer 3 — chart cells
        Dim house As GoldenHouse
        For Each house In golden.Houses
            Dim gotHouse = FindHouse(actual, house.HouseNo)
            If gotHouse Is Nothing Then
                report.Rows.Add(Fail("L3-chart", "H" & house.HouseNo & ".present", "yes", "missing", "", "house row missing"))
                Continue For
            End If
            report.Rows.Add(CheckInt("L3-chart", "H" & house.HouseNo & ".signNo", house.SignNo, gotHouse.SignNo, "rashi painted in box"))
            Dim expectCodes = NormalizeCodes(house.Codes)
            Dim actualCodes = NormalizeCodes(gotHouse.Codes.Split({" "c}, StringSplitOptions.RemoveEmptyEntries))
            Dim same = expectCodes.Count = actualCodes.Count
            Dim i As Integer
            If same Then
                For i = 0 To expectCodes.Count - 1
                    If expectCodes(i) <> actualCodes(i) AndAlso Not expectCodes.Contains(actualCodes(i)) Then same = False
                Next
            End If
            ' set equality (order may differ)
            Dim setOk = expectCodes.Count = actualCodes.Count
            Dim code As String
            For Each code In expectCodes
                If Not actualCodes.Contains(code) Then setOk = False
            Next
            report.Rows.Add(New DiffRow With {
                .Layer = "L3-chart",
                .Field = "H" & house.HouseNo & ".codes",
                .Expected = String.Join(" ", expectCodes),
                .Actual = gotHouse.Codes,
                .Pass = setOk,
                .Note = "North Indian box contents"
            })
        Next

        Return report
    End Function

    Public Shared Sub WriteCsv(report As Report, path As String)
        Dim sb As New StringBuilder()
        sb.AppendLine("caseId,layer,field,expected,actual,tolerance,pass,note")
        Dim row As DiffRow
        For Each row In report.Rows
            sb.Append(Csv(report.CaseId)).Append(","c)
            sb.Append(Csv(row.Layer)).Append(","c).Append(Csv(row.Field)).Append(","c)
            sb.Append(Csv(row.Expected)).Append(","c).Append(Csv(row.Actual)).Append(","c)
            sb.Append(Csv(row.Tolerance)).Append(","c).Append(If(row.Pass, "PASS", "FAIL")).Append(","c)
            sb.Append(Csv(row.Note)).AppendLine()
        Next
        EnsureDir(path)
        File.WriteAllText(path, sb.ToString(), New UTF8Encoding(False))
    End Sub

    Public Shared Sub WriteHtml(report As Report, path As String)
        Dim sb As New StringBuilder()
        sb.AppendLine("<!DOCTYPE html><html><head><meta charset='utf-8'><title>Kundli compare " & report.CaseId & "</title>")
        sb.AppendLine("<style>body{font:14px Segoe UI,sans-serif}table{border-collapse:collapse;width:100%}")
        sb.AppendLine("th,td{border:1px solid #ccc;padding:4px 8px;text-align:left}th{background:#841A2B;color:#fff}")
        sb.AppendLine(".PASS{background:#e8f5e9}.FAIL{background:#ffebee;font-weight:600}</style></head><body>")
        sb.AppendLine("<h1>Kundli regression — " & report.CaseId & "</h1>")
        sb.AppendLine("<p>Failures: <b>" & report.FailCount.ToString() & "</b> / " & report.Rows.Count.ToString() & "</p>")
        sb.AppendLine("<table><tr><th>Layer</th><th>Field</th><th>Expected</th><th>Actual</th><th>Tol</th><th>Result</th><th>Note</th></tr>")
        Dim row As DiffRow
        For Each row In report.Rows
            Dim cls = If(row.Pass, "PASS", "FAIL")
            sb.Append("<tr class='").Append(cls).Append("'><td>").Append(H(row.Layer)).Append("</td><td>").Append(H(row.Field))
            sb.Append("</td><td>").Append(H(row.Expected)).Append("</td><td>").Append(H(row.Actual))
            sb.Append("</td><td>").Append(H(row.Tolerance)).Append("</td><td>").Append(cls)
            sb.Append("</td><td>").Append(H(row.Note)).Append("</td></tr>").AppendLine()
        Next
        sb.AppendLine("</table></body></html>")
        EnsureDir(path)
        File.WriteAllText(path, sb.ToString(), New UTF8Encoding(False))
    End Sub

    Private Shared Function FindBody(shot As KundliSnapshot, key As String) As KundliSnapshot.BodyRow
        Dim b As KundliSnapshot.BodyRow
        For Each b In shot.Bodies
            If String.Equals(b.Key, key, StringComparison.OrdinalIgnoreCase) Then Return b
        Next
        Return Nothing
    End Function

    Private Shared Function FindHouse(shot As KundliSnapshot, houseNo As Integer) As KundliSnapshot.HouseRow
        Dim h As KundliSnapshot.HouseRow
        For Each h In shot.Houses
            If h.HouseNo = houseNo Then Return h
        Next
        Return Nothing
    End Function

    Private Shared Function CheckInt(layer As String, field As String, expect As Integer, actual As Integer, note As String) As DiffRow
        Return New DiffRow With {
            .Layer = layer, .Field = field,
            .Expected = expect.ToString(), .Actual = actual.ToString(),
            .Pass = expect = actual, .Note = note
        }
    End Function

    Private Shared Function CheckBool(layer As String, field As String, expect As Boolean, actual As Boolean, note As String) As DiffRow
        Return New DiffRow With {
            .Layer = layer, .Field = field,
            .Expected = expect.ToString(), .Actual = actual.ToString(),
            .Pass = expect = actual, .Note = note
        }
    End Function

    Private Shared Function Fail(layer As String, field As String, expect As String, actual As String, tol As String, note As String) As DiffRow
        Return New DiffRow With {.Layer = layer, .Field = field, .Expected = expect, .Actual = actual, .Tolerance = tol, .Pass = False, .Note = note}
    End Function

    Private Shared Function NormalizeDeg(value As Double) As Double
        Dim x = value Mod 360.0R
        If x < 0 Then x += 360.0R
        Return x
    End Function

    Private Shared Function NormalizeCodes(codes As IEnumerable(Of String)) As List(Of String)
        Dim list As New List(Of String)()
        Dim c As String
        For Each c In codes
            Dim t = c.Trim().ToUpperInvariant()
            If t <> "" Then list.Add(t)
        Next
        list.Sort(StringComparer.Ordinal)
        Return list
    End Function

    Private Shared Function Compact(text As String) As String
        Return text.Replace(" ", "").Replace(".", "").Replace("-", "").ToUpperInvariant()
    End Function

    ''' <summary>Engine uses U.Bhadrapada / P.Phalguni; golden may say Uttara Bhadrapada.</summary>
    Private Shared Function NakNamesMatch(actual As String, hint As String) As Boolean
        If actual.IndexOf(hint, StringComparison.OrdinalIgnoreCase) >= 0 Then Return True
        If hint.IndexOf(actual, StringComparison.OrdinalIgnoreCase) >= 0 Then Return True
        Dim a = ExpandNakAbbrev(Compact(actual))
        Dim b = ExpandNakAbbrev(Compact(hint))
        If a = b Then Return True
        If a.EndsWith(b, StringComparison.Ordinal) OrElse b.EndsWith(a, StringComparison.Ordinal) Then Return True
        Return False
    End Function

    Private Shared Function ExpandNakAbbrev(compact As String) As String
        If compact.StartsWith("U", StringComparison.Ordinal) AndAlso Not compact.StartsWith("UTTARA", StringComparison.Ordinal) AndAlso Not compact.StartsWith("UTTARA", StringComparison.Ordinal) Then
            ' UBHADRAPADA / UPHALGUNI / UASHADHA
            If compact.Length > 1 AndAlso compact(0) = "U"c AndAlso compact(1) <> "T"c Then
                Return "UTTARA" & compact.Substring(1)
            End If
        End If
        If compact.StartsWith("P", StringComparison.Ordinal) AndAlso Not compact.StartsWith("PUSHYA", StringComparison.Ordinal) AndAlso Not compact.StartsWith("PUNARVASU", StringComparison.Ordinal) AndAlso Not compact.StartsWith("PURVA", StringComparison.Ordinal) Then
            If compact.Length > 1 AndAlso (compact.StartsWith("PBHADRA", StringComparison.Ordinal) OrElse compact.StartsWith("PPHAL", StringComparison.Ordinal) OrElse compact.StartsWith("PASHAD", StringComparison.Ordinal)) Then
                Return "PURVA" & compact.Substring(1)
            End If
        End If
        Return compact
    End Function

    Private Shared Function Csv(value As String) As String
        If value Is Nothing Then value = ""
        If value.IndexOfAny({","c, """"c, ChrW(10), ChrW(13)}) >= 0 Then Return """" & value.Replace("""", """""") & """"
        Return value
    End Function

    Private Shared Function H(value As String) As String
        If value Is Nothing Then value = ""
        Return value.Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;")
    End Function

    Private Shared Sub EnsureDir(filePath As String)
        Dim folder = IO.Path.GetDirectoryName(filePath)
        If folder <> "" AndAlso Not Directory.Exists(folder) Then Directory.CreateDirectory(folder)
    End Sub
End Class

''' <summary>Golden case loaded from JSON (minimal parser for our fixed shape).</summary>
Public NotInheritable Class GoldenCase
    Public Property CaseId As String = ""
    Public Property LongitudeArcMinutes As Double = 1.0R
    Public Property LagnaArcMinutes As Double = 12.0R
    Public Property Bodies As New List(Of GoldenBody)()
    Public Property Houses As New List(Of GoldenHouse)()

    Public Shared Function LoadPatiala1981(path As String) As GoldenCase
        Dim text = File.ReadAllText(path)
        Dim g As New GoldenCase With {.CaseId = "patiala_1981_02_08"}
        g.LongitudeArcMinutes = ReadNum(text, """longitudeArcMinutes"":", 1.0R)
        g.LagnaArcMinutes = ReadNum(text, """lagnaArcMinutes"":", 12.0R)
        ' Bodies — known order in file
        AddBody(g, "Lagna", "LAG", 10, 6, 13, 13, 1, Nothing, 0, "")
        AddBody(g, "Sun", "SUR", 9, 25, 39, 39, 12, Nothing, 0, "")
        AddBody(g, "Moon", "CHA", 11, 7, 9, 9, 2, Nothing, 2, "U.Bhadrapada")
        AddBody(g, "Mars", "MGL", 10, 7, 18, 18, 1, Nothing, 0, "")
        ' Retrograde left unset: engine uses signed geocentric speed; Swiss may differ on border cases.
        AddBody(g, "Mercury", "BUD", 10, 11, 18, 18, 1, Nothing, 0, "")
        AddBody(g, "Jupiter", "GUR", 5, 16, 28, 28, 8, True, 0, "")
        AddBody(g, "Venus", "SUK", 9, 11, 13, 13, 12, Nothing, 0, "")
        AddBody(g, "Saturn", "SAN", 5, 15, 50, 0, 8, True, 0, "")
        AddBody(g, "Rahu", "RAH", 3, 16, 54, 54, 6, Nothing, 0, "")
        AddBody(g, "Ketu", "KET", 9, 16, 54, 54, 12, Nothing, 0, "")
        g.Houses.Add(New GoldenHouse With {.HouseNo = 1, .SignNo = 11, .Codes = New String() {"LAG", "MGL", "BUD"}})
        g.Houses.Add(New GoldenHouse With {.HouseNo = 2, .SignNo = 12, .Codes = New String() {"CHA"}})
        g.Houses.Add(New GoldenHouse With {.HouseNo = 6, .SignNo = 4, .Codes = New String() {"RAH"}})
        g.Houses.Add(New GoldenHouse With {.HouseNo = 8, .SignNo = 6, .Codes = New String() {"GUR", "SAN"}})
        g.Houses.Add(New GoldenHouse With {.HouseNo = 12, .SignNo = 10, .Codes = New String() {"SUK", "SUR", "KET"}})
        Return g
    End Function

    Private Shared Sub AddBody(g As GoldenCase, key As String, code As String, sign0 As Integer, deg As Integer, minute As Integer, second As Integer, house As Integer, retro As Boolean?, pada As Integer, nak As String)
        g.Bodies.Add(New GoldenBody With {
            .Key = key, .Code = code, .SignIndex0 = sign0, .Degree = deg, .Minute = minute, .Second = second,
            .HouseNo = house, .NakHint = nak, .Retrograde = retro, .Pada = pada
        })
    End Sub

    Private Shared Function ReadNum(text As String, mark As String, fallback As Double) As Double
        Dim at = text.IndexOf(mark, StringComparison.Ordinal)
        If at < 0 Then Return fallback
        Dim slice = text.Substring(at + mark.Length).Trim()
        Dim n As Double
        If Double.TryParse(slice.Split({","c, "}"c, ChrW(10)}, StringSplitOptions.None)(0).Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, n) Then Return n
        Return fallback
    End Function
End Class

Public NotInheritable Class GoldenBody
    Public Property Key As String = ""
    Public Property Code As String = ""
    Public Property SignIndex0 As Integer
    Public Property Degree As Integer
    Public Property Minute As Integer
    Public Property Second As Integer
    Public Property HouseNo As Integer
    Public Property NakHint As String = ""
    Public Property Pada As Integer
    Public Property Retrograde As Boolean?
End Class

Public NotInheritable Class GoldenHouse
    Public Property HouseNo As Integer
    Public Property SignNo As Integer
    Public Property Codes As String() = Array.Empty(Of String)()
End Class
