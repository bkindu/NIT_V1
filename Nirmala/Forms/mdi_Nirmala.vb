' VB6: mdi_Nirmala. Hosts aData_Entry. The sidebar only clicks the existing choice buttons.

Public Class mdi_Nirmala
    Inherits ThemedForm

    Private ReadOnly Nav As New Panel
    Private ReadOnly Host As New Panel
    Private ReadOnly Status As New Panel
    Private ReadOnly NavButtons As New List(Of Button)

    Public Sub New()
        IsMdiContainer = True
        Text = "Niraml V2 — Astrology Software"
        StartPosition = FormStartPosition.CenterScreen
        Size = New Size(1280, 800)
        WindowState = FormWindowState.Maximized
        BackColor = Theme.Bg
    End Sub

    Private Sub mdi_Nirmala_Load(sender As Object, e As EventArgs) Handles Me.Load
        modTheme.ApplyTheme(Me)
        BuildSidebar()
        Host.Dock = DockStyle.Fill
        Host.BackColor = Theme.Bg
        Controls.Add(Host)
        BuildStatus()
        LiftChrome()
        Dim child As New aData_Entry()
        child.Show()
        MarkActive()
    End Sub

    Private Sub BuildSidebar()
        Nav.Dock = DockStyle.Left
        Nav.Width = 230
        Nav.BackColor = Theme.Side
        Nav.Padding = New Padding(0)
        AddHandler Nav.Paint, Sub(s As Object, ev As PaintEventArgs)
                                   Using pen As New Pen(Theme.Line)
                                       ev.Graphics.DrawLine(pen, Nav.Width - 1, 0, Nav.Width - 1, Nav.Height)
                                   End Using
                               End Sub
        Controls.Add(Nav)

        Dim brand As New Label With {
            .Text = "Niraml V2",
            .Font = Theme.Section,
            .ForeColor = Theme.Primary,
            .Height = 28,
            .TextAlign = ContentAlignment.MiddleLeft
        }
        Dim subBrand As New Label With {
            .Text = "Nirmala Astrology",
            .Font = Theme.Small,
            .ForeColor = Theme.SideMuted,
            .Height = 20,
            .TextAlign = ContentAlignment.MiddleLeft
        }
        Nav.Controls.Add(brand)
        Nav.Controls.Add(subBrand)

        Dim list As New Panel With {
            .AutoScroll = True,
            .BackColor = Theme.Side
        }
        Nav.Controls.Add(list)

        Dim items = {
            Tuple.Create("HOROSCOPE", ""),
            Tuple.Create("Birth data", "BIRTH"),
            Tuple.Create("Detailed Horoscope", "Opt_Detailed"),
            Tuple.Create("Medium Horoscope", "Opt_Medium"),
            Tuple.Create("Kundli", "Opt_Kundli"),
            Tuple.Create("PREDICTIONS", ""),
            Tuple.Create("Varsh Phal", "Opt_Varsh"),
            Tuple.Create("Match Making", "Opt_Match"),
            Tuple.Create("Prashan Kundli", "Opt_Prashan_Kundli"),
            Tuple.Create("Muhurat", "Opt_Muhurat"),
            Tuple.Create("OTHER SYSTEMS", ""),
            Tuple.Create("Numerology", "Opt_Numerology"),
            Tuple.Create("Palmistry", "Opt_Palmistry"),
            Tuple.Create("Lal Kitab", "Opt_LalKitab"),
            Tuple.Create("Bio-Rhythms", "Opt_BioRhythms"),
            Tuple.Create("Graphology", "Opt_Graphology"),
            Tuple.Create("TOOLS", ""),
            Tuple.Create("Research", "Opt_Research"),
            Tuple.Create("Search Record", "Opt_Search")
        }
        Dim navOrder As New List(Of Control)
        For Each item In items
            Dim caption = item.Item1
            Dim radioName = item.Item2
            If radioName = "" Then
                Dim head As New Label With {
                    .Text = caption,
                    .ForeColor = Theme.SideMuted,
                    .BackColor = Theme.Side,
                    .Font = Theme.Small,
                    .Height = 28,
                    .TextAlign = ContentAlignment.BottomLeft,
                    .Padding = New Padding(8, 0, 0, 2)
                }
                list.Controls.Add(head)
                navOrder.Add(head)
                Continue For
            End If
            Dim btn As New Button With {
                .Text = caption,
                .Tag = radioName,
                .Height = 40,
                .Margin = New Padding(0, 2, 0, 2),
                .FlatStyle = FlatStyle.Flat,
                .ForeColor = Theme.SideText,
                .BackColor = Theme.Side,
                .Font = Theme.Body,
                .TextAlign = ContentAlignment.MiddleLeft,
                .Cursor = Cursors.Hand,
                .Padding = New Padding(14, 0, 8, 0)
            }
            btn.FlatAppearance.BorderSize = 0
            AddHandler btn.Click, AddressOf NavClick
            AddHandler btn.MouseEnter, Sub(s, ev)
                                           Dim b = DirectCast(s, Button)
                                           If b.BackColor <> Theme.Accent Then b.BackColor = Theme.SideHover
                                       End Sub
            AddHandler btn.MouseLeave, Sub(s, ev) MarkActive()
            list.Controls.Add(btn)
            NavButtons.Add(btn)
            navOrder.Add(btn)
        Next
        Dim layoutNav =
            Sub()
                brand.SetBounds(16, 18, Nav.Width - 28, 28)
                subBrand.SetBounds(16, 44, Nav.Width - 28, 20)
                list.SetBounds(8, 78, Nav.Width - 16, Nav.Height - 90)
                Dim y = 0
                Dim w = Math.Max(160, list.ClientSize.Width - 8)
                For Each child As Control In navOrder
                    If TypeOf child Is Label Then
                        child.SetBounds(4, y, w, 26)
                        y += 28
                    Else
                        child.SetBounds(0, y, w, 36)
                        RoundControl(child, 8)
                        y += 40
                    End If
                Next
            End Sub
        AddHandler Nav.Resize, Sub() layoutNav()
        layoutNav()
        Nav.BringToFront()

        For Each c As Control In Controls
            If TypeOf c Is MdiClient Then c.BackColor = Theme.Bg
        Next
    End Sub

    ''' <summary>Shows one module in the content panel and hides every other module.</summary>
    Public Sub ShowPage(page As Form)
        If page Is Nothing OrElse TypeOf page Is mdi_Nirmala Then Return
        Dim outer = ThemedForm.Routing
        ThemedForm.Routing = True
        Try
            If page.IsMdiChild Then page.MdiParent = Nothing
            page.WindowState = FormWindowState.Normal
            page.TopLevel = False
            page.FormBorderStyle = FormBorderStyle.None
            page.ControlBox = False
            page.Dock = DockStyle.Fill
            If page.Parent IsNot Host Then Host.Controls.Add(page)
            Dim other As Control
            For Each other In Host.Controls
                other.Visible = (other Is page)
            Next
            page.BringToFront()
            LiftChrome()
        Finally
            ThemedForm.Routing = outer
        End Try
        MarkActive()
    End Sub

    Private Sub BuildStatus()
        Status.Dock = DockStyle.Bottom
        Status.Height = 32
        Status.BackColor = Theme.Surface
        Dim left As New Label With {
            .Text = "Niraml V2  |  Astrology Software",
            .Font = Theme.Small,
            .ForeColor = Theme.Muted,
            .Dock = DockStyle.Fill,
            .TextAlign = ContentAlignment.MiddleLeft,
            .Padding = New Padding(16, 0, 0, 0)
        }
        Dim right As New Label With {
            .Text = "Ready",
            .Font = Theme.Small,
            .ForeColor = Theme.Muted,
            .Dock = DockStyle.Right,
            .Width = 88,
            .TextAlign = ContentAlignment.MiddleRight,
            .Padding = New Padding(0, 0, 16, 0)
        }
        Status.Controls.Add(left)
        Status.Controls.Add(right)
        AddHandler Status.Paint, Sub(s As Object, ev As PaintEventArgs)
                                      Using pen As New Pen(Theme.Line)
                                          ev.Graphics.DrawLine(pen, 0, 0, Status.Width, 0)
                                      End Using
                                  End Sub
        Controls.Add(Status)
    End Sub

    Private Sub LiftChrome()
        Host.BringToFront()
        Nav.BringToFront()
        Status.BringToFront()
    End Sub

    Private Sub NavClick(sender As Object, e As EventArgs)
        Dim name = CStr(DirectCast(sender, Button).Tag)
        Dim entry = Application.OpenForms.OfType(Of aData_Entry)().FirstOrDefault()
        If entry Is Nothing Then Return
        If name = "BIRTH" Then
            entry.Show()
            entry.BringToFront()
            MarkActive()
            Return
        End If
        Dim radio = FindRadio(entry.Fra_Choice, name)
        If radio Is Nothing Then Return
        radio.PerformClick()
        MarkActive()
    End Sub

    Private Function VisiblePage() As Form
        Dim child As Control
        For Each child In Host.Controls
            If child.Visible AndAlso TypeOf child Is Form Then Return DirectCast(child, Form)
        Next
        Return Nothing
    End Function

    Private Sub MarkActive()
        Dim entry = Application.OpenForms.OfType(Of aData_Entry)().FirstOrDefault()
        Dim page = VisiblePage()
        Dim pageName = ""
        If TypeOf page Is aData_Entry Then
            pageName = "BIRTH"
        ElseIf TypeOf page Is Muhurat Then
            pageName = "Opt_Muhurat"
        ElseIf TypeOf page Is YogResearch Then
            pageName = "Opt_Research"
        ElseIf TypeOf page Is Record Then
            pageName = "Opt_Search"
        ElseIf TypeOf page Is Palmistry Then
            pageName = "Opt_Palmistry"
        ElseIf TypeOf page Is Graphology Then
            pageName = "Opt_Graphology"
        End If
        For Each btn In NavButtons
            Dim onThis = False
            If pageName <> "" Then
                onThis = CStr(btn.Tag) = pageName
            ElseIf entry IsNot Nothing Then
                Dim radio = FindRadio(entry.Fra_Choice, CStr(btn.Tag))
                onThis = radio IsNot Nothing AndAlso radio.Checked
            End If
            If onThis Then
                btn.BackColor = Theme.Accent
                btn.ForeColor = Theme.AccentInk
            Else
                btn.BackColor = Theme.Side
                btn.ForeColor = Theme.SideText
            End If
        Next
    End Sub

    Private Sub RoundControl(c As Control, radius As Integer)
        Dim path = Theme.Round(New Rectangle(0, 0, c.Width, c.Height), radius)
        c.Region = New Region(path)
    End Sub

    Private Function FindRadio(parent As Control, name As String) As RadioButton
        For Each c As Control In parent.Controls
            If TypeOf c Is RadioButton AndAlso c.Name = name Then Return DirectCast(c, RadioButton)
            Dim nested = FindRadio(c, name)
            If nested IsNot Nothing Then Return nested
        Next
        Return Nothing
    End Function
End Class
