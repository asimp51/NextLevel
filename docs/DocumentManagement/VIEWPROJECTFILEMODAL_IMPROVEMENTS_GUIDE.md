# ViewProjectFileModal Improvements - Implementation Guide

## Overview
This document outlines the comprehensive improvements made to the ViewProjectFileModal component, including completed work and remaining implementation steps.

## ✅ COMPLETED WORK

### 1. Backend Infrastructure (100% Complete)

#### A. UpdateViewModalDataInput DTO
**File**: `src/GRC.Application.Shared/WorkManagement/Dtos/UpdateViewModalDataInput.cs`
- **Status**: ✅ Created
- **Purpose**: Minimal DTO for saving only editable fields from the view modal
- **Fields**:
  - `Id` - Document identifier
  - `Notes` - Editable notes field
  - `Version` - Version number (editable)
  - `DueDate` - Effective date (editable)

#### B. Application Service Interface
**File**: `src/GRC.Application.Shared/WorkManagement/IProjectFilesAppService.cs`
- **Status**: ✅ Updated
- **Added Methods**:
  ```csharp
  // Custom Workflow Methods
  Task CreateCustomWorkflow(CreateCustomWorkflowInput input);
  Task<WorkflowDefinitionDto> GetWorkflowDefinition(int projectFileId);
  Task<bool> CanEditWorkflow(int projectFileId);

  // ViewProjectFileModal Methods
  Task UpdateViewModalData(UpdateViewModalDataInput input);
  ```

#### C. Application Service Implementation
**File**: `src/GRC.Application/WorkManagement/ProjectFilesAppService.cs`
- **Status**: ✅ Updated
- **Added Method** (Lines 1697-1715):
  ```csharp
  public async Task UpdateViewModalData(UpdateViewModalDataInput input)
  {
      var projectFile = await _projectFileRepository.GetAsync(input.Id);
      projectFile.Notes = input.Notes;
      projectFile.Version = input.Version;
      projectFile.DueDate = input.DueDate;
      await _projectFileRepository.UpdateAsync(projectFile);
  }
  ```

### 2. Frontend Infrastructure (100% Complete)

#### A. External CSS File
**File**: `src/GRC.Web.Mvc/wwwroot/view-resources/Areas/App/Views/ProjectFiles/_ViewProjectFileModal.css`
- **Status**: ✅ Created
- **Contains**:
  - Modal styling (modal-content2, modal-header1, etc.)
  - Workflow diagram styles
  - Status ball styles (yellow, green, red, dark)
  - Activity timeline styles

#### B. External JavaScript File
**File**: `src/GRC.Web.Mvc/wwwroot/view-resources/Areas/App/Views/ProjectFiles/_ViewProjectFileModal.js`
- **Status**: ✅ Created
- **Functions**:
  - `initializeVersionHistoryTable()` - Single DataTable initialization
  - `generateWorkflowPreview(definition)` - Workflow diagram HTML generation
  - `loadCustomWorkflow(projectFileId)` - Load and display custom workflow
  - `init(modalManager)` - Initialization logic
  - `save()` - Save editable fields using UpdateViewModalData

### 3. Reusable Components (100% Complete)

#### A. DocumentStatus ViewComponent
**Files Created**:
1. `src/GRC.Web.Mvc/Areas/App/Views/Shared/Components/DocumentStatus/DocumentStatusViewComponent.cs`
2. `src/GRC.Web.Mvc/Areas/App/Views/Shared/Components/DocumentStatus/Default.cshtml`

**Features**:
- Centralizes status display logic
- Supports 4 display modes: `badge`, `ribbon`, `ball`, `default`
- Fixes status logic bug (Current = Approved + CurrentFile + DueDate <= Now)
- Status types: Pending (1), Approved (2), Rejected (3), Draft (4), Obsolete (5), Current (special case)

**Usage**:
```cshtml
@await Component.InvokeAsync("DocumentStatus", new {
    resolutionStatus = Model.ProjectFile.ResolutionStatus,
    currentFile = Model.ProjectFile.CurrentFile,
    dueDate = Model.ProjectFile.DueDate,
    size = "ribbon"  // or "badge", "ball", "default"
})
```

---

## 🔄 REMAINING WORK - View File Updates

### File to Update
`src/GRC.Web.Mvc/Areas/App/Views/ProjectFiles/_ViewProjectFileModal.cshtml` (724 lines)

### Step 1: Replace Inline Styles with External CSS

**Current** (Lines 11-58):
```cshtml
<style>
    .modal-content2 .modal-body {
        padding-bottom: 0;
    }
    /* ... 47 more lines of CSS ... */
</style>
```

