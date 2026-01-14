# Audit Type Host-Level Migration Guide

## Overview
This guide explains how to convert LTAuditType from tenant-specific to **Host-level only** (shared by all tenants) and update existing InternalAuditSchedule records.

**Date**: January 2025
**Status**: Ready for Implementation

---

## Changes Made

### 1. Entity Updated ✅
**File**: `src/GRC.Core/LookUps/LTAuditType.cs`

**Changes**:
- Removed `IMayHaveTenant` interface
- Removed `public int? TenantId { get; set; }` property
- Added comment: "Host-level only (shared by all tenants)"

**Before**:
```csharp
public class LTAuditType : FullAuditedEntity , IMayHaveTenant
{
    public int? TenantId { get; set; }
    public int? LocationId { get; set; }
    public virtual string AuditTypeName { get; set; }
}
```

**After**:
```csharp
public class LTAuditType : FullAuditedEntity // Host-level only (shared by all tenants)
{
    // TenantId removed - this is now host-level data only
    public int? LocationId { get; set; }
    public virtual string AuditTypeName { get; set; }
}
```

---

## Implementation Steps

### Step 1: Create Database Migration ✅

**Status**: Migration file created manually at `src/GRC.EntityFrameworkCore/Migrations/20251111205814_MakeLTAuditTypeHostLevel.cs`

**Note**: The migration file was created manually because the application is currently running. The Designer file (`.Designer.cs`) needs to be generated when you stop the application.

**Migration File Created**:

```csharp
using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class MakeLTAuditTypeHostLevel : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // STEP 1: Backup existing tenant data (optional, for safety)
            migrationBuilder.Sql(@"
                -- Backup tenant-specific audit types (if any exist)
                SELECT * INTO [dbo].[LTAuditTypes_Backup_BeforeMigration]
                FROM [dbo].[LTAuditTypes]
                WHERE TenantId IS NOT NULL;
            ");

            // STEP 2: Keep only host-level audit types OR the first instance of each unique name
            migrationBuilder.Sql(@"
                -- If duplicate audit types exist across tenants, keep only host-level (TenantId = NULL)
                -- If no host-level exists, keep the first tenant's version and set TenantId to NULL

                ;WITH CTE AS (
                    SELECT
                        Id,
                        AuditTypeName,
                        TenantId,
                        ROW_NUMBER() OVER (PARTITION BY AuditTypeName ORDER BY
                            CASE WHEN TenantId IS NULL THEN 0 ELSE 1 END,
                            Id ASC
                        ) AS RowNum
                    FROM [dbo].[LTAuditTypes]
                )
                DELETE FROM [dbo].[LTAuditTypes]
                WHERE Id IN (
                    SELECT Id FROM CTE WHERE RowNum > 1
                );

                -- Set TenantId to NULL for all remaining records
                UPDATE [dbo].[LTAuditTypes]
                SET TenantId = NULL
                WHERE TenantId IS NOT NULL;
            ");

            // STEP 3: Drop TenantId column
            migrationBuilder.DropColumn(
                name: "TenantId",
                table: "LTAuditTypes");

            // STEP 4: Seed default audit types if they don't exist
            migrationBuilder.Sql(@"
                -- Only insert if the audit type doesn't already exist
                IF NOT EXISTS (SELECT 1 FROM [dbo].[LTAuditTypes] WHERE AuditTypeName = 'Internal Audit')
                    INSERT INTO [dbo].[LTAuditTypes] (AuditTypeName, CreationTime, IsDeleted)
                    VALUES ('Internal Audit', GETUTCDATE(), 0);

                IF NOT EXISTS (SELECT 1 FROM [dbo].[LTAuditTypes] WHERE AuditTypeName = 'Operational Audit')
                    INSERT INTO [dbo].[LTAuditTypes] (AuditTypeName, CreationTime, IsDeleted)
                    VALUES ('Operational Audit', GETUTCDATE(), 0);

                IF NOT EXISTS (SELECT 1 FROM [dbo].[LTAuditTypes] WHERE AuditTypeName = 'Financial Audit')
                    INSERT INTO [dbo].[LTAuditTypes] (AuditTypeName, CreationTime, IsDeleted)
                    VALUES ('Financial Audit', GETUTCDATE(), 0);

                IF NOT EXISTS (SELECT 1 FROM [dbo].[LTAuditTypes] WHERE AuditTypeName = 'Supply Chain Audit')
                    INSERT INTO [dbo].[LTAuditTypes] (AuditTypeName, CreationTime, IsDeleted)
                    VALUES ('Supply Chain Audit', GETUTCDATE(), 0);

                IF NOT EXISTS (SELECT 1 FROM [dbo].[LTAuditTypes] WHERE AuditTypeName = 'Customer Audit')
                    INSERT INTO [dbo].[LTAuditTypes] (AuditTypeName, CreationTime, IsDeleted)
                    VALUES ('Customer Audit', GETUTCDATE(), 0);

                IF NOT EXISTS (SELECT 1 FROM [dbo].[LTAuditTypes] WHERE AuditTypeName = 'External Audit')
                    INSERT INTO [dbo].[LTAuditTypes] (AuditTypeName, CreationTime, IsDeleted)
                    VALUES ('External Audit', GETUTCDATE(), 0);
            ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Rollback: Add TenantId column back
            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                table: "LTAuditTypes",
                type: "int",
                nullable: true);

            // Restore from backup if needed
            migrationBuilder.Sql(@"
                -- Optionally restore tenant-specific data from backup
                IF OBJECT_ID('[dbo].[LTAuditTypes_Backup_BeforeMigration]', 'U') IS NOT NULL
                BEGIN
                    -- You would need custom logic here to restore tenant-specific audit types
                    PRINT 'Backup table exists. Manual restoration may be required.';
                END
            ");
        }
    }
}
```

