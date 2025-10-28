# ASP.NET Zero Audit Logging System - Complete Guide

## ✅ Confirmed: ASP.NET Zero Has Built-In Audit Logging!

Yes, you are absolutely correct! ASP.NET Zero (ABP Framework) has a comprehensive built-in audit logging system that we can use for Activity History.

**Status**: ✅ **Already Exists - No need to create custom tables!**

---

## Overview

ASP.NET Zero provides **4 database tables** for complete audit tracking:

| Table | Purpose | Use Case |
|-------|---------|----------|
| **AbpAuditLogs** | Method-level auditing | Track Create, Update, Delete method calls |
| **AbpEntityChanges** | Entity-level changes | Track when entities are Created/Updated/Deleted |
| **AbpEntityPropertyChanges** | Property-level changes | Track which specific fields changed |
| **AbpEntityChangeSets** | Change grouping | Group related changes together |

---

## Database Tables Structure

### 1. AbpAuditLogs Table

**Purpose**: Tracks all service method calls

**Key Fields**:
```sql
CREATE TABLE AbpAuditLogs (
    Id BIGINT PRIMARY KEY,
    UserId BIGINT,                 -- Who performed the action
    ServiceName NVARCHAR(256),     -- e.g., "ProjectFilesAppService"
    MethodName NVARCHAR(256),      -- e.g., "Create", "Update", "Delete"
    Parameters NVARCHAR(MAX),      -- JSON parameters passed
    ExecutionTime DATETIME2,       -- When it happened
    ExecutionDuration INT,         -- How long it took (ms)
    ClientIpAddress NVARCHAR(64),
    ClientName NVARCHAR(128),
    BrowserInfo NVARCHAR(512),
    Exception NVARCHAR(MAX),       -- If method failed
    CustomData NVARCHAR(MAX),      -- Additional data
    TenantId INT
)
```

**Example Records**:
```sql
ServiceName: GRC.WorkManagement.ProjectFilesAppService
MethodName: Create
Parameters: {"Id":123, "DocumentName":"Policy 2025.pdf"}
ExecutionTime: 2025-10-23 14:30:00
UserId: 15
```

---

### 2. AbpEntityChanges Table

**Purpose**: Tracks entity-level changes (CRUD operations)

**Key Fields**:
```sql
CREATE TABLE AbpEntityChanges (
    Id BIGINT PRIMARY KEY,
    ChangeTime DATETIME2,              -- When change occurred
    ChangeType TINYINT,                -- 0=Created, 1=Updated, 2=Deleted
    EntityChangeSetId BIGINT,          -- Links to ChangeSet
    EntityId NVARCHAR(48),             -- ID of the entity (e.g., "123")
    EntityTypeFullName NVARCHAR(192),  -- e.g., "GRC.WorkManagement.ProjectFile"
    TenantId INT
)
```

**ChangeType Enum**:
- `0` = **Created**
- `1` = **Updated**
- `2` = **Deleted**

**Example Records**:
```sql
EntityTypeFullName: GRC.WorkManagement.ProjectFile
EntityId: 123
ChangeType: 0  -- Created
ChangeTime: 2025-10-23 14:30:00
```

---

### 3. AbpEntityPropertyChanges Table

**Purpose**: Tracks individual property/field changes

**Key Fields**:
```sql
CREATE TABLE AbpEntityPropertyChanges (
    Id BIGINT PRIMARY KEY,
    EntityChangeId BIGINT,        -- Links to EntityChange
    NewValue NVARCHAR(512),       -- New value after change
    OriginalValue NVARCHAR(512),  -- Old value before change
    PropertyName NVARCHAR(96),    -- Field name (e.g., "DocumentName", "Status")
    PropertyTypeFullName NVARCHAR(192),
    TenantId INT
)
```

**Example Records**:
```sql
PropertyName: ResolutionStatus
OriginalValue: 1  -- Pending
NewValue: 2       -- Approved
```

---

### 4. AbpEntityChangeSets Table

**Purpose**: Groups related changes together

**Key Fields**:
```sql
CREATE TABLE AbpEntityChangeSets (
    Id BIGINT PRIMARY KEY,
    BrowserInfo NVARCHAR(512),
    ClientIpAddress NVARCHAR(64),
    ClientName NVARCHAR(128),
    CreationTime DATETIME2,
    ExtensionData NVARCHAR(MAX),
    ImpersonatorTenantId INT,
    ImpersonatorUserId BIGINT,
    Reason NVARCHAR(256),
    TenantId INT,
    UserId BIGINT                 -- Who made the changes
)
```

---

