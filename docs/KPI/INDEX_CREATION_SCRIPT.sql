USE [ThinkProxDbNew]
GO

/***********************************************************************
 * INDEX CREATION SCRIPT FOR AUDIT PERFORMANCE OPTIMIZATION
 *
 * Purpose: Create optimized indexes for sp_AddEditQuestionForClause
 * Expected Performance Gain: 50-70% faster query execution
 *
 * INSTRUCTIONS:
 * 1. Run index check script first (see below)
 * 2. Review existing indexes to avoid duplicates
 * 3. Create indexes during low-usage period
 * 4. Monitor fragmentation after creation
 ***********************************************************************/

-- =============================================================================
-- STEP 1: CHECK EXISTING INDEXES
-- Run this first to see what indexes already exist
-- =============================================================================
PRINT '=== Checking Existing Indexes ==='
GO

SELECT
    t.name AS TableName,
    i.name AS IndexName,
    i.type_desc AS IndexType,
    i.is_unique AS IsUnique,
    STUFF((
        SELECT ', ' + c.name + CASE WHEN ic.is_included_column = 1 THEN ' (INCL)' ELSE '' END
        FROM sys.index_columns ic
        INNER JOIN sys.columns c ON ic.object_id = c.object_id AND ic.column_id = c.column_id
        WHERE ic.object_id = i.object_id AND ic.index_id = i.index_id
        ORDER BY ic.key_ordinal, ic.is_included_column
        FOR XML PATH('')
    ), 1, 2, '') AS Columns,
    ps.used_page_count * 8 / 1024.0 AS SizeMB,
    ius.user_seeks + ius.user_scans + ius.user_lookups AS TotalReads,
    ius.user_updates AS TotalWrites,
    ips.avg_fragmentation_in_percent AS FragmentationPercent
FROM
    sys.indexes i
    INNER JOIN sys.tables t ON i.object_id = t.object_id
    LEFT JOIN sys.dm_db_partition_stats ps ON i.object_id = ps.object_id AND i.index_id = ps.index_id
    LEFT JOIN sys.dm_db_index_usage_stats ius ON i.object_id = ius.object_id AND i.index_id = ius.index_id AND ius.database_id = DB_ID()
    LEFT JOIN sys.dm_db_index_physical_stats(DB_ID(), NULL, NULL, NULL, 'LIMITED') ips ON i.object_id = ips.object_id AND i.index_id = ips.index_id
WHERE
    t.name IN ('ChecklistQuestions', 'AuditQuestions', 'InternalAuditPlanChecklists')
    AND i.type > 0  -- Exclude heap
ORDER BY
    t.name, i.name;
GO

-- =============================================================================
-- STEP 2: CREATE INDEXES
-- Only create indexes that don't already exist
-- =============================================================================

PRINT ''
PRINT '=== Creating Optimized Indexes ==='
GO

-- -----------------------------------------------------------------------------
-- INDEX 1: ChecklistQuestions - SubClause and IsClause lookup
-- Used in: WHERE c.ChecklistSubClauseId = @ChecklistSubClauseId
-- Expected Impact: 20-30% faster ChecklistQuestions queries
-- -----------------------------------------------------------------------------
IF NOT EXISTS (
    SELECT 1
    FROM sys.indexes
    WHERE name = 'IX_ChecklistQuestions_SubClause_IsClause'
    AND object_id = OBJECT_ID('ChecklistQuestions')
)
BEGIN
    PRINT 'Creating IX_ChecklistQuestions_SubClause_IsClause...'

    CREATE NONCLUSTERED INDEX IX_ChecklistQuestions_SubClause_IsClause
    ON ChecklistQuestions (ChecklistSubClauseId, IsClauseQuestion)
    INCLUDE (Id, Question)
    WITH (
        PAD_INDEX = OFF,
        STATISTICS_NORECOMPUTE = OFF,
        SORT_IN_TEMPDB = ON,
        DROP_EXISTING = OFF,
        ONLINE = OFF,  -- Set to ON if Enterprise Edition
        ALLOW_ROW_LOCKS = ON,
        ALLOW_PAGE_LOCKS = ON,
        FILLFACTOR = 90  -- Leave 10% free space for updates
    );

    PRINT '✓ IX_ChecklistQuestions_SubClause_IsClause created successfully'
END
ELSE
BEGIN
    PRINT '✓ IX_ChecklistQuestions_SubClause_IsClause already exists'
