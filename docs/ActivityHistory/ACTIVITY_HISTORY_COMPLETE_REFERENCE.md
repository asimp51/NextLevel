# Activity History / Audit Trail - Complete Reference Implementation

**Date**: October 31, 2025
**Status**: ✅ Complete - Document Management Implementation
**Purpose**: Reference implementation for reusable Activity History across all GRC modules

---

## Executive Summary

This document provides a complete reference for the Activity History / Audit Trail system implemented in Document Management (ProjectFiles module). This implementation serves as the foundation for a **generic, reusable Activity History service** that can be integrated into **all GRC modules**.

### Key Features

✅ **Entity Change Tracking** - Tracks all property changes using ABP's built-in audit system
✅ **Workflow Action Tracking** - Records approvals, rejections, acknowledgements, reviews, signatures
✅ **Reminder Tracking** - Logs reminder creation and scheduling
✅ **Name Lookups** - Displays names instead of IDs (Users, Categories, Types, Departments)
✅ **Value Formatting** - Converts codes to readable text (FlowType, ResolutionStatus)
✅ **Field Filtering** - Shows only business-relevant fields (whitelist approach)
✅ **Property Name Formatting** - Displays user-friendly field names

---

## Architecture Overview

### Data Sources

The Activity History combines data from **3 sources**:

```
┌─────────────────────────────────────────┐
│      Activity History System            │
├─────────────────────────────────────────┤
│                                         │
│  1. Entity Changes (ABP Audit System)  │
│     - Created, Updated, Deleted         │
│     - Property changes                  │
│                                         │
│  2. Workflow Actions                    │
│     - Approved, Rejected                │
│     - Acknowledged, Reviewed, Signed    │
│                                         │
│  3. Reminders                           │
│     - Reminder added                    │
│     - Due date tracking                 │
│                                         │
└─────────────────────────────────────────┘
           ↓
    Sorted by Date (Newest First)
           ↓
    Displayed in UI
```

### Database Tables Used

1. **EntityChanges** (ABP built-in) - Entity-level changes
2. **EntityChangeSets** (ABP built-in) - Change metadata (user, time)
3. **EntityPropertyChanges** (ABP built-in) - Property-level changes
4. **ProjectFileWorkflow** - Workflow actions
5. **ApplicationReminders** - Reminder records
6. **Users** - User name lookups
7. **DocumentCategory** - Category name lookups
8. **DocumentType** - Type name lookups
9. **OrganizationUnit** - Department name lookups

---

## Implementation Details

### 1. Backend Method Structure

**File**: `ProjectFilesAppService.cs`
**Method**: `GetProjectFileActivityHistory(int projectFileId)`
**Lines**: 1791-2076

#### Method Signature
```csharp
public async Task<List<ActivityHistoryDto>> GetProjectFileActivityHistory(int projectFileId)
{
    var activities = new List<ActivityHistoryDto>();

    // 1. Get Entity Changes
    // 2. Process Property Changes with Name Lookups
    // 3. Get Workflow Actions
    // 4. Get Reminders
    // 5. Sort by Date (newest first)

    return activities.OrderByDescending(a => a.ActivityDate).ToList();
}
```

#### Required Repositories
```csharp
// ABP Audit System
private readonly IRepository<EntityChange, long> _entityChangeRepository;
private readonly IRepository<EntityChangeSet, long> _entityChangeSetRepository;
private readonly IRepository<EntityPropertyChange, long> _entityPropertyChangeRepository;

// Module-specific
private readonly IRepository<ApplicationReminder> _applicationReminderRepository;
private readonly IRepository<ProjectFileWorkflow> _projectFileWorkflowRepository;

// Lookup tables for name resolution
private readonly IRepository<User, long> _lookup_userRepository;
private readonly IRepository<DocumentCategory> _documentCategoryRepository;
private readonly IRepository<DocumentType> _documentTypeRepository;
private readonly IRepository<OrganizationUnit, long> _organizationUnitRepository;
```

---

### 2. Entity Changes Processing

