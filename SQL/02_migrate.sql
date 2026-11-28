-- Load Indu.mdb into NirmalaDB. Run 01_schema.sql first.
-- Requires Microsoft.ACE.OLEDB.12.0 on the SQL Server machine (same bitness as SQL Server).
-- Does not delete duplicate Place or Yogas rows. Trims trailing spaces on text columns during insert.
-- Re-runnable: TRUNCATE then insert. RowId values are reassigned.
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO
USE NirmalaDB;
GO
IF EXISTS (SELECT 1 FROM sys.servers WHERE name = N'AccessIndu')
    EXEC sp_dropserver @server = N'AccessIndu', @droplogins = 'droplogins';
GO
EXEC sp_addlinkedserver
    @server = N'AccessIndu',
    @srvproduct = N'Access',
    @provider = N'Microsoft.ACE.OLEDB.12.0',
    @datasrc = N'd:\NirmlaV2\Indu.mdb';
GO
EXEC sp_addlinkedsrvlogin
    @rmtsrvname = N'AccessIndu',
    @useself = N'False',
    @locallogin = NULL,
    @rmtuser = NULL,
    @rmtpassword = NULL;
GO
EXEC sp_serveroption N'AccessIndu', N'data access', N'true';
GO
-- ACE in-process. Needs sysadmin. Required on many SQL Server installs before the linked server will open an .mdb.
EXEC master.dbo.sp_MSset_oledb_prop N'Microsoft.ACE.OLEDB.12.0', N'AllowInProcess', 1;
EXEC master.dbo.sp_MSset_oledb_prop N'Microsoft.ACE.OLEDB.12.0', N'DynamicParameters', 1;
GO
-- Dirty data report. Review only. No deletes.
SELECT N'Place duplicate names' AS ReportName, Place, COUNT(*) AS Cnt
FROM AccessIndu...Place
GROUP BY Place
HAVING COUNT(*) > 1;
GO
SELECT N'Yogas duplicate ID' AS ReportName, ID, COUNT(*) AS Cnt
FROM AccessIndu...Yogas
GROUP BY ID
HAVING COUNT(*) > 1;
GO

TRUNCATE TABLE dbo.[Aspect_of_Planets];
INSERT INTO dbo.[Aspect_of_Planets] (
    [Aspects], [Sun], [Mon], [Mar], [Mer], [Jup], [Ven], [Sat], [Rah], [Ket]
)
SELECT
    RTRIM([Aspects]), RTRIM([Sun]), RTRIM([Mon]), RTRIM([Mar]), RTRIM([Mer]), RTRIM([Jup]), RTRIM([Ven]), RTRIM([Sat]), RTRIM([Rah]), RTRIM([Ket])
FROM AccessIndu...[Aspect_of_Planets];
GO

TRUNCATE TABLE dbo.[Brg_Reading];
INSERT INTO dbo.[Brg_Reading] (
    [ID_Brg], [Brg_Name], [Reading_E], [Reading_H], [Reading_P], [Reading_E_Granth_Soft_Web]
)
SELECT
    [ID_Brg], RTRIM([Brg_Name]), RTRIM([Reading_E]), RTRIM([Reading_H]), RTRIM([Reading_P]), RTRIM([Reading_E_Granth_Soft_Web])
FROM AccessIndu...[Brg_Reading];
GO

TRUNCATE TABLE dbo.[Combustion_4_Uday_Astha];
INSERT INTO dbo.[Combustion_4_Uday_Astha] (
    [MG_Ast_Dt], [MG_Ast_Tm], [MG_UA], [BD_Ast_Dt], [BD_Ast_Tm], [BD_UA], [GR_Ast_Dt], [GR_Ast_Tm], [GR_UA], [SK_Ast_Dt], [SK_Ast_Tm], [SK_UA], [SN_Ast_Dt], [SN_Ast_Tm], [SN_UA]
)
SELECT
    [MG_Ast_Dt], RTRIM([MG_Ast_Tm]), RTRIM([MG_UA]), [BD_Ast_Dt], RTRIM([BD_Ast_Tm]), RTRIM([BD_UA]), [GR_Ast_Dt], RTRIM([GR_Ast_Tm]), RTRIM([GR_UA]), [SK_Ast_Dt], RTRIM([SK_Ast_Tm]), RTRIM([SK_UA]), [SN_Ast_Dt], RTRIM([SN_Ast_Tm]), RTRIM([SN_UA])
