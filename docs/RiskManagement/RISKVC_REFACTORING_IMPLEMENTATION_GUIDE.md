# RiskVC Refactoring Implementation Guide

## Overview
This document provides step-by-step instructions to refactor the large RiskVC ViewComponent (5,071 lines) into modular, maintainable partial views with separate JavaScript files.

## Current Status
- **Enum Created**: ✅ `RiskDataType.cs`
- **Controller Method Created**: ✅ `RiskDataPartial(int id)` in `RiskHazardsController.cs`
- **Existing JS Files**: ✅ All section JS files already exist
  - RiskVC.Causes.js
  - RiskVC.Consequences.js
  - RiskVC.Controls.js
  - RiskVC.Mitigation.js (already exists!)
  - RiskVC.PostMitigation.js (already exists!)

## Architecture

### File Structure
```
src/GRC.Web.Mvc/Areas/App/Views/RiskHazards/
├── _RiskDataPartial.cshtml (Main entry point)
├── Sections/ (Reusable components)
│   ├── _CauseSection.cshtml
│   ├── _ConsequenceSection.cshtml
│   ├── _ControlSection.cshtml
│   ├── _MitigationSection.cshtml
│   └── _PostMitigationSection.cshtml
└── Tabs/ (Tab containers)
    ├── _InherentRiskTab.cshtml
    ├── _CurrentRiskTab.cshtml
    ├── _MitigationResidualRiskTab.cshtml
    ├── _ContingencyPlanningTab.cshtml
    ├── _TaskManagementTab.cshtml
    ├── _LinkKPITab.cshtml
    ├── _EstimatedLossValuesTab.cshtml
    └── _RiskSimulatorTab.cshtml

src/GRC.Web.Mvc/wwwroot/view-resources/Areas/App/Views/RiskHazards/
├── (Section JS - Already Exist)
│   ├── RiskVC.Causes.js ✅
│   ├── RiskVC.Consequences.js ✅
│   ├── RiskVC.Controls.js ✅
│   ├── RiskVC.Mitigation.js ✅
│   └── RiskVC.PostMitigation.js ✅
└── (Tab JS - Need to Create)
    ├── InherentRiskTab.js
    ├── CurrentRiskTab.js
    ├── MitigationResidualRiskTab.js
    ├── ContingencyPlanningTab.js
    ├── TaskManagementTab.js
    ├── LinkKPITab.js
    ├── EstimatedLossValuesTab.js
    └── RiskSimulatorTab.js
```

## Implementation Steps

### Phase 1: Create Section Partials (5 files)

#### Step 1.1: Extract _CauseSection.cshtml
**Source**: `Default.cshtml` lines 40-321 (when Type==1)
**Destination**: `src/GRC.Web.Mvc/Areas/App/Views/RiskHazards/Sections/_CauseSection.cshtml`

**Template**:
```cshtml
@using GRC.Web.Areas.App.Models.RiskHazards
@using GRC.Features
@model CreateOrEditRiskHazardModalViewModel

@* Cause Section - Extracted from Default.cshtml lines 40-321 *@

<div id="kt_repeater_8@(Model.RiskHazard.Id)">
    <div data-repeater-list="Repeated8@(Model.RiskHazard.Id)" class="repeat1">
        <label class="form-label" for="RiskHazard_ExistingControls">@L("PossibleCauses")</label>

        @if (IsFeatureEnabled(AppFeatures.AIFeature))
        {
            <div class="AIbutton8 btn btn-sm btn-pills waves-effect waves-themed" id="@Model.RiskHazard.Id">
                <span><img height="50px" src="/Images/robot2.gif"></span> <b><u> Ask 'Zaki'</u></b>
            </div>
        }

        @* Copy HTML from lines 52-318 *@
        @* IMPORTANT: Remove inline <script> tags - functionality is in RiskVC.Causes.js *@

    </div>

    <div class="row mt-2">
        <div class="col-lg-4">
            <div data-repeater-create="" id="addCause-@(Model.RiskHazard.Id)" class="deletebutton btn btn-sm btn-primary">
                <i class="la la-plus"></i>@L("AddCauses")
            </div>
        </div>
    </div>
</div>

@* JavaScript handled by RiskVC.Causes.js - no inline scripts needed *@
```

**Action Items**:
- [ ] Copy HTML structure from Default.cshtml lines 40-321
- [ ] Remove all inline `<script>` tags (lines 92-181, 217-305)
- [ ] Keep HTML structure EXACTLY the same
- [ ] Save to `Sections/_CauseSection.cshtml`

