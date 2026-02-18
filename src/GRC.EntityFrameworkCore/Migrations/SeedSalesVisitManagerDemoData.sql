-- ============================================================
-- Sales Visit Manager - Demo Seed Data
-- Run this script AFTER running EF migrations
-- Uses TenantId = 1, CreatorUserId = 2 (admin)
-- Bahrain-based demo data with real coordinates
-- ============================================================

-- NOTE: Replace @TenantId and @UserId if your setup differs
DECLARE @TenantId INT = 2;
DECLARE @UserId BIGINT = 6;       -- admin user
DECLARE @Now DATETIME = GETDATE();

-- ============================================================
-- STEP 1: Business Sectors (SalesCompanyTypes)
-- ============================================================
PRINT '>> Step 1: Seeding SalesCompanyTypes (Business Sectors)...'

SET IDENTITY_INSERT SalesCompanyTypes ON;

INSERT INTO SalesCompanyTypes (Id, TenantId, Name, Description, IsActive, IsDeleted, CreationTime, CreatorUserId)
VALUES
(1, @TenantId, N'Oil & Gas',          N'Oil, gas, and petrochemical companies',   1, 0, @Now, @UserId),
(2, @TenantId, N'Banking & Finance',   N'Banks, investment, and financial firms',  1, 0, @Now, @UserId),
(3, @TenantId, N'Healthcare',          N'Hospitals, clinics, and medical firms',   1, 0, @Now, @UserId),
(4, @TenantId, N'Construction',        N'Construction and real estate companies',  1, 0, @Now, @UserId),
(5, @TenantId, N'Hospitality',         N'Hotels, restaurants, and tourism',        1, 0, @Now, @UserId),
(6, @TenantId, N'Education',           N'Schools, universities, and training',     1, 0, @Now, @UserId),
(7, @TenantId, N'Retail',              N'Retail stores and shopping',              1, 0, @Now, @UserId),
(8, @TenantId, N'Technology',          N'IT, software, and telecom companies',     1, 0, @Now, @UserId);

SET IDENTITY_INSERT SalesCompanyTypes OFF;
PRINT '   Done. 8 sectors created.'

-- ============================================================
-- STEP 2: Sales Areas (Bahrain regions)
-- ============================================================
PRINT '>> Step 2: Seeding SalesAreas...'

SET IDENTITY_INSERT SalesAreas ON;

INSERT INTO SalesAreas (Id, TenantId, Name, Description, IsActive, IsDeleted, CreationTime, CreatorUserId)
VALUES
(1, @TenantId, N'Manama',            N'Capital city - central business district',     1, 0, @Now, @UserId),
(2, @TenantId, N'Muharraq',          N'Muharraq island and airport area',             1, 0, @Now, @UserId),
(3, @TenantId, N'Riffa',             N'East and West Riffa residential areas',        1, 0, @Now, @UserId),
(4, @TenantId, N'Seef',              N'Seef district - malls and commercial hub',     1, 0, @Now, @UserId),
(5, @TenantId, N'Juffair',           N'Juffair - hotels and diplomatic area',         1, 0, @Now, @UserId),
(6, @TenantId, N'Isa Town',          N'Isa Town residential and industrial',          1, 0, @Now, @UserId),
(7, @TenantId, N'Sitra',             N'Sitra industrial area',                        1, 0, @Now, @UserId),
(8, @TenantId, N'Bahrain Bay',       N'Bahrain Bay waterfront development',           1, 0, @Now, @UserId),
(9, @TenantId, N'Hidd',              N'Hidd industrial and logistics zone',           1, 0, @Now, @UserId),
(10, @TenantId, N'Amwaj Islands',    N'Amwaj Islands - luxury residential',           1, 0, @Now, @UserId);

SET IDENTITY_INSERT SalesAreas OFF;
PRINT '   Done. 10 areas created.'

-- ============================================================
-- STEP 3: Sales Services
-- ============================================================
PRINT '>> Step 3: Seeding SalesServices...'

SET IDENTITY_INSERT SalesServices ON;

