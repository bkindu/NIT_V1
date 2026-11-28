Imports System.Collections.Generic

''' <summary>Preview state: pages, zoom, search, and the print settings. The form only displays it.</summary>
Public NotInheritable Class TextGanitViewModel
    Private ReadOnly _job As PrintJobContext
    Private ReadOnly _store As ISettingsStore
    Private _pages As IReadOnlyList(Of String) = Array.Empty(Of String)()
    Private _hits As IReadOnlyList(Of TextMatch) = Array.Empty(Of TextMatch)()
    Private _hit As Integer = -1
    Private _rangeMode As String = "All"
    Private _message As String = ""

    ''' <summary>Raised when the preview should be drawn again.</summary>
    Public Event Changed As EventHandler

    ''' <summary>Loads the screen report and the saved settings.</summary>
    Public Sub New(job As PrintJobContext, store As ISettingsStore)
        _job = If(job, New PrintJobContext())
        _store = If(store, New FileSettingsStore())
        Settings = _store.Load()
        Settings.ApplyReferenceLayout()
        Settings.Bold = True
        Settings.ReportKind = _job.Kind
        If _job.LegacyFont <> "" Then Settings.FaceName = _job.LegacyFont
        ClampMargins()
        ZoomText = "100%"
        PagesText = "1"
        LoadReport(BuilderText(_job.Horoscope))
    End Sub

    ''' <summary>Paper and ink.</summary>
    Public Property Settings As PrintSettings

    ''' <summary>Sheets of the report now on screen.</summary>
    Public ReadOnly Property Pages As IReadOnlyList(Of String)
        Get
            Return _pages
        End Get
    End Property

    ''' <summary>Zero-based sheet.</summary>
    Public Property PageIndex As Integer

    ''' <summary>How many sheets the report has.</summary>
    Public ReadOnly Property PageCount As Integer
        Get
            Return Math.Max(1, _pages.Count)
        End Get
    End Property

    ''' <summary>Toolbar zoom text, including Fit Width and Fit Page.</summary>
    Public Property ZoomText As String

    ''' <summary>Search query. Matching is case-insensitive and does not change the report.</summary>
    Public Property SearchText As String = ""

    ''' <summary>All, Current, or Pages.</summary>
    Public Property RangeMode As String
        Get
            Return _rangeMode
        End Get
        Set(value As String)
            _rangeMode = If(value, "All")
        End Set
    End Property

    ''' <summary>Text in the Pages box.</summary>
    Public Property PagesText As String

    ''' <summary>Shown when the Pages box cannot be read. Empty when it is valid or unused.</summary>
    Public Property RangeError As String = ""

    ''' <summary>Status and error line. Empty hides the strip.</summary>
    Public Property Message As String
        Get
            Return _message
        End Get
        Set(value As String)
            _message = If(value, "")
        End Set
    End Property

    ''' <summary>"n of m" for the current search. Empty when the box is empty.</summary>
    Public ReadOnly Property SearchHint As String
        Get
            If SearchText Is Nothing OrElse SearchText.Length = 0 Then Return ""
            If _hits.Count = 0 Then Return "0 of 0"
            Return (_hit + 1).ToString() & " of " & _hits.Count.ToString()
        End Get
    End Property

    ''' <summary>True when a previous sheet exists.</summary>
    Public ReadOnly Property CanGoBack As Boolean
        Get
            Return PageIndex > 0
        End Get
    End Property

    ''' <summary>True when a later sheet exists.</summary>
    Public ReadOnly Property CanGoForward As Boolean
        Get
            Return PageIndex < PageCount - 1
        End Get
    End Property

    ''' <summary>Current Page is only offered when the report has more than one sheet.</summary>
    Public ReadOnly Property CurrentPageEnabled As Boolean
        Get
            Return PageCount > 1
        End Get
    End Property

    ''' <summary>Match toolbar buttons need a girl chart.</summary>
    Public ReadOnly Property MatchEnabled As Boolean
        Get
            Return _job IsNot Nothing AndAlso _job.HasSecondaryChart
        End Get
    End Property

    ''' <summary>"Page x of y".</summary>
    Public ReadOnly Property StatusText As String
        Get
            Return "Page " & (PageIndex + 1).ToString() & " of " & PageCount.ToString()
        End Get
    End Property

    ''' <summary>Highlights on the open sheet.</summary>
    Public Function Highlights() As IReadOnlyList(Of TextSpan)
        Dim list As New List(Of TextSpan)()
        Dim hit As TextMatch
        For Each hit In _hits
            If hit.PageIndex = PageIndex Then list.Add(New TextSpan With {.Start = hit.Start, .Length = hit.Length})
        Next
        Return list
    End Function

    ''' <summary>Page numbers to print, starting at 1.</summary>
    Public Function SelectedPages() As IReadOnlyList(Of Integer)
        If _rangeMode = "Current" AndAlso CurrentPageEnabled Then
            Return New Integer() {PageIndex + 1}
        End If
        If _rangeMode = "Pages" Then
            Dim parsed As IReadOnlyList(Of Integer) = Nothing
            Dim errorText = ""
            If PageRangeParser.TryParse(PagesText, PageCount, parsed, errorText) Then Return parsed
            Return Array.Empty(Of Integer)()
        End If
        Dim all As New List(Of Integer)()
        Dim number = 1
        While number <= PageCount
            all.Add(number)
            number += 1
        End While
        Return all
    End Function

    ''' <summary>Checks the Pages box and remembers the settings.</summary>
    Public Sub Refresh()
        ClampMargins()
        RangeError = ""
        If _rangeMode = "Pages" Then
            Dim parsed As IReadOnlyList(Of Integer) = Nothing
            Dim errorText = ""
            If Not PageRangeParser.TryParse(PagesText, PageCount, parsed, errorText) Then RangeError = errorText
        End If
        If Not CurrentPageEnabled AndAlso _rangeMode = "Current" Then _rangeMode = "All"
        If PageIndex > PageCount - 1 Then PageIndex = PageCount - 1
        If PageIndex < 0 Then PageIndex = 0
        Try
            _store.Save(Settings)
        Catch
        End Try
        Raise()
    End Sub

    ''' <summary>Moves to the previous sheet.</summary>
    Public Sub PreviousPage()
        If Not CanGoBack Then Return
        PageIndex -= 1
        Raise()
    End Sub

    ''' <summary>Moves to the next sheet.</summary>
    Public Sub NextPage()
        If Not CanGoForward Then Return
        PageIndex += 1
        Raise()
    End Sub

    ''' <summary>Jumps to a 1-based sheet number.</summary>
    Public Sub ShowPage(number As Integer)
        If number < 1 Then number = 1
        If number > PageCount Then number = PageCount
        PageIndex = number - 1
        Raise()
    End Sub

    ''' <summary>Finds the next match and opens its sheet.</summary>
    Public Sub NextMatch()
        If _hits.Count = 0 Then Return
        _hit += 1
        If _hit >= _hits.Count Then _hit = 0
        PageIndex = _hits(_hit).PageIndex
        Raise()
    End Sub

    ''' <summary>Finds the previous match and opens its sheet.</summary>
    Public Sub PreviousMatch()
        If _hits.Count = 0 Then Return
        _hit -= 1
        If _hit < 0 Then _hit = _hits.Count - 1
        PageIndex = _hits(_hit).PageIndex
        Raise()
    End Sub

    ''' <summary>Rebuilds the hit list from the current query.</summary>
    Public Sub SearchAgain()
        _hits = FindHits(SearchText)
        _hit = If(_hits.Count = 0, -1, 0)
        If _hit >= 0 Then PageIndex = _hits(0).PageIndex
        Raise()
    End Sub

    ''' <summary>Shows another stored report, such as match making. An empty report leaves the current pages in place.</summary>
    Public Sub ShowBuilder(builder As IReportTextBuilder)
        Dim text = BuilderText(builder)
        If text.Length = 0 Then
            Message = "That report is not in this reading."
            Raise()
            Return
        End If
        Message = ""
        LoadReport(text)
    End Sub

    Private Sub LoadReport(text As String)
        _pages = ReportPageRenderer.Paginate(LegacyPages.Split(text), Settings)
        PageIndex = 0
        SearchAgain()
    End Sub

    Private Sub ClampMargins()
        Settings.MarginLeft = PrintSettings.ClampMargin(Settings.MarginLeft)
        Settings.MarginRight = PrintSettings.ClampMargin(Settings.MarginRight)
        Settings.MarginTop = PrintSettings.ClampMargin(Settings.MarginTop)
        Settings.MarginBottom = PrintSettings.ClampMargin(Settings.MarginBottom)
    End Sub

    Private Function FindHits(query As String) As IReadOnlyList(Of TextMatch)
        Dim hits As New List(Of TextMatch)()
        If query Is Nothing OrElse query.Length = 0 Then Return hits
        Dim index = 0
        While index < _pages.Count
            Dim page = _pages(index)
            Dim from = 0
            Dim at = page.IndexOf(query, from, StringComparison.OrdinalIgnoreCase)
            While at >= 0
                hits.Add(New TextMatch With {.PageIndex = index, .Start = at, .Length = query.Length})
                from = at + Math.Max(1, query.Length)
                If from > page.Length Then Exit While
                at = page.IndexOf(query, from, StringComparison.OrdinalIgnoreCase)
            End While
            index += 1
        End While
        Return hits
    End Function

    Private Shared Function BuilderText(builder As IReportTextBuilder) As String
        If builder Is Nothing Then Return ""
        Dim text = builder.Build()
        Return If(text, "")
    End Function

    Private Sub Raise()
        RaiseEvent Changed(Me, EventArgs.Empty)
    End Sub
End Class

''' <summary>One search match.</summary>
Public NotInheritable Class TextMatch
    Public Property PageIndex As Integer
    Public Property Start As Integer
    Public Property Length As Integer
End Class
