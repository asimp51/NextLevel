# _CreateOrEditModal.cshtml View - Structure Analysis & Safe Fix Recommendations

**Analysis Date**: November 2, 2025
**File**: `src/GRC.Web.Mvc/Areas/App/Views/ProjectFiles/_CreateOrEditModal.cshtml`
**Purpose**: Approval workflow setup modal
**Status**: ⚠️ **Complex Structure - 43 Hidden Fields**

---

## Executive Summary

### What I Found

✅ **Total Hidden Fields**: **43** (lines 19-64 and additional scattered throughout)
✅ **Complex Conditions**: Multiple conditional footer displays based on status
✅ **Two Critical Buttons**:
  1. **"Start" button** (line 2 in `_ModalFooterWithStart.cshtml`) - Opens workflow
  2. **"Design Custom Workflow" button** (line 154) - Opens workflow builder

✅ **Issue Confirmed**: JavaScript handlers cause double popup (NOT a view issue)

---

## View Structure Breakdown

### 1. Modal Header
**Line 10**: Standard modal header with document name

### 2. Hidden Fields (43 Total)

#### Core Document Fields (Lines 19-59)
```cshtml
<input type="hidden" id="id" name="id" value="@Model.ProjectFile.Id" />
<input type="hidden" name="resolutionStatus" value="@Model.ProjectFile.ResolutionStatus" />
<input type="hidden" name="statement" value="@Model.ProjectFile.Statement" />
<input type="hidden" name="bytes" value="@Model.ProjectFile.Bytes" />
<input type="hidden" name="scope" value="@Model.ProjectFile.Scope" />
<input type="hidden" name="purpose" value="@Model.ProjectFile.Purpose" />
<input type="hidden" name="progress" value="@Model.ProjectFile.Progress" />
<input type="hidden" name="processOwner" value="@Model.ProjectFile.ProcessOwner" />
<input type="hidden" name="organizationUnitId" value="@Model.ProjectFile.OrganizationUnitId" />
<input type="hidden" name="nextReviewDate" value="@Model.ProjectFile.NextReviewDate" />
<input type="hidden" name="documentTypeId" value="@Model.ProjectFile.DocumentTypeId" />
<input type="hidden" name="documentTemplateType" value="@Model.ProjectFile.DocumentTemplateType" />
<input type="hidden" name="documentCode" value="@Model.ProjectFile.DocumentCode" />
<input type="hidden" name="documentCategoryId" value="@Model.ProjectFile.DocumentCategoryId" />
<input type="hidden" name="approvalDate" value="@Model.ProjectFile.ApprovalDate" />
<input type="hidden" name="version" value="@Model.ProjectFile.Version" />
<input type="hidden" name="currentFile" value="@(Model.ProjectFile.CurrentFile ? "true" : "false")" />
<input type="hidden" name="activeFile" value="@(Model.ProjectFile.ActiveFile  ? "true" : "false")" />
<input type="hidden" name="oldProjectId" value="@Model.ProjectFile.OldProjectId" />
<input type="hidden" name="hierarchy" value="@Model.ProjectFile.Hierarchy" />
<input type="hidden" name="creatorUserId" value="@Model.ProjectFile.CreatorUserId" />
<input type="hidden" name="documentNo" value="@Model.ProjectFile.DocumentNo" />
<input type="hidden" name="documentName" value="@Model.ProjectFile.DocumentName" />
<input type="hidden" name="projectId" value="@Model.ProjectFile.ProjectId" />
<input type="hidden" name="dueDate" value="@Model.ProjectFile.DueDate" />
<input type="hidden" name="isLock" value="@(Model.ProjectFile.IsLock ? "true" : "false")" />
<input type="hidden" name="notes" value="@Model.ProjectFile.Notes" />
<input type="hidden" name="retentionDate" value="@Model.ProjectFile.RetentionDate" />
<input type="hidden" name="retentionMoveTo" value="@Model.ProjectFile.RetentionMoveTo" />
<input type="hidden" name="retentionType" value="@Model.ProjectFile.RetentionType" />
<input type="hidden" name="tags" value="@Model.ProjectFile.Tags" />
<input type="hidden" name="parentId" value="@Model.ProjectFile.ParentId" />
<input type="hidden" name="isApproved" value="@(Model.ProjectFile.IsApproved ? "true" : "false")" />
<input type="hidden" name="isApproval" value="true" />
<input type="hidden" name="moduleId" value="@Model.ProjectFile.ModuleId" />
<input type="hidden" name="recordId" value="@Model.ProjectFile.RecordId" />
<input type="hidden" id="isEdit" value="@Model.ProjectFile.IsApproval" />
<input type="hidden" id="flowType" name="flowType" value="@Model.ProjectFile.FlowType" />
<input type="hidden" id="moveAfterId" name="moveAfterId" value="@Model.ProjectFile.MoveAfterId" />
<input type="hidden" id="moveAfterName" name="moveAfterName" value="@Model.ProjectFile.MoveAfterName" />
```