FROM AccessIndu...[Combustion_4_Uday_Astha];
GO

TRUNCATE TABLE dbo.[Dasa_Lordship_Reading];
INSERT INTO dbo.[Dasa_Lordship_Reading] (
    [For_Asc], [Sun], [Mon], [Mar], [Mer], [Jup], [Ven], [Sat]
)
SELECT
    [For_Asc], RTRIM([Sun]), RTRIM([Mon]), RTRIM([Mar]), RTRIM([Mer]), RTRIM([Jup]), RTRIM([Ven]), RTRIM([Sat])
FROM AccessIndu...[Dasa_Lordship_Reading];
GO

TRUNCATE TABLE dbo.[Dasa_Reading];
INSERT INTO dbo.[Dasa_Reading] (
    [ID], [DasaLord_E], [DasaPhal_E], [DasaLord_H], [DasaPhal_H], [DasaLord_P], [DasaPhal_P]
)
SELECT
    [ID], RTRIM([DasaLord_E]), RTRIM([DasaPhal_E]), RTRIM([DasaLord_H]), RTRIM([DasaPhal_H]), RTRIM([DasaLord_P]), RTRIM([DasaPhal_P])
FROM AccessIndu...[Dasa_Reading];
GO

TRUNCATE TABLE dbo.[Gochar_Phal8Plts];
INSERT INTO dbo.[Gochar_Phal8Plts] (
    [House], [Sun_E], [Mon_E], [Mar_E], [Mer_E], [Jup_E], [Ven_E], [Sat_E], [Rah_E], [Ket_E], [Sun_H], [Mon_H], [Mar_H], [Mer_H], [Jup_H], [Ven_H], [Sat_H], [Rah_H], [Ket_H], [Sun_P], [Mon_P], [Mar_P], [Mer_P], [Jup_P], [Ven_P], [Sat_P], [Rah_P], [Ket_P]
)
SELECT
    [House], RTRIM([Sun_E]), RTRIM([Mon_E]), RTRIM([Mar_E]), RTRIM([Mer_E]), RTRIM([Jup_E]), RTRIM([Ven_E]), RTRIM([Sat_E]), RTRIM([Rah_E]), RTRIM([Ket_E]), RTRIM([Sun_H]), RTRIM([Mon_H]), RTRIM([Mar_H]), RTRIM([Mer_H]), RTRIM([Jup_H]), RTRIM([Ven_H]), RTRIM([Sat_H]), RTRIM([Rah_H]), RTRIM([Ket_H]), RTRIM([Sun_P]), RTRIM([Mon_P]), RTRIM([Mar_P]), RTRIM([Mer_P]), RTRIM([Jup_P]), RTRIM([Ven_P]), RTRIM([Sat_P]), RTRIM([Rah_P]), RTRIM([Ket_P])
FROM AccessIndu...[Gochar_Phal8Plts];
GO

TRUNCATE TABLE dbo.[Graha_Yuti];
INSERT INTO dbo.[Graha_Yuti] (
    [ID], [Yuti_Name], [Yuti_Phal]
)
SELECT
    [ID], RTRIM([Yuti_Name]), RTRIM([Yuti_Phal])
FROM AccessIndu...[Graha_Yuti];
GO

TRUNCATE TABLE dbo.[House_Reading];
INSERT INTO dbo.[House_Reading] (
    [ID], [House_Type], [HReading_E], [HReading_H], [HReading_P]
)
SELECT
    [ID], RTRIM([House_Type]), RTRIM([HReading_E]), RTRIM([HReading_H]), RTRIM([HReading_P])
FROM AccessIndu...[House_Reading];
GO

TRUNCATE TABLE dbo.[Lal_Kitab_Digits];
INSERT INTO dbo.[Lal_Kitab_Digits] (
    [ID], [Field1], [Field2], [Field3], [Field4], [Field5], [Field6], [Field7], [Field8], [Field9], [Field10], [Field11], [Field12]
)
SELECT
    [ID], [Field1], [Field2], [Field3], [Field4], [Field5], [Field6], [Field7], [Field8], [Field9], [Field10], [Field11], [Field12]
FROM AccessIndu...[Lal_Kitab_Digits];
GO

