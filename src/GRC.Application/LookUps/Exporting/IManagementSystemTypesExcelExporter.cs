using System.Collections.Generic;
using GRC.LookUps.Dtos;
using GRC.Dto;

namespace GRC.LookUps.Exporting
{
    public interface IManagementSystemTypesExcelExporter
    {
        FileDto ExportToFile(List<GetManagementSystemTypeForViewDto> managementSystemTypes);
    }
}