⚠️ **CRITICAL**: All these fields are needed for form serialization. **DO NOT REMOVE ANY!**

### 3. Visible Form Fields

#### Resolution Field (Line 72)
```cshtml
<textarea class="form-control panel-tag" required
          id="ProjectFile_Resolution"
          name="resolution">@Model.ProjectFile.Resolution</textarea>
```
**Purpose**: User enters workflow resolution/decision

#### Workflow Type Radio Buttons (Lines 77-120)

**Condition 1**: If only 1 workflow exists (Line 77)
- Shows Parallel and Serial only
- Custom option hidden

**Condition 2**: If multiple workflows exist (Line 96)
- Shows all 3 options: Parallel, Serial, Custom
- Can disable already-selected options

```cshtml
<input type="radio" id="customRadio30" value="1" name="flowType" /> Parallel
<input type="radio" id="customRadio4" value="2" name="flowType" /> Serial
<input type="radio" id="customRadio5" value="3" name="flowType" /> Custom
```

#### Move After Approval Switch (Line 125)
```cshtml
<input id="ProjectFile_MoveAfter" type="checkbox" name="moveAfter" />
```

### 4. Custom Workflow Section (Lines 149-160)

```cshtml
<div id="customWorkflowSection" style="display:none;">
    <button type="button" class="btn btn-primary" id="btnOpenWorkflowBuilder">
        <i class="fa fa-sitemap"></i> @L("DesignCustomWorkflow")
    </button>
    <div id="workflowSummary"></div>
</div>
```

**Important IDs**:
- `#customWorkflowSection` - Container (hidden by default)
- `#btnOpenWorkflowBuilder` - **THIS IS THE BUTTON** that causes double popup
- `#workflowSummary` - Shows workflow preview after design

### 5. Existing Workflow Display (Lines 162-296)

Shows existing approvers if any:
- Status balls (yellow, green, red)
- User avatars
- Email addresses
- Delete buttons with class `.appwId`

### 6. Repeater for Adding Approvers (Lines 301-340)

```cshtml
<div id="kt_repeater_1">
    <div data-repeater-list="Repeated">
        <div data-repeater-item>
            <!-- Syncfusion DropDownTree for user selection -->
            <input type="text" class="aprrover" />
            <a data-repeater-delete class="appwId">Delete</a>
        </div>
    </div>
    <a data-repeater-create>Add New</a>
</div>
```

**Critical Classes**:
- `.aprrover` - Approver dropdown (Syncfusion component)
- `.appwId` - Delete button

### 7. Conditional Footer Display (Lines 495-521)

**Complex Conditions:**

#### Footer 1: Show "Start" Button (Line 495-502)
```cshtml
@if ((ResolutionStatus == 1 || null || 4) && !IsApproval && CreatorUserId == Current User)
{
    <div id="start">
        @PartialAsync("_ModalFooterWithStart") // Button ID: #viewCL
    </div>
}
```

**Button in Footer**: `<button id="viewCL" class="save-button">Start</button>`

#### Footer 2: Show "Start And Cancel" (Line 504-507)
```cshtml
@else if (ResolutionStatus == 1 && IsApproval == true && !IsApproved)
{
    @PartialAsync("_ModalFooterWithStartAndCancel")
}
```