TRUNCATE TABLE dbo.[Lrd12xHs12_Reading];
INSERT INTO dbo.[Lrd12xHs12_Reading] (
    [ID], [Lrd_in_Hs], [LrdxHs_E], [LrdxHs_H], [LrdxHs_P], [Granth_Soft_Web_LrdxHs_H]
)
SELECT
    [ID], RTRIM([Lrd_in_Hs]), RTRIM([LrdxHs_E]), RTRIM([LrdxHs_H]), RTRIM([LrdxHs_P]), RTRIM([Granth_Soft_Web_LrdxHs_H])
FROM AccessIndu...[Lrd12xHs12_Reading];
GO

TRUNCATE TABLE dbo.[MatchDet];
INSERT INTO dbo.[MatchDet] (
    [ID], [Field1], [Field2], [Field3], [Field4], [Field5], [Field6], [Field7], [Field8], [Field9], [Field10], [Field11], [Field12], [Field13], [Field14], [Field15], [Field16], [Field17], [Field18], [Field19], [Field20], [Field21], [Field22], [Field23], [Field24], [Field25], [Field26], [Field27], [Field28], [Field29], [Field30], [Field31], [Field32], [Field33], [Field34], [Field35], [Field36]
)
SELECT
    [ID], RTRIM([Field1]), RTRIM([Field2]), RTRIM([Field3]), RTRIM([Field4]), RTRIM([Field5]), RTRIM([Field6]), RTRIM([Field7]), RTRIM([Field8]), RTRIM([Field9]), RTRIM([Field10]), RTRIM([Field11]), RTRIM([Field12]), RTRIM([Field13]), RTRIM([Field14]), RTRIM([Field15]), RTRIM([Field16]), RTRIM([Field17]), RTRIM([Field18]), RTRIM([Field19]), RTRIM([Field20]), RTRIM([Field21]), RTRIM([Field22]), RTRIM([Field23]), RTRIM([Field24]), RTRIM([Field25]), RTRIM([Field26]), RTRIM([Field27]), RTRIM([Field28]), RTRIM([Field29]), RTRIM([Field30]), RTRIM([Field31]), RTRIM([Field32]), RTRIM([Field33]), RTRIM([Field34]), RTRIM([Field35]), RTRIM([Field36])
FROM AccessIndu...[MatchDet];
GO

TRUNCATE TABLE dbo.[Misc];
INSERT INTO dbo.[Misc] (
    [ID], [Description], [Reading_H], [Reading_P], [Reading_E]
)
SELECT
    [ID], RTRIM([Description]), RTRIM([Reading_H]), RTRIM([Reading_P]), RTRIM([Reading_E])
FROM AccessIndu...[Misc];
GO

TRUNCATE TABLE dbo.[Mutual_Aspects_of_Plts];
INSERT INTO dbo.[Mutual_Aspects_of_Plts] (
    [Aspect_Name], [Effect]
)
SELECT
    RTRIM([Aspect_Name]), RTRIM([Effect])
FROM AccessIndu...[Mutual_Aspects_of_Plts];
GO

TRUNCATE TABLE dbo.[Nak27_Reading];
INSERT INTO dbo.[Nak27_Reading] (
    [ID], [Nak_Name], [Nak_Name_H], [NakPhal_H], [NakPhal_P], [NakPhal_E], [PastBirth_E_Q1], [PastBirth_E_Q2], [PastBirth_E_Q3], [PastBirth_E_Q4], [PastBirth_H_Q1], [PastBirth_H_Q2], [PastBirth_H_Q3], [PastBirth_H_Q4], [PastBirth_P_Q1], [PastBirth_P_Q2], [PastBirth_P_Q3], [PastBirth_P_Q4]
)
SELECT
    [ID], RTRIM([Nak_Name]), RTRIM([Nak_Name_H]), RTRIM([NakPhal_H]), RTRIM([NakPhal_P]), RTRIM([NakPhal_E]), RTRIM([PastBirth_E_Q1]), RTRIM([PastBirth_E_Q2]), RTRIM([PastBirth_E_Q3]), RTRIM([PastBirth_E_Q4]), RTRIM([PastBirth_H_Q1]), RTRIM([PastBirth_H_Q2]), RTRIM([PastBirth_H_Q3]), RTRIM([PastBirth_H_Q4]), RTRIM([PastBirth_P_Q1]), RTRIM([PastBirth_P_Q2]), RTRIM([PastBirth_P_Q3]), RTRIM([PastBirth_P_Q4])
