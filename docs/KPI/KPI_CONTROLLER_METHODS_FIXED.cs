// ============================================================================
// KPI IMPORT CONTROLLER METHODS - FIXED VERSION
// ============================================================================
//
// ISSUE FIXED: FileDto.FileToken is a cache token, not file bytes
// SOLUTION: Use app.downloadTempFile() pattern OR redirect to File/DownloadTempFile
//
// PASTE THESE INTO: src/GRC.Web.Mvc/Areas/App/Controllers/KPIsController.cs
// ============================================================================

#region Import/Export Controller Actions

/// <summary>
/// Import KPI definitions from Excel file
/// </summary>
[HttpPost]
public async Task<JsonResult> ImportKPIsFromExcel(IFormFile file)
{
    try
    {
        if (file == null || file.Length == 0)
        {
            return Json(new { success = false, error = L("PleaseSelectValidFile") });
        }

        var allowedExtensions = new[] { ".xlsx", ".xls" };
        var fileExtension = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!allowedExtensions.Contains(fileExtension))
        {
            return Json(new { success = false, error = L("InvalidFileFormat") });
        }

        if (file.Length > 10 * 1024 * 1024)
        {
            return Json(new { success = false, error = L("FileSizeTooLarge") });
        }

        var input = new ImportKPIsFromExcelInput { File = file };
        var result = await _kpIsAppService.ImportKPIsFromExcel(input);

        return Json(new
        {
            success = true,
            totalRows = result.TotalRows,
            successCount = result.SuccessCount,
            errorCount = result.ErrorCount,
            skippedCount = result.SkippedCount,
            errors = result.Errors,
            messages = result.Messages
        });
    }
    catch (Exception ex)
    {
        Logger.Error("Error importing KPIs from Excel", ex);
        return Json(new { success = false, error = L("ImportError") + ": " + ex.Message });
    }
}

/// <summary>
/// Import KPI entries/data from Excel file
/// </summary>
[HttpPost]
public async Task<JsonResult> ImportKPIEntriesFromExcel(IFormFile file)
{
    try
    {
        if (file == null || file.Length == 0)
        {
            return Json(new { success = false, error = L("PleaseSelectValidFile") });
        }

        var allowedExtensions = new[] { ".xlsx", ".xls" };
        var fileExtension = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!allowedExtensions.Contains(fileExtension))
        {
            return Json(new { success = false, error = L("InvalidFileFormat") });
        }

        if (file.Length > 10 * 1024 * 1024)
        {
            return Json(new { success = false, error = L("FileSizeTooLarge") });
        }

        var input = new ImportKPIEntriesFromExcelInput { File = file };
        var result = await _kpIsAppService.ImportKPIEntriesFromExcel(input);

        return Json(new
        {
            success = true,
            totalRows = result.TotalRows,
            successCount = result.SuccessCount,
            errorCount = result.ErrorCount,
            skippedCount = result.SkippedCount,
            updatedCount = result.UpdatedCount,
            errors = result.Errors,
            messages = result.Messages
        });
    }
    catch (Exception ex)
    {
        Logger.Error("Error importing KPI entries from Excel", ex);
        return Json(new { success = false, error = L("ImportError") + ": " + ex.Message });
    }
}

/// <summary>
/// Show Import KPIs modal
/// </summary>
public async Task<PartialViewResult> ImportKPIsModal()
{
    return PartialView("_ImportKPIsModal");
}

/// <summary>
/// Show Import KPI Entries modal
/// </summary>
public async Task<PartialViewResult> ImportKPIEntriesModal()
{
    return PartialView("_ImportKPIEntriesModal");
}

/// <summary>
/// Download KPI import template
/// FIXED: Now returns JsonResult with FileDto for app.downloadTempFile()
/// </summary>
public async Task<JsonResult> DownloadKPIImportTemplate()
{
    try
    {
        var file = await _kpIsAppService.GetKPIImportTemplate();
        return Json(file);
    }
    catch (Exception ex)
    {
        Logger.Error("Error downloading KPI import template", ex);
        throw;
    }
}

/// <summary>
/// Download KPI entries import template
/// FIXED: Now returns JsonResult with FileDto for app.downloadTempFile()
/// </summary>
public async Task<JsonResult> DownloadKPIEntriesImportTemplate()
{
    try
    {
        var file = await _kpIsAppService.GetKPIEntriesImportTemplate();
        return Json(file);
    }
    catch (Exception ex)
    {
        Logger.Error("Error downloading KPI entries import template", ex);
        throw;
    }
}

#endregion

// ============================================================================
// USING STATEMENTS REQUIRED:
// ============================================================================
//
// using System.IO;
// using System.Linq;
// using Microsoft.AspNetCore.Http;
// using GRC.KPIManagement.Dtos;
//
// ============================================================================

// ============================================================================
// UPDATED VIEW CODE:
// ============================================================================
//
// Change template download links in modal views from:
//     <a href="@Url.Action("DownloadKPIImportTemplate", "KPIs")">
//
// To JavaScript click handlers:
//     <a href="javascript:void(0)" id="DownloadKPITemplateLink">
//
// And add JavaScript:
//     $('#DownloadKPITemplateLink').click(function() {
//         var url = abp.appPath + 'App/KPIs/DownloadKPIImportTemplate';
//         $.get(url).done(function(result) {
//             app.downloadTempFile(result);
//         });
//     });
//
// ============================================================================
