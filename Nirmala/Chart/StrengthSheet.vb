Imports System.Drawing.Imaging
Imports System.Drawing.Printing

''' <summary>The strength page: header, kundali, life-area bars, and graha bars.</summary>
Public Class StrengthPage
    Inherits UserControl

    Private Const Footer As String = "Page No. 20"
    Private ReadOnly _header As New Label()
    Private ReadOnly _status As New Label()
    Private ReadOnly _legend As New Label()
    Private ReadOnly _chart As New KundaliChartControl()
    Private ReadOnly _lifeBars As New PercentBarListControl()
    Private ReadOnly _planetBars As New PercentBarListControl()
    Private ReadOnly _radar As New RadarChartControl()
    Private ReadOnly _lifeGrid As New DataGridView()
    Private ReadOnly _planetGrid As New DataGridView()
    Private ReadOnly _tools As New FlowLayoutPanel()
    Private _life As IList(Of LifeAreaScore) = New List(Of LifeAreaScore)
    Private _planets As IList(Of PlanetStrength) = New List(Of PlanetStrength)
    Private _showTable As Boolean
    Private _showRadar As Boolean

    ''' <summary>Raised by Back. The host hides this page and returns to the chart.</summary>
    Public Event BackRequested()

    ''' <summary>Raised by Stop while a calculation is running.</summary>
    Public Event CancelRequested()

    Public Sub New()
        Dock = DockStyle.Fill
        BackColor = Theme.Bg
        _header.Dock = DockStyle.Top
        _header.Height = 48
        _header.Font = Theme.Semibold
        _header.ForeColor = Theme.Text
        _header.BackColor = Theme.Surface
        _header.Padding = New Padding(12, 8, 12, 4)
        _status.Dock = DockStyle.Bottom
        _status.Height = 28
        _status.ForeColor = Theme.Muted
        _status.BackColor = Theme.Bg
        _status.Padding = New Padding(12, 4, 12, 0)
        _legend.Dock = DockStyle.Top
        _legend.Height = 24
        _legend.ForeColor = Theme.Muted
        _legend.BackColor = Theme.Bg
        _legend.Padding = New Padding(12, 2, 12, 0)
        _legend.Text = "Good  (light hatch)     Average  (lines)     Not Good  (diagonal)     below 33 / below 50 / 50 and above"
        _tools.Dock = DockStyle.Top
        _tools.Height = 40
        _tools.BackColor = Theme.Bg
        _tools.Padding = New Padding(8, 6, 8, 0)
        AddTool("Chart", AddressOf ShowChartView)
        AddTool("Table", AddressOf ShowTableView)
        AddTool("Radar", AddressOf ShowRadarView)
        AddTool("Print", AddressOf PrintPage)
        AddTool("Preview", AddressOf PreviewPage)
        AddTool("PNG", AddressOf OnExportPng)
        AddTool("PDF", AddressOf OnExportPdf)
        AddTool("Copy", AddressOf CopyImage)
        AddTool("Stop", Sub(sender, e) RaiseEvent CancelRequested())
        AddTool("Back", Sub(sender, e) RaiseEvent BackRequested())
        _chart.Dock = DockStyle.Left
        _chart.Width = 280
        _lifeBars.Heading = "Life Areas (12 Houses)"
        _lifeBars.Dock = DockStyle.Top
        _planetBars.Heading = "Planet Strength (7 Grahas)"
        _planetBars.Dock = DockStyle.Top
        _radar.Dock = DockStyle.Fill
        _radar.Visible = False
        BuildGrid(_lifeGrid)
        BuildGrid(_planetGrid)
        _lifeGrid.Visible = False
        _planetGrid.Visible = False
        Dim stack As New Panel() With {.Dock = DockStyle.Fill, .AutoScroll = True, .BackColor = Theme.Bg}
        stack.Controls.Add(_planetGrid)
        stack.Controls.Add(_lifeGrid)
        stack.Controls.Add(_planetBars)
        stack.Controls.Add(_lifeBars)
        stack.Controls.Add(_radar)
        Controls.Add(stack)
        Controls.Add(_chart)
        Controls.Add(_legend)
        Controls.Add(_tools)
        Controls.Add(_status)
        Controls.Add(_header)
    End Sub

    Public Property AnimateBars As Boolean
        Get
            Return _lifeBars.Animate
        End Get
        Set(value As Boolean)
            _lifeBars.Animate = value
            _planetBars.Animate = value
        End Set
    End Property

    Public Sub ShowStatus(text As String)
        _status.Text = text
    End Sub

    Public Sub Bind(info As ChartInfo, houses As IList(Of HouseData), life As IList(Of LifeAreaScore), planets As IList(Of PlanetStrength))
        _life = If(life, New List(Of LifeAreaScore))
        _planets = If(planets, New List(Of PlanetStrength))
        If info IsNot Nothing Then _header.Text = info.HeaderLine() & vbCrLf & Footer
        _chart.SetData(houses)
        _lifeBars.SetItems(LifeBars())
        _planetBars.SetItems(PlanetBars())
        _radar.SetItems(LifeBars())
        FillGrid(_lifeGrid, LifeBars())
        FillGrid(_planetGrid, PlanetBars())
        _lifeBars.Height = PercentBarPainter.PreferredHeight(_life.Count)
        _planetBars.Height = PercentBarPainter.PreferredHeight(_planets.Count)
    End Sub

    Private Sub OnExportPng(sender As Object, e As EventArgs)
        Using dialog As New SaveFileDialog()
            dialog.Filter = "PNG image|*.png"
            dialog.FileName = "Strengths.png"
            If dialog.ShowDialog(Me) <> DialogResult.OK Then Return
            ExportPng(dialog.FileName)
            _status.Text = "Saved " & dialog.FileName
        End Using
    End Sub

    Private Sub OnExportPdf(sender As Object, e As EventArgs)
        Using dialog As New SaveFileDialog()
            dialog.Filter = "PDF file|*.pdf"
            dialog.FileName = "Strengths.pdf"
            If dialog.ShowDialog(Me) <> DialogResult.OK Then Return
            ExportPdf(dialog.FileName)
            _status.Text = "Saved " & dialog.FileName
        End Using
    End Sub

    Public Sub ExportPng(path As String)
        Using bmp = RenderBitmap()
            bmp.Save(path, ImageFormat.Png)
        End Using
    End Sub

    Public Sub ExportPdf(path As String)
        Using bmp = RenderBitmap()
            StrengthPdf.WriteImage(path, bmp)
        End Using
    End Sub

    Public Sub CopyImage()
        Using bmp = RenderBitmap()
            Clipboard.SetImage(bmp)
        End Using
    End Sub

    Private Sub ShowChartView(sender As Object, e As EventArgs)
        _showTable = False
        _showRadar = False
        ApplyView()
    End Sub

    Private Sub ShowTableView(sender As Object, e As EventArgs)
        _showTable = True
        _showRadar = False
        ApplyView()
    End Sub

    Private Sub ShowRadarView(sender As Object, e As EventArgs)
        _showRadar = Not _showRadar
        ApplyView()
    End Sub

    Private Sub ApplyView()
        _lifeBars.Visible = Not _showTable AndAlso Not _showRadar
        _planetBars.Visible = Not _showTable AndAlso Not _showRadar
        _lifeGrid.Visible = _showTable AndAlso Not _showRadar
        _planetGrid.Visible = _showTable AndAlso Not _showRadar
        _radar.Visible = _showRadar
        _chart.Visible = Not _showRadar
    End Sub

    Private Sub PrintPage(sender As Object, e As EventArgs)
        Using doc = MakeDocument()
            doc.Print()
        End Using
    End Sub

    Private Sub PreviewPage(sender As Object, e As EventArgs)
        Using doc = MakeDocument()
            Using preview As New PrintPreviewDialog()
                preview.Document = doc
                preview.Width = 900
                preview.Height = 700
                preview.ShowDialog(Me)
            End Using
        End Using
    End Sub

    Private Function MakeDocument() As PrintDocument
        Dim bmp = RenderBitmap()
        Dim doc As New PrintDocument()
        doc.DocumentName = "Life areas and planet strength"
        AddHandler doc.PrintPage, Sub(sender, args)
                                      Dim bounds = args.MarginBounds
                                      Dim scale = Math.Min(bounds.Width / CSng(bmp.Width), bounds.Height / CSng(bmp.Height))
                                      args.Graphics.DrawImage(bmp, bounds.X, bounds.Y, bmp.Width * scale, bmp.Height * scale)
                                      args.HasMorePages = False
                                  End Sub
        AddHandler doc.EndPrint, Sub(sender, args) bmp.Dispose()
        Return doc
    End Function

    Private Function RenderBitmap() As Bitmap
        Dim bmp As New Bitmap(Math.Max(900, Width), Math.Max(1100, Height))
        DrawToBitmap(bmp, New Rectangle(0, 0, bmp.Width, bmp.Height))
        Return bmp
    End Function

    Private Function LifeBars() As List(Of BarItem)
        Dim rows As New List(Of BarItem)
        Dim score As LifeAreaScore
        For Each score In _life
            rows.Add(New BarItem With {
                .Key = score.HouseNo.ToString(),
                .Title = score.Title,
                .Description = score.Description,
                .Percent = score.Percent,
                .Verdict = score.Verdict,
                .VerdictText = score.VerdictText
            })
        Next
        Return rows
    End Function

    Private Function PlanetBars() As List(Of BarItem)
        Dim rows As New List(Of BarItem)
        Dim score As PlanetStrength
        For Each score In _planets
            rows.Add(New BarItem With {
                .Key = score.PlanetCode,
                .Title = score.Name,
                .Description = score.Description,
                .Percent = score.Percent,
                .Verdict = score.Verdict,
                .VerdictText = score.VerdictText
            })
        Next
        Return rows
    End Function

    Private Shared Sub BuildGrid(grid As DataGridView)
        grid.Dock = DockStyle.Top
        grid.Height = 280
        grid.ReadOnly = True
        grid.AllowUserToAddRows = False
        grid.RowHeadersVisible = False
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        grid.BackgroundColor = Theme.Surface
        grid.BorderStyle = BorderStyle.None
        grid.Columns.Add("Key", "No")
        grid.Columns.Add("Title", "Title")
        grid.Columns.Add("Description", "Meaning")
        grid.Columns.Add("Percent", "%")
        grid.Columns.Add("Verdict", "Verdict")
        AddHandler grid.CellPainting, AddressOf PaintPercentCell
    End Sub

    Private Shared Sub PaintPercentCell(sender As Object, e As DataGridViewCellPaintingEventArgs)
        If e.ColumnIndex <> 3 OrElse e.RowIndex < 0 Then Return
        e.PaintBackground(e.ClipBounds, True)
        Dim percent = 0
        Integer.TryParse(Convert.ToString(e.Value), percent)
        Dim bar As New Rectangle(e.CellBounds.X + 4, e.CellBounds.Y + 6, e.CellBounds.Width - 8, e.CellBounds.Height - 12)
        Using track As New SolidBrush(PercentBarPainter.TrackColor)
            e.Graphics.FillRectangle(track, bar)
        End Using
        Dim fillW = CInt(bar.Width * (VerdictClassifier.Clamp(percent) / 100.0R))
        Using ink As New SolidBrush(Theme.Primary)
            e.Graphics.FillRectangle(ink, New Rectangle(bar.X, bar.Y, fillW, bar.Height))
        End Using
        TextRenderer.DrawText(e.Graphics, percent.ToString() & "%", Theme.Small, e.CellBounds, Theme.Text,
            TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter)
        e.Handled = True
    End Sub

    Private Shared Sub FillGrid(grid As DataGridView, items As IList(Of BarItem))
        grid.Rows.Clear()
        Dim item As BarItem
        For Each item In items
            grid.Rows.Add(item.Key, item.Title, item.Description, item.Percent, item.VerdictText)
        Next
    End Sub

    Private Sub AddTool(text As String, handler As EventHandler)
        Dim button As New Button() With {.Text = text, .AutoSize = True, .Margin = New Padding(4, 0, 4, 0)}
        AddHandler button.Click, handler
        _tools.Controls.Add(button)
    End Sub
End Class

''' <summary>One-page PDF that embeds the strength-page image. No extra PDF library.</summary>
Public NotInheritable Class StrengthPdf
    Private Sub New()
    End Sub

    Public Shared Sub WriteImage(path As String, image As Image)
        Dim jpeg As Byte()
        Using stream As New IO.MemoryStream()
            image.Save(stream, ImageFormat.Jpeg)
            jpeg = stream.ToArray()
        End Using
        Dim width = 595
        Dim height = 842
        Dim content = "q " & width.ToString() & " 0 0 " & height.ToString() & " 0 0 cm /Im0 Do Q" & vbLf
        Using output As New IO.FileStream(path, IO.FileMode.Create)
            Dim enc = Text.Encoding.ASCII
            Dim offsets As New List(Of Integer)
            Dim write = Sub(text As String)
                            Dim bytes = enc.GetBytes(text)
                            output.Write(bytes, 0, bytes.Length)
                        End Sub
            write("%PDF-1.4" & vbLf)
            offsets.Add(CInt(output.Position))
            write("1 0 obj << /Type /Catalog /Pages 2 0 R >> endobj" & vbLf)
            offsets.Add(CInt(output.Position))
            write("2 0 obj << /Type /Pages /Count 1 /Kids [3 0 R] >> endobj" & vbLf)
            offsets.Add(CInt(output.Position))
            write("3 0 obj << /Type /Page /Parent 2 0 R /MediaBox [0 0 " & width.ToString() & " " & height.ToString() &
                  "] /Contents 4 0 R /Resources << /XObject << /Im0 5 0 R >> >> >> endobj" & vbLf)
            offsets.Add(CInt(output.Position))
            write("4 0 obj << /Length " & content.Length.ToString() & " >> stream" & vbLf & content & "endstream endobj" & vbLf)
            offsets.Add(CInt(output.Position))
            write("5 0 obj << /Type /XObject /Subtype /Image /Width " & image.Width.ToString() & " /Height " & image.Height.ToString() &
                  " /ColorSpace /DeviceRGB /BitsPerComponent 8 /Filter /DCTDecode /Length " & jpeg.Length.ToString() & " >> stream" & vbLf)
            output.Write(jpeg, 0, jpeg.Length)
            write(vbLf & "endstream endobj" & vbLf)
            Dim xref = CInt(output.Position)
            write("xref" & vbLf & "0 6" & vbLf & "0000000000 65535 f " & vbLf)
            Dim offset As Integer
            For Each offset In offsets
                write(offset.ToString("0000000000") & " 00000 n " & vbLf)
            Next
            write("trailer << /Size 6 /Root 1 0 R >>" & vbLf & "startxref" & vbLf & xref.ToString() & vbLf & "%%EOF")
        End Using
    End Sub
End Class