---

#### Step 1.2: Extract _ConsequenceSection.cshtml
**Source**: `Default.cshtml` lines 325-606 (when Type==2)
**Destination**: `src/GRC.Web.Mvc/Areas/App/Views/RiskHazards/Sections/_ConsequenceSection.cshtml`

**Pattern**: Same as Cause section
- Repeater ID: `kt_repeater_9@(Model.RiskHazard.Id)`
- Repeater list: `Repeated9@(Model.RiskHazard.Id)`
- Class: `repeat2`
- Label: `@L("PossibleConsequences")`
- AI Button: `AIbutton9`
- JS handled by: `RiskVC.Consequences.js`

---

#### Step 1.3: Extract _PostMitigationSection.cshtml
**Source**: `Default.cshtml` lines 609-891 (when Type==3)
**Destination**: `src/GRC.Web.Mvc/Areas/App/Views/RiskHazards/Sections/_PostMitigationSection.cshtml`

**Pattern**: Same structure
- Repeater ID: `kt_repeater_7@(Model.RiskHazard.Id)`
- Label: `@L("PostEventMitigations")`
- JS handled by: `RiskVC.PostMitigation.js`

---

#### Step 1.4: Extract _ControlSection.cshtml
**Source**: `Default.cshtml` lines 894-1383 (when Type==4)
**Destination**: `src/GRC.Web.Mvc/Areas/App/Views/RiskHazards/Sections/_ControlSection.cshtml`

**Pattern**: Same structure
- Repeater ID: `kt_repeater_4@(Model.RiskHazard.Id)`
- Label: `@L("ExistingControls")`
- JS handled by: `RiskVC.Controls.js`

---

#### Step 1.5: Extract _MitigationSection.cshtml
**Source**: `Default.cshtml` lines 1386-1889 (else block, Type==5)
**Destination**: `src/GRC.Web.Mvc/Areas/App/Views/RiskHazards/Sections/_MitigationSection.cshtml`

**Pattern**: Same structure
- Repeater ID: `kt_repeater_3@(Model.RiskHazard.Id)`
- Label: `@L("MitigationControls")`
- JS handled by: `RiskVC.Mitigation.js`

---

### Phase 2: Create Tab Partials (8 files)

#### Step 2.1: Extract _InherentRiskTab.cshtml
**Source**: `Default.cshtml` lines 2067-2255
**Destination**: `src/GRC.Web.Mvc/Areas/App/Views/RiskHazards/Tabs/_InherentRiskTab.cshtml`

**Template**:
```cshtml
@using GRC.Web.Areas.App.Models.RiskHazards
@using GRC.Features
@model CreateOrEditRiskHazardModalViewModel

@* Tab 1: Inherent Risk - Lines 2067-2255 *@

<div class="tab-pane fade active show" id="js_pill_border_icon-1@(Model.RiskHazard.Id)" role="tabpanel">
    <div class="row">
        <div class="col-md-9">
            <div class="panel-content" style="position: relative;">
                <div id="panel-11" class="panel">
                    <div class="panel-container show">
                        <div class="accordion accordion-clean" id="js_demo_accordion-1@(Model.RiskHazard.Id)">

                            @* Additional Information Accordion *@
                            <div class="card">
                                <div class="card-header">
                                    @* Copy accordion header HTML *@
                                </div>
                                <div id="js_demo_accordion-1a@(Model.RiskHazard.Id)" class="collapse show" data-parent="#js_demo_accordion-1@(Model.RiskHazard.Id)">
                                    <div class="card-body">
                                        <div class="panel-content">

                                            @* Causes and Consequences Tabs *@
                                            <ul class="nav nav-pills" id="myTab-direction-@(Model.RiskHazard.Id)" role="tablist">
                                                <li class="nav-item">
                                                    <a class="nav-link active" data-toggle="tab" href="#tab_direction-001@(Model.RiskHazard.Id)" role="tab">
                                                        @L("Causes")
                                                    </a>
                                                </li>
                                                <li class="nav-item">
                                                    <a class="nav-link" data-toggle="tab" href="#tab_direction-002@(Model.RiskHazard.Id)" role="tab">
                                                        @L("Consequences")
                                                    </a>
                                                </li>
                                            </ul>

                                            <div class="tab-content" id="myTabContent-direction@(Model.RiskHazard.Id)">
                                                <div class="tab-pane fade active show" id="tab_direction-001@(Model.RiskHazard.Id)" role="tabpanel">
                                                    <div class="form-group" id="Cause@(Model.RiskHazard.Id)">
                                                        @* Include Cause Section Partial *@
                                                        @await Html.PartialAsync("Sections/_CauseSection", Model)
                                                    </div>
                                                </div>
                                                <div class="tab-pane fade" id="tab_direction-002@(Model.RiskHazard.Id)" role="tabpanel">
                                                    <div class="form-group" id="Consequence@(Model.RiskHazard.Id)">
                                                        @* Include Consequence Section Partial *@
                                                        @await Html.PartialAsync("Sections/_ConsequenceSection", Model)
                                                    </div>
                                                </div>
                                            </div>

                                        </div>
                                    </div>
                                </div>
                            </div>

                        </div>
                    </div>
                </div>
            </div>
        </div>

        <div class="col-md-3">
            @* Risk Matrix Calculator - Right sidebar *@
            @* Copy from lines 2188-2254 *@
        </div>
    </div>
</div>
```

