using System.Collections.Generic;
using GRC.QMS.Master.Operations.Dtos;
using GRC.Dto;

namespace GRC.QMS.Master.Operations.Exporting
{
    public interface ITblQMSChangeTypesExcelExporter
    {
        FileDto ExportToFile(List<GetTblQMSChangeTypeForViewDto> tblQMSChangeTypes);
    }
}