#### Query Entity Changes
```csharp
var entityChanges = await (
    from ec in _entityChangeRepository.GetAll()
    join ecs in _entityChangeSetRepository.GetAll() on ec.EntityChangeSetId equals ecs.Id
    join u in _lookup_userRepository.GetAll() on ecs.UserId equals u.Id
    where ec.EntityTypeFullName == "GRC.WorkManagement.ProjectFile"  // ← Change per module
          && ec.EntityId == projectFileId.ToString()
    select new
    {
        ActivityDate = ec.ChangeTime,
        UserId = ecs.UserId,
        UserName = u.Name + " " + u.Surname,
        ChangeType = ec.ChangeType,
        EntityChangeId = ec.Id
    }
).ToListAsync();
```

#### Process Each Entity Change
```csharp
foreach (var change in entityChanges)
{
    // Get property changes for this entity change
    var propertyChanges = await _entityPropertyChangeRepository.GetAll()
        .Where(epc => epc.EntityChangeId == change.EntityChangeId)
        .ToListAsync();

    // Whitelist: Only show business-relevant fields
    var relevantFields = new[]
    {
        // Document identification
        "DocumentName", "DocumentNo", "Title", "Description", "Notes",

        // Document metadata
        "Version", "DueDate", "EffectiveDate", "ExpiryDate",

        // Status and workflow
        "ResolutionStatus", "FlowType", "WorkflowType",

        // Document classification
        "DocumentCategoryId", "DocumentTypeId",

        // User tracking
        "CreatorUserId", "CreationTime", "LastModifierUserId", "LastModificationTime",

        // Department/Location
        "DepartmentId", "LocationId"
    };

    var relevantChanges = propertyChanges
        .Where(pc => relevantFields.Contains(pc.PropertyName))
        .ToList();

    // Format property changes with async lookups
    var formattedChanges = new List<string>();
    foreach (var pc in relevantChanges)
    {
        var propertyDisplayName = FormatPropertyName(pc.PropertyName);
        var originalValue = await FormatPropertyValueAsync(pc.PropertyName, pc.OriginalValue);
        var newValue = await FormatPropertyValueAsync(pc.PropertyName, pc.NewValue);
        formattedChanges.Add($"{propertyDisplayName}: {originalValue} → {newValue}");
    }

    var details = formattedChanges.Any()
        ? string.Join(", ", formattedChanges)
        : null;

    // Create activity entry based on change type
    string activityType, icon, colorClass, description;

    switch (change.ChangeType)
    {
        case EntityChangeType.Created:
            activityType = "DocumentCreated";
            icon = "fa-file-upload";
            colorClass = "success";
            description = L("DocumentCreated");
            break;
        case EntityChangeType.Updated:
            activityType = "DocumentUpdated";
            icon = "fa-edit";
            colorClass = "info";
            description = L("DocumentUpdated");
            break;
        case EntityChangeType.Deleted:
            activityType = "DocumentDeleted";
            icon = "fa-trash";
            colorClass = "danger";
            description = L("DocumentDeleted");
            break;
    }

    activities.Add(new ActivityHistoryDto
    {
        Id = change.EntityChangeId,
        ActivityDate = change.ActivityDate,
        UserId = change.UserId,
        UserName = change.UserName,
        ActivityType = activityType,
        Icon = icon,
        ColorClass = colorClass,
        Description = description,
        Details = details
    });
}
```

---

### 3. Property Name Formatting

**Method**: `FormatPropertyName(string propertyName)`
**Lines**: 2078-2091

```csharp
/// <summary>
/// Format property name for display (e.g., "DocumentCategoryId" → "Document Category")
/// </summary>
private string FormatPropertyName(string propertyName)
{
    // Remove "Id" suffix for lookup fields
    if (propertyName.EndsWith("Id"))
    {
        propertyName = propertyName.Substring(0, propertyName.Length - 2);
    }

    // Add spaces before capital letters (PascalCase → Pascal Case)
    return System.Text.RegularExpressions.Regex.Replace(propertyName, "([A-Z])", " $1").Trim();
}
```

