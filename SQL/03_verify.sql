-- Access row counts captured when this script was generated, vs SQL Server.
-- Checksum is SQL-only (re-run to compare two SQL loads). Access has no matching checksum.
-- Checksum skips NVARCHAR(MAX)/VARCHAR(MAX) and IDENTITY (RowId). Requires SQL Server 2017+.
USE NirmalaDB;
GO
DECLARE @Expected TABLE (TableName sysname NOT NULL, ExpectedRows int NOT NULL);
INSERT INTO @Expected (TableName, ExpectedRows) VALUES (N'Aspect_of_Planets', 27);
INSERT INTO @Expected (TableName, ExpectedRows) VALUES (N'Brg_Reading', 44);
INSERT INTO @Expected (TableName, ExpectedRows) VALUES (N'Combustion_4_Uday_Astha', 1262);
INSERT INTO @Expected (TableName, ExpectedRows) VALUES (N'Dasa_Lordship_Reading', 108);
INSERT INTO @Expected (TableName, ExpectedRows) VALUES (N'Dasa_Reading', 94);
INSERT INTO @Expected (TableName, ExpectedRows) VALUES (N'Gochar_Phal8Plts', 12);
INSERT INTO @Expected (TableName, ExpectedRows) VALUES (N'Graha_Yuti', 35);
INSERT INTO @Expected (TableName, ExpectedRows) VALUES (N'House_Reading', 36);
INSERT INTO @Expected (TableName, ExpectedRows) VALUES (N'Lal_Kitab_Digits', 110);
INSERT INTO @Expected (TableName, ExpectedRows) VALUES (N'Lrd12xHs12_Reading', 144);
INSERT INTO @Expected (TableName, ExpectedRows) VALUES (N'MatchDet', 36);
INSERT INTO @Expected (TableName, ExpectedRows) VALUES (N'Misc', 182);
INSERT INTO @Expected (TableName, ExpectedRows) VALUES (N'Mutual_Aspects_of_Plts', 245);
INSERT INTO @Expected (TableName, ExpectedRows) VALUES (N'Nak27_Reading', 28);
INSERT INTO @Expected (TableName, ExpectedRows) VALUES (N'NakCharan108_Reading', 109);
INSERT INTO @Expected (TableName, ExpectedRows) VALUES (N'Numerology_Reading', 71);
INSERT INTO @Expected (TableName, ExpectedRows) VALUES (N'Palmistry', 101);
INSERT INTO @Expected (TableName, ExpectedRows) VALUES (N'Place', 886);
INSERT INTO @Expected (TableName, ExpectedRows) VALUES (N'Plt9xHs12_Reading', 109);
INSERT INTO @Expected (TableName, ExpectedRows) VALUES (N'Plt9xSign12_Reading', 108);
INSERT INTO @Expected (TableName, ExpectedRows) VALUES (N'RasPrves9plts1950_2100', 32101);
INSERT INTO @Expected (TableName, ExpectedRows) VALUES (N'Record_F_Natives', 3720);
INSERT INTO @Expected (TableName, ExpectedRows) VALUES (N'Sign_Reading', 13);
INSERT INTO @Expected (TableName, ExpectedRows) VALUES (N'Sign_Reading_Rnd', 101);
INSERT INTO @Expected (TableName, ExpectedRows) VALUES (N'Uday_Astha', 1262);
INSERT INTO @Expected (TableName, ExpectedRows) VALUES (N'Upay', 9);
INSERT INTO @Expected (TableName, ExpectedRows) VALUES (N'VivahMuhurtaDates', 25);
INSERT INTO @Expected (TableName, ExpectedRows) VALUES (N'VivahMuhurtaPuja', 190);
INSERT INTO @Expected (TableName, ExpectedRows) VALUES (N'Yogas', 214);
CREATE TABLE #Actual (TableName sysname NOT NULL, ActualRows int NOT NULL, SqlChecksum int NULL);
DECLARE @name sysname, @sql nvarchar(max), @cols nvarchar(max);
DECLARE c CURSOR LOCAL FAST_FORWARD FOR SELECT TableName FROM @Expected;
OPEN c;
FETCH NEXT FROM c INTO @name;
WHILE @@FETCH_STATUS = 0
BEGIN
    SELECT @cols = STRING_AGG(CAST(QUOTENAME(name) AS nvarchar(max)), N',') WITHIN GROUP (ORDER BY column_id)
    FROM sys.columns
    WHERE object_id = OBJECT_ID(QUOTENAME(@name))
      AND is_identity = 0
      AND is_computed = 0
      AND max_length <> -1;
    IF @cols IS NULL
        SET @sql = N'INSERT INTO #Actual (TableName, ActualRows, SqlChecksum) SELECT @n, COUNT(*), NULL FROM dbo.' + QUOTENAME(@name) + N';';
    ELSE
        SET @sql = N'INSERT INTO #Actual (TableName, ActualRows, SqlChecksum) SELECT @n, COUNT(*), CHECKSUM_AGG(BINARY_CHECKSUM(' + @cols + N')) FROM dbo.' + QUOTENAME(@name) + N';';
    EXEC sp_executesql @sql, N'@n sysname', @n = @name;
    FETCH NEXT FROM c INTO @name;
END
CLOSE c;
DEALLOCATE c;
SELECT e.TableName, e.ExpectedRows, a.ActualRows, a.SqlChecksum,
       CASE WHEN a.ActualRows IS NULL THEN N'MISSING' WHEN e.ExpectedRows = a.ActualRows THEN N'OK' ELSE N'MISMATCH' END AS RowCheck
FROM @Expected e
LEFT JOIN #Actual a ON a.TableName = e.TableName
ORDER BY e.TableName;
DROP TABLE #Actual;
