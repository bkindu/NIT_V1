Imports System
Imports System.Collections.Generic
Imports System.Globalization
Imports System.Text

''' <summary>Parses muhurat, dosha, and yearly panchang text. Does not open a database.</summary>
Public NotInheritable Class ImportParsers
    Public Const SpecialKind As String = "muhurat_special"
    Public Const DoshaKind As String = "dosha_period"
    Public Const ChandraKind As String = "chandra_masa_start"
    Public Const GuruKind As String = "guru_transit"
    Public Const VivahDateKind As String = "vivah_muhurta_date"
    Public Const VivahLagnaKind As String = "vivah_muhurta_lagna"
    Public Const PanchangKind As String = "panchang_daily"
    Public Const DetailKind As String = PanchangFileParser.DetailSource
    Public Const SunriseKind As String = PanchangFileParser.SunriseSource

    Private Shared ReadOnly SpecialTypes As String() = {"GRIH_ARAMBH", "NEW_PARVESH", "OLD_PARVESH", "SHOP", "VIVAH"}
    Private Shared ReadOnly DoshaCodes As String() = {"HOLA_ASHTAK", "SHRADHA_PAKSHA", "BHISHMA_PANCHAK", "GURU_ASTA", "SHUKRA_ASTA", "GRAHAN", "SAMVATSAR", "GURU_VAKRI"}

    Private Sub New()
    End Sub

    Public Shared Function SpecialTemplate() As String
        Return "type_code;muhurat_date;from_time;to_time;mode;remark" & Environment.NewLine
    End Function

    Public Shared Function PanchangTemplate() As String
        Return "date;vaar;sunrise;sunset;tithi_no;tithi_name;tithi_end;nakshatra_no;nakshatra_name;nakshatra_end;yoga_no;yoga_name;yoga_end;karan_no;karan_name;karan_end;paksha;chandra_masa;saur_masa;samvat;ayan;gola;ritu" & Environment.NewLine
    End Function

    Public Shared Function ErrorLog(preview As ImportPreview) As String
        Dim text As New StringBuilder()
        If preview Is Nothing Then Return ""
        If preview.BlockReason <> "" Then text.AppendLine(preview.BlockReason)
        For Each line In preview.Lines
            If line.Status <> "OK" Then text.AppendLine(line.LineNumber.ToString(CultureInfo.InvariantCulture) & vbTab & line.Status & vbTab & line.Message)
        Next
        Return text.ToString()
    End Function

    Public Shared Function Parse(kind As String, text As String, dateFormat As String, delimiter As String) As ImportPreview
        Dim detected = PanchangFileParser.Detect(text)
        If detected <> "" OrElse kind = DetailKind OrElse kind = SunriseKind Then
            If detected = "" Then
                Dim rejected As New ImportPreview With {.Kind = kind, .Blocked = True, .BlockReason = "The date lines are not Month d, yyyy or d-mm-yyyy."}
                Return rejected
            End If
            Return PanchangFileParser.Read(text)
        End If
        Dim preview As New ImportPreview With {.Kind = kind}
        Dim rows = SplitText(text, delimiter)
        If rows.Count = 0 Then
            preview.Blocked = True
            preview.BlockReason = "The file has no rows."
            Return preview
        End If
        Dim header = HeaderOf(rows(0))
        Dim start = 0
        If header IsNot Nothing Then start = 1
        For index = start To rows.Count - 1
            Dim line As New ImportLine With {.LineNumber = index + 1}
            Dim cells = rows(index)
            If header Is Nothing Then
                ApplyDefault(kind, cells, line)
            Else
                For col = 0 To Math.Min(header.Length, cells.Length) - 1
                    line.Cells(header(col)) = cells(col).Trim()
                Next
            End If
            Validate(kind, line, dateFormat)
            preview.Lines.Add(line)
        Next
        If kind = SpecialKind Then MarkConflicts(preview)
        If kind = PanchangKind Then CheckYearLength(preview)
        Return preview
    End Function

    ''' <summary>Compares a sample of yearly rows with FnPanchang. A mismatch blocks the file.</summary>
    Public Shared Sub CompareSample(preview As ImportPreview, dateFormat As String, compare As Func(Of Date, PanchangSnapshot))
        If preview Is Nothing OrElse compare Is Nothing Then Return
        Dim dated As New List(Of ImportLine)()
        For Each line In preview.Lines
            If line.CanImport Then dated.Add(line)
        Next
        If dated.Count = 0 Then Return
        Dim stepSize = Math.Max(1, dated.Count \ 12)
        Dim index = 0
        While index < dated.Count
            Dim line = dated(index)
            Dim day As Date
            If MuhuratDate.TryParse(Cell(line, "date"), dateFormat, day) Then
                Dim snap As PanchangSnapshot = Nothing
                Try
                    snap = compare(day)
                Catch ex As Exception
                    snap = New PanchangSnapshot With {.Error = ex.Message}
                End Try
                Dim gap = Difference(line, snap)
                If gap <> "" Then
                    line.Status = "Error"
                    line.Message = gap
                    line.CanImport = False
                    preview.Blocked = True
                    preview.BlockReason = "Yearly panchang does not match FnPanchang. Nothing was written."
                End If
            End If
            index += stepSize
        End While
    End Sub

    Private Shared Function Difference(line As ImportLine, snap As PanchangSnapshot) As String
        If snap Is Nothing OrElse snap.Error <> "" Then Return "FnPanchang: " & If(snap Is Nothing, "no result", snap.Error)
        Dim problems As New List(Of String)()
        Differ(problems, "tithi", Cell(line, "tithi_name"), snap.Tithi)
        Differ(problems, "nakshatra", Cell(line, "nakshatra_name"), snap.Nakshatra)
        Differ(problems, "yoga", Cell(line, "yoga_name"), snap.Yoga)
        Differ(problems, "karan", Cell(line, "karan_name"), snap.Karan)
        If problems.Count = 0 Then Return ""
        Return String.Join("; ", problems)
    End Function

    Private Shared Sub Differ(problems As List(Of String), label As String, fileValue As String, calc As String)
        If fileValue = "" OrElse calc = "" Then Return
        If Not String.Equals(fileValue.Trim(), calc.Trim(), StringComparison.OrdinalIgnoreCase) Then
            problems.Add(label & " file '" & fileValue.Trim() & "' calculated '" & calc.Trim() & "'")
        End If
    End Sub

    Private Shared Sub CheckYearLength(preview As ImportPreview)
        Dim count = 0
        For Each line In preview.Lines
            If line.Status <> "Error" Then count += 1
        Next
        If count <> 365 AndAlso count <> 366 Then
            preview.Blocked = True
            preview.BlockReason = "A yearly panchang needs 365 or 366 rows. This file has " & count.ToString(CultureInfo.InvariantCulture) & "."
        End If
    End Sub

    Private Shared Sub MarkConflicts(preview As ImportPreview)
        Dim groups As New Dictionary(Of String, List(Of ImportLine))(StringComparer.OrdinalIgnoreCase)
        For Each line In preview.Lines
            If line.Status = "Error" Then Continue For
            Dim key = Cell(line, "type_code") & "|" & Cell(line, "muhurat_date")
            If Not groups.ContainsKey(key) Then groups(key) = New List(Of ImportLine)()
            groups(key).Add(line)
        Next
        For Each pair In groups
            Dim upto = False
            Dim after = False
            For Each line In pair.Value
                If String.Equals(Cell(line, "mode"), "UPTO", StringComparison.OrdinalIgnoreCase) Then upto = True
                If String.Equals(Cell(line, "mode"), "AFTER", StringComparison.OrdinalIgnoreCase) Then after = True
            Next
            If upto AndAlso after Then
                For Each line In pair.Value
                    line.Status = "Conflict"
                    line.Message = "Upto and After are both present for this type and date."
                    line.CanImport = False
                Next
            End If
        Next
    End Sub

    Private Shared Sub Validate(kind As String, line As ImportLine, dateFormat As String)
        If kind = SpecialKind Then
            ValidateSpecial(line, dateFormat)
        ElseIf kind = DoshaKind Then
            ValidateDosha(line, dateFormat)
        ElseIf kind = ChandraKind Then
            RequireDate(line, "masa_date", dateFormat)
            RequireText(line, "masa_name")
        ElseIf kind = GuruKind Then
            RequireDate(line, "from_date", dateFormat)
            RequireNumber(line, "rashi_no", 1, 12)
        ElseIf kind = VivahDateKind Then
            RequireDate(line, "muhurat_date", dateFormat)
            RequireNumber(line, "rashi_no", 0, 12)
            RequireList(line, "side", New String() {"BOY", "GIRL", "ALL"})
        ElseIf kind = VivahLagnaKind Then
            RequireDate(line, "muhurat_date", dateFormat)
            RequireNumber(line, "slot_no", 1, 6)
            RequireNumber(line, "lagna_no", 1, 13)
        ElseIf kind = PanchangKind Then
            RequireDate(line, "date", dateFormat)
            RequireText(line, "tithi_name")
            RequireText(line, "nakshatra_name")
            RequireText(line, "yoga_name")
            RequireText(line, "karan_name")
        Else
            line.Status = "Error"
            line.Message = "Unknown file type."
        End If
        If line.Status = "" Then
            line.Status = "OK"
            line.CanImport = True
        End If
    End Sub

    Private Shared Sub ValidateSpecial(line As ImportLine, dateFormat As String)
        RequireList(line, "type_code", SpecialTypes)
        RequireDate(line, "muhurat_date", dateFormat)
        Dim mode = Cell(line, "mode").ToUpperInvariant()
        If mode = "" Then
            If Cell(line, "from_time") = "" AndAlso Cell(line, "to_time") = "" Then
                mode = "ALL_DAY"
            ElseIf Cell(line, "from_time") <> "" AndAlso Cell(line, "to_time") <> "" Then
                mode = "RANGE"
            End If
            line.Cells("mode") = mode
        End If
        If mode <> "UPTO" AndAlso mode <> "AFTER" AndAlso mode <> "RANGE" AndAlso mode <> "ALL_DAY" Then
            Fail(line, "Mode must be UPTO, AFTER, RANGE, or ALL_DAY.")
            Return
        End If
        Dim fromText = Cell(line, "from_time")
        Dim toText = Cell(line, "to_time")
        If fromText = "" AndAlso toText = "" Then
            line.Status = "Warning"
            line.Message = "Time is blank. This row has no special clock; the rule check is used when no other special row exists."
            line.CanImport = True
            Return
        End If
        Dim fromTime As TimeSpan
        Dim toTime As TimeSpan
        If fromText <> "" AndAlso Not TryTime(fromText, fromTime) Then
            Fail(line, "From time is not a clock.")
            Return
        End If
        If toText <> "" AndAlso Not TryTime(toText, toTime) Then
            Fail(line, "To time is not a clock.")
            Return
        End If
        If mode = "RANGE" AndAlso fromText <> "" AndAlso toText <> "" AndAlso toTime <= fromTime Then
            Fail(line, "To time is not after from time.")
            Return
        End If
        If (mode = "UPTO" OrElse mode = "AFTER") AndAlso fromText = "" Then
            Fail(line, "This mode needs a clock.")
        End If
    End Sub

    Private Shared Sub ValidateDosha(line As ImportLine, dateFormat As String)
        RequireList(line, "dosha_code", DoshaCodes)
        Dim fromDay As Date
        Dim toDay As Date
        If Not MuhuratDate.TryParse(Cell(line, "from_date"), dateFormat, fromDay) Then
            Fail(line, "From date is not " & MuhuratDate.NormalizeFormat(dateFormat) & ".")
            Return
        End If
        If Not MuhuratDate.TryParse(Cell(line, "to_date"), dateFormat, toDay) Then
            Fail(line, "To date is not " & MuhuratDate.NormalizeFormat(dateFormat) & ".")
            Return
        End If
        If toDay < fromDay Then Fail(line, "To date is before from date.")
    End Sub

    Private Shared Sub RequireDate(line As ImportLine, key As String, format As String)
        If line.Status = "Error" Then Return
        Dim day As Date
        If Not MuhuratDate.TryParse(Cell(line, key), format, day) Then Fail(line, key & " is not " & MuhuratDate.NormalizeFormat(format) & ".")
    End Sub

    Private Shared Sub RequireText(line As ImportLine, key As String)
        If line.Status = "Error" Then Return
        If Cell(line, key) = "" Then Fail(line, key & " is empty.")
    End Sub

    Private Shared Sub RequireNumber(line As ImportLine, key As String, min As Integer, max As Integer)
        If line.Status = "Error" Then Return
        Dim number As Integer
        If Not Integer.TryParse(Cell(line, key), NumberStyles.Integer, CultureInfo.InvariantCulture, number) OrElse number < min OrElse number > max Then
            Fail(line, key & " must be " & min.ToString(CultureInfo.InvariantCulture) & " to " & max.ToString(CultureInfo.InvariantCulture) & ".")
        End If
    End Sub

    Private Shared Sub RequireList(line As ImportLine, key As String, allowed As String())
        If line.Status = "Error" Then Return
        Dim value = Cell(line, key).ToUpperInvariant()
        line.Cells(key) = value
        For Each item In allowed
            If value = item Then Return
        Next
        Fail(line, key & " is not a known code.")
    End Sub

    Private Shared Sub Fail(line As ImportLine, message As String)
        If line.Status = "Error" Then Return
        line.Status = "Error"
        line.Message = message
        line.CanImport = False
    End Sub

    Public Shared Function TryTime(text As String, ByRef value As TimeSpan) As Boolean
        value = TimeSpan.Zero
        Dim raw = If(text, "").Trim().ToLowerInvariant().Replace(".", ":")
        If raw = "" Then Return False
        Dim marker = 0
        If raw.EndsWith("am", StringComparison.Ordinal) Then
            marker = -1
            raw = raw.Substring(0, raw.Length - 2).Trim()
        ElseIf raw.EndsWith("pm", StringComparison.Ordinal) Then
            marker = 1
            raw = raw.Substring(0, raw.Length - 2).Trim()
        ElseIf raw.EndsWith("nn", StringComparison.Ordinal) Then
            raw = raw.Substring(0, raw.Length - 2).Trim()
        End If
        Dim parts = raw.Split(":"c)
        Dim hour As Integer
        Dim minute As Integer
        If parts.Length < 2 OrElse Not Integer.TryParse(parts(0), hour) OrElse Not Integer.TryParse(parts(1), minute) Then Return False
        If minute < 0 OrElse minute > 59 Then Return False
        If marker <> 0 Then
            If hour < 1 OrElse hour > 12 Then Return False
            If marker > 0 AndAlso hour < 12 Then hour += 12
            If marker < 0 AndAlso hour = 12 Then hour = 0
        ElseIf hour < 0 OrElse hour > 23 Then
            Return False
        End If
        value = New TimeSpan(hour, minute, 0)
        Return True
    End Function

    Public Shared Function Cell(line As ImportLine, key As String) As String
        If line Is Nothing OrElse line.Cells Is Nothing Then Return ""
        Dim value As String = Nothing
        If line.Cells.TryGetValue(key, value) Then Return If(value, "").Trim()
        Return ""
    End Function

    Private Shared Sub ApplyDefault(kind As String, cells As String(), line As ImportLine)
        Dim keys As String()
        Select Case kind
            Case SpecialKind : keys = {"type_code", "muhurat_date", "from_time", "to_time", "mode", "remark"}
            Case DoshaKind : keys = {"dosha_code", "from_date", "to_date", "note"}
            Case ChandraKind : keys = {"masa_date", "masa_name"}
            Case GuruKind : keys = {"from_date", "rashi_no"}
            Case VivahDateKind : keys = {"muhurat_date", "rashi_no", "side"}
            Case VivahLagnaKind : keys = {"muhurat_date", "slot_no", "lagna_no", "remark"}
            Case Else : keys = {"date", "vaar", "sunrise", "sunset", "tithi_no", "tithi_name", "tithi_end", "nakshatra_no", "nakshatra_name", "nakshatra_end", "yoga_no", "yoga_name", "yoga_end", "karan_no", "karan_name", "karan_end", "paksha", "chandra_masa", "saur_masa", "samvat", "ayan", "gola", "ritu"}
        End Select
        For index = 0 To keys.Length - 1
            line.Cells(keys(index)) = If(index < cells.Length, cells(index).Trim(), "")
        Next
    End Sub

    Private Shared Function HeaderOf(cells As String()) As String()
        If cells.Length = 0 Then Return Nothing
        Dim first = cells(0).Trim().Trim(ChrW(&HFEFF)).ToLowerInvariant()
        If first = "type_code" OrElse first = "dosha_code" OrElse first = "masa_date" OrElse first = "from_date" OrElse first = "date" OrElse first = "muhurat_date" Then
            Dim names(cells.Length - 1) As String
            For index = 0 To cells.Length - 1
                names(index) = cells(index).Trim().Trim(ChrW(&HFEFF)).ToLowerInvariant()
            Next
            Return names
        End If
        Return Nothing
    End Function

    Private Shared Function SplitText(text As String, delimiter As String) As List(Of String())
        Dim rows As New List(Of String())()
        If text Is Nothing Then Return rows
        Dim lines = text.Replace(vbCrLf, vbLf).Replace(vbCr, vbLf).Split(ChrW(10))
        For Each raw In lines
            If raw.Trim() = "" Then Continue For
            rows.Add(SplitRow(raw, delimiter))
        Next
        Return rows
    End Function

    Public Shared Function SplitRow(line As String, delimiter As String) As String()
        Dim mark = If(delimiter, "").Trim().ToLowerInvariant()
        Dim splitter As Char
        If mark = "tab" OrElse mark = vbTab Then
            splitter = ChrW(9)
        ElseIf mark = ";" OrElse mark = "semicolon" Then
            splitter = ";"c
        ElseIf mark = "," OrElse mark = "comma" Then
            splitter = ","c
        ElseIf line.Contains(ChrW(9)) Then
            splitter = ChrW(9)
        ElseIf line.Contains(";"c) Then
            splitter = ";"c
        Else
            splitter = ","c
        End If
        Return line.Split(splitter)
    End Function
End Class
