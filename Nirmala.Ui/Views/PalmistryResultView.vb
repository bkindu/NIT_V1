Imports System.Collections.Generic
Imports System.Drawing
Imports System.Windows.Forms

''' <summary>Palm reading dashboard. Print opens the stored legacy text. OK does not open it.</summary>
Public Class PalmistryResultView
    Inherits UserControl
    Implements IPrintableView

    Private Const SketchWidth As Integer = 340

    Private ReadOnly _draft As PalmDraft
    Private ReadOnly _catalog As IReadOnlyList(Of PalmGroup)

    ''' <summary>Raised when Print should open the stored palm report.</summary>
    Public Event PrintRequested(kind As String)

    ''' <summary>Raised when the selection page should open with the same checks.</summary>
    Public Event EditRequested As EventHandler

    Public ReadOnly Property PrintableKind As String Implements IPrintableView.PrintableKind
        Get
            Return If(ReportShelf.HasText("PALMISTRY"), "PALMISTRY", "")
        End Get
    End Property

    Public Function PreparePrintKind() As String Implements IPrintableView.PreparePrintKind
        Return PrintableKind
    End Function

    ''' <summary>Creates the dashboard for one finished reading.</summary>
    Public Sub New(draft As PalmDraft)
        _draft = If(draft, New PalmDraft())
        _catalog = PalmCatalog.LoadFromDisk()
        Dock = DockStyle.Fill
        BackColor = Theme.Window
        Build()
    End Sub

    Private Sub Build()
        Dim root As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 1, .RowCount = 3, .BackColor = Theme.Window, .Padding = New Padding(16, 8, 16, 8)}
        root.RowStyles.Add(New RowStyle(SizeType.Absolute, 72))
        root.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
        root.RowStyles.Add(New RowStyle(SizeType.Absolute, 52))
        root.Controls.Add(Header(), 0, 0)
        root.Controls.Add(Body(), 0, 1)
        root.Controls.Add(Footer(), 0, 2)
        Controls.Add(root)
    End Sub

    Private Function Header() As Control
        Dim row As New Panel With {.Dock = DockStyle.Fill, .BackColor = Theme.Window}
        Dim title As New Label With {.Text = "Palmistry Result", .Font = Theme.PageTitle, .ForeColor = Theme.TextPrimary, .AutoSize = True, .Location = New Point(0, 0)}
        Dim who = If(_draft.Name = "", "Name not entered", _draft.Name)
        Dim language = "Hindi"
        If _draft.Language = 1 Then language = "Punjabi"
        If _draft.Language = 2 Then language = "English"
        Dim count = 0
        Dim piece As PalmPiece
        For Each piece In _draft.Pieces
            If piece.Kind = "Feature" Then count += 1
        Next
        Dim subtitle As New Label With {
            .Text = who & "   ·   Language " & language & "   ·   " & count.ToString() & " selected",
            .Font = Theme.Subtitle,
            .ForeColor = Theme.TextMuted,
            .AutoSize = True,
            .Location = New Point(2, 42)
        }
        row.Controls.Add(title)
        row.Controls.Add(subtitle)
        Return row
    End Function

    Private Function Body() As Control
        Dim split As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 2, .BackColor = Theme.Window}
        split.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, SketchWidth))
        split.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        Dim sketchCard As New CardPanel With {.Dock = DockStyle.Fill, .Margin = New Padding(0, 0, 8, 0)}
        sketchCard.Title = "Palm map"
        sketchCard.Subtitle = "Schematic aid. Not a palm scan."
        sketchCard.Body.Controls.Add(New PalmSketch(_draft) With {.Dock = DockStyle.Fill})
        Dim scroll As New Panel With {.Dock = DockStyle.Fill, .AutoScroll = True, .BackColor = Theme.Window}
        Dim y = 0
        Dim card As Control
        For Each card In ReadingCards()
            card.Location = New Point(0, y)
            card.Width = Math.Max(280, scroll.ClientSize.Width - 24)
            card.Anchor = AnchorStyles.Left Or AnchorStyles.Top Or AnchorStyles.Right
            scroll.Controls.Add(card)
            y += card.Height + 8
        Next
        AddHandler scroll.Resize, Sub()
                                      Dim item As Control
                                      Dim top = 0
                                      For Each item In scroll.Controls
                                          item.Width = Math.Max(280, scroll.ClientSize.Width - 24)
                                          item.Top = top
                                          top += item.Height + 8
                                      Next
                                  End Sub
        split.Controls.Add(sketchCard, 0, 0)
        split.Controls.Add(scroll, 1, 0)
        Return split
    End Function

    Private Function ReadingCards() As IEnumerable(Of Control)
        Dim cards As New List(Of Control)()
        Dim shown As New HashSet(Of String)(StringComparer.Ordinal)
        Dim piece As PalmPiece
        For Each piece In _draft.Pieces
            If piece.Kind <> "Feature" Then Continue For
            Dim title = GroupTitle(piece.Line)
            If shown.Contains(title) Then Continue For
            shown.Add(title)
            cards.Add(GroupCard(title))
        Next
        For Each piece In _draft.Pieces
            If piece.Kind = "Feature" Then Continue For
            cards.Add(SingleCard(piece))
        Next
        If cards.Count = 0 Then
            cards.Add(NoteCard("No reading was returned."))
        End If
        Return cards
    End Function

    Private Function GroupCard(title As String) As Panel
        Dim card As New Panel With {.BackColor = Theme.Card, .Padding = New Padding(12)}
        Dim head As New Label With {.Text = title, .Font = Theme.CardTitle, .ForeColor = Theme.TextPrimary, .AutoSize = True, .Location = New Point(12, 8)}
        card.Controls.Add(head)
        Dim y = 40
        Dim piece As PalmPiece
        For Each piece In _draft.Pieces
            If piece.Kind <> "Feature" OrElse GroupTitle(piece.Line) <> title Then Continue For
            y = AddPiece(card, piece, y)
        Next
        card.Height = y + 8
        Return card
    End Function

    Private Function SingleCard(piece As PalmPiece) As Panel
        Dim card As New Panel With {.BackColor = Theme.Card}
        Dim head As New Label With {.Text = piece.Kind & "  " & piece.Code, .Font = Theme.CardTitle, .ForeColor = Theme.TextPrimary, .AutoSize = True, .Location = New Point(12, 8)}
        card.Controls.Add(head)
        Dim y = AddPiece(card, piece, 40)
        card.Height = y + 8
        Return card
    End Function

    Private Function AddPiece(card As Panel, piece As PalmPiece, y As Integer) As Integer
        Dim caption = piece.Code
        If piece.Kind = "Feature" Then caption = piece.Code & "   " & LabelOf(piece.Line)
        Dim title As New Label With {.Text = caption, .Font = Theme.BodyStrong, .ForeColor = Theme.Primary, .AutoSize = True, .Location = New Point(12, y), .MaximumSize = New Size(640, 0)}
        card.Controls.Add(title)
        y += title.Height + 4
        Dim missing = piece.Text = ""
        Dim body As New Label With {
            .Text = If(missing, "Source text is not in the Palmistry table for this code.", piece.Text),
            .Font = If(missing, Theme.Body, ReadingFont(_draft.FontName)),
            .ForeColor = If(missing, Theme.Error, Theme.TextPrimary),
            .AutoSize = True,
            .Location = New Point(12, y),
            .MaximumSize = New Size(680, 0)
        }
        card.Controls.Add(body)
        Return y + body.Height + 12
    End Function

    Private Shared Function NoteCard(text As String) As Panel
        Dim card As New Panel With {.BackColor = Theme.Card, .Height = 64}
        Dim label As New Label With {.Text = text, .Font = Theme.Body, .ForeColor = Theme.TextMuted, .AutoSize = True, .Location = New Point(12, 16)}
        card.Controls.Add(label)
        Return card
    End Function

    Private Function Footer() As Control
        Dim row As New Panel With {.Dock = DockStyle.Fill, .BackColor = Theme.Window}
        Dim edit As New ModernButton With {.Text = "Edit selections", .Role = ButtonRole.Secondary, .Width = 150, .Height = 36, .Location = New Point(0, 6)}
        Dim export As New ModernButton With {.Text = "Export PDF", .Role = ButtonRole.Secondary, .Width = 120, .Height = 36, .Anchor = AnchorStyles.Top Or AnchorStyles.Right}
        Dim printButton As New ModernButton With {.Text = "Print", .Role = ButtonRole.Primary, .Width = 110, .Height = 36, .Anchor = AnchorStyles.Top Or AnchorStyles.Right, .Enabled = ReportShelf.HasText("PALMISTRY")}
        AddHandler edit.Click, Sub() RaiseEvent EditRequested(Me, EventArgs.Empty)
        AddHandler export.Click, Sub() RaiseEvent PrintRequested("PALMISTRY")
        AddHandler printButton.Click, Sub() RaiseEvent PrintRequested("PALMISTRY")
        AddHandler row.Resize, Sub()
                                    printButton.Location = New Point(row.Width - printButton.Width, 6)
                                    export.Location = New Point(printButton.Left - export.Width - 8, 6)
                                End Sub
        row.Controls.Add(edit)
        row.Controls.Add(export)
        row.Controls.Add(printButton)
        Return row
    End Function

    Private Function GroupTitle(line As String) As String
        Dim group As PalmGroup
        For Each group In _catalog
            Dim item As PalmLine
            For Each item In group.Lines
                If item.Text = line Then Return group.Title
            Next
        Next
        Return "Selection"
    End Function

    Private Shared Function LabelOf(line As String) As String
        Dim code = PalmCatalog.CodeOf(line)
        If code = "" Then Return line
        Dim open = line.LastIndexOf("("c)
        Dim body = line.Substring(0, open).Trim()
        Dim dot = body.IndexOf("."c)
        Dim parsed As Integer
        If dot > 0 AndAlso dot <= 3 AndAlso Integer.TryParse(body.Substring(0, dot), parsed) Then Return body.Substring(dot + 1).Trim()
        Return body
    End Function

    Private Shared Function ReadingFont(name As String) As Font
        If name = "Kundli" OrElse name = "Asees" Then
            Try
                Return New Font(name, If(name = "Kundli", 16.0F, 13.0F), FontStyle.Regular, GraphicsUnit.Point)
            Catch
            End Try
        End If
        Return Theme.Body
    End Function
