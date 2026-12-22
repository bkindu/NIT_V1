-- =============================================================================
-- Nirmala Admin Panel — ADDITIVE schema only (does NOT alter legacy Indu tables)
-- Database: NirmalaDB (SQL Server)
-- Safe to re-run. No DROP. No hard-delete columns (use is_active).
-- Step 1 of Admin Panel deliverables.
-- =============================================================================
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO
IF DB_ID(N'NirmalaDB') IS NULL
    CREATE DATABASE NirmalaDB;
GO
USE NirmalaDB;
GO

/* -------------------------------------------------------------------------- */
/* Roles (Admin panel RBAC). Desktop users may hold role DesktopUser only.    */
/* -------------------------------------------------------------------------- */
IF OBJECT_ID(N'dbo.Admin_Role', N'U') IS NULL
CREATE TABLE dbo.Admin_Role (
    role_id        INT IDENTITY(1,1) NOT NULL,
    role_code      NVARCHAR(40)  NOT NULL,   -- Admin | DesktopUser
    role_name      NVARCHAR(100) NOT NULL,
    is_active      BIT           NOT NULL CONSTRAINT DF_Admin_Role_active DEFAULT (1),
    created_at     DATETIME2(3)  NOT NULL CONSTRAINT DF_Admin_Role_created DEFAULT (SYSUTCDATETIME()),
    CONSTRAINT PK_Admin_Role PRIMARY KEY CLUSTERED (role_id),
    CONSTRAINT UQ_Admin_Role_code UNIQUE (role_code)
);
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Admin_Role WHERE role_code = N'Admin')
    INSERT INTO dbo.Admin_Role (role_code, role_name) VALUES (N'Admin', N'Administrator');
IF NOT EXISTS (SELECT 1 FROM dbo.Admin_Role WHERE role_code = N'DesktopUser')
    INSERT INTO dbo.Admin_Role (role_code, role_name) VALUES (N'DesktopUser', N'Desktop application user');
GO

/* -------------------------------------------------------------------------- */
/* Users — web Admin login + VB desktop licence holders                       */
/* UPSERT key: email (unique). mobile unique when not null.                   */
/* -------------------------------------------------------------------------- */
IF OBJECT_ID(N'dbo.Admin_User', N'U') IS NULL
CREATE TABLE dbo.Admin_User (
    user_id            INT IDENTITY(1,1) NOT NULL,
    full_name          NVARCHAR(150) NOT NULL,
    email              NVARCHAR(200) NOT NULL,
    mobile             NVARCHAR(20)  NULL,
    role_id            INT           NOT NULL,
    password_hash      NVARCHAR(200) NOT NULL,  -- bcrypt / PBKDF2 hash string
    password_salt      NVARCHAR(128) NULL,       -- optional if hash embeds salt
    licence_key        NVARCHAR(100) NULL,
    licence_expires_at DATETIME2(3)  NULL,
    device_id_last     NVARCHAR(200) NULL,
    is_active          BIT           NOT NULL CONSTRAINT DF_Admin_User_active DEFAULT (1),
    created_by         INT           NULL,
    created_at         DATETIME2(3)  NOT NULL CONSTRAINT DF_Admin_User_created DEFAULT (SYSUTCDATETIME()),
    updated_by         INT           NULL,
    updated_at         DATETIME2(3)  NULL,
    CONSTRAINT PK_Admin_User PRIMARY KEY CLUSTERED (user_id),
    CONSTRAINT UQ_Admin_User_email UNIQUE (email),
    CONSTRAINT FK_Admin_User_Role FOREIGN KEY (role_id) REFERENCES dbo.Admin_Role(role_id)
);
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Admin_User_mobile' AND object_id = OBJECT_ID(N'dbo.Admin_User'))
    CREATE UNIQUE NONCLUSTERED INDEX IX_Admin_User_mobile
        ON dbo.Admin_User(mobile) WHERE mobile IS NOT NULL;
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Admin_User_licence' AND object_id = OBJECT_ID(N'dbo.Admin_User'))
    CREATE UNIQUE NONCLUSTERED INDEX IX_Admin_User_licence
        ON dbo.Admin_User(licence_key) WHERE licence_key IS NOT NULL;
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Admin_User_role_active' AND object_id = OBJECT_ID(N'dbo.Admin_User'))
    CREATE NONCLUSTERED INDEX IX_Admin_User_role_active ON dbo.Admin_User(role_id, is_active);
GO

