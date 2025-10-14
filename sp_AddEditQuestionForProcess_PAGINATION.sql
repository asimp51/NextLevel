USE [ThinkProxDbNew]
GO

-- =============================================
-- STORED PROCEDURE 1: Paginated Question Retrieval
-- =============================================
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author: Claude Code
-- Create date: 2025-10-13
-- Description: Paginated question retrieval for Process-based audits
-- Features: Direct page access, answered status, progress tracking
-- Performance: Uses CTEs, NOLOCK hints, indexed lookups
-- =============================================
CREATE OR ALTER PROCEDURE [dbo].[sp_AddEditQuestionForProcess_PAGINATION]
    @PageNumber INT = 1,
    @ChecklistSubClauseId INT,
    @OrganizationProcessId INT,
    @InternalAuditPlanChecklistId INT,
    @PlanId INT
AS
BEGIN
    SET NOCOUNT ON;

    -- Get paginated question with metadata
    WITH QuestionList AS (
        SELECT
            clq.Id AS QuestionId,
            clq.Question,
            clq.ChecklistSubClauseId,
            ROW_NUMBER() OVER (ORDER BY clq.Id) AS RowNum,
            COUNT(*) OVER () AS TotalQuestions
        FROM
            ChecklistQuestionOrganizationProcesses clqop WITH (NOLOCK)
            INNER JOIN ChecklistQuestions clq WITH (NOLOCK)
                ON clqop.ChecklistQuestionId = clq.Id
        WHERE
            clq.ChecklistSubClauseId = @ChecklistSubClauseId
            AND clqop.OrganizationProcessId = @OrganizationProcessId
    ),
    QuestionData AS (
        SELECT
            QuestionId,
            Question,
            ChecklistSubClauseId,
            RowNum AS QuestionNumber,
            TotalQuestions,
            -- Total pages calculation
            CEILING(CAST(TotalQuestions AS FLOAT) / 1.0) AS TotalPages,
            -- Navigation flags
            CASE WHEN RowNum > 1 THEN CAST(1 AS BIT) ELSE CAST(0 AS BIT) END AS HasPrevious,
            CASE WHEN RowNum < TotalQuestions THEN CAST(1 AS BIT) ELSE CAST(0 AS BIT) END AS HasNext,
            -- Current page (question number = page number in this case)
            RowNum AS CurrentPage,
            -- Navigation progress percentage (current position)
            CAST((RowNum * 100.0 / NULLIF(TotalQuestions, 0)) AS DECIMAL(5,2)) AS ProgressPercent
        FROM
            QuestionList
        WHERE
            RowNum = @PageNumber
    ),
    AnsweredCount AS (
        SELECT
            COUNT(DISTINCT aq.QuestionId) AS TotalAnswered
        FROM
            AuditQuestions aq WITH (NOLOCK)
            INNER JOIN InternalAuditPlanChecklists pck WITH (NOLOCK)
                ON aq.InternalAuditPlanChecklistId = pck.Id
        WHERE
            aq.ChecklistSubClauseId = @ChecklistSubClauseId
            AND aq.OrganizationProcessId = @OrganizationProcessId
            AND aq.InternalAuditPlanChecklistId = @InternalAuditPlanChecklistId
            AND pck.InternalAuditPlanId = @PlanId
    )
    SELECT
        qd.QuestionId AS Id,
        qd.Question,
        qd.ChecklistSubClauseId,
        @InternalAuditPlanChecklistId AS InternalAuditPlanChecklistId,
        @OrganizationProcessId AS OrganizationProcessId,
        @PlanId AS PlanId,

        -- Pagination metadata
        CAST(qd.CurrentPage AS INT) AS CurrentPage,
        CAST(qd.TotalPages AS INT) AS TotalPages,
        CAST(qd.QuestionNumber AS INT) AS QuestionNumber,
        CAST(qd.TotalQuestions AS INT) AS TotalQuestions,
        qd.HasPrevious,
        qd.HasNext,

        -- Progress indicators
        qd.ProgressPercent,
        ISNULL(ac.TotalAnswered, 0) AS TotalAnswered,
        -- Completion progress percentage (answered/total)
        CASE
            WHEN qd.TotalQuestions > 0 THEN
                CAST((ISNULL(ac.TotalAnswered, 0) * 100.0 / qd.TotalQuestions) AS DECIMAL(5,2))
            ELSE 0.00
        END AS CompletionPercent,

        -- Check if current question is answered
        CASE
            WHEN EXISTS (
                SELECT 1
                FROM AuditQuestions aq WITH (NOLOCK)
                INNER JOIN InternalAuditPlanChecklists pck WITH (NOLOCK)
                    ON aq.InternalAuditPlanChecklistId = pck.Id
                WHERE aq.QuestionId = qd.QuestionId
                    AND aq.ChecklistSubClauseId = @ChecklistSubClauseId
                    AND aq.OrganizationProcessId = @OrganizationProcessId
                    AND aq.InternalAuditPlanChecklistId = @InternalAuditPlanChecklistId
                    AND pck.InternalAuditPlanId = @PlanId
            ) THEN CAST(1 AS BIT)
            ELSE CAST(0 AS BIT)
        END AS IsAnswered,

        -- Audit question data (if exists)
        ISNULL(aq.Id, 0) AS AuditQuestionId,
        ISNULL(aq.Description, '') AS Description,
        ISNULL(aq.FindingId, 0) AS FindingId,
        ISNULL(aq.ReportFinding, 0) AS ReportFinding,
        ISNULL(aq.FilePath, '') AS FilePath,
        aq.CreatorUserId,
        aq.LastModifierUserId

    FROM
        QuestionData qd
        CROSS JOIN AnsweredCount ac
        OUTER APPLY (
            SELECT TOP 1
                aq.Id,
                aq.Description,
                aq.FindingId,
                aq.ReportFinding,
                aq.FilePath,
                aq.CreatorUserId,
                aq.LastModifierUserId
            FROM
                AuditQuestions aq WITH (NOLOCK)
                INNER JOIN InternalAuditPlanChecklists pck WITH (NOLOCK)
                    ON aq.InternalAuditPlanChecklistId = pck.Id
            WHERE
                aq.QuestionId = qd.QuestionId
                AND aq.ChecklistSubClauseId = @ChecklistSubClauseId
                AND aq.OrganizationProcessId = @OrganizationProcessId
                AND aq.InternalAuditPlanChecklistId = @InternalAuditPlanChecklistId
                AND pck.InternalAuditPlanId = @PlanId
        ) aq;
