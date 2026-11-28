Imports System.Collections.Generic
Imports System.Drawing
Imports System.Drawing.Text
Imports System.Text

''' <summary>Draws one legacy sheet. Screen, printer, and PDF all call this.</summary>
Public NotInheritable Class ReportPageRenderer
    Private ReadOnly _drawn As New List(Of String)()
    Private ReadOnly _drawnPoints As New List(Of Single)()
    Private _lastGraphRendered As Boolean

    ''' <summary>True when the last Draw call rendered an Ashtakoota matching bar graph.</summary>
    Public ReadOnly Property LastGraphRendered As Boolean
        Get
            Return _lastGraphRendered
        End Get
    End Property

    ''' <summary>Lines passed to the last draw, in order, with no added characters (tabs expanded).</summary>
    Public ReadOnly Property DrawnLines As IReadOnlyList(Of String)
        Get
            Return _drawn
        End Get
    End Property

    ''' <summary>Point size used for each line of the last draw.</summary>
    Public ReadOnly Property DrawnPoints As IReadOnlyList(Of Single)
        Get
            Return _drawnPoints
        End Get
    End Property

    ''' <summary>Point size for one sheet. Horoscope 9 pt; Match/Varsh 8 pt; dual-chart sheets 6.5 pt.</summary>
    Public Shared Function PaperPoint(page As String, kind As String) As Single
        Dim report = If(kind, "").ToUpperInvariant()
        If (report = "DETAILED" OrElse report = "MEDIUM") AndAlso IsWideChartSheet(page) Then Return PrintSettings.NarrowPoint
        If report = "MATCH_MAKING" AndAlso page IsNot Nothing AndAlso page.IndexOf("#"c) >= 0 Then Return PrintSettings.NarrowPoint
        Return BodyPoint(report)
    End Function

    ''' <summary>True when a sheet contains a wide dual-kundli ASCII chart (> 85 chars with '#').</summary>
    Public Shared Function IsWideChartSheet(page As String) As Boolean
        If String.IsNullOrEmpty(page) OrElse page.IndexOf("#"c) < 0 Then Return False
        For Each raw In LegacyPages.LinesOf(page)
            Dim line = ExpandTabs(raw)
            If line.IndexOf("#"c) >= 0 AndAlso line.TrimEnd().Length > 85 Then Return True
        Next
        Return False
    End Function

    ''' <summary>Courier size for a report that is not a narrow kundli sheet.</summary>
    Public Shared Function BodyPoint(kind As String) As Single
        Dim report = If(kind, "").ToUpperInvariant()
        If report = "MATCH_MAKING" OrElse report = "VARSH" Then Return 8.0F
        Return PrintSettings.PaperPoint
    End Function

    ''' <summary>Match Making dual-kundli ASCII (#) is 6.5 pt; other lines of that report stay 8 pt.</summary>
    Public Shared Function LinePoint(line As String, page As String, kind As String) As Single
        Dim report = If(kind, "").ToUpperInvariant()
        If report = "MATCH_MAKING" AndAlso line IsNot Nothing AndAlso line.IndexOf("#"c) >= 0 Then Return PrintSettings.NarrowPoint
        Return PaperPoint(page, kind)
    End Function

    ''' <summary>
    ''' Horoscope sheets already end at Page No. and stay as written.
    ''' Other Text Ganit reports continue onto the next A4 sheet (height from fixed pitch).
    ''' A line that is exactly "..." starts the next sheet. Lines never wrap.
    ''' </summary>
    Public Shared Function Paginate(sheets As IReadOnlyList(Of String), settings As PrintSettings) As IReadOnlyList(Of String)
        If sheets Is Nothing OrElse sheets.Count = 0 Then Return New String() {""}
        If settings Is Nothing Then settings = New PrintSettings()
        If KeepsAuthoredPages(settings.ReportKind) Then Return LegacyPages.CompactSheets(sheets)
        Dim report = If(settings.ReportKind, "").ToUpperInvariant()
        Dim size = BodyPoint(settings.ReportKind)
        Dim pitch = PrintSettings.LinePitchPt(size)
        Dim heightPt = settings.ContentHeightPt()
        Dim maxRows = PrintSettings.LinesPerPage(heightPt, pitch)
        If maxRows < 1 Then maxRows = 1
        Dim result As New List(Of String)()
        Dim sheet As String
        For Each sheet In sheets
            Dim bucket As New List(Of String)()
            Dim line As String
            Dim maxCols = If(size <= 8.05F, 92, 86)
            For Each line In LegacyPages.LinesOf(sheet)
                Dim expanded = ExpandTabs(line)
                Dim wrappedLines = WrapProseLine(expanded, maxCols)
                For Each part In wrappedLines
                    If part = "..." AndAlso bucket.Count > 0 Then
                        AddPacked(result, bucket)
                        bucket = New List(Of String)()
                    End If
                    bucket.Add(part)
                    If bucket.Count <= maxRows Then Continue For
                    bucket.RemoveAt(bucket.Count - 1)
                    AddPacked(result, bucket)
                    bucket = New List(Of String) From {part}
                Next
            Next
            AddPacked(result, bucket)
        Next
        Return LegacyPages.CompactSheets(result)
    End Function

    ''' <summary>Word-wraps long prose lines (> maxCols) so every paginated page keeps a uniform print font size.</summary>
    Private Shared Function WrapProseLine(line As String, maxCols As Integer) As IReadOnlyList(Of String)
        If String.IsNullOrEmpty(line) OrElse line.Length <= maxCols Then Return New String() {line}
        ' Keep ASCII kundli charts, table headers, dividers, and tabular rows intact.
        If line.IndexOf("#"c) >= 0 Then Return New String() {line}
        Dim trimmed = line.Trim()
        If trimmed.StartsWith("---", StringComparison.Ordinal) OrElse trimmed.StartsWith("===", StringComparison.Ordinal) Then
            Return New String() {line}
        End If
        If trimmed.StartsWith("GUN YOGA:", StringComparison.OrdinalIgnoreCase) OrElse
           trimmed.StartsWith("NAME OF ", StringComparison.OrdinalIgnoreCase) OrElse
           trimmed.StartsWith("PARTICULAR", StringComparison.OrdinalIgnoreCase) OrElse
           trimmed.StartsWith("GRAHA SPASTA", StringComparison.OrdinalIgnoreCase) OrElse
           trimmed.StartsWith("Harash ", StringComparison.Ordinal) OrElse
           trimmed.StartsWith("Sawoch ", StringComparison.Ordinal) OrElse
           trimmed.StartsWith("Pur.Ist", StringComparison.Ordinal) OrElse
           trimmed.StartsWith("Din-Rat", StringComparison.Ordinal) OrElse
           trimmed.StartsWith("Bal Yog", StringComparison.Ordinal) Then
            Return New String() {line}
        End If

        Dim output As New List(Of String)()
        Dim remaining = line
        While remaining.Length > maxCols
            Dim cut = remaining.LastIndexOf(" "c, maxCols)
            If cut <= 10 Then Exit While
            output.Add(remaining.Substring(0, cut).TrimEnd())
            remaining = remaining.Substring(cut).TrimStart()
        End While
        If remaining.Length > 0 Then output.Add(remaining)
        Return output
    End Function

    Private Shared Sub AddPacked(result As List(Of String), bucket As List(Of String))
        If bucket Is Nothing OrElse bucket.Count = 0 Then Return
        Dim packed = LegacyPages.CompactSheet(String.Join(ChrW(10), bucket))
        If packed IsNot Nothing Then result.Add(packed)
    End Sub

    Private Shared Function KeepsAuthoredPages(kind As String) As Boolean
        Dim report = If(kind, "").ToUpperInvariant()
        Return report = "DETAILED" OrElse report = "MEDIUM" OrElse report = "KUNDALI" OrElse report = "PRASHAN"
    End Function

    Private Shared Function PageNumber(page As String) As Integer
        If page Is Nothing Then Return 0
        Dim mark = "Page No. :"
        Dim at = page.IndexOf(mark, StringComparison.Ordinal)
        If at < 0 Then Return 0
        Dim digits = ""
        Dim index = at + mark.Length
        While index < page.Length AndAlso Char.IsDigit(page(index))
            digits &= page(index)
            index += 1
        End While
        Dim number As Integer
        If Integer.TryParse(digits, number) Then Return number
        Return 0
    End Function

    ''' <summary>Largest Courier New size that fits every sheet by width and fixed-pitch height.</summary>
    Public Shared Function FitSize(pages As IReadOnlyList(Of String), settings As PrintSettings) As Single
        If settings Is Nothing Then settings = New PrintSettings()
        Dim widthPt = settings.ContentWidthPt()
        Dim heightPt = settings.ContentHeightPt()
        Using bitmap As New Bitmap(8, 8)
            Using g = Graphics.FromImage(bitmap)
                g.PageUnit = GraphicsUnit.Pixel
                g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit
                Dim size = 20.0F
                Dim best = 5.0F
                While size >= 5.0F
                    If Fits(g, pages, size, settings.Bold, widthPt, heightPt, Face(settings), g.DpiX) Then
                        best = size
                        Exit While
                    End If
                    size -= 0.25F
                End While
                Return best
            End Using
        End Using
    End Function

    ''' <summary>
    ''' Draws the sheet inside the paper rectangle. No word wrap — long lines shrink Courier.
    ''' Line advance uses the fixed reference pitch (10.2 / 7.2), not Font.GetHeight.
    ''' </summary>
    Public Sub Draw(g As Graphics, pageText As String, settings As PrintSettings, paper As RectangleF, fontSize As Single, highlights As IReadOnlyList(Of TextSpan))
        If g Is Nothing OrElse settings Is Nothing Then Return
        _drawn.Clear()
        _drawnPoints.Clear()
        _lastGraphRendered = False
        Dim rawLines = LegacyPages.LinesOf(pageText)
        Dim lines As New List(Of String)()
        Dim raw As String
        For Each raw In rawLines
            lines.Add(ExpandTabs(raw))
        Next
        Dim graph = MatchGraphRenderer.TryParse(pageText)
        Dim reservedBottomPt = If(graph IsNot Nothing, MatchGraphRenderer.ReservedHeightPt + 8.0F, 0.0F)
        Dim size = fontSize
        If size < 4.0F Then size = PaperPoint(pageText, settings.ReportKind)
        Dim faceName = FaceForSheet(settings, pageText)
        size = FitToSheet(g, lines, settings, paper, size, reservedBottomPt, faceName)
        Dim pitch = PrintSettings.LinePitchPt(size)
        Dim origin = g.DpiX
        If origin <= 0 Then origin = 96
        Dim dpiY = If(g.DpiY > 0, g.DpiY, origin)
        Dim left = paper.Left + PtToPx(settings.LeftPt(), origin)
        Dim top = paper.Top + PtToPx(settings.TopPt(), dpiY)
        Dim y = top
        Using font = MakeFont(faceName, size, settings.Bold)
            Using defaultBrush As New SolidBrush(settings.Ink)
                Using greenBrush As New SolidBrush(Theme.Success)
                    Using redBrush As New SolidBrush(Theme.Error)
                        Using format As New StringFormat(StringFormat.GenericTypographic)
                            format.FormatFlags = StringFormatFlags.MeasureTrailingSpaces Or StringFormatFlags.NoWrap
                            format.Trimming = StringTrimming.None
                            Dim offset = 0
                            Dim line As String
                            For Each line In lines
                                DrawHighlights(g, font, format, line, offset, left, y, PtToPx(pitch, dpiY), highlights)
                                Dim lineColor = MatchGraphRenderer.LineInk(line, graph)
                                Dim brush = defaultBrush
                                If lineColor.HasValue Then
                                    brush = If(lineColor.Value = Theme.Success, greenBrush, redBrush)
                                End If
                                g.DrawString(line, font, brush, left, y, format)
                                _drawn.Add(line)
                                _drawnPoints.Add(size)
                                y += PtToPx(pitch, dpiY)
                                offset += line.Length + 1
                            Next
                        End Using
                    End Using
                End Using
            End Using
        End Using

        If graph IsNot Nothing Then
            Dim graphTop = y + PtToPx(8.0F, dpiY)
            Dim contentW = paper.Width - PtToPx(settings.LeftPt(), origin) - PtToPx(settings.RightPt(), origin)
            Dim maxBottom = paper.Bottom - PtToPx(settings.BottomPt(), dpiY)
            Dim graphH = Math.Min(PtToPx(MatchGraphRenderer.ReservedHeightPt, dpiY), Math.Max(0.0F, maxBottom - graphTop))
            If contentW >= 120 AndAlso graphH >= 70 Then
                MatchGraphRenderer.Draw(g, graph, New RectangleF(left, graphTop, contentW, graphH))
                _lastGraphRendered = True
            End If
        End If
    End Sub

    Private Shared Sub DrawHighlights(g As Graphics, font As Font, format As StringFormat, line As String, lineStart As Integer, left As Single, top As Single, lineHeight As Single, highlights As IReadOnlyList(Of TextSpan))
        If highlights Is Nothing OrElse highlights.Count = 0 OrElse line.Length = 0 Then Return
        Dim span As TextSpan
        For Each span In highlights
            Dim from = Math.Max(span.Start, lineStart)
            Dim until = Math.Min(span.Start + span.Length, lineStart + line.Length)
            If until <= from Then Continue For
            Dim localStart = from - lineStart
            Dim prefix = line.Substring(0, localStart)
            Dim marked = line.Substring(localStart, until - from)
            Dim x = left + g.MeasureString(prefix, font, Integer.MaxValue, format).Width
            Dim width = g.MeasureString(marked, font, Integer.MaxValue, format).Width
            Using mark As New SolidBrush(Color.FromArgb(180, Color.Yellow))
                g.FillRectangle(mark, x, top, Math.Max(1.0F, width), lineHeight)
            End Using
        Next
    End Sub

    ''' <summary>Replaces Tab with spaces so column alignment matches every printer.</summary>
    Public Shared Function ExpandTabs(line As String, Optional tabWidth As Integer = PrintSettings.TabWidthChars) As String
        If line Is Nothing OrElse line.IndexOf(ControlChars.Tab) < 0 Then Return If(line, "")
        If tabWidth < 1 Then tabWidth = 8
        Dim sb As New StringBuilder(line.Length + 8)
        Dim col = 0
        Dim ch As Char
        For Each ch In line
            If ch = ControlChars.Tab Then
                Dim spaces = tabWidth - (col Mod tabWidth)
                If spaces = 0 Then spaces = tabWidth
                sb.Append(" "c, spaces)
                col += spaces
            Else
                sb.Append(ch)
                If ch = ChrW(10) OrElse ch = ChrW(13) Then
                    col = 0
                Else
                    col += 1
                End If
            End If
        Next
        Return sb.ToString()
    End Function

    Private Shared Function Fits(g As Graphics, pages As IReadOnlyList(Of String), size As Single, bold As Boolean, widthPt As Single, heightPt As Single, face As String, dpi As Single) As Boolean
        Using font = MakeFont(face, size, bold)
            Using format As New StringFormat(StringFormat.GenericTypographic)
                format.FormatFlags = StringFormatFlags.MeasureTrailingSpaces Or StringFormatFlags.NoWrap
                Dim pitch = PrintSettings.LinePitchPt(size)
                Dim widthPx = PtToPx(widthPt, dpi)
                If pages Is Nothing OrElse pages.Count = 0 Then Return pitch <= heightPt
                Dim page As String
                For Each page In pages
                    Dim lines = LegacyPages.LinesOf(page)
                    If lines.Count * pitch > heightPt Then Return False
                    Dim line As String
                    For Each line In lines
                        If g.MeasureString(ExpandTabs(line), font, Integer.MaxValue, format).Width > widthPx Then Return False
                    Next
                Next
            End Using
        End Using
        Return True
    End Function

    Private Shared Function Face(settings As PrintSettings) As String
        If settings IsNot Nothing AndAlso settings.FaceName <> "" Then Return settings.FaceName
        Return PrintSettings.ReportFontName
    End Function

    ''' <summary>
    ''' Varsh Phal's Mathematical Part (before the "..." font-switch marker) is always English tabular Courier New,
    ''' even when the Phaladesh pages use Hindi (Kundli) or Punjabi (Asees).
    ''' </summary>
    Public Shared Function FaceForSheet(settings As PrintSettings, pageText As String) As String
        Dim report = If(settings?.ReportKind, "").ToUpperInvariant()
        If report = "VARSH" AndAlso Not String.IsNullOrEmpty(pageText) Then
            If pageText.IndexOf("VARSH PHAL OF", StringComparison.OrdinalIgnoreCase) >= 0 OrElse
               pageText.IndexOf("GRAHA SPASTA", StringComparison.OrdinalIgnoreCase) >= 0 OrElse
               pageText.IndexOf("JANAM KUNDLI", StringComparison.OrdinalIgnoreCase) >= 0 OrElse
               pageText.IndexOf("BAL SADHAN", StringComparison.OrdinalIgnoreCase) >= 0 OrElse
               pageText.IndexOf("PANCH-ADHIKARI", StringComparison.OrdinalIgnoreCase) >= 0 Then
                Return PrintSettings.ReportFontName
            End If
        End If
        Return Face(settings)
    End Function

    Private Shared Function MakeFont(face As String, size As Single, bold As Boolean) As Font
        Dim style = If(bold, FontStyle.Bold, FontStyle.Regular)
        Try
            Return New Font(face, size, style, GraphicsUnit.Point)
        Catch
            Return New Font(PrintSettings.ReportFontName, size, style, GraphicsUnit.Point)
        End Try
    End Function

    ''' <summary>Shrinks until every line fits content width and height. Never wraps. Floor 3 pt for extreme lines.</summary>
    Private Shared Function FitToSheet(g As Graphics, lines As IList(Of String), settings As PrintSettings, paper As RectangleF, fontSize As Single, Optional reservedBottomPt As Single = 0.0F, Optional faceName As String = Nothing) As Single
        Const FloorPt As Single = 3.0F
        Dim fitted = fontSize
        If fitted < FloorPt Then fitted = FloorPt
        Dim useFace = If(String.IsNullOrEmpty(faceName), Face(settings), faceName)
        Dim dpiX = g.DpiX
        If dpiX <= 0 Then dpiX = 96
        Dim dpiY = g.DpiY
        If dpiY <= 0 Then dpiY = dpiX
        Dim contentW = paper.Width - PtToPx(settings.LeftPt(), dpiX) - PtToPx(settings.RightPt(), dpiX) - 2.0F
        Dim contentH = paper.Height - PtToPx(settings.TopPt(), dpiY) - PtToPx(settings.BottomPt() + reservedBottomPt, dpiY) - 2.0F
        If contentW < 20 Then Return fitted
        While fitted > FloorPt AndAlso Not FitsWidth(g, lines, fitted, settings.Bold, contentW, useFace)
            fitted -= 0.25F
        End While
        If contentH > 20 AndAlso lines IsNot Nothing AndAlso lines.Count > 0 Then
            While fitted > FloorPt AndAlso lines.Count * PtToPx(PrintSettings.LinePitchPt(fitted), dpiY) > contentH
                fitted -= 0.25F
            End While
        End If
        Return fitted
    End Function

    Private Shared Function FitsWidth(g As Graphics, lines As IList(Of String), size As Single, bold As Boolean, widthPx As Single, face As String) As Boolean
        Using font = MakeFont(face, size, bold)
            Using format As New StringFormat(StringFormat.GenericTypographic)
                format.FormatFlags = StringFormatFlags.MeasureTrailingSpaces Or StringFormatFlags.NoWrap
                If lines Is Nothing OrElse lines.Count = 0 Then Return True
                Dim line As String
                For Each line In lines
                    If g.MeasureString(line, font, Integer.MaxValue, format).Width > widthPx Then Return False
                Next
            End Using
        End Using
        Return True
    End Function

    Private Shared Function PtToPx(pt As Single, dpi As Single) As Single
        Return pt / 72.0F * dpi
    End Function
End Class

''' <summary>A match inside one sheet, counted in characters of that sheet.</summary>
Public NotInheritable Class TextSpan
    Public Property Start As Integer
    Public Property Length As Integer
End Class
