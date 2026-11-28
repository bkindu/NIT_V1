Imports System
Imports System.Drawing
Imports System.Windows.Forms

''' <summary>A neutral note or a warning. One control for empty data and errors.</summary>
Public Class NoteBox
    Inherits Panel

    Private ReadOnly _warning As Boolean

    Public Sub New(text As String, warning As Boolean)
        _warning = warning
        Dim note As New Label With {
            .Text = If(text, ""),
            .AutoSize = True,
            .Font = Theme.Body,
            .ForeColor = If(warning, Theme.WarningText, Theme.TextMuted),
            .BackColor = If(warning, Theme.WarningFill, Theme.Window),
            .Dock = DockStyle.Top,
            .AccessibleName = If(text, "")
        }
        BackColor = If(warning, Theme.WarningFill, Theme.Window)
        Padding = New Padding(If(warning, 16, 0), 8, 8, 8)
        Height = Math.Max(36, note.PreferredSize.Height + Padding.Vertical)
        Dock = DockStyle.Top
        Controls.Add(note)
    End Sub

    Public Overrides Function GetPreferredSize(proposedSize As Size) As Size
        Dim width = proposedSize.Width
        If width <= 0 Then width = Width
        Return New Size(Math.Max(width, 200), Height)
    End Function

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        MyBase.OnPaint(e)
        If Not _warning Then Return
        Using brush As New SolidBrush(Theme.WarningText)
            e.Graphics.FillRectangle(brush, 0, 0, 4, Height)
        End Using
    End Sub
End Class
