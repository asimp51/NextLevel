# Dual Listbox RTL Implementation Guide

**Date**: November 10, 2025
**Module**: Internal Audit Schedule - Dual Listbox
**Status**: ✅ Ready to Implement

---

## 📦 What Was Created

**File**: `jquery.transfer-rtl.css` (400+ lines)
**Location**: `/wwwroot/lib/Groupable-Searchable-Dual-Listbox-Transfer/css/jquery.transfer-rtl.css`

This file provides complete RTL (Right-to-Left) support for the jQuery Transfer dual listbox plugin used in the InternalAuditSchedule CreateOrEdit view.

---

## 🚀 Implementation Steps

### Step 1: Update the View File

**File**: `src/GRC.Web.Mvc/Areas/App/Views/InternalAuditSchedules/CreateOrEdit.cshtml`

**Current Code** (Lines 17-21):
```cshtml
@section Styles
{
    <link rel="stylesheet" href="/lib/Groupable-Searchable-Dual-Listbox-Transfer/icon_font/css/icon_font.css">
    <link rel="stylesheet" href="/lib/Groupable-Searchable-Dual-Listbox-Transfer/css/jquery.transfer.css">
}
```

**Updated Code**:
```cshtml
@section Styles
{
    <link rel="stylesheet" href="/lib/Groupable-Searchable-Dual-Listbox-Transfer/icon_font/css/icon_font.css">
    <link rel="stylesheet" href="/lib/Groupable-Searchable-Dual-Listbox-Transfer/css/jquery.transfer.css">

    @* RTL Support for Arabic and other RTL languages *@
    @if (CultureHelper.IsRtl)
    {
        <link rel="stylesheet" href="/lib/Groupable-Searchable-Dual-Listbox-Transfer/css/jquery.transfer-rtl.css">
    }
}
```

---

### Step 2: Verify CultureHelper Exists

Check if `CultureHelper.IsRtl` is already available in your application.

**Option A: If it exists** - You're done! Move to testing.

**Option B: If it doesn't exist** - Create it:

#### Create CultureHelper Class

**File**: `src/GRC.Web.Mvc/Helpers/CultureHelper.cs`

```csharp
using System.Globalization;
using System.Threading;

namespace GRC.Web.Helpers
{
    /// <summary>
    /// Helper class for culture-related operations
    /// </summary>
    public static class CultureHelper
    {
        /// <summary>
        /// Checks if the current culture is Right-to-Left
        /// </summary>
        public static bool IsRtl
        {
            get
            {
                var currentCulture = Thread.CurrentThread.CurrentUICulture;
                return currentCulture.TextInfo.IsRightToLeft;
            }
        }

        /// <summary>
        /// Gets the current culture name (e.g., "en-US", "ar-SA")
        /// </summary>
        public static string CurrentCultureName
        {
            get
            {
                return Thread.CurrentThread.CurrentUICulture.Name;
            }
        }

        /// <summary>
        /// Checks if current culture is Arabic
        /// </summary>
        public static bool IsArabic
        {
            get
            {
                var currentCulture = Thread.CurrentThread.CurrentUICulture;
                return currentCulture.Name.StartsWith("ar");
            }
        }

        /// <summary>
        /// Gets the direction attribute value for HTML
        /// </summary>
        public static string Direction => IsRtl ? "rtl" : "ltr";
    }
}
```

#### Update ViewImports

**File**: `src/GRC.Web.Mvc/Views/_ViewImports.cshtml`

Add this line:
```cshtml
@using GRC.Web.Helpers
```

---

### Step 3: Ensure HTML has dir attribute

Verify your layout has the `dir` attribute set correctly.

**File**: `src/GRC.Web.Mvc/Views/Shared/_Layout.cshtml` or similar

**Check for** (usually in `<html>` tag):
```cshtml
<html lang="@CultureInfo.CurrentUICulture.Name" dir="@(CultureHelper.IsRtl ? "rtl" : "ltr")">
```

**If not present**, add it:
```cshtml
<html lang="@System.Globalization.CultureInfo.CurrentUICulture.Name"
      dir="@(GRC.Web.Helpers.CultureHelper.Direction)">
```

---

## ✅ Testing Guide

### Prerequisites
1. Make sure your application supports Arabic language
2. Verify you can switch languages (usually via language dropdown)

### Test Steps

#### Test 1: Switch to Arabic
1. Open the application
2. Switch language to Arabic (ar or ar-SA)
3. Navigate to **Internal Audit Schedule → Create/Edit**
4. Verify dual listboxes appear

