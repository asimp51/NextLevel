using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using GRC.DataExporting.Excel.NPOI;
using GRC.SalesVisitManager.Dtos;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;

namespace GRC.SalesVisitManager.Importing
{
    public class SalesDataExcelImporter : NpoiExcelImporterBase<ImportSalesCompanyDto>, ISalesDataExcelImporter
    {
        public List<ImportSalesCompanyDto> GetCompaniesFromExcel(byte[] fileBytes)
        {
            return ProcessExcelFile(fileBytes, ProcessCompanyRow);
        }

        private ImportSalesCompanyDto ProcessCompanyRow(ISheet worksheet, int row)
        {
            if (IsRowEmpty(worksheet, row))
            {
                return null;
            }

            var dto = new ImportSalesCompanyDto();

            try
            {
                dto.Name = GetCellStringValue(worksheet, row, 0);
                dto.Address = GetCellStringValue(worksheet, row, 1);
                dto.ContactPerson = GetCellStringValue(worksheet, row, 2);
                dto.Designation = GetCellStringValue(worksheet, row, 3);
                dto.Phone = GetCellStringValue(worksheet, row, 4);
                dto.Email = GetCellStringValue(worksheet, row, 5);
                dto.InterestLevel = GetCellIntValue(worksheet, row, 6);
                dto.Latitude = GetCellDoubleValue(worksheet, row, 7);
                dto.Longitude = GetCellDoubleValue(worksheet, row, 8);
                dto.Notes = GetCellStringValue(worksheet, row, 9);
                dto.WebAddress = GetCellStringValue(worksheet, row, 10);
                // Column 11 = IsActive (skip on import, default true)
                dto.AreaName = GetCellStringValue(worksheet, row, 12);
                dto.TypeName = GetCellStringValue(worksheet, row, 13);

                if (string.IsNullOrWhiteSpace(dto.Name))
                {
                    dto.Exception = "Row " + row + ": Name is required";
                }
            }
            catch (Exception ex)
            {
                dto.Exception = "Row " + row + ": " + ex.Message;
            }

            return dto;
        }

        private string GetCellStringValue(ISheet worksheet, int row, int column)
        {
            var cellRow = worksheet.GetRow(row);
            if (cellRow == null) return null;

            var cell = cellRow.GetCell(column);
            if (cell == null) return null;

            cell.SetCellType(CellType.String);
            return cell.StringCellValue?.Trim();
        }

        private int? GetCellIntValue(ISheet worksheet, int row, int column)
        {
            var str = GetCellStringValue(worksheet, row, column);
            if (string.IsNullOrWhiteSpace(str)) return null;
            if (int.TryParse(str, out var val)) return val;
            return null;
        }

        private double? GetCellDoubleValue(ISheet worksheet, int row, int column)
        {
            var cellRow = worksheet.GetRow(row);
            if (cellRow == null) return null;

            var cell = cellRow.GetCell(column);
            if (cell == null) return null;

            if (cell.CellType == CellType.Numeric)
            {
                return cell.NumericCellValue;
            }

            cell.SetCellType(CellType.String);
            var str = cell.StringCellValue?.Trim();
            if (string.IsNullOrWhiteSpace(str)) return null;
            if (double.TryParse(str, out var val)) return val;
            return null;
        }

        private bool IsRowEmpty(ISheet worksheet, int row)
        {
            var cellRow = worksheet.GetRow(row);
            if (cellRow == null) return true;
            var cell = cellRow.GetCell(0);
            if (cell == null) return true;
            cell.SetCellType(CellType.String);
            return string.IsNullOrWhiteSpace(cell.StringCellValue);
        }
    }
}
