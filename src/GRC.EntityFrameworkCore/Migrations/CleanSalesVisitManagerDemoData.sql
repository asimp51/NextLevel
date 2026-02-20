-- ============================================================
-- Sales Visit Manager - CLEANUP Script
-- Deletes all demo seed data (reverse order to respect FKs)
-- ============================================================

DECLARE @TenantId INT = 2;

PRINT '>> Cleaning Sales Visit Manager demo data...'
PRINT ''

-- Step 9: Plan Items (depends on Plans + Companies)
DELETE FROM SalesWeeklyPlanItems WHERE TenantId = @TenantId AND Id BETWEEN 1 AND 17;
PRINT '   Deleted SalesWeeklyPlanItems (IDs 1-17)'

-- Step 8: Weekly Plans (depends on Teams)
DELETE FROM SalesWeeklyPlans WHERE TenantId = @TenantId AND Id BETWEEN 1 AND 3;
PRINT '   Deleted SalesWeeklyPlans (IDs 1-3)'

-- Step 7: Visit Services (depends on Visits + Services)
DELETE FROM SalesVisitServices WHERE TenantId = @TenantId AND Id BETWEEN 1 AND 12;
PRINT '   Deleted SalesVisitServices (IDs 1-12)'

-- Step 6: Visits (depends on Companies)
DELETE FROM SalesVisits WHERE TenantId = @TenantId AND Id BETWEEN 1 AND 12;
PRINT '   Deleted SalesVisits (IDs 1-12)'

-- Step 5: Team Members (if any exist for seeded teams)
DELETE FROM SalesTeamMembers WHERE SalesTeamId BETWEEN 1 AND 7;
PRINT '   Deleted SalesTeamMembers for teams 1-7'

-- Step 5: Teams (depends on Areas)
DELETE FROM SalesTeams WHERE TenantId = @TenantId AND Id BETWEEN 1 AND 7;
PRINT '   Deleted SalesTeams (IDs 1-7)'

-- Step 4: Companies (depends on Areas + CompanyTypes)
DELETE FROM SalesCompanies WHERE TenantId = @TenantId AND Id BETWEEN 1 AND 20;
PRINT '   Deleted SalesCompanies (IDs 1-20)'

-- Step 3: Services
DELETE FROM SalesServices WHERE TenantId = @TenantId AND Id BETWEEN 1 AND 8;
PRINT '   Deleted SalesServices (IDs 1-8)'

-- Step 2: Areas
DELETE FROM SalesAreas WHERE TenantId = @TenantId AND Id BETWEEN 1 AND 10;
PRINT '   Deleted SalesAreas (IDs 1-10)'

-- Step 1: Company Types (Sectors)
DELETE FROM SalesCompanyTypes WHERE TenantId = @TenantId AND Id BETWEEN 1 AND 8;
PRINT '   Deleted SalesCompanyTypes (IDs 1-8)'

PRINT ''
PRINT '  CLEANUP COMPLETE! All demo data removed.'
PRINT '  You can now re-run the seed script safely.'
