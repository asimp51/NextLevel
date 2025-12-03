# Risk Hazard Module - Quick Reference Card

## 📞 How to Load a Risk Hazard

### **JavaScript:**
```javascript
// When user clicks on a different risk
$.ajax({
    url: '/App/RiskHazards/GetRiskHazardPartial',
    method: 'POST',
    data: { id: riskId }
}).done(function(result) {
    // Cleanup old risk first
    if (window.RiskHazardModule.currentRiskId) {
        window.RiskHazardModule.cleanup();
    }

    // Load new HTML
    $('#riskHazardContainer').html(result);

    // Initialize JavaScript for new risk
    window.RiskHazardModule.init(riskId);
});
```

---

## 🎯 Module Functions

### **Main Initialization**
```javascript
// Initialize all tabs for a risk
RiskHazardModule.init(riskId);

// Cleanup when switching risks
RiskHazardModule.cleanup();
```

### **Control Effectiveness**
```javascript
// Called from modal Save button
saveControlEvaluation();

// Recalculate overall CT percentage
recalculateCT();
```

---

## 🏗️ Architecture

```
_RiskHazardPartial.cshtml (Main Container)
├── Tab 1: _Tab1_InherentRisk.cshtml
│   ├── _RiskCauses.cshtml
│   └── _RiskConsequences.cshtml
├── Tab 2: _Tab2_CurrentRisk.cshtml
│   ├── _RiskExistingControls.cshtml
│   └── _RiskTreatmentOptions.cshtml
├── Tab 3: _Tab3_Mitigation.cshtml
│   └── _RiskMitigations.cshtml
├── Tabs 4-9: [To be implemented]
└── External Assets:
    ├── _RiskHazard.js (1,263 lines)
    └── _RiskHazard.css
```

---

## 🔧 Control Effectiveness Scoring

