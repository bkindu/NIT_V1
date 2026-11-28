Imports System
Imports System.Collections.Generic

''' <summary>Writes only the rows the parser marked importable. A blocked yearly file is not written.</summary>
Public NotInheritable Class FileImportService
    Private ReadOnly _batches As New ImportBatchRepository()
    Private ReadOnly _specials As New MuhuratSpecialRepository()
    Private ReadOnly _dosha As New DoshaPeriodRepository()
    Private ReadOnly _chandra As New ChandraMasaRepository()
    Private ReadOnly _guru As New GuruTransitRepository()
    Private ReadOnly _vivah As New VivahMuhurtaRepository()
    Private ReadOnly _panchang As New PanchangDailyRepository()

    Public Function Commit(preview As ImportPreview, fileName As String, dateFormat As String, placeKey As String) As String
        If preview Is Nothing Then Return "Nothing to import."
        If preview.Blocked Then Return If(preview.BlockReason, "This file was not imported.")
        Dim ready = preview.Importable()
        If ready = 0 Then Return "No valid rows to import."
        Dim batchId = _batches.Begin(fileName, preview.Kind, preview.Lines.Count)
        Dim ok = 0
        Dim failed = 0
        For Each line In preview.Lines
            If Not line.CanImport Then Continue For
            Try
                If preview.ParsedDays IsNot Nothing Then
                    Dim day = preview.ParsedDays(line.LineNumber - 1)
                    _panchang.UpsertParsed(batchId, day, placeKey)
                Else
                    Write(preview.Kind, batchId, line, dateFormat, placeKey)
                End If
                ok += 1
            Catch ex As Exception
                failed += 1
                line.Status = "Error"
                line.Message = ex.Message
                line.CanImport = False
            End Try
        Next
        Dim status = If(failed = 0, "imported", "partial")
        _batches.Finish(batchId, ok, failed + (preview.Lines.Count - ready), status)
        Return "Batch " & batchId.ToString() & " imported " & ok.ToString() & " row(s)."
    End Function

    Public Function History() As List(Of ImportBatchRow)
        Return _batches.Recent()
    End Function

    Public Sub Undo(batchId As Long)
        _batches.Undo(batchId)
    End Sub

    Private Sub Write(kind As String, batchId As Long, line As ImportLine, dateFormat As String, placeKey As String)
        If kind = ImportParsers.SpecialKind Then
            _specials.Insert(batchId, line, dateFormat)
        ElseIf kind = ImportParsers.DoshaKind Then
            _dosha.Insert(batchId, line, dateFormat)
        ElseIf kind = ImportParsers.ChandraKind Then
            _chandra.Insert(batchId, line, dateFormat)
        ElseIf kind = ImportParsers.GuruKind Then
            _guru.Insert(batchId, line, dateFormat)
        ElseIf kind = ImportParsers.VivahDateKind Then
            _vivah.InsertDate(batchId, line, dateFormat)
        ElseIf kind = ImportParsers.VivahLagnaKind Then
            _vivah.InsertLagna(batchId, line, dateFormat)
        ElseIf kind = ImportParsers.PanchangKind Then
            _panchang.Insert(batchId, line, dateFormat, placeKey)
        ElseIf kind = ImportParsers.DetailKind OrElse kind = ImportParsers.SunriseKind Then
            Return
        Else
            Throw New InvalidOperationException("Unknown file type.")
        End If
    End Sub
End Class