FROM AccessIndu...[Nak27_Reading];
GO

TRUNCATE TABLE dbo.[NakCharan108_Reading];
INSERT INTO dbo.[NakCharan108_Reading] (
    [ID1], [Nak_108Charan], [Nak_Nam_Charan], [Nak_108Reading_GrnSofWeb], [PastBirth_Reading_H], [PastBirth_Reading_E], [PastBirth_Reading_P]
)
SELECT
    [ID1], [Nak_108Charan], RTRIM([Nak_Nam_Charan]), RTRIM([Nak_108Reading_GrnSofWeb]), RTRIM([PastBirth_Reading_H]), RTRIM([PastBirth_Reading_E]), RTRIM([PastBirth_Reading_P])
FROM AccessIndu...[NakCharan108_Reading];
GO

TRUNCATE TABLE dbo.[Numerology_Reading];
INSERT INTO dbo.[Numerology_Reading] (
    [Num], [Reading_E], [Spl_Advice], [Reading_P], [Reading_H], [Meaning]
)
SELECT
    [Num], RTRIM([Reading_E]), RTRIM([Spl_Advice]), RTRIM([Reading_P]), RTRIM([Reading_H]), RTRIM([Meaning])
FROM AccessIndu...[Numerology_Reading];
GO

TRUNCATE TABLE dbo.[Palmistry];
INSERT INTO dbo.[Palmistry] (
    [Palm_ID], [Palm_LineSign_Name_E], [Palm_Sign_Name_H], [Reading_E], [Reading_H], [Reading_P]
)
SELECT
    RTRIM([Palm_ID]), RTRIM([Palm_LineSign_Name_E]), RTRIM([Palm_Sign_Name_H]), RTRIM([Reading_E]), RTRIM([Reading_H]), RTRIM([Reading_P])
FROM AccessIndu...[Palmistry];
GO

TRUNCATE TABLE dbo.[Place];
INSERT INTO dbo.[Place] (
    [Place], [Country], [Latt], [Long], [TimeZone], [SMTCorr]
)
SELECT
    RTRIM([Place]), RTRIM([Country]), [Latt], [Long], RTRIM([TimeZone]), RTRIM([SMTCorr])
FROM AccessIndu...[Place];
GO

TRUNCATE TABLE dbo.[Plt9xHs12_Reading];
INSERT INTO dbo.[Plt9xHs12_Reading] (
    [ID], [Plt_Hs_Num], [Birth_Read_E], [Birth_Read_H], [Birth_Read_P], [Gochar_Read_E], [Gochar_Read_H], [Gochar_Read_P], [Lal_Kitab_P], [Lal_Kitab_E], [Granth_Soft_Web_Plt9xHs12]
)
SELECT
    [ID], RTRIM([Plt_Hs_Num]), RTRIM([Birth_Read_E]), RTRIM([Birth_Read_H]), RTRIM([Birth_Read_P]), RTRIM([Gochar_Read_E]), RTRIM([Gochar_Read_H]), RTRIM([Gochar_Read_P]), RTRIM([Lal_Kitab_P]), RTRIM([Lal_Kitab_E]), RTRIM([Granth_Soft_Web_Plt9xHs12])
FROM AccessIndu...[Plt9xHs12_Reading];
GO

TRUNCATE TABLE dbo.[Plt9xSign12_Reading];
INSERT INTO dbo.[Plt9xSign12_Reading] (
    [ID], [Plt_in_Sign], [Granth_Soft_Web_Plt9xSign12]
)
SELECT
    [ID], RTRIM([Plt_in_Sign]), RTRIM([Granth_Soft_Web_Plt9xSign12])
FROM AccessIndu...[Plt9xSign12_Reading];
GO

TRUNCATE TABLE dbo.[RasPrves9plts1950_2100];
INSERT INTO dbo.[RasPrves9plts1950_2100] (
    [ID], [Planet], [Sign], [Entry_Dt], [Entry_Tm], [Exit_Dt], [Exit_Tm]
)
SELECT
    [ID], RTRIM([Planet]), [Sign], [Entry_Dt], RTRIM([Entry_Tm]), [Exit_Dt], RTRIM([Exit_Tm])
