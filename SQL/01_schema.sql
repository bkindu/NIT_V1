-- NirmalaDB pass-1. Names match Indu.mdb. No 3NF. No audit columns. No foreign keys.
-- PK: existing Access key, or a unique legacy column, or RowId INT IDENTITY where no unique key exists.
-- Re-runnable: creates the database and each missing table. Does not drop tables that already exist.
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO
IF DB_ID(N'NirmalaDB') IS NULL
    CREATE DATABASE NirmalaDB;
GO
USE NirmalaDB;
GO

IF OBJECT_ID(N'dbo.[Aspect_of_Planets]', N'U') IS NULL
CREATE TABLE dbo.[Aspect_of_Planets] (
    [Aspects] NVARCHAR(50) NOT NULL,
    [Sun] NVARCHAR(50) NULL,
    [Mon] NVARCHAR(50) NULL,
    [Mar] NVARCHAR(50) NULL,
    [Mer] NVARCHAR(50) NULL,
    [Jup] NVARCHAR(50) NULL,
    [Ven] NVARCHAR(50) NULL,
    [Sat] NVARCHAR(50) NULL,
    [Rah] NVARCHAR(50) NULL,
    [Ket] NVARCHAR(50) NULL,
    CONSTRAINT [PK_Aspect_of_Planets] PRIMARY KEY CLUSTERED ([Aspects])
);
GO

IF OBJECT_ID(N'dbo.[Brg_Reading]', N'U') IS NULL
CREATE TABLE dbo.[Brg_Reading] (
    [ID_Brg] INT NOT NULL,
    [Brg_Name] NVARCHAR(MAX) NULL,
    [Reading_E] NVARCHAR(MAX) NULL,
    [Reading_H] NVARCHAR(MAX) NULL,
    [Reading_P] NVARCHAR(MAX) NULL,
    [Reading_E_Granth_Soft_Web] NVARCHAR(MAX) NULL,
    CONSTRAINT [PK_Brg_Reading] PRIMARY KEY CLUSTERED ([ID_Brg])
);
GO

IF OBJECT_ID(N'dbo.[Combustion_4_Uday_Astha]', N'U') IS NULL
CREATE TABLE dbo.[Combustion_4_Uday_Astha] (
    [RowId] INT IDENTITY(1,1) NOT NULL,
    [MG_Ast_Dt] DATETIME2(3) NULL,
    [MG_Ast_Tm] NVARCHAR(255) NULL,
    [MG_UA] NVARCHAR(255) NULL,
    [BD_Ast_Dt] DATETIME2(3) NULL,
    [BD_Ast_Tm] NVARCHAR(255) NULL,
    [BD_UA] NVARCHAR(255) NULL,
    [GR_Ast_Dt] DATETIME2(3) NULL,
    [GR_Ast_Tm] NVARCHAR(255) NULL,
    [GR_UA] NVARCHAR(255) NULL,
    [SK_Ast_Dt] DATETIME2(3) NULL,
    [SK_Ast_Tm] NVARCHAR(255) NULL,
    [SK_UA] NVARCHAR(255) NULL,
    [SN_Ast_Dt] DATETIME2(3) NULL,
    [SN_Ast_Tm] NVARCHAR(255) NULL,
    [SN_UA] NVARCHAR(255) NULL,
    CONSTRAINT [PK_Combustion_4_Uday_Astha] PRIMARY KEY CLUSTERED ([RowId])
);
GO

IF OBJECT_ID(N'dbo.[Dasa_Lordship_Reading]', N'U') IS NULL
CREATE TABLE dbo.[Dasa_Lordship_Reading] (
    [RowId] INT IDENTITY(1,1) NOT NULL,
    [For_Asc] FLOAT NULL,
    [Sun] NVARCHAR(MAX) NULL,
    [Mon] NVARCHAR(MAX) NULL,
    [Mar] NVARCHAR(MAX) NULL,
    [Mer] NVARCHAR(MAX) NULL,
    [Jup] NVARCHAR(MAX) NULL,
    [Ven] NVARCHAR(MAX) NULL,
    [Sat] NVARCHAR(MAX) NULL,
    CONSTRAINT [PK_Dasa_Lordship_Reading] PRIMARY KEY CLUSTERED ([RowId])
);
GO

IF OBJECT_ID(N'dbo.[Dasa_Reading]', N'U') IS NULL
CREATE TABLE dbo.[Dasa_Reading] (
    [ID] INT NOT NULL,
    [DasaLord_E] NVARCHAR(255) NULL,
    [DasaPhal_E] NVARCHAR(MAX) NULL,
    [DasaLord_H] NVARCHAR(255) NULL,
    [DasaPhal_H] NVARCHAR(MAX) NULL,
    [DasaLord_P] NVARCHAR(255) NULL,
    [DasaPhal_P] NVARCHAR(MAX) NULL,
    CONSTRAINT [PK_Dasa_Reading] PRIMARY KEY CLUSTERED ([ID])
);
GO

