Imports System.Drawing
Imports System.Windows.Forms

''' <summary>Maroon header and cream alternate rows for a read-only grid.</summary>
Public NotInheritable Class DataGridStyler
    Private Sub New()
    End Sub

    ''' <summary>Applies the dashboard grid colours. Column contents stay as they were.</summary>
    Public Shared Sub Apply(grid As DataGridView)
        grid.EnableHeadersVisualStyles = False
        grid.BackgroundColor = Theme.Card
        grid.GridColor = Theme.CardBorder
        grid.BorderStyle = BorderStyle.None
        grid.ColumnHeadersDefaultCellStyle.BackColor = Theme.Primary
        grid.ColumnHeadersDefaultCellStyle.ForeColor = Theme.White
        grid.ColumnHeadersDefaultCellStyle.Font = Theme.Small
        grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Theme.Primary
        grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = Theme.White
        grid.DefaultCellStyle.BackColor = Theme.Card
        grid.DefaultCellStyle.ForeColor = Theme.BodyText
        grid.DefaultCellStyle.Font = Theme.Small
        grid.DefaultCellStyle.SelectionBackColor = Theme.ActiveFill
        grid.DefaultCellStyle.SelectionForeColor = Theme.TextPrimary
        grid.AlternatingRowsDefaultCellStyle.BackColor = Theme.Cream
        grid.AlternatingRowsDefaultCellStyle.ForeColor = Theme.BodyText
    End Sub
End Class
