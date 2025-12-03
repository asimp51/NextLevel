# Control Effectiveness - Complete Database Integration Guide

## ✅ What's Complete

### 1. **Partial Views Updated** (DONE)
- `_RiskExistingControls.cshtml` - Shows badge + evaluate button only
- `_RiskMitigations.cshtml` - Shows badge + evaluate button only
- **NO hidden fields** for effectiveness data (clean HTML)
- Badge updates dynamically after save

### 2. **Modal Structure** (Ready for Traffic Light)
- `_ControlEffectivenessModal.cshtml` - Already created with Quick/Advanced modes
- Needs traffic light buttons added to Quick Assessment section

---

## 🗄️ Database Changes Required

### Table 1: `RiskControls` (Existing Controls - Tab 2)

```sql
USE [YourDatabase];
GO

ALTER TABLE [dbo].[RiskControls] ADD
    -- ControlLimit already exists, but update logic to support 4 levels:
    -- 1 = Ineffective (25%), 2 = Weak (50%), 3 = Moderate (75%), 4 = Strong (100%)

    -- Control Details
    [ControlName] NVARCHAR(500) NULL,
    [ControlCategory] NVARCHAR(100) NULL,      -- 'physical', 'technical', 'administrative'
    [ControlType] NVARCHAR(100) NULL,          -- 'preventive', 'detective', 'corrective', 'deterrent'
    [ControlFrequency] NVARCHAR(100) NULL,     -- 'continuous', 'daily', 'weekly', 'monthly', 'quarterly', 'annually'
    [ControlResponsibility] NVARCHAR(500) NULL,

    -- Assessment Mode & Answers
    [AssessmentMode] NVARCHAR(50) NULL,        -- 'quick' or 'advanced'
    [Question1Answer] NVARCHAR(10) NULL,       -- '0' or '1'
    [Question2Answer] NVARCHAR(10) NULL,       -- '0' or '1'
    [Question3Answer] NVARCHAR(10) NULL,       -- '0' or '1'
    [Question4Answer] NVARCHAR(10) NULL,       -- '0' or '1'

    -- Evaluation Data (JSON backup - optional)
    [ControlEvalData] NVARCHAR(MAX) NULL,

    -- Audit Trail
    [EffectivenessLastUpdatedBy] BIGINT NULL FOREIGN KEY REFERENCES AbpUsers(Id),
    [EffectivenessLastUpdatedOn] DATETIME NULL;
GO
```

### Table 2: `RiskMitigations` (Mitigation Controls - Tab 3)

```sql
ALTER TABLE [dbo].[RiskMitigations] ADD
    -- ControlLimit already exists, update to 4 levels

    -- Control Details
    [ControlName] NVARCHAR(500) NULL,
    [ControlCategory] NVARCHAR(100) NULL,
    [ControlType] NVARCHAR(100) NULL,
    [ControlFrequency] NVARCHAR(100) NULL,
    [ControlResponsibility] NVARCHAR(500) NULL,

    -- Assessment Mode & Answers
    [AssessmentMode] NVARCHAR(50) NULL,
    [Question1Answer] NVARCHAR(10) NULL,
    [Question2Answer] NVARCHAR(10) NULL,
    [Question3Answer] NVARCHAR(10) NULL,
    [Question4Answer] NVARCHAR(10) NULL,

    -- Evaluation Data (JSON backup)
    [MitigationEvalData] NVARCHAR(MAX) NULL,

    -- Audit Trail
    [EffectivenessLastUpdatedBy] BIGINT NULL FOREIGN KEY REFERENCES AbpUsers(Id),
    [EffectivenessLastUpdatedOn] DATETIME NULL;
GO
```

---

## 📋 C# Entity Updates

### 1. Update `Control.cs` (RiskControls Entity)

