Imports System.Collections.Generic
Imports System.Drawing
Imports System.Windows.Forms

''' <summary>Read-only place text and a button that opens the shared place dialog.</summary>
Public Class PlaceField
    Inherits TableLayoutPanel

    Private ReadOnly _box As New ModernTextBox()
    Private ReadOnly _pick As New ModernButton()

    ''' <summary>Raised when the selected line changes.</summary>
    Public Event ValueChanged As EventHandler

    ''' <summary>Raised when Add or Edit Place should open Atlas.</summary>
    Public Event PlaceRequested(line As String)

    ''' <summary>Catalog lines the dialog searches.</summary>
    Public Property Lines As IReadOnlyList(Of String)

    ''' <summary>Reloads the catalog while the dialog is open.</summary>
    Public Property LoadLines As Func(Of IReadOnlyList(Of String))

    Public Sub New()
        ColumnCount = 2
        RowCount = 1
        Height = Theme.InputHeight
        MinimumSize = New Size(180, Theme.InputHeight)
        MaximumSize = New Size(0, Theme.InputHeight)
        Dock = DockStyle.Top
        Margin = New Padding(0, 0, 4, 0)
        Padding = New Padding(0)
        ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 40))
        RowStyles.Add(New RowStyle(SizeType.Absolute, Theme.InputHeight))
        _box.Dock = DockStyle.Fill
        _box.Margin = New Padding(0)
        _box.ReadOnly = True
        _box.AccessibleName = "Place"
        _pick.Text = ""
        _pick.Glyph = Glyph.Search
        _pick.Role = ButtonRole.Secondary
        _pick.Dock = DockStyle.Fill
        _pick.Margin = New Padding(4, 0, 0, 0)
        _pick.MinimumSize = New Size(36, Theme.InputHeight)
        _pick.AccessibleName = "Select Place"
        Controls.Add(_box, 0, 0)
        Controls.Add(_pick, 1, 0)
        AddHandler _pick.Click, Sub() OpenDialog()
        AddHandler _box.Editor.KeyDown, Sub(sender As Object, e As KeyEventArgs)
                                             If e.KeyCode = Keys.Enter OrElse e.KeyCode = Keys.F4 Then
                                                 e.Handled = True
                                                 OpenDialog()
                                             End If
                                         End Sub
    End Sub

    ''' <summary>Selected place line.</summary>
    Public Overrides Property Text As String
        Get
            Return _box.Text
        End Get
        Set(value As String)
            _box.Text = If(value, "")
        End Set
    End Property

    ''' <summary>Validation message under the field.</summary>
    Public Property ErrorText As String
        Get
            Return _box.ErrorText
        End Get
        Set(value As String)
            _box.ErrorText = value
        End Set
    End Property

    Private Sub OpenDialog()
        Using dialog As New PlaceSelectionDialog(Lines, Text)
            dialog.LoadLines = LoadLines
            AddHandler dialog.PlaceRequested, Sub(line As String) RaiseEvent PlaceRequested(line)
            If dialog.ShowDialog(FindForm()) <> DialogResult.OK OrElse dialog.Chosen Is Nothing Then Return
            Text = dialog.Chosen.Text
            RaiseEvent ValueChanged(Me, EventArgs.Empty)
        End Using
    End Sub
End Class