End Class

''' <summary>Outline of a hand. Selected codes are listed. Lines are not drawn unless a code is selected, and then only as a badge.</summary>
Friend Class PalmSketch
    Inherits Panel

    Private ReadOnly _draft As PalmDraft

    Public Sub New(draft As PalmDraft)
        _draft = If(draft, New PalmDraft())
        SetStyle(ControlStyles.AllPaintingInWmPaint Or ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw Or ControlStyles.UserPaint, True)
        BackColor = Theme.Card
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        Dim g = e.Graphics
        Theme.Quality(g)
        g.Clear(Theme.Card)
        Dim palm As New Rectangle(Width \ 2 - 70, 120, 140, 170)
        Using fill As New SolidBrush(Theme.InfoFill)
            g.FillEllipse(fill, palm)
        End Using
        Using pen As New Pen(Theme.Primary, 2.0F)
            g.DrawEllipse(pen, palm)
            Dim finger As Integer
            For finger = 0 To 3
                Dim x = palm.X + 18 + finger * 30
                g.DrawEllipse(pen, x, palm.Y - 70, 24, 78)
            Next
            g.DrawEllipse(pen, palm.X - 28, palm.Y + 40, 36, 70)
        End Using
        Dim caption As New Font("Segoe UI", 8.0F, FontStyle.Italic)
        TextRenderer.DrawText(g, "Schematic aid. Not a palm scan.", caption, New Rectangle(8, 8, Width - 16, 32), Theme.TextMuted, TextFormatFlags.HorizontalCenter)
        Dim y = palm.Bottom + 16
        Dim piece As PalmPiece
        For Each piece In _draft.Pieces
            If piece.Kind <> "Feature" OrElse piece.Code = "" Then Continue For
            Using brush As New SolidBrush(Theme.ActiveFill)
                g.FillRectangle(brush, 16, y, Width - 32, 22)
            End Using
            TextRenderer.DrawText(g, piece.Code, Theme.BodyStrong, New Rectangle(20, y, Width - 40, 22), Theme.Primary, TextFormatFlags.VerticalCenter)
            y += 26
            If y > Height - 8 Then Exit For
        Next
    End Sub
End Class