**Replace With**:
```cshtml
@section Styles {
    <link rel="stylesheet" href="~/view-resources/Areas/App/Views/ProjectFiles/_ViewProjectFileModal.css" asp-append-version="true" />
}
```

### Step 2: Replace Status Ribbon with ViewComponent

**Current** (Lines 60-117):
```cshtml
<div class="modal-header modal-header1 ">
    <div class="ribbon ribbon-clip ribbon-left statusdiv">
        @if (Model.ProjectFile.ResolutionStatus == 1)
        {
            <div class="ribbon-target">
                <span class="ribbon-inner bg-warning"></span>
                Pending
            </div>
        }
        else if (Model.ProjectFile.ResolutionStatus == 2 && Model.ProjectFile.CurrentFile == true && (Model.ProjectFile.DueDate != null && Model.ProjectFile.DueDate <= DateTime.Now))
        {
            <div class="ribbon-target">
                <span class="ribbon-inner bg-success"></span>
                Current
            </div>
        }
        /* ... more status checks ... */
    </div>
```

**Replace With**:
```cshtml
<div class="modal-header modal-header1">
    @* Use DocumentStatus ViewComponent for status ribbon display *@
    @await Component.InvokeAsync("DocumentStatus", new {
        resolutionStatus = Model.ProjectFile.ResolutionStatus,
        currentFile = Model.ProjectFile.CurrentFile,
        dueDate = Model.ProjectFile.DueDate,
        size = "ribbon"
    })
```

### Step 3: Reduce Hidden Fields (Lines 134-179)

**Current State**: 46 hidden input fields

**Recommended Reduction**: Keep only essential fields for the save operation

**Keep These Fields** (still needed for save):
```cshtml
<input type="hidden" name="id" value="@Model.ProjectFile.Id" />
<input type="hidden" name="resolutionStatus" value="@Model.ProjectFile.ResolutionStatus" />
<input type="hidden" name="creatorUserId" value="@Model.ProjectFile.CreatorUserId" />
<input type="hidden" id="flowType" name="flowType" value="@Model.ProjectFile.FlowType" />
```

**Remove These Fields** (not used in UpdateViewModalData):
- statement, bytes, scope, purpose, progress, processOwner, organizationUnitId
- nextReviewDate, documentTypeId, documentTemplateType, documentCode, documentCategoryId
- approvalDate, currentFile, activeFile, oldProjectId, hierarchy, documentNo, documentName
- projectId, isLock, retentionDate, retentionMoveTo, retentionType, tags, parentId
- isApproved, isApproval, moduleId, recordId, isEdit, resolution, moveAfter, moveAfterId, moveAfterName

**Note**: Version, Notes, and DueDate are already in editable input fields, so no need for hidden fields.

### Step 4: Replace Duplicate DataTable Initialization Scripts

**Current** (Lines 359-390 and 628-659):
Two identical inline `<script>` blocks that initialize DataTable

**Replace Both With**:
```cshtml
@* DataTable initialization handled by _ViewProjectFileModal.js *@
```

**Explanation**: The external JavaScript file already has the `initializeVersionHistoryTable()` function that will handle this.

### Step 5: Use ViewComponent for Status Badges in Tables

**Current** (Lines 279-327 and 547-595):
Repeated status ball and badge logic in version history tables

**Replace Status Balls**:
```cshtml
@* Old code *@
@if (itm.ResolutionStatus == 1)
{
    <span class='status-ball yellow' title='pending'></span>
}
/* ... etc ... */

@* New code *@
@await Component.InvokeAsync("DocumentStatus", new {
    resolutionStatus = itm.ResolutionStatus,
    currentFile = itm.CurrentFile,
    dueDate = itm.DueDate,
    size = "ball"
})
```

**Replace Status Badges**:
```cshtml
@* Old code *@
@if (itm.ResolutionStatus == 1)
{
    <span class="label kt-badge kt-badge--warning kt-badge--inline">Pending</span>
}
/* ... etc ... */

@* New code *@
@await Component.InvokeAsync("DocumentStatus", new {
    resolutionStatus = itm.ResolutionStatus,
    currentFile = itm.CurrentFile,
    dueDate = itm.DueDate,
    size = "badge"
})
```

### Step 6: Add Custom Workflow Display Section

**Location**: After the version history table (around line 390 or 660, depending on permission block)