INSERT INTO SalesServices (Id, TenantId, Name, Category, Description, IsActive, IsDeleted, CreationTime, CreatorUserId)
VALUES
(1, @TenantId, N'GRC Platform',            N'Software',     N'Full GRC compliance platform',           1, 0, @Now, @UserId),
(2, @TenantId, N'Risk Assessment',         N'Consulting',   N'Enterprise risk assessment service',     1, 0, @Now, @UserId),
(3, @TenantId, N'ISO Certification',       N'Consulting',   N'ISO 9001/14001/45001 certification',     1, 0, @Now, @UserId),
(4, @TenantId, N'Training Programs',       N'Training',     N'Compliance and safety training',          1, 0, @Now, @UserId),
(5, @TenantId, N'Internal Audit',          N'Consulting',   N'Internal audit management service',       1, 0, @Now, @UserId),
(6, @TenantId, N'Incident Management',     N'Software',     N'Incident reporting and tracking module',  1, 0, @Now, @UserId),
(7, @TenantId, N'Document Control',        N'Software',     N'Document management system',              1, 0, @Now, @UserId),
(8, @TenantId, N'HSE Management',          N'Consulting',   N'Health, safety & environment consulting', 1, 0, @Now, @UserId);

SET IDENTITY_INSERT SalesServices OFF;
PRINT '   Done. 8 services created.'

-- ============================================================
-- STEP 4: Sales Companies (with real Bahrain coordinates)
-- ============================================================
PRINT '>> Step 4: Seeding SalesCompanies...'

SET IDENTITY_INSERT SalesCompanies ON;

INSERT INTO SalesCompanies (Id, TenantId, Name, Address, ContactPerson, Designation, Phone, Email, InterestLevel, Latitude, Longitude, LastVisitDate, Notes, IsActive, SalesAreaId, SalesCompanyTypeId, IsDeleted, CreationTime, CreatorUserId)
VALUES
-- Manama companies
(1,  @TenantId, N'Bahrain Petroleum Company (BAPCO)',   N'Awali, Bahrain',                  N'Ahmed Al Khalifa',   N'Procurement Manager',  N'+973 17755555', N'ahmed@bapco.bh',        4, 26.0500, 50.5500, DATEADD(DAY, -45, @Now), N'Major prospect - interested in GRC platform', 1, 1, 1, 0, @Now, @UserId),
(2,  @TenantId, N'National Bank of Bahrain',            N'Government Avenue, Manama',        N'Fatima Hassan',      N'IT Director',          N'+973 17228800', N'fatima@nbb.bh',         5, 26.2285, 50.5860, DATEADD(DAY, -10, @Now), N'Existing client - renewal discussion',        1, 1, 2, 0, @Now, @UserId),
(3,  @TenantId, N'American Mission Hospital',           N'Building 921, Road 3621, Manama',  N'Dr. Sarah Jones',    N'Quality Director',     N'+973 17790025', N'sarah@amh.bh',          3, 26.2190, 50.5870, DATEADD(DAY, -20, @Now), N'Interested in ISO certification',              1, 1, 3, 0, @Now, @UserId),
(4,  @TenantId, N'Al Moayyed Contracting',              N'Road 1703, Manama',                N'Khalid Al Moayyed', N'HSE Manager',           N'+973 17402020', N'khalid@almoayyed.bh',   4, 26.2150, 50.5900, NULL,                    N'New lead from conference',                     1, 1, 4, 0, @Now, @UserId),

-- Seef companies
(5,  @TenantId, N'Gulf Hotel Group',                    N'Seef District',                    N'Ali Mahmood',        N'General Manager',      N'+973 17713000', N'ali@gulfhotel.bh',      3, 26.2300, 50.5350, DATEADD(DAY, -60, @Now), N'Hospitality sector - HSE focus',               1, 4, 5, 0, @Now, @UserId),
(6,  @TenantId, N'Bahrain Institute of Banking',        N'Seef, Building 1457',              N'Noor Al Doseri',     N'Operations Manager',   N'+973 17815555', N'noor@bibf.bh',          2, 26.2320, 50.5300, DATEADD(DAY, -90, @Now), N'Training programs opportunity',                1, 4, 6, 0, @Now, @UserId),
(7,  @TenantId, N'Investcorp',                          N'Investcorp House, Seef',           N'Omar Fakhro',        N'Compliance Officer',   N'+973 17532000', N'omar@investcorp.bh',    5, 26.2340, 50.5280, DATEADD(DAY, -5, @Now),  N'High priority - wants full GRC suite',         1, 4, 2, 0, @Now, @UserId),