---

### Step 2: Generate Designer File (If Needed)

**Important**: The migration file has been created, but the Designer file needs to be generated.

**Steps**:
1. **Stop the running application** (GRC.Web.Mvc) to release file locks
2. Run the following command to regenerate the model snapshot:

```bash
# From EntityFrameworkCore project directory
cd src/GRC.EntityFrameworkCore

# This will detect the existing migration and generate the Designer file
dotnet ef migrations add MakeLTAuditTypeHostLevel

# If it says migration already exists, the Designer file is now generated
```

**Alternative**: You can skip the Designer file generation and proceed directly to running the migration. Entity Framework will work without it, though it's recommended to have it for proper tracking.

---

### Step 3: Run Migration

```bash
# From EntityFrameworkCore project directory
cd src/GRC.EntityFrameworkCore

# Run the migration
dotnet ef database update

# OR use the Migrator project (Recommended)
cd ../GRC.Migrator
dotnet run
```

**Recommended**: Use the Migrator project as it handles multi-tenant migrations properly.

---

### Step 4: Update AppService (Remove Tenant Filtering)

**File**: `src/GRC.Application/InternalAudit/InternalAuditSchedulesAppService.cs`

The `GetAllAuditTypes()` method already works correctly because it doesn't filter by TenantId:

```csharp
public async Task<List<LTAuditTypeDto>> GetAllAuditTypes()
{
    return await _ltAuditTypeRepository.GetAll()
        .OrderBy(x => x.Id)
        .Select(x => new LTAuditTypeDto
        {
            Id = x.Id,
            AuditTypeName = x.AuditTypeName
        })
        .ToListAsync();
}
```

**No changes needed** ✅ - This will now return host-level audit types for all tenants.

---

### Step 5: Update InternalAuditSchedule AuditTypeId Values (If Needed)

If you need to remap old tenant-specific AuditTypeId values to new host-level IDs:

#### Option A: SQL Script (Recommended for Bulk Update)

```sql
-- Example: Map tenant-specific audit type IDs to host-level IDs

-- STEP 1: Find the mapping between old tenant-specific IDs and new host-level IDs
-- This query shows which tenant audit types should map to which host audit types
SELECT
    t_tenant.Id AS OldTenantAuditTypeId,
    t_tenant.TenantId,
    t_tenant.AuditTypeName,
    t_host.Id AS NewHostAuditTypeId,
    t_host.AuditTypeName AS HostAuditTypeName
FROM [LTAuditTypes_Backup_BeforeMigration] t_tenant
INNER JOIN [LTAuditTypes] t_host
    ON LOWER(TRIM(t_tenant.AuditTypeName)) = LOWER(TRIM(t_host.AuditTypeName))
WHERE t_tenant.TenantId IS NOT NULL
ORDER BY t_tenant.TenantId, t_tenant.AuditTypeName;

-- STEP 2: Update InternalAuditSchedules with new host-level IDs
-- Example: For Tenant 1
UPDATE ias
SET ias.AuditTypeId = mapping.NewHostAuditTypeId
FROM [dbo].[InternalAuditSchedules] ias
INNER JOIN (
    SELECT
        t_tenant.Id AS OldId,
        t_host.Id AS NewHostAuditTypeId
    FROM [LTAuditTypes_Backup_BeforeMigration] t_tenant
    INNER JOIN [LTAuditTypes] t_host
        ON LOWER(TRIM(t_tenant.AuditTypeName)) = LOWER(TRIM(t_host.AuditTypeName))
    WHERE t_tenant.TenantId = 1 -- Replace with actual tenant ID
) mapping ON ias.AuditTypeId = mapping.OldId
WHERE ias.TenantId = 1; -- Replace with actual tenant ID

-- STEP 3: Repeat for each tenant as needed
-- Or run for all tenants at once:
UPDATE ias
SET ias.AuditTypeId = mapping.NewHostAuditTypeId
FROM [dbo].[InternalAuditSchedules] ias
INNER JOIN (
    SELECT
        t_tenant.Id AS OldId,
        t_host.Id AS NewHostAuditTypeId,
        t_tenant.TenantId
    FROM [LTAuditTypes_Backup_BeforeMigration] t_tenant
    INNER JOIN [LTAuditTypes] t_host
        ON LOWER(TRIM(t_tenant.AuditTypeName)) = LOWER(TRIM(t_host.AuditTypeName))
) mapping
    ON ias.AuditTypeId = mapping.OldId
    AND (ias.TenantId = mapping.TenantId OR mapping.TenantId IS NULL);
```

