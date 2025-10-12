# Changes Required to AddEditQuestion.cshtml for Pagination

## Summary
This document outlines the exact changes you need to make to your existing `AddEditQuestion.cshtml` file to add pagination functionality.

---

## CHANGE 1: Update ViewModel Properties

**File**: `CreateOrEditAuditQuestionViewModel.cs` (or similar)

Add these properties to support pagination data:

```csharp
public class CreateOrEditAuditQuestionViewModel
{
    // Existing properties
    public CreateOrEditAuditQuestionDto AuditQuestion { get; set; }
    public int QuestionId { get; set; }
    public string Question { get; set; }
    public int ChecklistSubClauseId { get; set; }
    public int InternalAuditPlanChecklistId { get; set; }
    public int CLC { get; set; }

    // NEW: Add these pagination properties
    public int? CurrentPage { get; set; }
    public int? TotalPages { get; set; }
    public bool HasPrevious { get; set; }
    public bool HasNext { get; set; }
    public bool IsAnswered { get; set; }
    public decimal ProgressPercent { get; set; }
    public int TotalAnswered { get; set; }
}
```

---

## CHANGE 2: Add Question Header Section

**Location**: After line 22 (after `<div class="panel-tag">`)

**Find this code** (lines 22-24):
```html
<div class="panel-tag">
    @Html.Raw(Model.Question)
</div>
```

**Replace with**:
```html
<!-- Question Header with Page Info -->
<div class="question-header-wrapper">
    <div class="panel-tag">
        @Html.Raw(Model.Question)
    </div>

    <!-- NEW: Question Page Counter and Status -->
    <div class="question-meta-info">
        <h5 class="question-page-number">
            Question <span id="currentPageNum">@(Model.CurrentPage ?? 1)</span> of <span id="totalPagesNum">@(Model.TotalPages ?? 0)</span>
        </h5>
        @if (Model.IsAnswered)
        {
            <span class="badge badge-success ml-3">
                <i class="fal fa-check mr-1"></i> @L("Answered")
            </span>
        }
        else
        {
            <span class="badge badge-warning ml-3">
                <i class="fal fa-question mr-1"></i> @L("NotAnswered")
            </span>
        }
    </div>
</div>
```

---

## CHANGE 3: Add Pagination Hidden Fields

**Location**: After line 37 (after the `<input type="hidden" id="Paging" value="" />` line)

**Add these hidden fields**:
```html
<!-- NEW: Pagination Data -->
<input type="hidden" id="CurrentPage" value="@(Model.CurrentPage ?? 1)" />
<input type="hidden" id="TotalPages" value="@(Model.TotalPages ?? 0)" />
<input type="hidden" id="HasPrevious" value="@(Model.HasPrevious ? "1" : "0")" />
<input type="hidden" id="HasNext" value="@(Model.HasNext ? "1" : "0")" />
```

---

## CHANGE 4: Replace GetPrevAndNextClause Component

**Location**: Line 106

**Find this code**:
```csharp
<div class="button-row d-flex mt-4 mb-2">
    @await Component.InvokeAsync("GetPrevAndNextClause", new { Id = @Model.QuestionId, ChecklistSubClauseId = @Model.ChecklistSubClauseId })
</div>
```

**Replace with**:
```html
<!-- NEW: Pagination Controls (replaces GetPrevAndNextClause component) -->
<div class="button-row d-flex mt-4 mb-2">
    <div class="pagination-controls-wrapper w-100">
        <!-- Pagination Legend -->
        <div class="pagination-legend mb-3">
            <span class="legend-item">
                <span class="legend-box legend-answered"></span>
                @L("Answered")
            </span>
            <span class="legend-item">
                <span class="legend-box legend-current"></span>
                @L("CurrentQuestion")
            </span>
            <span class="legend-item">
                <span class="legend-box legend-unanswered"></span>
                @L("NotAnswered")
            </span>
        </div>

        <!-- Pagination Buttons Container -->
        <div id="paginationButtons" class="pagination-controls">
            <!-- Pagination buttons will be rendered here by JavaScript -->
        </div>
    </div>
</div>
```

---

## CHANGE 5: Add CSS Styles

