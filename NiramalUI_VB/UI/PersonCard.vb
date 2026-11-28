\xEF\xBB\xBFImports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Globalization
Imports System.Text.RegularExpressions
Imports System.Windows.Forms

''' <summary>Reusable birth-details card. Use one per person (boy / girl / single horoscope).</summary>
Public Class PersonCard
    Inherits Card

    Public ReadOnly NameBox As New ThemedTextBox()
    Public ReadOnly Gender As New SegmentedControl()
    Public ReadOnly Dob As New ThemedTextBox()
    Public ReadOnly Time As New ThemedTextBox()
    Public ReadOnly Meridiem As New SegmentedControl()
    Public ReadOnly PlaceBox As New PlaceCombo()
    Public ReadOnly Records As New ComboBox()
    Public ReadOnly SaveRecord As New ToggleSwitch()

    Public Event AddPlace As EventHandler
    Public Event EditPlace As EventHandler
    Public Event DeletePlace As EventHandler
    Public Event EditRecord As EventHandler

    Private Shared Function Lbl(t As String) As Label
        Dim l As New Label()
        l.Text = t
        l.AutoSize = True
        l.ForeColor = Theme.Muted
        l.Font = Theme.Small
        l.Margin = New Padding(0, 0, 0, 6)
        Return l
    End Function

    Private Shared Sub AddRow(t As TableLayoutPanel, c As Control, label As String, stretch As Boolean, gap As Integer)
        If label IsNot Nothing Then t.Controls.Add(Lbl(label))
        If stretch Then
            c.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        Else
            c.Anchor = AnchorStyles.Left
        End If
        c.Margin = New Padding(0, 0, 0, gap)
        t.Controls.Add(c)
    End Sub

    Private Function MiniBtn(text As String, w As Integer, rightGap As Integer) As RoundButton
        Dim b As New RoundButton()
        b.Kind = BtnKind.Secondary
        b.Text = text
        b.Size = New Size(w, 30)
        b.Font = Theme.Small
        b.Margin = New Padding(0, 0, rightGap, 0)
        Return b
    End Function

    Public Sub New(title As String, glyph As String, accent As Color, soft As Color, female As Boolean)
        Me.Padding = New Padding(24)

        ' heading
        Dim badge As New Label()
        badge.Text = glyph
        badge.Size = New Size(32, 32)
        badge.TextAlign = ContentAlignment.MiddleCenter
        badge.BackColor = soft
        badge.ForeColor = accent
        badge.Font = New Font("Segoe UI Symbol", 12.0F)
        badge.Margin = New Padding(0, 0, 10, 0)
        Using gp As New GraphicsPath()
            gp.AddEllipse(0, 0, 32, 32)
            badge.Region = New Region(gp)
        End Using
        Dim heading As New FlowLayoutPanel()
        heading.AutoSize = True
        heading.Dock = DockStyle.Top
        heading.WrapContents = False
        heading.Margin = Padding.Empty
        heading.Controls.Add(badge)
        Dim ttl As New Label()
        ttl.Text = title
        ttl.AutoSize = True
        ttl.Font = Theme.Section
        ttl.Margin = New Padding(0, 5, 0, 0)
        heading.Controls.Add(ttl)

        ' fields
        If female Then NameBox.Placeholder = "e.g. Neha Verma" Else NameBox.Placeholder = "e.g. Amit Sharma"
        Gender.Items = New String() {"Male", "Female"}
        Gender.AccentColor = accent
        Gender.Width = 200
        If female Then Gender.SelectedIndex = 1
        Dob.Placeholder = "DD.MM.YYYY"
        Time.Placeholder = "hh.mm"
        Meridiem.Items = New String() {"AM", "PM"}
        Meridiem.AccentColor = accent
        Meridiem.Width = 120
        Meridiem.Height = 42
        Records.DropDownStyle = ComboBoxStyle.DropDownList
        Records.FlatStyle = FlatStyle.Flat
        Records.Width = 200
        Records.Font = Theme.Body
        Records.BackColor = Theme.Bg
        Records.Items.Add(If(female, "Birth record of girls", "Birth record of boys"))
        Records.SelectedIndex = 0
        SaveRecord.Text = "Save record"

        Dim t As New TableLayoutPanel()
        t.Dock = DockStyle.Fill
        t.ColumnCount = 1
        t.BackColor = Theme.Surface
        t.Margin = Padding.Empty
        t.Padding = New Padding(0, 12, 0, 0)
        t.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))

        AddRow(t, NameBox, "Full name", True, 14)
        AddRow(t, Gender, "Gender", False, 14)

        ' date + time row
        Dim grid As New TableLayoutPanel()
        grid.AutoSize = True
        grid.ColumnCount = 3
        grid.RowCount = 2
        grid.Margin = New Padding(0, 0, 0, 14)
        grid.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        grid.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        grid.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 100))
        grid.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 128))
        Dim lt As Label = Lbl("Time (hh.mm)")
        grid.Controls.Add(Lbl("Date of birth"), 0, 0)
        grid.Controls.Add(lt, 1, 0)
        grid.SetColumnSpan(lt, 2)
        Dob.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        Time.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        Dob.Margin = New Padding(0, 0, 8, 0)
        Time.Margin = New Padding(0, 0, 8, 0)
        Meridiem.Margin = Padding.Empty
        grid.Controls.Add(Dob, 0, 1)
        grid.Controls.Add(Time, 1, 1)
        grid.Controls.Add(Meridiem, 2, 1)
        t.Controls.Add(grid)

        AddRow(t, PlaceBox, "Place of birth", True, 8)

        Dim mini As New FlowLayoutPanel()
        mini.AutoSize = True
        mini.WrapContents = False
        mini.Margin = New Padding(0, 0, 0, 18)
        Dim bAdd As RoundButton = MiniBtn("+ Add", 76, 8)
        Dim bEdit As RoundButton = MiniBtn("Edit", 76, 8)
        Dim bDel As RoundButton = MiniBtn("Delete", 76, 8)
        AddHandler bAdd.Click, AddressOf OnAddPlace
        AddHandler bEdit.Click, AddressOf OnEditPlace
        AddHandler bDel.Click, AddressOf OnDeletePlace
        mini.Controls.Add(bAdd)
        mini.Controls.Add(bEdit)
        mini.Controls.Add(bDel)
        t.Controls.Add(mini)

        Dim rec As New FlowLayoutPanel()
        rec.AutoSize = True
        rec.WrapContents = False
        rec.Margin = Padding.Empty
        Dim bRec As RoundButton = MiniBtn("Edit", 64, 16)
        bRec.Margin = New Padding(8, 0, 16, 0)
        AddHandler bRec.Click, AddressOf OnEditRecord
        SaveRecord.Margin = New Padding(0, 1, 0, 0)
        rec.Controls.Add(Records)
        rec.Controls.Add(bRec)
        rec.Controls.Add(SaveRecord)
        t.Controls.Add(rec)

        Me.Controls.Add(t)
        Me.Controls.Add(heading)
    End Sub

    Private Sub OnAddPlace(sender As Object, e As EventArgs)
        RaiseEvent AddPlace(Me, e)
    End Sub
    Private Sub OnEditPlace(sender As Object, e As EventArgs)
        RaiseEvent EditPlace(Me, e)
    End Sub
    Private Sub OnDeletePlace(sender As Object, e As EventArgs)
        RaiseEvent DeletePlace(Me, e)
    End Sub
    Private Sub OnEditRecord(sender As Object, e As EventArgs)
        RaiseEvent EditRecord(Me, e)
    End Sub

    ''' <summary>Inline validation: red borders, no popups. Returns True when all fields are valid.</summary>
    Public Function IsValid() As Boolean
        Dim d As DateTime
        NameBox.HasError = String.IsNullOrEmpty(NameBox.Text.Trim())
        Dob.HasError = Not DateTime.TryParseExact(Dob.Text.Trim(), "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, d)
        Time.HasError = Not Regex.IsMatch(Time.Text.Trim(), "^([01]?\d|2[0-3])\.[0-5]\d$")
        PlaceBox.HasError = String.IsNullOrEmpty(PlaceBox.Text.Trim())
        Return Not (NameBox.HasError OrElse Dob.HasError OrElse Time.HasError OrElse PlaceBox.HasError)
    End Function
End Class
