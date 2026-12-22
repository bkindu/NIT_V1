Imports System
Imports System.Drawing
Imports System.Windows.Forms

''' <summary>Small rashi card for the Home strip: number badge, names, element and lord, Sun dates, today's Moon note.</summary>
Public Class ZodiacCard
    Inherits Control

    Private ReadOnly _rashi As RashiInfo
    Private ReadOnly _tip As New ToolTip()
    Private _note As String = ""
    Private _moonHere As Boolean
    Private _good As Boolean

    Public Sub New(rashi As RashiInfo)
        _rashi = rashi
        SetStyle(ControlStyles.AllPaintingInWmPaint Or ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw Or ControlStyles.UserPaint, True)
        BackColor = Theme.Window
        Margin = New Padding(0, 0, 8, 8)
        AccessibleRole = AccessibleRole.StaticText
        Size = New Size(Theme.Px(Me, Theme.ZodiacCardWidth), CardHeight())
        SetMoon(0)
    End Sub

    Public ReadOnly Property Rashi As RashiInfo
        Get
            Return _rashi
        End Get
    End Property

    ''' <summary>Today's Moon rashi number (1..12, 0 when unknown).</summary>
    Public Sub SetMoon(moonSign As Integer)
        _moonHere = moonSign = _rashi.Number
        _note = RashiCatalog.TodayNote(_rashi.Number, moonSign)
        _good = RashiCatalog.IsFavourable(RashiCatalog.MoonHouse(_rashi.Number, moonSign))
        Dim full = _rashi.Number.ToString() & ". " & _rashi.Name & " (" & _rashi.English & ")" & Environment.NewLine &
                   _rashi.Element & " sign, lord " & _rashi.Lord & Environment.NewLine &
                   "Sun: " & _rashi.SunDates & Environment.NewLine &
                   If(_note = "", ReportText.Missing, RashiCatalog.TodayDetail(_rashi.Number, moonSign)) & If(_moonHere, Environment.NewLine & "Moon is in this rashi today", "")
        _tip.SetToolTip(Me, full)
        AccessibleName = full.Replace(Environment.NewLine, ". ")
        Invalidate()
    End Sub

    Protected Overrides Sub OnDpiChangedAfterParent(e As EventArgs)
        MyBase.OnDpiChangedAfterParent(e)
        Size = New Size(Theme.Px(Me, Theme.ZodiacCardWidth), CardHeight())
    End Sub

    Private Function CardHeight() As Integer
        Dim lines = TextRenderer.MeasureText("Ag", Theme.Small).Height * 3
        Return Theme.Px(Me, 8 + 32 + 4) + lines + Theme.Px(Me, 12)
    End Function

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        Dim g = e.Graphics
        Theme.Quality(g)
        Dim pad = Theme.Px(Me, 8)
        Dim box = New Rectangle(0, 0, Width - 1, Height - 1)
        Using path = Theme.Round(box, Theme.Px(Me, Theme.RadiusCard)),
              fill As New SolidBrush(If(_moonHere, Theme.ActiveFill, Theme.Card)),
              pen As New Pen(If(_moonHere, Theme.Primary, Theme.CardBorder), If(_moonHere, 2, 1))
            g.FillPath(fill, path)
            g.DrawPath(pen, path)
        End Using

        Dim badgeSize = Theme.Px(Me, 32)
        Dim badge = New Rectangle(pad, pad, badgeSize, badgeSize)
        Using path = Theme.Round(badge, Theme.Px(Me, Theme.RadiusControl)), fill As New SolidBrush(Theme.NumberColor((_rashi.Number - 1) Mod 9 + 1))
            g.FillPath(fill, path)
        End Using
        TextRenderer.DrawText(g, _rashi.Number.ToString(), Theme.BodyStrong, badge, Theme.OnPrimary, TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter Or TextFormatFlags.NoPadding)

        Dim textLeft = badge.Right + pad
        Dim textWidth = Math.Max(0, Width - textLeft - pad)
        Dim nameRow = New Rectangle(textLeft, pad - Theme.Px(Me, 2), textWidth, Theme.Px(Me, 20))
        TextRenderer.DrawText(g, _rashi.Name, Theme.BodyStrong, nameRow, Theme.Heading, TextFormatFlags.Left Or TextFormatFlags.EndEllipsis Or TextFormatFlags.NoPadding)
        Dim subRow = New Rectangle(textLeft, nameRow.Bottom, textWidth, Theme.Px(Me, 16))
        TextRenderer.DrawText(g, _rashi.English & "  " & _rashi.Devanagari, Theme.Small, subRow, Theme.TextMuted, TextFormatFlags.Left Or TextFormatFlags.EndEllipsis Or TextFormatFlags.NoPadding)

        Dim lineHeight = TextRenderer.MeasureText("Ag", Theme.Small).Height
        Dim y = badge.Bottom + Theme.Px(Me, 4)
        Dim full = New Rectangle(pad, y, Math.Max(0, Width - pad * 2), lineHeight)
        TextRenderer.DrawText(g, _rashi.Element & " | " & _rashi.Lord, Theme.Small, full, Theme.BodyText, TextFormatFlags.Left Or TextFormatFlags.EndEllipsis Or TextFormatFlags.NoPadding)
        full.Offset(0, lineHeight)
        TextRenderer.DrawText(g, _rashi.SunDates, Theme.Small, full, Theme.TextMuted, TextFormatFlags.Left Or TextFormatFlags.EndEllipsis Or TextFormatFlags.NoPadding)
        full.Offset(0, lineHeight)
        If _note = "" Then
            TextRenderer.DrawText(g, ReportText.Missing, Theme.ReportMissing, full, Theme.TextMuted, TextFormatFlags.Left Or TextFormatFlags.EndEllipsis Or TextFormatFlags.NoPadding)
        Else
            TextRenderer.DrawText(g, _note, Theme.Small, full, If(_good, Theme.Success, Theme.WarningText), TextFormatFlags.Left Or TextFormatFlags.EndEllipsis Or TextFormatFlags.NoPadding)
        End If
    End Sub

    Protected Overrides Sub Dispose(disposing As Boolean)
        If disposing Then _tip.Dispose()
        MyBase.Dispose(disposing)
    End Sub
End Class
