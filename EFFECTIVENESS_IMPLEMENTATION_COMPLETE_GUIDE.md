# Control Effectiveness - Complete Implementation Guide

## ✅ What's Done

1. ✅ **Partial Views Updated** - Badge + Evaluate button only
2. ✅ **Modal Created** - `_ControlEffectivenessModal.cshtml`
3. ✅ **ViewModel Created** - `ControlEffectivenessModalViewModel.cs`
4. ✅ **JavaScript Module** - Has traffic light handlers, save function

---

## 🎯 What You Need to Implement

### Step 1: Add Database Fields (If Not Already Done)

```sql
-- RiskControls Table
ALTER TABLE [dbo].[RiskControls] ADD
    [ControlName] NVARCHAR(500) NULL,
    [ControlCategory] NVARCHAR(100) NULL,
    [ControlType] NVARCHAR(100) NULL,
    [ControlFrequency] NVARCHAR(100) NULL,
    [Responsibility] BIGINT NULL,  -- You said you already added this as UserId
    [AssessmentMode] NVARCHAR(50) NULL,
    [Question1Answer] NVARCHAR(10) NULL,
    [Question2Answer] NVARCHAR(10) NULL,
    [Question3Answer] NVARCHAR(10) NULL,
    [Question4Answer] NVARCHAR(10) NULL,
    [ControlEvalData] NVARCHAR(MAX) NULL;

-- Update ControlLimit to support 4 levels (1=Ineffective, 2=Weak, 3=Moderate, 4=Strong)

-- RiskMitigations Table
ALTER TABLE [dbo].[RiskMitigations] ADD
    [ControlName] NVARCHAR(500) NULL,
    [ControlCategory] NVARCHAR(100) NULL,
    [ControlType] NVARCHAR(100) NULL,
    [ControlFrequency] NVARCHAR(100) NULL,
    [Responsibility] BIGINT NULL,
    [AssessmentMode] NVARCHAR(50) NULL,
    [Question1Answer] NVARCHAR(10) NULL,
    [Question2Answer] NVARCHAR(10) NULL,
    [Question3Answer] NVARCHAR(10) NULL,
    [Question4Answer] NVARCHAR(10) NULL,
    [MitigationEvalData] NVARCHAR(MAX) NULL;
```

---

### Step 2: Update C# Entities

**File**: `src/GRC.Core/RiskManagement/Control.cs`

```csharp
public class Control : FullAuditedEntity<long>, IMustHaveTenant
{
    // Existing fields...
    public int? ControlLimit { get; set; }  // 1-4 now

    // NEW: Effectiveness fields
    public string ControlName { get; set; }
    public string ControlCategory { get; set; }
    public string ControlType { get; set; }
    public string ControlFrequency { get; set; }
    public long? Responsibility { get; set; }  // UserId
    public string AssessmentMode { get; set; }
    public string Question1Answer { get; set; }
    public string Question2Answer { get; set; }
    public string Question3Answer { get; set; }
    public string Question4Answer { get; set; }
    public string ControlEvalData { get; set; }
}
```

**File**: `src/GRC.Core/RiskManagement/Mitigation.cs`

```csharp
public class Mitigation : FullAuditedEntity<long>, IMustHaveTenant
{
    // Existing fields...
    public int? ControlLimit { get; set; }  // 1-4 now

    // NEW: Effectiveness fields
    public string ControlName { get; set; }
    public string ControlCategory { get; set; }
    public string ControlType { get; set; }
    public string ControlFrequency { get; set; }
    public long? Responsibility { get; set; }
    public string AssessmentMode { get; set; }
    public string Question1Answer { get; set; }
    public string Question2Answer { get; set; }
    public string Question3Answer { get; set; }
    public string Question4Answer { get; set; }
    public string MitigationEvalData { get; set; }
}
```

---

### Step 3: Update Modal HTML with Traffic Light

**File**: `src/GRC.Web.Mvc/Areas/App/Views/RiskHazards/_ControlEffectivenessModal.cshtml`

Find the Quick Assessment section and replace the large cards with this traffic light:

