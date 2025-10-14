USE [ThinkProxDbNew]
GO

/****** Object:  StoredProcedure [dbo].[sp_GetAnsweredQuestions]    Script Date: 10/10/2025 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
=============================================================================
GET ANSWERED QUESTIONS - For Pagination Highlighting
=============================================================================
Returns three lists of page numbers:
- CompliantPages: Questions answered with FindingId = 1 (Compliant) - shown in GREEN
- NonCompliantPages: Questions answered with FindingId = 2 (Non-Compliant) - shown in RED
- OtherFindingPages: Questions answered with FindingId = other values - shown in YELLOW
Used to color-code pagination buttons in the UI
*/

CREATE OR ALTER PROCEDURE [dbo].[sp_GetAnsweredQuestions]
    @ChecklistSubClauseId INT,
    @PlanId INT,
    @InternalAuditPlanChecklistId INT
AS
BEGIN
    SET NOCOUNT ON;

    -- Return three result sets: Compliant pages, Non-Compliant pages, and Other Finding pages

    -- Result Set 1: Compliant pages (FindingId = 1)
    WITH QuestionsWithNumbers AS (
        SELECT
            c.Id AS QuestionId,
            ROW_NUMBER() OVER (ORDER BY c.Id) AS PageNumber
        FROM
            ChecklistQuestions c WITH (NOLOCK)
        WHERE
            c.ChecklistSubClauseId = @ChecklistSubClauseId
            AND c.IsClauseQuestion = 1
    )
    SELECT DISTINCT
        qn.PageNumber
    FROM
        QuestionsWithNumbers qn
        INNER JOIN AuditQuestions aq WITH (NOLOCK)
            ON qn.QuestionId = aq.QuestionId
        INNER JOIN InternalAuditPlanChecklists pck WITH (NOLOCK)
            ON aq.InternalAuditPlanChecklistId = pck.Id
    WHERE
        aq.ChecklistSubClauseId = @ChecklistSubClauseId
        AND aq.InternalAuditPlanChecklistId = @InternalAuditPlanChecklistId
        AND pck.InternalAuditPlanId = @PlanId
        AND aq.Description IS NOT NULL
        AND LEN(LTRIM(RTRIM(aq.Description))) > 0
        AND aq.FindingId = 1  -- Compliant
    ORDER BY
        qn.PageNumber;

    -- Result Set 2: Non-Compliant pages (FindingId = 2)
    WITH QuestionsWithNumbers AS (
        SELECT
            c.Id AS QuestionId,
            ROW_NUMBER() OVER (ORDER BY c.Id) AS PageNumber
        FROM
            ChecklistQuestions c WITH (NOLOCK)
        WHERE
            c.ChecklistSubClauseId = @ChecklistSubClauseId
            AND c.IsClauseQuestion = 1
    )
    SELECT DISTINCT
        qn.PageNumber
    FROM
        QuestionsWithNumbers qn
        INNER JOIN AuditQuestions aq WITH (NOLOCK)
            ON qn.QuestionId = aq.QuestionId
        INNER JOIN InternalAuditPlanChecklists pck WITH (NOLOCK)
            ON aq.InternalAuditPlanChecklistId = pck.Id
    WHERE
        aq.ChecklistSubClauseId = @ChecklistSubClauseId
        AND aq.InternalAuditPlanChecklistId = @InternalAuditPlanChecklistId
        AND pck.InternalAuditPlanId = @PlanId
        AND aq.Description IS NOT NULL
        AND LEN(LTRIM(RTRIM(aq.Description))) > 0
        AND aq.FindingId = 2  -- Non-Compliant
    ORDER BY
        qn.PageNumber;

    -- Result Set 3: Not Applicable pages (FindingId = 4)
    WITH QuestionsWithNumbers AS (
        SELECT
            c.Id AS QuestionId,
            ROW_NUMBER() OVER (ORDER BY c.Id) AS PageNumber
        FROM
            ChecklistQuestions c WITH (NOLOCK)
        WHERE
            c.ChecklistSubClauseId = @ChecklistSubClauseId
            AND c.IsClauseQuestion = 1
    )
    SELECT DISTINCT
        qn.PageNumber
    FROM
        QuestionsWithNumbers qn
        INNER JOIN AuditQuestions aq WITH (NOLOCK)
            ON qn.QuestionId = aq.QuestionId
        INNER JOIN InternalAuditPlanChecklists pck WITH (NOLOCK)
            ON aq.InternalAuditPlanChecklistId = pck.Id
    WHERE
        aq.ChecklistSubClauseId = @ChecklistSubClauseId
        AND aq.InternalAuditPlanChecklistId = @InternalAuditPlanChecklistId
        AND pck.InternalAuditPlanId = @PlanId
        AND aq.Description IS NOT NULL
        AND LEN(LTRIM(RTRIM(aq.Description))) > 0
        AND aq.FindingId = 4  -- Not Applicable
    ORDER BY
        qn.PageNumber;

    -- Result Set 4: Not Audited pages (FindingId = 3)
    WITH QuestionsWithNumbers AS (
        SELECT
            c.Id AS QuestionId,
            ROW_NUMBER() OVER (ORDER BY c.Id) AS PageNumber
        FROM
            ChecklistQuestions c WITH (NOLOCK)
        WHERE
            c.ChecklistSubClauseId = @ChecklistSubClauseId
            AND c.IsClauseQuestion = 1
    )
    SELECT DISTINCT
        qn.PageNumber
    FROM
        QuestionsWithNumbers qn
        INNER JOIN AuditQuestions aq WITH (NOLOCK)
            ON qn.QuestionId = aq.QuestionId
        INNER JOIN InternalAuditPlanChecklists pck WITH (NOLOCK)
            ON aq.InternalAuditPlanChecklistId = pck.Id
    WHERE
        aq.ChecklistSubClauseId = @ChecklistSubClauseId
        AND aq.InternalAuditPlanChecklistId = @InternalAuditPlanChecklistId
        AND pck.InternalAuditPlanId = @PlanId
        AND aq.Description IS NOT NULL
        AND LEN(LTRIM(RTRIM(aq.Description))) > 0
        AND aq.FindingId = 3  -- Not Audited
    ORDER BY
        qn.PageNumber;
END
GO

/*
=============================================================================
USAGE EXAMPLE
=============================================================================

-- Get compliant and non-compliant questions for a specific audit
EXEC sp_GetAnsweredQuestions
    @ChecklistSubClauseId = 1,
    @PlanId = 1,
    @InternalAuditPlanChecklistId = 1;

-- Expected output: Two result sets

-- Result Set 1 (Compliant - Green buttons):
PageNumber
----------
1
3
5

-- Result Set 2 (Non-Compliant - Red buttons):
PageNumber
----------
2
4
7

This means questions 1, 3, 5 are compliant (green)
and questions 2, 4, 7 are non-compliant (red)
*/
