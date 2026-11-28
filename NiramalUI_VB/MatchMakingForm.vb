\xEF\xBB\xBFImports System.Drawing
Imports System.Windows.Forms

Public Class MatchMakingForm
    Inherits ThemedForm

    Private ReadOnly boy As PersonCard
    Private ReadOnly girl As PersonCard

    Private Shared ReadOnly Sample As Place() = {
        New Place("PATIALA, INDIA", "30.19, 76.25, 5.3 N"),
        New Place("ROPAR, INDIA", "30.57, 76.32, 5.3 N"),
        New Place("FRANKFURT, W.GERMANY", "50.06, 8.4"),
        New Place("ADEN, YEMEN", "12.45, 45.04, 3 N"),
        New Place("BELGRADE, YUGOSLAVIA", "44.5, 20.3"),
        New Place("BOCOLOD, PHILIPPINES", "14.3, 121.3"),
        New Place("CHIRAWA, INDIA", "28.06, 75.25, 5.3 N"),
        New Place("ROMFORD, UK", "51.34, -0.11")}

    Public Sub New()
        Me.Text = "Niramal V2 " & ChrW(8212) & " Match Making"
        Me.ClientSize = New Size(1280, 800)

        ' ── sidebar ──
        Dim side As New Sidebar()
        side.Group("Horoscope")
        side.Item("Detailed Horoscope", ChrW(&H25CE))
        side.Item("Medium Horoscope", ChrW(&H25D4))
        side.Item("Kundli", ChrW(&H25A6))
        side.Item("Varsh Phal", ChrW(&H21BB))
        side.Item("Match Making", ChrW(&H2665), True)
        side.Item("Prashan Kundli", "?")
        side.Item("Muhurat", ChrW(&H25A4))
        side.Group("Other tools")
        Dim tools As String() = {"Numerology", "Palmistry", "Lal Kitab", "Bio-Rhythms", "Graphology", "Research", "Search Record"}
        Dim glyphs As String() = {"#", ChrW(&H270B), ChrW(&H2756), ChrW(&H223F), ChrW(&H270E), ChrW(&H2630), ChrW(&H2315)}
        For i As Integer = 0 To tools.Length - 1
            side.Item(tools(i), glyphs(i))
        Next
        AddHandler side.ItemClicked, AddressOf OnNavClicked

        ' ── cards ──
        boy = New PersonCard("Boy's birth details", ChrW(&H2642), Theme.Primary, Theme.PrimarySoft, False)
        boy.Dock = DockStyle.Fill
        boy.Margin = New Padding(0, 0, 10, 0)
        girl = New PersonCard("Girl's birth details", ChrW(&H2640), Theme.Rose, Theme.RoseSoft, True)
        girl.Dock = DockStyle.Fill
        girl.Margin = New Padding(10, 0, 0, 0)
        boy.PlaceBox.Places.AddRange(Sample)
        girl.PlaceBox.Places.AddRange(Sample)
        boy.PlaceBox.SetPlace(Sample(0))
        girl.PlaceBox.SetPlace(Sample(1))
        girl.Dob.Text = "19.02.1985"
        girl.Time.Text = "15.45"
        girl.Meridiem.SelectedIndex = 1
        AddHandler boy.AddPlace, AddressOf OnAddPlace
        AddHandler girl.AddPlace, AddressOf OnAddPlace

        Dim cards As New TableLayoutPanel()
        cards.Dock = DockStyle.Fill
        cards.ColumnCount = 2
        cards.Margin = Padding.Empty
        cards.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50))
        cards.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50))
        cards.Controls.Add(boy, 0, 0)
        cards.Controls.Add(girl, 1, 0)

        ' ── header ──
        Dim titles As New FlowLayoutPanel()
        titles.FlowDirection = FlowDirection.TopDown
        titles.AutoSize = True
        titles.WrapContents = False
        titles.Margin = Padding.Empty
        titles.Controls.Add(New Label() With {.Text = "Match Making", .Font = Theme.Title, .AutoSize = True})
        titles.Controls.Add(New Label() With {.Text = "Enter birth details for both people to compare their charts.", .ForeColor = Theme.Muted, .AutoSize = True})
        Dim swap As New RoundButton()
        swap.Kind = BtnKind.Secondary
        swap.Text = ChrW(&H21C4) & "  Swap people"
        swap.Size = New Size(150, 40)
        swap.Anchor = AnchorStyles.Right Or AnchorStyles.Top
        AddHandler swap.Click, AddressOf OnSwap
        Dim header As New TableLayoutPanel()
        header.Dock = DockStyle.Fill
        header.ColumnCount = 2
        header.Margin = Padding.Empty
        header.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        header.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        header.Controls.Add(titles, 0, 0)
        header.Controls.Add(swap, 1, 0)

        ' ── options ──
        Dim opts As New Card()
        opts.Dock = DockStyle.Fill
        opts.Margin = New Padding(0, 20, 0, 0)
        opts.Padding = New Padding(24, 0, 24, 0)
        Dim flow As New FlowLayoutPanel()
        flow.Dock = DockStyle.Fill
        flow.WrapContents = False
        flow.BackColor = Theme.Surface
        flow.Padding = New Padding(0, 22, 0, 0)
        For Each t As String In New String() {"Data", "Show title etc.", "Muhuratas", "Muhurat without"}
            Dim sw As New ToggleSwitch()
            sw.Text = t
            sw.Margin = New Padding(0, 0, 24, 0)
            flow.Controls.Add(sw)
        Next
        Dim lang As New Label()
        lang.Text = "Report language"
        lang.AutoSize = True
        lang.ForeColor = Theme.Muted
        lang.Margin = New Padding(24, 6, 10, 0)
        flow.Controls.Add(lang)
        Dim seg As New SegmentedControl()
        seg.Items = New String() {ChrW(&H939) & ChrW(&H93F) & ChrW(&H928) & ChrW(&H94D) & ChrW(&H926) & ChrW(&H940), "Punjabi", "English"}
        seg.SelectedIndex = 2
        seg.Size = New Size(270, 36)
        seg.Margin = New Padding(0, -4, 0, 0)
        flow.Controls.Add(seg)
        opts.Controls.Add(flow)

        ' ── page layout ──
        Dim page As New TableLayoutPanel()
        page.Dock = DockStyle.Top
        page.AutoSize = True
        page.ColumnCount = 1
        page.BackColor = Theme.Bg
        page.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        page.RowStyles.Add(New RowStyle(SizeType.Absolute, 84))
        page.RowStyles.Add(New RowStyle(SizeType.Absolute, 500))
        page.RowStyles.Add(New RowStyle(SizeType.Absolute, 106))
        page.Controls.Add(header, 0, 0)
        page.Controls.Add(cards, 0, 1)
        page.Controls.Add(opts, 0, 2)

        Dim content As New Panel()
        content.Dock = DockStyle.Fill
        content.AutoScroll = True
        content.Padding = New Padding(32, 24, 32, 16)
        content.BackColor = Theme.Bg
        content.Controls.Add(page)

        ' ── bottom action bar ──
        Dim bar As New Panel()
        bar.Dock = DockStyle.Bottom
        bar.Height = 68
        bar.BackColor = Theme.Surface
        bar.Padding = New Padding(32, 14, 32, 14)
        AddHandler bar.Paint, Sub(s As Object, e As PaintEventArgs)
                                  Using p As New Pen(Theme.Line)
                                      e.Graphics.DrawLine(p, 0, 0, bar.Width, 0)
                                  End Using
                              End Sub

        Dim left As New FlowLayoutPanel()
        left.Dock = DockStyle.Left
        left.AutoSize = True
        left.WrapContents = False
        Dim restore As New RoundButton()
        restore.Kind = BtnKind.Secondary
        restore.Text = ChrW(&H21BA) & "  Restore previous entries"
        restore.Size = New Size(210, 40)
        Dim clear As New RoundButton()
        clear.Kind = BtnKind.Secondary
        clear.Text = "Clear form"
        clear.Size = New Size(110, 40)
        AddHandler restore.Click, AddressOf OnRestore
        AddHandler clear.Click, AddressOf OnClear
        left.Controls.Add(restore)
        left.Controls.Add(clear)

        Dim right As New FlowLayoutPanel()
        right.Dock = DockStyle.Right
        right.AutoSize = True
        right.WrapContents = False
        right.FlowDirection = FlowDirection.RightToLeft
        Dim create As New RoundButton()
        create.Kind = BtnKind.Primary
        create.Text = "Create match report"
        create.Size = New Size(210, 40)
        Dim exitBtn As New RoundButton()
        exitBtn.Kind = BtnKind.Secondary
        exitBtn.Text = "Exit"
        exitBtn.Size = New Size(90, 40)
        AddHandler create.Click, AddressOf OnCreate
        AddHandler exitBtn.Click, AddressOf OnExit
        right.Controls.Add(create)
        right.Controls.Add(exitBtn)

        bar.Controls.Add(left)
        bar.Controls.Add(right)

        Me.AcceptButton = create
        Me.CancelButton = exitBtn

        ' Fill first, then Bottom, then Left -> correct dock order
        Me.Controls.Add(content)
        Me.Controls.Add(bar)
        Me.Controls.Add(side)
    End Sub

    Private Sub OnNavClicked(name As String)
        Toast.Show(Me, "Open " & ChrW(8220) & name & ChrW(8221) & " - hook your existing form here")
    End Sub

    Private Sub OnAddPlace(sender As Object, e As EventArgs)
        Toast.Show(Me, "Hook your existing Add place dialog here")
    End Sub

    Private Sub OnRestore(sender As Object, e As EventArgs)
        Toast.Show(Me, "Previous entries restored")
    End Sub

    Private Sub OnExit(sender As Object, e As EventArgs)
        Me.Close()
    End Sub

    Private Sub OnSwap(sender As Object, e As EventArgs)
        Dim s As String
        s = boy.NameBox.Text : boy.NameBox.Text = girl.NameBox.Text : girl.NameBox.Text = s
        s = boy.Dob.Text : boy.Dob.Text = girl.Dob.Text : girl.Dob.Text = s
        s = boy.Time.Text : boy.Time.Text = girl.Time.Text : girl.Time.Text = s
        Dim m As Integer = boy.Meridiem.SelectedIndex
        boy.Meridiem.SelectedIndex = girl.Meridiem.SelectedIndex
        girl.Meridiem.SelectedIndex = m
        Dim p As Place = boy.PlaceBox.Selected
        boy.PlaceBox.SetPlace(girl.PlaceBox.Selected)
        girl.PlaceBox.SetPlace(p)
        Toast.Show(Me, "Details swapped")
    End Sub

    Private Sub OnClear(sender As Object, e As EventArgs)
        For Each c As PersonCard In New PersonCard() {boy, girl}
            c.NameBox.Text = ""
            c.Dob.Text = ""
            c.Time.Text = ""
        Next
        Toast.Show(Me, "Form cleared")
    End Sub

    Private Sub OnCreate(sender As Object, e As EventArgs)
        Dim a As Boolean = boy.IsValid()
        Dim b As Boolean = girl.IsValid()
        If Not (a AndAlso b) Then
            Toast.Show(Me, "Please fix the highlighted fields", True)
            Return
        End If
        ' TODO: call your existing match-making logic here, reading values from boy.* and girl.*
        Toast.Show(Me, "Creating match report...")
    End Sub
End Class