END
GO

-- -----------------------------------------------------------------------------
-- INDEX 2: AuditQuestions - Multi-column lookup for JOINs
-- Used in: LEFT JOIN AuditQuestions ON QuestionId, ChecklistSubClauseId, etc.
-- Expected Impact: 40-50% faster AuditQuestions lookups
-- -----------------------------------------------------------------------------
IF NOT EXISTS (
    SELECT 1
    FROM sys.indexes
    WHERE name = 'IX_AuditQuestions_Lookup'
    AND object_id = OBJECT_ID('AuditQuestions')
)
BEGIN
    PRINT 'Creating IX_AuditQuestions_Lookup...'

    CREATE NONCLUSTERED INDEX IX_AuditQuestions_Lookup
    ON AuditQuestions (QuestionId, ChecklistSubClauseId, InternalAuditPlanChecklistId)
    INCLUDE (Id, Description, FindingId, ReportFinding, FilePath, CreatorUserId, LastModifierUserId)
    WITH (
        PAD_INDEX = OFF,
        STATISTICS_NORECOMPUTE = OFF,
        SORT_IN_TEMPDB = ON,
        DROP_EXISTING = OFF,
        ONLINE = OFF,  -- Set to ON if Enterprise Edition
        ALLOW_ROW_LOCKS = ON,
        ALLOW_PAGE_LOCKS = ON,
        FILLFACTOR = 90
    );

    PRINT '✓ IX_AuditQuestions_Lookup created successfully'
END
ELSE
BEGIN
    PRINT '✓ IX_AuditQuestions_Lookup already exists'
END
GO

-- -----------------------------------------------------------------------------
-- INDEX 3: InternalAuditPlanChecklists - Plan ID lookup
-- Used in: LEFT JOIN InternalAuditPlanChecklists ON Id, InternalAuditPlanId
-- Expected Impact: 15-20% faster plan lookups
-- -----------------------------------------------------------------------------
IF NOT EXISTS (
    SELECT 1
    FROM sys.indexes
    WHERE name = 'IX_InternalAuditPlanChecklists_Plan'
    AND object_id = OBJECT_ID('InternalAuditPlanChecklists')
)
BEGIN
    PRINT 'Creating IX_InternalAuditPlanChecklists_Plan...'

    CREATE NONCLUSTERED INDEX IX_InternalAuditPlanChecklists_Plan
    ON InternalAuditPlanChecklists (Id, InternalAuditPlanId)
    WITH (
        PAD_INDEX = OFF,
        STATISTICS_NORECOMPUTE = OFF,
        SORT_IN_TEMPDB = ON,
        DROP_EXISTING = OFF,
        ONLINE = OFF,  -- Set to ON if Enterprise Edition
        ALLOW_ROW_LOCKS = ON,
        ALLOW_PAGE_LOCKS = ON,
        FILLFACTOR = 95  -- Lookup table, less updates expected
    );

    PRINT '✓ IX_InternalAuditPlanChecklists_Plan created successfully'
END
ELSE
BEGIN
    PRINT '✓ IX_InternalAuditPlanChecklists_Plan already exists'
END
GO

-- =============================================================================
-- STEP 3: UPDATE STATISTICS
-- Ensure SQL Server has fresh statistics for the new indexes
-- =============================================================================
PRINT ''
PRINT '=== Updating Statistics ==='
GO

UPDATE STATISTICS ChecklistQuestions WITH FULLSCAN;
PRINT '✓ ChecklistQuestions statistics updated'
GO

UPDATE STATISTICS AuditQuestions WITH FULLSCAN;
PRINT '✓ AuditQuestions statistics updated'
GO

UPDATE STATISTICS InternalAuditPlanChecklists WITH FULLSCAN;
PRINT '✓ InternalAuditPlanChecklists statistics updated'
GO

-- =============================================================================
-- STEP 4: VERIFY INDEX CREATION
-- =============================================================================
PRINT ''
PRINT '=== Verifying New Indexes ==='
GO