-- Juffair companies
(8,  @TenantId, N'The Ritz-Carlton Bahrain',            N'Juffair Avenue',                   N'Maria Santos',       N'HR Director',          N'+973 17580000', N'maria@ritzcarlton.bh',  3, 26.2160, 50.6050, DATEADD(DAY, -15, @Now), N'Training needs assessment done',               1, 5, 5, 0, @Now, @UserId),
(9,  @TenantId, N'Juffair Medical Center',              N'Juffair, Block 342',               N'Dr. Aisha Yusuf',    N'Medical Director',     N'+973 17346789', N'aisha@jmc.bh',          2, 26.2100, 50.6020, NULL,                    N'Cold lead - needs follow up',                  1, 5, 3, 0, @Now, @UserId),

-- Muharraq companies
(10, @TenantId, N'Gulf Air',                            N'Muharraq Airport',                 N'Mohammed Al Binali', N'Safety Director',      N'+973 17222820', N'mohammed@gulfair.bh',   4, 26.2700, 50.6330, DATEADD(DAY, -30, @Now), N'Aviation safety compliance needs',             1, 2, 1, 0, @Now, @UserId),
(11, @TenantId, N'Bahrain Airport Company',             N'BIA Terminal, Muharraq',           N'Hasan Bucheeri',     N'Operations Director',  N'+973 17321155', N'hasan@bac.bh',          4, 26.2680, 50.6350, DATEADD(DAY, -8, @Now),  N'Infrastructure project - needs audit',         1, 2, 4, 0, @Now, @UserId),

-- Riffa companies
(12, @TenantId, N'Bahrain Defence Force Hospital',      N'Riffa, Southern Gov.',             N'Dr. Amina Rajab',    N'Quality Assurance',    N'+973 17662000', N'amina@bdfh.bh',         5, 26.1300, 50.5550, DATEADD(DAY, -3, @Now),  N'Large deal - hospital compliance suite',       1, 3, 3, 0, @Now, @UserId),
(13, @TenantId, N'Al Areen Resort',                     N'Al Areen, Riffa',                  N'Layla Mansour',      N'Facility Manager',     N'+973 17845000', N'layla@alareenresort.bh', 2, 26.0450, 50.4900, NULL,                   N'New contact at networking event',               1, 3, 5, 0, @Now, @UserId),

-- Sitra companies
(14, @TenantId, N'ALBA (Aluminium Bahrain)',            N'Sitra Industrial Area',            N'Yousif Al Sayed',    N'EHS Manager',          N'+973 17830000', N'yousif@alba.bh',        5, 26.1500, 50.6200, DATEADD(DAY, -7, @Now),  N'Major industrial client - HSE + audit',        1, 7, 1, 0, @Now, @UserId),
(15, @TenantId, N'Bahrain Steel',                       N'Hidd Industrial Area',             N'Rashed Al Dossary',  N'Plant Manager',        N'+973 17811811', N'rashed@bahrainsteel.bh', 3, 26.2400, 50.6500, DATEADD(DAY, -25, @Now), N'Industrial safety audit required',              1, 9, 1, 0, @Now, @UserId),

-- Bahrain Bay companies
(16, @TenantId, N'Arcapita Bank',                       N'Bahrain Bay, Tower 1',             N'Salman Al Zayani',   N'Risk Manager',         N'+973 17218333', N'salman@arcapita.bh',    4, 26.2420, 50.5750, DATEADD(DAY, -12, @Now), N'Financial compliance and risk management',     1, 8, 2, 0, @Now, @UserId),
(17, @TenantId, N'Four Seasons Hotel Bahrain',          N'Bahrain Bay',                      N'Elena Petrova',      N'Quality Manager',      N'+973 17115000', N'elena@fourseasons.bh',  3, 26.2450, 50.5780, NULL,                    N'Luxury hospitality - interested in training',  1, 8, 5, 0, @Now, @UserId),