END
GO

-- =============================================
-- STORED PROCEDURE 2: Get Answered Questions
-- =============================================
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author: Claude Code
-- Create date: 2025-10-13
-- Description: Get list of answered question page numbers for Process-based audits
-- Returns three lists of page numbers:
--   - CompliantPages: Questions answered with FindingId = 1 (Compliant) - shown in GREEN
--   - NonCompliantPages: Questions answered with FindingId = 2 (Non-Compliant) - shown in RED
--   - OtherFindingPages: Questions answered with FindingId = other values - shown in YELLOW
-- Performance: Uses CTE with NOLOCK, returns three result sets
-- =============================================
CREATE OR ALTER PROCEDURE [dbo].[sp_GetAnsweredQuestionsForProcess]
    @ChecklistSubClauseId INT,
    @OrganizationProcessId INT,
    @InternalAuditPlanChecklistId INT,
    @PlanId INT
AS
BEGIN
    SET NOCOUNT ON;

    -- Return three result sets: Compliant pages, Non-Compliant pages, and Other Finding pages

    -- Result Set 1: Compliant pages (FindingId = 1)
    WITH QuestionList AS (
        SELECT
            clq.Id AS QuestionId,
            ROW_NUMBER() OVER (ORDER BY clq.Id) AS PageNumber
        FROM
            ChecklistQuestionOrganizationProcesses clqop WITH (NOLOCK)
            INNER JOIN ChecklistQuestions clq WITH (NOLOCK)
                ON clqop.ChecklistQuestionId = clq.Id
        WHERE
            clq.ChecklistSubClauseId = @ChecklistSubClauseId
            AND clqop.OrganizationProcessId = @OrganizationProcessId
    )
    SELECT DISTINCT
        ql.PageNumber
    FROM
        QuestionList ql
        INNER JOIN AuditQuestions aq WITH (NOLOCK)
            ON ql.QuestionId = aq.QuestionId
        INNER JOIN InternalAuditPlanChecklists pck WITH (NOLOCK)
            ON aq.InternalAuditPlanChecklistId = pck.Id
    WHERE
        aq.ChecklistSubClauseId = @ChecklistSubClauseId
        AND aq.OrganizationProcessId = @OrganizationProcessId
        AND aq.InternalAuditPlanChecklistId = @InternalAuditPlanChecklistId
        AND pck.InternalAuditPlanId = @PlanId
        AND aq.FindingId = 1  -- Compliant
    ORDER BY
        ql.PageNumber;

    -- Result Set 2: Non-Compliant pages (FindingId = 2)
    WITH QuestionList AS (
        SELECT
            clq.Id AS QuestionId,
            ROW_NUMBER() OVER (ORDER BY clq.Id) AS PageNumber
        FROM
            ChecklistQuestionOrganizationProcesses clqop WITH (NOLOCK)
            INNER JOIN ChecklistQuestions clq WITH (NOLOCK)
                ON clqop.ChecklistQuestionId = clq.Id
        WHERE
            clq.ChecklistSubClauseId = @ChecklistSubClauseId
            AND clqop.OrganizationProcessId = @OrganizationProcessId
    )
    SELECT DISTINCT
        ql.PageNumber
    FROM
        QuestionList ql
        INNER JOIN AuditQuestions aq WITH (NOLOCK)
            ON ql.QuestionId = aq.QuestionId
        INNER JOIN InternalAuditPlanChecklists pck WITH (NOLOCK)
            ON aq.InternalAuditPlanChecklistId = pck.Id
    WHERE
        aq.ChecklistSubClauseId = @ChecklistSubClauseId
        AND aq.OrganizationProcessId = @OrganizationProcessId
        AND aq.InternalAuditPlanChecklistId = @InternalAuditPlanChecklistId
        AND pck.InternalAuditPlanId = @PlanId
        AND aq.FindingId = 2  -- Non-Compliant
    ORDER BY
        ql.PageNumber;

    -- Result Set 3: Not Applicable pages (FindingId = 4)
    WITH QuestionList AS (
        SELECT
            clq.Id AS QuestionId,
            ROW_NUMBER() OVER (ORDER BY clq.Id) AS PageNumber
        FROM
            ChecklistQuestionOrganizationProcesses clqop WITH (NOLOCK)
            INNER JOIN ChecklistQuestions clq WITH (NOLOCK)
                ON clqop.ChecklistQuestionId = clq.Id
        WHERE
            clq.ChecklistSubClauseId = @ChecklistSubClauseId
            AND clqop.OrganizationProcessId = @OrganizationProcessId
    )
    SELECT DISTINCT
        ql.PageNumber
    FROM
        QuestionList ql
        INNER JOIN AuditQuestions aq WITH (NOLOCK)
            ON ql.QuestionId = aq.QuestionId
        INNER JOIN InternalAuditPlanChecklists pck WITH (NOLOCK)
            ON aq.InternalAuditPlanChecklistId = pck.Id
    WHERE
        aq.ChecklistSubClauseId = @ChecklistSubClauseId
        AND aq.OrganizationProcessId = @OrganizationProcessId
        AND aq.InternalAuditPlanChecklistId = @InternalAuditPlanChecklistId
        AND pck.InternalAuditPlanId = @PlanId
        AND aq.FindingId = 4  -- Not Applicable
    ORDER BY
        ql.PageNumber;

    -- Result Set 4: Not Audited pages (FindingId = 3)
    WITH QuestionList AS (
        SELECT
            clq.Id AS QuestionId,
            ROW_NUMBER() OVER (ORDER BY clq.Id) AS PageNumber
        FROM
            ChecklistQuestionOrganizationProcesses clqop WITH (NOLOCK)
            INNER JOIN ChecklistQuestions clq WITH (NOLOCK)
                ON clqop.ChecklistQuestionId = clq.Id
        WHERE
            clq.ChecklistSubClauseId = @ChecklistSubClauseId
            AND clqop.OrganizationProcessId = @OrganizationProcessId
    )
    SELECT DISTINCT
        ql.PageNumber
    FROM
        QuestionList ql
        INNER JOIN AuditQuestions aq WITH (NOLOCK)
            ON ql.QuestionId = aq.QuestionId
        INNER JOIN InternalAuditPlanChecklists pck WITH (NOLOCK)
            ON aq.InternalAuditPlanChecklistId = pck.Id
    WHERE
        aq.ChecklistSubClauseId = @ChecklistSubClauseId
        AND aq.OrganizationProcessId = @OrganizationProcessId
        AND aq.InternalAuditPlanChecklistId = @InternalAuditPlanChecklistId
        AND pck.InternalAuditPlanId = @PlanId
        AND aq.FindingId = 3  -- Not Audited
    ORDER BY
        ql.PageNumber;