FROM AccessIndu...[RasPrves9plts1950_2100];
GO

TRUNCATE TABLE dbo.[Record_F_Natives];
INSERT INTO dbo.[Record_F_Natives] (
    [SN], [Native_Name], [Gender], [sBirth_Dt], [sBirth_Time], [Birth_Place], [Country], [Temp_Rec], [Addresses], [Remarks], [Asc], [Sun], [Mon], [Mar], [Mer], [Jup], [Ven], [Sat], [Rah], [Ket], [UA4], [UA5], [UA6], [UA7], [UA8], [VM4], [VM5], [VM6], [VM7], [VM8], [LifeSpheres]
)
SELECT
    [SN], RTRIM([Native_Name]), RTRIM([Gender]), RTRIM([sBirth_Dt]), RTRIM([sBirth_Time]), RTRIM([Birth_Place]), RTRIM([Country]), CASE WHEN [Temp_Rec] IS NULL THEN NULL WHEN [Temp_Rec] <> 0 THEN CAST(1 AS bit) ELSE CAST(0 AS bit) END, RTRIM([Addresses]), RTRIM([Remarks]), [Asc], [Sun], [Mon], [Mar], [Mer], [Jup], [Ven], [Sat], [Rah], [Ket], [UA4], [UA5], [UA6], [UA7], [UA8], [VM4], [VM5], [VM6], [VM7], [VM8], RTRIM([LifeSpheres])
FROM AccessIndu...[Record_F_Natives];
GO

TRUNCATE TABLE dbo.[Sign_Reading];
INSERT INTO dbo.[Sign_Reading] (
    [ID], [Rsi_Nam], [Rsi_Reading_E], [Rsi_Reading_H], [Rsi_Reading_P], [Rsi_Reading_Granth_Soft_Web_H], [Rsi_Reading_Granth_Soft_Web_E], [Rasiwise_RajyogKarkaMarak_H], [Rasiwise_RajyogKarkaMarak_P], [How2dealSpouse], [Spouse1], [Spouse2], [Spouse3], [Spouse4], [Spouse5], [Spouse6], [Spouse7], [Spouse8], [Spouse9], [Spouse10], [Spouse11], [Spouse12]
)
SELECT
    [ID], RTRIM([Rsi_Nam]), RTRIM([Rsi_Reading_E]), RTRIM([Rsi_Reading_H]), RTRIM([Rsi_Reading_P]), RTRIM([Rsi_Reading_Granth_Soft_Web_H]), RTRIM([Rsi_Reading_Granth_Soft_Web_E]), RTRIM([Rasiwise_RajyogKarkaMarak_H]), RTRIM([Rasiwise_RajyogKarkaMarak_P]), RTRIM([How2dealSpouse]), RTRIM([Spouse1]), RTRIM([Spouse2]), RTRIM([Spouse3]), RTRIM([Spouse4]), RTRIM([Spouse5]), RTRIM([Spouse6]), RTRIM([Spouse7]), RTRIM([Spouse8]), RTRIM([Spouse9]), RTRIM([Spouse10]), RTRIM([Spouse11]), RTRIM([Spouse12])
FROM AccessIndu...[Sign_Reading];
GO

TRUNCATE TABLE dbo.[Sign_Reading_Rnd];
INSERT INTO dbo.[Sign_Reading_Rnd] (
    [ID], [Sign_Name], [Sign_Reading_picked], [Sign_Reading_Bank_Dly], [ChkDate]
)
SELECT
    [ID], RTRIM([Sign_Name]), RTRIM([Sign_Reading_picked]), RTRIM([Sign_Reading_Bank_Dly]), RTRIM([ChkDate])
FROM AccessIndu...[Sign_Reading_Rnd];
GO

TRUNCATE TABLE dbo.[Uday_Astha];
INSERT INTO dbo.[Uday_Astha] (
    [JDF_Mar], [Mar_UA], [JDF_Mer], [Mer_UA], [JDF_Jup], [Jup_UA], [JDF_Ven], [Ven_UA], [JDF_Sat], [Sat_UA]
)
SELECT
    [JDF_Mar], RTRIM([Mar_UA]), [JDF_Mer], RTRIM([Mer_UA]), [JDF_Jup], RTRIM([Jup_UA]), [JDF_Ven], RTRIM([Ven_UA]), [JDF_Sat], RTRIM([Sat_UA])