IF OBJECT_ID(N'dbo.[Gochar_Phal8Plts]', N'U') IS NULL
CREATE TABLE dbo.[Gochar_Phal8Plts] (
    [House] INT NOT NULL,
    [Sun_E] NVARCHAR(MAX) NULL,
    [Mon_E] NVARCHAR(MAX) NULL,
    [Mar_E] NVARCHAR(MAX) NULL,
    [Mer_E] NVARCHAR(MAX) NULL,
    [Jup_E] NVARCHAR(MAX) NULL,
    [Ven_E] NVARCHAR(MAX) NULL,
    [Sat_E] NVARCHAR(MAX) NULL,
    [Rah_E] NVARCHAR(MAX) NULL,
    [Ket_E] NVARCHAR(MAX) NULL,
    [Sun_H] NVARCHAR(MAX) NULL,
    [Mon_H] NVARCHAR(MAX) NULL,
    [Mar_H] NVARCHAR(MAX) NULL,
    [Mer_H] NVARCHAR(MAX) NULL,
    [Jup_H] NVARCHAR(MAX) NULL,
    [Ven_H] NVARCHAR(MAX) NULL,
    [Sat_H] NVARCHAR(MAX) NULL,
    [Rah_H] NVARCHAR(MAX) NULL,
    [Ket_H] NVARCHAR(MAX) NULL,
    [Sun_P] NVARCHAR(MAX) NULL,
    [Mon_P] NVARCHAR(MAX) NULL,
    [Mar_P] NVARCHAR(MAX) NULL,
    [Mer_P] NVARCHAR(MAX) NULL,
    [Jup_P] NVARCHAR(MAX) NULL,
    [Ven_P] NVARCHAR(MAX) NULL,
    [Sat_P] NVARCHAR(MAX) NULL,
    [Rah_P] NVARCHAR(MAX) NULL,
    [Ket_P] NVARCHAR(MAX) NULL,
    CONSTRAINT [PK_Gochar_Phal8Plts] PRIMARY KEY CLUSTERED ([House])
);
GO

IF OBJECT_ID(N'dbo.[Graha_Yuti]', N'U') IS NULL
CREATE TABLE dbo.[Graha_Yuti] (
    [ID] INT NOT NULL,
    [Yuti_Name] NVARCHAR(50) NULL,
    [Yuti_Phal] NVARCHAR(MAX) NULL,
    CONSTRAINT [PK_Graha_Yuti] PRIMARY KEY CLUSTERED ([ID])
);
GO

IF OBJECT_ID(N'dbo.[House_Reading]', N'U') IS NULL
CREATE TABLE dbo.[House_Reading] (
    [ID] SMALLINT NOT NULL,
    [House_Type] NVARCHAR(MAX) NULL,
    [HReading_E] NVARCHAR(MAX) NULL,
    [HReading_H] NVARCHAR(MAX) NULL,
    [HReading_P] NVARCHAR(MAX) NULL,
    CONSTRAINT [PK_House_Reading] PRIMARY KEY CLUSTERED ([ID])
);
GO

IF OBJECT_ID(N'dbo.[Lal_Kitab_Digits]', N'U') IS NULL
CREATE TABLE dbo.[Lal_Kitab_Digits] (
    [ID] TINYINT NOT NULL,
    [Field1] TINYINT NULL,
    [Field2] TINYINT NULL,
    [Field3] TINYINT NULL,
    [Field4] TINYINT NULL,
    [Field5] TINYINT NULL,
    [Field6] TINYINT NULL,
    [Field7] TINYINT NULL,
    [Field8] TINYINT NULL,
    [Field9] TINYINT NULL,
    [Field10] TINYINT NULL,
    [Field11] TINYINT NULL,
    [Field12] TINYINT NULL,
    CONSTRAINT [PK_Lal_Kitab_Digits] PRIMARY KEY CLUSTERED ([ID])
);
GO

IF OBJECT_ID(N'dbo.[Lrd12xHs12_Reading]', N'U') IS NULL
CREATE TABLE dbo.[Lrd12xHs12_Reading] (
    [ID] INT NOT NULL,
    [Lrd_in_Hs] NVARCHAR(255) NULL,
    [LrdxHs_E] NVARCHAR(MAX) NULL,
    [LrdxHs_H] NVARCHAR(MAX) NULL,
    [LrdxHs_P] NVARCHAR(MAX) NULL,
    [Granth_Soft_Web_LrdxHs_H] NVARCHAR(MAX) NULL,
    CONSTRAINT [PK_Lrd12xHs12_Reading] PRIMARY KEY CLUSTERED ([ID])
);
GO