SELECT
    t.name AS TableName,
    i.name AS IndexName,
    i.type_desc AS IndexType,
    ps.used_page_count * 8 / 1024.0 AS SizeMB,
    ps.[row_count] AS [RowCount],
    STUFF((
        SELECT ', ' + c.name
        FROM sys.index_columns ic
        INNER JOIN sys.columns c ON ic.object_id = c.object_id AND ic.column_id = c.column_id
        WHERE ic.object_id = i.object_id AND ic.index_id = i.index_id
        AND ic.is_included_column = 0
        ORDER BY ic.key_ordinal
        FOR XML PATH(''), TYPE
    ).value('.', 'NVARCHAR(MAX)'), 1, 2, '') AS KeyColumns,
    STUFF((
        SELECT ', ' + c.name
        FROM sys.index_columns ic
        INNER JOIN sys.columns c ON ic.object_id = c.object_id AND ic.column_id = c.column_id
        WHERE ic.object_id = i.object_id AND ic.index_id = i.index_id
        AND ic.is_included_column = 1
        ORDER BY ic.index_column_id
        FOR XML PATH(''), TYPE
    ).value('.', 'NVARCHAR(MAX)'), 1, 2, '') AS IncludedColumns
FROM
    sys.indexes i
    INNER JOIN sys.tables t ON i.object_id = t.object_id
    INNER JOIN sys.dm_db_partition_stats ps ON i.object_id = ps.object_id AND i.index_id = ps.index_id
WHERE
    i.name IN (
        'IX_ChecklistQuestions_SubClause_IsClause',
        'IX_AuditQuestions_Lookup',
        'IX_InternalAuditPlanChecklists_Plan'
    )
ORDER BY
    t.name;
GO

-- =============================================================================
-- STEP 5: TEST QUERY PERFORMANCE (OPTIONAL)
-- Run this to see if the indexes are being used
-- =============================================================================
PRINT ''
PRINT '=== Index Creation Complete ==='
PRINT 'Run the following query to test index usage:'
PRINT ''
PRINT 'SET STATISTICS IO ON;'
PRINT 'SET STATISTICS TIME ON;'
PRINT 'EXEC sp_AddEditQuestionForClause @Id=0, @ChecklistSubClauseId=1, @PlanId=1, @InternalAuditPlanChecklistId=1;'
PRINT 'SET STATISTICS IO OFF;'
PRINT 'SET STATISTICS TIME OFF;'
PRINT ''
PRINT 'Compare logical reads before and after index creation'
GO

/***********************************************************************
 * MAINTENANCE QUERIES
 ***********************************************************************/

-- Check index fragmentation (run periodically)
/*
SELECT
    OBJECT_NAME(ips.object_id) AS TableName,
    i.name AS IndexName,
    ips.avg_fragmentation_in_percent,
    ips.page_count,
    CASE
        WHEN ips.avg_fragmentation_in_percent > 30 THEN 'REBUILD'
        WHEN ips.avg_fragmentation_in_percent > 10 THEN 'REORGANIZE'
        ELSE 'OK'
    END AS Action
FROM
    sys.dm_db_index_physical_stats(DB_ID(), NULL, NULL, NULL, 'LIMITED') ips
    INNER JOIN sys.indexes i ON ips.object_id = i.object_id AND ips.index_id = i.index_id
WHERE
    OBJECT_NAME(ips.object_id) IN ('ChecklistQuestions', 'AuditQuestions', 'InternalAuditPlanChecklists')
    AND i.name IS NOT NULL
ORDER BY
    ips.avg_fragmentation_in_percent DESC;
*/

-- Check index usage (run after some production usage)
/*
SELECT
    OBJECT_NAME(ius.object_id) AS TableName,
    i.name AS IndexName,
    ius.user_seeks,
    ius.user_scans,
    ius.user_lookups,
    ius.user_updates,
    CASE
        WHEN ius.user_seeks + ius.user_scans + ius.user_lookups = 0 THEN 'UNUSED'
        WHEN ius.user_updates > (ius.user_seeks + ius.user_scans + ius.user_lookups) * 10 THEN 'COSTLY'
        ELSE 'OK'
    END AS Status
FROM
    sys.dm_db_index_usage_stats ius
    INNER JOIN sys.indexes i ON ius.object_id = i.object_id AND ius.index_id = i.index_id
WHERE
    ius.database_id = DB_ID()
    AND i.name IN (
        'IX_ChecklistQuestions_SubClause_IsClause',
        'IX_AuditQuestions_Lookup',
        'IX_InternalAuditPlanChecklists_Plan'
    )
ORDER BY
    ius.user_seeks + ius.user_scans + ius.user_lookups DESC;
*/