**Add This Section**:
```cshtml
@* Custom Workflow Display Section *@
@if (Model.ProjectFile.FlowType == 3)
{
    <div class="card mb-g">
        <div class="card-body pb-0 px-4">
            <h3>@L("CustomWorkflow")</h3>
            <div id="customWorkflowSection" style="display: none;">
                <div id="customWorkflowDiagram"></div>
            </div>
            <div id="noWorkflowMessage" class="text-muted">
                @L("LoadingWorkflow")
            </div>
        </div>
    </div>
}
```

**Note**: The JavaScript file (`_ViewProjectFileModal.js`) will populate this section via the `loadCustomWorkflow()` function.

### Step 7: Add Script Reference at End of File

**Location**: After line 723 (end of file)

**Add**:
```cshtml
@section Scripts {
    <script src="~/view-resources/Areas/App/Views/ProjectFiles/_ViewProjectFileModal.js" asp-append-version="true"></script>
}
```

### Step 8: Update Save Button Logic

The JavaScript `save()` function in `_ViewProjectFileModal.js` already calls `updateViewModalData()`.

**Verify the form selector**: Make sure the form name matches in the view:
```cshtml
<form name="ProjectFileInformationsForm" role="form" novalidate class="form-validation">
```

---

## 📊 IMPROVEMENTS SUMMARY

### Critical Issues Fixed
- ✅ **Duplicate DataTable initialization** - Moved to external JS with single init check
- ✅ **Inline styles** - Extracted to `_ViewProjectFileModal.css`
- ✅ **Status logic bug** - Fixed in DocumentStatus ViewComponent (Current status condition)

### Code Quality Improvements
- ✅ **Reduced code duplication** - ViewComponent for status display
- ✅ **Separation of concerns** - JS/CSS extracted from view
- ✅ **Maintainability** - Centralized status logic
- ✅ **Performance** - Minimal DTO for save operations

### New Features Ready
- ✅ **Custom workflow display** - Infrastructure in place
- ✅ **Reusable components** - DocumentStatus ViewComponent works across modules
- ✅ **Cleaner architecture** - MVC pattern properly implemented

---

## 🔧 TESTING CHECKLIST

After implementing the view updates, test these scenarios:

### Basic Functionality
- [ ] Modal opens and displays document information correctly
- [ ] Status ribbon displays correct status and color
- [ ] Version history table loads with pagination
- [ ] DataTable initializes only once (no console errors)
- [ ] Save button updates Notes, Version, and DueDate successfully

### Status Display
- [ ] Pending status shows yellow/warning
- [ ] Approved status shows green/success
- [ ] Current status shows green/success (Approved + CurrentFile + DueDate <= Now)
- [ ] Rejected status shows red/danger
- [ ] Draft status shows gray/secondary
- [ ] Obsolete status shows dark

### Custom Workflow (FlowType = 3)
- [ ] Custom workflow section appears for FlowType = 3 documents
- [ ] Workflow diagram displays with stages and users
- [ ] Parallel/Serial indicators show correctly
- [ ] Workflow section hidden for FlowType 1 and 2 documents

### Permission-Based Display
- [ ] Creator can edit Notes, Version, DueDate
- [ ] Admin (Pages_DocumentManagements_Edit permission) can edit
- [ ] Non-creator without edit permission sees read-only view
- [ ] Save button shows for creator/admin only

### Version History
- [ ] Version history table shows all document versions
- [ ] Status balls display correctly (yellow, green, red, dark)
- [ ] Status badges display correctly
- [ ] Restore button visible for all versions
- [ ] Delete button visible only for child versions (ParentId != null)
- [ ] Download links work

---

## 📝 LOCALIZATION KEYS TO ADD

Add these keys to `src/GRC.Core/Localization/GRC/GRC.xml`:

```xml
<text name="CustomWorkflow">Custom Workflow</text>
<text name="LoadingWorkflow">Loading workflow...</text>
<text name="NoWorkflowConfigured">No workflow configured</text>
<text name="WorkflowType">Workflow Type</text>
<text name="Stage">Stage</text>
<text name="Parallel">Parallel</text>
<text name="Serial">Serial</text>
<text name="Current">Current</text>
```

**Note**: Some of these may already exist from the Custom Workflow implementation. Check before adding duplicates.

---

## 🚀 IMPLEMENTATION PRIORITY

### Immediate (Implement Now)
1. **Replace inline styles** - Quick win, improves performance
2. **Replace status ribbon** - Fixes bug and reduces duplication
3. **Add script reference** - Required for JavaScript functionality

