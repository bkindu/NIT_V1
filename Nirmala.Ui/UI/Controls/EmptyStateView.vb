Imports System.Drawing
Imports System.Windows.Forms

''' <summary>Centred empty-list message. The search screen uses "No records found."</summary>
Public Class EmptyStateView
    Inherits Control

    Private _title As String = "No records found."
    Private _hint As String = "Enter search criteria and select Search."

    ''' <summary>Creates the default empty search message.</summary>
    Public Sub New()
        SetStyle(ControlStyles.AllPaintingInWmPaint Or ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw Or ControlStyles.UserPaint, True)
        BackColor = Theme.Card
    End Sub

    ''' <summary>Bold line under the icon.</summary>
    Public Property Title As String
        Get
            Return _title
        End Get
        Set(value As String)
            _title = If(value, "")
            Invalidate()
        End Set
    End Property

    ''' <summary>Muted line under the title.</summary>
    Public Property Hint As String
        Get
            Return _hint
        End Get
        Set(value As String)
            _hint = If(value, "")
            Invalidate()
        End Set
    End Property

    ''' <inheritdoc />
    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        Dim g = e.Graphics
        Theme.Quality(g)
        g.Clear(BackColor)
        Dim iconSize = Theme.Px(Me, 48)
        Dim blockH = iconSize + Theme.Px(Me, 48)
        Dim top = Math.Max(0, (Height - blockH) \ 2)
        Dim iconRect As New Rectangle((Width - iconSize) \ 2, top, iconSize, iconSize)
        Using brush As New SolidBrush(Theme.HoverFill)
            g.FillEllipse(brush, iconRect)
        End Using
        Theme.DrawGlyph(g, Glyph.Document, 18.0F, iconRect, Theme.TextMuted)
        Dim titleRect As New Rectangle(Theme.Px(Me, 16), iconRect.Bottom + Theme.Px(Me, 8), Width - Theme.Px(Me, 32), Theme.Px(Me, 22))
        TextRenderer.DrawText(g, _title, Theme.BodyStrong, titleRect, Theme.TextPrimary, TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter Or TextFormatFlags.NoPrefix)
        Dim hintRect As New Rectangle(titleRect.X, titleRect.Bottom, titleRect.Width, Theme.Px(Me, 20))
        TextRenderer.DrawText(g, _hint, Theme.Small, hintRect, Theme.TextMuted, TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter Or TextFormatFlags.NoPrefix)
    End Sub
End Class
