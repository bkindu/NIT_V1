Imports System.Diagnostics
Imports System.Drawing
Imports System.IO

''' <summary>Loads nit.png and nit.ico from the program folder. A missing file uses the existing seal.</summary>
Public NotInheritable Class BrandAssets
    Private Shared _logo As Image
    Private Shared _icon As Icon

    Private Sub New()
    End Sub

    ''' <summary>Path of the title-bar logo beside the program.</summary>
    Public Shared ReadOnly Property LogoPath As String
        Get
            Return Path.Combine(AppContext.BaseDirectory, "Assets", "Branding", "nit.png")
        End Get
    End Property

    ''' <summary>Path of the window icon beside the program.</summary>
    Public Shared ReadOnly Property IconPath As String
        Get
            Return Path.Combine(AppContext.BaseDirectory, "Assets", "Branding", "nit.ico")
        End Get
    End Property

    ''' <summary>Title-bar image. The existing seal is used when nit.png is absent.</summary>
    Public Shared Function Logo() As Image
        If _logo IsNot Nothing Then Return _logo
        If File.Exists(LogoPath) Then
            Try
                Using stream = File.OpenRead(LogoPath)
                    Using source = Image.FromStream(stream)
                        _logo = New Bitmap(source)
                        Return _logo
                    End Using
                End Using
            Catch ex As Exception
                Debug.WriteLine("nit.png could not be loaded: " & ex.Message)
            End Try
        Else
            Debug.WriteLine("nit.png was not found at " & LogoPath)
        End If
        Return BrandMark.Logo
    End Function

    ''' <summary>Window icon. The existing seal icon is used when nit.ico is absent.</summary>
    Public Shared Function AppIcon() As Icon
        If _icon IsNot Nothing Then Return _icon
        If File.Exists(IconPath) Then
            Try
                _icon = New Icon(IconPath)
                Return _icon
            Catch ex As Exception
                Debug.WriteLine("nit.ico could not be loaded: " & ex.Message)
            End Try
        Else
            Debug.WriteLine("nit.ico was not found at " & IconPath)
        End If
        Return BrandMark.AppIcon
    End Function
End Class