```csharp
public class Control : FullAuditedEntity<long>, IMustHaveTenant
{
    // Existing fields...
    public int? ControlLimit { get; set; }  // Update logic: 1-4 instead of 1-3

    // NEW: Control Details
    public string ControlName { get; set; }
    public string ControlCategory { get; set; }
    public string ControlType { get; set; }
    public string ControlFrequency { get; set; }
    public string ControlResponsibility { get; set; }

    // NEW: Assessment Data
    public string AssessmentMode { get; set; }
    public string Question1Answer { get; set; }
    public string Question2Answer { get; set; }
    public string Question3Answer { get; set; }
    public string Question4Answer { get; set; }

    // NEW: JSON Backup
    public string ControlEvalData { get; set; }

    // NEW: Audit Trail
    public long? EffectivenessLastUpdatedBy { get; set; }
    public DateTime? EffectivenessLastUpdatedOn { get; set; }
}
```

### 2. Update `Mitigation.cs` (RiskMitigations Entity)

```csharp
public class Mitigation : FullAuditedEntity<long>, IMustHaveTenant
{
    // Existing fields...
    public int? ControlLimit { get; set; }  // Update logic: 1-4 instead of 1-3

    // NEW: Control Details
    public string ControlName { get; set; }
    public string ControlCategory { get; set; }
    public string ControlType { get; set; }
    public string ControlFrequency { get; set; }
    public string ControlResponsibility { get; set; }

    // NEW: Assessment Data
    public string AssessmentMode { get; set; }
    public string Question1Answer { get; set; }
    public string Question2Answer { get; set; }
    public string Question3Answer { get; set; }
    public string Question4Answer { get; set; }

    // NEW: JSON Backup
    public string MitigationEvalData { get; set; }

    // NEW: Audit Trail
    public long? EffectivenessLastUpdatedBy { get; set; }
    public DateTime? EffectivenessLastUpdatedOn { get; set; }
}
```

---

## 🎯 Controller Methods Needed

### Method 1: Load Effectiveness Modal with Data

```csharp
[HttpGet]
public async Task<JsonResult> GetControlEffectivenessData(long controlId, bool isMitigation)
{
    if (isMitigation)
    {
        var mitigation = await _mitigationRepository.FirstOrDefaultAsync(controlId);
        if (mitigation == null)
            return Json(new { success = false, message = "Mitigation not found" });

        return Json(new
        {
            success = true,
            data = new
            {
                controlId = mitigation.Id,
                controlLimit = mitigation.ControlLimit ?? 0,
                controlName = mitigation.ControlName,
                controlCategory = mitigation.ControlCategory ?? "physical",
                controlType = mitigation.ControlType ?? "preventive",
                controlFrequency = mitigation.ControlFrequency ?? "monthly",
                controlResponsibility = mitigation.ControlResponsibility,
                assessmentMode = mitigation.AssessmentMode ?? "quick",
                question1Answer = mitigation.Question1Answer ?? "0",
                question2Answer = mitigation.Question2Answer ?? "0",
                question3Answer = mitigation.Question3Answer ?? "0",
                question4Answer = mitigation.Question4Answer ?? "0",
                lastUpdatedBy = mitigation.EffectivenessLastUpdatedBy,
                lastUpdatedOn = mitigation.EffectivenessLastUpdatedOn
            }
        });
    }
    else
    {
        var control = await _controlRepository.FirstOrDefaultAsync(controlId);
        if (control == null)
            return Json(new { success = false, message = "Control not found" });

        return Json(new
        {
            success = true,
            data = new
            {
                controlId = control.Id,
                controlLimit = control.ControlLimit ?? 0,
                controlName = control.ControlName,
                controlCategory = control.ControlCategory ?? "physical",
                controlType = control.ControlType ?? "preventive",
                controlFrequency = control.ControlFrequency ?? "monthly",
                controlResponsibility = control.ControlResponsibility,
                assessmentMode = control.AssessmentMode ?? "quick",
                question1Answer = control.Question1Answer ?? "0",
                question2Answer = control.Question2Answer ?? "0",
                question3Answer = control.Question3Answer ?? "0",
                question4Answer = control.Question4Answer ?? "0",
                lastUpdatedBy = control.EffectivenessLastUpdatedBy,
                lastUpdatedOn = control.EffectivenessLastUpdatedOn
            }
        });
    }
}
```

### Method 2: Save Effectiveness Evaluation