IF OBJECT_ID(N'dbo.[MatchDet]', N'U') IS NULL
CREATE TABLE dbo.[MatchDet] (
    [ID] SMALLINT NOT NULL,
    [Field1] NVARCHAR(255) NULL,
    [Field2] NVARCHAR(255) NULL,
    [Field3] NVARCHAR(255) NULL,
    [Field4] NVARCHAR(255) NULL,
    [Field5] NVARCHAR(255) NULL,
    [Field6] NVARCHAR(255) NULL,
    [Field7] NVARCHAR(255) NULL,
    [Field8] NVARCHAR(255) NULL,
    [Field9] NVARCHAR(255) NULL,
    [Field10] NVARCHAR(255) NULL,
    [Field11] NVARCHAR(255) NULL,
    [Field12] NVARCHAR(255) NULL,
    [Field13] NVARCHAR(255) NULL,
    [Field14] NVARCHAR(255) NULL,
    [Field15] NVARCHAR(255) NULL,
    [Field16] NVARCHAR(255) NULL,
    [Field17] NVARCHAR(255) NULL,
    [Field18] NVARCHAR(255) NULL,
    [Field19] NVARCHAR(255) NULL,
    [Field20] NVARCHAR(255) NULL,
    [Field21] NVARCHAR(255) NULL,
    [Field22] NVARCHAR(255) NULL,
    [Field23] NVARCHAR(255) NULL,
    [Field24] NVARCHAR(255) NULL,
    [Field25] NVARCHAR(255) NULL,
    [Field26] NVARCHAR(255) NULL,
    [Field27] NVARCHAR(255) NULL,
    [Field28] NVARCHAR(255) NULL,
    [Field29] NVARCHAR(255) NULL,
    [Field30] NVARCHAR(255) NULL,
    [Field31] NVARCHAR(255) NULL,
    [Field32] NVARCHAR(255) NULL,
    [Field33] NVARCHAR(255) NULL,
    [Field34] NVARCHAR(255) NULL,
    [Field35] NVARCHAR(255) NULL,
    [Field36] NVARCHAR(255) NULL,
    CONSTRAINT [PK_MatchDet] PRIMARY KEY CLUSTERED ([ID])
);
GO

IF OBJECT_ID(N'dbo.[Misc]', N'U') IS NULL
CREATE TABLE dbo.[Misc] (
    [ID] INT NOT NULL,
    [Description] NVARCHAR(50) NULL,
    [Reading_H] NVARCHAR(MAX) NULL,
    [Reading_P] NVARCHAR(MAX) NULL,
    [Reading_E] NVARCHAR(MAX) NULL,
    CONSTRAINT [PK_Misc] PRIMARY KEY CLUSTERED ([ID])
);
GO

IF OBJECT_ID(N'dbo.[Mutual_Aspects_of_Plts]', N'U') IS NULL
CREATE TABLE dbo.[Mutual_Aspects_of_Plts] (
    [Aspect_Name] NVARCHAR(255) NOT NULL,
    [Effect] NVARCHAR(MAX) NULL,
    CONSTRAINT [PK_Mutual_Aspects_of_Plts] PRIMARY KEY CLUSTERED ([Aspect_Name])
);
GO

IF OBJECT_ID(N'dbo.[Nak27_Reading]', N'U') IS NULL
CREATE TABLE dbo.[Nak27_Reading] (
    [ID] INT NOT NULL,
    [Nak_Name] NVARCHAR(255) NULL,
    [Nak_Name_H] NVARCHAR(255) NULL,
    [NakPhal_H] NVARCHAR(MAX) NULL,
    [NakPhal_P] NVARCHAR(MAX) NULL,
    [NakPhal_E] NVARCHAR(MAX) NULL,
    [PastBirth_E_Q1] NVARCHAR(MAX) NULL,
    [PastBirth_E_Q2] NVARCHAR(MAX) NULL,
    [PastBirth_E_Q3] NVARCHAR(MAX) NULL,
    [PastBirth_E_Q4] NVARCHAR(MAX) NULL,
    [PastBirth_H_Q1] NVARCHAR(MAX) NULL,
    [PastBirth_H_Q2] NVARCHAR(MAX) NULL,
    [PastBirth_H_Q3] NVARCHAR(MAX) NULL,
    [PastBirth_H_Q4] NVARCHAR(MAX) NULL,
    [PastBirth_P_Q1] NVARCHAR(MAX) NULL,
    [PastBirth_P_Q2] NVARCHAR(MAX) NULL,
    [PastBirth_P_Q3] NVARCHAR(MAX) NULL,
    [PastBirth_P_Q4] NVARCHAR(MAX) NULL,
    CONSTRAINT [PK_Nak27_Reading] PRIMARY KEY CLUSTERED ([ID])
);
GO

