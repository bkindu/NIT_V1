Imports System
Imports System.Drawing
Imports System.Globalization
Imports System.IO
Imports System.Text
Imports System.Windows.Forms

''' <summary>Previews a text file and imports the valid rows. A blocked yearly file is not written.</summary>
Public Class PanchangImportView
    Inherits UserControl

    Private ReadOnly _math As PanchangMath
    Private ReadOnly _places As IReadOnlyList(Of String)
    Private ReadOnly _place As New PlaceField()
    Private ReadOnly _kind As New ModernComboBox()
    Private ReadOnly _format As New ModernTextBox()
    Private ReadOnly _delimiter As New ModernComboBox()
    Private ReadOnly _encoding As New ModernComboBox()
    Private ReadOnly _grid As New DataGridView()
    Private ReadOnly _history As New DataGridView()
    Private ReadOnly _import As New ModernButton()
    Private ReadOnly _service As New FileImportService()
    Private _preview As ImportPreview
    Private _file As String = ""

    Public Event BackRequested()
    Public Event PlaceRequested(line As String)
    Public Event StatusChanged(text As String)

    Public Sub New(places As IReadOnlyList(Of String), math As PanchangMath)
        _places = places
        _math = math
        Dock = DockStyle.Fill
        BackColor = Theme.Window
        _place.Lines = places
        _place.LoadLines = AddressOf PlaceCatalog.LoadLines
        _place.Text = FormDefaults.Patiala(places)
        _format.Text = "dd.mm.yyyy"
        AddItem(_kind, "Special muhurat", "Dosha", "Chandra masa", "Guru transit", "Vivah dates", "Vivah lagna", "Yearly panchang", "Panchang detail", "Sunrise table")
        AddItem(_delimiter, "Auto", "Semicolon", "Comma", "Tab")
        AddItem(_encoding, "UTF-8", "ANSI")
        _kind.SelectedIndex = 0
        _delimiter.SelectedIndex = 0
        _encoding.SelectedIndex = 0
        StyleGrid(_grid)
        StyleGrid(_history)
        _grid.Columns.Add("line", "Line")
        _grid.Columns.Add("status", "Status")
        _grid.Columns.Add("message", "Message")
        _history.Columns.Add("id", "Batch")
        _history.Columns.Add("file", "File")
        _history.Columns.Add("type", "Type")
        _history.Columns.Add("ok", "Imported")
        _history.Columns.Add("status", "Status")
        _import.Text = "Import valid rows"
        _import.Role = ButtonRole.Primary
        _import.Width = 180
        _import.Height = Theme.InputHeight
        _import.Enabled = False
        AddHandler _import.Click, AddressOf Commit
        AddHandler _place.PlaceRequested, Sub(line As String) RaiseEvent PlaceRequested(line)
        AllowDrop = True
        AddHandler DragEnter, AddressOf OnDrag
        AddHandler DragDrop, AddressOf OnDrop
        Dim scroll As New Panel With {.Dock = DockStyle.Fill, .AutoScroll = True, .BackColor = Theme.Window}
        Dim stack As New TableLayoutPanel With {.Dock = DockStyle.Top, .AutoSize = True, .ColumnCount = 1, .Padding = New Padding(12)}
        stack.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        stack.Controls.Add(Tools(), 0, 0)
        Dim preview As New CardPanel With {.Dock = DockStyle.Top, .Height = 280, .Title = "Preview", .Margin = New Padding(4)}
        _grid.Dock = DockStyle.Fill
        preview.Body.Controls.Add(_grid)
        stack.Controls.Add(preview, 0, 1)
        Dim past As New CardPanel With {.Dock = DockStyle.Top, .Height = 220, .Title = "Import history — each batch can be undone", .Margin = New Padding(4)}
        _history.Dock = DockStyle.Fill
        past.Body.Controls.Add(_history)
        stack.Controls.Add(past, 0, 2)
        scroll.Controls.Add(stack)
        Controls.Add(scroll)
        AddHandler Resize, Sub() stack.Width = System.Math.Max(720, scroll.ClientSize.Width - 8)
        LoadHistory()
    End Sub

    Private Function Tools() As Control
        Dim row As New TableLayoutPanel With {.Height = 72, .Dock = DockStyle.Top, .ColumnCount = 4}
        For index = 1 To 4
            row.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25))
        Next
        Dim browseButton = New ModernButton With {.Text = "Browse file", .Role = ButtonRole.Secondary, .Dock = DockStyle.Top, .Height = Theme.InputHeight}
        Dim template = New ModernButton With {.Text = "Download template", .Role = ButtonRole.Secondary, .Dock = DockStyle.Top, .Height = Theme.InputHeight}
        Dim errors = New ModernButton With {.Text = "Error log", .Role = ButtonRole.Secondary, .Dock = DockStyle.Top, .Height = Theme.InputHeight}
        Dim back = New ModernButton With {.Text = "Back", .Role = ButtonRole.Secondary, .Width = 100, .Height = Theme.InputHeight}
        Dim undoButton = New ModernButton With {.Text = "Undo batch", .Role = ButtonRole.Secondary, .Width = 120, .Height = Theme.InputHeight}
        AddHandler browseButton.Click, AddressOf Browse
        AddHandler template.Click, AddressOf SaveTemplate
        AddHandler errors.Click, AddressOf SaveErrors
        AddHandler back.Click, Sub() RaiseEvent BackRequested()
        AddHandler undoButton.Click, AddressOf UndoBatch
        Dim buttons As New FlowLayoutPanel With {.Dock = DockStyle.Top, .Height = 44}
        buttons.Controls.Add(back)
        buttons.Controls.Add(_import)
        buttons.Controls.Add(undoButton)
        row.Controls.Add(Labeled("File type", _kind), 0, 0)
        row.Controls.Add(Labeled("Date format", _format), 1, 0)
        row.Controls.Add(Labeled("Delimiter", _delimiter), 2, 0)
        row.Controls.Add(Labeled("Encoding", _encoding), 3, 0)
        Dim second As New TableLayoutPanel With {.Dock = DockStyle.Top, .AutoSize = True, .AutoSizeMode = AutoSizeMode.GrowAndShrink, .ColumnCount = 1, .RowCount = 4}
        For slot = 1 To 4
            second.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        Next
        second.Controls.Add(row, 0, 0)
        second.Controls.Add(Labeled("Place for a yearly panchang", _place), 0, 1)
        Dim files As New FlowLayoutPanel With {.Dock = DockStyle.Top, .Height = 44}
        files.Controls.Add(browseButton)
        files.Controls.Add(template)
        files.Controls.Add(errors)
        second.Controls.Add(files, 0, 2)
        second.Controls.Add(buttons, 0, 3)
        Return second
    End Function

    Private Shared Function Labeled(caption As String, child As Control) As Control
        Dim host As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 1, .RowCount = 2, .Margin = New Padding(4, 0, 4, 0)}
        host.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        host.RowStyles.Add(New RowStyle(SizeType.Absolute, 22))
        host.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
        host.Controls.Add(New Label With {.Text = caption, .Dock = DockStyle.Fill, .TextAlign = ContentAlignment.BottomLeft, .Font = Theme.LabelFont, .ForeColor = Theme.BodyText, .Margin = New Padding(0)}, 0, 0)
        child.Dock = DockStyle.Fill
        child.Margin = New Padding(0)
        host.Controls.Add(child, 0, 1)
        Return host
    End Function

    Private Shared Sub AddItem(box As ModernComboBox, ParamArray items As String())
        For Each item In items
            box.Items.Add(item)
        Next
    End Sub

    Private Shared Sub StyleGrid(grid As DataGridView)
        grid.ReadOnly = True
        grid.AllowUserToAddRows = False
        grid.RowHeadersVisible = False
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        DataGridStyler.Apply(grid)
    End Sub

    Private Sub Browse(sender As Object, e As EventArgs)
        Using dialog As New OpenFileDialog()
            dialog.Filter = "Text|*.txt;*.tsv;*.csv|All|*.*"
            If dialog.ShowDialog(FindForm()) <> DialogResult.OK Then Return
            OpenFile(dialog.FileName)
        End Using
    End Sub

    Private Sub OnDrag(sender As Object, e As DragEventArgs)
        If e.Data.GetDataPresent(DataFormats.FileDrop) Then e.Effect = DragDropEffects.Copy
    End Sub

    Private Sub OnDrop(sender As Object, e As DragEventArgs)
        Dim files = TryCast(e.Data.GetData(DataFormats.FileDrop), String())
        If files Is Nothing OrElse files.Length = 0 Then Return
        OpenFile(files(0))
    End Sub

    Private Sub OpenFile(path As String)
        _file = path
        Dim encoding As Encoding = If(_encoding.SelectedIndex = 1, Encoding.Default, New UTF8Encoding(False))
        Dim text = File.ReadAllText(path, encoding)
        _preview = ImportParsers.Parse(KindCode(), text, _format.Text, DelimiterCode())
        If _preview.Kind = ImportParsers.PanchangKind AndAlso _math IsNot Nothing AndAlso _math.Day IsNot Nothing Then
            ImportParsers.CompareSample(_preview, _format.Text, Function(day) _math.Day(day, _place.Text))
        End If
        _grid.Rows.Clear()
        For Each line In _preview.Lines
            If line.Status = "OK" Then Continue For
            _grid.Rows.Add(line.LineNumber.ToString(CultureInfo.InvariantCulture), line.Status, line.Message)
        Next
        If _grid.Rows.Count = 0 Then _grid.Rows.Add("", "OK", _preview.Importable().ToString(CultureInfo.InvariantCulture) & " valid row(s)")
        _import.Enabled = Not _preview.Blocked AndAlso _preview.Importable() > 0
        _import.Text = "Import valid rows (" & _preview.Importable().ToString(CultureInfo.InvariantCulture) & ")"
        RaiseEvent StatusChanged(If(_preview.Blocked, _preview.BlockReason, "Ready"))
    End Sub

    Private Sub Commit(sender As Object, e As EventArgs)
        If _preview Is Nothing Then Return
        Try
            Dim message = _service.Commit(_preview, Path.GetFileName(_file), _format.Text, PlaceChoice.FromLine(_place.Text).Key)
            RaiseEvent StatusChanged(message)
            LoadHistory()
        Catch ex As Exception
            RaiseEvent StatusChanged(ex.Message)
        End Try
    End Sub

    Private Sub LoadHistory()
        _history.Rows.Clear()
        Try
            For Each row In _service.History()
                _history.Rows.Add(row.Id.ToString(CultureInfo.InvariantCulture), row.FileName, row.FileType, row.RowsOk.ToString(CultureInfo.InvariantCulture), row.Status)
            Next
        Catch ex As Exception
            RaiseEvent StatusChanged(ex.Message)
        End Try
    End Sub

    Private Sub UndoBatch(sender As Object, e As EventArgs)
        If _history.CurrentRow Is Nothing Then Return
        Dim id As Long
        If Not Long.TryParse(Convert.ToString(_history.CurrentRow.Cells(0).Value), id) Then Return
        Try
            _service.Undo(id)
            LoadHistory()
            RaiseEvent StatusChanged("Batch " & id.ToString(CultureInfo.InvariantCulture) & " was removed.")
        Catch ex As Exception
            RaiseEvent StatusChanged(ex.Message)
        End Try
    End Sub

    Private Sub SaveTemplate(sender As Object, e As EventArgs)
        Using dialog As New SaveFileDialog()
            dialog.Filter = "CSV|*.csv"
            dialog.FileName = If(KindCode() = ImportParsers.PanchangKind, "panchang-template.csv", "muhurat-template.csv")
            If dialog.ShowDialog(FindForm()) <> DialogResult.OK Then Return
            Dim body = If(KindCode() = ImportParsers.PanchangKind, ImportParsers.PanchangTemplate(), TemplateFor(KindCode()))
            File.WriteAllText(dialog.FileName, body, New UTF8Encoding(False))
        End Using
    End Sub

    Private Shared Function TemplateFor(kind As String) As String
        If kind = ImportParsers.DoshaKind Then Return "dosha_code;from_date;to_date;note" & Environment.NewLine
        If kind = ImportParsers.ChandraKind Then Return "masa_date;masa_name" & Environment.NewLine
        If kind = ImportParsers.GuruKind Then Return "from_date;rashi_no" & Environment.NewLine
        If kind = ImportParsers.VivahDateKind Then Return "muhurat_date;rashi_no;side" & Environment.NewLine
        If kind = ImportParsers.VivahLagnaKind Then Return "muhurat_date;slot_no;lagna_no;remark" & Environment.NewLine
        Return ImportParsers.SpecialTemplate()
    End Function

    Private Sub SaveErrors(sender As Object, e As EventArgs)
        Using dialog As New SaveFileDialog()
            dialog.Filter = "Text|*.txt"
            dialog.FileName = "import-errors.txt"
            If dialog.ShowDialog(FindForm()) <> DialogResult.OK Then Return
            File.WriteAllText(dialog.FileName, ImportParsers.ErrorLog(_preview), New UTF8Encoding(False))
        End Using
    End Sub

    Private Function KindCode() As String
        Select Case _kind.SelectedIndex
            Case 1 : Return ImportParsers.DoshaKind
            Case 2 : Return ImportParsers.ChandraKind
            Case 3 : Return ImportParsers.GuruKind
            Case 4 : Return ImportParsers.VivahDateKind
            Case 5 : Return ImportParsers.VivahLagnaKind
            Case 6 : Return ImportParsers.PanchangKind
            Case 7 : Return ImportParsers.DetailKind
            Case 8 : Return ImportParsers.SunriseKind
            Case Else : Return ImportParsers.SpecialKind
        End Select
    End Function

    Private Function DelimiterCode() As String
        Select Case _delimiter.SelectedIndex
            Case 1 : Return ";"
            Case 2 : Return ","
            Case 3 : Return "tab"
            Case Else : Return "auto"
        End Select
    End Function
End Class
