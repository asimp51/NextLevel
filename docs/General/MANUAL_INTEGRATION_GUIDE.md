# KPI Import Feature - Manual Integration Guide

**Date**: October 23, 2025
**Status**: Step-by-step manual integration required

---

## 📋 Overview

This guide will help you manually integrate the KPI Import functionality into `KPIsAppService.cs`. The file is too large (3010+ lines) for automated editing, so manual integration is required.

---

## ✅ What's Already Done

1. ✅ **DTOs Created**: `src/GRC.Application.Shared/KPIManagement/Dtos/ImportKPIsFromExcelInput.cs`
2. ✅ **Interface Updated**: `src/GRC.Application.Shared/KPIManagement/IKPIsAppService.cs` (lines 35-38 added)
3. ✅ **Implementation Code Ready**: `KPI_IMPORT_METHODS.cs` (ready to copy/paste)

---

## 🔧 Step-by-Step Integration Instructions

### Step 1: Open the Files

1. Open **Visual Studio** or your preferred IDE
2. Open file: `src/GRC.Application/KPIManagement/KPIsAppService.cs`
3. Open file: `KPI_IMPORT_METHODS.cs` (in project root)

### Step 2: Locate the Insertion Point

In `KPIsAppService.cs`:

1. Scroll to the **bottom of the file**
2. Find line **2919** which has: `}`
3. This is the **closing brace of the KPIsAppService class**
4. You will insert the code **BEFORE this line**

**Visual Guide**:
```csharp
// Around line 2900
    public static DateTime StartOfQuarter(this DateTime dt)
    {
        int quarter = (dt.Month - 1) / 3 + 1;
        int startMonth = (quarter - 1) * 3 + 1;
        return new DateTime(dt.Year, startMonth, 1);
    }
}

// Line 2920 - Empty line

// DTO classes for dependency graph
public class KPIDependencyGraphDto
{
    // ...
}
```

**Look for the `}` on line 2919 that closes the DateTimeExtensions class**

### Step 3: Position Your Cursor

1. Place your cursor on line **2919** (the closing brace)
2. Press **Enter** to create a new line **above** the closing brace
3. You should now be on line **2919** with a blank line

### Step 4: Copy the Import Methods

1. Open `KPI_IMPORT_METHODS.cs`
2. **Select ALL code from line 6 to the end** (everything after the comment header)
3. Start from: `#region KPI Import/Export Methods`
4. End at: `#endregion`
5. Copy the selected code (Ctrl+C)

### Step 5: Paste the Code

1. Go back to `KPIsAppService.cs`
2. Make sure cursor is on the blank line you created (should be line 2919)
3. **Paste the code** (Ctrl+V)
4. The code should be inserted **before** the closing brace of the class

### Step 6: Verify the Structure

After pasting, your file should look like this:

```csharp
// Line 2900-2918: DateTimeExtensions class
    public static DateTime StartOfQuarter(this DateTime dt)
    {
        int quarter = (dt.Month - 1) / 3 + 1;
        int startMonth = (quarter - 1) * 3 + 1;
        return new DateTime(dt.Year, startMonth, 1);
    }
}

// Line 2920-2921: Empty lines

// NEW CODE STARTS HERE (line 2922)
#region KPI Import/Export Methods

        /// <summary>
        /// Get Excel template for importing KPI definitions
        /// </summary>
        public async Task<FileDto> GetKPIImportTemplate()
        {
            // ... method implementation ...
        }

        /// <summary>
        /// Get Excel template for importing KPI entries/data
        /// </summary>
        public async Task<FileDto> GetKPIEntriesImportTemplate()
        {
            // ... method implementation ...
        }

        /// <summary>
        /// Import KPI definitions from Excel file
        /// </summary>
        public async Task<ImportKPIsFromExcelOutput> ImportKPIsFromExcel(ImportKPIsFromExcelInput input)
        {
            // ... method implementation ...
        }

        /// <summary>
        /// Import KPI entries/data from Excel file
        /// </summary>
        public async Task<ImportKPIEntriesFromExcelOutput> ImportKPIEntriesFromExcel(ImportKPIEntriesFromExcelInput input)
        {
            // ... method implementation ...
        }

        #region Helper Methods for Import
        // ... helper methods ...
        #endregion

#endregion

    } // <-- This is the KPIsAppService class closing brace (should now be around line 3600+)

// Line 3600+: DTO classes continue below...
```

### Step 7: Fix Indentation (Important!)

The pasted code should have **8 spaces** or **2 tabs** indentation to match the class methods.

1. Select all the pasted code
2. In Visual Studio: Press **Ctrl+K, Ctrl+F** (Format Selection)
3. Or manually ensure proper indentation

