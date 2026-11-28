-- Panchang tables and procedures for the existing SQL Server database NirmalaDB.
-- Run this whole file in SSMS or sqlcmd against NirmalaDB. Safe to run again.
-- No sample muhurat or dosha rows. Charts are not touched.
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO
USE NirmalaDB;
GO

IF OBJECT_ID(N'dbo.import_batch', N'U') IS NULL
CREATE TABLE dbo.import_batch (
    id            BIGINT IDENTITY(1,1) NOT NULL,
    file_name     NVARCHAR(260) NOT NULL,
    file_type     NVARCHAR(40)  NOT NULL,
    rows_total    INT NOT NULL CONSTRAINT DF_import_batch_total DEFAULT (0),
    rows_ok       INT NOT NULL CONSTRAINT DF_import_batch_ok DEFAULT (0),
    rows_error    INT NOT NULL CONSTRAINT DF_import_batch_error DEFAULT (0),
    status        NVARCHAR(20) NOT NULL,
    created_at    DATETIME2 NOT NULL CONSTRAINT DF_import_batch_created DEFAULT (SYSUTCDATETIME()),
    CONSTRAINT PK_import_batch PRIMARY KEY CLUSTERED (id)
);
GO

IF OBJECT_ID(N'dbo.muhurat_type', N'U') IS NULL
CREATE TABLE dbo.muhurat_type (
    code  NVARCHAR(20) NOT NULL,
    title NVARCHAR(80) NOT NULL,
    CONSTRAINT PK_muhurat_type PRIMARY KEY CLUSTERED (code)
);
GO

MERGE dbo.muhurat_type AS target
USING (VALUES
    (N'GRIH_ARAMBH', N'Grih Arambh'),
    (N'NEW_PARVESH', N'New Griha Parvesh'),
    (N'OLD_PARVESH', N'Old Griha Parvesh'),
    (N'SHOP', N'Shop'),
    (N'VIVAH', N'Marriage')
) AS source (code, title)
ON target.code = source.code
WHEN MATCHED THEN UPDATE SET title = source.title
WHEN NOT MATCHED THEN INSERT (code, title) VALUES (source.code, source.title);
GO

IF OBJECT_ID(N'dbo.muhurat_special', N'U') IS NULL
CREATE TABLE dbo.muhurat_special (
    id              BIGINT IDENTITY(1,1) NOT NULL,
    type_code       NVARCHAR(20) NOT NULL,
    muhurat_date    DATE NOT NULL,
    from_time       TIME(0) NULL,
    to_time         TIME(0) NULL,
    mode            NVARCHAR(10) NOT NULL,
    remark          NVARCHAR(400) NOT NULL CONSTRAINT DF_muhurat_special_remark DEFAULT (N''),
    import_batch_id BIGINT NULL,
    CONSTRAINT PK_muhurat_special PRIMARY KEY CLUSTERED (id),
    CONSTRAINT UQ_muhurat_special UNIQUE (type_code, muhurat_date, from_time, to_time),
    CONSTRAINT CK_muhurat_special_mode CHECK (mode IN (N'UPTO', N'AFTER', N'RANGE', N'ALL_DAY'))
);
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_muhurat_special_date' AND object_id = OBJECT_ID(N'dbo.muhurat_special'))
    CREATE INDEX IX_muhurat_special_date ON dbo.muhurat_special (muhurat_date);
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_muhurat_special_batch' AND object_id = OBJECT_ID(N'dbo.muhurat_special'))
    CREATE INDEX IX_muhurat_special_batch ON dbo.muhurat_special (import_batch_id);
GO