```cshtml
@model GRC.Web.Areas.App.Models.RiskHazards.ControlEffectivenessModalViewModel

<div id="controlEffectivenessModal" class="modal fade" tabindex="-1" role="dialog">
    <div class="modal-dialog modal-xl">
        <div class="modal-content">
            <div class="modal-header">
                <h5 class="modal-title">Control Effectiveness Evaluation</h5>
                <button type="button" class="close" data-dismiss="modal">&times;</button>
            </div>
            <div class="modal-body">
                <input type="hidden" id="modalControlId" value="@Model.ControlId" />
                <input type="hidden" id="modalIsMitigation" value="@Model.IsMitigation.ToString().ToLower()" />

                @* Assessment Mode Toggle *@
                <div class="row mb-3">
                    <div class="col-md-12">
                        <div class="custom-control custom-radio custom-control-inline">
                            <input type="radio" id="quickAssessmentMode" name="assessmentMode" class="custom-control-input" value="quick" checked>
                            <label class="custom-control-label" for="quickAssessmentMode">
                                <i class="fal fa-bolt text-warning"></i> Quick Assessment
                            </label>
                        </div>
                        <div class="custom-control custom-radio custom-control-inline">
                            <input type="radio" id="advancedAssessmentMode" name="assessmentMode" class="custom-control-input" value="advanced">
                            <label class="custom-control-label" for="advancedAssessmentMode">
                                <i class="fal fa-clipboard-list-check text-info"></i> Advanced Assessment
                            </label>
                        </div>
                    </div>
                </div>

                <hr />

                @* Control Information *@
                <div class="row">
                    <div class="col-md-6">
                        <div class="form-group">
                            <label>Control Name</label>
                            <input type="text" id="controlName" class="form-control" value="@Model.ControlName" />
                        </div>
                        <div class="form-group">
                            <label>Control Category</label>
                            <select id="controlCategory" class="form-control">
                                @foreach (var item in Model.CategoryList)
                                {
                                    <option value="@item.Value" selected="@(item.Value == Model.ControlCategory)">@item.Text</option>
                                }
                            </select>
                        </div>
                        <div class="form-group">
                            <label>Control Type</label>
                            <select id="controlType" class="form-control">
                                @foreach (var item in Model.TypeList)
                                {
                                    <option value="@item.Value" selected="@(item.Value == Model.ControlType)">@item.Text</option>
                                }
                            </select>
                        </div>
                    </div>
                    <div class="col-md-6">
                        <div class="form-group">
                            <label>Control Frequency</label>
                            <select id="controlFrequency" class="form-control">
                                @foreach (var item in Model.FrequencyList)
                                {
                                    <option value="@item.Value" selected="@(item.Value == Model.ControlFrequency)">@item.Text</option>
                                }
                            </select>
                        </div>
                        <div class="form-group">
                            <label>Responsibility</label>
                            <ejs-dropdowntree id="responsibility" name="responsibility" width="100%"
                                              popupHeight="350px" allowFiltering="true"
                                              placeholder="Select employee">
                            </ejs-dropdowntree>
                        </div>
                        <div class="form-group">
                            <div style="padding: 15px; background: #f8f9fa; border-radius: 8px; text-align: center;">
                                <div style="font-size: 1.2em;">Effectiveness Score</div>
                                <div style="font-size: 2em; font-weight: bold;">
                                    <span id="totalScore">@(Model.ControlLimit ?? 0)</span>/4
                                </div>
                                <div style="font-size: 1.5em; margin-top: 10px;">
                                    <span id="effectivenessRating">
                                        @{
                                            var rating = "Not Evaluated";
                                            if (Model.ControlLimit == 4) rating = "Strong";
                                            else if (Model.ControlLimit == 3) rating = "Moderate";
                                            else if (Model.ControlLimit == 2) rating = "Weak";
                                            else if (Model.ControlLimit == 1) rating = "Ineffective";
                                        }
                                        @rating
                                    </span>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>

                <hr />

                @* QUICK ASSESSMENT - Traffic Light *@
                <div id="quickAssessmentSection">
                    <h5 class="mb-3"><i class="fal fa-bolt text-warning"></i> Quick Self Assessment</h5>

                    <style>
                      .traffic-light {
                        display: flex;
                        gap: 12px;
                        justify-content: center;
                        padding: 12px;
                        border: 3px solid #000;
                        border-radius: 12px;
                        background: #fff;
                        width: fit-content;
                        margin: 0 auto 20px;
                      }
                      .traffic-light-circle {
                        width: 80px;
                        height: 80px;
                        border-radius: 50%;
                        cursor: pointer;
                        transition: all 0.3s;
                        border: 4px solid transparent;
                        display: flex;
                        align-items: center;
                        justify-content: center;
                        flex-direction: column;
                      }
                      .traffic-light-circle:hover {
                        transform: scale(1.1);
                        box-shadow: 0 4px 15px rgba(0,0,0,0.3);
                      }
                      .traffic-light-circle.active {
                        border-color: #000;
                        box-shadow: 0 0 20px rgba(0,0,0,0.5);
                      }
                      .traffic-light-inner {
                        width: 60px;
                        height: 60px;
                        border-radius: 50%;
                      }
                      .traffic-light-label {
                        font-size: 0.75rem;
                        font-weight: bold;
                        margin-top: 5px;
                      }
                    </style>

                    <div class="traffic-light">
                        <div class="traffic-light-circle quick-rating-btn @(Model.ControlLimit == 4 ? "active" : "")"
                             data-rating="4" data-label="Strong" style="background: #d4edda;">
                            <div class="traffic-light-inner" style="background: #28a745;"></div>
                            <div class="traffic-light-label">Strong</div>
                        </div>
                        <div class="traffic-light-circle quick-rating-btn @(Model.ControlLimit == 3 ? "active" : "")"
                             data-rating="3" data-label="Moderate" style="background: #fff3cd;">
                            <div class="traffic-light-inner" style="background: #ffc107;"></div>
                            <div class="traffic-light-label">Moderate</div>
                        </div>
                        <div class="traffic-light-circle quick-rating-btn @(Model.ControlLimit == 2 ? "active" : "")"
                             data-rating="2" data-label="Weak" style="background: #ffe5d0;">
                            <div class="traffic-light-inner" style="background: #fd7e14;"></div>
                            <div class="traffic-light-label">Weak</div>
                        </div>
                        <div class="traffic-light-circle quick-rating-btn @(Model.ControlLimit == 1 ? "active" : "")"
                             data-rating="1" data-label="Ineffective" style="background: #f8d7da;">
                            <div class="traffic-light-inner" style="background: #dc3545;"></div>
                            <div class="traffic-light-label">Ineffective</div>
                        </div>
                    </div>

                    <div class="card">
                        <div class="card-body">
                            <ul class="list-unstyled mb-0">
                                <li class="mb-2"><span class="badge badge-success">●</span> <strong>Strong (4):</strong> Works automatically every time</li>
                                <li class="mb-2"><span class="badge badge-warning">●</span> <strong>Moderate (3):</strong> Works but needs human follow-up</li>
                                <li class="mb-2" style="color: #fd7e14;"><span class="badge" style="background: #fd7e14;">●</span> <strong>Weak (2):</strong> Applied inconsistently</li>
                                <li class="mb-0"><span class="badge badge-danger">●</span> <strong>Ineffective (1):</strong> Exists only on paper</li>
                            </ul>
                        </div>
                    </div>
                </div>

                @* ADVANCED ASSESSMENT - Questions *@
                <div id="advancedAssessmentSection" style="display: none;">
                    <h5 class="mb-3"><i class="fal fa-clipboard-list-check text-info"></i> Advanced Assessment</h5>

                    <div class="row">
                        <div class="col-md-6">
                            <div class="form-group">
                                <label>1. Is it Consistently Applied?</label>
                                <select class="form-control control-eval-answer" data-question="1">
                                    <option value="0" selected="@(Model.Question1Answer == "0")">No - Inconsistent</option>
                                    <option value="1" selected="@(Model.Question1Answer == "1")">Yes - Consistent</option>
                                </select>
                            </div>
                            <div class="form-group">
                                <label>2. Is it Timely?</label>
                                <select class="form-control control-eval-answer" data-question="2">
                                    <option value="0" selected="@(Model.Question2Answer == "0")">No - Detects late</option>
                                    <option value="1" selected="@(Model.Question2Answer == "1")">Yes - Prevents/Detects immediately</option>
                                </select>
                            </div>
                        </div>
                        <div class="col-md-6">
                            <div class="form-group">
                                <label>3. Is it Objective & Evident?</label>
                                <select class="form-control control-eval-answer" data-question="3">
                                    <option value="0" selected="@(Model.Question3Answer == "0")">No - No evidence</option>
                                    <option value="1" selected="@(Model.Question3Answer == "1")">Yes - Evidence available</option>
                                </select>
                            </div>
                            <div class="form-group">
                                <label>4. Is it Owned & Verified?</label>
                                <select class="form-control control-eval-answer" data-question="4">
                                    <option value="0" selected="@(Model.Question4Answer == "0")">No - No owner</option>
                                    <option value="1" selected="@(Model.Question4Answer == "1")">Yes - Clear owner</option>
                                </select>
                            </div>
                        </div>
                    </div>

                    <div id="effectivenessChart"></div>
                </div>
            </div>
            <div class="modal-footer">
                <button type="button" class="btn btn-secondary" data-dismiss="modal">Cancel</button>
                <button type="button" class="btn btn-primary" onclick="window.RiskHazardModule.ControlEffectiveness.saveControlEvaluation()">Save</button>
            </div>
        </div>
    </div>
</div>

<script>
    // Initialize Syncfusion Dropdown Tree for Responsibility
    $(document).ready(function() {
        var userData = @Html.Raw(Newtonsoft.Json.JsonConvert.SerializeObject(Model.UserList));

        var responsibilityTree = new ej.dropdowns.DropDownTree({
            fields: {
                dataSource: userData,
                value: 'userId',
                text: 'name',
                child: 'children',
                hasChildren: 'hasChild'
            },
            value: '@Model.Responsibility',
            allowFiltering: true,
            placeholder: 'Select employee'
        });
        responsibilityTree.appendTo('#responsibility');
    });
</script>
```