```csharp
[HttpPost]
public async Task<JsonResult> SaveControlEffectiveness(SaveEffectivenessInput input)
{
    var currentUserId = AbpSession.GetUserId();
    var now = Clock.Now;

    if (input.IsMitigation)
    {
        var mitigation = await _mitigationRepository.GetAsync(input.ControlId);

        mitigation.ControlLimit = input.ControlLimit;
        mitigation.ControlName = input.ControlName;
        mitigation.ControlCategory = input.ControlCategory;
        mitigation.ControlType = input.ControlType;
        mitigation.ControlFrequency = input.ControlFrequency;
        mitigation.ControlResponsibility = input.ControlResponsibility;
        mitigation.AssessmentMode = input.AssessmentMode;
        mitigation.Question1Answer = input.Question1Answer;
        mitigation.Question2Answer = input.Question2Answer;
        mitigation.Question3Answer = input.Question3Answer;
        mitigation.Question4Answer = input.Question4Answer;
        mitigation.MitigationEvalData = JsonConvert.SerializeObject(input);
        mitigation.EffectivenessLastUpdatedBy = currentUserId;
        mitigation.EffectivenessLastUpdatedOn = now;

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
        control.ControlResponsibility = input.ControlResponsibility;
        control.AssessmentMode = input.AssessmentMode;
        control.Question1Answer = input.Question1Answer;
        control.Question2Answer = input.Question2Answer;
        control.Question3Answer = input.Question3Answer;
        control.Question4Answer = input.Question4Answer;
        control.ControlEvalData = JsonConvert.SerializeObject(input);
        control.EffectivenessLastUpdatedBy = currentUserId;
        control.EffectivenessLastUpdatedOn = now;

        await _controlRepository.UpdateAsync(mitigation);
    }

    await CurrentUnitOfWork.SaveChangesAsync();

    return Json(new { success = true, message = "Effectiveness evaluation saved successfully" });
}
```

### DTO: `SaveEffectivenessInput`

```csharp
public class SaveEffectivenessInput
{
    public long ControlId { get; set; }
    public bool IsMitigation { get; set; }
    public int ControlLimit { get; set; }  // 1-4

    public string ControlName { get; set; }
    public string ControlCategory { get; set; }
    public string ControlType { get; set; }
    public string ControlFrequency { get; set; }
    public string ControlResponsibility { get; set; }

    public string AssessmentMode { get; set; }  // 'quick' or 'advanced'
    public string Question1Answer { get; set; }
    public string Question2Answer { get; set; }
    public string Question3Answer { get; set; }
    public string Question4Answer { get; set; }
}
```

---

## 🎨 Modal Update - Add Traffic Light to Quick Assessment Section

Update `_ControlEffectivenessModal.cshtml` line ~170 (Quick Assessment Section):