IF OBJECT_ID(N'dbo.dosha_period', N'U') IS NULL
CREATE TABLE dbo.dosha_period (
    id              BIGINT IDENTITY(1,1) NOT NULL,
    dosha_code      NVARCHAR(40) NOT NULL,
    note            NVARCHAR(400) NOT NULL CONSTRAINT DF_dosha_period_note DEFAULT (N''),
    from_date       DATE NOT NULL,
    to_date         DATE NOT NULL,
    import_batch_id BIGINT NULL,
    CONSTRAINT PK_dosha_period PRIMARY KEY CLUSTERED (id)
);
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_dosha_period_dates' AND object_id = OBJECT_ID(N'dbo.dosha_period'))
    CREATE INDEX IX_dosha_period_dates ON dbo.dosha_period (from_date, to_date);
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_dosha_period_batch' AND object_id = OBJECT_ID(N'dbo.dosha_period'))
    CREATE INDEX IX_dosha_period_batch ON dbo.dosha_period (import_batch_id);
GO

IF OBJECT_ID(N'dbo.chandra_masa_start', N'U') IS NULL
CREATE TABLE dbo.chandra_masa_start (
    id              BIGINT IDENTITY(1,1) NOT NULL,
    masa_date       DATE NOT NULL,
    masa_name       NVARCHAR(40) NOT NULL,
    import_batch_id BIGINT NULL,
    CONSTRAINT PK_chandra_masa_start PRIMARY KEY CLUSTERED (id),
    CONSTRAINT UQ_chandra_masa_start UNIQUE (masa_date)
);
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_chandra_masa_batch' AND object_id = OBJECT_ID(N'dbo.chandra_masa_start'))
    CREATE INDEX IX_chandra_masa_batch ON dbo.chandra_masa_start (import_batch_id);
GO

IF OBJECT_ID(N'dbo.guru_transit', N'U') IS NULL
CREATE TABLE dbo.guru_transit (
    id              BIGINT IDENTITY(1,1) NOT NULL,
    from_date       DATE NOT NULL,
    rashi_no        INT NOT NULL,
    import_batch_id BIGINT NULL,
    CONSTRAINT PK_guru_transit PRIMARY KEY CLUSTERED (id),
    CONSTRAINT UQ_guru_transit UNIQUE (from_date),
    CONSTRAINT CK_guru_rashi CHECK (rashi_no BETWEEN 1 AND 12)
);
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_guru_transit_batch' AND object_id = OBJECT_ID(N'dbo.guru_transit'))
    CREATE INDEX IX_guru_transit_batch ON dbo.guru_transit (import_batch_id);
GO

IF OBJECT_ID(N'dbo.vivah_muhurta_date', N'U') IS NULL
CREATE TABLE dbo.vivah_muhurta_date (
    id              BIGINT IDENTITY(1,1) NOT NULL,
    muhurat_date    DATE NOT NULL,
    rashi_no        INT NOT NULL,
    side            NVARCHAR(10) NOT NULL,
    import_batch_id BIGINT NULL,
    CONSTRAINT PK_vivah_muhurta_date PRIMARY KEY CLUSTERED (id),
    CONSTRAINT UQ_vivah_date UNIQUE (muhurat_date, rashi_no, side),
    CONSTRAINT CK_vivah_rashi CHECK (rashi_no BETWEEN 0 AND 12),
    CONSTRAINT CK_vivah_side CHECK (side IN (N'BOY', N'GIRL', N'ALL'))
);
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_vivah_date' AND object_id = OBJECT_ID(N'dbo.vivah_muhurta_date'))
    CREATE INDEX IX_vivah_date ON dbo.vivah_muhurta_date (muhurat_date);
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_vivah_date_batch' AND object_id = OBJECT_ID(N'dbo.vivah_muhurta_date'))
    CREATE INDEX IX_vivah_date_batch ON dbo.vivah_muhurta_date (import_batch_id);
GO