---

### Step 4: Create Controller Method

**File**: `src/GRC.Web.Mvc/Areas/App/Controllers/RiskHazardsController.cs`

Add this method:

```csharp
using GRC.Web.Areas.App.Models.RiskHazards;

[HttpGet]
public async Task<PartialViewResult> GetControlEffectivenessModal(long controlId, bool isMitigation)
{
    var viewModel = new ControlEffectivenessModalViewModel
    {
        ControlId = controlId,
        IsMitigation = isMitigation
    };

    // Get control/mitigation data from database
    if (isMitigation)
    {
        var mitigation = await _riskHazardsAppService.GetMitigationForEffectiveness(controlId);
        viewModel.ControlLimit = mitigation.ControlLimit;
        viewModel.ControlName = mitigation.ControlName;
        viewModel.ControlCategory = mitigation.ControlCategory ?? "physical";
        viewModel.ControlType = mitigation.ControlType ?? "preventive";
        viewModel.ControlFrequency = mitigation.ControlFrequency ?? "monthly";
        viewModel.Responsibility = mitigation.Responsibility;
        viewModel.AssessmentMode = mitigation.AssessmentMode ?? "quick";
        viewModel.Question1Answer = mitigation.Question1Answer ?? "0";
        viewModel.Question2Answer = mitigation.Question2Answer ?? "0";
        viewModel.Question3Answer = mitigation.Question3Answer ?? "0";
        viewModel.Question4Answer = mitigation.Question4Answer ?? "0";
    }
    else
    {
        var control = await _riskHazardsAppService.GetControlForEffectiveness(controlId);
        viewModel.ControlLimit = control.ControlLimit;
        viewModel.ControlName = control.ControlName;
        viewModel.ControlCategory = control.ControlCategory ?? "physical";
        viewModel.ControlType = control.ControlType ?? "preventive";
        viewModel.ControlFrequency = control.ControlFrequency ?? "monthly";
        viewModel.Responsibility = control.Responsibility;
        viewModel.AssessmentMode = control.AssessmentMode ?? "quick";
        viewModel.Question1Answer = control.Question1Answer ?? "0";
        viewModel.Question2Answer = control.Question2Answer ?? "0";
        viewModel.Question3Answer = control.Question3Answer ?? "0";
        viewModel.Question4Answer = control.Question4Answer ?? "0";
    }

    // Get dropdown data
    viewModel.UserList = await _riskHazardsAppService.UserListWithDepartment();
    viewModel.CategoryList = GetCategoryList();
    viewModel.TypeList = GetTypeList();
    viewModel.FrequencyList = GetFrequencyList();

    return PartialView("_ControlEffectivenessModal", viewModel);
}

private List<SelectListItemDto> GetCategoryList()
{
    return new List<SelectListItemDto>
    {
        new SelectListItemDto { Value = "physical", Text = "Physical (Tangible barriers)" },
        new SelectListItemDto { Value = "technical", Text = "Technical (System-based)" },
        new SelectListItemDto { Value = "administrative", Text = "Administrative (Policy-based)" }
    };
}

private List<SelectListItemDto> GetTypeList()
{
    return new List<SelectListItemDto>
    {
        new SelectListItemDto { Value = "preventive", Text = "Preventive (Stops bad things)" },
        new SelectListItemDto { Value = "detective", Text = "Detective (Finds bad things)" },
        new SelectListItemDto { Value = "corrective", Text = "Corrective (Fixes bad things)" },
        new SelectListItemDto { Value = "deterrent", Text = "Deterrent (Discourages attempts)" }
    };
}

private List<SelectListItemDto> GetFrequencyList()
{
    return new List<SelectListItemDto>
    {
        new SelectListItemDto { Value = "continuous", Text = "Continuous / Real-time" },
        new SelectListItemDto { Value = "daily", Text = "Daily" },
        new SelectListItemDto { Value = "weekly", Text = "Weekly" },
        new SelectListItemDto { Value = "monthly", Text = "Monthly" },
        new SelectListItemDto { Value = "quarterly", Text = "Quarterly" },
        new SelectListItemDto { Value = "annually", Text = "Annually" }
    };
}

[HttpPost]
public async Task<JsonResult> SaveControlEffectiveness(SaveEffectivenessInput input)
{
    try
    {
        await _riskHazardsAppService.SaveControlEffectiveness(input);
        return Json(new { success = true });
    }
    catch (Exception ex)
    {
        return Json(new { success = false, message = ex.Message });
    }
}

public class SaveEffectivenessInput
{
    public long ControlId { get; set; }
    public bool IsMitigation { get; set; }
    public int ControlLimit { get; set; }
    public string ControlName { get; set; }
    public string ControlCategory { get; set; }
    public string ControlType { get; set; }
    public string ControlFrequency { get; set; }
    public long? Responsibility { get; set; }
    public string AssessmentMode { get; set; }
    public string Question1Answer { get; set; }
    public string Question2Answer { get; set; }
    public string Question3Answer { get; set; }
    public string Question4Answer { get; set; }
}
```