-- Isa Town companies
(18, @TenantId, N'University of Bahrain',               N'Sakhir Campus, Isa Town',          N'Prof. Jamal Abbas',  N'Dean of Engineering',  N'+973 17437437', N'jamal@uob.bh',          2, 26.0600, 50.5100, DATEADD(DAY, -50, @Now), N'Academic partnership opportunity',              1, 6, 6, 0, @Now, @UserId),
(19, @TenantId, N'Bahrain Logistics Zone',              N'Isa Town Industrial',              N'Nasser Al Shatti',   N'Zone Manager',         N'+973 17401500', N'nasser@blz.bh',         3, 26.0550, 50.5050, NULL,                    N'Logistics compliance requirements',            1, 6, 4, 0, @Now, @UserId),

-- Amwaj Islands
(20, @TenantId, N'The Dragon Hotel & Resort',           N'Amwaj Islands',                    N'Chen Wei',           N'Operations Director',  N'+973 16033000', N'chen@dragonhotel.bh',   1, 26.2800, 50.6800, NULL,                    N'Initial contact - low priority',               1, 10, 5, 0, @Now, @UserId);

SET IDENTITY_INSERT SalesCompanies OFF;
PRINT '   Done. 20 companies created with Bahrain coordinates.'

-- ============================================================
-- STEP 5: Sales Teams (IsTeam=1) and Sales Persons (IsTeam=0)
-- Description stores comma-separated SalesArea IDs for multi-area
-- ============================================================
PRINT '>> Step 5: Seeding SalesTeams...'

SET IDENTITY_INSERT SalesTeams ON;

-- Individual Sales Persons (IsTeam = 0)
INSERT INTO SalesTeams (Id, TenantId, Name, Description, IsActive, IsTeam, SalesAreaId, ManagerId, IsDeleted, CreationTime, CreatorUserId)
VALUES
(1, @TenantId, N'Ahmed Al Doseri',    N'1,4,8',   1, 0, 1,  @UserId, 0, @Now, @UserId),   -- Covers Manama, Seef, Bahrain Bay
(2, @TenantId, N'Fatima Al Rashid',   N'5,2,10',  1, 0, 5,  @UserId, 0, @Now, @UserId),   -- Covers Juffair, Muharraq, Amwaj
(3, @TenantId, N'Hassan Al Mahmoud',  N'3,6,7',   1, 0, 3,  @UserId, 0, @Now, @UserId),   -- Covers Riffa, Isa Town, Sitra
(4, @TenantId, N'Noor Al Safar',      N'1,4,9',   1, 0, 4,  @UserId, 0, @Now, @UserId);   -- Covers Manama, Seef, Hidd

-- Sales Teams (IsTeam = 1)
INSERT INTO SalesTeams (Id, TenantId, Name, Description, IsActive, IsTeam, SalesAreaId, ManagerId, IsDeleted, CreationTime, CreatorUserId)
VALUES
(5, @TenantId, N'North Team',         N'1,2,4,5,8,10',  1, 1, 1,  @UserId, 0, @Now, @UserId),   -- Manama, Muharraq, Seef, Juffair, Bahrain Bay, Amwaj
(6, @TenantId, N'South Team',         N'3,6,7,9',       1, 1, 3,  @UserId, 0, @Now, @UserId),    -- Riffa, Isa Town, Sitra, Hidd
(7, @TenantId, N'Enterprise Team',    N'1,4,5,8',       1, 1, 1,  @UserId, 0, @Now, @UserId);    -- Key accounts team - Manama, Seef, Juffair, Bahrain Bay

SET IDENTITY_INSERT SalesTeams OFF;
PRINT '   Done. 4 persons + 3 teams created.'

-- ============================================================
-- STEP 6: Sales Visits (past visits for history)
-- ============================================================
PRINT '>> Step 6: Seeding SalesVisits...'

SET IDENTITY_INSERT SalesVisits ON;

