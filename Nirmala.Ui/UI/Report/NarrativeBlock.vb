Imports System
Imports System.Drawing
Imports System.Windows.Forms

''' <summary>Wrapped paragraph. The section title stays on the ReportSection, not in capitals here.</summary>
Public Class NarrativeBlock
    Inherits Label

    Public Sub New(text As String)
        AutoSize = True
        Font = Theme.Body
        ForeColor = Theme.BodyText
        BackColor = Theme.Window
        Margin = New Padding(0, 4, 0, 4)
        Text = If(text, "")
        AccessibleName = Text
    End Sub

    Protected Overrides Sub OnParentChanged(e As EventArgs)
        MyBase.OnParentChanged(e)
        Fit()
    End Sub

    Protected Overrides Sub OnResize(e As EventArgs)
        MyBase.OnResize(e)
        Fit()
    End Sub

    Private Sub Fit()
        Dim width = 40
        If Parent IsNot Nothing AndAlso Parent.ClientSize.Width > 40 Then width = Parent.ClientSize.Width
        MaximumSize = New Size(width, 0)
    End Sub
End Class