## Existing Backend Services

### ✅ Already Implemented!

**File**: `src/GRC.Application/Auditing/AuditLogAppService.cs`

**Available Methods**:

#### 1. GetAuditLogs() - Method Call Logs
```csharp
Task<PagedResultDto<AuditLogListDto>> GetAuditLogs(GetAuditLogsInput input)
```
**Returns**: All service method calls (Create, Update, Delete, etc.)

#### 2. GetEntityChanges() - Entity Change Logs
```csharp
Task<PagedResultDto<EntityChangeListDto>> GetEntityChanges(GetEntityChangeInput input)
```
**Returns**: All entity changes (Created, Updated, Deleted)

#### 3. GetEntityTypeChanges() - Specific Entity History
```csharp
Task<PagedResultDto<EntityChangeListDto>> GetEntityTypeChanges(GetEntityTypeChangeInput input)
```
**Returns**: All changes for a specific entity instance
**Example**: All changes for ProjectFile with Id = 123

---

## How to Use for Activity History

### Query 1: Get All Changes for a ProjectFile

```csharp
// Backend method
public async Task<List<ActivityHistoryDto>> GetProjectFileActivityHistory(int projectFileId)
{
    var activities = new List<ActivityHistoryDto>();

    // 1. Get Entity Changes (Created, Updated, Deleted)
    var entityChanges = await (
        from ec in _entityChangeRepository.GetAll()
        join ecs in _entityChangeSetRepository.GetAll() on ec.EntityChangeSetId equals ecs.Id
        join u in _userRepository.GetAll() on ecs.UserId equals u.Id
        where ec.EntityTypeFullName == "GRC.WorkManagement.ProjectFile"
              && ec.EntityId == projectFileId.ToString()
        orderby ec.ChangeTime descending
        select new
        {
            ChangeTime = ec.ChangeTime,
            ChangeType = ec.ChangeType,
            UserName = u.Name + " " + u.Surname,
            UserId = ecs.UserId
        }
    ).ToListAsync();

    // Convert to ActivityHistoryDto
    foreach (var change in entityChanges)
    {
        activities.Add(new ActivityHistoryDto
        {
            ActivityDate = change.ChangeTime,
            UserId = change.UserId,
            UserName = change.UserName,
            ActivityType = change.ChangeType == 0 ? "Created" :
                          change.ChangeType == 1 ? "Updated" : "Deleted",
            Icon = change.ChangeType == 0 ? "fa-file-upload" :
                   change.ChangeType == 1 ? "fa-edit" : "fa-trash",
            ColorClass = change.ChangeType == 0 ? "success" :
                        change.ChangeType == 1 ? "info" : "danger",
            Description = change.ChangeType == 0 ? "Document created" :
                         change.ChangeType == 1 ? "Document updated" : "Document deleted"
        });
    }

    return activities;
}
```

---

### Query 2: Get Property Changes (What Changed)

```csharp
// Get detailed property changes
var propertyChanges = await (
    from ec in _entityChangeRepository.GetAll()
    join epc in _entityPropertyChangeRepository.GetAll() on ec.Id equals epc.EntityChangeId
    join ecs in _entityChangeSetRepository.GetAll() on ec.EntityChangeSetId equals ecs.Id
    join u in _userRepository.GetAll() on ecs.UserId equals u.Id
    where ec.EntityTypeFullName == "GRC.WorkManagement.ProjectFile"
          && ec.EntityId == projectFileId.ToString()
    orderby ec.ChangeTime descending
    select new
    {
        ChangeTime = ec.ChangeTime,
        UserName = u.Name + " " + u.Surname,
        PropertyName = epc.PropertyName,
        OldValue = epc.OriginalValue,
        NewValue = epc.NewValue
    }
).ToListAsync();

// Example results:
// PropertyName: "ResolutionStatus", OldValue: "1", NewValue: "2"
// PropertyName: "DocumentName", OldValue: "Draft.pdf", NewValue: "Final.pdf"
```

---

### Query 3: Get Workflow Actions

```csharp
// Workflow actions are already in ProjectFileWorkflows table
var workflowActions = await (
    from pfw in _projectFileWorkflowRepository.GetAll()
    join u in _userRepository.GetAll() on pfw.UserId equals u.Id
    where pfw.ProjectFileId == projectFileId
          && pfw.Status.HasValue  // Only completed actions
    orderby pfw.LastModificationTime descending
    select new
    {
        ActionDate = pfw.LastModificationTime,
        UserName = u.Name + " " + u.Surname,
        Status = pfw.Status,  // 1=Approved, 2=Rejected
        Comment = pfw.Comment,
        StageName = pfw.StageName,
        StageNumber = pfw.StageNumber
    }
).ToListAsync();
```

