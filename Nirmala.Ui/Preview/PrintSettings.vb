Imports System.Collections.Generic
Imports System.Drawing
Imports System.Drawing.Printing
Imports System.Globalization
Imports System.IO

''' <summary>Paper, colour, and margins for one preview. The report text is not stored here.</summary>
Public NotInheritable Class PrintSettings
    ' -------------------------------------------------------------------------
    ' Reference layout (points). A4 = 210 x 297 mm = 595.28 x 841.89 pt.
    ' Measured from the known-good PDF; Letter → A4 keeps the same margins/pitch.
    ' -------------------------------------------------------------------------
    Public Const ReportFontName As String = "Courier New"
    Public Const A4WidthPt As Single = 595.28F
    Public Const A4HeightPt As Single = 841.89F
    ''' <summary>0.3 in — left edge of text from the physical page.</summary>
    Public Const MarginLeftPt As Single = 21.6F
    ''' <summary>~0.58 in — top of first line from the physical page.</summary>
    Public Const MarginTopPt As Single = 42.0F
    ''' <summary>Minimum right clearance so nothing is clipped.</summary>
    Public Const MarginRightPt As Single = 20.0F
    ''' <summary>Bottom clearance (mirrors top so pitch decides lines/page).</summary>
    Public Const MarginBottomPt As Single = 42.0F
    ''' <summary>Courier size for a normal A4 sheet.</summary>
    Public Const PaperPoint As Single = 9.0F
    ''' <summary>Fixed line pitch at 9 pt (not Font.GetHeight).</summary>
    Public Const BodyPitchPt As Single = 10.2F
    ''' <summary>Two-chart / ASCII kundli sheets.</summary>
    Public Const NarrowPoint As Single = 6.5F
    ''' <summary>Fixed line pitch at 6.5 pt for chart sheets.</summary>
    Public Const ChartPitchPt As Single = 7.2F
    ''' <summary>Courier advance width ≈ 0.6 × point size.</summary>
    Public Const CourierEmWidth As Single = 0.6F
    ''' <summary>Spaces used when expanding a Tab character.</summary>
    Public Const TabWidthChars As Integer = 8
    ''' <summary>Never wrap; shrink Courier until the longest line fits.</summary>
    Public Const FitStrategy As String = "NoWrapShrink"

    ''' <summary>A4, portrait, Courier New bold, black. Margins from the reference pt constants.</summary>
    Public Sub New()
        Paper = "A4 (210 x 297 mm)"
        WidthMm = 210
        HeightMm = 297
        ColorName = "Black"
        MarginLeft = PtToMm(MarginLeftPt)
        MarginRight = PtToMm(MarginRightPt)
        MarginTop = PtToMm(MarginTopPt)
        MarginBottom = PtToMm(MarginBottomPt)
    End Sub

    Public Property Paper As String
    Public Property WidthMm As Integer
    Public Property HeightMm As Integer
    Public Property Landscape As Boolean
    Public Property Bold As Boolean = True
    Public Property ColorName As String
    ''' <summary>UI/storage margins in whole millimetres (derived from the pt constants by default).</summary>
    Public Property MarginLeft As Integer
    Public Property MarginRight As Integer
    Public Property MarginTop As Integer
    Public Property MarginBottom As Integer
    ''' <summary>Report name, such as DETAILED. Narrow sheets use <see cref="NarrowPoint"/>.</summary>
    Public Property ReportKind As String = ""
    ''' <summary>Face for this preview. Empty keeps Courier New.</summary>
    Public Property FaceName As String = ""

    ''' <summary>Ink colour named by the colour radios.</summary>
    Public ReadOnly Property Ink As Color
        Get
            Select Case ColorName
                Case "Red"
                    Return Color.Red
                Case "Blue"
                    Return Color.Blue
                Case "Magenta"
                    Return Color.Magenta
                Case Else
                    Return Color.Black
            End Select
        End Get
    End Property

    Public ReadOnly Property OrientedWidthMm As Integer
        Get
            Return If(Landscape, HeightMm, WidthMm)
        End Get
    End Property

    Public ReadOnly Property OrientedHeightMm As Integer
        Get
            Return If(Landscape, WidthMm, HeightMm)
        End Get
    End Property

    ''' <summary>Resets margins and A4 portrait to the reference pt layout.</summary>
    Public Sub ApplyReferenceLayout()
        Paper = "A4 (210 x 297 mm)"
        WidthMm = 210
        HeightMm = 297
        Landscape = False
        MarginLeft = PtToMm(MarginLeftPt)
        MarginRight = PtToMm(MarginRightPt)
        MarginTop = PtToMm(MarginTopPt)
        MarginBottom = PtToMm(MarginBottomPt)
    End Sub

    ''' <summary>Effective left margin in points (from the mm UI value).</summary>
    Public Function LeftPt() As Single
        Return MmToPt(MarginLeft)
    End Function

    Public Function RightPt() As Single
        Return MmToPt(MarginRight)
    End Function

    Public Function TopPt() As Single
        Return MmToPt(MarginTop)
    End Function

    Public Function BottomPt() As Single
        Return MmToPt(MarginBottom)
    End Function

    ''' <summary>Printable width in points after left/right margins.</summary>
    Public Function ContentWidthPt() As Single
        Dim pageW = OrientedWidthMm / 25.4F * 72.0F
        Return Math.Max(20.0F, pageW - LeftPt() - RightPt())
    End Function

    ''' <summary>Printable height in points after top/bottom margins.</summary>
    Public Function ContentHeightPt() As Single
        Dim pageH = OrientedHeightMm / 25.4F * 72.0F
        Return Math.Max(20.0F, pageH - TopPt() - BottomPt())
    End Function

    Public Shared Function PtToMm(pt As Single) As Integer
        Return CInt(Math.Round(pt / 72.0R * 25.4R))
    End Function

    Public Shared Function MmToPt(mm As Integer) As Single
        Return CSng(mm) / 25.4F * 72.0F
    End Function

    ''' <summary>Courier character width at this point size.</summary>
    Public Shared Function CharWidthPt(pointSize As Single) As Single
        Return pointSize * CourierEmWidth
    End Function

    ''' <summary>How many monospaced characters fit in the content box.</summary>
    Public Shared Function CharsPerLine(contentWidthPt As Single, pointSize As Single) As Integer
        Dim w = CharWidthPt(pointSize)
        If w < 0.01F Then Return 0
        Return CInt(Math.Floor(contentWidthPt / w))
    End Function

    ''' <summary>How many fixed-pitch rows fit in the content box.</summary>
    Public Shared Function LinesPerPage(contentHeightPt As Single, pitchPt As Single) As Integer
        If pitchPt < 0.01F Then Return 0
        Return CInt(Math.Floor(contentHeightPt / pitchPt))
    End Function

    ''' <summary>Line pitch for a drawn point size (scales from the 9 / 6.5 reference pitches).</summary>
    Public Shared Function LinePitchPt(pointSize As Single) As Single
        If pointSize <= NarrowPoint + 0.05F Then
            Return ChartPitchPt * (pointSize / NarrowPoint)
        End If
        Return BodyPitchPt * (pointSize / PaperPoint)
    End Function

    Public Shared Function ClampMargin(value As Integer) As Integer
        If value < 0 Then Return 0
        If value > 50 Then Return 50
        Return value
    End Function

    Public Shared Function PaperChoices() As IReadOnlyList(Of PrintSettings)
        Dim list As New List(Of PrintSettings)()
        AddPaper(list, "A4 (210 x 297 mm)", 210, 297)
        AddPaper(list, "A3 (297 x 420 mm)", 297, 420)
        AddPaper(list, "Letter (216 x 279 mm)", 216, 279)
        AddPaper(list, "Legal (216 x 356 mm)", 216, 356)
        Try
            Dim printer As New PrinterSettings()
            Dim size As PaperSize
            For Each size In printer.PaperSizes
                Dim width = CInt(Math.Round(size.Width / 100.0R * 25.4R))
                Dim height = CInt(Math.Round(size.Height / 100.0R * 25.4R))
                AddPaper(list, size.PaperName & " (" & width.ToString(CultureInfo.InvariantCulture) & " x " & height.ToString(CultureInfo.InvariantCulture) & " mm)", width, height)
            Next
        Catch
        End Try
        Return list
    End Function

    Private Shared Sub AddPaper(list As List(Of PrintSettings), name As String, width As Integer, height As Integer)
        Dim item As PrintSettings
        For Each item In list
            If item.Paper = name Then Return
        Next
        list.Add(New PrintSettings With {.Paper = name, .WidthMm = width, .HeightMm = height})
    End Sub
End Class

''' <summary>Saves paper, orientation, bold, colour, and margins for this user.</summary>
Public Interface ISettingsStore
    Function Load() As PrintSettings
    Sub Save(settings As PrintSettings)
