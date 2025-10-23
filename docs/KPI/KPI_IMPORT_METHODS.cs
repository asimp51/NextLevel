// ========================================
// ADD THESE METHODS TO KPIsAppService.cs
// INSERT BEFORE LINE 2919 (before the class closing brace })
// ========================================

#region KPI Import/Export Methods

        /// <summary>
        /// Get Excel template for importing KPI definitions
        /// </summary>
        public async Task<FileDto> GetKPIImportTemplate()
        {
            return await Task.FromResult(CreateExcelPackage(
                "KPI_Import_Template.xlsx",
                excelPackage =>
                {
                    var sheet = excelPackage.CreateSheet("KPIs");

                    // Add header row with formatting
                    AddHeader(
                        sheet,
                        "KPI Name (*)",
                        "Description",
                        "Frequency (*)",
                        "Metric",
                        "Metric Name",
                        "Start Value",
                        "Target Value (*)",
                        "Thresholds Start",
                        "Thresholds End",
                        "Organization Unit",
                        "Category",
                        "Aggregated Method",
                        "Calculated By System"
                    );

                    // Add instruction rows
                    sheet.CreateRow(1).CreateCell(0).SetCellValue("Example: Revenue");
                    sheet.CreateRow(1).CreateCell(1).SetCellValue("Monthly revenue tracking");
                    sheet.CreateRow(1).CreateCell(2).SetCellValue("Monthly");
                    sheet.CreateRow(1).CreateCell(3).SetCellValue("2");
                    sheet.CreateRow(1).CreateCell(4).SetCellValue("");
                    sheet.CreateRow(1).CreateCell(5).SetCellValue("0");
                    sheet.CreateRow(1).CreateCell(6).SetCellValue("100000");
                    sheet.CreateRow(1).CreateCell(7).SetCellValue("80000");
                    sheet.CreateRow(1).CreateCell(8).SetCellValue("120000");
                    sheet.CreateRow(1).CreateCell(9).SetCellValue("Sales");
                    sheet.CreateRow(1).CreateCell(10).SetCellValue("Financial");
                    sheet.CreateRow(1).CreateCell(11).SetCellValue("Sum");
                    sheet.CreateRow(1).CreateCell(12).SetCellValue("No");

                    // Add notes sheet
                    var notesSheet = excelPackage.CreateSheet("Instructions");
                    var row = 0;
                    notesSheet.CreateRow(row++).CreateCell(0).SetCellValue("KPI IMPORT TEMPLATE INSTRUCTIONS");
                    notesSheet.CreateRow(row++).CreateCell(0).SetCellValue("");
                    notesSheet.CreateRow(row++).CreateCell(0).SetCellValue("REQUIRED FIELDS (marked with *):");
                    notesSheet.CreateRow(row++).CreateCell(0).SetCellValue("- KPI Name: Unique name for the KPI");
                    notesSheet.CreateRow(row++).CreateCell(0).SetCellValue("- Frequency: Daily, Weekly, Monthly, Quarterly, or Yearly");
                    notesSheet.CreateRow(row++).CreateCell(0).SetCellValue("- Target Value: Numeric target value");
                    notesSheet.CreateRow++).CreateCell(0).SetCellValue("");
                    notesSheet.CreateRow(row++).CreateCell(0).SetCellValue("FREQUENCY VALUES:");
                    notesSheet.CreateRow(row++).CreateCell(0).SetCellValue("- Daily, Weekly, Monthly, Quarterly, Yearly");
                    notesSheet.CreateRow(row++).CreateCell(0).SetCellValue("");
                    notesSheet.CreateRow(row++).CreateCell(0).SetCellValue("METRIC VALUES (Optional):");
                    notesSheet.CreateRow(row++).CreateCell(0).SetCellValue("- 1 = %, 2 = $, 3 = €, 4 = £, 5 = ¥");
                    notesSheet.CreateRow(row++).CreateCell(0).SetCellValue("- 6 = USD, 7 = EUR, 8 = GBP");
                    notesSheet.CreateRow(row++).CreateCell(0).SetCellValue("- 9 = dollars, 10 = euros, 11 = pounds");
                    notesSheet.CreateRow(row++).CreateCell(0).SetCellValue("- 12-24 = Various units (answers, articles, clients, etc.)");
                    notesSheet.CreateRow(row++).CreateCell(0).SetCellValue("- 25 = Custom (use Metric Name column)");
                    notesSheet.CreateRow(row++).CreateCell(0).SetCellValue("");
                    notesSheet.CreateRow(row++).CreateCell(0).SetCellValue("AGGREGATED METHOD VALUES (Optional):");
                    notesSheet.CreateRow(row++).CreateCell(0).SetCellValue("- Sum, Average, Last");
                    notesSheet.CreateRow(row++).CreateCell(0).SetCellValue("");
                    notesSheet.CreateRow(row++).CreateCell(0).SetCellValue("CALCULATED BY SYSTEM (Optional):");
                    notesSheet.CreateRow(row++).CreateCell(0).SetCellValue("- Yes or No (default: No)");
                }
            ));
        }

        /// <summary>
        /// Get Excel template for importing KPI entries/data
        /// </summary>
        public async Task<FileDto> GetKPIEntriesImportTemplate()
        {
            return await Task.FromResult(CreateExcelPackage(
                "KPI_Entries_Import_Template.xlsx",
                excelPackage =>
                {
                    var sheet = excelPackage.CreateSheet("KPI Entries");

                    // Add header row
                    AddHeader(
                        sheet,
                        "KPI Name (*)",
                        "Entry Date (*)",
                        "Data Value (*)",
                        "Target Value",
                        "Frequency",
                        "Comments"
                    );

                    // Add example rows
                    sheet.CreateRow(1).CreateCell(0).SetCellValue("Revenue");
                    sheet.CreateRow(1).CreateCell(1).SetCellValue("2025-01-01");
                    sheet.CreateRow(1).CreateCell(2).SetCellValue("95000");
                    sheet.CreateRow(1).CreateCell(3).SetCellValue("100000");
                    sheet.CreateRow(1).CreateCell(4).SetCellValue("Monthly");
                    sheet.CreateRow(1).CreateCell(5).SetCellValue("January revenue");

                    sheet.CreateRow(2).CreateCell(0).SetCellValue("Revenue");
                    sheet.CreateRow(2).CreateCell(1).SetCellValue("2025-02-01");
                    sheet.CreateRow(2).CreateCell(2).SetCellValue("105000");
                    sheet.CreateRow(2).CreateCell(3).SetCellValue("100000");
                    sheet.CreateRow(2).CreateCell(4).SetCellValue("Monthly");
                    sheet.CreateRow(2).CreateCell(5).SetCellValue("February revenue");

                    // Add notes sheet
                    var notesSheet = excelPackage.CreateSheet("Instructions");
                    var row = 0;
                    notesSheet.CreateRow(row++).CreateCell(0).SetCellValue("KPI ENTRIES IMPORT TEMPLATE INSTRUCTIONS");
                    notesSheet.CreateRow(row++).CreateCell(0).SetCellValue("");
                    notesSheet.CreateRow(row++).CreateCell(0).SetCellValue("REQUIRED FIELDS (marked with *):");
                    notesSheet.CreateRow(row++).CreateCell(0).SetCellValue("- KPI Name: Must match existing KPI name exactly");
                    notesSheet.CreateRow(row++).CreateCell(0).SetCellValue("- Entry Date: Format: YYYY-MM-DD (e.g., 2025-01-15)");
                    notesSheet.CreateRow(row++).CreateCell(0).SetCellValue("- Data Value: Numeric actual value");
                    notesSheet.CreateRow(row++).CreateCell(0).SetCellValue("");
                    notesSheet.CreateRow(row++).CreateCell(0).SetCellValue("OPTIONAL FIELDS:");
                    notesSheet.CreateRow(row++).CreateCell(0).SetCellValue("- Target Value: Override KPI default target");
                    notesSheet.CreateRow(row++).CreateCell(0).SetCellValue("- Frequency: Daily, Weekly, Monthly, Quarterly, Yearly");
                    notesSheet.CreateRow(row++).CreateCell(0).SetCellValue("- Comments: Additional notes for this entry");
                    notesSheet.CreateRow(row++).CreateCell(0).SetCellValue("");
                    notesSheet.CreateRow(row++).CreateCell(0).SetCellValue("NOTES:");
                    notesSheet.CreateRow(row++).CreateCell(0).SetCellValue("- If entry exists for same KPI and date, it will be UPDATED");
                    notesSheet.CreateRow(row++).CreateCell(0).SetCellValue("- Ensure KPI Name matches exactly (case-sensitive)");
                    notesSheet.CreateRow(row++).CreateCell(0).SetCellValue("- Date format must be YYYY-MM-DD");
                }
            ));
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
                // Read Excel file
                using (var stream = input.File.OpenReadStream())
                {
                    var workbook = new NPOI.XSSF.UserModel.XSSFWorkbook(stream);
                    var sheet = workbook.GetSheetAt(0);

                    // Get header row
                    var headerRow = sheet.GetRow(0);
                    if (headerRow == null)
                    {
                        result.Errors.Add(new ImportKPIError
                        {
                            RowNumber = 0,
                            ErrorMessage = "Header row not found"
                        });
                        return result;
                    }

                    // Map column indices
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

                    // Process data rows
                    for (int i = 1; i <= sheet.LastRowNum; i++)
                    {
                        var row = sheet.GetRow(i);
                        if (row == null) continue;

                        result.TotalRows++;

                        try
                        {
                            // Read values
                            var kpiName = GetCellValue(row, colKPIName);
                            var description = GetCellValue(row, colDescription);
                            var frequency = GetCellValue(row, colFrequency);
                            var targetValueStr = GetCellValue(row, colTargetValue);

                            // Validate required fields
                            if (string.IsNullOrWhiteSpace(kpiName))
                            {
                                result.Errors.Add(new ImportKPIError
                                {
                                    RowNumber = i + 1,
                                    ErrorMessage = "KPI Name is required",
                                    ColumnName = "KPI Name"
                                });
                                result.ErrorCount++;
                                continue;
                            }

                            if (string.IsNullOrWhiteSpace(frequency))
                            {
                                result.Errors.Add(new ImportKPIError
                                {
                                    RowNumber = i + 1,
                                    KPIName = kpiName,
                                    ErrorMessage = "Frequency is required",
                                    ColumnName = "Frequency"
                                });
                                result.ErrorCount++;
                                continue;
                            }

                            // Check if KPI already exists
                            var existingKPI = await _kpiRepository.FirstOrDefaultAsync(k => k.Name == kpiName);
                            if (existingKPI != null)
                            {
                                result.Messages.Add($"Row {i + 1}: KPI '{kpiName}' already exists - skipped");
                                result.SkippedCount++;
                                continue;
                            }

                            // Create KPI DTO
                            var kpiDto = new CreateOrEditKPIDto
                            {
                                KPIName = kpiName,
                                Description = description,
                                Frequency = MapFrequencyToEnum(frequency)
                            };

                            // Parse optional numeric fields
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

                            // Find organization unit
                            var orgUnitName = GetCellValue(row, colOrgUnit);
                            if (!string.IsNullOrWhiteSpace(orgUnitName))
                            {
                                var orgUnit = await _lookup_organizationUnitRepository
                                    .FirstOrDefaultAsync(ou => ou.DisplayName == orgUnitName);
                                if (orgUnit != null)
                                {
                                    kpiDto.OrganizationUnitId = orgUnit.Id;
                                }
                            }

                            // Find category
                            var categoryName = GetCellValue(row, colCategory);
                            if (!string.IsNullOrWhiteSpace(categoryName))
                            {
                                var category = await _kpiCategoryRepository
                                    .FirstOrDefaultAsync(c => c.Name == categoryName);
                                if (category != null)
                                {
                                    kpiDto.KPICategoryId = category.Id;
                                }
                            }

                            // Parse aggregated method
                            var aggregatedStr = GetCellValue(row, colAggregated);
                            if (!string.IsNullOrWhiteSpace(aggregatedStr))
                            {
                                kpiDto.Aggregated = aggregatedStr;
                            }

                            // Parse calculated by system
                            var calculatedStr = GetCellValue(row, colCalculated);
                            kpiDto.CalculatedBy = calculatedStr?.ToLower() == "yes" || calculatedStr?.ToLower() == "true";

                            // Create KPI
                            await CreateOrEdit(kpiDto);

                            result.SuccessCount++;
                            result.Messages.Add($"Row {i + 1}: KPI '{kpiName}' imported successfully");
                        }
                        catch (Exception ex)
                        {
                            result.Errors.Add(new ImportKPIError
                            {
                                RowNumber = i + 1,
                                ErrorMessage = ex.Message
                            });
                            result.ErrorCount++;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                result.Errors.Add(new ImportKPIError
                {
                    ErrorMessage = "File processing error: " + ex.Message
                });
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
                // Read Excel file
                using (var stream = input.File.OpenReadStream())
                {
                    var workbook = new NPOI.XSSF.UserModel.XSSFWorkbook(stream);
                    var sheet = workbook.GetSheetAt(0);

                    // Get header row
                    var headerRow = sheet.GetRow(0);
                    if (headerRow == null)
                    {
                        result.Errors.Add(new ImportKPIEntryError
                        {
                            RowNumber = 0,
                            ErrorMessage = "Header row not found"
                        });
                        return result;
                    }

                    // Map column indices
                    var colKPIName = FindColumnIndex(headerRow, "KPI Name");
                    var colEntryDate = FindColumnIndex(headerRow, "Entry Date");
                    var colDataValue = FindColumnIndex(headerRow, "Data Value");
                    var colTargetValue = FindColumnIndex(headerRow, "Target Value");
                    var colFrequency = FindColumnIndex(headerRow, "Frequency");
                    var colComments = FindColumnIndex(headerRow, "Comments");

                    // Process data rows
                    for (int i = 1; i <= sheet.LastRowNum; i++)
                    {
                        var row = sheet.GetRow(i);
                        if (row == null) continue;

                        result.TotalRows++;

                        try
                        {
                            // Read values
                            var kpiName = GetCellValue(row, colKPIName);
                            var entryDateStr = GetCellValue(row, colEntryDate);
                            var dataValueStr = GetCellValue(row, colDataValue);

                            // Validate required fields
                            if (string.IsNullOrWhiteSpace(kpiName))
                            {
                                result.Errors.Add(new ImportKPIEntryError
                                {
                                    RowNumber = i + 1,
                                    ErrorMessage = "KPI Name is required",
                                    ColumnName = "KPI Name"
                                });
                                result.ErrorCount++;
                                continue;
                            }

                            if (string.IsNullOrWhiteSpace(entryDateStr))
                            {
                                result.Errors.Add(new ImportKPIEntryError
                                {
                                    RowNumber = i + 1,
                                    KPIName = kpiName,
                                    ErrorMessage = "Entry Date is required",
                                    ColumnName = "Entry Date"
                                });
                                result.ErrorCount++;
                                continue;
                            }

                            if (string.IsNullOrWhiteSpace(dataValueStr))
                            {
                                result.Errors.Add(new ImportKPIEntryError
                                {
                                    RowNumber = i + 1,
                                    KPIName = kpiName,
                                    ErrorMessage = "Data Value is required",
                                    ColumnName = "Data Value"
                                });
                                result.ErrorCount++;
                                continue;
                            }

                            // Find KPI
                            var kpi = await _kpiRepository.FirstOrDefaultAsync(k => k.Name == kpiName);
                            if (kpi == null)
                            {
                                result.Errors.Add(new ImportKPIEntryError
                                {
                                    RowNumber = i + 1,
                                    KPIName = kpiName,
                                    ErrorMessage = $"KPI '{kpiName}' not found"
                                });
                                result.ErrorCount++;
                                continue;
                            }

                            // Parse entry date
                            if (!DateTime.TryParse(entryDateStr, out var entryDate))
                            {
                                result.Errors.Add(new ImportKPIEntryError
                                {
                                    RowNumber = i + 1,
                                    KPIName = kpiName,
                                    EntryDate = entryDateStr,
                                    ErrorMessage = "Invalid date format. Use YYYY-MM-DD",
                                    ColumnName = "Entry Date"
                                });
                                result.ErrorCount++;
                                continue;
                            }

                            // Parse data value
                            if (!decimal.TryParse(dataValueStr, out var dataValue))
                            {
                                result.Errors.Add(new ImportKPIEntryError
                                {
                                    RowNumber = i + 1,
                                    KPIName = kpiName,
                                    EntryDate = entryDateStr,
                                    ErrorMessage = "Invalid data value. Must be numeric",
                                    ColumnName = "Data Value"
                                });
                                result.ErrorCount++;
                                continue;
                            }

                            // Check if entry already exists
                            var existingEntry = await _kpiEntryRepository
                                .FirstOrDefaultAsync(e => e.KPIId == kpi.Id && e.EntryDate.Date == entryDate.Date);

                            if (existingEntry != null)
                            {
                                // Update existing entry
                                existingEntry.DataValue = dataValue;

                                var targetValueStr = GetCellValue(row, colTargetValue);
                                if (!string.IsNullOrWhiteSpace(targetValueStr) && decimal.TryParse(targetValueStr, out var targetValue))
                                {
                                    existingEntry.TargetValue = targetValue;
                                }

                                var frequency = GetCellValue(row, colFrequency);
                                if (!string.IsNullOrWhiteSpace(frequency))
                                {
                                    existingEntry.Frequency = frequency;
                                }

                                await _kpiEntryRepository.UpdateAsync(existingEntry);
                                result.UpdatedCount++;
                                result.Messages.Add($"Row {i + 1}: Entry for '{kpiName}' on {entryDate:yyyy-MM-dd} updated");
                            }
                            else
                            {
                                // Create new entry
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
                                newEntry.Frequency = !string.IsNullOrWhiteSpace(frequency) ? frequency : kpi.Frequency;

                                await _kpiEntryRepository.InsertAsync(newEntry);
                                result.SuccessCount++;
                                result.Messages.Add($"Row {i + 1}: Entry for '{kpiName}' on {entryDate:yyyy-MM-dd} created");
                            }
                        }
                        catch (Exception ex)
                        {
                            result.Errors.Add(new ImportKPIEntryError
                            {
                                RowNumber = i + 1,
                                ErrorMessage = ex.Message
                            });
                            result.ErrorCount++;
                        }
                    }

                    // Save all changes
                    await CurrentUnitOfWork.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                result.Errors.Add(new ImportKPIEntryError
                {
                    ErrorMessage = "File processing error: " + ex.Message
                });
                result.ErrorCount++;
            }

            return result;
        }

        #region Helper Methods for Import

        /// <summary>
        /// Find column index by header name
        /// </summary>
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

        /// <summary>
        /// Get cell value as string
        /// </summary>
        private string GetCellValue(NPOI.SS.UserModel.IRow row, int columnIndex)
        {
            if (columnIndex < 0) return null;

            var cell = row.GetCell(columnIndex);
            if (cell == null) return null;

            return cell.CellType switch
            {
                NPOI.SS.UserModel.CellType.String => cell.StringCellValue,
                NPOI.SS.UserModel.CellType.Numeric => cell.NumericCellValue.ToString(),
                NPOI.SS.UserModel.CellType.Boolean => cell.BooleanCellValue.ToString(),
                NPOI.SS.UserModel.CellType.Formula => cell.NumericCellValue.ToString(),
                _ => cell.ToString()
            };
        }

        /// <summary>
        /// Map frequency string to enum
        /// </summary>
        private string MapFrequencyToEnum(string frequency)
        {
            return frequency?.ToLower() switch
            {
                "daily" => "Daily",
                "weekly" => "Weekly",
                "monthly" => "Monthly",
                "quarterly" => "Quarterly",
                "yearly" or "annual" or "annually" => "Yearly",
                _ => frequency
            };
        }

        #endregion

#endregion
