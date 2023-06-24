using System.Collections.Generic;
using GRC.DocumentControl.Dtos;
using GRC.Dto;

namespace GRC.DocumentControl.Exporting
{
    public interface IFormBuildersExcelExporter
    {
        FileDto ExportToFile(List<GetFormBuilderForViewDto> formBuilders);
    }
}