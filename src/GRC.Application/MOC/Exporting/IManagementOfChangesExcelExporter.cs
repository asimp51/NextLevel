using System.Collections.Generic;
using GRC.MOC.Dtos;
using GRC.Dto;

namespace GRC.MOC.Exporting
{
    public interface IManagementOfChangesExcelExporter
    {
        FileDto ExportToFile(List<GetManagementOfChangeForViewDto> managementOfChanges);
    }
}