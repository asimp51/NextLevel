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
Returns a list of page numbers (question numbers) that have been answered
Used to highlight pagination buttons in the UI
*/

CREATE OR ALTER PROCEDURE [dbo].[sp_GetAnsweredQuestions]
    @ChecklistSubClauseId INT,
    @PlanId INT,
    @InternalAuditPlanChecklistId INT
AS
BEGIN
    SET NOCOUNT ON;

    -- Get all questions with row numbers and check if answered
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

    -- Return page numbers that are answered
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
    ORDER BY
        qn.PageNumber;
END
GO

/*
=============================================================================
USAGE EXAMPLE
=============================================================================

-- Get answered questions for a specific audit
EXEC sp_GetAnsweredQuestions
    @ChecklistSubClauseId = 1,
    @PlanId = 1,
    @InternalAuditPlanChecklistId = 1;

-- Expected output: List of page numbers
PageNumber
----------
1
3
5
7

This means questions 1, 3, 5, and 7 are answered
*/
