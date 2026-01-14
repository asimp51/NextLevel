# Tab 1 (Inherent Risk) - Extraction Plan

## Analysis Complete

### Tab 1 Location in Default.cshtml
- **Start Line:** 2072 (`<div class="tab-pane fade active show" id="js_pill_border_icon-1"`)
- **End Line:** 2260 (where Tab 2 begins)
- **Total Lines:** ~188 lines of HTML

### Tab 1 Structure

#### Main Sections:
1. **Left Column (col-md-9):**
   - Additional Information accordion
   - Possible Causes and Consequences accordion
     - Sub-tab: Possible Causes (calls Risk ViewComponent Type=1)
     - Sub-tab: Possible Consequences (calls Risk ViewComponent Type=2)

2. **Right Column (col-md-3):**
   - Current Risk Rating Display (color box)
   - Calculator button (`.CurrentRisk` class)
   - Likelihood/Consequences display
   - Risk Type dropdown
   - Risk Impact dropdown
   - Risk Owner dropdown (Syncfusion DropDownTree)

### JavaScript Events Found:
- **Line 5611:** Click handler for `.CurrentRisk` button (calculator)
  - Opens Risk Matrix Tool modal
  - Uses `_createOrEditModalRT` ModalManager

### ViewComponent Calls in Tab 1:
- **Line 2168:** `RiskViewComponent` with Type=1 (Causes)
- **Line 2175:** `RiskViewComponent` with Type=2 (Consequences)

### Complexity Issues:

❌ **Problem:** Tab 1 calls `RiskViewComponent` RECURSIVELY!
- The same ViewComponent (Default.cshtml) is being called from within itself
- Type=1 loads Causes (different content)
- Type=2 loads Consequences (different content)

This creates a **circular dependency** issue if we extract to partial views.

## Recommended Approach - Modified Strategy:

### Option 1: Keep Recursive ViewComponent (Safer)
Instead of extracting Tab 1 ViewComponent calls, we keep them AS-IS and only extract:
- Tab 1 wrapper HTML
- Tab 1 JavaScript
- Tab 1 CSS

**Pros:**
- ✅ No breaking changes to Causes/Consequences logic
- ✅ Safer migration
- ✅ Less risk

**Cons:**
- ❌ Still calls ViewComponent internally (some overhead remains)

### Option 2: Extract Causes/Consequences Too (Complex)
Create separate partials for:
- `_Tab1_InherentRisk.cshtml` (wrapper)
- `_RiskCauses.cshtml` (Type=1 content)
- `_RiskConsequences.cshtml` (Type=2 content)

**Pros:**
- ✅ Full extraction, no ViewComponent calls
- ✅ Maximum optimization

**Cons:**
- ❌ More complex extraction
- ❌ Higher risk of breaking functionality
- ❌ Need to understand Type parameter logic

## My Recommendation:

**Start with Option 1** - Partial extraction:
1. Extract Tab 1 HTML structure to `_Tab1_InherentRisk.cshtml`
2. Keep the ViewComponent calls AS-IS for Causes/Consequences
3. Extract JavaScript for calculator button
4. Test thoroughly
5. Later, if needed, extract Causes/Consequences (Phase 3)

This gives us **80% of the benefit** with **20% of the risk**.

## Next Steps:

**If you agree with Option 1:**
1. I'll extract Tab 1 HTML (keeping ViewComponent calls)
2. Extract the `.CurrentRisk` click handler JavaScript
3. Test Tab 1 working
4. Move to Tab 2

**If you prefer Option 2:**
1. I need to analyze the ViewComponent Type parameter logic first
2. Extract all three partials
3. Higher testing burden

**What do you prefer?**

## Code to Extract (Option 1):

### HTML (Lines 2072-2260):
```cshtml
<div class="tab-pane fade active show" id="js_pill_border_icon-1">
    <!-- Left Column: Additional Info + Causes/Consequences -->
    <!-- Right Column: Risk Rating + Calculator + Dropdowns -->
</div>
```

### JavaScript (Line 5611):
```javascript
$(document).on('click', '.CurrentRisk', function (e) {
    var id = $("#hazardId").val();
    $("#BaseOrResidual").val("Current");
    $("#BaseRiskId").val(id);
    $("#CurrentRiskId").val(id);
    $("#ResidualRiskId").val(id);
    _createOrEditModalRT.open({ id: $("#RiskHazard_CurrentRiskMatrixToolId" + id).val() });
});
```

### Dependencies:
- `_createOrEditModalRT` ModalManager (defined elsewhere)
- Risk Matrix Tool modal
- ViewComponent for Causes/Consequences
