Imports System.Drawing
Imports System.IO
Imports System.Reflection

''' <summary>The Nirmala Astrology seal used by the window icon, title bar, and sidebar.</summary>
Public NotInheritable Class BrandMark
    Private Shared _logo As Bitmap
    Private Shared _icon As Icon
    Private Shared _iconBytes As MemoryStream

    Private Sub New()
    End Sub

    ''' <summary>Full-colour seal. Nothing when the resource is missing.</summary>
    Public Shared ReadOnly Property Logo As Image
        Get
            If _logo Is Nothing Then _logo = LoadLogo()
            Return _logo
        End Get
    End Property

    ''' <summary>Window icon built from the same seal.</summary>
    Public Shared ReadOnly Property AppIcon As Icon
        Get
            If _icon Is Nothing Then _icon = LoadIcon()
            Return _icon
        End Get
    End Property

    Private Shared Function LoadLogo() As Bitmap
        Dim bytes = Read("Nirmala.Ui.NirmalaLogo.png")
        If bytes Is Nothing Then Return Nothing
        Using stream As New MemoryStream(bytes)
            Using source = Image.FromStream(stream)
                Return New Bitmap(source)
            End Using
        End Using
    End Function

    Private Shared Function LoadIcon() As Icon
        Dim bytes = Read("Nirmala.Ui.Nirmala.ico")
        If bytes Is Nothing Then Return Nothing
        _iconBytes = New MemoryStream(bytes)
        Return New Icon(_iconBytes)
    End Function

    Private Shared Function Read(name As String) As Byte()
        Dim stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(name)
        If stream Is Nothing Then Return Nothing
        Using stream
            Using copy As New MemoryStream()
                stream.CopyTo(copy)
                Return copy.ToArray()
            End Using
        End Using
    End Function
End Class
