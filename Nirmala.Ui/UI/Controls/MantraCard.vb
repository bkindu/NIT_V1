Imports System
Imports System.Collections.Generic
Imports System.Drawing
Imports System.Media
Imports System.Windows.Forms

''' <summary>Mantra flash card: front shows the Sanskrit text, back shows transliteration, meaning and benefit.
''' Click, Space or Flip turns it; Previous, Next and Random change the mantra.</summary>
Public Class MantraCard
    Inherits TableLayoutPanel

    Private ReadOnly _catalog As MantraCatalog
    Private ReadOnly _face As New MantraFace()
    Private ReadOnly _buttons As New FlowLayoutPanel()
    Private ReadOnly _play As ModernButton
    Private _item As MantraItem
    Private _player As SoundPlayer

    Public Sub New(catalog As MantraCatalog)
        _catalog = catalog
        AutoSize = True
        AutoSizeMode = AutoSizeMode.GrowAndShrink
        Dock = DockStyle.Top
        ColumnCount = 1
        RowCount = 2
        BackColor = Theme.Window
        ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        RowStyles.Add(New RowStyle(SizeType.AutoSize))
        RowStyles.Add(New RowStyle(SizeType.AutoSize))

        If catalog Is Nothing OrElse catalog.Items.Count = 0 Then
            Dim problem = If(catalog Is Nothing OrElse catalog.LoadProblem = "", "Mantra file not found: " & MantraCatalog.RelativePath, catalog.LoadProblem)
            Controls.Add(New NoteBox(problem, True), 0, 0)
            _play = Command("Play", Glyph.Play, Sub() PlayAudio())
            Return
        End If

        _face.Dock = DockStyle.Fill
        _face.Margin = Padding.Empty
        AddHandler _face.Click, Sub() Flip()
        Controls.Add(_face, 0, 0)

        _buttons.AutoSize = True
        _buttons.AutoSizeMode = AutoSizeMode.GrowAndShrink
        _buttons.WrapContents = True
        _buttons.Dock = DockStyle.Top
        _buttons.BackColor = Theme.Window
        _buttons.Margin = New Padding(0, 8, 0, 0)
        _buttons.Controls.Add(Command("Previous", "", Sub() Show(_catalog.PreviousOf(_item))))
        _buttons.Controls.Add(Command("Flip", Glyph.Flip, Sub() Flip()))
        _buttons.Controls.Add(Command("Next", "", Sub() Show(_catalog.NextOf(_item))))
        _buttons.Controls.Add(Command("Random", Glyph.Shuffle, Sub() Show(_catalog.RandomOf(_item))))
        _play = Command("Play", Glyph.Play, Sub() PlayAudio())
        _buttons.Controls.Add(_play)
        Controls.Add(_buttons, 0, 1)
        Show(_catalog.ForDay(Date.Today.DayOfWeek))
    End Sub

    ''' <summary>The mantra on the card, or Nothing when the file is missing.</summary>
    Public ReadOnly Property Current As MantraItem
        Get
            Return _item
        End Get
    End Property

    ''' <summary>Shows the mantra of the given weekday, front side up.</summary>
    Public Sub ShowDay(day As DayOfWeek)
        If _catalog Is Nothing OrElse _catalog.Items.Count = 0 Then Return
        Show(_catalog.ForDay(day))
    End Sub

    Public Sub Flip()
        If _item Is Nothing Then Return
        _face.Back = Not _face.Back
    End Sub

    Private Overloads Sub Show(item As MantraItem)
        If item Is Nothing Then Return
        StopAudio()
        _item = item
        _face.Item = item
        _face.Back = False
        Dim audio = _catalog.AudioPath(item)
        _play.Visible = audio <> "" AndAlso audio.EndsWith(".wav", StringComparison.OrdinalIgnoreCase)
    End Sub

    Private Sub PlayAudio()
        Dim audio = If(_catalog Is Nothing, "", _catalog.AudioPath(_item))
        If audio = "" Then Return
        StopAudio()
        Try
            _player = New SoundPlayer(audio)
            _player.Play()
        Catch ex As Exception When TypeOf ex Is InvalidOperationException OrElse TypeOf ex Is IO.IOException
            _player = Nothing
        End Try
    End Sub

    Private Sub StopAudio()
        If _player Is Nothing Then Return
        _player.Stop()
        _player.Dispose()
        _player = Nothing
    End Sub

    Private Function Command(text As String, glyph As String, handler As Action) As ModernButton
        Dim button As New ModernButton With {
            .Text = text,
            .Glyph = glyph,
            .Role = ButtonRole.Secondary,
            .Width = Math.Max(96, 28 + text.Length * 9 + If(glyph = "", 0, 32)),
            .Height = Theme.ButtonHeight,
            .Margin = New Padding(0, 0, 8, 8),
            .AccessibleName = text & " mantra"
        }
        AddHandler button.Click, Sub() handler()
        Return button
    End Function

    Protected Overrides Sub Dispose(disposing As Boolean)
        If disposing Then StopAudio()
        MyBase.Dispose(disposing)
    End Sub
End Class