### Step 8: Add Missing Using Statement

At the **top of the file** (around line 1-50), add this using statement if not already present:

```csharp
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
```

Look for the using statements section:
```csharp
using Abp.Application.Services.Dto;
using Abp.Authorization;
using Abp.BackgroundJobs;
// ... other usings ...
using NPOI.SS.UserModel;  // ADD THIS
using NPOI.XSSF.UserModel;  // ADD THIS
```

### Step 9: Save and Build

1. **Save** the file (Ctrl+S)
2. **Build** the solution (Ctrl+Shift+B)
3. Check for any compilation errors

---

## 🐛 Common Issues and Fixes

### Issue 1: Missing System.Linq
**Error**: `'IRow' does not contain a definition for 'Contains'`

**Fix**: Add at top of file:
```csharp
using System.Linq;
```

### Issue 2: NPOI Types Not Found
**Error**: `The type or namespace name 'NPOI' could not be found`

**Fix**: Ensure NPOI is installed. If not, run in Package Manager Console:
```
Install-Package NPOI -Version 2.5.6
```

### Issue 3: CreateExcelPackage Not Found
**Error**: `'KPIsAppService' does not contain a definition for 'CreateExcelPackage'`

**Fix**: This method should exist in `NpoiExcelExporterBase`. Verify the class inherits from it:
```csharp
public class KPIsAppService : GRCAppServiceBase, IKPIsAppService
```

Check if there's a base exporter class. If the method doesn't exist, you may need to use the `_kpIsExcelExporter` instead.

### Issue 4: Indentation Issues
**Symptom**: Code looks misaligned

**Fix**:
1. Select all pasted code
2. Right-click → Format Selection
3. Or use Ctrl+K, Ctrl+F

---

## ✅ Verification Checklist

After integration, verify:

- [ ] File compiles without errors
- [ ] No red squiggly lines in the code
- [ ] `GetKPIImportTemplate()` method is present
- [ ] `GetKPIEntriesImportTemplate()` method is present
- [ ] `ImportKPIsFromExcel()` method is present
- [ ] `ImportKPIEntriesFromExcel()` method is present
- [ ] Helper methods are inside `#region Helper Methods for Import`
- [ ] Class closing brace `}` is still at the end (after all methods)
- [ ] Build succeeds with exit code 0

---

## 📊 What You're Adding

### 4 Main Methods:

1. **`GetKPIImportTemplate()`** (Lines ~50-150)
   - Returns Excel template for importing KPI definitions
   - Includes instructions sheet
   - Example rows with sample data

2. **`GetKPIEntriesImportTemplate()`** (Lines ~150-250)
   - Returns Excel template for importing KPI data/entries
   - Includes instructions sheet
   - Example rows with sample data

3. **`ImportKPIsFromExcel()`** (Lines ~250-500)
   - Reads Excel file with KPI definitions
   - Validates required fields
   - Creates new KPIs in database
   - Skips duplicates
   - Returns detailed results with errors

4. **`ImportKPIEntriesFromExcel()`** (Lines ~500-750)
   - Reads Excel file with KPI data
   - Validates KPI exists
   - Creates new entries or updates existing
   - Returns detailed results with errors

### 3 Helper Methods:

1. **`FindColumnIndex()`** - Finds column by header name
2. **`GetCellValue()`** - Extracts cell value as string
3. **`MapFrequencyToEnum()`** - Converts frequency strings to standard format

---

## 🎯 Expected File Size After Integration

- **Before**: ~3,010 lines
- **After**: ~3,750 lines (added ~740 lines)

---

## 🚀 Next Steps After Integration

Once you've successfully integrated the code:

1. ✅ Build the solution
2. ✅ Fix any compilation errors
3. ✅ Proceed to **Frontend Implementation**:
   - Import UI Modal
   - Import JavaScript
   - Import Buttons on Index page

I'll continue with the frontend implementation once you confirm the backend integration is complete.

---

## 💡 Tips

- Use **Find & Replace** (Ctrl+H) if you need to adjust any code
- Use **Go to Line** (Ctrl+G) to navigate quickly
- Keep a backup of `KPIsAppService.cs` before editing
- If you encounter issues, you can revert and try again

---

## ❓ Need Help?

If you encounter any issues during integration:

1. Check the **Build Output** window for specific error messages
2. Verify all using statements are present
3. Ensure proper indentation
4. Confirm NPOI package is installed
5. Let me know the specific error message for assistance

---

**Ready to proceed?** Once you've completed the integration and the solution builds successfully, let me know and I'll continue with the frontend implementation!