IF OBJECT_ID(N'dbo.vivah_muhurta_lagna', N'U') IS NULL
CREATE TABLE dbo.vivah_muhurta_lagna (
    id              BIGINT IDENTITY(1,1) NOT NULL,
    muhurat_date    DATE NOT NULL,
    slot_no         INT NOT NULL,
    lagna_no        INT NOT NULL,
    remark          NVARCHAR(200) NOT NULL CONSTRAINT DF_vivah_lagna_remark DEFAULT (N''),
    import_batch_id BIGINT NULL,
    CONSTRAINT PK_vivah_muhurta_lagna PRIMARY KEY CLUSTERED (id),
    CONSTRAINT UQ_vivah_lagna UNIQUE (muhurat_date, slot_no),
    CONSTRAINT CK_vivah_slot CHECK (slot_no BETWEEN 1 AND 6),
    CONSTRAINT CK_vivah_lagna CHECK (lagna_no BETWEEN 1 AND 13)
);
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_vivah_lagna_batch' AND object_id = OBJECT_ID(N'dbo.vivah_muhurta_lagna'))
    CREATE INDEX IX_vivah_lagna_batch ON dbo.vivah_muhurta_lagna (import_batch_id);
GO

IF OBJECT_ID(N'dbo.panchang_daily', N'U') IS NULL
CREATE TABLE dbo.panchang_daily (
    id              BIGINT IDENTITY(1,1) NOT NULL,
    panchang_date   DATE NOT NULL,
    place_key       NVARCHAR(80) NOT NULL,
    vaar            INT NULL,
    sunrise         TIME(0) NULL,
    sunset          TIME(0) NULL,
    tithi_no        SMALLINT NULL,
    tithi_name      NVARCHAR(40) NULL,
    tithi_end       DATETIME2 NULL,
    nakshatra_no    SMALLINT NULL,
    nakshatra_name  NVARCHAR(40) NULL,
    nakshatra_end   DATETIME2 NULL,
    yoga_no         SMALLINT NULL,
    yoga_name       NVARCHAR(40) NULL,
    yoga_end        DATETIME2 NULL,
    karan_no        SMALLINT NULL,
    karan_name      NVARCHAR(40) NULL,
    karan_end       DATETIME2 NULL,
    paksha          NVARCHAR(20) NULL,
    chandra_masa    NVARCHAR(40) NULL,
    saur_masa       NVARCHAR(40) NULL,
    samvat          INT NULL,
    ayan            NVARCHAR(20) NULL,
    gola            NVARCHAR(20) NULL,
    ritu            NVARCHAR(20) NULL,
    source          NVARCHAR(20) NULL,
    import_batch_id BIGINT NULL,
    CONSTRAINT PK_panchang_daily PRIMARY KEY CLUSTERED (id),
    CONSTRAINT UQ_panchang_daily UNIQUE (panchang_date, place_key)
);
GO
IF COL_LENGTH(N'dbo.panchang_daily', N'source') IS NULL
    ALTER TABLE dbo.panchang_daily ADD source NVARCHAR(20) NULL;
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_panchang_daily_date' AND object_id = OBJECT_ID(N'dbo.panchang_daily'))
    CREATE INDEX IX_panchang_daily_date ON dbo.panchang_daily (panchang_date);
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_panchang_daily_batch' AND object_id = OBJECT_ID(N'dbo.panchang_daily'))
    CREATE INDEX IX_panchang_daily_batch ON dbo.panchang_daily (import_batch_id);
GO

CREATE OR ALTER PROCEDURE dbo.usp_import_batch_begin
    @name  NVARCHAR(260),
    @type  NVARCHAR(40),
    @total INT
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.import_batch (file_name, file_type, rows_total, rows_ok, rows_error, status)
    VALUES (@name, @type, @total, 0, 0, N'open');
    SELECT CAST(SCOPE_IDENTITY() AS BIGINT);
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_import_batch_finish
    @id     BIGINT,
    @ok     INT,
    @errors INT,
    @status NVARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.import_batch
       SET rows_ok = @ok, rows_error = @errors, status = @status
     WHERE id = @id;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_import_batch_recent
