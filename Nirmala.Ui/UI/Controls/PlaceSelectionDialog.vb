Imports System.Collections.Generic
Imports System.Drawing
Imports System.Windows.Forms

''' <summary>Place search. Add and Edit open the existing place screen. Delete uses the existing delete.</summary>
Public Class PlaceSelectionDialog
    Inherits ChromeForm

    Private ReadOnly _search As New ModernTextBox()
    Private ReadOnly _list As New ListBox()
    Private ReadOnly _lines As New List(Of String)()
    Private _load As Func(Of IReadOnlyList(Of String))

    ''' <summary>Raised when Add or Edit should open Atlas.</summary>
    Public Event PlaceRequested(line As String)

    ''' <summary>The line chosen with OK.</summary>
    Public Property Chosen As PlaceChoice

    ''' <summary>Creates the dialog over the current catalog.</summary>
    Public Sub New(lines As IReadOnlyList(Of String), current As String)
        Caption = "Niraml V2 — Select Place"
        MinimumSize = New Size(720, 520)
        Size = New Size(760, 560)
        StartPosition = FormStartPosition.CenterParent
        KeyPreview = True
        ReplaceLines(lines)
        Build()
        _search.Text = ""
        ShowMatches("")
        SelectLine(current)
        AddHandler KeyDown, Sub(sender As Object, e As KeyEventArgs)
                                 If e.KeyCode = Keys.Escape Then Close()
                             End Sub
    End Sub

    ''' <summary>Called when the dialog is shown again, so Atlas changes appear in the list.</summary>
    Public Property LoadLines As Func(Of IReadOnlyList(Of String))
        Get
            Return _load
        End Get
        Set(value As Func(Of IReadOnlyList(Of String)))
            _load = value
        End Set
    End Property

    Protected Overrides Sub OnActivated(e As EventArgs)
        MyBase.OnActivated(e)
        If _load Is Nothing Then Return
        Dim current = If(_list.SelectedItem Is Nothing, "", CStr(_list.SelectedItem))
        Try
            ReplaceLines(_load.Invoke())
        Catch
            Return
        End Try
        ShowMatches(_search.Text)
        SelectLine(current)
    End Sub

    Private Sub ReplaceLines(lines As IReadOnlyList(Of String))
        _lines.Clear()
        If lines Is Nothing Then Return
        Dim line As String
        For Each line In lines
            If line <> "" Then _lines.Add(line)
        Next
    End Sub

    Private Sub Build()
        Dim root As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 1, .RowCount = 3, .Padding = New Padding(16, 20, 16, 12), .BackColor = Theme.Window}
        root.RowStyles.Add(New RowStyle(SizeType.Absolute, 64))
        root.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
        root.RowStyles.Add(New RowStyle(SizeType.Absolute, 48))
        _search.Dock = DockStyle.Fill
        _search.Placeholder = "Search place"
        AddHandler _search.ValueChanged, Sub() ShowMatches(_search.Text)
        Dim searchHost As New Panel With {.Dock = DockStyle.Fill, .Height = 48}
        Dim caption As New Label With {.Text = "Place", .Dock = DockStyle.Top, .Height = 22, .Font = Theme.LabelFont, .ForeColor = Theme.BodyText}
        _search.Dock = DockStyle.Top
        _search.Height = Theme.InputHeight
        searchHost.Controls.Add(_search)
        searchHost.Controls.Add(caption)
        _list.Dock = DockStyle.Fill
        _list.IntegralHeight = False
        _list.Font = Theme.Body
        _list.BorderStyle = BorderStyle.FixedSingle
        AddHandler _list.DoubleClick, Sub() AcceptChoice()
        Dim buttons As New FlowLayoutPanel With {.Dock = DockStyle.Fill, .FlowDirection = FlowDirection.LeftToRight, .WrapContents = False}
        buttons.Controls.Add(Command("Add", AddressOf AddPlace))
        buttons.Controls.Add(Command("Edit", AddressOf EditPlace))
        buttons.Controls.Add(Command("Delete", AddressOf DeletePlace))
        Dim ok As New ModernButton With {.Text = "OK", .Role = ButtonRole.Primary, .Width = 96, .Margin = New Padding(24, 4, 0, 0)}
        Dim cancel As New ModernButton With {.Text = "Cancel", .Role = ButtonRole.Secondary, .Width = 96, .Margin = New Padding(8, 4, 0, 0)}
        AddHandler ok.Click, Sub() AcceptChoice()
        AddHandler cancel.Click, Sub() Close()
        buttons.Controls.Add(ok)
        buttons.Controls.Add(cancel)
        AcceptButton = ok
        CancelButton = cancel
        root.Controls.Add(searchHost, 0, 0)
        root.Controls.Add(_list, 0, 1)
        root.Controls.Add(buttons, 0, 2)
        ContentHost.Controls.Add(root)
    End Sub

    Private Shared Function Command(caption As String, handler As EventHandler) As ModernButton
        Dim button As New ModernButton With {.Text = caption, .Role = ButtonRole.Secondary, .Width = 96, .Margin = New Padding(0, 4, 8, 0)}
        AddHandler button.Click, handler
        Return button
    End Function

    Private Sub ShowMatches(query As String)
        Dim text = If(query, "").Trim()
        _list.BeginUpdate()
        _list.Items.Clear()
        Dim line As String
        For Each line In _lines
            If text = "" OrElse line.IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0 Then _list.Items.Add(line)
        Next
        _list.EndUpdate()
    End Sub

    Private Sub SelectLine(line As String)
        If line = "" Then Return
        Dim item As Object
        For Each item In _list.Items
            If String.Equals(CStr(item), line, StringComparison.OrdinalIgnoreCase) OrElse CStr(item).StartsWith(line & ",", StringComparison.OrdinalIgnoreCase) Then
                _list.SelectedItem = item
                Return
            End If
        Next
    End Sub

    Private Sub AcceptChoice()
        If _list.SelectedItem Is Nothing Then Return
        Chosen = PlaceChoice.FromLine(CStr(_list.SelectedItem))
        DialogResult = DialogResult.OK
        Close()
    End Sub

    Private Sub AddPlace(sender As Object, e As EventArgs)
        RaiseEvent PlaceRequested("")
    End Sub

    Private Sub EditPlace(sender As Object, e As EventArgs)
        RaiseEvent PlaceRequested(SelectedLine())
    End Sub

    Private Sub DeletePlace(sender As Object, e As EventArgs)
        Dim line = SelectedLine()
        Dim name = PlaceChoice.FromLine(line).Key
        If name = "" Then Return
        If MessageBox.Show(Me, "Are you sure to delete this record", "Place", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) <> DialogResult.Yes Then Return
        Try
            PlaceCatalog.DeletePlace(name)
        Catch ex As Exception
            MessageBox.Show(Me, ex.Message, "Place", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End Try
        _lines.RemoveAll(Function(item) item.StartsWith(name & ",", StringComparison.OrdinalIgnoreCase))
        ShowMatches(_search.Text)
    End Sub

    Private Function SelectedLine() As String
        If _list.SelectedItem Is Nothing Then Return ""
        Return CStr(_list.SelectedItem)
    End Function
End Class