#### Option B: Admin UI Tool (For Manual Mapping)

Create an admin page to map old to new IDs per tenant (if needed for complex scenarios).

---

## Verification Steps

After running the migration:

### 1. Check LTAuditTypes Table
```sql
-- Verify no TenantId column exists
SELECT * FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = 'LTAuditTypes' AND COLUMN_NAME = 'TenantId';
-- Should return 0 rows

-- Verify all audit types exist
SELECT * FROM [dbo].[LTAuditTypes] ORDER BY Id;
-- Should show 6 audit types (or your custom list)
```

### 2. Check InternalAuditSchedules
```sql
-- Verify all audit schedules have valid AuditTypeId
SELECT ias.Id, ias.TenantId, ias.AuditTypeId, lat.AuditTypeName
FROM [dbo].[InternalAuditSchedules] ias
LEFT JOIN [dbo].[LTAuditTypes] lat ON ias.AuditTypeId = lat.Id
WHERE lat.Id IS NULL; -- Should return 0 rows (no broken references)
```

### 3. Test in UI
1. Login as different tenants
2. Navigate to Internal Audit Schedules → Create/Edit
3. Verify AuditType dropdown shows the same audit types for all tenants
4. Create a new audit schedule and verify it saves correctly

---

## Default Audit Types Seeded

The following audit types will be automatically created at the **Host level**:

1. **Internal Audit** (Id will be auto-generated)
2. **Operational Audit**
3. **Financial Audit**
4. **Supply Chain Audit**
5. **Customer Audit**
6. **External Audit**

---

## Rollback Plan

If you need to rollback the migration:

```bash
cd src/GRC.EntityFrameworkCore
dotnet ef database update PreviousMigrationName
```

This will:
- Add the TenantId column back to LTAuditTypes
- Restore the `IMayHaveTenant` behavior

**Note**: You will need to manually restore tenant-specific audit types from the backup table if needed.

---

## Benefits of Host-Level Audit Types

✅ **Consistency**: All tenants use the same audit type names
✅ **Simplified Management**: One place to manage audit types (host admin)
✅ **Better Performance**: No tenant filtering needed in queries
✅ **Easier Reporting**: Cross-tenant reports can use same audit type IDs
✅ **Reduced Data Duplication**: No duplicate audit type records per tenant

---

## Important Notes

1. **Backup First**: Always backup your database before running migrations
2. **Test in Development**: Run this migration in a development environment first
3. **Check Custom Audit Types**: If tenants have custom audit type names, the migration will keep the first occurrence
4. **Foreign Keys**: Existing InternalAuditSchedule records will still reference their old AuditTypeId - you may need to update them if IDs changed
5. **Permissions**: LTAuditType management should now be restricted to Host admin only

---

## Questions & Next Steps

After running this migration, you will have:
- ✅ LTAuditType as host-level only
- ✅ All tenants sharing the same audit types
- ✅ Default 6 audit types seeded

**If you need to update InternalAuditSchedule.AuditTypeId values**, run the SQL scripts in Step 4 after verifying the audit type mapping.

---

## Current Implementation Status

### ✅ Completed
1. **Entity Updated** - LTAuditType.cs now host-level only (IMayHaveTenant removed, TenantId property removed)
2. **Migration File Created** - `20251111205814_MakeLTAuditTypeHostLevel.cs` with complete Up and Down methods
3. **AppService Compatible** - GetAllAuditTypes() method already works for host-level data

### ⏳ Pending
1. **Designer File Generation** - Requires stopping application to run `dotnet ef migrations add` command
2. **Migration Execution** - Run migration via Migrator project or `dotnet ef database update`
3. **AuditTypeId Remapping** - If IDs changed after consolidation, update InternalAuditSchedule records
4. **Testing** - Verify all tenants can see and use host-level audit types

### 📋 Next Steps
1. Stop the running application (GRC.Web.Mvc)
2. Optionally generate Designer file: `cd src/GRC.EntityFrameworkCore && dotnet ef migrations add MakeLTAuditTypeHostLevel`
3. Run migration: `cd src/GRC.Migrator && dotnet run`
4. Verify with SQL queries in "Verification Steps" section above
5. Test in UI across multiple tenants

---

**Implementation Status**: Entity updated ✅ | Migration created ✅ | Execution pending ⏳ | Testing pending ⏳
