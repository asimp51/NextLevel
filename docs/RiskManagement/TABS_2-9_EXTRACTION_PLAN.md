# Tabs 2-9 Extraction Plan

**Status:** Tab 1 Complete ✅ | Tabs 2-9 Planned 📋
**Date:** 2025-01-26

## Summary

Tab 1 extraction is complete and working. Tabs 2-9 follow the same pattern. This document provides the roadmap for completing all remaining tabs.

## Extraction Pattern (Proven with Tab 1)

For each tab:
1. Create `_TabX_Name.cshtml` with main tab structure
2. Create partial views for ViewComponent calls (extract Type parameter content)
3. Add JavaScript to `_RiskHazard.js` Tab module
4. Add CSS to `_RiskHazard.css`
5. Test functionality

## Tab 2: Current Risk (Base Risk with Controls)

### Location in Default.cshtml
- **Start:** Line 2261 (`<div class="tab-pane fade" id="js_pill_border_icon-2"`)
- **End:** Line 2554 (before Tab 3)
- **Total:** ~293 lines

### ViewComponent Calls to Replace
**Type=4:** Existing Controls (Lines 897-1200+)
- Data: `Model.RiskHazard.Control` (List<CreateOrEditRiskControlDto>)
- Repeater: kt_repeater_4
- Features: Add/delete controls, 3-level rating (Weak/Satisfactory/Strong), control score calculation

### Content Breakdown
1. **Existing Controls Section** (with Type=4 ViewComponent)
   - Extract to: `_RiskExistingControls.cshtml`
   - Repeater with control effectiveness ratings (33%/66%/100%)
   - Control score calculation and display

2. **Base Risk Rating Display**
   - Calculator button (`.BaseRisk` class)
   - Many hidden fields for risk calculations
   - Color-coded risk rating table

3. **Risk Treatment Plan** (Lines 2333-2530)
   - 4 radio card options: Mitigate, Transfer, Avoid, Accept
   - Custom card-stack UI with icons
   - Inline styles (Lines 2404-2506) → Extract to CSS
   - Inline script (Lines 2508-2530) → Extract to JS

4. **Likelihood and Consequences Display**

### Files to Create
1. `_Tab2_CurrentRisk.cshtml` - Main tab structure
2. `_RiskExistingControls.cshtml` - Controls repeater (Type=4 content)
3. `_RiskTreatmentOptions.cshtml` - Treatment plan card UI

### JavaScript to Extract
- Controls repeater initialization (`kt_repeater_4`)
- Control score calculation logic
- Treatment plan selection handler
- Base Risk calculator button

### CSS to Extract
- Card-stack styles (Lines 2404-2506)
- Control rating radio buttons
- RTL support for treatment cards

---

## Tab 3: Risk Mitigation and Residual Risk

### Location in Default.cshtml
- **Start:** Line 2556 (`<div class="tab-pane fade" id="js_pill_border_icon-3"`)
- **End:** Line ~2700 (before Tab 4)
- **Total:** ~144 lines

### ViewComponent Calls to Replace
**Type=5:** Mitigations (Lines need to be found)
- Data: `Model.RiskHazard.Mitigation` (List<CreateOrEditRiskMitigationDto>)
- Repeater: Similar pattern to Causes/Consequences

### Content Breakdown
1. **Mitigations Section** (with Type=5 ViewComponent)
   - Extract to: `_RiskMitigations.cshtml`
2. **Residual Risk Rating Display**
   - Calculator button (`.ResidualRisk` class)
   - Residual risk acceptance radio buttons
3. **Likelihood and Consequences for Residual**

### Files to Create
1. `_Tab3_Mitigation.cshtml`
2. `_RiskMitigations.cshtml`

---

## Tab 4: Contingency Planning

### Location in Default.cshtml
- **Start:** Line ~2700
- **End:** Line ~2900
- **Total:** ~200 lines

### Content Breakdown
1. Post-Event Mitigations (may use Type=3 ViewComponent)
   - Data: `Model.RiskHazard.PostMitigation`
2. Recovery plans
3. Contingency actions

### Files to Create
1. `_Tab4_Contingency.cshtml`
2. `_RiskPostEventMitigations.cshtml` (if Type=3)

---

## Tab 5: Task Management

### Location in Default.cshtml
- **Start:** Line ~2900
- **End:** Line ~3500
- **Total:** ~600 lines

### Content Breakdown
1. Tasks DataTable
2. Task creation/editing
3. Task assignments
4. Due dates and statuses

### Files to Create
1. `_Tab5_TaskManagement.cshtml`

### JavaScript to Extract
- DataTable initialization
- Task modal integration
- Task CRUD operations

---

## Tab 7: Link KPI/KRI

### Location in Default.cshtml
- **Start:** Line ~3500
- **End:** Line ~4000
- **Total:** ~500 lines

### Content Breakdown
1. KPI/KRI linking interface
2. KPI metrics display
3. Risk-KPI associations

### Files to Create
1. `_Tab7_LinkKPI.cshtml`

---

## Tab 8: Estimated Loss Values (ELV)

### Location in Default.cshtml
- **Start:** Line ~4000
- **End:** Line ~4500
- **Total:** ~500 lines

