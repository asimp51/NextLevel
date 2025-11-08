# Double Popup Issue - Start Approval Workflow & Design Custom Workflow

**Analysis Date**: November 2, 2025
**Issue**: Double modals opening on button clicks
**Status**: 🔴 **CRITICAL BUG - Multiple Event Handler Bindings**

---

## Executive Summary

### Issue Confirmed ✅

**Problem**: Clicking "Start Approval Workflow" or "Design Custom Workflow" buttons causes **DOUBLE POPUPS** (or more) to open.

**Root Cause**: Event handlers attached **MULTIPLE TIMES** due to:
1. Using `$(document).on()` without `.off()` - handlers persist forever
2. Using `.on('click')` without `.off()` first - handlers accumulate

### Files Affected
1. `_CreateOrEditModal.js` - Line 106, Line 181
2. `_ViewApprovalModal.js` - Line 554
3. `_ViewProjectFileModal.js` - Line 525 (correct implementation)

---

## Issue 1: "Start Approval Workflow" Double Popup

### Symptoms
- User clicks "Start Approval Workflow" button
- **TWO** (or more) ViewApprovalModal windows open
- More modals open each time user reopens the document

### Root Cause Analysis

**THREE places binding `.approval` click handler:**

#### Location 1: _CreateOrEditModal.js Line 106
```javascript
$(document).on("click", ".approval", function (event) {
    debugger;
    event.stopImmediatePropagation()
    _createOrEditModal1.open({ id: this.id });
});
```
❌ **PROBLEM**: `$(document).on()` attaches a DELEGATED handler to the document

#### Location 2: _ViewApprovalModal.js Line 554
```javascript
$(document).on("click", ".approval", function (event) {
    debugger
    event.stopImmediatePropagation()
    _createOrEditModal1.open({ id: this.id });
});
```
❌ **PROBLEM**: Same issue - delegated handler stays forever

#### Location 3: _ViewProjectFileModal.js Line 525
```javascript
modal.find('.approval').off('click').on('click', function(e) {
    e.preventDefault();
    e.stopImmediatePropagation();
    var fileId = $(this).attr('id');
    _createOrEditModal1.open({ id: fileId });
});
```
✅ **CORRECT**: Uses `.off('click')` first, then `.on('click')`

### Why This Causes Double Popups

**Scenario**: User opens document 3 times during session

```
User Action 1: Open Document
  → _CreateOrEditModal.js initializes
  → Line 106: $(document).on("click", ".approval") ← HANDLER #1 ATTACHED

User Action 2: Close and reopen document
  → _CreateOrEditModal.js initializes AGAIN
  → Line 106: $(document).on("click", ".approval") ← HANDLER #2 ATTACHED
  → Now there are 2 handlers!

User Action 3: Click "Start Approval Workflow"
  → HANDLER #1 fires → Opens modal
  → HANDLER #2 fires → Opens modal AGAIN
  → Result: DOUBLE POPUP!

If user opens 3 times → 3 handlers → 3 modals!
```

### Additional Problem: Multiple Files Competing

**_ViewApprovalModal.js line 554** ALSO has `$(document).on("click", ".approval")`, so:
- If ViewApprovalModal is ever loaded, it adds ANOTHER handler
- Now you have 3 handlers all fighting to open modals

---

## Issue 2: "Design Custom Workflow" Double Popup

### Symptoms
- User clicks "Design Custom Workflow" button
- **TWO** (or more) CustomWorkflowBuilderModal windows open
- More modals open each time user reopens Create/Edit modal

### Root Cause Analysis

#### Location: _CreateOrEditModal.js Line 181
```javascript
$('#btnOpenWorkflowBuilder').on('click', function() {
    _customWorkflowBuilderModal.open({}, function(result) {
        customWorkflowDefinition = result;
        var summary = generateWorkflowPreview(result);
        $('#workflowSummary').html(summary);
    });
});
```

❌ **PROBLEM**: Uses `.on('click')` without `.off('click')` first

### Why This Causes Double Popups

```
User Action 1: Open Create/Edit Document Modal
  → _CreateOrEditModal.js initializes
  → Line 181: $('#btnOpenWorkflowBuilder').on('click') ← HANDLER #1 ATTACHED

User Action 2: Close and reopen Create/Edit modal
  → _CreateOrEditModal.js initializes AGAIN
  → Line 181: $('#btnOpenWorkflowBuilder').on('click') ← HANDLER #2 ATTACHED
  → Now button has 2 click handlers!

User Action 3: Click "Design Custom Workflow"
  → HANDLER #1 fires → Opens CustomWorkflowBuilderModal
  → HANDLER #2 fires → Opens CustomWorkflowBuilderModal AGAIN
  → Result: DOUBLE POPUP!
```