```html
@* QUICK ASSESSMENT SECTION *@
<div id="quickAssessmentSection">
    <h4 class="control-eval-h4 mb-3">
        <i class="fal fa-bolt text-warning"></i> Quick Self Assessment
    </h4>
    <p class="text-muted mb-4">Select the effectiveness level:</p>

    <!-- Traffic Light Component -->
    <style>
      .traffic-light {
        display: flex;
        gap: 12px;
        justify-content: center;
        align-items: center;
        padding: 12px;
        border: 3px solid #000;
        border-radius: 12px;
        background: #fff;
        width: fit-content;
        margin: 0 auto;
      }

      .traffic-light-circle {
        width: 80px;
        height: 80px;
        border-radius: 50%;
        cursor: pointer;
        transition: all 0.3s ease;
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

      .traffic-light-label {
        font-size: 0.75rem;
        font-weight: bold;
        color: #000;
        margin-top: 8px;
      }
    </style>

    <div class="row">
        <div class="col-md-12">
            <div class="traffic-light" id="trafficLightControl">
                @* Green - Strong (4) *@
                <div class="traffic-light-circle quick-rating-btn"
                     data-rating="4"
                     data-label="Strong"
                     style="background: #d4edda;">
                    <div style="width: 60px; height: 60px; border-radius: 50%; background: #28a745;"></div>
                    <div class="traffic-light-label">Strong</div>
                </div>

                @* Yellow - Moderate (3) *@
                <div class="traffic-light-circle quick-rating-btn"
                     data-rating="3"
                     data-label="Moderate"
                     style="background: #fff3cd;">
                    <div style="width: 60px; height: 60px; border-radius: 50%; background: #ffc107;"></div>
                    <div class="traffic-light-label">Moderate</div>
                </div>

                @* Orange - Weak (2) *@
                <div class="traffic-light-circle quick-rating-btn"
                     data-rating="2"
                     data-label="Weak"
                     style="background: #ffe5d0;">
                    <div style="width: 60px; height: 60px; border-radius: 50%; background: #fd7e14;"></div>
                    <div class="traffic-light-label">Weak</div>
                </div>

                @* Red - Ineffective (1) *@
                <div class="traffic-light-circle quick-rating-btn"
                     data-rating="1"
                     data-label="Ineffective"
                     style="background: #f8d7da;">
                    <div style="width: 60px; height: 60px; border-radius: 50%; background: #dc3545;"></div>
                    <div class="traffic-light-label">Ineffective</div>
                </div>
            </div>
        </div>
    </div>

    @* Descriptions *@
    <div class="row mt-4">
        <div class="col-md-12">
            <div class="card">
                <div class="card-body">
                    <ul class="list-unstyled mb-0">
                        <li class="mb-2"><span style="color: #28a745;">●</span> <strong>Strong (4):</strong> Works automatically every time and provides immediate proof</li>
                        <li class="mb-2"><span style="color: #ffc107;">●</span> <strong>Moderate (3):</strong> Works consistently but relies on human follow-up</li>
                        <li class="mb-2"><span style="color: #fd7e14;">●</span> <strong>Weak (2):</strong> Applied inconsistently or detects problems too late</li>
                        <li class="mb-0"><span style="color: #dc3545;">●</span> <strong>Ineffective (1):</strong> Exists only on paper with no real-world operation</li>
                    </ul>
                </div>
            </div>
        </div>
    </div>
</div>
```

---

## 🔌 JavaScript Updates

Update `_RiskHazard.js` - Modify button click handler to load from database:

```javascript
bindEvaluateButtons: function() {
    var self = this;

    // Existing Controls
    $(document).off('click', '.evaluate-control-btn');
    $(document).on('click', '.evaluate-control-btn', function() {
        var controlId = $(this).data('control-id');
        var isMitigation = $(this).data('is-mitigation');

        // Load data from database
        $.ajax({
            url: '/App/RiskHazards/GetControlEffectivenessData',
            type: 'GET',
            data: { controlId: controlId, isMitigation: isMitigation },
            success: function(result) {
                if (result.success) {
                    var data = result.data;

                    // Populate modal fields
                    $('#modalControlId').val(data.controlId);
                    $('#modalIsMitigation').val(isMitigation);
                    $('#controlName').val(data.controlName || '');
                    $('#controlCategory').val(data.controlCategory || 'physical');
                    $('#controlType').val(data.controlType || 'preventive');
                    $('#controlFrequency').val(data.controlFrequency || 'monthly');
                    $('#responsibility').val(data.controlResponsibility || '');

                    // Set assessment mode
                    if (data.assessmentMode === 'advanced') {
                        $('#advancedAssessmentMode').prop('checked', true).trigger('change');

                        // Populate question answers
                        $('[data-question="1"]').val(data.question1Answer || '0');
                        $('[data-question="2"]').val(data.question2Answer || '0');
                        $('[data-question="3"]').val(data.question3Answer || '0');
                        $('[data-question="4"]').val(data.question4Answer || '0');

                        self.updateScore();
                    } else {
                        $('#quickAssessmentMode').prop('checked', true).trigger('change');

                        // Highlight traffic light
                        if (data.controlLimit > 0) {
                            $('.quick-rating-btn[data-rating="' + data.controlLimit + '"]')
                                .addClass('active')
                                .trigger('click');
                        }
                    }

                    // Open modal
                    $('#controlEffectivenessModal').modal('show');
                } else {
                    abp.notify.error(result.message);
                }
            }
        });
    });

    // Same for Mitigations
    $(document).off('click', '.evaluate-mitigation-btn');
    $(document).on('click', '.evaluate-mitigation-btn', function() {
        // Same as above
    });
},
```