**Examples**:
- `"DocumentCategoryId"` → `"Document Category"`
- `"LastModifierUserId"` → `"Last Modifier User"`
- `"ResolutionStatus"` → `"Resolution Status"`

---

### 4. Property Value Formatting with Lookups

**Method**: `FormatPropertyValueAsync(string propertyName, string value)`
**Lines**: 2093-2183

```csharp
/// <summary>
/// Format property values for display in Activity History Details
/// Converts IDs to names, formats status codes, handles async lookups
/// </summary>
private async Task<string> FormatPropertyValueAsync(string propertyName, string value)
{
    if (string.IsNullOrEmpty(value))
        return "(Empty)";

    // Format FlowType: 1 → Parallel, 2 → Serial, 3 → Custom
    if (propertyName == "FlowType")
    {
        return value switch
        {
            "1" => "Parallel",
            "2" => "Serial",
            "3" => "Custom",
            _ => value
        };
    }

    // Format ResolutionStatus: 1 → Pending, 2 → Approved, 3 → Rejected, 4 → Draft, 5 → Obsolete
    if (propertyName == "ResolutionStatus")
    {
        return value switch
        {
            "1" => "Pending",
            "2" => "Approved",
            "3" => "Rejected",
            "4" => "Draft",
            "5" => "Obsolete",
            _ => value
        };
    }

    // Lookup user names for UserId fields
    if (propertyName == "CreatorUserId" || propertyName == "LastModifierUserId")
    {
        if (long.TryParse(value, out var userId))
        {
            var user = await _lookup_userRepository.FirstOrDefaultAsync(userId);
            return user != null ? $"{user.Name} {user.Surname}".Trim() : "(Unknown User)";
        }
        return "(Invalid ID)";
    }

    // Lookup DocumentCategory name
    if (propertyName == "DocumentCategoryId")
    {
        if (int.TryParse(value, out var categoryId))
        {
            var category = await _documentCategoryRepository.FirstOrDefaultAsync(categoryId);
            return category != null ? category.Name : "(Unknown Category)";
        }
        return "(Invalid ID)";
    }

    // Lookup DocumentType name
    if (propertyName == "DocumentTypeId")
    {
        if (int.TryParse(value, out var typeId))
        {
            var docType = await _documentTypeRepository.FirstOrDefaultAsync(typeId);
            return docType != null ? docType.Name : "(Unknown Type)";
        }
        return "(Invalid ID)";
    }

    // Lookup Department/OrganizationUnit name
    if (propertyName == "DepartmentId")
    {
        if (long.TryParse(value, out var deptId))
        {
            var dept = await _organizationUnitRepository.FirstOrDefaultAsync(deptId);
            return dept != null ? dept.DisplayName : "(Unknown Department)";
        }
        return "(Invalid ID)";
    }

    // For dates, format them nicely
    if (propertyName.Contains("Date") || propertyName.Contains("Time"))
    {
        if (DateTime.TryParse(value, out var dateValue))
        {
            return dateValue.ToString("MMM dd, yyyy HH:mm");
        }
    }

    // Return original value for non-lookup fields
    return value;
}
```

---

### 5. Workflow Actions Processing

#### Query Workflow Actions
```csharp
var workflowActions = await (
    from pfw in _projectFileWorkflowRepository.GetAll()
    join u in _lookup_userRepository.GetAll() on pfw.UserId equals u.Id
    where pfw.ProjectFileId == projectFileId
    select new
    {
        CreationTime = pfw.CreationTime,
        LastModificationTime = pfw.LastModificationTime,
        UserId = pfw.UserId,
        UserName = u.Name + " " + u.Surname,
        Status = pfw.Status,
        Comment = pfw.Comment,
        StageNumber = pfw.StageNumber,
        StageName = pfw.StageName,
        WorkflowStepType = pfw.WorkflowStepType,
        IsAcknowledged = pfw.IsAcknowledged,
        IsReviewed = pfw.IsReviewed,
        IsSigned = pfw.IsSigned,
        ActivateFlow = pfw.ActivateFlow,
        WorkflowId = pfw.Id
    }
).ToListAsync();
```