IF OBJECT_ID(N'dbo.[NakCharan108_Reading]', N'U') IS NULL
CREATE TABLE dbo.[NakCharan108_Reading] (
    [ID1] INT NULL,
    [Nak_108Charan] FLOAT NOT NULL,
    [Nak_Nam_Charan] NVARCHAR(255) NULL,
    [Nak_108Reading_GrnSofWeb] NVARCHAR(MAX) NULL,
    [PastBirth_Reading_H] NVARCHAR(MAX) NULL,
    [PastBirth_Reading_E] NVARCHAR(255) NULL,
    [PastBirth_Reading_P] NVARCHAR(MAX) NULL,
    CONSTRAINT [PK_NakCharan108_Reading] PRIMARY KEY CLUSTERED ([Nak_108Charan])
);
GO

IF OBJECT_ID(N'dbo.[Numerology_Reading]', N'U') IS NULL
CREATE TABLE dbo.[Numerology_Reading] (
    [Num] SMALLINT NOT NULL,
    [Reading_E] NVARCHAR(MAX) NULL,
    [Spl_Advice] NVARCHAR(MAX) NULL,
    [Reading_P] NVARCHAR(MAX) NULL,
    [Reading_H] NVARCHAR(MAX) NULL,
    [Meaning] NVARCHAR(MAX) NULL,
    CONSTRAINT [PK_Numerology_Reading] PRIMARY KEY CLUSTERED ([Num])
);
GO

IF OBJECT_ID(N'dbo.[Palmistry]', N'U') IS NULL
CREATE TABLE dbo.[Palmistry] (
    [Palm_ID] NVARCHAR(255) NOT NULL,
    [Palm_LineSign_Name_E] NVARCHAR(255) NULL,
    [Palm_Sign_Name_H] NVARCHAR(255) NULL,
    [Reading_E] NVARCHAR(MAX) NULL,
    [Reading_H] NVARCHAR(MAX) NULL,
    [Reading_P] NVARCHAR(MAX) NULL,
    CONSTRAINT [PK_Palmistry] PRIMARY KEY CLUSTERED ([Palm_ID])
);
GO

IF OBJECT_ID(N'dbo.[Place]', N'U') IS NULL
CREATE TABLE dbo.[Place] (
    [RowId] INT IDENTITY(1,1) NOT NULL,
    [Place] NVARCHAR(255) NULL,
    [Country] NVARCHAR(255) NULL,
    [Latt] FLOAT NULL,
    [Long] FLOAT NULL,
    [TimeZone] NVARCHAR(50) NULL,
    [SMTCorr] NVARCHAR(255) NULL,
    CONSTRAINT [PK_Place] PRIMARY KEY CLUSTERED ([RowId])
);
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Place_Place' AND object_id = OBJECT_ID(N'dbo.[Place]'))
    CREATE INDEX [IX_Place_Place] ON dbo.[Place] ([Place]);
GO

IF OBJECT_ID(N'dbo.[Plt9xHs12_Reading]', N'U') IS NULL
CREATE TABLE dbo.[Plt9xHs12_Reading] (
    [ID] INT NOT NULL,
    [Plt_Hs_Num] NVARCHAR(255) NULL,
    [Birth_Read_E] NVARCHAR(255) NULL,
    [Birth_Read_H] NVARCHAR(MAX) NULL,
    [Birth_Read_P] NVARCHAR(MAX) NULL,
    [Gochar_Read_E] NVARCHAR(MAX) NULL,
    [Gochar_Read_H] NVARCHAR(MAX) NULL,
    [Gochar_Read_P] NVARCHAR(MAX) NULL,
    [Lal_Kitab_P] NVARCHAR(MAX) NULL,
    [Lal_Kitab_E] NVARCHAR(MAX) NULL,
    [Granth_Soft_Web_Plt9xHs12] NVARCHAR(MAX) NULL,
    CONSTRAINT [PK_Plt9xHs12_Reading] PRIMARY KEY CLUSTERED ([ID])
);
GO

IF OBJECT_ID(N'dbo.[Plt9xSign12_Reading]', N'U') IS NULL
CREATE TABLE dbo.[Plt9xSign12_Reading] (
    [ID] INT NOT NULL,
    [Plt_in_Sign] NVARCHAR(255) NULL,
    [Granth_Soft_Web_Plt9xSign12] NVARCHAR(MAX) NULL,
    CONSTRAINT [PK_Plt9xSign12_Reading] PRIMARY KEY CLUSTERED ([ID])
);
GO

