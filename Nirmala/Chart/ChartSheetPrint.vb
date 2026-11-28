Imports System.Drawing.Printing

''' <summary>Prints the birth header, the kundali, and the graha table on one page.</summary>
Public NotInheritable Class ChartSheetPrint
    Private Sub New()
    End Sub

    Private Const LeftInch As Single = 0.6F
    Private Const TopInch As Single = 0.55F
    Private Const ChartShare As Single = 0.42F

    Public Shared Sub PrintSheet(owner As IWin32Window, doc As ChartDocument, style As KundaliStyle, showDegrees As Boolean)
        If doc Is Nothing Then Return
        Dim printed As New PrintDocument()
        printed.DocumentName = "Janam Lagna Kundli"
        AddHandler printed.PrintPage, Sub(sender, e) DrawPage(e, doc, style, showDegrees)
        Using dialog As New PrintDialog()
            dialog.Document = printed
            dialog.UseEXDialog = True
            If dialog.ShowDialog(owner) <> DialogResult.OK Then Return
            printed.Print()
        End Using
    End Sub

    Private Shared Sub DrawPage(e As PrintPageEventArgs, doc As ChartDocument, style As KundaliStyle, showDegrees As Boolean)
        Dim g = e.Graphics
        Theme.Quality(g)
        Dim bounds = e.MarginBounds
        If bounds.Width < 100 Then
            bounds = New Rectangle(
                CInt(e.PageBounds.Left + LeftInch * 100),
                CInt(e.PageBounds.Top + TopInch * 100),
                e.PageBounds.Width - 160,
                e.PageBounds.Height - 140)
        End If
        Dim header = "HOROSCOPE"
        If doc.Info IsNot Nothing AndAlso doc.Info.Name <> "" Then header &= "  —  " & doc.Info.HeaderLine()
        TextRenderer.DrawText(g, header, Theme.Section, New Rectangle(bounds.X, bounds.Y, bounds.Width, 48), Theme.Text,
            TextFormatFlags.Left Or TextFormatFlags.WordBreak)

        Dim top = bounds.Y + 56
        Dim chartSide = Math.Min(CInt(bounds.Width * ChartShare), bounds.Height - 80)
        Using chart As New KundaliChartControl()
            chart.ChartStyle = style
            chart.ShowDegrees = showDegrees
            chart.SetData(doc.Houses)
            chart.PaintInto(g, New Rectangle(bounds.X, top, chartSide, chartSide))
        End Using

        Dim tableX = bounds.X + chartSide + 16
        Dim tableW = bounds.Right - tableX
        Dim rowH = 22
        Dim y = top
        DrawRow(g, tableX, y, tableW, rowH, Theme.Primary, Color.White, True,
            "Graha", "Sign", "Degree", "Nak / Pad", "Motion", "Dignity")
        y += rowH
        Dim zebra = False
        Dim planet As PlanetPosition
        For Each planet In doc.Planets
            Dim back = If(zebra, Color.FromArgb(252, 247, 241), Color.White)
            If planet.IsSet Then
                back = Theme.PrimarySoft
            ElseIf planet.IsRetrograde Then
                back = Color.FromArgb(255, 244, 214)
            End If
            DrawRow(g, tableX, y, tableW, rowH, back, Theme.Text, False,
                planet.Name, planet.SignNo.ToString() & " " & planet.SignName, planet.LongitudeText,
                planet.NakshatraPada, planet.Motion, planet.Dignity)
            y += rowH
            zebra = Not zebra
            If y > bounds.Bottom - rowH Then Exit For
        Next
        e.HasMorePages = False
    End Sub

    Private Shared Sub DrawRow(g As Graphics, x As Integer, y As Integer, width As Integer, height As Integer,
                               back As Color, fore As Color, header As Boolean,
                               c1 As String, c2 As String, c3 As String, c4 As String, c5 As String, c6 As String)
        Using brush As New SolidBrush(back)
            g.FillRectangle(brush, x, y, width, height)
        End Using
        Dim font = If(header, Theme.Small, Theme.Small)
        Dim cuts() As Single = {0.16F, 0.22F, 0.18F, 0.2F, 0.12F, 0.12F}
        Dim labels() As String = {c1, c2, c3, c4, c5, c6}
        Dim left = x
        Dim i As Integer
        For i = 0 To labels.Length - 1
            Dim w = CInt(width * cuts(i))
            TextRenderer.DrawText(g, labels(i), font, New Rectangle(left + 4, y, w - 6, height), fore,
                TextFormatFlags.Left Or TextFormatFlags.VerticalCenter Or TextFormatFlags.EndEllipsis)
            left += w
        Next
    End Sub
End Class
