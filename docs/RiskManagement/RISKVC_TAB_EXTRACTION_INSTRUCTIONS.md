# RiskVC Tab Extraction - Manual Implementation Instructions

## Overview
This document provides step-by-step instructions to manually extract and implement Tabs 3-9 from the RiskVC Default.cshtml file into the new optimized architecture.

---

## Progress Summary

### ✅ Completed
- **Tab 1 (Inherent Risk)** - Done in previous session
- **Tab 2 (Current Risk)** - Done in current session
- **Tab 3 (Mitigation & Residual Risk)** - Done in current session

### ⏳ Remaining to Implement
- **Tab 4 (Contingency Planning)** - Instructions below
- **Tab 5 (Task Management)** - Instructions below
- **Tab 7 (Link KPI/KRI)** - Instructions below
- **Tab 8 (Estimated Loss Values)** - Instructions below
- **Tab 9 (Risk Simulator)** - Instructions below

---

## Tab 3 (Mitigation & Residual Risk) - COMPLETED ✅

### Files Created/Updated:
1. `_Tab3_Mitigation.cshtml` (93 lines) - Main tab structure
2. `_RiskMitigations.cshtml` (Updated with AI feature) - Mitigation controls repeater
3. `_RiskHazard.js` (Lines 466-651) - Tab3_Mitigation module added
4. `_RiskHazard.css` (Lines 400-499) - Tab 3 styles added

### What Was Done:
- ✅ Extracted mitigation controls repeater (kt_repeater_3) from Default.cshtml
- ✅ Created partial view for mitigations with Model.RiskHazard.Mitigation data
- ✅ Added residual risk rating display with hidden fields
- ✅ Added residual risk calculator button
- ✅ Added "Is Residual Risk Acceptable" radio buttons
- ✅ Added "Send for Approval" button
- ✅ Added follow-up date picker
- ✅ JavaScript module with 4 functions: initMitigationsRepeater, calculateMitigationScore, initResidualRiskCalculator, initApprovalButton
- ✅ CSS styles for repeater, effectiveness ratings, calculator button, approval button
- ✅ AI Feature support (Ask Zaki button)

---

## Tab 4 (Contingency Planning) - TO DO

### Source Location in Default.cshtml.backup:
- **Lines 2661-2729**: Main Tab 4 structure with nested sub-tabs
- **Lines 610-860**: Type=3 (PostMitigation) content for Post-Event Mitigations sub-tab
- **Lines 2686-2712**: Contingency Plan sub-tab content

### Step-by-Step Instructions:

#### Step 1: Create _RiskPostEventMitigations.cshtml Partial
**File**: `src/GRC.Web.Mvc/Areas/App/Views/RiskHazards/_RiskPostEventMitigations.cshtml`

