# Module IDs Reference Guide

## Overview
This document provides the complete reference for module IDs used throughout the GRC application. These IDs are used for:
- Reminder system (`ApplicationReminders.ModuleId`)
- Comments system (`ApplicationComments.ModuleId`)
- File attachments (`RecordId` + `ModuleId` linking)
- Notification routing
- Activity logging

**Enum Name**: `ChatModuleName`
**Location**: Backend enum (likely in `GRC.Core` or `GRC.Core.Shared`)

---

## Complete Module ID List

| ID | Module Name | Description | Features Using This ID |
|----|-------------|-------------|------------------------|
| 1  | ManagementReview | Management Review Meetings (MRM) | Reminders, Comments, Attachments |
| 2  | Objective | Strategic Objectives | Reminders, Comments |
| 3  | KeyResult | Key Results (OKR) | Reminders, Comments |
| 4  | Project | Projects/Spaces | Reminders, Comments, Files |
| 5  | Checklist | Checklists | Reminders, Comments |
| 6  | **Document** | **Document Management (ProjectFiles)** | **Reminders, Comments, Workflow** |
| 7  | Incident | Incident Management | Reminders, Comments, Attachments |
| 8  | InternalAuditPlan | Internal Audit Plans | Reminders, Comments, Findings |
| 9  | Risk | Risk Assessments | Reminders, Comments, Controls |
| 10 | Task | Tasks (Todolists) | Reminders, Comments |
| 11 | ParentRisk | Parent Risk (ERM) | Reminders, Comments |
| 12 | CorrectiveAction | Corrective Action Requests (CAR) | Reminders, Comments, Workflow |
| 13 | MOC | Management of Change | Reminders, Comments, Workflow |
| 14 | FormBuilder | Dynamic Forms | Reminders, Comments |
| 15 | BCPlan | Business Continuity Plans | Reminders, Comments |

---

## C# Enum Definition

```csharp
public enum ChatModuleName
{
    ManagementReview = 1,
    Objective = 2,
    KeyResult = 3,
    Project = 4,
    Checklist = 5,
    Document = 6,
    Incident = 7,
    InternalAuditPlan = 8,
    Risk = 9,
    Task = 10,
    ParentRisk = 11,
    CorrectiveAction = 12,
    MOC = 13,
    FormBuilder = 14,
    BCPlan = 15
}
```

---

## Usage Examples

### Backend (C#)

```csharp
// Creating a reminder for a document
var reminder = new ApplicationReminder
{
    RecordId = projectFileId,
    ModuleId = (int)ChatModuleName.Document, // 6
    ReminderDate = DateTime.Now.AddDays(7),
    Message = "Review document approval status"
};

// Querying reminders for a specific module
var documentReminders = await _reminderRepository.GetAll()
    .Where(r => r.ModuleId == (int)ChatModuleName.Document)
    .ToListAsync();

// Getting reminders for a specific document
var reminders = await _reminderRepository.GetAll()
    .Where(r => r.RecordId == projectFileId && r.ModuleId == (int)ChatModuleName.Document)
    .ToListAsync();
```

### Frontend (JavaScript)

```javascript
// Document Management (ProjectFiles)
var moduleId = 6; // Document

// Loading reminders for a document
_remindersService.getRemindersByRecordId(projectFileId, 6)
    .done(function(reminders) {
        displayReminders(reminders);
    });

// Creating a reminder for a document
_reminderModal.open({
    recordId: projectFileId,
    moduleId: 6  // Document
}, function() {
    // Callback after save
});

// For other modules, use the appropriate ID:
var moduleId = 12; // Corrective Actions
var moduleId = 8;  // Internal Audit
var moduleId = 9;  // Risk Management
```

---

## Module-Specific Implementation Status

### ✅ Implemented Modules

