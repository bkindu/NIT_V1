Imports System.Drawing
Imports System.Globalization
Imports System.Windows.Forms

''' <summary>Date field in dd.mm.yyyy with a calendar icon and a popup calendar.</summary>
Public Class ModernDatePicker
    Inherits UserControl

    Private ReadOnly _field As New ModernTextBox()
    Private ReadOnly _popup As New ToolStripDropDown()
    Private ReadOnly _month As New MonthCalendar()
    Private ReadOnly _host As New ToolStripControlHost(_month)

    ''' <summary>Raised when the date text changes.</summary>
    Public Event ValueChanged As EventHandler

    ''' <summary>Creates a date field with the placeholder "Select date".</summary>
    Public Sub New()
        Height = Theme.InputHeight
        _field.Dock = DockStyle.Fill
        _field.Placeholder = "Select date"
        _field.TrailingGlyph = Glyph.Calendar
        _month.MaxSelectionCount = 1
        _host.Margin = Padding.Empty
        _host.Padding = Padding.Empty
        _popup.Items.Add(_host)
        _popup.Padding = Padding.Empty
        Controls.Add(_field)
        AddHandler _field.ValueChanged, Sub()
                                             ErrorText = ""
                                             RaiseEvent ValueChanged(Me, EventArgs.Empty)
                                         End Sub
        AddHandler _field.TrailingClick, AddressOf OpenCalendar
        AddHandler _month.DateSelected, AddressOf OnDateSelected
    End Sub

    ''' <summary>Text in dd.mm.yyyy.</summary>
    Public Overrides Property Text As String
        Get
            Return _field.Text
        End Get
        Set(value As String)
            _field.Text = If(value, "")
        End Set
    End Property

    ''' <summary>Validation message. Empty clears the red border.</summary>
    Public Property ErrorText As String
        Get
            Return _field.ErrorText
        End Get
        Set(value As String)
            _field.ErrorText = If(value, "")
        End Set
    End Property

    ''' <summary>Parsed date when the text is a real calendar day.</summary>
    Public ReadOnly Property SelectedDate As Date?
        Get
            Dim parsed As Date
            If TryParse(Text, parsed) Then Return parsed
            Return Nothing
        End Get
    End Property

    ''' <summary>True when the text is empty or a real dd.mm.yyyy date.</summary>
    Public ReadOnly Property IsValid As Boolean
        Get
            If Text.Trim() = "" Then Return True
            Dim parsed As Date
            Return TryParse(Text, parsed)
        End Get
    End Property

    ''' <summary>Parses dd.mm.yyyy. Incomplete or impossible dates return false.</summary>
    Public Shared Function TryParse(text As String, ByRef value As Date) As Boolean
        value = Date.MinValue
        If text Is Nothing Then Return False
        Dim parts = text.Trim().Split("."c)
        If parts.Length <> 3 Then Return False
        Dim day As Integer
        Dim month As Integer
        Dim year As Integer
        If Not Integer.TryParse(parts(0), day) Then Return False
        If Not Integer.TryParse(parts(1), month) Then Return False
        If Not Integer.TryParse(parts(2), year) Then Return False
        If year < 1600 OrElse year > 2400 Then Return False
        Try
            value = New Date(year, month, day)
            Return True
        Catch ex As ArgumentOutOfRangeException
            Return False
        End Try
    End Function

    ''' <summary>Formats a date as dd.mm.yyyy.</summary>
    Public Shared Function FormatDate(value As Date) As String
        Return value.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture)
    End Function

    Private Sub OpenCalendar(sender As Object, e As EventArgs)
        Dim current As Date
        If TryParse(Text, current) Then _month.SetDate(current)
        _popup.Show(_field, New Point(0, _field.Height))
    End Sub

    Private Sub OnDateSelected(sender As Object, e As DateRangeEventArgs)
        Text = FormatDate(e.Start)
        _popup.Close()
        RaiseEvent ValueChanged(Me, EventArgs.Empty)
    End Sub
End Class
