using System.Collections.Generic;
using GRC.LookUps.Dtos;
using GRC.Dto;

namespace GRC.LookUps.Exporting
{
    public interface IRequiredResousesExcelExporter
    {
        FileDto ExportToFile(List<GetRequiredResouseForViewDto> requiredResouses);
    }
}