' VB6: Display (Spl.frm). Scratch surface for Tx. No SQL.
' Command11 and Command12 are in the .frm code and have no controls.

Partial Public Class Display
    Private printFontName As String = "Microsoft Sans Serif"
    Private printFontSize As Single = 8
    Private printColor As Color = SystemColors.ControlText
    Private printLines As New List(Of PrintRun)

    Private Class PrintRun
        Public Text As String
        Public FontName As String
        Public FontSize As Single
        Public Color As Color
        Public TabColumn As Integer
    End Class

    Public Sub New()
        InitializeComponent()
    End Sub

    ' VB6: Command11_Click
    Private Sub Command11_Click()
        'Me.PrintForm
        Cls()

        'Print "Hello,"; strName; "How are you today?"

        PrintText("asdfsddf")
        For iX = 1 To 100
            ' VB6 Print of a positive number adds a leading and a trailing space.
            PrintText(Str(iX) & " ", 5)
        Next iX

        'I = 5
        'Do Until I > 50
        'Print I
        'I = I + 5
        'Loop
    End Sub

    ' VB6: Command12_Click
    Private Sub Command12_Click()
        Cls()
        PrintText("welcome")
        Dim I As Integer
        For I = 1 To 9
            printFontSize = 10 + I
            printColor = ColorTranslator.FromOle(QBColor(I))
            Me.Font = New Font(printFontName, printFontSize, FontStyle.Regular)
            Me.ForeColor = printColor
            PrintText("welcome")
        Next I
    End Sub

    ' VB6: Form_Load
    Private Sub Form_Load() Handles Me.Load
        modTheme.ApplyTheme(Me)
        ' VB6: AutoRedraw = True. OnPaint keeps what was printed.
        LoadImage1()
        ArrangeUi()
    End Sub

    Private Sub ArrangeUi()
        Dim header As New Panel()
        header.Dock = DockStyle.Top
        header.Height = 64
        header.BackColor = Theme.Bg
        Dim title As New Label()
        title.Text = "Chart"
        title.Font = Theme.Title
        title.ForeColor = Theme.Text
        title.AutoSize = True
        title.Location = New Point(24, 8)
        Dim subTitle As New Label()
        subTitle.Text = "Draw the chart on this page."
        subTitle.Font = Theme.Body
        subTitle.ForeColor = Theme.Muted
        subTitle.AutoSize = True
        subTitle.Location = New Point(24, 36)
        header.Controls.Add(title)
        header.Controls.Add(subTitle)
        Dim bar As New Panel()
        bar.Dock = DockStyle.Bottom
        bar.Height = 64
        bar.BackColor = Theme.Surface
        Command1.Text = "Draw"
        PageShell.PaintPrimary(Command1)
        Command1.Location = New Point(24, 12)
        bar.Controls.Add(Command1)
        Controls.Add(header)
        Controls.Add(bar)
        header.BringToFront()
        bar.BringToFront()
        Me.WindowState = FormWindowState.Maximized
    End Sub

    ' VB6: Command1_Click
    Private Sub Command1_Click() Handles Command1.Click
        ' VB6: ScaleMode = vbTwips. This surface draws in pixels.

        Dim doc As New Printing.PrintDocument()
        doc.DefaultPageSettings.Landscape = False
        For Each ps As Printing.PaperSize In doc.PrinterSettings.PaperSizes
            If ps.Kind = Printing.PaperKind.A4 Then
                doc.DefaultPageSettings.PaperSize = ps
                Exit For
            End If
        Next
        ' VB6: Printer.Print "" had no EndDoc, so no page was finished.

        Cls()
        printFontName = "Courier New"
        printFontSize = 10
        Dim I As Integer
        printColor = ColorTranslator.FromOle(QBColor(I))
        Me.Font = New Font(printFontName, printFontSize, FontStyle.Regular)
        Me.ForeColor = printColor

        PrintText(Tx)
    End Sub

    ' VB6: Me.Cls
    Private Sub Cls()
        printLines.Clear()
        Invalidate()
    End Sub

    ' VB6: Me.Print. tabColumn is the VB6 Tab(n) column, 1-based.
    Private Sub PrintText(text As String, Optional tabColumn As Integer = 1)
        Dim parts() As String = Split(If(text, ""), vbCrLf)
        For i As Integer = 0 To parts.Length - 1
            printLines.Add(New PrintRun With {
                .Text = parts(i),
                .FontName = printFontName,
                .FontSize = printFontSize,
                .Color = printColor,
                .TabColumn = If(i = 0, tabColumn, 1)
            })
        Next
        Invalidate()
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        MyBase.OnPaint(e)
        Dim g = e.Graphics
        Dim flags = TextFormatFlags.NoPadding Or TextFormatFlags.NoPrefix
        Dim y As Integer = 0
        For Each line In printLines
            Using f As New Font(line.FontName, line.FontSize, FontStyle.Regular)
                Dim sample = TextRenderer.MeasureText(g, "abcdefghijklmnopqrstuvwxyz", f, New Size(Integer.MaxValue, Integer.MaxValue), flags)
                Dim col As Integer = CInt(sample.Width / 26.0F)
                Dim x As Integer = (line.TabColumn - 1) * col
                TextRenderer.DrawText(g, line.Text, f, New Point(x, y), line.Color, flags)
                Dim sz = TextRenderer.MeasureText(g, If(line.Text = "", " ", line.Text), f, New Size(Integer.MaxValue, Integer.MaxValue), flags)
                y += sz.Height
            End Using
        Next
    End Sub

    Private Sub LoadImage1()
        Dim stream = Reflection.Assembly.GetExecutingAssembly().GetManifestResourceStream("Nirmala.Image1.bmp")
        If stream Is Nothing Then Return
        Using stream
            Using tmp = Image.FromStream(stream)
                Image1.Image = New Bitmap(tmp)
            End Using
        End Using
    End Sub
End Class