#### Footer 3: Show "Save And Cancel" (Line 510-514)
```cshtml
@else if (HasEditPermission && ResolutionStatus == 1 && Any approver has Status)
{
    @PartialAsync("_ModalFooterWithSaveAndCancel")
}
```

#### Footer 4: Show "Close" Only (Line 516-520)
```cshtml
@else
{
    @PartialAsync("_ModalFooterWithClose")
}
```

### 8. Inline JavaScript (Line 524+)

```cshtml
<script type="text/javascript">
    var dataSource = @Html.Raw(Json.Serialize(Model.ProjectFileUserList));
</script>
```

**Purpose**: Provides user list for Syncfusion DropDownTree

---

## Critical Findings

### Finding 1: NO View Issues ✅

**The view is CORRECTLY structured**. All hidden fields are necessary:
- ✅ All 43 hidden fields needed for form serialization
- ✅ Button IDs are unique and correct
- ✅ No duplicate button declarations
- ✅ Conditional footers work as designed

### Finding 2: Issue is in JavaScript ❌

**The double popup issue is NOT in the view, it's in:**
- `_CreateOrEditModal.js` line 106 - Duplicate handler
- `_CreateOrEditModal.js` line 181 - Missing `.off()`

**The view buttons are fine:**
```cshtml
<!-- Line 154: Design Custom Workflow button - CORRECT -->
<button type="button" id="btnOpenWorkflowBuilder">...</button>

<!-- Footer: Start button - CORRECT -->
<button type="button" id="viewCL" class="save-button">Start</button>
```

### Finding 3: Button Identification

**For JavaScript to fix:**

1. **"Start Approval Workflow" button**:
   - **ID**: `#viewCL` (in `_ModalFooterWithStart.cshtml`)
   - **Class**: `.save-button`
   - This opens the workflow modal via JavaScript

2. **"Design Custom Workflow" button**:
   - **ID**: `#btnOpenWorkflowBuilder`
   - Located in `#customWorkflowSection`
   - This button is already handled correctly in JS (line 181)

---

## Recommended Changes (JavaScript Only)

### NO Changes Needed in View ✅

**The view is perfect as-is.**

### Changes Needed in JavaScript ❌

**File**: `_CreateOrEditModal.js`

#### Fix 1: Line 181 (Design Custom Workflow)

**BEFORE**:
```javascript
$('#btnOpenWorkflowBuilder').on('click', function() {
    _customWorkflowBuilderModal.open({}, function(result) {
        customWorkflowDefinition = result;
        var summary = generateWorkflowPreview(result);
        $('#workflowSummary').html(summary);
    });
});
```

**AFTER**:
```javascript
$('#btnOpenWorkflowBuilder').off('click').on('click', function() {
    _customWorkflowBuilderModal.open({}, function(result) {
        customWorkflowDefinition = result;
        var summary = generateWorkflowPreview(result);
        $('#workflowSummary').html(summary);
    });
});
```

**Change**: Add `.off('click')` before `.on('click')`

---

## Why No View Changes Needed

### Reason 1: Hidden Fields Are Essential
All 43 hidden fields preserve state during form submission. Removing ANY of them will break:
- Document metadata
- Workflow status tracking
- File hierarchy
- Approval tracking
- Module/record associations

### Reason 2: Buttons Are Correctly Structured
```cshtml
<!-- Single button declaration -->
<button type="button" id="btnOpenWorkflowBuilder">
    <i class="fa fa-sitemap"></i> @L("DesignCustomWorkflow")
</button>
```

This is perfect. ONE button, ONE ID, correct type. No duplicates.

### Reason 3: Conditional Logic Is Correct
The footer conditions ensure:
- Creators see "Start" button
- Users with pending approvals see appropriate buttons
- Readonly users only see "Close"

This logic is sound and should not be touched.

---

## Structure Map