AS
BEGIN
    SET NOCOUNT ON;
    SELECT TOP (30) id, file_name, file_type, rows_ok, rows_error, status, created_at
      FROM dbo.import_batch
     ORDER BY id DESC;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_import_batch_undo
    @id BIGINT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM dbo.muhurat_special WHERE import_batch_id = @id;
    DELETE FROM dbo.dosha_period WHERE import_batch_id = @id;
    DELETE FROM dbo.chandra_masa_start WHERE import_batch_id = @id;
    DELETE FROM dbo.guru_transit WHERE import_batch_id = @id;
    DELETE FROM dbo.vivah_muhurta_date WHERE import_batch_id = @id;
    DELETE FROM dbo.vivah_muhurta_lagna WHERE import_batch_id = @id;
    DELETE FROM dbo.panchang_daily WHERE import_batch_id = @id;
    DELETE FROM dbo.import_batch WHERE id = @id;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_muhurat_special_range
    @type     NVARCHAR(20),
    @fromDate DATE,
    @toDate   DATE
AS
BEGIN
    SET NOCOUNT ON;
    SELECT type_code, muhurat_date, from_time, to_time, mode, remark
      FROM dbo.muhurat_special
     WHERE type_code = @type
       AND muhurat_date >= @fromDate
       AND muhurat_date <= @toDate
     ORDER BY muhurat_date, from_time;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_muhurat_special_insert
    @type     NVARCHAR(20),
    @date     DATE,
    @fromTime TIME(0),
    @toTime   TIME(0),
    @mode     NVARCHAR(10),
    @remark   NVARCHAR(400),
    @batch    BIGINT
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.muhurat_special (type_code, muhurat_date, from_time, to_time, mode, remark, import_batch_id)
    VALUES (@type, @date, @fromTime, @toTime, @mode, @remark, @batch);
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_dosha_period_covering
    @day DATE
AS
BEGIN
    SET NOCOUNT ON;
    SELECT dosha_code, note, from_date, to_date
      FROM dbo.dosha_period
     WHERE from_date <= @day AND to_date >= @day
     ORDER BY from_date;
END
GO

CREATE OR ALTER PROCEDURE dbo.ROLE
You are a senior Windows desktop UI engineer. Redesign the presentation layer of my astrology app "Niraml V2" so that EVERY module screen (Detailed Horoscope, Medium Horoscope, Kundli, Varsh Phal, Match Making, Prashan Kundli, Muhurat, Panchang, Numerology, Palmistry, Research, Lal Kitab, Bio-Rhythms, Graphology, Search Record) uses ONE shared report layout and ONE theme.

FIRST
1. Inspect the repo: UI framework (WinForms / WPF / other), .NET version, how each module screen is built, and how the existing north-indian chart is drawn. Tell me what you found in 5 lines, then proceed.
2. DO NOT change any calculation, database or business logic. Only change layout, styling and how existing data is bound to the UI.

PROBLEMS TO FIX (seen in current screens)
- Equal-sized floating cards with large empty areas (Day of Birth, Controlling Number, Special times).
- Title overlaps the subject line (the word NATIVE is clipped under "Numerology" / "Match Making").
- Text-art separators ("=========") and repeated lines ("YOUR BIRTH NUMBER IS 7" shown twice) rendered as separate cards.
- Monospace dumps ("Name Letters (joined): ...") shown raw.
- Empty values shown as blank or "—" with no explanation.
- Inconsistent label styles between modules.

THEME (keep exactly, define once in a static Theme class / ResourceDictionary, no hard-coded colours elsewhere)
- Title bar and status bar: deep maroon #841A2B, white text. Status bar text: "Niraml V2 | Astrology Software" left, "Ready" right.
- App background: cream #F8F0DF. Report sheet: #FFFCF5. Lines/borders: #E6DAC2.
- Primary accent: maroon #8C1C1C. Active item highlight: peach #FBE6BD with 3px maroon left bar.
- Text: ink #2A3140; muted #6E675A; page title and section titles: navy #1F3A6E.
- Warning/notice: bg #FFF0CF, text #9A5B00.
- Font: Segoe UI. Scale: page title 28 semibold, section title 16 semibold, body 10.5-11, labels 9.5 muted.
- Keep the existing top module tab strip, left sidebar with logo, and Back to Entry / Export PDF / Print buttons (Print = maroon filled, others outlined).