IF OBJECT_ID(N'dbo.[RasPrves9plts1950_2100]', N'U') IS NULL
CREATE TABLE dbo.[RasPrves9plts1950_2100] (
    [ID] INT NOT NULL,
    [Planet] NVARCHAR(255) NULL,
    [Sign] FLOAT NULL,
    [Entry_Dt] DATETIME2(3) NULL,
    [Entry_Tm] NVARCHAR(255) NULL,
    [Exit_Dt] DATETIME2(3) NULL,
    [Exit_Tm] NVARCHAR(255) NULL,
    CONSTRAINT [PK_RasPrves9plts1950_2100] PRIMARY KEY CLUSTERED ([ID])
);
GO

IF OBJECT_ID(N'dbo.[Record_F_Natives]', N'U') IS NULL
CREATE TABLE dbo.[Record_F_Natives] (
    [SN] INT NOT NULL,
    [Native_Name] NVARCHAR(255) NULL,
    [Gender] NVARCHAR(255) NULL,
    [sBirth_Dt] NVARCHAR(255) NULL,
    [sBirth_Time] NVARCHAR(255) NULL,
    [Birth_Place] NVARCHAR(255) NULL,
    [Country] NVARCHAR(255) NULL,
    [Temp_Rec] BIT NULL,
    [Addresses] NVARCHAR(MAX) NULL,
    [Remarks] NVARCHAR(MAX) NULL,
    [Asc] SMALLINT NULL,
    [Sun] INT NULL,
    [Mon] SMALLINT NULL,
    [Mar] SMALLINT NULL,
    [Mer] SMALLINT NULL,
    [Jup] SMALLINT NULL,
    [Ven] SMALLINT NULL,
    [Sat] SMALLINT NULL,
    [Rah] SMALLINT NULL,
    [Ket] SMALLINT NULL,
    [UA4] SMALLINT NULL,
    [UA5] SMALLINT NULL,
    [UA6] SMALLINT NULL,
    [UA7] SMALLINT NULL,
    [UA8] SMALLINT NULL,
    [VM4] SMALLINT NULL,
    [VM5] SMALLINT NULL,
    [VM6] SMALLINT NULL,
    [VM7] SMALLINT NULL,
    [VM8] SMALLINT NULL,
    [LifeSpheres] NVARCHAR(MAX) NULL,
    CONSTRAINT [PK_Record_F_Natives] PRIMARY KEY CLUSTERED ([SN])
);
GO

IF OBJECT_ID(N'dbo.[Sign_Reading]', N'U') IS NULL
CREATE TABLE dbo.[Sign_Reading] (
    [ID] INT NOT NULL,
    [Rsi_Nam] NVARCHAR(255) NULL,
    [Rsi_Reading_E] NVARCHAR(MAX) NULL,
    [Rsi_Reading_H] NVARCHAR(MAX) NULL,
    [Rsi_Reading_P] NVARCHAR(MAX) NULL,
    [Rsi_Reading_Granth_Soft_Web_H] NVARCHAR(MAX) NULL,
    [Rsi_Reading_Granth_Soft_Web_E] NVARCHAR(MAX) NULL,
    [Rasiwise_RajyogKarkaMarak_H] NVARCHAR(MAX) NULL,
    [Rasiwise_RajyogKarkaMarak_P] NVARCHAR(MAX) NULL,
    [How2dealSpouse] NVARCHAR(MAX) NULL,
    [Spouse1] NVARCHAR(MAX) NULL,
    [Spouse2] NVARCHAR(MAX) NULL,
    [Spouse3] NVARCHAR(MAX) NULL,
    [Spouse4] NVARCHAR(MAX) NULL,
    [Spouse5] NVARCHAR(MAX) NULL,
    [Spouse6] NVARCHAR(MAX) NULL,
    [Spouse7] NVARCHAR(MAX) NULL,
    [Spouse8] NVARCHAR(MAX) NULL,
    [Spouse9] NVARCHAR(MAX) NULL,
    [Spouse10] NVARCHAR(MAX) NULL,
    [Spouse11] NVARCHAR(MAX) NULL,
    [Spouse12] NVARCHAR(MAX) NULL,
    CONSTRAINT [PK_Sign_Reading] PRIMARY KEY CLUSTERED ([ID])
);
GO

IF OBJECT_ID(N'dbo.[Sign_Reading_Rnd]', N'U') IS NULL
CREATE TABLE dbo.[Sign_Reading_Rnd] (
    [ID] INT NOT NULL,
    [Sign_Name] NVARCHAR(50) NULL,
    [Sign_Reading_picked] NVARCHAR(MAX) NULL,
    [Sign_Reading_Bank_Dly] NVARCHAR(MAX) NULL,
    [ChkDate] NVARCHAR(50) NULL,
    CONSTRAINT [PK_Sign_Reading_Rnd] PRIMARY KEY CLUSTERED ([ID])
);
GO