**Action Items**:
- [ ] Copy complete HTML from lines 2067-2255
- [ ] Replace ViewComponent calls with partial calls
- [ ] Extract inline scripts to `InherentRiskTab.js`
- [ ] Keep all IDs, classes unchanged

---

#### Step 2.2: Create InherentRiskTab.js
**Destination**: `src/GRC.Web.Mvc/wwwroot/view-resources/Areas/App/Views/RiskHazards/InherentRiskTab.js`

**Template**:
```javascript
/**
 * InherentRiskTab.js
 * Handles Inherent Risk tab functionality
 *
 * Dependencies: jQuery, RiskVC.Core.js, RiskVC.Causes.js, RiskVC.Consequences.js
 */

(function () {
    'use strict';

    // Namespace
    window.RiskVC = window.RiskVC || {};

    /**
     * Inherent Risk Tab Module
     */
    RiskVC.InherentRiskTab = {
        // Configuration
        config: {
            tabId: 'js_pill_border_icon-1',
            accordionId: 'js_demo_accordion-1',
            causeTabId: 'tab_direction-001',
            consequenceTabId: 'tab_direction-002'
        },

        // State
        state: {
            initialized: false,
            riskId: null
        },

        /**
         * Initialize the Inherent Risk tab
         * @param {Object} options - Configuration options
         * @param {number} options.riskId - Risk Hazard ID
         */
        init: function (options) {
            if (this.state.initialized) {
                console.warn('InherentRiskTab already initialized');
                return;
            }

            // Merge options
            $.extend(this.config, options || {});
            this.state.riskId = options.riskId;

            // Initialize causes and consequences sections
            RiskVC.Causes.init({
                riskId: this.state.riskId,
                mode: 'edit'
            });

            RiskVC.Consequences.init({
                riskId: this.state.riskId,
                mode: 'edit'
            });

            // Bind events
            this.bindEvents();

            this.state.initialized = true;
            console.log('InherentRiskTab initialized for Risk ID:', this.state.riskId);
        },

        /**
         * Bind tab-specific events
         */
        bindEvents: function () {
            var self = this;
            var tabSelector = '#' + self.config.tabId + self.state.riskId;

            // Tab shown event
            $(tabSelector).on('shown.bs.tab', function (e) {
                console.log('Inherent Risk tab shown');
                self.onTabShown();
            });

            // Accordion toggle
            $('#' + self.config.accordionId + self.state.riskId).on('shown.bs.collapse', function () {
                console.log('Accordion expanded');
            });

            // Copy any inline scripts from Default.cshtml lines 2067-2255 here
        },

        /**
         * Handle tab shown event
         */
        onTabShown: function () {
            // Refresh data if needed
            // Update UI
        },

        /**
         * Collect data from this tab
         * @returns {Object} Tab data
         */
        getData: function () {
            return {
                causes: RiskVC.Causes.getData(),
                consequences: RiskVC.Consequences.getData()
            };
        },

        /**
         * Validate tab data
         * @returns {boolean} Is valid
         */
        validate: function () {
            var causesValid = RiskVC.Causes.validate();
            var consequencesValid = RiskVC.Consequences.validate();
            return causesValid && consequencesValid;
        },

        /**
         * Reset tab to initial state
         */
        reset: function () {
            RiskVC.Causes.reset();
            RiskVC.Consequences.reset();
            this.state.initialized = false;
        }
    };

})();
```

