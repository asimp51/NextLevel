using System.Collections.Generic;
using GRC.DocumentControl.Dtos;
using GRC.Dto;

namespace GRC.DocumentControl.Exporting
{
    public interface IRecordGroupTypesExcelExporter
    {
        FileDto ExportToFile(List<GetRecordGroupTypeForViewDto> recordGroupTypes);
    }
}