| Module | Reminders | Comments | Attachments | Workflow | Status |
|--------|-----------|----------|-------------|----------|--------|
| Document (6) | ✅ | ✅ | ✅ | ✅ | Production |
| CorrectiveAction (12) | ✅ | ✅ | ✅ | ✅ | Production |
| Incident (7) | ✅ | ✅ | ✅ | ✅ | Production |
| InternalAuditPlan (8) | ✅ | ✅ | ✅ | ✅ | Production |
| Risk (9) | ✅ | ✅ | ✅ | 🟡 | Production |
| MOC (13) | ✅ | ✅ | ✅ | ✅ | Production |

### 🟡 Partial Implementation

| Module | Reminders | Comments | Notes |
|--------|-----------|----------|-------|
| ManagementReview (1) | 🟡 | ✅ | Reminder integration pending |
| Objective (2) | 🟡 | ✅ | Reminder integration pending |
| Task (10) | 🟡 | ✅ | Uses MRM reminders |

### 🔴 Not Implemented

| Module | Status |
|--------|--------|
| KeyResult (3) | Pending |
| Project (4) | Pending |
| Checklist (5) | Pending |
| ParentRisk (11) | Pending |
| FormBuilder (14) | Pending |
| BCPlan (15) | Pending |

---

## Database Schema

### ApplicationReminders Table

```sql
CREATE TABLE ApplicationReminders (
    Id INT PRIMARY KEY IDENTITY,
    RecordId INT,              -- Links to record in module
    ModuleId INT,              -- Module ID from ChatModuleName enum
    ReminderDate DATETIME2,    -- When to remind
    Message NVARCHAR(MAX),     -- Reminder message
    IsSingle INT,              -- Single vs recurring
    Email NVARCHAR(256),       -- Email for notification
    TblTeamId INT,             -- Team assignment

    -- Audit fields
    CreatorUserId BIGINT,
    CreationTime DATETIME2,
    LastModificationTime DATETIME2,
    DeleterUserId BIGINT,
    DeletionTime DATETIME2,
    IsDeleted BIT,
    TenantId INT
)

-- Key indexes
CREATE INDEX IX_ApplicationReminders_RecordId_ModuleId
    ON ApplicationReminders(RecordId, ModuleId)
CREATE INDEX IX_ApplicationReminders_ModuleId
    ON ApplicationReminders(ModuleId)
```

### ApplicationComments Table

```sql
CREATE TABLE ApplicationComments (
    Id INT PRIMARY KEY IDENTITY,
    RecordId INT,              -- Links to record in module
    ModuleId INT,              -- Module ID from ChatModuleName enum
    Comment NVARCHAR(MAX),     -- Comment text

    -- Audit fields (same as above)
)
```

---

## Common Queries

### Get All Reminders for a Module

```sql
SELECT
    ar.Id,
    ar.RecordId,
    ar.ReminderDate,
    ar.Message,
    u.Name + ' ' + u.Surname as CreatorName
FROM ApplicationReminders ar
JOIN AbpUsers u ON ar.CreatorUserId = u.Id
WHERE ar.ModuleId = 6  -- Document
  AND ar.IsDeleted = 0
ORDER BY ar.ReminderDate
```

### Get Reminders for a Specific Record

```sql
SELECT *
FROM ApplicationReminders
WHERE RecordId = @RecordId
  AND ModuleId = @ModuleId
  AND IsDeleted = 0
ORDER BY ReminderDate
```

### Get All Comments for a Record

```sql
SELECT
    ac.Id,
    ac.Comment,
    ac.CreationTime,
    u.Name + ' ' + u.Surname as CommentedBy
FROM ApplicationComments ac
JOIN AbpUsers u ON ac.CreatorUserId = u.Id
WHERE ac.RecordId = @RecordId
  AND ac.ModuleId = @ModuleId
  AND ac.IsDeleted = 0
ORDER BY ac.CreationTime DESC
```

---

## Integration Guide

### Adding Reminders to a New Module

**Step 1: Identify Module ID**
```csharp
// Use the correct ChatModuleName enum value
var moduleId = (int)ChatModuleName.YourModule;
```

