// ============================================================================
// KPI IMPORT/EXPORT CONTROLLER METHODS
// ============================================================================
//
// PASTE THESE METHODS INTO: src/GRC.Web.Mvc/Areas/App/Controllers/KPIsController.cs
// LOCATION: Inside the KPIsController class
//
// These controller methods handle file uploads and call the application service
// This follows proper MVC pattern: Controller → Service
// ============================================================================

#region Import/Export Controller Actions

/// <summary>
/// Import KPI definitions from Excel file
/// </summary>
/// <param name="file">Excel file containing KPI definitions</param>
/// <returns>Import results with success/error counts</returns>
[HttpPost]
public async Task<JsonResult> ImportKPIsFromExcel(IFormFile file)
{
    try
    {
        // Validate file
        if (file == null || file.Length == 0)
        {
            return Json(new
            {
                success = false,
                error = L("PleaseSelectValidFile")
            });
        }

        // Validate file extension
        var allowedExtensions = new[] { ".xlsx", ".xls" };
        var fileExtension = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!allowedExtensions.Contains(fileExtension))
        {
            return Json(new
            {
                success = false,
                error = L("InvalidFileFormat")
            });
        }

        // Validate file size (max 10MB)
        if (file.Length > 10 * 1024 * 1024)
        {
            return Json(new
            {
                success = false,
                error = L("FileSizeTooLarge")
            });
        }

        // Create input and call service
        var input = new ImportKPIsFromExcelInput
        {
            File = file
        };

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
        return Json(new
        {
            success = false,
            error = L("ImportError") + ": " + ex.Message
        });
    }
}

/// <summary>
/// Import KPI entries/data from Excel file
/// </summary>
/// <param name="file">Excel file containing KPI entry data</param>
/// <returns>Import results with success/error counts</returns>
[HttpPost]
public async Task<JsonResult> ImportKPIEntriesFromExcel(IFormFile file)
{
    try
    {
        // Validate file
        if (file == null || file.Length == 0)
        {
            return Json(new
            {
                success = false,
                error = L("PleaseSelectValidFile")
            });
        }

        // Validate file extension
        var allowedExtensions = new[] { ".xlsx", ".xls" };
        var fileExtension = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!allowedExtensions.Contains(fileExtension))
        {
            return Json(new
            {
                success = false,
                error = L("InvalidFileFormat")
            });
        }

        // Validate file size (max 10MB)
        if (file.Length > 10 * 1024 * 1024)
        {
            return Json(new
            {
                success = false,
                error = L("FileSizeTooLarge")
            });
        }

        // Create input and call service
        var input = new ImportKPIEntriesFromExcelInput
        {
            File = file
        };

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
        return Json(new
        {
            success = false,
            error = L("ImportError") + ": " + ex.Message
        });
    }
}

/// <summary>
/// Show Import KPIs modal dialog
/// </summary>
/// <returns>Partial view for import modal</returns>
public async Task<PartialViewResult> ImportKPIsModal()
{
    return PartialView("_ImportKPIsModal");
}

/// <summary>
/// Show Import KPI Entries modal dialog
/// </summary>
/// <returns>Partial view for import entries modal</returns>
public async Task<PartialViewResult> ImportKPIEntriesModal()
{
    return PartialView("_ImportKPIEntriesModal");
}

/// <summary>
/// Download Excel template for importing KPI definitions
/// </summary>
/// <returns>Excel file download</returns>
public async Task<FileResult> DownloadKPIImportTemplate()
{
    try
    {
        var file = await _kpIsAppService.GetKPIImportTemplate();

        // Return file for download
        return File(file.FileToken, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", file.FileName);
    }
    catch (Exception ex)
    {
        Logger.Error("Error downloading KPI import template", ex);
        throw;
    }
}

/// <summary>
/// Download Excel template for importing KPI entries/data
/// </summary>
/// <returns>Excel file download</returns>
public async Task<FileResult> DownloadKPIEntriesImportTemplate()
{
    try
    {
        var file = await _kpIsAppService.GetKPIEntriesImportTemplate();

        // Return file for download
        return File(file.FileToken, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", file.FileName);
    }
    catch (Exception ex)
    {
        Logger.Error("Error downloading KPI entries import template", ex);
        throw;
    }
}

#endregion

// ============================================================================
// USING STATEMENTS REQUIRED (add at top of file if not present):
// ============================================================================
//
// using System.IO;
// using Microsoft.AspNetCore.Http;
// using GRC.KPIManagement.Dtos;
//
// ============================================================================

// ============================================================================
// UPDATED JAVASCRIPT AJAX CALLS:
// ============================================================================
//
// Change from:
//     url: abp.appPath + 'api/services/app/KPIs/ImportKPIEntriesFromExcel'
//
// To:
//     url: abp.appPath + 'App/KPIs/ImportKPIEntriesFromExcel'
//
// ============================================================================