---

## The Fix

### Fix 1: Start Approval Workflow Button

**File**: `_CreateOrEditModal.js`
**Line**: 106

**BEFORE (WRONG)**:
```javascript
$(document).on("click", ".approval", function (event) {
    debugger;
    event.stopImmediatePropagation()
    _createOrEditModal1.open({ id: this.id });
});
```

**AFTER (CORRECT)**:
```javascript
// Option 1: Use .off() to remove previous handlers
$(document).off("click", ".approval").on("click", ".approval", function (event) {
    event.stopImmediatePropagation();
    _createOrEditModal1.open({ id: this.id });
});

// Option 2: Use namespaced events (RECOMMENDED)
$(document).off("click.approval").on("click.approval", ".approval", function (event) {
    event.stopImmediatePropagation();
    _createOrEditModal1.open({ id: this.id });
});

// Option 3: Bind directly to modal element (BEST)
this.init = function (modalManager) {
    _modalManager = modalManager;
    var modal = _modalManager.getModal();

    // Bind to modal, not document
    modal.find('.approval').off('click').on('click', function(e) {
        e.preventDefault();
        e.stopImmediatePropagation();
        var fileId = $(this).attr('id');
        _createOrEditModal1.open({ id: fileId });
    });
};
```

---

### Fix 2: Start Approval Workflow - Remove Duplicate Handler

**File**: `_ViewApprovalModal.js`
**Line**: 554

**BEFORE (DUPLICATE)**:
```javascript
$(document).on("click", ".approval", function (event) {
    debugger
    event.stopImmediatePropagation()
    _createOrEditModal1.open({ id: this.id });
});
```

**AFTER (REMOVED)**:
```javascript
// ❌ DELETE THIS ENTIRE BLOCK
// This is a duplicate handler - already handled in _CreateOrEditModal.js
// and _ViewProjectFileModal.js
```

**Reason**: The `.approval` button is ALREADY handled in:
- _CreateOrEditModal.js (where it should be)
- _ViewProjectFileModal.js (where it should be)

_ViewApprovalModal.js should NOT handle `.approval` clicks - that's not its responsibility.

---

### Fix 3: Design Custom Workflow Button

**File**: `_CreateOrEditModal.js`
**Line**: 181

**BEFORE (WRONG)**:
```javascript
$('#btnOpenWorkflowBuilder').on('click', function() {
    _customWorkflowBuilderModal.open({}, function(result) {
        customWorkflowDefinition = result;
        var summary = generateWorkflowPreview(result);
        $('#workflowSummary').html(summary);
    });
});
```

**AFTER (CORRECT)**:
```javascript
$('#btnOpenWorkflowBuilder').off('click').on('click', function() {
    _customWorkflowBuilderModal.open({}, function(result) {
        customWorkflowDefinition = result;
        var summary = generateWorkflowPreview(result);
        $('#workflowSummary').html(summary);
    });
});
```

**Change**: Added `.off('click')` before `.on('click')`

---

## Complete Fix Implementation

### Step 1: Fix _CreateOrEditModal.js

**Location**: `src/GRC.Web.Mvc/wwwroot/view-resources/Areas/App/Views/ProjectFiles/_CreateOrEditModal.js`

**Change 1** (Line 106):
```javascript
// BEFORE
$(document).on("click", ".approval", function (event) {
    debugger;
    event.stopImmediatePropagation()
    _createOrEditModal1.open({ id: this.id });
});

// AFTER - Option A: Use .off()
$(document).off("click.approval").on("click.approval", ".approval", function (event) {
    event.stopImmediatePropagation();
    _createOrEditModal1.open({ id: this.id });
});

// AFTER - Option B: Bind to modal (BEST PRACTICE)
// Move this inside init() function and bind to modal element
this.init = function (modalManager) {
    _modalManager = modalManager;
    var modal = _modalManager.getModal();

    // Bind approval button
    modal.find('.approval').off('click').on('click', function(e) {
        e.preventDefault();
        e.stopImmediatePropagation();
        var fileId = $(this).attr('id');
        _createOrEditModal1.open({ id: fileId });
    });

    // ... rest of init code
};
```

