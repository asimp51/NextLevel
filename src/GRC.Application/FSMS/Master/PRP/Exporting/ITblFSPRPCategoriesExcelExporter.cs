using System.Collections.Generic;
using GRC.FSMS.Master.PRP.Dtos;
using GRC.Dto;

namespace GRC.FSMS.Master.PRP.Exporting
{
    public interface ITblFSPRPCategoriesExcelExporter
    {
        FileDto ExportToFile(List<GetTblFSPRPCategoryForViewDto> tblFSPRPCategories);
    }
}