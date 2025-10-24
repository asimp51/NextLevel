using Abp.Application.Services.Dto;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;

namespace GRC.KPIManagement.Dtos
{
    /// <summary>
    /// Input DTO for importing KPI definitions from Excel
    /// </summary>
    public class ImportKPIsFromExcelInput
    {
        public IFormFile File { get; set; }
    }

    /// <summary>
    /// Result of KPI import operation
    /// </summary>
    public class ImportKPIsFromExcelOutput
    {
        public int TotalRows { get; set; }
        public int SuccessCount { get; set; }
        public int ErrorCount { get; set; }
        public int SkippedCount { get; set; }
        public List<ImportKPIError> Errors { get; set; }
        public List<string> Messages { get; set; }

        public ImportKPIsFromExcelOutput()
        {
            Errors = new List<ImportKPIError>();
            Messages = new List<string>();
        }
    }

    /// <summary>
    /// Import error details
    /// </summary>
    public class ImportKPIError
    {
        public int RowNumber { get; set; }
        public string KPIName { get; set; }
        public string ErrorMessage { get; set; }
        public string ColumnName { get; set; }
    }

    /// <summary>
    /// Input DTO for importing KPI entries/data from Excel
    /// </summary>
    public class ImportKPIEntriesFromExcelInput
    {
        public IFormFile File { get; set; }
    }

    /// <summary>
    /// Result of KPI entries import operation
    /// </summary>
    public class ImportKPIEntriesFromExcelOutput
    {
        public int TotalRows { get; set; }
        public int SuccessCount { get; set; }
        public int ErrorCount { get; set; }
        public int SkippedCount { get; set; }
        public int UpdatedCount { get; set; }
        public List<ImportKPIEntryError> Errors { get; set; }
        public List<string> Messages { get; set; }

        public ImportKPIEntriesFromExcelOutput()
        {
            Errors = new List<ImportKPIEntryError>();
            Messages = new List<string>();
        }
    }

    /// <summary>
    /// Import entry error details
    /// </summary>
    public class ImportKPIEntryError
    {
        public int RowNumber { get; set; }
        public string KPIName { get; set; }
        public string EntryDate { get; set; }
        public string ErrorMessage { get; set; }
        public string ColumnName { get; set; }
    }
}
