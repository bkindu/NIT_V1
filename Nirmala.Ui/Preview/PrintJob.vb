''' <summary>Text already produced for one report. Building it does not run a calculation.</summary>
Public Interface IReportTextBuilder
    ''' <summary>Report name used by the toolbar.</summary>
    ReadOnly Property Kind As String
    ''' <summary>The stored legacy text, unchanged.</summary>
    Function Build() As String
End Interface

''' <summary>One stored report. The text is whatever the calculation already wrote.</summary>
Public NotInheritable Class StoredReportBuilder
    Implements IReportTextBuilder

    ''' <summary>Creates a builder over text that already exists.</summary>
    Public Sub New(kind As String, text As String)
        Me.Kind = If(kind, "")
        Me.Text = If(text, "")
    End Sub

    ''' <summary>Report name.</summary>
    Public ReadOnly Property Kind As String Implements IReportTextBuilder.Kind

    ''' <summary>Stored text.</summary>
    Public ReadOnly Property Text As String

    ''' <summary>Returns the stored text.</summary>
    Public Function Build() As String Implements IReportTextBuilder.Build
        Return Text
    End Function
End Class

''' <summary>What the preview opens with: the screen report and the other print choices.</summary>
Public NotInheritable Class PrintJobContext
    ''' <summary>Screen that opened the preview, such as NUMEROLOGY or VARSH.</summary>
    Public Property Kind As String = ""

    ''' <summary>Window title after the product name.</summary>
    Public Property Title As String = "Text Ganit"

    ''' <summary>Report shown when the dialog opens.</summary>
    Public Property Horoscope As IReportTextBuilder

    ''' <summary>Full match-making text.</summary>
    Public Property MatchMaking As IReportTextBuilder

    ''' <summary>Match one-page extract.</summary>
    Public Property MatchOnePage As IReportTextBuilder

    ''' <summary>Percent-page extract.</summary>
    Public Property PercentPage As IReportTextBuilder

    ''' <summary>True when a girl chart has been entered for match making.</summary>
    Public Property HasSecondaryChart As Boolean

    ''' <summary>Kundli or Asees when the stored report uses that face. Empty keeps Courier New.</summary>
    Public Property LegacyFont As String = ""

    ''' <summary>Default PDF filename suggested by Export PDF (e.g. "Varsh Phal.pdf").</summary>
    Public Property DefaultFileName As String = ""

    ''' <summary>When True, opens the PDF export dialog immediately once the preview is shown.</summary>
    Public Property StartInPdfExport As Boolean

    ''' <summary>Optional callback to open the Phalit (Predictions) reading for horoscope reports.</summary>
    Public Property OnPhalit As Action

    ''' <summary>True when the Phalit / Predictions button should appear in the toolbar.</summary>
    Public ReadOnly Property ShowPhalitButton As Boolean
        Get
            Return OnPhalit IsNot Nothing
        End Get
    End Property

    ''' <summary>True when Match Making toolbar buttons should be shown.</summary>
    Public ReadOnly Property ShowMatchButtons As Boolean
        Get
            Return HasSecondaryChart OrElse
                   (MatchMaking IsNot Nothing AndAlso Not String.IsNullOrEmpty(MatchMaking.Build())) OrElse
                   (MatchOnePage IsNot Nothing AndAlso Not String.IsNullOrEmpty(MatchOnePage.Build()))
        End Get
    End Property

    ''' <summary>True when the Percent Page toolbar button has text to print.</summary>
    Public ReadOnly Property ShowPercentButton As Boolean
        Get
            Return PercentPage IsNot Nothing AndAlso Not String.IsNullOrEmpty(PercentPage.Build())
        End Get
    End Property

    ''' <summary>Human-readable module title for the preview caption and default PDF name.</summary>
    Public Shared Function TitleForKind(kind As String) As String
        Select Case (If(kind, "")).Trim().ToUpperInvariant()
            Case "DETAILED" : Return "Detailed Horoscope"
            Case "MEDIUM" : Return "Medium Horoscope"
            Case "KUNDALI", "KUNDLI" : Return "Kundli"
            Case "MATCH_MAKING" : Return "Match Making"
            Case "VARSH" : Return "Varsh Phal"
            Case "LALKITAB" : Return "Lal Kitab"
            Case "PRASHAN" : Return "Prashan Kundli"
            Case "MUHURAT" : Return "Muhurat"
            Case "PANCHANG" : Return "Panchang"
            Case "NUMEROLOGY" : Return "Numerology"
            Case "PALMISTRY" : Return "Palmistry"
            Case "RESEARCH" : Return "Research"
            Case "BIORHYTHMS" : Return "Bio-Rhythms"
            Case "GRAPHOLOGY" : Return "Graphology"
            Case Else : Return "Text Ganit"
        End Select
    End Function

    ''' <summary>Suggested PDF file name for one report kind.</summary>
    Public Shared Function FileNameForKind(kind As String) As String
        Return TitleForKind(kind) & ".pdf"
    End Function

    ''' <summary>
    ''' Extracts the legacy 1-page Match Making summary (from PARTICULAR to GUNA MATCHING),
    ''' matching Text_Ganit.mnuPrnMatch1page_Click.
    ''' </summary>
    Public Shared Function ExtractMatchOnePage(reportText As String) As String
        If String.IsNullOrEmpty(reportText) Then Return ""
        Dim startIdx = reportText.IndexOf("PARTICULAR", StringComparison.Ordinal)
        Dim endIdx = reportText.IndexOf("GUNA MATCHING", StringComparison.Ordinal)
        If startIdx < 0 OrElse endIdx <= startIdx Then Return ""
        Dim beginAt = Math.Max(0, startIdx - 16)
        Dim length = endIdx - beginAt
        If length <= 0 Then Return ""
        Return reportText.Substring(beginAt, length).TrimEnd()
    End Function

    ''' <summary>
    ''' Extracts the legacy Percent Page between Page No. :29 and Page No. :30,
    ''' matching Text_Ganit.PercentPage_Click.
    ''' </summary>
    Public Shared Function ExtractPercentPage(reportText As String) As String
        If String.IsNullOrEmpty(reportText) Then Return ""
        Dim normalized = reportText.Replace(vbCrLf, vbLf).Replace(vbCr, vbLf)
        Dim lines = normalized.Split(ChrW(10))
        Dim result As New System.Text.StringBuilder()
        Dim i = 0
        While i < lines.Length
            If lines(i).Trim() = "Page No. :29" Then
                i += 9 ' skip Page No. :29 + 8 header rows (legacy For iX = 1 To 8)
                While i < lines.Length
                    Dim line = lines(i)
                    If line.Trim() = "Page No. :30" Then Exit While
                    Dim clean = line.Replace("#"c, " "c)
                    Dim trimmed = If(clean.Length >= 7, clean.Substring(7), "")
                    If result.Length > 0 Then result.AppendLine()
                    result.Append(trimmed)
                    i += 1
                End While
                Exit While
            End If
            i += 1
        End While
        Return result.ToString().TrimEnd()
    End Function
End Class