---

### Query 4: Combined Activity History (All Sources)

```sql
-- SQL Query for complete activity history
SELECT
    'EntityChange' as SourceTable,
    ec.ChangeTime as ActivityDate,
    u.Name + ' ' + u.Surname as UserName,
    CASE ec.ChangeType
        WHEN 0 THEN 'Created'
        WHEN 1 THEN 'Updated'
        WHEN 2 THEN 'Deleted'
    END as ActivityType,
    NULL as Details
FROM AbpEntityChanges ec
JOIN AbpEntityChangeSets ecs ON ec.EntityChangeSetId = ecs.Id
JOIN AbpUsers u ON ecs.UserId = u.Id
WHERE ec.EntityTypeFullName = 'GRC.WorkManagement.ProjectFile'
  AND ec.EntityId = @ProjectFileId

UNION ALL

SELECT
    'WorkflowAction' as SourceTable,
    pfw.LastModificationTime as ActivityDate,
    u.Name + ' ' + u.Surname as UserName,
    CASE pfw.Status
        WHEN 1 THEN 'Approved'
        WHEN 2 THEN 'Rejected'
    END as ActivityType,
    pfw.Comment as Details
FROM ProjectFileWorkflows pfw
JOIN AbpUsers u ON pfw.UserId = u.Id
WHERE pfw.ProjectFileId = @ProjectFileId
  AND pfw.Status IS NOT NULL

UNION ALL

SELECT
    'Reminder' as SourceTable,
    ar.CreationTime as ActivityDate,
    u.Name + ' ' + u.Surname as UserName,
    'Reminder Added' as ActivityType,
    ar.Message as Details
FROM ApplicationReminders ar
JOIN AbpUsers u ON ar.CreatorUserId = u.Id
WHERE ar.RecordId = @ProjectFileId
  AND ar.ModuleId = 6  -- Document

ORDER BY ActivityDate DESC
```

---

## Implementation for ViewProjectFileModal

### Backend Method to Create

**File**: `src/GRC.Application/WorkManagement/ProjectFilesAppService.cs`

```csharp
/// <summary>
/// Get complete activity history for a ProjectFile
/// Combines entity changes, workflow actions, and reminders
/// </summary>
public async Task<List<ActivityHistoryDto>> GetProjectFileActivityHistory(int projectFileId)
{
    var activities = new List<ActivityHistoryDto>();

    // 1. Entity Changes (Created, Updated, Deleted)
    var entityChanges = await (
        from ec in _entityChangeRepository.GetAll()
        join ecs in _entityChangeSetRepository.GetAll() on ec.EntityChangeSetId equals ecs.Id
        join u in _userRepository.GetAll() on ecs.UserId equals u.Id
        where ec.EntityTypeFullName == "GRC.WorkManagement.ProjectFile"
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

    foreach (var change in entityChanges)
    {
        // Get property changes for this entity change
        var propertyChanges = await _entityPropertyChangeRepository.GetAll()
            .Where(epc => epc.EntityChangeId == change.EntityChangeId)
            .ToListAsync();

        var details = propertyChanges.Any()
            ? string.Join(", ", propertyChanges.Select(pc =>
                $"{pc.PropertyName}: {pc.OriginalValue} → {pc.NewValue}"))
            : null;

        activities.Add(new ActivityHistoryDto
        {
            ActivityDate = change.ActivityDate,
            UserId = change.UserId,
            UserName = change.UserName,
            ActivityType = change.ChangeType == 0 ? "DocumentCreated" :
                          change.ChangeType == 1 ? "DocumentUpdated" : "DocumentDeleted",
            Icon = change.ChangeType == 0 ? "fa-file-upload" :
                   change.ChangeType == 1 ? "fa-edit" : "fa-trash",
            ColorClass = change.ChangeType == 0 ? "success" :
                        change.ChangeType == 1 ? "info" : "danger",
            Description = change.ChangeType == 0 ? L("DocumentCreated") :
                         change.ChangeType == 1 ? L("DocumentUpdated") : L("DocumentDeleted"),
            Details = details
        });
    }

    // 2. Workflow Actions (Approved, Rejected, Acknowledged, Reviewed, Signed)
    var workflowActions = await (
        from pfw in _projectFileWorkflowRepository.GetAll()
        join u in _userRepository.GetAll() on pfw.UserId equals u.Id
        where pfw.ProjectFileId == projectFileId
              && pfw.Status.HasValue
        select new
        {
            ActivityDate = pfw.LastModificationTime ?? pfw.CreationTime,
            UserId = pfw.UserId,
            UserName = u.Name + " " + u.Surname,
            Status = pfw.Status,
            Comment = pfw.Comment,
            StageNumber = pfw.StageNumber,
            StageName = pfw.StageName,
            WorkflowStepType = pfw.WorkflowStepType,
            IsAcknowledged = pfw.IsAcknowledged,
            IsReviewed = pfw.IsReviewed,
            IsSigned = pfw.IsSigned
        }
    ).ToListAsync();

    foreach (var action in workflowActions)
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
        else // Rejected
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
            ActivityDate = action.ActivityDate,
            UserId = action.UserId,
            UserName = action.UserName,
            ActivityType = activityType,
            Icon = icon,
            ColorClass = colorClass,
            Description = description,
            Details = action.Comment,
            StageNumber = action.StageNumber,
            StageName = action.StageName,
            WorkflowStatus = action.Status
        });
    }

    // 3. Reminders (Added, Edited, Deleted)
    var reminders = await (
        from ar in _applicationReminderRepository.GetAll()
        join u in _userRepository.GetAll() on ar.CreatorUserId equals u.Id
        where ar.RecordId == projectFileId
              && ar.ModuleId == 6  // Document module
        select new
        {
            ActivityDate = ar.CreationTime,
            UserId = ar.CreatorUserId,
            UserName = u.Name + " " + u.Surname,
            Message = ar.Message,
            ReminderDate = ar.ReminderDate
        }
    ).ToListAsync();

    foreach (var reminder in reminders)
    {
        activities.Add(new ActivityHistoryDto
        {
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

    // Sort by date descending
    return activities.OrderByDescending(a => a.ActivityDate).ToList();
}
```

