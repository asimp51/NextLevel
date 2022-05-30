using System.Collections.Generic;
using GRC.Analytics.Dtos;
using GRC.Dto;

namespace GRC.Analytics.Exporting
{
    public interface IAnalyticReportDetailsExcelExporter
    {
        FileDto ExportToFile(List<GetAnalyticReportDetailForViewDto> analyticReportDetails);
    }
}