SHARED REPORT LAYOUT (every module must be built from these parts, in this order)
1. ReportHeader: page title (left), action buttons (right), then ONE subject line under it, e.g. "NATIVE · 25 · Sunday · Age 0 · Eng". No overlap, fixed row heights, DPI-safe.
2. SummaryStrip (optional, 2-4 items): key results as label + value (e.g. Ashtakoot 28/36, After cancellations 32/36, Male/Female birth details; or Soul Urge 7, Pyramid 5).
3. ReportSection (repeatable): section title with a thin rule, then content. Sections are FULL WIDTH of the report sheet, stacked top to bottom like a printed report. Height auto-fits content. Never equal-height cards.
4. Section content types only (build one reusable control for each):
   a. KeyValueTable: 2 or 4 columns; label cells maroon fill + white text (as in Male/Female Kundli Particulars), value cells plain. Used for Panchang elements, birth details, kundli particulars, calendar terms.
   b. DataTable: header row on cream, thin row lines, right-aligned numbers. Used for Tithi/Nakshatra/Yoga/Karan with "Ends at" column, dasha lists, planetary positions.
   c. NarrativeBlock: paragraph text, max line width about 90 characters, 1.4 line height. Title as section title, not ALL CAPS. Used for Effect of Vowels, Controlling Number, Life Reading.
   d. TokenRow / BarChart: coloured number or letter tiles and the frequency bars (Name Letters, Number Frequency, Pyramid).
   e. ChartPanel: hosts North Indian kundli chart(s), see below.
   f. NoteBox: neutral note or warning note for empty data and errors.
5. ReportFooter: small muted line (centre name, phone) once at the end, not as a heading card.

TWO-COLUMN RULE
Sections may sit side by side in two equal columns ONLY when both are short tables of similar height (e.g. Sun and special times | Calendar terms; Male particulars | Female particulars). Otherwise stack. Below 1100 px width everything stacks.

KUNDLI / CHART PANEL (north indian)
- One reusable control NorthIndianChart(chartData, title, subtitle) drawing the diamond layout in maroon lines, pale gold #F0E0B0 centre diamond, house numbers muted, planet abbreviations (MGL GUR, BUD SUK SUR, KET ...) in maroon.
- ChartPanel supports MODE = Single or Dual, chosen from data, not per screen:
  - Single (e.g. Janam Kundli): chart centred or left, fixed square size about 380 px, with the key particulars table beside it on wide screens.
  - Dual (e.g. Male/Female in Match Making, Lagna + Navamsa): two equal columns, identical chart size, each with its own title and subtitle ("Male Janam Kundli - BOYs JANAM KUNDALI").
  - If a screen needs 3+ charts, wrap in rows of two.
- Each chart has two small tabs: "Enlarge" (opens full-size dialog) and "Source text" (shows the raw chart text). Charts scale with width but stay square and never clip at the bottom.
- Same control and same data contract for ALL modules that show a chart.

EMPTY, ERROR AND TEXT-ART HANDLING (central helpers, not per screen)
- Missing value: show muted italic "No value returned" in the value cell.
- Whole data source unavailable (e.g. Panchang database not connected): NoteBox warning in that section only; other sections still render.
- Strip lines made only of "=", "-" or "*" characters; render them as the section rule instead.
- De-duplicate consecutive identical lines. Convert ALL-CAPS headings from legacy text to sentence case for section titles.
- Monospace is used only inside the "Source text" tab.

