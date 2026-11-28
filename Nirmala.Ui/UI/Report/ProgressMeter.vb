Imports System
Imports System.Drawing
Imports System.Windows.Forms

''' <summary>Label, bar, percent, and verdict. The whole report scrolls; this row does not.</summary>
Public Class ProgressMeter
    Inherits TableLayoutPanel

    Private ReadOnly _caption As New Label()
    Private ReadOnly _track As New MeterTrack()
    Private ReadOnly _score As New Label()
    Private ReadOnly _verdict As New Label()

    Public Sub New()
        ' Screen: Horoscope board (Planet strength aur 12 divisions of life).
        ' Control name: ProgressMeter. Ek row = chaar sub-column. Order mat badlo.
        ' 1 caption  ghar ka naam. Width neeche MaximumSize 220. AutoSize is liye hai ki lamba naam wrap ho.
        ' 2 track    hara/laal/peela bar. Percent 100 matlab bachi hui jagah yahi leta hai.
        ' 3 score    "75%". Absolute 52 = is column ki width pixel. Bada number = zyada khali jagah.
        ' 4 verdict  "Good" / "Average" / "Not Good". Absolute 84 = is column ki width pixel.
        ColumnCount = 4
        RowCount = 1
        Dock = DockStyle.Top
        AutoSize = True
        AutoSizeMode = AutoSizeMode.GrowAndShrink
        BackColor = Theme.Window
        Margin = New Padding(0, 2, 0, 2)
        ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 40))
        ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 52))
        ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 84))
        RowStyles.Add(New RowStyle(SizeType.AutoSize))
        _caption.AutoSize = True
        ' Naam wale sub-column ki max width. 220 se 280 karoge to naam kam wrap hoga aur bar patli ho jayegi.
        _caption.MaximumSize = New Size(Theme.Px(Me, 450), 0)
        _caption.Font = Theme.Body
        _caption.ForeColor = Theme.BodyText
        _caption.Margin = New Padding(0, 4, 8, 4)
        _track.Dock = DockStyle.Fill
        _track.Margin = New Padding(0, 10, 8, 0)
        _track.Height = 10
        _score.AutoSize = True
        _score.Font = Theme.BodyStrong
        _score.ForeColor = Theme.BodyText
        _score.Margin = New Padding(0, 4, 8, 0)
        _verdict.AutoSize = True
        _verdict.Font = Theme.BodyStrong
        _verdict.Margin = New Padding(0, 4, 0, 0)
        Controls.Add(_caption, 0, 0)
        Controls.Add(_track, 1, 0)
        Controls.Add(_score, 2, 0)
        Controls.Add(_verdict, 3, 0)
    End Sub

    ''' <summary>Uses the stored verdict when it is present. An empty verdict follows the display bands.</summary>
    Public Sub Bind(caption As String, score As String, verdict As String)
        _caption.Text = If(caption, "")
        _score.Text = If(score, "")
        Dim word = If(verdict, "").Trim()
        If word = "" Then word = BandWord(PercentOf(score))
        _verdict.Text = word
        Dim ink = BandInk(word)
        _verdict.ForeColor = ink
        _track.Ink = ink
        _track.Percent = PercentOf(score)
        AccessibleName = (_caption.Text & " " & _score.Text & " " & word).Trim()
        _track.Invalidate()
    End Sub

    Private Shared Function PercentOf(score As String) As Integer
        If score Is Nothing Then Return 0
        Dim digits = ""
        Dim ch As Char
        For Each ch In score
            If Char.IsDigit(ch) Then digits &= ch
        Next
        Dim value As Integer
        If Not Integer.TryParse(digits, value) Then Return 0
        If value < 0 Then Return 0
        If value > 100 Then Return 100
        Return value
    End Function

    Private Shared Function BandWord(percent As Integer) As String
        If percent < 35 Then Return "Not Good"
        If percent < 55 Then Return "Average"
        Return "Good"
    End Function

    Private Shared Function BandInk(word As String) As Color
        If word = "Good" Then Return Theme.Success
        If word = "Average" Then Return Theme.Warning
        If word = "Not Good" Then Return Theme.Error
        Return Theme.TextMuted
    End Function

    Private NotInheritable Class MeterTrack
        Inherits Control

        Public Property Percent As Integer
        Public Property Ink As Color = Theme.Primary

        Public Sub New()
            SetStyle(ControlStyles.AllPaintingInWmPaint Or ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw Or ControlStyles.UserPaint, True)
            Height = 10
            BackColor = Theme.Window
        End Sub

        Protected Overrides Sub OnPaint(e As PaintEventArgs)
            Dim g = e.Graphics
            Dim track As New Rectangle(0, (Height - 8) \ 2, Math.Max(8, Width - 1), 8)
            Using brush As New SolidBrush(Theme.CardBorder)
                g.FillRectangle(brush, track)
            End Using
            Dim fill = CInt(track.Width * Percent / 100.0R)
            If fill > 0 Then
                Using brush As New SolidBrush(Ink)
                    g.FillRectangle(brush, New Rectangle(track.X, track.Y, Math.Min(track.Width, fill), track.Height))
                End Using
            End If
        End Sub
    End Class
End Class
