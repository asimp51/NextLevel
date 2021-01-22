using System.Collections.Generic;
using GRC.HSE.Master.Planning.Dtos;
using GRC.Dto;

namespace GRC.HSE.Master.Planning.Exporting
{
    public interface ITblHSEHazardSubCategoriesExcelExporter
    {
        FileDto ExportToFile(List<GetTblHSEHazardSubCategoryForViewDto> tblHSEHazardSubCategories);
    }
}