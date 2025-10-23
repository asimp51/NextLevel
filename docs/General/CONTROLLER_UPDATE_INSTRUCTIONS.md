# Controller Update Instructions

## Step 1: Make InternalAuditSchedulesController a Partial Class

**File**: `src/GRC.Web.Mvc/Areas/App/Controllers/InternalAuditSchedulesController.cs`

**Line 41**: Change from:
```csharp
public class InternalAuditSchedulesController : GRCControllerBase
```

To:
```csharp
public partial class InternalAuditSchedulesController : GRCControllerBase
```

## Step 2: Replace the CreateOrEdit Method

**File**: `src/GRC.Web.Mvc/Areas/App/Controllers/InternalAuditSchedulesController.cs`

**Lines 130-158**: Replace the entire `CreateOrEdit` method with:

```csharp
[AbpMvcAuthorize(AppPermissions.Pages_InternalAuditSchedules_Create, AppPermissions.Pages_InternalAuditSchedules_Edit)]
public async Task<ActionResult> CreateOrEdit(int? id)
{
    return await CreateOrEditOptimized(id);
}
```

**That's it!** The heavy lifting is done in the helper file (`InternalAuditSchedulesController.Helpers.cs`).

## Why This Approach?

✅ **Separation of Concerns**: Helper methods in separate partial class file
✅ **Optimized Queries**:
   - Single query with projection for departments
   - Join query for criteria (no N+1 problem)
   - Parallel async fetching for edit mode
✅ **Maintainability**: Easy to test and modify helper methods
✅ **Performance**: Deferred execution, async/await, minimal database hits

## What the Helper File Provides:

1. `PrepareDepartmentHierarchyData()` - Optimized department query
2. `PrepareAuditCriteriaData()` - Optimized criteria query with join
3. `GetSelectedDepartmentsAsync()` - Async fetch of selected departments
4. `GetSelectedAuditCriteriaAsync()` - Async fetch of selected criteria
5. `CreateOrEditOptimized()` - Main optimized method with parallel execution
