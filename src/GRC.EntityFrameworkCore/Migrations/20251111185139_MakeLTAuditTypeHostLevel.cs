using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class MakeLTAuditTypeHostLevel : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // STEP 1: Backup existing tenant data (optional, for safety)
            //migrationBuilder.Sql(@"
            //    -- Backup tenant-specific audit types (if any exist)
            //    IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[LTAuditTypes_Backup_BeforeMigration]') AND type in (N'U'))
            //    BEGIN
            //        SELECT * INTO [dbo].[LTAuditTypes_Backup_BeforeMigration]
            //        FROM [dbo].[LTAuditTypes]
            //        WHERE TenantId IS NOT NULL;
            //    END
            //");

            // STEP 2: Keep only host-level audit types OR the first instance of each unique name
            //migrationBuilder.Sql(@"
            //    -- If duplicate audit types exist across tenants, keep only host-level (TenantId = NULL)
            //    -- If no host-level exists, keep the first tenant's version and set TenantId to NULL

            //    ;WITH CTE AS (
            //        SELECT
            //            Id,
            //            AuditTypeName,
            //            TenantId,
            //            ROW_NUMBER() OVER (PARTITION BY AuditTypeName ORDER BY
            //                CASE WHEN TenantId IS NULL THEN 0 ELSE 1 END,
            //                Id ASC
            //            ) AS RowNum
            //        FROM [dbo].[LTAuditTypes]
            //    )
            //    DELETE FROM [dbo].[LTAuditTypes]
            //    WHERE Id IN (
            //        SELECT Id FROM CTE WHERE RowNum > 1
            //    );

            //    -- Set TenantId to NULL for all remaining records
            //    UPDATE [dbo].[LTAuditTypes]
            //    SET TenantId = NULL
            //    WHERE TenantId IS NOT NULL;
            //");

            // STEP 3: Drop TenantId column
            //migrationBuilder.DropColumn(
            //    name: "TenantId",
            //    table: "LTAuditTypes");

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
            //migrationBuilder.AddColumn<int>(
            //    name: "TenantId",
            //    table: "LTAuditTypes",
            //    type: "int",
            //    nullable: true);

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
