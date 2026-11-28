Imports System
Imports System.Collections.Generic
Imports System.Windows.Forms

''' <summary>
''' Screen: Varsh Phal dashboard.
''' File: Nirmala.Ui\Views\VarshPhalDashboardView.vb
''' The annual reading is the stored Text Ganit. This file only splits that text onto the report sheet.
''' SummaryStrip = year of age, date of birth, place, nakshatra.
''' ReportSection Annual reading = the rest of the stored lines.
''' </summary>
Public Class VarshPhalDashboardView
    Inherits UserControl
    Implements IPrintableView

    Private ReadOnly _text As String

    ''' <summary>Raised when Print or Export PDF should open the stored Varsh Phal report.</summary>
    Public Event PrintRequested(kind As String)

    ''' <summary>Raised when Back to Entry is clicked.</summary>
    Public Event BackRequested As EventHandler

    Public ReadOnly Property PrintableKind As String Implements IPrintableView.PrintableKind
        Get
            Return If(ReportShelf.HasText("VARSH"), "VARSH", "")
        End Get
    End Property

    Public Function PreparePrintKind() As String Implements IPrintableView.PreparePrintKind
        Return PrintableKind
    End Function

    ''' <summary>Creates the dashboard from the report the calculation already wrote.</summary>
    Public Sub New(reportText As String)
        _text = If(reportText, "")
        Dock = DockStyle.Fill
        BackColor = Theme.Window
        Build()
    End Sub

    Private Sub Build()
        SuspendLayout()
        Dim header As New ReportHeader("Varsh Phal")
        header.Subject = SubjectLine()
        Dim canPrint = ReportShelf.HasText("VARSH")
        header.AddButton(Command("Back to Entry", False, Sub() RaiseEvent BackRequested(Me, EventArgs.Empty)))
        header.AddPrintActions(canPrint, Sub() RaiseEvent PrintRequested("VARSH"))
        Dim page As New ReportPage()
        page.SetHeader(header)
        page.Add(Summary())
        page.Add(Reading())
        page.Add(New ReportFooter())
        Controls.Add(page)
        ResumeLayout(True)
    End Sub

    Private Function Summary() As Control
        Dim strip As New SummaryStrip()
        strip.SetItems(New KeyValuePair(Of String, String)() {
            Item("Year of age", YearOfAge()),
            Item("Date of birth", BirthLine()),
            Item("Place", PlaceLine()),
            Item("Nakshatra", NakshatraLine())
        })
        Return strip
    End Function

    Private Function Reading() As Control
        Dim section As New ReportSection("Annual reading")
        Dim lines = ReportText.CleanLines(_text.Replace(vbCrLf, vbLf).Replace(vbCr, vbLf).Split(ChrW(10)))
        If lines.Count = 0 Then
            section.SetBody(New NoteBox(ReportText.Missing, False))
        Else
            section.SetBody(New NarrativeBlock(String.Join(Environment.NewLine, lines)))
        End If
        Return section
    End Function

    Private Function SubjectLine() As String
        Dim name = After("VARSH PHAL OF ")
        If name = "" Then Return "Stored Varsh Phal report"
        Return name
    End Function

    Private Function YearOfAge() As String
        Return After("year of age =").TrimEnd(")"c).Trim()
    End Function

    Private Function BirthLine() As String
        Dim line = After("Dt of birth :")
        Dim placeAt = line.IndexOf("Place :", StringComparison.OrdinalIgnoreCase)
        If placeAt >= 0 Then line = line.Substring(0, placeAt)
        Return line.Trim()
    End Function

    Private Function PlaceLine() As String
        Return After("Place :")
    End Function

    Private Function NakshatraLine() As String
        Return After("NAKSHATRA")
    End Function

    Private Function After(token As String) As String
        Dim at = _text.IndexOf(token, StringComparison.OrdinalIgnoreCase)
        If at < 0 Then Return ""
        Dim rest = _text.Substring(at + token.Length).Trim()
        If token.Equals("NAKSHATRA", StringComparison.OrdinalIgnoreCase) Then
            Dim eq = rest.IndexOf("="c)
            If eq >= 0 Then rest = rest.Substring(eq + 1).Trim()
        End If
        Dim lineEnd = rest.IndexOfAny(New Char() {ChrW(10), ChrW(13)})
        If lineEnd >= 0 Then rest = rest.Substring(0, lineEnd)
        Return rest.Trim()
    End Function

    Private Shared Function Item(label As String, value As String) As KeyValuePair(Of String, String)
        Return New KeyValuePair(Of String, String)(label, If(value, ""))
    End Function

    Private Shared Function Command(text As String, primary As Boolean, handler As EventHandler, Optional enabled As Boolean = True) As ModernButton
        Dim button As New ModernButton With {
            .Text = text,
            .Role = If(primary, ButtonRole.Primary, ButtonRole.Secondary),
            .Width = Math.Max(96, 12 + text.Length * 8),
            .Height = Theme.ButtonHeight,
            .Enabled = enabled,
            .AccessibleName = text
        }
        If Not enabled Then button.AccessibleDescription = "Generate a report first"
        AddHandler button.Click, handler
        Return button
    End Function
End Class