IF OBJECT_ID(N'dbo.[Uday_Astha]', N'U') IS NULL
CREATE TABLE dbo.[Uday_Astha] (
    [RowId] INT IDENTITY(1,1) NOT NULL,
    [JDF_Mar] FLOAT NULL,
    [Mar_UA] NVARCHAR(255) NULL,
    [JDF_Mer] FLOAT NULL,
    [Mer_UA] NVARCHAR(255) NULL,
    [JDF_Jup] FLOAT NULL,
    [Jup_UA] NVARCHAR(255) NULL,
    [JDF_Ven] FLOAT NULL,
    [Ven_UA] NVARCHAR(255) NULL,
    [JDF_Sat] FLOAT NULL,
    [Sat_UA] NVARCHAR(255) NULL,
    CONSTRAINT [PK_Uday_Astha] PRIMARY KEY CLUSTERED ([RowId])
);
GO

IF OBJECT_ID(N'dbo.[Upay]', N'U') IS NULL
CREATE TABLE dbo.[Upay] (
    [ID] INT NOT NULL,
    [Upay] NVARCHAR(255) NULL,
    [Reading_E] NVARCHAR(MAX) NULL,
    [Reading_H] NVARCHAR(MAX) NULL,
    [Reading_P] NVARCHAR(MAX) NULL,
    [Reading_H1] NVARCHAR(MAX) NULL,
    [Reading_P1] NVARCHAR(MAX) NULL,
    CONSTRAINT [PK_Upay] PRIMARY KEY CLUSTERED ([ID])
);
GO

