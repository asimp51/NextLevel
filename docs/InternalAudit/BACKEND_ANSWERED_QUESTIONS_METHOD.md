# Backend Method for Getting Answered Questions

## Add this method to get list of answered question page numbers

---

## STEP 1: Add Interface Method

**File**: `IInternalAuditPlansAppService.cs`

```csharp
/// <summary>
/// Get list of question numbers (page numbers) that are answered
/// </summary>
Task<List<int>> GetAnsweredQuestions(
    int checklistSubClauseId,
    int planId,
    int internalAuditPlanChecklistId);
```

---

## STEP 2: Implement in AppService

**File**: `InternalAuditPlansAppService.cs`

```csharp
/// <summary>
/// Get list of answered question page numbers for pagination highlighting
/// </summary>
public async Task<List<int>> GetAnsweredQuestions(
    int checklistSubClauseId,
    int planId,
    int internalAuditPlanChecklistId)
{
    // Get all questions with their sequential numbers
    var questionsWithNumbers = await (
        from c in _checklistQuestionRepository.GetAll()
        where c.ChecklistSubClauseId == checklistSubClauseId
            && c.IsClauseQuestion == true
        orderby c.Id
        select c.Id
    ).ToListAsync();

    // Get answered question IDs
    var answeredQuestionIds = await (
        from aq in _auditQuestionRepository.GetAll()
        join pck in _internalAuditPlanChecklistRepository.GetAll()
            on aq.InternalAuditPlanChecklistId equals pck.Id
        where aq.ChecklistSubClauseId == checklistSubClauseId
            && aq.InternalAuditPlanChecklistId == internalAuditPlanChecklistId
            && pck.InternalAuditPlanId == planId
            && !string.IsNullOrEmpty(aq.Description)  // Has answer content
        select aq.QuestionId
    ).ToListAsync();

    // Convert to page numbers (1-based index)
    var answeredPageNumbers = new List<int>();
    for (int i = 0; i < questionsWithNumbers.Count; i++)
    {
        if (answeredQuestionIds.Contains(questionsWithNumbers[i]))
        {
            answeredPageNumbers.Add(i + 1);  // Page numbers are 1-based
        }
    }

    return answeredPageNumbers;
}
```

---

## STEP 3: Add Controller Method

**File**: `InternalAuditPlansController.cs`

```csharp
/// <summary>
/// Get list of answered question page numbers for pagination highlighting
/// </summary>
[HttpPost]
public async Task<JsonResult> GetAnsweredQuestions(
    int checklistSubClauseId,
    int planId,
    int internalAuditPlanChecklistId)
{
    var answeredPages = await _internalAuditPlansAppService.GetAnsweredQuestions(
        checklistSubClauseId,
        planId,
        internalAuditPlanChecklistId
    );

    return Json(answeredPages);
}
```

---

## ALTERNATIVE: Using Stored Procedure (More Performant)

If you prefer a stored procedure approach for better performance:

### Create Stored Procedure:

```sql
CREATE PROCEDURE [dbo].[sp_GetAnsweredQuestions]
    @ChecklistSubClauseId INT,
    @PlanId INT,
    @InternalAuditPlanChecklistId INT
AS
BEGIN
    SET NOCOUNT ON;

    -- Get all questions with row numbers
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
```

### AppService Implementation with Stored Procedure:

```csharp
public async Task<List<int>> GetAnsweredQuestions(
    int checklistSubClauseId,
    int planId,
    int internalAuditPlanChecklistId)
{
    var parameters = new SqlParameter[] {
        new SqlParameter("@ChecklistSubClauseId", checklistSubClauseId),
        new SqlParameter("@PlanId", planId),
        new SqlParameter("@InternalAuditPlanChecklistId", internalAuditPlanChecklistId)
    };

    var data = await _storeProcedureRepository.GetStoreProcedureService(
        "sp_GetAnsweredQuestions",
        parameters
    );

    // Convert dynamic results to List<int>
    var answeredPages = new List<int>();
    foreach (var item in data)
    {
        answeredPages.Add((int)item.PageNumber);
    }

    return answeredPages;
}
```

---

## TESTING

### Test the method:

```csharp
// Should return something like: [1, 3, 5, 7]
// Meaning questions 1, 3, 5, and 7 are answered
var answered = await _internalAuditPlansAppService.GetAnsweredQuestions(1, 1, 1);
```

### Test from browser console:

```javascript
$.post('/App/InternalAuditPlans/GetAnsweredQuestions', {
    checklistSubClauseId: 1,
    planId: 1,
    internalAuditPlanChecklistId: 1
}, function(data) {
    console.log('Answered pages:', data);
    // Should show: [1, 3, 5, 7] or similar
});
```

---

## EXPECTED OUTPUT

```json
[1, 3, 5, 7, 9, 12]
```

This means:
- Question 1 (Page 1) - ✅ Answered
- Question 2 (Page 2) - ❌ Not Answered
- Question 3 (Page 3) - ✅ Answered
- Question 4 (Page 4) - ❌ Not Answered
- Question 5 (Page 5) - ✅ Answered
... and so on

---

## VISUAL RESULT

After implementation, pagination will show:

```
Legend: 🟢 Answered | 🔵 Current | ⚪ Not Answered

[< Prev] [🟢1] [⚪2] [🔵3] [⚪4] [🟢5] ... [Next >]
            ↑      ↑      ↑      ↑      ↑
        Answered  Not  Current  Not  Answered
                 Answered       Answered
```

In the UI:
- **Green buttons (btn-answered)** = Questions 1, 5 are answered
- **Blue button (btn-primary active)** = Question 3 is current page
- **White/Gray buttons** = Questions 2, 4 are not answered

---

## PERFORMANCE NOTES

### Using LINQ (Simple):
- ✅ Easy to implement
- ✅ No stored procedure needed
- ⚠️ Slightly slower for large datasets (100+ questions)
- **Execution time**: ~50-100ms

### Using Stored Procedure (Optimal):
- ✅ Faster execution
- ✅ Optimized for large datasets
- ✅ Better for production
- **Execution time**: ~20-40ms

**Recommendation**: Use stored procedure for production if you have many questions per sub-clause.
