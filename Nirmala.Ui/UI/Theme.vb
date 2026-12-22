Imports System.Collections.Generic
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Drawing.Text
Imports System.Windows.Forms

''' <summary>Colours, type, and spacing taken from the Niraml V2 mockups. Light theme only.</summary>
Public NotInheritable Class Theme
    Private Sub New()
    End Sub

    Public Const DesignDpi As Integer = 96
    Public Const RadiusCard As Integer = 8
    Public Const RadiusControl As Integer = 6
    Public Const BorderWidth As Integer = 1
    Public Const ActiveBarWidth As Integer = 3
    Public Const TitleBarHeight As Integer = 48
    Public Const StatusBarHeight As Integer = 32
    Public Const SidebarMinWidth As Integer = 220
    Public Const SidebarCollapsedWidth As Integer = 56
    Public Const ZodiacCardWidth As Integer = 184
    Public Const MantraCardMinHeight As Integer = 260
    Public Const InputHeight As Integer = 36
    Public Const ButtonHeight As Integer = 36
    Public Const PagePadding As Integer = 24
    Public Const ReportMaxWidth As Integer = 980
    Public Const CardPadding As Integer = 24
    Public Const ShadowSpread As Integer = 6
    Public Const ResizeGrip As Integer = 6
    Public Const MinimumWindowWidth As Integer = 1280
    Public Const MinimumWindowHeight As Integer = 720

    Public Shared ReadOnly DeepMaroon As Color = HexColor("#841A2B")
    Public Shared ReadOnly Primary As Color = HexColor("#8C1C1C")
    Public Shared ReadOnly PrimaryHover As Color = HexColor("#841A2B")
    Public Shared ReadOnly PrimaryPressed As Color = HexColor("#6D1323")
    Public Shared ReadOnly Gold As Color = HexColor("#C58B20")
    Public Shared ReadOnly LightGold As Color = HexColor("#E1BD55")
    Public Shared ReadOnly ChartFill As Color = HexColor("#F0E0B0")
    Public Shared ReadOnly Cream As Color = HexColor("#FFFCF5")
    Public Shared ReadOnly Window As Color = HexColor("#F8F0DF")
    Public Shared ReadOnly Card As Color = HexColor("#FFFCF5")
    Public Shared ReadOnly CardBorder As Color = HexColor("#E6DAC2")
    Public Shared ReadOnly Sidebar As Color = HexColor("#FBF3E2")
    Public Shared ReadOnly ActiveFill As Color = HexColor("#FBE6BD")
    Public Shared ReadOnly HoverFill As Color = HexColor("#FFF8E8")
    Public Shared ReadOnly TextPrimary As Color = HexColor("#1F3A6E")
    Public Shared ReadOnly Heading As Color = HexColor("#1F3A6E")
    Public Shared ReadOnly OnPrimary As Color = HexColor("#FFFFFF")
    Public Shared ReadOnly TextMuted As Color = HexColor("#6E675A")
    Public Shared ReadOnly InputBorder As Color = HexColor("#E6DAC2")
    Public Shared ReadOnly [Error] As Color = HexColor("#B3261E")
    Public Shared ReadOnly Success As Color = HexColor("#17834B")
    Public Shared ReadOnly Warning As Color = HexColor("#B7791F")
    Public Shared ReadOnly Focus As Color = HexColor("#8C1C1C")
    Public Shared ReadOnly BodyText As Color = HexColor("#2A3140")
    Public Shared ReadOnly DisabledFill As Color = HexColor("#F1EBDD")
    Public Shared ReadOnly WarningFill As Color = HexColor("#FFF0CF")
    Public Shared ReadOnly WarningText As Color = HexColor("#9A5B00")
    Public Shared ReadOnly InfoFill As Color = HexColor("#FFF8E8")
    Public Shared ReadOnly White As Color = Color.White
    Public Shared ReadOnly Shadow As Color = Color.FromArgb(28, 109, 19, 35)
    Public Shared ReadOnly Zebra As Color = HexColor("#FFF8E8")
    Public Shared ReadOnly DisabledText As Color = HexColor("#A39C8C")
    Public Shared ReadOnly VowelTile As Color = HexColor("#E7F1FB")
    Public Shared ReadOnly ConsonantTile As Color = HexColor("#F8E7C0")
    Public Shared ReadOnly MissingFill As Color = HexColor("#EEF2F7")

    ''' <summary>Nine number colours. Text on them is white. Missing numbers do not use this palette.</summary>
    Public Shared ReadOnly NumberPalette As Color() = {
        HexColor("#1F4E9E"),
        HexColor("#0B7A62"),
        HexColor("#B03A6A"),
        HexColor("#8C3A12"),
        HexColor("#5C4A1C"),
        HexColor("#1F6E8C"),
        HexColor("#6A3D8F"),
        HexColor("#3D4A5C"),
        HexColor("#8C1C1C")
    }

    ''' <summary>Palette colour for numbers 1 to 9.</summary>
    Public Shared Function NumberColor(number As Integer) As Color
        If number < 1 OrElse number > 9 Then Return MissingFill
        Return NumberPalette(number - 1)
    End Function

    Public Shared ReadOnly Body As New Font("Segoe UI", 10.5F, FontStyle.Regular)
    Public Shared ReadOnly BodyStrong As New Font("Segoe UI Semibold", 10.5F, FontStyle.Bold)
    Public Shared ReadOnly CardTitle As New Font("Segoe UI Semibold", 14.0F, FontStyle.Bold)
    Public Shared ReadOnly PageTitle As New Font("Segoe UI Semibold", 18.0F, FontStyle.Bold)
    Public Shared ReadOnly Subtitle As New Font("Segoe UI", 9.0F, FontStyle.Regular)
    Public Shared ReadOnly Small As New Font("Segoe UI", 9.0F, FontStyle.Regular)
    ''' <summary>Field labels. One size on every entry screen.</summary>
    Public Shared ReadOnly LabelFont As New Font("Segoe UI Semibold", 10.0F, FontStyle.Bold)
    Public Shared ReadOnly ReportTitle As New Font("Segoe UI Semibold", 28.0F, FontStyle.Bold)
    Public Shared ReadOnly SectionTitle As New Font("Segoe UI Semibold", 16.0F, FontStyle.Bold)
    Public Shared ReadOnly ReportLabel As New Font("Segoe UI", 9.5F, FontStyle.Regular)
    Public Shared ReadOnly ReportValue As New Font("Segoe UI Semibold", 11.0F, FontStyle.Bold)
    Public Shared ReadOnly ReportMissing As New Font("Segoe UI", 10.5F, FontStyle.Italic)
    ''' <summary>Legacy report text. Courier New 9, same as print.</summary>
    Public Shared ReadOnly Mono As New Font("Courier New", 9.0F, FontStyle.Regular)
    ''' <summary>Legacy report text when the print is bold.</summary>
    Public Shared ReadOnly MonoBold As New Font("Courier New", 9.0F, FontStyle.Bold)
    ''' <summary>Sanskrit and Hindi (Devanagari) text such as mantras and rashi names.</summary>
    Public Shared ReadOnly Devanagari As New Font("Nirmala UI", 15.0F, FontStyle.Regular)
    ''' <summary>Short Devanagari labels on small cards.</summary>
    Public Shared ReadOnly DevanagariSmall As New Font("Nirmala UI", 11.0F, FontStyle.Regular)

    Private Shared _iconFamily As String = ""

    ''' <summary>Segoe Fluent Icons, or Segoe MDL2 Assets when Fluent is not installed.</summary>
    Public Shared ReadOnly Property IconFamily As String
        Get
            If _iconFamily <> "" Then Return _iconFamily
            _iconFamily = "Segoe MDL2 Assets"
            Dim family As FontFamily
            For Each family In FontFamily.Families
                If family.Name = "Segoe Fluent Icons" Then
                    _iconFamily = family.Name
                    Exit For
                End If
            Next
            Return _iconFamily
        End Get
    End Property

    Private Shared ReadOnly IconFonts As New Dictionary(Of Single, Font)

    Public Shared Function Icon(size As Single) As Font
        Dim cached As Font = Nothing
        If IconFonts.TryGetValue(size, cached) Then Return cached
        cached = New Font(IconFamily, size, FontStyle.Regular, GraphicsUnit.Point)
        IconFonts(size) = cached
        Return cached
    End Function

    ''' <summary>Scales a design pixel (96 DPI) to the control's current DPI.</summary>
    Public Shared Function Px(control As Control, designPixels As Integer) As Integer
        Dim dpi = If(control Is Nothing OrElse control.DeviceDpi <= 0, DesignDpi, control.DeviceDpi)
        Return CInt(Math.Round(designPixels * dpi / CSng(DesignDpi)))
    End Function

    Public Shared Function HexColor(html As String) As Color
        Return ColorTranslator.FromHtml(html)
    End Function

    Public Shared Function Round(bounds As Rectangle, radius As Integer) As GraphicsPath
        Dim path As New GraphicsPath()
        Dim d = Math.Min(radius * 2, Math.Min(bounds.Width, bounds.Height))
        If d <= 0 Then
            path.AddRectangle(bounds)
            Return path
        End If
        path.AddArc(bounds.X, bounds.Y, d, d, 180, 90)
        path.AddArc(bounds.Right - d, bounds.Y, d, d, 270, 90)
        path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90)
        path.AddArc(bounds.X, bounds.Bottom - d, d, d, 90, 90)
        path.CloseFigure()
        Return path
    End Function

    Public Shared Sub Quality(g As Graphics)
        g.SmoothingMode = SmoothingMode.AntiAlias
        g.PixelOffsetMode = PixelOffsetMode.HighQuality
        g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit
    End Sub

    Public Shared Sub DrawGlyph(g As Graphics, glyph As String, fontSize As Single, bounds As Rectangle, color As Color)
        If glyph = "" Then Return
        TextRenderer.DrawText(g, glyph, Icon(fontSize), bounds, color, TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter Or TextFormatFlags.NoPadding)
    End Sub