MODULE MAPPING (apply the template; keep every existing data field)
- Panchang: Header (date, place, Prev/Today/Next, Calculate, status chip) > DataTable "Five limbs of the day" (Tithi, Nakshatra, Yoga, Karan, Vaar derived from date if missing; Ends at) > two columns: KeyValueTable "Sun and special times" | KeyValueTable "Calendar terms" (incl. Paksha, moon sign) > Chatur-Ghatika NoteBox > Dosha NoteBox > month calendar.
- Numerology: Header > SummaryStrip (Soul Urge, Pyramid, Controlling, Birth Day) > TokenRow Name Letters > Pyramid > narrative sections (Vowels, Consonants) > Number Frequency bar chart > Controlling Number > Day of Birth > Life Reading text (cleaned) > Compound number.
- Match Making: Header > SummaryStrip (Ashtakoot 28/36, After cancellations 32/36, Male, Female) > two-column KeyValueTables (Male | Female particulars, 4-column) > ChartPanel Dual (Male | Female Janam Kundli) > Ashtakoot Guna Matching section with the two progress bars, explanation text and "See full report" link.
- Other modules: map their existing cards into the same section types; ask me before inventing new section types.

IMPLEMENTATION RULES
- Create reusable controls: ReportPage (base), ReportHeader, SummaryStrip, ReportSection, KeyValueTable, DataTable, NarrativeBlock, TokenRow, BarChart, ChartPanel, NorthIndianChart, NoteBox, Theme.
- Layout through TableLayoutPanel / FlowLayoutPanel (or Grid in WPF) with AutoSize rows. No absolute positioning, no overlapping controls, no fixed-height cards.
- The same ReportPage must render to screen, to Print and to Export PDF (A4, white sheet, no sidebar or tab strip), so reuse the same section controls for printing.
- Support 100% to 150% DPI scaling and window resize; vertical scroll for the report only, with header and sidebar fixed.
- Keyboard focus visible, tab order top to bottom, minimum contrast 4.5:1.
- Refactor one module at a time. Start with Panchang, then Numerology, then Match Making; show me the diff and a screenshot description after each, wait for my OK, then convert the rest.

DELIVERABLES
1. Shared controls + Theme in a new folder (e.g. /UI/Report).
2. The three modules above converted.
3. A short README: how to build a new module screen using ReportPage with the section types.
4. List of any data fields you could not map.usp_dosha_period_insert
    @code     NVARCHAR(40),
    @note     NVARCHAR(400),
    @fromDate DATE,
    @toDate   DATE,
    @batch    BIGINT
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.dosha_period (dosha_code, note, from_date, to_date, import_batch_id)
    VALUES (@code, @note, @fromDate, @toDate, @batch);
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_chandra_masa_name_on
    @day DATE
AS
BEGIN
    SET NOCOUNT ON;
    SELECT TOP (1) masa_name
      FROM dbo.chandra_masa_start
     WHERE masa_date <= @day
     ORDER BY masa_date DESC;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_chandra_masa_insert
    @date  DATE,
    @name  NVARCHAR(40),
    @batch BIGINT
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.chandra_masa_start (masa_date, masa_name, import_batch_id)
    VALUES (@date, @name, @batch);
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_guru_transit_rashi_on
    @day DATE
AS
BEGIN
    SET NOCOUNT ON;
    SELECT TOP (1) rashi_no
      FROM dbo.guru_transit
     WHERE from_date <= @day
     ORDER BY from_date DESC;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_guru_transit_insert
    @date  DATE,
    @rashi INT,
    @batch BIGINT
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.guru_transit (from_date, rashi_no, import_batch_id)
    VALUES (@date, @rashi, @batch);
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_vivah_date_range
    @fromDate DATE,
    @toDate   DATE,
    @rashi    INT,
    @side     NVARCHAR(10)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT muhurat_date, rashi_no, side
      FROM dbo.vivah_muhurta_date
     WHERE muhurat_date >= @fromDate
       AND muhurat_date <= @toDate
       AND (rashi_no = 0 OR rashi_no = @rashi OR @rashi = 0)
       AND (side = N'ALL' OR side = @side OR @side = N'ALL')
     ORDER BY muhurat_date;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_vivah_lagna_day
    @day DATE
