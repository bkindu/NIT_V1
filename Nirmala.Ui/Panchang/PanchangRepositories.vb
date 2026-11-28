Imports System
Imports System.Collections.Generic
Imports System.Globalization
Imports Microsoft.Data.SqlClient

Public NotInheritable Class ImportBatchRepository
    Public Function Begin(fileName As String, fileType As String, total As Integer) As Long
        Using connection = PanchangDb.Open()
            Using command = PanchangDb.Procedure(connection, "dbo.usp_import_batch_begin")
                command.Parameters.AddWithValue("@name", fileName)
                command.Parameters.AddWithValue("@type", fileType)
                command.Parameters.AddWithValue("@total", total)
                Return Convert.ToInt64(command.ExecuteScalar(), CultureInfo.InvariantCulture)
            End Using
        End Using
    End Function

    Public Sub Finish(id As Long, ok As Integer, errors As Integer, status As String)
        Using connection = PanchangDb.Open()
            Using command = PanchangDb.Procedure(connection, "dbo.usp_import_batch_finish")
                command.Parameters.AddWithValue("@ok", ok)
                command.Parameters.AddWithValue("@errors", errors)
                command.Parameters.AddWithValue("@status", status)
                command.Parameters.AddWithValue("@id", id)
                command.ExecuteNonQuery()
            End Using
        End Using
    End Sub

    Public Function Recent() As List(Of ImportBatchRow)
        Dim rows As New List(Of ImportBatchRow)()
        Using connection = PanchangDb.Open()
            Using command = PanchangDb.Procedure(connection, "dbo.usp_import_batch_recent")
                Using reader = command.ExecuteReader()
                    While reader.Read()
                        rows.Add(New ImportBatchRow With {
                            .Id = reader.GetInt64(0),
                            .FileName = reader.GetString(1),
                            .FileType = reader.GetString(2),
                            .RowsOk = reader.GetInt32(3),
                            .RowsError = reader.GetInt32(4),
                            .Status = reader.GetString(5),
                            .CreatedAt = reader.GetDateTime(6)
                        })
                    End While
                End Using
            End Using
        End Using
        Return rows
    End Function

    Public Sub Undo(id As Long)
        Using connection = PanchangDb.Open()
            Using command = PanchangDb.Procedure(connection, "dbo.usp_import_batch_undo")
                command.Parameters.AddWithValue("@id", id)
                command.ExecuteNonQuery()
            End Using
        End Using
    End Sub
End Class

Public NotInheritable Class MuhuratSpecialRepository
    Public Function ForRange(typeCode As String, fromDate As Date, toDate As Date) As List(Of SpecialMuhurat)
        Dim rows As New List(Of SpecialMuhurat)()
        Using connection = PanchangDb.Open()
            Using command = PanchangDb.Procedure(connection, "dbo.usp_muhurat_special_range")
                command.Parameters.AddWithValue("@type", typeCode)
                command.Parameters.AddWithValue("@fromDate", fromDate.Date)
                command.Parameters.AddWithValue("@toDate", toDate.Date)
                Using reader = command.ExecuteReader()
                    While reader.Read()
                        rows.Add(New SpecialMuhurat With {
                            .TypeCode = reader.GetString(0),
                            .Date = reader.GetDateTime(1).Date,
                            .FromTime = ReadTime(reader, 2),
                            .ToTime = ReadTime(reader, 3),
                            .Mode = reader.GetString(4),
                            .Remark = If(reader.IsDBNull(5), "", reader.GetString(5))
                        })
                    End While
                End Using
            End Using
        End Using
        Return rows
    End Function

    Public Sub Insert(batchId As Long, line As ImportLine, dateFormat As String)
        Using connection = PanchangDb.Open()
            Using command = PanchangDb.Procedure(connection, "dbo.usp_muhurat_special_insert")
                command.Parameters.AddWithValue("@type", ImportParsers.Cell(line, "type_code"))
                command.Parameters.AddWithValue("@date", DoshaPeriodRepository.DayOf(line, "muhurat_date", dateFormat))
                command.Parameters.AddWithValue("@fromTime", TimeOrNull(ImportParsers.Cell(line, "from_time")))
                command.Parameters.AddWithValue("@toTime", TimeOrNull(ImportParsers.Cell(line, "to_time")))
                command.Parameters.AddWithValue("@mode", ImportParsers.Cell(line, "mode"))
                command.Parameters.AddWithValue("@remark", ImportParsers.Cell(line, "remark"))
                command.Parameters.AddWithValue("@batch", batchId)
                command.ExecuteNonQuery()
            End Using
        End Using
    End Sub

    Private Shared Function ReadTime(reader As SqlDataReader, ordinal As Integer) As TimeSpan?
        If reader.IsDBNull(ordinal) Then Return Nothing
        Return reader.GetTimeSpan(ordinal)
    End Function

    Private Shared Function TimeOrNull(text As String) As Object
        Dim value As TimeSpan
        If ImportParsers.TryTime(text, value) Then Return value
        Return DBNull.Value
    End Function
