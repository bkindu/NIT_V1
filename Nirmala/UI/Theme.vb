Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Drawing.Text

''' <summary>Single source of truth for colors, fonts and shapes. No hard-coded colors anywhere else.</summary>
Public NotInheritable Class Theme
    Private Sub New()
    End Sub

    Private Shared Function H(s As String) As Color
        Return ColorTranslator.FromHtml(s)
    End Function

    Public Shared ReadOnly Bg As Color = H("#F3F6FB")
    Public Shared ReadOnly Surface As Color = Color.White
    Public Shared ReadOnly Line As Color = H("#E2E8F0")
    Public Shared ReadOnly Text As Color = H("#1E293B")
    Public Shared ReadOnly Muted As Color = H("#64748B")
    Public Shared ReadOnly Primary As Color = H("#2F6FED")
    Public Shared ReadOnly PrimarySoft As Color = H("#E7F0FF")
    Public Shared ReadOnly Accent As Color = Color.White
    Public Shared ReadOnly AccentInk As Color = H("#2F6FED")
    Public Shared ReadOnly Rose As Color = H("#2F6FED")
    Public Shared ReadOnly RoseSoft As Color = H("#E7F0FF")
    Public Shared ReadOnly Side As Color = H("#E8EEF6")
    Public Shared ReadOnly SideHover As Color = H("#DCE6F5")
    Public Shared ReadOnly SideText As Color = H("#475569")
    Public Shared ReadOnly SideMuted As Color = H("#94A3B8")
    Public Shared ReadOnly Input As Color = Color.White
    Public Shared ReadOnly Success As Color = H("#2E8B57")
    Public Shared ReadOnly [Error] As Color = H("#C44536")
    Public Shared ReadOnly ChartInk As Color = H("#A88460")
    Public Shared ReadOnly PlanetMoon As Color = H("#2E6FC4")
    Public Shared ReadOnly PlanetJupiter As Color = H("#B87014")
    Public Shared ReadOnly PlanetVenus As Color = H("#B84E82")
    Public Shared ReadOnly PlanetSaturn As Color = H("#3A4870")
    Public Shared ReadOnly PlanetRahu As Color = H("#5C4030")
    Public Shared ReadOnly PlanetKetu As Color = H("#8A5A2A")

    Public Shared ReadOnly Body As New Font("Segoe UI", 10.0F)
    Public Shared ReadOnly Small As New Font("Segoe UI", 9.0F)
    Public Shared ReadOnly Semibold As New Font("Segoe UI Semibold", 10.0F)
    Public Shared ReadOnly Section As New Font("Segoe UI Semibold", 12.0F)
    Public Shared ReadOnly Title As New Font("Segoe UI Semibold", 20.0F)
    Public Shared ReadOnly Symbol As New Font("Segoe UI Symbol", 11.0F)

    Public Shared Function Round(r As Rectangle, radius As Integer) As GraphicsPath
        Dim p As New GraphicsPath()
        Dim d As Integer = Math.Min(radius * 2, Math.Min(r.Width, r.Height))
        If d <= 0 Then
            p.AddRectangle(r)
            Return p
        End If
        p.AddArc(r.X, r.Y, d, d, 180, 90)
        p.AddArc(r.Right - d, r.Y, d, d, 270, 90)
        p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90)
        p.AddArc(r.X, r.Bottom - d, d, d, 90, 90)
        p.CloseFigure()
        Return p
    End Function

    Public Shared Sub Quality(g As Graphics)
        g.SmoothingMode = SmoothingMode.AntiAlias
        g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit
    End Sub

    Public Shared Function Clamp(v As Integer, lo As Integer, hi As Integer) As Integer
        If v < lo Then Return lo
        If v > hi Then Return hi
        Return v
    End Function
End Class