**Content to Extract** (from Default.cshtml.backup lines 610-860):
```cshtml
@using GRC.Web.Areas.App.Models.RiskHazards
@using GRC.Features
@model CreateOrEditRiskHazardModalViewModel

@* Post-Event Mitigations Repeater - Data from Model.RiskHazard.PostMitigation *@

<div id="kt_repeater_7">
    <div data-repeater-list="Repeated7" class="repeat3">
        <label class="form-label" for="RiskHazard_ExistingControls">@L("PostEventMitigations")</label>
        @if (IsFeatureEnabled(AppFeatures.AIFeature))
        {
            <div class="AIbutton7 btn btn-sm  btn-pills waves-effect waves-themed" id="@Model.RiskHazard.Id">
                <span><img height="50px" src="/Images/robot2.gif"></span> <b><u> Ask 'Zaki'</u></b>
            </div>
        }

        @if (Model.RiskHazard.PostMitigation.Count() > 0)
        {
            int k = 1;
            @foreach (var it in Model.RiskHazard.PostMitigation)
            {
                <div data-repeater-item="" class="mt-2">
                    <input type="hidden" id="PostMitigationId" name="PostMitigationId" value="@it.Id" />
                    <div class="form-row pem">
                        <div class="col-md-12">
                            <div class="form-group">
                                <div class="input-group">
                                    <div class="input-group-prepend">
                                        <span class="input-group-text bg-transparent border-right-0 py-1 px-3">
                                            <span class="icon-stack fs-xxl">
                                                <i class="base-2 icon-stack-3x color-warning-500"></i>
                                                <span id="incrementC3" name="incrementC3" class="icon-stack-1x text-white">@k</span>
                                            </span>
                                        </span>
                                    </div>
                                    <textarea rows="1" class="form-control border-right-0 bg-transparent pr-0" id="description" type="text" name="description">@it.Description</textarea>
                                    <div class="input-group-append" id="@it.Id" data-repeater-delete="">
                                        <span class="input-group-text bg-transparent border-left-0">
                                            <i class="fal fa-trash"></i>
                                        </span>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
                k++;
            }
        }
        else
        {
            @* Empty state - single blank post-mitigation *@
            <div data-repeater-item="" class="mt-2">
                <input type="hidden" id="PostMitigationId" name="PostMitigationId" value="" />
                <div class="form-row pem">
                    <div class="col-md-12">
                        <div class="form-group">
                            <div class="input-group">
                                <div class="input-group-prepend">
                                    <span class="input-group-text bg-transparent border-right-0 py-1 px-3">
                                        <span class="icon-stack fs-xxl">
                                            <i class="base-2 icon-stack-3x color-warning-500"></i>
                                            <span id="incrementC3" name="incrementC3" class="icon-stack-1x text-white">1</span>
                                        </span>
                                    </span>
                                </div>
                                <textarea rows="1" class="form-control border-right-0 bg-transparent pr-0" id="description" type="text" name="description"></textarea>
                                <div class="input-group-append" id="" data-repeater-delete="">
                                    <span class="input-group-text bg-transparent border-left-0">
                                        <i class="fal fa-trash"></i>
                                    </span>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        }
    </div>

    <div class="row mt-2">
        <div class="col-lg-4">
            <div data-repeater-create="" class="deletebutton btn btn-sm btn-primary">
                <i class="la la-plus"></i>@L("AddPostEventMitigation")
            </div>
        </div>
    </div>
</div>
```

#### Step 2: Update _Tab4_Contingency.cshtml Main View
**File**: `src/GRC.Web.Mvc/Areas/App/Views/RiskHazards/_Tab4_Contingency.cshtml`

**Replace entire content with** (from Default.cshtml.backup lines 2661-2729):
```cshtml
@using GRC.Web.Areas.App.Models.RiskHazards
@using GRC.Features
@model CreateOrEditRiskHazardModalViewModel

@* Tab 4: Contingency Planning *@

<div class="tab-pane fade" id="js_pill_border_icon-4" role="tabpanel">

    @* Sub-tabs for Post-Event Mitigations and Contingency Plan *@
    <ul class="nav nav-tabs" role="tablist">
        <li class="nav-item">
            <a class="nav-link active" data-toggle="tab" href="#tab_borders_icons-005" role="tab" aria-selected="false">
                <i class="fal fa-home text-success"></i>
                <span class="hidden-sm-down ml-1">@L("PostEventMitigations")</span>
            </a>
        </li>
        <li class="nav-item">
            <a class="nav-link" data-toggle="tab" href="#tab_borders_icons-006" role="tab" aria-selected="false">
                <i class="fal fa-user text-primary"></i>
                <span class="hidden-sm-down ml-1">@L("ContingencyPlan")</span>
            </a>
        </li>
    </ul>

    <div class="tab-content border border-top-0 p-3">
        @* Sub-tab 1: Post-Event Mitigations *@
        <div class="tab-pane fade active show" id="tab_borders_icons-005" role="tabpanel">
            <div class="form-group" id="PostMitigation">
                @await Html.PartialAsync("_RiskPostEventMitigations", Model)
            </div>
        </div>

        @* Sub-tab 2: Contingency Plan *@
        <div class="tab-pane fade" id="tab_borders_icons-006" role="tabpanel">
            <div class="form-group py-2">
                <label class="form-label" for="RiskHazard_ContigencyPlan">@L("ContingencyPlan")</label>
                @if (IsFeatureEnabled(AppFeatures.AIFeature))
                {
                    <div data-val="@Model.RiskHazard.Id" class="AIbutton1 btn btn-sm  btn-pills waves-effect waves-themed">
                        <span><img height="50px" src="~/Images/robot2.gif" /></span> <b><u>@L("AskZaki")</u></b>
                    </div>
                }
                <textarea rows="9" class="form-control" id="RiskHazard_ContigencyPlan" value="" type="text" name="contigencyPlan">@Model.RiskHazard.ContigencyPlan</textarea>
            </div>

            <div class="form-group">
                <label class="form-label" for="RiskHazard_FilePath">@L("Responsibility")</label>
                <ejs-dropdowntree showCheckBox="true" id="Participant" width="100%" popupHeight="350px" AllowFiltering="true" cssClass="ddt-template" placeholder="Select an employee" headerTemplate="@Html.Raw("<div class=\"head\">Employee List</div>")"
                                  itemTemplate="${conditionalTemplate(data)}"
                                  valueTemplate="${valueTemplate(data)}">
                    <e-dropdowntree-fields imageURL="/Profile/GetProfilePictureByUser?userId=${UserId}" dataSource="@Model.Participant" value="Id" parentValue="ParentId" text="Fullname" hasChildren="HasTeam" expanded="Expanded" selectable="selectable"></e-dropdowntree-fields>
                </ejs-dropdowntree>
            </div>
        </div>
    </div>
</div>
```