**Change 2** (Line 181):
```javascript
// BEFORE
$('#btnOpenWorkflowBuilder').on('click', function() {
    _customWorkflowBuilderModal.open({}, function(result) {
        customWorkflowDefinition = result;
        var summary = generateWorkflowPreview(result);
        $('#workflowSummary').html(summary);
    });
});

// AFTER
$('#btnOpenWorkflowBuilder').off('click').on('click', function() {
    _customWorkflowBuilderModal.open({}, function(result) {
        customWorkflowDefinition = result;
        var summary = generateWorkflowPreview(result);
        $('#workflowSummary').html(summary);
    });
});
```

---

### Step 2: Fix _ViewApprovalModal.js

**Location**: `src/GRC.Web.Mvc/wwwroot/view-resources/Areas/App/Views/ProjectFiles/_ViewApprovalModal.js`

**Change** (Line 554 - DELETE):
```javascript
// DELETE THIS ENTIRE BLOCK (Lines 554-561)
// $(document).on("click", ".approval", function (event) {
//     debugger
//     event.stopImmediatePropagation()
//     _createOrEditModal1.open({ id: this.id });
// });
```

**Reason**: This is a duplicate handler that causes double popups. The `.approval` button is already handled in other files.

---

### Step 3: Verify _ViewProjectFileModal.js (Already Correct)

**Location**: `src/GRC.Web.Mvc/wwwroot/view-resources/Areas/App/Views/ProjectFiles/_ViewProjectFileModal.js`

**Line 525** - ✅ **NO CHANGES NEEDED** (already correct):
```javascript
modal.find('.approval').off('click').on('click', function(e) {
    e.preventDefault();
    e.stopImmediatePropagation();
    var fileId = $(this).attr('id');
    _createOrEditModal1.open({ id: fileId });
});
```

This is the CORRECT pattern - uses `.off()` before `.on()`

---

## Testing Procedure

### Test 1: Start Approval Workflow (Single Modal)
1. Open Document Management
2. Open a document (triggers _ViewProjectFileModal)
3. Click "Start Approval Workflow"
   - ✅ Expected: ONE modal opens
   - ❌ Before Fix: TWO or more modals open
4. Close modal
5. Close document
6. Open SAME document again
7. Click "Start Approval Workflow" again
   - ✅ Expected: Still ONE modal opens
   - ❌ Before Fix: THREE or more modals (accumulating)

### Test 2: Design Custom Workflow (Single Modal)
1. Go to Document Management → Create New Document
2. Select FlowType = "Custom"
3. Click "Design Custom Workflow"
   - ✅ Expected: ONE workflow builder modal opens
   - ❌ Before Fix: TWO modals open
4. Close workflow builder
5. Close Create Document modal
6. Create New Document AGAIN
7. Select FlowType = "Custom"
8. Click "Design Custom Workflow" again
   - ✅ Expected: Still ONE modal opens
   - ❌ Before Fix: THREE modals (accumulating)

### Test 3: Multiple Document Opens
1. Open Document A
2. Click "Start Approval Workflow" → Should open 1 modal
3. Close all modals
4. Open Document B
5. Click "Start Approval Workflow" → Should STILL open 1 modal (not 2)
6. Repeat 10 times
   - ✅ Expected: Always 1 modal
   - ❌ Before Fix: 2, 3, 4, 5... modals (increases each time)

---

## Why This Happens: Technical Explanation

### Problem: Delegated Event Handlers

```javascript
$(document).on("click", ".approval", function() { ... });
```

This creates a **DELEGATED** event handler:
- Attached to `document` (not the button)
- Listens for clicks on ANY element matching `.approval`
- **Stays active FOREVER** (even after modal closes)

### What Happens Over Time

```
Time T0: Page loads
  → No handlers

Time T1: User opens document (modal initializes)
  → Handler #1 attached to document
  → document.handlers = [Handler1]

Time T2: User closes document
  → Modal closes
  → But Handler #1 STILL attached to document! ← THIS IS THE PROBLEM
  → document.handlers = [Handler1]  // Still there!

Time T3: User opens document AGAIN (modal initializes AGAIN)
  → Handler #2 attached to document
  → document.handlers = [Handler1, Handler2]  // Now 2 handlers!

Time T4: User clicks "Start Approval Workflow"
  → Handler #1 fires → Opens modal
  → Handler #2 fires → Opens modal AGAIN
  → Result: DOUBLE POPUP!

Time T5: User opens document a 3rd time
  → Handler #3 attached
  → document.handlers = [Handler1, Handler2, Handler3]  // 3 handlers!

Time T6: User clicks button
  → 3 modals open!
```