End Class

''' <summary>Segoe MDL2 / Fluent code points used by the shell.</summary>
Public NotInheritable Class Glyph
    Private Sub New()
    End Sub

    Public Const Star As String = ChrW(&HE734)
    Public Const Search As String = ChrW(&HE721)
    Public Const Calendar As String = ChrW(&HE787)
    Public Const Chevron As String = ChrW(&HE70D)
    Public Const Clear As String = ChrW(&HE711)
    Public Const Close As String = ChrW(&HE8BB)
    Public Const Minimize As String = ChrW(&HE921)
    Public Const Maximize As String = ChrW(&HE922)
    Public Const Restore As String = ChrW(&HE923)
    Public Const Refresh As String = ChrW(&HE72C)
    Public Const Save As String = ChrW(&HE74E)
    Public Const Edit As String = ChrW(&HE70F)
    Public Const Delete As String = ChrW(&HE74D)
    Public Const Add As String = ChrW(&HE710)
    Public Const Contact As String = ChrW(&HE77B)
    Public Const Document As String = ChrW(&HE8A5)
    Public Const Info As String = ChrW(&HE946)
    Public Const Broom As String = ChrW(&HE74D)
    Public Const Health As String = ChrW(&HE95E)
    Public Const CalendarDay As String = ChrW(&HE787)
    Public Const Settings As String = ChrW(&HE713)
    Public Const List As String = ChrW(&HE8FD)
    Public Const Print As String = ChrW(&HE749)
    Public Const People As String = ChrW(&HE716)
    Public Const ChevronLeft As String = ChrW(&HE76B)
    Public Const ChevronRight As String = ChrW(&HE76C)
    Public Const ZoomIn As String = ChrW(&HE8A3)
    Public Const ZoomOut As String = ChrW(&HE71F)
    Public Const Leave As String = ChrW(&HE7E8)
    Public Const Menu As String = ChrW(&HE700)
    Public Const Home As String = ChrW(&HE80F)
    Public Const Shuffle As String = ChrW(&HE8B1)
    Public Const Flip As String = ChrW(&HE8AB)
    Public Const Play As String = ChrW(&HE768)
End Class