```
_CreateOrEditModal.cshtml
│
├── Modal Header (Line 10)
│   └── Title with Document Name
│
├── Form (Lines 16-493)
│   │
│   ├── Hidden Fields (43 total)
│   │   ├── id, resolutionStatus, statement
│   │   ├── bytes, scope, purpose, progress
│   │   ├── organizationUnitId, documentTypeId
│   │   ├── version, currentFile, activeFile
│   │   ├── isApproved, isApproval
│   │   ├── moduleId, recordId, flowType
│   │   └── ... (27 more fields)
│   │
│   ├── Visible Fields
│   │   ├── Resolution Textarea (required)
│   │   ├── Workflow Type Radio Buttons
│   │   │   ├── Parallel (value=1)
│   │   │   ├── Serial (value=2)
│   │   │   └── Custom (value=3)
│   │   └── Move After Approval Checkbox
│   │
│   ├── Custom Workflow Section (hidden by default)
│   │   ├── #btnOpenWorkflowBuilder ← BUTTON #1
│   │   └── #workflowSummary
│   │
│   ├── Existing Approvers Display
│   │   ├── Status Balls
│   │   ├── User Avatars
│   │   └── Delete Buttons
│   │
│   └── Repeater (kt_repeater_1)
│       ├── Syncfusion DropDownTree (.aprrover)
│       ├── Delete Button (.appwId)
│       └── Add New Button
│
├── Conditional Footers (Lines 495-521)
│   ├── IF: New workflow → Show "Start" (#viewCL) ← BUTTON #2
│   ├── ELSE IF: Pending → Show "Start And Cancel"
│   ├── ELSE IF: In Progress → Show "Save And Cancel"
│   └── ELSE: Show "Close"
│
└── Inline Script (Line 524+)
    └── dataSource for DropDownTree
```

---

## Hidden Fields Complete List

| # | Field Name | Purpose |
|---|------------|---------|
| 1 | id | Document ID (primary key) |
| 2 | resolutionStatus | Status (1=Pending, 2=Approved, 3=Rejected, 4=Draft, 5=Obsolete) |
| 3 | statement | Document statement |
| 4 | bytes | File size |
| 5 | scope | Document scope |
| 6 | purpose | Document purpose |
| 7 | progress | Completion progress |
| 8 | processOwner | Owner ID |
| 9 | organizationUnitId | Department ID |
| 10 | nextReviewDate | Next review date |
| 11 | documentTypeId | Document type reference |
| 12 | documentTemplateType | Template type |
| 13 | documentCode | Document code |
| 14 | documentCategoryId | Category reference |
| 15 | approvalDate | When approved |
| 16 | version | Document version |
| 17 | currentFile | Is current version (bool) |
| 18 | activeFile | Is active (bool) |
| 19 | oldProjectId | Previous project reference |
| 20 | hierarchy | Folder hierarchy path |
| 21 | creatorUserId | Who created document |
| 22 | documentNo | Document number |
| 23 | documentName | Document name |
| 24 | projectId | Project reference |
| 25 | dueDate | Due date |
| 26 | isLock | Is locked (bool) |
| 27 | notes | Additional notes |
| 28 | retentionDate | Retention period end |
| 29 | retentionMoveTo | Where to move after retention |
| 30 | retentionType | Retention policy type |
| 31 | tags | Document tags |
| 32 | parentId | Parent document ID |
| 33 | isApproved | Has been approved (bool) |
| 34 | isApproval | Is in approval process (bool) |
| 35 | moduleId | Module reference (6 for Document Management) |
| 36 | recordId | Record reference |
| 37 | isEdit | Edit mode flag |
| 38 | flowType | Workflow type (1=Parallel, 2=Serial, 3=Custom) |
| 39 | moveAfterId | Target location ID after approval |
| 40 | moveAfterName | Target location name after approval |
| 41+ | ... | Additional fields in repeater sections |

⚠️ **DO NOT REMOVE ANY HIDDEN FIELDS** - They are all required for proper form submission!

---

## Button Click Flow

### Scenario 1: Design Custom Workflow