---

### Step 5: Create AppService Methods

**File**: `src/GRC.Application/RiskManagement/RiskHazardsAppService.cs`

Add these methods:

```csharp
public async Task<ControlEffectivenessDto> GetControlForEffectiveness(long controlId)
{
    var control = await _controlRepository.FirstOrDefaultAsync(controlId);
    if (control == null)
        throw new UserFriendlyException("Control not found");

    return new ControlEffectivenessDto
    {
        ControlLimit = control.ControlLimit,
        ControlName = control.ControlName,
        ControlCategory = control.ControlCategory,
        ControlType = control.ControlType,
        ControlFrequency = control.ControlFrequency,
        Responsibility = control.Responsibility,
        AssessmentMode = control.AssessmentMode,
        Question1Answer = control.Question1Answer,
        Question2Answer = control.Question2Answer,
        Question3Answer = control.Question3Answer,
        Question4Answer = control.Question4Answer
    };
}

public async Task<ControlEffectivenessDto> GetMitigationForEffectiveness(long mitigationId)
{
    var mitigation = await _mitigationRepository.FirstOrDefaultAsync(mitigationId);
    if (mitigation == null)
        throw new UserFriendlyException("Mitigation not found");

    return new ControlEffectivenessDto
    {
        ControlLimit = mitigation.ControlLimit,
        ControlName = mitigation.ControlName,
        ControlCategory = mitigation.ControlCategory,
        ControlType = mitigation.ControlType,
        ControlFrequency = mitigation.ControlFrequency,
        Responsibility = mitigation.Responsibility,
        AssessmentMode = mitigation.AssessmentMode,
        Question1Answer = mitigation.Question1Answer,
        Question2Answer = mitigation.Question2Answer,
        Question3Answer = mitigation.Question3Answer,
        Question4Answer = mitigation.Question4Answer
    };
}

public async Task SaveControlEffectiveness(SaveEffectivenessInput input)
{
    if (input.IsMitigation)
    {
        var mitigation = await _mitigationRepository.GetAsync(input.ControlId);
        mitigation.ControlLimit = input.ControlLimit;
        mitigation.ControlName = input.ControlName;
        mitigation.ControlCategory = input.ControlCategory;
        mitigation.ControlType = input.ControlType;
        mitigation.ControlFrequency = input.ControlFrequency;
        mitigation.Responsibility = input.Responsibility;
        mitigation.AssessmentMode = input.AssessmentMode;
        mitigation.Question1Answer = input.Question1Answer;
        mitigation.Question2Answer = input.Question2Answer;
        mitigation.Question3Answer = input.Question3Answer;
        mitigation.Question4Answer = input.Question4Answer;
        mitigation.MitigationEvalData = JsonConvert.SerializeObject(input);

        await _mitigationRepository.UpdateAsync(mitigation);
    }
    else
    {
        var control = await _controlRepository.GetAsync(input.ControlId);
        control.ControlLimit = input.ControlLimit;
        control.ControlName = input.ControlName;
        control.ControlCategory = input.ControlCategory;
        control.ControlType = input.ControlType;
        control.ControlFrequency = input.ControlFrequency;
        control.Responsibility = input.Responsibility;
        control.AssessmentMode = input.AssessmentMode;
        control.Question1Answer = input.Question1Answer;
        control.Question2Answer = input.Question2Answer;
        control.Question3Answer = input.Question3Answer;
        control.Question4Answer = input.Question4Answer;
        control.ControlEvalData = JsonConvert.SerializeObject(input);

        await _controlRepository.UpdateAsync(control);
    }

    await CurrentUnitOfWork.SaveChangesAsync();
}

public class ControlEffectivenessDto
{
    public int? ControlLimit { get; set; }
    public string ControlName { get; set; }
    public string ControlCategory { get; set; }
    public string ControlType { get; set; }
    public string ControlFrequency { get; set; }
    public long? Responsibility { get; set; }
    public string AssessmentMode { get; set; }
    public string Question1Answer { get; set; }
    public string Question2Answer { get; set; }
    public string Question3Answer { get; set; }
    public string Question4Answer { get; set; }
}
```