End Class

Public NotInheritable Class DoshaPeriodRepository
    Public Function Covering(day As Date) As List(Of DoshaSpan)
        Dim rows As New List(Of DoshaSpan)()
        Using connection = PanchangDb.Open()
            Using command = PanchangDb.Procedure(connection, "dbo.usp_dosha_period_covering")
                command.Parameters.AddWithValue("@day", day.Date)
                Using reader = command.ExecuteReader()
                    While reader.Read()
                        rows.Add(New DoshaSpan With {
                            .Code = reader.GetString(0),
                            .Note = If(reader.IsDBNull(1), "", reader.GetString(1)),
                            .FromDate = reader.GetDateTime(2).Date,
                            .ToDate = reader.GetDateTime(3).Date
                        })
                    End While
                End Using
            End Using
        End Using
        Return rows
    End Function

    Public Sub Insert(batchId As Long, line As ImportLine, dateFormat As String)
        Using connection = PanchangDb.Open()
            Using command = PanchangDb.Procedure(connection, "dbo.usp_dosha_period_insert")
                command.Parameters.AddWithValue("@code", ImportParsers.Cell(line, "dosha_code"))
                command.Parameters.AddWithValue("@note", ImportParsers.Cell(line, "note"))
                command.Parameters.AddWithValue("@fromDate", DayOf(line, "from_date", dateFormat))
                command.Parameters.AddWithValue("@toDate", DayOf(line, "to_date", dateFormat))
                command.Parameters.AddWithValue("@batch", batchId)
                command.ExecuteNonQuery()
            End Using
        End Using
    End Sub

    Friend Shared Function DayOf(line As ImportLine, key As String, dateFormat As String) As Date
        Dim day As Date
        If Not MuhuratDate.TryParse(ImportParsers.Cell(line, key), dateFormat, day) Then day = Date.Today
        Return day.Date
    End Function
End Class

Public NotInheritable Class ChandraMasaRepository
    Public Function NameOn(day As Date) As String
        Using connection = PanchangDb.Open()
            Using command = PanchangDb.Procedure(connection, "dbo.usp_chandra_masa_name_on")
                command.Parameters.AddWithValue("@day", day.Date)
                Dim value = command.ExecuteScalar()
                If value Is Nothing OrElse value Is DBNull.Value Then Return ""
                Return Convert.ToString(value, CultureInfo.InvariantCulture)
            End Using
        End Using
    End Function

    Public Sub Insert(batchId As Long, line As ImportLine, dateFormat As String)
        Using connection = PanchangDb.Open()
            Using command = PanchangDb.Procedure(connection, "dbo.usp_chandra_masa_insert")
                command.Parameters.AddWithValue("@date", DoshaPeriodRepository.DayOf(line, "masa_date", dateFormat))
                command.Parameters.AddWithValue("@name", ImportParsers.Cell(line, "masa_name"))
                command.Parameters.AddWithValue("@batch", batchId)
                command.ExecuteNonQuery()
            End Using
        End Using
    End Sub
