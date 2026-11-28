Imports System.Drawing
Imports System.Windows.Forms

''' <summary>One percentage bar. The tag is the word already stored with the score.</summary>
Public Class RatingBar
    Inherits Control

    Private _caption As String = ""
    Private _score As String = ""
    Private _tag As String = ""

    Public Sub New()
        SetStyle(ControlStyles.AllPaintingInWmPaint Or ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw Or ControlStyles.UserPaint, True)
        Height = 28
        BackColor = Theme.Card
    End Sub

    ''' <summary>Label, printed percent, and the existing Good / Average / Not Good word.</summary>
    Public Sub Bind(caption As String, score As String, tag As String)
        _caption = If(caption, "")
        _score = If(score, "")
        _tag = If(tag, "")
        AccessibleName = (_caption & " " & _score & " " & _tag).Trim()
        Invalidate()
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        Dim g = e.Graphics
        Theme.Quality(g)
        g.Clear(Theme.Card)
        Dim ink = TagInk(_tag)
        TextRenderer.DrawText(g, _caption, Theme.Small, New Rectangle(0, 0, Math.Max(40, Width \ 2), Height), Theme.BodyText, TextFormatFlags.VerticalCenter Or TextFormatFlags.EndEllipsis Or TextFormatFlags.Left)
        Dim tagWidth = 88
        Dim scoreWidth = 48
        Dim barLeft = Width \ 2
        Dim barWidth = Math.Max(24, Width - barLeft - tagWidth - scoreWidth - 8)
        Dim track As New Rectangle(barLeft, (Height - 8) \ 2, barWidth, 8)
        Using brush As New SolidBrush(Theme.MissingFill)
            g.FillRectangle(brush, track)
        End Using
        Dim percent = PercentOf(_score)
        Dim fillWidth = CInt(track.Width * percent / 100.0R)
        If fillWidth > 0 Then
            Using brush As New SolidBrush(ink)
                g.FillRectangle(brush, New Rectangle(track.X, track.Y, Math.Min(track.Width, fillWidth), track.Height))
            End Using
        End If
        TextRenderer.DrawText(g, _score, Theme.Small, New Rectangle(track.Right + 4, 0, scoreWidth, Height), Theme.TextPrimary, TextFormatFlags.VerticalCenter Or TextFormatFlags.Left)
        TextRenderer.DrawText(g, _tag, Theme.Small, New Rectangle(Width - tagWidth, 0, tagWidth, Height), ink, TextFormatFlags.VerticalCenter Or TextFormatFlags.Right Or TextFormatFlags.EndEllipsis)
    End Sub

    Private Shared Function TagInk(tag As String) As Color
        If tag = "Good" Then Return Theme.Success
        If tag = "Average" Then Return Theme.Warning
        If tag = "Not Good" Then Return Theme.Error
        Return Theme.TextMuted
    End Function

    Private Shared Function PercentOf(score As String) As Double
        If score Is Nothing Then Return 0
        Dim digits = ""
        Dim ch As Char
        For Each ch In score
            If Char.IsDigit(ch) Then digits &= ch
        Next
        If digits = "" Then Return 0
        Dim value As Double
        If Not Double.TryParse(digits, value) Then Return 0
        If value < 0 Then Return 0
        If value > 100 Then Return 100
        Return value
    End Function
End Class