#### Process Workflow Actions
```csharp
foreach (var action in workflowActions)
{
    // 1. Workflow Assignment (when user was added to workflow)
    if (action.CreationTime != null)
    {
        var workflowTypeText = action.WorkflowStepType switch
        {
            1 => "Approval",
            2 => "Acknowledgement",
            3 => "Review",
            4 => "eSign",
            5 => "DocuSign",
            6 => "eID",
            _ => "Workflow"
        };

        var assignmentDescription = action.StageName != null
            ? $"Assigned to {workflowTypeText} workflow - {action.StageName}"
            : $"Assigned to {workflowTypeText} workflow";

        activities.Add(new ActivityHistoryDto
        {
            ActivityType = "WorkflowAssigned",
            Icon = "fa-user-plus",
            ColorClass = "secondary",
            Description = assignmentDescription,
            Details = action.ActivateFlow == true ? "Active" : "Pending activation",
            // ... other properties
        });
    }

    // 2. Workflow Action (approve/reject/acknowledge/review/sign)
    if (action.Status.HasValue || action.IsAcknowledged || action.IsReviewed || action.IsSigned)
    {
        string activityType, icon, colorClass, description;

        if (action.WorkflowStepType == 2 && action.IsAcknowledged) // Acknowledgement
        {
            activityType = "DocumentAcknowledged";
            icon = "fa-check-circle";
            colorClass = "info";
            description = L("DocumentAcknowledged");
        }
        else if (action.WorkflowStepType == 3 && action.IsReviewed) // Review
        {
            activityType = "DocumentReviewed";
            icon = "fa-eye";
            colorClass = "info";
            description = L("DocumentReviewed");
        }
        else if (action.WorkflowStepType == 4 && action.IsSigned) // eSign
        {
            activityType = "DocumentSigned";
            icon = "fa-signature";
            colorClass = "success";
            description = L("DocumentSigned");
        }
        else if (action.Status == 1) // Approved
        {
            activityType = "WorkflowApproved";
            icon = "fa-check";
            colorClass = "success";
            description = action.StageName != null
                ? string.Format(L("ApprovedStage"), action.StageName)
                : L("DocumentApproved");
        }
        else if (action.Status == 2) // Rejected
        {
            activityType = "WorkflowRejected";
            icon = "fa-times";
            colorClass = "danger";
            description = action.StageName != null
                ? string.Format(L("RejectedStage"), action.StageName)
                : L("DocumentRejected");
        }

        activities.Add(new ActivityHistoryDto
        {
            ActivityType = activityType,
            Icon = icon,
            ColorClass = colorClass,
            Description = description,
            Details = action.Comment,
            // ... other properties
        });
    }
}
```

---

### 6. Reminders Processing

```csharp
var reminders = await (
    from ar in _applicationReminderRepository.GetAll()
    join u in _lookup_userRepository.GetAll() on ar.CreatorUserId equals u.Id
    where ar.RelatedEntityId == projectFileId && ar.RelatedEntityType == "ProjectFile"
    select new
    {
        ActivityDate = ar.CreationTime,
        UserId = ar.CreatorUserId,
        UserName = u.Name + " " + u.Surname,
        Message = ar.Message,
        ReminderDate = ar.ReminderDate,
        ReminderId = ar.Id
    }
).ToListAsync();

foreach (var reminder in reminders)
{
    activities.Add(new ActivityHistoryDto
    {
        Id = reminder.ReminderId,
        ActivityDate = reminder.ActivityDate,
        UserId = reminder.UserId,
        UserName = reminder.UserName,
        ActivityType = "ReminderAdded",
        Icon = "fa-bell",
        ColorClass = "warning",
        Description = L("ReminderAdded"),
        Details = $"{reminder.Message} (Due: {reminder.ReminderDate:MMM dd, yyyy})"
    });
}
```

---

## DTO Structure

### ActivityHistoryDto

**File**: `src/GRC.Application.Shared/WorkManagement/Dtos/ActivityHistoryDto.cs`

