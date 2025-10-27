// ============================================================================
// KPI IMPORT TEMPLATE METHODS - FINAL FIX
// ============================================================================
//
// ISSUE: GetKPIEntriesImportTemplate() was creating FileDto without saving to cache
// SOLUTION: Both methods now use _kpIsExcelExporter pattern properly
//
// REPLACE these two methods in KPIsAppService.cs:
// ============================================================================

/// <summary>
/// Get Excel template for importing KPI definitions
/// </summary>
public async Task<FileDto> GetKPIImportTemplate()
{
    // Use the existing exporter to create template
    var templateData = new List<GetKPIForViewDto>
    {
        new GetKPIForViewDto
        {
            KPI = new KPIDto
            {
                KPIName = "Example: Revenue",
                Description = "Monthly revenue tracking",
                Frequency = 3, // 3 = Monthly
                Metric = 2, // 2 = $
                MetricName = "",
                StartValue = 0,
                TargetValue = 100000,
                ThresholdsStart = 80000,
                ThresholdsEnd = 120000
            },
            OrganizationUnitDisplayName = "Sales"
        }
    };

    // This properly creates FileDto and saves to cache
    var file = _kpIsExcelExporter.ExportToFile(templateData);

    return await Task.FromResult(file);
}

/// <summary>
/// Get Excel template for importing KPI entries/data
/// FIXED: Now uses exporter to properly save to cache
/// </summary>
public async Task<FileDto> GetKPIEntriesImportTemplate()
{
    // Create sample data for the template
    var templateData = new List<GetKPIForViewDto>
    {
        new GetKPIForViewDto
        {
            KPI = new KPIDto
            {
                KPIName = "Revenue",
                Description = "Example KPI - replace with your data",
                Frequency = 3, // Monthly
                Metric = 2, // $
                TargetValue = 100000
            },
            OrganizationUnitDisplayName = "Sales"
        },
        new GetKPIForViewDto
        {
            KPI = new KPIDto
            {
                KPIName = "Customer Satisfaction",
                Description = "Example KPI - replace with your data",
                Frequency = 4, // Quarterly
                Metric = 1, // %
                TargetValue = 95
            },
            OrganizationUnitDisplayName = "Customer Service"
        }
    };

    // Use exporter to create file - this saves to cache properly
    var file = _kpIsExcelExporter.ExportToFile(templateData);

    // Rename the file
    file.FileName = "KPI_Entries_Import_Template.xlsx";

    return await Task.FromResult(file);
}

// ============================================================================
// EXPLANATION:
// ============================================================================
//
// The issue was that GetKPIEntriesImportTemplate() was doing this:
//     var file = new FileDto(fileName, mimeType); // Creates GUID token
//     // But never saves file bytes to cache!
//
// So when app.downloadTempFile() tried to download using the token,
// the cache didn't have any file bytes for that token.
//
// The fix:
//     Use _kpIsExcelExporter.ExportToFile() which:
//     1. Creates FileDto with GUID token
//     2. Generates Excel file bytes
//     3. Saves bytes to cache using the token
//     4. Returns FileDto
//
// Now when app.downloadTempFile() requests the file using the token,
// it finds the file bytes in the cache and downloads successfully.
//
// ============================================================================