**Location**: After line 142 (before the `<script>` tag)

**Add this CSS**:
```html
<!-- NEW: CSS Styles for Pagination -->
<style>
    /* Question Header */
    .question-header-wrapper {
        display: flex;
        justify-content: space-between;
        align-items: center;
        margin-bottom: 20px;
        padding-bottom: 15px;
        border-bottom: 2px solid #e9ecef;
    }

    .question-meta-info {
        display: flex;
        align-items: center;
    }

    .question-page-number {
        margin: 0;
        color: #341F97;
        font-size: 16px;
        font-weight: 600;
    }

    /* Pagination Controls */
    .pagination-controls-wrapper {
        text-align: center;
    }

    .pagination-controls {
        margin: 10px 0;
        text-align: center;
        padding: 15px;
        background: #f8f9fa;
        border-radius: 5px;
    }

    .btn-pagination {
        margin: 0 3px;
        min-width: 40px;
        font-size: 14px;
    }

    /* Current page - Blue */
    .btn-pagination.active {
        background-color: #341F97 !important;
        color: white !important;
        border-color: #341F97 !important;
        font-weight: bold;
    }

    /* Answered pages - Green */
    .btn-pagination.btn-answered {
        background-color: #28a745 !important;
        color: white !important;
        border-color: #28a745 !important;
    }

    .btn-pagination.btn-answered:hover {
        background-color: #218838 !important;
    }

    /* Check icon on answered pages */
    .page-check {
        margin-right: 5px;
        font-size: 11px;
    }

    /* Pagination legend */
    .pagination-legend {
        text-align: center;
        margin-bottom: 15px;
        padding: 10px;
        background: #f9f9f9;
        border-radius: 5px;
    }

    .pagination-legend .legend-item {
        display: inline-block;
        margin: 0 15px;
        font-size: 13px;
    }

    .pagination-legend .legend-box {
        display: inline-block;
        width: 20px;
        height: 20px;
        margin-right: 5px;
        border-radius: 3px;
        vertical-align: middle;
    }

    .pagination-legend .legend-answered {
        background-color: #28a745;
    }

    .pagination-legend .legend-current {
        background-color: #341F97;
    }

    .pagination-legend .legend-unanswered {
        background-color: #6c757d;
    }

    .pagination-ellipsis {
        margin: 0 10px;
        color: #999;
        font-size: 18px;
    }
</style>
```

---

## CHANGE 6: Update JavaScript - Add Pagination Variables

**Location**: Line 143, right after `<script>`

**Find this code**:
```javascript
<script>
    var IsView = $("#isView").val()
    if (IsView != "1") {
```

**Replace with**:
```javascript
<script>
    var IsView = $("#isView").val()

    // NEW: Pagination state variables
    var currentPage = @(Model.CurrentPage ?? 1);
    var totalPages = @(Model.TotalPages ?? 0);
    var answeredPages = [];

    if (IsView != "1") {
```

---

## CHANGE 7: Add Pagination Functions in JavaScript

**Location**: After line 154 (after `_$auditQuestionInformationForm.validate();`)

**Add this code**:
```javascript
// NEW: Load answered pages on initial load
loadAnsweredPages();

// NEW: Render initial pagination controls
renderPaginationControls();
```

---

## CHANGE 8: Add Pagination JavaScript Functions

**Location**: After the `abp.event.on('app.AuditQuestionProfile'...)` block (around line 203)