-- VisitType: 1=New Business, 2=Follow-up, 3=Renewal, 4=Service Call
-- Outcome:   1=Interested, 2=Not Interested, 3=Callback Requested, 4=Deal Closed, 5=Pending
INSERT INTO SalesVisits (Id, TenantId, VisitDate, VisitType, Outcome, Notes, UserId, SalesCompanyId, IsDeleted, CreationTime, CreatorUserId)
VALUES
(1,  @TenantId, DATEADD(DAY, -10, @Now),  2, 1, N'Follow-up on GRC platform demo. Client very interested in risk module.',                    @UserId, 2,  0, @Now, @UserId),
(2,  @TenantId, DATEADD(DAY, -8,  @Now),  2, 4, N'Deal closed! Signed 2-year contract for internal audit module.',                            @UserId, 11, 0, @Now, @UserId),
(3,  @TenantId, DATEADD(DAY, -7,  @Now),  1, 1, N'Initial meeting with EHS team. Impressed by incident management features.',                 @UserId, 14, 0, @Now, @UserId),
(4,  @TenantId, DATEADD(DAY, -5,  @Now),  2, 4, N'Contract signed for full GRC suite. Implementation starts next month.',                     @UserId, 7,  0, @Now, @UserId),
(5,  @TenantId, DATEADD(DAY, -3,  @Now),  2, 1, N'Presented compliance dashboard to quality team. Will send proposal this week.',              @UserId, 12, 0, @Now, @UserId),
(6,  @TenantId, DATEADD(DAY, -15, @Now),  1, 3, N'HR director wants training module demo. Scheduling for next week.',                         @UserId, 8,  0, @Now, @UserId),
(7,  @TenantId, DATEADD(DAY, -20, @Now),  1, 1, N'Quality director interested in ISO certification consulting package.',                      @UserId, 3,  0, @Now, @UserId),
(8,  @TenantId, DATEADD(DAY, -12, @Now),  1, 5, N'Met with risk manager. Need to prepare custom pricing proposal.',                           @UserId, 16, 0, @Now, @UserId),
(9,  @TenantId, DATEADD(DAY, -30, @Now),  1, 3, N'Safety director wants aviation-specific compliance features. Need product team input.',     @UserId, 10, 0, @Now, @UserId),
(10, @TenantId, DATEADD(DAY, -25, @Now),  4, 5, N'Service call for audit module. Resolved report formatting issue.',                          @UserId, 15, 0, @Now, @UserId),
(11, @TenantId, DATEADD(DAY, -45, @Now),  1, 3, N'Large prospect. Procurement reviewing our proposal. Needs BAPCO board approval.',           @UserId, 1,  0, @Now, @UserId),
(12, @TenantId, DATEADD(DAY, -50, @Now),  1, 2, N'Academic use case. Budget constraints - not moving forward at this time.',                  @UserId, 18, 0, @Now, @UserId);

SET IDENTITY_INSERT SalesVisits OFF;
PRINT '   Done. 12 past visits created.'

-- ============================================================
-- STEP 7: Sales Visit Services (link visits to services discussed)
-- ============================================================
PRINT '>> Step 7: Seeding SalesVisitServices...'

SET IDENTITY_INSERT SalesVisitServices ON;

INSERT INTO SalesVisitServices (Id, TenantId, IsDiscussed, Notes, SalesVisitId, SalesServiceId, IsDeleted, CreationTime, CreatorUserId)
VALUES
(1,  @TenantId, 1, NULL,                        1,  1, 0, @Now, @UserId),  -- NBB visit: GRC Platform
(2,  @TenantId, 1, NULL,                        1,  2, 0, @Now, @UserId),  -- NBB visit: Risk Assessment
(3,  @TenantId, 1, NULL,                        2,  5, 0, @Now, @UserId),  -- Airport visit: Internal Audit
(4,  @TenantId, 1, NULL,                        3,  6, 0, @Now, @UserId),  -- ALBA visit: Incident Management
(5,  @TenantId, 1, NULL,                        3,  8, 0, @Now, @UserId),  -- ALBA visit: HSE Management
(6,  @TenantId, 1, NULL,                        4,  1, 0, @Now, @UserId),  -- Investcorp: GRC Platform
(7,  @TenantId, 1, NULL,                        5,  1, 0, @Now, @UserId),  -- BDF Hospital: GRC Platform
(8,  @TenantId, 1, NULL,                        5,  3, 0, @Now, @UserId),  -- BDF Hospital: ISO Certification
(9,  @TenantId, 1, NULL,                        6,  4, 0, @Now, @UserId),  -- Ritz-Carlton: Training
(10, @TenantId, 1, NULL,                        7,  3, 0, @Now, @UserId),  -- AMH: ISO Certification
(11, @TenantId, 1, NULL,                        8,  2, 0, @Now, @UserId),  -- Arcapita: Risk Assessment
(12, @TenantId, 1, NULL,                        9,  8, 0, @Now, @UserId);  -- Gulf Air: HSE Management

