Imports System
Imports System.Collections.Generic
Imports System.Windows.Forms

''' <summary>
''' Screen: Lal Kitab dashboard.
''' File: Nirmala.Ui\Views\LalKitabVarshView.vb
''' Charts and notes are copied from the stored report. This file does not calculate houses.
''' SummaryStrip = year, birth, time, place, system.
''' ChartPanel = Janam Kundli and Varsh Kundli.
''' ReportSection Remedies = the remedy note already in the report.
''' </summary>
Public Class LalKitabVarshView
    Inherits UserControl
    Implements IPrintableView

    Private ReadOnly _sheet As LalKitabSheet

    ''' <summary>Raised when Print or Export PDF should open the stored Lal Kitab report.</summary>
    Public Event PrintRequested(kind As String)

    ''' <summary>Raised when Back to Entry is clicked.</summary>
    Public Event BackRequested As EventHandler

    Public ReadOnly Property PrintableKind As String Implements IPrintableView.PrintableKind
        Get
            Return If(ReportShelf.HasText("LALKITAB"), "LALKITAB", "")
        End Get
    End Property

    Public Function PreparePrintKind() As String Implements IPrintableView.PreparePrintKind
        Return PrintableKind
    End Function

    ''' <summary>Creates the dashboard from the report the calculation already wrote.</summary>
    Public Sub New(reportText As String)
        _sheet = LalKitabReport.Read(If(reportText, ""))
        Dock = DockStyle.Fill
        BackColor = Theme.Window
        Build()
    End Sub

    Private Sub Build()
        SuspendLayout()
        Dim header As New ReportHeader("Lal Kitab")
        Dim subject = "Varsh Phal of Native"
        If _sheet.SystemName <> "" Then subject &= " · " & _sheet.SystemName
        If _sheet.PageLabel <> "" Then subject &= " · " & _sheet.PageLabel
        header.Subject = subject
        Dim canPrint = ReportShelf.HasText("LALKITAB")
        header.AddButton(Command("Back to Entry", False, Sub() RaiseEvent BackRequested(Me, EventArgs.Empty)))
        header.AddPrintActions(canPrint, Sub() RaiseEvent PrintRequested("LALKITAB"))
        Dim page As New ReportPage()
        page.SetHeader(header)
        page.Add(Summary())
        page.Add(Charts())
        page.Add(Remedies())
        page.Add(New ReportFooter())
        Controls.Add(page)
        ResumeLayout(True)
    End Sub

    Private Function Summary() As Control
        Dim strip As New SummaryStrip()
        strip.SetItems(New KeyValuePair(Of String, String)() {
            Item("Year of age", _sheet.YearOfAge),
            Item("Date of birth", _sheet.BirthDate),
            Item("Birth time", _sheet.BirthTime),
            Item("Birth place", _sheet.Place),
            Item("System", _sheet.SystemName)
        })
        Return strip
    End Function

    Private Function Charts() As Control
        Dim section As New ReportSection("Charts")
        If Not _sheet.SplitOk Then
            section.SetBody(New NoteBox(ReportText.Missing, False))
            Return section
        End If
        Dim janam As New NorthIndianChart()
        janam.ChartTitle = "Janam Kundli"
        janam.ChartSubtitle = "Birth chart"
        janam.ShowDiagram(KundliDiagram.Read(_sheet.JanamChart), _sheet.JanamChart)
        Dim varsh As New NorthIndianChart()
        varsh.ChartTitle = "Varsh Kundli"
        varsh.ChartSubtitle = "Annual chart"
        varsh.ShowDiagram(KundliDiagram.Read(_sheet.VarshChart), _sheet.VarshChart)
        Dim panel As New ChartPanel()
        panel.ShowCharts(New NorthIndianChart() {janam, varsh})
        section.SetBody(panel)
        Return section
    End Function

    Private Function Remedies() As Control
        Dim section As New ReportSection("Remedies")
        Dim text = (_sheet.RemedyNote & Environment.NewLine & _sheet.Remainder).Trim()
        Dim lines = ReportText.CleanLines(text.Split({vbCrLf, vbLf, vbCr}, StringSplitOptions.None))
        If lines.Count = 0 Then
            section.SetBody(New NoteBox(ReportText.Missing, False))
        Else
            section.SetBody(New NarrativeBlock(String.Join(Environment.NewLine, lines)))
        End If
        Return section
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