**Expected Result**:
- ✅ Boxes flip: Available on RIGHT, Selected on LEFT
- ✅ Checkboxes on the RIGHT side
- ✅ Arrows point correct direction (◄◄ to move right, ►► to move left)
- ✅ Search boxes right-aligned
- ✅ Scrollbars on LEFT side

#### Test 2: Department Selection
1. Search for a department (type Arabic text)
2. Select multiple departments
3. Click move button
4. Verify departments move to selected list

**Expected Result**:
- ✅ Search works correctly
- ✅ Selection checkboxes work
- ✅ Movement happens in correct direction
- ✅ Selected items appear on correct side

#### Test 3: Audit Criteria Selection
1. Repeat Test 2 for Audit Criteria list
2. Expand groups if applicable
3. Test select all / deselect all

**Expected Result**:
- ✅ Group expansion works
- ✅ Nested items indent correctly (to the right)
- ✅ Select all works correctly

#### Test 4: Switch Back to English
1. Switch language to English
2. Verify dual listbox returns to LTR layout
3. Verify all functionality still works

**Expected Result**:
- ✅ Layout returns to normal (Available LEFT, Selected RIGHT)
- ✅ All functionality works in LTR mode

#### Test 5: Mobile Responsive
1. Open in mobile browser or resize window
2. Test in both Arabic and English

**Expected Result**:
- ✅ Boxes stack vertically
- ✅ Buttons center between boxes
- ✅ Scrolling works correctly

---

## 🔍 Visual Verification

### English (LTR) Layout
```
┌─────────────────────┐     ┌─────────────────────┐
│ ☐ Available Items   │     │ ☐ Selected Items    │
│ [Search...]         │     │ [Search...]         │
│                     │     │                     │
│ ☐ Finance          │  ►► │ ☑ HR               │
│ ☐ Operations       │  ◄◄ │ ☑ Quality          │
│ ☐ Marketing        │     │                     │
│                     │     │                     │
│ ☐ Select All       │     │ ☐ Select All       │
│ 0/3 items          │     │ 2/2 items          │
└─────────────────────┘     └─────────────────────┘
```

### Arabic (RTL) Layout
```
┌─────────────────────┐     ┌─────────────────────┐
│    العناصر المختارة ☐│     │ العناصر المتاحة    ☐│
│         [...بحث]    │     │         [...بحث]    │
│                     │     │                     │
│               الموارد ☑│  ◄◄ │          المالية  ☐│
│               الجودة ☑│  ►► │          العمليات ☐│
│                     │     │        التسويق    ☐│
│                     │     │                     │
│       تحديد الكل    ☐│     │       تحديد الكل  ☐│
│          2/2 عنصر   │     │          0/3 عنصر  │
└─────────────────────┘     └─────────────────────┘
```

---

## 🐛 Troubleshooting

### Issue 1: RTL CSS not loading
**Symptoms**: Layout looks wrong in Arabic
**Solution**:
1. Check browser console for 404 error
2. Verify file path: `/lib/Groupable-Searchable-Dual-Listbox-Transfer/css/jquery.transfer-rtl.css`
3. Ensure file was created in correct location
4. Clear browser cache (Ctrl+F5)

### Issue 2: Arrows pointing wrong direction
**Symptoms**: Arrows don't flip in RTL
**Solution**:
1. Check your icon font CSS for icon codes
2. Update lines 115-124 in `jquery.transfer-rtl.css`
3. Or rely on transform: scaleX(-1) (line 127)

### Issue 3: CultureHelper.IsRtl not recognized
**Symptoms**: Compilation error
**Solution**:
1. Verify CultureHelper class exists in `GRC.Web.Helpers`
2. Check `_ViewImports.cshtml` has `@using GRC.Web.Helpers`
3. Rebuild solution

### Issue 4: HTML still has dir="ltr" in Arabic
**Symptoms**: CSS rules not applying
**Solution**:
1. Check `_Layout.cshtml` has `dir="@CultureHelper.Direction"`
2. Verify language switch actually changes culture
3. Check browser dev tools: inspect `<html>` tag

### Issue 5: Boxes overlap or layout breaks
**Symptoms**: Elements misaligned
**Solution**:
1. Check for other CSS files overriding styles
2. Verify z-index and float clearing
3. Test with `!important` on specific rules (temporarily)

---

## 📊 Browser Compatibility