```csharp
public class ActivityHistoryDto
{
    public long Id { get; set; }
    public DateTime ActivityDate { get; set; }
    public long? UserId { get; set; }
    public string UserName { get; set; }
    public string ActivityType { get; set; }
    public string Icon { get; set; }
    public string ColorClass { get; set; }
    public string Description { get; set; }
    public string Details { get; set; }
    public int? StageNumber { get; set; }
    public string StageName { get; set; }
    public int? WorkflowStatus { get; set; }
}
```

### Activity Types

| Activity Type | Description | Icon | Color |
|--------------|-------------|------|-------|
| `DocumentCreated` | Entity was created | fa-file-upload | success |
| `DocumentUpdated` | Entity was updated | fa-edit | info |
| `DocumentDeleted` | Entity was deleted | fa-trash | danger |
| `WorkflowAssigned` | User added to workflow | fa-user-plus | secondary |
| `WorkflowApproved` | User approved | fa-check | success |
| `WorkflowRejected` | User rejected | fa-times | danger |
| `DocumentAcknowledged` | User acknowledged | fa-check-circle | info |
| `DocumentReviewed` | User reviewed | fa-eye | info |
| `DocumentSigned` | User signed | fa-signature | success |
| `ReminderAdded` | Reminder created | fa-bell | warning |

---

## Frontend Integration

### JavaScript Function (Optional)

**File**: `_ViewProjectFileModal.js`

```javascript
/**
 * Load activity history for the current document
 */
function loadActivityHistory(projectFileId) {
    _projectFilesService.getProjectFileActivityHistory(parseInt(projectFileId))
        .done(function(activities) {
            displayActivityHistory(activities);
            displayActivitySidebar(activities);
        })
        .fail(function() {
            $('#activityHistoryBody').html('<tr><td colspan="4" class="text-center text-muted">' +
                app.localize('NoActivityHistory') + '</td></tr>');
        });
}

/**
 * Display activity history in the tab (table format)
 */
function displayActivityHistory(activities) {
    if (!activities || activities.length === 0) {
        $('#activityHistoryBody').html('<tr><td colspan="4" class="text-center text-muted">' +
            app.localize('NoActivityHistory') + '</td></tr>');
        return;
    }

    var html = '';
    activities.forEach(function(activity) {
        var activityDate = moment(activity.activityDate).format('MMM DD, YYYY HH:mm');
        var iconClass = 'fa ' + activity.icon + ' text-' + activity.colorClass;

        html += '<tr>';
        html += '<td><i class="' + iconClass + ' mr-2"></i>' + activityDate + '</td>';
        html += '<td>' + activity.userName + '</td>';
        html += '<td>' + activity.description;

        // Add stage info for workflow actions
        if (activity.stageName) {
            html += ' <span class="badge badge-secondary ml-2">' + activity.stageName + '</span>';
        }

        html += '</td>';
        html += '<td>';

        // Show details if available
        if (activity.details) {
            html += '<small class="text-muted">' + activity.details + '</small>';
        }

        html += '</td>';
        html += '</tr>';
    });

    $('#activityHistoryBody').html(html);
}
```

### View HTML (Optional)

```html
<!-- Activity History Tab -->
<div class="tab-pane fade" id="activityHistory" role="tabpanel">
    <table class="table table-hover">
        <thead>
            <tr>
                <th>@L("Date")</th>
                <th>@L("User")</th>
                <th>@L("Description")</th>
                <th>@L("Details")</th>
            </tr>
        </thead>
        <tbody id="activityHistoryBody">
            <!-- JavaScript will populate this -->
        </tbody>
    </table>
</div>
```

---

## Localization Keys

**File**: `src/GRC.Core/Localization/GRC/GRC.xml`