End Class

Public NotInheritable Class GuruTransitRepository
    Public Function RashiOn(day As Date) As Integer
        Using connection = PanchangDb.Open()
            Using command = PanchangDb.Procedure(connection, "dbo.usp_guru_transit_rashi_on")
                command.Parameters.AddWithValue("@day", day.Date)
                Dim value = command.ExecuteScalar()
                If value Is Nothing OrElse value Is DBNull.Value Then Return 0
                Return Convert.ToInt32(value, CultureInfo.InvariantCulture)
            End Using
        End Using
    End Function

    Public Sub Insert(batchId As Long, line As ImportLine, dateFormat As String)
        Using connection = PanchangDb.Open()
            Using command = PanchangDb.Procedure(connection, "dbo.usp_guru_transit_insert")
                command.Parameters.AddWithValue("@date", DoshaPeriodRepository.DayOf(line, "from_date", dateFormat))
                command.Parameters.AddWithValue("@rashi", Integer.Parse(ImportParsers.Cell(line, "rashi_no"), CultureInfo.InvariantCulture))
                command.Parameters.AddWithValue("@batch", batchId)
                command.ExecuteNonQuery()
            End Using
        End Using
    End Sub
End Class

Public NotInheritable Class VivahMuhurtaRepository
    Public Function Dates(fromDate As Date, toDate As Date, rashiNo As Integer, side As String) As List(Of VivahDateRow)
        Dim rows As New List(Of VivahDateRow)()
        Using connection = PanchangDb.Open()
            Using command = PanchangDb.Procedure(connection, "dbo.usp_vivah_date_range")
                command.Parameters.AddWithValue("@fromDate", fromDate.Date)
                command.Parameters.AddWithValue("@toDate", toDate.Date)
                command.Parameters.AddWithValue("@rashi", rashiNo)
                command.Parameters.AddWithValue("@side", If(side, "ALL"))
                Using reader = command.ExecuteReader()
                    While reader.Read()
                        rows.Add(New VivahDateRow With {
                            .Date = reader.GetDateTime(0).Date,
                            .RashiNo = reader.GetInt32(1),
                            .Side = reader.GetString(2)
                        })
                    End While
                End Using
            End Using
        End Using
        Return rows
    End Function

    Public Function Lagnas(day As Date) As List(Of VivahLagnaRow)
        Dim rows As New List(Of VivahLagnaRow)()
        Using connection = PanchangDb.Open()
            Using command = PanchangDb.Procedure(connection, "dbo.usp_vivah_lagna_day")
                command.Parameters.AddWithValue("@day", day.Date)
                Using reader = command.ExecuteReader()
                    While reader.Read()
                        rows.Add(New VivahLagnaRow With {
                            .Date = reader.GetDateTime(0).Date,
                            .SlotNo = reader.GetInt32(1),
                            .LagnaNo = reader.GetInt32(2),
                            .Remark = If(reader.IsDBNull(3), "", reader.GetString(3))
                        })
                    End While
                End Using
            End Using
        End Using
        Return rows
    End Function

    Public Sub InsertDate(batchId As Long, line As ImportLine, dateFormat As String)
        Using connection = PanchangDb.Open()
            Using command = PanchangDb.Procedure(connection, "dbo.usp_vivah_date_insert")
                command.Parameters.AddWithValue("@date", DoshaPeriodRepository.DayOf(line, "muhurat_date", dateFormat))
                command.Parameters.AddWithValue("@rashi", Integer.Parse(ImportParsers.Cell(line, "rashi_no"), CultureInfo.InvariantCulture))
                command.Parameters.AddWithValue("@side", ImportParsers.Cell(line, "side"))
                command.Parameters.AddWithValue("@batch", batchId)
                command.ExecuteNonQuery()
            End Using
        End Using
    End Sub

    Public Sub InsertLagna(batchId As Long, line As ImportLine, dateFormat As String)
        Using connection = PanchangDb.Open()
            Using command = PanchangDb.Procedure(connection, "dbo.usp_vivah_lagna_insert")
                command.Parameters.AddWithValue("@date", DoshaPeriodRepository.DayOf(line, "muhurat_date", dateFormat))
                command.Parameters.AddWithValue("@slot", Integer.Parse(ImportParsers.Cell(line, "slot_no"), CultureInfo.InvariantCulture))
                command.Parameters.AddWithValue("@lagna", Integer.Parse(ImportParsers.Cell(line, "lagna_no"), CultureInfo.InvariantCulture))
                command.Parameters.AddWithValue("@remark", ImportParsers.Cell(line, "remark"))
                command.Parameters.AddWithValue("@batch", batchId)
                command.ExecuteNonQuery()
            End Using
        End Using
    End Sub
