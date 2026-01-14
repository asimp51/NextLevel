# RiskHazard Status System - Quick Summary

## ✅ Implementation Complete!

All infrastructure for the **9-status RiskHazard tracking system** is now complete and ready for integration.

## 📁 Files Created

### Backend (3 files)
1. **`src/GRC.Core.Shared/RiskManagement/RiskHazardStatusConsts.cs`** (135 lines)
   - 9 status constants
   - Helper methods for display names, icons, badge classes
   - Status checking methods (IsEscalated, IsActiveWork, IsCompleted)

2. **`src/GRC.Application/RiskManagement/RiskHazardStatusHelper.cs`** (280 lines)
   - `CalculateStatus()` - Automatic status calculation
   - `GetStatusAfterDeEscalation()` - De-escalation logic
   - `GetAvailableStatusTransitions()` - Valid next statuses
   - Business rules implementation

3. **`src/GRC.Web.Mvc/Areas/App/Views/Shared/Components/RiskHazardStatus/RiskHazardStatusViewComponent.cs`** (72 lines)
   - Reusable UI component for status display

### Frontend (1 file)
4. **`src/GRC.Web.Mvc/Areas/App/Views/Shared/Components/RiskHazardStatus/Default.cshtml`** (140 lines)
   - 4 display modes: badge, ribbon, ball, card
   - Responsive styles

### Localization (2 files - Modified)
5. **`src/GRC.Core/Localization/GRC/GRC.xml`** (18 new keys)
   - Status names and descriptions in English

6. **`src/GRC.Core/Localization/GRC/GRC-ar.xml`** (18 new keys)
   - Status names and descriptions in Arabic

### DTO & Mapping (2 files - Modified)
7. **`src/GRC.Application.Shared/RiskManagement/Dtos/RiskHazardDto.cs`**
   - Added `Status` property (mapped from `IsLegelConcern`)
   - Added display properties (StatusName, StatusIcon, etc.)

8. **`src/GRC.Application/CustomDtoMapper.cs`**
   - Custom mapping: `Status` ↔ `IsLegelConcern`

### Documentation (2 files)
9. **`RISKHAZARD_STATUS_IMPLEMENTATION_GUIDE.md`** (570+ lines)
   - Complete integration guide
   - Code examples for all scenarios
   - Testing checklist

10. **`RISKHAZARD_STATUS_SUMMARY.md`** (This file)

## 🎯 9 Status Definitions

| # | Status | Code | Icon | Color | Trigger |
|---|--------|------|------|-------|---------|
| 1 | New | 1 | 🆕 | Gray | Risk created |
| 2 | Under Assessment | 2 | 📋 | Blue | Data entered |
| 3 | In Mitigation | 3 | ⚙️ | Yellow | Task assigned |
| 4 | Mitigated | 4 | ✅ | Green | All tasks closed |
| 5 | Avoided | 5 | 🚫 | Black | IsBaseRiskAcceptable = 3 |
| 6 | Transferred | 6 | ↗️ | Blue | IsBaseRiskAcceptable = 2 |
| 7 | Escalated (review) | 7 | ⬆️ | Red | IsEREsclate = true, Pending |
| 8 | Escalated (Enterprise) | 8 | 🔺 | Red | IsEREsclate = true, Approved |
| 9 | Active Monitoring | 9 | 📊 | Blue | KPI/KRI linked |

## 🔄 Status Flow Examples

### Typical Risk Lifecycle
```
New (1)
  ↓ [User enters data]
Under Assessment (2)
  ↓ [User assigns first task]
In Mitigation (3)
  ↓ [All tasks completed]
Mitigated (4)
  ↓ [KPI/KRI linked]
Active Monitoring (9)
```

### Escalation Flow
```
In Mitigation (3)
  ↓ [User escalates]
Escalated (for review) (7) ← TAKES PRECEDENCE
  ↓ [Admin approves]
Escalated (Enterprise Risk) (8) ← HIGHEST PRECEDENCE
  ↓ [Admin de-escalates]
In Mitigation (3) ← Returns based on state
```

### Risk Treatment Flows
```
Under Assessment (2)
  ↓ [User clicks "Avoid"]
Avoided (5) ← Terminal state

Under Assessment (2)
  ↓ [User clicks "Transfer"]
Transferred (6) ← Terminal state
```

## 💻 Usage Examples

### Calculate Status in AppService
```csharp
var calculatedStatus = RiskHazardStatusHelper.CalculateStatus(
    riskHazard,
    hasOpenTasks,
    hasCompletedTasks,
    hasTasks,
    hasKpiKriLinked
);

risk.IsLegelConcern = calculatedStatus; // Save to database
```

