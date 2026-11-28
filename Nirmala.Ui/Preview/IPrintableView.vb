''' <summary>Implemented by any entry or dashboard view that can open the common print preview.</summary>
Public Interface IPrintableView
    ''' <summary>ReportShelf key ready to print, or empty when no report is available yet.</summary>
    ReadOnly Property PrintableKind As String

    ''' <summary>
    ''' Stores on-demand report text into ReportShelf if needed, then returns the ReportShelf key to print.
    ''' Returns empty when no report can be printed.
    ''' </summary>
    Function PreparePrintKind() As String
End Interface