**Add these functions**:
```javascript
// NEW: Function to load answered pages from backend
function loadAnsweredPages() {
    var checklistSubClauseId = $("#ChecklistSubClauseId1").val();
    var planId = $("#InternalAuditPlanId").val();
    var internalAuditPlanChecklistId = $("#InternalAuditPlanChecklistId").val();

    $.ajax({
        url: abp.appPath + "App/InternalAuditPlans/GetAnsweredQuestions",
        type: 'POST',
        data: {
            checklistSubClauseId: checklistSubClauseId,
            planId: planId,
            internalAuditPlanChecklistId: internalAuditPlanChecklistId
        },
        success: function (data) {
            answeredPages = data || [];
            renderPaginationControls();
        }
    });
}

// NEW: Function to render pagination controls
function renderPaginationControls() {
    var paginationHtml = '';

    // Previous button
    var hasPrevious = parseInt($("#HasPrevious").val()) === 1;
    if (hasPrevious) {
        paginationHtml += '<button type="button" class="btn btn-default btn-pagination btn-nav-prev">';
        paginationHtml += '<i class="fal fa-chevron-left"></i> @L("Previous")';
        paginationHtml += '</button>';
    } else {
        paginationHtml += '<button type="button" class="btn btn-default btn-pagination" disabled>';
        paginationHtml += '<i class="fal fa-chevron-left"></i> @L("Previous")';
        paginationHtml += '</button>';
    }

    // Page numbers (show 5 pages at a time)
    var startPage = Math.max(1, currentPage - 2);
    var endPage = Math.min(totalPages, currentPage + 2);

    // First page
    if (startPage > 1) {
        paginationHtml += renderPageButton(1);
        if (startPage > 2) {
            paginationHtml += '<span class="pagination-ellipsis">...</span>';
        }
    }

    // Page numbers
    for (var i = startPage; i <= endPage; i++) {
        paginationHtml += renderPageButton(i);
    }

    // Last page
    if (endPage < totalPages) {
        if (endPage < totalPages - 1) {
            paginationHtml += '<span class="pagination-ellipsis">...</span>';
        }
        paginationHtml += renderPageButton(totalPages);
    }

    // Next button
    var hasNext = parseInt($("#HasNext").val()) === 1;
    if (hasNext) {
        paginationHtml += '<button type="button" class="btn btn-default btn-pagination btn-nav-next">';
        paginationHtml += '@L("Next") <i class="fal fa-chevron-right"></i>';
        paginationHtml += '</button>';
    } else {
        paginationHtml += '<button type="button" class="btn btn-default btn-pagination" disabled>';
        paginationHtml += '@L("Next") <i class="fal fa-chevron-right"></i>';
        paginationHtml += '</button>';
    }

    // Update pagination container
    $('#paginationButtons').html(paginationHtml);
}

// NEW: Function to render individual page button
function renderPageButton(pageNum) {
    var isCurrentPage = (pageNum === currentPage);
    var isAnswered = answeredPages.indexOf(pageNum) !== -1;

    var btnClass = 'btn-default';
    var iconHtml = '';

    if (isCurrentPage) {
        btnClass = 'btn-primary active';
    } else if (isAnswered) {
        btnClass = 'btn-answered';
        iconHtml = '<i class="fal fa-check page-check"></i>';
    }

    return '<button type="button" class="btn ' + btnClass + ' btn-pagination btn-page-num" data-page="' + pageNum + '">' +
           iconHtml + pageNum + '</button>';
}

// NEW: Navigate to specific page
function navigateToPage(pageNumber) {
    var ckId = $("#ChecklistSubClauseId1").val();
    var planId = $("#InternalAuditPlanId").val();
    var internalAuditPlanChecklistId = $("#InternalAuditPlanChecklistId").val();

    abp.ui.setBusy();
    $.ajax({
        type: "POST",
        url: abp.appPath + "App/InternalAuditPlans/AddEditQuestion",
        dataType: "html",
        async: true,
        data: {
            "PageNumber": pageNumber,
            "ChecklistSubClauseId": ckId,
            "InternalAuditPlanChecklistId": internalAuditPlanChecklistId,
            "PlanId": planId,
            "Id": 0
        },
        success: function (data) {
            abp.ui.clearBusy();
            $("#Qpartial" + ckId).html(data);

            // Reinitialize CKEDITOR
            if (CKEDITOR.instances['description']) {
                CKEDITOR.instances['description'].destroy();
            }
            CKEDITOR.replace('description', {
                height: '100px',
            });
        }
    });
}

// NEW: Click handlers for pagination buttons
$(document).on('click', '.btn-page-num', function () {
    var pageNumber = $(this).data('page');
    navigateToPage(pageNumber);
});

$(document).on('click', '.btn-nav-prev', function () {
    if (currentPage > 1) {
        navigateToPage(currentPage - 1);
    }
});

$(document).on('click', '.btn-nav-next', function () {
    if (currentPage < totalPages) {
        navigateToPage(currentPage + 1);
    }
});
```

