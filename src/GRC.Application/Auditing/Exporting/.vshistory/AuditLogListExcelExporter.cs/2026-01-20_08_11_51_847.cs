using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Abp.Extensions;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.Auditing.Dto;
using GRC.DataExporting.Excel.NPOI;
using GRC.Dto;
using GRC.Storage;
using NPOI.SS.UserModel;
using NPOI.XSSF.Streaming;
using NPOI.XSSF.UserModel;

namespace GRC.Auditing.Exporting
{
    public class AuditLogListExcelExporter : NpoiExcelExporterBase, IAuditLogListExcelExporter
    {
        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;
        private readonly ITempFileCacheManager _tempFileCacheManager;

        public AuditLogListExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
            ITempFileCacheManager tempFileCacheManager)
            : base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
            _tempFileCacheManager = tempFileCacheManager;
        }

        public FileDto ExportToFile(List<AuditLogListDto> auditLogListDtos)
        {
            if (auditLogListDtos == null || auditLogListDtos.Count == 0)
            {
                return CreateEmptyExcelFile("AuditLogs.xlsx", L("AuditLogs"), L("NoDataAvailable"));
            }

            // For large datasets, use streaming approach
            if (auditLogListDtos.Count > 100000)
            {
                return ExportLargeAuditLogsToFile(auditLogListDtos);
            }

            return CreateExcelPackage(
                "AuditLogs.xlsx",
                excelPackage =>
                {
                    var sheet = excelPackage.CreateSheet(L("AuditLogs"));

                    AddHeader(
                        sheet,
                        L("Time"),
                        L("UserName"),
                        L("Service"),
                        L("Action"),
                        L("Parameters"),
                        L("Duration"),
                        L("IpAddress"),
                        L("Client"),
                        L("Browser"),
                        L("ErrorState")
                    );

                    // Process in batches to avoid memory issues
                    ProcessInBatches(auditLogListDtos, 50000, (batch, startIndex) =>
                    {
                        AddObjects(
                            sheet, startIndex + 2, batch,
                            _ => _timeZoneConverter.Convert(_.ExecutionTime, _abpSession.TenantId, _abpSession.GetUserId()),
                            _ => _.UserName,
                            _ => _.ServiceName,
                            _ => _.MethodName,
                            _ => _.Parameters,
                            _ => _.ExecutionDuration,
                            _ => _.ClientIpAddress,
                            _ => _.ClientName,
                            _ => _.BrowserInfo,
                            _ => _.Exception.IsNullOrEmpty() ? L("Success") : _.Exception
                        );
                    });

                    // Apply formatting and auto-sizing
                    FormatSheet(sheet, auditLogListDtos.Count, new[] { 0, 1, 2, 3, 5, 6, 7, 8 });
                });
        }

        public FileDto ExportToFile(List<EntityChangeListDto> entityChangeListDtos)
        {
            if (entityChangeListDtos == null || entityChangeListDtos.Count == 0)
            {
                return CreateEmptyExcelFile("DetailedLogs.xlsx", L("DetailedLogs"), L("NoDataAvailable"));
            }

            // For large datasets, use streaming approach
            if (entityChangeListDtos.Count > 100000)
            {
                return ExportLargeEntityChangesToFile(entityChangeListDtos);
            }

            return CreateExcelPackage(
                "DetailedLogs.xlsx",
                excelPackage =>
                {
                    var sheet = excelPackage.CreateSheet(L("DetailedLogs"));

                    AddHeader(
                        sheet,
                        L("Action"),
                        L("Object"),
                        L("UserName"),
                        L("Time")
                    );

                    // Process in batches
                    ProcessInBatches(entityChangeListDtos, 50000, (batch, startIndex) =>
                    {
                        AddObjects(
                            sheet, startIndex + 2, batch,
                            _ => _.ChangeType.ToString(),
                            _ => _.EntityTypeFullName,
                            _ => _.UserName,
                            _ => _timeZoneConverter.Convert(_.ChangeTime, _abpSession.TenantId, _abpSession.GetUserId())
                        );
                    });

                    // Apply formatting
                    for (var i = 1; i <= entityChangeListDtos.Count; i++)
                    {
                        if (sheet.GetRow(i)?.Cells.Count > 3)
                        {
                            SetCellDataFormat(sheet.GetRow(i).Cells[3], "yyyy-mm-dd hh:mm:ss");
                        }
                    }

                    for (var i = 0; i < 4; i++)
                    {
                        sheet.AutoSizeColumn(i);
                    }
                });
        }

        #region Large Dataset Handling Methods

        private FileDto ExportLargeAuditLogsToFile(List<AuditLogListDto> auditLogListDtos)
        {
            var fileName = $"AuditLogs_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
            var filePath = Path.Combine(Path.GetTempPath(), fileName);

            using (var fileStream = new FileStream(filePath, FileMode.Create, FileAccess.Write))
            {
                var workbook = new SXSSFWorkbook(1000);

                try
                {
                    var sheet = workbook.CreateSheet(L("AuditLogs"));

                    // Add headers
                    var headerRow = sheet.CreateRow(0);
                    var headers = new[]
                    {
                        L("Time"), L("UserName"), L("Service"), L("Action"), L("Parameters"),
                        L("Duration"), L("IpAddress"), L("Client"), L("Browser"), L("ErrorState")
                    };

                    for (int i = 0; i < headers.Length; i++)
                    {
                        var cell = headerRow.CreateCell(i);
                        cell.SetCellValue(headers[i]);
                        var style = workbook.CreateCellStyle();
                        var font = workbook.CreateFont();
                        font.IsBold = true;
                        style.SetFont(font);
                        cell.CellStyle = style;
                    }

                    // Write data in batches
                    int rowIndex = 1;
                    int batchSize = 10000;

                    for (int i = 0; i < auditLogListDtos.Count; i += batchSize)
                    {
                        var batch = auditLogListDtos.Skip(i).Take(batchSize).ToList();

                        foreach (var item in batch)
                        {
                            var row = sheet.CreateRow(rowIndex++);

                            var convertedTime = _timeZoneConverter.Convert(item.ExecutionTime, _abpSession.TenantId, _abpSession.GetUserId());
                            row.CreateCell(0).SetCellValue(convertedTime ?? DateTime.MinValue);
                            row.CreateCell(1).SetCellValue(item.UserName ?? "");
                            row.CreateCell(2).SetCellValue(item.ServiceName ?? "");
                            row.CreateCell(3).SetCellValue(item.MethodName ?? "");
                            row.CreateCell(4).SetCellValue(item.Parameters ?? "");
                            row.CreateCell(5).SetCellValue(item.ExecutionDuration);
                            row.CreateCell(6).SetCellValue(item.ClientIpAddress ?? "");
                            row.CreateCell(7).SetCellValue(item.ClientName ?? "");
                            row.CreateCell(8).SetCellValue(item.BrowserInfo ?? "");
                            row.CreateCell(9).SetCellValue(item.Exception.IsNullOrEmpty() ? L("Success") : item.Exception);
                        }

                        // Flush rows to disk periodically
                        if (rowIndex % 50000 == 0)
                        {
                            ((SXSSFSheet)sheet).FlushRows();
                        }
                    }

                    // Auto-size columns (excluding Parameters and Exception for performance)
                    for (int i = 0; i < 10; i++)
                    {
                        if (i != 4 && i != 9) // Skip Parameters and Exception columns
                        {
                            sheet.AutoSizeColumn(i);
                        }
                        else
                        {
                            sheet.SetColumnWidth(i, 10000); // Set fixed width for large text columns
                        }
                    }

                    workbook.Write(fileStream);
                }
                finally
                {
                    workbook?.Dispose();
                }
            }

            // Create FileDto from the temporary file
            var fileBytes = File.ReadAllBytes(filePath);
            var file = new FileDto(fileName, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");

            // Save to cache
            SaveToCache(file, fileBytes);

            // Clean up temporary file
            try { File.Delete(filePath); } catch { /* Ignore */ }

            return file;
        }

        private FileDto ExportLargeEntityChangesToFile(List<EntityChangeListDto> entityChangeListDtos)
        {
            var fileName = $"DetailedLogs_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
            var filePath = Path.Combine(Path.GetTempPath(), fileName);

            using (var fileStream = new FileStream(filePath, FileMode.Create, FileAccess.Write))
            {
                var workbook = new SXSSFWorkbook(1000);

                try
                {
                    var sheet = workbook.CreateSheet(L("DetailedLogs"));

                    // Add headers
                    var headerRow = sheet.CreateRow(0);
                    var headers = new[] { L("Action"), L("Object"), L("UserName"), L("Time") };

                    for (int i = 0; i < headers.Length; i++)
                    {
                        var cell = headerRow.CreateCell(i);
                        cell.SetCellValue(headers[i]);
                        var style = workbook.CreateCellStyle();
                        var font = workbook.CreateFont();
                        font.IsBold = true;
                        style.SetFont(font);
                        cell.CellStyle = style;
                    }

                    // Write data in batches
                    int rowIndex = 1;
                    int batchSize = 10000;

                    for (int i = 0; i < entityChangeListDtos.Count; i += batchSize)
                    {
                        var batch = entityChangeListDtos.Skip(i).Take(batchSize).ToList();

                        foreach (var item in batch)
                        {
                            var row = sheet.CreateRow(rowIndex++);

                            row.CreateCell(0).SetCellValue(item.ChangeType.ToString());
                            row.CreateCell(1).SetCellValue(item.EntityTypeFullName ?? "");
                            row.CreateCell(2).SetCellValue(item.UserName ?? "");

                            var convertedTime = _timeZoneConverter.Convert(item.ChangeTime, _abpSession.TenantId, _abpSession.GetUserId());
                            if (convertedTime.HasValue)
                            {
                                row.CreateCell(3).SetCellValue(convertedTime.Value);
                            }
                            else
                            {
                                row.CreateCell(3).SetCellValue(string.Empty);
                            }
                        }

                        // Flush rows to disk periodically
                        if (rowIndex % 50000 == 0)
                        {
                            ((SXSSFSheet)sheet).FlushRows();
                        }
                    }

                    // Auto-size columns
                    for (int i = 0; i < 4; i++)
                    {
                        sheet.AutoSizeColumn(i);
                    }

                    workbook.Write(fileStream);
                }
                finally
                {
                    workbook?.Dispose();
                }
            }

            // Create FileDto from the temporary file
            var fileBytes = File.ReadAllBytes(filePath);
            var file = new FileDto(fileName, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");

            // Save to cache
            SaveToCache(file, fileBytes);

            // Clean up temporary file
            try { File.Delete(filePath); } catch { /* Ignore */ }

            return file;
        }

        #endregion

        #region Helper Methods

        private void ProcessInBatches<T>(List<T> items, int batchSize, Action<List<T>, int> processBatch)
        {
            for (int i = 0; i < items.Count; i += batchSize)
            {
                var batch = items.Skip(i).Take(batchSize).ToList();
                processBatch(batch, i);
            }
        }

        private void FormatSheet(ISheet sheet, int totalRows, int[] columnsToAutoSize)
        {
            // Apply date formatting only to visible rows (performance optimization)
            int rowsToFormat = Math.Min(totalRows, 100000); // Limit formatting for very large sheets

            for (var i = 1; i <= rowsToFormat; i++)
            {
                var row = sheet.GetRow(i);
                if (row != null && row.Cells.Count > 0)
                {
                    SetCellDataFormat(row.Cells[0], "yyyy-mm-dd hh:mm:ss");
                }
            }

            // Auto-size only specified columns
            foreach (var colIndex in columnsToAutoSize)
            {
                try
                {
                    sheet.AutoSizeColumn(colIndex);
                    // Ensure minimum column width
                    if (sheet.GetColumnWidth(colIndex) < 3000)
                    {
                        sheet.SetColumnWidth(colIndex, 3000);
                    }
                }
                catch
                {
                    // Set default width if auto-size fails
                    sheet.SetColumnWidth(colIndex, 3000);
                }
            }

            // Set fixed width for large text columns (Parameters and Exception)
            sheet.SetColumnWidth(4, 10000); // Parameters
            sheet.SetColumnWidth(9, 10000); // Exception
        }

        private FileDto CreateEmptyExcelFile(string fileName, string sheetName, string message)
        {
            return CreateExcelPackage(
                fileName,
                excelPackage =>
                {
                    var sheet = excelPackage.CreateSheet(sheetName);
                    var headerRow = sheet.CreateRow(0);
                    headerRow.CreateCell(0).SetCellValue(message);
                    sheet.AutoSizeColumn(0);
                });
        }

        private void SaveToCache(FileDto file, byte[] fileBytes)
        {
            var fileToken = Guid.NewGuid().ToString("N");
            _tempFileCacheManager.SetFile(fileToken, fileBytes);
            file.FileToken = fileToken;
        }

        #endregion

        #region Async Export Methods (Optional - for better performance)

        public async Task<FileDto> ExportToFileAsync(List<AuditLogListDto> auditLogListDtos)
        {
            if (auditLogListDtos.Count > 50000)
            {
                // Use background job or separate process for very large exports
                return await Task.Run(() => ExportToFile(auditLogListDtos));
            }

            return ExportToFile(auditLogListDtos);
        }

        public async Task<FileDto> ExportToFileAsync(List<EntityChangeListDto> entityChangeListDtos)
        {
            if (entityChangeListDtos.Count > 50000)
            {
                return await Task.Run(() => ExportToFile(entityChangeListDtos));
            }

            return ExportToFile(entityChangeListDtos);
        }

        #endregion
    }
}