AS
BEGIN
    SET NOCOUNT ON;
    SELECT muhurat_date, slot_no, lagna_no, remark
      FROM dbo.vivah_muhurta_lagna
     WHERE muhurat_date = @day
     ORDER BY slot_no;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_vivah_date_insert
    @date  DATE,
    @rashi INT,
    @side  NVARCHAR(10),
    @batch BIGINT
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.vivah_muhurta_date (muhurat_date, rashi_no, side, import_batch_id)
    VALUES (@date, @rashi, @side, @batch);
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_vivah_lagna_insert
    @date   DATE,
    @slot   INT,
    @lagna  INT,
    @remark NVARCHAR(200),
    @batch  BIGINT
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.vivah_muhurta_lagna (muhurat_date, slot_no, lagna_no, remark, import_batch_id)
    VALUES (@date, @slot, @lagna, @remark, @batch);
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_panchang_daily_find
    @day   DATE,
    @place NVARCHAR(80)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT vaar, tithi_name, tithi_end, nakshatra_name, nakshatra_end,
           yoga_name, yoga_end, karan_name, karan_end, paksha, saur_masa, samvat,
           ayan, gola, ritu, chandra_masa, sunrise, sunset, source
      FROM dbo.panchang_daily
     WHERE panchang_date = @day AND place_key = @place;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_panchang_daily_insert
    @date      DATE,
    @place     NVARCHAR(80),
    @vaar      INT,
    @sunrise   TIME(0),
    @sunset    TIME(0),
    @tithiNo   SMALLINT,
    @tithi     NVARCHAR(40),
    @tithiEnd  DATETIME2,
    @nakNo     SMALLINT,
    @nak       NVARCHAR(40),
    @nakEnd    DATETIME2,
    @yogaNo    SMALLINT,
    @yoga      NVARCHAR(40),
    @yogaEnd   DATETIME2,
    @karanNo   SMALLINT,
    @karan     NVARCHAR(40),
    @karanEnd  DATETIME2,
    @paksha    NVARCHAR(20),
    @chandra   NVARCHAR(40),
    @saur      NVARCHAR(40),
    @samvat    INT,
    @ayan      NVARCHAR(20),
    @gola      NVARCHAR(20),
    @ritu      NVARCHAR(20),
    @batch     BIGINT
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.panchang_daily (
        panchang_date, place_key, vaar, sunrise, sunset,
        tithi_no, tithi_name, tithi_end, nakshatra_no, nakshatra_name, nakshatra_end,
        yoga_no, yoga_name, yoga_end, karan_no, karan_name, karan_end,
        paksha, chandra_masa, saur_masa, samvat, ayan, gola, ritu, import_batch_id)
    VALUES (
        @date, @place, @vaar, @sunrise, @sunset,
        @tithiNo, @tithi, @tithiEnd, @nakNo, @nak, @nakEnd,
        @yogaNo, @yoga, @yogaEnd, @karanNo, @karan, @karanEnd,
        @paksha, @chandra, @saur, @samvat, @ayan, @gola, @ritu, @batch);
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_panchang_daily_upsert
    @date      DATE,
    @place     NVARCHAR(80),
    @vaar      INT,
    @sunrise   TIME(0),
    @sunset    TIME(0),
    @keepSun   INT,
    @keepSpan  INT,
    @keepMasa  INT,
    @tithiNo   SMALLINT,
    @tithi     NVARCHAR(40),
    @tithiEnd  DATETIME2,
    @nakNo     SMALLINT,
    @nak       NVARCHAR(40),
    @nakEnd    DATETIME2,
    @yogaNo    SMALLINT,
    @yoga      NVARCHAR(40),
    @yogaEnd   DATETIME2,
    @karan     NVARCHAR(40),
    @karanEnd  DATETIME2,
    @paksha    NVARCHAR(20),
    @chandra   NVARCHAR(40),
    @saur      NVARCHAR(40),
    @ayan      NVARCHAR(20),
    @ritu      NVARCHAR(20),
    @batch     BIGINT,
    @source    NVARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM dbo.panchang_daily WHERE panchang_date = @date AND place_key = @place)
    BEGIN
        UPDATE dbo.panchang_daily
           SET vaar = CASE WHEN @vaar IS NULL THEN vaar ELSE @vaar END,
               sunrise = CASE WHEN @keepSun = 1 AND source = N'DETAIL_TXT' THEN sunrise WHEN @sunrise IS NULL THEN sunrise ELSE @sunrise END,
               sunset = CASE WHEN @keepSun = 1 AND source = N'DETAIL_TXT' THEN sunset WHEN @sunset IS NULL THEN sunset ELSE @sunset END,
               tithi_name = CASE WHEN @keepSpan = 1 AND source = N'DETAIL_TXT' THEN tithi_name WHEN @tithi = N'' THEN tithi_name ELSE @tithi END,
               tithi_end = CASE WHEN @keepSpan = 1 AND source = N'DETAIL_TXT' THEN tithi_end WHEN @tithiEnd IS NULL THEN tithi_end ELSE @tithiEnd END,
               nakshatra_name = CASE WHEN @keepSpan = 1 AND source = N'DETAIL_TXT' THEN nakshatra_name WHEN @nak = N'' THEN nakshatra_name ELSE @nak END,
               nakshatra_end = CASE WHEN @keepSpan = 1 AND source = N'DETAIL_TXT' THEN nakshatra_end WHEN @nakEnd IS NULL THEN nakshatra_end ELSE @nakEnd END,
               yoga_name = CASE WHEN @keepSpan = 1 AND source = N'DETAIL_TXT' THEN yoga_name WHEN @yoga = N'' THEN yoga_name ELSE @yoga END,
               yoga_end = CASE WHEN @keepSpan = 1 AND source = N'DETAIL_TXT' THEN yoga_end WHEN @yogaEnd IS NULL THEN yoga_end ELSE @yogaEnd END,
               karan_name = CASE WHEN @keepSpan = 1 AND source = N'DETAIL_TXT' THEN karan_name WHEN @karan = N'' THEN karan_name ELSE @karan END,
               karan_end = CASE WHEN @keepSpan = 1 AND source = N'DETAIL_TXT' THEN karan_end WHEN @karanEnd IS NULL THEN karan_end ELSE @karanEnd END,
               paksha = CASE WHEN @paksha = N'' THEN paksha ELSE @paksha END,
               chandra_masa = CASE WHEN @keepMasa = 1 AND source = N'SUNRISE_TSV' THEN chandra_masa WHEN @chandra = N'' THEN chandra_masa ELSE @chandra END,
               saur_masa = CASE WHEN @keepMasa = 1 AND source = N'SUNRISE_TSV' THEN saur_masa WHEN @saur = N'' THEN saur_masa ELSE @saur END,
               ayan = CASE WHEN @keepMasa = 1 AND source = N'SUNRISE_TSV' THEN ayan WHEN @ayan = N'' THEN ayan ELSE @ayan END,
               ritu = CASE WHEN @keepMasa = 1 AND source = N'SUNRISE_TSV' THEN ritu WHEN @ritu = N'' THEN ritu ELSE @ritu END,
               import_batch_id = @batch,
               source = CASE WHEN @source = N'SUNRISE_TSV' AND source = N'DETAIL_TXT' THEN source ELSE @source END
         WHERE panchang_date = @date AND place_key = @place;
    END
    ELSE
    BEGIN
        INSERT INTO dbo.panchang_daily (
            panchang_date, place_key, vaar, sunrise, sunset,
            tithi_no, tithi_name, tithi_end, nakshatra_no, nakshatra_name, nakshatra_end,
            yoga_no, yoga_name, yoga_end, karan_name, karan_end,
            paksha, chandra_masa, saur_masa, ayan, ritu, import_batch_id, source)
        VALUES (
            @date, @place, @vaar, @sunrise, @sunset,
            @tithiNo, @tithi, @tithiEnd, @nakNo, @nak, @nakEnd,
            @yogaNo, @yoga, @yogaEnd, @karan, @karanEnd,
            @paksha, @chandra, @saur, @ayan, @ritu, @batch, @source);
    END
END
GO
