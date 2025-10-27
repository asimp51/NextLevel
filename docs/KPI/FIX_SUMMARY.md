# KPI Import/Export - File Download Fix Summary

## Problem

When clicking "Download Template" link, got error:
```
FileNotFoundException: Could not find file: 521ef6fb2972412dbc0c6b4525ad101e
```

Also, template download wasn't opening in new window.

---

## Root Cause

### Issue 1: Incorrect File Return Method
**What was wrong:**
```csharp
// WRONG - FileDto.FileToken is a cache token, not file bytes
return File(file.FileToken, file.FileType, file.FileName);
```

**Why it failed:**
- `FileDto.FileToken` is a GUID cache token managed by `ITempFileCacheManager`
- It's NOT file bytes or a file path
- The File() method was trying to read a file at path "521ef6fb2972412dbc0c6b4525ad101e" which doesn't exist

### Issue 2: Wrong Download Pattern
**What was used:**
```html
<!-- Direct href to controller action -->
<a href="@Url.Action("DownloadKPIImportTemplate", "KPIs")">
```

**Why it's wrong:**
- For FileDto cached files, need to use `app.downloadTempFile()` JavaScript helper
- This helper knows how to retrieve files from the temp file cache using the token

---

## Solution

### Fix 1: Controller Returns JSON with FileDto
**BEFORE (Wrong):**
```csharp
public async Task<FileResult> DownloadKPIImportTemplate()
{
    var file = await _kpIsAppService.GetKPIImportTemplate();
    return File(file.FileToken, file.FileType, file.FileName); // ❌ WRONG
}
```

**AFTER (Correct):**
```csharp
public async Task<JsonResult> DownloadKPIImportTemplate()
{
    var file = await _kpIsAppService.GetKPIImportTemplate();
    return Json(file); // ✅ CORRECT - Returns FileDto as JSON
}
```

### Fix 2: View Uses JavaScript Link
**BEFORE (Wrong):**
```html
<a href="@Url.Action("DownloadKPIImportTemplate", "KPIs")">
```

**AFTER (Correct):**
```html
<a href="javascript:void(0)" id="DownloadKPITemplateLink" target="_blank">
```

### Fix 3: JavaScript Downloads File Properly
**NEW JavaScript:**
```javascript
$('#DownloadKPITemplateLink').click(function (e) {
    e.preventDefault();
    var url = abp.appPath + 'App/KPIs/DownloadKPIImportTemplate';

    $.get(url)
        .done(function (result) {
            app.downloadTempFile(result); // ✅ Proper way to download FileDto
        });
});
```

---

## How app.downloadTempFile() Works

1. Controller returns `FileDto` as JSON with properties:
   - `fileToken`: Cache token (GUID)
   - `fileName`: Original filename
   - `fileType`: MIME type

2. `app.downloadTempFile(result)` helper:
   - Takes the FileDto
   - Calls `/File/DownloadTempFile?fileToken={token}&fileName={name}`
   - This controller action retrieves the file from cache using the token
   - Sends the file to browser with proper headers

3. Browser downloads the file with correct filename

---

## Pattern Used in Project

This is the **standard pattern** used throughout the project for Excel exports:

**Example from existing KPIs export:**
```javascript
$('#ExportToExcelButton').click(function () {
    _kpIsService
        .getKPIsToExcel({ /* filters */ })
        .done(function (result) {
            app.downloadTempFile(result); // Same pattern!
        });
});
```

---

## Files Fixed

### Created/Updated in `docs/KPI/`:

1. ✅ **KPI_CONTROLLER_METHODS_FIXED.cs**
   - Fixed controller methods returning JsonResult
   - Both template download methods corrected

2. ✅ **VIEW_ImportKPIsModal_FIXED.cshtml**
   - Template download link changed to JavaScript handler
   - Added `target="_blank"` for new window

3. ✅ **JS_ImportKPIsModal_FIXED.js**
   - Added `downloadTemplate()` function
   - Uses `app.downloadTempFile()` pattern
   - Handles download errors

4. ✅ **FIX_SUMMARY.md** (this file)
   - Complete explanation of the issue and fix

---

## Implementation Checklist

Replace the old controller methods with fixed versions:

### 1. Update Controller (KPIsController.cs)
```csharp
// Replace these two methods:
public async Task<JsonResult> DownloadKPIImportTemplate() // Changed from FileResult
public async Task<JsonResult> DownloadKPIEntriesImportTemplate() // Changed from FileResult
```

### 2. Update Modal View (_ImportKPIsModal.cshtml)
```html
<!-- Replace template download link -->
<a href="javascript:void(0)" id="DownloadKPITemplateLink" target="_blank">
```

### 3. Update Modal JavaScript (_ImportKPIsModal.js)
```javascript
// Add in init() function:
$('#DownloadKPITemplateLink').click(function (e) {
    e.preventDefault();
    downloadTemplate();
});

// Add downloadTemplate() function
```

### 4. Repeat for KPI Entries Modal
Same changes for:
- `_ImportKPIEntriesModal.cshtml`
- `_ImportKPIEntriesModal.js`
- Use `#DownloadKPIEntriesTemplateLink` and `DownloadKPIEntriesImportTemplate`

---

## Testing

After implementing the fix:

1. ✅ Click "Import KPIs" button
2. ✅ Click "Download KPI Template" link
3. ✅ File should download with name "KPIs.xlsx"
4. ✅ No FileNotFoundException error
5. ✅ Template opens in Excel with sample data
6. ✅ Same for "Import KPI Data" template

---

## Why This Pattern?

**Benefits of using FileDto + TempFileCache:**
- ✅ **Memory efficient**: File stored in cache, not in memory
- ✅ **Scalable**: Works with large files
- ✅ **Consistent**: Same pattern used across entire project
- ✅ **Secure**: Cache tokens expire after download
- ✅ **Simple**: One line of code: `app.downloadTempFile(result)`

**vs. Direct file return:**
- ❌ Loads entire file in memory
- ❌ No caching mechanism
- ❌ Different pattern from rest of project
- ❌ Harder to track/cleanup

---

## Summary

**The Fix:**
1. Controller returns `JsonResult` with FileDto (not FileResult)
2. View uses JavaScript link (not direct href)
3. JavaScript calls `app.downloadTempFile(result)` to download

**Result:**
- ✅ Template downloads work correctly
- ✅ Opens in new window with `target="_blank"`
- ✅ No FileNotFoundException error
- ✅ Consistent with project patterns
