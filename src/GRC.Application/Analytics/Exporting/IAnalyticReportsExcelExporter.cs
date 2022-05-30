using System.Collections.Generic;
using GRC.Analytics.Dtos;
using GRC.Dto;

namespace GRC.Analytics.Exporting
{
    public interface IAnalyticReportsExcelExporter
    {
        FileDto ExportToFile(List<GetAnalyticReportForViewDto> analyticReports);
    }
}