FROM AccessIndu...[Uday_Astha];
GO

TRUNCATE TABLE dbo.[Upay];
INSERT INTO dbo.[Upay] (
    [ID], [Upay], [Reading_E], [Reading_H], [Reading_P], [Reading_H1], [Reading_P1]
)
SELECT
    [ID], RTRIM([Upay]), RTRIM([Reading_E]), RTRIM([Reading_H]), RTRIM([Reading_P]), RTRIM([Reading_H1]), RTRIM([Reading_P1])
FROM AccessIndu...[Upay];
GO

TRUNCATE TABLE dbo.[VivahMuhurtaDates];
INSERT INTO dbo.[VivahMuhurtaDates] (
    [ID], [Muh1], [Muh2], [Muh3], [Muh4], [Muh5], [Muh6], [Muh7], [Muh8], [Muh9], [Muh10], [Muh11], [Muh12], [Muh13], [Muh14], [Muh15], [Muh16], [Muh17], [Muh18], [Muh19], [Muh20], [Muh21], [Muh22], [Muh23], [Muh24], [Muh25], [Muh26], [Muh27], [Muh28], [Muh29], [Muh30], [Muh31], [Muh32], [Muh33], [Muh34], [Muh35], [Muh36], [Muh37], [Muh38], [Muh39], [Muh40], [Muh41], [Muh42], [Muh43], [Muh44], [Muh45], [Muh46], [Muh47], [Muh48], [Muh49], [Muh50], [Muh51], [Muh52], [Muh53], [Muh54], [Muh55], [Muh56], [Muh57], [Muh58], [Muh59], [Muh60], [Muh61], [Muh62], [Muh63], [Muh64], [Muh65], [Muh66], [Muh67], [Muh68], [Muh69], [Muh70], [Muh71], [Muh72], [Muh73], [Muh74], [Muh75], [Muh76], [Muh77], [Muh78], [Muh79], [Muh80], [Muh81], [Muh82], [Muh83], [Muh84], [Muh85], [Muh86], [Muh87], [Muh88], [Muh89], [Muh90], [Muh91], [Muh92], [Muh93], [Muh94], [Muh95], [Muh96], [Muh97], [Muh98], [Muh99], [Muh100], [Muh101], [Muh102], [Muh103], [Muh104], [Muh105], [Muh106], [Muh107], [Muh108], [Muh109], [Muh110], [Muh111], [Muh112], [Muh113], [Muh114], [Muh115], [Muh116], [Muh117], [Muh118], [Muh119], [Muh120], [Muh121], [Muh122], [Muh123], [Muh124], [Muh125], [Muh126], [Muh127], [Muh128], [Muh129], [Muh130], [Muh131], [Muh132], [Muh133], [Muh134], [Muh135], [Muh136], [Muh137], [Muh138], [Muh139], [Muh140], [Muh141], [Muh142], [Muh143], [Muh144], [Muh145], [Muh146], [Muh147], [Muh148], [Muh149], [Muh150], [Muh151], [Muh152], [Muh153], [Muh154], [Muh155], [Muh156], [Muh157], [Muh158], [Muh159], [Muh160], [Muh161], [Muh162], [Muh163], [Muh164], [Muh165], [Muh166], [Muh167], [Muh168], [Muh169], [Muh170], [Muh171], [Muh172], [Muh173], [Muh174], [Muh175], [Muh176], [Muh177], [Muh178], [Muh179], [Muh180], [Muh181], [Muh182], [Muh183], [Muh184], [Muh185], [Muh186], [Muh187], [Muh188], [Muh189], [Muh190]
)
SELECT
    [ID], [Muh1], [Muh2], [Muh3], [Muh4], [Muh5], [Muh6], [Muh7], [Muh8], [Muh9], [Muh10], [Muh11], [Muh12], [Muh13], [Muh14], [Muh15], [Muh16], [Muh17], [Muh18], [Muh19], [Muh20], [Muh21], [Muh22], [Muh23], [Muh24], [Muh25], [Muh26], [Muh27], [Muh28], [Muh29], [Muh30], [Muh31], [Muh32], [Muh33], [Muh34], [Muh35], [Muh36], [Muh37], [Muh38], [Muh39], [Muh40], [Muh41], [Muh42], [Muh43], [Muh44], [Muh45], [Muh46], [Muh47], [Muh48], [Muh49], [Muh50], [Muh51], [Muh52], [Muh53], [Muh54], [Muh55], [Muh56], [Muh57], [Muh58], [Muh59], [Muh60], [Muh61], [Muh62], [Muh63], [Muh64], [Muh65], [Muh66], [Muh67], [Muh68], [Muh69], [Muh70], [Muh71], [Muh72], [Muh73], [Muh74], [Muh75], [Muh76], [Muh77], [Muh78], [Muh79], [Muh80], [Muh81], [Muh82], [Muh83], [Muh84], [Muh85], [Muh86], [Muh87], [Muh88], [Muh89], [Muh90], [Muh91], [Muh92], [Muh93], [Muh94], [Muh95], [Muh96], [Muh97], [Muh98], [Muh99], [Muh100], [Muh101], [Muh102], [Muh103], [Muh104], [Muh105], [Muh106], [Muh107], [Muh108], [Muh109], [Muh110], [Muh111], [Muh112], [Muh113], [Muh114], [Muh115], [Muh116], [Muh117], [Muh118], [Muh119], [Muh120], [Muh121], [Muh122], [Muh123], [Muh124], [Muh125], [Muh126], [Muh127], [Muh128], [Muh129], [Muh130], [Muh131], [Muh132], [Muh133], [Muh134], [Muh135], [Muh136], [Muh137], [Muh138], [Muh139], [Muh140], [Muh141], [Muh142], [Muh143], [Muh144], [Muh145], [Muh146], [Muh147], [Muh148], [Muh149], [Muh150], [Muh151], [Muh152], [Muh153], [Muh154], [Muh155], [Muh156], [Muh157], [Muh158], [Muh159], [Muh160], [Muh161], [Muh162], [Muh163], [Muh164], [Muh165], [Muh166], [Muh167], [Muh168], [Muh169], [Muh170], [Muh171], [Muh172], [Muh173], [Muh174], [Muh175], [Muh176], [Muh177], [Muh178], [Muh179], [Muh180], [Muh181], [Muh182], [Muh183], [Muh184], [Muh185], [Muh186], [Muh187], [Muh188], [Muh189], [Muh190]