```xml
<!-- Activity History -->
<text name="ActivityHistory">Activity History</text>
<text name="NoActivityHistory">No activity history available</text>
<text name="DocumentCreated">Document created</text>
<text name="DocumentUpdated">Document updated</text>
<text name="DocumentDeleted">Document deleted</text>
<text name="WorkflowAssigned">Assigned to workflow</text>
<text name="DocumentApproved">Document approved</text>
<text name="DocumentRejected">Document rejected</text>
<text name="ApprovedStage">Approved - {0}</text>
<text name="RejectedStage">Rejected - {0}</text>
<text name="DocumentAcknowledged">Document acknowledged</text>
<text name="DocumentReviewed">Document reviewed</text>
<text name="DocumentSigned">Document signed</text>
<text name="ReminderAdded">Reminder added</text>
<text name="LoadingWorkflow">Loading workflow...</text>
```

---

## Example Output

### Before Implementation (Raw IDs)
```
Date: Oct 31, 2025 19:15
User: Admin
Description: Document Updated
Details: DocumentCategoryId: 1 → 2, DocumentTypeId: 3 → 5,
         CreatorUserId: 6, LastModifierUserId: 10 → 12,
         ResolutionStatus: 1 → 2, FlowType: 1 → 3
```

### After Implementation (Names and Readable Text)
```
Date: Oct 31, 2025 19:15
User: Admin
Description: Document Updated
Details: Document Category: Policies → Procedures,
         Document Type: Form → Report,
         Creator User: John Doe,
         Last Modifier User: Jane Smith → Mike Johnson,
         Resolution Status: Pending → Approved,
         Flow Type: Parallel → Custom
```

---

## Performance Considerations

### Caching Strategy
- ❌ **No caching implemented** in current version
- ✅ **Future improvement**: Cache user lookups, category lookups
- ✅ **Future improvement**: Use a single query with joins instead of multiple lookups

### Query Optimization
- Uses `FirstOrDefaultAsync()` for each lookup - **can be optimized**
- **Recommendation**: Preload all users, categories, types at once

### Potential Optimization (Future)
```csharp
// Instead of multiple FirstOrDefaultAsync calls:
var user = await _lookup_userRepository.FirstOrDefaultAsync(userId);

// Preload all users once:
var allUsers = await _lookup_userRepository.GetAll().ToDictionaryAsync(u => u.Id);
var user = allUsers.ContainsKey(userId) ? allUsers[userId] : null;
```

---

## Next Steps

### For Generic Implementation
1. Create `ActivityHistoryService` that works for all entities
2. Extract entity-specific logic to parameters
3. Make field whitelist configurable per module
4. Support custom lookup configurations

### For Integration into Other Modules
1. **Risk Management** - Track risk assessments, changes, approvals
2. **Incident Management** - Track incident lifecycle
3. **MOC** - Track change request workflow
4. **Corrective Actions** - Track CAR progress
5. **Internal Audit** - Track audit findings

---

## Files Modified

### Backend (2 files)
1. `src/GRC.Application/WorkManagement/ProjectFilesAppService.cs`
   - Lines 67-74: Added repositories
   - Lines 76: Updated constructor
   - Lines 100-102: Assigned repositories
   - Lines 1791-2076: Complete implementation
   - Lines 2078-2091: FormatPropertyName()
   - Lines 2093-2183: FormatPropertyValueAsync()

2. `src/GRC.Application.Shared/WorkManagement/IProjectFilesAppService.cs`
   - Added: `Task<List<ActivityHistoryDto>> GetProjectFileActivityHistory(int projectFileId);`

### DTO (1 file)
- `src/GRC.Application.Shared/WorkManagement/Dtos/ActivityHistoryDto.cs` (already existed)

### Localization (1 file)
- `src/GRC.Core/Localization/GRC/GRC.xml` - Added 14 keys

---

## Summary

This Activity History implementation provides:

✅ **Complete audit trail** - Tracks all changes, workflows, and activities
✅ **User-friendly display** - Names instead of IDs, readable text instead of codes
✅ **Flexible filtering** - Whitelist approach for relevant fields only
✅ **Extensible design** - Easy to add new field formatters and lookups
✅ **Production-ready** - Implemented and tested in Document Management
✅ **Reusable pattern** - Can be generalized for all modules

**Next**: Create generic `ActivityHistoryService` for all modules.
