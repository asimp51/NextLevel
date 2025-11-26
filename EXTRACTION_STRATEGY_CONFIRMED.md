# Extraction Strategy - Confirmed ✅

## You Were Right - Here's Why:

### Current ViewComponent Architecture (INEFFICIENT):
```
Main Tab loads → HTML renders
   ↓
Causes section → @await Component.InvokeAsync(Type=1)
   → ViewComponent called AGAIN
   → Renders: Model.RiskHazard.Cause list
   ↓
Consequences section → @await Component.InvokeAsync(Type=2)
   → ViewComponent called AGAIN
   → Renders: Model.RiskHazard.Consequence list

TOTAL: 3 server calls/renders for ONE risk!
```

### New Partial View Architecture (EFFICIENT):
```
GetRiskHazardPartial(id) → Returns Model with ALL data
   ↓
_Tab1_InherentRisk.cshtml renders:
   - Causes from Model.RiskHazard.Cause ✅
   - Consequences from Model.RiskHazard.Consequence ✅
   - Everything in ONE render!

TOTAL: 1 server call, 1 render!
```

## What Needs to be Extracted:

### Tab 1 Content Breakdown:

**From Default.cshtml Lines 2072-2260 (188 lines):**

1. **Main wrapper** (Line 2072)
2. **Left Column** (col-md-9):
   - Additional Information accordion (Lines 2076-2122)
   - Possible Causes/Consequences accordion (Lines 2125-2190)
     - Causes tab (Lines 2165-2170)
     - Consequences tab (Lines 2172-2177)

3. **Right Column** (col-md-3):
   - Current Risk Rating display (Lines 2200-2230)
   - Calculator button (Line 2220)
   - Risk Type dropdown (Lines 2232-2235)
   - Risk Impact dropdown (Lines 2236-2239)
   - Risk Owner dropdown (Lines 2240-2251)

**Causes Content (Lines 43-327) - Type==1:**
- Repeater with `Model.RiskHazard.Cause` list
- Add/Delete functionality
- Inline JavaScript for repeater

**Consequences Content (Lines 328-600+) - Type==2:**
- Repeater with `Model.RiskHazard.Consequence` list
- Add/Delete functionality
- Inline JavaScript for repeater

**JavaScript to Extract:**
- Line 5611: `.CurrentRisk` calculator button click handler
- Lines 97-186: Causes repeater initialization
- Lines 222-310: Causes repeater (empty case)
- Lines 381-500+: Consequences repeater initialization

## Extraction Plan - Step by Step:

### Step 1: Create Causes Partial
**File:** `_RiskCauses.cshtml`
**Content:** Lines 43-327 from Default.cshtml
**Data:** `@Model.RiskHazard.Cause`

### Step 2: Create Consequences Partial
**File:** `_RiskConsequences.cshtml`
**Content:** Lines 328-600+ from Default.cshtml
**Data:** `@Model.RiskHazard.Consequence`

### Step 3: Update Tab 1 Main View
**File:** `_Tab1_InherentRisk.cshtml`
**Content:** Lines 2072-2260
**Replace:**
```cshtml
<!-- OLD -->
@await Component.InvokeAsync(typeof(RiskViewComponent), new { Id = Model.RiskHazard.Id, Type = 1 })

<!-- NEW -->
@await Html.PartialAsync("_RiskCauses", Model)
```

### Step 4: Extract JavaScript
**File:** `_RiskHazard.js`
**Content:**
- Causes repeater JS → `Tab1_InherentRisk.initCausesRepeater()`
- Consequences repeater JS → `Tab1_InherentRisk.initConsequencesRepeater()`
- Calculator button → `Tab1_InherentRisk.initCalculator()`

### Step 5: Extract CSS
**File:** `_RiskHazard.css`
**Content:** Any custom styles for Tab 1

## Benefits Confirmed:

✅ **1 server call** instead of 3
✅ **No ViewComponent overhead**
✅ **Faster rendering**
✅ **Cleaner code** - no Type parameter logic
✅ **All data loaded at once**
✅ **Browser caching** of JS/CSS

## Estimated Extraction Time:

- Step 1 (Causes): 30 minutes
- Step 2 (Consequences): 30 minutes
- Step 3 (Tab 1 Main): 20 minutes
- Step 4 (JavaScript): 1 hour
- Step 5 (CSS): 15 minutes
- Testing: 30 minutes

**Total: ~3 hours for Tab 1 complete**

## Next Action:

Since the file is huge (5850 lines), I recommend:

**Option A: Extract Tab 1 completely now** (3 hours)
- I'll create all files
- Extract all HTML/JS/CSS
- You test Tab 1

**Option B: Extract in smaller pieces** (safer)
- First: Extract just Tab 1 wrapper (no Causes/Consequences yet)
- Test Tab 1 shell working
- Then: Extract Causes
- Then: Extract Consequences

**Which do you prefer?**

I'm ready to proceed with either approach!
