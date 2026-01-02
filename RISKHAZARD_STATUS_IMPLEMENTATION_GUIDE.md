# RiskHazard Status System - Implementation Guide

## Overview

This document provides a comprehensive guide for implementing the **9-status tracking system** for RiskHazard entities. The status system uses the existing `IsLegelConcern` field in the database to track risk lifecycle stages.

## Status Definitions

| Status | Code | Description | Icon | Badge Color |
|--------|------|-------------|------|-------------|
| **New** | 1 | Risk is entered but no action has been taken on it yet | 🆕 | Secondary (Gray) |
| **Under Assessment** | 2 | Assessment in progress until status changes to 'In Mitigation' or 'Mitigated' | 📋 | Info (Blue) |
| **In Mitigation** | 3 | First task is formally assigned or risk has open mitigation tasks | ⚙️ | Warning (Yellow) |
| **Mitigated** | 4 | All open tasks are closed or residual risk assessment is completed | ✅ | Success (Green) |
| **Avoided** | 5 | Risk treatment decision to avoid this risk (`IsBaseRiskAcceptable = 3`) | 🚫 | Dark (Black) |
| **Transferred** | 6 | Risk treatment decision to transfer this risk (`IsBaseRiskAcceptable = 2`) | ↗️ | Primary (Blue) |
| **Escalated (for review)** | 7 | Risk is escalated for ERM assessment (takes precedence until approved/rejected) | ⬆️ | Danger (Red) |
| **Escalated (Enterprise Risk)** | 8 | Risk is accepted and approved as an Enterprise Risk | 🔺 | Danger (Red) |
| **Active Monitoring** | 9 | Risk is being actively monitored through KPI/KRI metrics | 📊 | Info (Blue) |

## Status Precedence (Highest to Lowest)

1. **Escalated (Enterprise Risk)** - `IsEREsclate = true` AND `ApprovalStatus = 2`
2. **Escalated (for review)** - `IsEREsclate = true` AND `ApprovalStatus = null or 1`
3. **Active Monitoring** - KPI/KRI linked
4. **Avoided** - `IsBaseRiskAcceptable = 3`
5. **Transferred** - `IsBaseRiskAcceptable = 2`
6. **Mitigated** - All tasks closed OR no tasks + residual assessment done
7. **In Mitigation** - Has open tasks
8. **Under Assessment** - Has assessment data
9. **New** - Default when just created

## Files Created

### 1. Constants Class
**File**: `src/GRC.Core.Shared/RiskManagement/RiskHazardStatusConsts.cs`

Contains all status codes, display names, badge classes, icons, and helper methods.

**Key Methods**:
- `GetStatusName(int? status)` - Returns localized status name
- `GetStatusBadgeClass(int? status)` - Returns Bootstrap badge class
- `GetStatusIcon(int? status)` - Returns emoji icon
- `IsEscalated(int? status)` - Check if status is escalated
- `IsActiveWork(int? status)` - Check if status indicates active work
- `IsCompleted(int? status)` - Check if status indicates completion

### 2. Status Helper
**File**: `src/GRC.Application/RiskManagement/RiskHazardStatusHelper.cs`

Contains business logic for calculating status based on risk data.

**Key Methods**:
- `CalculateStatus()` - Calculate current status based on risk state
- `GetStatusAfterDeEscalation()` - Determine status after de-escalation
- `GetStatusDisplay()` - Get display information tuple
- `GetAvailableStatusTransitions()` - Get valid next statuses

### 3. ViewComponent
**Files**:
- `src/GRC.Web.Mvc/Areas/App/Views/Shared/Components/RiskHazardStatus/RiskHazardStatusViewComponent.cs`
- `src/GRC.Web.Mvc/Areas/App/Views/Shared/Components/RiskHazardStatus/Default.cshtml`

Reusable UI component for displaying status badges.

**Display Modes**:
- `badge` - Compact badge for tables
- `ribbon` - Header ribbon for modals
- `ball` - Circle indicator
- `card` - Dashboard card
- `default` - Simple text with icon

### 4. Localization
**Files**:
- `src/GRC.Core/Localization/GRC/GRC.xml` (English)
- `src/GRC.Core/Localization/GRC/GRC-ar.xml` (Arabic)

Added 18 new localization keys for status names and descriptions.

### 5. DTO Updates
**File**: `src/GRC.Application.Shared/RiskManagement/Dtos/RiskHazardDto.cs`

