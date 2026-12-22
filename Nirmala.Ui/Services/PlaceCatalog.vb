Imports System.Collections.Generic
Imports System.Data
Imports Microsoft.Data.SqlClient

''' <summary>Reads place lines in the legacy comma format. Does not rewrite the place file.</summary>
Public NotInheritable Class PlaceCatalog
    ''' <summary>Same NirmalaDB connection as modDB / PanchangDb (App.config).</summary>
    Public Shared ReadOnly Property ConnectionText As String
        Get
            Return PanchangDb.ConnectionString()
        End Get
    End Property

    Private Shared _cachedLines As IReadOnlyList(Of String)

    Private Sub New()
    End Sub

    ''' <summary>Clears the in-memory place list so the next load reads fresh SQL rows.</summary>
    Public Shared Sub InvalidateCache()
        _cachedLines = Nothing
    End Sub

    ''' <summary>One legacy place line: Place,Country,Latt,Long,TimeZone,SMTCorr. Cached in memory.</summary>
    Public Shared Function LoadLines() As IReadOnlyList(Of String)
        Return LoadLines(False)
    End Function

    ''' <summary>Loads place lines, optionally bypassing the in-memory cache.</summary>
    Public Shared Function LoadLines(forceRefresh As Boolean) As IReadOnlyList(Of String)
        If Not forceRefresh AndAlso _cachedLines IsNot Nothing AndAlso _cachedLines.Count > 0 Then
            Return _cachedLines
        End If
        Dim lines As New List(Of String)()
        Using con As New SqlConnection(ConnectionText)
            Using cmd As New SqlCommand("SELECT Place, Country, Latt, [Long], TimeZone, SMTCorr FROM Place ORDER BY Place", con)
                con.Open()
                Using reader = cmd.ExecuteReader()
                    While reader.Read()
                        lines.Add(Field(reader, 0) & "," & Field(reader, 1) & "," & Field(reader, 2) & "," & Field(reader, 3) & "," & Field(reader, 4) & "," & Field(reader, 5))
                    End While
                End Using
            End Using
        End Using
        _cachedLines = lines
        Return lines
    End Function

    ''' <summary>Records matching every filled criterion. Empty criteria return the latest rows.</summary>
    Public Shared Function SearchRecords(birthDate As String, name As String, place As String, reference As String, remarks As String, serial As String) As DataTable
        Dim table As New DataTable()
        Dim sql = "SELECT TOP 200 SN, sBirth_Dt, Native_Name, Birth_Place, Addresses, Remarks, Gender, sBirth_Time FROM Record_F_Natives WHERE 1 = 1"
        Dim cmd As New SqlCommand()
        If birthDate <> "" Then
            sql &= " AND sBirth_Dt LIKE @dt"
            cmd.Parameters.AddWithValue("@dt", "%" & birthDate & "%")
        End If
        If name <> "" Then
            sql &= " AND Native_Name LIKE @name"
            cmd.Parameters.AddWithValue("@name", "%" & name & "%")
        End If
        If place <> "" Then
            sql &= " AND Birth_Place LIKE @place"
            cmd.Parameters.AddWithValue("@place", "%" & place & "%")
        End If
        If reference <> "" Then
            sql &= " AND Addresses LIKE @ref"
            cmd.Parameters.AddWithValue("@ref", "%" & reference & "%")
        End If
        If remarks <> "" Then
            sql &= " AND Remarks LIKE @rem"
            cmd.Parameters.AddWithValue("@rem", "%" & remarks & "%")
        End If
        If serial <> "" Then
            sql &= " AND CONVERT(nvarchar(20), SN) LIKE @sn"
            cmd.Parameters.AddWithValue("@sn", "%" & serial & "%")
        End If
        sql &= " ORDER BY SN DESC"
        Using con As New SqlConnection(ConnectionText)
            cmd.Connection = con
            cmd.CommandText = sql
            Using adapter As New SqlDataAdapter(cmd)
                adapter.Fill(table)
            End Using
        End Using
        Return table
    End Function

    ''' <summary>Deletes Place rows with this name. Birth records are left as they are.</summary>
    Public Shared Function DeletePlace(placeName As String) As Integer
        If placeName Is Nothing OrElse placeName.Trim() = "" Then Return 0
        Using con As New SqlConnection(ConnectionText)
            Using cmd As New SqlCommand("DELETE FROM Place WHERE Place = @Place", con)
                cmd.Parameters.AddWithValue("@Place", placeName.Trim())
                con.Open()
                Dim removed = cmd.ExecuteNonQuery()
                If removed > 0 Then InvalidateCache()
                Return removed
            End Using
        End Using
    End Function

    Private Shared Function Field(reader As SqlDataReader, index As Integer) As String
        If reader.IsDBNull(index) Then Return ""
        Return reader.GetValue(index).ToString().Trim()
    End Function
End Class