**Action Items**:
- [ ] Extract all inline `<script>` tags from lines 2067-2255
- [ ] Move to appropriate methods in this file
- [ ] Test initialization

---

### Phase 3: Create Remaining Tabs

Follow the same pattern for remaining tabs:

#### Tab 2: Current Risk
- **Source**: Lines 2256-2368
- **File**: `Tabs/_CurrentRiskTab.cshtml`
- **JS**: `CurrentRiskTab.js`
- **Includes**: `_ControlSection.cshtml`

#### Tab 3: Mitigation & Residual Risk
- **Source**: Lines 2369-2446
- **File**: `Tabs/_MitigationResidualRiskTab.cshtml`
- **JS**: `MitigationResidualRiskTab.js`
- **Includes**: `_MitigationSection.cshtml`

#### Tab 4: Contingency Planning
- **Source**: Lines 2447-2515
- **File**: `Tabs/_ContingencyPlanningTab.cshtml`
- **JS**: `ContingencyPlanningTab.js`
- **Includes**: `_PostMitigationSection.cshtml`

#### Tab 5: Task Management
- **Source**: Lines 2516-2539
- **File**: `Tabs/_TaskManagementTab.cshtml`
- **JS**: `TaskManagementTab.js`

#### Tab 7: Link KPI/KRI
- **Source**: Lines 2549-2580
- **File**: `Tabs/_LinkKPITab.cshtml`
- **JS**: `LinkKPITab.js`

#### Tab 8: Estimated Loss Values
- **Source**: Lines 2581-2700
- **File**: `Tabs/_EstimatedLossValuesTab.cshtml`
- **JS**: `EstimatedLossValuesTab.js`

#### Tab 9: Risk Simulator
- **Source**: Lines 2701-end
- **File**: `Tabs/_RiskSimulatorTab.cshtml`
- **JS**: `RiskSimulatorTab.js`

---

### Phase 4: Create Main Entry Point

#### Create _RiskDataPartial.cshtml
**Destination**: `src/GRC.Web.Mvc/Areas/App/Views/RiskHazards/_RiskDataPartial.cshtml`

