Imports System
Imports System.Collections.Generic
Imports System.Drawing
Imports System.Windows.Forms

''' <summary>One north-Indian chart: title, enlarge, source text, and the shared diamond.</summary>
Public Class NorthIndianChart
    Inherits TableLayoutPanel

    Private ReadOnly _title As New Label()
    Private ReadOnly _subtitle As New Label()
    Private ReadOnly _chart As New NorthKundli()
    Private ReadOnly _source As New TextBox()
    Private _diagram As KundliDiagram
    Private _signs As IList(Of String)
    Private _labels As IList(Of String)
    Private _sourceText As String = ""

    Public Sub New()
        AutoSize = True
        AutoSizeMode = AutoSizeMode.GrowAndShrink
        Dock = DockStyle.Top
        ColumnCount = 1
        RowCount = 4
        BackColor = Theme.Window
        ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        RowStyles.Add(New RowStyle(SizeType.AutoSize))
        RowStyles.Add(New RowStyle(SizeType.AutoSize))
        RowStyles.Add(New RowStyle(SizeType.AutoSize))
        RowStyles.Add(New RowStyle(SizeType.AutoSize))
        _title.AutoSize = True
        _title.Font = Theme.SectionTitle
        _title.ForeColor = Theme.TextPrimary
        _title.Margin = Padding.Empty
        _subtitle.AutoSize = True
        _subtitle.Font = Theme.ReportLabel
        _subtitle.ForeColor = Theme.TextMuted
        _subtitle.Margin = New Padding(0, 2, 0, 4)
        Dim tabs As New FlowLayoutPanel With {.AutoSize = True, .WrapContents = False, .BackColor = Theme.Window, .Margin = Padding.Empty}
        tabs.Controls.Add(MakeLink("Enlarge", AddressOf Enlarge))
        tabs.Controls.Add(MakeLink("Source text", AddressOf ToggleSource))
        _chart.Dock = DockStyle.Top
        _chart.Height = Theme.Px(Me, 180)
        _source.Multiline = True
        _source.ReadOnly = True
        _source.ScrollBars = ScrollBars.Vertical
        _source.Font = New Font("Consolas", 10.0F, FontStyle.Regular)
        _source.Dock = DockStyle.Top
        _source.Height = 380
        _source.Visible = False
        _source.BackColor = Theme.Card
        _source.ForeColor = Theme.BodyText
        Controls.Add(_title, 0, 0)
        Controls.Add(_subtitle, 0, 1)
        Controls.Add(tabs, 0, 2)
        Controls.Add(_chart, 0, 3)
        AddHandler Resize, Sub() FitSquare()
    End Sub

    ''' <summary>Keeps the diamond square and as wide as the column, up to 380 px.</summary>
    Private Sub FitSquare()
        Dim side = ClientSize.Width
        If side < 40 Then Return
        Dim cap = Theme.Px(Me, 380)
        If side > cap Then side = cap
        _chart.Width = side
        _chart.Height = side
        _source.Width = side
        _source.Height = side
        If RowStyles.Count > 3 Then RowStyles(3) = New RowStyle(SizeType.Absolute, side)
        Dim want = side + Theme.Px(Me, 250)
        If MinimumSize.Height <> want Then MinimumSize = New Size(0, want)
    End Sub

    Public Overrides Function GetPreferredSize(proposedSize As Size) As Size
        Dim width = proposedSize.Width
        If width <= 0 Then width = width
        If width <= 0 Then width = Theme.Px(Me, 200)
        Dim side = width
        Dim cap = Theme.Px(Me, 380)
        If side > cap Then side = cap
        If side < 120 Then side = Theme.Px(Me, 220)
        Return New Size(Math.Max(width, side), side + Theme.Px(Me, 250))
    End Function

    Public Property ChartTitle As String
        Get
            Return _title.Text
        End Get
        Set(value As String)
            _title.Text = If(value, "")
            _title.AccessibleName = _title.Text
        End Set
    End Property

    Public Property ChartSubtitle As String
        Get
            Return _subtitle.Text
        End Get
        Set(value As String)
            _subtitle.Text = If(value, "")
        End Set
    End Property

    ''' <summary>Draws a diagram that was already read from the report text.</summary>
    ''' <summary>Draws houses already stored on the board.</summary>
    Public Sub ShowHouses(signs As IList(Of String), labels As IList(Of String))
        _signs = signs
        _labels = labels
        _diagram = Nothing
        _chart.ShowHouses(signs, labels)
        _sourceText = HouseText(signs, labels)
        _source.Text = _sourceText
        FitSquare()
    End Sub

    Public Sub ShowDiagram(diagram As KundliDiagram, source As String)
        _diagram = diagram
        _sourceText = If(source, "")
        _source.Text = _sourceText
        If diagram Is Nothing Then
            _chart.ShowHouses(Nothing, Nothing)
        Else
            _chart.Apply(diagram)
        End If
    End Sub

    Private Function MakeLink(caption As String, handler As EventHandler) As LinkLabel
        Dim link As New LinkLabel With {.Text = caption, .AutoSize = True, .LinkColor = Theme.Primary, .Margin = New Padding(0, 0, 16, 4), .AccessibleName = caption}
        AddHandler link.Click, handler
        Return link
    End Function

    Private Sub Enlarge(sender As Object, e As EventArgs)
        Using form As New Form()
            form.Text = If(_title.Text = "", "Kundli", _title.Text)
            form.StartPosition = FormStartPosition.CenterParent
            form.ClientSize = New Size(640, 680)
            form.BackColor = Theme.Window
            Dim chart As New NorthKundli With {.Dock = DockStyle.Fill}
            If _diagram IsNot Nothing Then
                chart.Apply(_diagram)
            Else
                chart.ShowHouses(_signs, _labels)
            End If
            form.Controls.Add(chart)
            form.ShowDialog(Me)
        End Using
    End Sub

    Private Sub ToggleSource(sender As Object, e As EventArgs)
        Dim showText = Not _source.Visible
        _source.Visible = showText
        _chart.Visible = Not showText
        If showText Then
            If _source.Parent Is Nothing Then Controls.Add(_source, 0, 3)
        End If
    End Sub

    Private Shared Function HouseText(signs As IList(Of String), labels As IList(Of String)) As String
        Dim lines As New List(Of String)()
        Dim index = 0
        Dim count = 12
        If signs IsNot Nothing AndAlso signs.Count > count Then count = signs.Count
        If labels IsNot Nothing AndAlso labels.Count > count Then count = labels.Count
        While index < count
            Dim sign = If(signs IsNot Nothing AndAlso index < signs.Count, signs(index), "")
            Dim name = If(labels IsNot Nothing AndAlso index < labels.Count, labels(index), "")
            lines.Add((index + 1).ToString() & "  " & sign & "  " & name)
            index += 1
        End While
        Return String.Join(Environment.NewLine, lines)
    End Function
End Class
