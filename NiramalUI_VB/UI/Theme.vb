\xEF\xBB\xBFImports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Drawing.Text

''' <summary>Single source of truth for colors, fonts and shapes. No hard-coded colors anywhere else.</summary>
Public NotInheritable Class Theme
    Private Sub New()
    End Sub

    Private Shared Function H(s As String) As Color
        Return ColorTranslator.FromHtml(s)
    End Function

    Public Shared ReadOnly Bg As Color = H("#F4F3F8")
    Public Shared ReadOnly Surface As Color = Color.White
    Public Shared ReadOnly Line As Color = H("#E3E1EE")
    Public Shared ReadOnly Text As Color = H("#1D1B3A")
    Public Shared ReadOnly Muted As Color = H("#6D6A8A")
    Public Shared ReadOnly Primary As Color = H("#4A3FD1")
    Public Shared ReadOnly PrimarySoft As Color = H("#ECE9FF")
    Public Shared ReadOnly Accent As Color = H("#E9A21B")
    Public Shared ReadOnly AccentInk As Color = H("#3A2800")
    Public Shared ReadOnly Rose As Color = H("#D1457A")
    Public Shared ReadOnly RoseSoft As Color = H("#FDE8F1")
    Public Shared ReadOnly Side As Color = H("#201C4A")
    Public Shared ReadOnly SideHover As Color = H("#2D2866")
    Public Shared ReadOnly SideText As Color = H("#D8D5F5")
    Public Shared ReadOnly Success As Color = H("#2E9E6B")
    Public Shared ReadOnly [Error] As Color = H("#D93F4C")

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