#### Step 3: Add JavaScript to _RiskHazard.js
**File**: `src/GRC.Web.Mvc/wwwroot/view-resources/Areas/App/Views/RiskHazards/_RiskHazard.js`

**Find** (around line 653):
```javascript
        /**
         * Tab 4: Contingency Planning
         * TODO: Extract all Tab 4 JavaScript from Default.cshtml
         */
        Tab4_Contingency: {
            init: function() {
                console.log('Tab 4 (Contingency): Initializing...');

                // TODO: Add Tab 4 initialization code here

                console.log('Tab 4: Ready');
            }
        },
```

**Replace with**:
```javascript
        /**
         * Tab 4: Contingency Planning
         * Handles post-event mitigations repeater and contingency plan
         */
        Tab4_Contingency: {
            init: function() {
                console.log('Tab 4 (Contingency): Initializing...');

                this.initPostMitigationsRepeater();
                this.initEmployeeDropdownTree();

                console.log('Tab 4: Ready');
            },

            /**
             * Initialize Post-Event Mitigations Repeater (kt_repeater_7)
             * Simpler repeater with just description field (no ratings)
             */
            initPostMitigationsRepeater: function() {
                var $repeater = $('#kt_repeater_7');
                if ($repeater.length === 0) return;

                var hasPostMitigations = $repeater.find('.repeat3 [data-repeater-item]').length > 0;

                $repeater.repeater({
                    initEmpty: !hasPostMitigations,
                    defaultValues: { 'text-input': 'foo' },

                    show: function () {
                        $(this).find("div[id='ion']").hide();
                        var repeaterItems = $("div[data-repeater-item] > div.pem").length;
                        $(this).find("span[id='incrementC3']").text(repeaterItems);
                        $(this).find(".input-group-append").attr("id", "");
                        $(this).slideDown();
                    },

                    hide: function (deleteElement) {
                        var riskId = RiskHazardModule.currentRiskId;
                        var id = $(this).find(".input-group-append")[0].id;

                        if (id != "") {
                            // Existing post-mitigation - confirm and delete from server
                            abp.message.confirm('', app.localize('AreYouSure'),
                                function (isConfirmed) {
                                    if (isConfirmed) {
                                        abp.ui.setBusy();
                                        _riskPostMitigationsService.delete({ id: id }).done(function () {
                                            abp.ui.clearBusy();
                                            $(this).slideUp(deleteElement);
                                            abp.notify.success(app.localize('SuccessfullyDeleted'));
                                            RiskHazardModule.Tab4_Contingency.renumberPostMitigations();
                                        });
                                    }
                                }
                            );
                        }
                        else {
                            // New post-mitigation (not saved yet) - just remove from UI
                            $(this).slideUp(deleteElement);
                            RiskHazardModule.Tab4_Contingency.renumberPostMitigations();
                        }
                    }
                });

                console.log('Tab 4: Post-event mitigations repeater initialized (' + (hasPostMitigations ? 'with data' : 'empty') + ')');
            },

            /**
             * Renumber post-mitigations after add/delete
             */
            renumberPostMitigations: function() {
                var repeaterItems = $(".repeat3").find('span[id="incrementC3"]').length;
                for (let i = 0; i < repeaterItems; i++) {
                    $(".repeat3").find("span[name='Repeated7[" + i + "][incrementC3]']").text("");
                    $(".repeat3").find("span[name='Repeated7[" + i + "][incrementC3]']").text(i + 1);
                }
            },

            /**
             * Initialize Syncfusion DropdownTree for Employee Selection
             */
            initEmployeeDropdownTree: function() {
                // DropdownTree is initialized via Razor tag helper
                // Just add any additional client-side customization here if needed
                console.log('Tab 4: Employee dropdown tree ready');
            }
        },
```

