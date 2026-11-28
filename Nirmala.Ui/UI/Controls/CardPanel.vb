Imports System.Drawing
Imports System.Windows.Forms

''' <summary>White rounded card with a hairline border, a soft shadow, and an optional icon header.</summary>
Public Class CardPanel
    Inherits Panel

    Private ReadOnly _header As New Panel()
    Private ReadOnly _icon As New Label()
    Private ReadOnly _title As New Label()
    Private ReadOnly _subtitle As New Label()
    Private ReadOnly _body As New Panel()
    Private _showHeader As Boolean = True

    ''' <summary>Creates an empty card.</summary>
    Public Sub New()
        SetStyle(ControlStyles.AllPaintingInWmPaint Or ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw Or ControlStyles.UserPaint, True)
        BackColor = Theme.Window
        Padding = New Padding(Theme.ShadowSpread)
        _header.Dock = DockStyle.Top
        _header.Height = 56
        _header.BackColor = Theme.Card
        _icon.AutoSize = False
        _icon.TextAlign = ContentAlignment.MiddleCenter
        _icon.ForeColor = Theme.Primary
        _title.AutoSize = False
        _title.Font = Theme.CardTitle
        _title.ForeColor = Theme.TextPrimary
        _title.TextAlign = ContentAlignment.BottomLeft
        _subtitle.AutoSize = False
        _subtitle.Font = Theme.Small
        _subtitle.ForeColor = Theme.TextMuted
        _body.Dock = DockStyle.Fill
        _body.BackColor = Theme.Card
        _body.Padding = New Padding(Theme.CardPadding)
        _header.Controls.Add(_subtitle)
        _header.Controls.Add(_title)
        _header.Controls.Add(_icon)
        Controls.Add(_body)
        Controls.Add(_header)
        AddHandler _header.Resize, AddressOf PlaceHeader
    End Sub

    ''' <summary>Client area under the header. Add fields here.</summary>
    Public ReadOnly Property Body As Panel
        Get
            Return _body
        End Get
    End Property

    ''' <summary>Header icon glyph. Empty hides the icon.</summary>
    Public Property HeaderGlyph As String
        Get
            Return _icon.Text
        End Get
        Set(value As String)
            _icon.Text = If(value, "")
            _icon.Font = Theme.Icon(14.0F)
            PlaceHeader(Me, EventArgs.Empty)
        End Set
    End Property

    ''' <summary>Card title. Empty hides the header.</summary>
    Public Property Title As String
        Get
            Return _title.Text
        End Get
        Set(value As String)
            _title.Text = If(value, "")
            ShowHeader = _title.Text <> "" OrElse _subtitle.Text <> ""
        End Set
    End Property

    ''' <summary>Muted line under the title.</summary>
    Public Property Subtitle As String
        Get
            Return _subtitle.Text
        End Get
        Set(value As String)
            _subtitle.Text = If(value, "")
            ShowHeader = _title.Text <> "" OrElse _subtitle.Text <> ""
            PlaceHeader(Me, EventArgs.Empty)
        End Set
    End Property

    ''' <summary>When false, only the body is shown.</summary>
    Public Property ShowHeader As Boolean
        Get
            Return _showHeader
        End Get
        Set(value As Boolean)
            _showHeader = value
            _header.Visible = value
        End Set
    End Property

    Private Sub PlaceHeader(sender As Object, e As EventArgs)
        Dim pad = Theme.Px(Me, Theme.CardPadding)
        Dim iconW = If(_icon.Text = "", 0, Theme.Px(Me, 28))
        _icon.SetBounds(pad, 0, iconW, _header.Height)
        Dim textX = pad + iconW
        Dim textW = Math.Max(40, _header.Width - textX - pad)
        If _subtitle.Text = "" Then
            _title.SetBounds(textX, 0, textW, _header.Height)
            _subtitle.SetBounds(0, 0, 0, 0)
            _header.Height = Theme.Px(Me, 48)
        Else
            _title.SetBounds(textX, Theme.Px(Me, 8), textW, Theme.Px(Me, 22))
            _subtitle.SetBounds(textX, _title.Bottom, textW, Theme.Px(Me, 18))
            _header.Height = Theme.Px(Me, 56)
        End If
    End Sub

    ''' <inheritdoc />
    Public Overrides Function GetPreferredSize(proposedSize As Size) As Size
        Dim width = proposedSize.Width
        If width <= 0 Then width = Width
        Dim headerH = If(_showHeader AndAlso _header.Visible, _header.Height, 0)
        Dim bodyH = _body.Padding.Vertical
        Dim child As Control
        For Each child In _body.Controls
            If child.Visible Then bodyH += child.PreferredSize.Height + child.Margin.Vertical
        Next
        Return New Size(Math.Max(width, 200), headerH + bodyH + Theme.ShadowSpread + 8)
    End Function

    ''' <inheritdoc />
    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        Dim g = e.Graphics
        Theme.Quality(g)
        g.Clear(Theme.Window)
        Dim spread = Theme.Px(Me, Theme.ShadowSpread)
        Dim radius = Theme.Px(Me, Theme.RadiusCard)
        Dim shadowRect As New Rectangle(spread \ 2, spread, Width - spread - 1, Height - spread - 2)
        Using shadowPath = Theme.Round(shadowRect, radius)
            Using brush As New SolidBrush(Theme.Shadow)
                g.FillPath(brush, shadowPath)
            End Using
        End Using
        Dim cardRect As New Rectangle(0, 0, Width - spread - 1, Height - spread - 1)
        Using path = Theme.Round(cardRect, radius)
            Using brush As New SolidBrush(Theme.Card)
                g.FillPath(brush, path)
            End Using
            Using pen As New Pen(Theme.CardBorder, Theme.BorderWidth)
                g.DrawPath(pen, path)
            End Using
        End Using
    End Sub
End Class