Added status properties:
- `Status` - Mapped from `IsLegelConcern`
- `StatusName`, `StatusIcon`, `StatusBadgeClass` - Display properties
- `IsEscalated`, `IsActiveWork`, `IsStatusCompleted` - Status flags

### 6. AutoMapper Configuration
**File**: `src/GRC.Application/CustomDtoMapper.cs`

Custom mapping between `RiskHazardDto.Status` ↔ `RiskHazard.IsLegelConcern`

## Implementation Steps

### Step 1: Update RiskHazardsAppService

Add status calculation when fetching risks:

```csharp
// In RiskHazardsAppService.cs - GetRiskHazardForView() or GetAll()

public async Task<RiskHazardDto> GetRiskHazardForView(int id)
{
    var riskHazard = await _riskHazardRepository.GetAsync(id);
    var dto = ObjectMapper.Map<RiskHazardDto>(riskHazard);

    // Calculate task counts
    var tasks = await _todolistRepository.GetAllListAsync(t => t.RiskHazardId == id);
    var hasOpenTasks = tasks.Any(t => t.Status != TodolistStatus.Completed);
    var hasCompletedTasks = tasks.Any(t => t.Status == TodolistStatus.Completed);
    var hasTasks = tasks.Any();

    // Check if KPI/KRI is linked
    var hasKpiKriLinked = await _kpiRepository.GetAll()
        .AnyAsync(k => k.RiskHazardId == id);

    // Calculate status
    var calculatedStatus = RiskHazardStatusHelper.CalculateStatus(
        riskHazard,
        hasOpenTasks,
        hasCompletedTasks,
        hasTasks,
        hasKpiKriLinked
    );

    // Update status in database if changed
    if (riskHazard.IsLegelConcern != calculatedStatus)
    {
        riskHazard.IsLegelConcern = calculatedStatus;
        await _riskHazardRepository.UpdateAsync(riskHazard);
    }

    // Populate display properties
    dto.Status = calculatedStatus;
    var (name, icon, badgeClass) = RiskHazardStatusHelper.GetStatusDisplay(calculatedStatus);
    dto.StatusName = name;
    dto.StatusIcon = icon;
    dto.StatusBadgeClass = badgeClass;
    dto.IsEscalated = RiskHazardStatusConsts.IsEscalated(calculatedStatus);
    dto.IsActiveWork = RiskHazardStatusConsts.IsActiveWork(calculatedStatus);
    dto.IsStatusCompleted = RiskHazardStatusConsts.IsCompleted(calculatedStatus);

    return dto;
}
```

### Step 2: Update Status on Data Changes

Add status recalculation hooks:

```csharp
// When creating/updating risks
public async Task<int> CreateOrEdit(CreateOrEditRiskHazardDto input)
{
    if (input.Id == null)
    {
        // Create with "New" status
        return await Create(input);
    }
    else
    {
        await Update(input);

        // Recalculate status after update
        await RecalculateRiskStatus(input.Id.Value);

        return input.Id.Value;
    }
}

// When tasks are assigned/completed
public async Task AssignMitigationTask(int riskId, int taskId, long userId)
{
    // ... assign task logic ...

    // Recalculate risk status (will change to "In Mitigation")
    await RecalculateRiskStatus(riskId);
}

public async Task CompleteMitigationTask(int taskId)
{
    // ... complete task logic ...

    var task = await _taskRepository.GetAsync(taskId);

    // Recalculate risk status (may change to "Mitigated")
    await RecalculateRiskStatus(task.RiskHazardId.Value);
}

// When escalating/de-escalating
public async Task EscalateRisk(int riskId)
{
    var risk = await _riskHazardRepository.GetAsync(riskId);
    risk.IsEREsclate = true;
    risk.ApprovalStatus = 1; // Pending
    await _riskHazardRepository.UpdateAsync(risk);

    // Status will auto-change to "Escalated (for review)"
    await RecalculateRiskStatus(riskId);
}

public async Task ApproveEscalation(int riskId)
{
    var risk = await _riskHazardRepository.GetAsync(riskId);
    risk.ApprovalStatus = 2; // Approved
    await _riskHazardRepository.UpdateAsync(risk);

    // Status will auto-change to "Escalated (Enterprise Risk)"
    await RecalculateRiskStatus(riskId);
}

public async Task DeEscalateRisk(int riskId)
{
    var risk = await _riskHazardRepository.GetAsync(riskId);

    // Get previous status based on risk state
    var tasks = await _todolistRepository.GetAllListAsync(t => t.RiskHazardId == riskId);
    var hasOpenTasks = tasks.Any(t => t.Status != TodolistStatus.Completed);
    var hasCompletedTasks = tasks.Any(t => t.Status == TodolistStatus.Completed);
    var hasTasks = tasks.Any();
    var hasKpiKriLinked = await _kpiRepository.GetAll().AnyAsync(k => k.RiskHazardId == riskId);

    var newStatus = RiskHazardStatusHelper.GetStatusAfterDeEscalation(
        risk,
        hasOpenTasks,
        hasCompletedTasks,
        hasTasks,
        hasKpiKriLinked
    );

    risk.IsEREsclate = false;
    risk.ApprovalStatus = null;
    risk.IsLegelConcern = newStatus;

    await _riskHazardRepository.UpdateAsync(risk);
}

// Helper method
private async Task RecalculateRiskStatus(int riskId)
{
    var risk = await _riskHazardRepository.GetAsync(riskId);
    var tasks = await _todolistRepository.GetAllListAsync(t => t.RiskHazardId == riskId);
    var hasOpenTasks = tasks.Any(t => t.Status != TodolistStatus.Completed);
    var hasCompletedTasks = tasks.Any(t => t.Status == TodolistStatus.Completed);
    var hasTasks = tasks.Any();
    var hasKpiKriLinked = await _kpiRepository.GetAll().AnyAsync(k => k.RiskHazardId == riskId);

    var calculatedStatus = RiskHazardStatusHelper.CalculateStatus(
        risk,
        hasOpenTasks,
        hasCompletedTasks,
        hasTasks,
        hasKpiKriLinked
    );

    risk.IsLegelConcern = calculatedStatus;
    await _riskHazardRepository.UpdateAsync(risk);
}
```

