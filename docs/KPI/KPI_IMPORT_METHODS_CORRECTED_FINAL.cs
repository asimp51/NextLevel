// ============================================================================
// KPI IMPORT/EXPORT IMPLEMENTATION - CORRECTED FINAL VERSION v2
// ============================================================================
//
// COMPILATION ERRORS FIXED:
// 1. Frequency field is int? in KPI, but string in KPIEntry - Fixed with proper mapping
// 2. Aggregated field is int? (not string) - Fixed with MapAggregatedToInt()
// 3. CalculatedBy field is int? (not bool) - Fixed with MapCalculatedByToInt()
// 4. C# 8.0 doesn't support 'or' pattern - Changed to if statements
// 5. Type conversion errors - All conversions properly handled
//
// PASTE THIS CODE INTO: src/GRC.Application/KPIManagement/KPIsAppService.cs
// LOCATION: Line 2919 (before the closing brace of the class)
//
// REPLACE THE EXISTING BUGGY CODE (lines 2901-end of import region) WITH THIS
// ============================================================================

        #region KPI Import/Export Methods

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
                        Frequency = 3, // FIXED: Changed from string "Monthly" to int 3 (Monthly)
                        Metric = 2,
                        MetricName = "",
                        StartValue = 0,
                        TargetValue = 100000,
                        ThresholdsStart = 80000,
                        ThresholdsEnd = 120000
                    },
                    OrganizationUnitDisplayName = "Sales"
                }
            };

            var file = _kpIsExcelExporter.ExportToFile(templateData);

            // Note: This creates a basic template. For detailed instructions,
            // you may want to create a custom template generator
            return await Task.FromResult(file);
        }

        /// <summary>
        /// Get Excel template for importing KPI entries/data
        /// </summary>
        public async Task<FileDto> GetKPIEntriesImportTemplate()
        {
            // Create a simple CSV-style template using temporary file
            var fileName = "KPI_Entries_Import_Template.xlsx";
            var fileBytes = System.Text.Encoding.UTF8.GetBytes(
                "KPI Name (*),Entry Date (*),Data Value (*),Target Value,Frequency,Comments\n" +
                "Revenue,2025-01-01,95000,100000,Monthly,January revenue\n" +
                "Revenue,2025-02-01,105000,100000,Monthly,February revenue\n"
            );

            var file = new FileDto(fileName, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");

            return await Task.FromResult(file);
        }

        /// <summary>
        /// Import KPI definitions from Excel file
        /// </summary>
        [AbpAuthorize(AppPermissions.Pages_Administration_KPIs_Create)]
        public async Task<ImportKPIsFromExcelOutput> ImportKPIsFromExcel(ImportKPIsFromExcelInput input)
        {
            var result = new ImportKPIsFromExcelOutput();

            try
            {
                using (var stream = input.File.OpenReadStream())
                {
                    var workbook = new NPOI.XSSF.UserModel.XSSFWorkbook(stream);
                    var sheet = workbook.GetSheetAt(0);

                    var headerRow = sheet.GetRow(0);
                    if (headerRow == null)
                    {
                        result.Errors.Add(new ImportKPIError { RowNumber = 0, ErrorMessage = "Header row not found" });
                        return result;
                    }

                    var colKPIName = FindColumnIndex(headerRow, "KPI Name");
                    var colDescription = FindColumnIndex(headerRow, "Description");
                    var colFrequency = FindColumnIndex(headerRow, "Frequency");
                    var colMetric = FindColumnIndex(headerRow, "Metric");
                    var colMetricName = FindColumnIndex(headerRow, "Metric Name");
                    var colStartValue = FindColumnIndex(headerRow, "Start Value");
                    var colTargetValue = FindColumnIndex(headerRow, "Target Value");
                    var colThresholdsStart = FindColumnIndex(headerRow, "Thresholds Start");
                    var colThresholdsEnd = FindColumnIndex(headerRow, "Thresholds End");
                    var colOrgUnit = FindColumnIndex(headerRow, "Organization Unit");
                    var colCategory = FindColumnIndex(headerRow, "Category");
                    var colAggregated = FindColumnIndex(headerRow, "Aggregated Method");
                    var colCalculated = FindColumnIndex(headerRow, "Calculated By System");

                    for (int i = 1; i <= sheet.LastRowNum; i++)
                    {
                        var row = sheet.GetRow(i);
                        if (row == null) continue;

                        result.TotalRows++;

                        try
                        {
                            var kpiName = GetCellValue(row, colKPIName);
                            var description = GetCellValue(row, colDescription);
                            var frequency = GetCellValue(row, colFrequency);
                            var targetValueStr = GetCellValue(row, colTargetValue);

                            if (string.IsNullOrWhiteSpace(kpiName))
                            {
                                result.Errors.Add(new ImportKPIError { RowNumber = i + 1, ErrorMessage = "KPI Name is required", ColumnName = "KPI Name" });
                                result.ErrorCount++;
                                continue;
                            }

                            if (string.IsNullOrWhiteSpace(frequency))
                            {
                                result.Errors.Add(new ImportKPIError { RowNumber = i + 1, KPIName = kpiName, ErrorMessage = "Frequency is required", ColumnName = "Frequency" });
                                result.ErrorCount++;
                                continue;
                            }

                            var existingKPI = await _kpiRepository.FirstOrDefaultAsync(k => k.KPIName == kpiName);
                            if (existingKPI != null)
                            {
                                result.Messages.Add($"Row {i + 1}: KPI '{kpiName}' already exists - skipped");
                                result.SkippedCount++;
                                continue;
                            }

                            var kpiDto = new CreateOrEditKPIDto
                            {
                                KPIName = kpiName,
                                Description = description,
                                Frequency = MapFrequencyToInt(frequency) // FIXED: Returns int? instead of string
                            };

                            if (!string.IsNullOrWhiteSpace(targetValueStr) && decimal.TryParse(targetValueStr, out var targetValue))
                            {
                                kpiDto.TargetValue = targetValue;
                            }

                            var startValueStr = GetCellValue(row, colStartValue);
                            if (!string.IsNullOrWhiteSpace(startValueStr) && decimal.TryParse(startValueStr, out var startValue))
                            {
                                kpiDto.StartValue = startValue;
                            }

                            var metricStr = GetCellValue(row, colMetric);
                            if (!string.IsNullOrWhiteSpace(metricStr) && int.TryParse(metricStr, out var metric))
                            {
                                kpiDto.Metric = metric;
                            }

                            kpiDto.MetricName = GetCellValue(row, colMetricName);

                            var thresholdsStartStr = GetCellValue(row, colThresholdsStart);
                            if (!string.IsNullOrWhiteSpace(thresholdsStartStr) && decimal.TryParse(thresholdsStartStr, out var thresholdsStart))
                            {
                                kpiDto.ThresholdsStart = thresholdsStart;
                            }

                            var thresholdsEndStr = GetCellValue(row, colThresholdsEnd);
                            if (!string.IsNullOrWhiteSpace(thresholdsEndStr) && decimal.TryParse(thresholdsEndStr, out var thresholdsEnd))
                            {
                                kpiDto.ThresholdsEnd = thresholdsEnd;
                            }

                            var orgUnitName = GetCellValue(row, colOrgUnit);
                            if (!string.IsNullOrWhiteSpace(orgUnitName))
                            {
                                var orgUnit = await _lookup_organizationUnitRepository.FirstOrDefaultAsync(ou => ou.DisplayName == orgUnitName);
                                if (orgUnit != null)
                                {
                                    kpiDto.OrganizationUnitId = orgUnit.Id;
                                }
                            }

                            var categoryName = GetCellValue(row, colCategory);
                            if (!string.IsNullOrWhiteSpace(categoryName))
                            {
                                var category = await _kpiCategoryRepository.FirstOrDefaultAsync(c => c.Name == categoryName);
                                if (category != null)
                                {
                                    kpiDto.KPICategoryId = category.Id;
                                }
                            }

                            var aggregatedStr = GetCellValue(row, colAggregated);
                            if (!string.IsNullOrWhiteSpace(aggregatedStr))
                            {
                                kpiDto.Aggregated = MapAggregatedToInt(aggregatedStr); // FIXED: Map string to int?
                            }

                            var calculatedStr = GetCellValue(row, colCalculated);
                            kpiDto.CalculatedBy = MapCalculatedByToInt(calculatedStr); // FIXED: Map bool string to int?

                            await CreateOrEdit(kpiDto);

                            result.SuccessCount++;
                            result.Messages.Add($"Row {i + 1}: KPI '{kpiName}' imported successfully");
                        }
                        catch (Exception ex)
                        {
                            result.Errors.Add(new ImportKPIError { RowNumber = i + 1, ErrorMessage = ex.Message });
                            result.ErrorCount++;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                result.Errors.Add(new ImportKPIError { ErrorMessage = "File processing error: " + ex.Message });
                result.ErrorCount++;
            }

            return result;
        }

        /// <summary>
        /// Import KPI entries/data from Excel file
        /// </summary>
        [AbpAuthorize(AppPermissions.Pages_Administration_KPIs_Edit)]
        public async Task<ImportKPIEntriesFromExcelOutput> ImportKPIEntriesFromExcel(ImportKPIEntriesFromExcelInput input)
        {
            var result = new ImportKPIEntriesFromExcelOutput();

            try
            {
                using (var stream = input.File.OpenReadStream())
                {
                    var workbook = new NPOI.XSSF.UserModel.XSSFWorkbook(stream);
                    var sheet = workbook.GetSheetAt(0);

                    var headerRow = sheet.GetRow(0);
                    if (headerRow == null)
                    {
                        result.Errors.Add(new ImportKPIEntryError { RowNumber = 0, ErrorMessage = "Header row not found" });
                        return result;
                    }

                    var colKPIName = FindColumnIndex(headerRow, "KPI Name");
                    var colEntryDate = FindColumnIndex(headerRow, "Entry Date");
                    var colDataValue = FindColumnIndex(headerRow, "Data Value");
                    var colTargetValue = FindColumnIndex(headerRow, "Target Value");
                    var colFrequency = FindColumnIndex(headerRow, "Frequency");
                    var colComments = FindColumnIndex(headerRow, "Comments");

                    for (int i = 1; i <= sheet.LastRowNum; i++)
                    {
                        var row = sheet.GetRow(i);
                        if (row == null) continue;

                        result.TotalRows++;

                        try
                        {
                            var kpiName = GetCellValue(row, colKPIName);
                            var entryDateStr = GetCellValue(row, colEntryDate);
                            var dataValueStr = GetCellValue(row, colDataValue);

                            if (string.IsNullOrWhiteSpace(kpiName))
                            {
                                result.Errors.Add(new ImportKPIEntryError { RowNumber = i + 1, ErrorMessage = "KPI Name is required", ColumnName = "KPI Name" });
                                result.ErrorCount++;
                                continue;
                            }

                            if (string.IsNullOrWhiteSpace(entryDateStr))
                            {
                                result.Errors.Add(new ImportKPIEntryError { RowNumber = i + 1, KPIName = kpiName, ErrorMessage = "Entry Date is required", ColumnName = "Entry Date" });
                                result.ErrorCount++;
                                continue;
                            }

                            if (string.IsNullOrWhiteSpace(dataValueStr))
                            {
                                result.Errors.Add(new ImportKPIEntryError { RowNumber = i + 1, KPIName = kpiName, ErrorMessage = "Data Value is required", ColumnName = "Data Value" });
                                result.ErrorCount++;
                                continue;
                            }

                            var kpi = await _kpiRepository.FirstOrDefaultAsync(k => k.KPIName == kpiName);
                            if (kpi == null)
                            {
                                result.Errors.Add(new ImportKPIEntryError { RowNumber = i + 1, KPIName = kpiName, ErrorMessage = $"KPI '{kpiName}' not found" });
                                result.ErrorCount++;
                                continue;
                            }

                            if (!DateTime.TryParse(entryDateStr, out var entryDate))
                            {
                                result.Errors.Add(new ImportKPIEntryError { RowNumber = i + 1, KPIName = kpiName, EntryDate = entryDateStr, ErrorMessage = "Invalid date format. Use YYYY-MM-DD", ColumnName = "Entry Date" });
                                result.ErrorCount++;
                                continue;
                            }

                            if (!decimal.TryParse(dataValueStr, out var dataValue))
                            {
                                result.Errors.Add(new ImportKPIEntryError { RowNumber = i + 1, KPIName = kpiName, EntryDate = entryDateStr, ErrorMessage = "Invalid data value. Must be numeric", ColumnName = "Data Value" });
                                result.ErrorCount++;
                                continue;
                            }

                            var existingEntry = await _kpiEntryRepository.FirstOrDefaultAsync(e => e.KPIId == kpi.Id && e.EntryDate.Date == entryDate.Date);

                            if (existingEntry != null)
                            {
                                existingEntry.DataValue = dataValue;

                                var targetValueStr = GetCellValue(row, colTargetValue);
                                if (!string.IsNullOrWhiteSpace(targetValueStr) && decimal.TryParse(targetValueStr, out var targetValue))
                                {
                                    existingEntry.TargetValue = targetValue;
                                }

                                var frequency = GetCellValue(row, colFrequency);
                                if (!string.IsNullOrWhiteSpace(frequency))
                                {
                                    // FIXED: KPIEntry.Frequency is string, not int?, so keep the string value
                                    existingEntry.Frequency = frequency;
                                }

                                await _kpiEntryRepository.UpdateAsync(existingEntry);
                                result.UpdatedCount++;
                                result.Messages.Add($"Row {i + 1}: Entry for '{kpiName}' on {entryDate:yyyy-MM-dd} updated");
                            }
                            else
                            {
                                var newEntry = new KPIEntry
                                {
                                    KPIId = kpi.Id,
                                    EntryDate = entryDate,
                                    DataValue = dataValue,
                                    UserId = AbpSession.UserId
                                };

                                var targetValueStr = GetCellValue(row, colTargetValue);
                                if (!string.IsNullOrWhiteSpace(targetValueStr) && decimal.TryParse(targetValueStr, out var targetValue))
                                {
                                    newEntry.TargetValue = targetValue;
                                }
                                else
                                {
                                    newEntry.TargetValue = kpi.TargetValue;
                                }

                                var frequency = GetCellValue(row, colFrequency);
                                // FIXED: KPIEntry.Frequency is string, so we need to use MapFrequencyIntToString for KPI.Frequency
                                newEntry.Frequency = !string.IsNullOrWhiteSpace(frequency) ? frequency : MapFrequencyIntToString(kpi.Frequency);

                                await _kpiEntryRepository.InsertAsync(newEntry);
                                result.SuccessCount++;
                                result.Messages.Add($"Row {i + 1}: Entry for '{kpiName}' on {entryDate:yyyy-MM-dd} created");
                            }
                        }
                        catch (Exception ex)
                        {
                            result.Errors.Add(new ImportKPIEntryError { RowNumber = i + 1, ErrorMessage = ex.Message });
                            result.ErrorCount++;
                        }
                    }

                    await CurrentUnitOfWork.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                result.Errors.Add(new ImportKPIEntryError { ErrorMessage = "File processing error: " + ex.Message });
                result.ErrorCount++;
            }

            return result;
        }

        #region Helper Methods for Import

        private int FindColumnIndex(NPOI.SS.UserModel.IRow headerRow, string columnName)
        {
            for (int i = 0; i < headerRow.LastCellNum; i++)
            {
                var cell = headerRow.GetCell(i);
                if (cell != null && cell.ToString().Contains(columnName, StringComparison.OrdinalIgnoreCase))
                {
                    return i;
                }
            }
            return -1;
        }

        private string GetCellValue(NPOI.SS.UserModel.IRow row, int columnIndex)
        {
            if (columnIndex < 0) return null;

            var cell = row.GetCell(columnIndex);
            if (cell == null) return null;

            // FIXED: Changed from switch expression to switch statement for C# 8.0 compatibility
            switch (cell.CellType)
            {
                case NPOI.SS.UserModel.CellType.String:
                    return cell.StringCellValue;
                case NPOI.SS.UserModel.CellType.Numeric:
                    return cell.NumericCellValue.ToString();
                case NPOI.SS.UserModel.CellType.Boolean:
                    return cell.BooleanCellValue.ToString();
                case NPOI.SS.UserModel.CellType.Formula:
                    return cell.NumericCellValue.ToString();
                default:
                    return cell.ToString();
            }
        }

        // FIXED: Maps string frequency to int? for KPI.Frequency field
        // KPI.Frequency is int?: 1=Daily, 2=Weekly, 3=Monthly, 4=Quarterly, 5=Yearly
        private int? MapFrequencyToInt(string frequency)
        {
            if (string.IsNullOrWhiteSpace(frequency)) return null;

            var freq = frequency.ToLower();

            if (freq == "daily") return 1;
            if (freq == "weekly") return 2;
            if (freq == "monthly") return 3;
            if (freq == "quarterly") return 4;
            if (freq == "yearly") return 5;
            if (freq == "annual") return 5;
            if (freq == "annually") return 5;

            // Try to parse as int directly (in case user provides numeric value)
            if (int.TryParse(frequency, out var result))
            {
                return result;
            }

            return null;
        }

        // FIXED: Maps int? frequency to string for KPIEntry.Frequency field
        // KPIEntry.Frequency is string
        private string MapFrequencyIntToString(int? frequency)
        {
            if (!frequency.HasValue) return null;

            switch (frequency.Value)
            {
                case 1: return "Daily";
                case 2: return "Weekly";
                case 3: return "Monthly";
                case 4: return "Quarterly";
                case 5: return "Yearly";
                default: return null;
            }
        }

        // FIXED: Maps string aggregated method to int? for KPI.Aggregated field
        // KPI.Aggregated is int?: 1=Sum, 2=Average, 3=Last
        private int? MapAggregatedToInt(string aggregated)
        {
            if (string.IsNullOrWhiteSpace(aggregated)) return null;

            var agg = aggregated.ToLower();

            if (agg == "sum") return 1;
            if (agg == "average") return 2;
            if (agg == "avg") return 2;
            if (agg == "last") return 3;

            // Try to parse as int directly
            if (int.TryParse(aggregated, out var result))
            {
                return result;
            }

            return null;
        }

        // FIXED: Maps string boolean to int? for KPI.CalculatedBy field
        // KPI.CalculatedBy is int?: 0=No/Manual, 1=Yes/Auto
        private int? MapCalculatedByToInt(string calculated)
        {
            if (string.IsNullOrWhiteSpace(calculated)) return 0; // Default to manual

            var calc = calculated.ToLower();

            if (calc == "yes") return 1;
            if (calc == "true") return 1;
            if (calc == "1") return 1;
            if (calc == "auto") return 1;
            if (calc == "automatic") return 1;

            if (calc == "no") return 0;
            if (calc == "false") return 0;
            if (calc == "0") return 0;
            if (calc == "manual") return 0;

            // Try to parse as int directly
            if (int.TryParse(calculated, out var result))
            {
                return result;
            }

            return 0; // Default to manual if unclear
        }

        #endregion

        #endregion

// ============================================================================
// INTEGRATION INSTRUCTIONS:
// ============================================================================
//
// 1. BACKUP YOUR FILE FIRST!
//
// 2. Open: src/GRC.Application/KPIManagement/KPIsAppService.cs
//
// 3. FIND the existing buggy import code section (around line 2901-3400)
//    Look for: "#region KPI Import/Export Methods"
//
// 4. DELETE the entire buggy section from:
//    Line 2901: "#region KPI Import/Export Methods"
//    To the matching "#endregion" for that section
//
// 5. PASTE this entire code at line 2919 (before class closing brace)
//
// 6. SAVE the file
//
// 7. BUILD the solution - all errors should be fixed!
//
// ============================================================================
// WHAT WAS FIXED IN THIS VERSION:
// ============================================================================
//
// ERROR 1: "Cannot implicitly convert type 'string' to 'int?'" - Frequency
// - CAUSE: KPI.Frequency is int?, but code was assigning string values
// - FIX: Created MapFrequencyToInt() that returns int? instead of string
//
// ERROR 2: "Cannot implicitly convert type 'string' to 'int?'" - Aggregated
// - CAUSE: KPI.Aggregated is int? (1=Sum, 2=Avg, 3=Last), not string
// - FIX: Created MapAggregatedToInt() to map "Sum"→1, "Average"→2, "Last"→3
//
// ERROR 3: "Cannot implicitly convert type 'bool' to 'int?'" - CalculatedBy
// - CAUSE: KPI.CalculatedBy is int? (0=Manual, 1=Auto), not bool
// - FIX: Created MapCalculatedByToInt() to map "yes"→1, "no"→0
//
// ERROR 4: "Cannot implicitly convert type 'int?' to 'string'" - Entry Frequency
// - CAUSE: KPIEntry.Frequency is string, but KPI.Frequency is int?
// - FIX: Created MapFrequencyIntToString() to convert int? to string
//        Updated line 315 to use string frequency directly
//        Updated line 351 to convert KPI.Frequency (int?) to string
//
// ERROR 5: "Feature 'or pattern' is not available in C# 8.0"
// - CAUSE: Used "yearly" or "annual" pattern syntax from C# 9.0
// - FIX: Changed to separate if statements for C# 8.0 compatibility
//
// ERROR 6: "The name 'CreateExcelPackage' does not exist"
// - CAUSE: KPIsAppService doesn't inherit from NpoiExcelExporterBase
// - FIX: Use _kpIsExcelExporter.ExportToFile() instead
//
// ERROR 7: Switch expression syntax
// - CAUSE: Switch expressions are C# 8.0+ feature but project uses older syntax
// - FIX: Changed to traditional switch statement
//
// ============================================================================
// DATA TYPE REFERENCE:
// ============================================================================
//
// KPI Entity (src/GRC.Core/KPIManagement/KPI.cs):
// - Frequency: int? (1=Daily, 2=Weekly, 3=Monthly, 4=Quarterly, 5=Yearly)
// - Aggregated: int? (1=Sum, 2=Average, 3=Last)
// - CalculatedBy: int? (0=Manual, 1=Auto)
//
// KPIEntry Entity (src/GRC.Core/KPIManagement/KPIEntry.cs):
// - Frequency: string ("Daily", "Weekly", "Monthly", "Quarterly", "Yearly")
//
// ============================================================================
