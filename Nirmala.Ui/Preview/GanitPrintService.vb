Imports System.Collections.Generic
Imports System.Drawing
Imports System.Drawing.Printing
Imports System.Windows.Forms

''' <summary>Result of a print or PDF export.</summary>
Public NotInheritable Class PrintOutcome
    ''' <summary>True when the user closed the dialog without printing.</summary>
    Public Property Cancelled As Boolean
    ''' <summary>Printer or file error. Empty when the job finished.</summary>
    Public Property ErrorText As String = ""
End Class

''' <summary>Prints the sheets that are already on screen.</summary>
Public Interface IPrintService
    ''' <summary>Opens the system print dialog, then prints.</summary>
    Function Print(owner As IWin32Window, pages As IReadOnlyList(Of String), settings As PrintSettings, pageNumbers As IReadOnlyList(Of Integer)) As PrintOutcome
End Interface

''' <summary>Sends the same pages to Microsoft Print to PDF.</summary>
Public Interface IPdfExportService
    ''' <summary>Writes a PDF through Microsoft Print to PDF.</summary>
    Function Export(filePath As String, pages As IReadOnlyList(Of String), settings As PrintSettings, pageNumbers As IReadOnlyList(Of Integer)) As PrintOutcome
End Interface

''' <summary>PrintDocument wrapper. The page drawing is <see cref="ReportPageRenderer"/>.</summary>
Public NotInheritable Class GanitPrintService
    Implements IPrintService
    Implements IPdfExportService

    Private Const PdfPrinter As String = "Microsoft Print to PDF"

    ''' <summary>Shows the print dialog and prints the selected sheets.</summary>
    Public Function Print(owner As IWin32Window, pages As IReadOnlyList(Of String), settings As PrintSettings, pageNumbers As IReadOnlyList(Of Integer)) As PrintOutcome Implements IPrintService.Print
        Using dialog As New PrintDialog()
            dialog.AllowSomePages = False
            dialog.UseEXDialog = True
            If dialog.ShowDialog(owner) <> DialogResult.OK Then Return New PrintOutcome With {.Cancelled = True}
            Return Run(dialog.PrinterSettings, "", pages, settings, pageNumbers)
        End Using
    End Function

    ''' <summary>Prints to Microsoft Print to PDF. No extra PDF library is used.</summary>
    Public Function Export(filePath As String, pages As IReadOnlyList(Of String), settings As PrintSettings, pageNumbers As IReadOnlyList(Of Integer)) As PrintOutcome Implements IPdfExportService.Export
        Dim printer As New PrinterSettings With {.PrinterName = PdfPrinter}
        If Not printer.IsValid Then Return New PrintOutcome With {.ErrorText = "Microsoft Print to PDF is not installed."}
        printer.PrintToFile = True
        printer.PrintFileName = filePath
        Return Run(printer, filePath, pages, settings, pageNumbers)
    End Function

    Private Shared Function Run(printer As PrinterSettings, fileName As String, pages As IReadOnlyList(Of String), settings As PrintSettings, pageNumbers As IReadOnlyList(Of Integer)) As PrintOutcome
        If pageNumbers Is Nothing OrElse pageNumbers.Count = 0 Then Return New PrintOutcome With {.ErrorText = "There is no page to print."}
        Dim selected = PrintablePages(pages, pageNumbers)
        If selected.Count = 0 Then Return New PrintOutcome With {.ErrorText = "There is no page to print."}
        Dim cursor = 0
        Using doc As New PrintDocument()
            doc.PrinterSettings = printer
            If fileName <> "" Then
                doc.PrinterSettings.PrintToFile = True
                doc.PrinterSettings.PrintFileName = fileName
            End If
            doc.DefaultPageSettings.Landscape = settings.Landscape
            ' Soft margins stay zero; ReportPageRenderer places text from the physical page edge.
            ' HardMarginX/Y are subtracted so 21.6 pt left means 21.6 pt from the paper edge.
            doc.DefaultPageSettings.Margins = New Margins(0, 0, 0, 0)
            ApplyPaper(doc, settings)
            Dim renderer As New ReportPageRenderer()
            AddHandler doc.PrintPage,
                Sub(sender As Object, e As PrintPageEventArgs)
                    Dim number = selected(cursor)
                    Dim text = ""
                    If number >= 1 AndAlso number <= pages.Count Then text = pages(number - 1)
                    e.Graphics.PageUnit = GraphicsUnit.Pixel
                    Dim dpiX = e.Graphics.DpiX
                    Dim dpiY = e.Graphics.DpiY
                    If dpiX < 1 Then dpiX = 96
                    If dpiY < 1 Then dpiY = dpiX
                    ' PageBounds is hundredths of an inch for the full sheet.
                    Dim page = e.PageBounds
                    Dim paperW = page.Width / 100.0F * dpiX
                    Dim paperH = page.Height / 100.0F * dpiY
                    ' Graphics (0,0) is the hard-margin origin; shift so paper.Left is the physical edge.
                    Dim hardX = e.PageSettings.HardMarginX / 100.0F * dpiX
                    Dim hardY = e.PageSettings.HardMarginY / 100.0F * dpiY
                    Dim paper As New RectangleF(-hardX, -hardY, paperW, paperH)
                    Dim size = ReportPageRenderer.PaperPoint(text, settings.ReportKind)
                    renderer.Draw(e.Graphics, text, settings, paper, size, Nothing)
                    cursor += 1
                    e.HasMorePages = cursor < selected.Count
                End Sub
            Try
                doc.Print()
            Catch ex As Exception
                Return New PrintOutcome With {.ErrorText = ex.Message}
            End Try
        End Using
        Return New PrintOutcome()
    End Function

    ''' <summary>Drops page numbers whose sheet is whitespace-only so Print/PDF never emit a blank A4.</summary>
    Private Shared Function PrintablePages(pages As IReadOnlyList(Of String), pageNumbers As IReadOnlyList(Of Integer)) As IReadOnlyList(Of Integer)
        Dim selected As New List(Of Integer)()
        Dim number As Integer
        For Each number In pageNumbers
            Dim text = ""
            If pages IsNot Nothing AndAlso number >= 1 AndAlso number <= pages.Count Then text = pages(number - 1)
            If LegacyPages.HasContent(text) Then selected.Add(number)
        Next
        Return selected
    End Function

    ''' <summary>Forces A4 (or the configured size) and portrait/landscape from settings.</summary>
    Private Shared Sub ApplyPaper(doc As PrintDocument, settings As PrintSettings)
        Dim width = CInt(Math.Round(settings.OrientedWidthMm / 25.4R * 100.0R))
        Dim height = CInt(Math.Round(settings.OrientedHeightMm / 25.4R * 100.0R))
        Dim size As PaperSize
        For Each size In doc.PrinterSettings.PaperSizes
            If Math.Abs(size.Width - width) < 15 AndAlso Math.Abs(size.Height - height) < 15 Then
                doc.DefaultPageSettings.PaperSize = size
                Return
            End If
        Next
        doc.DefaultPageSettings.PaperSize = New PaperSize(settings.Paper, width, height)
    End Sub
End Class