END
GO

-- =============================================
-- PERFORMANCE OPTIMIZATION RECOMMENDATIONS
-- =============================================
/*
-- Recommended Indexes:

-- Index 1: Optimize ChecklistQuestionOrganizationProcesses lookups
CREATE NONCLUSTERED INDEX [IX_ChecklistQuestionOrganizationProcesses_ProcessId_QuestionId]
ON [dbo].[ChecklistQuestionOrganizationProcesses]
(
    [OrganizationProcessId] ASC,
    [ChecklistQuestionId] ASC
)
INCLUDE ([Id])
WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON);

-- Index 2: Optimize AuditQuestions answered status checks
CREATE NONCLUSTERED INDEX [IX_AuditQuestions_ProcessId_SubClauseId_PlanChecklistId]
ON [dbo].[AuditQuestions]
(
    [OrganizationProcessId] ASC,
    [ChecklistSubClauseId] ASC,
    [InternalAuditPlanChecklistId] ASC
)
INCLUDE ([QuestionId], [FindingId], [Description], [ReportFinding], [FilePath], [CreatorUserId], [LastModifierUserId])
WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON);

-- Index 3: Optimize ChecklistQuestions lookups
CREATE NONCLUSTERED INDEX [IX_ChecklistQuestions_SubClauseId]
ON [dbo].[ChecklistQuestions]
(
    [ChecklistSubClauseId] ASC
)
INCLUDE ([Id], [Question])
WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON);
*/

-- =============================================
-- TEST QUERIES
-- =============================================
/*
-- Test 1: Get first page
EXEC [dbo].[sp_AddEditQuestionForProcess_PAGINATION]
    @PageNumber = 1,
    @ChecklistSubClauseId = 100,
    @OrganizationProcessId = 50,
    @InternalAuditPlanChecklistId = 200,
    @PlanId = 10;

-- Test 2: Get compliant and non-compliant questions
EXEC [dbo].[sp_GetAnsweredQuestionsForProcess]
    @ChecklistSubClauseId = 100,
    @OrganizationProcessId = 50,
    @InternalAuditPlanChecklistId = 200,
    @PlanId = 10;

-- Expected output: Two result sets
-- Result Set 1 (Compliant - Green): PageNumber: 1, 3, 5
-- Result Set 2 (Non-Compliant - Red): PageNumber: 2, 4, 7
*/
