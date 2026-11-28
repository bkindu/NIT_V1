Imports System.Collections.Generic
Imports System.Drawing
Imports System.Windows.Forms

''' <summary>Text Ganit print preview. The page text is the legacy report passed in.</summary>
Public Class TextGanitPreviewForm
    Inherits ChromeForm

    Private Const ZoomItems As String = "25%|50%|75%|100%|125%|150%|200%|300%|Fit Width|Fit Page"

    Private ReadOnly _job As PrintJobContext
    Private ReadOnly _model As TextGanitViewModel
    Private ReadOnly _printer As IPrintService
    Private ReadOnly _pdf As IPdfExportService
    Private ReadOnly _papers As IReadOnlyList(Of PrintSettings)
    Private ReadOnly _preview As New PagePreviewControl()
    Private ReadOnly _debounce As New Timer()
    Private ReadOnly _tips As New ToolTip()
    Private ReadOnly _search As New SearchBox()
    Private ReadOnly _searchHint As New Label()
    Private ReadOnly _pageBox As New ModernTextBox()
    Private ReadOnly _pageTotal As New Label()
    Private ReadOnly _zoom As New ModernComboBox()
    Private ReadOnly _statusZoom As New ModernComboBox()
    Private ReadOnly _statusPage As New Label()
    Private ReadOnly _message As New Label()
    Private ReadOnly _paper As New ModernComboBox()
    Private ReadOnly _pagesBox As New ModernTextBox()
    Private ReadOnly _rangeError As New Label()
    Private ReadOnly _allPages As New ModernRadioButton()
    Private ReadOnly _currentPage As New ModernRadioButton()
    Private ReadOnly _portrait As New OrientationRadio()
    Private ReadOnly _landscape As New OrientationRadio()
    Private ReadOnly _bold As New ModernCheckBox()
    Private ReadOnly _red As New ColorRadio()
    Private ReadOnly _blue As New ColorRadio()
    Private ReadOnly _magenta As New ColorRadio()
    Private ReadOnly _black As New ColorRadio()
    Private ReadOnly _marginLeft As New MarginUpDown()
    Private ReadOnly _marginRight As New MarginUpDown()
    Private ReadOnly _marginTop As New MarginUpDown()
    Private ReadOnly _marginBottom As New MarginUpDown()
    Private ReadOnly _back As New ToolbarButton()
    Private ReadOnly _forward As New ToolbarButton()
    Private ReadOnly _match As New ToolbarButton()
    Private ReadOnly _matchOne As New ToolbarButton()
    Private _percent As ToolbarButton
    Private _binding As Boolean
    Private _middle As TableLayoutPanel

    ''' <summary>True when the Match Making toolbar buttons are mounted for this report.</summary>
    Public ReadOnly Property MatchToolbarVisible As Boolean
        Get
            Return _match.Parent IsNot Nothing AndAlso _matchOne.Parent IsNot Nothing
        End Get
    End Property

    ''' <summary>Opens the preview for one screen report.</summary>
    Public Sub New(job As PrintJobContext)
        _job = If(job, New PrintJobContext())
        _papers = PrintSettings.PaperChoices()
        _model = New TextGanitViewModel(_job, New FileSettingsStore())
        Dim service As New GanitPrintService()
        _printer = service
        _pdf = service
        Dim label = If(String.IsNullOrWhiteSpace(_job.Title), PrintJobContext.TitleForKind(_job.Kind), _job.Title)
        Caption = "Niraml V2 — Print Preview (" & label & ")"
        _binding = True
        MinimumSize = New Size(1100, 650)
        Size = New Size(1280, 800)
        KeyPreview = True
        Build()
        AddHandler _model.Changed, Sub() DrawPreview()
        AddHandler _debounce.Tick, Sub()
                                        _debounce.Stop()
                                        PushSettings()
                                    End Sub
        _debounce.Interval = 250
        Bind()
        DrawPreview()
        AddHandler Shown, Sub()
                              _preview.Focus()
                              If _job.StartInPdfExport Then ExportPdf()
                          End Sub
    End Sub

    ''' <inheritdoc />
    Protected Overrides Function ProcessCmdKey(ByRef msg As Message, keyData As Keys) As Boolean
        If keyData = Keys.Escape Then
            Close()
            Return True
        End If
        If keyData = (Keys.Control Or Keys.P) Then
            PrintCurrent()
            Return True
        End If
        If keyData = (Keys.Control Or Keys.F) Then
            _search.Focus()
            Return True
        End If
        If keyData = (Keys.Control Or Keys.D0) OrElse keyData = (Keys.Control Or Keys.NumPad0) Then
            SetZoom("100%")
            Return True
        End If
        If keyData = (Keys.Control Or Keys.Oemplus) OrElse keyData = (Keys.Control Or Keys.Add) Then
            StepZoom(1)
            Return True
        End If
        If keyData = (Keys.Control Or Keys.OemMinus) OrElse keyData = (Keys.Control Or Keys.Subtract) Then
            StepZoom(-1)
            Return True
        End If
        If keyData = Keys.F3 Then
            _model.NextMatch()
            Return True
        End If
        If keyData = (Keys.Shift Or Keys.F3) Then
            _model.PreviousMatch()
            Return True
        End If
        If Not Inside(_search) AndAlso Not Inside(_pageBox) AndAlso Not Inside(_pagesBox) Then
            If keyData = Keys.PageDown Then
                _model.NextPage()
                Return True
            End If
            If keyData = Keys.PageUp Then
                _model.PreviousPage()
                Return True
            End If
            If keyData = Keys.Home Then
                _model.ShowPage(1)
                Return True
            End If
            If keyData = Keys.End Then
                _model.ShowPage(_model.PageCount)
                Return True
            End If
        End If
        If keyData = Keys.Enter AndAlso Inside(_search) Then
            _model.NextMatch()
            Return True
        End If
        If keyData = Keys.Enter AndAlso Inside(_pageBox) Then
            JumpToTypedPage()
            Return True
        End If
        Return MyBase.ProcessCmdKey(msg, keyData)
    End Function

    Private Sub Build()
        Dim root As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 1, .RowCount = 3, .BackColor = Theme.Window}
        root.RowStyles.Add(New RowStyle(SizeType.Absolute, 76))
        root.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
        root.RowStyles.Add(New RowStyle(SizeType.Absolute, 48))
        root.Controls.Add(Toolbar(), 0, 0)
        root.Controls.Add(Body(), 0, 1)
        root.Controls.Add(Status(), 0, 2)
        ContentHost.Controls.Add(root)
    End Sub

    Private Function Toolbar() As Control
        Dim bar As New Panel With {.Dock = DockStyle.Fill, .BackColor = Theme.Card, .Padding = New Padding(8, 4, 8, 4)}
        AddHandler bar.Paint, Sub(sender As Object, e As PaintEventArgs)
                                   Using pen As New Pen(Theme.CardBorder, 1)
                                       e.Graphics.DrawLine(pen, 0, bar.Height - 1, bar.Width, bar.Height - 1)
                                   End Using
                               End Sub
        Dim flow As New FlowLayoutPanel With {.Dock = DockStyle.Fill, .FlowDirection = FlowDirection.LeftToRight, .WrapContents = False, .AutoScroll = False, .BackColor = Theme.Card}
        Dim printBtn = Tool(Glyph.Print, True, Theme.Primary, "Print" & vbCrLf & "on Paper", AddressOf PrintHoroscope)
        printBtn.Name = "btnPrint"
        flow.Controls.Add(printBtn)
        flow.Controls.Add(Separator())
        Dim showMatch = _job.ShowMatchButtons
        Dim showPercent = _job.ShowPercentButton
        _match.Name = "btnMatch"
        _match.Text = "Print Match" & vbCrLf & "Making"
        _match.Mark = Glyph.People
        _match.MarkIsGlyph = True
        _match.MarkColor = Theme.Primary
        _match.Visible = showMatch
        AddHandler _match.Click, Sub() PrintBuilder(_job.MatchMaking)
        _matchOne.Name = "btnMatchOne"
        _matchOne.Text = "Print Match" & vbCrLf & "1 Page"
        _matchOne.Mark = Glyph.Document
        _matchOne.MarkIsGlyph = True
        _matchOne.MarkColor = Theme.Primary
        _matchOne.Visible = showMatch
        AddHandler _matchOne.Click, Sub() PrintBuilder(_job.MatchOnePage)
        _percent = Tool("%", False, Theme.Primary, "Print % Page", AddressOf PrintPercent)
        _percent.Name = "btnPercent"
        _percent.Visible = showPercent
        If showMatch Then
            flow.Controls.Add(_match)
            flow.Controls.Add(_matchOne)
        End If
        If showPercent Then
            flow.Controls.Add(_percent)
        End If
        If showMatch OrElse showPercent Then
            flow.Controls.Add(Separator())
        End If
        Dim pdfBtn = Tool("PDF", False, Theme.Error, "Export PDF", AddressOf ExportPdf)
        pdfBtn.Name = "btnExportPdf"
        flow.Controls.Add(pdfBtn)
        If _job.ShowPhalitButton Then
            flow.Controls.Add(Separator())
            Dim phalitBtn = Tool(Glyph.Document, True, Theme.Primary, "Phalit" & vbCrLf & "Predictions", Sub() _job.OnPhalit.Invoke())
            phalitBtn.Name = "btnPhalit"
            flow.Controls.Add(phalitBtn)
        End If
        flow.Controls.Add(Separator())
        _back.Text = ""
        _back.Mark = Glyph.ChevronLeft
        _back.Width = 36
        _back.MarkColor = Theme.TextPrimary
        _forward.Text = ""
        _forward.Mark = Glyph.ChevronRight
        _forward.Width = 36
        _forward.MarkColor = Theme.TextPrimary
        AddHandler _back.Click, Sub() _model.PreviousPage()
        AddHandler _forward.Click, Sub() _model.NextPage()
        _pageBox.Width = 52
        _pageBox.Margin = New Padding(4, 10, 0, 0)
        _pageTotal.AutoSize = True
        _pageTotal.Margin = New Padding(4, 18, 4, 0)
        _pageTotal.ForeColor = Theme.TextMuted
        _pageTotal.Font = Theme.Body
        flow.Controls.Add(_back)
        flow.Controls.Add(_pageBox)
        flow.Controls.Add(_pageTotal)
        flow.Controls.Add(_forward)
        flow.Controls.Add(Separator())
        flow.Controls.Add(IconButton(Glyph.ZoomOut, Sub() StepZoom(-1)))
        FillZoom(_zoom)
        _zoom.Width = 120
        _zoom.Margin = New Padding(4, 10, 4, 0)
        flow.Controls.Add(_zoom)
        flow.Controls.Add(IconButton(Glyph.ZoomIn, Sub() StepZoom(1)))
        flow.Controls.Add(Separator())
        Dim searchHost As New Panel With {.Width = 280, .Height = 56, .Margin = New Padding(8, 4, 0, 0), .BackColor = Theme.Card}
        _search.Placeholder = "Search in document..."
        _search.Dock = DockStyle.Fill
        _searchHint.AutoSize = False
        _searchHint.Width = 64
        _searchHint.Dock = DockStyle.Right
        _searchHint.TextAlign = ContentAlignment.MiddleRight
        _searchHint.ForeColor = Theme.TextMuted
        _searchHint.Font = Theme.Small
        _searchHint.BackColor = Theme.Card
        searchHost.Controls.Add(_search)
        searchHost.Controls.Add(_searchHint)
        searchHost.Dock = DockStyle.Right
        searchHost.Width = 220
        bar.Controls.Add(flow)
        bar.Controls.Add(searchHost)
        _tips.SetToolTip(_match, "Enter girl's details in Match Making first")
        _tips.SetToolTip(_matchOne, "Enter girl's details in Match Making first")
        AddHandler _zoom.SelectedIndexChanged, Sub()
                                                    If _binding Then Return
                                                    SetZoom(_zoom.SelectedText)
                                                End Sub
        AddHandler _search.ValueChanged, Sub()
                                              If _binding Then Return
                                              _model.SearchText = _search.Text
                                              _model.SearchAgain()
                                          End Sub
        AddHandler _preview.ZoomRequested, AddressOf WheelZoom
        Return bar
    End Function

    Private Function Body() As Control
        _middle = New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 2, .RowCount = 1, .BackColor = Theme.Window}
        _middle.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        _middle.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 340))
        Dim host As New Panel With {.Dock = DockStyle.Fill, .BackColor = Theme.HexColor("#D5DEEA")}
        _message.Dock = DockStyle.Top
        _message.Height = 28
        _message.Visible = False
        _message.TextAlign = ContentAlignment.MiddleLeft
        _message.Padding = New Padding(12, 0, 0, 0)
        _message.ForeColor = Theme.Error
        _message.BackColor = Theme.InfoFill
        _message.Font = Theme.Small
        _preview.Dock = DockStyle.Fill
        host.Controls.Add(_preview)
        host.Controls.Add(_message)
        _middle.Controls.Add(host, 0, 0)
        _middle.Controls.Add(SettingsCard(), 1, 0)
        AddHandler _middle.Resize, Sub() SizeSettings()
        Return _middle
    End Function

    Private Function SettingsCard() As Control
        Dim card As New CardPanel With {.Dock = DockStyle.Fill, .Margin = New Padding(8, 8, 8, 8)}
        card.Title = "Print Settings"
        card.HeaderGlyph = Glyph.Print
        Dim scroll As New Panel With {.Dock = DockStyle.Fill, .AutoScroll = True, .BackColor = Theme.Card}
        Dim stack As New Panel With {.Width = 300, .BackColor = Theme.Card}
        Dim refresh As New ModernButton With {.Text = "Print Preview", .Glyph = Glyph.Print, .Role = ButtonRole.Primary, .Dock = DockStyle.Top, .Height = 40, .Margin = New Padding(0, 8, 0, 0)}
        AddHandler refresh.Click, Sub()
                                       _debounce.Stop()
                                       PushSettings()
                                   End Sub
        stack.Controls.Add(refresh)
        stack.Controls.Add(MarginGroup())
        stack.Controls.Add(ColorGroup())
        stack.Controls.Add(BoldGroup())
        stack.Controls.Add(OrientationGroup())
        stack.Controls.Add(PaperGroup())
        stack.Controls.Add(RangeGroup())
        Dim height = 0
        Dim child As Control
        For Each child In stack.Controls
            height += child.Height + child.Margin.Vertical
        Next
        stack.Height = height + 8
        scroll.Controls.Add(stack)
        AddHandler scroll.Resize, Sub() stack.Width = Math.Max(260, scroll.ClientSize.Width - 8)
        card.Body.Controls.Add(scroll)
        Return card
    End Function

    Private Function RangeGroup() As Control
        Dim panel = Group("Page Range", 118)
        Dim row As New FlowLayoutPanel With {.Dock = DockStyle.Top, .Height = 40, .FlowDirection = FlowDirection.LeftToRight, .WrapContents = False, .BackColor = Theme.Card}
        _allPages.Text = "All Pages"
        _allPages.GroupKey = "range"
        _allPages.Width = 110
        _currentPage.Text = "Current Page"
        _currentPage.GroupKey = "range"
        _currentPage.Width = 130
        row.Controls.Add(_allPages)
        row.Controls.Add(_currentPage)
        Dim pagesRow As New Panel With {.Dock = DockStyle.Top, .Height = 48, .BackColor = Theme.Card}
        Dim caption As New Label With {.Text = "Pages:", .AutoSize = True, .Location = New Point(0, 8), .ForeColor = Theme.TextMuted, .Font = Theme.Small}
        _pagesBox.Location = New Point(52, 2)
        _pagesBox.Width = 88
        Dim hint As New Label With {.Text = "(e.g. 1,3,5-7)", .AutoSize = True, .Location = New Point(148, 10), .ForeColor = Theme.TextMuted, .Font = Theme.Small}
        _rangeError.AutoSize = True
        _rangeError.Location = New Point(52, 32)
        _rangeError.ForeColor = Theme.Error
        _rangeError.Font = Theme.Small
        pagesRow.Controls.Add(caption)
        pagesRow.Controls.Add(_pagesBox)
        pagesRow.Controls.Add(hint)
        pagesRow.Controls.Add(_rangeError)
        Place(panel, pagesRow)
        Place(panel, row)
        AddHandler _allPages.CheckedChanged, Sub()
                                                  If _binding OrElse Not _allPages.Checked Then Return
                                                  _model.RangeMode = "All"
                                                  Schedule()
                                              End Sub
        AddHandler _currentPage.CheckedChanged, Sub()
                                                     If _binding OrElse Not _currentPage.Checked Then Return
                                                     _model.RangeMode = "Current"
                                                     Schedule()
                                                 End Sub
        AddHandler _pagesBox.ValueChanged, Sub()
                                                If _binding Then Return
                                                _binding = True
                                                _allPages.Checked = False
                                                _currentPage.Checked = False
                                                _binding = False
                                                _model.RangeMode = "Pages"
                                                _model.PagesText = _pagesBox.Text
                                                Schedule()
                                            End Sub
        Return panel
    End Function

    Private Function PaperGroup() As Control
        Dim panel = Group("Paper Size", 72)
        _paper.Dock = DockStyle.Top
        _paper.Width = 260
        Place(panel, _paper)
        AddHandler _paper.SelectedIndexChanged, Sub()
                                                     If _binding Then Return
                                                     ApplyPaper()
                                                     Schedule()
                                                 End Sub
        Return panel
    End Function

    Private Function OrientationGroup() As Control
        Dim panel = Group("Orientation", 64)
        Dim row As New FlowLayoutPanel With {.Dock = DockStyle.Top, .Height = 36, .WrapContents = False, .BackColor = Theme.Card}
        _portrait.Text = "Portrait"
        _portrait.Width = 118
        _portrait.Landscape = False
        _portrait.GroupKey = "orient"
        _landscape.Text = "Landscape"
        _landscape.Width = 148
        _landscape.Landscape = True
        _landscape.GroupKey = "orient"
        row.Controls.Add(_portrait)
        row.Controls.Add(_landscape)
        Place(panel, row)
        AddHandler _portrait.CheckedChanged, Sub()
                                                  If _binding OrElse Not _portrait.Checked Then Return
                                                  _model.Settings.Landscape = False
                                                  Schedule()
                                              End Sub
        AddHandler _landscape.CheckedChanged, Sub()
                                                   If _binding OrElse Not _landscape.Checked Then Return
                                                   _model.Settings.Landscape = True
                                                   Schedule()
                                               End Sub
        Return panel
    End Function

    Private Function BoldGroup() As Control
        Dim panel = Group("", 36)
        _bold.Text = "Bold"
        _bold.Dock = DockStyle.Top
        Place(panel, _bold)
        AddHandler _bold.CheckedChanged, Sub()
                                              If _binding Then Return
                                              _model.Settings.Bold = _bold.Checked
                                              Schedule()
                                          End Sub
        Return panel
    End Function

    Private Function ColorGroup() As Control
        Dim panel = Group("Font Color", 96)
        Dim row As New FlowLayoutPanel With {.Dock = DockStyle.Top, .Height = 68, .WrapContents = True, .BackColor = Theme.Card}
        Colour(_red, "Red", Color.Red)
        Colour(_blue, "Blue", Color.Blue)
        Colour(_magenta, "Magenta", Color.Magenta)
        Colour(_black, "Black", Color.Black)
        row.Controls.Add(_red)
        row.Controls.Add(_blue)
        row.Controls.Add(_magenta)
        row.Controls.Add(_black)
        Place(panel, row)
        Return panel
    End Function

    Private Function MarginGroup() As Control
        Dim panel = Group("Margins (mm)", 96)
        Dim grid As New TableLayoutPanel With {.Dock = DockStyle.Top, .Height = 68, .ColumnCount = 2, .RowCount = 2, .BackColor = Theme.Card}
        grid.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50))
        grid.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50))
        grid.Controls.Add(MarginCell("Left", _marginLeft), 0, 0)
        grid.Controls.Add(MarginCell("Right", _marginRight), 1, 0)
        grid.Controls.Add(MarginCell("Top", _marginTop), 0, 1)
        grid.Controls.Add(MarginCell("Bottom", _marginBottom), 1, 1)
        Place(panel, grid)
        AddHandler _marginLeft.ValueChanged, Sub() MarginsEdited()
        AddHandler _marginRight.ValueChanged, Sub() MarginsEdited()
        AddHandler _marginTop.ValueChanged, Sub() MarginsEdited()
        AddHandler _marginBottom.ValueChanged, Sub() MarginsEdited()
        Return panel
    End Function

    Private Function Status() As Control
        Dim bar As New Panel With {.Dock = DockStyle.Fill, .BackColor = Theme.Card}
        AddHandler bar.Paint, Sub(sender As Object, e As PaintEventArgs)
                                   Using pen As New Pen(Theme.CardBorder, 1)
                                       e.Graphics.DrawLine(pen, 0, 0, bar.Width, 0)
                                   End Using
                               End Sub
        _statusPage.AutoSize = True
        _statusPage.Location = New Point(16, 14)
        _statusPage.ForeColor = Theme.TextMuted
        _statusPage.Font = Theme.Small
        Dim exitButton As New ModernButton With {.Text = "Exit", .Glyph = Glyph.Leave, .Role = ButtonRole.Secondary, .Width = 96, .Height = 36}
        Dim zoomCaption As New Label With {.Text = "Zoom:", .AutoSize = True, .ForeColor = Theme.TextMuted, .Font = Theme.Small}
        FillZoom(_statusZoom)
        _statusZoom.Width = 120
        AddHandler exitButton.Click, Sub() Close()
        AddHandler _statusZoom.SelectedIndexChanged, Sub()
                                                          If _binding Then Return
                                                          SetZoom(_statusZoom.SelectedText)
                                                      End Sub
        AddHandler bar.Resize, Sub()
                                    exitButton.Location = New Point(bar.Width - exitButton.Width - 12, 6)
                                    _statusZoom.Location = New Point(exitButton.Left - _statusZoom.Width - 12, 6)
                                    zoomCaption.Location = New Point(_statusZoom.Left - 52, 14)
                                End Sub
        bar.Controls.Add(_statusPage)
        bar.Controls.Add(zoomCaption)
        bar.Controls.Add(_statusZoom)
        bar.Controls.Add(exitButton)
        Return bar
    End Function

    Private Sub Bind()
        _binding = True
        Dim names As New List(Of String)()
        Dim paper As PrintSettings
        Dim selected = 0
        Dim index = 0
        For Each paper In _papers
            names.Add(paper.Paper)
            If paper.Paper = _model.Settings.Paper Then selected = index
            index += 1
        Next
        _paper.SetItems(names)
        _paper.SelectedIndex = selected
        _bold.Checked = _model.Settings.Bold
        _portrait.Checked = Not _model.Settings.Landscape
        _landscape.Checked = _model.Settings.Landscape
        _red.Checked = _model.Settings.ColorName = "Red"
        _blue.Checked = _model.Settings.ColorName = "Blue"
        _magenta.Checked = _model.Settings.ColorName = "Magenta"
        _black.Checked = _model.Settings.ColorName = "Black" OrElse (_model.Settings.ColorName <> "Red" AndAlso _model.Settings.ColorName <> "Blue" AndAlso _model.Settings.ColorName <> "Magenta")
        _marginLeft.Value = _model.Settings.MarginLeft
        _marginRight.Value = _model.Settings.MarginRight
        _marginTop.Value = _model.Settings.MarginTop
        _marginBottom.Value = _model.Settings.MarginBottom
        _allPages.Checked = True
        _pagesBox.Text = "1"
        _model.PagesText = "1"
        _model.RangeMode = "All"
        SelectZoom(_model.ZoomText)
        _match.Enabled = _model.MatchEnabled
        _matchOne.Enabled = _model.MatchEnabled
        ApplyPaper()
        _binding = False
    End Sub

    Private Sub DrawPreview()
        _binding = True
        _pageBox.Text = (_model.PageIndex + 1).ToString()
        _pageTotal.Text = "/ " & _model.PageCount.ToString()
        _statusPage.Text = _model.StatusText
        _searchHint.Text = _model.SearchHint
        _back.Enabled = _model.CanGoBack
        _forward.Enabled = _model.CanGoForward
        _currentPage.Enabled = _model.CurrentPageEnabled
        _rangeError.Text = _model.RangeError
        _pagesBox.ErrorText = _model.RangeError
        _message.Text = _model.Message
        _message.Visible = _model.Message <> ""
        If Not _model.CurrentPageEnabled AndAlso _currentPage.Checked Then _allPages.Checked = True
        _binding = False
        _preview.ShowReport(_model.Pages, _model.Settings, _model.ZoomText, _model.Highlights(), _model.PageIndex)
    End Sub

    Private Sub Schedule()
        _debounce.Stop()
        _debounce.Start()
    End Sub

    Private Sub PushSettings()
        _model.PagesText = _pagesBox.Text
        _model.Refresh()
    End Sub

    Private Sub ApplyPaper()
        Dim index = _paper.SelectedIndex
        If index < 0 OrElse index >= _papers.Count Then Return
        Dim chosen = _papers(index)
        _model.Settings.Paper = chosen.Paper
        _model.Settings.WidthMm = chosen.WidthMm
        _model.Settings.HeightMm = chosen.HeightMm
    End Sub

    Private Sub MarginsEdited()
        If _binding Then Return
        _model.Settings.MarginLeft = _marginLeft.Value
        _model.Settings.MarginRight = _marginRight.Value
        _model.Settings.MarginTop = _marginTop.Value
        _model.Settings.MarginBottom = _marginBottom.Value
        Schedule()
    End Sub

    Private Sub PrintHoroscope()
        _model.ShowBuilder(_job.Horoscope)
        PrintCurrent()
    End Sub

    Private Sub PrintPercent()
        PrintBuilder(_job.PercentPage)
    End Sub

    Private Sub PrintBuilder(builder As IReportTextBuilder)
        If builder Is Nothing Then Return
        If (builder Is _job.MatchMaking OrElse builder Is _job.MatchOnePage) AndAlso Not _model.MatchEnabled Then Return
        _model.ShowBuilder(builder)
        If _model.Message <> "" Then Return
        PrintCurrent()
    End Sub

    Private Sub PrintCurrent()
        PushSettings()
        Dim pages = _model.SelectedPages()
        If pages.Count = 0 Then
            _model.Message = If(_model.RangeError = "", "There is no page to print.", _model.RangeError)
            DrawPreview()
            Return
        End If
        _model.Message = "Printing..."
        DrawPreview()
        Refresh()
        Dim outcome = _printer.Print(Me, _model.Pages, _model.Settings, pages)
        If outcome.Cancelled Then
            _model.Message = ""
        Else
            _model.Message = outcome.ErrorText
        End If
        DrawPreview()
    End Sub

    Private Sub ExportPdf()
        PushSettings()
        Dim pages = _model.SelectedPages()
        If pages.Count = 0 Then
            _model.Message = If(_model.RangeError = "", "There is no page to export.", _model.RangeError)
            DrawPreview()
            Return
        End If
        Using dialog As New SaveFileDialog()
            dialog.Filter = "PDF file|*.pdf"
            dialog.FileName = If(String.IsNullOrWhiteSpace(_job.DefaultFileName), PrintJobContext.FileNameForKind(_job.Kind), _job.DefaultFileName)
            If dialog.ShowDialog(Me) <> DialogResult.OK Then Return
            _model.Message = "Exporting PDF..."
            DrawPreview()
            Refresh()
            Dim outcome = _pdf.Export(dialog.FileName, _model.Pages, _model.Settings, pages)
            _model.Message = If(outcome.ErrorText = "", "Saved " & dialog.FileName, outcome.ErrorText)
            DrawPreview()
        End Using
    End Sub

    Private Sub JumpToTypedPage()
        Dim number As Integer
        If Integer.TryParse(_pageBox.Text, number) Then _model.ShowPage(number)
    End Sub

    Private Sub SetZoom(text As String)
        If text = "" Then Return
        _model.ZoomText = text
        _binding = True
        SelectZoom(text)
        _binding = False
        DrawPreview()
    End Sub

    Private Sub SelectZoom(text As String)
        Dim items = ZoomItems.Split("|"c)
        Dim index = Array.IndexOf(items, text)
        If index < 0 Then index = 3
        If _zoom.SelectedIndex <> index Then _zoom.SelectedIndex = index
        If _statusZoom.SelectedIndex <> index Then _statusZoom.SelectedIndex = index
    End Sub

    Private Sub StepZoom(direction As Integer)
        Dim steps = New String() {"25%", "50%", "75%", "100%", "125%", "150%", "200%", "300%"}
        Dim index = Array.IndexOf(steps, _model.ZoomText)
        If index < 0 Then index = 3
        index += direction
        If index < 0 Then index = 0
        If index > steps.Length - 1 Then index = steps.Length - 1
        SetZoom(steps(index))
    End Sub

    Private Sub WheelZoom(delta As Integer)
        StepZoom(If(delta > 0, 1, -1))
    End Sub

    Private Sub SizeSettings()
        If _middle Is Nothing OrElse _middle.ColumnStyles.Count < 2 Then Return
        Dim side = CInt(Math.Round(_middle.ClientSize.Width * 0.22R))
        If side < 320 Then side = 320
        If side > 420 Then side = 420
        _middle.ColumnStyles(1) = New ColumnStyle(SizeType.Absolute, side)
    End Sub

    Private Sub FillZoom(combo As ModernComboBox)
        combo.SetItems(ZoomItems.Split("|"c))
        combo.SelectedIndex = 3
    End Sub

    Private Sub Colour(radio As ColorRadio, name As String, swatch As Color)
        radio.Text = name
        radio.Swatch = swatch
        radio.GroupKey = "ink"
        radio.Width = If(name = "Magenta", 108, 78)
        AddHandler radio.CheckedChanged, Sub()
                                              If _binding OrElse Not radio.Checked Then Return
                                              _model.Settings.ColorName = name
                                              Schedule()
                                          End Sub
    End Sub

    Private Shared Function Tool(mark As String, glyph As Boolean, color As Color, caption As String, handler As Action) As ToolbarButton
        Dim button As New ToolbarButton With {.Text = caption, .Mark = mark, .MarkIsGlyph = glyph, .MarkColor = color}
        AddHandler button.Click, Sub() handler()
        Return button
    End Function

    Private Shared Function IconButton(mark As String, handler As Action) As ToolbarButton
        Dim button As New ToolbarButton With {.Mark = mark, .MarkIsGlyph = True, .MarkColor = Theme.TextPrimary, .Width = 36, .Text = ""}
        AddHandler button.Click, Sub() handler()
        Return button
    End Function

    Private Shared Function Separator() As Control
        Return New Panel With {.Width = 1, .Height = 32, .Margin = New Padding(6, 12, 6, 12), .BackColor = Theme.CardBorder}
    End Function

    Private Shared Function Group(title As String, height As Integer) As Panel
        Dim panel As New Panel With {.Height = height, .Dock = DockStyle.Top, .BackColor = Theme.Card}
        Dim body As New Panel With {.Dock = DockStyle.Fill, .BackColor = Theme.Card}
        panel.Controls.Add(body)
        If title <> "" Then
            Dim caption As New Label With {.Text = title, .Dock = DockStyle.Top, .Height = 22, .Font = Theme.BodyStrong, .ForeColor = Theme.TextPrimary, .BackColor = Theme.Card}
            panel.Controls.Add(caption)
        End If
        panel.Tag = body
        Return panel
    End Function

    Private Shared Sub Place(panel As Panel, child As Control)
        DirectCast(panel.Tag, Panel).Controls.Add(child)
    End Sub

    Private Shared Function MarginCell(caption As String, box As MarginUpDown) As Control
        Dim cell As New Panel With {.Dock = DockStyle.Fill, .Height = 32, .BackColor = Theme.Card, .Margin = New Padding(0, 2, 8, 2)}
        Dim label As New Label With {.Text = caption, .Dock = DockStyle.Left, .Width = 52, .TextAlign = ContentAlignment.MiddleLeft, .ForeColor = Theme.TextMuted, .Font = Theme.Small}
        box.Dock = DockStyle.Fill
        cell.Controls.Add(box)
        cell.Controls.Add(label)
        Return cell
    End Function

    Private Function Inside(root As Control) As Boolean
        Dim current As Control = ActiveControl
        While current IsNot Nothing
            If current Is root Then Return True
            current = current.Parent
        End While
        Return False
    End Function
End Class