### Display in Views
```cshtml
@* Badge in table *@
@await Component.InvokeAsync("RiskHazardStatus", new {
    status = Model.RiskHazard.Status,
    size = "badge"
})

@* Ribbon in modal header *@
@await Component.InvokeAsync("RiskHazardStatus", new {
    status = Model.RiskHazard.Status,
    size = "ribbon"
})

@* Card in dashboard *@
@await Component.InvokeAsync("RiskHazardStatus", new {
    status = Model.RiskHazard.Status,
    size = "card"
})
```

### Use Constants
```csharp
if (risk.IsLegelConcern == RiskHazardStatusConsts.EscalatedEnterpriseRisk)
{
    // Handle enterprise risk
}

if (RiskHazardStatusConsts.IsEscalated(risk.IsLegelConcern))
{
    // Handle any escalated status (7 or 8)
}
```

## 📋 Integration Steps (Quick Version)

1. **Add status calculation to GetAll() and GetForView()**
   - Call `RiskHazardStatusHelper.CalculateStatus()`
   - Populate DTO status properties

2. **Add status recalculation hooks**
   - After creating/updating risks
   - After assigning/completing tasks
   - After escalating/de-escalating
   - After linking KPI/KRI

3. **Update views to display status**
   - Add status column to datatables
   - Use ViewComponent in modals/details
   - Add status filter dropdown

4. **Test all 9 statuses**
   - Follow testing checklist in implementation guide

## 🎨 ViewComponent Display Modes

### Badge (Tables)
```cshtml
size = "badge"  → <span class="badge badge-warning">⚙️ In Mitigation</span>
```

### Ribbon (Modal Headers)
```cshtml
size = "ribbon" → <div class="risk-status-ribbon">⚙️ In Mitigation</div>
```

### Ball (Compact)
```cshtml
size = "ball"   → <span class="status-ball">⚙️</span>
```

### Card (Dashboards)
```cshtml
size = "card"   → <div class="risk-status-card">
                    <div>⚙️</div>
                    <div>In Mitigation</div>
                  </div>
```

## 🌍 Localization

All status names and descriptions are localized in:
- **English**: `GRC.xml`
- **Arabic**: `GRC-ar.xml`

Use in views:
```cshtml
@L("RiskStatus_InMitigation")  → "In Mitigation" (EN) / "قيد التخفيف" (AR)
@L("RiskStatus_InMitigation_Description")  → Full description
```

## ⚡ Key Features

✅ **No Database Migration Required** - Uses existing `IsLegelConcern` field
✅ **Automatic Status Calculation** - Based on risk data and task states
✅ **Priority-Based Logic** - Escalation takes precedence over other statuses
✅ **De-escalation Intelligence** - Returns to appropriate previous status
✅ **Type-Safe Constants** - No magic numbers
✅ **Reusable ViewComponent** - 4 display modes
✅ **Full Localization** - English & Arabic
✅ **Comprehensive Documentation** - 570+ line implementation guide
✅ **Status Validation** - GetAvailableStatusTransitions()

## 📊 Status Precedence Rules

The system uses **highest-priority-wins** logic:

1. **Escalated (Enterprise)** always shows if `IsEREsclate = true` AND `ApprovalStatus = 2`
2. **Escalated (review)** always shows if `IsEREsclate = true` AND `ApprovalStatus != 2`
3. **Active Monitoring** shows if KPI/KRI linked (unless escalated)
4. **Avoided/Transferred** show based on `IsBaseRiskAcceptable` (unless escalated)
5. **Mitigated/In Mitigation** show based on task states (unless higher priority)
6. **Under Assessment** shows if assessment data exists (unless higher priority)
7. **New** is the default fallback

## 🔧 Next Steps

1. **Integrate into RiskHazardsAppService.cs**:
   - Add `RecalculateRiskStatus()` method
   - Call it after risk updates, task changes, escalations

2. **Update UI**:
   - Add status column to risk index table
   - Add status filter dropdown
   - Use ViewComponent in risk details

3. **Test thoroughly**:
   - Follow testing checklist in implementation guide
   - Test all 9 statuses
   - Test de-escalation scenarios
   - Test ViewComponent display modes

## 📚 Documentation Files

- **`RISKHAZARD_STATUS_IMPLEMENTATION_GUIDE.md`** - Complete integration guide with code examples
- **`RISKHAZARD_STATUS_SUMMARY.md`** - This quick reference (you are here)

## 🎉 Status: Ready for Integration!

All infrastructure is complete. You can now integrate the status system into your RiskHazard module following the implementation guide.

Total Lines of Code Added: **~750 lines** (backend + frontend + localization)

---

**Questions?** Refer to the implementation guide or examine the helper classes for detailed logic.