| Browser | Version | Status |
|---------|---------|--------|
| Chrome | 90+ | ✅ Full support |
| Firefox | 88+ | ✅ Full support |
| Safari | 14+ | ✅ Full support |
| Edge | 90+ | ✅ Full support |
| IE11 | - | ⚠️ Partial (add -ms- prefixes) |
| Mobile Chrome | Latest | ✅ Full support |
| Mobile Safari | Latest | ✅ Full support |

---

## 🔧 Advanced Customization

### Adjusting Widths for Arabic Text
If Arabic text is longer and causes overflow:

```css
[dir="rtl"] .transfer-double-content-left,
[dir="rtl"] .transfer-double-content-right {
    width: 280px; /* Increase from 258px */
}

[dir="rtl"] .transfer-double {
    width: 630px; /* Adjust total width */
}
```

### Custom Arrow Icons
If using FontAwesome or other icon library:

```css
[dir="rtl"] .btn-select-arrow .fa-arrow-right:before {
    content: "\f060"; /* fa-arrow-left */
}

[dir="rtl"] .btn-select-arrow .fa-arrow-left:before {
    content: "\f061"; /* fa-arrow-right */
}
```

### Adjusting Colors for RTL
If you want different colors in RTL mode:

```css
[dir="rtl"] .transfer-double {
    background-color: #f9f9f9; /* Slightly different shade */
}

[dir="rtl"] .btn-arrow-active {
    background: #2196F3; /* Material blue instead */
}
```

---

## 📁 File Structure

After implementation, your file structure should be:

```
src/GRC.Web.Mvc/
├── wwwroot/
│   └── lib/
│       └── Groupable-Searchable-Dual-Listbox-Transfer/
│           ├── css/
│           │   ├── jquery.transfer.css (existing)
│           │   └── jquery.transfer-rtl.css (✨ new)
│           ├── js/
│           │   └── jquery.transfer.js (existing)
│           └── icon_font/
│               └── css/
│                   └── icon_font.css (existing)
├── Areas/
│   └── App/
│       └── Views/
│           └── InternalAuditSchedules/
│               └── CreateOrEdit.cshtml (modified)
└── Helpers/
    └── CultureHelper.cs (new if didn't exist)
```

---

## 📝 Commit Message (Suggested)

```
feat: Add RTL support for dual listbox in Internal Audit Schedule

- Created jquery.transfer-rtl.css with complete RTL overrides
- Added CultureHelper class for RTL detection
- Updated InternalAuditSchedules CreateOrEdit view to conditionally load RTL CSS
- Fixed 18+ hardcoded LTR-specific CSS properties
- Added comprehensive documentation and testing guide

Impact: Fixes dual listbox layout for Arabic users
Files: 3 new, 1 modified
Testing: Manual testing required in Arabic language mode

Closes #[ticket-number]
```

---

## 🎯 Quick Start Checklist

- [ ] RTL CSS file created at correct location
- [ ] CultureHelper class exists and accessible
- [ ] CreateOrEdit.cshtml updated with conditional CSS include
- [ ] _Layout.cshtml has dir attribute
- [ ] _ViewImports.cshtml has using statement
- [ ] Solution rebuilds without errors
- [ ] Tested in English (LTR) - works correctly
- [ ] Tested in Arabic (RTL) - layout flips correctly
- [ ] Department selection works in both modes
- [ ] Criteria selection works in both modes
- [ ] Mobile responsive tested
- [ ] All arrow directions correct
- [ ] Search functionality works
- [ ] Select all / deselect all works

---

## 📞 Support

If you encounter issues:

1. **Check the console**: Browser dev tools (F12) → Console tab
2. **Verify file paths**: Network tab shows CSS file loaded
3. **Test HTML dir attribute**: Elements tab shows `<html dir="rtl">`
4. **Check specificity**: Computed styles show RTL rules applied

**Common fixes**:
- Clear cache: Ctrl+F5
- Hard reload: Ctrl+Shift+R
- Rebuild solution: `dotnet build`
- Restart application pool

---

## 🎉 Success Criteria

You've successfully implemented RTL support when:

✅ Switching to Arabic flips the dual listbox layout completely
✅ All interactive elements work correctly in RTL mode
✅ Switching back to English works without issues
✅ No console errors in either language mode
✅ Mobile layout works responsively in both modes
✅ Text alignment is correct in both languages
✅ Icons/arrows point in correct directions

---

**Implementation Time Estimate**: 15-30 minutes
**Testing Time Estimate**: 15-30 minutes
**Total Time**: ~1 hour

**Ready to implement!** 🚀
