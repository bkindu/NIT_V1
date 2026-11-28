Imports System.Drawing
Imports System.Windows.Forms

''' <summary>One muted company line at the end of the sheet.</summary>
Public Class ReportFooter
    Inherits Label

    Public Sub New()
        AutoSize = True
        Dock = DockStyle.Top
        Font = Theme.ReportLabel
        ForeColor = Theme.TextMuted
        TextAlign = ContentAlignment.MiddleLeft
        Margin = New Padding(0, 12, 0, 0)
        Text = ReportText.CompanyLine
        AccessibleName = Text
    End Sub
End Class
