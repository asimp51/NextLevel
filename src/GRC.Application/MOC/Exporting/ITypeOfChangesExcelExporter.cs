using System.Collections.Generic;
using GRC.MOC.Dtos;
using GRC.Dto;

namespace GRC.MOC.Exporting
{
    public interface ITypeOfChangesExcelExporter
    {
        FileDto ExportToFile(List<GetTypeOfChangeForViewDto> typeOfChanges);
    }
}