SET IDENTITY_INSERT SalesVisitServices OFF;
PRINT '   Done. 12 visit-service links created.'

-- ============================================================
-- STEP 8: Weekly Plan (saved plan with FilterContext)
-- ============================================================
PRINT '>> Step 8: Seeding SalesWeeklyPlans...'

-- Calculate this week's Monday
DECLARE @ThisMonday DATETIME = DATEADD(DAY, -(DATEPART(WEEKDAY, @Now) + 5) % 7, CAST(@Now AS DATE));
DECLARE @ThisSunday DATETIME = DATEADD(DAY, 6, @ThisMonday);
DECLARE @NextMonday DATETIME = DATEADD(DAY, 7, @ThisMonday);
DECLARE @NextSunday DATETIME = DATEADD(DAY, 6, @NextMonday);

SET IDENTITY_INSERT SalesWeeklyPlans ON;

INSERT INTO SalesWeeklyPlans (Id, TenantId, WeekStartDate, WeekEndDate, DailyVisitTarget, NewVisitRatio, OptimizeRoute, Status, PlanName, Notes, FilterContext, UserId, SalesTeamId, IsDeleted, CreationTime, CreatorUserId)
VALUES
-- Plan 1: This week - Ahmed's plan for Manama/Seef
(1, @TenantId, @ThisMonday, @ThisSunday, 4, 50, 1, 2,
   N'Ahmed - Manama & Seef Week',
   N'Focus on banking and finance sector this week',
   N'{"filterType":"person","salesTeamId":1,"isTeam":false,"areaIds":[1,4,8],"sectorIds":[]}',
   @UserId, NULL, 0, @Now, @UserId),

-- Plan 2: Next week - Enterprise Team plan
(2, @TenantId, @NextMonday, @NextSunday, 5, 40, 1, 1,
   N'Enterprise Team - Key Accounts',
   N'Enterprise team covering key accounts in premium areas',
   N'{"filterType":"team","salesTeamId":7,"isTeam":true,"areaIds":[1,4,5,8],"sectorIds":[]}',
   @UserId, 7, 0, @Now, @UserId),

-- Plan 3: This week - By Sector (Oil & Gas focus)
(3, @TenantId, @ThisMonday, @ThisSunday, 3, 60, 1, 2,
   N'Oil & Gas Sector Push',
   N'Targeting all Oil & Gas companies across Bahrain',
   N'{"filterType":"sector","salesTeamId":3,"isTeam":false,"areaIds":[1,3,7,9],"sectorIds":[1]}',
   @UserId, NULL, 0, DATEADD(DAY, -1, @Now), @UserId);

SET IDENTITY_INSERT SalesWeeklyPlans OFF;
PRINT '   Done. 3 weekly plans created.'

-- ============================================================
-- STEP 9: Weekly Plan Items (visits on the calendar)
-- ============================================================
PRINT '>> Step 9: Seeding SalesWeeklyPlanItems...'

SET IDENTITY_INSERT SalesWeeklyPlanItems ON;

