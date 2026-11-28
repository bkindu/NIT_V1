Imports System.Collections.Generic
Imports System.Drawing
Imports System.Windows.Forms

''' <summary>Research page. Condition names and combo values match YogResearch. The grid stays empty until that scan runs.</summary>
Public Class ResearchToolView
    Inherits UserControl
    Implements IPrintableView

    Private ReadOnly _yog1 As New ModernRadioButton()
    Private ReadOnly _yog2 As New ModernRadioButton()
    Private ReadOnly _yog3 As New ModernRadioButton()
    Private ReadOnly _yog4 As New ModernRadioButton()
    Private ReadOnly _yog5 As New ModernRadioButton()
    Private ReadOnly _yog6 As New ModernRadioButton()
    Private ReadOnly _planet As New ModernComboBox()
    Private ReadOnly _house As New ModernComboBox()
    Private ReadOnly _mode As New ModernComboBox()
    Private ReadOnly _rashi As New ModernComboBox()
    Private ReadOnly _maha As New ModernComboBox()
    Private ReadOnly _pair As New ModernComboBox()
    Private ReadOnly _yutiHouse As New ModernComboBox()
    Private ReadOnly _yutiMode As New ModernComboBox()
    Private ReadOnly _query As New ModernTextBox()
    Private ReadOnly _remarksOn As New ModernCheckBox()
    Private ReadOnly _remarks As New ModernTextBox()
    Private ReadOnly _topicSearch As New ModernTextBox()
    Private ReadOnly _topics As New List(Of ModernCheckBox)()
    Private ReadOnly _grid As New DataGridView()
    Private ReadOnly _empty As New Label()
    Private ReadOnly _count As New Label()
    Private ReadOnly _showTitle As New ModernCheckBox()
    Private ReadOnly _note As New Label()

    ''' <summary>Raised when Exit is clicked.</summary>
    Public Event ExitRequested As EventHandler

    ''' <summary>Raised when the status text should change.</summary>
    Public Event StatusChanged(text As String)

    ''' <summary>Raised when a display button should run the existing research scan.</summary>
    Public Event RunRequested(request As RunRequest)

    ''' <summary>Raised when Print should open the stored Research report.</summary>
    Public Event PrintRequested(kind As String)

    Private ReadOnly _print As New ModernButton()
    Private ReadOnly _printTip As New ToolTip()

    Public ReadOnly Property PrintableKind As String Implements IPrintableView.PrintableKind
        Get
            Return If(ReportShelf.HasText("RESEARCH"), "RESEARCH", "")
        End Get
    End Property

    Public Function PreparePrintKind() As String Implements IPrintableView.PreparePrintKind
        Return PrintableKind
    End Function

    Public Sub RefreshPrintState()
        _print.Enabled = ReportShelf.HasText("RESEARCH")
        _printTip.SetToolTip(_print, If(_print.Enabled, "Print the report", "Generate a report first"))
    End Sub

    ''' <summary>Creates the Research Tool page.</summary>
    Public Sub New()
        Dock = DockStyle.Fill
        BackColor = Theme.Window
        Build()
    End Sub

    Private Sub Build()
        Dim root As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 1, .BackColor = Theme.Window, .Padding = New Padding(16, 8, 16, 8)}
        root.RowCount = 3
        root.RowStyles.Add(New RowStyle(SizeType.Absolute, 64))
        root.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
        root.RowStyles.Add(New RowStyle(SizeType.Absolute, 52))
        root.Controls.Add(Header(), 0, 0)
        root.Controls.Add(Body(), 0, 1)
        root.Controls.Add(Footer(), 0, 2)
        Controls.Add(root)
        _yog1.Checked = True
        _showTitle.Checked = True
        ApplyEnable()
        SetStatus("Ready")
    End Sub

    Private Function Header() As Control
        Dim row As New Panel With {.Dock = DockStyle.Fill, .BackColor = Theme.Window}
        Dim mark As New Label With {.Text = Glyph.Search, .Font = Theme.Icon(18), .ForeColor = Theme.Primary, .AutoSize = True, .Location = New Point(0, 4)}
        Dim heading As New Label With {.Text = "Research Tool", .Font = Theme.PageTitle, .ForeColor = Theme.TextPrimary, .AutoSize = True, .Location = New Point(40, 0)}
        Dim subtitle As New Label With {.Text = "Search and display kundalis based on planetary yogas, conditions and life topics.", .Font = Theme.Subtitle, .ForeColor = Theme.TextMuted, .AutoSize = True, .Location = New Point(44, 38)}
        row.Controls.Add(mark)
        row.Controls.Add(heading)
        row.Controls.Add(subtitle)
        Return row
    End Function

    Private Function Body() As Control
        Dim grid As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 1, .RowCount = 2, .BackColor = Theme.Window}
        grid.RowStyles.Add(New RowStyle(SizeType.Percent, 58))
        grid.RowStyles.Add(New RowStyle(SizeType.Percent, 42))
        Dim top As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 2, .BackColor = Theme.Window}
        top.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 68))
        top.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 32))
        top.Controls.Add(YogCard(), 0, 0)
        top.Controls.Add(TopicCard(), 1, 0)
        grid.Controls.Add(top, 0, 0)
        grid.Controls.Add(ResultsCard(), 0, 1)
        Return grid
    End Function

    Private Function YogCard() As CardPanel
        Dim card As New CardPanel With {.Dock = DockStyle.Fill, .Margin = New Padding(0, 0, 8, 8)}
        card.Title = "YOG FOR EXPERIMENT"
        Dim stack As New Panel With {.Dock = DockStyle.Fill, .AutoScroll = True, .BackColor = Theme.Card}
        _yog1.Text = "1. A PLANET IN A HOUSE"
        _yog2.Text = "2. Parvrajaya Yog"
        _yog3.Text = "3. Grahan Yog"
        _yog4.Text = "4. Panch MahaPurush Yog (Ruchak etc)"
        _yog5.Text = "5. CONJUNCTION OF  2 PLANETS"
        _yog6.Text = "6. SPECIFIC QUERRY :"
        For Each radio In New ModernRadioButton() {_yog1, _yog2, _yog3, _yog4, _yog5, _yog6}
            radio.GroupKey = "research-yog"
            radio.Width = 420
            radio.Height = 26
            AddHandler radio.CheckedChanged, Sub() ApplyEnable()
        Next
        _planet.SetItems(New String() {" 2.SUN", " 3.MON", " 4.MAR", " 5.MER", " 6.JUP", " 7.VEN", " 8.SAT", " 9.RAH", "10.KET"})
        _house.SetItems(HouseNumbers(True))
        _mode.SetItems(New String() {"ALONE", "ALONE_OR_MORE"})
        _rashi.SetItems(HouseNumbers(True))
        _maha.SetItems(New String() {"RUCHAKA", "BHADRA", "HANSA", "MALAVYA", "SHASHA"})
        _pair.SetItems(Pairs())
        _yutiHouse.SetItems(HouseNumbers(False))
        _yutiMode.SetItems(New String() {"ALONE", "ALONE_OR_MORE"})
        _query.Placeholder = "Query number"
        _remarksOn.Text = "Write any word(s) available in Remarks to Search Unconditionally"
        _remarks.Placeholder = "Write Wording to Search unconditionally"
        AddHandler _remarksOn.CheckedChanged, Sub()
                                                   _remarks.Enabled = _remarksOn.Checked
                                                   If Not _remarksOn.Checked Then _remarks.Text = ""
                                               End Sub
        _remarks.Enabled = False
        stack.Controls.Add(FieldRow(_remarks, 36))
        stack.Controls.Add(CheckRow(_remarksOn))
        stack.Controls.Add(ComboRow(_yog6, _query))
        stack.Controls.Add(TripleRow(_yog5, _pair, _yutiHouse, _yutiMode))
        stack.Controls.Add(ComboRow(_yog4, _maha))
        stack.Controls.Add(RadioRow(_yog3))
        stack.Controls.Add(RadioRow(_yog2))
        stack.Controls.Add(QuadRow(_yog1, _planet, _house, _mode, _rashi))
        card.Body.Controls.Add(stack)
        Return card
    End Function

    Private Function TopicCard() As CardPanel
        Dim card As New CardPanel With {.Dock = DockStyle.Fill, .Margin = New Padding(0, 0, 0, 8)}
        card.Title = "Life Topics / Conditions"
        _topicSearch.Placeholder = "Search topics..."
        _topicSearch.Dock = DockStyle.Top
        _topicSearch.Height = Theme.InputHeight
        Dim list As New Panel With {.Dock = DockStyle.Fill, .AutoScroll = True, .BackColor = Theme.Card}
        Dim topic As String
        For Each topic In EntryFields.Topics()
            Dim box As New ModernCheckBox With {.Text = topic, .Dock = DockStyle.Top}
            _topics.Add(box)
            list.Controls.Add(box)
        Next
        list.Controls.Add(_topicSearch)
        AddHandler _topicSearch.ValueChanged, Sub() FilterTopics()
        card.Body.Controls.Add(list)
        Return card
    End Function

    Private Function ResultsCard() As CardPanel
        Dim card As New CardPanel With {.Dock = DockStyle.Fill, .Margin = New Padding(0)}
        card.Title = "Search Results"
        _count.Text = "Total Records: 0"
        _count.AutoSize = True
        _count.Font = Theme.Small
        _count.ForeColor = Theme.TextMuted
        _count.Dock = DockStyle.Top
        StyleGrid()
        _grid.Dock = DockStyle.Fill
        _empty.Text = "No records to display" & vbCrLf & "Set your search criteria and click one of the display buttons to view matching kundalis."
        _empty.TextAlign = ContentAlignment.MiddleCenter
        _empty.Font = Theme.Body
        _empty.ForeColor = Theme.TextMuted
        _empty.Dock = DockStyle.Fill
        _empty.BackColor = Theme.Card
        Dim host As New Panel With {.Dock = DockStyle.Fill, .BackColor = Theme.Card}
        host.Controls.Add(_grid)
        host.Controls.Add(_empty)
        _empty.BringToFront()
        card.Body.Controls.Add(host)
        card.Body.Controls.Add(_count)
        Return card
    End Function

    Private Sub StyleGrid()
        _grid.AllowUserToAddRows = False
        _grid.ReadOnly = True
        _grid.RowHeadersVisible = False
        _grid.BorderStyle = BorderStyle.None
        _grid.BackgroundColor = Theme.Card
        _grid.GridColor = Theme.CardBorder
        _grid.EnableHeadersVisualStyles = False
        _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        _grid.ColumnHeadersHeight = 32
        _grid.ColumnHeadersDefaultCellStyle.BackColor = Theme.Zebra
        _grid.ColumnHeadersDefaultCellStyle.ForeColor = Theme.TextMuted
        _grid.DefaultCellStyle.SelectionBackColor = Theme.ActiveFill
        _grid.DefaultCellStyle.SelectionForeColor = Theme.TextPrimary
        For Each caption In New String() {"#", "Name", "Gender", "Date of Birth", "Time", "Place", "Remarks"}
            _grid.Columns.Add(New DataGridViewTextBoxColumn With {.HeaderText = caption, .SortMode = DataGridViewColumnSortMode.NotSortable})
        Next
    End Sub

    Private Function Footer() As Control
        Dim bar As New Panel With {.Dock = DockStyle.Fill, .BackColor = Theme.Window, .Padding = New Padding(0, 6, 0, 0)}
        Dim left As New FlowLayoutPanel With {.Dock = DockStyle.Left, .AutoSize = True, .FlowDirection = FlowDirection.LeftToRight, .WrapContents = False, .BackColor = Theme.Window, .Padding = New Padding(0, 6, 0, 0)}
        _note.AutoSize = True
        _note.Font = Theme.Small
        _note.ForeColor = Theme.TextMuted
        _note.Margin = New Padding(0, 4, 16, 0)
        _showTitle.Text = "ShowTitle etc."
        left.Controls.Add(_note)
        left.Controls.Add(_showTitle)
        Dim right As New FlowLayoutPanel With {.Dock = DockStyle.Right, .AutoSize = True, .FlowDirection = FlowDirection.LeftToRight, .WrapContents = False, .BackColor = Theme.Window}
        Dim exitButton As New ModernButton With {.Text = "Exit", .Role = ButtonRole.Secondary, .Width = 90, .Height = Theme.ButtonHeight, .Margin = New Padding(0, 0, 8, 0)}
        _print.Text = "Print"
        _print.Role = ButtonRole.Secondary
        _print.Width = 96
        _print.Height = Theme.ButtonHeight
        _print.Margin = New Padding(0, 0, 8, 0)
        Dim yogas As New ModernButton With {.Text = "Display Kundalies with above Yogas", .Role = ButtonRole.Primary, .Width = 260, .Height = Theme.ButtonHeight, .MinimumSize = New Size(240, Theme.ButtonHeight), .Margin = New Padding(0, 0, 8, 0)}
        Dim life As New ModernButton With {.Text = "Display Kundalies with opted Life Script", .Role = ButtonRole.Primary, .Width = 280, .Height = Theme.ButtonHeight, .MinimumSize = New Size(260, Theme.ButtonHeight), .Margin = New Padding(0)}
        AddHandler yogas.Click, AddressOf DisplayYogas
        AddHandler life.Click, AddressOf DisplayLife
        AddHandler _print.Click, Sub() RaiseEvent PrintRequested("RESEARCH")
        AddHandler exitButton.Click, Sub() RaiseEvent ExitRequested(Me, EventArgs.Empty)
        right.Controls.Add(exitButton)
        right.Controls.Add(_print)
        right.Controls.Add(yogas)
        right.Controls.Add(life)
        bar.Controls.Add(left)
        bar.Controls.Add(right)
        RefreshPrintState()
        Return bar
    End Function

    Private Sub ApplyEnable()
        Dim planetOn = _yog1.Checked
        _planet.Enabled = planetOn
        _house.Enabled = planetOn
        _mode.Enabled = planetOn
        _rashi.Enabled = planetOn
        _maha.Enabled = _yog4.Checked
        Dim pairOn = _yog5.Checked
        _pair.Enabled = pairOn
        _yutiHouse.Enabled = pairOn
        _yutiMode.Enabled = pairOn
        _query.Enabled = _yog6.Checked
    End Sub

    Private Sub FilterTopics()
        Dim query = _topicSearch.Text.Trim()
        Dim box As ModernCheckBox
        For Each box In _topics
            box.Visible = query = "" OrElse box.Text.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0
        Next
    End Sub

    Private Sub DisplayYogas(sender As Object, e As EventArgs)
        If _yog1.Checked AndAlso (_planet.SelectedIndex < 0 OrElse _house.SelectedIndex < 0) Then
            SetStatus("Select a planet and a house.")
            Return
        End If
        If _yog4.Checked AndAlso _maha.SelectedIndex < 0 Then
            SetStatus("Select a Panch MahaPurush option.")
            Return
        End If
        If _yog5.Checked AndAlso _pair.SelectedIndex < 0 Then
            SetStatus("Select a planet pair.")
            Return
        End If
        Dim queryNumber As Integer
        If _yog6.Checked AndAlso Not Integer.TryParse(_query.Text.Trim(), queryNumber) Then
            _query.ErrorText = "Enter the query number."
            SetStatus("Enter the query number.")
            Return
        End If
        _grid.Rows.Clear()
        _count.Text = "Total Records: 0"
        _empty.Visible = True
        SetStatus("Reading the saved records.")
        RaiseEvent RunRequested(YogRequest())
    End Sub

    Private Sub DisplayLife(sender As Object, e As EventArgs)
        Dim any = False
        Dim box As ModernCheckBox
        For Each box In _topics
            If box.Checked Then any = True
        Next
        If Not any Then
            SetStatus("Select a life topic.")
            Return
        End If
        _grid.Rows.Clear()
        _count.Text = "Total Records: 0"
        _empty.Visible = True
        Dim topic = ""
        For Each box In _topics
            If box.Checked Then
                topic = box.Text
                Exit For
            End If
        Next
        Dim request = YogRequest()
        request.Kind = "RESEARCH_LIFE"
        request.Topic = topic
        SetStatus("Reading the saved records.")
        RaiseEvent RunRequested(request)
    End Sub

    Private Function YogRequest() As RunRequest
        Dim yog = 1
        If _yog2.Checked Then yog = 2
        If _yog3.Checked Then yog = 3
        If _yog4.Checked Then yog = 4
        If _yog5.Checked Then yog = 5
        If _yog6.Checked Then yog = 6
        Return New RunRequest With {
            .Kind = "RESEARCH",
            .Yog = yog,
            .Planet = _planet.SelectedText,
            .House = _house.SelectedText,
            .Mode = _mode.SelectedText,
            .Rashi = _rashi.SelectedText,
            .Maha = _maha.SelectedText,
            .Pair = _pair.SelectedText,
            .YutiHouse = _yutiHouse.SelectedText,
            .YutiMode = _yutiMode.SelectedText,
            .Query = _query.Text.Trim(),
            .RemarksOn = _remarksOn.Checked,
            .RemarksWord = _remarks.Text,
            .ShowTitle = _showTitle.Checked
        }
    End Function

    Private Sub SetStatus(text As String)
        _note.Text = text
        RaiseEvent StatusChanged(text)
    End Sub

    Private Shared Function HouseNumbers(leadingSpace As Boolean) As IEnumerable(Of String)
        Dim list As New List(Of String)()
        Dim number As Integer
        For number = 1 To 12
            If leadingSpace Then
                list.Add(Str(number))
            Else
                list.Add(number.ToString())
            End If
        Next
        Return list
    End Function

    Private Shared Function Pairs() As IEnumerable(Of String)
        Return New String() {
            "SUN-MON", "SUN-MAR", "SUN-MER", "SUN-JUP", "SUN-VEN", "SUN-SAT", "SUN-RAH", "SUN-KET",
            "MON-MAR", "MON-MER", "MON-JUP", "MON-VEN", "MON-SAT", "MON-RAH", "MON-KET",
            "MAR-MER", "MAR-JUP", "MAR-VEN", "MAR-SAT", "MAR-RAH", "MAR-KET",
            "MER-JUP", "MER-VEN", "MER-SAT", "MER-RAH", "MER-KET",
            "JUP-VEN", "JUP-SAT", "JUP-RAH", "JUP-KET",
            "VEN-SAT", "VEN-RAH", "VEN-KET", "SAT-RAH", "SAT-KET"
        }
    End Function

    Private Shared Function RadioRow(radio As Control) As Panel
        Dim host As New Panel With {.Height = 30, .Dock = DockStyle.Top, .BackColor = Theme.Card}
        radio.Dock = DockStyle.Fill
        host.Controls.Add(radio)
        Return host
    End Function

    Private Shared Function CheckRow(box As Control) As Panel
        Dim host As New Panel With {.Height = 28, .Dock = DockStyle.Top, .BackColor = Theme.Card}
        box.Dock = DockStyle.Fill
        host.Controls.Add(box)
        Return host
    End Function

    Private Shared Function FieldRow(field As Control, height As Integer) As Panel
        Dim host As New Panel With {.Height = height, .Dock = DockStyle.Top, .BackColor = Theme.Card}
        field.Dock = DockStyle.Fill
        host.Controls.Add(field)
        Return host
    End Function

    Private Shared Function ComboRow(radio As Control, combo As Control) As Panel
        Dim host As New TableLayoutPanel With {.Height = 32, .Dock = DockStyle.Top, .ColumnCount = 2, .BackColor = Theme.Card}
        host.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 62))
        host.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 38))
        radio.Dock = DockStyle.Fill
        combo.Dock = DockStyle.Fill
        combo.Height = Theme.InputHeight
        host.Controls.Add(radio, 0, 0)
        host.Controls.Add(combo, 1, 0)
        Return host
    End Function

    Private Shared Function QuadRow(radio As Control, a As Control, b As Control, c As Control, d As Control) As Panel
        Dim host As New TableLayoutPanel With {.Height = 36, .Dock = DockStyle.Top, .ColumnCount = 5, .BackColor = Theme.Card}
        host.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 36))
        host.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 16))
        host.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 16))
        host.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 16))
        host.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 16))
        radio.Dock = DockStyle.Fill
        a.Dock = DockStyle.Fill
        b.Dock = DockStyle.Fill
        c.Dock = DockStyle.Fill
        d.Dock = DockStyle.Fill
        host.Controls.Add(radio, 0, 0)
        host.Controls.Add(a, 1, 0)
        host.Controls.Add(b, 2, 0)
        host.Controls.Add(c, 3, 0)
        host.Controls.Add(d, 4, 0)
        Return host
    End Function

    Private Shared Function TripleRow(radio As Control, a As Control, b As Control, c As Control) As Panel
        Dim host As New TableLayoutPanel With {.Height = 36, .Dock = DockStyle.Top, .ColumnCount = 4, .BackColor = Theme.Card}
        host.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 40))
        host.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 20))
        host.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 20))
        host.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 20))
        radio.Dock = DockStyle.Fill
        a.Dock = DockStyle.Fill
        b.Dock = DockStyle.Fill
        c.Dock = DockStyle.Fill
        host.Controls.Add(radio, 0, 0)
        host.Controls.Add(a, 1, 0)
        host.Controls.Add(b, 2, 0)
        host.Controls.Add(c, 3, 0)
        Return host
    End Function
End Class