End Class

Public NotInheritable Class PanchangDailyRepository
    Public Function Find(day As Date, placeKey As String) As PanchangSnapshot
        Using connection = PanchangDb.Open()
            Using command = PanchangDb.Procedure(connection, "dbo.usp_panchang_daily_find")
                command.Parameters.AddWithValue("@day", day.Date)
                command.Parameters.AddWithValue("@place", placeKey)
                Using reader = command.ExecuteReader()
                    If Not reader.Read() Then Return Nothing
                    Dim snap As New PanchangSnapshot With {
                        .FromTable = True,
                        .Date = day,
                        .PlaceKey = placeKey,
                        .Vaar = If(reader.IsDBNull(0), 0, reader.GetInt32(0)),
                        .Tithi = ReadString(reader, 1),
                        .TithiEnd = ReadClock(reader, 2),
                        .Nakshatra = ReadString(reader, 3),
                        .NakshatraEnd = ReadClock(reader, 4),
                        .Yoga = ReadString(reader, 5),
                        .YogaEnd = ReadClock(reader, 6),
                        .Karan = ReadString(reader, 7),
                        .KaranEnd = ReadClock(reader, 8),
                        .Paksha = ReadString(reader, 9),
                        .SaurMaas = ReadString(reader, 10),
                        .Samvat = If(reader.IsDBNull(11), "", reader.GetInt32(11).ToString(CultureInfo.InvariantCulture)),
                        .Ayan = ReadString(reader, 12),
                        .Gola = ReadString(reader, 13),
                        .Ritu = ReadString(reader, 14),
                        .ChandraMasa = ReadString(reader, 15),
                        .Sunrise = ReadClock(reader, 16),
                        .Sunset = ReadClock(reader, 17),
                        .Source = ReadString(reader, 18)
                    }
                    Return snap
                End Using
            End Using
        End Using
    End Function

    Public Sub Insert(batchId As Long, line As ImportLine, dateFormat As String, placeKey As String)
        Using connection = PanchangDb.Open()
            Using command = PanchangDb.Procedure(connection, "dbo.usp_panchang_daily_insert")
                command.Parameters.AddWithValue("@date", DoshaPeriodRepository.DayOf(line, "date", dateFormat))
                command.Parameters.AddWithValue("@place", placeKey)
                command.Parameters.AddWithValue("@vaar", NumberOrNull(ImportParsers.Cell(line, "vaar")))
                command.Parameters.AddWithValue("@sunrise", TimeOrNull(ImportParsers.Cell(line, "sunrise")))
                command.Parameters.AddWithValue("@sunset", TimeOrNull(ImportParsers.Cell(line, "sunset")))
                command.Parameters.AddWithValue("@tithiNo", NumberOrNull(ImportParsers.Cell(line, "tithi_no")))
                command.Parameters.AddWithValue("@tithi", ImportParsers.Cell(line, "tithi_name"))
                command.Parameters.AddWithValue("@tithiEnd", DateOrNull(ImportParsers.Cell(line, "tithi_end"), dateFormat))
                command.Parameters.AddWithValue("@nakNo", NumberOrNull(ImportParsers.Cell(line, "nakshatra_no")))
                command.Parameters.AddWithValue("@nak", ImportParsers.Cell(line, "nakshatra_name"))
                command.Parameters.AddWithValue("@nakEnd", DateOrNull(ImportParsers.Cell(line, "nakshatra_end"), dateFormat))
                command.Parameters.AddWithValue("@yogaNo", NumberOrNull(ImportParsers.Cell(line, "yoga_no")))
                command.Parameters.AddWithValue("@yoga", ImportParsers.Cell(line, "yoga_name"))
                command.Parameters.AddWithValue("@yogaEnd", DateOrNull(ImportParsers.Cell(line, "yoga_end"), dateFormat))
                command.Parameters.AddWithValue("@karanNo", NumberOrNull(ImportParsers.Cell(line, "karan_no")))
                command.Parameters.AddWithValue("@karan", ImportParsers.Cell(line, "karan_name"))
                command.Parameters.AddWithValue("@karanEnd", DateOrNull(ImportParsers.Cell(line, "karan_end"), dateFormat))
                command.Parameters.AddWithValue("@paksha", ImportParsers.Cell(line, "paksha"))
                command.Parameters.AddWithValue("@chandra", ImportParsers.Cell(line, "chandra_masa"))
                command.Parameters.AddWithValue("@saur", ImportParsers.Cell(line, "saur_masa"))
                command.Parameters.AddWithValue("@samvat", NumberOrNull(ImportParsers.Cell(line, "samvat")))
                command.Parameters.AddWithValue("@ayan", ImportParsers.Cell(line, "ayan"))
                command.Parameters.AddWithValue("@gola", ImportParsers.Cell(line, "gola"))
                command.Parameters.AddWithValue("@ritu", ImportParsers.Cell(line, "ritu"))
                command.Parameters.AddWithValue("@batch", batchId)
                command.ExecuteNonQuery()
            End Using
        End Using
    End Sub

    ''' <summary>Inserts or updates one parsed file day. A second import of the same date does not add a row.</summary>
    Public Sub UpsertParsed(batchId As Long, day As ParsedPanchangDay, placeKey As String)
        If day Is Nothing OrElse Not day.CanImport Then Return
        Using connection = PanchangDb.Open()
            Dim tithi = FirstSpan(day.Tithis)
            Dim nakshatra = FirstSpan(day.Nakshatras)
            Dim yoga = FirstSpan(day.Yogas)
            Dim karana = FirstSpan(day.Karanas)
            Using command = PanchangDb.Procedure(connection, "dbo.usp_panchang_daily_upsert")
                Dim keepSpan = day.Source = PanchangFileParser.SunriseSource
                Dim keepMasa = day.Source = PanchangFileParser.DetailSource
                command.Parameters.AddWithValue("@date", day.Date.Date)
                command.Parameters.AddWithValue("@place", placeKey)
                command.Parameters.AddWithValue("@vaar", If(day.Vaar = 0, DBNull.Value, CObj(day.Vaar)))
                command.Parameters.AddWithValue("@sunrise", If(day.HasSun, CObj(day.Sunrise.TimeOfDay), DBNull.Value))
                command.Parameters.AddWithValue("@sunset", If(day.Sunset = Date.MinValue, DBNull.Value, CObj(day.Sunset.TimeOfDay)))
                command.Parameters.AddWithValue("@keepSun", If(keepSpan, 1, 0))
                command.Parameters.AddWithValue("@keepSpan", If(keepSpan, 1, 0))
                command.Parameters.AddWithValue("@keepMasa", If(keepMasa, 1, 0))
                command.Parameters.AddWithValue("@tithiNo", SpanNumber(tithi))
                command.Parameters.AddWithValue("@tithi", SpanName(tithi))
                command.Parameters.AddWithValue("@tithiEnd", SpanEnd(tithi))
                command.Parameters.AddWithValue("@nakNo", SpanNumber(nakshatra))
                command.Parameters.AddWithValue("@nak", SpanName(nakshatra))
                command.Parameters.AddWithValue("@nakEnd", SpanEnd(nakshatra))
                command.Parameters.AddWithValue("@yogaNo", SpanNumber(yoga))
                command.Parameters.AddWithValue("@yoga", SpanName(yoga))
                command.Parameters.AddWithValue("@yogaEnd", SpanEnd(yoga))
                command.Parameters.AddWithValue("@karan", SpanName(karana))
                command.Parameters.AddWithValue("@karanEnd", SpanEnd(karana))
                command.Parameters.AddWithValue("@paksha", If(day.Paksha, ""))
                command.Parameters.AddWithValue("@chandra", If(day.ChandraMasa, ""))
                command.Parameters.AddWithValue("@saur", If(day.SaurMasa, ""))
                command.Parameters.AddWithValue("@ayan", If(day.Ayana, ""))
                command.Parameters.AddWithValue("@ritu", If(day.Ritu, ""))
                command.Parameters.AddWithValue("@batch", batchId)
                command.Parameters.AddWithValue("@source", If(day.Source, ""))
                command.ExecuteNonQuery()
            End Using
        End Using
    End Sub

    Private Shared Function FirstSpan(list As List(Of ParsedSpan)) As ParsedSpan
        If list Is Nothing OrElse list.Count = 0 Then Return Nothing
        Return list(0)
    End Function

    Private Shared Function SpanName(span As ParsedSpan) As String
        If span Is Nothing Then Return ""
        Return span.Name
    End Function

    Private Shared Function SpanNumber(span As ParsedSpan) As Object
        If span Is Nothing OrElse Not span.Number.HasValue Then Return DBNull.Value
        Return span.Number.Value
    End Function

    Private Shared Function SpanEnd(span As ParsedSpan) As Object
        If span Is Nothing OrElse span.End = Date.MinValue Then Return DBNull.Value
        Return span.End
    End Function

    Private Shared Function ReadString(reader As SqlDataReader, ordinal As Integer) As String
        If reader.IsDBNull(ordinal) Then Return ""
        Return reader.GetString(ordinal)
    End Function

    Private Shared Function ReadClock(reader As SqlDataReader, ordinal As Integer) As String
        If reader.IsDBNull(ordinal) Then Return ""
        Dim kind = reader.GetFieldType(ordinal)
        If kind Is GetType(TimeSpan) Then Return reader.GetTimeSpan(ordinal).ToString("hh\:mm", CultureInfo.InvariantCulture)
        If kind Is GetType(Date) Then Return reader.GetDateTime(ordinal).ToString("dd.MM HH:mm", CultureInfo.InvariantCulture)
        Return Convert.ToString(reader.GetValue(ordinal), CultureInfo.InvariantCulture)
    End Function

    Private Shared Function NumberOrNull(text As String) As Object
        Dim number As Integer
        If Integer.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, number) Then Return number
        Return DBNull.Value
    End Function

    Private Shared Function TimeOrNull(text As String) As Object
        Dim value As TimeSpan
        If ImportParsers.TryTime(text, value) Then Return value
        Return DBNull.Value
    End Function

    Private Shared Function DateOrNull(text As String, dateFormat As String) As Object
        Dim day As Date
        If MuhuratDate.TryParse(text, dateFormat & " HH:mm", day) Then Return day
        If Date.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.None, day) Then Return day
        Return DBNull.Value
    End Function
End Class