---

## CHANGE 9: Update save function to reload answered pages

**Location**: In the `save@(Model.QuestionId)` function, after triggering events (around line 238)

**Find this code**:
```javascript
abp.event.trigger('app.ChecklistProgress', { ChecklistSubClauseId: ChecklistSubClauseId, InternalAuditPlanChecklistId: InternalAuditPlanChecklistId, isProcess: false, isOverall: false });
abp.event.trigger('app.AuditQuestionProfile', { Id: data, ChecklistSubClauseId: ChecklistSubClauseId, InternalAuditPlanChecklistId: InternalAuditPlanChecklistId, isProcess: false, isOverall: false });
```

**Add after it**:
```javascript
// NEW: Reload answered pages after save
loadAnsweredPages();
```

---

## CHANGE 10: Remove or Comment Out Old Next/Previous Handlers

**Location**: Lines 337-389 and 454-518

You can either:
- **Option A**: Comment out the old `.js-btn-next` and `.js-btn-prev` handlers (they won't be used anymore)
- **Option B**: Keep them as fallback (they won't interfere with pagination)

**Recommended**: Comment them out since pagination replaces this functionality:

```javascript
/*
// OLD: Next/Previous buttons - now replaced by pagination
$(".js-btn-next").on('click', function () {
    // ... commented out code ...
});

$(".js-btn-prev").on('click', function () {
    // ... commented out code ...
});
*/
```

---

## Summary of Changes

| # | What | Where | Purpose |
|---|------|-------|---------|
| 1 | Add ViewModel properties | CreateOrEditAuditQuestionViewModel.cs | Store pagination data |
| 2 | Update question header HTML | Line 22-24 | Show question number and status |
| 3 | Add pagination hidden fields | After line 37 | Store pagination state |
| 4 | Replace GetPrevAndNextClause | Line 106 | Add pagination controls |
| 5 | Add CSS styles | Before line 143 | Style pagination buttons |
| 6 | Add JavaScript variables | Line 143 | Track pagination state |
| 7 | Initialize pagination | After line 154 | Load initial data |
| 8 | Add pagination functions | After line 203 | Handle navigation |
| 9 | Update save function | Line 238 | Refresh answered status |
| 10 | Remove old handlers | Lines 337-518 | Clean up old code |

---

## Testing Checklist

After making all changes:

- [ ] Page loads with "Question 1 of X" header
- [ ] Pagination buttons appear below the form
- [ ] Current page shows in blue
- [ ] Clicking page numbers navigates correctly
- [ ] Previous/Next buttons work
- [ ] Answered questions show green buttons after saving
- [ ] Progress bar updates (from ChecklistProgress component)
- [ ] CKEDITOR initializes correctly on each page load
- [ ] No JavaScript console errors

---

## Visual Result

After implementation:

```
┌─────────────────────────────────────────────────────┐
│ Question Text Here    Question 3 of 10  [✓ Answered]│
├─────────────────────────────────────────────────────┤
│ [Textarea for evidence]           [Compliance Btns] │
├─────────────────────────────────────────────────────┤
│ Legend: 🟢 Answered | 🔵 Current | ⚪ Unanswered     │
│ [< Prev] [🟢1] [🟢2] [🔵3] [⚪4] [⚪5] ... [Next >]  │
└─────────────────────────────────────────────────────┘
```

---

## Files to Modify

1. **AddEditQuestion.cshtml** - Main view file (all HTML/JS changes above)
2. **CreateOrEditAuditQuestionViewModel.cs** - Add pagination properties
3. **InternalAuditPlansController.cs** - Already has AddEditQuestion endpoint
4. **Backend files** - See PAGINATION_IMPLEMENTATION_GUIDE.md for C# changes

---

## Need Help?

If you encounter any issues:
1. Check browser console for JavaScript errors
2. Verify all hidden fields have values
3. Test the GetAnsweredQuestions endpoint separately
4. Ensure stored procedure is updated (sp_AddEditQuestionForClause_PAGINATION.sql)