---

## ActivityHistoryDto

**File**: `src/GRC.Application.Shared/WorkManagement/Dtos/ActivityHistoryDto.cs`

```csharp
using System;
using Abp.Application.Services.Dto;

namespace GRC.WorkManagement.Dtos
{
    public class ActivityHistoryDto : EntityDto<long>
    {
        public DateTime ActivityDate { get; set; }
        public long? UserId { get; set; }
        public string UserName { get; set; }
        public string ActivityType { get; set; }
        public string Icon { get; set; }
        public string ColorClass { get; set; }
        public string Description { get; set; }
        public string Details { get; set; }
        public string OldValue { get; set; }
        public string NewValue { get; set; }
        public int? StageNumber { get; set; }
        public string StageName { get; set; }
        public int? WorkflowStatus { get; set; }
    }
}
```

---

## Enabling Entity History for ProjectFile

**File**: `src/GRC.Core/EntityHistory/EntityHistoryConfigProvider.cs`

Make sure ProjectFile entity is tracked:

```csharp
[EntityHistory]
public class ProjectFile : FullAuditedEntity, IMayHaveTenant
{
    // Entity properties
}
```

Or register in EntityHistoryConfigProvider if not using attribute.

---

## Benefits of Using Built-In Audit System

1. ✅ **Already Exists** - No need to create custom tables
2. ✅ **Automatic Tracking** - ABP automatically logs changes
3. ✅ **Property-Level Detail** - Tracks what changed, old/new values
4. ✅ **User Information** - Automatically links to users
5. ✅ **Tenant-Safe** - Multi-tenancy support built-in
6. ✅ **Tested & Proven** - Part of ASP.NET Zero framework
7. ✅ **UI Already Exists** - Admin panel for viewing audit logs
8. ✅ **Performance Optimized** - Indexed and optimized queries

---

## Next Steps

1. ✅ Confirmed ASP.NET Zero has audit logging
2. 🔄 Create `GetProjectFileActivityHistory()` method
3. 🔄 Add ActivityHistoryDto
4. 🔄 Add method to IProjectFilesAppService interface
5. 🔄 Add Activity History UI to ViewProjectFileModal (Tab + Sidebar)
6. 🔄 Add JavaScript to load and display activity history
7. 🔄 Test complete functionality

---

## Related Documentation

- [File Approval Workflow Guide](../DocumentManagement/FILE_APPROVAL_WORKFLOW_GUIDE.md)
- [Module IDs Reference](./MODULE_IDS_REFERENCE.md)
- [ViewProjectFileModal Improvements](../DocumentManagement/VIEWPROJECTFILEMODAL_IMPROVEMENTS_GUIDE.md)

---

**Last Updated**: October 23, 2025
**Maintained By**: Development Team
**Status**: ✅ Research Complete - Ready for Implementation