---

### Step 6: Update JavaScript

**File**: `src/GRC.Web.Mvc/wwwroot/view-resources/Areas/App/Views/RiskHazards/_RiskHazard.js`

Update the `bindEvaluateButtons()` function:

```javascript
bindEvaluateButtons: function() {
    var self = this;

    // Existing Controls
    $(document).off('click', '.evaluate-control-btn');
    $(document).on('click', '.evaluate-control-btn', function() {
        var controlId = $(this).data('control-id');
        var isMitigation = $(this).data('is-mitigation');

        // Load modal from server
        $.ajax({
            url: '/App/RiskHazards/GetControlEffectivenessModal',
            type: 'GET',
            data: { controlId: controlId, isMitigation: isMitigation },
            success: function(html) {
                // Inject modal HTML into body
                $('#controlEffectivenessModalContainer').remove();
                $('body').append('<div id="controlEffectivenessModalContainer">' + html + '</div>');

                // Open modal
                $('#controlEffectivenessModal').modal('show');

                // Re-initialize event handlers for new modal
                self.init();
            },
            error: function() {
                abp.notify.error('Failed to load effectiveness modal');
            }
        });
    });

    // Mitigation Controls
    $(document).off('click', '.evaluate-mitigation-btn');
    $(document).on('click', '.evaluate-mitigation-btn', function() {
        var controlId = $(this).data('control-id');
        var isMitigation = $(this).data('is-mitigation');

        $.ajax({
            url: '/App/RiskHazards/GetControlEffectivenessModal',
            type: 'GET',
            data: { controlId: controlId, isMitigation: isMitigation },
            success: function(html) {
                $('#controlEffectivenessModalContainer').remove();
                $('body').append('<div id="controlEffectivenessModalContainer">' + html + '</div>');
                $('#controlEffectivenessModal').modal('show');
                self.init();
            },
            error: function() {
                abp.notify.error('Failed to load effectiveness modal');
            }
        });
    });
},
```