-- Plan 1 items (Ahmed's Manama/Seef plan - this week)
INSERT INTO SalesWeeklyPlanItems (Id, TenantId, PlannedDate, PlannedTime, VisitType, IsCompleted, Notes, SalesVisitId, SalesWeeklyPlanId, SalesCompanyId, IsDeleted, CreationTime, CreatorUserId)
VALUES
-- Monday
(1,  @TenantId, @ThisMonday,                  CAST('09:00' AS DATETIME), 2, 0, N'Follow up on GRC proposal',    NULL, 1, 2,  0, @Now, @UserId),   -- NBB
(2,  @TenantId, @ThisMonday,                  CAST('11:00' AS DATETIME), 1, 0, N'Initial pitch meeting',         NULL, 1, 4,  0, @Now, @UserId),   -- Al Moayyed

-- Tuesday
(3,  @TenantId, DATEADD(DAY, 1, @ThisMonday), CAST('09:30' AS DATETIME), 2, 0, N'Demo GRC suite',               NULL, 1, 7,  0, @Now, @UserId),   -- Investcorp
(4,  @TenantId, DATEADD(DAY, 1, @ThisMonday), CAST('14:00' AS DATETIME), 1, 0, N'Discuss training programs',     NULL, 1, 6,  0, @Now, @UserId),   -- BIBF

-- Wednesday
(5,  @TenantId, DATEADD(DAY, 2, @ThisMonday), CAST('10:00' AS DATETIME), 2, 0, N'Proposal review with risk team', NULL, 1, 16, 0, @Now, @UserId),  -- Arcapita
(6,  @TenantId, DATEADD(DAY, 2, @ThisMonday), CAST('13:00' AS DATETIME), 1, 0, N'Quality management demo',       NULL, 1, 17, 0, @Now, @UserId),   -- Four Seasons

-- Thursday
(7,  @TenantId, DATEADD(DAY, 3, @ThisMonday), CAST('09:00' AS DATETIME), 1, 0, N'New prospect intro meeting',    NULL, 1, 5,  0, @Now, @UserId),   -- Gulf Hotel
(8,  @TenantId, DATEADD(DAY, 3, @ThisMonday), CAST('11:30' AS DATETIME), 2, 0, N'ISO certification follow-up',   NULL, 1, 3,  0, @Now, @UserId),   -- AMH

-- Sunday (Bahrain work week)
(9,  @TenantId, DATEADD(DAY, 6, @ThisMonday), CAST('10:00' AS DATETIME), 3, 0, N'Renewal discussion',            NULL, 1, 2,  0, @Now, @UserId),   -- NBB (again)

-- Plan 2 items (Enterprise Team - next week)
-- Monday
(10, @TenantId, @NextMonday,                  CAST('09:00' AS DATETIME), 2, 0, N'Contract signing follow-up',     NULL, 2, 7,  0, @Now, @UserId),   -- Investcorp
(11, @TenantId, @NextMonday,                  CAST('11:00' AS DATETIME), 1, 0, N'Present enterprise solution',    NULL, 2, 1,  0, @Now, @UserId),   -- BAPCO

-- Tuesday
(12, @TenantId, DATEADD(DAY, 1, @NextMonday), CAST('10:00' AS DATETIME), 1, 0, N'First meeting with IT team',    NULL, 2, 8,  0, @Now, @UserId),   -- Ritz-Carlton
(13, @TenantId, DATEADD(DAY, 1, @NextMonday), CAST('14:30' AS DATETIME), 2, 0, N'Risk module walkthrough',       NULL, 2, 16, 0, @Now, @UserId),   -- Arcapita

-- Wednesday
(14, @TenantId, DATEADD(DAY, 2, @NextMonday), CAST('09:30' AS DATETIME), 2, 0, N'Full platform demo',            NULL, 2, 12, 0, @Now, @UserId),   -- BDF Hospital

-- Plan 3 items (Oil & Gas Sector)
-- Monday
(15, @TenantId, @ThisMonday,                  CAST('08:30' AS DATETIME), 2, 0, N'Board proposal status check',    NULL, 3, 1,  0, @Now, @UserId),   -- BAPCO
-- Tuesday
(16, @TenantId, DATEADD(DAY, 1, @ThisMonday), CAST('10:00' AS DATETIME), 2, 0, N'EHS audit scheduling',          NULL, 3, 14, 0, @Now, @UserId),   -- ALBA
-- Wednesday
(17, @TenantId, DATEADD(DAY, 2, @ThisMonday), CAST('09:00' AS DATETIME), 4, 0, N'Service review meeting',        NULL, 3, 15, 0, @Now, @UserId);   -- Bahrain Steel

SET IDENTITY_INSERT SalesWeeklyPlanItems OFF;
PRINT '   Done. 17 plan items created across 3 plans.'

-- ============================================================
-- VERIFICATION QUERIES
-- ============================================================
PRINT ''
PRINT '============================================'
PRINT '  VERIFICATION - Data Summary'
PRINT '============================================'

SELECT 'SalesCompanyTypes (Sectors)' AS [Table], COUNT(*) AS [Count] FROM SalesCompanyTypes WHERE IsDeleted = 0 AND TenantId = @TenantId
UNION ALL SELECT 'SalesAreas', COUNT(*) FROM SalesAreas WHERE IsDeleted = 0 AND TenantId = @TenantId
UNION ALL SELECT 'SalesServices', COUNT(*) FROM SalesServices WHERE IsDeleted = 0 AND TenantId = @TenantId
UNION ALL SELECT 'SalesCompanies', COUNT(*) FROM SalesCompanies WHERE IsDeleted = 0 AND TenantId = @TenantId
UNION ALL SELECT 'SalesTeams (Persons)', COUNT(*) FROM SalesTeams WHERE IsDeleted = 0 AND TenantId = @TenantId AND IsTeam = 0
UNION ALL SELECT 'SalesTeams (Teams)', COUNT(*) FROM SalesTeams WHERE IsDeleted = 0 AND TenantId = @TenantId AND IsTeam = 1
UNION ALL SELECT 'SalesVisits', COUNT(*) FROM SalesVisits WHERE IsDeleted = 0 AND TenantId = @TenantId
UNION ALL SELECT 'SalesVisitServices', COUNT(*) FROM SalesVisitServices WHERE IsDeleted = 0 AND TenantId = @TenantId
UNION ALL SELECT 'SalesWeeklyPlans', COUNT(*) FROM SalesWeeklyPlans WHERE IsDeleted = 0 AND TenantId = @TenantId
UNION ALL SELECT 'SalesWeeklyPlanItems', COUNT(*) FROM SalesWeeklyPlanItems WHERE IsDeleted = 0 AND TenantId = @TenantId;

PRINT ''
PRINT '============================================'
PRINT '  TEST WORKFLOW - Step by Step'
PRINT '============================================'
PRINT ''
PRINT '1. Go to App/SalesWeeklyPlans'
PRINT '2. Radio "Plan by Sales Person" should be selected'
PRINT '3. Select "Ahmed Al Doseri" from the dropdown'
PRINT '   -> Areas auto-fill: Manama, Seef, Bahrain Bay'
PRINT '   -> Company cards load on the left sidebar'
PRINT ''
PRINT '4. Click "Load Saved Plan" dropdown'
PRINT '   -> You should see 3 saved plans:'
PRINT '      - Ahmed - Manama & Seef Week'
PRINT '      - Enterprise Team - Key Accounts'
PRINT '      - Oil & Gas Sector Push'
PRINT ''
PRINT '5. Select "Ahmed - Manama & Seef Week" and click Load Plan'
PRINT '   -> Calendar fills with 9 visits across the week'
PRINT '   -> Filter restores to Person mode with Ahmed selected'
PRINT ''
PRINT '6. Try drag-drop: Drag "Gulf Hotel Group" to Friday'
PRINT '   -> Card drops without popup'
PRINT '   -> Click on the dropped card to set time/notes'
PRINT ''
PRINT '7. Click route icon on any day with visits'
PRINT '   -> Route optimizer opens with map + optimized stops'
PRINT ''
PRINT '8. Switch radio to "Plan by Business Sector"'
PRINT '   -> Layout changes: Sectors first, Areas second, Assign To third'
PRINT '   -> Select "Oil & Gas" sector'
PRINT '   -> Assign To: choose User or Team'
PRINT ''
PRINT '9. Enter a plan name and click Save Plan'
PRINT '   -> New plan saves, appears in saved plans list'
PRINT ''
PRINT '  SEED DATA COMPLETE!'