/* -------------------------------------------------------------------------- */
/* Places master — separate from legacy Atlas tables                          */
/* UPSERT key: place_name + state_name + country_name                         */
/* -------------------------------------------------------------------------- */
IF OBJECT_ID(N'dbo.Admin_Place', N'U') IS NULL
CREATE TABLE dbo.Admin_Place (
    place_id       INT IDENTITY(1,1) NOT NULL,
    place_name     NVARCHAR(150) NOT NULL,
    state_name     NVARCHAR(100) NOT NULL CONSTRAINT DF_Admin_Place_state DEFAULT (N''),
    country_name   NVARCHAR(100) NOT NULL CONSTRAINT DF_Admin_Place_country DEFAULT (N'India'),
    latitude       DECIMAL(10,6) NOT NULL,
    longitude      DECIMAL(10,6) NOT NULL,
    timezone       DECIMAL(4,2)  NOT NULL CONSTRAINT DF_Admin_Place_tz DEFAULT (5.50),
    is_active      BIT           NOT NULL CONSTRAINT DF_Admin_Place_active DEFAULT (1),
    created_by     INT           NULL,
    created_at     DATETIME2(3)  NOT NULL CONSTRAINT DF_Admin_Place_created DEFAULT (SYSUTCDATETIME()),
    updated_by     INT           NULL,
    updated_at     DATETIME2(3)  NULL,
    CONSTRAINT PK_Admin_Place PRIMARY KEY CLUSTERED (place_id),
    CONSTRAINT UQ_Admin_Place_name_state_country UNIQUE (place_name, state_name, country_name),
    CONSTRAINT CK_Admin_Place_lat CHECK (latitude BETWEEN -90 AND 90),
    CONSTRAINT CK_Admin_Place_lon CHECK (longitude BETWEEN -180 AND 180)
);
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Admin_Place_active_name' AND object_id = OBJECT_ID(N'dbo.Admin_Place'))
    CREATE NONCLUSTERED INDEX IX_Admin_Place_active_name ON dbo.Admin_Place(is_active, place_name);
GO

/* -------------------------------------------------------------------------- */
/* Articles                                                                   */
/* UPSERT key: slug                                                           */
/* -------------------------------------------------------------------------- */
IF OBJECT_ID(N'dbo.Admin_Article', N'U') IS NULL
CREATE TABLE dbo.Admin_Article (
    article_id     INT IDENTITY(1,1) NOT NULL,
    title          NVARCHAR(200) NOT NULL,
    slug           NVARCHAR(220) NOT NULL,
    category       NVARCHAR(100) NULL,
    content_html   NVARCHAR(MAX) NOT NULL,
    author         NVARCHAR(150) NULL,
    publish_date   DATE          NULL,
    is_active      BIT           NOT NULL CONSTRAINT DF_Admin_Article_active DEFAULT (1),
    created_by     INT           NULL,
    created_at     DATETIME2(3)  NOT NULL CONSTRAINT DF_Admin_Article_created DEFAULT (SYSUTCDATETIME()),
    updated_by     INT           NULL,
    updated_at     DATETIME2(3)  NULL,
    CONSTRAINT PK_Admin_Article PRIMARY KEY CLUSTERED (article_id),
    CONSTRAINT UQ_Admin_Article_slug UNIQUE (slug)
);
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Admin_Article_active_pub' AND object_id = OBJECT_ID(N'dbo.Admin_Article'))
    CREATE NONCLUSTERED INDEX IX_Admin_Article_active_pub ON dbo.Admin_Article(is_active, publish_date DESC);
GO

/* -------------------------------------------------------------------------- */
/* Mantras                                                                    */
/* UPSERT key: mantra_name + deity                                            */
/* -------------------------------------------------------------------------- */
IF OBJECT_ID(N'dbo.Admin_Mantra', N'U') IS NULL
CREATE TABLE dbo.Admin_Mantra (
    mantra_id      INT IDENTITY(1,1) NOT NULL,
    mantra_name    NVARCHAR(200) NOT NULL,
    deity          NVARCHAR(120) NOT NULL CONSTRAINT DF_Admin_Mantra_deity DEFAULT (N''),
    mantra_text    NVARCHAR(MAX) NOT NULL,
    meaning        NVARCHAR(MAX) NULL,
    benefits       NVARCHAR(MAX) NULL,
    audio_url      NVARCHAR(500) NULL,
    is_active      BIT           NOT NULL CONSTRAINT DF_Admin_Mantra_active DEFAULT (1),
    created_by     INT           NULL,
    created_at     DATETIME2(3)  NOT NULL CONSTRAINT DF_Admin_Mantra_created DEFAULT (SYSUTCDATETIME()),
    updated_by     INT           NULL,
    updated_at     DATETIME2(3)  NULL,
    CONSTRAINT PK_Admin_Mantra PRIMARY KEY CLUSTERED (mantra_id),
    CONSTRAINT UQ_Admin_Mantra_name_deity UNIQUE (mantra_name, deity)
);
GO