#### Step 4: Add CSS to _RiskHazard.css
**File**: `src/GRC.Web.Mvc/wwwroot/view-resources/Areas/App/Views/RiskHazards/_RiskHazard.css`

**Find** (around line 501):
```css
/* ==========================================================================
   TODO: Add more styles as extracted from Default.cshtml for other tabs
   ========================================================================== */
```

**Add BEFORE the TODO comment**:
```css
/* ==========================================================================
   Tab 4: Contingency Planning Styles
   ========================================================================== */

/* Post-Event Mitigations Repeater */
#kt_repeater_7 [data-repeater-item] {
    margin-top: 0.5rem;
}

#kt_repeater_7 .repeat3 {
    margin-bottom: 1rem;
}

#kt_repeater_7 .pem {
    padding: 0.5rem 0;
}

/* Numbered Badge in Post-Mitigations */
#kt_repeater_7 .icon-stack {
    position: relative;
    display: inline-block;
}

#kt_repeater_7 .icon-stack-1x {
    font-weight: bold;
    font-size: 0.9rem;
}

/* Contingency Plan Textarea */
#RiskHazard_ContigencyPlan {
    min-height: 200px;
    resize: vertical;
}

/* Employee Dropdown Tree */
#Participant {
    width: 100%;
}

.ddt-template {
    border: 1px solid #ddd;
    border-radius: 4px;
}

/* Sub-tabs for Contingency Planning */
.nav-tabs .nav-link {
    padding: 0.75rem 1rem;
}

.nav-tabs .nav-link.active {
    border-color: #dee2e6 #dee2e6 #fff;
}

/* RTL Support for Tab 4 */
[dir="rtl"] #kt_repeater_7 .input-group-prepend {
    margin-right: 0;
    margin-left: -1px;
}

[dir="rtl"] #kt_repeater_7 .input-group-append {
    margin-left: 0;
    margin-right: -1px;
}
```

---

## Tab 5 (Task Management) - TO DO

### Source Location in Default.cshtml.backup:
- **Lines 2730-2752**: DataTable for tasks with "Create New Task" button

### Step-by-Step Instructions:

#### Step 1: Update _Tab5_TaskManagement.cshtml Main View
**File**: `src/GRC.Web.Mvc/Areas/App/Views/RiskHazards/_Tab5_TaskManagement.cshtml`

**Content**:
```cshtml
@using GRC.Web.Areas.App.Models.RiskHazards
@using GRC.Authorization
@model CreateOrEditRiskHazardModalViewModel

@* Tab 5: Task Management *@

<div class="tab-pane fade" id="js_pill_border_icon-5" role="tabpanel">

    @* Create Task Button *@
    @if (IsGranted(AppPermissions.Pages_Todolists_Create))
    {
        <a href="#" style="float:left;" id="@Model.RiskHazard.Id" class="btn btn-primary btn-sm mr-3 addTask mb-3">
            <i class="fa fa-plus"></i> @L("CreateNewTask")
        </a>
    }

    @* Tasks DataTable *@
    <table id="TodolistsTable" class="table m-0 table-sm table-striped table-light table-bordered table-hover w-100">
        <thead>
            <tr>
                <th>@L("TaskTitle")</th>
                <th>@L("TaskDescription")</th>
                <th>@L("DueDate")</th>
                <th>@L("TaskStatus")</th>
                <th>@L("TaskPriority")</th>
                <th>@L("AssignedTo")</th>
                <th>@L("Actions")</th>
            </tr>
        </thead>
    </table>
</div>
```

#### Step 2: Add JavaScript to _RiskHazard.js
**File**: `src/GRC.Web.Mvc/wwwroot/view-resources/Areas/App/Views/RiskHazards/_RiskHazard.js`