### Step 3: Display Status in Views

#### In DataTables (Index.cshtml)

```cshtml
<!-- Add Status column to table -->
<th>@L("RiskHazardStatus")</th>

<!-- In JavaScript columns definition -->
{
    targets: 5,
    data: "riskHazard",
    name: "status",
    render: function (data) {
        if (data.status) {
            return '<span class="badge ' + data.statusBadgeClass + '">' +
                   data.statusIcon + ' ' + data.statusName + '</span>';
        }
        return '';
    }
}
```

#### Using ViewComponent (Recommended)

```cshtml
@* In Razor views *@
@await Component.InvokeAsync("RiskHazardStatus", new {
    status = Model.RiskHazard.Status,
    size = "badge"
})

@* In modal headers *@
@await Component.InvokeAsync("RiskHazardStatus", new {
    status = Model.RiskHazard.Status,
    size = "ribbon"
})

@* In dashboards *@
@await Component.InvokeAsync("RiskHazardStatus", new {
    status = Model.RiskHazard.Status,
    size = "card"
})
```

### Step 4: Add Status Filtering

```csharp
// In GetAll() method
public async Task<PagedResultDto<RiskHazardDto>> GetAll(GetAllRiskHazardsInput input)
{
    var filteredRisks = _riskHazardRepository.GetAll()
        .WhereIf(input.StatusFilter.HasValue, r => r.IsLegelConcern == input.StatusFilter);

    // ... rest of query ...
}
```

```cshtml
<!-- In Index.cshtml - Add status filter dropdown -->
<select id="StatusFilter" class="form-control">
    <option value="">@L("All")</option>
    <option value="1">🆕 @L("RiskStatus_New")</option>
    <option value="2">📋 @L("RiskStatus_UnderAssessment")</option>
    <option value="3">⚙️ @L("RiskStatus_InMitigation")</option>
    <option value="4">✅ @L("RiskStatus_Mitigated")</option>
    <option value="5">🚫 @L("RiskStatus_Avoided")</option>
    <option value="6">↗️ @L("RiskStatus_Transferred")</option>
    <option value="7">⬆️ @L("RiskStatus_EscalatedForReview")</option>
    <option value="8">🔺 @L("RiskStatus_EscalatedEnterpriseRisk")</option>
    <option value="9">📊 @L("RiskStatus_ActiveMonitoring")</option>
</select>
```

### Step 5: Add Status to Risk Details View

```cshtml
@* In CreateOrEdit.cshtml or View.cshtml *@
<div class="form-group">
    <label>@L("RiskHazardStatus")</label>
    <div>
        @await Component.InvokeAsync("RiskHazardStatus", new {
            status = Model.RiskHazard.Status,
            size = "ribbon"
        })
        <p class="text-muted mt-2">
            @L("RiskStatus_" + Model.RiskHazard.StatusName + "_Description")
        </p>
    </div>
</div>
```

## Status Transition Logic