/* -------------------------------------------------------------------------- */
/* Remedies                                                                   */
/* UPSERT key: title + planet_or_problem                                      */
/* -------------------------------------------------------------------------- */
IF OBJECT_ID(N'dbo.Admin_Remedy', N'U') IS NULL
CREATE TABLE dbo.Admin_Remedy (
    remedy_id          INT IDENTITY(1,1) NOT NULL,
    title              NVARCHAR(200) NOT NULL,
    planet_or_problem  NVARCHAR(150) NOT NULL CONSTRAINT DF_Admin_Remedy_planet DEFAULT (N''),
    description        NVARCHAR(MAX) NOT NULL,
    procedure_text     NVARCHAR(MAX) NULL,
    is_active          BIT           NOT NULL CONSTRAINT DF_Admin_Remedy_active DEFAULT (1),
    created_by         INT           NULL,
    created_at         DATETIME2(3)  NOT NULL CONSTRAINT DF_Admin_Remedy_created DEFAULT (SYSUTCDATETIME()),
    updated_by         INT           NULL,
    updated_at         DATETIME2(3)  NULL,
    CONSTRAINT PK_Admin_Remedy PRIMARY KEY CLUSTERED (remedy_id),
    CONSTRAINT UQ_Admin_Remedy_title_planet UNIQUE (title, planet_or_problem)
);
GO

/* -------------------------------------------------------------------------- */
/* Bulk upload history + row errors                                           */
/* -------------------------------------------------------------------------- */
IF OBJECT_ID(N'dbo.Admin_Upload_Batch', N'U') IS NULL
CREATE TABLE dbo.Admin_Upload_Batch (
    batch_id       INT IDENTITY(1,1) NOT NULL,
    master_type    NVARCHAR(40)  NOT NULL,  -- Place|Article|Mantra|Remedy|User
    file_name      NVARCHAR(260) NOT NULL,
    uploaded_by    INT           NULL,
    uploaded_at    DATETIME2(3)  NOT NULL CONSTRAINT DF_Admin_Upload_Batch_at DEFAULT (SYSUTCDATETIME()),
    rows_total     INT           NOT NULL CONSTRAINT DF_Admin_Upload_Batch_total DEFAULT (0),
    rows_inserted  INT           NOT NULL CONSTRAINT DF_Admin_Upload_Batch_ins DEFAULT (0),
    rows_updated   INT           NOT NULL CONSTRAINT DF_Admin_Upload_Batch_upd DEFAULT (0),
    rows_skipped   INT           NOT NULL CONSTRAINT DF_Admin_Upload_Batch_skip DEFAULT (0),
    rows_failed    INT           NOT NULL CONSTRAINT DF_Admin_Upload_Batch_fail DEFAULT (0),
    status         NVARCHAR(30)  NOT NULL CONSTRAINT DF_Admin_Upload_Batch_status DEFAULT (N'Completed'),
    CONSTRAINT PK_Admin_Upload_Batch PRIMARY KEY CLUSTERED (batch_id)
);
GO

IF OBJECT_ID(N'dbo.Admin_Upload_Error', N'U') IS NULL
CREATE TABLE dbo.Admin_Upload_Error (
    error_id       INT IDENTITY(1,1) NOT NULL,
    batch_id       INT           NOT NULL,
    row_number     INT           NOT NULL,
    error_reason   NVARCHAR(500) NOT NULL,
    raw_row_json   NVARCHAR(MAX) NULL,
    CONSTRAINT PK_Admin_Upload_Error PRIMARY KEY CLUSTERED (error_id),
    CONSTRAINT FK_Admin_Upload_Error_Batch FOREIGN KEY (batch_id)
        REFERENCES dbo.Admin_Upload_Batch(batch_id) ON DELETE CASCADE
);
GO

