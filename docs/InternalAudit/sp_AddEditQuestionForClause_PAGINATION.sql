USE [ThinkProxDbNew]
GO
/****** Object:  StoredProcedure [dbo].[sp_AddEditQuestionForClause]    Script Date: 10/10/2025 - PAGINATION VERSION ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
PAGINATION-BASED QUESTION NAVIGATION
=====================================
- Each page = One question
- Page number = Question number (1, 2, 3...)
- Total pages = Total questions in sub-clause
- Shows IsAnswered status (exists in AuditQuestions table)
- Returns navigation info (HasNext, HasPrevious, etc.)

PERFORMANCE: Optimized with ROW_NUMBER() for direct question access
*/

ALTER PROCEDURE [dbo].[sp_AddEditQuestionForClause]
    @PageNumber INT = 1,                      -- Which question to load (1 = first question, 2 = second, etc.)
    @ChecklistSubClauseId INT,                -- Sub-clause ID
    @PlanId INT,                              -- Plan ID
    @InternalAuditPlanChecklistId INT,        -- Audit plan checklist ID
    @Id INT = 0                               -- Optional: Specific question ID (for backward compatibility)
AS
BEGIN
    SET NOCOUNT ON;

    -- Step 1: Get all questions with row numbers and answer status
    WITH QuestionsList AS (
        SELECT
            ROW_NUMBER() OVER (ORDER BY c.Id) AS QuestionNumber,  -- Sequential numbering
            c.Id,
            c.Question,
            c.ChecklistSubClauseId,
            c.IsClauseQuestion,
            @InternalAuditPlanChecklistId AS InternalAuditPlanChecklistId,

            -- Check if answered (exists in AuditQuestions)
            CASE
                WHEN aq.Id IS NOT NULL THEN 1
                ELSE 0
            END AS IsAnswered,

            -- Audit question data
            aq.Id AS AuditQuestionId,
            aq.Description,
            aq.FindingId,
            aq.ReportFinding,
            aq.FilePath,
            aq.CreatorUserId,
            aq.LastModifierUserId,

            -- Get total count for pagination
            COUNT(*) OVER() AS TotalQuestions
        FROM
            ChecklistQuestions c WITH (NOLOCK)
            LEFT JOIN AuditQuestions aq WITH (NOLOCK)
                ON aq.QuestionId = c.Id
                AND aq.ChecklistSubClauseId = @ChecklistSubClauseId
                AND aq.InternalAuditPlanChecklistId = @InternalAuditPlanChecklistId
            LEFT JOIN InternalAuditPlanChecklists pck WITH (NOLOCK)
                ON aq.InternalAuditPlanChecklistId = pck.Id
                AND pck.InternalAuditPlanId = @PlanId
        WHERE
            c.ChecklistSubClauseId = @ChecklistSubClauseId
            AND c.IsClauseQuestion = 1  -- Only clause questions
            AND (
                @Id = 0  -- If Id not specified, get by page number
                OR c.Id = @Id  -- If Id specified, get that specific question
            )
    )

    -- Step 2: Return the requested question with pagination info
    SELECT
        QuestionNumber AS CurrentPage,
        TotalQuestions AS TotalPages,

        -- Navigation flags
        CASE WHEN QuestionNumber > 1 THEN 1 ELSE 0 END AS HasPrevious,
        CASE WHEN QuestionNumber < TotalQuestions THEN 1 ELSE 0 END AS HasNext,
        QuestionNumber - 1 AS PreviousPage,
        QuestionNumber + 1 AS NextPage,

        -- Question data
        Id,
        Question,
        ChecklistSubClauseId,
        IsClauseQuestion,
        InternalAuditPlanChecklistId,

        -- Answer status
        IsAnswered,

        -- Audit question data
        AuditQuestionId,
        Description,
        FindingId,
        ReportFinding,
        FilePath,
        CreatorUserId,
        LastModifierUserId,

        -- Answered count for sub-clause
        (SELECT COUNT(DISTINCT aq2.QuestionId)
         FROM AuditQuestions aq2 WITH (NOLOCK)
         WHERE aq2.ChecklistSubClauseId = @ChecklistSubClauseId
           AND aq2.InternalAuditPlanChecklistId = @InternalAuditPlanChecklistId) AS TotalAnswered,

        -- Navigation progress percentage (current page position)
        CAST((QuestionNumber * 100.0 / TotalQuestions) AS DECIMAL(5,2)) AS ProgressPercent,

        -- Completion progress percentage (answered questions)
        CASE
            WHEN TotalQuestions > 0 THEN
                CAST(((SELECT COUNT(DISTINCT aq2.QuestionId)
                       FROM AuditQuestions aq2 WITH (NOLOCK)
                       WHERE aq2.ChecklistSubClauseId = @ChecklistSubClauseId
                         AND aq2.InternalAuditPlanChecklistId = @InternalAuditPlanChecklistId) * 100.0 / TotalQuestions) AS DECIMAL(5,2))
            ELSE 0.00
        END AS CompletionPercent
    FROM
        QuestionsList
    WHERE
        (@Id = 0 AND QuestionNumber = @PageNumber)  -- Get by page number
        OR (@Id > 0 AND Id = @Id);                  -- Or get by specific ID

    -- If no result found, return empty record
    IF @@ROWCOUNT = 0
    BEGIN
        SELECT
            1 AS CurrentPage,
            0 AS TotalPages,
            0 AS HasPrevious,
            0 AS HasNext,
            0 AS PreviousPage,
            2 AS NextPage,
            0 AS Id,
            '' AS Question,
            @ChecklistSubClauseId AS ChecklistSubClauseId,
            0 AS IsClauseQuestion,
            @InternalAuditPlanChecklistId AS InternalAuditPlanChecklistId,
            0 AS IsAnswered,
            NULL AS AuditQuestionId,
            NULL AS Description,
            NULL AS FindingId,
            NULL AS ReportFinding,
            NULL AS FilePath,
            NULL AS CreatorUserId,
            NULL AS LastModifierUserId,
            0 AS TotalAnswered,
            0.00 AS ProgressPercent,
            0.00 AS CompletionPercent;
    END
