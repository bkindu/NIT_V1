Imports System.Drawing
Imports System.Globalization
Imports System.Reflection
Imports System.Windows.Forms

''' <summary>Match Making result. Every value is copied from the stored report.</summary>
Public Class MatchMakingDashboardView
    Inherits UserControl
    Implements IPrintableView

    Private ReadOnly _sheet As MatchSheet
    Private Shared _logo As Image
    Private Shared ReadOnly AdjustedBar As Color = Color.FromArgb(11, 122, 98)
    Private Shared ReadOnly FemaleInk As Color = Color.FromArgb(194, 59, 122)

    ''' <summary>Raised when Print should open the stored Match Making report.</summary>
    Public Event PrintRequested(kind As String)

    ''' <summary>Raised when the legacy Text Ganit window should show this report.</summary>
    Public Event LegacyTextRequested(kind As String)

    ''' <summary>Raised when the user returns to Match Making entry.</summary>
    Public Event EditRequested()

    Public ReadOnly Property PrintableKind As String Implements IPrintableView.PrintableKind
        Get
            Return If(ReportShelf.HasText("MATCH_MAKING"), "MATCH_MAKING", "")
        End Get
    End Property

    Public Function PreparePrintKind() As String Implements IPrintableView.PreparePrintKind
        Return PrintableKind
    End Function

    ''' <summary>Creates the dashboard from the report the calculation already wrote.</summary>
    Public Sub New(reportText As String)
        _sheet = MatchReport.Read(If(reportText, ""))
        Dock = DockStyle.Fill
        BackColor = Theme.Window
        Build()
    End Sub

    Private Sub Build()
        SuspendLayout()
        Dim scroll As New Panel With {.Dock = DockStyle.Fill, .AutoScroll = True, .BackColor = Theme.Window}
        Dim stack As New TableLayoutPanel With {
            .ColumnCount = 1,
            .AutoSize = True,
            .AutoSizeMode = AutoSizeMode.GrowAndShrink,
            .Dock = DockStyle.Top,
            .BackColor = Theme.Window,
            .Padding = New Padding(16, 8, 16, 12)
        }
        stack.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        stack.Controls.Add(Header())
        stack.Controls.Add(Summary())
        stack.Controls.Add(Profiles())
        stack.Controls.Add(Charts())
        stack.Controls.Add(Breakdown())
        stack.Controls.Add(Actions())
        AddHandler scroll.Resize, Sub() stack.Width = scroll.ClientSize.Width
        scroll.Controls.Add(stack)
        Controls.Add(scroll)
        ResumeLayout(True)
    End Sub

    Private Function Header() As Control
        Dim bar As New DashboardPageHeader("Match Making", CoupleLine(), ReportShelf.HasText("MATCH_MAKING"))
        AddHandler bar.BackRequested, Sub() RaiseEvent EditRequested()
        AddHandler bar.ExportRequested, AddressOf OpenReport
        AddHandler bar.PrintClicked, AddressOf OpenReport
        bar.Margin = New Padding(0, 0, 0, 8)
        Return bar
    End Function

    Private Function CoupleLine() As String
        If _sheet.MaleName = "" AndAlso _sheet.FemaleName = "" Then Return "Stored Match Making report"
        Return Shown(_sheet.MaleName) & "   ·   " & Shown(_sheet.FemaleName)
    End Function

    Private Function Summary() As Control
        Dim row As New TableLayoutPanel With {.Dock = DockStyle.Top, .Height = 118, .ColumnCount = 4, .BackColor = Theme.Window, .Margin = New Padding(0, 0, 0, 8)}
        Dim index As Integer
        For index = 0 To 3
            row.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25))
        Next
        row.Controls.Add(Stat("ASHTAKOOT MILAN", ScoreLine(_sheet.GunGeneral), ConclusionText(), ConclusionColor()), 0, 0)
        row.Controls.Add(Stat("AFTER CANCELLATIONS", ScoreLine(_sheet.GunCancelled), "Considering cancellations", Theme.TextMuted), 1, 0)
        row.Controls.Add(Stat("MALE", BirthLine(_sheet.MaleDate, _sheet.MaleTime), Shown(_sheet.MalePlace), Theme.Primary), 2, 0)
        row.Controls.Add(Stat("FEMALE", BirthLine(_sheet.FemaleDate, _sheet.FemaleTime), Shown(_sheet.FemalePlace), FemaleInk), 3, 0)
        Return row
    End Function

    Private Function ScoreLine(score As String) As String
        If score = "" Then Return "not in this report"
        If _sheet.GunScale = "" Then Return score
        Return score & " / " & _sheet.GunScale
    End Function

    Private Function BirthLine(born As String, time As String) As String
        If born = "" AndAlso time = "" Then Return "not in this report"
        If time = "" Then Return born
        If born = "" Then Return time
        Return born & "   ·   " & time
    End Function

    Private Function ConclusionText() As String
        Dim word = ShortConclusion()
        If word <> "" Then Return word
        If _sheet.Summary <> "" Then Return _sheet.Summary
        Return "not in this report"
    End Function

    Private Function ConclusionColor() As Color
        Dim word = ShortConclusion()
        If word = "not suitable" Then Return Theme.Error
        If word = "suitable" OrElse word = "excellent" Then Return AdjustedBar
        Return Theme.TextMuted
    End Function

    Private Function ShortConclusion() As String
        Dim text = _sheet.Summary
        If text.IndexOf("not suitable", StringComparison.OrdinalIgnoreCase) >= 0 Then Return "not suitable"
        If text.IndexOf("marginal", StringComparison.OrdinalIgnoreCase) >= 0 Then Return "MARGINAL"
        If text.IndexOf("excellent", StringComparison.OrdinalIgnoreCase) >= 0 Then Return "excellent"
        If text.IndexOf("suitable", StringComparison.OrdinalIgnoreCase) >= 0 Then Return "suitable"
        Return ""
    End Function

    Private Function Profiles() As Control
        Dim row As New TableLayoutPanel With {.Dock = DockStyle.Top, .AutoSize = True, .AutoSizeMode = AutoSizeMode.GrowAndShrink, .ColumnCount = 2, .BackColor = Theme.Window, .Margin = New Padding(0, 0, 0, 8)}
        row.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50))
        row.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50))
        row.Controls.Add(Person("Male Kundli Particulars", "MALE", _sheet.MaleName, True, Theme.Primary), 0, 0)
        row.Controls.Add(Person("Female Kundli Particulars", "FEMALE", _sheet.FemaleName, False, FemaleInk), 1, 0)
        Return row
    End Function

    Private Function Person(title As String, role As String, name As String, male As Boolean, ink As Color) As Control
        Dim shell = Frame(New Padding(0, 0, 8, 0), False)
        Dim card = DirectCast(shell.Controls(0), Panel)
        Dim head As New Label With {.Text = title, .Font = Theme.CardTitle, .ForeColor = Theme.TextPrimary, .AutoSize = True, .Dock = DockStyle.Top}
        Dim who As New Label With {.Text = role & "    " & Shown(name), .Font = Theme.BodyStrong, .ForeColor = ink, .AutoSize = True, .Dock = DockStyle.Top, .Padding = New Padding(0, 2, 0, 8)}
        Dim grid As New TableLayoutPanel With {.Dock = DockStyle.Top, .AutoSize = True, .ColumnCount = 4, .BackColor = Theme.Card}
        grid.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 22))
        grid.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 28))
        grid.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 22))
        grid.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 28))
        Dim facts = PersonFacts(male)
        Dim slot = 0
        Dim fact As KeyValuePair(Of String, String)
        For Each fact In facts
            Dim column = (slot Mod 2) * 2
            Dim rowIndex = slot \ 2
            grid.Controls.Add(Cell(fact.Key, True), column, rowIndex)
            grid.Controls.Add(Cell(fact.Value, False), column + 1, rowIndex)
            slot += 1
        Next
        card.Controls.Add(grid)
        card.Controls.Add(who)
        card.Controls.Add(head)
        Return shell
    End Function

    Private Function PersonFacts(male As Boolean) As List(Of KeyValuePair(Of String, String))
        Dim list As New List(Of KeyValuePair(Of String, String))()
        If _sheet.Facts.Count = 0 Then
            list.Add(Pair("DATE OF BIRTH", If(male, _sheet.MaleDate, _sheet.FemaleDate)))
            list.Add(Pair("TIME OF BIRTH", If(male, _sheet.MaleTime, _sheet.FemaleTime)))
            list.Add(Pair("PLACE OF BIRTH", If(male, _sheet.MalePlace, _sheet.FemalePlace)))
            Return list
        End If
        Dim fact As MatchFact
        For Each fact In _sheet.Facts
            list.Add(Pair(fact.Label, If(male, fact.Male, fact.Female)))
        Next
        Return list
    End Function

    Private Shared Function Pair(label As String, value As String) As KeyValuePair(Of String, String)
        Return New KeyValuePair(Of String, String)(label, Shown(value))
    End Function

    Private Function Charts() As Control
        Dim row As New TableLayoutPanel With {.Dock = DockStyle.Top, .Height = 520, .ColumnCount = 3, .BackColor = Theme.Window, .Margin = New Padding(0, 0, 0, 8)}
        row.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 36))
        row.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 36))
        row.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 28))
        row.Controls.Add(ChartCard("Male Janam Kundli", "BOYs JANAM KUNDALI", _sheet.BoyChart), 0, 0)
        row.Controls.Add(ChartCard("Female Janam Kundli", "GIRLs JANAM KUNDALI", _sheet.GirlChart), 1, 0)
        row.Controls.Add(GunaCard(), 2, 0)
        Return row
    End Function

    Private Function ChartCard(title As String, sourceTitle As String, chart As String) As Control
        Dim shell = Frame(New Padding(0, 0, 8, 0), True)
        Dim card = DirectCast(shell.Controls(0), Panel)
        Dim head As New Label With {.Text = title, .Font = Theme.CardTitle, .ForeColor = Theme.TextPrimary, .AutoSize = True, .Dock = DockStyle.Top}
        Dim source As New Label With {.Text = sourceTitle, .Font = Theme.Small, .ForeColor = Theme.TextMuted, .AutoSize = True, .Dock = DockStyle.Top}
        Dim tools As New FlowLayoutPanel With {.Dock = DockStyle.Top, .Height = 36, .FlowDirection = FlowDirection.LeftToRight, .WrapContents = False, .BackColor = Theme.Card}
        Dim enlarge = Command("Enlarge", ButtonRole.Secondary, 96)
        Dim sourceButton = Command("Source text", ButtonRole.Secondary, 110)
        enlarge.Height = 28
        sourceButton.Height = 28
        enlarge.Enabled = chart <> ""
        sourceButton.Enabled = chart <> ""
        AddHandler enlarge.Click, Sub() OpenChart(title, chart, True)
        AddHandler sourceButton.Click, Sub() OpenChart(sourceTitle, chart, False)
        tools.Controls.Add(enlarge)
        tools.Controls.Add(sourceButton)
        Dim diagram = KundliDiagram.Read(chart)
        If Not diagram.Found AndAlso chart <> "" Then
            Dim box As New TextBox With {
                .Dock = DockStyle.Fill,
                .Multiline = True,
                .ReadOnly = True,
                .WordWrap = False,
                .ScrollBars = ScrollBars.Both,
                .Font = Theme.Mono,
                .Text = chart,
                .BorderStyle = BorderStyle.None,
                .BackColor = Theme.Card
            }
            card.Controls.Add(box)
        Else
            Dim drawn As New NorthKundli With {.Dock = DockStyle.Fill, .MinimumSize = New Size(280, 280), .AccessibleName = title}
            drawn.Apply(diagram)
            card.Controls.Add(drawn)
        End If
        card.Controls.Add(tools)
        card.Controls.Add(source)
        card.Controls.Add(head)
        Return shell
    End Function

    Private Function GunaCard() As Control
        Dim shell = Frame(New Padding(8, 0, 0, 0), True)
        Dim card = DirectCast(shell.Controls(0), Panel)
        Dim title As New Label With {.Text = "ASHTAKOOT GUNA MATCHING", .Font = Theme.CardTitle, .ForeColor = Theme.TextPrimary, .AutoSize = True, .Dock = DockStyle.Top}
        Dim general As New Meter With {.Dock = DockStyle.Top, .Height = 58, .Caption = "General", .Score = _sheet.GunGeneral, .MaximumText = _sheet.GunScale, .Bar = Theme.Primary}
        Dim cancelled As New Meter With {.Dock = DockStyle.Top, .Height = 58, .Caption = "Considering cancellations", .Score = _sheet.GunCancelled, .MaximumText = _sheet.GunScale, .Bar = AdjustedBar}
        Dim legend As New Label With {
            .Text = "Blue is the printed general total. Green is the printed total after cancellations. The scale is the maximum printed on the GUN YOGA line.",
            .Font = Theme.Small,
            .ForeColor = Theme.TextMuted,
            .Dock = DockStyle.Top,
            .AutoSize = True,
            .MaximumSize = New Size(360, 0),
            .Padding = New Padding(0, 8, 0, 0)
        }
        Dim sentence As New Label With {
            .Text = If(_sheet.Summary = "", "The compatibility sentence is not in this report.", _sheet.Summary),
            .Font = Theme.Body,
            .ForeColor = Theme.TextPrimary,
            .Dock = DockStyle.Top,
            .AutoSize = True,
            .MaximumSize = New Size(360, 0),
            .Padding = New Padding(0, 10, 0, 0)
        }
        Dim see As New LinkLabel With {.Text = "See full report", .Dock = DockStyle.Top, .AutoSize = True, .Padding = New Padding(0, 12, 0, 0), .LinkColor = Theme.Primary}
        AddHandler see.LinkClicked, Sub() OpenReport(Me, EventArgs.Empty)
        card.Controls.Add(see)
        card.Controls.Add(sentence)
        card.Controls.Add(legend)
        card.Controls.Add(cancelled)
        card.Controls.Add(general)
        card.Controls.Add(title)
        Return shell
    End Function

    Private Function Breakdown() As Control
        Dim row As New TableLayoutPanel With {.Dock = DockStyle.Top, .AutoSize = True, .AutoSizeMode = AutoSizeMode.GrowAndShrink, .ColumnCount = 2, .BackColor = Theme.Window, .Margin = New Padding(0, 0, 0, 8)}
        row.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 68))
        row.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 32))
        row.Controls.Add(KootCard(), 0, 0)
        row.Controls.Add(Findings(), 1, 0)
        Return row
    End Function

    Private Function KootCard() As Control
        Dim shell = Frame(New Padding(0, 0, 8, 0), False)
        Dim card = DirectCast(shell.Controls(0), Panel)
        Dim title As New Label With {.Text = "KOOT BY KOOT BREAKDOWN", .Font = Theme.CardTitle, .ForeColor = Theme.TextPrimary, .AutoSize = True, .Dock = DockStyle.Top}
        If _sheet.Koots.Count = 0 Then
            Dim missing As New Label With {.Text = "The Ashta Koot table is not in this report.", .Font = Theme.Body, .ForeColor = Theme.TextMuted, .AutoSize = True, .Dock = DockStyle.Top, .Padding = New Padding(0, 8, 0, 0)}
            card.Controls.Add(missing)
            card.Controls.Add(title)
            Return shell
        End If
        Dim note As New Label With {
            .Text = "A tinted row is one whose printed general value and printed cancellation value are not the same. Scores are the printed numbers.",
            .Font = Theme.Small,
            .ForeColor = Theme.TextMuted,
            .AutoSize = True,
            .Dock = DockStyle.Top,
            .Padding = New Padding(0, 6, 0, 4)
        }
        Dim grid As New TableLayoutPanel With {.Dock = DockStyle.Top, .AutoSize = True, .ColumnCount = 8, .BackColor = Theme.Card, .Padding = New Padding(0, 4, 0, 0)}
        Dim widths = {16, 13, 13, 10, 14, 8, 10, 16}
        Dim width As Integer
        For Each width In widths
            grid.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, width))
        Next
        Dim headers = {"KOOT", "MALE", "FEMALE", "GENERAL", "AFTER CANC.", "DOSHA GUN", "DOSHA", "AREA OF LIFE"}
        Dim column As Integer
        For column = 0 To headers.Length - 1
            grid.Controls.Add(Cell(headers(column), True), column, 0)
        Next
        Dim rowIndex = 1
        Dim koot As MatchKoot
        For Each koot In _sheet.Koots
            Dim changed = koot.General <> koot.Considering
            grid.Controls.Add(Cell(koot.Name, False, changed), 0, rowIndex)
            grid.Controls.Add(Cell(Shown(koot.Male), False, changed), 1, rowIndex)
            grid.Controls.Add(Cell(Shown(koot.Female), False, changed), 2, rowIndex)
            grid.Controls.Add(Cell(Shown(koot.General), False, changed), 3, rowIndex)
            grid.Controls.Add(Cell(Shown(koot.Considering), False, changed), 4, rowIndex)
            grid.Controls.Add(Cell(Shown(koot.DoshaGun), False, changed), 5, rowIndex)
            Dim dosha = DirectCast(Cell(Shown(koot.Dosha), False, changed), Label)
            If String.Equals(koot.Dosha, "Yes", StringComparison.OrdinalIgnoreCase) Then dosha.ForeColor = Theme.Error
            grid.Controls.Add(dosha, 6, rowIndex)
            grid.Controls.Add(Cell(Shown(koot.Area), False, changed), 7, rowIndex)
            rowIndex += 1
        Next
        If _sheet.GunGeneral <> "" Then
            Dim total = "GUN YOGA: " & _sheet.GunGeneral
            If _sheet.GunCancelled <> "" Then total &= "    " & _sheet.GunCancelled
            If _sheet.GunScale <> "" Then total &= "    " & _sheet.GunScale
            Dim yoga As New Label With {.Text = total, .Font = Theme.BodyStrong, .ForeColor = Theme.TextPrimary, .AutoSize = True, .Dock = DockStyle.Top, .Padding = New Padding(0, 8, 0, 0)}
            card.Controls.Add(yoga)
        End If
        card.Controls.Add(grid)
        card.Controls.Add(note)
        card.Controls.Add(title)
        Return shell
    End Function

    Private Function Findings() As Control
        Dim shell = Frame(New Padding(8, 0, 0, 0), False)
        Dim card = DirectCast(shell.Controls(0), Panel)
        Dim title As New Label With {.Text = "OTHER ESSENTIAL PARTICULARS", .Font = Theme.CardTitle, .ForeColor = Theme.TextPrimary, .AutoSize = True, .Dock = DockStyle.Top}
        Dim body As New Label With {.Text = FindingText(), .Font = Theme.Body, .ForeColor = Theme.TextPrimary, .Dock = DockStyle.Top, .AutoSize = True, .MaximumSize = New Size(420, 0), .Padding = New Padding(0, 8, 0, 0)}
        Dim see As New LinkLabel With {.Text = "See full report", .Dock = DockStyle.Top, .AutoSize = True, .Padding = New Padding(0, 8, 0, 0), .LinkColor = Theme.Primary}
        AddHandler see.LinkClicked, Sub() OpenReport(Me, EventArgs.Empty)
        card.Controls.Add(see)
        card.Controls.Add(body)
        card.Controls.Add(title)
        Return shell
    End Function

    Private Function FindingText() As String
        If _sheet.Findings.Count = 0 Then Return "The final-report pairs are not in this report." & vbCrLf & vbCrLf & "Manglik wording, norms, and cancellations stay in the full report."
        Dim text = ""
        Dim item As MatchFinding
        For Each item In _sheet.Findings
            text &= item.Label & vbCrLf & item.Value & vbCrLf & vbCrLf
        Next
        text &= "Manglik wording, norms, and cancellations stay in the full report."
        Return text.TrimEnd()
    End Function

    Private Function Actions() As Control
        Dim row As New FlowLayoutPanel With {.Dock = DockStyle.Top, .Height = 52, .FlowDirection = FlowDirection.RightToLeft, .WrapContents = False, .BackColor = Theme.Window, .Padding = New Padding(0, 8, 0, 0)}
        Dim printButton = Command("Print Full Report", ButtonRole.Primary, 168)
        Dim edit = Command("Edit Match Details", ButtonRole.Secondary, 170)
        printButton.Margin = New Padding(8, 0, 0, 0)
        edit.Margin = New Padding(8, 0, 0, 0)
        AddHandler printButton.Click, AddressOf OpenReport
        AddHandler edit.Click, Sub() RaiseEvent EditRequested()
        row.Controls.Add(printButton)
        row.Controls.Add(edit)
        Return row
    End Function

    Private Sub OpenReport(sender As Object, e As EventArgs)
        RaiseEvent PrintRequested("MATCH_MAKING")
    End Sub

    Private Sub OpenChart(title As String, chart As String, drawn As Boolean)
        Dim face As Font = Nothing
        Using form As New Form With {.Text = title, .StartPosition = FormStartPosition.CenterParent, .Size = New Size(760, 780), .BackColor = Theme.Window}
            If drawn Then
                Dim board As New NorthKundli With {.Dock = DockStyle.Fill}
                board.Apply(KundliDiagram.Read(chart))
                If board.Found Then
                    form.Controls.Add(board)
                Else
                    drawn = False
                End If
            End If
            If Not drawn Then
                face = New Font("Courier New", 9.0F)
                Dim box As New TextBox With {
                    .Dock = DockStyle.Fill,
                    .Multiline = True,
                    .ReadOnly = True,
                    .WordWrap = False,
                    .ScrollBars = ScrollBars.Both,
                    .Font = face,
                    .Text = chart,
                    .BackColor = Theme.Card
                }
                form.Controls.Add(box)
            End If
            Dim owner = FindForm()
            If owner Is Nothing Then form.ShowDialog() Else form.ShowDialog(owner)
        End Using
        If face IsNot Nothing Then face.Dispose()
    End Sub

    Private Shared Function Command(caption As String, role As ButtonRole, width As Integer) As ModernButton
        Dim button As New ModernButton With {.Text = caption, .Role = role, .Width = width, .Height = 34}
        button.Enabled = caption = "Edit Match Details" OrElse ReportShelf.HasText("MATCH_MAKING")
        Return button
    End Function

    Private Shared Function Frame(margin As Padding, fill As Boolean) As Panel
        Dim border As New Panel With {.BackColor = Theme.CardBorder, .Margin = margin, .Padding = New Padding(1)}
        Dim inner As New Panel With {.BackColor = Theme.Card, .Padding = New Padding(12)}
        If fill Then
            border.Dock = DockStyle.Fill
            inner.Dock = DockStyle.Fill
        Else
            border.Dock = DockStyle.Top
            border.AutoSize = True
            border.AutoSizeMode = AutoSizeMode.GrowAndShrink
            inner.Dock = DockStyle.Top
            inner.AutoSize = True
            inner.AutoSizeMode = AutoSizeMode.GrowAndShrink
        End If
        border.Controls.Add(inner)
        Return border
    End Function

    Private Shared Function Stat(caption As String, value As String, detail As String, detailInk As Color) As Control
        Dim shell = Frame(New Padding(0, 0, 8, 0), True)
        Dim card = DirectCast(shell.Controls(0), Panel)
        Dim head As New Label With {.Text = caption, .Font = Theme.Small, .ForeColor = Theme.TextMuted, .AutoSize = True, .Dock = DockStyle.Top}
        Dim body As New Label With {.Text = value, .Font = Theme.CardTitle, .ForeColor = Theme.TextPrimary, .AutoSize = True, .Dock = DockStyle.Top, .Padding = New Padding(0, 6, 0, 0)}
        Dim note As New Label With {.Text = detail, .Font = Theme.Small, .ForeColor = detailInk, .AutoSize = True, .Dock = DockStyle.Top, .MaximumSize = New Size(280, 0)}
        card.Controls.Add(note)
        card.Controls.Add(body)
        card.Controls.Add(head)
        Return shell
    End Function

    Private Shared Function Cell(text As String, header As Boolean, Optional tint As Boolean = False) As Control
        Return New Label With {
            .Text = text,
            .AutoSize = True,
            .Dock = DockStyle.Fill,
            .Font = If(header, Theme.BodyStrong, Theme.Small),
            .ForeColor = If(header, Theme.White, Theme.TextPrimary),
            .BackColor = If(header, Theme.Primary, If(tint, Theme.InfoFill, Theme.Card)),
            .Margin = New Padding(1),
            .Padding = New Padding(2, 4, 4, 4)
        }
    End Function

    Private Shared Function Shown(value As String) As String
        If value Is Nothing OrElse value = "" Then Return "not in this report"
        Return value
    End Function

    Private Shared Function Logo() As Image
        If _logo IsNot Nothing Then Return _logo
        Dim stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("Nirmala.Ui.NirmalaAstrologyLogoNew.png")
        If stream Is Nothing Then Return BrandMark.Logo
        Using stream
            Using source = Image.FromStream(stream)
                _logo = New Bitmap(source)
            End Using
        End Using
        Return _logo
    End Function

    Private NotInheritable Class Meter
        Inherits Control

        Public Property Caption As String = ""
        Public Property Score As String = ""
        Public Property MaximumText As String = ""
        Public Property Bar As Color = Theme.Primary

        Public Sub New()
            SetStyle(ControlStyles.AllPaintingInWmPaint Or ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw Or ControlStyles.UserPaint, True)
            Height = 58
            BackColor = Theme.Card
        End Sub

        Protected Overrides Sub OnPaint(e As PaintEventArgs)
            Dim g = e.Graphics
            Theme.Quality(g)
            g.Clear(Theme.Card)
            TextRenderer.DrawText(g, Caption, Theme.Small, New Rectangle(0, 0, Width, 16), Theme.TextMuted, TextFormatFlags.Left Or TextFormatFlags.EndEllipsis)
            Dim label = If(Score = "", "not in this report", If(MaximumText = "", Score, Score & " / " & MaximumText))
            TextRenderer.DrawText(g, label, Theme.BodyStrong, New Rectangle(0, 16, Width, 18), Theme.TextPrimary, TextFormatFlags.Left Or TextFormatFlags.EndEllipsis)
            Dim track As New Rectangle(0, 40, Math.Max(1, Width - 2), 8)
            Using brush As New SolidBrush(Theme.InfoFill)
                g.FillRectangle(brush, track)
            End Using
            Dim ratio = Portion(Score, MaximumText)
            If ratio > 0 Then
                Using brush As New SolidBrush(Bar)
                    g.FillRectangle(brush, track.X, track.Y, Math.Max(2, CInt(track.Width * ratio)), track.Height)
                End Using
            End If
        End Sub

        Private Shared Function Portion(score As String, scale As String) As Double
            Dim value As Double
            Dim max As Double
            If Not Double.TryParse(score, NumberStyles.Float, CultureInfo.InvariantCulture, value) Then Return 0
            If Not Double.TryParse(scale, NumberStyles.Float, CultureInfo.InvariantCulture, max) Then Return 0
            If max <= 0 OrElse value <= 0 Then Return 0
            If value >= max Then Return 1
            Return value / max
        End Function
    End Class
End Class
