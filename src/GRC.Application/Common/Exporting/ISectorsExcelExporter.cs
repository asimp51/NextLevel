using System.Collections.Generic;
using GRC.Common.Dtos;
using GRC.Dto;

namespace GRC.Common.Exporting
{
    public interface ISectorsExcelExporter
    {
        FileDto ExportToFile(List<GetSectorForViewDto> sectors);
    }
}