```cshtml
@using GRC.Web.Areas.App.Models.RiskHazards
@using GRC.Features
@using GRC.Authorization
@model CreateOrEditRiskHazardModalViewModel

@*
    Main Risk Data Partial - Refactored Implementation
    Replaces RiskVC ViewComponent with modular structure
    Single query loads all data, partials handle display
*@

@{
    var parts = Model.Currency.Split("-");
    string currencyCode = parts[0];
}

<div class="tab-content" id="v-pills-tabContent">

    <input type="hidden" id="currency" value="@currencyCode" />
    <input type="hidden" id="tagText@(Model.RiskHazard.Id)" value="@Model.RiskHazard.Description" />
    <input type="hidden" id="Hdesc@(Model.RiskHazard.Id)" value="@Model.RiskHazard.Description" />

    <div class="tab-pane fade active show" id="v-pills-H@(Model.RiskHazard.Id)" role="tabpanel" aria-labelledby="v-pills@(Model.RiskHazard.Id)">
        <div class="panel-content">

            @* Risk Rating Header - Lines 1912-2030 *@
            <div class="row mb-2">
                <div class="col-md-12">
                    <div id="MCR@(Model.RiskHazard.Id)" class="@(Model.RiskHazard.CurrentRiskRatingColor==null ? "" : "d-flex flex-wrap js-update-hdr-color")">
                        @* Copy risk rating badges HTML *@
                    </div>
                </div>
            </div>

            @* Tab Navigation - Lines 2034-2051 *@
            <div class="border px-3 pt-3 pb-0 rounded">
                <ul class="nav nav-pills" role="tablist">
                    <li class="nav-item">
                        <a class="nav-link active" data-toggle="tab" id="js1@(Model.RiskHazard.Id)" data-id="1"
                           href="#js_pill_border_icon-1@(Model.RiskHazard.Id)">@L("InherentRisk")</a>
                    </li>
                    <li class="nav-item">
                        <a class="nav-link" data-toggle="tab" id="js2@(Model.RiskHazard.Id)" data-id="2"
                           href="#js_pill_border_icon-2@(Model.RiskHazard.Id)">@L("CurrentRisk")</a>
                    </li>
                    <li class="nav-item">
                        <a class="nav-link @(Model.RiskHazard.IsBaseRiskAcceptable==1 ? "disabled" : "")"
                           data-toggle="tab" id="js3@(Model.RiskHazard.Id)" data-id="3"
                           href="#js_pill_border_icon-3@(Model.RiskHazard.Id)">@L("RiskMitigationandResidualRisk")</a>
                    </li>
                    <li class="nav-item">
                        <a class="nav-link" data-toggle="tab" data-id="4" id="js4@(Model.RiskHazard.Id)"
                           href="#js_pill_border_icon-4@(Model.RiskHazard.Id)">@L("ContingencyPlanning")</a>
                    </li>
                    <li class="nav-item">
                        <a class="nav-link" data-toggle="tab" id="js5@(Model.RiskHazard.Id)" data-id="5"
                           href="#js_pill_border_icon-5@(Model.RiskHazard.Id)">@L("TaskManagement")</a>
                    </li>
                    @if (IsFeatureEnabled(AppFeatures.KPIs) && IsGranted(AppPermissions.Pages_Administration_KPIs_Create))
                    {
                        <li class="nav-item">
                            <a class="nav-link" data-toggle="tab" id="js7@(Model.RiskHazard.Id)" data-id="7"
                               href="#js_pill_border_icon-7@(Model.RiskHazard.Id)">@L("LinkKPI/KRI")</a>
                        </li>
                    }
                    <li class="nav-item">
                        <a class="nav-link" data-toggle="tab" id="js8@(Model.RiskHazard.Id)" data-id="8"
                           href="#js_pill_border_icon-8@(Model.RiskHazard.Id)">@L("EstimatedLossValues")</a>
                    </li>
                    <li class="nav-item">
                        <a class="nav-link" data-toggle="tab" id="js9@(Model.RiskHazard.Id)" data-id="9"
                           href="#js_pill_border_icon-9@(Model.RiskHazard.Id)">@L("RiskSimulator")</a>
                    </li>
                </ul>

                <form name="RiskHazardInformationsForm@(Model.RiskHazard.Id)" role="form" novalidate class="form">
                    <input type="hidden" name="id" id="RiskHazardId" value="@Model.RiskHazard.Id" />
                    <input type="hidden" name="riskActivityId" value="@Model.RiskHazard.RiskActivityId" />
                    <input id="RiskHazard_Description" value="@Model.RiskHazard.Description" type="hidden" name="description" />

                    <div class="tab-content py-3">

                        @* Tab 1: Inherent Risk *@
                        @await Html.PartialAsync("Tabs/_InherentRiskTab", Model)

                        @* Tab 2: Current Risk *@
                        @await Html.PartialAsync("Tabs/_CurrentRiskTab", Model)

                        @* Tab 3: Mitigation & Residual Risk *@
                        @await Html.PartialAsync("Tabs/_MitigationResidualRiskTab", Model)

                        @* Tab 4: Contingency Planning *@
                        @await Html.PartialAsync("Tabs/_ContingencyPlanningTab", Model)

                        @* Tab 5: Task Management *@
                        @await Html.PartialAsync("Tabs/_TaskManagementTab", Model)

                        @* Tab 7: Link KPI/KRI *@
                        @if (IsFeatureEnabled(AppFeatures.KPIs) && IsGranted(AppPermissions.Pages_Administration_KPIs_Create))
                        {
                            @await Html.PartialAsync("Tabs/_LinkKPITab", Model)
                        }

                        @* Tab 8: Estimated Loss Values *@
                        @await Html.PartialAsync("Tabs/_EstimatedLossValuesTab", Model)

                        @* Tab 9: Risk Simulator *@
                        @await Html.PartialAsync("Tabs/_RiskSimulatorTab", Model)

                    </div>
                </form>
            </div>

        </div>
    </div>
</div>

@section Scripts {
    @* Section JavaScript Files *@
    <script src="~/view-resources/Areas/App/Views/RiskHazards/RiskVC.Core.js" asp-append-version="true"></script>
    <script src="~/view-resources/Areas/App/Views/RiskHazards/RiskVC.Causes.js" asp-append-version="true"></script>
    <script src="~/view-resources/Areas/App/Views/RiskHazards/RiskVC.Consequences.js" asp-append-version="true"></script>
    <script src="~/view-resources/Areas/App/Views/RiskHazards/RiskVC.Controls.js" asp-append-version="true"></script>
    <script src="~/view-resources/Areas/App/Views/RiskHazards/RiskVC.Mitigation.js" asp-append-version="true"></script>
    <script src="~/view-resources/Areas/App/Views/RiskHazards/RiskVC.PostMitigation.js" asp-append-version="true"></script>

    @* Tab JavaScript Files *@
    <script src="~/view-resources/Areas/App/Views/RiskHazards/InherentRiskTab.js" asp-append-version="true"></script>
    <script src="~/view-resources/Areas/App/Views/RiskHazards/CurrentRiskTab.js" asp-append-version="true"></script>
    <script src="~/view-resources/Areas/App/Views/RiskHazards/MitigationResidualRiskTab.js" asp-append-version="true"></script>
    <script src="~/view-resources/Areas/App/Views/RiskHazards/ContingencyPlanningTab.js" asp-append-version="true"></script>
    <script src="~/view-resources/Areas/App/Views/RiskHazards/TaskManagementTab.js" asp-append-version="true"></script>
    <script src="~/view-resources/Areas/App/Views/RiskHazards/LinkKPITab.js" asp-append-version="true"></script>
    <script src="~/view-resources/Areas/App/Views/RiskHazards/EstimatedLossValuesTab.js" asp-append-version="true"></script>
    <script src="~/view-resources/Areas/App/Views/RiskHazards/RiskSimulatorTab.js" asp-append-version="true"></script>
}
```

