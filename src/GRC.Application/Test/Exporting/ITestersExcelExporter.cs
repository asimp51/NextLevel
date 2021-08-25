using System.Collections.Generic;
using GRC.Test.Dtos;
using GRC.Dto;

namespace GRC.Test.Exporting
{
    public interface ITestersExcelExporter
    {
        FileDto ExportToFile(List<GetTesterForViewDto> testers);
    }
}