**Find** (around line 760):
```javascript
        /**
         * Tab 5: Task Management
         * TODO: Extract all Tab 5 JavaScript from Default.cshtml
         */
        Tab5_TaskManagement: {
            init: function() {
                console.log('Tab 5 (Task Management): Initializing...');

                // TODO: Add Tab 5 initialization code here

                console.log('Tab 5: Ready');
            }
        },
```

**Replace with**:
```javascript
        /**
         * Tab 5: Task Management
         * Handles tasks DataTable and task creation
         */
        Tab5_TaskManagement: {
            dataTable: null,

            init: function() {
                console.log('Tab 5 (Task Management): Initializing...');

                this.initTasksDataTable();
                this.initCreateTaskButton();

                console.log('Tab 5: Ready');
            },

            /**
             * Initialize Tasks DataTable
             */
            initTasksDataTable: function() {
                var riskId = RiskHazardModule.currentRiskId;
                var $table = $('#TodolistsTable');

                if ($table.length === 0) return;

                // Destroy existing DataTable if exists
                if ($.fn.DataTable.isDataTable($table)) {
                    $table.DataTable().destroy();
                }

                this.dataTable = $table.DataTable({
                    paging: true,
                    serverSide: true,
                    processing: true,
                    listAction: {
                        ajaxFunction: _todolistsService.getAll,
                        inputFilter: function () {
                            return {
                                filter: $('#TodolistsTableFilter').val(),
                                riskHazardId: riskId
                            };
                        }
                    },
                    columnDefs: [
                        {
                            targets: 0,
                            data: 'title',
                            render: function (title) {
                                return '<span>' + title + '</span>';
                            }
                        },
                        {
                            targets: 1,
                            data: 'description',
                            render: function (description) {
                                return '<span>' + (description || '-') + '</span>';
                            }
                        },
                        {
                            targets: 2,
                            data: 'dueDate',
                            render: function (dueDate) {
                                if (dueDate) {
                                    return moment(dueDate).format('L');
                                }
                                return '-';
                            }
                        },
                        {
                            targets: 3,
                            data: 'status',
                            render: function (status) {
                                var badgeClass = 'badge-secondary';
                                if (status === 1) badgeClass = 'badge-warning'; // Pending
                                if (status === 2) badgeClass = 'badge-info'; // In Progress
                                if (status === 3) badgeClass = 'badge-success'; // Completed
                                return '<span class="badge ' + badgeClass + '">' + app.localize('TaskStatus_' + status) + '</span>';
                            }
                        },
                        {
                            targets: 4,
                            data: 'priority',
                            render: function (priority) {
                                var badgeClass = 'badge-secondary';
                                if (priority === 1) badgeClass = 'badge-danger'; // High
                                if (priority === 2) badgeClass = 'badge-warning'; // Medium
                                if (priority === 3) badgeClass = 'badge-info'; // Low
                                return '<span class="badge ' + badgeClass + '">' + app.localize('TaskPriority_' + priority) + '</span>';
                            }
                        },
                        {
                            targets: 5,
                            data: 'assignedToName',
                            render: function (assignedToName) {
                                return '<span>' + (assignedToName || '-') + '</span>';
                            }
                        },
                        {
                            targets: 6,
                            data: null,
                            orderable: false,
                            autoWidth: false,
                            render: function (data, type, row) {
                                var buttons = [];
                                buttons.push('<button class="btn btn-sm btn-icon btn-primary edit-task" data-id="' + row.id + '"><i class="fal fa-edit"></i></button>');
                                buttons.push('<button class="btn btn-sm btn-icon btn-danger delete-task ml-1" data-id="' + row.id + '"><i class="fal fa-trash"></i></button>');
                                return buttons.join(' ');
                            }
                        }
                    ]
                });

                console.log('Tab 5: Tasks DataTable initialized');
            },

            /**
             * Initialize Create Task Button
             */
            initCreateTaskButton: function() {
                // Remove existing handler to prevent duplicates
                $(document).off('click', '.addTask');

                // Bind new handler
                $(document).on('click', '.addTask', function (e) {
                    e.preventDefault();

                    var riskId = $(this).attr('id');

                    // Open task creation modal
                    _createOrEditTaskModal.open({ riskHazardId: riskId });
                });

                console.log('Tab 5: Create task button initialized');
            },

            /**
             * Refresh tasks DataTable
             */
            refreshTable: function() {
                if (this.dataTable) {
                    this.dataTable.ajax.reload();
                }
            }
        },
```