End Interface

''' <summary>One text file under the user profile.</summary>
Public NotInheritable Class FileSettingsStore
    Implements ISettingsStore

    Private ReadOnly _path As String

    Public Sub New()
        Me.New(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Nirmala", "text-ganit-print.txt"))
    End Sub

    Public Sub New(filePath As String)
        _path = filePath
    End Sub

    Public Function Load() As PrintSettings Implements ISettingsStore.Load
        Dim settings As New PrintSettings()
        If Not File.Exists(_path) Then Return settings
        Try
            Dim line As String
            For Each line In File.ReadAllLines(_path)
                Dim cut = line.IndexOf("="c)
                If cut < 1 Then Continue For
                Dim key = line.Substring(0, cut)
                Dim value = line.Substring(cut + 1)
                Select Case key
                    Case "paper"
                        settings.Paper = value
                    Case "width"
                        settings.WidthMm = ReadInt(value, settings.WidthMm)
                    Case "height"
                        settings.HeightMm = ReadInt(value, settings.HeightMm)
                    Case "landscape"
                        settings.Landscape = value = "1"
                    Case "bold"
                        settings.Bold = value <> "0"
                    Case "color"
                        settings.ColorName = value
                    Case "left"
                        settings.MarginLeft = PrintSettings.ClampMargin(ReadInt(value, settings.MarginLeft))
                    Case "right"
                        settings.MarginRight = PrintSettings.ClampMargin(ReadInt(value, settings.MarginRight))
                    Case "top"
                        settings.MarginTop = PrintSettings.ClampMargin(ReadInt(value, settings.MarginTop))
                    Case "bottom"
                        settings.MarginBottom = PrintSettings.ClampMargin(ReadInt(value, settings.MarginBottom))
                End Select
            Next
        Catch
            Return New PrintSettings()
        End Try
        Return settings
    End Function

    Public Sub Save(settings As PrintSettings) Implements ISettingsStore.Save
        If settings Is Nothing Then Return
        Dim folder = Path.GetDirectoryName(_path)
        If folder <> "" AndAlso Not Directory.Exists(folder) Then Directory.CreateDirectory(folder)
        Dim lines = {
            "paper=" & settings.Paper,
            "width=" & settings.WidthMm.ToString(CultureInfo.InvariantCulture),
            "height=" & settings.HeightMm.ToString(CultureInfo.InvariantCulture),
            "landscape=" & If(settings.Landscape, "1", "0"),
            "bold=" & If(settings.Bold, "1", "0"),
            "color=" & settings.ColorName,
            "left=" & settings.MarginLeft.ToString(CultureInfo.InvariantCulture),
            "right=" & settings.MarginRight.ToString(CultureInfo.InvariantCulture),
            "top=" & settings.MarginTop.ToString(CultureInfo.InvariantCulture),
            "bottom=" & settings.MarginBottom.ToString(CultureInfo.InvariantCulture)
        }
        File.WriteAllLines(_path, lines)
    End Sub

    Private Shared Function ReadInt(text As String, fallback As Integer) As Integer
        Dim number As Integer
        If Integer.TryParse(text, number) Then Return number
        Return fallback
    End Function
End Class