| Score | Rating | Color | Percentage | Old Value |
|-------|--------|-------|------------|-----------|
| 4 | Strong | Green (#28a745) | 100% | 1 |
| 3 | Moderate | Yellow (#ffc107) | 75% | 2 |
| 2 | Weak | Orange (#fd7e14) | 50% | 3 |
| 1 | Ineffective | Red (#dc3545) | 25% | 3 |
| 0 | Ineffective | Red (#dc3545) | 0% | 3 |

---

## 📋 Required HTML Elements

### **Evaluation Modal**
```html
<div id="controlEffectivenessModal">
    <!-- Hidden fields -->
    <input type="hidden" id="modalControlId" />
    <input type="hidden" id="modalControlIndex" />
    <input type="hidden" id="modalIsMitigation" />

    <!-- Form fields -->
    <input id="controlName" />
    <select id="controlCategory"></select>
    <select id="controlType"></select>
    <select id="controlFrequency"></select>
    <input id="responsibility" />

    <!-- 4 Questions -->
    <select class="control-eval-answer" data-question="1"></select>
    <select class="control-eval-answer" data-question="2"></select>
    <select class="control-eval-answer" data-question="3"></select>
    <select class="control-eval-answer" data-question="4"></select>

    <!-- Display -->
    <div id="totalScore"></div>
    <div id="effectivenessRating"></div>
    <div id="scoreDisplay"></div>
    <div id="effectivenessChart"></div>

    <!-- Actions -->
    <button onclick="saveControlEvaluation()">Save</button>
</div>
```

### **Control/Mitigation Row**
```html
<!-- Existing Control -->
<button class="evaluate-control-btn"
        data-control-id="123"
        data-control-index="0"
        data-description="Control Name">
    Evaluate
</button>
<input type="hidden" class="control-eval-data" />
<input type="hidden" class="control-percentage" />
<input type="hidden" class="control-effectiveness-value" />
<div id="ratingDisplay0"></div>

<!-- Mitigation Control -->
<button class="evaluate-mitigation-btn"
        data-control-id="456"
        data-control-index="0"
        data-description="Mitigation Name">
    Evaluate
</button>
<input type="hidden" class="mitigation-eval-data" />
<input type="hidden" class="mitigation-percentage" />
<input name="controlLimit" />
<div id="mitigationRatingDisplay0"></div>
```

### **CT Display**
```html
<div id="CT{riskId}">0%</div>
```

---

## 🐛 Troubleshooting

### **Modal doesn't open**
✅ Check: Button has correct class `.evaluate-control-btn` or `.evaluate-mitigation-btn`
✅ Check: Modal exists with ID `#controlEffectivenessModal`
✅ Check: JavaScript initialized with `RiskHazardModule.init(riskId)`

### **Chart doesn't render**
✅ Check: ApexCharts library loaded before `_RiskHazard.js`
✅ Check: Element `#effectivenessChart` exists in modal
✅ Check: Browser console for errors

### **CT not calculating**
✅ Check: Hidden fields exist (`.control-eval-data`, `.control-percentage`)
✅ Check: Element `#CT{riskId}` or `#CT` exists
✅ Check: `recalculateCT()` is being called after save

### **Switching risks doesn't work**
✅ Call `RiskHazardModule.cleanup()` before loading new risk
✅ Call `RiskHazardModule.init(newRiskId)` after HTML loads
✅ Verify container `#riskHazardContainer` exists

---

## 📊 Tab Implementation Status

| Tab | Status | JavaScript | Notes |
|-----|--------|------------|-------|
| Tab 1: Inherent Risk | ✅ Complete | Lines 71-260 | Causes & Consequences repeaters |
| Tab 2: Current Risk | ✅ Complete | Lines 266-464 | Controls + Treatment + Effectiveness |
| Tab 3: Mitigation | ✅ Complete | Lines 470-648 | Mitigations + Residual + Escalation |
| Tab 4: Contingency | ⚠️ Stub | Lines 657-665 | TODO: Implement |
| Tab 5: Task Management | ⚠️ Stub | Lines 671-683 | TODO: Implement |
| Tab 7: Link KPI | ⚠️ Stub | Lines 689-697 | TODO: Implement |
| Tab 8: Estimated Loss | ⚠️ Stub | Lines 703-721 | TODO: Implement |
| Tab 9: Risk Simulator | ⚠️ Stub | Lines 727-739 | TODO: Implement |
| Control Effectiveness | ✅ Complete | Lines 747-1227 | Fully implemented |

---

## 🎨 CSS Classes Used

### **Rating Display**
- `.rating-strong` - Green badge
- `.rating-moderate` - Yellow badge
- `.rating-weak` - Orange badge
- `.rating-ineffective` - Red badge

### **Control Evaluation**
- `.evaluate-control-btn` - Existing control button
- `.evaluate-mitigation-btn` - Mitigation control button
- `.control-eval-answer` - Answer dropdown (0-1 points)
- `.control-eval-data` - Hidden JSON data field
- `.mitigation-eval-data` - Hidden JSON data for mitigations

---

## 📞 Controller Endpoints

### **Get Risk Hazard**
```csharp
[HttpPost]
public async Task<PartialViewResult> GetRiskHazardPartial(int id)
```
- Returns: `_RiskHazardPartial.cshtml`
- Loads: Complete risk data with all tabs
- Use: When switching between different risks

### **Old ViewComponent (Still Exists)**
```csharp
[HttpPost]
public async Task<ViewComponentResult> UpdateRiskVC(int Id, int Type, bool IsRisk)
```
- Returns: ViewComponent result
- Note: Old architecture, being phased out

---

## ⚡ Performance Tips

1. **Always call cleanup** before loading new risk
2. **Use data attributes** instead of inline onclick
3. **Cache jQuery selectors** in variables
4. **Destroy charts** before creating new ones
5. **Unbind events** before rebinding

---

## 📚 Related Files

### **JavaScript**
- `_RiskHazard.js` - Main module (1,263 lines)

### **CSS**
- `_RiskHazard.css` - All styles

### **Controllers**
- `RiskHazardsController.cs` - Backend logic

### **Views**
- `_RiskHazardPartial.cshtml` - Main container
- `_Tab1_InherentRisk.cshtml` through `_Tab9_RiskSimulator.cshtml`
- `_RiskCauses.cshtml`, `_RiskConsequences.cshtml`, etc.

### **Documentation**
- `RISK_HAZARD_JS_REFACTORING_COMPLETE.md` - Complete implementation guide
- `RISK_HAZARD_QUICK_REFERENCE.md` - This file

---

**Last Updated**: December 2, 2025