### Automatic Transitions

These transitions happen automatically based on data changes:

1. **New → Under Assessment**: When any assessment data is entered
2. **Under Assessment → In Mitigation**: When first task is assigned
3. **In Mitigation → Mitigated**: When all tasks are completed
4. **Any → Escalated (for review)**: When escalation is requested
5. **Escalated (for review) → Escalated (Enterprise Risk)**: When approved
6. **Mitigated → Active Monitoring**: When KPI/KRI is linked

### Manual Transitions

These require user action:

1. **Under Assessment → Avoided**: User clicks "Avoid" button (`IsBaseRiskAcceptable = 3`)
2. **Under Assessment → Transferred**: User clicks "Transfer" button (`IsBaseRiskAcceptable = 2`)
3. **Escalated → De-escalated**: Admin rejects or unlinks from Enterprise Risk

## Testing Checklist

- [ ] **Status 1 (New)**: Create a new risk, verify status is "New"
- [ ] **Status 2 (Under Assessment)**: Add description, verify status changes to "Under Assessment"
- [ ] **Status 3 (In Mitigation)**: Assign a task, verify status changes to "In Mitigation"
- [ ] **Status 4 (Mitigated)**: Complete all tasks, verify status changes to "Mitigated"
- [ ] **Status 5 (Avoided)**: Click "Avoid" button, verify status changes to "Avoided"
- [ ] **Status 6 (Transferred)**: Click "Transfer" button, verify status changes to "Transferred"
- [ ] **Status 7 (Escalated for review)**: Escalate risk, verify status changes to "Escalated (for review)"
- [ ] **Status 8 (Escalated Enterprise Risk)**: Approve escalation, verify status changes to "Escalated (Enterprise Risk)"
- [ ] **Status 9 (Active Monitoring)**: Link KPI/KRI, verify status changes to "Active Monitoring"
- [ ] **De-escalation**: De-escalate with open tasks → "In Mitigation"
- [ ] **De-escalation**: De-escalate with closed tasks → "Mitigated"
- [ ] **De-escalation**: De-escalate with KPI/KRI → "Active Monitoring"
- [ ] **ViewComponent**: Verify all 4 display modes (badge, ribbon, ball, card)
- [ ] **Localization**: Test English and Arabic status names
- [ ] **Filtering**: Test status filter dropdown in index page

## Database Migration

**No migration needed!** The system uses the existing `IsLegelConcern` field.

Just ensure your code updates this field using the status constants:

```csharp
risk.IsLegelConcern = RiskHazardStatusConsts.InMitigation; // Value = 3
```

## Quick Reference

### Status Codes
```csharp
RiskHazardStatusConsts.New = 1
RiskHazardStatusConsts.UnderAssessment = 2
RiskHazardStatusConsts.InMitigation = 3
RiskHazardStatusConsts.Mitigated = 4
RiskHazardStatusConsts.Avoided = 5
RiskHazardStatusConsts.Transferred = 6
RiskHazardStatusConsts.EscalatedForReview = 7
RiskHazardStatusConsts.EscalatedEnterpriseRisk = 8
RiskHazardStatusConsts.ActiveMonitoring = 9
```

### Risk Treatment Options
```csharp
IsBaseRiskAcceptable = 1  // Mitigate 🛡️
IsBaseRiskAcceptable = 2  // Transfer 🔁 → Status 6
IsBaseRiskAcceptable = 3  // Avoid 🚫 → Status 5
IsBaseRiskAcceptable = 4  // Accept ✅
```

### Escalation Approval Statuses
```csharp
ApprovalStatus = null or 1  // Pending → Status 7
ApprovalStatus = 2          // Approved → Status 8
ApprovalStatus = 3          // Rejected → Revert to previous status
```

## Support

For questions or issues with the status system implementation, refer to:
- `RiskHazardStatusConsts.cs` - Status definitions
- `RiskHazardStatusHelper.cs` - Business logic
- This implementation guide

## Summary

The RiskHazard status system provides:
- ✅ **9 comprehensive statuses** covering entire risk lifecycle
- ✅ **Automatic status calculation** based on risk data
- ✅ **Priority-based status determination** (escalation takes precedence)
- ✅ **Reusable ViewComponent** with 4 display modes
- ✅ **Full localization** (English & Arabic)
- ✅ **No database migration required** (uses existing field)
- ✅ **Type-safe constants** and helper methods
- ✅ **De-escalation logic** returns to appropriate status
- ✅ **Status transition validation**

All infrastructure is complete and ready for integration into your RiskHazards module!