''' <summary>The painted card face. Height follows the wrapped text.</summary>
Friend Class MantraFace
    Inherits Control

    Private _item As MantraItem
    Private _back As Boolean

    Public Sub New()
        SetStyle(ControlStyles.AllPaintingInWmPaint Or ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw Or ControlStyles.UserPaint Or ControlStyles.Selectable, True)
        TabStop = True
        Cursor = Cursors.Hand
        BackColor = Theme.Window
        AccessibleRole = AccessibleRole.PushButton
        Height = Theme.Px(Me, Theme.MantraCardMinHeight)
    End Sub

    Public Property Item As MantraItem
        Get
            Return _item
        End Get
        Set(value As MantraItem)
            _item = value
            Refit()
        End Set
    End Property

    Public Property Back As Boolean
        Get
            Return _back
        End Get
        Set(value As Boolean)
            _back = value
            Refit()
        End Set
    End Property

    Protected Overrides Sub OnResize(e As EventArgs)
        MyBase.OnResize(e)
        Dim wanted = WantedHeight()
        If wanted <> Height Then Height = wanted
    End Sub

    Protected Overrides Sub OnKeyDown(e As KeyEventArgs)
        If e.KeyCode = Keys.Space OrElse e.KeyCode = Keys.Return Then
            OnClick(EventArgs.Empty)
            e.Handled = True
        End If
        MyBase.OnKeyDown(e)
    End Sub

    Protected Overrides Function IsInputKey(keyData As Keys) As Boolean
        If keyData = Keys.Space Then Return True
        Return MyBase.IsInputKey(keyData)
    End Function

    Protected Overrides Sub OnGotFocus(e As EventArgs)
        MyBase.OnGotFocus(e)
        Invalidate()
    End Sub

    Protected Overrides Sub OnLostFocus(e As EventArgs)
        MyBase.OnLostFocus(e)
        Invalidate()
    End Sub

    Private Sub Refit()
        If _item Is Nothing Then
            AccessibleName = ""
        ElseIf _back Then
            AccessibleName = _item.Title & ". " & _item.Transliteration & ". Meaning: " & _item.Meaning & ". Benefit: " & _item.Benefit
        Else
            AccessibleName = _item.Title & ", " & _item.Deity & ", " & _item.Day & ". Press Space to see the meaning."
        End If
        Height = WantedHeight()
        Invalidate()
    End Sub

    Private Function Blocks() As List(Of Tuple(Of String, Font, Color, Integer))
        Dim list As New List(Of Tuple(Of String, Font, Color, Integer))()
        If _item Is Nothing Then Return list
        Dim gap = Theme.Px(Me, 8)
        Dim dayText = If(String.Equals(_item.Day, "Any", StringComparison.OrdinalIgnoreCase), "Any day", _item.Day)
        If Not _back Then
            list.Add(Tuple.Create(_item.Deity & "  |  " & dayText, Theme.Small, Theme.TextMuted, Theme.Px(Me, 4)))
            list.Add(Tuple.Create(_item.Title, Theme.CardTitle, Theme.Heading, gap * 2))
            list.Add(Tuple.Create(_item.Sanskrit, Theme.Devanagari, Theme.BodyText, gap * 2))
            list.Add(Tuple.Create("Click or press Space to see the meaning", Theme.Small, Theme.TextMuted, 0))
        Else
            list.Add(Tuple.Create(_item.Title, Theme.BodyStrong, Theme.Heading, gap))
            list.Add(Tuple.Create(_item.Transliteration, Theme.BodyStrong, Theme.BodyText, gap * 2))
            list.Add(Tuple.Create("Meaning", Theme.LabelFont, Theme.TextMuted, Theme.Px(Me, 2)))
            list.Add(Tuple.Create(Shown(_item.Meaning), Theme.Body, Theme.BodyText, gap))
            list.Add(Tuple.Create("Benefit", Theme.LabelFont, Theme.TextMuted, Theme.Px(Me, 2)))
            list.Add(Tuple.Create(Shown(_item.Benefit), Theme.Body, Theme.BodyText, gap * 2))
            Dim chant = If(_item.Count > 0, "Chant " & _item.Count.ToString() & " times", "Chant with attention")
            list.Add(Tuple.Create(chant, Theme.BodyStrong, Theme.Primary, 0))
        End If
        Return list
    End Function

    Private Shared Function Shown(value As String) As String
        Return If(String.IsNullOrWhiteSpace(value), ReportText.Missing, value)
    End Function

    Private Function TextWidth() As Integer
        Return Math.Max(Theme.Px(Me, 120), Width - Theme.Px(Me, Theme.CardPadding) * 2)
    End Function

    Private Function WantedHeight() As Integer
        Dim textWide = TextWidth()
        Dim total = Theme.Px(Me, Theme.CardPadding) * 2
        For Each block In Blocks()
            total += Measure(block.Item1, block.Item2, textWide) + block.Item4
        Next
        Return Math.Max(Theme.Px(Me, Theme.MantraCardMinHeight), total)
    End Function

    Private Shared Function Measure(text As String, font As Font, width As Integer) As Integer
        Return TextRenderer.MeasureText(If(text, ""), font, New Size(width, Integer.MaxValue), TextFormatFlags.WordBreak Or TextFormatFlags.TextBoxControl Or TextFormatFlags.NoPadding).Height
    End Function

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        Dim g = e.Graphics
        Theme.Quality(g)
        Dim box = New Rectangle(0, 0, Width - 1, Height - 1)
        Using path = Theme.Round(box, Theme.Px(Me, Theme.RadiusCard)),
              fill As New SolidBrush(If(_back, Theme.InfoFill, Theme.Card)),
              pen As New Pen(If(Focused, Theme.Focus, Theme.CardBorder), If(Focused, 2, 1))
            g.FillPath(fill, path)
            g.DrawPath(pen, path)
        End Using
        Dim pad = Theme.Px(Me, Theme.CardPadding)
        Dim textWide = TextWidth()
        Dim y = pad
        For Each block In Blocks()
            Dim tall = Measure(block.Item1, block.Item2, textWide)
            TextRenderer.DrawText(g, block.Item1, block.Item2, New Rectangle(pad, y, textWide, tall), block.Item3, TextFormatFlags.WordBreak Or TextFormatFlags.TextBoxControl Or TextFormatFlags.NoPadding)
            y += tall + block.Item4
        Next
    End Sub
End Class
