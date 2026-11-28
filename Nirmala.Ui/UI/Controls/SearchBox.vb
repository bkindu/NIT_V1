Imports System.Windows.Forms

''' <summary>Rounded search field with a magnifier. Placeholder defaults to "Search Record...".</summary>
Public Class SearchBox
    Inherits ModernTextBox

    ''' <summary>Creates the header search box.</summary>
    Public Sub New()
        LeadingGlyph = Glyph.Search
        Placeholder = "Search Record..."
        ShowClear = True
    End Sub
End Class