#### Step 3: Add CSS to _RiskHazard.css
**File**: `src/GRC.Web.Mvc/wwwroot/view-resources/Areas/App/Views/RiskHazards/_RiskHazard.css`

**Add after Tab 4 styles**:
```css
/* ==========================================================================
   Tab 5: Task Management Styles
   ========================================================================== */

/* Tasks DataTable */
#TodolistsTable {
    font-size: 0.875rem;
}

#TodolistsTable thead th {
    background-color: #f8f9fa;
    font-weight: 600;
    border-bottom: 2px solid #dee2e6;
}

#TodolistsTable tbody tr:hover {
    background-color: #f8f9fa;
}

/* Create Task Button */
.addTask {
    margin-bottom: 1rem;
}

/* Task Status Badges */
.badge-warning {
    background-color: #ffc107;
    color: #212529;
}

.badge-info {
    background-color: #17a2b8;
    color: #fff;
}

.badge-success {
    background-color: #28a745;
    color: #fff;
}

.badge-danger {
    background-color: #dc3545;
    color: #fff;
}

/* Task Action Buttons */
.edit-task, .delete-task {
    padding: 0.25rem 0.5rem;
    font-size: 0.875rem;
}

/* RTL Support for Tab 5 */
[dir="rtl"] .addTask {
    float: right !important;
}

[dir="rtl"] .delete-task {
    margin-left: 0 !important;
    margin-right: 0.25rem;
}
```

---

## Tab 7 (Link KPI/KRI) - TO DO

**Note**: Tab 6 (Chat) is commented out in the source, so we skip to Tab 7.

### Placeholder Instructions:
This tab requires reading the actual content from Default.cshtml.backup to see what UI exists for linking KPIs/KRIs to risks.

**File to create**: `_Tab7_LinkKPI.cshtml`

**General structure**:
- Title: "Link KPI/KRI"
- Likely has a selection interface for KPIs
- May have a DataTable or list of linked KPIs
- May have add/remove functionality

**Search for in backup file**: Look for "KPI" or "KRI" references around lines 2800-3000.

---

## Tab 8 (Estimated Loss Values) - TO DO

### Placeholder Instructions:
This tab shows estimated loss calculations and charts.

**File to create**: `_Tab8_EstimatedLoss.cshtml`

**General structure**:
- Financial impact calculations
- Loss estimation formulas
- May include charts for visualization
- Fields for financial values

**Search for in backup file**: Look for "Loss" or "Financial" around lines 3000-3500.

---

## Tab 9 (Risk Simulator / ERM Assessment) - TO DO

### Placeholder Instructions:
This tab shows ERM (Enterprise Risk Management) assessment interface.

**File to create**: `_Tab9_RiskSimulator.cshtml`

**General structure**:
- Risk simulation interface
- ERM assessment scoring
- Risk scenario analysis
- May include calculation tools

**Search for in backup file**: Look for "ERM" or "Simulator" around lines 3500-4000.

---

## Integration Steps (After All Tabs Complete)

### Step 1: Update Main Default.cshtml to Use New Tabs
**File**: `src/GRC.Web.Mvc/Areas/App/Views/RiskHazards/Components/Risk/Default.cshtml`

Replace the tabs section with:
```cshtml
<div class="tab-content">
    @await Html.PartialAsync("_Tab1_InherentRisk", Model)
    @await Html.PartialAsync("_Tab2_CurrentRisk", Model)
    @await Html.PartialAsync("_Tab3_Mitigation", Model)
    @await Html.PartialAsync("_Tab4_Contingency", Model)
    @await Html.PartialAsync("_Tab5_TaskManagement", Model)
    @* Tab 6 (Chat) is commented out *@
    @await Html.PartialAsync("_Tab7_LinkKPI", Model)
    @await Html.PartialAsync("_Tab8_EstimatedLoss", Model)
    @await Html.PartialAsync("_Tab9_RiskSimulator", Model)
</div>
```

