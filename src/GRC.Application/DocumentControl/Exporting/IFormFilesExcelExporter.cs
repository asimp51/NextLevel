using System.Collections.Generic;
using GRC.DocumentControl.Dtos;
using GRC.Dto;

namespace GRC.DocumentControl.Exporting
{
    public interface IFormFilesExcelExporter
    {
        FileDto ExportToFile(List<GetFormFileForViewDto> formFiles);
    }
}