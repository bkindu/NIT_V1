Imports System.Collections.Generic
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Globalization
Imports System.Text.RegularExpressions

''' <summary>Parsed Ashtakoota matching scores from a Match Making report sheet.</summary>
Public NotInheritable Class MatchGraphData
    Public ReadOnly Property Items As IReadOnlyList(Of MatchKootScore)
    Public ReadOnly Property TotalGeneral As Double
    Public ReadOnly Property TotalModified As Double
    Public ReadOnly Property MaxTotal As Double

    Public Sub New(items As IReadOnlyList(Of MatchKootScore), totalGeneral As Double, totalModified As Double, Optional maxTotal As Double = 36.0R)
        Me.Items = items
        Me.TotalGeneral = totalGeneral
        Me.TotalModified = totalModified
        Me.MaxTotal = If(maxTotal > 0, maxTotal, 36.0R)
    End Sub

    Public ReadOnly Property EffectiveTotal As Double
        Get
            Return If(TotalModified > 0, TotalModified, TotalGeneral)
        End Get
    End Property

    Public ReadOnly Property Percent As Double
        Get
            Return Math.Max(0.0R, Math.Min(100.0R, (EffectiveTotal / MaxTotal) * 100.0R))
        End Get
    End Property

    Public ReadOnly Property IsOverallGood As Boolean
        Get
            Return EffectiveTotal >= 18.0R
        End Get
    End Property

    Public ReadOnly Property VerdictText As String
        Get
            If EffectiveTotal >= 25.0R Then Return "EXCELLENT MATCH"
            If EffectiveTotal >= 18.0R Then Return "GOOD MATCH"
            Return "NOT SUITABLE"
        End Get
    End Property
End Class

''' <summary>One Koot row in the Ashtakoota matching bar chart.</summary>
Public NotInheritable Class MatchKootScore
    Public ReadOnly Property Key As String
    Public ReadOnly Property Label As String
    Public ReadOnly Property GeneralScore As Double
    Public ReadOnly Property ModifiedScore As Double
    Public ReadOnly Property MaxScore As Double
    Public ReadOnly Property HasDosha As Boolean

    Public Sub New(key As String, label As String, generalScore As Double, modifiedScore As Double, maxScore As Double, hasDosha As Boolean)
        Me.Key = key
        Me.Label = label
        Me.GeneralScore = generalScore
        Me.ModifiedScore = modifiedScore
        Me.MaxScore = If(maxScore > 0, maxScore, 1.0R)
        Me.HasDosha = hasDosha
    End Sub

    Public ReadOnly Property EffectiveScore As Double
        Get
            Return If(ModifiedScore > GeneralScore, ModifiedScore, GeneralScore)
        End Get
    End Property

    ''' <summary>Green when score is at least 50% of max and no uncancelled dosha remains.</summary>
    Public ReadOnly Property IsGood As Boolean
        Get
            Dim ratio = EffectiveScore / MaxScore
            If HasDosha AndAlso ModifiedScore <= GeneralScore Then Return False
            Return ratio >= 0.5R
        End Get
    End Property
End Class

''' <summary>
''' Parses Ashtakoota Gunas from a Match Making sheet and draws a vector bar graph
''' colored green (Theme.Success) or red (Theme.Error) according to each Koot and overall result.
''' </summary>
Public NotInheritable Class MatchGraphRenderer
    ''' <summary>Vertical space (pt) reserved below the text when drawing the matching graph.</summary>
    Public Const ReservedHeightPt As Single = 148.0F

    Private Shared ReadOnly KootDefs As (Key As String, Label As String, MaxScore As Double)() = {
        ("VARAN", "Varan", 1.0R),
        ("VASAYA", "Vasaya", 2.0R),
        ("TARA", "Tara", 3.0R),
        ("YONI", "Yoni", 4.0R),
        ("RASHIS MAITRI", "Rashis Maitri", 5.0R),
        ("GANA", "Gana", 6.0R),
        ("BHAKOOT", "Bhakoot", 7.0R),
        ("NADI", "Nadi", 8.0R)
    }

    Private Shared ReadOnly NumberPattern As New Regex("(?<![A-Za-z])\d+(?:\.\d+)?(?![A-Za-z])", RegexOptions.Compiled)

    Private Sub New()
    End Sub

    ''' <summary>Returns parsed Ashtakoota graph data if the sheet contains the ASATA KOOT MILAN table.</summary>
    Public Shared Function TryParse(pageText As String) As MatchGraphData
        If String.IsNullOrEmpty(pageText) Then Return Nothing
        If pageText.IndexOf("ASATA KOOT MILAN", StringComparison.OrdinalIgnoreCase) < 0 AndAlso
           pageText.IndexOf("GUN YOGA:", StringComparison.OrdinalIgnoreCase) < 0 Then
            Return Nothing
        End If

        Dim lines = LegacyPages.LinesOf(pageText)
        Dim found As New Dictionary(Of String, MatchKootScore)(StringComparer.OrdinalIgnoreCase)
        Dim totalGen = -1.0R
        Dim totalMod = -1.0R
        Dim maxTot = 36.0R

        For Each raw In lines
            Dim trimmed = raw.Trim()
            If trimmed.Length = 0 Then Continue For

            If trimmed.StartsWith("GUN YOGA:", StringComparison.OrdinalIgnoreCase) Then
                Dim nums = ExtractNumbers(trimmed)
                If nums.Count >= 2 Then
                    totalGen = nums(0)
                    totalMod = nums(1)
                    If nums.Count >= 3 AndAlso nums(2) > 0 Then maxTot = nums(2)
                ElseIf nums.Count = 1 Then
                    totalGen = nums(0)
                    totalMod = nums(0)
                End If
                Continue For
            End If

            For Each def In KootDefs
                If found.ContainsKey(def.Key) Then Continue For
                If trimmed.StartsWith(def.Key & " ", StringComparison.OrdinalIgnoreCase) Then
                    Dim rest = trimmed.Substring(def.Key.Length)
                    Dim nums = ExtractNumbers(rest)
                    If nums.Count >= 2 Then
                        Dim gen = nums(0)
                        Dim modi = nums(1)
                        Dim mx = If(nums.Count >= 3 AndAlso nums(2) > 0, nums(2), def.MaxScore)
                        Dim hasDosha = rest.IndexOf("Yes", StringComparison.OrdinalIgnoreCase) >= 0
                        found(def.Key) = New MatchKootScore(def.Key, def.Label, gen, modi, mx, hasDosha)
                    End If
                    Exit For
                End If
            Next
        Next

        If found.Count < 4 Then Return Nothing

        Dim ordered As New List(Of MatchKootScore)()
        Dim sumGen = 0.0R
        Dim sumMod = 0.0R
        For Each def In KootDefs
            Dim item As MatchKootScore = Nothing
            If found.TryGetValue(def.Key, item) Then
                ordered.Add(item)
                sumGen += item.GeneralScore
                sumMod += item.ModifiedScore
            End If
        Next

        If totalGen < 0 Then totalGen = sumGen
        If totalMod < 0 Then totalMod = sumMod
        Return New MatchGraphData(ordered, totalGen, totalMod, maxTot)
    End Function

    ''' <summary>Returns green/red color for Ashtakoota table lines on the sheet, or Nothing to use default ink.</summary>
    Public Shared Function LineInk(line As String, graph As MatchGraphData) As Color?
        If graph Is Nothing OrElse String.IsNullOrWhiteSpace(line) Then Return Nothing
        Dim trimmed = line.TrimStart()
        If trimmed.StartsWith("GUN YOGA:", StringComparison.OrdinalIgnoreCase) Then
            Return If(graph.IsOverallGood, Theme.Success, Theme.Error)
        End If
        For Each item In graph.Items
            If trimmed.StartsWith(item.Key & " ", StringComparison.OrdinalIgnoreCase) Then
                Return If(item.IsGood, Theme.Success, Theme.Error)
            End If
        Next
        Return Nothing
    End Function

    ''' <summary>Draws the Ashtakoota matching bar chart inside the given pixel bounds.</summary>
    Public Shared Sub Draw(g As Graphics, graph As MatchGraphData, bounds As RectangleF)
        If g Is Nothing OrElse graph Is Nothing OrElse bounds.Width < 120 OrElse bounds.Height < 70 Then Return

        Dim prevSmoothing = g.SmoothingMode
        g.SmoothingMode = SmoothingMode.AntiAlias
        Try
            Dim dpi = If(g.DpiX > 0, g.DpiX, 96.0F)
            Dim pad = PtToPx(8.0F, dpi)
            Dim gap = PtToPx(6.0F, dpi)

            ' Card background and border
            Using cardFill As New SolidBrush(Theme.Card)
                Using cardPen As New Pen(Theme.CardBorder, Math.Max(1.0F, PtToPx(0.75F, dpi)))
                    g.FillRectangle(cardFill, bounds)
                    g.DrawRectangle(cardPen, bounds.X, bounds.Y, bounds.Width, bounds.Height)
                End Using
            End Using

            Dim innerLeft = bounds.Left + pad
            Dim innerRight = bounds.Right - pad
            Dim innerW = innerRight - innerLeft
            Dim y = bounds.Top + pad

            ' Header row: Title left + colored Result Badge right
            Dim headerH = PtToPx(18.0F, dpi)
            Dim resultColor = If(graph.IsOverallGood, Theme.Success, Theme.Error)
            Dim badgeText = String.Format(CultureInfo.InvariantCulture,
                                          "{0}  {1:0.#}/{2:0} ({3:0}%)",
                                          graph.VerdictText, graph.EffectiveTotal, graph.MaxTotal, graph.Percent)

            Using titleBrush As New SolidBrush(Theme.Heading)
                g.DrawString("ASHTAKOOTA MATCHING GRAPH", Theme.LabelFont, titleBrush, innerLeft, y)
            End Using

            Dim badgeSize = g.MeasureString(badgeText, Theme.Small)
            Dim badgePadX = PtToPx(6.0F, dpi)
            Dim badgeW = Math.Min(innerW * 0.55F, badgeSize.Width + badgePadX * 2)
            Dim badgeRect As New RectangleF(innerRight - badgeW, y - PtToPx(1.0F, dpi), badgeW, headerH)
            Using badgeFill As New SolidBrush(resultColor)
                Using badgeTextBrush As New SolidBrush(Theme.OnPrimary)
                    g.FillRectangle(badgeFill, badgeRect)
                    Using sf As New StringFormat() With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center}
                        g.DrawString(badgeText, Theme.Small, badgeTextBrush, badgeRect, sf)
                    End Using
                End Using
            End Using

            y += headerH + gap

            ' 2-column grid of the 8 Koot bars (4 rows x 2 columns)
            Dim footerH = PtToPx(28.0F, dpi)
            Dim gridH = Math.Max(PtToPx(40.0F, dpi), bounds.Bottom - pad - footerH - gap - y)
            Dim rows = 4
            Dim rowH = gridH / rows
            Dim colGap = PtToPx(14.0F, dpi)
            Dim colW = (innerW - colGap) / 2.0F
            Dim labelW = colW * 0.34F
            Dim scoreW = colW * 0.18F
            Dim barW = Math.Max(PtToPx(24.0F, dpi), colW - labelW - scoreW - PtToPx(6.0F, dpi))
            Dim barH = Math.Min(PtToPx(9.0F, dpi), rowH * 0.55F)

            Using trackBrush As New SolidBrush(Theme.DisabledFill)
                Using labelBrush As New SolidBrush(Theme.BodyText)
                    Using greenBrush As New SolidBrush(Theme.Success)
                        Using redBrush As New SolidBrush(Theme.Error)
                            Using rightFmt As New StringFormat() With {.Alignment = StringAlignment.Far, .LineAlignment = StringAlignment.Center}
                                Using leftFmt As New StringFormat() With {.Alignment = StringAlignment.Near, .LineAlignment = StringAlignment.Center}
                                    For idx = 0 To graph.Items.Count - 1
                                        Dim item = graph.Items(idx)
                                        Dim col = idx \ rows
                                        Dim row = idx Mod rows
                                        If col > 1 Then Exit For

                                        Dim cellX = innerLeft + col * (colW + colGap)
                                        Dim cellY = y + row * rowH
                                        Dim labelRect As New RectangleF(cellX, cellY, labelW, rowH)
                                        g.DrawString(item.Label, Theme.Small, labelBrush, labelRect, leftFmt)

                                        Dim trackX = cellX + labelW + PtToPx(3.0F, dpi)
                                        Dim trackY = cellY + (rowH - barH) / 2.0F
                                        Dim trackRect As New RectangleF(trackX, trackY, barW, barH)
                                        g.FillRectangle(trackBrush, trackRect)

                                        Dim ratio = CSng(Math.Max(0.0R, Math.Min(1.0R, item.EffectiveScore / item.MaxScore)))
                                        Dim fillBrush = If(item.IsGood, greenBrush, redBrush)
                                        Dim fillW = If(ratio > 0, Math.Max(PtToPx(2.0F, dpi), barW * ratio), 0.0F)
                                        If fillW > 0 Then
                                            g.FillRectangle(fillBrush, trackX, trackY, fillW, barH)
                                        End If

                                        Dim scoreText = String.Format(CultureInfo.InvariantCulture, "{0:0.#}/{1:0}", item.EffectiveScore, item.MaxScore)
                                        Dim scoreRect As New RectangleF(trackX + barW + PtToPx(3.0F, dpi), cellY, scoreW, rowH)
                                        g.DrawString(scoreText, Theme.Small, fillBrush, scoreRect, rightFmt)
                                    Next
                                End Using
                            End Using
                        End Using
                    End Using
                End Using
            End Using

            ' Overall Score Bar (0 .. 18 Min .. 36)
            Dim totalY = bounds.Bottom - pad - footerH
            Using mutedBrush As New SolidBrush(Theme.TextMuted)
                Using overallBrush As New SolidBrush(resultColor)
                    Dim caption = String.Format(CultureInfo.InvariantCulture,
                                                "Overall Guna Score: {0:0.#} / {1:0}  (General: {2:0.#}, With Cancellations: {3:0.#}, Min Pass: 18)",
                                                graph.EffectiveTotal, graph.MaxTotal, graph.TotalGeneral, graph.TotalModified)
                    g.DrawString(caption, Theme.Small, mutedBrush, innerLeft, totalY)

                    Dim totalBarY = totalY + PtToPx(14.0F, dpi)
                    Dim totalBarH = PtToPx(10.0F, dpi)
                    Using trackBrush As New SolidBrush(Theme.DisabledFill)
                        g.FillRectangle(trackBrush, innerLeft, totalBarY, innerW, totalBarH)
                    End Using
                    Dim overallRatio = CSng(Math.Max(0.0R, Math.Min(1.0R, graph.EffectiveTotal / graph.MaxTotal)))
                    If overallRatio > 0 Then
                        g.FillRectangle(overallBrush, innerLeft, totalBarY, innerW * overallRatio, totalBarH)
                    End If

                    ' 18/36 minimum threshold marker
                    Dim passX = innerLeft + innerW * CSng(18.0R / graph.MaxTotal)
                    Using tickPen As New Pen(Theme.Heading, Math.Max(1.0F, PtToPx(1.0F, dpi)))
                        g.DrawLine(tickPen, passX, totalBarY - PtToPx(2.0F, dpi), passX, totalBarY + totalBarH + PtToPx(2.0F, dpi))
                    End Using
                End Using
            End Using
        Finally
            g.SmoothingMode = prevSmoothing
        End Try
    End Sub

    Private Shared Function ExtractNumbers(text As String) As List(Of Double)
        Dim list As New List(Of Double)()
        For Each m As Match In NumberPattern.Matches(text)
            Dim v As Double
            If Double.TryParse(m.Value, NumberStyles.Float, CultureInfo.InvariantCulture, v) Then
                list.Add(v)
            End If
        Next
        Return list
    End Function

    Private Shared Function PtToPx(pt As Single, dpi As Single) As Single
        Return pt / 72.0F * dpi
    End Function
End Class
