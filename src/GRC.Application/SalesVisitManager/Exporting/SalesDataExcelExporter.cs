using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.SalesVisitManager.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.SalesVisitManager.Exporting
{
    public class SalesDataExcelExporter : NpoiExcelExporterBase, ISalesDataExcelExporter
    {
        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public SalesDataExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
            ITempFileCacheManager tempFileCacheManager)
            : base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportCompanies(List<SalesCompanyExportDto> companies)
        {
            return CreateExcelPackage(
                "SalesCompanies.xlsx",
                excelPackage =>
                {
                    var sheet = excelPackage.CreateSheet(L("SalesCompanies"));
                    AddCompaniesSheet(sheet, companies);
                });
        }

        public FileDto ExportAll(SalesExportDataDto data)
        {
            return CreateExcelPackage(
                "SalesData.xlsx",
                excelPackage =>
                {
                    // Companies sheet
                    var companiesSheet = excelPackage.CreateSheet(L("SalesCompanies"));
                    AddCompaniesSheet(companiesSheet, data.Companies ?? new List<SalesCompanyExportDto>());

                    // Areas sheet
                    var areasSheet = excelPackage.CreateSheet(L("SalesAreas"));
                    AddAreasSheet(areasSheet, data.Areas ?? new List<SalesAreaExportDto>());

                    // Teams sheet
                    var teamsSheet = excelPackage.CreateSheet(L("SalesTeams"));
                    AddTeamsSheet(teamsSheet, data.Teams ?? new List<SalesTeamExportDto>());

                    // Services sheet
                    var servicesSheet = excelPackage.CreateSheet(L("SalesServices"));
                    AddServicesSheet(servicesSheet, data.Services ?? new List<SalesServiceExportDto>());

                    // Company Types sheet
                    var typesSheet = excelPackage.CreateSheet(L("SalesCompanyTypes"));
                    AddCompanyTypesSheet(typesSheet, data.CompanyTypes ?? new List<SalesCompanyTypeExportDto>());

                    // Visits sheet
                    var visitsSheet = excelPackage.CreateSheet(L("SalesVisits"));
                    AddVisitsSheet(visitsSheet, data.Visits ?? new List<SalesVisitExportDto>());
                });
        }

        public FileDto GetImportTemplate(string entityType)
        {
            return CreateExcelPackage(
                entityType + "_Template.xlsx",
                excelPackage =>
                {
                    switch (entityType?.ToLower())
                    {
                        case "companies":
                            var cs = excelPackage.CreateSheet(L("SalesCompanies"));
                            AddSimplifiedCompaniesTemplate(cs);
                            break;
                        case "areas":
                            var ar = excelPackage.CreateSheet(L("SalesAreas"));
                            AddAreasSheet(ar, new List<SalesAreaExportDto>());
                            break;
                        case "teams":
                            var ts = excelPackage.CreateSheet(L("SalesTeams"));
                            AddTeamsSheet(ts, new List<SalesTeamExportDto>());
                            break;
                        case "services":
                            var ss = excelPackage.CreateSheet(L("SalesServices"));
                            AddServicesSheet(ss, new List<SalesServiceExportDto>());
                            break;
                        case "companytypes":
                            var ct = excelPackage.CreateSheet(L("SalesCompanyTypes"));
                            AddCompanyTypesSheet(ct, new List<SalesCompanyTypeExportDto>());
                            break;
                        default:
                            // All sheets template
                            var c = excelPackage.CreateSheet(L("SalesCompanies"));
                            AddCompaniesSheet(c, new List<SalesCompanyExportDto>());
                            var a = excelPackage.CreateSheet(L("SalesAreas"));
                            AddAreasSheet(a, new List<SalesAreaExportDto>());
                            var t = excelPackage.CreateSheet(L("SalesTeams"));
                            AddTeamsSheet(t, new List<SalesTeamExportDto>());
                            var s = excelPackage.CreateSheet(L("SalesServices"));
                            AddServicesSheet(s, new List<SalesServiceExportDto>());
                            var typ = excelPackage.CreateSheet(L("SalesCompanyTypes"));
                            AddCompanyTypesSheet(typ, new List<SalesCompanyTypeExportDto>());
                            break;
                    }
                });
        }

        private void AddCompaniesSheet(NPOI.SS.UserModel.ISheet sheet, List<SalesCompanyExportDto> companies)
        {
            AddHeader(sheet,
                L("Name"),
                L("Address"),
                L("ContactPerson"),
                L("Designation"),
                L("Phone"),
                L("Email"),
                L("InterestLevel"),
                L("Latitude"),
                L("Longitude"),
                L("Notes"),
                L("WebAddress"),
                L("IsActive"),
                L("SalesArea"),
                L("SalesCompanyType")
            );

            AddObjects(sheet, 2, companies,
                _ => _.Name,
                _ => _.Address,
                _ => _.ContactPerson,
                _ => _.Designation,
                _ => _.Phone,
                _ => _.Email,
                _ => _.InterestLevel,
                _ => _.Latitude,
                _ => _.Longitude,
                _ => _.Notes,
                _ => _.WebAddress,
                _ => _.IsActive ? L("Yes") : L("No"),
                _ => _.AreaName,
                _ => _.TypeName
            );
        }

        private void AddSimplifiedCompaniesTemplate(NPOI.SS.UserModel.ISheet sheet)
        {
            AddHeader(sheet,
                L("Name"),
                L("Address"),
                L("ContactPerson"),
                L("Designation"),
                L("Phone"),
                L("Email"),
                L("WebAddress"),
                L("SalesArea"),
                L("SalesCompanyType")
            );
        }

        private void AddAreasSheet(NPOI.SS.UserModel.ISheet sheet, List<SalesAreaExportDto> areas)
        {
            AddHeader(sheet,
                L("Name"),
                L("Description"),
                L("IsActive")
            );

            AddObjects(sheet, 2, areas,
                _ => _.Name,
                _ => _.Description,
                _ => _.IsActive ? L("Yes") : L("No")
            );
        }

        private void AddTeamsSheet(NPOI.SS.UserModel.ISheet sheet, List<SalesTeamExportDto> teams)
        {
            AddHeader(sheet,
                L("Name"),
                L("Description"),
                L("IsActive"),
                L("IsTeam"),
                L("SalesArea"),
                L("Manager")
            );

            AddObjects(sheet, 2, teams,
                _ => _.Name,
                _ => _.Description,
                _ => _.IsActive ? L("Yes") : L("No"),
                _ => _.IsTeam ? L("Yes") : L("No"),
                _ => _.AreaName,
                _ => _.ManagerName
            );
        }

        private void AddServicesSheet(NPOI.SS.UserModel.ISheet sheet, List<SalesServiceExportDto> services)
        {
            AddHeader(sheet,
                L("Name"),
                L("Category"),
                L("Description"),
                L("IsActive")
            );

            AddObjects(sheet, 2, services,
                _ => _.Name,
                _ => _.Category,
                _ => _.Description,
                _ => _.IsActive ? L("Yes") : L("No")
            );
        }

        private void AddCompanyTypesSheet(NPOI.SS.UserModel.ISheet sheet, List<SalesCompanyTypeExportDto> types)
        {
            AddHeader(sheet,
                L("Name"),
                L("Description"),
                L("IsActive")
            );

            AddObjects(sheet, 2, types,
                _ => _.Name,
                _ => _.Description,
                _ => _.IsActive ? L("Yes") : L("No")
            );
        }

        private void AddVisitsSheet(NPOI.SS.UserModel.ISheet sheet, List<SalesVisitExportDto> visits)
        {
            AddHeader(sheet,
                L("VisitDate"),
                L("Company"),
                L("VisitType"),
                L("Outcome"),
                L("Notes"),
                L("SalesPerson")
            );

            AddObjects(sheet, 2, visits,
                _ => _.VisitDate?.ToString("yyyy-MM-dd"),
                _ => _.CompanyName,
                _ => _.VisitType,
                _ => _.Outcome,
                _ => _.Notes,
                _ => _.SalesPersonName
            );
        }
    }
}