FROM AccessIndu...[VivahMuhurtaDates];
GO

TRUNCATE TABLE dbo.[VivahMuhurtaPuja];
INSERT INTO dbo.[VivahMuhurtaPuja] (
    [Muhurta_Dt], [Lagna1], [Lagna1Remarks], [Lagna2], [Lagna2Remarks], [Lagna3], [Lagna3Remarks], [Lagna4], [Lagna4Remarks], [Lagna5], [Lagna5Remarks], [Lagna6], [Lagna6Remarks], [Lagna7], [Lagna7Remarks], [Lagna8], [Lagna8Remarks], [Lagna9], [Lagna9Remarks], [Lagna10], [Lagna10Remarks]
)
SELECT
    [Muhurta_Dt], [Lagna1], RTRIM([Lagna1Remarks]), [Lagna2], RTRIM([Lagna2Remarks]), [Lagna3], RTRIM([Lagna3Remarks]), [Lagna4], RTRIM([Lagna4Remarks]), [Lagna5], RTRIM([Lagna5Remarks]), [Lagna6], RTRIM([Lagna6Remarks]), RTRIM([Lagna7]), RTRIM([Lagna7Remarks]), RTRIM([Lagna8]), RTRIM([Lagna8Remarks]), RTRIM([Lagna9]), RTRIM([Lagna9Remarks]), RTRIM([Lagna10]), RTRIM([Lagna10Remarks])
FROM AccessIndu...[VivahMuhurtaPuja];
GO

TRUNCATE TABLE dbo.[Yogas];
INSERT INTO dbo.[Yogas] (
    [ID], [Yoga_Name], [Reading_E], [Reading_H], [Reading_P]
)
SELECT
    [ID], RTRIM([Yoga_Name]), RTRIM([Reading_E]), RTRIM([Reading_H]), RTRIM([Reading_P])
FROM AccessIndu...[Yogas];
GO