### The Solution: Use .off() First

```javascript
$(document).off("click.approval").on("click.approval", ".approval", function() {
    // ...
});
```

This:
1. **Removes** any existing handlers with namespace "approval"
2. **Adds** a fresh new handler
3. Result: Always exactly ONE handler

### Even Better: Bind to Modal Element

```javascript
// Inside init() function
var modal = _modalManager.getModal();
modal.find('.approval').off('click').on('click', function() {
    // ...
});
```

Benefits:
- Handler attached to modal element, not document
- When modal is destroyed, handler is destroyed too
- No accumulation possible
- More efficient (doesn't check every click on entire page)

---

## Summary Table

| Issue | File | Line | Problem | Fix |
|-------|------|------|---------|-----|
| Start Approval (1) | _CreateOrEditModal.js | 106 | `$(document).on()` without `.off()` | Add `.off()` or bind to modal |
| Start Approval (2) | _ViewApprovalModal.js | 554 | Duplicate handler | DELETE entire block |
| Design Custom Workflow | _CreateOrEditModal.js | 181 | `.on()` without `.off()` | Add `.off()` before `.on()` |

---

## Priority

🔴 **CRITICAL**: Fix immediately

**Impact**:
- Confusing user experience
- Multiple modals stacking on top of each other
- Gets worse over time (more you use, more modals open)
- Unprofessional appearance

**Severity**: HIGH
- Affects core functionality (approval workflow)
- Affects new feature (custom workflow)
- User reported issue (confirmed bug)

---

## Additional Cleanup Recommendations

### Remove Debugger Statements
While fixing these issues, also remove:
- Line 107 in _CreateOrEditModal.js: `debugger;`
- Line 555 in _ViewApprovalModal.js: `debugger`

### Use Consistent Pattern
Going forward, ALWAYS use one of these patterns:

**Pattern 1: Local binding (BEST)**
```javascript
// In init() function
modal.find('.myButton').off('click').on('click', function() {
    // handler
});
```

**Pattern 2: Namespaced delegated binding**
```javascript
$(document).off('click.myFeature').on('click.myFeature', '.myButton', function() {
    // handler
});
```

**Never use (WRONG)**:
```javascript
$(document).on('click', '.myButton', function() {
    // This WILL cause problems!
});
```

---

## Files Reference

### Files to Modify
1. `src/GRC.Web.Mvc/wwwroot/view-resources/Areas/App/Views/ProjectFiles/_CreateOrEditModal.js`
   - Line 106: Fix approval button handler
   - Line 181: Fix workflow builder button handler

2. `src/GRC.Web.Mvc/wwwroot/view-resources/Areas/App/Views/ProjectFiles/_ViewApprovalModal.js`
   - Line 554-561: DELETE duplicate approval handler

### Files That Are Correct (No Changes)
3. `src/GRC.Web.Mvc/wwwroot/view-resources/Areas/App/Views/ProjectFiles/_ViewProjectFileModal.js`
   - Line 525: ✅ Already uses `.off().on()` pattern correctly

---

## Contact & Support

**Analysis Date**: November 2, 2025
**Analyzed By**: Claude Code Assistant
**User Request**: "check double popup not open for Start Approval Workflow and Design Custom Workflow"

**Status**: ✅ **ROOT CAUSE IDENTIFIED - FIXES PROVIDED**

---

## Quick Fix Code (Copy-Paste Ready)

### Fix 1: _CreateOrEditModal.js Line 106
```javascript
// Replace lines 106-113 with:
$(document).off("click.approvalButton").on("click.approvalButton", ".approval", function (event) {
    event.stopImmediatePropagation();
    _createOrEditModal1.open({ id: this.id });
});
```

### Fix 2: _CreateOrEditModal.js Line 181
```javascript
// Replace line 181 with:
$('#btnOpenWorkflowBuilder').off('click').on('click', function() {
```

### Fix 3: _ViewApprovalModal.js Lines 554-561
```javascript
// DELETE these lines completely:
// $(document).on("click", ".approval", function (event) {
//     debugger
//     event.stopImmediatePropagation()
//     _createOrEditModal1.open({ id: this.id });
// });
```