END
GO

/*
=============================================================================
USAGE EXAMPLES
=============================================================================

-- Get first question (page 1)
EXEC sp_AddEditQuestionForClause
    @PageNumber = 1,
    @ChecklistSubClauseId = 1,
    @PlanId = 1,
    @InternalAuditPlanChecklistId = 1;

-- Get third question (page 3)
EXEC sp_AddEditQuestionForClause
    @PageNumber = 3,
    @ChecklistSubClauseId = 1,
    @PlanId = 1,
    @InternalAuditPlanChecklistId = 1;

-- Get specific question by ID (backward compatibility)
EXEC sp_AddEditQuestionForClause
    @PageNumber = 1,
    @ChecklistSubClauseId = 1,
    @PlanId = 1,
    @InternalAuditPlanChecklistId = 1,
    @Id = 5;

=============================================================================
EXPECTED OUTPUT
=============================================================================

CurrentPage        : 3              -- Question number 3
TotalPages         : 15             -- Total 15 questions
HasPrevious        : 1              -- Can go back
HasNext            : 1              -- Can go forward
PreviousPage       : 2              -- Previous is question 2
NextPage           : 4              -- Next is question 4
Id                 : 105            -- Question ID
Question           : "Check fire..."-- Question text
IsAnswered         : 1              -- Answered (exists in AuditQuestions)
AuditQuestionId    : 201            -- Audit question ID
Description        : "Checked OK"   -- Answer description
TotalAnswered      : 5              -- 5 questions answered so far
ProgressPercent    : 20.00          -- Navigation: 3 out of 15 = 20% (current page position)
CompletionPercent  : 33.33          -- Completion: 5 answered out of 15 total = 33.33%

=============================================================================
PERFORMANCE NOTES
=============================================================================

1. Uses ROW_NUMBER() for efficient pagination
2. Single query with LEFT JOINs (no temp tables)
3. NOLOCK hints for better concurrency
4. Returns all pagination info in one call
5. Calculates progress percentage
6. Shows answered count

Expected execution time: 20-50ms (with proper indexes)
*/
