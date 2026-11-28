Imports System.Drawing
Imports System.Runtime.InteropServices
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

    Protected Overrides Sub OnHandleCreated(e As EventArgs)
        MyBase.OnHandleCreated(e)
        Dim caption = ColorTranslator.ToWin32(Theme.Primary)
        Dim ink = ColorTranslator.ToWin32(Color.White)
        DwmSetWindowAttribute(Me.Handle, 35, caption, 4)
        DwmSetWindowAttribute(Me.Handle, 36, ink, 4)
        DwmSetWindowAttribute(Me.Handle, 34, caption, 4)
    End Sub

    <DllImport("dwmapi.dll")>
    Private Shared Function DwmSetWindowAttribute(hwnd As IntPtr, attr As Integer, ByRef attrValue As Integer, attrSize As Integer) As Integer
    End Function

    Protected Overrides Sub OnLoad(e As EventArgs)
        MyBase.OnLoad(e)
        If ApplyLegacyTheme Then ThemeApplier.Apply(Me)
    End Sub

    ''' <summary>Set while a module is being moved into the content panel.</summary>
    Friend Shared Routing As Boolean

    Protected Overrides Sub SetVisibleCore(value As Boolean)
        If Not value OrElse Routing OrElse TypeOf Me Is mdi_Nirmala Then
            MyBase.SetVisibleCore(value)
            Return
        End If
        Dim main = Application.OpenForms.OfType(Of mdi_Nirmala)().FirstOrDefault()
        If main Is Nothing Then
            MyBase.SetVisibleCore(value)
            Return
        End If
        If TypeOf Me Is Atlas Then
            If IsMdiChild Then MdiParent = Nothing
            If Owner Is Nothing Then Owner = main
            MyBase.SetVisibleCore(value)
            Return
        End If
        Routing = True
        Try
            main.ShowPage(Me)
        Finally
            Routing = False
        End Try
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
            ElseIf TypeOf c Is ListBox Then
                Dim list As ListBox = DirectCast(c, ListBox)
                list.BackColor = Theme.Surface
                list.ForeColor = Theme.Text
                list.BorderStyle = BorderStyle.FixedSingle
                list.Font = Theme.Body
            ElseIf TypeOf c Is GroupBox Then
                c.ForeColor = Theme.Text
                c.Font = Theme.Semibold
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
        g.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(252, 247, 241)
    End Sub
End Class
