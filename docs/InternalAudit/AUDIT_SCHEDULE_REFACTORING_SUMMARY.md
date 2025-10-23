# Audit Schedule Module Refactoring - Complete Summary

## ✅ Completed Changes

### 1. **View Layer** - CreateOrEdit.cshtml
**File**: `src/GRC.Web.Mvc/Areas/App/Views/InternalAuditSchedules/CreateOrEdit.cshtml`

**Changes Made:**
- ✅ Removed 3-tab structure (Internal/Operational/Financial Audit tabs)
- ✅ Single unified form layout
- ✅ Added Audit Type display (disabled dropdown showing current type)
- ✅ Kept all existing fields (conditional based on Audit Type)
- ✅ Added Department dual listbox (hidden for Supply Chain Audit - Type 4)
- ✅ Added Audit Criteria dual listbox
- ✅ Included jquery.transfer.js library references
- ✅ Global JavaScript variables for dual listbox data

### 2. **ViewModel Layer**
**File**: `src/GRC.Web.Mvc/Areas/App/Models/InternalAuditSchedules/CreateOrEditInternalAuditScheduleViewModel.cs`

**New Properties Added:**
```csharp
public List<DepartmentHierarchyItem> DepartmentData { get; set; }
public List<AuditCriteriaItem> CriteriaData { get; set; }
```

**New Helper Classes:**
```csharp
public class DepartmentHierarchyItem
{
    public string Id { get; set; }
    public string ParentId { get; set; }
    public long DepartmentId { get; set; }
    public string DisplayName { get; set; }
    public bool HasChildren { get; set; }
    public bool Expanded { get; set; }
    public bool Selectable { get; set; }  // Companies not selectable, only departments
}

public class AuditCriteriaItem
{
    public int Id { get; set; }
    public string DisplayName { get; set; }
    public int AuditTypeId { get; set; }
    public string AuditTypeName { get; set; }
}
```

### 3. **Controller Layer** - OPTIMIZED
**File Created**: `src/GRC.Web.Mvc/Areas/App/Controllers/InternalAuditSchedulesController.Helpers.cs`

**Optimized Methods:**
1. `PrepareDepartmentHierarchyData()` - Single query with projection
2. `PrepareAuditCriteriaData()` - Join query (no N+1 problem)
3. `GetSelectedDepartmentsAsync()` - Async department fetch
4. `GetSelectedAuditCriteriaAsync()` - Async criteria fetch
5. `CreateOrEditOptimized()` - Main method with **parallel async execution**

**Performance Optimizations:**
- ✅ Deferred execution (LINQ)
- ✅ Projection (select only needed fields)
- ✅ Single database queries (no loops)
- ✅ Parallel async fetching for edit mode (`Task.WhenAll`)
- ✅ No `.ToList()` until absolutely necessary

### 4. **JavaScript Layer** - OPTIMIZED
**File**: `src/GRC.Web.Mvc/wwwroot/view-resources/Areas/App/Views/InternalAuditSchedules/CreateOrEdit.js`

**Features:**
- ✅ Department dual listbox with Company grouping
- ✅ Hierarchical filtering (only valid departments shown)
- ✅ Audit Criteria dual listbox with Audit Type grouping
- ✅ Edit mode support (pre-selects existing selections)
- ✅ Form validation
- ✅ Optimized save function
- ✅ Hidden field updates for selected items
- ✅ Conditional initialization (Department hidden for Supply Chain Audit)

---

## 📋 Manual Steps Required

### Step 1: Update Main Controller
**File**: `src/GRC.Web.Mvc/Areas/App/Controllers/InternalAuditSchedulesController.cs`

#### Change 1: Make class partial (Line 41)
**From:**
```csharp
public class InternalAuditSchedulesController : GRCControllerBase
```

**To:**
```csharp
public partial class InternalAuditSchedulesController : GRCControllerBase
```

#### Change 2: Replace CreateOrEdit method (Lines 130-158)
**Replace entire method with:**
```csharp
[AbpMvcAuthorize(AppPermissions.Pages_InternalAuditSchedules_Create, AppPermissions.Pages_InternalAuditSchedules_Edit)]
public async Task<ActionResult> CreateOrEdit(int? id)
{
    return await CreateOrEditOptimized(id);
}
```

---

