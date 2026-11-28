Imports System.Data
Imports System.Drawing
Imports System.Windows.Forms

''' <summary>Search of Record dialog. Empty until a search returns rows from Record_F_Natives.</summary>
Public Class SearchRecordForm
    Inherits ChromeForm

    Private ReadOnly _date As New ModernDatePicker()
    Private ReadOnly _name As New ModernTextBox()
    Private ReadOnly _place As New ModernTextBox()
    Private ReadOnly _reference As New ModernTextBox()
    Private ReadOnly _remarks As New ModernTextBox()
    Private ReadOnly _serial As New ModernTextBox()
    Private ReadOnly _grid As New DataGridView()
    Private ReadOnly _empty As New EmptyStateView()
    Private ReadOnly _count As New Label()
    Private ReadOnly _error As New Label()

    ''' <summary>Creates the search dialog.</summary>
    Public Sub New()
        Caption = "Niraml V2 — Search of Record"
        MinimumSize = New Size(980, 720)
        Size = New Size(1180, 820)
        StartPosition = FormStartPosition.CenterParent
        KeyPreview = True
        Build()
        AddHandler KeyDown, AddressOf OnKey
    End Sub

    Private Sub Build()
        Dim root As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 1, .RowCount = 3, .Padding = New Padding(16, 20, 16, 16), .BackColor = Theme.Window}
        root.RowStyles.Add(New RowStyle(SizeType.Absolute, 380))
        root.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
        root.RowStyles.Add(New RowStyle(SizeType.Absolute, 56))
        root.Controls.Add(SearchCard(), 0, 0)
        root.Controls.Add(ResultCard(), 0, 1)
        root.Controls.Add(Footer(), 0, 2)
        ContentHost.Controls.Add(root)
        ShowCount(0)
        ShowEmpty(True)
    End Sub

    Private Function SearchCard() As CardPanel
        Dim card As New CardPanel With {.Dock = DockStyle.Fill, .Margin = New Padding(0, 0, 0, 10)}
        card.HeaderGlyph = Glyph.Search
        card.Title = "Search of Record"
        card.Subtitle = "Enter one or more criteria to search your astrology records."
        Dim grid As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 2, .RowCount = 4, .BackColor = Theme.Card}
        grid.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50))
        grid.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50))
        grid.RowStyles.Add(New RowStyle(SizeType.Absolute, 72))
        grid.RowStyles.Add(New RowStyle(SizeType.Absolute, 72))
        grid.RowStyles.Add(New RowStyle(SizeType.Absolute, 72))
        grid.RowStyles.Add(New RowStyle(SizeType.Absolute, 48))
        Prepare(_name, 4)
        Prepare(_place, 6)
        Prepare(_reference, 3)
        Prepare(_remarks, 5)
        Prepare(_serial, 7)
        _date.TabIndex = 2
        AddPair(grid, 0, "Date", _date, "Ref./Address", _reference)
        AddPair(grid, 1, "Name", _name, "History/Remarks", _remarks)
        AddPair(grid, 2, "Place", _place, "Serial No. of Record", _serial)
        Dim buttons As New FlowLayoutPanel With {.Dock = DockStyle.Fill, .FlowDirection = FlowDirection.RightToLeft, .WrapContents = False, .BackColor = Theme.Card, .Padding = New Padding(0, 4, 0, 0)}
        Dim search As New ModernButton With {.Text = "Search", .Glyph = Glyph.Search, .Role = ButtonRole.Primary, .Width = 120, .TabIndex = 8}
        Dim clear As New ModernButton With {.Text = "Clear", .Glyph = Glyph.Broom, .Role = ButtonRole.Secondary, .Width = 110, .TabIndex = 9}
        AddHandler search.Click, AddressOf RunSearch
        AddHandler clear.Click, AddressOf ClearFields
        buttons.Controls.Add(clear)
        buttons.Controls.Add(search)
        grid.Controls.Add(buttons, 1, 3)
        card.Body.Controls.Add(grid)
        AcceptButton = search
        Return card
    End Function

    Private Function ResultCard() As CardPanel
        Dim card As New CardPanel With {.Dock = DockStyle.Fill}
        card.HeaderGlyph = Glyph.Document
        card.Title = "Search Results"
        card.Subtitle = "Matching records will be displayed below."
        _count.AutoSize = True
        _count.Font = Theme.Small
        _count.ForeColor = Theme.TextMuted
        _count.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        card.Controls.Add(_count)
        AddHandler card.Resize, Sub() _count.Location = New Point(card.Width - _count.Width - 28, 18)
        _grid.Dock = DockStyle.Fill
        _grid.ReadOnly = True
        _grid.AllowUserToAddRows = False
        _grid.AllowUserToDeleteRows = False
        _grid.RowHeadersVisible = False
        _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        _grid.BackgroundColor = Theme.Card
        _grid.BorderStyle = BorderStyle.None
        _grid.EnableHeadersVisualStyles = False
        _grid.ColumnHeadersHeight = 36
        _grid.RowTemplate.Height = 34
        _grid.ColumnHeadersDefaultCellStyle.BackColor = Theme.Window
        _grid.ColumnHeadersDefaultCellStyle.ForeColor = Theme.TextMuted
        _grid.ColumnHeadersDefaultCellStyle.Font = Theme.BodyStrong
        _grid.DefaultCellStyle.SelectionBackColor = Theme.ActiveFill
        _grid.DefaultCellStyle.SelectionForeColor = Theme.TextPrimary
        _grid.AlternatingRowsDefaultCellStyle.BackColor = Theme.Zebra
        _grid.Columns.Add("SN", "Serial No.")
        _grid.Columns.Add("Dt", "Date")
        _grid.Columns.Add("Name", "Name")
        _grid.Columns.Add("Place", "Place")
        _grid.Columns.Add("Ref", "Ref./Address")
        _grid.Columns.Add("Remarks", "History/Remarks")
        _grid.Columns.Add("Gender", "Gender")
        _grid.Columns.Add("Time", "Time")
        _grid.Columns("Gender").Visible = False
        _grid.Columns("Time").Visible = False
        AddHandler _grid.CellDoubleClick, AddressOf PickRow
        _empty.Dock = DockStyle.Fill
        _empty.Title = "No records found."
        _empty.Hint = "Enter search criteria and select Search."
        _error.Dock = DockStyle.Bottom
        _error.Height = 24
        _error.ForeColor = Theme.Error
        _error.Font = Theme.Small
        _error.Visible = False
        card.Body.Controls.Add(_empty)
        card.Body.Controls.Add(_grid)
        card.Body.Controls.Add(_error)
        Return card
    End Function

    Private Function Footer() As Control
        Dim bar As New Panel With {.Dock = DockStyle.Fill, .BackColor = Theme.Window}
        Dim exitButton As New ModernButton With {.Text = "Exit", .Glyph = Glyph.Leave, .Role = ButtonRole.Secondary, .Width = 110, .TabIndex = 10}
        exitButton.Anchor = AnchorStyles.Right Or AnchorStyles.Top
        AddHandler exitButton.Click, Sub() Close()
        AddHandler bar.Resize, Sub() exitButton.Location = New Point(bar.Width - exitButton.Width, 8)
        bar.Controls.Add(exitButton)
        CancelButton = exitButton
        Return bar
    End Function

    Private Shared Sub Prepare(box As ModernTextBox, tab As Integer)
        box.ShowClear = True
        box.Dock = DockStyle.Top
        box.Height = Theme.InputHeight
        box.TabIndex = tab
    End Sub

    Private Shared Sub AddPair(grid As TableLayoutPanel, row As Integer, leftCaption As String, leftField As Control, rightCaption As String, rightField As Control)
        Dim left As New Panel With {.Dock = DockStyle.Fill, .BackColor = Theme.Card, .Padding = New Padding(0, 0, 8, 0)}
        Dim right As New Panel With {.Dock = DockStyle.Fill, .BackColor = Theme.Card, .Padding = New Padding(8, 0, 0, 0)}
        left.Controls.Add(leftField)
        left.Controls.Add(New Label With {.Text = leftCaption, .Dock = DockStyle.Top, .Height = 22, .ForeColor = Theme.BodyText, .Font = Theme.LabelFont})
        right.Controls.Add(rightField)
        right.Controls.Add(New Label With {.Text = rightCaption, .Dock = DockStyle.Top, .Height = 22, .ForeColor = Theme.BodyText, .Font = Theme.LabelFont})
        leftField.Dock = DockStyle.Top
        rightField.Dock = DockStyle.Top
        grid.Controls.Add(left, 0, row)
        grid.Controls.Add(right, 1, row)
    End Sub

    Private Sub RunSearch(sender As Object, e As EventArgs)
        _error.Visible = False
        Try
            Dim table = PlaceCatalog.SearchRecords(_date.Text.Trim(), _name.Text.Trim(), _place.Text.Trim(), _reference.Text.Trim(), _remarks.Text.Trim(), _serial.Text.Trim())
            _grid.Rows.Clear()
            Dim row As DataRow
            For Each row In table.Rows
                _grid.Rows.Add(Cell(row, "SN"), Cell(row, "sBirth_Dt"), Cell(row, "Native_Name"), Cell(row, "Birth_Place"), Cell(row, "Addresses"), Cell(row, "Remarks"), Cell(row, "Gender"), Cell(row, "sBirth_Time"))
            Next
            ShowCount(_grid.Rows.Count)
            ShowEmpty(_grid.Rows.Count = 0)
        Catch ex As Exception
            _error.Text = ex.Message
            _error.Visible = True
        End Try
    End Sub

    Private Sub ClearFields(sender As Object, e As EventArgs)
        _date.Text = ""
        _name.Text = ""
        _place.Text = ""
        _reference.Text = ""
        _remarks.Text = ""
        _serial.Text = ""
        _grid.Rows.Clear()
        ShowCount(0)
        ShowEmpty(True)
        _error.Visible = False
    End Sub

    Private Sub ShowCount(count As Integer)
        _count.Text = count.ToString() & If(count = 1, " record", " records")
    End Sub

    Private Sub ShowEmpty(empty As Boolean)
        _empty.Visible = empty
        _grid.Visible = Not empty
        If empty Then _empty.BringToFront()
    End Sub

    Private Shared Function Cell(row As DataRow, column As String) As String
        If row.IsNull(column) Then Return ""
        Return row(column).ToString()
    End Function

    ''' <summary>Row chosen by a double-click.</summary>
    Public Property Chosen As SearchHit

    Private Sub PickRow(sender As Object, e As DataGridViewCellEventArgs)
        If e.RowIndex < 0 Then Return
        Dim row = _grid.Rows(e.RowIndex)
        Chosen = New SearchHit With {
            .Serial = CellText(row, "SN"),
            .BirthDate = CellText(row, "Dt"),
            .PersonName = CellText(row, "Name"),
            .Place = CellText(row, "Place"),
            .Reference = CellText(row, "Ref"),
            .Remarks = CellText(row, "Remarks"),
            .Gender = CellText(row, "Gender"),
            .BirthTime = CellText(row, "Time")
        }
        DialogResult = DialogResult.OK
        Close()
    End Sub

    Private Shared Function CellText(row As DataGridViewRow, column As String) As String
        Dim value = row.Cells(column).Value
        If value Is Nothing Then Return ""
        Return value.ToString()
    End Function

    Private Sub OnKey(sender As Object, e As KeyEventArgs)
        If e.KeyCode = Keys.Escape Then Close()
    End Sub
End Class

''' <summary>One Record_F_Natives row chosen from search.</summary>
Public Class SearchHit
    Public Property Serial As String = ""
    Public Property BirthDate As String = ""
    Public Property PersonName As String = ""
    Public Property Place As String = ""
    Public Property Reference As String = ""
    Public Property Remarks As String = ""
    Public Property Gender As String = ""
    Public Property BirthTime As String = ""
End Class