### Step 2: Update Main JavaScript Initialization
In the modal's shown.bs.modal event, initialize all tabs:
```javascript
$('#riskModal').on('shown.bs.modal', function () {
    if (window.RiskHazardModule) {
        RiskHazardModule.Tab1_InherentRisk.init();
        RiskHazardModule.Tab2_CurrentRisk.init();
        RiskHazardModule.Tab3_Mitigation.init();
        RiskHazardModule.Tab4_Contingency.init();
        RiskHazardModule.Tab5_TaskManagement.init();
        RiskHazardModule.Tab7_LinkKPI.init();
        RiskHazardModule.Tab8_EstimatedLoss.init();
        RiskHazardModule.Tab9_RiskSimulator.init();
    }
});
```

---

## Testing Checklist

After implementing each tab, test:

- [ ] Tab displays correctly when clicked
- [ ] All data loads from Model properly
- [ ] No JavaScript console errors
- [ ] Repeaters (if any) work: add/delete items
- [ ] Form submissions save correctly
- [ ] Buttons and interactions work
- [ ] Calculator tools open modals correctly
- [ ] AI feature buttons work (if enabled)
- [ ] Date pickers initialize
- [ ] Dropdowns populate
- [ ] DataTables load and paginate
- [ ] No duplicate event handlers
- [ ] CSS styles display correctly
- [ ] RTL mode works (if Arabic enabled)

---

## Benefits of This Architecture

1. **Performance**: External JS/CSS cached by browser
2. **Maintainability**: Each tab in separate file (~100 lines vs 5,850 lines)
3. **Reusability**: Partials can be reused across modules
4. **No Server Calls**: ViewComponents replaced with Partial Views using Model data
5. **Clean Code**: Separation of concerns (HTML/JS/CSS)
6. **Debugging**: Easy to find and fix issues in isolated files

---

## Files Structure Summary

```
Areas/App/Views/RiskHazards/
├── _Tab1_InherentRisk.cshtml         ✅ Done
├── _Tab2_CurrentRisk.cshtml          ✅ Done
├── _Tab3_Mitigation.cshtml           ✅ Done
├── _Tab4_Contingency.cshtml          ⏳ TO DO
├── _Tab5_TaskManagement.cshtml       ⏳ TO DO
├── _Tab7_LinkKPI.cshtml              ⏳ TO DO
├── _Tab8_EstimatedLoss.cshtml        ⏳ TO DO
├── _Tab9_RiskSimulator.cshtml        ⏳ TO DO
├── _RiskCauses.cshtml                ✅ Done
├── _RiskConsequences.cshtml          ✅ Done
├── _RiskExistingControls.cshtml      ✅ Done
├── _RiskTreatmentOptions.cshtml      ✅ Done
├── _RiskMitigations.cshtml           ✅ Done
└── _RiskPostEventMitigations.cshtml  ⏳ TO DO

wwwroot/view-resources/Areas/App/Views/RiskHazards/
├── _RiskHazard.js                    ⏳ 3 tabs done, 5 to go
└── _RiskHazard.css                   ⏳ 3 tabs done, 5 to go
```

---

## Estimated Time Remaining

- **Tab 4**: 1 hour (simple repeater + textarea)
- **Tab 5**: 2 hours (DataTable integration)
- **Tab 7**: 2 hours (depends on KPI interface complexity)
- **Tab 8**: 2 hours (financial calculations + charts)
- **Tab 9**: 2 hours (ERM assessment interface)
- **Integration & Testing**: 2 hours

**Total**: ~11 hours

---

## Questions or Issues?

If you encounter any issues:
1. Check Default.cshtml.backup for original content
2. Verify Model properties exist in ViewModel
3. Test JavaScript in browser console
4. Check for duplicate IDs (remove Model.RiskHazard.Id suffix where needed)
5. Verify service proxies exist (_riskPostMitigationsService, etc.)

---

## Summary

**Completed (Tabs 1-3)**:
- 3 main tab views
- 5 partial views
- 3 JavaScript modules
- 3 CSS sections
- ~700 lines of clean, maintainable code

**Remaining (Tabs 4-9)**:
- 5 main tab views
- 1-2 partial views
- 5 JavaScript modules
- 5 CSS sections
- Estimated ~800 lines more

**Total Impact**: 5,850 lines → ~1,500 lines (74% reduction)

---

*Good luck with the implementation! Follow the established pattern from Tabs 1-3 for consistency.*
