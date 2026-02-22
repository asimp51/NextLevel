using System.Collections.Generic;
using GRC.Dto;
using GRC.SalesVisitManager.Dtos;

namespace GRC.SalesVisitManager.Exporting
{
    public interface ISalesDataExcelExporter
    {
        FileDto ExportCompanies(List<SalesCompanyExportDto> companies);

        FileDto ExportAll(SalesExportDataDto data);

        FileDto GetImportTemplate(string entityType);
    }
}