## 🎯 What This Achieves

### User Experience
- ✅ Simplified single-page form (no confusing tabs)
- ✅ Visual department grouping by Company
- ✅ Visual criteria grouping by Audit Type
- ✅ Searchable dual listboxes
- ✅ Better UX for selecting multiple items

### Developer Experience
- ✅ Clean code separation (partial class)
- ✅ Easy to maintain and test
- ✅ Follows TblTeams pattern (familiar)
- ✅ Reusable helper methods

### Performance
- ✅ **Optimized database queries** (single hits, not loops)
- ✅ **Parallel async execution** (faster edit mode loading)
- ✅ **No N+1 query problems**
- ✅ **Deferred execution** (LINQ best practices)

---

## 🔧 Backend Integration

The existing AppService methods should work **without changes** because:

1. DTO structure unchanged (`CreateOrEditInternalAuditScheduleDto`)
2. `MemberedOrganizationUnits` and `MemberedAuditCriteria` already exist
3. Save logic remains the same

However, you may want to review:
- `InternalAuditSchedulesAppService.CreateOrEdit()` method
- Department and Criteria insertion logic
- Any business validation rules

---

## 📁 Files Modified/Created

### Created:
1. ✅ `InternalAuditSchedulesController.Helpers.cs` (new partial class)
2. ✅ `CreateOrEdit.js` (completely rewritten)
3. ✅ `CONTROLLER_UPDATE_INSTRUCTIONS.md` (instructions)
4. ✅ `AUDIT_SCHEDULE_REFACTORING_SUMMARY.md` (this file)

### Modified:
1. ✅ `CreateOrEdit.cshtml` (view - completely rewritten)
2. ✅ `CreateOrEditInternalAuditScheduleViewModel.cs` (added properties)
3. ⏳ `InternalAuditSchedulesController.cs` (needs manual update - see above)

---

## 🧪 Testing Checklist

### Create Mode Testing:
- [ ] Navigate to Create Audit Schedule
- [ ] Verify Audit Type displays correctly
- [ ] Verify Department dual listbox shows all companies
- [ ] Verify Criteria dual listbox shows all criteria grouped by type
- [ ] Select departments from multiple companies
- [ ] Select criteria from multiple types
- [ ] Save and verify database insertion

### Edit Mode Testing:
- [ ] Edit existing Audit Schedule
- [ ] Verify pre-selected departments appear in right panel
- [ ] Verify pre-selected criteria appear in right panel
- [ ] Add/remove departments
- [ ] Add/remove criteria
- [ ] Save and verify database update

### Audit Type Testing:
- [ ] Test Internal Audit (Type 1) - should show departments
- [ ] Test Operational Audit (Type 2) - should show departments
- [ ] Test Financial Audit (Type 3) - should show departments
- [ ] Test Supply Chain Audit (Type 4) - should HIDE departments, show supplier fields
- [ ] Test Customer Audit (Type 5) - should show departments, show customer fields
- [ ] Test External Audit (Type 6) - should show departments, show organization fields

---

## 🚀 Next Steps

1. **Manual Updates**: Apply the 2 changes to `InternalAuditSchedulesController.cs` (see above)
2. **Build Solution**: Compile and fix any errors
3. **Test Thoroughly**: Use testing checklist above
4. **Backend Review**: Check AppService `CreateOrEdit` method if needed
5. **Clean Up**: Remove old partial view `_CreateOrEditByAudit.cshtml` if not needed
6. **Remove Old Code**: Delete `CreateOrEditByAudit` controller action (lines 159-223)

---

## 💡 Key Design Decisions

1. **Department Hierarchy**: Only departments are selectable (not top-level companies)
2. **Grouping**: Visual grouping for better UX, but flat selection
3. **Optimization**: Parallel async queries for edit mode performance
4. **Backward Compatible**: Existing DTO and AppService work unchanged
5. **Conditional Display**: Department dual listbox hidden for Supply Chain Audit
6. **Clean Architecture**: Partial class keeps controller organized

---

## 📚 Similar Pattern Reference

This implementation follows the same pattern as:
- **TblTeams Module** (for employee selection with department grouping)
- Uses the same `jquery.transfer.js` library
- Similar hierarchical filtering logic
- Adapted for OrganizationUnit structure instead of User/Employee structure