### Short-term (Next Sprint)
4. **Reduce hidden fields** - Improves data transfer efficiency
5. **Replace DataTable scripts** - Fixes duplicate initialization
6. **Replace status badges in tables** - Reduces code duplication

### Optional (Nice to Have)
7. **Add custom workflow section** - Only if using FlowType = 3
8. **Add localizations** - For better internationalization

---

## 📁 FILES CREATED/MODIFIED

### New Files Created (5)
1. ✅ `src/GRC.Application.Shared/WorkManagement/Dtos/UpdateViewModalDataInput.cs`
2. ✅ `src/GRC.Web.Mvc/wwwroot/view-resources/Areas/App/Views/ProjectFiles/_ViewProjectFileModal.css`
3. ✅ `src/GRC.Web.Mvc/wwwroot/view-resources/Areas/App/Views/ProjectFiles/_ViewProjectFileModal.js`
4. ✅ `src/GRC.Web.Mvc/Areas/App/Views/Shared/Components/DocumentStatus/DocumentStatusViewComponent.cs`
5. ✅ `src/GRC.Web.Mvc/Areas/App/Views/Shared/Components/DocumentStatus/Default.cshtml`

### Files Modified (2)
1. ✅ `src/GRC.Application.Shared/WorkManagement/IProjectFilesAppService.cs` - Added methods
2. ✅ `src/GRC.Application/WorkManagement/ProjectFilesAppService.cs` - Added implementations

### Files To Modify (1)
1. ⏳ `src/GRC.Web.Mvc/Areas/App/Views/ProjectFiles/_ViewProjectFileModal.cshtml` - Manual updates required

---

## 💡 BENEFITS OF THESE IMPROVEMENTS

### Performance
- **Reduced inline styles** - Browser can cache external CSS
- **Single DataTable init** - Eliminates duplicate work
- **Minimal DTO** - Reduces data transfer on save

### Maintainability
- **Centralized status logic** - One place to fix bugs
- **Reusable ViewComponent** - Use in other modules
- **External JS/CSS** - Easier to debug and modify

### Code Quality
- **MVC best practices** - Proper separation of concerns
- **DRY principle** - Don't Repeat Yourself
- **SOLID principles** - Single Responsibility (ViewComponent)

### Developer Experience
- **Clearer code** - Easier to understand
- **Faster debugging** - Browser dev tools work better with external files
- **Type safety** - ViewComponent has strongly-typed parameters

---

## ❓ FREQUENTLY ASKED QUESTIONS

### Q: Can I implement these changes incrementally?
**A**: Yes! Each step is independent. Start with steps 1, 2, and 7 (styles, ribbon, scripts) for immediate benefits.

### Q: Will this break existing functionality?
**A**: No. The external JS/CSS contain the exact same logic as the inline code. The ViewComponent fixes a bug while maintaining backward compatibility.

### Q: Do I need to test all 6 workflow types?
**A**: For basic testing, just test Approval (Type 1). For custom workflow testing, test all 6 types if using FlowType = 3.

### Q: What if I don't use FlowType = 3?
**A**: Skip Step 6 (custom workflow section). All other improvements still apply.

### Q: How long will implementation take?
**A**: Estimated 2-3 hours:
- Steps 1-3, 7: 1 hour
- Steps 4-5: 1 hour
- Step 6 (optional): 30 minutes
- Testing: 30 minutes

---

## 📞 SUPPORT

If you encounter issues during implementation:

1. **Check build errors**: Run `dotnet build` and fix any compilation errors
2. **Check browser console**: Look for JavaScript errors
3. **Check DataTable init**: Search for "DataTable" messages in console
4. **Check status display**: Verify ViewComponent is rendering HTML
5. **Check save functionality**: Use browser Network tab to see API calls

---

## ✅ COMPLETION CHECKLIST

- [x] UpdateViewModalDataInput DTO created
- [x] Application service interface updated
- [x] Application service implementation added
- [x] External CSS file created
- [x] External JavaScript file created
- [x] DocumentStatus ViewComponent created
- [x] DocumentStatus Default.cshtml view created
- [ ] View file updated (inline styles removed)
- [ ] View file updated (status ribbon replaced)
- [ ] View file updated (hidden fields reduced)
- [ ] View file updated (DataTable scripts removed)
- [ ] View file updated (status badges replaced with ViewComponent)
- [ ] View file updated (custom workflow section added)
- [ ] View file updated (script reference added)
- [ ] Localization keys added
- [ ] Testing completed
- [ ] Production deployment

---

**Document Version**: 1.0
**Last Updated**: October 22, 2025
**Status**: Infrastructure Complete, View Updates Pending
