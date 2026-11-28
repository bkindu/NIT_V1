Imports System.Collections.Generic
Imports System.Drawing
Imports System.Windows.Forms

''' <summary>Shared birth fields used by the Detailed Horoscope and Birth Details screens.</summary>
Public NotInheritable Class EntryFields
    Private Sub New()
    End Sub

    Public Const TopicHealth As String = "+HEALTH"

    ''' <summary>Topic captions in the Detailed Horoscope mockup, left column then right column.</summary>
    Public Shared Function Topics() As IReadOnlyList(Of String)
        Return New String() {
            "+HEALTH", "-HEALTH", "+NATURE", "-NATURE", "+STUDY", "-STUDY", "+CAREER", "-CAREER", "FATHER", "MOTHER", "+MARRIAGE",
            "-MARRIAGE", "+CHILDREN", "-CHILDREN", "+WEALTH", "-WEALTH", "+PROPERTY", "-PROPERTY", "MISC", "RELATIONS", "NOTHING"
        }
    End Function

    ''' <summary>Hours 01 to 12.</summary>
    Public Shared Function Hours() As IEnumerable(Of String)
        Dim list As New List(Of String)()
        Dim hour As Integer
        For hour = 1 To 12
            list.Add(hour.ToString("00"))
        Next
        Return list
    End Function

    ''' <summary>Minutes 00 to 59.</summary>
    Public Shared Function Minutes() As IEnumerable(Of String)
        Dim list As New List(Of String)()
        Dim minute As Integer
        For minute = 0 To 59
            list.Add(minute.ToString("00"))
        Next
        Return list
    End Function

    ''' <summary>Uses the list already loaded, or reads the Place table when that list is empty.</summary>
    Public Shared Function EnsurePlaces(current As IReadOnlyList(Of String)) As IReadOnlyList(Of String)
        If current IsNot Nothing AndAlso current.Count > 0 Then Return current
        Try
            Return PlaceCatalog.LoadLines()
        Catch
            Return New List(Of String)()
        End Try
    End Function

    ''' <summary>Fills a list from the place catalog and selects the Patiala line when present.</summary>
    Public Shared Sub BindPlaces(list As ListBox, lines As IReadOnlyList(Of String), box As ModernTextBox)
        list.Items.Clear()
        Dim line As String
        Dim patiala As String = ""
        For Each line In lines
            list.Items.Add(line)
            If patiala = "" AndAlso line.StartsWith("PATIALA,", StringComparison.OrdinalIgnoreCase) Then patiala = line
        Next
        If patiala <> "" Then
            box.Text = patiala
            list.SelectedItem = patiala
        ElseIf list.Items.Count > 0 Then
            box.Text = CStr(list.Items(0))
        End If
    End Sub

    ''' <summary>Keeps the place list to rows that contain the typed text.</summary>
    Public Shared Sub FilterPlaces(list As ListBox, lines As IReadOnlyList(Of String), typed As String)
        Dim query = If(typed, "").Trim()
        If query.Contains(","c) Then query = ""
        list.BeginUpdate()
        list.Items.Clear()
        Dim line As String
        For Each line In lines
            If query = "" OrElse line.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0 Then list.Items.Add(line)
        Next
        list.EndUpdate()
    End Sub

    ''' <summary>Muted caption above a field.</summary>
    Public Shared Function Caption(text As String) As Label
        Return New Label With {
            .Text = text,
            .AutoSize = True,
            .ForeColor = Theme.BodyText,
            .Font = Theme.LabelFont,
            .Margin = New Padding(0, 8, 0, 4)
        }
    End Function

    ''' <summary>Paints the short blue underline used under a page title.</summary>
    Public Shared Sub PaintUnderline(g As Graphics, x As Integer, y As Integer, width As Integer)
        Using pen As New Pen(Theme.Primary, 3.0F)
            g.DrawLine(pen, x, y, x + width, y)
        End Using
    End Sub
End Class
