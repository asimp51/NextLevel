// ============================================================================
// KPI IMPORT TEMPLATE WITH REFERENCE GUIDE
// ============================================================================
// FILE: Add this method to KPIsAppService.cs to replace GetKPIImportTemplate()
// PURPOSE: Creates Excel template with reference sheets explaining Frequency and Metric codes
// ============================================================================

/// <summary>
/// Get Excel template for importing KPI definitions with reference guide
/// </summary>
public async Task<FileDto> GetKPIImportTemplate()
{
    using (var workbook = new NPOI.XSSF.UserModel.XSSFWorkbook())
    {
        // ========================================================================
        // SHEET 1: KPI DATA (Main template sheet)
        // ========================================================================
        var dataSheet = workbook.CreateSheet("KPI Data");

        // Create header row
        var headerRow = dataSheet.CreateRow(0);
        var headerStyle = workbook.CreateCellStyle();
        var headerFont = workbook.CreateFont();
        headerFont.IsBold = true;
        headerFont.Color = NPOI.HSSF.Util.HSSFColor.White.Index;
        headerStyle.SetFont(headerFont);
        headerStyle.FillForegroundColor = NPOI.HSSF.Util.HSSFColor.DarkBlue.Index;
        headerStyle.FillPattern = NPOI.SS.UserModel.FillPattern.SolidForeground;

        string[] headers = {
            "KPI Name (*)",
            "Description",
            "Frequency (*)",
            "Metric (*)",
            "Metric Name",
            "Start Value",
            "Target Value (*)",
            "Threshold Start",
            "Threshold End",
            "Organization Unit"
        };

        for (int i = 0; i < headers.Length; i++)
        {
            var cell = headerRow.CreateCell(i);
            cell.SetCellValue(headers[i]);
            cell.CellStyle = headerStyle;
            dataSheet.SetColumnWidth(i, 20 * 256);
        }

        // Add example row
        var exampleRow = dataSheet.CreateRow(1);
        exampleRow.CreateCell(0).SetCellValue("Revenue");
        exampleRow.CreateCell(1).SetCellValue("Monthly revenue tracking");
        exampleRow.CreateCell(2).SetCellValue("3");  // Monthly - see Reference sheet
        exampleRow.CreateCell(3).SetCellValue("2");  // $ - see Reference sheet
        exampleRow.CreateCell(4).SetCellValue("");   // Leave empty when using predefined metric
        exampleRow.CreateCell(5).SetCellValue("0");
        exampleRow.CreateCell(6).SetCellValue("100000");
        exampleRow.CreateCell(7).SetCellValue("80000");
        exampleRow.CreateCell(8).SetCellValue("120000");
        exampleRow.CreateCell(9).SetCellValue("Sales");

        // ========================================================================
        // SHEET 2: FREQUENCY REFERENCE
        // ========================================================================
        var freqSheet = workbook.CreateSheet("Frequency Reference");

        // Title
        var freqTitleRow = freqSheet.CreateRow(0);
        var titleStyle = workbook.CreateCellStyle();
        var titleFont = workbook.CreateFont();
        titleFont.IsBold = true;
        titleFont.FontHeightInPoints = 14;
        titleStyle.SetFont(titleFont);

        var freqTitle = freqTitleRow.CreateCell(0);
        freqTitle.SetCellValue("FREQUENCY CODES - Use these numbers in the Frequency column");
        freqTitle.CellStyle = titleStyle;

        // Headers
        var freqHeaderRow = freqSheet.CreateRow(2);
        freqHeaderRow.CreateCell(0).SetCellValue("Code");
        freqHeaderRow.CreateCell(1).SetCellValue("Frequency");
        freqHeaderRow.CreateCell(2).SetCellValue("Description");

        for (int i = 0; i < 3; i++)
        {
            freqHeaderRow.GetCell(i).CellStyle = headerStyle;
        }

        // Frequency values
        string[,] frequencies = {
            { "1", "Daily", "KPI measured every day" },
            { "2", "Weekly", "KPI measured every week" },
            { "3", "Monthly", "KPI measured every month" },
            { "4", "Quarterly", "KPI measured every quarter (3 months)" },
            { "5", "Yearly", "KPI measured every year" }
        };

        for (int i = 0; i < frequencies.GetLength(0); i++)
        {
            var row = freqSheet.CreateRow(i + 3);
            for (int j = 0; j < 3; j++)
            {
                row.CreateCell(j).SetCellValue(frequencies[i, j]);
            }
        }

        // Set column widths
        freqSheet.SetColumnWidth(0, 10 * 256);
        freqSheet.SetColumnWidth(1, 15 * 256);
        freqSheet.SetColumnWidth(2, 40 * 256);

        // ========================================================================
        // SHEET 3: METRIC REFERENCE
        // ========================================================================
        var metricSheet = workbook.CreateSheet("Metric Reference");

        // Title
        var metricTitleRow = metricSheet.CreateRow(0);
        var metricTitle = metricTitleRow.CreateCell(0);
        metricTitle.SetCellValue("METRIC CODES - Use these numbers in the Metric column");
        metricTitle.CellStyle = titleStyle;

        // Headers
        var metricHeaderRow = metricSheet.CreateRow(2);
        metricHeaderRow.CreateCell(0).SetCellValue("Code");
        metricHeaderRow.CreateCell(1).SetCellValue("Metric");
        metricHeaderRow.CreateCell(2).SetCellValue("Example");

        for (int i = 0; i < 3; i++)
        {
            metricHeaderRow.GetCell(i).CellStyle = headerStyle;
        }

        // Metric values
        string[,] metrics = {
            { "1", "%", "85.5% (percentage)" },
            { "2", "$", "$50,000 (US Dollar)" },
            { "3", "€", "€45,000 (Euro)" },
            { "4", "£", "£40,000 (British Pound)" },
            { "5", "¥", "¥5,000,000 (Yen)" },
            { "6", "USD", "50,000 USD" },
            { "7", "EUR", "45,000 EUR" },
            { "8", "GBP", "40,000 GBP" },
            { "9", "dollars", "50,000 dollars" },
            { "10", "euros", "45,000 euros" },
            { "11", "pounds", "40,000 pounds" },
            { "12", "answers", "150 answers" },
            { "13", "articles", "25 articles" },
            { "14", "clients", "500 clients" },
            { "15", "items", "1,200 items" },
            { "16", "meetings", "45 meetings" },
            { "17", "NPS", "72 NPS" },
            { "18", "people", "350 people" },
            { "19", "persons", "350 persons" },
            { "20", "posts", "180 posts" },
            { "21", "projects", "12 projects" },
            { "22", "signups", "850 signups" },
            { "23", "trials", "95 trials" },
            { "24", "visitors", "5,200 visitors" },
            { "25", "Other (Custom)", "Use Metric Name column for custom metric" }
        };

        for (int i = 0; i < metrics.GetLength(0); i++)
        {
            var row = metricSheet.CreateRow(i + 3);
            for (int j = 0; j < 3; j++)
            {
                row.CreateCell(j).SetCellValue(metrics[i, j]);
            }
        }

        // Set column widths
        metricSheet.SetColumnWidth(0, 10 * 256);
        metricSheet.SetColumnWidth(1, 20 * 256);
        metricSheet.SetColumnWidth(2, 40 * 256);

        // ========================================================================
        // SHEET 4: INSTRUCTIONS
        // ========================================================================
        var instructSheet = workbook.CreateSheet("Instructions");

        int rowNum = 0;
        var instrTitle = instructSheet.CreateRow(rowNum++).CreateCell(0);
        instrTitle.SetCellValue("HOW TO USE THIS TEMPLATE");
        instrTitle.CellStyle = titleStyle;

        rowNum++; // Empty row

        var instructions = new string[] {
            "1. REQUIRED FIELDS (marked with *)",
            "   • KPI Name: Unique name for your KPI",
            "   • Frequency: Use code from 'Frequency Reference' sheet (1-5)",
            "   • Metric: Use code from 'Metric Reference' sheet (1-25)",
            "   • Target Value: The goal/target for this KPI",
            "",
            "2. OPTIONAL FIELDS",
            "   • Description: Details about the KPI",
            "   • Metric Name: Only fill this if Metric = 25 (Custom)",
            "   • Start Value: Initial value (default 0)",
            "   • Threshold Start: Lower acceptable limit",
            "   • Threshold End: Upper acceptable limit",
            "   • Organization Unit: Department/Unit name",
            "",
            "3. EXAMPLES",
            "   Revenue KPI:",
            "   - Name: 'Monthly Revenue'",
            "   - Frequency: 3 (Monthly)",
            "   - Metric: 2 ($)",
            "   - Target: 100000",
            "",
            "   Customer Satisfaction:",
            "   - Name: 'Customer Satisfaction Score'",
            "   - Frequency: 4 (Quarterly)",
            "   - Metric: 1 (%)",
            "   - Target: 95",
            "",
            "4. TIPS",
            "   • Delete the example row before uploading",
            "   • Use 'Frequency Reference' sheet to find frequency codes",
            "   • Use 'Metric Reference' sheet to find metric codes",
            "   • For custom metrics, use Metric=25 and fill Metric Name",
            "   • Save as .xlsx or .xls format",
            "",
            "5. UPLOAD",
            "   • Go to KPI Import modal in the application",
            "   • Click 'Choose File' and select this filled template",
            "   • Click 'Upload' to import your KPIs"
        };

        foreach (var instruction in instructions)
        {
            instructSheet.CreateRow(rowNum++).CreateCell(0).SetCellValue(instruction);
        }

        instructSheet.SetColumnWidth(0, 80 * 256);

        // ========================================================================
        // SAVE TO TEMP FILE CACHE
        // ========================================================================
        using (var stream = new MemoryStream())
        {
            workbook.Write(stream);
            var fileBytes = stream.ToArray();

            var file = new FileDto("KPI_Import_Template.xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
            _tempFileCacheManager.SetFile(file.FileToken, fileBytes);

            return await Task.FromResult(file);
        }
    }
}

// ============================================================================
// SUMMARY OF CHANGES
// ============================================================================
//
// This enhanced template includes:
//
// 1. **KPI Data Sheet**: Main template with example row
// 2. **Frequency Reference Sheet**: Lists all 5 frequency codes (1-5)
// 3. **Metric Reference Sheet**: Lists all 25 metric codes (1-25)
// 4. **Instructions Sheet**: Complete guide on how to use the template
//
// Benefits:
// - Users can see all available frequency options
// - Users can see all available metric options
// - No guessing what number to use
// - Professional, self-documenting template
// - Reduces import errors
//
// The template properly saves to cache using _tempFileCacheManager.SetFile()
// so it will work with app.downloadTempFile() pattern.
//
// ============================================================================
