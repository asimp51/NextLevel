using System.Collections.Generic;
using GRC.Analytics.Dtos;
using GRC.Dto;

namespace GRC.Analytics.Exporting
{
    public interface IAnalyticsTwelvesExcelExporter
    {
        FileDto ExportToFile(List<GetAnalyticsTwelveForViewDto> analyticsTwelves);
    }
}