IF OBJECT_ID(N'dbo.[VivahMuhurtaDates]', N'U') IS NULL
CREATE TABLE dbo.[VivahMuhurtaDates] (
    [ID] INT NOT NULL,
    [Muh1] DATETIME2(3) NULL,
    [Muh2] DATETIME2(3) NULL,
    [Muh3] DATETIME2(3) NULL,
    [Muh4] DATETIME2(3) NULL,
    [Muh5] DATETIME2(3) NULL,
    [Muh6] DATETIME2(3) NULL,
    [Muh7] DATETIME2(3) NULL,
    [Muh8] DATETIME2(3) NULL,
    [Muh9] DATETIME2(3) NULL,
    [Muh10] DATETIME2(3) NULL,
    [Muh11] DATETIME2(3) NULL,
    [Muh12] DATETIME2(3) NULL,
    [Muh13] DATETIME2(3) NULL,
    [Muh14] DATETIME2(3) NULL,
    [Muh15] DATETIME2(3) NULL,
    [Muh16] DATETIME2(3) NULL,
    [Muh17] DATETIME2(3) NULL,
    [Muh18] DATETIME2(3) NULL,
    [Muh19] DATETIME2(3) NULL,
    [Muh20] DATETIME2(3) NULL,
    [Muh21] DATETIME2(3) NULL,
    [Muh22] DATETIME2(3) NULL,
    [Muh23] DATETIME2(3) NULL,
    [Muh24] DATETIME2(3) NULL,
    [Muh25] DATETIME2(3) NULL,
    [Muh26] DATETIME2(3) NULL,
    [Muh27] DATETIME2(3) NULL,
    [Muh28] DATETIME2(3) NULL,
    [Muh29] DATETIME2(3) NULL,
    [Muh30] DATETIME2(3) NULL,
    [Muh31] DATETIME2(3) NULL,
    [Muh32] DATETIME2(3) NULL,
    [Muh33] DATETIME2(3) NULL,
    [Muh34] DATETIME2(3) NULL,
    [Muh35] DATETIME2(3) NULL,
    [Muh36] DATETIME2(3) NULL,
    [Muh37] DATETIME2(3) NULL,
    [Muh38] DATETIME2(3) NULL,
    [Muh39] DATETIME2(3) NULL,
    [Muh40] DATETIME2(3) NULL,
    [Muh41] DATETIME2(3) NULL,
    [Muh42] DATETIME2(3) NULL,
    [Muh43] DATETIME2(3) NULL,
    [Muh44] DATETIME2(3) NULL,
    [Muh45] DATETIME2(3) NULL,
    [Muh46] DATETIME2(3) NULL,
    [Muh47] DATETIME2(3) NULL,
    [Muh48] DATETIME2(3) NULL,
    [Muh49] DATETIME2(3) NULL,
    [Muh50] DATETIME2(3) NULL,
    [Muh51] DATETIME2(3) NULL,
    [Muh52] DATETIME2(3) NULL,
    [Muh53] DATETIME2(3) NULL,
    [Muh54] DATETIME2(3) NULL,
    [Muh55] DATETIME2(3) NULL,
    [Muh56] DATETIME2(3) NULL,
    [Muh57] DATETIME2(3) NULL,
    [Muh58] DATETIME2(3) NULL,
    [Muh59] DATETIME2(3) NULL,
    [Muh60] DATETIME2(3) NULL,
    [Muh61] DATETIME2(3) NULL,
    [Muh62] DATETIME2(3) NULL,
    [Muh63] DATETIME2(3) NULL,
    [Muh64] DATETIME2(3) NULL,
    [Muh65] DATETIME2(3) NULL,
    [Muh66] DATETIME2(3) NULL,
    [Muh67] DATETIME2(3) NULL,
    [Muh68] DATETIME2(3) NULL,
    [Muh69] DATETIME2(3) NULL,
    [Muh70] DATETIME2(3) NULL,
    [Muh71] DATETIME2(3) NULL,
    [Muh72] DATETIME2(3) NULL,
    [Muh73] DATETIME2(3) NULL,
    [Muh74] DATETIME2(3) NULL,
    [Muh75] DATETIME2(3) NULL,
    [Muh76] DATETIME2(3) NULL,
    [Muh77] DATETIME2(3) NULL,
    [Muh78] DATETIME2(3) NULL,
    [Muh79] DATETIME2(3) NULL,
    [Muh80] DATETIME2(3) NULL,
    [Muh81] DATETIME2(3) NULL,
    [Muh82] DATETIME2(3) NULL,
    [Muh83] DATETIME2(3) NULL,
    [Muh84] DATETIME2(3) NULL,
    [Muh85] DATETIME2(3) NULL,
    [Muh86] DATETIME2(3) NULL,
    [Muh87] DATETIME2(3) NULL,
    [Muh88] DATETIME2(3) NULL,
    [Muh89] DATETIME2(3) NULL,
    [Muh90] DATETIME2(3) NULL,
    [Muh91] DATETIME2(3) NULL,
    [Muh92] DATETIME2(3) NULL,
    [Muh93] DATETIME2(3) NULL,
    [Muh94] DATETIME2(3) NULL,
    [Muh95] DATETIME2(3) NULL,
    [Muh96] DATETIME2(3) NULL,
    [Muh97] DATETIME2(3) NULL,
    [Muh98] DATETIME2(3) NULL,
    [Muh99] DATETIME2(3) NULL,
    [Muh100] DATETIME2(3) NULL,
    [Muh101] DATETIME2(3) NULL,
    [Muh102] DATETIME2(3) NULL,
    [Muh103] DATETIME2(3) NULL,
    [Muh104] DATETIME2(3) NULL,
    [Muh105] DATETIME2(3) NULL,
    [Muh106] DATETIME2(3) NULL,
    [Muh107] DATETIME2(3) NULL,
    [Muh108] DATETIME2(3) NULL,
    [Muh109] DATETIME2(3) NULL,
    [Muh110] DATETIME2(3) NULL,
    [Muh111] DATETIME2(3) NULL,
    [Muh112] DATETIME2(3) NULL,
    [Muh113] DATETIME2(3) NULL,
    [Muh114] DATETIME2(3) NULL,
    [Muh115] DATETIME2(3) NULL,
    [Muh116] DATETIME2(3) NULL,
    [Muh117] DATETIME2(3) NULL,
    [Muh118] DATETIME2(3) NULL,
    [Muh119] DATETIME2(3) NULL,
    [Muh120] DATETIME2(3) NULL,
    [Muh121] DATETIME2(3) NULL,
    [Muh122] DATETIME2(3) NULL,
    [Muh123] DATETIME2(3) NULL,
    [Muh124] DATETIME2(3) NULL,
    [Muh125] DATETIME2(3) NULL,
    [Muh126] DATETIME2(3) NULL,
    [Muh127] DATETIME2(3) NULL,
    [Muh128] DATETIME2(3) NULL,
    [Muh129] DATETIME2(3) NULL,
    [Muh130] DATETIME2(3) NULL,
    [Muh131] DATETIME2(3) NULL,
    [Muh132] DATETIME2(3) NULL,
    [Muh133] DATETIME2(3) NULL,
    [Muh134] DATETIME2(3) NULL,
    [Muh135] DATETIME2(3) NULL,
    [Muh136] DATETIME2(3) NULL,
    [Muh137] DATETIME2(3) NULL,
    [Muh138] DATETIME2(3) NULL,
    [Muh139] DATETIME2(3) NULL,
    [Muh140] DATETIME2(3) NULL,
    [Muh141] DATETIME2(3) NULL,
    [Muh142] DATETIME2(3) NULL,
    [Muh143] DATETIME2(3) NULL,
    [Muh144] DATETIME2(3) NULL,
    [Muh145] DATETIME2(3) NULL,
    [Muh146] DATETIME2(3) NULL,
    [Muh147] DATETIME2(3) NULL,
    [Muh148] DATETIME2(3) NULL,
    [Muh149] DATETIME2(3) NULL,
    [Muh150] DATETIME2(3) NULL,
    [Muh151] DATETIME2(3) NULL,
    [Muh152] DATETIME2(3) NULL,
    [Muh153] DATETIME2(3) NULL,
    [Muh154] DATETIME2(3) NULL,
    [Muh155] DATETIME2(3) NULL,
    [Muh156] DATETIME2(3) NULL,
    [Muh157] DATETIME2(3) NULL,
    [Muh158] DATETIME2(3) NULL,
    [Muh159] DATETIME2(3) NULL,
    [Muh160] DATETIME2(3) NULL,
    [Muh161] DATETIME2(3) NULL,
    [Muh162] DATETIME2(3) NULL,
    [Muh163] DATETIME2(3) NULL,
    [Muh164] DATETIME2(3) NULL,
    [Muh165] DATETIME2(3) NULL,
    [Muh166] DATETIME2(3) NULL,
    [Muh167] DATETIME2(3) NULL,
    [Muh168] DATETIME2(3) NULL,
    [Muh169] DATETIME2(3) NULL,
    [Muh170] DATETIME2(3) NULL,
    [Muh171] DATETIME2(3) NULL,
    [Muh172] DATETIME2(3) NULL,
    [Muh173] DATETIME2(3) NULL,
    [Muh174] DATETIME2(3) NULL,
    [Muh175] DATETIME2(3) NULL,
    [Muh176] DATETIME2(3) NULL,
    [Muh177] DATETIME2(3) NULL,
    [Muh178] DATETIME2(3) NULL,
    [Muh179] DATETIME2(3) NULL,
    [Muh180] DATETIME2(3) NULL,
    [Muh181] DATETIME2(3) NULL,
    [Muh182] DATETIME2(3) NULL,
    [Muh183] DATETIME2(3) NULL,
    [Muh184] DATETIME2(3) NULL,
    [Muh185] DATETIME2(3) NULL,
    [Muh186] DATETIME2(3) NULL,
    [Muh187] DATETIME2(3) NULL,
    [Muh188] DATETIME2(3) NULL,
    [Muh189] DATETIME2(3) NULL,
    [Muh190] DATETIME2(3) NULL,
    CONSTRAINT [PK_VivahMuhurtaDates] PRIMARY KEY CLUSTERED ([ID])
);
GO

