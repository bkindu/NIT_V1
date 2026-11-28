Imports System.Drawing
Imports System.Windows.Forms

''' <summary>
''' Short chart labels for the nine printed graha codes. Colors are a display palette only.
''' They are not a classical graha-color scheme and stay pending owner approval.
''' </summary>
Public NotInheritable Class GrahaMark
    Public ReadOnly Code As String
    Public ReadOnly ShortName As String
    Public ReadOnly Ink As Color

    Private Sub New(code As String, shortName As String, ink As Color)
        Me.Code = code
        Me.ShortName = shortName
        Me.Ink = ink
    End Sub

    Private Shared ReadOnly Marks As GrahaMark() = {
        New GrahaMark("SUR", "Su", Theme.NumberColor(1)),
        New GrahaMark("CHA", "Ch", Theme.NumberColor(2)),
        New GrahaMark("MGL", "Mg", Theme.NumberColor(3)),
        New GrahaMark("BUD", "Bd", Theme.NumberColor(4)),
        New GrahaMark("GUR", "Gu", Theme.NumberColor(5)),
        New GrahaMark("SUK", "Sk", Theme.NumberColor(6)),
        New GrahaMark("SAN", "Sa", Theme.NumberColor(7)),
        New GrahaMark("RAH", "Ra", Theme.NumberColor(8)),
        New GrahaMark("KET", "Ke", Theme.NumberColor(9))
    }

    ''' <summary>The nine grahas in print-code order.</summary>
    Public Shared ReadOnly Property All As GrahaMark()
        Get
            Return Marks
        End Get
    End Property

    ''' <summary>The mark for a printed code such as SUR, or nothing for any other token.</summary>
    Public Shared Function Find(code As String) As GrahaMark
        Dim mark As GrahaMark
        For Each mark In Marks
            If String.Equals(mark.Code, code, StringComparison.Ordinal) Then Return mark
        Next
        Return Nothing
    End Function

    ''' <summary>Draws two-letter names for known codes and leaves every other token unchanged.</summary>
    Public Shared Sub Draw(g As Graphics, text As String, bounds As Rectangle)
        If text Is Nothing OrElse text = "" OrElse bounds.Width < 8 Then Return
        Dim tokens = text.Split({" "c}, StringSplitOptions.RemoveEmptyEntries)
        Dim x = bounds.X
        Dim y = bounds.Y
        Dim lineHeight = 16
        Dim token As String
        For Each token In tokens
            Dim mark = Find(token)
            Dim caption = If(mark Is Nothing, token, mark.ShortName)
            Dim ink = If(mark Is Nothing, Theme.TextPrimary, mark.Ink)
            Dim size = TextRenderer.MeasureText(g, caption & " ", Theme.Small)
            If x > bounds.X AndAlso x + size.Width > bounds.Right Then
                x = bounds.X
                y += lineHeight
            End If
            If y + lineHeight > bounds.Bottom Then Exit For
            TextRenderer.DrawText(g, caption, Theme.Small, New Point(x, y), ink, TextFormatFlags.NoPadding)
            x += Math.Max(18, size.Width)
        Next
    End Sub

    ''' <summary>One row of the nine short names in their display colors.</summary>
    Public Shared Sub DrawLegend(g As Graphics, bounds As Rectangle)
        Dim x = bounds.X
        Dim mark As GrahaMark
        For Each mark In Marks
            If x + 24 > bounds.Right Then Exit For
            TextRenderer.DrawText(g, mark.ShortName, Theme.Small, New Rectangle(x, bounds.Y, 24, bounds.Height), mark.Ink, TextFormatFlags.Left Or TextFormatFlags.VerticalCenter)
            x += 26
        Next
    End Sub
End Class
