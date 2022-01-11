using System.Collections.Generic;
using GRC.LookUps.Dtos;
using GRC.Dto;

namespace GRC.LookUps.Exporting
{
    public interface IOrganizationalChartsExcelExporter
    {
        FileDto ExportToFile(List<GetOrganizationalChartForViewDto> organizationalCharts);
    }
}