IF OBJECT_ID(N'dbo.[VivahMuhurtaPuja]', N'U') IS NULL
CREATE TABLE dbo.[VivahMuhurtaPuja] (
    [Muhurta_Dt] DATETIME2(3) NOT NULL,
    [Lagna1] FLOAT NULL,
    [Lagna1Remarks] NVARCHAR(255) NULL,
    [Lagna2] FLOAT NULL,
    [Lagna2Remarks] NVARCHAR(255) NULL,
    [Lagna3] FLOAT NULL,
    [Lagna3Remarks] NVARCHAR(255) NULL,
    [Lagna4] FLOAT NULL,
    [Lagna4Remarks] NVARCHAR(255) NULL,
    [Lagna5] FLOAT NULL,
    [Lagna5Remarks] NVARCHAR(255) NULL,
    [Lagna6] FLOAT NULL,
    [Lagna6Remarks] NVARCHAR(255) NULL,
    [Lagna7] NVARCHAR(255) NULL,
    [Lagna7Remarks] NVARCHAR(255) NULL,
    [Lagna8] NVARCHAR(255) NULL,
    [Lagna8Remarks] NVARCHAR(255) NULL,
    [Lagna9] NVARCHAR(255) NULL,
    [Lagna9Remarks] NVARCHAR(255) NULL,
    [Lagna10] NVARCHAR(255) NULL,
    [Lagna10Remarks] NVARCHAR(255) NULL,
    CONSTRAINT [PK_VivahMuhurtaPuja] PRIMARY KEY CLUSTERED ([Muhurta_Dt])
);
GO

IF OBJECT_ID(N'dbo.[Yogas]', N'U') IS NULL
CREATE TABLE dbo.[Yogas] (
    [RowId] INT IDENTITY(1,1) NOT NULL,
    [ID] SMALLINT NULL,
    [Yoga_Name] NVARCHAR(255) NULL,
    [Reading_E] NVARCHAR(MAX) NULL,
    [Reading_H] NVARCHAR(MAX) NULL,
    [Reading_P] NVARCHAR(MAX) NULL,
    CONSTRAINT [PK_Yogas] PRIMARY KEY CLUSTERED ([RowId])
);
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Yogas_ID' AND object_id = OBJECT_ID(N'dbo.[Yogas]'))
    CREATE INDEX [IX_Yogas_ID] ON dbo.[Yogas] ([ID]);
GO