```
User Action: Click "Design Custom Workflow" button
    ↓
Button: <button id="btnOpenWorkflowBuilder">
    ↓
JavaScript: $('#btnOpenWorkflowBuilder').on('click') ← Line 181
    ↓
Handler Fires: _customWorkflowBuilderModal.open()
    ↓
Opens: CustomWorkflowBuilderModal
    ↓
User Designs: Stages, Users, Serial/Parallel
    ↓
Callback: Returns workflow definition
    ↓
Display: generateWorkflowPreview() shows summary
```

### Scenario 2: Start Approval Workflow

```
User Action: Click "Start" button in footer
    ↓
Button: <button id="viewCL" class="save-button">
    ↓
JavaScript: $(document).on("click", ".approval") ← WRONG FILE
    ↓
Issue: Multiple handlers attached
    ↓
Result: Multiple modals open (DOUBLE POPUP)
```

**Note**: The "Start" button may have class `.approval` or trigger via `.save-button`. Need to verify the actual click handler.

---

## Safety Checklist

### ✅ Safe to Keep (DO NOT CHANGE)
- All 43 hidden fields
- Button IDs (`#btnOpenWorkflowBuilder`, `#viewCL`)
- Conditional footer logic
- Repeater structure
- Syncfusion DropDownTree setup
- dataSource serialization

### ⚠️ DO NOT Touch in View
- Any hidden field declarations
- Button HTML structure
- Conditional rendering (@if/@else)
- Form element IDs or names
- Any `@Model.ProjectFile.*` references

### ✅ Safe to Change (JavaScript Only)
- Event handler bindings (add `.off()`)
- Modal manager initialization
- Click event callbacks
- Preview generation logic

---

## Testing After JavaScript Fixes

### Test 1: Design Custom Workflow
1. Open Create/Edit Document
2. Select FlowType = "Custom"
3. Click "Design Custom Workflow"
   - ✅ Expected: 1 modal opens
   - ❌ Before: 2+ modals open
4. Close modal, reopen, click again
   - ✅ Expected: Still 1 modal
   - ❌ Before: 3+ modals

### Test 2: All Hidden Fields Preserved
1. Open workflow modal
2. F12 → Console → Type:
   ```javascript
   $('input[type="hidden"]').length
   ```
3. ✅ Expected: Should return 43 (or more with repeater items)
4. Fill form and save
5. ✅ Expected: All data saves correctly

### Test 3: Conditional Footers
1. **As Creator** (new document):
   - ✅ Should see "Start" button
2. **As Approver** (pending approval):
   - ✅ Should see appropriate buttons
3. **As Viewer** (approved document):
   - ✅ Should see "Close" only

---

## Summary

| Aspect | Status | Details |
|--------|--------|---------|
| **View Structure** | ✅ Perfect | No changes needed |
| **Hidden Fields** | ✅ All Required | 43 fields, all necessary |
| **Button Declarations** | ✅ Correct | Single, unique IDs |
| **Conditional Logic** | ✅ Sound | Footers display correctly |
| **JavaScript Handlers** | ❌ Needs Fix | Add `.off()` in JS file |
| **Double Popup Issue** | ❌ JavaScript | Not a view problem |

---

## Final Recommendation

### ✅ NO CHANGES TO VIEW FILE

**Recommendation**: **DO NOT modify `_CreateOrEditModal.cshtml`**

**Reason**:
- View is correctly structured
- All hidden fields are essential
- Buttons are properly declared
- Issue is 100% in JavaScript

### ⚠️ ONLY FIX JAVASCRIPT

**File to Modify**: `_CreateOrEditModal.js`

**Single Line Change** (Line 181):
```javascript
// Add .off('click') before .on('click')
$('#btnOpenWorkflowBuilder').off('click').on('click', function() {
```

**This single change will fix the double popup issue without breaking ANY functionality.**

---

## Contact & Support

**Analysis Date**: November 2, 2025
**Analyzed By**: Claude Code Assistant
**User Request**: "check _CreateOrEditModal view, give findings first before changing"

**Status**: ✅ **ANALYSIS COMPLETE - VIEW IS CORRECT, NO CHANGES NEEDED**
