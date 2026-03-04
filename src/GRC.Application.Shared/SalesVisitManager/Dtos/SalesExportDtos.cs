using System;
using System.Collections.Generic;

namespace GRC.SalesVisitManager.Dtos
{
    public class SalesCompanyExportDto
    {
        public string Name { get; set; }
        public string Address { get; set; }
        public string ContactPerson { get; set; }
        public string Designation { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public int? InterestLevel { get; set; }
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        public string Notes { get; set; }
        public string WebAddress { get; set; }
        public bool IsActive { get; set; }
        public string AreaName { get; set; }
        public string TypeName { get; set; }
    }

    public class SalesAreaExportDto
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public bool IsActive { get; set; }
    }

    public class SalesTeamExportDto
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public bool IsActive { get; set; }
        public bool IsTeam { get; set; }
        public string AreaName { get; set; }
        public string ManagerName { get; set; }
    }

    public class SalesServiceExportDto
    {
        public string Name { get; set; }
        public string Category { get; set; }
        public string Description { get; set; }
        public bool IsActive { get; set; }
    }

    public class SalesCompanyTypeExportDto
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public bool IsActive { get; set; }
    }

    public class SalesVisitExportDto
    {
        public DateTime? VisitDate { get; set; }
        public string CompanyName { get; set; }
        public int? VisitType { get; set; }
        public int? Outcome { get; set; }
        public string Notes { get; set; }
        public string SalesPersonName { get; set; }
    }

    public class SalesExportDataDto
    {
        public List<SalesCompanyExportDto> Companies { get; set; }
        public List<SalesAreaExportDto> Areas { get; set; }
        public List<SalesTeamExportDto> Teams { get; set; }
        public List<SalesServiceExportDto> Services { get; set; }
        public List<SalesCompanyTypeExportDto> CompanyTypes { get; set; }
        public List<SalesVisitExportDto> Visits { get; set; }
    }

    public class ImportSalesCompanyDto
    {
        public string Name { get; set; }
        public string Address { get; set; }
        public string ContactPerson { get; set; }
        public string Designation { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public int? InterestLevel { get; set; }
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        public string Notes { get; set; }
        public string WebAddress { get; set; }
        public string AreaName { get; set; }
        public string TypeName { get; set; }
        public string Exception { get; set; }
    }

    public class ImportResultDto
    {
        public int SuccessCount { get; set; }
        public int ErrorCount { get; set; }
        public List<string> Errors { get; set; }

        public ImportResultDto()
        {
            Errors = new List<string>();
        }
    }

    public class ImportContactDto
    {
        public string Name { get; set; }
        public string Designation { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
    }

    public class ParsedCompanyRowDto
    {
        public int RowIndex { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public string ContactPerson { get; set; }
        public string Designation { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string WebAddress { get; set; }
        public string AreaName { get; set; }
        public string TypeName { get; set; }
        /// <summary>
        /// "new", "duplicate", "error"
        /// </summary>
        public string Status { get; set; }
        public string ErrorMessage { get; set; }
        public List<ImportContactDto> Contacts { get; set; }
        public string ContactsJson { get; set; }
    }

    public class ParseImportResultDto
    {
        public int NewCount { get; set; }
        public int DuplicateCount { get; set; }
        public int ErrorCount { get; set; }
        public List<ParsedCompanyRowDto> Rows { get; set; }

        public ParseImportResultDto()
        {
            Rows = new List<ParsedCompanyRowDto>();
        }
    }

    public class BulkImportCompaniesInput
    {
        public List<ParsedCompanyRowDto> Companies { get; set; }
    }
}
