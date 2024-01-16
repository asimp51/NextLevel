using System.Collections.Generic;
using GRC.Common.Dtos;
using GRC.Dto;

namespace GRC.Common.Exporting
{
    public interface IReportsExcelExporter
    {
        FileDto ExportToFile(List<GetReportForViewDto> reports);
    }
}