/* -------------------------------------------------------------------------- */
/* Desktop validation log                                                     */
/* -------------------------------------------------------------------------- */
IF OBJECT_ID(N'dbo.Admin_Desktop_Auth_Log', N'U') IS NULL
CREATE TABLE dbo.Admin_Desktop_Auth_Log (
    log_id         BIGINT IDENTITY(1,1) NOT NULL,
    username_or_key NVARCHAR(200) NULL,
    device_id      NVARCHAR(200) NULL,
    ip_address     NVARCHAR(64)  NULL,
    success        BIT           NOT NULL,
    fail_reason    NVARCHAR(200) NULL,
    user_id        INT           NULL,
    created_at     DATETIME2(3)  NOT NULL CONSTRAINT DF_Admin_Desktop_Auth_Log_at DEFAULT (SYSUTCDATETIME()),
    CONSTRAINT PK_Admin_Desktop_Auth_Log PRIMARY KEY CLUSTERED (log_id)
);
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Admin_Desktop_Auth_Log_at' AND object_id = OBJECT_ID(N'dbo.Admin_Desktop_Auth_Log'))
    CREATE NONCLUSTERED INDEX IX_Admin_Desktop_Auth_Log_at ON dbo.Admin_Desktop_Auth_Log(created_at DESC);
GO

/* -------------------------------------------------------------------------- */
/* Email send log (reports)                                                   */
/* -------------------------------------------------------------------------- */
IF OBJECT_ID(N'dbo.Admin_Email_Log', N'U') IS NULL
CREATE TABLE dbo.Admin_Email_Log (
    email_log_id   BIGINT IDENTITY(1,1) NOT NULL,
    to_address     NVARCHAR(300) NOT NULL,
    cc_address     NVARCHAR(500) NULL,
    subject        NVARCHAR(300) NOT NULL,
    report_type    NVARCHAR(80)  NULL,
    status         NVARCHAR(30)  NOT NULL,  -- Queued|Sent|Failed
    attempt_count  INT           NOT NULL CONSTRAINT DF_Admin_Email_Log_attempts DEFAULT (0),
    error_message  NVARCHAR(1000) NULL,
    sent_by        INT           NULL,
    created_at     DATETIME2(3)  NOT NULL CONSTRAINT DF_Admin_Email_Log_created DEFAULT (SYSUTCDATETIME()),
    sent_at        DATETIME2(3)  NULL,
    CONSTRAINT PK_Admin_Email_Log PRIMARY KEY CLUSTERED (email_log_id)
);
GO

/* -------------------------------------------------------------------------- */
/* SMTP settings (single row / keyed)                                         */
/* -------------------------------------------------------------------------- */
IF OBJECT_ID(N'dbo.Admin_Setting', N'U') IS NULL
CREATE TABLE dbo.Admin_Setting (
    setting_key    NVARCHAR(100) NOT NULL,
    setting_value  NVARCHAR(MAX) NULL,
    updated_by     INT           NULL,
    updated_at     DATETIME2(3)  NULL,
    CONSTRAINT PK_Admin_Setting PRIMARY KEY CLUSTERED (setting_key)
);
GO

/* -------------------------------------------------------------------------- */
/* Client / birth summary (admin single-page view only — NOT full horoscope)  */
/* -------------------------------------------------------------------------- */
IF OBJECT_ID(N'dbo.Admin_Client_Chart_Summary', N'U') IS NULL
CREATE TABLE dbo.Admin_Client_Chart_Summary (
    summary_id     INT IDENTITY(1,1) NOT NULL,
    client_user_id INT           NULL,          -- optional link to Admin_User
    client_name    NVARCHAR(150) NOT NULL,
    birth_date     DATE          NOT NULL,
    birth_time     TIME(0)       NULL,
    place_id       INT           NULL,
    place_text     NVARCHAR(200) NULL,
    lagna_text     NVARCHAR(100) NULL,
    moon_text      NVARCHAR(100) NULL,
    sun_text       NVARCHAR(100) NULL,
    highlights_json NVARCHAR(MAX) NULL,         -- short highlights only
    is_active      BIT           NOT NULL CONSTRAINT DF_Admin_Client_Summary_active DEFAULT (1),
    created_by     INT           NULL,
    created_at     DATETIME2(3)  NOT NULL CONSTRAINT DF_Admin_Client_Summary_created DEFAULT (SYSUTCDATETIME()),
    updated_by     INT           NULL,
    updated_at     DATETIME2(3)  NULL,
    CONSTRAINT PK_Admin_Client_Chart_Summary PRIMARY KEY CLUSTERED (summary_id)
);
GO

PRINT N'Admin panel schema applied (additive). Legacy tables untouched.';
GO
