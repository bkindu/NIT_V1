Imports System.Collections.Generic
Imports System.Drawing
Imports System.Windows.Forms

''' <summary>Palm feature list. OK runs the existing palm reading and does not open a preview.</summary>
Public Class PalmistryView
    Inherits UserControl
    Implements IPrintableView

    Private Const RowHeight As Integer = 28
    Private Const OptionsWidth As Integer = 300

    Private ReadOnly _catalog As IReadOnlyList(Of PalmGroup)
    Private ReadOnly _selected As New HashSet(Of String)(StringComparer.Ordinal)
    Private ReadOnly _rows As New List(Of ModernCheckBox)()
    Private ReadOnly _name As New ModernTextBox()
    Private ReadOnly _language As New SegmentedToggle()
    Private ReadOnly _search As New ModernTextBox()
    Private ReadOnly _viewMode As New SegmentedToggle()
    Private ReadOnly _count As New Label()
    Private ReadOnly _error As New Label()
    Private ReadOnly _chips As New FlowLayoutPanel()
    Private ReadOnly _columns As New TableLayoutPanel()
    Private ReadOnly _tabs As New FlowLayoutPanel()
    Private ReadOnly _mount As New ModernComboBox()
    Private ReadOnly _remedy As New ModernComboBox()
    Private ReadOnly _lucky As New ModernComboBox()
    Private ReadOnly _tips As New ToolTip()
    Private _tab As String = "Palm & Hand"
    Private _binding As Boolean

    ''' <summary>Raised when Exit should return to Data Entry.</summary>
    Public Event ExitRequested As EventHandler

    ''' <summary>Raised when the status text should change.</summary>
    Public Event StatusChanged(text As String)

    ''' <summary>Raised when OK or Refill should run the existing palm form.</summary>
    Public Event RunRequested(request As RunRequest)

    ''' <summary>Raised when Print should open the stored Palmistry report.</summary>
    Public Event PrintRequested(kind As String)

    Private ReadOnly _print As New ModernButton()

    Public ReadOnly Property PrintableKind As String Implements IPrintableView.PrintableKind
        Get
            Return If(ReportShelf.HasText("PALMISTRY"), "PALMISTRY", "")
        End Get
    End Property

    Public Function PreparePrintKind() As String Implements IPrintableView.PreparePrintKind
        Return PrintableKind
    End Function

    Public Sub RefreshPrintState()
        _print.Enabled = ReportShelf.HasText("PALMISTRY")
        _tips.SetToolTip(_print, If(_print.Enabled, "Print the report", "Generate a report first"))
    End Sub

    ''' <summary>Creates the selection page from the last palm selection, if there is one.</summary>
    Public Sub New()
        Me.New(Nothing)
    End Sub

    ''' <summary>Creates the selection page with these checks restored.</summary>
    Public Sub New(draft As PalmDraft)
        If draft Is Nothing Then draft = ChartSession.Current.Palm
        If draft Is Nothing Then draft = New PalmDraft With {.Name = ChartSession.Current.Name}
        _catalog = PalmCatalog.LoadFromDisk()
        Dock = DockStyle.Fill
        BackColor = Theme.Window
        Dim line As String
        For Each line In draft.Lines
            _selected.Add(line)
        Next
        Build()
        _name.Text = draft.Name
        _language.SelectedIndex = draft.Language
        SelectCombo(_mount, draft.Mount)
        SelectCombo(_remedy, draft.Remedy)
        SelectCombo(_lucky, draft.Lucky)
        ShowColumns()
        UpdateTray()
        RaiseEvent StatusChanged(If(_catalog.Count = 0, "PalmIndex.Txt was not found.", "Ready"))
    End Sub

    Private Sub Build()
        Dim root As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 1, .RowCount = 5, .BackColor = Theme.Window, .Padding = New Padding(16, 8, 16, 8)}
        root.RowStyles.Add(New RowStyle(SizeType.Absolute, 64))
        root.RowStyles.Add(New RowStyle(SizeType.Absolute, 84))
        root.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
        root.RowStyles.Add(New RowStyle(SizeType.Absolute, 52))
        root.RowStyles.Add(New RowStyle(SizeType.Absolute, 48))
        root.Controls.Add(Header(), 0, 0)
        root.Controls.Add(Toolbar(), 0, 1)
        root.Controls.Add(Body(), 0, 2)
        root.Controls.Add(Tray(), 0, 3)
        root.Controls.Add(Footer(), 0, 4)
        Controls.Add(root)
        _language.SetItems(New String() {"Hindi", "Punjabi", "English"})
        _viewMode.SetItems(New String() {"Categories", "All"})
        _mount.SetItems(PalmCatalog.Mounts())
        _remedy.SetItems(PalmCatalog.Remedies())
        _lucky.SetItems(PalmCatalog.Luckies())
        _mount.SelectedIndex = 0
        _remedy.SelectedIndex = 0
        _lucky.SelectedIndex = 0
        AddHandler _search.ValueChanged, Sub() ShowColumns()
        AddHandler _viewMode.SelectedIndexChanged, Sub() ShowColumns()
    End Sub

    Private Function Header() As Control
        Dim row As New Panel With {.Dock = DockStyle.Fill, .BackColor = Theme.Window}
        Dim heading As New Label With {.Text = "Palmistry", .Font = Theme.PageTitle, .ForeColor = Theme.TextPrimary, .AutoSize = True, .Location = New Point(0, 0)}
        Dim subtitle As New Label With {.Text = "Select the palm features you observe to generate a palm reading", .Font = Theme.Subtitle, .ForeColor = Theme.TextMuted, .AutoSize = True, .Location = New Point(2, 40)}
        _name.Placeholder = "Name (optional)"
        _name.Width = 280
        _name.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        AddHandler row.Resize, Sub() _name.Location = New Point(row.Width - _name.Width, 8)
        row.Controls.Add(heading)
        row.Controls.Add(subtitle)
        row.Controls.Add(_name)
        Return row
    End Function

    Private Function Toolbar() As Control
        Dim stack As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 1, .RowCount = 2, .BackColor = Theme.Window}
        stack.RowStyles.Add(New RowStyle(SizeType.Absolute, 40))
        stack.RowStyles.Add(New RowStyle(SizeType.Absolute, 40))
        Dim row As New Panel With {.Dock = DockStyle.Fill, .BackColor = Theme.Window}
        _language.Width = 240
        _language.Height = 32
        _language.Location = New Point(0, 2)
        _search.Placeholder = "Search features or code (e.g. F7, thumb, fate)..."
        _search.Location = New Point(252, 2)
        _search.Width = 420
        _search.Anchor = AnchorStyles.Left Or AnchorStyles.Top Or AnchorStyles.Right
        _viewMode.Width = 180
        _viewMode.Height = 32
        _viewMode.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        _count.AutoSize = True
        _count.Font = Theme.BodyStrong
        _count.ForeColor = Theme.Primary
        _count.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        Dim clear As New ModernButton With {.Text = "Clear all", .Role = ButtonRole.Secondary, .Width = 110, .Height = 32, .Anchor = AnchorStyles.Top Or AnchorStyles.Right}
        AddHandler clear.Click, Sub()
                                    _selected.Clear()
                                    ShowColumns()
                                    UpdateTray()
                                End Sub
        AddHandler row.Resize, Sub()
                                    clear.Location = New Point(row.Width - clear.Width, 2)
                                    _count.Location = New Point(clear.Left - _count.Width - 12, 8)
                                    _viewMode.Location = New Point(_count.Left - _viewMode.Width - 12, 2)
                                    _search.Width = Math.Max(160, _viewMode.Left - _search.Left - 12)
                                End Sub
        row.Controls.Add(_language)
        row.Controls.Add(_search)
        row.Controls.Add(_viewMode)
        row.Controls.Add(_count)
        row.Controls.Add(clear)
        _tabs.Dock = DockStyle.Fill
        _tabs.WrapContents = True
        _tabs.BackColor = Theme.Window
        Dim caption As String
        For Each caption In PalmCatalog.Tabs()
            Dim tab = caption
            Dim button As New ModernButton With {.Text = tab, .Role = ButtonRole.Secondary, .Height = 30, .Width = 108, .Margin = New Padding(0, 0, 6, 4)}
            AddHandler button.Click, Sub()
                                          _tab = tab
                                          ShowColumns()
                                      End Sub
            _tabs.Controls.Add(button)
        Next
        stack.Controls.Add(row, 0, 0)
        stack.Controls.Add(_tabs, 0, 1)
        Return stack
    End Function

    Private Function Body() As Control
        Dim split As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 2, .BackColor = Theme.Window}
        split.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        split.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, OptionsWidth))
        _columns.Dock = DockStyle.Fill
        _columns.BackColor = Theme.Window
        split.Controls.Add(_columns, 0, 0)
        split.Controls.Add(Options(), 1, 0)
        Return split
    End Function

    Private Function Options() As Control
        Dim stack As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 1, .RowCount = 2, .BackColor = Theme.Window, .Padding = New Padding(8, 0, 0, 0)}
        stack.RowStyles.Add(New RowStyle(SizeType.Absolute, 250))
        stack.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
        stack.Controls.Add(OptionCard(), 0, 0)
        stack.Controls.Add(ActionCard(), 0, 1)
        Return stack
    End Function

    Private Function OptionCard() As CardPanel
        Dim card As New CardPanel With {.Dock = DockStyle.Fill, .Margin = New Padding(0, 0, 0, 8)}
        card.Title = "Report Options"
        Dim host As New Panel With {.Dock = DockStyle.Fill, .BackColor = Theme.Card}
        AddField(host, "Parvat (Mounts)", _mount, 0)
        AddField(host, "Upay (Remedies)", _remedy, 64)
        AddField(host, "Lucky", _lucky, 128)
        card.Body.Controls.Add(host)
        Return card
    End Function

    Private Shared Sub AddField(host As Panel, caption As String, box As ModernComboBox, top As Integer)
        Dim label As New Label With {.Text = caption, .Font = Theme.Small, .ForeColor = Theme.TextMuted, .AutoSize = True, .Location = New Point(0, top)}
        box.Location = New Point(0, top + 18)
        box.Width = 250
        box.Anchor = AnchorStyles.Left Or AnchorStyles.Top Or AnchorStyles.Right
        host.Controls.Add(label)
        host.Controls.Add(box)
    End Sub

    Private Function ActionCard() As CardPanel
        Dim card As New CardPanel With {.Dock = DockStyle.Fill}
        card.Title = "Quick actions"
        Dim refillButton As New ModernButton With {.Text = "Refill Previous Items", .Role = ButtonRole.Secondary, .Width = 210, .Height = 34, .Location = New Point(0, 0)}
        Dim clear As New ModernButton With {.Text = "Clear", .Role = ButtonRole.Secondary, .Width = 100, .Height = 34, .Location = New Point(0, 42)}
        Dim note As New Label With {
            .Text = "Hindi is drawn in Kundli and Punjabi in Asees. The reading text is not converted.",
            .Font = Theme.Small,
            .ForeColor = Theme.TextMuted,
            .Location = New Point(0, 86),
            .Size = New Size(250, 48)
        }
        AddHandler refillButton.Click, AddressOf Refill
        AddHandler clear.Click, Sub()
                                    _selected.Clear()
                                    _mount.SelectedIndex = 0
                                    _remedy.SelectedIndex = 0
                                    _lucky.SelectedIndex = 0
                                    ShowColumns()
                                    UpdateTray()
                                End Sub
        card.Body.Controls.Add(refillButton)
        card.Body.Controls.Add(clear)
        card.Body.Controls.Add(note)
        Return card
    End Function

    Private Function Tray() As Control
        Dim row As New Panel With {.Dock = DockStyle.Fill, .BackColor = Theme.Window}
        Dim caption As New Label With {.Text = "Selected features", .Font = Theme.Small, .ForeColor = Theme.TextMuted, .AutoSize = True, .Location = New Point(0, 0)}
        _chips.Location = New Point(0, 18)
        _chips.Height = 30
        _chips.Anchor = AnchorStyles.Left Or AnchorStyles.Top Or AnchorStyles.Right
        _chips.WrapContents = False
        _chips.AutoScroll = True
        _chips.BackColor = Theme.Window
        AddHandler row.Resize, Sub() _chips.Width = row.Width
        row.Controls.Add(caption)
        row.Controls.Add(_chips)
        Return row
    End Function

    Private Function Footer() As Control
        Dim row As New Panel With {.Dock = DockStyle.Fill, .BackColor = Theme.Window, .Padding = New Padding(0, 4, 0, 0)}
        Dim leave As New ModernButton With {.Text = "Exit", .Role = ButtonRole.Secondary, .Width = 100, .Height = Theme.ButtonHeight, .Dock = DockStyle.Left}
        _error.AutoSize = True
        _error.ForeColor = Theme.Error
        _error.Font = Theme.Small
        _error.Visible = False
        _error.Dock = DockStyle.Left
        _error.Padding = New Padding(16, 8, 0, 0)
        Dim right As New FlowLayoutPanel With {.Dock = DockStyle.Right, .AutoSize = True, .FlowDirection = FlowDirection.LeftToRight, .WrapContents = False, .BackColor = Theme.Window}
        _print.Text = "Print"
        _print.Role = ButtonRole.Secondary
        _print.Width = 100
        _print.Height = Theme.ButtonHeight
        _print.Margin = New Padding(0, 0, 8, 0)
        Dim ok As New ModernButton With {.Text = "OK", .Role = ButtonRole.Primary, .Width = 110, .Height = Theme.ButtonHeight, .Margin = New Padding(0)}
        AddHandler leave.Click, Sub() RaiseEvent ExitRequested(Me, EventArgs.Empty)
        AddHandler _print.Click, Sub() RaiseEvent PrintRequested("PALMISTRY")
        AddHandler ok.Click, AddressOf Accept
        right.Controls.Add(_print)
        right.Controls.Add(ok)
        row.Controls.Add(right)
        row.Controls.Add(_error)
        row.Controls.Add(leave)
        RefreshPrintState()
        Return row
    End Function

    Private Sub ShowColumns()
        _binding = True
        _columns.SuspendLayout()
        _columns.Controls.Clear()
        _rows.Clear()
        Dim categories = _viewMode.SelectedIndex = 0
        _tabs.Visible = categories
        Dim query = _search.Text.Trim()
        If categories Then
            _columns.ColumnCount = 1
            _columns.ColumnStyles.Clear()
            _columns.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
            _columns.Controls.Add(ColumnPanel(GroupsFor(_tab, query)), 0, 0)
        Else
            _columns.ColumnCount = 3
            _columns.ColumnStyles.Clear()
            _columns.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 33.33F))
            _columns.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 33.33F))
            _columns.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 33.34F))
            Dim column As Integer
            For column = 0 To 2
                _columns.Controls.Add(ColumnPanel(GroupsForColumn(column, query)), column, 0)
            Next
        End If
        _columns.ResumeLayout()
        _binding = False
        UpdateTray()
    End Sub

    Private Function GroupsFor(tab As String, query As String) As IEnumerable(Of PalmGroup)
        Dim list As New List(Of PalmGroup)()
        Dim group As PalmGroup
        For Each group In _catalog
            If group.Tab = tab AndAlso HasMatch(group, query) Then list.Add(group)
        Next
        Return list
    End Function

    Private Function GroupsForColumn(column As Integer, query As String) As IEnumerable(Of PalmGroup)
        Dim list As New List(Of PalmGroup)()
        Dim group As PalmGroup
        For Each group In _catalog
            If group.Column = column AndAlso HasMatch(group, query) Then list.Add(group)
        Next
        Return list
    End Function

    Private Function HasMatch(group As PalmGroup, query As String) As Boolean
        If query = "" Then Return True
        Dim line As PalmLine
        For Each line In group.Lines
            If Matches(line, query) Then Return True
        Next
        Return False
    End Function

    Private Shared Function Matches(line As PalmLine, query As String) As Boolean
        If line.Text.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0 Then Return True
        If line.Code.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0 Then Return True
        Return False
    End Function

    Private Function ColumnPanel(groups As IEnumerable(Of PalmGroup)) As Panel
        Dim host As New Panel With {.Dock = DockStyle.Fill, .AutoScroll = True, .BackColor = Theme.Window}
        Dim y = 0
        Dim group As PalmGroup
        For Each group In groups
            Dim card = GroupCard(group, _search.Text.Trim())
            card.Location = New Point(0, y)
            card.Width = Math.Max(180, host.ClientSize.Width - 8)
            card.Anchor = AnchorStyles.Left Or AnchorStyles.Top Or AnchorStyles.Right
            host.Controls.Add(card)
            y += card.Height + 8
        Next
        AddHandler host.Resize, Sub()
                                    Dim item As Control
                                    For Each item In host.Controls
                                        item.Width = Math.Max(180, host.ClientSize.Width - 8)
                                    Next
                                End Sub
        Return host
    End Function

    Private Function GroupCard(group As PalmGroup, query As String) As Panel
        Dim card As New Panel With {.BackColor = Theme.Card, .Padding = New Padding(8)}
        Dim y = 4
        Dim line As PalmLine
        For Each line In group.Lines
            If query <> "" AndAlso Not Matches(line, query) AndAlso Not line.IsHeading Then Continue For
            If line.IsHeading AndAlso query <> "" AndAlso Not Matches(line, query) AndAlso Not GroupHasFeatureMatch(group, query) Then Continue For
            Dim row = FeatureRow(line, query)
            row.Location = New Point(8, y)
            row.Width = 320
            row.Anchor = AnchorStyles.Left Or AnchorStyles.Top Or AnchorStyles.Right
            card.Controls.Add(row)
            y += RowHeight
        Next
        card.Height = Math.Max(RowHeight, y + 8)
        Return card
    End Function

    Private Shared Function GroupHasFeatureMatch(group As PalmGroup, query As String) As Boolean
        Dim line As PalmLine
        For Each line In group.Lines
            If Not line.IsHeading AndAlso Matches(line, query) Then Return True
        Next
        Return False
    End Function

    Private Function FeatureRow(line As PalmLine, query As String) As Panel
        Dim row As New Panel With {.Height = RowHeight, .BackColor = If(_selected.Contains(line.Text), Theme.ActiveFill, Theme.Card)}
        Dim box As New ModernCheckBox With {.Text = If(line.IsHeading, line.Label, line.Number & "  " & line.Label), .HighlightWhenChecked = True, .Dock = DockStyle.Fill, .TabStop = True, .Tag = line.Text}
        box.Checked = _selected.Contains(line.Text)
        _tips.SetToolTip(box, line.Text)
        AddHandler box.CheckedChanged, Sub() Toggle(line.Text, box.Checked, row)
        AddHandler box.KeyDown, AddressOf MoveRow
        _rows.Add(box)
        row.Controls.Add(box)
        If line.Code <> "" Then
            Dim chip As New Label With {.Text = line.Code, .Font = New Font("Consolas", 8.0F), .ForeColor = Theme.TextMuted, .TextAlign = ContentAlignment.MiddleCenter, .Dock = DockStyle.Right, .Width = 52}
            If query <> "" AndAlso line.Code.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0 Then chip.ForeColor = Theme.Primary
            row.Controls.Add(chip)
        End If
        Return row
    End Function

    Private Sub Toggle(line As String, checked As Boolean, row As Panel)
        If _binding Then Return
        If checked Then
            _selected.Add(line)
            row.BackColor = Theme.ActiveFill
        Else
            _selected.Remove(line)
            row.BackColor = Theme.Card
        End If
        UpdateTray()
        _error.Visible = False
    End Sub

    Private Sub MoveRow(sender As Object, e As KeyEventArgs)
        Dim box = TryCast(sender, ModernCheckBox)
        If box Is Nothing Then Return
        Dim index = _rows.IndexOf(box)
        If index < 0 Then Return
        If e.KeyCode = Keys.Down AndAlso index < _rows.Count - 1 Then
            _rows(index + 1).Focus()
            e.Handled = True
        ElseIf e.KeyCode = Keys.Up AndAlso index > 0 Then
            _rows(index - 1).Focus()
            e.Handled = True
        ElseIf e.KeyCode = Keys.Home Then
            _rows(0).Focus()
            e.Handled = True
        ElseIf e.KeyCode = Keys.End Then
            _rows(_rows.Count - 1).Focus()
            e.Handled = True
        End If
    End Sub

    Private Sub UpdateTray()
        Dim features = 0
        Dim group As PalmGroup
        For Each group In _catalog
            Dim line As PalmLine
            For Each line In group.Lines
                If Not line.IsHeading AndAlso _selected.Contains(line.Text) Then features += 1
            Next
        Next
        _count.Text = features.ToString() & " selected"
        _chips.Controls.Clear()
        For Each group In _catalog
            Dim line As PalmLine
            For Each line In group.Lines
                If line.Code = "" OrElse Not _selected.Contains(line.Text) Then Continue For
                _chips.Controls.Add(Chip(line))
            Next
        Next
    End Sub

    Private Function Chip(line As PalmLine) As Button
        Dim button As New Button With {.Text = line.Code & "  ×", .AutoSize = True, .Height = 26, .FlatStyle = FlatStyle.Flat, .BackColor = Theme.ActiveFill, .ForeColor = Theme.TextPrimary, .Margin = New Padding(0, 0, 6, 0), .Tag = line.Text}
        button.FlatAppearance.BorderColor = Theme.CardBorder
        AddHandler button.MouseUp, Sub(sender As Object, e As MouseEventArgs)
                                        If e.X >= button.Width - 18 Then
                                            _selected.Remove(line.Text)
                                            ShowColumns()
                                        Else
                                            FocusLine(line.Text)
                                        End If
                                    End Sub
        Return button
    End Function

    Private Sub FocusLine(text As String)
        Dim box As ModernCheckBox
        For Each box In _rows
            If CStr(box.Tag) = text Then
                box.Focus()
                Dim parent = box.Parent
                While parent IsNot Nothing
                    Dim scroll = TryCast(parent, ScrollableControl)
                    If scroll IsNot Nothing AndAlso scroll.AutoScroll Then
                        scroll.ScrollControlIntoView(box)
                        Exit While
                    End If
                    parent = parent.Parent
                End While
                Exit For
            End If
        Next
    End Sub

    Private Sub Accept(sender As Object, e As EventArgs)
        Dim chosen = SelectedLines()
        Dim coded = 0
        Dim line As String
        For Each line In chosen
            If PalmCatalog.CodeOf(line) <> "" Then coded += 1
        Next
        If coded = 0 Then
            _error.Text = "Select at least one palm feature."
            _error.Visible = True
            RaiseEvent StatusChanged(_error.Text)
            Return
        End If
        _error.Visible = False
        ChartSession.Current.Name = _name.Text.Trim()
        RaiseEvent StatusChanged("Working...")
        RaiseEvent RunRequested(New RunRequest With {
            .Kind = "PALMISTRY",
            .Name = _name.Text.Trim(),
            .Language = _language.SelectedIndex,
            .PalmType = _mount.SelectedText,
            .PalmRemedy = _remedy.SelectedText,
            .PalmLucky = _lucky.SelectedText,
            .Lines = chosen
        })
    End Sub

    Private Sub Refill(sender As Object, e As EventArgs)
        Dim request As New RunRequest With {.Kind = "PALM_REFILL"}
        RaiseEvent RunRequested(request)
        _selected.Clear()
        Dim line As String
        For Each line In request.Lines
            _selected.Add(line)
        Next
        SelectCombo(_mount, request.PalmType)
        SelectCombo(_remedy, request.PalmRemedy)
        SelectCombo(_lucky, request.PalmLucky)
        ShowColumns()
        RaiseEvent StatusChanged("Previous items restored.")
    End Sub

    Private Function SelectedLines() As List(Of String)
        Dim chosen As New List(Of String)()
        Dim group As PalmGroup
        For Each group In _catalog
            Dim line As PalmLine
            For Each line In group.Lines
                If _selected.Contains(line.Text) Then chosen.Add(line.Text)
            Next
        Next
        Return chosen
    End Function

    Private Shared Sub SelectCombo(box As ModernComboBox, text As String)
        If text Is Nothing OrElse text = "" Then Return
        Dim index As Integer
        For index = 0 To box.Items.Count - 1
            If box.Items(index) = text Then
                box.SelectedIndex = index
                Return
            End If
        Next
    End Sub
End Class
