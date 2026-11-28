\xEF\xBB\xBFImports System.Drawing
Imports System.Windows.Forms

''' <summary>Base class for EVERY form: same background, font, DPI behaviour and legacy-control styling.</summary>
Public Class ThemedForm
    Inherits Form

    Public Property ApplyLegacyTheme As Boolean = True

    Public Sub New()
        Me.AutoScaleMode = AutoScaleMode.Dpi
        Me.Font = Theme.Body
        Me.BackColor = Theme.Bg
        Me.ForeColor = Theme.Text
        Me.DoubleBuffered = True
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.MinimumSize = New Size(1000, 680)
    End Sub

    Protected Overrides Sub OnLoad(e As EventArgs)
        MyBase.OnLoad(e)
        If ApplyLegacyTheme Then ThemeApplier.Apply(Me)
    End Sub
End Class

''' <summary>Restyles old, untouched WinForms controls so un-migrated forms still match the theme.</summary>
Public NotInheritable Class ThemeApplier
    Private Sub New()
    End Sub

    Public Shared Sub Apply(root As Control)
        For Each c As Control In root.Controls
            If TypeOf c Is PaintedControl Then Continue For   ' already themed

            If TypeOf c Is Button Then
                Dim b As Button = DirectCast(c, Button)
                If b.FlatStyle = FlatStyle.Standard Then
                    b.FlatStyle = FlatStyle.Flat
                    b.FlatAppearance.BorderSize = 0
                    b.BackColor = Theme.Primary
                    b.ForeColor = Color.White
                    b.Font = Theme.Semibold
                    b.Cursor = Cursors.Hand
                End If
            ElseIf TypeOf c Is TextBox Then
                Dim t As TextBox = DirectCast(c, TextBox)
                If t.BorderStyle = BorderStyle.Fixed3D Then
                    t.BorderStyle = BorderStyle.FixedSingle
                    t.BackColor = Theme.Surface
                    t.Font = Theme.Body
                End If
            ElseIf TypeOf c Is ComboBox Then
                Dim cb As ComboBox = DirectCast(c, ComboBox)
                If cb.FlatStyle = FlatStyle.Standard Then
                    cb.FlatStyle = FlatStyle.Flat
                    cb.BackColor = Theme.Surface
                    cb.Font = Theme.Body
                End If
            ElseIf TypeOf c Is Label Then
                If c.ForeColor.ToArgb() = SystemColors.ControlText.ToArgb() Then c.ForeColor = Theme.Text
            ElseIf TypeOf c Is DataGridView Then
                StyleGrid(DirectCast(c, DataGridView))
            End If

            If c.HasChildren Then Apply(c)
        Next
    End Sub

    Public Shared Sub StyleGrid(g As DataGridView)
        g.EnableHeadersVisualStyles = False
        g.BorderStyle = BorderStyle.None
        g.BackgroundColor = Theme.Surface
        g.GridColor = Theme.Line
        g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal
        g.RowHeadersVisible = False
        g.RowTemplate.Height = 36
        g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None
        g.ColumnHeadersDefaultCellStyle.BackColor = Theme.Bg
        g.ColumnHeadersDefaultCellStyle.ForeColor = Theme.Muted
        g.ColumnHeadersDefaultCellStyle.Font = Theme.Semibold
        g.ColumnHeadersHeight = 38
        g.DefaultCellStyle.SelectionBackColor = Theme.PrimarySoft
        g.DefaultCellStyle.SelectionForeColor = Theme.Text
        g.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 249, 255)
    End Sub
End Class