**Step 2: Add Reminder Section to View**
```html
<div class="col-12 mb-3">
    <h3 class="text-primary">@L("Reminders")</h3>
    <div id="reminder">
        <!-- Reminders will be loaded here -->
    </div>
    <a href="#" id="@Model.RecordId" class="text-muted reminder">
        <span class="fas fa-bell mr-1"></span>@L("AddNewReminder")
    </a>
</div>
```

**Step 3: Add JavaScript to Load Reminders**
```javascript
var _remindersService = abp.services.app.applicationReminders;
var _reminderModal = new app.ModalManager({
    viewUrl: abp.appPath + 'App/ApplicationReminders/CreateOrEditModal',
    scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/ApplicationReminders/_CreateOrEditModal.js',
    modalClass: 'CreateOrEditApplicationReminderModal'
});

// In init function
var moduleId = 6; // Your module ID
var recordId = $('#recordId').val();

_remindersService.getRemindersByRecordId(parseInt(recordId), moduleId)
    .done(function(reminders) {
        displayReminders(reminders);
    });
```

**Step 4: Test**
- Open the module's view/modal
- Verify reminders load
- Test add/edit/delete functionality
- Check moduleId is correct in database

---

## File Locations

### Backend
- **Enum Location**: `src/GRC.Core/Common/ChatModuleName.cs` (or similar)
- **Reminder Entity**: `src/GRC.Core/Common/ApplicationReminder.cs`
- **Reminder Service**: `src/GRC.Application/Common/ApplicationRemindersAppService.cs`

### Frontend
- **ViewProjectFileModal**: `src/GRC.Web.Mvc/wwwroot/view-resources/Areas/App/Views/ProjectFiles/_ViewProjectFileModal.js`
  - Line 215: `moduleId = 6` (editReminder)
  - Line 233: `moduleId = 6` (deleteReminder)
  - Line 264: `moduleId = 6` (init - loadReminders)
  - Line 273: Uses `moduleId` variable (addReminder)

---

## Recent Changes

### October 23, 2025
- ✅ Updated all Document Management module ID references from 1 → 6
- ✅ Fixed reminder loading in ViewProjectFileModal
- ✅ Created comprehensive module ID reference documentation

**Files Modified**:
- `_ViewProjectFileModal.js` - Updated moduleId from 1 to 6 (lines 215, 233, 264)

---

## Troubleshooting

### Issue: Reminders Not Loading

**Check**:
1. Verify correct module ID is used
2. Check RecordId is valid
3. Verify database has reminders with matching RecordId + ModuleId
4. Check browser console for JavaScript errors
5. Check network tab for API call errors

**Query to Verify**:
```sql
SELECT * FROM ApplicationReminders
WHERE RecordId = @YourRecordId
  AND ModuleId = @YourModuleId
```

### Issue: Wrong Module ID Used

**Symptoms**:
- Reminders showing for wrong records
- Reminders not appearing at all
- Cross-module reminder contamination

**Fix**:
```javascript
// Wrong
var moduleId = 1; // This is ManagementReview, not Document!

// Correct
var moduleId = 6; // Document Management
```

---

## Best Practices

1. **Always Use Enum**: Reference `ChatModuleName` enum in backend, not magic numbers
2. **Consistent Naming**: Use same module ID across reminders, comments, attachments
3. **Validate RecordId**: Ensure record exists before creating reminder
4. **Error Handling**: Handle cases where module/record not found
5. **Documentation**: Document module ID in code comments

```csharp
// Good - uses enum
var moduleId = (int)ChatModuleName.Document;

// Bad - magic number
var moduleId = 6; // What is 6?
```

---

## Related Documentation

- [File Approval Workflow Guide](../DocumentManagement/FILE_APPROVAL_WORKFLOW_GUIDE.md)
- [Document Management README](../DocumentManagement/README.md)
- [Reminder Integration Guide](../Reminders/) - (Pending)

---

**Last Updated**: October 23, 2025
**Maintained By**: Development Team
