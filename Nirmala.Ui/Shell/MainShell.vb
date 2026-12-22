Imports System.Collections.Generic
Imports System.Drawing
Imports System.Windows.Forms

''' <summary>Application window: title bar, menu bar, one collapsible side menu, one content page, and the status bar.</summary>
Public Class MainShell
    Inherits ChromeForm

    Private ReadOnly _menu As New SidebarMenu()
    Private ReadOnly _mainMenu As New MenuStrip()
    Private ReadOnly _nav As New ModuleNavigationBar()
    Private ReadOnly _pages As New Panel()
    Private ReadOnly _loader As New LoadingOverlay()
    Private ReadOnly _viewCache As New Dictionary(Of String, Control)(StringComparer.OrdinalIgnoreCase)
    Private ReadOnly _status As New StatusStripBar()
    Private ReadOnly _places As IReadOnlyList(Of String)
    Private _page As Control
    Private _entry As SharedHoroscopeEntryView
    Private _loaderDepth As Integer

    ''' <summary>Raised when a page should run the existing calculation.</summary>
    Public Event RunRequested(request As RunRequest)

    ''' <summary>Raised when Print should bind and print this screen's Text Ganit report.</summary>
    Public Event PrintRequested(kind As String)

    ''' <summary>Raised when Export PDF should open the print preview directly into PDF save.</summary>
    Public Event ExportPdfRequested(kind As String)

    ''' <summary>Raised when the legacy Text Ganit window should show the stored report.</summary>
    Public Event LegacyTextRequested(kind As String)

    ''' <summary>Raised when Phalit (Predictions) should open for the active horoscope.</summary>
    Public Event PhalitRequested As EventHandler

    ''' <summary>Raised when Add or Edit Place should open the existing place screen.</summary>
    Public Event PlaceRequested(line As String)

    ''' <summary>Raised when the open screen should show its own Text Ganit report, or hide it.</summary>
    Public Event ReportScreenChanged(kind As String)

    ''' <summary>Astronomy calls for the panchang screens. Set by the host before the window opens.</summary>
    Public Property Calculation As PanchangMath

    Private _shownReport As String = ""

    Private _collapseItem As ToolStripMenuItem

    ''' <summary>Opens on the Home page.</summary>
    Public Sub New()
        UseCustomChrome()
        Caption = "Niraml V2 — Home"
        WindowState = FormWindowState.Maximized
        Dim loaded As IReadOnlyList(Of String)
        Try
            loaded = PlaceCatalog.LoadLines()
        Catch
            loaded = New List(Of String)()
        End Try
        _places = loaded
        _menu.Dock = DockStyle.Left
        _menu.Collapsed = UiPrefs.GetFlag(UiPrefs.SidebarCollapsedKey, False)
        _menu.Width = _menu.ExpectedWidth()
        _pages.Dock = DockStyle.Fill
        _pages.BackColor = Theme.Window
        _pages.Controls.Add(_loader)
        ContentHost.Controls.Add(_pages)
        ContentHost.Controls.Add(_menu)
        Controls.Add(_status)
        BuildMainMenu()
        Controls.Add(_mainMenu)
        _nav.SetItems(AppMenus.TopOrder())
        _nav.ActiveKey = AppMenus.HomeKey
        _nav.Visible = False
        Controls.Add(_nav)
        DockChrome()
        AddHandler DpiChanged, Sub() SizeChrome()
        AddHandler _menu.ItemChosen, AddressOf OnMenu
        AddHandler _menu.CollapsedChanged, AddressOf OnMenuCollapsed
        AddHandler _nav.ItemChosen, AddressOf OnNav
        ShowHome()
    End Sub

    ' Docked from the back: title, menu bar, module strip on top; status bar at the bottom; content fills the rest.
    Private Sub DockChrome()
        TitleBar.Dock = DockStyle.Top
        _mainMenu.Dock = DockStyle.Top
        _nav.Dock = DockStyle.Top
        _status.Dock = DockStyle.Bottom
        ContentHost.Dock = DockStyle.Fill
        SizeChrome()
        _nav.SendToBack()
        _mainMenu.SendToBack()
        TitleBar.SendToBack()
        _status.SendToBack()
        ContentHost.BringToFront()
    End Sub

    Private Sub SizeChrome()
        TitleBar.Height = Theme.Px(Me, Theme.TitleBarHeight)
        _mainMenu.AutoSize = True
        _status.Height = Theme.Px(Me, Theme.StatusBarHeight)
        _menu.Width = _menu.ExpectedWidth()
    End Sub

    ''' <summary>Collapses or expands the side menu. Ctrl+B.</summary>
    Public Sub ToggleSideMenu()
        _menu.Collapsed = Not _menu.Collapsed
    End Sub

    Private Sub OnMenuCollapsed(sender As Object, e As EventArgs)
        UiPrefs.SetFlag(UiPrefs.SidebarCollapsedKey, _menu.Collapsed)
        If _collapseItem IsNot Nothing Then _collapseItem.Text = If(_menu.Collapsed, "Expand side menu", "Collapse side menu")
    End Sub

    Private Sub BuildMainMenu()
        _mainMenu.BackColor = Theme.Card
        _mainMenu.ForeColor = Theme.BodyText
        _mainMenu.Font = Theme.Small
        Dim file = New ToolStripMenuItem("File")
        file.DropDownItems.Add(Item("New entry", Keys.Control Or Keys.N, Sub()
                                                                          ShowDetailed()
                                                                          Dim sheet = TryCast(_page, SharedHoroscopeEntryView)
                                                                          If sheet IsNot Nothing Then sheet.ClearForm()
                                                                      End Sub))
        file.DropDownItems.Add(Item("Open record", Keys.Control Or Keys.O, Sub() OpenSearch()))
        file.DropDownItems.Add(Item("Save", Keys.Control Or Keys.S, Sub() RunSheet(Sub(view) view.RunGenerate())))
        file.DropDownItems.Add(Item("Export PDF", Keys.Control Or Keys.E, Sub() PrintOpenReport(True)))
        file.DropDownItems.Add(Item("Print", Keys.Control Or Keys.P, Sub() PrintOpenReport(False)))
        file.DropDownItems.Add(Item("Exit", Keys.Alt Or Keys.F4, Sub() Close()))
        Dim edit = New ToolStripMenuItem("Edit")
        edit.DropDownItems.Add(Item("Refill previous data", Keys.Control Or Keys.R, Sub() RunSheet(Sub(view) view.RunRefill())))
        edit.DropDownItems.Add(Item("Clear form", Keys.Control Or Keys.L, Sub() RunSheet(Sub(view) view.ClearForm())))
        edit.DropDownItems.Add(Item("Select all topics", Keys.None, Sub() RunSheet(Sub(view) view.SelectAllTopics())))
        edit.DropDownItems.Add(Item("Clear topics", Keys.None, Sub() RunSheet(Sub(view) view.ClearAllTopics())))
        Dim viewMenu = New ToolStripMenuItem("View")
        viewMenu.DropDownItems.Add(Item("Show title etc.", Keys.None, Sub() RunSheet(Sub(sheet) sheet.ToggleShowTitle())))
        viewMenu.DropDownItems.Add(Item("Data file", Keys.None, Sub() RunSheet(Sub(sheet) sheet.ToggleDataFile())))
        viewMenu.DropDownItems.Add(Item("Full screen", Keys.F11, Sub() ToggleFullScreen()))
        _collapseItem = Item(If(_menu.Collapsed, "Expand side menu", "Collapse side menu"), Keys.Control Or Keys.B, Sub() ToggleSideMenu())
        viewMenu.DropDownItems.Add(_collapseItem)
        viewMenu.DropDownItems.Add(Item("Home", Keys.None, Sub() RunWithLoader("Loading Home...", AddressOf ShowHome)))
        Dim tools = New ToolStripMenuItem("Tools")
        tools.DropDownItems.Add(Item("Place database", Keys.None, Sub() RaiseEvent PlaceRequested("")))
        Dim settings = Item("Settings", Keys.None, Sub() _status.StateText = "Ready")
        settings.Enabled = False
        tools.DropDownItems.Add(settings)
        Dim help = New ToolStripMenuItem("Help")
        help.DropDownItems.Add(Item("User guide", Keys.F1, Sub() _status.StateText = "Enter the birth details, then Generate."))
        help.DropDownItems.Add(Item("About Niraml V2", Keys.None, Sub() _status.StateText = "Niraml V2 | Astrology Software"))
        _mainMenu.Items.Add(file)
        _mainMenu.Items.Add(edit)
        _mainMenu.Items.Add(viewMenu)
        _mainMenu.Items.Add(tools)
        _mainMenu.Items.Add(help)
    End Sub

    Private Shared Function Item(text As String, keys As Keys, action As Action) As ToolStripMenuItem
        Dim menuItem As New ToolStripMenuItem(text)
        If keys <> Keys.None Then menuItem.ShortcutKeys = keys
        AddHandler menuItem.Click, Sub() action()
        Return menuItem
    End Function

    Private Sub RunSheet(action As Action(Of SharedHoroscopeEntryView))
        Dim view = TryCast(_page, SharedHoroscopeEntryView)
        If view Is Nothing Then
            _status.StateText = "Open a data entry screen first."
            Return
        End If
        action(view)
    End Sub

    Private Sub OpenSearch()
        ShowSearch()
    End Sub

    Private Sub PrintOpenReport(Optional exportPdf As Boolean = False)
        TriggerPrint(exportPdf)
    End Sub

    ''' <summary>Routes Print or Export PDF from the active module view through IPrintableView.</summary>
    Public Function TriggerPrint(Optional exportPdf As Boolean = False) As Boolean
        Dim printable = TryCast(_page, IPrintableView)
        If printable Is Nothing Then
            _status.StateText = "Generate a report first."
            Return False
        End If
        Dim kind = printable.PreparePrintKind()
        If String.IsNullOrEmpty(kind) OrElse Not ReportShelf.HasText(kind) Then
            _status.StateText = "Generate a report first."
            Return False
        End If
        _shownReport = kind
        Dim msg = If(exportPdf, "Preparing PDF Export...", "Opening Print Preview...")
        RunWithLoader(msg, Sub()
                               If exportPdf Then
                                   RaiseEvent ExportPdfRequested(kind)
                               Else
                                   RaiseEvent PrintRequested(kind)
                               End If
                           End Sub)
        Return True
    End Function

    Private Sub ToggleFullScreen()
        If WindowState = FormWindowState.Maximized Then
            WindowState = FormWindowState.Normal
        Else
            WindowState = FormWindowState.Maximized
        End If
    End Sub

    ''' <summary>True while the loading overlay is active.</summary>
    Public ReadOnly Property IsLoading As Boolean
        Get
            Return _loaderDepth > 0
        End Get
    End Property

    ''' <summary>Shows the loading overlay over the content area while executing synchronous work.</summary>
    Public Sub RunWithLoader(message As String, work As Action)
        If work Is Nothing Then Return
        _loaderDepth += 1
        If _loaderDepth = 1 Then
            _loader.ShowMessage(message)
            _status.StateText = message
            UseWaitCursor = True
            If IsHandleCreated AndAlso Visible Then Application.DoEvents()
        Else
            _loader.Message = message
        End If
        Try
            work()
        Finally
            _loaderDepth = Math.Max(0, _loaderDepth - 1)
            If _loaderDepth = 0 Then
                _loader.HideOverlay()
                UseWaitCursor = False
                If _status.StateText = message Then _status.StateText = "Ready"
            End If
        End Try
    End Sub

    Private Sub OnNav(sender As Object, e As SideItemEventArgs)
        If e Is Nothing OrElse e.Item Is Nothing OrElse Not e.Item.Enabled Then Return
        Dim sheet = TryCast(_page, SharedHoroscopeEntryView)
        Dim key = e.Item.Key
        Dim onSheet = key = AppMenus.DetailedKey OrElse key = AppMenus.KundliKey OrElse key = AppMenus.MediumKey OrElse key = AppMenus.MatchKey OrElse key = AppMenus.VarshKey OrElse key = AppMenus.LalKey
        If sheet IsNot Nothing AndAlso onSheet Then
            RunWithLoader("Loading " & e.Item.Text & "...", Sub()
                                                               sheet.ChooseMode(key)
                                                               _nav.ActiveKey = key
                                                               ActivateShared(key)
                                                           End Sub)
            Return
        End If
        OnMenu(sender, e)
        _nav.ActiveKey = key
    End Sub

    Private Sub OnMenu(sender As Object, e As SideItemEventArgs)
        If e Is Nothing OrElse e.Item Is Nothing Then Return
        _nav.ActiveKey = e.Item.Key
        Dim key = e.Item.Key
        If key = AppMenus.SearchKey Then
            ShowSearch()
            Return
        End If
        RunWithLoader("Loading " & e.Item.Text & "...", Sub()
                                                           If key = AppMenus.HomeKey Then
                                                               ShowHome()
                                                               Return
                                                           End If
                                                           If key = AppMenus.DetailedKey OrElse key = AppMenus.KundliKey OrElse key = AppMenus.MediumKey OrElse key = AppMenus.MatchKey OrElse key = AppMenus.VarshKey OrElse key = AppMenus.LalKey Then
                                                               ShowShared(key)
                                                               Return
                                                           End If
                                                           If key = AppMenus.MuhuratKey Then
                                                               ShowMuhurat()
                                                               Return
                                                           End If
                                                           If key = AppMenus.PanchangKey Then
                                                               ShowPanchang()
                                                               Return
                                                           End If
                                                           If key = AppMenus.MatchKey Then
                                                               ShowMatch()
                                                               Return
                                                           End If
                                                           If key = AppMenus.PrashanKey Then
                                                               ShowPrashan()
                                                               Return
                                                           End If
                                                           If key = AppMenus.ResearchKey Then
                                                               ShowResearch()
                                                               Return
                                                           End If
                                                           If key = AppMenus.PalmistryKey Then
                                                               ShowPalmistry()
                                                               Return
                                                           End If
                                                           If key = AppMenus.NumerologyKey Then
                                                               ShowNumerologyEntry()
                                                               Return
                                                           End If
                                                           ShowBirth(key)
                                                       End Sub)
    End Sub

    Private Sub ShowDetailed()
        ShowShared(AppMenus.DetailedKey)
    End Sub

    ''' <summary>Status line used when a report section fails.</summary>
    Public Sub ShowStatus(text As String)
        If text = "" Then Return
        _status.LeftText = text
        _status.StateText = "Error"
    End Sub

    Private Sub ShowShared(mode As String)
        Caption = "Niraml V2 — Data Entry Sheet"
        _nav.ActiveKey = mode
        _status.LeftText = "Niraml V2 | Astrology Software"
        _status.StateText = "Ready"
        _menu.HeaderText = ""
        _menu.SetItems(AppMenus.TopOrder())
        _menu.Activate(mode)
        If _entry Is Nothing OrElse _entry.IsDisposed Then
            _entry = New SharedHoroscopeEntryView(_places, mode)
            AddHandler _entry.ExitRequested, Sub() Close()
            AddHandler _entry.SearchRequested, Sub() ShowSearch()
            AddHandler _entry.StatusChanged, Sub(text As String) _status.StateText = text
            AddHandler _entry.ModeChanged, Sub(key As String)
                                                _nav.ActiveKey = key
                                                ActivateShared(key)
                                            End Sub
            AddHandler _entry.RecordChanged, Sub() ApplyReport(_entry.ReportKind)
            AddHandler _entry.PrintRequested, AddressOf ForwardPrint
            AddHandler _entry.PlaceRequested, Sub(line As String) RaiseEvent PlaceRequested(line)
            AddHandler _entry.RunRequested, AddressOf Forward
        Else
            _entry.ChooseMode(mode)
        End If
        Swap(_entry)
        ApplyReport(_entry.ReportKind)
    End Sub

    Private Sub ActivateShared(mode As String)
        Caption = "Niraml V2 — Data Entry Sheet"
        _menu.Activate(mode)
    End Sub

    ''' <summary>Reloads the place list on the open data entry sheet.</summary>
    Public Sub ReloadSharedPlaces()
        PlaceCatalog.InvalidateCache()
        Dim view = TryCast(_page, SharedHoroscopeEntryView)
        If view IsNot Nothing Then view.ReloadPlaces()
    End Sub

    Private Function CachedView(Of T As Control)(key As String, factory As Func(Of T)) As T
        Dim existing As Control = Nothing
        If _viewCache.TryGetValue(key, existing) AndAlso existing IsNot Nothing AndAlso Not existing.IsDisposed Then
            Return DirectCast(existing, T)
        End If
        Dim created = factory()
        _viewCache(key) = created
        Return created
    End Function

    Private Sub UsePanchangMenu()
        _menu.SetItems(AppMenus.TopOrder())
        _menu.Activate(AppMenus.PanchangKey)
    End Sub

    Private Sub ShowHome()
        Caption = "Niraml V2 — Home"
        _status.LeftText = "Niraml V2 | Astrology Software"
        _status.StateText = "Ready"
        _nav.ActiveKey = AppMenus.HomeKey
        _menu.HeaderText = ""
        _menu.SetItems(AppMenus.TopOrder())
        _menu.Activate(AppMenus.HomeKey)
        Dim view = CachedView(AppMenus.HomeKey, Function()
                                                    Dim v As New HomeView(_places, Function() Calculation)
                                                    AddHandler v.PlaceRequested, Sub(line As String) RaiseEvent PlaceRequested(line)
                                                    AddHandler v.StatusChanged, Sub(text As String) _status.StateText = text
                                                    AddHandler v.OpenPanchang, Sub() RunWithLoader("Loading Panchang...", AddressOf ShowPanchang)
                                                    Return v
                                                End Function)
        Swap(view)
    End Sub

    Private Sub ShowPanchang()
        Caption = "Niraml V2 — Panchang Dashboard"
        _status.LeftText = "Niraml V2 | Astrology Software"
        _status.StateText = "Ready"
        _nav.ActiveKey = AppMenus.PanchangKey
        _menu.HeaderText = ""
        UsePanchangMenu()
        Dim view = CachedView(AppMenus.PanchangKey, Function()
                                                        Dim v As New PanchangDashboardView(_places, Calculation)
                                                        AddHandler v.PlaceRequested, Sub(line As String) RaiseEvent PlaceRequested(line)
                                                        AddHandler v.StatusChanged, Sub(text As String) _status.StateText = text
                                                        AddHandler v.OpenFinder, Sub() RunWithLoader("Loading Muhurat Finder...", AddressOf ShowMuhuratFinder)
                                                        AddHandler v.OpenImport, Sub() RunWithLoader("Loading Data Import...", AddressOf ShowPanchangImport)
                                                        AddHandler v.BackRequested, Sub() RunWithLoader("Loading Data Entry...", Sub() ShowShared(AppMenus.DetailedKey))
                                                        AddHandler v.PrintRequested, AddressOf OpenReportPreview
                                                        Return v
                                                    End Function)
        Swap(view)
    End Sub

    Private Sub ShowMuhuratFinder()
        Caption = "Niraml V2 — Muhurat Finder"
        _status.StateText = "Ready"
        _nav.ActiveKey = AppMenus.PanchangKey
        UsePanchangMenu()
        Dim view = CachedView("MUHURAT_FINDER", Function()
                                                    Dim v As New MuhuratFinderView(_places, Calculation)
                                                    AddHandler v.PlaceRequested, Sub(line As String) RaiseEvent PlaceRequested(line)
                                                    AddHandler v.StatusChanged, Sub(text As String) _status.StateText = text
                                                    AddHandler v.BackRequested, Sub() RunWithLoader("Loading Panchang...", AddressOf ShowPanchang)
                                                    AddHandler v.PrintRequested, AddressOf OpenReportPreview
                                                    Return v
                                                End Function)
        Swap(view)
    End Sub

    Private Sub ShowPanchangImport()
        Caption = "Niraml V2 — Data Import"
        _status.StateText = "Ready"
        _nav.ActiveKey = AppMenus.PanchangKey
        UsePanchangMenu()
        Dim view = CachedView("PANCHANG_IMPORT", Function()
                                                     Dim v As New PanchangImportView(_places, Calculation)
                                                     AddHandler v.PlaceRequested, Sub(line As String) RaiseEvent PlaceRequested(line)
                                                     AddHandler v.StatusChanged, Sub(text As String) _status.StateText = text
                                                     AddHandler v.BackRequested, Sub() RunWithLoader("Loading Panchang...", AddressOf ShowPanchang)
                                                     Return v
                                                 End Function)
        Swap(view)
    End Sub

    Private Sub OpenReportPreview(model As MuhuratReportModel)
        If model Is Nothing Then Return
        Dim text = model.ReportText()
        If text = "" Then Return
        Dim kind = If(TypeOf _page Is PanchangDashboardView, "PANCHANG", "MUHURAT")
        ReportShelf.Store(kind, model.Title, "", text)
        RunWithLoader("Opening Print Preview...", Sub() RaiseEvent PrintRequested(kind))
    End Sub

    Private Sub ShowMuhurat()
        Caption = "Niraml V2 — Data Entry Sheet"
        _status.LeftText = "Niraml V2 | Astrology Software"
        _status.StateText = "Ready"
        _menu.HeaderText = ""
        _menu.SetItems(AppMenus.DetailedOrder())
        _menu.Activate(AppMenus.MuhuratKey)
        Dim view = CachedView(AppMenus.MuhuratKey, Function()
                                                       Dim v As New MuhuratView(_places)
                                                       AddHandler v.ExitRequested, Sub() Close()
                                                       AddHandler v.RunRequested, AddressOf Forward
                                                       AddHandler v.PrintRequested, AddressOf ForwardPrint
                                                       AddHandler v.PlaceRequested, Sub(line As String) RaiseEvent PlaceRequested(line)
                                                       Return v
                                                   End Function)
        view.RefreshPrintState()
        Swap(view)
    End Sub

    Private Sub ShowMatch()
        ShowShared(AppMenus.MatchKey)
    End Sub

    Private Sub ShowPrashan()
        Caption = "Niraml V2 — Prashan Kundli"
        _status.LeftText = "Niraml V2 | Astrology Software"
        _status.StateText = "Ready"
        _menu.HeaderText = ""
        _menu.SetItems(AppMenus.DetailedOrder())
        _menu.Activate(AppMenus.PrashanKey)
        Dim view = CachedView(AppMenus.PrashanKey, Function()
                                                       Dim v As New PrashanKundliView(_places)
                                                       AddHandler v.ExitRequested, Sub() Close()
                                                       AddHandler v.StatusChanged, Sub(text As String) _status.StateText = text
                                                       AddHandler v.RunRequested, AddressOf Forward
                                                       AddHandler v.PrintRequested, AddressOf ForwardPrint
                                                       AddHandler v.PlaceRequested, Sub(line As String) RaiseEvent PlaceRequested(line)
                                                       Return v
                                                   End Function)
        view.RefreshPrintState()
        Swap(view)
    End Sub

    Private Sub ShowResearch()
        Caption = "Niraml V2 — Research Tool"
        _status.LeftText = "Niraml V2 | Astrology Software"
        _status.StateText = "Ready"
        _menu.HeaderText = ""
        _menu.SetItems(AppMenus.DetailedOrder())
        _menu.Activate(AppMenus.ResearchKey)
        Dim view = CachedView(AppMenus.ResearchKey, Function()
                                                        Dim v As New ResearchToolView()
                                                        AddHandler v.ExitRequested, Sub() Close()
                                                        AddHandler v.StatusChanged, Sub(text As String) _status.StateText = text
                                                        AddHandler v.RunRequested, AddressOf Forward
                                                        AddHandler v.PrintRequested, AddressOf ForwardPrint
                                                        Return v
                                                    End Function)
        view.RefreshPrintState()
        Swap(view)
    End Sub

    Private Sub ShowPalmistry()
        ShowPalmistry(ChartSession.Current.Palm)
    End Sub

    Private Sub ShowPalmistry(draft As PalmDraft)
        Caption = "Niraml V2 — Palmistry"
        _status.LeftText = "Niraml V2 | Astrology Software"
        _status.StateText = "Ready"
        _menu.HeaderText = ""
        _menu.SetItems(AppMenus.DetailedOrder())
        _menu.Activate(AppMenus.PalmistryKey)
        Dim view As PalmistryView
        If draft Is Nothing Then
            view = CachedView(AppMenus.PalmistryKey, Function()
                                                         Dim v As New PalmistryView(Nothing)
                                                         AddHandler v.ExitRequested, Sub() RunWithLoader("Loading Data Entry...", AddressOf ShowDetailed)
                                                         AddHandler v.StatusChanged, Sub(text As String) _status.StateText = text
                                                         AddHandler v.RunRequested, AddressOf Forward
                                                         AddHandler v.PrintRequested, AddressOf ForwardPrint
                                                         Return v
                                                     End Function)
        Else
            view = New PalmistryView(draft)
            AddHandler view.ExitRequested, Sub() RunWithLoader("Loading Data Entry...", AddressOf ShowDetailed)
            AddHandler view.StatusChanged, Sub(text As String) _status.StateText = text
            AddHandler view.RunRequested, AddressOf Forward
            AddHandler view.PrintRequested, AddressOf ForwardPrint
        End If
        view.RefreshPrintState()
        Swap(view)
    End Sub

    ''' <summary>Shows the palm dashboard. Print opens the stored reading.</summary>
    Public Sub ShowPalmResult(draft As PalmDraft)
        If draft Is Nothing Then Return
        Caption = "Niraml V2 — Palmistry"
        _status.StateText = "Ready"
        _menu.HeaderText = ""
        _menu.SetItems(AppMenus.DetailedOrder())
        _menu.Activate(AppMenus.PalmistryKey)
        Dim view As New PalmistryResultView(draft)
        AddHandler view.EditRequested, Sub() ShowPalmistry(draft)
        AddHandler view.PrintRequested, AddressOf ForwardPrint
        Swap(view)
        BringToFront()
    End Sub

    ''' <summary>Shows the Match Making report the calculation already wrote.</summary>
    Public Sub ShowMatchResult(reportText As String)
        If reportText Is Nothing OrElse reportText = "" Then Return
        Caption = "Niraml V2 — Match Making"
        _status.StateText = "Ready"
        _menu.HeaderText = ""
        _menu.SetItems(AppMenus.DetailedOrder())
        _menu.Activate(AppMenus.MatchKey)
        Dim view As New MatchMakingDashboardView(reportText)
        AddHandler view.EditRequested, Sub() ShowMatch()
        AddHandler view.PrintRequested, AddressOf ForwardPrint
        AddHandler view.LegacyTextRequested, Sub(kind As String) RaiseEvent LegacyTextRequested(kind)
        Swap(view)
        BringToFront()
    End Sub

    ''' <summary>Shows the Varsh Phal report the calculation already wrote.</summary>
    Public Sub ShowVarsh(reportText As String)
        If reportText Is Nothing OrElse reportText = "" Then Return
        Caption = "Niraml V2 — Varsh Phal"
        _status.StateText = "Ready"
        _menu.HeaderText = ""
        _menu.SetItems(AppMenus.DetailedOrder())
        _menu.Activate(AppMenus.VarshKey)
        Dim view As New VarshPhalDashboardView(reportText)
        AddHandler view.BackRequested, Sub() ShowShared(AppMenus.VarshKey)
        AddHandler view.PrintRequested, AddressOf ForwardPrint
        Swap(view)
        BringToFront()
    End Sub

    ''' <summary>Shows the Lal Kitab report the calculation already wrote.</summary>
    Public Sub ShowLalKitab(reportText As String)
        If reportText Is Nothing OrElse reportText = "" Then Return
        Caption = "Niraml V2 — Lal Kitab"
        _status.StateText = "Ready"
        _menu.HeaderText = ""
        _menu.SetItems(AppMenus.DetailedOrder())
        _menu.Activate(AppMenus.LalKey)
        Dim view As New LalKitabVarshView(reportText)
        AddHandler view.BackRequested, Sub() ShowShared(AppMenus.LalKey)
        AddHandler view.PrintRequested, AddressOf ForwardPrint
        Swap(view)
        BringToFront()
    End Sub

    Private Sub ShowBirth(activeKey As String)
        Caption = "Niraml V2 — Data Entry Sheet"
        _status.LeftText = "Niraml V2 | Astrology Software"
        _status.StateText = ""
        _menu.HeaderText = ""
        _menu.SetItems(AppMenus.DetailedOrder())
        _menu.Activate(activeKey)
        Dim view As New DataEntryView(_places)
        view.ChoiceKey = activeKey
        AddHandler view.ExitRequested, Sub() Close()
        AddHandler view.RecordChanged, Sub() ApplyReport(view.ReportKind)
        AddHandler view.PrintRequested, AddressOf ForwardPrint
        AddHandler view.RunRequested, AddressOf Forward
        AddHandler view.PlaceRequested, Sub(line As String) RaiseEvent PlaceRequested(line)
        Swap(view)
        ApplyReport(view.ReportKind)
    End Sub

    Private Sub ShowNumerologyEntry()
        Caption = "Niraml V2 — Data Entry Sheet"
        _status.LeftText = "Niraml V2 | Astrology Software"
        _status.StateText = "Ready"
        _menu.HeaderText = ""
        _menu.SetItems(AppMenus.DetailedOrder())
        _menu.Activate(AppMenus.NumerologyKey)
        Dim view = CachedView(AppMenus.NumerologyKey, Function()
                                                          Dim v As New NumerologyEntryView()
                                                          AddHandler v.ExitRequested, Sub() Close()
                                                          AddHandler v.RecordChanged, Sub() ApplyReport(v.ReportKind)
                                                          AddHandler v.PrintRequested, AddressOf ForwardPrint
                                                          AddHandler v.RunRequested, AddressOf Forward
                                                          Return v
                                                      End Function)
        view.RefreshPrintState()
        Swap(view)
        ApplyReport(view.ReportKind)
    End Sub

    ''' <summary>Shows the numerology dashboard and binds its full report in Text Ganit.</summary>
    Public Sub ShowNumerology(sheet As NumerologyResult)
        If sheet Is Nothing Then Return
        Caption = "Niraml V2 — Numerology"
        _status.StateText = "Ready"
        _menu.HeaderText = ""
        _menu.SetItems(AppMenus.DetailedOrder())
        _menu.Activate(AppMenus.NumerologyKey)
        Dim view As New NumerologyDashboardView(sheet)
        AddHandler view.AgainRequested, Sub() ShowNumerologyEntry()
        AddHandler view.PrintRequested, AddressOf ForwardPrint
        Swap(view)
        ApplyReport(If(ReportShelf.HasText("NUMEROLOGY"), "NUMEROLOGY", ""))
        BringToFront()
    End Sub

    ''' <summary>Replaces the page with the kundli or prashan report. The side menu stays as it is.</summary>
    Public Sub ShowBoard(board As HoroscopeBoard)
        If board Is Nothing Then Return
        Caption = "Niraml V2 — " & board.Title
        _status.StateText = "Ready"
        _menu.HeaderText = ""
        _menu.SetItems(AppMenus.DetailedOrder())
        Dim key = AppMenus.KundliKey
        If board.Kind = "PRASHAN" Then key = AppMenus.PrashanKey
        If board.Kind = "LALKITAB" Then key = AppMenus.LalKey
        _menu.Activate(key)
        Dim view As New HoroscopeBoardView(board)
        AddHandler view.BackRequested, Sub()
                                            If board.Kind = "PRASHAN" Then
                                                ShowPrashan()
                                            Else
                                                ShowShared(key)
                                            End If
                                        End Sub
        AddHandler view.PrintRequested, AddressOf ForwardPrint
        AddHandler view.PhalitRequested, Sub() RunWithLoader("Opening Predictions...", Sub() RaiseEvent PhalitRequested(Me, EventArgs.Empty))
        Swap(view)
        BringToFront()
    End Sub

    Private Sub ForwardPrint(kind As String)
        If kind = "" OrElse Not ReportShelf.HasText(kind) Then Return
        _shownReport = kind
        RunWithLoader("Opening Print Preview...", Sub() RaiseEvent PrintRequested(kind))
    End Sub

    Private Sub ApplyReport(kind As String)
        If kind Is Nothing Then kind = ""
        If kind = _shownReport Then Return
        _shownReport = kind
        RaiseEvent ReportScreenChanged(kind)
    End Sub

    Private Sub Forward(request As RunRequest)
        Dim label = If(request Is Nothing OrElse String.IsNullOrWhiteSpace(request.Kind), "Generating report...", "Generating " & PrintJobContext.TitleForKind(request.Kind) & "...")
        RunWithLoader(label, Sub() RaiseEvent RunRequested(request))
        Dim entry = TryCast(_page, DataEntryView)
        If entry IsNot Nothing Then
            entry.RefreshPrintState()
            ApplyReport(entry.ReportKind)
        End If
        Dim sharedEntry = TryCast(_page, SharedHoroscopeEntryView)
        If sharedEntry IsNot Nothing Then
            sharedEntry.RefreshPrintState()
            ApplyReport(sharedEntry.ReportKind)
        End If
        Dim numEntry = TryCast(_page, NumerologyEntryView)
        If numEntry IsNot Nothing Then
            numEntry.RefreshPrintState()
            ApplyReport(numEntry.ReportKind)
        End If
        Dim prashan = TryCast(_page, PrashanKundliView)
        If prashan IsNot Nothing Then prashan.RefreshPrintState()
        Dim research = TryCast(_page, ResearchToolView)
        If research IsNot Nothing Then research.RefreshPrintState()
        Dim palm = TryCast(_page, PalmistryView)
        If palm IsNot Nothing Then palm.RefreshPrintState()
        Dim muhurat = TryCast(_page, MuhuratView)
        If muhurat IsNot Nothing Then muhurat.RefreshPrintState()
    End Sub

    Private Function IsCached(control As Control) As Boolean
        If control Is Nothing Then Return False
        If Object.ReferenceEquals(control, _entry) Then Return True
        For Each cached In _viewCache.Values
            If Object.ReferenceEquals(control, cached) Then Return True
        Next
        Return False
    End Function

    Private Sub Swap(view As Control)
        If Object.ReferenceEquals(_page, view) Then
            view.Visible = True
            Return
        End If
        _pages.SuspendLayout()
        If _page IsNot Nothing Then
            If IsCached(_page) Then
                _page.Visible = False
            Else
                _pages.Controls.Remove(_page)
                _page.Dispose()
            End If
        End If
        view.Dock = DockStyle.Fill
        If view.Parent IsNot _pages Then
            _pages.Controls.Add(view)
        End If
        view.Visible = True
        view.BringToFront()
        If _loader.Visible Then _loader.BringToFront()
        _page = view
        _pages.ResumeLayout(True)
        ApplyReport("")
    End Sub

    ''' <summary>Shows the printed Muhurat text on the open Muhurat page.</summary>
    Public Sub ApplyMuhuratReport(text As String)
        If Not String.IsNullOrEmpty(text) Then
            ReportShelf.Store("MUHURAT", "MUHURAT", "", text)
        End If
        Dim view = TryCast(_page, MuhuratView)
        If view IsNot Nothing Then view.ShowPrinted(text)
    End Sub

    ''' <summary>Opens the Search of Record dialog.</summary>
    Public Sub ShowSearch()
        Using dialog As New SearchRecordForm()
            If dialog.ShowDialog(Me) <> DialogResult.OK OrElse dialog.Chosen Is Nothing Then Return
            Dim hit = dialog.Chosen
            If TypeOf _page Is SharedHoroscopeEntryView Then
                DirectCast(_page, SharedHoroscopeEntryView).ApplyFound(hit)
            ElseIf TypeOf _page Is DetailedHoroscopeEntryView Then
                DirectCast(_page, DetailedHoroscopeEntryView).ApplyFound(hit)
            ElseIf TypeOf _page Is DataEntryView Then
                DirectCast(_page, DataEntryView).ApplyFound(hit)
            Else
                ShowDetailed()
                DirectCast(_page, SharedHoroscopeEntryView).ApplyFound(hit)
            End If
        End Using
    End Sub
End Class