---

## Usage Instructions

### How to Call the New Implementation

**OLD WAY** (Current RiskVC ViewComponent):
```cshtml
@await Component.InvokeAsync(typeof(RiskViewComponent), new { Id = riskId, Type = 1, IsRisk = true })
```

**NEW WAY** (Refactored Partial View):
```cshtml
@await Html.PartialAsync("_RiskDataPartial", model)
```

**From Controller**:
```csharp
// In _CreateOrEditModal.cshtml or UpdateModal.cshtml
var result = await _riskHazardsController.RiskDataPartial(riskId);
// Returns PartialViewResult with complete model
```

---

## Testing Checklist

After implementation, verify:

- [ ] All 5 section partials display correctly
- [ ] All 8 tab partials load without errors
- [ ] Tab navigation works (clicking tabs switches content)
- [ ] Section JS files initialize properly (Causes, Consequences, Controls, Mitigation, PostMitigation)
- [ ] Tab JS files initialize properly
- [ ] Repeater functionality works (Add/Delete items)
- [ ] AI "Ask Zaki" button works
- [ ] Risk calculator works
- [ ] Data saves correctly
- [ ] No console errors
- [ ] Performance improved (single query vs multiple)

---

## Benefits of Refactored Architecture

### Before (Current):
❌ Single 5,071-line file
❌ Inline scripts everywhere
❌ Type-based conditional logic
❌ Multiple database queries
❌ Hard to maintain
❌ Difficult to test

### After (Refactored):
✅ Modular structure (5 sections + 8 tabs)
✅ External JavaScript files
✅ No conditional logic
✅ Single database query
✅ Easy to maintain
✅ Easy to test
✅ Reusable components
✅ Better performance

---

## Estimated Time

- **Phase 1** (5 section partials): 2-3 hours
- **Phase 2** (First 2 tabs + JS): 2-3 hours
- **Phase 3** (Remaining 6 tabs + JS): 4-5 hours
- **Phase 4** (Main partial + testing): 2 hours
- **Total**: 10-13 hours

---

## Next Steps

1. ✅ Controller method created
2. ✅ Enum created
3. ⏭️ Create 5 section partials (follow templates above)
4. ⏭️ Create 8 tab partials (follow pattern from Inherent Risk example)
5. ⏭️ Create 8 tab JS files (follow pattern from InherentRiskTab.js)
6. ⏭️ Create main `_RiskDataPartial.cshtml`
7. ⏭️ Test thoroughly
8. ⏭️ Replace old RiskVC calls with new partial calls
9. ⏭️ Remove old RiskVC ViewComponent once confirmed working

---

## Support

If you encounter issues:
1. Check browser console for JavaScript errors
2. Verify all partial paths are correct
3. Ensure JS files are loaded in correct order (Core → Sections → Tabs)
4. Check that Model data is populated correctly
5. Test each section/tab individually

---

**Document Version**: 1.0
**Created**: 2025-11-02
**Status**: Implementation Guide Ready ✅