Update `saveControlEvaluation()`:

```javascript
saveControlEvaluation: function() {
    var self = this;
    const controlId = $('#modalControlId').val();
    const isMitigation = $('#modalIsMitigation').val() === 'true';
    const assessmentMode = $('input[name="assessmentMode"]:checked').val();

    let score;
    if (assessmentMode === 'quick') {
        score = $('#controlEffectivenessModal').data('quickRating');
        if (!score) {
            abp.notify.warn('Please select a rating');
            return;
        }
    } else {
        score = parseInt($('#totalScore').text());
    }

    // Get responsibility from Syncfusion dropdown
    var responsibilityTree = ej.base.getComponent(document.getElementById('responsibility'), 'dropdowntree');
    var responsibilityValue = responsibilityTree ? responsibilityTree.value : null;

    var inputData = {
        controlId: controlId,
        isMitigation: isMitigation,
        controlLimit: score,
        controlName: $('#controlName').val(),
        controlCategory: $('#controlCategory').val(),
        controlType: $('#controlType').val(),
        controlFrequency: $('#controlFrequency').val(),
        responsibility: responsibilityValue,
        assessmentMode: assessmentMode,
        question1Answer: $('[data-question="1"]').val() || '0',
        question2Answer: $('[data-question="2"]').val() || '0',
        question3Answer: $('[data-question="3"]').val() || '0',
        question4Answer: $('[data-question="4"]').val() || '0'
    };

    $.ajax({
        url: '/App/RiskHazards/SaveControlEffectiveness',
        type: 'POST',
        contentType: 'application/json',
        data: JSON.stringify(inputData),
        success: function(result) {
            if (result.success) {
                // Update badge
                var badgeColor = score == 4 ? 'success' : score == 3 ? 'warning' : score == 2 ? 'orange' : 'danger';
                var ratingText = score == 4 ? 'Strong' : score == 3 ? 'Moderate' : score == 2 ? 'Weak' : 'Ineffective';

                $('#effectivenessBadge_' + controlId).html(
                    '<span class="badge badge-' + badgeColor + '" style="font-size: 0.85rem; padding: 0.4rem 0.6rem;">' +
                    ratingText + ' (' + score + '/4)</span>'
                );

                // Recalculate CT
                self.recalculateCT();

                // Close modal
                $('#controlEffectivenessModal').modal('hide');
                abp.notify.success('Effectiveness evaluation saved');
            }
        }
    });
},
```

---

## ✅ Summary

**What you need to do:**
1. Run database migration
2. Update C# entities (Control.cs, Mitigation.cs)
3. Add controller method `GetControlEffectivenessModal()`
4. Add AppService methods (GetControlForEffectiveness, SaveControlEffectiveness)
5. Update modal HTML with traffic light
6. Update JavaScript button handlers

**Everything is ready to copy-paste from this guide!**
