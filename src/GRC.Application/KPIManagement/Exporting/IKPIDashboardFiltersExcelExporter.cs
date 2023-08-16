using System.Collections.Generic;
using GRC.KPIManagement.Dtos;
using GRC.Dto;

namespace GRC.KPIManagement.Exporting
{
    public interface IKPIDashboardFiltersExcelExporter
    {
        FileDto ExportToFile(List<GetKPIDashboardFilterForViewDto> kpiDashboardFilters);
    }
}