### Content Breakdown
1. Financial impact calculations
2. ELV inputs
3. Loss estimation charts

### Files to Create
1. `_Tab8_EstimatedLoss.cshtml`

---

## Tab 9: Risk Simulator (ERM)

### Location in Default.cshtml
- **Start:** Line ~4500
- **End:** Line ~5000
- **Total:** ~500 lines

### Content Breakdown
1. ERM capability assessment
2. Risk simulation controls
3. Results visualization

### Files to Create
1. `_Tab9_RiskSimulator.cshtml`

---

## Extraction Workflow (For Each Tab)

### Step 1: Analyze (15-30 min)
- Read tab section in Default.cshtml
- Identify ViewComponent calls and Type parameters
- List JavaScript blocks
- Note CSS inline styles

### Step 2: Create Partials (30-60 min)
- Create main `_TabX_Name.cshtml`
- Create sub-partials for ViewComponent replacements
- Copy HTML preserving structure

### Step 3: Extract JavaScript (30-60 min)
- Add `TabX_Name` module to `_RiskHazard.js`
- Extract repeater initialization
- Extract button handlers
- Extract calculations

### Step 4: Extract CSS (15-30 min)
- Add tab-specific styles to `_RiskHazard.css`
- Remove inline `<style>` blocks
- Ensure RTL support

### Step 5: Test (30-60 min)
- Visual verification
- Functional testing
- Data persistence
- Console error checking

**Total per tab:** 2-4 hours
**Total for Tabs 2-9:** 16-32 hours

---

## Quick Reference: ViewComponent Type Parameters

Found in Default.cshtml:

| Type | Purpose | Data Source | Lines |
|------|---------|-------------|-------|
| 1 | Causes | Model.RiskHazard.Cause | 43-327 |
| 2 | Consequences | Model.RiskHazard.Consequence | 328-610 |
| 3 | Post-Event Mitigations | Model.RiskHazard.PostMitigation | 612-896 |
| 4 | Existing Controls | Model.RiskHazard.Control | 897-1200+ |
| 5 | Mitigations | Model.RiskHazard.Mitigation | (need to find) |

---

## Estimated Timeline

### Conservative (Testing after each tab)
- Tab 2: 4 hours
- Tab 3: 3 hours
- Tab 4: 3 hours
- Tab 5: 5 hours (complex DataTable)
- Tab 7: 4 hours
- Tab 8: 4 hours
- Tab 9: 4 hours
**Total:** 27 hours (3-4 work days)

### Aggressive (Batch testing)
- Tabs 2-4: 8 hours (1 day)
- Tabs 5,7: 8 hours (1 day)
- Tabs 8-9: 6 hours
- Testing all: 4 hours
**Total:** 26 hours (3 work days)

---

## Recommended Approach

### Phase 2A: Complete Simple Tabs First
1. Tab 2 (Current Risk) - Has Type=4, treatment cards
2. Tab 3 (Mitigation) - Has Type=5
3. Tab 4 (Contingency) - Has Type=3

**Benefit:** Establish pattern, build confidence

### Phase 2B: Complex Tabs
4. Tab 5 (Task Management) - DataTables, modals
5. Tab 7 (Link KPI) - Complex associations
6. Tab 8 (Estimated Loss) - Calculations
7. Tab 9 (Risk Simulator) - ERM assessment

**Benefit:** Tackle harder problems with experience

### Phase 3: Integration & Testing
1. Update `_RiskHazardPartial.cshtml` if needed
2. Full end-to-end testing
3. Performance benchmarking
4. Fix any issues found

### Phase 4: Deployment
1. Add toggle switch in `_CreateOrEditModal.cshtml`
2. A/B testing with select users
3. Monitor performance and errors
4. Gradual rollout to all users
5. Remove old ViewComponent code

---

## Success Criteria

For each tab, verify:
- ✅ HTML renders correctly
- ✅ All data displays from Model
- ✅ Add/delete operations work
- ✅ Calculations execute properly
- ✅ No JavaScript console errors
- ✅ No duplicate event handlers
- ✅ Switching between risks works
- ✅ Data persists to database
- ✅ CSS styles applied correctly
- ✅ RTL mode works (if applicable)

---

## Current Status

✅ **Phase 1:** Structure Created (100%)
✅ **Phase 2 - Tab 1:** Complete (100%)
📋 **Phase 2 - Tabs 2-9:** Planned (0%)

## Next Action

**Recommended:** Continue with Tab 2 extraction following the proven Tab 1 pattern.

**Files Ready:**
- `_Tab2_CurrentRisk.cshtml` (placeholder exists)
- `_RiskHazard.js` Tab2_CurrentRisk module (placeholder exists)
- `_RiskHazard.css` (ready for Tab 2 styles)

**Start with:**
1. Read Default.cshtml lines 2261-2554 for Tab 2 structure
2. Read lines 897-1200+ for Type=4 Existing Controls
3. Create `_RiskExistingControls.cshtml`
4. Create `_RiskTreatmentOptions.cshtml`
5. Extract JavaScript for controls and treatment
6. Extract CSS for card-stack styles
7. Test Tab 2