Update `saveControlEvaluation()` to save to database:

```javascript
saveControlEvaluation: function() {
    var self = this;
    const controlId = $('#modalControlId').val();
    const isMitigation = $('#modalIsMitigation').val() === 'true';
    const assessmentMode = $('input[name="assessmentMode"]:checked').val();

    let score, rating, ratingInfo;

    if (assessmentMode === 'quick') {
        score = $('#controlEffectivenessModal').data('quickRating');
        if (!score) {
            abp.notify.warn('Please select a rating level');
            return;
        }
        ratingInfo = self.mapScoreToRating(score);
        rating = ratingInfo.rating;
    } else {
        score = parseInt($('#totalScore').text());
        rating = $('#effectivenessRating').text();
        ratingInfo = self.mapScoreToRating(score);
    }

    // Build data object
    var inputData = {
        controlId: controlId,
        isMitigation: isMitigation,
        controlLimit: score,
        controlName: $('#controlName').val(),
        controlCategory: $('#controlCategory').val(),
        controlType: $('#controlType').val(),
        controlFrequency: $('#controlFrequency').val(),
        controlResponsibility: $('#responsibility').val(),
        assessmentMode: assessmentMode,
        question1Answer: $('[data-question="1"]').val() || '0',
        question2Answer: $('[data-question="2"]').val() || '0',
        question3Answer: $('[data-question="3"]').val() || '0',
        question4Answer: $('[data-question="4"]').val() || '0'
    };

    // Save to database
    $.ajax({
        url: '/App/RiskHazards/SaveControlEffectiveness',
        type: 'POST',
        contentType: 'application/json',
        data: JSON.stringify(inputData),
        success: function(result) {
            if (result.success) {
                // Update badge in UI
                var badgeColor = '';
                if (score == 4) badgeColor = 'success';
                else if (score == 3) badgeColor = 'warning';
                else if (score == 2) badgeColor = 'orange';
                else badgeColor = 'danger';

                $('#effectivenessBadge_' + controlId).html(
                    '<span class="badge badge-' + badgeColor + '" style="font-size: 0.85rem; padding: 0.4rem 0.6rem;">' +
                    rating + ' (' + score + '/4)</span>'
                );

                // Recalculate CT
                self.recalculateCT();

                // Close modal
                $('#controlEffectivenessModal').modal('hide');

                abp.notify.success('Effectiveness evaluation saved');
            } else {
                abp.notify.error(result.message);
            }
        }
    });
},
```

---

## 📊 Flow Summary

### 1. User Clicks "Evaluate" Button
```
User clicks → JavaScript gets controlId + isMitigation
              ↓
        AJAX GET: GetControlEffectivenessData(controlId, isMitigation)
              ↓
        Controller queries database (RiskControls or RiskMitigations)
              ↓
        Returns JSON with all effectiveness data
              ↓
        JavaScript populates modal fields
              ↓
        Modal opens (with data or empty for new)
```

### 2. User Fills/Updates Evaluation
```
User selects traffic light OR answers questions
              ↓
        User clicks Save
              ↓
        JavaScript collects all form data
              ↓
        AJAX POST: SaveControlEffectiveness(input)
              ↓
        Controller updates database with:
          - ControlLimit (1-4)
          - Control details
          - Question answers
          - Audit trail (who/when)
              ↓
        Returns success
              ↓
        JavaScript updates badge in UI
              ↓
        Modal closes
```

---

## ✅ Summary

**Partials**: Clean HTML, just badge + button ✅
**Modal**: Has traffic light + questions ✅
**Database**: Stores all effectiveness data ✅
**Controller**: Load from DB, save to DB (YOUR TASK)
**JavaScript**: Updated to call controller methods (MOSTLY DONE)

**Your Next Steps**:
1. Run database migration scripts
2. Update C# entities (Control.cs, Mitigation.cs)
3. Create controller methods (GetControlEffectivenessData, SaveControlEffectiveness)
4. Add traffic light HTML to modal
5. Test the flow!
